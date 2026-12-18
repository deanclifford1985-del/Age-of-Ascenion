using System;
using System.Linq;
using System.IO;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void ManualPriorities(bool east)
        {
            var map=Crownmere();
            var s=Settlement.Start(map,east:east);
            var p=s.Find(1);
            int a=s.jobs.First(t=>t.type==SiteType.Tree && s.PreviewAssignment(1,t.cell).Allowed).cell;
            int b=s.jobs.First(t=>t.type==SiteType.Tree && t.cell!=a && s.PreviewAssignment(1,t.cell).Allowed).cell;
            int berry=s.jobs.First(t=>t.type==SiteType.Berries && s.PreviewAssignment(1,t.cell).Allowed).cell;
            Check(s.OrderWork(1,a) && !s.OrderWork(1,berry,true) && p.Role==Job.Lumber && p.dutyUntil==3000 &&
                s.OrderWork(1,b,true) && s.MoveTo(1,s.Find(2).cell+map.n,true),"Queued work obeys profession gate");
            Until(s,()=>p.work==Work.Harvesting && p.workDone>0);
            var twin=Settlement.Restore(map,s.DiskSnapshot());
            Until(s,()=>p.trips>=2 && p.control==Autonomy.Autonomous);
            Run(twin,s.ticks-twin.ticks);
            Check(twin.Snapshot()==s.Snapshot() && p.dutyUntil==3000 && s.Node(a).remaining<s.rules.treeWood &&
                s.Node(b).remaining<s.rules.treeWood,"Each selected source gets one full trip before moving. Mid-cut replay matches");
            s=Settlement.Start(map,east:east);
            var site=SiteAt(s,Facility.LumberShed);
            s.Issue(1,CivilianOrder.AssignRole,Job.Lumber);
            Check(s.OrderWork(4,site.cell) && s.Find(4).Role==Job.Builder,"Order blueprint through the same gate");
            Until(s,()=>site.complete,1800);
            s.SetControl(1,Autonomy.Hold);
            Run(s,3);
            int count=s.completedProjects,paid=s.spentWood;
            Check(s.DamageBuilding(site.id,24) && s.OrderWork(4,site.cell) && !s.OrderWork(3,site.cell),
                "Only one Builder can claim a damaged building");
            Until(s,()=>site.damage<22);
            twin=Settlement.Restore(map,s.DiskSnapshot());
            int from=s.ticks;
            Until(s,()=>site.damage==0);
            Run(twin,s.ticks-from);
            Check(twin.Snapshot()==s.Snapshot() && paid==s.spentWood && count==s.completedProjects,
                "Repairs preserve construction credit and payment through reload");
            s.Validate();
            map=Crownmere();
            int i=Array.FindIndex(map.sites,l=>l.k=="Chest" && (l.x>80)==east);
            map.sites[i].x=east?139:21;
            map.sites[i].z=east?85:75;
            int cell=map.Site(map.sites[i]);
            s=Settlement.Start(map,east:east);
            p=s.Find(3);
            Check(!s.OrderSurvey(1,SurveyGoal.Investigate,cell) && s.Issue(3,CivilianOrder.AssignRole,Job.Scout) &&
                s.OrderSurvey(3,SurveyGoal.Investigate,cell) && s.MoveTo(3,s.HomeDoor,true,true),"Investigation followed by a home order");
            Until(s,()=>s.DecisionAt(i)!=null);
            Check(s.gold==0 && p.work==Work.Discovering && p.instructions.Count==2 &&
                !s.MoveTo(3,s.Home) && s.Later(i),"Report interrupts the queue without spending");
            s=Settlement.Restore(map,s.DiskSnapshot());
            p=s.Find(3);
            Until(s,()=>p.control==Autonomy.Autonomous);
            Check(s.Taxicab(p.cell,s.HomeDoor)<4 && s.DecisionAt(i).deferred && s.gold==0,
                "A deferred discovery retains its choice through return home");
            Check(s.OrderSurvey(3,SurveyGoal.Sweep,s.Home+10,12) && p.marker>0 &&
                s.SetControl(3,Autonomy.Hold) && p.marker==0,"Hold releases a survey claim");
            int place=p.cell;
            int pending=s.Mark(SurveyGoal.Sweep,s.Home,0,24);
            Run(s,50);
            Check(p.cell==place && p.marker==0 && s.SetControl(3,Autonomy.Autonomous),"Held Scout ignores new marker dispatch");
            s.Tick();
            Check(p.marker==pending && p.dutyUntil==3000,"Auto Explore accepts a pending survey without changing duty");
        }

        static void ControlChecks()
        {
            ManualPriorities(false);
            ManualPriorities(true);
            foreach(bool east in new[]{false,true})
            {
                var map=Crownmere();
                var s=Settlement.Start(map,east:east,practice:true);
                int Free(Person worker,int except=-1)
                {
                    var route=new KnownPaths(map.n);
                    route.Search(s,worker.cell);
                    return route.reached.First(i=>i!=except && s.Taxicab(worker.cell,i)>=5 &&
                        i!=s.HomeDoor && s.people.All(q=>q.cell!=i));
                }
                var p=s.Find(1);
                int a=Free(p),b=Free(p,a);
                string old=s.Snapshot();
                Check(!s.MoveTo(0,a) && !s.MoveTo(p.Id,-1) && !s.MoveTo(1,s.fog.Length) &&
                    old==s.Snapshot(),"Invalid movement has no side effects");
                Check(s.MoveTo(1,a) && p.work==Work.Moving && p.Next>=0 && p.destination==a &&
                    s.MoveTo(1,b,true) && p.instructions.Count==2 && p.destination==a,"Instant walk and Shift queue");
                s.RememberGroup(8,new[]{4,2,1,1,0,500});
                Run(s,2);
                var copy=Settlement.Restore(map,s.DiskSnapshot());
                Check(copy.RecallGroup(8).SequenceEqual(new[]{4,2,1}) && copy.Snapshot()==s.Snapshot(),
                    "Selection group stores only distinct living IDs. Save keeps pending waypoints and edge progress");
                Until(s,()=>p.cell==a);
                Until(s,()=>p.cell==b);
                Check(p.control==Autonomy.Directed && p.resumeTick==s.ticks+s.rules.resumeDelayTicks &&
                    p.Role==Job.Idle && p.dutyUntil==0,"Arrival starts the configurable delay without a profession");
                Run(s,s.rules.resumeDelayTicks);
                Run(copy,s.ticks-copy.ticks);
                Check(p.control==Autonomy.Autonomous && s.Snapshot()==copy.Snapshot(),"Movement replay deterministic through both arrivals");
                var tree=s.jobs.First(t=>t.type==SiteType.Tree && s.PreviewAssignment(1,t.cell).Allowed);
                Check(s.AssignFirst(1,tree.cell),"Assigned real wood source");
                Until(s,()=>p.load>0 && p.Next>=0);
                int load=p.load,batch=p.batch,deadline=p.dutyUntil;
                int goal=Free(p);
                Check(s.MoveTo(1,goal) && p.load==load && p.batch==batch && p.dutyUntil==deadline &&
                    s.woodDelivered==0 && !s.Issue(1,CivilianOrder.AssignRole,Job.Idle),"Move preserves sealed batch and profession lock");
                Until(s,()=>p.cell==goal);
                Check(s.SetControl(1,Autonomy.Hold) && !s.Issue(1,CivilianOrder.AssignRole,Job.Builder),"Hold prevents automatic departure");
                Run(s,100);
                s=Settlement.Restore(map,s.DiskSnapshot());
                p=s.Find(1);
                Check(p.cell==goal && p.control==Autonomy.Hold && p.load==load && p.dutyUntil==deadline &&
                    p.work==Work.Holding && p.trips==0 && s.wood==0 && s.SetControl(1,Autonomy.Autonomous),
                    "Hold survives a reload while carrying wood");
                Until(s,()=>p.trips>0);
                Check(s.woodDelivered==load && p.lastPaid==batch && !s.Deposit(p),"Delivery resumes exactly once after detour");
                s=Settlement.Start(map,east:east);
                int[] ids={1,2,3,4,5};
                int center=Free(s.Find(3));
                Check(s.MoveGroup(ids,center)==5 && s.people.Select(q=>q.destination).Distinct().Count()==5,
                    "Distinct reachable formation targets "+Bank(east));
                int collisions=0;
                for(int t=0;t<500 && s.people.Any(q=>q.control!=Autonomy.Autonomous);t++)
                {
                    s.Tick();
                    if(s.people.Select(q=>q.cell).Distinct().Count()<5)collisions++;
                }
                Check(collisions==0 && s.people.All(q=>s.Taxicab(q.cell,center)<=6 && q.work==Work.Idle),
                    $"Settled formation with no tile collisions ({collisions}) on {Bank(east)}");
                s.Validate();
                s=Settlement.Start(map,east:east);
                p=s.Find(2);
                int before=s.discovered,hidden=map.ID(east?113:47,map.home);
                Check(s.fog[hidden]==0 && s.MoveTo(2,hidden) && p.route.All(i=>s.fog[i]!=0) &&
                    p.Role==Job.Idle && s.discovered==before,"Fog click cannot see or assign a profession");
                Until(s,()=>p.control==Autonomy.Autonomous,1800);
                Check(s.discovered>before && s.fog[hidden]!=0 && s.Taxicab(p.cell,hidden)<6 && p.Role==Job.Idle,
                    "Move advances over newly observed ground without scouting duty");
                Check(s.MoveTo(2,s.Home) && s.SetControl(2,Autonomy.Directed) && p.Next<0 &&
                    p.work==Work.Pausing && p.Current==null,"Stop clears the rest of the route instantly");
                s.Validate();
                s=Settlement.Start(map,practice:true,east:east);
                Check(s.BeginCourse(1,Job.Melee),"Begin practice training");
                Until(s,()=>s.Find(1).drillTicks>4);
                p=s.Find(1);
                int drill=p.drillTicks;
                Check(s.MoveTo(1,Free(p)) && p.Enrolled && p.drillTicks==drill,"Trainee detour keeps course and progress");
                s=Settlement.Restore(map,s.DiskSnapshot());
                p=s.Find(1);
                Until(s,()=>p.Military);
                Check(s.MoveTo(1,Free(p)) && p.Military && p.bio.InheritanceApplied,"Graduate can take direct orders");
                Check(s.SetControl(3,Autonomy.Hold) && s.Issue(3,CivilianOrder.AssignRole,Job.Scout) &&
                    s.Find(3).control==Autonomy.Hold && s.Find(3).Next<0,"A profession change alone cannot release Hold");
                s.commandSchema=0;
                bool refused=false;
                try{Settlement.Restore(map,s.DiskSnapshot());}catch(InvalidDataException){refused=true;}
                Check(refused,"A missing order schema cannot silently downgrade a current file");
            }
        }
    }
}
