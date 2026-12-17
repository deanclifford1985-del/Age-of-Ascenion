using System;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static Basin Barrier()
        {
            // A controlled fixture, never written back to the real survey map.
            var map = Crownmere();
            for (int z = 68; z <= 96; z++)
            for (int x = 8; x <= 36; x++)
            {
                int i = map.ID(x,z);
                bool wall = x == 17 && z >= 78 && z <= 82;
                bool tree = x == 16 && z == 80 || x == 24 && z == 78;
                map.tiles[i] = tree ? 1 : wall ? 2 : 0;
                map.cost[i] = tree || wall ? 0 : 10;
            }
            return map;
        }

        static (int cell, int cost, int options, float time) BarrierRun(int intelligence)
        {
            var s = Settlement.Start(Barrier());
            var p = s.Find(1);
            p.bio.intelligence = intelligence;
            Assign(s, 1, Job.Lumber);
            s.Tick();
            int cell = s.jobs[p.ticket].cell;
            int cost = p.predictedHaul + p.predictedOut;
            Until(s, () => s.wood > 0);
            log.Add($"MEASURE barrier INT {intelligence} tree {s.Tile(cell)}, path cost {cost}, first {s.wood} wood by {s.clock:F1}s");
            return (cell, cost, p.evaluated, s.clock);
        }

        static partial void Harvest()
        {
            var m = Crownmere();
            var s = Settlement.Start(m);
            var a = s.Find(1);
            var b = s.Find(2);
            var c = s.Find(3);
            Assign(s, 1, Job.Lumber);
            Assign(s, 2, Job.Lumber);
            Assign(s, 3, Job.Harvester);
            Run(s, 3);
            Check(a.ticket >= 0 && b.ticket >= 0 && a.ticket != b.ticket && s.jobs[a.ticket].access != s.jobs[b.ticket].access
                && m.tiles[s.jobs[a.ticket].cell] == 1 && s.jobs[c.ticket].type == SiteType.Berries && s.fruitCells.Contains(s.jobs[c.ticket].cell)
                && s.jobs.All(t => s.fog[t.cell] > 0), "Distinct real timber reservations and known berry node");
            var wood = s.jobs[a.ticket];
            int supply = wood.remaining;
            Until(s, () => a.work == Work.Harvesting);
            Check(a.cell == wood.access && a.workNeeded > 3 && a.load == 0
                && wood.remaining == supply, "Walk to an adjacent cell before cutting");
            Until(s, () => a.load > 0);
            int batch = a.load;
            Check(wood.remaining == supply - batch && a.bio.xp == 0 && a.lifetimeWood == 0 && wood.owner != 1,
                "Cutting debits a real node but pays no XP or wood");
            Assign(s, 1, Job.Harvester);
            Assign(s, 1, Job.Idle);
            Until(s, () => a.work == Work.Idle);
            Check(a.bio.training[(int)Job.Lumber] == batch*2 && a.bio.FoodCredit == 0
                && a.lifetimeWood == batch && a.cell == s.HomeDoor && a.trips == 1,
                "Actual mid-haul role changes pay the contributing trade once");
            Until(s, () => c.trips >= 2 && b.trips >= 2);
            Check(s.wood == a.lifetimeWood + b.lifetimeWood && s.foodDelivered == c.lifetimeFood && s.FoodBalanced
                && c.bio.xp == c.lifetimeFood * 2 && b.bio.xp == b.lifetimeWood * 2 && s.haulSteps > 0,
                "Stock reconciles with physical deliveries of wood and berries");
            Run(s, 2700);
            Check(s.foodDelivered == s.jobs.Where(t=>t.type==SiteType.Berries).Sum(t=>s.InitialYield(t.type,t.cell)) && c.load == 0 && c.work == Work.Waiting && c.blocked.StartsWith("Known food exhausted")
                && s.jobs.Any(t => t.type == SiteType.Tree && t.complete && s.KnownWalkable(t.cell))
                && b.bio.strength==55 && c.bio.wisdom==57 && b.bio.Skill(Job.Lumber)>0 && c.bio.Skill(Job.Harvester)>0,
                "Finite harvest, exhausted jobs, felled paths, fixed attributes and earned practice");
            s = Settlement.Start(m);
            a = s.Find(1);
            foreach (var t in s.jobs.Where(t => t.type == SiteType.Tree))
                foreach (var offset in new[] { 1, -1, m.n, -m.n }) s.obstacles[t.cell + offset] = true;
            s.revision++;
            Assign(s, 1, Job.Lumber);
            Run(s, 120);
            Check(a.work == Work.Waiting && a.plans < 10 && a.ticket < 0 && s.wood == 0
                && a.blocked == "No accessible timber", "Inaccessible resources do not attract reservations or busy loops");
            var low = BarrierRun(10);
            var high = BarrierRun(95);
            Check(low.cell == m.ID(16,80) && high.cell == m.ID(24,78) && high.cost < low.cost && high.time < low.time,
                "Intelligence favors a faster complete route over a deceptively close tree");
            s = Settlement.Start(Barrier());
            a = s.Find(1);
            s.stores.Add(new Store { id = 1, cell = m.ID(16,81), door = m.ID(16,79) });
            a.bio.intelligence = 10;
            var closer = s.Nearest(a.cell, Goods.Wood, out int longRoute, a);
            a.bio.intelligence = 95;
            var faster = s.Nearest(a.cell, Goods.Wood, out int shortRoute, a);
            Check(!closer.Camp && faster.Camp && longRoute > shortRoute, "Intelligence also selects a faster store across a misleading barrier");
        }
    }
}
