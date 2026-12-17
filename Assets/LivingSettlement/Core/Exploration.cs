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
        [NonSerialized] int[] unknown;
        [NonSerialized] int[] radiusWidths;
        [NonSerialized] int unknownRevision = -1;

        // Sum rows of the *fog mask*, never terrain or resources. Prefix counts
        // let each candidate measure a full circular field of view in O(radius).
        void PrepareUnknown()
        {
            int n = map.n, r = ScoutSight;
            if (unknown == null) unknown = new int[n*(n+1)];
            if (radiusWidths == null || radiusWidths.Length != r)
            {
                radiusWidths = new int[r];
                for (int z = 0; z < r; z++) radiusWidths[z] = (int)Sqrt(r*r - z*z - 1);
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
            int result = 0, n = map.n, x = X(target), z = Z(target), r = ScoutSight;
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
            int r = ScoutSight;
            foreach (var other in people)
            {
                if (other == p || other.work != Work.Exploring || other.destination < 0) continue;
                int d = SquaredDistance(cell,other.destination);
                if (d < r*r) return 0;
                if (d < 4*r*r) factor *= .5f;
            }
            return factor;
        }

        float LandmarkFactor(int cell, float judgement)
        {
            float value = 1;
            foreach (int index in knownSites)
            {
                if (discoveries.Contains(index) || PendingSite(index)) continue;
                var site = map.sites[index];
                int d = SquaredDistance(map.Site(site),cell);
                if (site.k == "Crypt" && !CryptAvailable)
                {
                    if (d <= 36) value *= 1 - .75f * judgement;
                }
                else if (d <= 4) value += .55f;
            }
            return value;
        }

        int FindFrontier(Person p, bool wide, out bool competing)
        {
            int iq = p.bio.intelligence, skill = p.bio.Skill(Job.Scout);
            float judgement = iq * .006f + skill * .004f;
            int budget = wide ? fog.Length : 350 + iq * 6 + skill * 5;
            paths.Search(this, p.cell, false, budget);
            int best = -1;
            float highest = -1;
            competing = false;
            p.projectedReveal = 0;
            p.evaluated = 0;
            // Short-sighted scouts commit to the first promising sliver of fog.
            // Veterans compare deeper routes, discount recent stops and amortize
            // each stop across a larger expected field of view.
            int threshold = wide ? 1 : 24 + (int)(judgement * 100);
            int limit = 6 + iq/2 + skill;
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
                    if (SquaredDistance(i,p.trail[j]) < 13*13) { avoidance = 1 - skill * .008f; break; }
                float score = gain * split * avoidance * LandmarkFactor(i, judgement)
                    / (cost + 8 + skill * .65f);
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
            if (p.work == Work.Discovering) return;
            if (p.cell == HomeDoor && p.exhaustedRevision == revision)
            {
                Wait(p, "No reachable frontier", 12);
                return;
            }
            PrepareUnknown();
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
            p.destination = -1;
            p.work = Work.Planning;
            p.due = clock;
        }
    }
}
