using System;
using System.IO;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static Settlement Hiring(int food=73,int gold=40,int beds=8,bool east=false)
        {
            var s=Settlement.Start(Crownmere(),east:east,settings:new PlaytestSettings
                {campCapacity=beds,openingFood=food});
            s.otherGold=s.gold=gold;
            return s;
        }

        static void Recruitment()
        {
            var test=Hiring(beds:5);
            Check(test.Quote.reason=="Build a Cottage" && !test.Recruit() && test.gold==40 && test.food==73,
                "Five founders fill the initial beds");
            var wagon=Settlement.Start(Crownmere(),wagon:true);
            Check(!wagon.Recruit() && !wagon.order.Active,"No order before founding");
            test=Hiring(gold:39);
            Check(!test.Recruit() && test.Quote.reason.Contains("gold") && test.gold==39 && test.food==73,
                "39 gold is insufficient");
            test=Hiring(food:57);
            Check(!test.Recruit() && test.Quote.required==58 && test.food==57 && test.gold==40,
                "57 food is insufficient");
            test=Hiring(food:58);
            var first=test.Quote;
            Check(first.reserve==18 && first.demand==18 && first.required==58 && test.Recruit() &&
                test.heldWood==0 && test.food==18 && test.gold==0 && test.FreeBeds==2 &&
                !test.Recruit() && test.Population==5 && test.Demand==15 && test.FoodBalanced && test.GoldBalanced,
                "40 gold and 40 food in escrow with 18 food remaining, a single bed held and no new demand yet");
            int key=test.order.key;
            var halfway=Settlement.Restore(test.Map,test.DiskSnapshot());
            Run(halfway,300);
            var snapshot=halfway.DiskSnapshot();
            test=Settlement.Restore(halfway.Map,snapshot);
            Check(test.order.progress==300 && test.order.key==key && test.order.name==first.name &&
                test.order.potential==first.potential && test.order.gold==40 && test.order.food==40,
                "Halfway save keeps the admission key, paid terms and potential");
            int now=test.food;
            Check(!test.CancelRecruit(key+1) && test.CancelRecruit(key) && !test.CancelRecruit(key) &&
                test.food==now+40 && test.gold==40 && test.FreeBeds==3 && test.GoldBalanced && test.FoodBalanced,
                "Cancellation releases only the outstanding payment and bed");
            test=Settlement.Restore(test.Map,test.Snapshot());
            Check(test.Quote.potential==first.potential && test.Quote.name==first.name &&
                test.Population==5 && test.paidArrivals==0,"A cancellation cannot reroll an applicant");
            Assign(test,3,Job.Harvester);
            Until(test,()=>test.food>=58);
            Check(test.Recruit() && test.order.key!=key && !test.CancelRecruit(key) &&
                test.order.name==first.name,"A stale cancellation cannot affect a new reservation");
            var late=Settlement.Restore(halfway.Map,snapshot);
            Run(late,300);
            Check(late.order.progress==600 && late.Population==5 && late.food==3 &&
                late.arrivalIssue.Contains("food"),"Coverage is checked again at the gate");
            late=Settlement.Restore(late.Map,late.DiskSnapshot());
            Assign(late,3,Job.Harvester);
            Until(late,()=>late.Population==6);
            var hired=late.Find(6);
            Check(late.paidArrivals==1 && late.food>=18 && late.recruitmentFood==40 &&
                late.recruitmentGold==40 && hired.admissionKey==key && !hired.fromHousehold &&
                hired.Name==first.name && hired.bio.potential==first.potential && hired.Role==Job.Idle &&
                hired.bio.xp==0 && late.Demand==18 && late.GoldBalanced && late.FoodBalanced,
                "Supply recovery creates the original applicant exactly once");
            late=Settlement.Restore(late.Map,late.Snapshot());
            Run(late,650);
            Check(!late.CancelRecruit(key) && late.Population==6 && late.Find(6).bio.xp==0 &&
                late.people.Distinct().Count()==6 && late.people.Count(p=>p.admissionKey==key)==1,
                "Reloaded admission neither repeats nor earns idle XP");
            Assign(late,6,Job.Lumber);
            Until(late,()=>late.Find(6).lifetimeWood>0);
            late.Validate();
            Check(late.Find(6).bio.xp==late.Find(6).lifetimeWood*2,"Paid resident earns only real work credit");
            var blocked=Hiring();
            blocked.Recruit();
            Run(blocked,599);
            blocked.obstacles[blocked.HomeDoor]=true;
            Run(blocked,1);
            Check(blocked.order.Active && blocked.arrivalIssue.Contains("entrance") &&
                blocked.heldWood==0 && blocked.food==18,"Blocked gate retains the pending order at the exact boundary");
            blocked.obstacles[blocked.HomeDoor]=false;
            Run(blocked,1);
            Check(blocked.paidArrivals==1 && blocked.Population==6 &&
                blocked.KnownWalkable(blocked.Find(6).cell) && blocked.Find(6).cell!=blocked.HomeDoor,
                "An open gate admits one resident to a safe tile");
            var copy=Settlement.Restore(blocked.Map,blocked.DiskSnapshot());
            Check(copy.Snapshot()==blocked.Snapshot(),"Completed transaction round trips exactly");
            void Reject(Action<Settlement> change,string why)
            {
                var edit=Settlement.Restore(halfway.Map,snapshot);
                change(edit);
                bool failed=false;
                try{Settlement.Restore(edit.Map,edit.DiskSnapshot());}catch(InvalidDataException){failed=true;}
                Check(failed,why);
            }
            Reject(s=>s.order.food--,"Altered food amount rejected");
            Reject(s=>s.order.potential++,"Changed candidate rejected");
            Reject(s=>s.order.key++,"Unknown admission rejected");
            Reject(s=>s.gold++,"Escrow duplication rejected");
            Reject(s=>s.order.progress=601,"Illegal progress rejected");
            foreach(bool east in new[]{false,true})PaidSettlement(east);
        }
        static void PaidSettlement(bool east)
        {
            var side=Bank(east);
            var game=Hiring(600,80,5,east);
            Assign(game,1,Job.Lumber);Assign(game,2,Job.Lumber);Assign(game,4,Job.Builder);
            var cottage=Construct(game,Facility.Cottage);
            Check(game.Capacity==8 && game.Recruit() && !game.WelcomeQuote.Allowed &&
                game.WelcomeQuote.after==9 && game.WelcomeQuote.reserve==27,
                side+" a queued bed blocks a family of three in an eight-person camp");
            int fixedKey=game.order.key;
            int potential=game.order.potential;
            Check(game.CancelProject(cottage.id) && game.Capacity==5 && game.Population==5,
                "Cottage loss evicts nobody");
            Run(game,600);
            Check(game.order.Active && game.order.progress==600 && game.arrivalIssue.Contains("Cottage"),
                "An unhoused arrival waits without another charge");
            game=Settlement.Restore(game.Map,game.DiskSnapshot());
            Construct(game,Facility.Cottage);
            Until(game,()=>game.paidArrivals==1);
            Check(game.Find(6).admissionKey==fixedKey && game.Find(6).bio.potential==potential &&
                game.gold==40 && game.GoldBalanced && game.FoodBalanced && game.Capacity==8,
                "Rehousing resumes the exact candidate after save and reload");

            // Fork the exact same purchased arrival after rehousing. Each
            // course must be reachable independently and preserve the receipt.
            string admission=game.DiskSnapshot();
            foreach(var trade in new[]{Job.Melee,Job.Archer})
            {
                var route=Settlement.Restore(game.Map,admission);
                if(trade==Job.Archer)Construct(route,Facility.LumberShed);
                var yard=Construct(route,trade==Job.Melee?Facility.TrainingGrounds:Facility.ArcheryRange);
                Until(route,()=>route.wood>=route.Tuition,3000);
                var person=route.Find(6);
                string name=person.Name;
                int spent=route.spentWood;
                Check(person.Role==Job.Idle && route.DutyLeft(person)==0 && person.bio.xp==0 &&
                    route.Enroll(6,trade,Inheritance.Preview(person.bio)) && route.heldWood==40,
                    side+" paid idle arrival enters "+trade+" without a civilian commitment");
                Until(route,()=>person.drillTicks==399,3000);
                Check(person.yard==yard.id+1 && route.DrillPlace(person,person.cell) &&
                    route.paidArrivals==1 && !person.Military && route.spentWood==spent,
                    side+" "+trade+" arrival walks to the correct yard and completes 399 ticks");
                var end=Settlement.Restore(route.Map,route.DiskSnapshot());
                route.Tick();
                end.Tick();
                Check(route.Snapshot()==end.Snapshot() && route.paidArrivals==1 && route.recruitmentGold==40 &&
                    route.recruitmentFood==40 && route.graduated==1 && route.spentWood==spent+40 &&
                    route.heldWood==0 && person.Military && person.Role==trade && person.admissionKey==fixedKey &&
                    person.Name==name && person.bio.potential==potential && person.bio.InheritanceApplied &&
                    person.bio.graduation.Total==0 && person.bio.militaryXP==0 &&
                    !route.Issue(6,CivilianOrder.AssignRole,Job.Lumber),
                    side+" paid "+trade+" reload reproduces one graduation without inventing practice or losing identity");
                route.Validate();
            }

            // Admit a separate rescued group while a paid ticket is in flight.
            var s=Hiring(220,40,9,east);
            var map=s.Map;
            int site=Array.FindIndex(map.sites,a=>a.k=="Refugees" && (a.x>80)==east);
            Assign(s,5,Job.Scout);
            s.Mark(SurveyGoal.Visit,map.Site(map.sites[site]),5);
            Until(s,()=>s.DecisionAt(site)!=null);
            Check(s.Recruit() && s.WelcomeQuote.Allowed && s.WelcomeQuote.Required==63 &&
                s.WelcomeQuote.after==9 && s.WelcomeQuote.demand==27,"Family quote includes a queued bed and all nine mouths");
            var locked=s.order;
            int stock=s.food;
            Check(s.Resolve(site,0) && !s.Resolve(site,0) && s.Population==8 && s.Demand==24 &&
                s.food==stock-36 && s.gold==0 && s.Welcomed==3 && s.FreeBeds==0 &&
                s.order.key==locked.key && s.order.potential==locked.potential,
                "Rescue costs only food and does not spend or replace a paid ticket");
            s=Settlement.Restore(map,s.DiskSnapshot());
            Run(s,600);
            Check(s.Population==9 && s.Find(9).Name==locked.name &&
                s.Find(9).bio.potential==locked.potential && s.Find(9).admissionKey==locked.key &&
                s.Find(9).Role==Job.Idle && s.Welcomed==3 && s.paidArrivals==1 &&
                s.people.Select(p=>p.Id).Distinct().Count()==9 && s.FoodBalanced && s.GoldBalanced,
                "Concurrent admission retains all four distinct arrivals and one quoted price");
            s.Validate();
            log.Add($"MEASURE {side} rescue plus admission, population {s.Population}, welcome {s.welcomeSpent} food, paid {s.recruitmentGold} gold and {s.recruitmentFood} food, candidate {locked.name} potential {locked.potential}");

            // Gold proof uses five founders, no free gold, no recruitment or upgrades.
            s=Settlement.Start(Crownmere(),east:east);
            Assign(s,2,Job.Lumber);
            Assign(s,3,Job.Harvester);
            Assign(s,5,Job.Scout);
            int target=s.Map.ID(east?160:0,east?82:78);
            s.Mark(SurveyGoal.Visit,target,5);
            Until(s,()=>s.Node(target)!=null,1800);
            Check(!s.Issue(2,CivilianOrder.AssignRole,Job.Miner),"Quick discovery does not end commitment");
            Run(s,s.DutyLeft(s.Find(2)));
            Check(s.ticks==3000 && s.AssignFirst(2,target),"Founder switches to the known vein at five minutes");
            Until(s,()=>s.gold>=40,5000);
            Check(s.Population==5 && s.gold==s.goldDelivered && s.gold==s.Find(2).lifetimeGold &&
                s.otherGold==0 && s.completedProjects==0 && s.GoldBalanced,
                side+" founder reassignment funds forty gold with camp storage and no windfall");
            s.Validate();
            log.Add($"MEASURE {side} five founders only, {s.gold} gold delivered by {s.clock:F1}s, {s.Find(2).bio.training[(int)Job.Miner]} Mining XP, {s.completedProjects} structures");
        }
    }
}
