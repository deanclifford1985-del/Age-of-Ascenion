using System;
using System.IO;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void Opening(Settlement game)
        {
            Assign(game, 1, Job.Lumber);
            Assign(game, 2, Job.Lumber);
            Assign(game, 3, Job.Gatherer);
            Assign(game, 4, Job.Builder);
            Assign(game, 5, Job.Scout);
        }

        static void AdvanceWithChoices(Settlement game, int ticks)
        {
            for (int i = 0; i < ticks; i++)
            {
                game.Tick();
                Answer(game);
            }
        }

        static partial void Integration()
        {
            var m = Crownmere();
            var s = Settlement.Start(m);
            var site = RequestShed(s,14,81);
            int initial = s.discovered;
            Opening(s);
            Until(s, () => site.progress > 0 && s.people.Any(p => p.load > 0 && p.fraction > 0));
            var stream = s.people.First(p => p.load > 0);
            int id = stream.Id;
            string path = Path.Combine(Path.GetTempPath(),"Crownmere-" + Guid.NewGuid().ToString("N") + ".json");
            Settlement saved;
            try
            {
                s.Save(path);
                saved = Settlement.Load(m,path);
                var worker = saved.Find(id);
                Check(saved.jobs[site.id].progress == site.progress && saved.heldWood == Settlement.ShedCost
                    && saved.jobs[site.id].owner == 4 && saved.fog.SequenceEqual(s.fog) && saved.discovered == s.discovered
                    && stream.load == worker.load && stream.batch == worker.batch && stream.route.SequenceEqual(worker.route)
                    && Math.Abs(stream.fraction-worker.fraction) < .00001f && stream.cursor == worker.cursor,
                    "Disk save restores partial movement, sealed cargo, fog, job owner and construction escrow");
                AdvanceWithChoices(saved,1200);
                AdvanceWithChoices(s,1200);
                s.Validate();
                saved.Validate();
                Check(s.people.All(p => saved.Find(p.Id).cell == p.cell && saved.Find(p.Id).bio.xp == p.bio.xp
                    && saved.Find(p.Id).trips == p.trips && saved.Find(p.Id).batch == p.batch)
                    && s.discovered == saved.discovered && s.wood == saved.wood && s.food == saved.food
                    && s.haulSteps == saved.haulSteps && s.discoveries.SequenceEqual(saved.discoveries),
                    "Reloaded and uninterrupted settlements agree after 120 more seconds");
                Check(s.people.All(p => p.bio.xp > 0) && s.people.Count == 5 && s.stores.Count == 2
                    && s.wood + 24 == s.woodDelivered && s.food == s.foodDelivered && s.discovered > initial
                    && s.food > 0 && s.wood > 0 && s.heldWood == 0 && s.spentWood == 24,
                    "Two Lumber, Gatherer, Builder and Scout all contribute autonomously");
                log.Add($"MEASURE five roles at {s.clock:F1}s, {s.woodDelivered} wood delivered, {s.wood} spendable, " +
                    $"{s.food} food, {s.completedProjects} shed, {s.discovered-initial} new tiles");
                s.Save(path);
                var older = Settlement.Load(m, path + ".bak");
                Check(older.ticks < s.ticks && older.heldWood == 24 && Settlement.Load(m,path).ticks == s.ticks,
                    "New save atomically replaces the slot and retains the previous generation");
                var suspect = older.Find(id);
                suspect.lastPaid = suspect.batch;
                bool rejected = false;
                try { Settlement.Restore(m,older.Snapshot()); }
                catch (InvalidDataException) { rejected = true; }
                Check(rejected && s.wood + 24 == s.woodDelivered, "Previously paid cargo in a save is rejected before replacing live state");
            }
            finally
            {
                foreach (string suffix in new[] { "", ".bak", ".writing" }) if (File.Exists(path+suffix)) File.Delete(path+suffix);
            }
            var old = s.Find(1);
            s = Settlement.Start(m);
            s.Validate();
            Check(old != s.Find(1) && s.Population == 5 && s.wood == 0 && s.food == 0 && s.choices.Count == 0
                && s.stores.Count == 1 && s.stores[0].Camp && s.jobs.All(t => t.owner == 0 && t.Open)
                && s.discovered == initial && s.people.All(p => p.Role == Job.Idle && p.bio.xp == 0 && p.load == 0 && p.Next < 0),
                "Reset yields one founded camp, exactly five idle people and fresh sight, resources and reservations");
            var east = Settlement.Start(m,Nation.Grove,true);
            east.Validate();
            Check(east.people.All(p => east.KnownWalkable(p.cell)) && east.KnownWalkable(east.HomeDoor) &&
                east.people.All(p => p.bio.potential == s.Find(p.Id).bio.potential),
                "The opposite bank uses a valid matched opening");
            var fixture = Beside("Chest");
            var restored = Settlement.Restore(fixture.Map,fixture.Snapshot());
            Check(restored.choices.Count == 1 && restored.Resolve(restored.choices[0].site, 0) && restored.gold == 50,
                "Production snapshot retains pending decisions");
        }
    }
}
