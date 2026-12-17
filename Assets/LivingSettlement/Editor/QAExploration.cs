using System;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void Answer(Settlement s)
        {
            while (s.choices.Count > 0)
            {
                var c = s.choices[0];
                if (!s.Resolve(c.site, c.kind is "Ruins" or "Refugees" ? 1 : 0)) throw new Exception("Failed to resolve " + c.kind);
            }
        }

        static int Coverage(int training, int intelligence, int id = 5)
        {
            var s = Settlement.Start(Crownmere());
            var p = s.Find(id);
            p.bio.training[(int)Job.Scout] = training;
            SeedWork(p.bio,Job.Scout,training/8);
            p.bio.xp = training;
            p.bio.intelligence = intelligence;
            Assign(s, id, Job.Scout);
            s.Tick();
            int start = s.discovered, initial = p.evaluated;
            for (int i = 0; i < 1200; i++)
            {
                s.Tick();
                Answer(s); // Take gold so neither survey gains relic sight or beacon reveals.
            }
            int result = s.discovered - start;
            log.Add($"MEASURE Scout {id} INT {intelligence}, skill {training/8}, {initial} initial options, {result} new tiles " +
                $"in 120s, {p.frontierPlans} plans, {s.discoveries.Count} encounters");
            return result;
        }

        static Settlement Beside(string type)
        {
            var m = Crownmere();
            var loc = m.sites.First(k => k.k == type);
            loc.x = 18;
            loc.z = 80;
            var s = Settlement.Start(m);
            Assign(s, 1, Job.Scout);
            s.Tick();
            return s;
        }

        static partial void Exploration()
        {
            var m = Crownmere();
            var s = Settlement.Start(m);
            var p = s.Find(5);
            var q = s.Find(3);
            Assign(s, 5, Job.Scout);
            s.Tick();
            int xp = p.bio.xp, area = s.discovered;
            s.UpdateSight();
            Check(p.work == Work.Exploring && p.route.All(s.KnownWalkable) && p.projectedReveal > 0
                && xp > 0 && xp == p.bio.xp && area == s.discovered, "Frontier uses only known paths, repeated sight gives no credit");
            var alt = Crownmere();
            foreach (var site in alt.sites.Where(t => s.fog[alt.Site(t)] == 0)) site.k = "Chest";
            for (int i = 0; i < s.fog.Length; i++)
                if (s.fog[i] == 0) { alt.cost[i] = 0; alt.tiles[i] = 4; }
            var copy = Settlement.Start(alt);
            Assign(copy, 5, Job.Scout);
            copy.Tick();
            Check(copy.Find(5).route.SequenceEqual(p.route) && copy.Find(5).projectedReveal == p.projectedReveal,
                "Unseen rewards and impassable hidden terrain cannot influence route selection");
            Assign(s, 3, Job.Scout);
            s.Tick();
            Check(p.work == Work.Exploring && q.work == Work.Exploring && s.Taxicab(p.destination, q.destination) >= 11
                && q.route.All(s.KnownWalkable), "Two scouts reserve separate reachable frontier regions");
            int start = s.discovered;
            bool distinct = true;
            for (int i = 0; i < 600; i++)
            {
                s.Tick();
                if (p.work == Work.Exploring && q.work == Work.Exploring)
                    distinct &= p.destination != q.destination && s.KnownWalkable(p.Next) && s.KnownWalkable(q.Next);
                Answer(s);
            }
            log.Add($"MEASURE two scouts, 60s gained {s.discovered-start} tiles, plans {p.frontierPlans} and {q.frontierPlans}");
            Check(distinct && s.discovered > start + 1000 && p.frontierPlans > 2 && q.frontierPlans > 2,
                "Concurrent scouts keep moving without sharing a reserved frontier");
            Assign(s, 5, Job.Idle);
            Check(p.destination == -1 && p.Next < 0 && p.bio.xp > xp && s.discovered > area, "Released scout keeps discoveries and training");
            s = Beside("Chest");
            var choice = s.choices.Single();
            var loaded = Clone(s);
            int before = loaded.Find(1).bio.xp;
            Check(loaded.Find(1).work == Work.Discovering && !loaded.Resolve(choice.site, 2)
                && loaded.Resolve(choice.site, 1) && !loaded.Resolve(choice.site, 0) && loaded.keys == 1 && loaded.gold == 0
                && loaded.Find(1).bio.xp == before + 24, "Saved chest choice spends one decision and pays one discovery");
            Until(loaded, () => loaded.Find(1).work == Work.Exploring);
            Check(loaded.Find(1).Next >= 0 && loaded.choices.Count == 0, "Scout automatically resumes after a decision");
            Assign(s, 1, Job.Harvester);
            Check(s.Resolve(choice.site,0) && s.gold == 50 && s.Find(1).Role == Job.Harvester && s.discoveries.Count == 1,
                "Role change preserves unresolved discoveries and credits their author");
            s = Beside("Crypt");
            Check(s.choices.Count == 0 && s.guarded.Count == 1 && !s.farSight && !s.swiftStep, "Guarded crypt offers no reward without a key");
            s = Settlement.Start(s.Map);
            s.keys = 1;
            Assign(s, 1, Job.Scout);
            s.Tick();
            var faster = Clone(s);
            Check(s.Resolve(s.choices[0].site,0) && s.keys == 0 && s.ScoutSight == 18
                && faster.Resolve(faster.choices[0].site,1) && faster.swiftStep && !faster.farSight, "One crypt key buys one of the two relics");
            s = Beside("Refugees");
            int group=s.choices[0].site;
            Check(!s.Resolve(group,0) && s.DecisionAt(group).deferred && s.Population==5 && s.people.Count==5 &&
                s.Resolve(group,1) && s.Population==5 && s.welcomeSpent==0,"An unaffordable group stays available until declined");
            s = Beside("Ruins");
            area = s.discovered;
            Check(s.Resolve(s.choices[0].site,0) && s.discovered > area && s.fog.Any(t => t == 139),
                "Beacon maps surrounding terrain as memory");
            s = Settlement.Start(m);
            for (int i = 0; i < s.fog.Length; i++) if (s.fog[i] == 0) s.fog[i] = 139;
            s.discovered = s.fog.Length;
            Assign(s, 5, Job.Scout);
            Until(s, () => s.Find(5).work == Work.Waiting);
            Check(s.Find(5).cell == s.HomeDoor && s.Find(5).blocked == "No reachable frontier", "Exhausted scout returns home and rests");
            int novice = Coverage(0,84);
            int trained = Coverage(600,84);
            Check(trained > novice, "Experienced scout covers more ground in the matched survey");
        }
    }
}
