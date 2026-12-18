using System;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Person
    {
        public Disposition trait;
        public int reconsiderAt, nearbyUntil, lastChoice;
        public int choiceScore, choiceTime, choiceRisk, choiceCrowd, choiceLocal, choiceBoost, choiceStick;
        public int choiceTick, choicesSeen;
    }

    public sealed partial class Settlement
    {
        internal sealed class PathSample
        {
            internal long elapsed,cells;
            internal int count;
            internal double Milliseconds=>elapsed*1000.0/System.Diagnostics.Stopwatch.Frequency;
        }
        [NonSerialized] internal PathSample pathSample;
        public int mindSchema;
        public DecisionTuning Thinking=>rules.decisions;

        void RestoreMinds()
        {
            if(mindSchema!=0)return;
            foreach(var p in people)p.trait=Temperament(p.Id);
            mindSchema=1;
        }
        // A stable assignment. Mirrored starts and a reload must not reroll a resident.
        internal static Disposition Temperament(int id)=>(Disposition)((id-1)%7);
        public int Influence(Person p,Disposition trait)=>p.trait==trait?Thinking.traits[(int)trait]:0;
        bool Hungry=>food*60L<Demand*(long)Thinking.shortageSeconds;

        // Estimated time is physical. The following preferences only affect
        // willingness to take a job. They never grant items or accelerate XP.
        internal readonly struct Bid
        {
            internal readonly int score,millis,risk,crowd,boost,near,stick;
            internal Bid(float rate,float seconds,int danger,int traffic,int demand,int local,int persistence)
            {
                score=Max(1,(int)Round(rate*100000));
                millis=Max(1,(int)Round(seconds*1000));
                risk=danger;crowd=traffic;boost=demand;near=local;stick=persistence;
            }
        }

        int KnownRisk(Person p,int cell)
        {
            int risk=0;
            foreach(int site in guarded)
            {
                if(discoveries.Contains(site))continue;
                int d=Taxicab(cell,map.Site(map.sites[site]));
                if(d>=Thinking.knownDangerRadius)continue;
                risk=Max(risk,(Thinking.knownDangerRadius-d)*30/Thinking.knownDangerRadius);
            }
            if(risk==0)return 0;
            // Wisdom notices hazards. Will and courage moderate avoidance.
            return Max(0,risk*(85+p.bio.wisdom/2-p.bio.willpower/4+
                Influence(p,Disposition.Cautious)*4-Influence(p,Disposition.Courageous)*4)/100);
        }

        int Need(Person p,Ticket t,int amount,float time)
        {
            if(t.type==SiteType.Project)
            {
                int score=t.progress*55/BuildUnits+(t.paid>0?18:0);
                if(t.facility==Facility.Cottage && FreeBeds<=1)score+=55;
                if(t.facility==Facility.Farm && Hungry)score+=40;
                if(t.facility==Facility.Keep)score+=Influence(p,Disposition.Ambitious);
                return score;
            }
            if(t.type is SiteType.Stone or SiteType.Gold)
            {
                int stock=t.type==SiteType.Stone?stone:gold;
                int buffer=Thinking.mineralBuffer;
                return Max(0,buffer-stock)*30/buffer+Min(5,t.remaining/Max(1,amount));
            }
            if(t.type==SiteType.Tree)return ClearPriority(t)?65:0;
            if(!Hungry)return 0;
            // A shortage increases the relative value of a prompt delivery.
            return Max(0,36-(int)time)+Influence(p,Disposition.Protective);
        }

        internal Bid Evaluate(Person p,Ticket t,int stand,int amount,float estimated,float actual,float congestion)
        {
            int risk=KnownRisk(p,stand);
            int crowd=Max(0,(int)Round(congestion*10));
            int need=Need(p,t,amount,estimated);
            int local=ticks<p.nearbyUntil?Max(0,26-3*Taxicab(p.cell,stand)):0;
            // Comparing the incumbent against the challenger with this premium
            // is equivalent to requiring a minimum percentage improvement.
            int stick=p.lastChoice==t.id+1?Thinking.improvement+p.bio.willpower/25:0;
            int aptitude=Influence(p,Disposition.Industrious)*(estimated<16?1:0)
                +Influence(p,Disposition.Resourceful)*(t.remaining>0 && t.remaining<=amount?1:0)
                +Influence(p,Disposition.Ambitious)*(estimated>=16?1:0);
            if(t.type!=SiteType.Project && t.type!=SiteType.Tree && t.type!=SiteType.Stone && t.type!=SiteType.Gold &&
                Method(t.type)==p.lastFoodMethod)aptitude+=4;
            // Long routes are less taxing for a resident with greater endurance.
            float endurance=1+Min(35,estimated)*(100-p.bio.constitution)*.000018f;
            float utility=amount/Max(.1f,estimated)/endurance*(100+local+need+aptitude)/(100+risk)*(100+stick)*.01f;
            return new Bid(utility,actual,risk,crowd,need,local,stick);
        }

        void RecordChoice(Person p,Ticket ticket,Bid bid)
        {
            p.lastChoice=ticket.id+1;
            p.choiceTick=ticks;
            p.choicesSeen=p.evaluated;
            p.choiceScore=bid.score;
            p.choiceTime=bid.millis;
            p.choiceRisk=bid.risk;
            p.choiceCrowd=bid.crowd;
            p.choiceBoost=bid.boost;
            p.choiceLocal=bid.near;
            p.choiceStick=bid.stick;
            p.nearbyUntil=0;
        }

        // A pair of explicit, observable facts used by stock and scouting
        // planners. Existing productive work remains locked until an event.
        float TeamCost(Person p,float delay)=>delay*(1.13f-(p.bio.leadership+p.bio.loyalty)*.001f);
        internal int PlannerSlots=>1+(people.Count-1)/Thinking.unitsPerPlanner;

        bool ShouldPlan(Person p)
        {
            if(p.bio.dead || p.confirmService || p.work is not (Work.Waiting or Work.Planning) ||
                !DueAt(p.due,ticks) || p.control==Autonomy.Hold)return false;
            if(p.Current!=null && (p.Current.Travel || !p.Current.active))return false;
            return p.control==Autonomy.Directed || p.load>0 || p.firstTask!=0 || p.marker!=0 ||
                p.Enrolled || p.reconsiderAt<=ticks;
        }

        void PlanTurn()
        {
            int budget=PlannerSlots-(plannedThisTick?1:0);
            if(budget<=0)return;
            int start=nextPlanner;
            for(int offset=0;offset<people.Count;offset++)
            {
                int k=(offset+start)%people.Count;
                var p=people[k];
                if(!ShouldPlan(p))continue;
                nextPlanner=(k+1)%people.Count;
                p.reconsiderAt=ticks+Thinking.cooldownTicks;
                Decide(p);
                if(--budget==0)break;
            }
        }
    }
}
