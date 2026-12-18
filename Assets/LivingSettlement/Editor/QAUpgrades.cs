using System;
using System.Linq;
using System.IO;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void Upgrades()
        {
            var wagon=Settlement.Start(Crownmere(),wagon:true);
            Check(wagon.SettlementLevel==0 && !wagon.StartUpgrade() && wagon.projects.Count==0,
                "Wagon cannot upgrade");
            foreach(bool east in new[]{false,true})
            {
                int d=east?-1:1;
                string bank=Bank(east);
                var map=Crownmere();
                var s=Settlement.Start(map,east?Nation.Grove:Nation.Crown,east,
                    settings:new PlaytestSettings {openingFood=1000});
                s.otherGold=s.gold=80;
                s.Illuminate(s.Home,19,true);
                var home=s.Home;
                var door=s.HomeDoor;
                Check(s.SettlementLevel==1 && s.HomeTier==1 && s.DistinctWorks==0 &&
                    !s.StartUpgrade() && !s.Place(s.Home+6*d,out _,type:Facility.Keep) &&
                    s.UpgradeName==(east?"Heartwood Sanctuary":"Keep") && s.Price(Facility.Keep)==360 &&
                    s.BaseBuildSeconds(Facility.Keep)==100 && s.projects.Count==0,
                    bank+" original camp, independent level, no second hub");
                Assign(s,4,Job.Builder);
                Assign(s,1,Job.Lumber);
                Assign(s,2,Job.Lumber);
                var shed=Construct(s,Facility.LumberShed,s.Home+8*d);
                s.CancelProject(shed.id);
                var other=Construct(s,Facility.LumberShed,s.Home+8*d);
                Check(s.SettlementLevel==1 && s.DistinctWorks==1 && !s.StartUpgrade(),
                    "Rebuilding one type cannot advance a level");
                var house=Construct(s,Facility.Cottage,s.Home-5*d);
                Check(s.SettlementLevel==2 && s.DistinctWorks==1 && !s.StartUpgrade(),
                    "First Cottage plus repeated sheds is level 2");
                var watch=Construct(s,Facility.Watchtower,s.Home+7*d);
                Check(s.SettlementLevel==3 && s.HomeTier==1 && s.DistinctWorks==2 && s.Quote.priceGold==0 && s.Quote.priceFood==25,
                    "Cottage plus tower plus shed unlocks the upgrade without applying the discount");
                Check(s.CancelProject(watch.id) && s.CancelProject(other.id) && s.CancelProject(house.id) &&
                    s.SettlementLevel==3 && s.Capacity==8 && s.DistinctWorks==2,
                    "Demolition removes current benefits but preserves settlement level");
                s=Settlement.Restore(map,s.DiskSnapshot());
                Check(s.SettlementLevel==3 && s.DistinctWorks==2 && s.HomeTier==1 &&
                    s.UpgradeLock.Contains("wood") && !s.StartUpgrade() && s.heldWood==0,
                    "Legacy completion receipts restore milestones, no upgrade before affordability");
                Construct(s,Facility.Cottage,s.Home-5*d);
                Until(s,()=>s.wood>=360 && s.ticks>=3000,15000);
                var blocked=Settlement.Restore(map,s.DiskSnapshot());
                blocked.obstacles[door]=true;
                Check(!blocked.StartUpgrade() && blocked.UpgradeSite==null && blocked.heldWood==0,
                    "Inaccessible upgrade rejects before payment");
                int budget=s.wood,stock=s.spentWood;
                var store=s.stores[0];
                int buildings=s.stores.Count;
                bool[] mask=s.obstacles.ToArray();
                Check(s.StartUpgrade() && !s.StartUpgrade() && s.heldWood==360 && s.wood==budget-360 &&
                    s.UpgradeSite.access!=door && store==s.stores[0] && s.stores.Count==buildings &&
                    s.obstacles.SequenceEqual(mask) && s.KnownWalkable(door),
                    "One reservation and a separate reachable workplace, no expanded footprint");
                int receipt=s.UpgradeSite.id;
                Until(s,()=>s.UpgradeSite.progress>50);
                int accrued=s.UpgradeSite.progress;
                Assign(s,4,Job.Idle);
                var earnings=s.woodDelivered;
                Run(s,1200);
                Check(s.UpgradeSite.progress==accrued && !s.UpgradeSite.complete &&
                    s.woodDelivered>earnings && s.HomeTier==1 && store.active && s.UpgradeSite.owner==0,
                    "No timer completion while Builder is absent, loaded trips continue");
                s=Settlement.Restore(map,s.DiskSnapshot());
                int before=s.wood;
                Check(s.UpgradeSite.progress==accrued && s.CancelProject(receipt) && !s.CancelProject(receipt) &&
                    s.UpgradeSite==null && s.wood==before+360 && s.heldWood==0 && s.spentWood==stock &&
                    s.obstacles.SequenceEqual(mask) && !s.StartUpgrade() && s.UpgradeLock.Contains("Builder"),
                    "Cancelled upgrade refunds once and cannot remove the original camp");
                Assign(s,5,Job.Builder);
                Check(s.StartUpgrade() && s.UpgradeSite.id!=receipt && !s.CancelProject(receipt),
                    "Assigning a Builder permits a new upgrade");
                Until(s,()=>s.UpgradeSite.progress>=300);
                int saved=s.UpgradeSite.progress;
                Assign(s,4,Job.Builder);
                s=Settlement.Restore(map,s.DiskSnapshot());
                Check(s.UpgradeSite.progress==saved && s.UpgradeSite.owner==5 && s.stores[0].active &&
                    s.UpgradeSite.access==s.Find(5).cell && s.heldWood==360,"Physical labor persists");
                Until(s,()=>s.UpgradeSite.progress>=940);
                // Leave the food nodes untouched until now to isolate delivery
                // across the tier transition from early resource exhaustion.
                Assign(s,3,Job.Harvester);
                Check(s.Recruit(),"Begin a full-price admission before upgrading");
                int candidate=s.order.key;
                store=s.stores[0];
                int food=s.foodDelivered;
                earnings=s.woodDelivered;
                Until(s,()=>s.HomeTier==2);
                var t=s.UpgradeSite;
                Check(s.order.Active && s.order.tier==1 && s.order.food==25 && s.order.gold==0 && s.order.duration==300 &&
                    s.order.key==candidate && s.Quote.priceGold==0 && s.Quote.priceFood==22 && s.Quote.duration==270 &&
                    s.Capacity==13 && s.Home==home && s.HomeDoor==door && s.KnownWalkable(door) && s.HomeName==s.UpgradeName &&
                    s.stores[0]==store && store.active && store.Name==s.UpgradeName && s.stores.Count==buildings &&
                    s.obstacles.SequenceEqual(mask) && s.DistinctWorks==2 && s.heldWood==0 && s.spentWood==stock+360,
                    "Upgrade preserves the in-flight quote, route and depot while future prices change");
                Check(!s.StartUpgrade() && !s.CancelProject(t.id) && s.UpgradeSite.complete &&
                    !s.Place(home+6*d,out _,type:Facility.Keep) && s.SettlementLevel==3,
                    "Completed upgrade cannot be repeated, removed or placed in the field");
                var after=s.DiskSnapshot();
                s=Settlement.Restore(map,after);
                Until(s,()=>s.Population==6);
                var six=s.Find(6);
                Check(six.admissionKey==candidate && six.recruitedAt==1 && six.paidGold==0 &&
                    s.recruitmentFood==25 && s.woodDelivered>earnings && s.foodDelivered>food &&
                    s.Quote.required==22 && s.stores[0].Name==s.UpgradeName,
                    $"{bank} original terms {six.admissionKey==candidate} tier {six.recruitedAt}, {six.paidGold} and {s.recruitmentFood}, deliveries +{s.woodDelivered-earnings} wood and +{s.foodDelivered-food} food, quote {s.Quote.required}, store {s.stores[0].Name}, food worker {s.Action(s.Find(3))}");
                Check(s.Recruit() && s.order.gold==0 && s.order.food==22 && s.order.duration==270 && s.gold==80,
                    "Next confirmation pays the lower price");
                s=Settlement.Restore(map,s.DiskSnapshot());
                Run(s,600);
                Check(s.Population==7 && s.Find(7).recruitedAt==2 && s.Find(7).paidGold==0 &&
                    s.recruitmentGold==0 && s.recruitmentFood==47 && s.FoodBalanced && s.GoldBalanced &&
                    s.UpgradeSite.contributions.Sum(c=>c.units)==Settlement.BuildUnits && s.stores.Count==buildings,
                    "Both receipts balance with distinct quoted tiers, one completed upgrade");
                s.Validate();
                var corrupt=Settlement.Restore(map,after);
                corrupt.UpgradeSite.access=door;
                bool rejected=false;
                try { Settlement.Restore(map,corrupt.DiskSnapshot()); }catch(InvalidDataException){rejected=true;}
                Check(rejected,"Reject a saved upgrade occupying the hauling door");
                log.Add($"MEASURE {bank} {s.HomeName}, settlement level {s.SettlementLevel}, tier {s.HomeTier}, 360 wood, food receipts {six.paidFood} and {s.Find(7).paidFood}, {s.Population} residents");
            }
        }
    }
}
