#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using Timer=System.Diagnostics.Stopwatch;
using System.Linq;
using Ascension.Settlers;
using Ascension.Workshop;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Ascension
{
    public partial class Survey
    {
        string layoutErrors="";
        IEnumerator FieldFrames(KingdomProbe t,string title,bool scales=true)
        {
            foreach(int percent in scales?new[]{85,100,110,90}:new[]{90})
            {
                scalePercent=percent;
                yield return t.draw(3);
                t.layout();
                string list=string.Join(" / ",GetComponentsInChildren<Text>().Where(v=>v.text.EndsWith("…")).Select(v=>v.text));
                File.AppendAllText(Path.Combine(t.folder,"Views.txt"),
                    $"{title}  {percent}%  {Screen.width}x{Screen.height}  min {hud.Minimum}px  clipped {hud.Clipped}  {list}".TrimEnd()+"\n");
                if(percent==90 || hud.Clipped>0)t.shot(title+(percent==90?"":"-"+percent));
                string msg=title+" readable controls at "+percent+"%";
                if(hud.Clipped>0 || hud.Minimum<14 || Modal && (dialogBounds.xMin<0 || dialogBounds.yMin<0))
                    layoutErrors+=title+" "+percent+" "+list+" | ";
                else t.check(true,msg);
            }
        }

        IEnumerator MeasureBattle(KingdomProbe t)
        {
            var end=new WaitForEndOfFrame();
            var data=new System.Text.StringBuilder();
            data.AppendLine("tick,alive,projectiles,tick_ms,frame_ms,unity_alloc_mib");
            int prior=Field.ticks;
            yield return t.draw(5);
            for(int i=0;i<120;i++)
            {
                long start=Timer.GetTimestamp();
                living.SetRate(1);
                living.Advance(Settlement.Step);
                living.SetRate(0);
                long ticked=Timer.GetTimestamp();
                yield return end;
                long finish=Timer.GetTimestamp();
                double simulation=(ticked-start)*1000.0/Timer.Frequency;
                double frame=(finish-start)*1000.0/Timer.Frequency;
                double allocated=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576.0;
                int livingCount=Field.Own.Survivors+Field.Opponent.Survivors;
                data.AppendLine(FormattableString.Invariant($"{Field.ticks},{livingCount},{Field.flying.Count},{simulation:F4},{frame:F3},{allocated:F2}"));
            }
            File.WriteAllText(Path.Combine(t.folder,"BattlePerformance.csv"),data.ToString());
            t.check(Field.ticks==prior+120,"Profile 120 frames with one simulation step each during the fight");
        }

        IEnumerator CrossingTrial(KingdomProbe t)
        {
            layoutErrors="";
            bool east=Village.east;
            var town=Village;
            string snapshot=town.Snapshot();
            var original=focus;
            yield return t.tap("Menu");
            yield return FieldFrames(t,"Menu");
            yield return t.tap(east?"GroveCrossing":"CrownCrossing");
            yield return t.draw(4);
            t.check(Field!=null && Field.player==(east?Nation.Grove:Nation.Crown) &&
                Field.ticks==0 && living.Rate==0 && living.Selection.Count==12,
                "Settlement menu enters a separate paused battle with the full company");
            t.check(residents.Count==12 && residents.Values.All(v=>v.body.gameObject.activeSelf && v.actor.Skin && v.actor.Skin.sharedMesh.vertexCount>100) &&
                opposing.Values.All(v=>!v.body.gameObject.activeSelf),"Twelve real rigs and no rendered hidden opponents");
            t.check(residents.Values.GroupBy(v=>v.actor.outfit.asset).Select(g=>g.Count()).OrderBy(i=>i).SequenceEqual(new[]{1,1,5,5}),
                "Five line troops, five bows, one specialist and a command rig");
            File.WriteAllLines(Path.Combine(t.folder,"Company.txt"),residents.Select(k=>
                k.Key+"   "+k.Value.actor.outfit.asset+"   "+k.Value.actor.Skin.sharedMesh.vertexCount+" vertices"));
            t.check(residents.Values.All(v=>v.portrait && v.portrait.name.StartsWith(v.actor.outfit.asset)) &&
                residents.Values.Select(v=>v.portrait).Distinct().Count()==4,
                "Field portraits use the four deployed outfits");
            yield return FieldFrames(t,"Field");
            yield return t.tap("Line/3");
            yield return t.tap("Dossier");
            yield return FieldFrames(t,"Service");
            yield return t.tap("FieldList");
            yield return FieldFrames(t,"Roster");
            var primary=Field.Own;
            t.check(primary.people.Count(p=>p.bio.commanding)==1 && primary.Find(12).Person.bio.Capacity==36,
                "One appointed Field General leads the initial muster");
            foreach(int id in new[]{1,2,7,9})
            {
                var f=primary.Find(id);
                var p=f.Person;
                int stars=p.bio.stars;
                var old=residents[id].portrait;
                int prior=p.bio.militaryXP;
                yield return t.tap("Inspect/"+id);
                if(id==9)yield return FieldFrames(t,"Promotion");
                yield return t.tap("Appoint");
                t.check(p.bio.stars==stars+1 && p.bio.commanding && p.work==Work.Command &&
                    residents[id].standard && old==residents[id].portrait && prior==p.bio.militaryXP &&
                    hud.Find("Appoint").key==null,"Promote "+p.Name+" to "+p.bio.RankName+" once");
                yield return t.tap("StandDown");
                yield return t.tap("Recall");
                t.check(p.bio.commanding && p.bio.stars==stars+1 && !p.bio.dead && p.bio.militaryXP==prior,
                    "Recall keeps the same rank and military record");
                yield return t.tap("StandDown");
                yield return t.tap("FieldList");
            }
            yield return t.tap("Person/1");
            t.check(living.SelectedId==1 && !Modal,"Roster selects a named field member");
            yield return t.tap("Line/0");
            yield return t.Press(Key.LeftCtrl,Key.Digit1);
            yield return t.Press(Key.Escape);
            yield return t.Press(Key.Digit1);
            t.check(living.Selection.Count==12,"Recall all twelve field members through a control group");
            Vector2 Spot(int id)=>hud.U*(hudMap.position+new Vector2(id%w.n,160-id/w.n)*(hudMap.width/160));
            yield return t.Press(Key.O);
            t.check(sheet==Sheet.FieldOrders && briefing?.force.Count==11 && living.FieldPause &&
                briefing.leader==12 && briefing.route.Count>0,"Open the council, preview the route and propose eleven soldiers");
            yield return FieldFrames(t,"Council");
            yield return t.tap("Dispatch");
            t.check(confirmation=="Loyalty" && primary.orders.Count==0,"Low loyalty asks before placing any soldier under command");
            yield return FieldFrames(t,"Loyalty",false);
            yield return t.tap("Detail/10");
            t.check(confirmation=="" && detail.Count==10,"Changing the force cancels pending consent");
            yield return t.tap("ClearDetail");
            yield return t.tap("Detail/2");
            yield return t.tap("Detail/6");
            yield return t.tap("Mission/1");
            yield return t.tap("Rally/5");
            yield return t.tap("Safety/45");
            yield return t.AtPoint((operationsMap.center+Vector2.right*96)*hud.U);
            t.check(briefing.marker%w.n>90 && briefing.force.SequenceEqual(new[]{2,6}) &&
                briefing.rally==5 && briefing.retreat==45,"Choose named troops, custom target, rally limit and health policy");
            yield return t.tap("Terrain");
            yield return t.AtPoint(Spot(primary.Home));
            t.check(sheet==Sheet.FieldOrders && Field.Distance2(briefing.marker,primary.Home)<=2,
                "Field pick can place the objective via the minimap");
            yield return t.tap("Point/1");
            yield return t.tap("Dispatch");
            t.check(!Modal && !living.FieldPause && primary.Leading(12)?.task==Mission.Patrol &&
                living.Selection.Count==3,"Confirm a custom company and resume direct play");
            yield return t.tap("Line/2");
            yield return t.Press(Key.H);
            t.check(primary.Serving(6)==null && primary.Serving(2)?.leader==12,
                "Hold on the bows releases the assigned archer without disbanding the patrol");
            yield return t.tap("Orders");
            yield return t.tap("Dismiss");
            t.check(!Modal && primary.orders.Count==0 && primary.Find(12).hold,"Recall detaches the rest of the patrol");
            for(int i=0;i<8;i++)
            {
                yield return t.tap("Orders");
                yield return t.tap("Mission/"+i);
                if((Mission)i==Mission.Escort)
                {
                    yield return t.tap("Ward");
                    yield return t.tap("Advisers");
                    yield return FieldFrames(t,"Escort");
                }
                yield return t.tap("Dispatch");
                if(confirmation=="Loyalty")yield return t.tap("Dispatch");
                var order=primary.Leading(12);
                t.check(!Modal && order?.task==(Mission)i && order.force.Count==((Mission)i==Mission.Escort?10:11),
                    "Council dispatch through the UI   ·   "+(Mission)i);
                yield return t.Press(Key.O);
                yield return t.tap("Dismiss");
            }
            yield return t.tap("Line/0");
            yield return t.AtPoint(Spot(Field.Center),true);
            t.check(Field.Own.units.All(f=>f.Goal?.action==FieldAction.Move) &&
                Field.Own.units.Select(f=>f.Goal.cell).Distinct().Count()==12,"Right-click minimap assigns twelve formation slots");
            yield return t.KeyDown(Key.LeftShift);
            yield return t.AtPoint(Spot(Field.Opponent.Home),true);
            yield return t.KeyDown();
            t.check(primary.units.All(f=>f.orders.Count==2),"Shift right-click appends one waypoint per member");
            yield return t.Press(Key.H);
            t.check(Field.Own.units.All(f=>f.hold && f.Goal==null),"Hold cancels the march for all twelve");
            yield return t.Press(Key.A);
            yield return t.AtPoint(Spot(Field.Opponent.Home));
            t.check(Field.Own.units.All(f=>f.Goal?.action==FieldAction.AttackMove),"A plus minimap click advances under arms");
            t.advance(()=>Field.ticks>=54,60);
            yield return t.tap("Home");
            focus=w.Pos(Field.Own.Find(6).Cell);
            yield return FieldFrames(t,"March",false);
            t.check(residents.Values.Any(v=>v.actor.Action is ActionPose.Walk or ActionPose.Run),"Formation is in motion");
            t.advance(()=>Field.flying.Count>0,1100);
            var shot=Field.flying[0];
            follow=false;
            focus=w.Pos(shot.to);
            yield return FieldFrames(t,"Contact",false);
            t.check(opposing.Values.Any(v=>v.body.gameObject.activeSelf) &&
                Field.Opponent.units.All(f=>!opposing[f.id].visible || Field.Own.Sees(f.Cell)),
                "Enemy figures appear only inside shared sight");
            t.check(residents.Values.Concat(opposing.Values).Any(v=>v.visible && v.actor.Action==ActionPose.Engage),
                "Windup and release use the combat animation");
            yield return t.tap("Menu");
            yield return FieldFrames(t,"BattleMenu");
            yield return t.tap("Save");
            string saved=Field.Snapshot();
            t.check(File.ReadAllText(living.FieldSlot)==saved && !File.Exists(living.testSlot),"Missile snapshot has a separate file");
            yield return t.tap("Close");
            int end=Field.ticks+90;
            t.advance(()=>Field.ticks>=end || Field.Finished,100);
            string future=Field.Snapshot();
            yield return t.tap("Menu");
            yield return t.tap("Load");
            yield return t.tap("Load");
            t.check(Field.Snapshot()==saved,"Battle save round trip at the release tick");
            t.advance(()=>Field.ticks>=end || Field.Finished,100);
            t.check(Field.Snapshot()==future,"Ninety more ticks preserve exact damage, XP and location");
            var line=Field.Own.units.First(f=>f.Alive);
            focus=w.Pos(line.Cell);
            yield return FieldFrames(t,"Skirmish",false);
            var target=Field.Opponent.units.First(f=>f.Alive && Field.Own.Sees(f.Cell));
            focus=w.Pos(target.Cell);
            yield return t.draw(4);
            yield return t.tap("Line/0");
            var view=opposing[target.id];
            var pixel=ProjectField(view.body.position+Vector3.up*(view.height*view.body.localScale.x*.48f));
            var clicked=PickField(pixel,false);
            yield return t.AtPoint(pixel*hud.U,true);
            t.check(clicked!=null && Field.Own.units.Where(f=>f.Alive).All(f=>f.Goal?.action==FieldAction.Attack &&
                f.Goal.target==clicked.Key),"Right-click a rendered opponent to focus a real attack");
            focus=w.Pos(Field.Center);
            yield return MeasureBattle(t);
            yield return FieldFrames(t,"Clash",false);

            // Fresh matches via the same menu and the same minimap as a player.
            IEnumerator Restart()
            {
                yield return t.tap("Menu");
                yield return t.tap("Reset");
                yield return t.tap("Reset");
                yield return t.draw(3);
                t.check(!Modal && Field.ticks==0 && Field.Own.Survivors==12 && Field.Opponent.Survivors==12 &&
                    Field.crown.control+Field.grove.control==0 && living.Selection.Count==12,"Restart only the field exercise");
            }
            yield return Restart();
            yield return t.tap("Orders");
            yield return t.tap("Dispatch");
            yield return t.tap("Dispatch");
            t.advance(()=>Field.ticks>=85,90);
            yield return t.tap("Center");
            yield return t.tap("Menu");
            yield return t.tap("Save");
            string formation=Field.Snapshot();
            yield return t.tap("Load");
            yield return t.tap("Load");
            t.check(Field.Snapshot()==formation && Field.Own.orders.Count==1 && Field.Opponent.orders.Count==1,
                "Both autonomous companies and all tactical decisions survive a save and reload");
            yield return t.tap("Center");
            t.advance(()=>Field.ticks>=230,160);
            yield return FieldFrames(t,"Delegation",false);
            t.advance(()=>Field.Own.regrouped>0 || Field.Finished,5000);
            yield return t.draw(3);
            t.check(Field.Own.regrouped>0 && !Field.Own.Find(12).Alive && Field.Own.orders.Count==0 &&
                Field.Own.alertUntil>Field.ticks,"The fall of the officer releases the company with a visible regrouping order");
            yield return FieldFrames(t,"Regroup",false);
            yield return Restart();
            yield return t.tap("Center");
            t.advance(()=>Field.Finished,3000);
            yield return t.draw(3);
            t.check(sheet==Sheet.FieldResults && !Field.Won && Field.Opponent.control==Crossing.WinTicks &&
                Field.Own.Survivors==12 && Field.Opponent.Survivors==12 && living.Rate==0,
                "Defeat after exactly 180 uncontested seconds without casualties");
            yield return FieldFrames(t,"Defeat");
            yield return Restart();
            yield return t.tap("Center");
            yield return t.Press(Key.A);
            yield return t.AtPoint(Spot(east?Field.Center:Field.Opponent.Home));
            t.advance(()=>Field.ticks>=(east?100:450),460);
            yield return t.draw(3);
            yield return t.tap("Line/0");
            yield return t.Press(Key.A);
            yield return t.AtPoint(Spot(Field.Center));
            t.advance(()=>Field.Finished,5200);
            yield return t.draw(3);
            t.check(Field.Won && sheet==Sheet.FieldResults && Field.Opponent.Survivors==0 &&
                Field.Own.units.Sum(f=>f.kills)==12 && Field.Opponent.kit.All(k=>k.lostWith!=0),
                "Victory by elimination after a second advance on the keep at tick "+Field.ticks);
            yield return FieldFrames(t,"Victory");
            yield return t.tap("Save");
            t.check(Crossing.Restore(w,File.ReadAllText(living.FieldSlot)).Snapshot()==Field.Snapshot(),
                "Final statistics and casualty records can be read back exactly");
            yield return t.tap("ReturnTown");
            yield return t.draw(5);
            t.check(Field==null && town==Village && town.Snapshot()==snapshot &&
                (focus-original).sqrMagnitude<.01f,"Return to the same untouched settlement and camera");
            yield return t.tap("Menu");
            yield return t.tap("LoadBattle");
            yield return t.draw(4);
            t.check(sheet==Sheet.FieldResults && Field.Won && Field.ticks>0 &&
                Field.Snapshot()==File.ReadAllText(living.FieldSlot),
                "Load the finished match from the settlement menu without replaying any awards");
            var previous=Field.player;
            yield return t.tap("Menu");
            yield return t.tap("SwitchSide");
            t.check(Field.Finished && Field.player==previous,"One tap cannot discard a match");
            yield return t.tap("SwitchSide");
            yield return t.draw(4);
            t.check(Field.player!=previous && Field.ticks==0 && !Modal && living.Selection.Count==12,
                "Switch banks from the battle menu");
            yield return t.Press(Key.P);
            yield return t.tap("Speed/4");
            for(int i=0;i<120 && Field.ticks==0;i++)yield return t.draw(1);
            t.check(Field.ticks>0 && living.Rate==4,"P and the four-times button run the field across live frames");
            yield return t.Press(Key.O);
            int waiting=Field.ticks;
            yield return t.draw(6);
            t.check(Field.ticks==waiting && sheet==Sheet.FieldOrders && living.Rate==0,
                "The council pauses a running game");
            yield return t.Press(Key.Escape);
            t.check(living.Rate==4 && !Modal,"Closing the council restores the preceding speed");
            yield return t.Press(Key.P);
            yield return t.tap("Menu");
            yield return t.tap("ReturnTown");
            yield return t.tap("ReturnTown");
            t.check(Field==null && town==Village && living.Rate==0 && Village.Snapshot()==snapshot,
                "An unfinished exercise can return to the original paused town");
            t.check(layoutErrors=="",("All field layouts pass "+layoutErrors).TrimEnd());
        }
    }
}
#endif
