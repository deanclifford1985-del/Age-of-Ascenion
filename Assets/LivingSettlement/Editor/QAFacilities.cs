using System;
using System.Linq;
using System.Collections.Generic;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static Ticket SiteAt(Settlement s,Facility type,int near=-1)
        {
            if(near<0)near=s.HomeDoor;
            foreach(int center in Enumerable.Range(0,s.fog.Length)
                .Where(i=>s.fog[i]>0 && s.Taxicab(s.Home,i)<21)
                .OrderBy(i=>s.Taxicab(i-2*s.Map.n,near)))
                if(s.Place(center,out _,type:type))return s.jobs[s.projects.Last()];
            throw new Exception($"No {type} site on {Bank(s.east)} {s.Locked(type)}");
        }

        static Ticket Construct(Settlement s,Facility type,int near=-1)
        {
            var t=SiteAt(s,type,near);
            Until(s,()=>t.complete,9000);
            if(t.paid!=s.Price(type))throw new Exception("Price mismatch "+type);
            return t;
        }

        static Settlement Crew(bool east)
        {
            var s=Settlement.Start(Crownmere(),east:east);
            s.Illuminate(s.Home,19,true);
            Assign(s,1,Job.Lumber);
            Assign(s,2,Job.Lumber);
            Assign(s,4,Job.Builder);
            return s;
        }

        static void Rest(Settlement s)
        {
            foreach(var p in s.people)if(!p.Military && p.Role!=Job.Idle)Assign(s,p.Id,Job.Idle);
            Until(s,()=>s.people.All(p=>p.load==0));
        }

        static void Facilities()
        {
            foreach(bool east in new[]{false,true})
            {
                var s=Crew(east);
                var door=s.HomeDoor;
                int berry=s.Map.Site(s.Map.sites.First(a=>a.k=="Berries" && a.x>80==east));
                int mineral=s.Map.Site(s.Map.sites.First(a=>a.k=="Stone" && a.x>80==east));
                Check(s.Locked(Facility.TrainingGrounds).Contains("Cottage") &&
                    s.Locked(Facility.ArcheryRange).Contains("Lumber Shed") &&
                    !s.Place(s.Home,out _,type:Facility.TrainingGrounds) &&
                    s.Price(Facility.Cottage)==80 && s.Price(Facility.Excavation)==90 &&
                    s.Price(Facility.Farm)==120 && s.Price(Facility.Granary)==60,
                    Bank(east)+" trial prices and two independent facility locks");
                var granary=Construct(s,Facility.Granary,berry);
                Rest(s);
                int gid=granary.id;
                var stock=s.stores.Single(d=>!d.Camp);
                Check(stock.Accepts(Goods.Food) && !stock.Accepts(Goods.Wood) && !stock.Accepts(Goods.Gold) &&
                    !stock.Accepts(Goods.Stone) && s.spentWood==60 && s.foodDelivered==0,"Granary is food-only");
                (double steps,double seconds,int units) Trial(bool active)
                {
                    var branch=Settlement.Restore(s.Map,s.DiskSnapshot());
                    if(!active)branch.CancelProject(gid);
                    Assign(branch,3,Job.Harvester);
                    Until(branch,()=>branch.foodTrips==12,4000);
                    return (branch.foodHaulSteps/12.0,branch.foodHaulTicks/120.0,branch.foodDelivered);
                }
                var before=Trial(false);
                var after=Trial(true);
                log.Add($"MEASURE {Bank(east)} Granary {s.Tile(granary.cell)} 12 matched deliveries, food {before.units}/{after.units}, steps {before.steps:F2}/{after.steps:F2}, seconds {before.seconds:F2}/{after.seconds:F2}");
                Check(after.steps<before.steps && after.seconds<before.seconds && before.units==after.units,
                    "Granary shortens actual steps and pickup-to-deposit time across the same number of loads");
                var lost=Settlement.Restore(s.Map,s.DiskSnapshot());
                Assign(lost,3,Job.Harvester);
                var carrier=lost.Find(3);
                Until(lost,()=>carrier.load>0 && carrier.store>0);
                int amount=carrier.load;
                Check(lost.CancelProject(gid) && !lost.CancelProject(gid),"A completed Granary closes once");
                Until(lost,()=>carrier.trips>0);
                Check(lost.foodDelivered==amount && carrier.cell==lost.HomeDoor && lost.spentWood==60,
                    "Granary loss preserves cargo without a refund");

                Assign(s,1,Job.Lumber);Assign(s,2,Job.Lumber);Assign(s,4,Job.Builder);
                int cold=Enumerable.Range(0,s.fog.Length).First(i=>s.fog[i]>0 && s.Map.soil[i]<45 && s.PlotError(i)=="");
                Check(!s.Place(cold,out var why,type:Facility.Farm) && why.Contains("soil"),
                    "Infertile ground explicitly rejected");
                var farm=Construct(s,Facility.Farm,granary.access);
                var field=s.Field(farm);
                Rest(s);
                // Isolate the field timer. A separate mixed test works
                // wild food while the same field is growing.
                ExhaustWild(s);
                Assign(s,3,Job.Harvester);
                Until(s,()=>field.ripeTick>0);
                int fid=farm.id;
                Check(s.foodDelivered==0 && field.owner==0 && field.ripeTick>s.ticks &&
                      s.Map.soil[farm.cell]>=s.rules.farmFertility,"A real planting starts the clock without paying food");
                var timer=Settlement.Restore(s.Map,s.DiskSnapshot());
                var crop=timer.Field(timer.jobs[fid]);
                var planter=timer.Find(3);
                Until(timer,()=>planter.work==Work.Waiting);
                int samples=0;
                while(timer.ticks<crop.ripeTick)
                {
                    if(planter.work==Work.Waiting)
                    {
                        if(timer.Action(planter)!=timer.FieldReport(crop))
                            throw new InvalidOperationException("Stale Harvester countdown at "+timer.ticks+": "+
                                timer.Action(planter)+" instead of "+timer.FieldReport(crop));
                        samples++;
                    }
                    timer.Tick();
                }
                Check(samples>100 && !timer.Action(planter).StartsWith("Growing") && timer.foodDelivered==0,
                    Bank(east)+" waiting Harvester shows the field countdown each tick through ripening without prepayment");
                Assign(s,3,Job.Idle);
                s=Settlement.Restore(s.Map,s.DiskSnapshot());
                Run(s,320);
                Check(s.foodDelivered==0 && s.Field(s.jobs[fid]).remaining==16,"Unattended crops wait, including across reload");
                Assign(s,3,Job.Harvester);Assign(s,5,Job.Harvester);
                Until(s,()=>s.foodDelivered>=32,3000);
                Check(s.foodDelivered==32 && s.people.Sum(p=>p.bio.FoodCredit)==64 &&
                    s.journal.Any(line=>line.Contains("Food to Granary")),"Farm repeats with one exclusive field and local food delivery");
                Until(s,()=>s.people.Any(p=>p.load>0));
                var farmer=s.people.First(p=>p.load>0);
                int sent=s.foodDelivered+farmer.load;
                Check(s.CancelProject(fid) && s.Field(s.jobs[fid]).cancelled,"Losing the Farm retires the field ticket");
                Rest(s);
                Check(s.foodDelivered==sent,"Grain already in transit survives field loss");
                s.Validate();

                Assign(s,1,Job.Lumber);Assign(s,2,Job.Lumber);Assign(s,4,Job.Builder);
                // Keep the door a few steps away so there is a journey to interrupt.
                var mine=Construct(s,Facility.Excavation,mineral+(east?4:-4));
                var depot=s.stores.First(d=>d.id==mine.id+1);
                Check(depot.Accepts(Goods.Stone) && depot.Accepts(Goods.Gold) && !depot.Accepts(Goods.Food) &&
                    !depot.Accepts(Goods.Wood) && s.DepositSurvey(mine.cell).Contains("Stone ~") && s.stone==0,
                    "Known mineral access is reported and no mineral prerequisite blocks the first site");
                Assign(s,3,Job.Miner);
                s.Prefer(3,Mining.Stone);
                Until(s,()=>s.stone>0 && s.Find(3).load>0 && s.Find(3).store==depot.id,3000);
                int stone=s.stone+s.Find(3).load;
                Assign(s,3,Job.Idle);
                s.CancelProject(mine.id);
                Until(s,()=>s.stone==stone);
                Check(s.Find(3).cell==door,"Lost Excavation Site reroutes a loaded miner");
                Construct(s,Facility.Cottage);
                Check(s.Locked(Facility.TrainingGrounds)=="" && s.Locked(Facility.ArcheryRange)!="",
                    "Cottage unlocks melee. Archery also needs a shed");
                Construct(s,Facility.LumberShed);
                Construct(s,Facility.ArcheryRange);
                Check(s.Built(Facility.TrainingGrounds)==0 && s.Built(Facility.ArcheryRange)==1,
                    "Archery can come first");
                var training=SiteAt(s,Facility.TrainingGrounds);
                Until(s,()=>training.progress>0,5000);
                int balance=s.wood+s.heldWood;
                s=Settlement.Restore(s.Map,s.DiskSnapshot());
                Check(s.heldWood==140 && s.CancelProject(training.id) && !s.CancelProject(training.id) &&
                    s.heldWood==0 && s.wood==balance,"Military blueprint refunds exactly once across reload");
                Construct(s,Facility.TrainingGrounds);
                s=Settlement.Restore(s.Map,s.DiskSnapshot());
                Check(s.completedProjects==7 && s.spentWood==654 && s.heldWood==0 &&
                    s.woodDelivered==s.wood+s.spentWood && s.stores.Count==4,
                    "All seven projects funded by physical deliveries, only three depots");
                log.Add($"MEASURE {Bank(east)} all seven projects, {s.spentWood} wood spent, {s.foodDelivered} farm food, {s.stone} stone");
            }
        }
    }
}
