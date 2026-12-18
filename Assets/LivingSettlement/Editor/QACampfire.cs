using System;
using System.Linq;
using System.IO;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void Campfire()
        {
            var s=Hiring(food:42,gold:0);
            Run(s,1);
            Check(!s.autoRecruit && s.HeldBeds==0 && s.Quote.Allowed && !s.Quote.Automatic,
                "Manual booking allowed one Food below the automatic floor, no default order");
            s.SetAutoRecruit(true);
            s.Tick();
            Check(s.HeldFood==0 && s.Quote.reserve==18 && s.food==42 && s.Quote.automaticReason.Contains("18"),
                "Auto holds back the projected six-person minute");
            s=Hiring(43,0);
            s.SetAutoRecruit(true);
            s.Tick();
            Check(s.HeldBeds==1 && s.food==18 && s.order.progress==0 && !s.Quote.Automatic,
                "Exact one-minute boundary accepts a single order");
            s=Hiring(71,0);
            s.SetAutoRecruit(true);
            Run(s,3);
            Check(s.HeldBeds==2 && s.food==21 && s.Quote.reserve==24 && s.Quote.demand==24 &&
                s.order.progress==2 && s.RecruitAt(1).progress==0,
                "Second automatic reservation includes the first arrival in the demand forecast");
            s=Settlement.Restore(s.Map,s.DiskSnapshot());
            Check(s.autoRecruit && s.HeldBeds==2 && s.order.progress==2 && s.FoodBalanced &&
                s.CancelRecruit(s.RecruitAt(1).key) && !s.autoRecruit && s.food==46,
                "Auto preference persists. An explicit cancellation disables automatic refilling");
            Run(s,10);
            Check(s.HeldBeds==1 && s.food==46,"Refund stays spendable");
            s=Hiring(120,0);
            s.SetRecruitReserve(-30);
            Check(s.rules.growth.autoReserveSeconds==0,"Auto reserve cannot be negative");
            s.SetRecruitReserve(120);
            s.SetAutoRecruit(true);
            Run(s,4);
            Check(s.HeldBeds==2 && s.food==70 && s.Quote.Automatic==false && s.Quote.reserve==48 &&
                s.WelcomeQuote.reserve==30,"Custom automatic reserve does not change family coverage");
            s=Settlement.Restore(s.Map,s.DiskSnapshot());
            Check(s.rules.growth.autoReserveSeconds==120 && s.autoRecruit && s.Quote.reserve==48 &&
                s.Recruit() && s.HeldBeds==3 && s.FreeBeds==0 && !s.Quote.Automatic,
                "A manual order can use the automatic reserve, respecting the final bed");
            s=Hiring(1000,0,13);
            s.SetAutoRecruit(true);
            Run(s,12);
            Check(s.HeldBeds==5 && s.HeldFood==125 && s.order.progress==11 && s.food==875 && !s.Quote.Allowed,
                "Auto cannot jump queue limits");
            Run(s,289);
            Check(s.Population==6 && s.HeldBeds==5 && s.paidArrivals==1 && s.recruitmentFood==25 &&
                s.HeldFood==125 && s.order.progress==0 && s.FoodBalanced,
                "Auto fills a newly opened slot after one arrival, no early progress");
            s.SetAutoRecruit(false);
            Run(s,1500);
            Check(s.Population==11 && !s.order.Active && s.FreeBeds==2 && s.FoodBalanced,
                "Turning off auto finishes existing orders only");
            foreach(bool east in new[]{false,true})
            {
                var worker=Settlement.Start(Crownmere(),east:east);
                Assign(worker,3,Job.Harvester);
                Until(worker,()=>worker.foodDelivered>0);
                Check(worker.RecentFood==worker.foodDelivered && worker.RecentFood==8,
                    "Recent income counts deposits only, excluding founding and upkeep");
                Run(worker,600);
                Check(worker.RecentFood==worker.foodDelivered-8 && worker.FoodBalanced,
                    "The rolling minute expires the first deposit at precisely 600 ticks");
                SurvivingBeds(east);
                LegacyCamp(east);
            }
        }

        static void SurvivingBeds(bool east)
        {
            var s=Hiring(1200,0,8,east);
            Assign(s,1,Job.Lumber);
            Assign(s,2,Job.Lumber);
            Assign(s,3,Job.Harvester);
            Assign(s,4,Job.Builder);
            int id=Construct(s,Facility.Cottage).id;
            Check(s.RecruitBatch(5)==5 && s.WelcomeQuote.Allowed && s.WelcomeQuote.after==13 &&
                s.WelcomeQuote.Required==75,"Family quote includes all five paid arrivals and three newcomers");
            var line=Enumerable.Range(0,5).Select(s.RecruitAt).ToArray();
            Run(s,111);
            Check(s.CancelProject(id) && s.Capacity==8 && s.FreeBeds==-2 && !s.WelcomeQuote.Allowed &&
                !s.Recruit() && s.order.progress==111 && s.HeldFood==125,
                "Two-bed deficit freezes new intake without cancelling the line");
            Run(s,789);
            Check(s.Population==8 && s.HeldBeds==2 && s.HeldFood==50 && s.recruitmentFood==75 &&
                s.Find(8).admissionKey==line[2].key && s.order.key==line[3].key,
                "First three viable beds go to the earliest three orders");
            Run(s,123);
            s=Settlement.Restore(s.Map,s.DiskSnapshot());
            Check(s.arrivalIssue.Contains("Cottage") && s.order.progress==0 && s.Population==8 &&
                s.FreeBeds==-2 && s.HeldFood==50 && s.GoldBalanced && s.FoodBalanced,
                "Remaining orders stay blocked through reload with full escrow");
            id=Construct(s,Facility.Cottage).id;
            Until(s,()=>s.Population==10);
            Check(s.Find(9).admissionKey==line[3].key && s.Find(10).admissionKey==line[4].key &&
                s.recruitmentFood==125 && s.FreeBeds==3 && s.CancelProject(id) && s.Population==10 &&
                s.Capacity==8 && s.FreeBeds==-2 && !s.Recruit() && !s.WelcomeQuote.Allowed &&
                s.people.All(p=>!p.bio.dead) && s.HeldBeds==0,
                "Recovered housing admits the remaining pair. Overcrowding never evicts or kills");
            s=Settlement.Restore(s.Map,s.DiskSnapshot());
            Construct(s,Facility.Cottage);
            Check(s.Population==10 && s.Recruit() && s.FreeBeds==2 && s.FoodBalanced,
                "Rebuilding permits new orders after actual overcrowding");
            s.Validate();
        }

        static void LegacyCamp(bool east)
        {
            const string root="Review/Production/Phase15/Fixtures/";
            var w=Crownmere();
            if(!east)
            {
                var wagon=Settlement.Load(w,root+"Wagon.json");
                Check(wagon.food==8 && wagon.Capacity==0 && !wagon.suppliesPending && wagon.DeployWagon(),
                    "Previously stocked wagon has no second grant pending");
                Run(wagon,Settlement.DeployDuration);
                Check(wagon.food==8 && wagon.openingSupply==8 && wagon.Capacity==8 && wagon.FoodBalanced,
                    "Unpacking a V6 wagon preserves its eight Food and adopts eight beds");
                var old=Settlement.Load(w,root+"Founded.json");
                Check(old.Population==5 && old.food==8 && !old.suppliesPending && old.Capacity==8 &&
                    old.Quote.priceFood==25 && old.Quote.priceGold==0 && !old.autoRecruit,
                    "V6 quick start keeps old stock and receives the new table without new residents");
            }
            foreach(bool second in new[]{false,true})
            {
                var file=root+Bank(east)+(second?"Second":"")+".json";
                string json=File.ReadAllText(file);
                var original=Read<PriorCampaign>(json).state;
                var s=Settlement.Restore(w,json);
                var held=s.order;
                int serial=second?2:1;
                Check(s.Capacity==13 && s.Population==4+serial && s.HeldBeds==1 && s.spentWood==80 &&
                    s.Price(Facility.Cottage)==60 && s.HeldFood==40 && s.HeldGold==40 &&
                    held.duration==600 && held.progress==(second?201:300) && s.ticks==original.ticks &&
                    s.food==original.food && s.gold==original.gold && s.admissionSerial==serial &&
                    s.order.key==original.order.key && s.order.name==original.order.name &&
                    s.people.All(p=>original.Find(p.Id).Name==p.Name && original.Find(p.Id).bio.xp==p.bio.xp &&
                        p.dutyUntil==original.Find(p.Id).dutyUntil && p.bio.Attributes().SequenceEqual(original.Find(p.Id).bio.Attributes())) &&
                    s.Quote.priceFood==25 && s.Quote.duration==300 && s.FoodBalanced && s.GoldBalanced,
                    Bank(east)+" archived V6 order "+serial+" keeps original time, terms, people, commitments and Cottage receipt");
                var refund=Settlement.Restore(w,s.DiskSnapshot());
                Check(refund.CancelRecruit(held.key) && !refund.CancelRecruit(held.key) && refund.HeldBeds==0 &&
                    refund.gold==s.gold+40 && refund.food==s.food+40 && refund.Quote.name==held.name &&
                    refund.FoodBalanced && refund.GoldBalanced && refund.Recruit() && refund.HeldGold==0 &&
                    refund.HeldFood==25 && refund.order.duration==300,"Legacy cancellation returns both currencies once");
                refund.Validate();
                Check(s.Recruit() && s.HeldBeds==2 && s.HeldFood==65 && s.HeldGold==40 &&
                    s.order.key==held.key && s.RecruitAt(1).gold==0,"A new Food-only order can wait behind the legacy head");
                s=Settlement.Restore(w,s.DiskSnapshot());
                Run(s,held.duration-held.progress-1);
                Check(s.order.key==held.key && s.order.progress==599 && s.paidArrivals==serial-1,
                    "No early completion after migrating into the V7 slot");
                s.Tick();
                Check(s.Find(5+serial).Name==held.name && s.Find(5+serial).admissionKey==held.key &&
                    s.HeldFood==25 && s.order.progress==0 && s.recruitmentGold==40*serial &&
                    s.recruitmentFood==40*serial && s.gold==original.gold && s.FoodBalanced && s.GoldBalanced,
                    "Old price confirmed once and new quote promoted without losing time");
                s=Settlement.Restore(w,s.DiskSnapshot());
                Run(s,300);
                Check(s.paidArrivals==serial+1 && s.Population==6+serial && !s.order.Active &&
                    s.recruitmentFood==40*serial+25 && s.recruitmentGold==40*serial && s.Capacity==13 &&
                    s.FoodBalanced && s.GoldBalanced && File.ReadAllText(file)==json,
                    "Second reload preserves both receipts, housing and old file");
                s.Validate();
            }
        }
    }
}
