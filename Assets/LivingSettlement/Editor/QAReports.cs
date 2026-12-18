using System;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void Reports()
        {
            var w=Crownmere();
            var family=w.sites.First(site=>site.k=="Refugees");
            family.x=18;family.z=80;
            var normal=Settlement.Start(w,settings:new PlaytestSettings{openingFood=12});
            Assign(normal,1,Job.Scout);
            normal.Tick();
            Check(normal.NextReport.kind=="Refugees" && normal.WelcomeQuote.capacity==8 &&
                normal.WelcomeQuote.Reason=="Needs 48 more food","A family fits the new camp but still needs its reserve");
            var s=Settlement.Start(w,settings:new PlaytestSettings{openingFood=12,campCapacity=5});
            Check(s.NextReport==null,"Sight alone never opens a Scout Report");
            Assign(s,1,Job.Scout);
            s.Tick();
            var first=s.NextReport;
            Check(first.kind=="Refugees" && first.person==1 && first.observedTick==s.ticks &&
                s.Current(first) && Settlement.Observed(first,0,0),"Report linked to the actual observer, site and tick");
            var offer=s.WelcomeQuote;
            Check(offer.cost==36 && offer.reserve==24 && offer.stock==12 && offer.capacity==5 &&
                offer.Reason=="Needs 3 more beds and 48 more food","Ada reports the exact housing and food shortfall");
            var saved=Settlement.Restore(w,s.DiskSnapshot());
            var pending=saved.NextReport;
            Check(pending.Id==first.Id && !saved.Current(first) && !pending.needsView &&
                pending.observation.SequenceEqual(first.observation),"Persist the report ID and visibility without recapturing a loaded world");
            Check(saved.Later(pending.site) && saved.NextReport==null && saved.Find(1).work!=Work.Discovering &&
                saved.food==12 && saved.welcomeSpent==0,"A deferred case releases its Scout at no cost");
            Run(saved,5);
            var again=Settlement.Restore(w,saved.DiskSnapshot());
            var deferred=again.DecisionAt(pending.site);
            Check(again.NextReport==null && deferred.deferred && deferred.observedTick==first.observedTick &&
                deferred.observation.SequenceEqual(first.observation),"Deferred evidence and original time survive a round trip");
            family.k="Ruins";
            Check(!again.Resolve(pending.site,1) && again.choices.Count==1 && again.gold==0 &&
                again.welcomeSpent==0,"Mismatched site cannot accept a stale confirmation");
            family.k="Refugees";
            deferred.observation=null;
            deferred.observedTick=0;
            var old=Settlement.Restore(w,again.Snapshot());
            Check(Settlement.Limited(old.choices[0]) && old.Resolve(pending.site,1) &&
                !old.Resolve(pending.site,1),"An older choice without a view remains answerable exactly once");

            var map=Crownmere();
            var crypt=map.sites.First(site=>site.k=="Crypt");
            crypt.x=18;crypt.z=80;
            int ridge=map.ID(19,79);
            map.elevation[ridge]=9;
            var guarded=Settlement.Start(map);
            guarded.keys=1;
            Assign(guarded,1,Job.Scout);
            guarded.Tick();
            var report=guarded.NextReport;
            Check(report.kind=="Crypt" && Settlement.Limited(report) &&
                !Settlement.Observed(report,2,-2) && !Settlement.Observed(report,20,0) &&
                Settlement.Observed(report,0,0),"A ridge hides an approach even within the faction sight circle");
            guarded.keys=0;
            Check(!guarded.Resolve(report.site,1) && guarded.NextReport==report && !guarded.swiftStep,
                "Losing the key between report and confirmation prevents entry");
            guarded.keys=1;
            Check(guarded.Resolve(report.site,1) && guarded.swiftStep && guarded.keys==0 &&
                guarded.NextReport==null && !guarded.Resolve(report.site,0),"One explicit relic choice closes the crypt report");
        }
    }
}
