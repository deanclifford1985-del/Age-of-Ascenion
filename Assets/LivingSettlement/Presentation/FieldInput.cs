using System;
using System.Collections.Generic;
using System.IO;
using Ascension.Settlers;
using UnityEngine;
using UnityEngine.InputSystem;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        const int Hostile=0xff7969;
        Fighter Principal=>Field.Own.Find(living.SelectedId);

        Fighter PickField(Vector2 point,bool friendly)
        {
            var side=friendly?Field.Own:Field.Opponent;
            var views=friendly?residents:opposing;
            Fighter result=null;
            float closest=Mathf.Clamp(309/cam.orthographicSize,13,68);
            foreach(var f in side.units)
            {
                if(!f.Alive || !friendly && !Field.Own.Sees(f.Cell))continue;
                var v=views[f.id];
                Vector2 lo=ToUI(v.body.position)*ProjectUnits;
                Vector2 hi=ToUI(v.body.position+Vector3.up*(v.height*v.body.localScale.x))*ProjectUnits;
                var near=Vector2.Lerp(lo,hi,Mathf.InverseLerp(lo.y,hi.y,point.y));
                float score=Vector2.Distance(near,point)+.16f*Vector2.Distance((lo+hi)*.5f,point);
                if(score<closest){closest=score;result=f;}
            }
            return result;
        }

        bool FieldKeys(Keyboard key)
        {
            if(key.altKey.isPressed)return false;
            if(key.oKey.wasPressedThisFrame && !Field.Finished){FieldCommand("Orders");return true;}
            if(key.aKey.wasPressedThisFrame && HasPerson){FieldCommand("AttackMove");return true;}
            if(key.rKey.wasPressedThisFrame){FieldCommand("FieldList");return true;}
            if(key.cKey.wasPressedThisFrame){FieldCommand("Center");return true;}
            return false;
        }

        void FieldClick(Vector2 pointer,int cell,Aim mode,bool append)
        {
            if(Field.Finished)return;
            if(mode==Aim.Strategy){ChooseGround(cell);return;}
            if(!HasPerson){living.Notice("Select a soldier or a company first.");return;}
            Fighter foe=mode==Aim.Move || hudMap.Contains(pointer)?null:PickField(pointer,false);
            if(foe!=null)cell=foe.Cell;
            var kind=foe!=null?FieldAction.Attack:mode==Aim.Attack?FieldAction.AttackMove:FieldAction.Move;
            int count=Field.Direct(Field.Own,living.Selection,kind,cell,foe?.Key??0,append);
            if(count==0){living.Notice(Field.OnField(cell)?"Order queue full":"Choose a point inside the surveyed field.");return;}
            MarkDestination(Field.Nearby(cell));
            living.Notice((append?"Queued   ·   ":"")+(foe!=null?"Attack "+foe.Title:
                kind==FieldAction.AttackMove?"Advance and engage":"Move in formation")+"   ·   "+count);
        }

        void FieldCommand(string key)
        {
            int split=key.IndexOf('/');
            int n=split<0?0:int.Parse(key.Substring(split+1),System.Globalization.CultureInfo.InvariantCulture);
            string action=split<0?key:key.Substring(0,split);
            if(action is not ("Reset" or "Load" or "ReturnTown" or "SwitchSide" or "Dispatch"))ClearConfirmation();
            switch(action)
            {
                case "Orders":MeetCommand();break;
                case "Officer":case "Mission":case "Detail":case "Advisers":case "ClearDetail":
                case "Rally":case "Safety":case "Ward":case "Point":case "MarkHere":
                case "Terrain":case "Dismiss":case "Dispatch":
                    if(sheet==Sheet.FieldOrders && !Field.Finished)CouncilCommand(action,n);
                    break;
                case "Pause":if(!Field.Finished)PauseGame();break;
                case "Speed":if(!Field.Finished){living.SetRate(n);returnSpeed=n;}break;
                case "CloseRecord":case "Close":OpenSheet(Sheet.Closed);break;
                case "Menu":OpenSheet(Sheet.Menu);break;
                case "Save":living.SaveGame();break;
                case "Load":if(Confirm(action))living.LoadGame();break;
                case "Reset":if(Confirm(action))living.ResetSettlement();break;
                case "SwitchSide":if(Confirm(action))living.EnterField(Field.Opponent.nation);break;
                case "ReturnTown":if(Field.Finished || Confirm(action))living.BackToTown();break;
                case "Scale":if(Array.IndexOf(Sizes,n)>=0){scalePercent=n;ApplySetting(ScaleKey,n);}break;
                case "Home":FocusHome();break;
                case "Center":follow=false;focus=w.Pos(Field.Center);break;
                case "FieldList":OpenSheet(Sheet.FieldList);break;
                case "Results":OpenSheet(Sheet.FieldResults);break;
                case "Dossier":if(HasPerson)OpenSheet(Sheet.FieldDetails);break;
                case "Inspect":
                    living.Select(n);
                    if(HasPerson){OpenSheet(Sheet.FieldDetails);follow=false;}
                    break;
                case "Person":PickResident(n,"company");OpenSheet(Sheet.Closed);break;
                case "Deselect":ClearSelection();break;
                case "Follow":if(follow)follow=false;else FollowSelected();break;
                case "Line":
                    var line=new List<int>();
                    foreach(var f in Field.Own.units)
                        if(f.Alive && (n==0 || n==1 && f.id<=5 || n==2 && f.id>=6 && f.id<=10 || n==3 && f.id==11 || n==4 && f.id==12))
                            line.Add(f.id);
                    living.SelectSet(line,Keyboard.current?.shiftKey.isPressed==true);
                    aiming=Aim.None;
                    follow=false;
                    break;
                case "Appoint":case "StandDown":case "Recall":ChangeOfficer(action);break;
                case "Hold":case "Stop":
                    aiming=Aim.None;
                    Field.Stop(Field.Own,living.Selection,action=="Hold");
                    living.Notice(action=="Hold"?"Holding ground. Attack enemies in reach.":"Orders cleared.");
                    break;
                case "Walk":case "AttackMove":
                    Aim desired=action=="Walk"?Aim.Move:Aim.Attack;
                    aiming=aiming==desired?Aim.None:desired;
                    if(aiming!=Aim.None)living.Notice(aiming==Aim.Move?"Select ground to move":"Select a place to advance and engage.");
                    break;
                case "Withdraw":
                    aiming=Aim.None;
                    int sent=Field.Direct(Field.Own,living.Selection,FieldAction.FallBack,Field.Own.Home);
                    if(sent>0){MarkDestination(Field.Own.Home);living.Notice("Retreat to the starting bank   ·   "+sent);}
                    break;
            }
        }

        void BattleMenu(Rect r)
        {
            float x=r.x,y=r.y;
            hud.Text(R(x,y,650,36),"Your settlement is paused. Battle saves use a separate slot.",18,Ivory,true);
            void Option(string key,int col,int row,string label,bool enabled=true)
            {
                bool ask=confirmation==key;
                hud.Button(key,R(x+228*col,y+56+64*row,212,50),ask?"Confirm":label,ask,enabled);
            }
            Option("Save",0,0,"Save battle");
            Option("Load",1,0,"Load battle",File.Exists(living.FieldSlot));
            Option("Reset",2,0,"Restart battle");
            Option("SwitchSide",0,1,"Play "+Field.Opponent.nation);
            Option("Results",1,1,"Battle record");
            Option("ReturnTown",2,1,"Settlement");
            string note=confirmation=="ReturnTown"?"Leave this battle? Save first to keep it.":
                confirmation!=""?"Replace the current battle? Unsaved progress will be lost.":living.Feedback;
            hud.Text(R(x,y+192,662,50),note,17,confirmation==""?Sea:Warning,false,Left,false,true);
            hud.Fill(R(x,y+251,r.width,1),Brass);
            hud.Text(R(x,y+270,154,40),"Interface",19,Amber,true);
            for(int i=0;i<Sizes.Length;i++)
                hud.Button("Scale/"+Sizes[i],R(x+184+i*124,y+268,114,43),Sizes[i]+"%",scalePercent==Sizes[i]);
            hud.Text(R(x,y+327,665,127),
                "Right-click to move or engage a visible enemy. Shift queues orders. A + click advances under arms. S stops and H holds.\n"+
                "O opens orders. R opens the roster. C looks at the keep. Home returns to the bank. Alt + WASD pans. Q and E turn. P pauses.",17,Pale,false,Left,false,true);
            hud.Text(R(x,y+461,670,61),"Eliminate every enemy or control the marked circle for 180 seconds. The clock pauses while the island is empty or contested.",18,Amber,true,Left,false,true);
        }
    }
}
