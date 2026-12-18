using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void Housing()
        {
            foreach(bool east in new[]{false,true})
            {
                var s=Settlement.Start(Crownmere(),east:east);
                string side=Bank(east);
                Check(s.founded && s.Capacity==8 && s.Population==5 && s.FreeBeds==3 && s.HeldBeds==0 &&
                    s.people.All(p=>p.Role==Job.Idle) && s.food==40 && s.openingSupply==40 &&
                    !s.Found(Nation.Crown,east) && !s.DeployWagon() && s.food==40 && s.GoldBalanced && s.FoodBalanced,
                    side+" five idle founders, eight beds, no order and one grant of forty food");
                var site=SiteAt(s,Facility.Cottage);
                Check(s.Price(Facility.Cottage)==60 && site.paid==0 && s.Capacity==8 &&
                    s.CancelProject(site.id) && s.Capacity==8,side+" no beds for unbuilt or cancelled plans");
                Assign(s,1,Job.Lumber);
                Assign(s,2,Job.Lumber);
                Assign(s,3,Job.Harvester);
                Assign(s,4,Job.Builder);
                site=SiteAt(s,Facility.Cottage);
                Until(s,()=>site.progress>0,3000);
                Check(!site.complete && site.paid==60 && s.heldWood==60 && s.Capacity==8,
                    side+" funded construction adds no early beds");
                Until(s,()=>site.complete);
                int first=site.id;
                s=Settlement.Restore(s.Map,s.DiskSnapshot());
                Check(s.Capacity==13 && s.spentWood==60 && s.heldWood==0 && s.openingSupply==40,
                    side+" exactly 13 beds on completion and reload");
                int second=Construct(s,Facility.Cottage).id;
                Check(s.Capacity==18 && s.spentWood==120 && s.CancelProject(first) && s.Capacity==13 &&
                    !s.CancelProject(first) && s.CancelProject(second) && s.Capacity==8 && s.Population==5,
                    side+" 8 to 13 to 18 and back, no duplicate loss or eviction");
                int free=s.FreeBeds;
                s.Find(5).bio.dead=true;
                s=Settlement.Restore(s.Map,s.DiskSnapshot());
                Run(s,10);
                Check(s.Population==4 && s.FreeBeds==free+1 && s.Demand==12 && s.people.Count==5,
                    side+" one death frees one bed and one ration share, with identity retained");
                s.Validate();
            }
        }
    }
}
