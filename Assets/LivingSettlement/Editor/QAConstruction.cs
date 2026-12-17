using System;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static Ticket RequestShed(Settlement s, int x = 14, int z = 80)
        {
            if (!s.Place(s.Map.ID(x,z), out string reason))
                throw new Exception("Cannot place shed at " + x + ", " + z + "  " + reason);
            return s.jobs[s.projects.Last()];
        }

        static Settlement Clone(Settlement s)
        {
            var copy = Read<Settlement>(Write(s));
            copy.Bind(s.Map);
            return copy;
        }

        static (int wood, double haul) Throughput(Settlement state, bool keep)
        {
            var s = Clone(state);
            if (!keep && !s.CancelProject(s.projects[0])) throw new Exception("Cannot set up camp-only run");
            Assign(s, 1, Job.Lumber);
            Assign(s, 2, Job.Lumber);
            int wood = s.woodDelivered, trips = s.woodTrips, steps = s.haulSteps;
            const int duration = 180;
            Run(s, duration * 10);
            wood = s.woodDelivered - wood;
            trips = s.woodTrips - trips;
            steps = s.haulSteps - steps;
            double haul = (double)steps / trips;
            log.Add($"MEASURE seed {s.Map.seed} {(keep ? "shed" : "camp")} {duration}s, {wood} wood, {trips} trips, " +
                $"{steps} loaded tiles, {wood*60d / duration:F2} wood/min, {haul:F2} tiles/trip");
            return (wood, haul);
        }

        static partial void Construction()
        {
            var m = Crownmere();
            var s = Settlement.Start(m);
            var b = s.Find(4);
            Assign(s, 4, Job.Builder);
            Check(!s.Place(s.Home, out _) && !s.Place(m.ID(18,76), out _) && !s.Place(m.ID(78,78), out _)
                  && !s.Place(m.ID(18,80), out _) && !s.Place(-1,out _), "Reject overlap, landmarks, fog, people and off-map placement");
            var site = RequestShed(s);
            Run(s, 25);
            Check(b.blocked == "Need 24 more wood" && site.owner == 0 && site.paid == 0
                && s.stores.Count == 1 && !s.KnownWalkable(site.cell), "Unfunded blueprint explains shortage and cannot accept wood");
            s.wood = 8;
            int attempts = b.plans;
            Check(s.Action(b)=="Need 16 more wood" && b.plans==attempts && site.paid==0 && s.wood==8,
                "Live Builder shortage reflects a delivery between retries without claiming a job");
            s.wood = Settlement.ShedCost;
            Check(s.Action(b)=="Checking the building site" && site.owner==0 && site.paid==0,
                "Fully available wood does not imply a reservation before the next plan");
            s.obstacles[site.access] = true;
            s.revision++;
            Run(s, 40);
            Check(b.blocked == "Blueprint entrance blocked" && site.owner == 0 && s.wood == 24, "Inaccessible blueprint retries with no charge");
            s.obstacles[site.access] = false;
            s.revision++;
            Until(s, () => site.progress >= 150);
            Check(site.paid == 24 && s.wood == 0 && s.heldWood == 24 && s.stores.Count == 1 && site.owner == 4,
                "One Builder holds one reservation until completion");
            Check(s.CancelProject(site.id) && !s.CancelProject(site.id) && s.wood == 24 && s.heldWood == 0
                && s.KnownWalkable(site.cell) && b.bio.xp == 0 && b.ticket < 0 && site.owner == 0,
                "Cancel mid-build returns escrow once and releases worker and space");
            site = RequestShed(s);
            Until(s, () => site.progress >= 600);
            int progress = site.progress;
            Assign(s, 4, Job.Idle);
            Assign(s, 5, Job.Builder);
            Run(s, 2);
            Check(site.progress == progress && site.owner == 5 && s.heldWood == 24 && s.wood == 0,
                "Replacement builder continues the original job and payment");
            Until(s, () => site.complete);
            Check(s.completedProjects == 1 && s.stores.Count == 2 && s.spentWood == 24 && s.heldWood == 0
                && s.wood == 0 && b.bio.xp > 0 && b.bio.xp + s.Find(5).bio.xp <= 60 && s.Find(5).bio.xp > 0
                && s.Nearest(site.access,Goods.Food,out _).Camp && !s.Nearest(site.access,Goods.Wood,out _).Camp,
                "A finished shed accepts only wood, work credit follows both contributors");
            var a = s.Find(1);
            Assign(s, 1, Job.Lumber);
            Until(s, () => a.work == Work.Hauling && a.store != 0 && a.fraction > 0);
            int cargo = a.load, stock = s.wood, trips = a.trips, xp = a.bio.xp;
            Check(s.CancelProject(site.id) && s.wood == stock && !s.stores[1].active && !s.CancelProject(site.id),
                "Lost storage removed mid-haul with no construction refund");
            Until(s, () => a.trips > trips);
            Check(s.wood == stock + cargo && a.cell == s.HomeDoor && a.load == 0 && a.bio.xp == xp + cargo*2,
                "Same consignment reroutes to campsite after shed loss");

            // Produce the cost on the actual map. Fork one snapshot after construction
            // so stats, terrain knowledge, depleted nodes and starting positions match.
            s = Settlement.Start(m);
            site = RequestShed(s, 14, 81); // Leave a row of travel between the door and the nearest tree.
            Assign(s, 1, Job.Lumber);
            Assign(s, 2, Job.Lumber);
            Assign(s, 4, Job.Builder);
            Until(s, () => site.paid > 0);
            Assign(s, 1, Job.Idle);
            Assign(s, 2, Job.Idle);
            Until(s, () => site.complete && s.people.All(p => p.load == 0));
            Assign(s, 4, Job.Idle);
            Check(s.wood + s.spentWood == s.woodDelivered && s.heldWood == 0 && s.Find(4).bio.xp == 60,
                "Delivered wood funds a full automatic construction exactly once");
            var baseline = Throughput(s, false);
            var built = Throughput(s, true);
            Check(built.wood > baseline.wood && built.haul < baseline.haul,
                "Matched run produces more wood with shorter real loaded trips");
        }
    }
}
