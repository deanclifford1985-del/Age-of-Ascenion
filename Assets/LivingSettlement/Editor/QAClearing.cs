using System;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static int ClearingPlot(Settlement s)=>s.east?s.Map.ID(145,82):s.Map.ID(15,78);

        static void Clearing()
        {
            foreach(bool east in new[]{false,true})
            {
                var s=Settlement.Start(Crownmere(),east:east);
                int site=ClearingPlot(s);
                int before=s.Blockers(site);
                Check(before>0 && !s.Place(site,out _) && s.Place(site,out _,true),
                    Bank(east)+" a real tree blocks normal placement. Clearing is explicit");
                int index=s.projects.Single();
                var area=s.jobs[index];
                var tree=s.jobs.First(t=>t.type==SiteType.Tree && Settlement.Inside(s.Map,site,t.cell));
                int id=tree.id;
                int supply=tree.remaining;
                Assign(s,4,Job.Builder);
                Run(s,65);
                Check(area.clearing && area.progress==0 && area.paid==0 && s.heldWood==0 &&
                    tree.remaining==supply && !s.KnownWalkable(tree.cell) && s.CancelProject(index) &&
                    !s.CancelProject(index) && s.Place(site,out _,true),"Builder alone cannot clear or charge the plot");
                index=s.projects.Last();
                var builder=s.Find(4);
                int plans=builder.plans;
                Assign(s,1,Job.Lumber);Assign(s,2,Job.Lumber);
                Check(s.Action(builder)==s.ClearingStatus(s.jobs[index]) && builder.plans==plans,
                    Bank(east)+" clearing activity reflects the new Lumber crew even while paused");
                Until(s,()=>tree.remaining<supply);
                int intermediate=tree.remaining;
                Check(intermediate>0 && !tree.complete && !s.Felled(tree.cell) && (tree.owner!=0)==s.people.Any(p=>p.ticket==id),
                    "Partial tree stands. Reservations remain exclusive");
                s=Settlement.Restore(s.Map,s.DiskSnapshot());
                tree=s.jobs[id];
                Check(tree.remaining==intermediate && s.jobs[index].clearing,"Partial cut and plan restored");
                Until(s,()=>tree.complete);
                Check(!s.Action(s.Find(4)).Contains("tree left") && !s.Action(s.Find(4)).Contains("trees left"),
                    Bank(east)+" the final cut removes the last blocker from the Builder's readout immediately");
                Check(s.Felled(tree.cell) && tree.owner==0 && tree.access<0 && s.MoveCost(tree.cell)>0 &&
                    s.people.All(p=>p.ticket!=id) && s.people.Any(p=>p.load>0),"Felling unblocks the terrain before cargo reaches storage");
                s=Settlement.Restore(s.Map,s.DiskSnapshot());
                Check(s.Felled(tree.cell) && s.Node(tree.cell).complete && s.Node(tree.cell).lastAccess==AccessReport.Depleted,
                    "Depletion and open terrain survive load");
                Until(s,()=>s.jobs[index].complete,2600);
                var job=s.jobs[index];
                Check(!job.clearing && s.Blockers(site)==0 && !s.KnownWalkable(tree.cell) && s.KnownWalkable(job.access) &&
                    s.spentWood==24 && s.heldWood==0 && s.woodDelivered==s.wood+s.spentWood,
                    "Tree-blocked land becomes a functional shed after delivery and revalidation");
                log.Add($"MEASURE {Bank(east)} tree #{id} at {s.Tile(tree.cell)} yield {supply} to {intermediate} to 0, {before} blockers, completed at {s.clock:F1}s");
                Check(s.CancelProject(index) && s.KnownWalkable(tree.cell) && !s.Place(s.Home,out _,true) &&
                    !s.Place(s.Map.ID(0,0),out _,true),"Removing a building exposes the cleared floor. Clearing respects other restrictions");
                s.Validate();
            }
        }
    }
}
