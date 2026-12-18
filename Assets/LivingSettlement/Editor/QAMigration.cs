using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void Migration()
        {
            var map=Crownmere();
            SlotProtection();
            string first="";
            foreach(bool east in new[]{false,true})
            {
                string side=east?"East":"West";
                var s=Settlement.Start(map,east:east);
                s.refugees=1;
                Assign(s,1,Job.Lumber);
                Until(s,()=>s.Find(1).trips>0 && s.Find(1).load>0 && s.Find(1).fraction>0);
                Assign(s,1,Job.Harvester);
                s.Find(1).bio.names.Add("Adele");
                s.Find(1).bio.name="Adele";
                var current=s.Snapshot();
                // Strip added fields to exercise both serializers' missing-field
                // defaults on the old five-record shape, including a live load.
                string old=current;
                var added=new[]{"admissionKey","fromHousehold","rosterVersion","nextPersonId"};
                foreach (string key in added)
                {
                    string field="\""+key+"\":(false|[0-9]+)";
                    old=Regex.Replace(Regex.Replace(old,field+",",""),","+field,"");
                }
                if(added.Any(key=>old.Contains("\""+key+"\"")))throw new InvalidOperationException("Malformed legacy fixture");
                s=Settlement.Restore(map,old);
                Check(s.nextPersonId==7 && s.Population==6 && s.people.Count==6 && s.refugees==0 &&
                    s.Find(1).bio.names.Count==2 && s.Find(1).load>0 && s.Find(6).fromHousehold,
                    side+" migration materializes the household and retains founder records and active cargo");
                // Also exercise the standalone single-admission primitive on an independent snapshot.
                s=Read<Settlement>(current);
                s.Bind(map);
                int potential=s.CandidatePotential;
                var people=s.people.Select(Write).ToArray();
                Check(s.TryAdmit(1001,"Mae",true,out int sixth) && sixth==6 && s.refugees==0 &&
                    s.Population==6 && s.Find(6).bio.potential==potential && s.Find(6).Role==Job.Idle &&
                    s.people.Take(5).Select(Write).SequenceEqual(people),side+" household admission changes no existing career or population");
                if(!east)first=Write(s.Find(6).bio);
                else Check(first==Write(s.Find(6).bio),"Both banks give the new resident identical starting attributes and potential");
                var joined=s.Snapshot();
                Check(!s.TryAdmit(1001,"Again",false,out _) && joined==s.Snapshot(),
                    side+" duplicate admission cannot convert a household member into another arrival");
                Assign(s,sixth,Job.Harvester);
                Until(s,()=>s.Find(6).load>0 && s.Find(6).fraction>0);
                int trips=s.Find(6).trips;
                Assign(s,6,Job.Idle);
                var copy=Settlement.Restore(map,s.DiskSnapshot());
                Check(copy.Snapshot()==s.Snapshot() && copy.Find(6).fromHousehold &&
                    !copy.TryAdmit(1001,"Again",true,out _),side+" expanded slot keeps claimed admissions, routes and paid batches");
                Until(copy,()=>copy.Find(6).work==Work.Idle);
                int xp=copy.Find(6).bio.xp;
                AdvanceWithChoices(copy,100);
                Check(copy.Find(6).trips==trips+1 && xp>0 && copy.Find(6).bio.xp==xp && copy.Find(6).lastPaid==trips+1,
                    side+" sixth worker completes exactly one pending deposit after reassignment and restore");
                copy.Find(6).bio.dead=true;
                copy=Settlement.Restore(map,copy.DiskSnapshot());
                Check(copy.TryAdmit(1002,"Nell",false,out int fresh) && fresh==7 && copy.Find(6).bio.dead &&
                    copy.Population==6 && copy.nextPersonId==8 && copy.refugees==0,side+" death never releases a person ID");
                copy.Validate();
                void Reject(Action<Settlement> change,string reason)
                {
                    var changed=Settlement.Restore(map,copy.DiskSnapshot());
                    change(changed);
                    bool caught=false;
                    try { Settlement.Restore(map,changed.Snapshot()); }
                    catch(InvalidDataException){caught=true;}
                    Check(caught,side+" rejects "+reason);
                }
                Reject(g=>g.nextPersonId=6,"a rolled back ID allocator");
                Reject(g=>g.Find(7).admissionKey=1001,"two people with one admission");
                Reject(g=>g.Find(6).bio.id=4,"an ID collision with a founder");
                Reject(g=>g.rosterVersion=0,"missing ledger on an expanded save");
                Reject(g=>g.rosterVersion=91,"unknown roster versions");
                var blocked=Settlement.Start(map,east:east);
                blocked.obstacles[blocked.HomeDoor]=true;
                string before=blocked.Snapshot();
                Check(!blocked.TryAdmit(8,"Nell",false,out _) && before==blocked.Snapshot(),
                    side+" blocked entrance consumes no identity or household");
                blocked.obstacles[blocked.HomeDoor]=false;
                Check(!blocked.TryAdmit(8,"Nell",true,out _) && blocked.nextPersonId==6 &&
                    !Settlement.Start(map,east:east,wagon:true).TryAdmit(8,"Nell",false,out _),
                    side+" empty household and unfounded wagon cannot enroll a worker");
            }
        }

        static void SlotProtection()
        {
            string root=Path.Combine(Path.GetTempPath(),"Crownmere-slots-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            var game=Settlement.Start(Crownmere());
            var slot=new CampaignSlot(root,false,false);
            try
            {
                var versions=new[]{slot,new CampaignSlot(root,true,false),new CampaignSlot(root,false,true),new CampaignSlot(root,true,true),
                    new CampaignSlot(root,false,false,false),new CampaignSlot(root,false,false,true)};
                Check(versions.SelectMany(v=>new[]{v.current,v.industry,v.settlers,v.campfire,v.service,v.commitments,v.unified,v.expanded,v.compact,v.previous}).Distinct().Count()==60 &&
                    versions.All(v=>v.ReadPath==v.current),"Six independent scenario slots in each generation");
                Check(versions[4].previous==Path.Combine(root,"Crownmere-Review-West.json") &&
                    versions[5].previous==Path.Combine(root,"Crownmere-Review-East.json"),
                    "First Play can still read both earlier practice saves without overwriting them");
                string source=game.Snapshot();
                File.WriteAllText(slot.previous,source);
                File.WriteAllText(slot.previous+".bak","preserve");
                Check(slot.ReadPath==slot.previous && Settlement.Load(game.Map,slot.ReadPath).Snapshot()==source,
                    "Load can continue an earlier campaign before its first compact save");
                string prior=File.ReadAllText("Review/Production/Phase15/Fixtures/West.json");
                Directory.CreateDirectory(Path.GetDirectoryName(slot.service));
                File.WriteAllText(slot.service,prior);
                File.WriteAllText(slot.service+".bak","older backup");
                var restored=Settlement.Load(game.Map,slot.ReadPath);
                Check(slot.ReadPath==slot.service && restored.HeldGold==40 && restored.order.progress==300,
                    "Load prefers the V6 slot including a pending order over the original fallback");
                for(int i=0;i<3;i++) { game.Tick(); game.Save(slot.current); }
                Check(slot.ReadPath==slot.current && Settlement.Load(game.Map,slot.ReadPath).ticks==3 &&
                    Settlement.Load(game.Map,slot.current+".bak").ticks==2 &&
                    File.ReadAllText(slot.service)==prior && File.ReadAllText(slot.service+".bak")=="older backup" &&
                    File.ReadAllText(slot.previous)==source && File.ReadAllText(slot.previous+".bak")=="preserve",
                    "Three V10 saves preserve the original, V6 slot, both earlier backups and the latest V10 backup");
                File.WriteAllText(slot.current,"");
                Check(slot.ReadPath==slot.current,"Damage cannot silently roll a current campaign back to the earlier slot");
            }
            finally
            {
                foreach(string name in new[]{slot.current,slot.previous,slot.service})
                    foreach(string suffix in new[]{"",".writing",".bak"}) File.Delete(name+suffix);
                var sub=Path.GetDirectoryName(slot.current);
                if(Directory.Exists(sub)) Directory.Delete(sub);
                var service=Path.GetDirectoryName(slot.service);
                if(Directory.Exists(service)) Directory.Delete(service);
                Directory.Delete(root);
            }
        }
    }
}
