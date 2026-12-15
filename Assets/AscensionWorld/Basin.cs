using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ascension
{
    [Serializable]
    public class Landmark
    {
        public string k;
        public int x, z;
        [NonSerialized] public bool used;
    }

    [Serializable]
    public class Basin
    {
        public int seed, n, home;
        public bool lake;
        public int[] tiles, height, cost, soil;
        public Landmark[] sites;

        public int ID(int x, int z) => z * n + x;
        public int At(Vector3 p) => ID(Mathf.Clamp(Mathf.RoundToInt(p.x), 0, n - 1),
                                        Mathf.Clamp(Mathf.RoundToInt(p.z), 0, n - 1));
        public int Site(Landmark s) => ID(s.x, s.z);
        public int StartCell(bool east) => east ? ID(n - 23, n - 1 - home) : ID(22, home);
        public Vector3 Pos(int i) => new Vector3(i % n, elevation[i], i / n);
        public bool Water(int i) => tiles[i] == 4 || tiles[i] == 5;

        [NonSerialized] public float[] elevation;
        int[] best, parent, heap, index, rank;
        int count;

        public void Prepare()
        {
            int size = n * n;
            if (n != 161 || tiles.Length != size || soil.Length != size ||
                height.Length != size || cost.Length != size || sites == null)
                throw new FormatException("Invalid survey grid for seed " + seed);

            elevation = new float[size];
            // Smooth grades on land. Keep the waterline and crossing decks separate.
            for (int i = 0; i < size; i++)
            {
                if (Water(i)) continue;
                int sum = 0, weight = 0;
                for (int z = -1; z <= 1; z++)
                for (int x = -1; x <= 1; x++)
                {
                    int j = i + z * n + x;
                    if (j < 0 || j >= size || Math.Abs(j % n - i % n) > 1) continue;
                    int a = (2 - Math.Abs(x)) * (2 - Math.Abs(z));
                    sum += a * height[j];
                    weight += a;
                }
                elevation[i] = .16f + .17f * sum / weight;
            }
            best = new int[size]; parent = new int[size]; heap = new int[size];
            index = new int[size]; rank = new int[size];
        }

        // A* with an indexed min-heap. Each cell has at most one open entry.
        bool Before(int a, int b) => rank[a] == rank[b] ? best[a] > best[b] : rank[a] < rank[b];
        void Put(int slot, int node) { heap[slot] = node; index[node] = slot; }

        void Push(int node)
        {
            int p = index[node] < 0 ? count++ : index[node];
            while (p > 0)
            {
                int up = (p - 1) / 2;
                if (!Before(node, heap[up])) break;
                Put(p, heap[up]);
                p = up;
            }
            Put(p, node);
        }

        int Pop()
        {
            int first = heap[0], last = heap[--count];
            index[first] = -1;
            if (count == 0) return first;
            int p = 0;
            while (p * 2 + 1 < count)
            {
                int child = p * 2 + 1;
                if (child + 1 < count && Before(heap[child + 1], heap[child])) child++;
                if (!Before(heap[child], last)) break;
                Put(p, heap[child]);
                p = child;
            }
            Put(p, last);
            return first;
        }

        public List<int> Route(int start, int goal, Color32[] knowledge)
        {
            if (goal < 0 || goal >= cost.Length || cost[goal] == 0 ||
                (knowledge != null && knowledge[goal].r == 0)) return null;
            if (best == null) Prepare();
            Array.Fill(best, int.MaxValue);
            Array.Fill(index, -1);
            count = 0;
            best[start] = rank[start] = 0;
            Push(start);
            int gx = goal % n, gz = goal / n;
            while (count > 0)
            {
                int i = Pop();
                if (i == goal)
                {
                    var path = new List<int>();
                    while (i != start) { path.Add(i); i = parent[i]; }
                    path.Reverse();
                    return path;
                }
                void Visit(int j)
                {
                    if (j < 0 || j >= cost.Length || cost[j] == 0 ||
                        (knowledge != null && knowledge[j].r == 0)) return;
                    int b = best[i] + cost[j];
                    if (b >= best[j]) return;
                    best[j] = b;
                    parent[j] = i;
                    rank[j] = b + 10 * (Math.Abs(j % n - gx) + Math.Abs(j / n - gz));
                    Push(j);
                }
                if (i % n > 0) Visit(i - 1);
                if (i % n < n - 1) Visit(i + 1);
                Visit(i - n);
                Visit(i + n);
            }
            return null;
        }
    }
}
