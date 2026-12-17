using System;
using System.Collections.Generic;
using static System.Math;

namespace Ascension.Settlers
{
    [Serializable]
    public sealed class Labour
    {
        public int person, units;
    }

    public sealed partial class Settlement
    {
        public const int ShedCost = 24;
        public const int BuildUnits = 1200;
        public int heldWood, spentWood;
        public List<int> projects = new List<int>();
        int Door(int center) => center - 2 * map.n;

        public string PlotError(int center)
        {
            if (!founded) return "Found the campsite before placing a building";
            if (center < 0 || X(center) < 1 || X(center) >= map.n-1 || Z(center) < 2 || Z(center) >= map.n-1)
                return "Choose a site inside the map";
            for (int dz = -1; dz <= 1; dz++)
            for (int dx = -1; dx <= 1; dx++)
            {
                int i = center + dx + dz * map.n;
                if (fog[i] == 0) return "Explore the whole site first";
                if (!KnownWalkable(i) || map.Water(i) || sitesByCell.ContainsKey(i))
                    return "Needs 3 x 3 clear land";
                foreach (var store in stores)
                    if (store.active && store.door == i) return "Keep the storage entrance clear";
                foreach (int id in projects)
                    if (jobs[id].Open && jobs[id].access == i) return "Keep the blueprint entrance clear";
                foreach (var p in people)
                    if (p.cell == i || p.Next == i || p.Enrolled && p.destination==i || p.ticket >= 0 && jobs[p.ticket].access == i)
                        return "Occupied by a settler";
            }
            int door = Door(center);
            foreach(var p in people)
                if (p.Enrolled && p.destination==door) return "Keep the training place clear";
            if (!KnownWalkable(door) || map.Water(door) || sitesByCell.ContainsKey(door))
                return "Needs an open south entrance";
            return "";
        }

        // The player supplies a settlement site only. No worker can be addressed here.
        public bool Place(int center, out string reason)
        {
            reason = PlotError(center);
            if (reason.Length > 0) return false;
            int door = Door(center);
            var camp = stores[0].Routes(this);
            if (!camp.Found(door)) { reason = "No known route from camp"; return false; }
            Footprint(center, true);
            paths.Search(this, HomeDoor);
            bool usable = paths.Found(door);
            foreach (var p in people)
                if (camp.Found(p.cell) && !paths.Found(p.cell)) usable = false;
            foreach (int id in projects)
                if (!jobs[id].cancelled && camp.Found(jobs[id].access) && !paths.Found(jobs[id].access)) usable = false;
            if (!usable)
            {
                Footprint(center, false);
                reason = "This site cuts off access";
                return false;
            }
            var t = Enqueue(SiteType.Shed, center, 0);
            t.access = door;
            t.contributions = new List<Labour>();
            projects.Add(t.id);
            Fund(t);
            WakeBuilders();
            visualRevision++;
            return true;
        }

        bool Fund(Ticket t)
        {
            if (t.paid == ShedCost) return true;
            if (wood < ShedCost || !t.Open) return false;
            wood -= ShedCost;
            heldWood += ShedCost;
            t.paid = ShedCost;
            return true;
        }

        void WakeBuilders()
        {
            foreach (var p in people)
                if (p.Role == Job.Builder && p.work == Work.Waiting && p.load == 0) p.due = clock;
        }

        void StorageChanged()
        {
            // Re-evaluate at a tile boundary. A partially traversed edge is retained.
            foreach (var p in people)
            {
                if (p.work == Work.Hauling && p.fraction > 0) p.reconsider = true;
                if (p.load > 0 && (p.work == Work.Waiting || p.work == Work.Unloading || p.work == Work.Hauling && p.fraction == 0))
                {
                    ReleaseWork(p);
                    p.due = clock;
                    p.work = Work.Planning;
                }
            }
            sightDirty = true;
            visualRevision++;
        }

        public bool CancelProject(int id)
        {
            if ((uint)id >= jobs.Count) return false;
            var t = jobs[id];
            if (t.type != SiteType.Shed || t.cancelled) return false;
            if (t.complete)
            {
                var store = stores.Find(d => d.id == id+1);
                if (store == null || !store.active) return false;
                store.active = false;
            }
            else
            {
                wood += t.paid;
                heldWood -= t.paid;
                t.paid = 0;
                if (t.owner != 0)
                {
                    var builder = Find(t.owner);
                    ReleaseWork(builder);
                    builder.work = Work.Planning;
                    builder.due = clock;
                }
            }
            t.cancelled = true;
            Footprint(t.cell, false);
            WakeBuilders();
            StorageChanged();
            return true;
        }

        partial void PlanBuilder(Person p)
        {
            string reason = "Waiting for a blueprint";
            bool searched = false;
            foreach (int id in projects)
            {
                var t = jobs[id];
                if (!t.Open || t.owner != 0) continue;
                if (!searched) { paths.Search(this, p.cell); searched = true; }
                if (!paths.Found(t.access)) { reason = "Blueprint entrance blocked"; continue; }
                if (!Fund(t)) { reason = $"Need {ShedCost-wood} more wood"; continue; }
                if (!Reserve(p, t, t.access)) { reason = "Entrance in use"; continue; }
                Log(p, $"Building at {Tile(t.cell)}, {t.paid} wood reserved");
                Travel(p, Work.Approach, t.access, paths);
                return;
            }
            if (!ClearEntrance(p)) Wait(p, reason);
        }

        partial void BuildProject(Person p)
        {
            var t = jobs[p.ticket];
            if (!t.Open || t.owner != p.Id || t.paid != ShedCost || t.access != p.cell || !KnownWalkable(p.cell))
            { Wait(p, "Blueprint entrance blocked"); return; }
            int units = Min(BuildUnits - t.progress, 8 + p.bio.agility / 20 + p.Skill / 12);
            t.progress += units;
            var entry = t.contributions.Find(e => e.person == p.Id);
            if (entry == null)
            {
                entry = new Labour { person = p.Id };
                t.contributions.Add(entry);
            }
            entry.units += units;
            if (t.progress < BuildUnits) return;
            t.complete = true;
            heldWood -= t.paid;
            spentWood += t.paid;
            completedProjects++;
            stores.Add(new Store { id = t.id + 1, cell = t.cell, door = t.access });
            foreach (var part in t.contributions)
                Find(part.person).bio.Contribute(Job.Builder, part.units * 60 / BuildUnits, council);
            Log(p, $"Lumber Shed opened at {Tile(t.cell)}");
            ReleaseWork(p);
            p.work = Work.Planning;
            p.due = clock + .2f;
            StorageChanged();
        }
    }
}
