using System;
using System.Collections.Generic;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Person
    {
        public int evaluated, predictedOut, predictedHaul;
        public float expectedRate;
    }

    public sealed partial class Settlement
    {
        // A capacity change affects how much can leave in one trip, never
        // a node's yield. Cost partial and larger loads in nominal batches.
        public float LaborSeconds(Person p,SiteType type,int amount)
        {
            Job job=type==SiteType.Tree?Job.Lumber:type is SiteType.Gold or SiteType.Stone?Job.Miner:Method(type);
            int seconds=type switch
            {
                SiteType.Tree=>Rates.chopping,SiteType.Stone=>Rates.stone,SiteType.Gold=>Rates.gold,
                SiteType.Crop or SiteType.Berries=>Rates.gathering,
                SiteType.Fish=>rules.fishSeconds,SiteType.Deer=>rules.huntSeconds,
                _=>throw new InvalidOperationException("No labor for "+type)
            };
            if(!Rates.comparisonRates)return Rates.Seconds(p.bio,job,(float)seconds*amount/Rates.nominalBatch);
            if(type is SiteType.Fish or SiteType.Deer)return seconds;
            bool food=Career.FoodMethod(job);
            int aptitude=food?p.bio.wisdom:p.bio.strength;
            int practice=food?p.bio.MethodPractice(job):p.bio.Skill(job);
            float rate=(job==Job.Miner?1.05f:food?1.55f:1.3f)+aptitude*.012f+practice*.019f;
            return .65f+amount/rate;
        }

        [NonSerialized] List<Ticket> candidates;

        public Ticket Node(int cell) => nodeAt.TryGetValue(cell, out var node) ? node : null;

        int Access(int cell, KnownPaths field)
        {
            int result = -1, value = int.MaxValue;
            for (int d = 0; d < 4; d++)
            {
                int step = d == 0 ? map.n : d == 1 ? -map.n : d == 2 ? 1 : -1;
                int i = cell + step;
                if (!field.Found(i) || Taxicab(i, cell) != 1 || field.Cost(i) >= value) continue;
                bool reserved = false;
                foreach (var other in people)
                    if (other.Next == i || other.commission>0 && other.destination==i || other.ticket >= 0 && jobs[other.ticket].access == i) { reserved = true; break; }
                if (!reserved) { result = i; value = field.Cost(i); }
            }
            return result;
        }

        partial void PlanWorker(Person p)
        {
            bool woodcutting = p.Role == Job.Lumber;
            bool mining=p.Role==Job.Miner;
            int known=0, active=0, unclaimed=0;
            int budget = 2 + p.bio.intelligence / 6;
            p.evaluated = 0;
            candidates ??= new List<Ticket>(20);
            candidates.Clear();
            bool clearing=false;
            paths.Search(this, p.cell);
            // A cheap shortlist precedes detailed travel and yield estimates. Skip
            // unreachable and reserved work before applying the planning budget.
            foreach (var t in jobs)
            {
                if(mining ? !Matches(t.type,p.priority) : t.type!=SiteType.Tree)continue;
                known++;
                if(!t.Open || t.remaining<=0)continue;
                active++;
                if(t.owner!=0 || HeldForAnother(t,p))continue;
                unclaimed++;
                bool urgent=ClearPriority(t);
                if(clearing && !urgent)continue;
                if(!clearing && urgent && Access(t.cell,paths)>=0)
                {
                    clearing=true;
                    candidates.Clear();
                }
                int range = Taxicab(p.cell, t.cell);
                if (candidates.Count == budget && range >= Taxicab(p.cell, candidates[budget - 1].cell)) continue;
                if (Access(t.cell, paths) < 0) continue;
                int index = candidates.Count;
                while (index > 0 && Taxicab(p.cell, candidates[index - 1].cell) > range) index--;
                candidates.Insert(index, t);
                if (candidates.Count > budget) candidates.RemoveAt(budget);
            }

            Ticket best = null;
            Store preferred = null;
            Bid selected=default;
            float accuracy = .12f + .88f * p.bio.intelligence / 100;
            int access = -1;
            foreach (var t in candidates)
            {
                int approach = Access(t.cell, paths);
                var good=Product(t);
                int amount = Batch(p,t);
                var drop = Nearest(approach, good, out int haul, p);
                if (drop == null) continue;
                p.evaluated++;
                int outward = paths.Cost(approach);
                float travel = outward / p.Speed;
                float carry = haul / (17 + p.bio.agility * .12f);
                float rough = Taxicab(p.cell, approach) * 11 / p.Speed;
                float crowd = 0;
                foreach (var other in people)
                {
                    if (other == p) continue;
                    if (other.ticket >= 0 && Taxicab(jobs[other.ticket].access, approach) < 3) crowd += .85f;
                    if (drop.id == other.store && other.load > 0) crowd += .24f;
                }
                float labor=LaborSeconds(p,t.type,amount);
                float estimated=labor+rough*(1-accuracy)+(travel+carry+TeamCost(p,crowd))*accuracy+.3f;
                float actual=labor+travel+carry+crowd+.3f;
                var offer=Evaluate(p,t,approach,amount,estimated,actual,crowd);
                if (offer.score<=selected.score)continue;
                best=t;
                selected=offer;
                access = approach;
                preferred = drop;
                p.predictedOut = outward;
                p.predictedHaul = haul;
                p.expectedRate=amount/actual;
            }
            if(best==null && mining && p.suggestedMineral)
            {
                // The chosen vein was a starting point. A deliberate filter
                // selected in the Miner pane remains in force until changed.
                p.priority=Mining.Auto;
                p.suggestedMineral=false;
                PlanWorker(p);
                return;
            }
            if (best == null || !Reserve(p, best, access))
            {
                if (ClearEntrance(p)) return;
                string resource=woodcutting?"timber":p.priority==Mining.Auto?"minerals":
                    p.priority==Mining.Gold?"gold":"stone";
                Wait(p,known==0?$"No known {resource} — scouting needed":
                    active==0?$"Known {resource} exhausted — scout for more":
                    unclaimed==0?$"All {resource} in use":
                    candidates.Count==0?"No accessible "+resource:"No reachable storage");
                return;
            }
            RecordChoice(p,best,selected);
            p.store = preferred.id;
            p.workNeeded = LaborSeconds(p,best.type,Batch(p,best));
            p.reason = $"{p.evaluated} options, {preferred.Name}, {p.expectedRate:0.00}/s";
            Log(p, $"{Product(best)} at {Tile(best.cell)} via {Tile(access)}, INT {p.bio.intelligence}, " +
                $"cost {p.predictedOut}+{p.predictedHaul}, {p.workNeeded:0.0}s work, {p.reason}");
            Travel(p, Work.Approach, access, paths);
        }

        partial void WorkNode(Person p)
        {
            var t = jobs[p.ticket];
            if (t.owner != p.Id || !t.Open || p.cell != t.access || !KnownWalkable(p.cell))
            { Wait(p, "Resource no longer accessible"); return; }
            p.workDone += Step;
            if (p.workDone + .0001f < p.workNeeded) return;
            if(t.type==SiteType.Crop){WorkField(p,t);return;}
            if(t.type==SiteType.Deer && HerdEscaped(p,t))return;
            var cargo=Product(t);
            int amount=Batch(p,t);
            t.remaining -= amount;
            visualRevision++;
            if (t.remaining == 0)
            {
                t.complete = true;
                if (t.type == SiteType.Tree) cleared[t.cell] = true;
                t.access=-1;
                WakeWorkers();
                QueueApproaches(t.cell);
                RefreshApproaches();
                revision++;
                fogRevision++;
            }
            Seal(p, cargo, amount);
        }
    }
}
