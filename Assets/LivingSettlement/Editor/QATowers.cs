using System;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void Towers()
        {
            const Facility tower=Facility.Watchtower;
            var wagon=Settlement.Start(Crownmere(),wagon:true);
            Check(wagon.Locked(tower).Contains("Found") && !wagon.Place(wagon.Home+5,out _,type:tower),
                "Observation requires a founded settlement");
            foreach(bool east in new[]{false,true})
            {
                string side=Bank(east);
                var map=Crownmere();
                var s=Settlement.Start(map,east?Nation.Grove:Nation.Crown,east);
                int d=east?-1:1;
                Check(s.DisplayName(tower)==(east?"Sentinel Tree":"Watchtower") &&
                    s.Locked(tower).Contains("Builder") && !s.Place(s.HomeDoor+4,out _,type:tower) &&
                    s.Price(tower)==95 && s.BaseBuildSeconds(tower)==35 && s.projects.Count==0,
                    side+" B38 name, price, labor and Builder requirement");
                Assign(s,4,Job.Builder);
                var first=SiteAt(s,tower,s.HomeDoor+7*d);
                Run(s,200);
                Check(first.paid==0 && first.progress==0 && !s.Earned(tower) && s.Built(tower)==0 &&
                    s.Progress(first).Contains("95"),"Unfunded observation has no milestone");
                Assign(s,1,Job.Lumber);
                Assign(s,2,Job.Lumber);
                Until(s,()=>first.progress>0,3000);
                int id=first.id;
                // Controlled elevation, with a single ridge on the far side of the tower.
                Array.Clear(map.elevation,0,map.elevation.Length);
                int crest=first.cell+8*d,blind=first.cell+14*d,outside=first.cell+16*d;
                map.elevation[crest]=6;
                s.UpdateSight();
                Check(first.paid==95 && s.heldWood==95 && !s.Earned(tower) && s.fog[crest]!=255 &&
                    s.fog[blind]!=255,"No remote sight during construction");
                s=Settlement.Restore(map,s.DiskSnapshot());
                first=s.jobs[id];
                var timer=s.ticks;
                Until(s,()=>first.complete);
                int gained=s.fog.Count(b=>b==255);
                Check(s.spentWood==95 && s.heldWood==0 && s.Built(tower)==1 && s.Earned(tower) &&
                    s.fog[crest]==255 && s.fog[blind]!=255 && s.fog[outside]!=255 &&
                    s.discoveries.Count==0 && s.choices.Count==0 && s.stores.Count==1 && s.Find(5).bio.xp==0,
                    side+" crest visible, terrain behind it occluded, no claims or storage");
                var open=s.discovered;
                map.elevation[crest]=0;
                s.UpdateSight();
                Check(s.fog[blind]==255 && s.fog[outside]!=255 && s.discovered>=open,
                    side+" same tower sees across a clear horizon inside its trial radius");
                int firstSteps=s.ticks-timer;
                var second=Construct(s,tower,s.HomeDoor+4*d-5*map.n);
                Check(s.Built(tower)==2 && s.Earned(tower),"Both completed structures contribute sight");
                var both=(byte[])s.fog.Clone();
                int learned=s.discovered;
                s=Settlement.Restore(map,s.DiskSnapshot());
                s.UpdateSight();
                Check(s.fog.SequenceEqual(both),"Reload reproduces exact overlapping vision");
                var one=Settlement.Restore(map,s.DiskSnapshot());
                Check(one.CancelProject(second.id) && s.CancelProject(id) && !s.CancelProject(id) &&
                    s.Built(tower)==1 && s.Earned(tower) && s.spentWood==190 && s.discovered==learned,
                    "Removing one tower preserves its receipt, other observers and memory");
                int overlap=0,lost=0;
                for(int i=0;i<both.Length;i++)if(both[i]==255)
                {
                    if(s.fog[i]==139)lost++;
                    else if(one.fog[i]==255 && s.Taxicab(i,s.Home)>18)overlap++;
                    if(s.fog[i]!=255 && s.fog[i]!=139)throw new Exception("Erased visible cell");
                }
                Check(lost>0 && overlap>0 && s.fog[s.Home]==255,"Only unobserved terrain returns to fog");
                Check(s.CancelProject(second.id) && s.Built(tower)==0 && s.Earned(tower) &&
                    s.discovered==learned && s.fog[blind]==139 && s.fog[s.Home]==255,
                    "Destroying the final tower retains explored memory, camp sight and the milestone");
                s=Settlement.Restore(map,s.DiskSnapshot());
                Check(s.Earned(tower) && !s.Earned(Facility.Cottage) && s.fog[blind]==139,
                    "Legacy completed receipts retain milestones after reload");
                var replacement=Construct(s,tower,first.access);
                Check(replacement.id!=id && s.Earned(tower) && s.Built(tower)==1 && s.spentWood==285,
                    "A rebuild is paid separately");
                s.Validate();
                log.Add($"MEASURE {side} tower 95 wood, {firstSteps} labor ticks after first increment, {gained} visible with ridge, {lost} returned to memory after one removal, {overlap} distant visible on either tower");
            }
        }
    }
}
