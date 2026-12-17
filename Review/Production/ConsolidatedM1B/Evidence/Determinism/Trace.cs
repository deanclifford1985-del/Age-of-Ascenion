using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        public static void ScenarioTrace()
        {
            System.Threading.Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
#if UNITY_EDITOR
            var label="UnityTrace";
#else
            var label="SdkTrace";
#endif
            var home=Path.Combine("Builds",label);
            Directory.CreateDirectory(home);
            using(var w=new StreamWriter(Path.Combine(home,"Ray.csv")))
            {
                var map=Crownmere();
                foreach(int x in new[]{1,4,12,15,40,140})
                for(int dx=-13;dx<=13;dx++)
                for(int steps=2*Math.Max(1,Math.Abs(dx));steps<=26;steps+=2)
                for(int k=1;k<steps;k++)
                {
                    if(x+dx<0 || x+dx>160)continue;
                    int actual=Settlement.RayTile(x,dx,k,steps);
                    int exact=(int)Math.Round(((long)x*steps+k*dx)/(double)steps);
                    if(actual!=exact)w.WriteLine(x+","+dx+","+k+","+steps+","+actual+","+exact);
                }
            }
            new OpeningTrial(true,Policy.Aggressive).Trace(home,12000);
            new OpeningTrial(false,Policy.Balanced).Trace(home,12000);
        }
#if !UNITY_EDITOR
        public static void Main(){ScenarioTrace();}
#endif
        sealed partial class OpeningTrial
        {
            public void Trace(string home,int ticks)
            {
                using var w=new StreamWriter(Path.Combine(home,side+".csv"));
                while(now<ticks)
                {
                    Decide();ObserveWorkers();s.Tick();Observe();
                    string next=now+","+s.discovered+","+s.woodDelivered+","+s.foodDelivered+","+s.goldDelivered;
                    foreach(var p in s.people.Take(5))
                        next+=","+p.cell+"/"+p.Next+"/"+p.work+"/"+p.ticket+"/"+p.load+"/"+p.bio.xp+"/"+
                               p.fraction.ToString("F6")+"/"+p.due.ToString("F4")+"/"+p.workNeeded.ToString("F5");
                    w.WriteLine(next);
                }
            }
        }
    }
}
