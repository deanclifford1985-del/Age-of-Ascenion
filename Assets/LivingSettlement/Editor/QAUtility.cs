using System;
using System.IO;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void PopulationChecks()
        {
            log.Add("MEASURE "+PopulationTrial.Header);
            foreach(int n in new[]{50,100,250,500})
            {
                var test=new PopulationTrial(Crownmere(),n);
                test.Start();
                for(int i=0;i<PopulationTrial.Samples;i++)test.Sample();
                log.Add("MEASURE lag "+n+" "+test.SlowParts);
                log.Add("MEASURE "+test.Finish());
                Check(test.game.Population==n && test.game.people.All(p=>p.plans>0),n+" evaluated residents with deterministic replay");
            }
        }

        static void UtilityChecks()
        {
            var rules=new PlaytestSettings();
            var map=Crownmere();
            var s=Settlement.Start(map,settings:rules);
            var p=s.Find(1);
            rules.decisions.traits[0]=0;
            Check(s.Influence(p,Disposition.Courageous)==4 && p.trait==Settlement.Temperament(1),
                "Stable personality and private match tuning");
            bool refused=false;
            try{new DecisionTuning{traits=new int[2]}.CheckedCopy();}catch(InvalidDataException){refused=true;}
            Check(refused,"Incomplete trait table rejected");
            var target=s.jobs.First(t=>t.type==SiteType.Tree);
            var baseBid=s.Evaluate(p,target,p.cell,8,12,12,0);
            p.lastChoice=target.id+1;
            var same=s.Evaluate(p,target,p.cell,8,12,12,0);
            var rival=s.Evaluate(p,new Ticket{id=target.id+1,type=SiteType.Tree},p.cell,8,11.8f,11.8f,0);
            Check(same.score>rival.score && rival.score>baseBid.score,"Small gain cannot displace current work");
            p.lastChoice=0;
            p.nearbyUntil=s.ticks+100;
            var close=s.Evaluate(p,target,p.cell,8,12,12,0);
            Check(close.score>baseBid.score && close.near==26,"Nearby work receives temporary preference");
            p.nearbyUntil=0;
            var food=s.jobs.First(t=>t.type==SiteType.Berries);
            int old=s.food;
            var surplus=s.Evaluate(p,food,p.cell,8,10,10,0);
            s.food=0;
            var hunger=s.Evaluate(p,food,p.cell,8,10,10,0);
            s.food=old;
            Check(hunger.score>surplus.score && hunger.boost>0,"Fast food deliveries matter more during shortage");
            p.trait=Disposition.Industrious;
            var keen=s.Evaluate(p,target,p.cell,8,12,12,0);
            Check(keen.score>baseBid.score && keen.millis==baseBid.millis,"Personality changes utility without changing real work time");
            log.Add($"MEASURE neutral {baseBid.score} industrious {keen.score} same source {same.score} nearby {close.score} food {surplus.score} hungry {hunger.score}");
            foreach(bool east in new[]{false,true})
            {
                s=Settlement.Start(map,east:east);
                p=s.Find(1);
                var before=Write(p.bio.Attributes());
                Check(s.Issue(1,CivilianOrder.AssignRole,Job.Lumber),"Assign an autonomous woodcutter");
                s.Tick();
                Check(p.choiceScore>0 && p.choicesSeen==p.evaluated && p.lastChoice==p.ticket+1 && p.reconsiderAt>s.ticks,
                    "A scored job is reserved with a decision cooldown");
                string prior=s.Snapshot();
                var thought=s.CurrentThought(p);
                Check(s.Snapshot()==prior && thought.reason.Contains("score") && thought.next.Contains(s.stores[p.store].Name),
                    "Current Thought reports the real decision without changing it");
                int plans=p.plans;
                Until(s,()=>p.load>0);
                Check(p.plans<=plans+1 && s.CurrentThought(p).next.Contains(p.cargo.ToString()),"No switching during labor and deposit remains the next action");
                var clone=Settlement.Restore(map,s.DiskSnapshot());
                Run(s,650);Run(clone,650);
                Check(p.trips>1 && s.Snapshot()==clone.Snapshot() && before==Write(p.bio.Attributes()),
                    "Earned practice preserves attributes and decision replay");
                s.SetControl(1,Autonomy.Hold);
                int freeze=p.cell;
                Run(s,180);
                Check(p.cell==freeze && s.CurrentThought(p).reason.Contains("held"),"Hold outranks every routine score");
                s=Settlement.Start(map,east:east);
                p=s.Find(1);
                s.Issue(1,CivilianOrder.AssignRole,Job.Builder);
                var large=SiteAt(s,Facility.Cottage);
                var small=SiteAt(s,Facility.LumberShed);
                s.wood=s.woodDelivered=s.Find(2).lifetimeWood=100;
                s.Tick();
                Check(p.ticket==small.id && p.choicesSeen==2 && large.paid==0 && small.paid==s.Price(small.facility),
                    "Builder compares remaining work and reserves just the winning project");
            }
        }
    }
}
