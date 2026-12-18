using System;
using System.Linq;
using System.Collections.Generic;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void Courses()
        {
            foreach(bool east in new[]{false,true})
            {
                var s=Crew(east);
                Check(!s.practice && s.TrainingTicks==400 && s.Tuition==40 &&
                    !s.BeginCourse(1,Job.Melee) && !s.BeginCourse(5,Job.Archer) && !s.BeginCourse(5,Job.Caster) &&
                    !s.Issue(1,CivilianOrder.AssignRole,Job.Archer),
                    Bank(east)+" standard starting roles cannot bypass training");
                Construct(s,Facility.Cottage);
                Construct(s,Facility.LumberShed);
                var range=Construct(s,Facility.ArcheryRange);
                int rid=range.id;
                // Cheaper Cottages can finish the range before the first job commitment ends.
                Until(s,()=>s.DutyLeft(s.Find(2))==0 && s.wood>=80 && s.Find(2).load>0,5000);
                int balance=s.wood;
                int batch=s.Find(2).batch,prior=s.Find(2).bio.xp,load=s.Find(2).load;
                Check(s.BeginCourse(2,Job.Archer) && s.Find(2).load==load && s.heldWood==40 &&
                    s.wood==balance-40 && !s.BeginCourse(5,Job.Melee) && !s.BeginCourse(2,Job.Archer) &&
                    s.BeginCourse(3,Job.Archer) && s.heldWood==80 && s.Population==5 && s.FreeBeds==8,
                    "Archery opens independently. Two tuition reservations with cargo retained");
                s=Settlement.Restore(s.Map,s.DiskSnapshot());
                Until(s,()=>s.Find(2).work==Work.Drilling && s.Find(3).work==Work.Drilling);
                var archer=s.Find(2);
                Check(archer.yard==rid+1 && archer.cell!=s.Find(3).cell && s.DrillPlace(archer,archer.cell) &&
                    archer.load==0 && archer.lastPaid==batch && archer.bio.xp==prior+load*2 &&
                    !s.Deposit(archer),"Distinct drill places after exactly one productive delivery");
                int stock=s.wood;
                Check(s.CancelCourse(3) && !s.CancelCourse(3) && s.heldWood==40 && s.wood==stock+40 &&
                    s.Find(3).Role==Job.Idle && s.Find(3).bio.xp==0,"Voluntary cancellation releases exactly one fee");
                Run(s,95);
                s=Settlement.Restore(s.Map,s.DiskSnapshot());
                archer=s.Find(2);
                int ticks=400-archer.drillTicks;
                Run(s,ticks-1);
                Check(archer.Role==Job.Lumber && archer.drillTicks==399 && s.heldWood==40,
                    "Training progress and fee persist. No early qualification");
                s.Tick();
                Check(archer.Role==Job.Archer && archer.work==Work.Ready && s.heldWood==0 && s.Population==5 && s.FreeBeds==8 &&
                    s.graduated==1 && archer.bio.xp==prior+load*2 && archer.bio.stars==0 &&
                    archer.bio.InheritanceApplied && archer.bio.graduation.course==Job.Archer &&
                    archer.bio.graduation.Total>0 && archer.bio.graduation.tuition==40 && archer.bio.militaryXP==0 &&
                    archer.bio.history.SequenceEqual(new[]{Job.Idle,Job.Lumber,Job.Archer}),
                    "Exactly four hundred drill ticks. Civilian history, XP and rank stay separate");
                Check(!s.Issue(2,CivilianOrder.AssignRole,Job.Lumber) && archer.Military,"Graduates stay in service");
                var grounds=Construct(s,Facility.TrainingGrounds);
                int gid=grounds.id;
                Until(s,()=>s.wood>=120,7000);
                Rest(s);
                Assign(s,1,Job.Lumber);
                Run(s,Settlement.DutyTicks);
                Check(s.BeginCourse(5,Job.Melee) && s.BeginCourse(1,Job.Archer),"Both completed buildings can train concurrently");
                Until(s,()=>s.Find(5).drillTicks>12 && s.Find(1).drillTicks>12);
                s=Settlement.Restore(s.Map,s.DiskSnapshot());
                stock=s.wood;
                Check(s.Find(5).yard==gid+1 && s.Find(1).yard==rid+1 && s.CancelProject(rid) &&
                    !s.CancelProject(rid) && !s.Find(1).Enrolled && s.Find(1).Role==Job.Lumber &&
                    s.heldWood==40 && s.wood==stock+40 && s.Find(5).Enrolled,
                    "Range loss refunds only its own active trainee and restores the job");
                Assign(s,1,Job.Idle);
                s=Settlement.Restore(s.Map,s.DiskSnapshot());
                Until(s,()=>s.Find(5).Role==Job.Melee);
                Check(s.graduated==2 && s.heldWood==0 && s.spentWood==444 &&
                    s.Find(5).bio.xp==0 && !s.BeginCourse(1,Job.Archer) && s.BeginCourse(1,Job.Melee),
                    "Both paths qualify. No service rewards or training at a removed range");
                stock=s.wood;
                Assign(s,1,Job.Miner);
                Check(s.wood==stock+40 && !s.CancelCourse(1) && s.Find(1).Role==Job.Miner && s.heldWood==0,
                    "Switching work during a course refunds once");
                s.Validate();
                log.Add($"MEASURE {Bank(east)} paid courses {s.graduated}, training spend {s.graduated*s.Tuition}, construction spend {s.spentWood-s.graduated*s.Tuition}, held {s.heldWood}");
            }
        }
    }
}
