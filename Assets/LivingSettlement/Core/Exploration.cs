using System;
using System.Collections.Generic;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Person
    {
        public List<int> trail = new List<int>();
        public int projectedReveal, frontierPlans, exhaustedRevision = -1;
    }

    public sealed partial class Settlement
    {
        // Terrain elevations are static. Revisiting an observed viewpoint
        // at the same or a smaller radius cannot reveal an occluded pocket.
        // Record only actual observations, never guesses about hidden terrain.
        // The 161 × 161 cell index and squared reach fit in 16 bits each.
        public List<int> surveyedFrom=new();
        [NonSerialized] int[] viewIndex;
        void RebuildViews()
        {
            surveyedFrom??=new List<int>();
            viewIndex=new int[fog.Length];
            for(int i=0;i<surveyedFrom.Count;i++)
            {
                int cell=surveyedFrom[i]>>16,limit=surveyedFrom[i]&65535;
                if((uint)cell>=fog.Length || fog[cell]==0 || viewIndex[cell]!=0 || limit<1 || limit>1296)
                    throw new System.IO.InvalidDataException("Invalid Scout observation");
                viewIndex[cell]=i+1;
            }
        }
        bool SeenFrom(int cell,int limit)=>viewIndex[cell]>0 &&
            (surveyedFrom[viewIndex[cell]-1]&65535)>=limit;
        void RecordView(int cell,int limit)
        {
            if(SeenFrom(cell,limit))return;
            int entry=(cell<<16)|limit;
            if(viewIndex[cell]>0)surveyedFrom[viewIndex[cell]-1]=entry;
            else
            {
                surveyedFrom.Add(entry);
                viewIndex[cell]=surveyedFrom.Count;
            }
        }

        [NonSerialized] int[] unknown;
        [NonSerialized] int[] radiusWidths;
        [NonSerialized] int unknownRevision = -1;

        // Sum rows of the *fog mask*, never terrain or resources. Prefix counts
        // let each candidate measure a full circular field of view in O(radius).
        [NonSerialized] int lastLimit;
        void PrepareUnknown(Person p)
        {
            int n=map.n,milli=ScoutRadius(p),r=(milli+999)/1000,limit=SightLimit(milli);
            if (unknown == null) unknown = new int[n*(n+1)];
            if (radiusWidths == null || radiusWidths.Length != r)
            {
                radiusWidths=new int[r];
                lastLimit=-1;
            }
            if(lastLimit!=limit)
            {
                lastLimit=limit;
                for(int z=0;z<r;z++)radiusWidths[z]=(int)Sqrt(limit-z*z);
            }
            if (unknownRevision == revision) return;
            unknownRevision = revision;
            for (int z = 0; z < n; z++)
            {
                int row = z * (n+1);
                for (int x = 0; x < n; x++)
                    unknown[row+x+1] = unknown[row+x] + (fog[map.ID(x,z)] == 0 ? 1 : 0);
            }
        }

        int PotentialReveal(int target)
        {
            if(SeenFrom(target,lastLimit))return 0;
            int result = 0, n = map.n, x = X(target), z = Z(target), r = radiusWidths.Length;
            for (int y = Max(0,z-r+1); y <= Min(n-1,z+r-1); y++)
            {
                int row = y*(n+1), w = radiusWidths[Abs(y-z)];
                result += unknown[row + Min(n,x+w+1)] - unknown[row + Max(0,x-w)];
            }
            return result;
        }

        int SquaredDistance(int a, int b)
        {
            int x = X(a)-X(b), z = Z(a)-Z(b);
            return x*x + z*z;
        }

        // A frontier reservation is the moving scout's destination. ReleaseWork
        // clears it on interruption, reassignment, surprise and path failure.
        float Coordination(Person p, int cell)
        {
            float factor = 1;
            foreach (var other in people)
            {
                if (other == p || other.work != Work.Exploring || other.destination < 0) continue;
                int d = SquaredDistance(cell,other.destination);
                int limit=SightLimit(Max(ScoutRadius(p),ScoutRadius(other)));
                if(d<=limit)return 0;
                if(d<=4*limit)factor*=.6f-p.bio.leadership*.002f;
            }
            return factor;
        }

        float LandmarkFactor(Person p,int cell, float judgement)
        {
            float value = 1;
            foreach (int index in knownSites)
            {
                if (discoveries.Contains(index) || PendingSite(index)) continue;
                var site = map.sites[index];
                int d = SquaredDistance(map.Site(site),cell);
                if (site.k == "Crypt" && !CryptAvailable)
                {
                    if (d <= 36) value *= Max(.1f,1 - .55f * judgement - KnownRisk(p,cell)*.01f);
                }
                else if (d <= 4) value += .55f+Influence(p,Disposition.Curious)*.02f;
            }
            return value;
        }

        int FindFrontier(Person p, bool wide, out bool competing)
        {
            int iq = p.bio.intelligence, skill = Rates.ScoutPlan(p.bio);
            float judgement = iq * .006f + skill * .004f;
            int budget = wide ? fog.Length : 350 + iq * 6 + skill * 5;
            paths.Search(this, p.cell, false, budget);
            int best = -1;
            float highest = -1;
            competing = false;
            p.projectedReveal = 0;
            p.evaluated = 0;
            // Novices look for large unexplored regions. Experienced Scouts
            // include smaller missed pockets and can reconsider the detour cost
            // more accurately. The fallback can always reach the final cell.
            int threshold=wide ? 1 : 24+(int)((1f-judgement)*230);
            int limit = 6 + iq/2 + 2*skill;
            foreach (int i in paths.reached)
            {
                if (i == p.cell) continue;
                int gain = PotentialReveal(i);
                if (gain < threshold) continue;
                float split = Coordination(p, i);
                if (split == 0) { competing = true; continue; }
                int cost = paths.Cost(i);
                float avoidance = 1;
                for (int j = p.trail.Count - 1; j >= Max(0,p.trail.Count - 1 - skill/10); j--)
                    if (SquaredDistance(i,p.trail[j]) < 13*13) { avoidance = 1 - skill * .002f; break; }
                float curiosity=1+Min(1,gain/200f)*Influence(p,Disposition.Curious)*.01f;
                float score = gain * split * avoidance * curiosity * LandmarkFactor(p,i, judgement)
                    / (cost + 8 + 64*(1-judgement));
                if (score > highest)
                {
                    best = i;
                    highest = score;
                    p.projectedReveal = gain;
                }
                if (++p.evaluated >= limit) break;
            }
            return best;
        }

        partial void PlanScout(Person p)
        {
            ScoutStep(p);
            if (p.work == Work.Discovering || FollowDirective(p) || InvestigateNearby(p)) return;
            if (p.cell == HomeDoor && p.exhaustedRevision == revision)
            {
                Wait(p, "No reachable frontier", 12);
                return;
            }
            PrepareUnknown(p);
            int target = FindFrontier(p, false, out _);
            if (target < 0)
            {
                target = FindFrontier(p, true, out bool competing);
                if (target < 0)
                {
                    if (competing) { Wait(p, "Other scouts cover this frontier"); return; }
                    if (!paths.Found(HomeDoor)) { Wait(p, "No route home"); return; }
                    p.exhaustedRevision = revision;
                    if (p.cell == HomeDoor) Wait(p, "No reachable frontier", 12);
                    else Travel(p, Work.Returning, HomeDoor, paths);
                    return;
                }
            }
            p.choiceTick=ticks;
            p.choiceRisk=KnownRisk(p,target);
            p.choicesSeen=p.evaluated;
            p.frontierPlans++;
            p.trail.Add(p.cell);
            if (p.trail.Count > 12) p.trail.RemoveAt(0);
            p.reason = $"{p.evaluated} routes, up to {p.projectedReveal} new tiles";
            Log(p, $"Frontier {Tile(target)}, cost {paths.Cost(target)}, {p.reason}");
            Travel(p, Work.Exploring, target, paths);
        }

        partial void ResolveArrival(Person p)
        {
            if (p.work == Work.Returning) { Wait(p, "No reachable frontier", 12); return; }
            var m=Order(p.marker);
            if(m!=null)
            {
                if(m.goal==SurveyGoal.Visit && p.cell==m.cell)FinishMarker(m,"Destination reached");
                else if(m.goal==SurveyGoal.Investigate && InRange(p.cell,m.cell))FinishMarker(m,"Site reached");
            }
            p.sweepTarget=p.lookingFor=0;
            p.destination = -1;
            p.work = Work.Planning;
            p.due = clock;
        }
    }
}
