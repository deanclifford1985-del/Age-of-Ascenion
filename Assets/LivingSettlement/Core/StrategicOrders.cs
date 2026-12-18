using System;
using System.Collections.Generic;
using System.Linq;
using static System.Math;

namespace Ascension.Settlers
{
    public enum Mission { Defend, Patrol, Capture, Raid, Assault, Escort, Retreat, Regroup }

    [Serializable]
    public sealed class FieldOrder
    {
        public Mission task;
        public int leader,anchor,marker,ward,rally,retreat,depart,count,originalHealth,nextReview,
            aim=-1,phase,arrival=-1,revisions,focus,deadline,lastSeen=-1;
        public bool retiring,returned;
        public string decision="";
        public List<int> force=new List<int>();
        public List<int> route=new List<int>();
        public bool Contains(int id)=>leader==id || force.Contains(id);
    }

    public sealed partial class FieldCompany
    {
        public List<FieldOrder> orders=new List<FieldOrder>();
        public int alertUntil,regrouped,dispatches,nextCall,quiet,reacted;
        public string alert="";
        public FieldOrder Leading(int id)=>orders.Find(o=>o.leader==id);
        public FieldOrder Serving(int id)=>orders.Find(o=>o.Contains(id));
        public IEnumerable<Fighter> Officers=>units.Where(f=>f.Alive && f.Person.bio.commanding);
    }

    public sealed partial class Crossing
    {
        // A proposal can be discarded without touching an order or an XP ledger.
        // Rerun it on confirmation so a casualty cannot become a reinforcement.
        public bool Eligible(FieldCompany side,int leader,int id,int ward=0)
        {
            var f=side.Find(id);
            if(f==null || !f.Alive || id==leader || id==ward || f.Person.bio.commanding)return false;
            var other=side.Serving(id);
            return other==null || other.leader==leader;
        }

        public List<int> Recommend(FieldCompany side,int leader,Mission type,int cell,int ward=0)
        {
            var chief=side.Find(leader);
            var result=new List<int>();
            if(chief==null || !chief.Alive || chief.Person.bio.Capacity==0)return result;
            var bio=chief.Person.bio;
            int count=Min(bio.Capacity,Max(2,1+bio.leadership/6));
            // A weaker planner still mixes ranged and frontline troops.
            // Larger command capacity and discipline admit more soldiers.
            int front=0,archers=0;
            while(result.Count<count)
            {
                Fighter best=null;
                int high=int.MinValue;
                foreach(var f in side.units)
                {
                    if(result.Contains(f.id) || !Eligible(side,leader,f.id,ward))continue;
                    bool bow=f.stats.missile>0;
                    int rank=f.HealthPercent*bio.wisdom/100+f.Person.bio.loyalty/2+
                        f.Person.bio.MilitaryLevel+f.stats.physical+f.stats.magic;
                    if(f.Person.bio.loyalty<30)rank-=70;
                    if(type==Mission.Raid)rank+=f.stats.speed/4;
                    if(type==Mission.Escort && !bow)rank+=20;
                    if(type is Mission.Defend or Mission.Capture && bow)rank+=18;
                    if(bio.intelligence>=55)rank-=Min(70,side.Roster.Taxicab(f.Cell,chief.Cell))*2;
                    rank-=bow?archers*21:front*18;
                    if(rank>high){high=rank;best=f;}
                }
                if(best==null)break;
                result.Add(best.id);
                if(best.stats.missile>0)archers++;else front++;
            }
            return result;
        }

        public bool NeedConsent(FieldCompany side,int leader,IEnumerable<int> ids)
        {
            if(side.Find(leader)?.Person.bio.loyalty<30 && ids.Any())return true;
            foreach(int id in ids)
                if(side.Find(id)?.Person.bio.loyalty<30 && side.Leading(leader)?.force.Contains(id)!=true)return true;
            return false;
        }

        public int Post(FieldCompany side,int marker)
        {
            if(!OnField(marker))return -1;
            return Distance2(marker,Center)<=4?map.ID(80-4*side.Sign,80):Nearby(marker);
        }

        public void Route(FieldCompany side,Fighter officer,int target,List<int> path)
        {
            path.Clear();
            int goal=Post(side,target);
            if(officer==null || !officer.Alive || goal==-1)return;
            // Higher planning skill can price an alternate route around
            // observed enemies. Never consult hidden units or intentions.
            var b=officer.Person.bio;
            var g=side.Roster;
            Preview(side,officer.Cell,goal,path);
            if(b.intelligence<65 || path.Count<=4)return;
            var known=new HashSet<int>();
            foreach(var foe in Rival(side).units)
            {
                if(!foe.Alive || !side.Sees(foe.Cell) || Distance2(foe.Cell,goal)<16)continue;
                int r=b.wisdom>=70?2:1;
                for(int i=-r;i<=r;i++)for(int j=-r;j<=r;j++)
                    known.Add(foe.Cell+i+j*map.n);
            }
            if(known.Count==0)return;
            known.Remove(officer.Cell);
            g.paths.Search(g,officer.Cell,toward:goal,closed:known);
            if(g.paths.Found(goal) && g.paths.Cost(goal)<=(12+Max(3,b.wisdom/7))*path.Count)
                g.paths.CopyRoute(goal,path);
        }

        public int RallyTime(Fighter officer,Mission kind,int seconds,int count)
        {
            if(kind is Mission.Retreat or Mission.Regroup)return 0;
            // The meeting sets the maximum wait. An adept officer needs fewer
            // seconds to organise a short or well-led company.
            var b=officer.Person.bio;
            return Min(seconds*10,Max(0,5+count*3-b.leadership/4-b.intelligence/8));
        }

        public int ArrivalSeconds(FieldCompany side,Fighter officer,FieldOrder o)
        {
            var b=officer.Person.bio;
            if(b.intelligence<50)return o.route.Count*120/officer.stats.speed;
            int speed=officer.stats.speed;
            if(b.intelligence>=70)
                foreach(int id in o.force)speed=Min(speed,side.Find(id).stats.speed);
            int duration=0;
            foreach(int cell in o.route)duration+=(side.Roster.MoveCost(cell)*100+speed-1)/speed;
            return (duration+9)/10;
        }

        public FieldOrder Propose(FieldCompany side,int leader,Mission kind,int cell,
            IEnumerable<int> members,int seconds=3,int retreat=30,int escort=0)
        {
            if(side!=crown && side!=grove || members==null)return null;
            var chief=side.Find(leader);
            if(Finished || (uint)kind>7 || chief==null || !chief.Alive || chief.Person.bio.Capacity==0 ||
                seconds<0 || seconds>30 || retreat<0 || retreat>90)return null;
            if(kind==Mission.Escort)
            {
                var ward=side.Find(escort);
                if(ward==null || !ward.Alive || ward==chief)return null;
                cell=ward.Cell;
            }
            else escort=0;
            int anchor=chief.Cell;
            int marker=Post(side,cell);
            if(marker<0)return null;
            var o=new FieldOrder{leader=leader,task=kind,anchor=anchor,marker=marker,ward=escort,
                rally=seconds,retreat=retreat,originalHealth=chief.stats.health};
            foreach(int id in members)
            {
                if(o.force.Contains(id) || !Eligible(side,leader,id,escort) || o.force.Count>=chief.Person.bio.Capacity)return null;
                o.force.Add(id);
                o.originalHealth+=side.Find(id).stats.health;
            }
            o.count=o.force.Count+1;
            Route(side,chief,o.marker,o.route);
            o.depart=ticks+RallyTime(chief,kind,seconds,o.force.Count);
            return o;
        }

        public bool Deploy(FieldCompany side,FieldOrder plan,bool consent=false)
        {
            if(plan==null || Finished)return false;
            var o=Propose(side,plan.leader,plan.task,plan.marker,plan.force,plan.rally,plan.retreat,plan.ward);
            if(o==null || !consent && o.task!=Mission.Retreat && NeedConsent(side,o.leader,o.force))return false;
            RecallOrder(side,o.leader);
            side.orders.Add(o);
            side.dispatches++;
            foreach(var f in side.units)if(o.Contains(f.id))
            {
                f.ResetOrders();
                f.hold=true;
                f.reason="Forming up";
            }
            o.decision="Rallying the company";
            o.nextReview=o.depart;
            if(o.depart==ticks)ReviewOrder(side,o);
            return true;
        }

        void StandAt(Fighter f,string note)
        {
            if(!f.Alive)return;
            f.ResetOrders();
            f.hold=true;
            f.reason=note;
        }

        public bool RecallOrder(FieldCompany a,int leader)
        {
            var mission=a.Leading(leader);
            if(mission==null)return false;
            foreach(var f in a.units)if(mission.Contains(f.id))StandAt(f,"Recalled to direct control");
            a.orders.Remove(mission);
            return true;
        }

        partial void Detach(Fighter f)
        {
            var side=f.Army;
            var task=side.Serving(f.id);
            if(task==null)return;
            if(task.leader==f.id)
            {
                foreach(int id in task.force)StandAt(side.Find(id),"Recalled to direct control");
                side.orders.Remove(task);
                return;
            }
            task.force.Remove(f.id);
            task.originalHealth-=f.stats.health;
            task.count--;
        }

        partial void ReleaseCompany(Fighter leader)=>RecallOrder(leader.Army,leader.id);

        partial void FallenOfficer(Fighter casualty)
        {
            var side=casualty.Army;
            foreach(var mission in side.orders)
                if(mission.ward==casualty.id){mission.ward=0;mission.nextReview=ticks;}
            var order=side.Serving(casualty.id);
            if(order==null)return;
            if(order.leader!=casualty.id)
            {
                order.force.Remove(casualty.id);
                return;
            }
            side.orders.Remove(order);
            if(order.force.Count==0)return;
            int cell=Nearby(casualty.Cell-side.Sign*4);
            // The banner is gone. Issue just one visible rally, with no new
            // commander and no continuing ownership of survivors.
            Direct(side,order.force,FieldAction.FallBack,cell);
            side.alert=casualty.Person.Name+" fell. "+order.force.Count+" regroup under your control.";
            side.alertUntil=ticks+85;
            side.nextCall=Max(side.alertUntil,side.nextCall);
            side.regrouped+=order.force.Count;
        }
    }
}
