using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        // All assignments in these scenarios go through the live command gates.
        static void Commitments()
        {
            foreach(bool east in new[]{false,true})
            {
                string bank=Bank(east);
                var map=Crownmere();
                var s=Settlement.Start(map,east:east,practice:true);
                var p=s.Find(1);
                var trees=s.jobs.Where(t=>t.type==SiteType.Tree && s.PreviewAssignment(1,t.cell).Allowed).Take(3).ToArray();
                int first=trees[0].cell,second=trees[1].cell;
                int berry=s.jobs.First(t=>t.type==SiteType.Berries && s.PreviewAssignment(1,t.cell).Allowed).cell;
                string before=s.Snapshot();
                var offer=s.PreviewAssignment(1,first);
                Check(offer.role==Job.Lumber && offer.Allowed && !s.AssignFirst(0,first) && !s.AssignFirst(1,-1) &&
                    !s.AssignFirst(1,s.Home) && before==s.Snapshot(),bank+" preview and invalid clicks leave the village unchanged");
                Check(s.AssignFirst(1,first) && s.DutyClock(p)=="05:00" && s.DutyLeft(p)==3000 &&
                    !s.AssignFirst(2,first) && s.Find(2).Role==Job.Idle && s.Find(2).dutyUntil==0,
                    bank+" one click assigns and holds an unclaimed tree before planning");
                s.Tick();
                Check(p.ticket==trees[0].id && s.AssignFirst(1,second) && p.firstTask==trees[1].id+1 &&
                    trees[0].owner==0 && p.dutyUntil==3000 && p.bio.history.Count==2,
                    "Same-job retarget releases old reservation without renewing commitment");
                s=Settlement.Restore(map,s.DiskSnapshot());
                p=s.Find(1);
                Until(s,()=>p.work==Work.Harvesting);
                s.Tick();
                before=s.Snapshot();
                Check(s.AssignFirst(1,second) && s.jobs[p.ticket].cell==second && p.workDone>0 &&
                    !s.Issue(1,CivilianOrder.AssignRole,Job.Idle) && !s.Issue(1,CivilianOrder.AssignRole,Job.Miner) &&
                    !s.BeginCourse(1,Job.Melee) && !s.CancelCourse(1) && !s.AssignFirst(1,berry) &&
                    s.PreviewAssignment(1,berry).error.Contains(s.DutyClock(p)) && before==s.Snapshot(),
                    "Repeat clicks, Idle, different jobs and course attempts cannot reset a cut or the timer");
                Until(s,()=>p.load>0);
                int carried=p.load;
                Check(s.AssignFirst(1,first) && p.load==carried && p.firstTask!=0,"Same job retarget keeps sealed load");
                s=Settlement.Restore(map,s.DiskSnapshot());
                p=s.Find(1);
                Until(s,()=>p.ticket>=0);
                Check(s.jobs[p.ticket].cell==first && p.trips==1 && p.bio.xp==2*carried &&
                    s.wood==carried && !s.Deposit(p),"After reload deliver once before the chosen tree");
                Run(s,1500-s.ticks);
                s=Settlement.Restore(map,s.DiskSnapshot());
                p=s.Find(1);
                Check(s.DutyClock(p)=="02:30" && s.DutyLeft(p)==1500,"Mid-lock reload preserves remaining time");
                Run(s,1499);
                Check(s.ticks==2999 && s.DutyClock(p)=="00:01" && !s.AssignFirst(1,berry) &&
                    !s.BeginCourse(1,Job.Archer) && !s.Issue(1,CivilianOrder.AssignRole,Job.Idle),
                    "299.9 seconds still blocks assignment, training and Idle");
                s.Tick();
                Check(s.DutyClock(p)=="00:00" && p.Role==Job.Lumber && p.work!=Work.Idle &&
                    s.AssignFirst(1,berry) && p.dutyUntil==6000 && p.Role==Job.Harvester,
                    "Exactly 300 seconds permits the next job and starts a fresh commitment");
                Until(s,()=>p.ticket>=0);
                Check(s.jobs[p.ticket].cell==berry && p.bio.history.Count==3,"Priority follows any in-flight delivery");
                s.Validate();
                log.Add($"MEASURE {bank} first legal context switch 300.0s, {p.lifetimeWood} wood delivered, {p.trips} trips");

                s=Settlement.Start(map,east:east);
                int fog=map.ID(80,80);
                Check(s.fog[fog]==0 && !s.PreviewAssignment(1,fog).Offered && !s.AssignFirst(1,fog) &&
                    s.Find(1).Role==Job.Idle && s.Issue(1,CivilianOrder.AssignRole,Job.Scout) &&
                    s.Mark(SurveyGoal.Sweep,fog,1,24)!=0 && s.orders.Single().radius==24 && s.orders[0].goal==SurveyGoal.Sweep &&
                    s.fog[fog]==0 && s.Find(1).marker!=0 && s.CancelMarker(s.Find(1).marker) &&
                    s.DutyLeft(s.Find(1))==3000 && !s.AssignFirst(1,first),
                    "Unknown terrain never sets a profession. Cancelling an explicit survey preserves Scout duty");
                s=Settlement.Start(map,east:east);
                var site=SiteAt(s,Facility.LumberShed);
                Check(s.AssignFirst(4,site.cell) && s.Find(4).Role==Job.Builder && s.Find(4).firstTask==site.id+1 &&
                    s.CancelProject(site.id) && s.Find(4).firstTask==0 && s.DutyLeft(s.Find(4))==3000 &&
                    !s.Issue(4,CivilianOrder.AssignRole,Job.Idle),"Cancelled blueprint releases the priority and keeps the profession");
                s.Validate();
                DutyResources(east);
                Stranded(east);
            }
        }

        static void DutyResources(bool east)
        {
            var s=Settlement.Start(Crownmere(),east:east);
            int Target(SiteType kind)=>s.jobs.First(t=>t.type==kind && s.PreviewAssignment(kind is SiteType.Gold or SiteType.Stone?3:2,t.cell).Allowed).cell;
            int bush=Target(SiteType.Berries);
            s.Illuminate(s.Home,75,true);
            int fish=Target(SiteType.Fish),game=Target(SiteType.Deer);
            Check(s.AssignFirst(2,bush) && s.Find(2).Role==Job.Harvester,"A real berry patch offers Harvesting");
            Run(s,3);
            var a=s.Find(2);
            s.rules.noFishingTackle=true;
            string before=s.Snapshot();
            Check(!s.AssignFirst(2,fish) && s.PreviewAssignment(2,fish).error.Contains("tackle") &&
                before==s.Snapshot(),"Missing equipment keeps previous reservation and path");
            s.rules.noFishingTackle=false;
            Check(s.AssignFirst(2,fish) && s.PreviewAssignment(2,fish).method==Job.Fisher,"Fishing is the next priority");
            Until(s,()=>a.ticket>=0);
            Check(s.jobs[a.ticket].cell==fish && s.AssignFirst(2,game) && s.DutyLeft(a)==3000-s.ticks &&
                a.bio.history.Count==2,"Fishing to hunting is free without restarting the lock");
            Until(s,()=>a.ticket>=0);
            Check(s.jobs[a.ticket].cell==game,"A specific observed herd is tracked");
            int gold=Target(SiteType.Gold),rock=Target(SiteType.Stone);
            Check(s.AssignFirst(3,rock) && s.Find(3).priority==Mining.Stone && s.AssignFirst(3,gold) &&
                s.Find(3).priority==Mining.Gold && s.Find(3).bio.history.Count==2,"Miner priority changes in the same profession");
            Until(s,()=>s.Find(3).ticket>=0);
            Check(s.jobs[s.Find(3).ticket].cell==gold,"The chosen vein takes precedence over closer deposits");
            s.Validate();

            s=Crew(east);
            var farm=Construct(s,Facility.Farm);
            var field=s.Field(farm);
            Check(s.AssignFirst(3,farm.cell) && s.Find(3).Role==Job.Harvester && s.Find(3).firstTask==field.id+1 &&
                s.PreviewAssignment(3,farm.cell).method==Job.Farmer,"Completed farm offers its linked crop");
            Until(s,()=>field.ripeTick!=0);
            Check(s.DutyLeft(s.Find(3))>0 && field.owner==0,"First priority plants and yields to automatic work");
            s.Validate();
        }

        static void Stranded(bool east)
        {
            foreach(Job trade in new[]{Job.Builder,Job.Miner,Job.Lumber,Job.Harvester,Job.Scout})
            {
                var s=Settlement.Start(Crownmere(),east:east);
                foreach(var p in s.people)
                    if(!s.Issue(p.Id,CivilianOrder.AssignRole,trade))throw new Exception("Starting job");
                int waiting=0;
                while(s.ticks<Settlement.DutyTicks)
                {
                    waiting+=s.people.Count(p=>p.work is Work.Idle or Work.Waiting);
                    s.Tick();
                    while(s.NextReport!=null)
                        if(!s.Later(s.NextReport.site))throw new Exception("Report deferral");
                    if(s.ticks==1500)s=Settlement.Restore(s.Map,s.DiskSnapshot());
                    if(s.ticks==2999 && s.people.Any(p=>s.Issue(p.Id,CivilianOrder.AssignRole,Job.Idle)))
                        throw new Exception("Early release");
                }
                Check(s.people.All(p=>p.Role==trade && s.DutyLeft(p)==0) &&
                    s.Issue(1,CivilianOrder.AssignRole,trade==Job.Harvester?Job.Lumber:Job.Harvester) &&
                    s.FoodBalanced && s.GoldBalanced,Bank(east)+" five "+trade+" can recover at 300 seconds");
                s.Validate();
                log.Add($"MEASURE {Bank(east)} five {trade}, {waiting/10.0:F1} of 1500 worker seconds idle or waiting, {s.woodDelivered} wood, {s.foodDelivered} food, {s.shortfall} unfed, {s.discovered} known cells");
            }
        }
    }
}
