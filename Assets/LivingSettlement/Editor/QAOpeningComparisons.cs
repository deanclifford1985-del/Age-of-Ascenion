using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        const string EnlistmentHeader="bank,case,founding_to_arrival_s,from_arrival_to_course_s,from_arrival_to_soldier_s,"+
            "military_s,worker_wood,all_wood_delivered,wood_left,held,spent_since_arrival,food_left,additional_shortage,"+
            "xp,chopping,award,total,estimate_before,refreshed,replay";

        // Independent default-price control. Wait for the yard so the three
        // assignments branch from exactly the same real sixth arrival.
        static string CourseControl(bool east)
        {
            var s=Settlement.Start(Crownmere(),east:east,wagon:true);
            if(!s.DeployWagon())throw new Exception("No wagon deployment");
            Run(s,Settlement.DeployDuration);
            Job[] trades={Job.Lumber,Job.Lumber,Job.Harvester,Job.Builder,Job.Scout};
            for(int i=0;i<trades.Length;i++)
                if(!s.Issue(i+1,CivilianOrder.AssignRole,trades[i]))throw new Exception("Initial assignment");
            void AdvanceUntil(Func<bool> ready)
            {
                for(int n=0;n<12000 && !ready();n++)
                {
                    s.Tick();
                    while(s.NextReport!=null)
                        if(!s.Later(s.NextReport.site))throw new Exception("Scout decision");
                }
                if(!ready())throw new Exception("Course control timed out");
            }
            var shed=RequestShed(s,east?146:14,east?79:81);
            AdvanceUntil(()=>shed.complete);
            var house=SiteAt(s,Facility.Cottage);
            AdvanceUntil(()=>house.complete);
            var yard=SiteAt(s,Facility.TrainingGrounds);
            AdvanceUntil(()=>yard.complete && s.CourseGate(Job.Melee)=="" && s.Quote.Allowed);
            if(!s.Recruit())throw new Exception("Control admission");
            AdvanceUntil(()=>s.Population==6);
            return s.DiskSnapshot();
        }

        static void CompareArrival(bool east,string state,List<string> rows)
        {
            var map=Crownmere();
            const int horizon=4200;
            foreach(string route in new[]{"Immediate","Lumber300","KeepWorking"})
            {
                string RunFork(bool reload,out string final)
                {
                    var s=Settlement.Restore(map,state);
                    int start=s.ticks,delivered=s.woodDelivered,spent=s.spentWood,missed=s.shortfall;
                    var p=s.Find(6);
                    if(s.paidArrivals!=1 || p.Role!=Job.Idle || p.bio.xp!=0 || p.Enrolled || s.DutyLeft(p)>0 ||
                        s.Welcomed!=0 || s.otherGold!=0 || s.east!=east || s.Built(Facility.TrainingGrounds)!=1)
                        throw new Exception("The compared resident is not an unassigned purchased arrival");
                    int enroll=-1,finish=-1,updates=0,earliest=route=="Immediate"?0:Settlement.DutyTicks;
                    string loss="Unavailable";
                    if(earliest>0 && !s.Issue(p.Id,CivilianOrder.AssignRole,Job.Lumber))
                        throw new Exception("No lumber job");
                    // Same existing orders, no new construction, admissions or
                    // discovery rewards. Only the sixth person's assignment varies.
                    for(int tick=0;tick<horizon;tick++)
                    {
                        if(reload && (tick is 197 or 1789 or 2999 or 3001 or 3289 or 3910))
                        {
                            s=Settlement.Restore(map,s.DiskSnapshot());
                            p=s.Find(6);
                        }
                        if(route=="Lumber300" && tick==2999 && (s.DutyLeft(p)!=1 ||
                            s.Enroll(6,Job.Melee,Inheritance.Preview(p.bio))))throw new Exception("Training bypass");
                        if(route!="KeepWorking" && tick>=earliest && enroll<0 && s.CourseGate(Job.Melee)=="")
                        {
                            loss=s.EstimatedLoss(p);
                            if(!s.Enroll(6,Job.Melee,Inheritance.Preview(p.bio)))throw new Exception("Arrival training rejected");
                            enroll=tick;
                        }
                        s.Tick();
                        while(s.NextReport!=null)
                            if(!s.Later(s.NextReport.site))throw new Exception("Failed to defer");
                        if(s.PendingApproval!=null)
                        {
                            if(s.PendingApproval!=p || !s.ConfirmService(6,Inheritance.Preview(p.bio)))throw new Exception("Updated price");
                            updates++;
                        }
                        if(p.Military && finish<0)finish=tick+1;
                    }
                    s.Validate();
                    Reconcile(s);
                    var b=p.bio;
                    if(!s.GoldBalanced || s.paidArrivals!=1 || s.Population!=6 ||
                        (route=="KeepWorking"?p.Military || b.InheritanceApplied:
                         !p.Military || !b.InheritanceApplied || b.graduation.tuition!=s.Tuition || b.militaryXP!=0 ||
                         b.graduation.tick!=start+finish || (route=="Immediate" && b.graduation.Total!=0)))
                        throw new InvalidDataException("Invalid enlistment comparison");
                    final=s.Snapshot();
                    return Csv(Bank(east),route,Seconds(start-Settlement.DeployDuration),Seconds(enroll),Seconds(finish),
                        Seconds(finish<0?0:horizon-finish),p.lifetimeWood,s.woodDelivered-delivered,s.wood,s.heldWood,
                        s.spentWood-spent,s.food,s.shortfall-missed,b.xp,b.Skill(Job.Lumber),
                        p.Military?string.Join("/",b.graduation.bonus):"NA",b.graduation.Total,loss,updates,"identical");
                }
                string first=RunFork(false,out string live);
                if(first!=RunFork(true,out string loaded) || loaded!=live)throw new Exception("Arrival replay "+route);
                rows.Add(first);
            }
        }
    }
}
