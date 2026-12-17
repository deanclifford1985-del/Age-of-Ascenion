using System;
using System.IO;
using System.Linq;
using Ascension.Settlers;

QualityChecks.MakeLegacy4(args[0]);

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        // Compile against the V4 settlement checkpoint before profession timers
        // and permanent service. Samples use a paid resident and actual courses.
        public static void MakeLegacy4(string dir)
        {
            Directory.CreateDirectory(dir);
            foreach(bool east in new[]{false,true})
            {
                string side=Bank(east);
                var s=Hiring(1000,80,5,east);
                s.Illuminate(s.Home,19,true);
                Assign(s,1,Job.Lumber);
                Assign(s,2,Job.Lumber);
                Assign(s,3,Job.Harvester);
                Assign(s,4,Job.Builder);
                Construct(s,Facility.Cottage);
                Construct(s,Facility.LumberShed);
                if(!s.Recruit())throw new Exception("Need paid recruit");
                Construct(s,Facility.ArcheryRange);
                Until(s,()=>s.Population==6 && s.wood>=130 && s.Find(1).load>0,5000);
                void Log(string step,int id)
                {
                    s.Validate();
                    var p=s.Find(id);
                    var path=Path.Combine(dir,side+"-"+step+".json");
                    if(File.Exists(path))throw new Exception("Keep original fixture");
                    File.WriteAllText(path,s.DiskSnapshot());
                    Console.WriteLine($"MEASURE {side} {step}, {s.ticks} ticks, {p.Name} {p.Role} {p.work}, XP {p.bio.xp}, STR {p.bio.strength}, paid {p.lastPaid}, load {p.load}");
                }
                Log("Carrier",1);
                if(!s.BeginCourse(1,Job.Archer))throw new Exception("Course");
                Until(s,()=>s.Find(1).drillTicks==200);
                Log("During",1);
                Until(s,()=>s.Find(1).Role==Job.Archer);
                Log("Reserve",1);
                Assign(s,1,Job.Lumber);
                Until(s,()=>s.Find(1).load>0,1400);
                Log("Returned",1);
                if(!s.BeginCourse(6,Job.Archer))throw new Exception("Second course");
                Until(s,()=>s.Find(6).Role==Job.Archer);
                Assign(s,6,Job.Idle);
                Log("Historical",6);
            }
        }
    }
}
