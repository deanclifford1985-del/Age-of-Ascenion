using System;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void CrossingChecks()
        {
            var m=Crownmere();
            var split=Exercise(m);
            var west=split.crown.Find(1);
            var east=split.grove.Find(1);
            Stage(split,west,75,80);
            AdvanceField(split,930);
            Stage(split,west,72,80);
            AdvanceField(split,50);
            Check(split.crown.control==930 && !split.crown.present && !split.Finished,
                "An empty circle stops both clocks without erasing earlier time");
            Stage(split,east,85,80);
            AdvanceField(split,600);
            Stage(split,west,75,80);
            AdvanceField(split,300);
            Check(split.Contested && split.crown.control==930 && split.grove.control==600 &&
                !split.Finished,"Both sides keep their cumulative scores during a contest");
            Stage(split,east,88,80);
            AdvanceField(split,869);
            Check(!split.Finished && split.crown.control==1799,"179.9 seconds is still in play");
            var resume=Crossing.Restore(m,split.Snapshot());
            AdvanceField(resume,100);
            Check(resume.Won && resume.crown.control==1800 && resume.grove.control==600 &&
                resume.ticks==split.ticks+1 && resume.Direct(resume.crown,Whole,FieldAction.Move,west.Cell)==0,
                "Exactly 180 seconds wins. Ended battles reject movement and stop the clock");
            foreach(var player in new[]{Nation.Crown,Nation.Grove})
            {
                foreach(var test in new[]{"Bank","Capture","Assault","Defend","Advance","Pass","Flank","Counter"})
                {
                    var b=Crossing.Begin(m,player);
                    var own=b.Own;
                    var other=b.Opponent;
                    string label=player+" "+test;
                    if(test is "Capture" or "Assault" or "Defend")
                    {
                        var mission=test=="Defend"?Mission.Defend:test=="Assault"?Mission.Assault:Mission.Capture;
                        var where=mission==Mission.Defend?m.ID(80-6*own.Sign,80):mission==Mission.Capture?b.Center:other.Home;
                        var ids=b.Recommend(own,12,mission,where);
                        Check(b.Deploy(own,b.Propose(own,12,mission,where,ids,3,30),true),
                            label+" places a full company under its commander");
                    }
                    if(test is "Advance" or "Pass" or "Flank" or "Counter")
                    {
                        int target=test switch {
                            "Pass"=>m.ID(80+7*own.Sign,80),
                            "Flank"=>player==Nation.Crown?m.ID(78,76):m.ID(86,76),
                            "Counter" when player==Nation.Crown=>other.Home,
                            _=>b.Center
                        };
                        b.Direct(own,Whole,FieldAction.AttackMove,target);
                    }
                    AdvanceField(b,1);
                    Check(other.dispatches==1 && other.Leading(12).force.Count==11 &&
                        !own.Sees(other.Find(1).Cell) && !other.Sees(own.Find(1).Cell),
                        label+" opposing force mobilises from a public objective without enemy sight");
                    int checkpoint=test=="Counter"?(player==Nation.Crown?450:100):240;
                    AdvanceField(b,checkpoint-1);
                    var copy=Crossing.Restore(m,b.Snapshot());
                    if(test=="Counter")
                    {
                        b.Direct(own,Whole,FieldAction.AttackMove,b.Center);
                        copy.Direct(copy.Own,Whole,FieldAction.AttackMove,copy.Center);
                    }
                    AdvanceField(b,4800);
                    AdvanceField(copy,4800);
                    string Line(FieldCompany s)=>s.Survivors+"/"+s.control+"/"+s.units.Sum(f=>f.kills)+"/"+
                        s.units.Sum(f=>f.damage)+"/"+s.units.Sum(f=>f.FieldXP)+"/"+s.regrouped+"/"+s.reacted;
                    log.Add($"MEASURE crossing {label} {b.ticks} {b.victor} {Line(b.crown)} {Line(b.grove)} {b.ending}");
                    Check(b.Finished && b.ticks<=4800 && b.victor!=3 &&
                        (b.ending=="Elimination"?Math.Min(own.Survivors,other.Survivors)==0:
                            Math.Max(own.control,other.control)==1800),
                        label+" reaches a valid result in under eight minutes");
                    if(test=="Bank")Check(!b.Won && own.Survivors==12 && other.control==1800,
                        label+" an uncontested opponent can take the objective");
                    if(test is "Counter" or "Flank")Check(b.Won && other.Survivors==0,
                        label+" a human player can defeat the autonomous force through ordinary commands");
                    var result=b.Snapshot();
                    Check(result==copy.Snapshot() && result==Crossing.Restore(m,result).Snapshot() &&
                        own.kit.Count(k=>k.lostWith>0)==(12-own.Survivors)*2 &&
                        other.kit.Count(k=>k.lostWith>0)==(12-other.Survivors)*2,
                        label+" end-to-end save replay, casualties and equipment reconcile");
                }
            }
        }
    }
}
