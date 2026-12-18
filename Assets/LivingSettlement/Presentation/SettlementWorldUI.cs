using System.Collections.Generic;
using Ascension.Settlers;
using UnityEngine;

namespace Ascension
{
    public partial class Survey
    {
        readonly List<Rect> occupied = new List<Rect>();
        readonly List<(Rect rect,string text,int tint,bool highlight)> captions=new();
        int hoveredWorker, rejectedSite=-1;
        bool OnPanel(Vector2 pointer) => Modal || hud!=null && hud.Blocks(pointer*Scale);

        void WorldPress(Vector2 point)
        {
            var pointer=point/Scale;
            if(OnPanel(pointer))return;
            if(Field!=null)
            {
                var unit=PickField(point/hud.U,true);
                if(unit==null)ClearSelection();else PickResident(unit.id,"world");
                return;
            }
            if(living.Placing)
            {
                int cell=Pick(new Vector2(point.x,Screen.height-point.y));
                if(living.PlaceBuilding(cell))
                {
                    projectIndex=Village.projects.Count-1;
                    clearFirst=false;
                    showSites=true;
                    buildOpen=false;
                }
                else rejectedSite=cell;
                return;
            }
            if(!hideTags && !living.Placing && SelectStack(pointer))return;
            if(Village.founded && !hideTags && homeTag.Contains(pointer)){InspectCamp();return;}
            float distance=Mathf.Clamp(410f/cam.orthographicSize,15,66);
            int target=0;
            foreach(var p in Village.people)
            {
                if(p.bio.dead || !residents.TryGetValue(p.Id,out var unit))continue;
                if(!hideTags && unit.label.Contains(pointer))
                {
                    PickResident(p.Id,cam.orthographicSize<=18?"name":"shield");
                    return;
                }
                var center=ToUI(unit.body.position+Vector3.up*unit.body.localScale.x);
                float d=Vector2.Distance(pointer,center);
                if(d<distance){distance=d;target=p.Id;}
            }
            if(target>0){PickResident(target,"world");return;}
            int pickedSite=SurveyPoint(point/hud.U);
            if(Village.founded && pickedSite>=0 && Settlement.Inside(w,Village.Home,pickedSite))
            {InspectCamp();return;}
            int index=Village.KnownEncounter(pickedSite);
            if(index>=0)
            {
                if(Village.DecisionAt(index) is Decision choice)ShowDecision(choice);
                else RequestMarker(SurveyGoal.Investigate,pickedSite);
            }
            else ClearSelection();
        }

        bool ClearForLabel(Rect r)
        {
            if (r.y<2 || r.x<3 || r.xMax>Wide-3 || r.yMax>High-3 ||
                hud!=null && hud.Intersects(new Rect(r.position*Scale,r.size*Scale))) return false;
            foreach (var other in occupied) if (other.Overlaps(r)) return false;
            return true;
        }

        // Body picking and strategic pins share the survey projection. Nameplates
        // are drawn at the chosen UI scale, with their own 14-pixel floor.
        float ProjectUnits => Scale/hud.U;
        Rect NameRect(Rect r)=>new Rect(r.position*ProjectUnits,r.size*ProjectUnits);

        Rect Tag(Vector2 center, string caption, int color, bool highlight = false)
        {
            if (center.x < 0 || center.y < 0 || center.x > Wide || center.y > High) return Rect.zero;
            float width=(hud.LabelWidth(caption,15)+24)/ProjectUnits;
            float height=Mathf.Max(26,22/hud.U)/ProjectUnits;
            var r = new Rect();
            for (int attempt = 0; attempt < 48; attempt++)
            {
                int column = attempt%3;
                float offset = column == 0 ? 0 : (column == 1 ? 1 : -1)*(width*.5f+26);
                var proposed = new Rect(center.x-width/2+offset,center.y-height-(attempt/3)*(height+3),width,height);
                if (proposed.y < 2) break;
                if (!ClearForLabel(proposed)) continue;
                r = proposed;
                break;
            }
            if (r.width == 0) return Rect.zero;
            occupied.Add(r);
            var source = new Vector2(Mathf.Clamp(center.x,r.x+9,r.xMax-9),r.yMax);
            if ((center-source).magnitude > 5)
            {
                hud.Line(source*ProjectUnits,center*ProjectUnits,3,CrownCanvas.Night,.8f);
                hud.Line(source*ProjectUnits,center*ProjectUnits,1,color);
                var pt=center*ProjectUnits;
                hud.Disk(R(pt.x-3,pt.y-3,6,6),color);
            }
            captions.Add((r,caption,color,highlight));
            return r;
        }

        bool MarkCovered(Vector2 point,float radius)
        {
            var ext=Vector2.one*(radius*Scale);
            if(hud.Intersects(new Rect(point*Scale-ext,2*ext)))return true;
            var box=R(point.x-radius,point.y-radius,radius*2,radius*2);
            foreach(var label in captions)if(box.Overlaps(label.rect))return true;
            if(cam.orthographicSize>18)
                foreach(var view in residents.Values)if(box.Overlaps(view.label))return true;
            return false;
        }
        void BlueprintPreview(int cell)
        {
            if(cell!=rejectedSite)rejectedSite=-1;
            var type=living.Planned;
            string error=Village.PlotError(cell,living.ClearTrees,type:type);
            if(cell>=0 && rejectedSite==cell && living.Feedback!="")error=living.Feedback;
            int tint=error==""?Jade:Alert;
            float ratio=ProjectUnits;
            var bounds=R(hud.pointer.x-12,hud.pointer.y-12,24,24);
            void Mark(int id,bool door)
            {
                if((uint)id>=w.cost.Length || Village.fog[id]==0 || Village.Taxicab(cell,id)>2)return;
                Vector2 pt=ToUI(w.Pos(id))*ratio;
                float radius=(door?12:14)*ratio;
                var box=R(pt.x-radius,pt.y-radius,radius*2,radius*2);
                if(hud.Intersects(hud.Pixels(box)))return;
                bounds.min=Vector2.Min(bounds.min,box.min);
                bounds.max=Vector2.Max(bounds.max,box.max);
                void DiamondAt(float r,int color)
                {
                    r*=ratio;
                    hud.Fill(R(pt.x-r,pt.y-r,2*r,2*r),color,1,45);
                }
                DiamondAt(door?8:9,door?Gold:Deep);
                DiamondAt(door?5:7,door?Deep:tint);
            }
            if(cell>=0 && Village.fog[cell]>0)
            {
                for(int z=-1;z<=1;z++)
                    for(int x=-1;x<=1;x++)Mark(cell+x+z*w.n,false);
                if(error=="")Mark(cell-2*w.n,true);
            }
            // Measure the projected plot including the door. A fixed pointer
            // offset can land on a diamond as the player rotates or zooms.
            occupied.Add(new Rect(bounds.position/ratio,bounds.size/ratio));
            int count=Village.Blockers(cell);
            string hint=error==""?(count==0?"Place ":"Clear "+count+" first  ·  ")+Village.DisplayName(type):error;
            if(error=="" && type==Facility.Excavation)hint+="  ·  "+Village.DepositSurvey(cell);
            if(error=="" && type==Facility.Farm)hint+="  ·  Soil "+w.soil[cell]+"%";
            float width=Mathf.Min(HudW-24,hud.LabelWidth(hint,16)+32);
            const float height=43;
            float cx=Mathf.Clamp(hud.pointer.x-width*.5f,10,HudW-width-10);
            float cy=Mathf.Clamp(hud.pointer.y-height*.5f,10,HudH-height-10);
            bool Fits(float x,float y)
            {
                var box=R(x,y,width,height);
                if(x<5 || y<5 || box.xMax>HudW-5 || box.yMax>HudH-5 || hud.Intersects(hud.Pixels(box)))return false;
                hud.Fill(box,CrownCanvas.Night,.98f);
                hud.Outline(box,tint);
                hud.Text(box,hint,16,tint,true,TextAnchor.MiddleCenter);
                occupied.Add(new Rect(box.position/ratio,box.size/ratio));
                return true;
            }
            if(Fits(cx,bounds.yMax+8) || Fits(cx,bounds.y-height-8))return;
            if(!Fits(bounds.xMax+8,cy))Fits(bounds.x-width-8,cy);
        }

        // M1A's overlay pass remains responsible for terrain diamonds only.
        // Skip markers underneath panels, even with the mouse on the map edge.
        void SettlementHUD()
        {
            if(hidePanels || Modal || hud==null || !hud.Visible || Event.current.type!=EventType.Repaint)return;
            if(living.Placing)return;
            var selected=living.Selected;
            if (selected != null)
            {
                for (int i = selected.cursor; i < selected.route.Count; i++)
                {
                    int id = selected.route[i];
                    if (Village.fog[id] == 0) break;
                    Vector2 step = ToUI(w.Pos(id));
                    if(MarkCovered(step,3))continue;
                    Diamond(step,3,Deep);
                    Diamond(step,2,Aqua);
                }
                if (selected.destination >= 0 && Village.fog[selected.destination] > 0)
                {
                    var goal = ToUI(w.Pos(selected.destination));
                    if(MarkCovered(goal,6))return;
                    Diamond(goal,6,Deep);
                    Diamond(goal,4,Gold);
                }
            }
        }

        void WorldUI()
        {
            var pointer=hud.pointer/ProjectUnits;
            bool world=!OnPanel(pointer);
            int pick=!world?-1:living.Placing?Pick(new Vector2(pointer.x*Scale,Screen.height-pointer.y*Scale)):
                SurveyPoint(hud.pointer);
            bool near=cam.orthographicSize<=18;
            bool dense=!near && Village.people.Count>32;
            ClearStacks();
            occupied.Clear();
            captions.Clear();
            hoveredWorker=0;
            if(world && living.Placing)BlueprintPreview(pick);
            else rejectedSite=-1;
            if (near && !hideTags)
            {
                // Leave the bodies clickable when nearby workers share a depot.
                foreach (var unit in residents.Values)
                {
                    var ground = ToUI(unit.body.position);
                    var top = ToUI(unit.body.position + Vector3.up*(unit.body.localScale.x*(unit.height+.12f)));
                    float half = Mathf.Clamp(210/cam.orthographicSize,12,40);
                    occupied.Add(Rect.MinMaxRect(ground.x-half,top.y,ground.x+half,ground.y));
                }
                var upgrade=Village.UpgradeSite;
                string home=Village.wagon?"Settlement Wagon":Village.HomeName+"  ·  Storage";
                if(upgrade?.Open==true)home+="  ·  "+upgrade.progress*100/Settlement.BuildUnits+"%";
                float height=Village.HomeTier==1?2.84f:Village.nation==Nation.Grove?5.5f:4.96f;
                homeTag=Tag(ToUI(w.Pos(Village.Home)+Vector3.up*height),home,CrownCanvas.Amber);
                foreach (int i in Village.projects)
                {
                    var t = Village.jobs[i];
                    if (t.cancelled || t.facility==Facility.Keep) continue;
                    string caption=Village.DisplayName(t.facility);
                    if(t.clearing)caption+="  ·  "+Village.ClearingStatus(t);
                    else if(!t.complete)caption+="  "+(t.progress*100/Settlement.BuildUnits)+"%";
                    Tag(ToUI(w.Pos(t.cell)+Vector3.up*(t.complete?t.facility==Facility.Watchtower?5.52f:2.72f:2.16f)),caption,t.complete ? CrownCanvas.Amber : Jade);
                }
            }
            if (!near && !hideTags && !dense)
            {
                // Keep every body visible even when four workers share a depot.
                foreach (var worker in residents.Values)
                {
                    var anchor = ToUI(worker.body.position + Vector3.up*worker.body.localScale.x);
                    occupied.Add(new Rect(anchor.x-8,anchor.y-8,16,16));
                }
            }
            foreach (var p in Village.people)
            {
                if (p.bio.dead || !residents.TryGetValue(p.Id,out var unit)) continue;
                bool active = living.Includes(p.Id);
                Vector3 pos = unit.body.position;
                float size = unit.body.localScale.x;
                Vector2 center = ToUI(pos+Vector3.up*size);
                if (hideTags || !unit.visible) unit.label = Rect.zero;
                else if(dense)
                {
                    unit.label=Rect.zero;
                    CountAt(p,unit.dressed,center,active);
                }
                else if (near)
                {
                    string personName=p.bio.name.Length>17?p.bio.name.Substring(0,16)+"…":p.bio.name;
                    string label = personName + "  ·  " + unit.role + (unit.shownRank > 1 ? "  " + Stage[unit.shownRank] : "");
                    unit.label = Tag(ToUI(pos + Vector3.up*(size*(unit.height+.24f))),label,
                        active ? CrownCanvas.Sea : CrownCanvas.Ivory,active);
                }
                else
                {
                    unit.label = RolePin(center,unit.dressed,active);
                }
                if (!living.Placing && world && unit.label.Contains(pointer))
                {
                    hoveredWorker = p.Id;
                    pick = -1;
                }
            }

            if(dense && !hideTags)DrawStacks(pointer);
            if (!near && hoveredWorker != 0)
                PinCard(Village.Find(hoveredWorker),residents[hoveredWorker].label);
            if (world && !living.Placing && pick >= 0 && Village.fog[pick] != 0)
            {
                string caption = "";
                var node = Village.Node(pick);
                if (node != null)
                {
                    caption=Village.ResourceDescription(pick);
                }
                else if (Village.sitesByCell.TryGetValue(pick, out int index))
                {
                    caption=w.sites[index].k;
                    if(Village.discoveries.Contains(index))caption+="  ·  Recorded";
                    else if(Village.DecisionAt(index)!=null)caption+="  ·  Review decision";
                    else if(Village.KnownEncounter(pick)>=0)
                        caption+=Village.Guarded(index)?"  ·  Guarded":"  ·  Click to investigate";
                }
                else if (soil && !w.Water(pick)) caption = "Fertility   /   " + w.soil[pick] + " of 100";
                if (caption != "") Tag(pointer-Vector2.up*16,caption,CrownCanvas.Amber);
            }
            // All leaders go behind all names, even if two units arrive at
            // the same entrance together and their lines have to cross.
            foreach (var (rect,text,tint,highlight) in captions)
            {
                var area=NameRect(rect);
                hud.Fill(area,highlight?0x103950:0x091d33,.94f);
                hud.Fill(R(area.x,area.yMax-1.5f,area.width,1.5f),highlight?tint:CrownCanvas.Brass,.91f);
                if(highlight)hud.Fill(R(area.x,area.y,2.4f,area.height),tint);
                hud.Text(area,text,15,tint,true,TextAnchor.MiddleCenter);
            }
            if(world && !living.Placing && pick>=0)PreviewWork(pick);
        }
    }
}
