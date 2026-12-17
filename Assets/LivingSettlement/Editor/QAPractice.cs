using System;
using System.IO;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void PracticeChecks()
        {
            var s=Settlement.Start(Crownmere());
            var p=s.Find(1);
            var b=p.bio;
            var seed=b.Attributes();
            int bags=s.CapacityFor(p,Goods.Wood);
            Run(s,3000);
            Check(b.practiceUnits.All(value=>value==0) && b.xp==0,"Idle time grants no practice");
            var next=new Career();
            for(int score=0;score<100;score++)
            {
                int ms=next.NextWork(Job.Miner);
                if(ms<=0 || next.Skill(Job.Miner)!=score)throw new Exception("Next point "+score);
                next.Contribute(Job.Miner,1,s.council,ms-1);
                if(next.Skill(Job.Miner)!=score || next.NextWork(Job.Miner)!=1)throw new Exception("Early point");
                next.Contribute(Job.Miner,1,s.council,1);
            }
            Check(next.NextWork(Job.Miner)==0 && next.Skill(Job.Miner)==100,"All 100 next-point estimates agree with rounded effort");
            var work=new[]{Job.Lumber,Job.Miner,Job.Builder,Job.Gatherer,Job.Farmer,Job.Fisher,Job.Hunter};
            foreach(Job job in work)
            {
                var fresh=Settlement.Start(Crownmere());
                var current=fresh.Find(1).bio;
                int elapsed=0,xp=0;
                foreach(var mark in new[]{(60,15),(180,35),(300,54),(600,84),(900,100)})
                {
                    int seconds=mark.Item1-elapsed;
                    int quantity=job==Job.Builder?60:16;
                    current.Contribute(job,quantity,fresh.council,seconds*1000);
                    elapsed+=seconds;
                    xp+=quantity;
                    if(!current.Attributes().SequenceEqual(seed) || current.xp!=xp ||
                        current.Skill(job)!=mark.Item2 || current.Transferable(job)!=mark.Item2 ||
                        Career.FoodMethod(job) && (current.Skill(Job.Harvester)!=mark.Item2 ||
                            current.practiceUnits[(int)Job.Harvester]!=3*current.practiceUnits[(int)job] ||
                            current.MethodCredit(job)!=xp || current.FoodCredit!=xp))
                        throw new Exception("Curve or receipt "+job+" after "+elapsed);
                    fresh=Settlement.Restore(fresh.Map,fresh.DiskSnapshot());
                    current=fresh.Find(1).bio;
                }
                Check(current.Level>0 && current.ValidEffort() && current.Transferable(Job.Harvester)==0 &&
                    current.militaryXP==0 && !current.CanPromote && current.Skill(Job.Melee)==0 &&
                    fresh.CapacityFor(fresh.Find(1),Goods.Wood)==bags,job+" five measured effort checkpoints, no civilian stat or military gain");
            }
            int carry=0;
            foreach(var method in Career.Methods)
            {
                int ms=60000+carry++;
                b.Contribute(method,1,s.council,ms);
            }
            Check(b.FoodCredit==4 && b.PracticeMs(Job.Harvester)==240006 &&
                b.practiceUnits.Sum()==4*240006 && Career.Methods.All(m=>b.MethodPractice(m)==15 && b.MethodCredit(m)==1),
                "Mixed catches conserve the single practice budget down to one millisecond");
            for(int j=0;j<3600;j++)b.Survey(1,s.council);
            Check(b.Skill(Job.Scout)==15 && b.PracticeMs(Job.Scout)==60000 && b.xp==304 &&
                b.Attributes().SequenceEqual(seed),"Survey fragments pay for 3600 new tiles and no Leadership");
            int oldXP=b.xp;
            b.Contribute(Job.Miner,80,s.council,240000);
            b.Contribute(Job.Lumber,80,s.council,30000);
            Check(b.xp==oldXP+160 && b.Skill(Job.Miner)>b.Skill(Job.Lumber) &&
                b.Attributes().SequenceEqual(seed) && s.CapacityFor(p,Goods.Wood)==bags,
                "Equal character XP can represent different verified work with fixed carrying capacity");
            var before=s.Snapshot();
            b.Contribute(Job.Harvester,99,s.council,240000);
            b.Contribute(Job.Melee,99,s.council,240000);
            b.Contribute(Job.Idle,99,s.council,240000);
            b.Survey(-1,s.council);
            Check(before==s.Snapshot(),"Reject civilian credit for unsourced food, military, Idle or negative exploration");

            // Former quarter method, full historical method and current total
            // use the same XP receipt but have distinct pre-migration baselines.
            var old=Settlement.Start(Crownmere());
            b=old.Find(1).bio;
            b.Contribute(Job.Gatherer,320,old.council);
            b.Contribute(Job.Lumber,240,old.council);
            b.strength=84;
            old.careerSchema=0;
            s=Settlement.Restore(old.Map,old.Snapshot());
            b=s.Find(1).bio;
            Check(b.Skill(Job.Gatherer)==10 && b.Skill(Job.Harvester)==30 && b.MethodPractice(Job.Gatherer)==40 &&
                b.Skill(Job.Lumber)==30 && b.Transferable(Job.Lumber)==0 && b.Transferable(Job.Gatherer)==0 &&
                b.civilianBase.SequenceEqual(b.Attributes()) && b.strength==84,
                "Legacy strengths and scores are retained, no retroactive inheritance");
            b.Contribute(Job.Gatherer,16,s.council,60000);
            b.Contribute(Job.Lumber,16,s.council,60000);
            Check(b.Transferable(Job.Gatherer)==b.MethodPractice(Job.Gatherer)-40 && b.Transferable(Job.Gatherer)>0 &&
                b.Transferable(Job.Lumber)==b.Skill(Job.Lumber)-30 && b.Transferable(Job.Lumber)>0 &&
                b.strength==84 && b.xp==592,"Only subsequent civilian gains transfer");
            Check(s.Snapshot()==Settlement.Restore(s.Map,s.DiskSnapshot()).Snapshot(),"New practice snapshot is idempotent");
            void Reject(Action<Settlement> tamper)
            {
                var damaged=Settlement.Restore(s.Map,s.Snapshot());
                tamper(damaged);
                try{Settlement.Restore(s.Map,damaged.Snapshot());}catch(InvalidDataException){return;}
                throw new Exception("Invalid proficiency migration was accepted");
            }
            Reject(sample=>sample.Find(1).bio.practiceUnits[(int)Job.Fisher]++);
            Reject(sample=>sample.careerSchema=0);
            Reject(sample=>sample.careerSchema=99);
            Reject(sample=>sample.Find(2).bio.priorSkill[(int)Job.Miner]=100);
            Check(true,"Malformed ledgers, repeated migration and unearned baselines rejected");
        }
    }
}
