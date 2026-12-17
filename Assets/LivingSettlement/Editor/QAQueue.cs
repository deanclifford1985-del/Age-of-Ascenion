using System;
using System.IO;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static Basin Crownmere()
        {
            var map = Read<Basin>(File.ReadAllText("Assets/AscensionWorld/Resources/AOAMap12.json"));
            map.Prepare();
            return map;
        }

        static void Run(Settlement game, int ticks)
        {
            for (int i = 0; i < ticks; i++) game.Tick();
        }

        static void Until(Settlement game, Func<bool> condition, int limit = 1000)
        {
            for (int i = 0; !condition() && i < limit; i++) game.Tick();
            if (!condition()) throw new Exception("Timed out at " + game.clock + "s  " +
                string.Join(", ", game.people.Select(p => p.Name + " " + game.Action(p))));
        }

        static partial void Jobs()
        {
            var map = Crownmere();
            var s = Settlement.Start(map);
            var a = s.people[0];
            var b = s.people[1];
            int start = a.cell;
            var field = new KnownPaths(map.n);
            var path = new System.Collections.Generic.List<int>();
            field.Search(s, start);
            field.CopyRoute(s.HomeDoor, path);
            int outbound = field.Cost(s.HomeDoor);
            Check(path.Sum(i => s.MoveCost(i)) == outbound && path.All(s.KnownWalkable)
                && !field.Found(s.Home) && !field.Found(map.ID(80,80)), "Paths use known walkable cells and avoid campsite");
            var reverse = s.stores[0].Routes(s);
            reverse.CopyRoute(start, path, true);
            Check(path.Last() == s.HomeDoor && path.Sum(i => s.MoveCost(i)) == outbound
                  && reverse.Cost(start) == outbound, "Return cost matches the physical route");
            var ticket = s.Enqueue(SiteType.Project, map.ID(17,82), 0);
            Check(s.Reserve(a, ticket, start) && !s.Reserve(b, ticket, start), "Exclusive queue reservation");
            Assign(s, a.Id, Job.Lumber);
            Check(ticket.owner == 0 && a.ticket == -1, "Reassignment releases the work site");
            ticket.cancelled = true;
            s.Seal(a, Goods.Wood, 8);
            s.Tick();
            int goal = a.destination;
            Check(a.work == Work.Hauling && goal == s.HomeDoor && s.wood == 0 && !s.Deposit(a),
                "Goods in transit unavailable and remote deposit denied");
            int next = a.Next;
            s.obstacles[next] = true;
            s.revision++;
            s.Tick();
            Check(a.work == Work.Waiting && a.load == 8 && a.blocked == "Path blocked", "Blocked path retains cargo and reports why");
            s.obstacles[next] = false;
            s.revision++;
            s.stores[0].active = false;
            Run(s, 100);
            Check(a.load == 8 && s.woodDelivered == 0 && a.plans <= 9 && a.blocked == "No reachable storage",
                "Missing storage backs off without losing stock or searching every frame");
            s.stores[0].active = true;
            Assign(s, 1, Job.Idle);
            Until(s, () => a.work == Work.Idle);
            Check(a.load == 0 && s.wood == 8 && a.bio.training[(int)Job.Lumber] == 16 && a.trips == 1,
                "Reassigned idle settler finishes the original consignment once");
            Run(s,10);
            a.load = 8; a.cargo = Goods.Wood; a.store = 0;
            Check(!s.Deposit(a) && s.wood == 8 && a.bio.xp == 16, "Duplicate batch ID rejected at the correct store");
            s = Settlement.Start(map);
            a = s.Find(1);
            b = s.Find(2);
            a.cell = b.cell = s.HomeDoor;
            s.Seal(a,Goods.Wood,8);
            s.Seal(b,Goods.Wood,8);
            Run(s,2);
            Check(s.wood == 8 && b.load == 8 && b.work == Work.Unloading && b.bio.xp == 0,
                "Simultaneous arrivals queue before unloading and receiving credit");
            s = Settlement.Restore(map,s.Snapshot());
            Run(s,10);
            Check(s.wood == 16 && s.woodTrips == 2 && s.Find(2).bio.xp == 16 && s.Find(2).load == 0,
                "A saved unloading queue pays each delivered batch once");

            s = Settlement.Start(map);
            a = s.Find(1);
            b = s.Find(2);
            s.Seal(a,Goods.Wood,8);
            s.Tick();
            int blocker = a.Next;
            b.cell = blocker;
            var job = s.jobs.First(t => t.type == SiteType.Tree);
            s.Reserve(b,job,blocker);
            b.work = Work.Harvesting;
            b.workNeeded = 10;
            s.Tick();
            Check(a.load == 8 && a.Next != blocker && !a.route.Contains(blocker) && a.route.Last() == s.HomeDoor,
                "Loaded worker takes a local detour around an occupied work tile");
            Until(s,()=>a.trips == 1);
            Check(a.cell == s.HomeDoor && s.wood == 8 && a.carriedSteps == 0 && b.work == Work.Harvesting,
                "Detour keeps the destination, contributor and cargo intact");
        }
    }
}
