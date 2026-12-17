using System;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void Knowledge()
        {
            foreach(bool east in new[]{false,true})
            {
                var s=Settlement.Start(Crownmere(),east:east);
                var world=s.Map;
                var deposit=world.sites.First(a=>a.k=="Stone" && a.x>80==east);
                int at=world.Site(deposit);
                Check(s.Node(at)==null && s.ResourceDescription(at)=="" && s.fog[at]==0,
                    "Unseen deposits give no work or tooltip");
                Assign(s,5,Job.Scout);
                int mission=s.Mark(SurveyGoal.Visit,at,5);
                Until(s,()=>s.Order(mission)==null);
                var observed=s.Node(at);
                Check(observed!=null && observed.type==SiteType.Stone && observed.lastAccess==AccessReport.Open &&
                    s.ResourceDescription(at).Contains("Stone"),"A Scout records the deposit and its access for the faction");
                int away=s.Mark(SurveyGoal.Visit,s.HomeDoor,5);
                Until(s,()=>s.Order(away)==null);
                var clone=Settlement.Restore(world,s.DiskSnapshot());
                Check(clone.ResourceDescription(at).Contains("Last seen") && clone.Node(at).remaining==observed.remaining &&
                    clone.Node(at).lastAccess==observed.lastAccess,"Deposit memory survives leaving sight and reloading");
                foreach(var landmark in world.sites.Where(a=>a.k=="Fish" || a.k=="Deer" || a.k=="Gold"))
                    clone.Illuminate(world.Site(landmark),2,true);
                clone.UpdateSight();
                Assign(clone,5,Job.Harvester);
                Run(clone,100);
                Check(clone.jobs.Any(t=>t.type==SiteType.Gold) && clone.jobs.Any(t=>t.type==SiteType.Deer) &&
                    clone.jobs.Any(t=>t.type==SiteType.Fish) && clone.jobs.All(t=>
                    t.type is not (SiteType.Deer or SiteType.Fish or SiteType.Gold) || t.owner==0),
                    "Unreachable fish and deer are skipped while the connected food patch is productive");
                clone.Validate();
                var fruit=Settlement.Start(world,east:east);
                Check(fruit.jobs.Count(t=>t.type==SiteType.Berries)==3 && fruit.fruitCells.Count==36 &&
                    fruit.fruitCells.All(c=>world.cost[c]>0 && world.tiles[c]==0),"Twelve valid trios with exactly one known at the start");
                Assign(fruit,3,Job.Harvester);
                var g=fruit.Find(3);
                Until(fruit,()=>g.work==Work.Waiting && g.load==0,4300);
                int first=fruit.foodDelivered;
                Check(first==3*fruit.rules.bushFood && g.blocked.StartsWith("Known food exhausted") &&
                    fruit.jobs.Where(t=>t.type==SiteType.Berries).All(t=>t.complete && t.owner==0),
                    "Three finite bushes exhaust separately and retire assignments");
                fruit=Settlement.Restore(world,fruit.DiskSnapshot());
                g=fruit.Find(3);
                int history=g.bio.history.Count;
                int next=east?world.ID(124,83):world.ID(36,77);
                Check(fruit.Node(next)==null && g.work==Work.Waiting,"An unseen trio does not wake a Harvester");
                Assign(fruit,5,Job.Scout);
                fruit.Mark(SurveyGoal.Visit,next,5);
                Until(fruit,()=>fruit.foodDelivered>first,1800);
                Check(g.bio.history.Count==history && g.Role==Job.Harvester &&
                    fruit.jobs.Count(t=>t.type==SiteType.Berries)>=6 &&
                    g.bio.FoodCredit==2*fruit.foodDelivered,
                    "A Scout wakes the same Harvester without reassignment and a real delivery pays once");
                log.Add($"MEASURE {Bank(east)} berries exhausted at {first} delivered. Recovered to {fruit.foodDelivered} at {fruit.clock:F1}s");
            }
        }
    }
}
