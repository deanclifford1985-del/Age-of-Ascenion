using System.Collections.Generic;
using Ascension.Settlers;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Ascension
{
    public partial class Survey
    {
        enum Aim { None, Move, Explore, Investigate, Attack, Strategy }
        Aim aiming;
        bool selecting;
        Vector2 anchor, clickPoint;
        int clickedPerson,lastGroup,ping=-1;
        float clickTime,groupTime,pingTime;

        void ResetCommandInput()
        {
            aiming=Aim.None;
            selecting=false;
            clickedPerson=lastGroup=0;
            ping=-1;
            previews.Clear();
        }

        bool VisibleMember(Person p,out Vector2 point)
        {
            point=Vector2.zero;
            if(p.bio.dead || !residents.TryGetValue(p.Id,out var unit))return false;
            var screen=cam.WorldToScreenPoint(unit.body.position+Vector3.up*unit.body.localScale.x);
            point=new Vector2(screen.x,Screen.height-screen.y);
            return screen.z>0 && point.x>=0 && point.x<Screen.width && point.y>=0 && point.y<Screen.height;
        }

        void PickResident(int id,string via)
        {
            var p=Village.Find(id);
            if(p==null || p.bio.dead)return;
            var keyboard=Keyboard.current;
            bool add=keyboard?.shiftKey.isPressed==true;
            bool all=keyboard?.ctrlKey.isPressed==true;
            Vector2 at=TopLeft(Mouse.current);
            bool twice=clickedPerson==id && Time.unscaledTime-clickTime<=.33f && (at-clickPoint).sqrMagnitude<225;
            clickPoint=at;
            clickTime=Time.unscaledTime;
            clickedPerson=twice?0:id;
            if(!all && !twice && !add){InspectPerson(id,via);return;}
            var ids=new List<int>{id};
            if(all || twice)
                foreach(var q in Village.people)
                    if(!q.bio.dead && q!=p && q.Role==p.Role && q.bio.title==p.bio.title && q.standardBearer==p.standardBearer &&
                        (all || VisibleMember(q,out _)))ids.Add(q.Id);
            living.SelectSet(ids,add);
            living.Review?.Inspect(Village,id,via);
            follow=false;
            OpenSheet(Sheet.Closed);
        }

        static Rect BoundsOf(Vector2 a,Vector2 b)=>Rect.MinMaxRect(Mathf.Min(a.x,b.x),Mathf.Min(a.y,b.y),
            Mathf.Max(a.x,b.x),Mathf.Max(a.y,b.y));

        void PickBox(Vector2 end,bool add)
        {
            var box=BoundsOf(anchor,end);
            var ids=new List<int>();
            foreach(var p in Village.people)
                if(VisibleMember(p,out var center) && box.Contains(center))ids.Add(p.Id);
            living.SelectSet(ids,add);
            clickedPerson=0;
            follow=false;
        }

        void CenterGroup()
        {
            Vector3 middle=Vector3.zero;
            int count=0;
            foreach(int id in living.Selection)if(residents.TryGetValue(id,out var q))
            {
                middle+=q.body.position;
                count++;
            }
            if(count>0){follow=false;focus=middle/count;}
        }

        bool SelectionKeys(Keyboard keyboard)
        {
            if(keyboard.altKey.isPressed)return false;
            for(int i=1;i<=9;i++)
            {
                if(!keyboard[(Key)((int)Key.Digit1+i-1)].wasPressedThisFrame)continue;
                if(keyboard.ctrlKey.isPressed)
                {
                    Village.RememberGroup(i,living.Selection);
                    living.Notice("Group "+i+(HasPerson?"   ·   "+living.Selection.Count+" assigned":" cleared"));
                    lastGroup=0;
                }
                else
                {
                    var ids=Village.RecallGroup(i);
                    if(ids.Count==0){living.Notice("Group "+i+" is empty");return true;}
                    living.SelectSet(ids);
                    aiming=Aim.None;
                    follow=false;
                    if(lastGroup==i && Time.unscaledTime-groupTime<.38f)CenterGroup();
                    groupTime=Time.unscaledTime;
                    lastGroup=i;
                }
                return true;
            }
            if(!HasPerson || !Village.founded)return false;
            if(keyboard.sKey.wasPressedThisFrame)return CommandButton("Stop");
            if(keyboard.hKey.wasPressedThisFrame)return CommandButton("Hold");
            return false;
        }

        bool HaveScout()
        {
            foreach(int id in living.Selection)if(Settlement.CanScout(Village.Find(id)))return true;
            return false;
        }

        bool CommandButton(string key)
        {
            if(!HasPerson || !Village.founded)return false;
            if(Field!=null){FieldCommand(key);return true;}
            Aim wanted=key switch
            {
                "Walk"=>Aim.Move,"SearchArea"=>Aim.Explore,"Examine"=>Aim.Investigate,_=>Aim.None
            };
            if(wanted!=Aim.None)
            {
                aiming=aiming==wanted?Aim.None:wanted;
                if(aiming!=Aim.None)living.Notice(aiming switch
                {
                    Aim.Explore=>"Choose a search center   ·   "+searchRadius+" tiles   ·   Esc to cancel",
                    Aim.Investigate=>"Choose a known encounter   ·   Esc to cancel",
                    _=>"Choose ground or a minimap position   ·   Esc to cancel"
                });
                return true;
            }
            switch(key)
            {
                case "SearchSize":
                    searchRadius=searchRadius==12?24:searchRadius==24?40:12;
                    living.Notice("Explore Area   ·   "+searchRadius+" tile radius");
                    return true;
                case "ReturnHome":
                    aiming=Aim.None;
                    MoveSelection(Village.HomeDoor,Keyboard.current?.shiftKey.isPressed==true,true);
                    return true;
                case "Hold":case "Stop":case "Autonomous":
                    aiming=Aim.None;
                    var state=key=="Hold"?Autonomy.Hold:key=="Stop"?Autonomy.Directed:Autonomy.Autonomous;
                    int sent=0;
                    foreach(int id in living.Selection)if(Village.SetControl(id,state))sent++;
                    if(sent==0)living.Notice("Resolve the current decision first.");
                    return true;
                case "CenterGroup":CenterGroup();return true;
                default:return false;
            }
        }

        void MarkDestination(int cell)
        {
            ping=cell;
            pingTime=Time.unscaledTime;
        }

        void MoveSelection(int cell,bool append,bool home=false)
        {
            int sent=Village.MoveGroup(living.Selection,cell,append,home);
            if(sent==0){living.Notice("Order unavailable   ·   Check your selection or queue");return;}
            MarkDestination(cell);
            living.Notice(append?"Waypoint added   ·   "+Village.Tile(cell):"");
        }

        void DirectSurvey(SurveyGoal kind,int cell,bool append)
        {
            if(kind==SurveyGoal.Investigate)
            {
                int site=Village.KnownEncounter(cell);
                if(site<0){living.Notice("Choose a known chest, crypt, ruin or family.");return;}
                if(Village.DecisionAt(site) is Decision choice){ShowDecision(choice);return;}
            }
            int sent=0;
            foreach(int id in living.Selection)
            {
                if(!Village.OrderSurvey(id,kind,cell,searchRadius,append))continue;
                sent++;
                if(kind==SurveyGoal.Investigate)break;
            }
            if(sent==0 && !HaveScout() && kind==SurveyGoal.Investigate)
            {
                if(Village.Mark(kind,cell)>0)living.Notice("Investigation posted   ·   Needs an available Scout");
                return;
            }
            if(sent==0){living.Notice("Select an available Scout");return;}
            living.Review?.Note(Village,kind+" at "+Village.Tile(cell));
            MarkDestination(cell);
            living.Notice(append?"Survey queued":kind==SurveyGoal.Sweep?
                "Search started   ·   "+searchRadius+" tiles":"Investigating the marked site");
        }

        void IssueAt(Vector2 point,int cell,bool append)
        {
            if(cell<0 || !Village.founded)return;
            var mode=aiming;
            aiming=Aim.None;
            if(Field!=null){FieldClick(point,cell,mode,append);return;}
            if(mode==Aim.Explore){DirectSurvey(SurveyGoal.Sweep,cell,append);return;}
            if(mode==Aim.Investigate || mode==Aim.None && !hudMap.Contains(point) && Village.KnownEncounter(cell)>=0)
            {DirectSurvey(SurveyGoal.Investigate,cell,append);return;}
            if(!HasPerson){living.Notice("Select a unit first");return;}
            if(mode==Aim.None && !hudMap.Contains(point) && ContextClick(point,cell,append))return;
            MoveSelection(cell,append);
        }
    }
}
