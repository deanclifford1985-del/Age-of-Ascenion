using Ascension.Settlers;
using UnityEngine;
using UnityEngine.InputSystem;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        Person previewWorker;
        int previewCell,previewTick,previewRole;
        Assignment proposed;

        // Visible crowns and structures rise above the ground. Never query
        // unobserved models and never intercept a chest or crypt.
        int WorkTarget(Vector2 point,int ground)
        {
            if(ground<0 || !HasPerson || living.Selected.Military && living.Selection.Count==1 || !Village.founded || hudMap.Contains(point) ||
                Village.KnownEncounter(ground)>=0)return -1;
            foreach(var resident in residents.Values)
                if(!hideTags && resident.label.Contains(point/ProjectUnits))return -1;
            if(Village.fog[ground]!=0 && Village.Node(ground) is {Open:true})return ground;
            var pixel=point*hud.U;
            var ray=cam.ScreenPointToRay(new Vector2(pixel.x,Screen.height-pixel.y));
            int target=ground;
            float nearest=float.PositiveInfinity;
            foreach(var t in Village.jobs)
            {
                if(t.cancelled || Village.fog[t.cell]==0 || t.type==SiteType.Crop)continue;
                bool building=t.type==SiteType.Project;
                if(t.complete && (!building || t.facility!=Facility.Farm && !Settlement.Workshop(t.facility) && t.damage==0))continue;
                if(building && Settlement.Inside(w,t.cell,ground))return t.cell;
                if(Village.Taxicab(t.cell,ground)>12)continue;
                float size=building?2.9f:t.type==SiteType.Tree?.83f:1.18f;
                float height=building?2.3f:t.type==SiteType.Tree?2.7f:.86f;
                Vector3 anchor=w.Pos(t.cell);
                if(t.type==SiteType.Tree && forest.TryGetValue(t.cell,out var tree))
                    anchor=tree.original.GetColumn(3);
                var box=new Bounds(anchor+Vector3.up*(height*.5f),V(size,height,size));
                if(box.IntersectRay(ray,out float at) && at<nearest)
                {
                    target=t.cell;
                    nearest=at;
                }
            }
            return target;
        }

        bool LastWorker(Person selectedWorker,Job trade)=>Village.people.TrueForAll(q=>
            q==selectedWorker || q.bio.dead || q.Military || q.Role==trade);

        void PreviewWork(int ground)
        {
            int cell=WorkTarget(hud.pointer,ground);
            if(cell<0 || hud.focus!="" || hud.pointer.y<TopY+BarSize || hud.pointer.x<8 ||
                hud.pointer.x>HudW-8 || hud.pointer.y>HudH-8)return;
            var p=living.Selected;
            if(p!=previewWorker || cell!=previewCell || Village.ticks!=previewTick || (int)p.Role!=previewRole)
            {
                previewCell=cell;
                previewWorker=p;
                previewTick=Village.ticks;
                previewRole=(int)p.Role;
                proposed=Village.PreviewAssignment(p.Id,cell);
            }
            if(!proposed.Offered)return;
            // Keep this non-interactive so a moving pointer cannot lose its target.
            bool same=proposed.role==p.Role;
            string detail=!proposed.Allowed?proposed.error:same?"Same job  ·  no new commitment":
                p.load>0?"Deliver first  ·  new job for 05:00":"New job for 05:00  ·  then free to change";
            if(proposed.Allowed && !same && LastWorker(p,proposed.role))
                detail="Everyone in one job for up to 05:00";
            const float width=390;
            float h=Mathf.Max(64,55/hud.U);
            float left=hud.pointer.x+22+width<HudW?hud.pointer.x+20:hud.pointer.x-width-20;
            float top=Mathf.Clamp(hud.pointer.y+14,12,HudH-h-16);
            var r=R(left,top,width,h);
            int color=proposed.Allowed?Sea:Warning;
            hud.Fill(r,Night,.96f);
            hud.Outline(r,Brass,1);
            hud.Fill(R(left,top,3,h),color);
            hud.Text(R(left+14,top+2,width-22,h*.5f),"Right-click   "+proposed.action,17,Ivory,true,Left,true);
            hud.Text(R(left+14,top+h*.5f-2,width-22,h*.5f),detail,16,color,false,Left,true);
        }

        bool ContextClick(Vector2 point,int ground,bool append)
        {
            int cell=WorkTarget(point,ground);
            if(cell<0)return false;
            string first="";
            // A single node has one reservation. Prefer an already qualified
            // member, then a free civilian. Leave everyone else at work.
            for(int pass=0;pass<2;pass++)
            foreach(int id in living.Selection)
            {
                var p=Village.Find(id);
                if(p.Military)continue;
                var offer=Village.PreviewAssignment(id,cell);
                if(!offer.Offered)return false;
                if((offer.role==p.Role)!=(pass==0))continue;
                if(!offer.Allowed){if(first=="")first=offer.error;continue;}
                if(!Village.OrderWork(id,cell,append)){first="Work changed or queue full";continue;}
                previewWorker=null;
                living.Notice(p.Name+"   ·   "+(append?"Queued  ·  ":"")+offer.action);
                MarkDestination(cell);
                return true;
            }
            if(first=="")return false;
            living.Notice(first);
            return true;
        }
    }
}
