using System;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void Orders()
        {
            foreach(bool east in new[]{false,true})
            {
                var s=Settlement.Start(Crownmere(),east:east);
                int target=s.Home+(east?-7:7);
                int id=s.Mark(SurveyGoal.Visit,target);
                Run(s,30);
                Check(id>0 && s.MarkerStatus(s.Order(id)).StartsWith("Pending") &&
                    s.Mark(SurveyGoal.Visit,target)==id && s.orders.Count==1 &&
                    s.Mark(SurveyGoal.Visit,target,3)==0 && s.Mark(SurveyGoal.Investigate,0)==0,
                    "An unclaimed visit waits. No non-Scout or hidden encounter can be targeted");
                Assign(s,1,Job.Scout);
                s.Tick();
                Check(s.Find(1).marker==id && s.Find(1).route.All(s.KnownWalkable),"Scout claims known path");
                s=Settlement.Restore(s.Map,s.DiskSnapshot());
                Assign(s,1,Job.Lumber);
                Assign(s,3,Job.Scout);
                s.Tick();
                Check(s.Find(1).marker==0 && s.Find(3).marker==id,"Reassignment transfers one marker after load");
                Until(s,()=>s.Find(3).cell==target);
                Check(s.Order(id)==null,"Destination physically visited");
                int a=s.Mark(SurveyGoal.Visit,s.HomeDoor,3);
                int b=s.Mark(SurveyGoal.Visit,s.Home,3);
                Check(s.Order(a)==null && b!=a && s.Find(3).marker==b,"Selected Scout replaces the old visit");
                Until(s,()=>s.Order(b).Inaccessible);
                Check(s.Order(b).failures==3 && s.RetryMarker(b) && s.CancelMarker(b) && !s.CancelMarker(b),
                    "Inaccessible camp footprint stops after three attempts. Retry and cancel are safe");
                Assign(s,5,Job.Scout);
                int sweep=s.Mark(SurveyGoal.Sweep,s.Home+(east?-1:1)*16,3,26);
                var area=s.Order(sweep);
                int start=area.mapped;
                Run(s,3);
                Check(s.AssignedScouts(area)==2 && s.Find(3).destination!=s.Find(5).destination,
                    "A pair of Scouts divide a widening circle");
                var save=s.DiskSnapshot();
                s=Settlement.Restore(s.Map,save);
                Check(s.Order(sweep).mapped>=start && s.AssignedScouts(s.Order(sweep))==2,"Survey sectors and coverage restored");
                for(int n=0;n<3400 && s.Order(sweep)!=null;n++)
                {
                    s.Tick();
                    Answer(s);
                }
                int missing=0;
                for(int cell=0;cell<s.fog.Length;cell++)
                {
                    int dx=s.X(cell)-s.X(area.cell),dz=s.Z(cell)-s.Z(area.cell);
                    if(dx*dx+dz*dz<=area.radius*area.radius && s.fog[cell]==0)missing++;
                }
                log.Add($"MEASURE {Bank(east)} circle r26, {area.total} cells, {missing} missed, tick {s.ticks}, {s.surveyNote}");
                Check(s.Order(sweep)==null && missing==0,"All reachable pockets observed under fog");
                Until(s,()=>s.people.Any(p=>p.work==Work.Exploring && p.marker==0));
                int lost=s.Mark(SurveyGoal.Visit,s.HomeDoor,5);
                s.Find(5).bio.dead=true;
                s.Tick();
                Check(s.Find(5).marker==0 && s.Order(lost)?.preferred==0,"Loss releases the marker");

                // Two trapped volunteers must not rejoin each other indefinitely.
                // A solo Scout formerly paced between two west-bank views
                // at 55,60 and 55,59 for 565 seconds. Use actual terrain.
                var solo=Settlement.Start(Crownmere(),east:east);
                var ranger=solo.Find(5);
                ranger.bio.training[(int)Job.Scout]=ranger.bio.xp=400;SeedWork(ranger.bio,Job.Scout,50);
                Assign(solo,5,Job.Scout);
                int one=solo.Mark(SurveyGoal.Sweep,solo.Home+(east?-16:16),5,26);
                for(int j=0;j<2400 && solo.Order(one)!=null;j++)
                {
                    solo.Tick();
                    if(j==350)solo=Settlement.Restore(solo.Map,solo.DiskSnapshot());
                    while(solo.NextReport!=null)solo.Later(solo.NextReport.site);
                }
                Check(solo.Order(one)==null && solo.surveyedFrom.Count>0,Bank(east)+" solo Scout leaves occluded viewpoints and finishes after reload");

                var blocked=Settlement.Start(Crownmere(),east:east);
                foreach(int person in new[]{1,5})
                {
                    Assign(blocked,person,Job.Scout);
                    foreach(int delta in new[]{1,-1,blocked.Map.n,-blocked.Map.n})
                        blocked.obstacles[blocked.Find(person).cell+delta]=true;
                }
                var ring=blocked.Order(blocked.Mark(SurveyGoal.Sweep,blocked.Home+(east?-46:46),1,12));
                Run(blocked,160);
                int attempts=blocked.Find(1).plans+blocked.Find(5).plans;
                log.Add($"MEASURE {Bank(east)} sealed circle failures {ring.failures}, claims {blocked.AssignedScouts(ring)}, plans {attempts}");
                Check(ring.Inaccessible && blocked.AssignedScouts(ring)==0 && attempts<40,
                    "Two blocked Scouts reach the retry limit together");
                blocked.Bind(blocked.Map);
                Check(blocked.RetryMarker(ring.id),"An explicit retry can restore the pair");
                for(int n=0;n<2800 && blocked.Order(ring.id)!=null;n++)
                {
                    blocked.Tick();
                    Answer(blocked);
                }
                Check(blocked.Order(ring.id)==null,"After the route opens the same circle can finish");
            }
        }
        static void Encounters()
        {
            foreach(bool east in new[]{false,true})
            foreach(string mode in new[]{"Free","Investigate","Sweep"})
            foreach(string kind in new[]{"Chest","Crypt"})
            {
                var map=Crownmere();
                int i=Array.FindIndex(map.sites,l=>l.k==kind && (l.x>80)==east);
                var site=map.sites[i];
                // Same crossing for all three modes. The target is already visible,
                // but its 3-tile separation from the route exceeds interaction range.
                site.x=east?139:21;site.z=east?85:75;
                int cell=map.Site(site);
                var s=Settlement.Start(map,east:east);
                if(kind=="Crypt")s.keys=1;
                Assign(s,1,Job.Scout);
                var p=s.Find(1);
                int id=mode=="Free"?0:s.Mark(mode=="Sweep"?SurveyGoal.Sweep:SurveyGoal.Investigate,cell,1,20);
                if(id!=0)Check(s.Order(id)!=null,"Visible "+kind+" directive accepted");
                int timeout=900;
                while(s.DecisionAt(i)==null && timeout-->0)for(int step=0;step<4;step++)s.Tick();
                Check(s.DecisionAt(i)!=null && s.Taxicab(p.cell,cell)<=2 && s.gold==0 &&
                    s.keys==(kind=="Crypt"?1:0) && !s.swiftStep && !s.farSight,
                    $"{Bank(east)} {mode} closes on {kind} at 4x without spending or choosing");
                int xp=p.bio.xp;
                var clone=Settlement.Restore(map,s.DiskSnapshot());
                Check(clone.Later(i) && !clone.Later(i) && clone.Find(1).work!=Work.Discovering &&
                    clone.DecisionAt(i).deferred && clone.Find(1).bio.xp==xp, "Deferred site and XP survive restore");
                clone=Settlement.Restore(map,clone.Snapshot());
                Check(clone.Resolve(i,0) && !clone.Resolve(i,0) && clone.Find(1).bio.xp==xp+24 &&
                    (kind=="Chest"?clone.gold==50:clone.keys==0 && clone.farSight),"One interaction reward after reloading");
                clone=Settlement.Restore(map,clone.DiskSnapshot());
                Check(!clone.Resolve(i,0) && clone.Find(1).bio.xp==xp+24 &&
                    (mode!="Sweep" || clone.Find(1).marker==id), "Explicit sweep and single credit persist");
            }
            var pair=Crownmere();
            var chest=pair.sites.First(l=>l.k=="Chest");chest.x=18;chest.z=80;
            var ruins=pair.sites.First(l=>l.k=="Ruins");ruins.x=19;ruins.z=80;
            var g=Settlement.Start(pair);
            Assign(g,1,Job.Scout);g.Tick();
            Check(g.choices.Count==2 && g.Later(g.choices[0].site) && g.Find(1).work==Work.Discovering &&
                g.Resolve(g.choices[1].site,1) && g.Find(1).work!=Work.Discovering && g.choices.Count==1 &&
                g.Resolve(g.choices[0].site,1) && g.gold==35 && g.keys==1,"Overlapping decisions can be deferred and answered out of order");
        }

        static string Bank(bool east)=>east?"East":"West";
    }
}
