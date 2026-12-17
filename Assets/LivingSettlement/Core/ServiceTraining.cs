using System;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Person
    {
        // Idle is the zero value in existing v1 snapshots. Keep the current job
        // until the person physically reaches the yard and finishes the course.
        public Job course;
        public int drillTicks;
        public bool Enrolled => course != Job.Idle;
        public bool Military => Settlement.IsService(Role);
    }

    public sealed partial class Settlement
    {
        // Practice duration in the optional training scenario. No economic charge,
        // training XP, objective deeds or promotion opportunities are generated.
        public const int CourseTicks=80;

        public static bool IsService(Job trade) => trade is Job.Melee or Job.Archer or Job.Caster or Job.Centaur;

        internal bool ValidCourse(Job trade) => IsService(trade) && (trade!=Job.Centaur || nation==Nation.Grove);

        public bool BeginCourse(int id, Job trade, bool bond=false)
        {
            var p=Find(id);
            if(!founded || map==null || p==null || p.bio.dead || p.bio.commanding || p.Enrolled || p.Role==trade ||
                !ValidCourse(trade) || bond!=(trade==Job.Centaur) || choices.Exists(c=>c.person==id))
                return false;
            LeaveScout(p);
            ReleaseWork(p);
            p.course=trade;
            p.drillTicks=0;
            p.work=Work.Planning;
            ResumeDuty(p);
            Log(p,"Enrolled for "+trade);
            return true;
        }

        public bool CancelCourse(int id)
        {
            var p=Find(id);
            if(p==null || !p.Enrolled || p.bio.dead)return false;
            ReleaseWork(p);
            p.course=Job.Idle;
            p.drillTicks=0;
            p.work=p.Military ? Work.Ready : p.Role==Job.Idle ? Work.Idle : Work.Planning;
            ResumeDuty(p);
            Log(p,"Training cancelled");
            return true;
        }

        internal bool DrillPlace(int cell) => KnownWalkable(cell) && !map.Water(cell) &&
            !sitesByCell.ContainsKey(cell) && Max(Abs(X(cell)-X(Home)),Abs(Z(cell)-Z(Home)))==2 &&
            !stores.Exists(s=>s.active && s.door==cell) && !projects.Exists(i=>jobs[i].Open && jobs[i].access==cell);

        void PlanDrill(Person p)
        {
            // Use the existing weighted search and one-plan-per-tick budget. Never
            // occupy the shared unloading tile or reserve another person's station.
            paths.Search(this,p.cell);
            foreach(int cell in paths.reached)
            {
                if(!DrillPlace(cell))continue;
                bool claimed=false;
                foreach(var other in people)
                {
                    if(other==p || other.bio.dead)continue;
                    if(other.cell==cell || other.Next==cell || other.destination==cell ||
                       other.ticket>=0 && jobs[other.ticket].access==cell){claimed=true;break;}
                }
                if(claimed)continue;
                Travel(p,Work.Mustering,cell,paths);
                return;
            }
            Wait(p,"No reachable training place");
        }

        void Drill(Person p)
        {
            if(!p.Enrolled || p.destination!=p.cell || !DrillPlace(p.cell))
            {
                Wait(p,"Training place changed");
                return;
            }
            if(++p.drillTicks<CourseTicks)return;
            Job trained=p.course;
            p.course=Job.Idle;
            p.drillTicks=0;
            ReleaseWork(p);
            p.bio.job=trained;
            p.bio.history.Add(trained);
            p.work=Work.Ready;
            ResumeDuty(p);
            Log(p,trained==Job.Centaur?"Bonded with a grove spirit":"Completed "+trained+" training");
            RoleChanged?.Invoke(p.Id,trained);
        }
    }
}
