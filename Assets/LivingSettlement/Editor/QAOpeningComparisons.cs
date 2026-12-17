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

        // Branch only after recording the real Aggressive result. A late arrival
        // can supply the comparison but can never change the ten-minute row.
        sealed partial class OpeningTrial
        {
            public string FirstPaid()=>ArrivalState??
                throw new Exception("No paid arrival for comparison on "+side);

            string ContinuePlan(bool reload)
            {
                while(now<2*TrialTicks)
                {
                    if(reload && (now is 6000 or 7790 or 9401 or 11374))
                        s=Settlement.Restore(s.Map,s.DiskSnapshot());
                    Decide();
                    s.Tick();
                    Observe();
                    if(now%100==0)Review();
                }
                if((s.HomeTier==2)!=(keepDone>=0) || s.Built(Facility.Keep)>1)
                    throw new Exception("Keep tier mismatch");
                return Csv(side,Key,Seconds(now),Seconds(keepStart),Seconds(keepDone),Seconds(soldier),
                    paid,s.graduated,s.food,s.shortfall,s.wood,s.heldWood,s.gold,s.completedProjects,"identical");
            }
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
