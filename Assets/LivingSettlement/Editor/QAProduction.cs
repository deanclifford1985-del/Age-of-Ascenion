using System;
using System.Linq;
using System.Collections.Generic;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void Production()
        {
            foreach(bool east in new[]{false,true})
            {
                var s=Settlement.Start(Crownmere(),east:east,settings:new PlaytestSettings{stoneYield=15,goldYield=13});
                Assign(s,1,Job.Miner);
                Assign(s,2,Job.Harvester);
                Check(!s.Issue(3,CivilianOrder.AssignRole,Job.Fisher) && !s.Prefer(2,Mining.Gold) &&
                    s.Prefer(1,Mining.Stone),"Only miners set priorities. Fishing uses Harvester");
                Run(s,20);
                var miner=s.Find(1);
                Check(miner.blocked.Contains("No known stone") && s.Find(2).work is Work.Approach or Work.Harvesting &&
                    miner.bio.xp==0 && s.Find(2).bio.xp==0,Bank(east)+" miner waits while Harvester starts work, no credit before delivery");
                Assign(s,5,Job.Scout);
                int stone=s.Map.Site(s.Map.sites.First(a=>a.k=="Stone" && a.x>80==east));
                int mission=s.Mark(SurveyGoal.Visit,stone,5);
                Until(s,()=>s.Order(mission)==null);
                Assign(s,5,Job.Idle);
                Until(s,()=>miner.load>0);
                int load=miner.load;
                Check(miner.cargo==Goods.Stone && s.stone==0 && miner.bio.xp==0 && s.Node(stone).remaining==15-load &&
                    s.Prefer(1,Mining.Gold),"One physical stone batch debited. Changing priority keeps the cargo");
                Assign(s,1,Job.Harvester);
                s=Settlement.Restore(s.Map,s.DiskSnapshot());
                miner=s.Find(1);
                Until(s,()=>miner.load==0);
                Check(s.stone==load && miner.priority==Mining.Gold && miner.bio.training[(int)Job.Miner]==2*load &&
                    miner.bio.FoodCredit==0 && !s.Deposit(miner),"Miner credit survives a change to Harvester and reload");
                Assign(s,1,Job.Miner);
                int ore=s.Map.Site(s.Map.sites.Where(a=>a.k=="Gold").OrderBy(a=>s.Taxicab(s.Home,s.Map.Site(a))).First());
                // Fixed visible corridor isolates the mining economy from encounter choices.
                s.Illuminate(ore,1+s.Taxicab(s.Home,ore),true);
                int treasury=s.gold;
                Until(s,()=>miner.load>0,3000);
                Check(miner.cargo==Goods.Gold && s.gold==treasury && s.Prefer(1,Mining.Auto),
                    "Gold priority selects gold. The treasury waits for physical delivery");
                Until(s,()=>s.goldDelivered>=13 && s.stone>=15,6000);
                Check(s.stone==15 && s.gold==treasury+13 && miner.lifetimeStone==15 && miner.lifetimeGold==13 &&
                    miner.bio.training[(int)Job.Miner]==56 && !s.Deposit(miner) && s.Node(stone).complete,
                    "Auto finishes both finite deposits, exactly once");
                s.Validate();
                log.Add($"MEASURE {Bank(east)} stone {s.stone}, gold {s.goldDelivered}, mining XP {miner.bio.xp}, deliveries {miner.trips}");
            }
        }
    }
}
