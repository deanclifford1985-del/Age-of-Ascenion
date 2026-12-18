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
            var wagon=Settlement.Start(Crownmere(),wagon:true);
            Check(!wagon.Recruit() && !wagon.order.Active,"No order before founding");
            var test=Hiring(food:24,gold:150);
            Check(!test.Recruit() && test.Quote.reason.Contains("1 more Food") && test.gold==150 &&
                test.food==24 && test.HeldBeds==0 && test.admissionSerial==0,"Gold cannot cover missing Food");
            test=Hiring(food:25,gold:0);
            Check(test.Quote.LowFood && test.Recruit() && test.food==0 && test.HeldFood==25 &&
                !test.Recruit() && test.Population==5 && test.Demand==15 && test.FreeBeds==2,
                "Manual order may use the last 25 Food and cannot spend its own reservation");
            Run(test,300);
            Check(test.shortfall==7 && test.foodEaten==0 && test.Population==6 && test.recruitmentFood==25 &&
                test.HeldFood==0 && test.FoodBalanced,"Meals cannot consume a reservation or delay a paid arrival");
            foreach(bool east in new[]{false,true})
            {
                Immediate(east);
                Sequence(east);
                PaidSettlement(east);
            }
        }

        static void Immediate(bool east)
        {
            var s=Settlement.Start(Crownmere(),east:east);
            var q=s.Quote;
            string side=Bank(east);
            Check(q.Allowed && !q.Automatic && q.LowFood && q.reserve==18 && q.demand==18 &&
                q.priceFood==25 && q.priceGold==0 && q.required==25 && q.duration==300 &&
                s.Recruit() && s.food==15 && s.gold==0 && s.HeldBeds==1 && s.HeldFood==25 &&
                s.FreeBeds==2 && s.Demand==15 && s.ticks==0 && !s.autoRecruit && s.FoodBalanced,
                side+" immediate manual 25 Food, 15 left, no Gold, mine, discovery, Builder or level required");
            int key=s.order.key;
            Run(s,150);
            s=Settlement.Restore(s.Map,s.DiskSnapshot());
            Check(s.order.progress==150 && s.order.SecondsLeft==15 && s.order.key==key &&
                s.order.name==q.name && s.order.potential==q.potential,"Halfway save keeps the original ticket");
            var fork=Settlement.Restore(s.Map,s.Snapshot());
            int now=fork.food;
            Check(!fork.CancelRecruit(key+1) && fork.CancelRecruit(key) && !fork.CancelRecruit(key) &&
                fork.food==now+25 && fork.gold==0 && fork.FreeBeds==3 && fork.FoodBalanced &&
                fork.Quote.name==q.name && fork.Quote.potential==q.potential && fork.Recruit() &&
                fork.order.key!=key && !fork.CancelRecruit(key),"Refund once, no reroll or stale cancellation");
            Run(s,149);
            Check(s.Population==5 && s.order.progress==299 && s.food==8 && s.foodEaten==7 &&
                s.paidArrivals==0 && s.HeldFood==25 && s.nextPersonId==6,side+" nobody early at 29.9 seconds");
            fork=Settlement.Restore(s.Map,s.DiskSnapshot());
            fork.obstacles[fork.HomeDoor]=true;
            Run(fork,97);
            Check(fork.order.progress==299 && fork.arrivalIssue.Contains("entrance") &&
                fork.Population==5 && fork.HeldBeds==1 && fork.FoodBalanced,"Blocked entrance freezes progress");
            fork.obstacles[fork.HomeDoor]=false;
            fork.Tick();
            Check(fork.Population==6 && fork.Find(6).admissionKey==key,"Clearing access restores one arrival");
            s.Tick();
            var p=s.Find(6);
            Check(s.ticks==300 && s.Population==6 && s.HeldBeds==0 && s.Demand==18 &&
                s.food==8 && s.recruitmentFood==25 && s.recruitmentGold==0 && s.heldWood==0 &&
                s.FoodBalanced && s.GoldBalanced && !p.fromHousehold && p.Name==q.name &&
                p.bio.potential==q.potential && p.Role==Job.Idle && p.bio.xp==0 && p.admissionKey==key &&
                s.KnownWalkable(p.cell) && p.cell!=s.HomeDoor && s.people.Count(a=>a.cell==p.cell)==1,
                side+" one named, accessible, idle resident at exactly 30.0 seconds, no second charge");
            log.Add($"MEASURE {side} order tick 0, arrival {s.ticks}, id {p.Id} {p.Name}, tile {p.cell}, {s.Population}/{s.Capacity}, food {s.food} + {s.foodEaten} eaten + {s.recruitmentFood} committed");
            var copy=Settlement.Restore(s.Map,s.DiskSnapshot());
            Check(copy.Snapshot()==s.Snapshot(),"Completed transaction round trips exactly");
            Run(copy,650);
            Check(!copy.CancelRecruit(key) && copy.Population==6 && copy.Find(6).bio.xp==0 &&
                copy.people.Count(a=>a.admissionKey==key)==1 && copy.Issue(6,CivilianOrder.AssignRole,Job.Lumber),
                "Permanent ID, no repeat or idle XP, original role command works");
            Until(copy,()=>copy.Find(6).lifetimeWood>0);
            copy.Validate();
            Check(copy.Find(6).bio.xp==copy.Find(6).lifetimeWood*2 && copy.DutyLeft(copy.Find(6))>0,
                "The recruit earns only delivered work and accepts a normal commitment");
        }

        static void Sequence(bool east)
        {
            var test=Hiring(500,13,8,east);
            Check(test.RecruitBatch(5)==3 && test.arrivalNote.Contains("Cottage") && test.HeldBeds==3 &&
                test.HeldFood==75 && test.food==425 && test.gold==13 && !test.Recruit() &&
                !test.WelcomeQuote.Allowed && test.WelcomeQuote.after==11 && test.WelcomeQuote.reserve==33,
                "Partial batch uses all three beds, including them in the family quote");
            test=Hiring(74,0,13,east);
            Check(test.RecruitBatch(5)==2 && test.arrivalNote.Contains("1 more Food") && test.food==24 &&
                test.HeldFood==50 && test.FoodBalanced,"Partial batch uses only affordable orders");
            test=Hiring(500,37,13,east);
            Check(test.RecruitBatch(5)==5 && !test.Recruit() && test.Quote.reason=="Queue full" &&
                test.HeldFood==125 && test.HeldBeds==5 && test.FreeBeds==3 && test.FoodBalanced,
                "Limit five including the head, no phantom reservations");
            Run(test,139);
            string snapshot=test.DiskSnapshot();
            var copy=Settlement.Restore(test.Map,snapshot);
            Check(test.Snapshot()==copy.Snapshot() && copy.waiting.All(t=>t.progress==0),
                "Five individual orders persist with only one advancing");
            var middle=copy.RecruitAt(2);
            int last=copy.RecruitAt(4).key;
            int before=copy.food;
            Check(copy.CancelRecruit(middle.key) && !copy.CancelRecruit(middle.key) &&
                copy.order.progress==139 && copy.RecruitAt(3).key==last && copy.food==before+25 &&
                copy.Quote.name==middle.name && copy.Recruit() && copy.RecruitAt(4).name==middle.name &&
                copy.RecruitAt(4).key!=middle.key && copy.FoodBalanced,"Middle refund leaves order, head progress and identity intact");
            int old=copy.order.key;
            Check(copy.CancelRecruit(old) && copy.order.progress==0 && !copy.CancelRecruit(old) &&
                copy.CancelRecruit(last) && copy.RecruitBatch(5)==2 && copy.HeldBeds==5,
                "Head and tail edits never transfer progress or roll new people");
            copy=Settlement.Restore(copy.Map,copy.DiskSnapshot());
            var tickets=Enumerable.Range(0,5).Select(copy.RecruitAt).ToArray();
            for(int n=0;n<tickets.Length;n++)
            {
                Run(copy,299);
                Check(copy.Population==5+n && copy.order.key==tickets[n].key && copy.order.progress==299 &&
                    copy.waiting.All(t=>t.progress==0) && copy.FreeBeds==3,"Only head "+(n+1)+" can finish next");
                copy.Tick();
                Check(copy.Population==6+n && copy.Find(6+n).admissionKey==tickets[n].key &&
                    copy.Find(6+n).Name==tickets[n].name && copy.HeldBeds==4-n && copy.FreeBeds==3 &&
                    copy.recruitmentFood==(n+1)*25 && copy.order.progress==0 && copy.FoodBalanced,
                    "Exactly one FIFO admission on interval "+(n+1));
                copy=Settlement.Restore(copy.Map,copy.DiskSnapshot());
            }
            Check(copy.paidArrivals==5 && copy.Quote.applicant==6 && copy.people.Select(p=>p.Name).Distinct().Count()==10 &&
                copy.gold==37 && copy.GoldBalanced,"Five arrivals have five distinct receipts and stable names");
            void Reject(Action<Settlement> change,string why)
            {
                var edit=Settlement.Restore(test.Map,snapshot);
                change(edit);
                bool failed=false;
                try{Settlement.Restore(edit.Map,edit.DiskSnapshot());}catch(InvalidDataException){failed=true;}
                Check(failed,why);
            }
            Reject(s=>s.order.food--,"Altered food amount rejected");
            Reject(s=>s.order.potential++,"Changed candidate rejected");
            Reject(s=>s.order.key++,"Duplicate admission rejected");
            Reject(s=>s.gold++,"Escrow duplication rejected");
            Reject(s=>s.order.progress=301,"Illegal progress rejected");
            Reject(s=>s.waiting.Add(s.order),"Sixth order rejected");
            Reject(s=>{var r=s.waiting[0];r.progress=1;s.waiting[0]=r;},"Parallel progress rejected");
            Reject(s=>s.waiting.Reverse(),"Changed order sequence rejected");
            Reject(s=>s.order.duration--,"Altered training duration rejected");
        }

        static void PaidSettlement(bool east)
        {
            var side=Bank(east);
            var game=Hiring(600,80,5,east);
            Assign(game,1,Job.Lumber);Assign(game,2,Job.Lumber);Assign(game,4,Job.Builder);
            var cottage=Construct(game,Facility.Cottage);
            Check(game.Capacity==10 && game.Recruit() && game.WelcomeQuote.Allowed &&
                game.WelcomeQuote.after==9 && game.WelcomeQuote.reserve==27,
                side+" the family quote accounts for the first reserved bed");
            int fixedKey=game.order.key;
            int potential=game.order.potential;
            Run(game,149);
            Check(game.CancelProject(cottage.id) && game.Capacity==5 && game.Population==5,
                "Cottage loss evicts nobody");
            Run(game,600);
            Check(game.order.Active && game.order.progress==149 && game.arrivalIssue.Contains("Cottage"),
                "An unhoused arrival waits without another charge");
            game=Settlement.Restore(game.Map,game.DiskSnapshot());
            Construct(game,Facility.Cottage);
            Until(game,()=>game.paidArrivals==1);
            Check(game.Find(6).admissionKey==fixedKey && game.Find(6).bio.potential==potential &&
                game.gold==80 && game.GoldBalanced && game.FoodBalanced && game.Capacity==10,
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
                Check(route.Snapshot()==end.Snapshot() && route.paidArrivals==1 && route.recruitmentGold==0 &&
                    route.recruitmentFood==25 && route.graduated==1 && route.spentWood==spent+40 &&
                    route.heldWood==0 && person.Military && person.Role==trade && person.admissionKey==fixedKey &&
                    person.Name==name && person.bio.potential==potential && person.bio.InheritanceApplied &&
                    person.bio.graduation.Total==0 && person.bio.militaryXP==0 &&
                    !route.Issue(6,CivilianOrder.AssignRole,Job.Lumber),
                    side+" paid "+trade+" reload reproduces one graduation without inventing practice or losing identity");
                route.Validate();
                // A title changes DisplayName. The original admission belongs
                // to the person, even after military service and a promotion.
                person.bio.title=Hero.Orin;
                person.bio.names.Add(person.Name);
                var veteran=Settlement.Restore(route.Map,route.DiskSnapshot());
                Check(veteran.Find(6).Name!=name && veteran.Find(6).bio.names[0]==name &&
                    veteran.Find(6).admissionKey==fixedKey && veteran.recruitmentFood==25 &&
                    veteran.graduated==1 && veteran.Find(6).bio.InheritanceApplied,
                    side+" original recruit receipt survives a later title without another award");
            }

            // Admit a separate rescued group while a paid ticket is in flight.
            var s=Hiring(220,40,9,east);
            var map=s.Map;
            int site=Array.FindIndex(map.sites,a=>a.k=="Refugees" && (a.x>80)==east);
            Assign(s,5,Job.Scout);
            s.Mark(SurveyGoal.Visit,map.Site(map.sites[site]),5);
            Until(s,()=>s.DecisionAt(site)!=null);
            var queueFirst=Settlement.Restore(map,s.DiskSnapshot());
            queueFirst.rules.campCapacity=8;
            var familyFirst=Settlement.Restore(map,queueFirst.DiskSnapshot());
            int pantry=queueFirst.food;
            Check(queueFirst.WelcomeQuote.Allowed && queueFirst.Recruit() && !queueFirst.Resolve(site,0) &&
                queueFirst.HeldBeds==1 && queueFirst.Welcomed==0 && queueFirst.food==pantry-25 &&
                queueFirst.CancelRecruit(queueFirst.order.key) && queueFirst.Resolve(site,0) &&
                queueFirst.food==pantry-36 && queueFirst.Population==8 && queueFirst.FoodBalanced,
                "A simultaneous family offer relinquishes a queued bed and retries after the refund");
            Check(familyFirst.Resolve(site,0) && !familyFirst.Recruit() && familyFirst.HeldBeds==0 &&
                familyFirst.Population==8 && familyFirst.FreeBeds==0 && familyFirst.food==pantry-36 &&
                !familyFirst.TryAdmit(9091,"Extra",false,out _) && familyFirst.FoodBalanced,
                "Accepting the family first leaves no ninth bed for any other intake");
            Check(s.Recruit() && s.WelcomeQuote.Allowed && s.WelcomeQuote.Required==63 &&
                s.WelcomeQuote.after==9 && s.WelcomeQuote.demand==27,"Family quote includes a queued bed and all nine mouths");
            var locked=s.order;
            int stock=s.food;
            Check(s.Resolve(site,0) && !s.Resolve(site,0) && s.Population==8 && s.Demand==24 &&
                s.food==stock-36 && s.gold==40 && s.Welcomed==3 && s.FreeBeds==0 &&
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
