using System;
using System.Linq;
using System.IO;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void ControlChecks()
        {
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
                s.commandSchema=0;
                bool refused=false;
                try{Settlement.Restore(map,s.DiskSnapshot());}catch(InvalidDataException){refused=true;}
                Check(refused,"A missing order schema cannot silently downgrade a current file");
            }
        }
    }
}
