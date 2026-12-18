using System;
using System.IO;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        [Serializable]
        sealed class PriorCampaign
        {
            public int version=0;
            public Settlement state=null;
        }

        static void ServiceSaves()
        {
            const string fixtures="Review/Production/ConsolidatedM1B/Evidence/Migration";
            var map=Crownmere();
            foreach(string side in new[]{"West","East"})
            foreach(string stage in new[]{"Carrier","During","Reserve","Returned","Historical"})
            {
                string path=Path.Combine(fixtures,"V4",side+"-"+stage+".json");
                string json=File.ReadAllText(path);
                var envelope=Read<PriorCampaign>(json);
                var old=envelope.state;
                var s=Settlement.Restore(map,json);
                Check(envelope.version==4 && s.Population==6 && s.wood==old.wood && s.food==old.food &&
                    s.gold==old.gold && s.spentWood==old.spentWood && s.heldWood==old.heldWood &&
                    s.ticks==old.ticks && s.graduated==old.graduated && s.paidArrivals==1 &&
                    s.serviceNotes=="" && s.people.All(p=>p.dutyUntil==0),side+" V4 "+stage+" exact prices, population, clock and no retroactive lock");
                foreach(var p in s.people)
                {
                    var source=old.Find(p.Id);
                    var a=source.bio;
                    var b=p.bio;
                    var last=a.history.FindLast(Settlement.IsService);
                    bool converted=last!=Job.Idle;
                    if(!b.legacyCareer || b.name!=a.name || !a.Attributes().SequenceEqual(b.Attributes()) ||
                        !b.civilianBase.SequenceEqual(a.Attributes()) || !a.training.SequenceEqual(b.training.Take(a.training.Length)) ||
                        b.training[(int)Job.Artisan]!=0 || b.craftMs.Any(n=>n!=0) ||
                        b.xp!=a.xp || !a.history.SequenceEqual(b.history.Take(a.history.Count)) ||
                        !a.names.SequenceEqual(b.names) || b.title!=a.title || b.stars!=a.stars ||
                        !a.foodRemainder.SequenceEqual(b.foodRemainder) || b.InheritanceApplied ||
                        p.Military!=converted || p.batch!=source.batch || p.load!=source.load ||
                        p.cargo!=source.cargo || p.cargoTrade!=source.cargoTrade || p.lastPaid!=source.lastPaid ||
                        p.cell!=source.cell || p.drillTicks!=source.drillTicks || p.course!=source.course ||
                        p.tuition!=source.tuition || Inheritance.Preview(b).Total!=0 ||
                        converted && (p.Role!=last || b.service!=ServiceOrigin.PriorService || p.ticket>=0) ||
                        (!converted || p.load>0) && (p.cursor!=source.cursor || !source.route.SequenceEqual(p.route)))
                        throw new Exception("V4 career change "+p.Name+" at "+stage);
                    foreach(Job trade in Inheritance.Trades)
                    {
                        if(b.Transferable(trade)!=0 || b.Skill(trade)!=Math.Min(100,a.training[(int)trade]/8) ||
                            Career.FoodMethod(trade) && b.MethodPractice(trade)!=Math.Min(100,a.MethodCredit(trade)/8))
                            throw new Exception("Old skill changed "+b.name+" "+trade);
                    }
                }
                var copy=Settlement.Restore(map,s.DiskSnapshot());
                Check(copy.Snapshot()==s.Snapshot() && File.ReadAllText(path)==json,
                    side+" "+stage+" every record grandfathered once, original file unchanged");
                var founder=copy.Find(1);
                if(stage=="Carrier" || stage=="Returned")
                {
                    int paid=founder.lastPaid,amount=founder.load,xp=founder.bio.xp;
                    Check(amount==8 && (stage=="Returned"?
                        !copy.Issue(1,CivilianOrder.AssignRole,Job.Lumber):copy.Issue(1,CivilianOrder.AssignRole,Job.Idle)),
                        "Only an actual civilian can change jobs while delivering old cargo");
                    Until(copy,()=>founder.load==0);
                    Check(founder.lastPaid==paid+1 && !copy.Deposit(founder) &&
                        founder.bio.xp==xp+(stage=="Returned"?0:amount*2),
                        "Old cargo is deposited once, reserve history stays closed");
                    if(stage=="Carrier")
                    {
                        var baseStats=founder.bio.Attributes();
                        founder.bio.Contribute(Job.Builder,10,copy.council,60000);
                        Check(founder.bio.Transferable(Job.Builder)==15 && baseStats.SequenceEqual(founder.bio.Attributes()),
                            "Only new productive effort qualifies on a grandfathered record");
                    }
                }
                if(stage=="During")
                {
                    int remainder=copy.TrainingTicks-founder.drillTicks;
                    Run(copy,remainder-1);
                    Check(founder.drillTicks==399 && !founder.Military,"Old course is resumable through the last pre-graduation tick");
                    copy.Tick();
                    Check(founder.Role==Job.Archer && founder.bio.InheritanceApplied && founder.bio.graduation.Total==0 &&
                        founder.bio.Attributes().SequenceEqual(old.Find(1).bio.Attributes()) && copy.graduated==1 &&
                        copy.heldWood==0 && copy.spentWood==old.spentWood+40,"Grandfathered drill graduates once with no retroactive award");
                }
                if(stage=="Historical" || stage=="Reserve")
                {
                    var former=copy.Find(stage=="Historical"?6:1);
                    Check(former.Military && former.Role==Job.Archer && !former.bio.InheritanceApplied &&
                        !copy.Issue(former.Id,CivilianOrder.AssignRole,Job.Idle) && !copy.BeginCourse(former.Id,Job.Archer),
                        "Existing and previously returned graduates stay in service");
                }
                copy.Validate();
                log.Add($"MEASURE V4 {side} {stage}, tick {s.ticks}, {s.graduated} prior courses, {s.people.Count(p=>p.Military)} prior graduates, cargo {s.Find(1).load}, held {s.heldWood}");
            }

            var locked=Settlement.Load(map,Path.Combine(fixtures,"V5","West-Locked.json"));
            var worker=locked.Find(1);
            Check(locked.ticks==1500 && locked.DutyLeft(worker)==1500 && worker.load==8 &&
                !worker.bio.legacyCareer && worker.bio.Transferable(Job.Lumber)>0 &&
                !locked.Issue(1,CivilianOrder.AssignRole,Job.Idle),"Actual V5 Windows file keeps half the timer and the new practice ledger");
            var reloaded=Settlement.Restore(map,locked.DiskSnapshot());
            Run(locked,1500);
            Run(reloaded,1500);
            Check(locked.Snapshot()==reloaded.Snapshot() && locked.Issue(1,CivilianOrder.AssignRole,Job.Harvester),
                "V5 continuation and the rewritten save unlock at 300 seconds with identical results");
            var ambiguous=Settlement.Start(map);
            ambiguous.serviceSchema=0;
            ambiguous.Find(4).bio.stars=1;
            bool invalid=false;
            try{Settlement.Restore(map,ambiguous.DiskSnapshot());}
            catch(InvalidDataException){invalid=true;}
            Check(invalid,"A current V9 file with missing service records is never remigrated");
            var preserved=Settlement.Restore(map,ambiguous.Snapshot());
            Check(preserved.serviceNotes.Contains("Edric") && preserved.Find(4).Role==Job.Idle &&
                preserved.Find(4).bio.stars==1 && !preserved.Find(4).bio.InheritanceApplied,
                "Ambiguous command history retained and flagged, never silently converted");

            string root=Path.Combine("Builds","SettlementSlotTests",Guid.NewGuid().ToString("N"));
            var slot=new CampaignSlot(root,false,false);
            var fresh=Settlement.Start(map,practice:true);
            var yard=new CampaignSlot(root,false,true);
            fresh.Save(yard.current);
            string clean=File.ReadAllText(yard.current);
            if(!fresh.BeginCourse(1,Job.Archer))throw new Exception("Start drill");
            Until(fresh,()=>fresh.Find(1).drillTicks==79);
            File.WriteAllText(yard.current+".writing","interrupted");
            Check(File.ReadAllText(yard.ReadPath)==clean && !File.Exists(slot.current),"Interrupted write leaves the previous file and separate slots intact");
            fresh.Save(yard.current);
            var staged=Settlement.Load(map,yard.current);
            staged.Tick();
            staged.Save(yard.current);
            var backup=Settlement.Load(map,yard.current+".bak");
            backup.Tick();
            Check(backup.Snapshot()==Settlement.Load(map,yard.current).Snapshot() && staged.graduated==1 &&
                backup.Find(1).bio.InheritanceApplied,"Recovery from the physical backup reproduces exactly one graduation");
            string valid=File.ReadAllText(yard.current);
            File.WriteAllText(yard.current,valid.Substring(0,valid.Length/2));
            bool rejected=false;
            try{Settlement.Load(map,yard.ReadPath);}catch(Exception){rejected=true;}
            Check(rejected && yard.ReadPath==yard.current && staged.graduated==1,"Truncated current slot does not silently revert to an earlier campaign");
            File.WriteAllText(yard.current,valid);
        }
    }
}
