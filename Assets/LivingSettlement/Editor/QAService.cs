using System;
using System.Linq;
using System.IO;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void Service()
        {
            var world=Crownmere();
            var s=Settlement.Start(world,practice:true);
            Assign(s,2,Job.Lumber);
            Until(s,()=>s.Find(2).load>0);
            var p=s.Find(2);
            Check(!s.BeginCourse(2,Job.Melee) && s.DutyLeft(p)>0,"Training rejects an active civilian commitment");
            p.dutyUntil=0; // legacy first-load fixture
            int load=p.load,first=p.batch;
            Check(load>0 && !s.BeginCourse(2,Job.Centaur,true) && !s.BeginCourse(2,Job.Miner) &&
                !s.BeginCourse(2,Job.Melee,true) && s.BeginCourse(2,Job.Melee) && !s.BeginCourse(2,Job.Caster) &&
                p.load==load && p.Role==Job.Lumber && !s.ChangeCommand(2,false,true),
                "A valid course reserves one place in the career, rejects duplicate or cross-faction requests and keeps cargo");
            s=Settlement.Restore(world,s.Snapshot());
            p=s.Find(2);
            Until(s,()=>p.work==Work.Drilling);
            Check(p.trips==1 && p.lastPaid==first && p.load==0 && s.wood==load && s.FoodBalanced && s.foodDelivered==0 &&
                p.bio.training[(int)Job.Lumber]==load*2 && !s.Deposit(p) && p.cell!=s.HomeDoor,
                $"A trainee delivers once, receives only the Lumber XP and clears the unloading lane ({p.trips}, {p.lastPaid} vs {first}, load {p.load} carry {load}, wood {s.wood}, food {s.foodDelivered}, balance {s.FoodBalanced}, XP {p.bio.training[(int)Job.Lumber]}, at {p.cell} vs {s.HomeDoor})");
            for(int i=0;i<25;i++)s.Tick();
            int left=Settlement.CourseTicks-p.drillTicks;
            Check(left>0 && left<Settlement.CourseTicks && p.Role==Job.Lumber,
                "Current profession remains active in the record until completion");
            s=Settlement.Restore(world,s.Snapshot());
            p=s.Find(2);
            int updates=0;
            s.RoleChanged+=(id,job)=>{if(id==2)updates++;};
            for(int i=0;i<left;i++)s.Tick();
            var identity=p.bio;
            Check(p.Military && p.Role==Job.Melee && !p.Enrolled && p.work==Work.Ready && updates==1 &&
                p.bio.stars==0 && p.bio.title==Hero.None && p.bio.xp==2*load && p.bio.potential==52 &&
                p.bio.name=="Bram" && p.bio.history.SequenceEqual(new[]{Job.Idle,Job.Lumber,Job.Melee}) &&
                !s.BeginCourse(2,Job.Melee) && !s.CancelCourse(2),"A saved melee course qualifies Bram exactly once without a star, title or XP gain");
            foreach(Job job in new[]{Job.Archer,Job.Caster})
            {
                Check(s.BeginCourse(2,job),"Enroll veteran in "+job);
                Until(s,()=>!p.Enrolled);
            }
            Check(p.Role==Job.Caster && updates==3 && p.bio==identity && p.bio.xp==load*2 && s.Population==5 &&
                p.bio.history.Count==5 && !s.Issue(2,CivilianOrder.Move) && !s.Issue(2,CivilianOrder.AssignRole,Job.Melee),
                "Ranged and caster courses retain one career with no command or direct order bypass");
            // Set an earned veteran state without changing game tuning.
            p.bio.militaryXP=420;p.bio.leadership=55;p.bio.title=Hero.Orin;
            Check(s.ChangeCommand(2,false,true) && !s.BeginCourse(2,Job.Archer) && s.ChangeCommand(2,true,false) &&
                p.work==Work.Ready && s.BeginCourse(2,Job.Archer),"Stand down into reserve before changing career");
            Until(s,()=>p.drillTicks>0);
            Check(s.CancelCourse(2) && !s.CancelCourse(2) && !p.Enrolled && p.Role==Job.Caster &&
                p.bio.history.Count==5 && p.work==Work.Ready && updates==3,"Cancellation preserves previous service, history and presentation");
            Check(!s.Issue(2,CivilianOrder.AssignRole,Job.Lumber) && !s.Issue(2,CivilianOrder.AssignRole,Job.Idle) &&
                p.bio==identity && p.bio.training[(int)Job.Lumber]==load*2 && p.bio.stars==1 &&
                p.bio.title==Hero.Orin && !p.bio.commanding && p.bio.names[0]=="Bram",
                "Permanent reserve duty preserves prior trade, hero identity and earned command rank");
            s=Settlement.Start(world,east:true,practice:true);
            for(int i=1;i<=5;i++)if(!s.BeginCourse(i,(Job)(8+i%3)))throw new Exception("Concurrent drill start");
            Until(s,()=>s.people.All(a=>a.work==Work.Drilling));
            Check(s.people.Select(a=>a.destination).Distinct().Count()==5 &&
                s.people.All(a=>a.cell!=s.HomeDoor && a.cell==a.destination),
                "Five simultaneous trainees find five distinct reachable places on the opposite bank");
            s.Find(1).drillTicks=Settlement.CourseTicks;
            bool invalid=false;
            try{Settlement.Restore(world,s.Snapshot());}catch(InvalidDataException){invalid=true;}
            Check(invalid,"A save cannot credit an overrun course twice");
            s=Settlement.Start(world,Nation.Grove,practice:true);
            Assign(s,4,Job.Builder);
            Run(s,Settlement.DutyTicks);
            Check(!s.BeginCourse(4,Job.Centaur) && s.BeginCourse(4,Job.Centaur,true) &&
                !s.Issue(4,CivilianOrder.Waypoint),"Grove cavalry require the spirit bond, with no civilian movement orders");
            Until(s,()=>s.Find(4).Military);
            s=Settlement.Restore(world,s.Snapshot());
            Check(s.Find(4).Role==Job.Centaur && s.Find(4).bio.name=="Edric" && s.Find(4).bio.history.Contains(Job.Builder),
                "Centaur ceremony preserves the Grove person's history");
            s=Settlement.Start(world,practice:true);
            Assign(s,1,Job.Builder);
            Run(s,Settlement.DutyTicks);p=s.Find(1);p.plans=0;
            for(int z=-2;z<=2;z++)for(int x=-2;x<=2;x++)
                if(Math.Max(Math.Abs(x),Math.Abs(z))==2)s.obstacles[s.Home+z*world.n+x]=true;
            s.BeginCourse(1,Job.Caster);
            for(int i=0;i<81;i++)s.Tick();
            Check(s.Find(1).work==Work.Waiting && s.Find(1).blocked.Contains("training") && s.Find(1).plans<=6 &&
                s.Issue(1,CivilianOrder.AssignRole,Job.Builder) && !s.Find(1).Enrolled,
                "Blocked training backs off and restoring the same civilian role cancels the course");
        }
    }
}
