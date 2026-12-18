using System;
using System.Collections.Generic;
using static System.Math;

namespace Ascension.Settlers
{
    public enum SurveyGoal { Visit, Sweep, Investigate }

    [Serializable]
    public sealed class Directive
    {
        public int id, cell, preferred, site, radius, failures, retryTick, mapped, total, band;
        public SurveyGoal goal;
        // A blocked volunteer sits out the current attempt while the remaining
        // sector workers keep searching. Persist this across mid-sweep saves.
        public List<int> blockedScouts=new List<int>();
        public bool Inaccessible => failures >= 3;
        public int Percent => total==0 ? 0 : mapped*100/total;
        public string Label => goal==SurveyGoal.Sweep ? $"Search {radius} tiles" :
            goal==SurveyGoal.Visit ? "Visit marker" : "Investigate";
    }

    public sealed partial class Person
    {
        // 0 means no assignment. Site references here are one-based for older saves.
        public int marker, lookingFor, sweepTarget, stalledAt;
    }

    public sealed partial class Settlement
    {
        public List<Directive> orders = new List<Directive>();
        public int lastMarker;
        public string surveyNote="";
        public static bool CanScout(Person p) => p!=null && p.Role==Job.Scout &&
            !p.bio.commanding && !p.bio.dead && !p.Enrolled;
        public Directive Order(int id)
        {
            if(id>0)foreach(var m in orders)if(m.id==id)return m;
            return null;
        }

        public int KnownEncounter(int cell)
        {
            if((uint)cell>=fog.Length || fog[cell]==0 || !sitesByCell.TryGetValue(cell,out int i) ||
                discoveries.Contains(i))return -1;
            return IsEncounter(map.sites[i].k) ? i : -1;
        }

        internal static bool IsEncounter(string kind) => kind is "Chest" or "Crypt" or "Ruins" or "Refugees";

        public int AssignedScouts(Directive m)
        {
            int count=0;
            foreach(var p in people)if(p.marker==m.id && CanScout(p))count++;
            return count;
        }

        public string MarkerStatus(Directive m)
        {
            if(m.Inaccessible)return "Inaccessible • retry or cancel";
            if(m.retryTick>ticks)return $"Path blocked • retry {m.failures}/3";
            int count=AssignedScouts(m);
            if(count==0)return "Pending • needs a Scout";
            if(count>1)return count+" Scouts • split sectors";
            foreach(var p in people)if(p.marker==m.id)
                return p.Name+(p.work==Work.Discovering?" • decision pending":p.load>0?" • delivering first":"");
            return "Pending";
        }

        // This command accepts survey objectives only. A selected non-Scout is
        // rejected by this API. The UI submits 0 for a settlement-wide request.
        public int Mark(SurveyGoal goal,int cell,int scout=0,int radius=24)
        {
            if(!founded || (uint)cell>=fog.Length || (uint)goal>(uint)SurveyGoal.Investigate ||
                scout!=0 && !CanScout(Find(scout)) || goal==SurveyGoal.Sweep && (radius<6 || radius>48))return 0;
            int site=goal==SurveyGoal.Investigate?KnownEncounter(cell):-1;
            if(goal==SurveyGoal.Investigate && (site<0 || PendingSite(site)))return 0;
            foreach(var existing in orders)
                if(existing.cell==cell && existing.goal==goal && (goal!=SurveyGoal.Sweep || existing.radius==radius))
                {
                    if(existing.Inaccessible)RetryMarker(existing.id);
                    if(scout!=0 && Find(scout).marker!=existing.id)
                    {
                        var chosen=Find(scout);
                        if(chosen.marker>0)CancelMarker(chosen.marker);
                        if(goal!=SurveyGoal.Sweep)ReleaseClaims(existing);
                        existing.preferred=scout;
                        Take(chosen,existing);
                    }
                    return existing.id;
                }
            if(scout!=0 && Find(scout).marker>0) CancelMarker(Find(scout).marker);
            var m=new Directive {id=++lastMarker, goal=goal, preferred=scout, site=site, cell=cell,
                radius=goal==SurveyGoal.Sweep?radius:0};
            orders.Add(m);
            if(goal==SurveyGoal.Investigate)
                foreach(var p in people)if(p.lookingFor==site+1)ResetScoutPath(p);
            if(m.radius>0) Measure(m);
            if(scout!=0)Take(Find(scout),m);
            Dispatch();
            surveyNote=m.Label+" • "+MarkerStatus(m);
            return m.id;
        }

        void ResetScoutPath(Person p)
        {
            p.sweepTarget=p.lookingFor=p.stalledAt=0;
            if(p.load!=0 || !CanScout(p) || p.work==Work.Discovering)return;
            ReleaseWork(p);
            p.work=Work.Planning;
            p.blocked="";
            p.due=clock;
        }

        void Take(Person p, Directive m)
        {
            ResetScoutPath(p);
            m.blockedScouts.Remove(p.Id);
            p.marker=m.id;
        }

        void ReleaseClaims(Directive m)
        {
            foreach(var p in people)if(p.marker==m.id)
            {
                p.marker=0;
                ResetScoutPath(p);
            }
        }

        void LeaveScout(Person p)
        {
            var m=Order(p.marker);
            if(m!=null && m.preferred==p.Id)m.preferred=0;
            p.marker=p.lookingFor=p.sweepTarget=p.stalledAt=0;
        }

        public bool CancelMarker(int id)
        {
            var m=Order(id);
            if(m==null)return false;
            ReleaseClaims(m);
            orders.Remove(m);
            surveyNote="Marker cancelled • automatic scouting";
            return true;
        }

        public bool RetryMarker(int id)
        {
            var m=Order(id);
            if(m==null || !m.Inaccessible)return false;
            m.failures=m.retryTick=0;
            Dispatch();
            return true;
        }

        void FinishMarker(Directive m,string result)
        {
            ReleaseClaims(m);
            orders.Remove(m);
            surveyNote=result;
        }

        void PathFailure(Person p,Directive m)
        {
            if(m==null)return;
            LeaveScout(p);
            ResetScoutPath(p);
            if(AssignedScouts(m)>0)
            {
                m.blockedScouts.Add(p.Id);
                return;
            }
            m.blockedScouts.Clear();
            m.failures++;
            m.retryTick=ticks+10*m.failures;
            surveyNote=m.Label+" • "+MarkerStatus(m);
        }

        // First give each queued request one worker. Only searches admit
        // additional Scouts. A new request may borrow a spare sector worker.
        void Dispatch()
        {
            if(orders.Count==0)return;
            foreach(var p in people)
                if(p.marker!=0 && !CanScout(p)){LeaveScout(p);if(p.bio.dead)ReleaseWork(p);}
            for(int i=orders.Count-1;i>=0;i--)
            {
                var m=orders[i];
                if(m.goal==SurveyGoal.Investigate && (discoveries.Contains(m.site) || PendingSite(m.site)))
                    FinishMarker(m,"Investigation completed");
            }
            foreach(var m in orders)
            {
                if(m.Inaccessible || m.retryTick>ticks || AssignedScouts(m)>0)continue;
                Person best=null;
                int distance=int.MaxValue;
                foreach(var p in people)
                {
                    if(!CanScout(p)||p.control!=Autonomy.Autonomous && !AssignedSurvey(p,m)||p.work==Work.Discovering || p.load!=0 || m.preferred!=0 && p.Id!=m.preferred)continue;
                    var prior=Order(p.marker);
                    if(prior!=null && (prior.preferred==p.Id || AssignedScouts(prior)<2))continue;
                    int d=Taxicab(p.cell,m.cell)+(prior==null?0:map.n*2);
                    if(d<distance){best=p; distance=d;}
                }
                if(best!=null)
                {
                    m.blockedScouts.Clear();
                    Take(best,m);
                }
            }
            foreach(var p in people)
            {
                if(!CanScout(p)||p.control!=Autonomy.Autonomous||p.marker!=0||p.load!=0||p.work==Work.Discovering)continue;
                foreach(var m in orders)
                    if(m.goal==SurveyGoal.Sweep && m.retryTick<=ticks && !m.Inaccessible &&
                        !m.blockedScouts.Contains(p.Id) && AssignedScouts(m)>0)
                    {Take(p,m);break;}
            }
        }

        // Recompute only when planning. Unknown samples are selected from the fog
        // bitmap, never from hidden terrain. Mark coverage by actual sight alone.
        void Measure(Directive m)
        {
            m.total=m.mapped=0;
            int x=X(m.cell),z=Z(m.cell),r=m.radius;
            for(int dz=-r;dz<=r;dz++)for(int dx=-r;dx<=r;dx++)
            {
                if(dx*dx+dz*dz>r*r || (uint)(x+dx)>=map.n || (uint)(z+dz)>=map.n)continue;
                m.total++;
                if(fog[map.ID(x+dx,z+dz)]!=0)m.mapped++;
            }
        }

        // Each ring is spaced at most 1.4 sight radii from its neighbours.
        // Sweep clockwise from north, dividing the circle between the current
        // participants. The inner pass is revisited until every pocket is seen.
        int SweepAim(Person p,Directive m,out bool reserved)
        {
            int count=0,slot=0;
            foreach(var q in people)if(q.marker==m.id && CanScout(q))
            { if(q.Id<p.Id)slot++; count++; }
            int x=X(m.cell),z=Z(m.cell),r=m.radius,spacing=Max(1,ScoutRadius(p)*14/10000);
            double best=double.MaxValue;
            int target=-1;
            reserved=false;
            m.band=0;
            for(int dz=-r;dz<=r;dz++)for(int dx=-r;dx<=r;dx++)
            {
                int d=dx*dx+dz*dz;
                if(d>r*r || (uint)(x+dx)>=map.n || (uint)(z+dz)>=map.n)continue;
                int i=map.ID(x+dx,z+dz);
                if(fog[i]!=0)continue;
                bool taken=false;
                foreach(var q in people)if(q!=p && q.marker==m.id && q.sweepTarget!=0 &&
                    q.Next>=0 && SquaredDistance(q.sweepTarget-1,i)<=SightLimit(ScoutRadius(q)))
                {taken=true;break;}
                if(taken){reserved=true;continue;}
                double angle=Atan2(dx,dz)/(PI*2);
                if(angle<0)angle++;
                int ring=(int)((Sqrt(d)+spacing*.5)/spacing);
                int sector=(int)(angle*count);
                double score=ring*3+(sector==slot?0:1)+angle+d*.000001;
                if(score>=best)continue;
                best=score;
                target=i;
                m.band=Min(r,spacing*ring);
            }
            return target;
        }

        bool DestinationInUse(Person p,int cell)
        {
            foreach(var q in people)if(q!=p && CanScout(q) && q.work==Work.Exploring && q.destination==cell)return true;
            return false;
        }

        // Pick the final spot if seen. Otherwise stop on a known frontier,
        // trading expected coverage against detour time and crowding. A route
        // to a fogged point never asks what terrain or treasure lies underneath.
        int ApproachMarker(Person p,int target,bool search,bool investigate,out bool reserved)
        {
            reserved=false;
            paths.Search(this,p.cell);
            if(!search && !investigate && paths.Found(target))
            {
                if(DestinationInUse(p,target)){reserved=true;return -1;}
                return target;
            }
            PrepareUnknown(p);
            double best=double.MaxValue;
            int result=-1;
            float judgement=(p.bio.intelligence+Rates.ScoutPlan(p.bio))*.005f;
            bool inSight=fog[target]!=0;
            if(inSight && !search && !investigate && !KnownWalkable(target))return -1;
            int start=Taxicab(p.cell,target);
            foreach(int cell in paths.reached)
            {
                if(cell==p.cell)continue;
                int gap=SquaredDistance(cell,target);
                bool interaction=investigate && InRange(cell,target);
                int gain=interaction?0:PotentialReveal(cell);
                if(!interaction && gain==0)continue;
                if(!interaction && Taxicab(cell,target)>start+2*radiusWidths.Length)continue;
                if(DestinationInUse(p,cell)){reserved=true;continue;}
                double score=interaction ? -100000+paths.Cost(cell) :
                    Sqrt(gap)*15 + paths.Cost(cell)*(.18+.28*judgement) - gain*.065*judgement;
                if(score>=best)continue;
                best=score;
                result=cell;
            }
            return result;
        }

        bool FollowDirective(Person p)
        {
            var m=Order(p.marker);
            if(m==null)return false;
            int target=m.cell;
            bool search=m.goal==SurveyGoal.Sweep,investigate=m.goal==SurveyGoal.Investigate;
            if(search)
            {
                Measure(m);
                if(InvestigateNearby(p,m))return true;
                if(m.mapped==m.total){FinishMarker(m,"Area explored • 100%");return false;}
                target=SweepAim(p,m,out bool reserved);
                if(target<0 && reserved){Wait(p,"Other Scout covering the last sector",.5f);return true;}
            }
            if(!search && (!investigate && p.cell==m.cell || investigate && InRange(p.cell,m.cell)))
            {FinishMarker(m,investigate?"Site reached":"Destination reached");return false;}
            int stop=target<0?-1:ApproachMarker(p,target,search,investigate,out _);
            if(stop<0)
            {
                PathFailure(p,m);
                Wait(p,"No reachable approach",.6f);
                return true;
            }
            p.sweepTarget=target+1;
            p.reason=m.Label;
            Travel(p,Work.Exploring,stop,paths);
            return true;
        }
    }
}
