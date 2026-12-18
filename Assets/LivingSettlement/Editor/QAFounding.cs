using System.IO;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void Founding()
        {
            var world=Crownmere();
            foreach(bool east in new[]{false,true})
            {
                string side=east?"East":"West";
                var s=Settlement.Start(world,east:east,wagon:true);
                var p=s.Find(2);
                s.otherGold=s.gold=23;
                s.keys=2;
                p.bio.training[(int)Job.Lumber]=18;
                int door=s.HomeDoor;
                Check(s.wagon && !s.founded && s.food==0 && s.Capacity==0 && s.suppliesPending && s.people.Count==5 && s.stores.Count==1 &&
                    !s.stores[0].active && !s.Issue(2,CivilianOrder.AssignRole,Job.Lumber) &&
                    !s.Place(s.Home,out _) && !s.Found(Nation.Crown,east),side+" packed wagon reserves one clearing without work orders");
                s=Settlement.Restore(world,s.Snapshot());
                Check(s.DeployWagon() && !s.DeployWagon() && !s.Found(Nation.Crown,east),
                    side+" repeated founding input cannot duplicate settlers");
                for(int i=0;i<9;i++)s.Tick();
                s=Settlement.Restore(world,s.Snapshot());
                var people=s.people.ToArray();
                var depot=s.stores[0];
                for(int i=9;i<Settlement.DeployDuration-1;i++)s.Tick();
                Check(s.deploymentTicks==1 && !s.founded && s.food==0 && s.openingSupply==0 && !s.DeployWagon(),side+" partial deployment resumes once at the saved tick");
                s.Tick();
                Check(s.deploymentTicks==0 && !s.wagon && s.founded && !s.DeployWagon() &&
                    s.people.SequenceEqual(people) && s.people.Select(a=>a.Id).SequenceEqual(new[]{1,2,3,4,5}) &&
                    s.fog.SequenceEqual(Settlement.Start(world,east:east).fog) &&
                    s.Population==5 && s.Capacity==8 && s.food==40 && s.openingSupply==40 && !s.suppliesPending &&
                    s.people.All(a=>a.Role==Job.Idle) && s.gold==23 && s.keys==2 && s.Find(2).bio.training[(int)Job.Lumber]==18 &&
                    s.stores.Count==1 && s.stores[0]==depot && s.HomeDoor==door && s.KnownWalkable(door) &&
                    depot.Accepts(Goods.Wood) && depot.Accepts(Goods.Food),side+" deployment opens the original door, inventory and careers intact");
                s=Settlement.Restore(world,s.Snapshot());
                Assign(s,2,Job.Lumber);
                Assign(s,3,Job.Harvester);
                Until(s,()=>s.foodDelivered>0 && s.wood>0);
                Check(s.stores.Count==1 && s.openingSupply==40 && s.FoodBalanced && s.wood==s.woodDelivered &&
                    s.gold==23 && !s.DeployWagon(),side+" saved camp accepts physical deliveries through the same door");
            }
            var quick=Settlement.Start(world);
            // Missing optional fields in an older v1 save default to an established camp.
            string legacy=System.Text.RegularExpressions.Regex.Replace(quick.Snapshot(),
                "\\\"(deploymentTicks|wagon)\\\":(0|false),","").Replace(",\"wagon\":false","").Replace(",\"deploymentTicks\":0","");
            var prior=Settlement.Restore(world,legacy);
            Check(!legacy.Contains("\"wagon\"") && !legacy.Contains("\"deploymentTicks\"") && prior.founded &&
                !prior.DeployWagon() && prior.Population==5,"A v1 quick-start save without wagon fields remains founded");
            var malformed=Settlement.Start(world,wagon:true);
            malformed.deploymentTicks=Settlement.DeployDuration+2;
            bool refused=false;
            try { Settlement.Restore(world,malformed.Snapshot()); } catch(InvalidDataException){refused=true;}
            Check(refused,"Corrupt founding timer cannot replace a live session");
        }
    }
}
