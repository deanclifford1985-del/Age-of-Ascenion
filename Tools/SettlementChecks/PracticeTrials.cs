using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Ascension.Settlers;

// Replay the same verified work receipts under the historical and current
// accounting. Productive time is the nominal labor in those receipts. It
// excludes travel, waiting, elapsed time and the rate multiplier.
static class PracticeTrials
{
#if HISTORICAL
    public static void Main(string[] args)=>Measure(args[0]);
#endif
    public static void Measure(string path)
    {
        var table=new List<string>{"trade,attributes,productiveMinutes,amount,characterXP,practiced,harvesting,effective,ratePerThousand,carry,baseAttributeGain"};
        foreach(int attributes in new[]{20,50,80})
        foreach(var (job,label,seconds) in new[]{
            (Job.Lumber,"Chopping",6),(Job.Miner,"MiningStone",18),(Job.Miner,"MiningGold",24),
            (Job.Gatherer,"Gathering",6),(Job.Farmer,"Farming",6),(Job.Hunter,"Hunting",9),
            (Job.Fisher,"Fishing",8),(Job.Builder,"Building",12),(Job.Scout,"Scouting",1)})
        {
            var c=new Career{job=Career.FoodMethod(job)?Job.Harvester:job};
            var council=new Council();
            var r=new WorkTuning();
            c.strength=c.intelligence=c.agility=c.constitution=c.wisdom=c.dexterity=c.leadership=attributes;
            int total=0;
            foreach(int minute in new[]{1,3,5,10,15})
            {
                bool building=job==Job.Builder,scout=job==Job.Scout;
                int batch=building?1:scout?60:8;
                // Whole receipts only. No fractional stone, wood, fish or gold.
                int target=(int)Math.Round(minute*60.0*batch/seconds,MidpointRounding.AwayFromZero);
                while(total<target)
                {
                    int amount=Math.Min(batch,target-total);
                    total+=amount;
                    if(scout){c.Survey(amount,council);continue;}
                    int xp=building?60:amount*2;
#if HISTORICAL
                    c.Contribute(job,xp,council);
#else
                    c.Contribute(job,xp,council,seconds*1000*amount/batch);
#endif
                }
                var delta=c.strength+c.intelligence+c.agility+c.constitution+c.wisdom+c.dexterity+c.leadership-attributes*7;
                int skill=Career.FoodMethod(job)?c.MethodPractice(job):c.Skill(job);
                table.Add($"{label},{attributes},{minute},{total},{c.xp},{skill},{c.Skill(Job.Harvester)},{r.TaskScore(c,job)},{r.Rate(c,job)},{r.Capacity(c,Goods.Wood)},{delta}");
#if !HISTORICAL
                int goal=minute switch{1=>10,3=>25,5=>45,10=>75,_=>95};
                if(delta!=0 || skill<goal || skill>Math.Min(100,goal+(minute==1?5:10)) ||
                    r.Capacity(c,Goods.Wood)!=3+attributes/10)
                    throw new Exception("Practice band, fixed attributes or load "+table.Last());
#endif
            }
        }
        File.WriteAllLines(path,table);
        Console.WriteLine($"PASS  {table.Count-1} practice measurements, 9 kinds of work, 3 aptitudes and 5 milestones");
    }
}
