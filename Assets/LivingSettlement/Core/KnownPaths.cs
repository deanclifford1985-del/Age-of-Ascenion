using System;
using System.Collections.Generic;

namespace Ascension.Settlers
{
    // Weighted distance field. Reverse searches charge the cost of leaving the
    // current cell, so a resource-to-store estimate equals the actual return trip.
    internal sealed class KnownPaths
    {
        readonly int[] cost, from, heap, index, stamp, score;
        int goal;
        int generation, count, n;
        public readonly List<int> reached = new List<int>(2048);

        public KnownPaths(int size)
        {
            n = size;
            cost = new int[n*n];
            score = new int[n*n];
            from = new int[n*n];
            heap = new int[n*n];
            index = new int[n*n];
            stamp = new int[n*n];
        }

        public int Cost(int i) => i >= 0 && i < cost.Length && generation != 0 && stamp[i] == generation && index[i] == -2
            ? cost[i] : int.MaxValue;
        public bool Found(int id) => Cost(id) != int.MaxValue;

        public void CopyRoute(int target, List<int> result, bool towardStore = false)
        {
            result.Clear();
            if (!Found(target)) throw new InvalidOperationException("Unreachable route");
            for (int i = target; from[i] != -1; i = from[i]) result.Add(towardStore ? from[i] : i);
            if (!towardStore) result.Reverse();
        }

        bool Earlier(int a, int b) => score[a] < score[b] || score[a] == score[b] &&
            (cost[a]>cost[b] || cost[a]==cost[b] && a<b);
        void Put(int pos, int id)
        {
            heap[pos] = id;
            index[id] = pos;
        }

        void Offer(int i, int via, int value)
        {
            int slot;
            if (stamp[i] != generation)
            {
                stamp[i] = generation;
                slot = count++;
            }
            else
            {
                if (value >= cost[i]) return;
                slot = index[i];
            }
            // Existing fields use Dijkstra. The direct path variant uses the
            // same admissible 10-unit Manhattan bound as the Crownmere map.
            cost[i] = value;
            score[i] = goal<0 ? value : value+10*(Math.Abs(i%n-goal%n)+Math.Abs(i/n-goal/n));
            from[i] = via;
            while (slot > 0)
            {
                int parent = (slot - 1) / 2;
                if (!Earlier(i, heap[parent])) break;
                Put(slot, heap[parent]);
                slot = parent;
            }
            Put(slot, i);
        }

        int Pop()
        {
            int value = heap[0], last = heap[--count];
            int pos = 0;
            while (pos * 2 + 1 < count)
            {
                int child = pos * 2 + 1;
                if (child + 1 < count && Earlier(heap[child + 1], heap[child])) child++;
                if (Earlier(last, heap[child])) break;
                Put(pos, heap[child]);
                pos = child;
            }
            if (count != 0) Put(pos, last);
            index[value] = -2;
            return value;
        }

        public void Search(Settlement game, int start, bool reverse = false, int budget = int.MaxValue, int avoid = -1, int excludePlot = -1,
            int toward=-1, HashSet<int> closed=null)
        {
            var sample=game.pathSample;
            long startTime=sample==null?0:System.Diagnostics.Stopwatch.GetTimestamp();
            goal=toward;
            reached.Clear();
            count = 0;
            if (++generation == int.MaxValue) { Array.Clear(stamp, 0, stamp.Length); generation = 1; }
            if (!game.KnownWalkable(start)) return;
            Offer(start, -1, 0);
            while (count != 0 && reached.Count < budget)
            {
                int i = Pop();
                reached.Add(i);
                if(i==goal)break;
                if (i % n != 0) Visit(i - 1);
                if (i % n != n - 1) Visit(i + 1);
                if (i >= n) Visit(i - n);
                if (i < cost.Length - n) Visit(i + n);
                void Visit(int next)
                {
                    if (next == avoid || closed!=null && closed.Contains(next) || !game.KnownWalkable(next) ||
                        excludePlot>=0 && Settlement.Inside(game.Map,excludePlot,next)) return;
                    Offer(next, i, cost[i] + game.MoveCost(reverse ? i : next));
                }
            }
            if(sample!=null)
            {
                sample.count++;
                sample.cells+=reached.Count;
                sample.elapsed+=System.Diagnostics.Stopwatch.GetTimestamp()-startTime;
            }
        }
    }
}
