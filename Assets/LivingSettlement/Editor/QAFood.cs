using System;
using System.Linq;
using System.IO;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void ExhaustWild(Settlement s,int preserve=-1)
        {
            foreach(var t in s.jobs)
            {
                if(t.cell==preserve || t.type is not (SiteType.Berries or SiteType.Fish or SiteType.Deer))continue;
                if(t.owner!=0)throw new Exception("Cannot retire a reserved fixture");
                t.complete=true;
                t.remaining=0;
                t.lastAccess=AccessReport.Depleted;
            }
        }

        static void Food()
        {
            var simple=Settlement.Start(Crownmere());
            var bio=simple.Find(2).bio;
            for(int i=1;i<=37;i++)
            {
                bio.Contribute(Job.Fisher,1,simple.council);
                if(bio.xp!=i || bio.FoodCredit!=i || bio.MethodCredit(Job.Fisher)!=i ||
                    bio.training[(int)Job.Fisher]!=i/4 || bio.training[(int)Job.Harvester]!=i-i/4)
                    throw new Exception("Split at "+i);
                simple=Settlement.Restore(simple.Map,simple.DiskSnapshot());
                bio=simple.Find(2).bio;
            }
            Check(bio.xp==37 && bio.foodRemainder[3]==1,"One XP at a time conserves all 37 points through delivery splits and reloads");

            foreach(bool east in new[]{false,true})
            {
                string bank=Bank(east);
                foreach(var method in new[]{Job.Fisher,Job.Hunter})
                {
                    bool fish=method==Job.Fisher;
                    var s=Settlement.Start(Crownmere(),east:east,settings:new PlaytestSettings{
                        fishFood=17,deerFood=17,escapeEvery=fish?0:2,noHuntingKit=!fish,noFishingTackle=fish});
                    var spot=s.Map.sites.First(a=>a.k==(fish?"Fish":"Deer") && (a.x>80)==east);
                    int at=s.Map.Site(spot);
                    Check(s.Node(at)==null,bank+" hidden "+method+" offers no task");
                    s.Illuminate(s.Home,9+s.Taxicab(s.Home,at),true);
                    s.Illuminate(at,10,true);
                    ExhaustWild(s,at);
                    var node=s.Node(at);
                    Assign(s,3,Job.Harvester);
                    var worker=s.Find(3);
                    Until(s,()=>worker.work==Work.Waiting);
                    Check(worker.blocked.Contains(fish?"tackle":"bow") && worker.ticket<0 && s.foodDelivered==0,
                        bank+" missing equipment explains blocked "+method);
                    s.rules.noHuntingKit=s.rules.noFishingTackle=false;
                    if(fish)
                    {
                        Until(s,()=>worker.ticket>=0 && worker.Next>=0);
                        int approach=node.access;
                        s.obstacles[approach]=true;
                        s.revision++;
                        Until(s,()=>worker.work==Work.Waiting);
                        Check(worker.ticket<0 && node.owner==0 && node.remaining==17 &&
                            worker.load==0 && worker.bio.xp==0 && worker.blocked.Contains("blocked"),
                            bank+" lost fishing approach releases its reservation and grants nothing");
                        s.obstacles[approach]=false;
                        s.revision++;
                    }
                    Until(s,()=>worker.work==Work.Harvesting,3500);
                    Check(node.owner==worker.Id && s.Taxicab(worker.cell,at)==1 && s.KnownWalkable(worker.cell) &&
                        !s.Reserve(s.Find(2),node,worker.cell) && worker.bio.xp==0,
                        bank+" "+method+" uses one reachable position with no contested harvest");
                    Until(s,()=>worker.load>0);
                    int amount=worker.load;
                    Check(worker.cargoTrade==method && node.remaining==17-amount && s.foodDelivered==0 && worker.bio.xp==0,
                        "A sealed catch debits the real source only");
                    Assign(s,3,Job.Builder);
                    s=Settlement.Restore(s.Map,s.DiskSnapshot());
                    worker=s.Find(3);
                    node=s.Node(at);
                    Until(s,()=>worker.load==0,4000);
                    Check(worker.bio.MethodCredit(method)==2*amount && worker.bio.FoodCredit==2*amount &&
                        worker.bio.xp==2*amount && !s.Deposit(worker),bank+" method survives a job change, haul and reload");
                    Assign(s,3,Job.Harvester);
                    if(!fish)
                    {
                        Until(s,()=>node.attempts==2,4000);
                        Check(node.availableTick>s.ticks && node.remaining==17-amount && worker.load==0 &&
                            s.foodDelivered==amount && worker.bio.xp==2*amount,bank+$" escaped deer give no cargo or credit (cooldown {node.availableTick-s.ticks}, remaining {node.remaining} after {amount}, carried {worker.load}, delivered {s.foodDelivered}, XP {worker.bio.xp})");
                    }
                    Until(s,()=>node.complete && worker.load==0,12000);
                    Check(s.foodDelivered==17 && node.remaining==0 && node.owner==0 &&
                        worker.bio.MethodCredit(method)==34 && worker.bio.FoodCredit==34 && s.FoodBalanced,
                        bank+" finite "+method+" deliveries reconcile through the final small batch");
                    s.Validate();
                    log.Add($"MEASURE {bank} {method} at {s.Tile(at)}, {s.foodDelivered} delivered, {s.foodTrips} trips, {worker.bio.xp} XP, {s.clock:F1}s");
                }

                var farmGame=Crew(east);
                var building=Construct(farmGame,Facility.Farm);
                Rest(farmGame);
                var field=farmGame.Field(building);
                // First plant with only a field available. Then expose another
                // known trio during growth and verify mixed assignments.
                ExhaustWild(farmGame);
                Assign(farmGame,3,Job.Harvester);
                Until(farmGame,()=>field.ripeTick>0);
                int ready=field.ripeTick;
                int patch=farmGame.fruitCells.Where(i=>farmGame.fog[i]==0).OrderBy(i=>farmGame.Taxicab(i,farmGame.Home)).First();
                farmGame.Illuminate(farmGame.Home,2+farmGame.Taxicab(patch,farmGame.Home),true);
                var harvester=farmGame.Find(3);
                int history=harvester.bio.history.Count;
                Until(farmGame,()=>harvester.ticket>=0);
                Check(farmGame.ticks<ready && farmGame.jobs[harvester.ticket].type!=SiteType.Crop &&
                    field.owner==0,bank+" Harvester takes a wild job during fixed growth");
                Until(farmGame,()=>harvester.bio.MethodCredit(Job.Farmer)>0,5000);
                Check(harvester.bio.history.Count==history && harvester.bio.FoodCredit==farmGame.foodDelivered*2 &&
                    harvester.bio.MethodCredit(Job.Gatherer)+harvester.bio.MethodCredit(Job.Hunter)>0,
                    bank+" same Harvester returns to a ripe field and deposits both methods");

                var old=Settlement.Start(Crownmere(),east:east);
                old.TryAdmit(81,"Rian",false,out int id);
                Assign(old,id,Job.Harvester);
                Until(old,()=>old.Find(id).load>0 && old.Find(id).fraction>0);
                foreach(var p in old.people)Array.Resize(ref p.bio.training,12);
                old.foodSchema=old.careerSchema=0;
                var b=old.Find(id).bio;
                b.job=b.history[b.history.Count-1]=Job.Gatherer;
                b.history.Insert(1,Job.Farmer);
                b.training[(int)Job.Gatherer]=377;
                b.training[(int)Job.Farmer]=66;
                b.xp=443;
                // Test the legacy state directly. A current V6 envelope must reject a missing ledger.
                var restored=Settlement.Restore(old.Map,old.Snapshot());
                var r=restored.Find(id);
                var original=old.Find(id);
                Check(r.Role==Job.Harvester && r.bio.history.Contains(Job.Farmer) && r.bio.history.Contains(Job.Gatherer) &&
                    r.bio.MethodCredit(Job.Gatherer)==377 && r.bio.MethodCredit(Job.Farmer)==66 &&
                    r.bio.FoodCredit==443 && r.bio.xp==443 && r.bio.EligibilitySkill>=377/8 &&
                    r.bio.strength==b.strength && r.bio.wisdom==b.wisdom && r.bio.intelligence==b.intelligence &&
                    r.batch==original.batch && r.route.SequenceEqual(original.route) && r.load==original.load &&
                    r.fraction==original.fraction,bank+" migrate expanded roster, history, hero practice, load and route exactly once");
                Check(Settlement.Restore(old.Map,restored.Snapshot()).Snapshot()==restored.Snapshot(),
                    bank+" second load never splits practice again");
                bool denied=false;
                try{r.bio.UnifyFood();}catch(InvalidDataException){denied=true;}
                Check(denied,bank+" repeated migration rejected");
                int pay=2*r.load;
                Until(restored,()=>r.load==0);
                Check(r.bio.FoodCredit==443+pay && r.bio.xp==443+pay && !restored.Deposit(r),
                    bank+" original food consignment pays exactly once after migration");
            }
        }
    }
}
