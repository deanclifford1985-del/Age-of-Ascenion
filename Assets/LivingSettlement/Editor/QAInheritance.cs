using System;
using System.IO;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void InheritanceChecks()
        {
            var map=Crownmere();
            var s=Settlement.Start(map,practice:true);
            var b=s.Find(1).bio;
            static void Attributes(Career b,int n)
            {
                b.strength=b.agility=b.constitution=b.intelligence=b.dexterity=b.wisdom=n;
                b.civilianBase=b.Attributes();
            }
            void Earn(Career career,Job trade,int score)=>career.Contribute(trade,4,s.council,Career.WorkFor(score));
            Attributes(b,100);
            Check(Inheritance.Preview(b).Total==0,"Maximum aptitude alone grants nothing");
            Attributes(b,40);
            Earn(b,Job.Lumber,100);
            Earn(b,Job.Miner,50);
            var before=s.Snapshot();
            var quote=Inheritance.Preview(b);
            Check(quote.raw.SequenceEqual(new[]{1800,600,600,0,150,0}) &&
                quote.bonus.SequenceEqual(new[]{18,6,6,0,2,0}) && quote.Total==32 && before==s.Snapshot(),
                "100 Chopping plus 50 Mining gives 18 Strength, 6 Agility, 6 Constitution, 2 Dexterity");
            var food=s.Find(2).bio;
            Attributes(food,40);
            Earn(food,Job.Gatherer,60);
            Earn(food,Job.Farmer,80);
            Earn(food,Job.Hunter,10);
            Earn(food,Job.Fisher,50);
            var mixed=Inheritance.Preview(food);
            Check(food.Skill(Job.Harvester)==100 && food.Transferable(Job.Harvester)==0 &&
                mixed.earned.SequenceEqual(new[]{0,0,0,0,60,80,10,50}) &&
                mixed.bonus.SequenceEqual(new[]{3,2,11,4,7,15}) && mixed.Total==42,
                "Four food methods contribute once. Strength takes the tie ahead of Agility");
            var all=s.Find(3).bio;
            Attributes(all,20);
            foreach(var j in Inheritance.Trades)Earn(all,j,100);
            var full=Inheritance.Preview(all);
            Check(full.raw.SequenceEqual(new[]{3000,2100,2400,3000,3300,3000}) &&
                full.bonus.SequenceEqual(new[]{8,6,7,8,8,8}) && full.Total==45,"All eight trades reach the total cap after per-stat caps");
            Attributes(all,100);
            all.strength=99;all.constitution=98;all.intelligence=96;all.dexterity=95;all.wisdom=98;
            all.civilianBase=all.Attributes();
            Check(Inheritance.Preview(all).bonus.SequenceEqual(new[]{1,0,2,4,5,2}),"Available headroom limits every attribute");
            var unbalanced=new Inheritance{before=new[]{20,100,100,100,100,100},earned=Enumerable.Repeat(100,8).ToArray()};
            unbalanced.Allocate();
            Check(unbalanced.Total==25 && unbalanced.bonus[0]==25,"One free attribute cannot take more than 25 points");
            var ties=new Inheritance{before=new int[6],earned=new[]{0,0,0,0,0,0,25,50}};
            ties.Allocate();
            Check(ties.bonus.SequenceEqual(new[]{0,2,1,0,9,4}),"Stable attribute ID breaks remainder ties");

            int civilianXP=b.xp;
            int choppingScore=s.Rates.Score(b,Job.Lumber);
            Check(!s.Enroll(1,Job.Archer,mixed) && s.Enroll(1,Job.Archer,quote) &&
                !b.InService && b.strength==40 && b.graduation.person==0 && s.CancelCourse(1) &&
                !b.InService && b.graduation.person==0,"Preview, wrong ID, enrollment and cancellation grant no award");
            Check(s.Enroll(1,Job.Melee,quote),"Begin melee on the same individual");
            Until(s,()=>s.Find(1).drillTicks==Settlement.CourseTicks-1);
            Check(s.graduated==0 && b.strength==40 && b.service==ServiceOrigin.Civilian,"No premature graduation");
            s=Settlement.Restore(map,s.DiskSnapshot());
            var p=s.Find(1);b=p.bio;
            int events=0;
            s.RoleChanged+=(id,job)=>{if(id==1)events++;};
            s.Tick();
            Check(events==1 && s.graduated==1 && b.InheritanceApplied && b.graduation.person==1 &&
                b.graduation.tick==s.ticks && b.job==Job.Melee && b.graduation.course==Job.Melee &&
                b.strength==58 && b.agility==46 && b.constitution==46 && b.dexterity==42 &&
                b.xp==civilianXP && b.militaryXP==0 && b.stars==0 && !b.CanPromote,
                "Single event with exact civilian snapshot, bonuses and independent zero military XP");
            Check(s.Rates.Score(b,Job.Lumber)==choppingScore,"Inherited attributes cannot inflate historical civilian skill");
            string receipt=Write(b.graduation);
            b.Contribute(Job.Lumber,500,s.council,500000);
            b.Survey(3666,s.council);
            Check(!s.Issue(1,CivilianOrder.AssignRole,Job.Idle) && !s.Issue(1,CivilianOrder.AssignRole,Job.Scout) &&
                !s.AssignFirst(1,s.jobs.First(t=>t.type==SiteType.Tree).cell) && !s.AssignFirst(1,map.ID(80,80)) &&
                !s.BeginCourse(1,Job.Melee) && !s.CancelCourse(1) && b.xp==civilianXP &&
                b.scoutRemainder==0 && Inheritance.Preview(b).Total==0,"Reserve duty closes the civilian record and all civilian order paths");
            b.militaryXP=440;b.leadership=60;
            Check(s.ChangeCommand(1,false,true) && s.ChangeCommand(1,true,false) && s.ChangeCommand(1,false,false) &&
                s.ChangeCommand(1,true,false) && s.BeginCourse(1,Job.Archer),"Military command and reclassification remain available");
            b.title=Hero.Orin;
            Until(s,()=>p.Role==Job.Archer);
            Run(s,300);
            Check(s.graduated==2 && events==2 && p.work==Work.Ready && b.militaryXP==440 && b.title==Hero.Orin &&
                b.stars==1 && b.strength==58 && Write(b.graduation)==receipt,"Second class, command and hero title cannot pay again");
            s=Settlement.Restore(map,s.DiskSnapshot());
            Check(s.Find(1).bio.militaryXP==440 && Write(s.Find(1).bio.graduation)==receipt,
                "Receipt and military XP survive a second reload");
            void Reject(Action<Settlement> corrupt)
            {
                var damaged=Settlement.Restore(map,s.DiskSnapshot());
                corrupt(damaged);
                bool rejected=false;
                try{Settlement.Restore(map,damaged.DiskSnapshot());}catch(InvalidDataException){rejected=true;}
                if(!rejected)throw new Exception("Accepted conflicting conversion");
            }
            Reject(x=>x.Find(1).bio.strength++);
            Reject(x=>x.Find(1).bio.graduation.bonus[0]++);
            Reject(x=>x.Find(1).bio.graduation.raw[0]++);
            Reject(x=>x.Find(1).bio.graduation.earned[1]++);
            Reject(x=>x.Find(1).bio.service=ServiceOrigin.Civilian);
            Reject(x=>x.serviceSchema=0);
            Reject(x=>x.Find(1).bio.history.Add(Job.Idle));
            Check(true,"Altered or replayed conversion receipts rejected");
            var hired=s.Find(5).bio;
            hired.job=Job.Archer;hired.history.Add(hired.job);hired.service=ServiceOrigin.Hired;
            Check(!s.Issue(5,CivilianOrder.AssignRole,Job.Lumber) && s.BeginCourse(5,Job.Melee),"A hired military record has no path to civilian work");
            Until(s,()=>hired.job==Job.Melee);
            Check(hired.service==ServiceOrigin.Hired && !hired.InheritanceApplied && hired.graduation.person==0,
                "Hired soldiers cannot receive civilian inheritance");
            s.Validate();
            foreach(bool east in new[]{false,true})PaidInheritance(east);
        }

        static void PaidInheritance(bool east)
        {
            var s=Crew(east);
            string side=Bank(east);
            Construct(s,Facility.Cottage);
            var grounds=Construct(s,Facility.TrainingGrounds);
            Check(s.Built(Facility.ArcheryRange)==0 && s.Built(Facility.LumberShed)==0 &&
                s.CourseGate(Job.Archer)!="",side+" melee route independent of ranged and the shed");
            Until(s,()=>s.ticks>=3000 && s.wood>=180,5000);
            int start=s.wood;
            Check(s.BeginCourse(3,Job.Melee) && s.heldWood==40 && s.wood==start-40 &&
                s.EstimatedLoss(s.Find(3))=="Unavailable","Idle founder can enroll immediately with no invented output estimate");
            Until(s,()=>s.Find(3).drillTicks>=300);
            int wallet=s.wood;
            Check(s.CancelCourse(3) && !s.CancelCourse(3) && s.wood==wallet+40 &&
                s.Find(3).bio.graduation.person==0 && !s.Find(3).Military,"Late cancellation releases a single fee without inheritance");

            var p=s.Find(2);
            Until(s,()=>p.load>0);
            var q=Inheritance.Preview(p.bio);
            int index=p.lastPaid;
            Check(s.EstimatedLoss(p).Contains("wood/min") && s.WorkersLeft(p)==1 &&
                s.Enroll(p.Id,Job.Melee,q) && p.load>0 && p.bio.graduation.person==0,
                side+" working forecast uses measured deposits and counts the other available Lumberjack");
            Until(s,()=>p.load==0);
            Check(p.lastPaid==index+1 && !s.Deposit(p) && p.Role==Job.Lumber,"Last receipt settled exactly once");
            if(p.confirmService)Check(s.ConfirmService(p.Id,Inheritance.Preview(p.bio)),"Revalidated changing quote");
            Until(s,()=>p.drillTicks>=20);
            var outcome=Inheritance.Preview(p.bio);
            int tuition=s.heldWood;
            string checkpoint=s.DiskSnapshot();
            s=Settlement.Restore(s.Map,checkpoint);
            p=s.Find(2);
            wallet=s.wood;
            Check(s.CancelProject(grounds.id) && s.heldWood==0 && s.wood==wallet+tuition &&
                !p.Enrolled && !p.Military && p.bio.graduation.person==0 &&
                p.bio.Attributes().SequenceEqual(outcome.before),"Yard loss returns worker with original attributes and tuition once");
            s=Settlement.Restore(s.Map,checkpoint);
            p=s.Find(2);
            int spent=s.spentWood;
            Until(s,()=>p.drillTicks==399);
            Check(p.bio.graduation.person==0 && s.spentWood==spent && s.heldWood==tuition,
                "Final pre-graduation state holds only the quoted tuition");
            s.Tick();
            Check(s.graduated==1 && p.Military && s.spentWood==spent+tuition && s.heldWood==0 &&
                p.bio.graduation.tuition==tuition && p.bio.graduation.bonus.SequenceEqual(outcome.bonus) &&
                p.bio.graduation.earned.SequenceEqual(outcome.earned) && p.bio.graduation.xp==outcome.xp &&
                p.bio.graduation.Total>0 && p.bio.militaryXP==0,"Melee tuition and inherited attributes commit together");
            var receipt=Write(p.bio.graduation);
            s=Settlement.Restore(s.Map,s.DiskSnapshot());
            Run(s,220);
            Check(s.graduated==1 && receipt==Write(s.Find(2).bio.graduation) && s.spentWood==spent+tuition,
                "Reload after graduation cannot spend twice");
            s.Validate();
            log.Add($"MEASURE {side} paid melee tuition {tuition}, award {string.Join("/",outcome.bonus)}, previous civilian XP {outcome.xp}, military XP {p.bio.militaryXP}");

            // Delivery crossing a rounded award boundary. Choose a real load
            // by watching Chopping's next change, with no altered rates or XP.
            s=Settlement.Start(Crownmere(),east:east,practice:true);
            p=s.Find(1);
            if(!s.Issue(1,CivilianOrder.AssignRole,Job.Lumber))throw new Exception("Opening");
            Run(s,Settlement.DutyTicks);
            int limit=s.ticks+6000;
            while(s.ticks<limit)
            {
                Until(s,()=>p.load>0,3000);
                q=Inheritance.Preview(p.bio);
                if(!s.Enroll(1,Job.Archer,q))throw new Exception("Start delivery test");
                Until(s,()=>p.load==0);
                if(p.confirmService)break;
                if(!s.CancelCourse(1))throw new Exception("Cancel forecast");
            }
            Check(p.confirmService && !s.ConfirmService(1,q) && s.PendingApproval==p &&
                p.drillTicks==0 && !p.Military && p.bio.graduation.person==0,"Stale cargo quote cannot authorize a changed bonus");
            s=Settlement.Restore(s.Map,s.DiskSnapshot());
            p=s.Find(1);
            Run(s,250);
            var fresh=Inheritance.Preview(p.bio);
            Check(s.PendingApproval==p && p.drillTicks==0 && !fresh.bonus.SequenceEqual(q.bonus) &&
                s.ConfirmService(1,fresh) && !s.ConfirmService(1,fresh),"Revised quote waits across reload and is accepted once");
            Until(s,()=>p.Military);
            Check(p.bio.graduation.bonus.SequenceEqual(fresh.bonus) && p.Role==Job.Archer,
                "Actual archer inheritance matches the refreshed quote");
            s.Validate();
            log.Add($"MEASURE {side} re-confirmation at delivery, {string.Join("/",q.bonus)} to {string.Join("/",fresh.bonus)}");
        }
    }
}
