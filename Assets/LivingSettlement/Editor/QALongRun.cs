using System;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        // Optional extended run. No injected stock, teleports or revealed fog.
        // Switch professions and cross save boundaries while the queue stays live.
        public static string Endurance()
        {
            var map = Crownmere();
            var s = Settlement.Start(map);
            Opening(s);
            RequestShed(s,14,81);
            var roles = new[] { Job.Lumber, Job.Lumber, Job.Harvester, Job.Builder, Job.Scout };
            int saves = 0, assignments = 0, removals = 0, placed = 1, resolved = 0;
            var rand = new Random(719);
            const int end = 12000;
            for (int tick = 1; tick <= end; tick++)
            {
                s.Tick();
                resolved += s.choices.Count;
                Answer(s);
                if (tick % 431 == 0)
                {
                    int offset = (tick / 431)%5;
                    foreach (var p in s.people)
                    {
                        var job = roles[(p.Id-1 + offset)%roles.Length];
                        if (s.Issue(p.Id,CivilianOrder.AssignRole,job)) assignments++;
                    }
                }
                if (tick % 307 == 0 && s.projects.Count(i => !s.jobs[i].cancelled) < 4)
                {
                    for (int attempt = 0; attempt < 36; attempt++)
                    {
                        int x = rand.Next(12,32), z = rand.Next(73,91);
                        if (s.Place(map.ID(x,z),out _)) { placed++; break; }
                    }
                }
                if (tick % 587 == 0)
                {
                    var project = s.jobs.LastOrDefault(t => t.type == SiteType.Project && !t.cancelled);
                    if (project != null && s.CancelProject(project.id)) removals++;
                }
                if (tick % 797 == 0)
                {
                    s = Settlement.Restore(map,s.Snapshot());
                    saves++;
                }
                if (tick%60 != 0) continue;
                s.Validate();
                int trees = 0, fruit = 0;
                foreach (var t in s.jobs)
                {
                    if (t.type == SiteType.Tree) trees += s.InitialYield(t.type,t.cell)-t.remaining;
                    if (t.type is SiteType.Berries or SiteType.Fish or SiteType.Deer) fruit += s.InitialYield(t.type,t.cell)-t.remaining;
                }
                foreach (var p in s.people)
                {
                    if (p.cargo == Goods.Wood) trees -= p.load;
                    if (p.cargo == Goods.Food) fruit -= p.load;
                }
                if (trees != s.woodDelivered || fruit != s.foodDelivered ||
                    s.people.Sum(p => p.bio.training[(int)Job.Lumber]) != 2*trees ||
                    s.people.Sum(p => p.bio.FoodCredit) != 2*fruit)
                    throw new Exception("Resource ledger diverged at tick " + tick);
            }
            if (s.woodDelivered < 300 || s.foodDelivered < 100 || s.completedProjects < 2 || saves < 10)
                throw new Exception($"Autonomy stalled at {s.woodDelivered} wood, {s.foodDelivered} food, {s.completedProjects} projects, {saves} saves");
            return $"PASS  {end/10} simulated seconds, {end/60} inventory audits, {assignments} role changes, " +
                $"{placed} blueprints, {s.completedProjects} built, {removals} cancellations or removals, {saves} reloads, " +
                $"{resolved} choices, {s.discovered} explored, {s.woodDelivered} wood, {s.foodDelivered} food";
        }
    }
}
