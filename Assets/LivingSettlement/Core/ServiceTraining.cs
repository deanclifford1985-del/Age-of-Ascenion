using System;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Person
    {
        // Idle is the zero value in existing v1 snapshots. Keep the current job
        // until the person physically reaches the yard and finishes the course.
        public Job course;
        public int drillTicks, yard, tuition; // completed project ID + 1, zero for camp practice
        public bool Enrolled => course != Job.Idle;
        public bool Military => bio.InService;
    }

    public sealed partial class Settlement
    {
        // Practice duration in the optional training scenario. No economic charge,
        // training XP, objective deeds or promotion opportunities are generated.
        public const int CourseTicks=80;
        public bool practice;
        public int graduated;
        public int TrainingTicks=>practice?CourseTicks:rules.trainingSeconds*10;
        public int Tuition=>practice?0:rules.traineeWood;
        public static Facility College(Job trade)=>trade==Job.Archer?Facility.ArcheryRange:Facility.TrainingGrounds;

        public string CourseGate(Job trade)
        {
            if(!founded)return "Found the campsite first";
            if(!ValidCourse(trade))return "Unavailable";
            if(practice)return "";
            if(trade!=Job.Archer && trade!=Job.Melee)return "No course available";
            var type=College(trade);
            if(Built(type)==0)
            {
                string requires=Locked(type);
                return requires!=""?requires:"Build "+BuildingName(type);
            }
            if(wood<Tuition)return "Needs "+(Tuition-wood)+" more wood";
            return "";
        }

        public int DrillCenter(Person p)=>p.yard==0?Home:jobs[p.yard-1].cell;
        bool RightYard(Person p)
        {
            if(practice)return p.yard==0;
            if(p.yard<=0 || p.yard>jobs.Count || p.course!=Job.Archer && p.course!=Job.Melee)return false;
            var t=jobs[p.yard-1];
            return t.type==SiteType.Project && t.complete && !t.cancelled && t.facility==College(p.course);
        }

        // Only choose among buildings the settlement already owns. A worker
        // finishing a loaded trip retains priority over any training route.
        int FindYard(Person p,Job trade)
        {
            if(practice)return 0;
            int id=-1,best=int.MaxValue;
            paths.Search(this,p.cell);
            foreach(int i in projects)
            {
                var t=jobs[i];
                if(t.cancelled || !t.complete || t.facility!=College(trade) || !paths.Found(t.access))continue;
                int distance=paths.Cost(t.access);
                foreach(var other in people)if(other.yard==i+1)distance+=50;
                if(distance>=best)continue;
                best=distance;
                id=i+1;
            }
            return id;
        }

        partial void CloseDrillYard(Ticket t)
        {
            if(t.facility!=Facility.TrainingGrounds && t.facility!=Facility.ArcheryRange)return;
            foreach(var p in people)
                if(p.Enrolled && p.yard==t.id+1)CancelCourse(p.Id);
        }

        public static bool IsService(Job trade) => trade is Job.Melee or Job.Archer or Job.Caster or Job.Centaur;

        internal bool ValidCourse(Job trade) => IsService(trade) && (trade!=Job.Centaur || nation==Nation.Grove);

        public bool BeginCourse(int id, Job trade, bool bond=false)
        {
            var p=Find(id);
            if(!founded || map==null || p==null || DutyLeft(p)>0 || p.bio.dead || p.bio.commanding || p.Enrolled || p.Role==trade ||
                CourseGate(trade)!="" || bond!=(trade==Job.Centaur) || choices.Exists(c=>c.person==id && !c.deferred))
                return false;
            int yard=FindYard(p,trade);
            if(yard<0)return false;
            p.yard=yard;
            p.tuition=Tuition;
            wood-=p.tuition;
            heldWood+=p.tuition;
            ForgetInstructions(p);
            LeaveScout(p);
            ReleaseWork(p);
            p.firstTask=0;
            p.quotedBonus=Inheritance.Preview(p.bio).bonus;
            p.confirmService=false;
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
            if(p==null || !p.Enrolled)return false;
            ForgetInstructions(p);
            ReleaseWork(p);
            wood+=p.tuition;
            heldWood-=p.tuition;
            p.tuition=p.yard=0;
            WakeBuilders();
            p.course=Job.Idle;
            p.quotedBonus=Array.Empty<int>();
            p.confirmService=false;
            p.drillTicks=0;
            p.work=p.Military ? Work.Ready : p.Role==Job.Idle ? Work.Idle : Work.Planning;
            ResumeDuty(p);
            Log(p,"Training cancelled");
            return true;
        }

        internal bool DrillPlace(Person p,int cell)
        {
            if(!RightYard(p) || !KnownWalkable(cell) || map.Water(cell) || sitesByCell.ContainsKey(cell) ||
                Node(cell) is {complete:false})return false;
            int centre=DrillCenter(p);
            return Max(Abs(X(cell)-X(centre)),Abs(Z(cell)-Z(centre)))==2 &&
                !stores.Exists(s=>s.active && s.door==cell) &&
                !projects.Exists(i=>!jobs[i].cancelled && (jobs[i].access==cell ||
                    jobs[i].clearing && Inside(map,jobs[i].cell,cell)));
        }

        void PlanDrill(Person p)
        {
            // Use the existing weighted search and one-plan-per-tick budget. Never
            // occupy the shared unloading tile or reserve another person's station.
            paths.Search(this,p.cell);
            foreach(int cell in paths.reached)
            {
                if(!DrillPlace(p,cell))continue;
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
            if(!p.Enrolled || p.confirmService)return;
            if(!RightYard(p) || p.tuition!=Tuition || heldWood<p.tuition ||
                p.bio.dead || p.bio.commanding || !ValidCourse(p.course))
            {
                CancelCourse(p.Id);
                return;
            }
            if(p.load>0 || p.destination!=p.cell || !DrillPlace(p,p.cell))
            {
                Wait(p,"Training place changed");
                return;
            }
            if(p.drillTicks+1<TrainingTicks){p.drillTicks++;return;}
            Job trained=p.course;
            // The last drill is the single commit point. Outstanding shares
            // of a completed building can also change the original forecast.
            if(!p.Military)
            {
                var outcome=Inheritance.Preview(p.bio);
                if(QuoteChanged(p,outcome))
                {
                    p.confirmService=true;
                    p.blocked="Confirm the revised training offer";
                    return;
                }
                p.bio.Graduate(outcome,trained,ticks,p.tuition);
            }
            graduated++;
            heldWood-=p.tuition;
            spentWood+=p.tuition;
            p.tuition=p.yard=0;
            p.course=Job.Idle;
            p.quotedBonus=Array.Empty<int>();
            p.confirmService=false;
            p.drillTicks=0;
            ReleaseWork(p);
            p.bio.job=trained;
            p.bio.history.Add(trained);
            Outfit(p);
            p.work=Work.Ready;
            ResumeDuty(p);
            Log(p,trained==Job.Centaur?"Bonded with a grove spirit":"Completed "+trained+" training");
            RoleChanged?.Invoke(p.Id,trained);
        }
    }
}
