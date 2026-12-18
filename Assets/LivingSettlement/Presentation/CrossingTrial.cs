#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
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
            yield return t.AtPoint(Spot(Field.Center),true);
            t.check(Field.Own.units.All(f=>f.Goal?.action==FieldAction.Move) &&
                Field.Own.units.Select(f=>f.Goal.cell).Distinct().Count()==12,"Right-click minimap assigns twelve formation slots");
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
            yield return t.tap("Menu");
            yield return t.tap("ReturnTown");
            yield return t.tap("ReturnTown");
            t.check(Field==null && town==Village && town.Snapshot()==snapshot &&
                (focus-original).sqrMagnitude<.01f,"Return to the same untouched settlement and camera");
            t.check(layoutErrors=="","All field layouts pass "+layoutErrors);
        }
    }
}
#endif
