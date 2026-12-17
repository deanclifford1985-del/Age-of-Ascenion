using System;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Person
    {
        // Zero is the safe default for any pre-commitment resident.
        public int dutyUntil, firstTask;
        public bool suggestedMineral;
    }

    public readonly struct Assignment
    {
        public readonly Job role,method;
        public readonly string error,action;
        public readonly int ticket;
        public bool Offered=>role!=Job.Idle;
        public bool Allowed=>Offered && error=="";
        internal Assignment(Job role,string action,string error,int ticket=0,Job method=Job.Idle)
        {
            this.role=role;
            this.method=method;
            this.action=action;
            this.error=error;
            this.ticket=ticket;
        }
    }

    public sealed partial class Settlement
    {
        public const int DutyTicks=300*TicksPerSecond;
        public int DutyLeft(Person p)=>Max(0,p.dutyUntil-ticks);
        public string DutyClock(Person p)
        {
            int seconds=(DutyLeft(p)+TicksPerSecond-1)/TicksPerSecond;
            return $"{seconds/60:00}:{seconds%60:00}";
        }
        public string DutyNotice(Person p)=>Career.Profession(p.Role)+"  ·  "+DutyClock(p)+" remaining";
        public string RoleGate(Person p,Job role)
        {
            if(!founded || wagon)return "Found the campsite first";
            if(p==null || p.bio.dead || !Civilian(role))return "Unavailable";
            if(p.Military)return "Military service is permanent";
            if(p.bio.commanding)return "Currently in command";
            if(role!=p.Role && DutyLeft(p)>0)return DutyNotice(p);
            return "";
        }

        [NonSerialized] KnownPaths assignmentRoutes;

        // A known target is an initial priority. Pathfinding, tools, storage
        // and the next job remain the responsibility of the worker.
        Ticket PriorityAt(int cell)
        {
            foreach(int id in projects)
            {
                var t=jobs[id];
                if(t.cancelled || !Inside(map,t.cell,cell))continue;
                if(t.Open && !t.clearing)return t;
                if(t.complete && t.facility==Facility.Farm)return Field(t);
            }
            return Node(cell);
        }

        static Job TargetJob(Ticket t)=>t.type switch
        {
            SiteType.Project=>Job.Builder,
            SiteType.Tree=>Job.Lumber,
            SiteType.Stone or SiteType.Gold=>Job.Miner,
            _=>Method(t.type)!=Job.Idle?Job.Harvester:Job.Idle
        };

        bool HeldForAnother(Ticket t, Person self)
        {
            foreach(var other in people)
                if(other!=self && !other.bio.dead && other.firstTask==t.id+1)return true;
            return false;
        }

        bool StandFree(Person p,int stand)
        {
            foreach(var other in people)
                if(other!=p && !other.bio.dead && (other.ticket>=0 && jobs[other.ticket].access==stand ||
                    other.Enrolled && other.destination==stand))return false;
            return true;
        }

        string AccessFor(Person p,Ticket t,KnownPaths route,out int at,out Store store)
        {
            at=-1;store=null;
            if(!t.Open || t.clearing)return "Work is no longer available";
            if(t.owner!=0 && t.owner!=p.Id || HeldForAnother(t,p))return "Another worker has this task";
            if(t.type==SiteType.Project || t.type==SiteType.Crop)
            {
                if(!route.Found(t.access))return "No known path";
                if(!StandFree(p,t.access))return "Entrance in use";
                at=t.access;
                if(t.type==SiteType.Project)return "";
            }
            else
            {
                if(t.remaining<=0)return "Resource depleted";
                var need=Needs(t);
                if(need!="")return need;
                int best=int.MaxValue;
                for(int j=0;j<4;j++)
                {
                    int i=t.cell+(j==0?map.n:j==1?-map.n:j==2?1:-1);
                    if(!route.Found(i) || Taxicab(i,t.cell)!=1 || !StandFree(p,i) || route.Cost(i)>=best)continue;
                    at=i;
                    best=route.Cost(i);
                }
                if(at<0)return "No available approach";
            }
            store=Nearest(at,Product(t),out _,p);
            return store==null?"No reachable storage":"";
        }

        // The scouting preview consults known routes and the fog mask alone.
        bool ReachableFrontier(Person p,int cell)
        {
            PrepareUnknown(p);
            int limit=Taxicab(p.cell,cell)+2*radiusWidths.Length;
            foreach(int i in assignmentRoutes.reached)
                if(i!=p.cell && Taxicab(i,cell)<=limit && !DestinationInUse(p,i) && PotentialReveal(i)>0)
                    return true;
            return false;
        }

        public Assignment PreviewAssignment(int person,int cell)
        {
            if(map==null || !founded || (uint)cell>=fog.Length)return default;
            Person p=Find(person);
            if(p==null || p.bio.dead)return default;
            bool unknown=fog[cell]==0;
            Ticket t=unknown?null:PriorityAt(cell);
            if(!unknown && t==null)return default;
            Job role=unknown?Job.Scout:TargetJob(t);
            Job method=unknown?Job.Idle:Method(t.type);
            string action=unknown?"Scout  ·  explore circle":
                role==Job.Builder?"Builder  ·  "+DisplayName(t.facility):
                role==Job.Miner?"Miner  ·  "+t.type:
                role==Job.Harvester?"Harvester  ·  "+Career.SkillLabel(method):"Lumberjack  ·  fell tree";
            string reason=RoleGate(p,role);
            if(reason=="" && p.Enrolled)reason="Cancel training first";
            if(reason=="" && choices.Exists(c=>c.person==person && !c.deferred))reason="Resolve the report first";
            if(reason=="")
            {
                assignmentRoutes??=new KnownPaths(map.n);
                assignmentRoutes.Search(this,p.cell);
                if(unknown)
                {
                    if(!ReachableFrontier(p,cell))reason="No reachable frontier";
                }
                else reason=AccessFor(p,t,assignmentRoutes,out _,out _);
            }
            return new Assignment(role,action,reason,unknown?0:t.id+1,method);
        }

        public bool AssignFirst(int person,int cell)
        {
            // Recheck at click time. The hover result may predate a reservation.
            var intent=PreviewAssignment(person,cell);
            if(!intent.Allowed)return false;
            var p=Find(person);
            if(p.Role!=intent.role && !Issue(person,CivilianOrder.AssignRole,intent.role))return false;
            if(intent.role==Job.Scout)return Mark(SurveyGoal.Sweep,cell,person,24)!=0;
            if(p.Role==Job.Miner)
            {
                p.priority=jobs[intent.ticket-1].type==SiteType.Gold?Mining.Gold:Mining.Stone;
                p.suggestedMineral=true;
            }
            // A repeated click cannot consume a second reservation or reset work.
            if(p.ticket+1==intent.ticket || p.firstTask==intent.ticket)return true;
            if(p.load==0)
            {
                ReleaseWork(p);
                p.work=Work.Planning;
                ResumeDuty(p);
            }
            p.firstTask=intent.ticket;
            return true;
        }

        void ClearPriorityFor(Ticket t)
        {
            foreach(var p in people)if(p.firstTask==t.id+1)p.firstTask=0;
        }

        bool TryPriority(Person p)
        {
            if(p.firstTask==0)return false;
            var t=jobs[p.firstTask-1];
            paths.Search(this,p.cell);
            if(TargetJob(t)!=p.Role || AccessFor(p,t,paths,out int at,out Store store)!="")
            {
                p.firstTask=0;
                return false;
            }
            // A growing field can wait while the Harvester works elsewhere.
            if(t.ripeTick>ticks)return false;
            if(t.type==SiteType.Project && !Fund(t))return false;
            p.firstTask=0;
            if(!Reserve(p,t,at))return false;
            p.reason="First priority";
            if(store!=null)
            {
                p.store=store.id;
                bool planting=t.type==SiteType.Crop && t.ripeTick==0;
                p.workNeeded=planting ? FoodWork(p,t,0,true) : LaborSeconds(p,t.type,Batch(p,t));
                p.reason+="  ·  "+store.Name;
            }
            Log(p,p.reason+" at "+Tile(t.cell));
            Travel(p,Work.Approach,at,paths);
            return true;
        }
    }
}
