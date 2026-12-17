using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        // All measurements here come from production ticks. Pairing is done in
        // world coordinates and no extra wood, free labor or fog is injected.
        sealed class Sample
        {
            public int start, stock, haul, trips, waiting, queue, depleted;
            public int first = -1;
            public Sample(Settlement g)
            {
                start=g.ticks;
                stock=g.woodDelivered;
                haul=g.haulSteps;
                trips=g.woodTrips;
                depleted=Felled(g);
            }
            static int Felled(Settlement state)=>state.jobs.Count(t=>t.type==SiteType.Tree&&t.complete);
            public void Observe(Settlement g)
            {
                if(g.woodDelivered>stock&&first<0)first=g.ticks-start;
                int q=0;
                foreach(var p in g.people) if(p.work==Work.Unloading&&p.cargo==Goods.Wood)q++;
                waiting+=q;
                queue=Math.Max(queue,q);
            }
            public string Row(Settlement g)
            {
                int count=g.woodTrips-trips, wood=g.woodDelivered-stock;
                int steps=g.haulSteps-haul;
                double rate=wood*600.0/(g.ticks-start);
                double mean=count==0?0:steps/(double)count;
                return FormattableString.Invariant($"{wood},{count},{steps},{rate:F2},{mean:F2},{waiting/10.0:F1},{queue},{Felled(g)-depleted},{Seconds(first)}");
            }
        }
        static string Seconds(int ticks) => ticks<0?"NA":(ticks*.1).ToString("F1",System.Globalization.CultureInfo.InvariantCulture);
        static void LumberCrew(Settlement s,bool plusBuilder)
        {
            Assign(s,1,Job.Lumber);Assign(s,2,Job.Lumber);
            if(plusBuilder)Assign(s,4,Job.Builder);
        }
        static void Reconcile(Settlement state)
        {
            if(state.wood+state.heldWood+state.spentWood!=state.woodDelivered ||
                state.woodDelivered!=state.people.Sum(p=>p.lifetimeWood) ||
                !state.FoodBalanced || state.foodDelivered!=state.people.Sum(p=>p.lifetimeFood))
                throw new InvalidDataException("Stock or per-person ledger diverged at "+state.clock);
        }
        static void CompareSite(Basin map,bool east,int x,int z,List<string> throughput,List<string> capital)
        {
            string tag=(east?"east":"west")+","+x+","+z;
            var source=Settlement.Start(map,Nation.Crown,east);
            var site=RequestShed(source,x,z);
            LumberCrew(source,true);
            Until(source,()=>site.complete,3000);
            // Same skills, trees, ongoing commitments, cargo and routes. Remove
            // the finished store on just one fork. No worker is reassigned.
            string checkpoint=source.DiskSnapshot();
            foreach(bool retain in new[]{false,true})
            {
                var g=Settlement.Restore(map,checkpoint);
                if(!retain&&!g.CancelProject(site.id))throw new InvalidOperationException("Could not remove control storage");
                if(g.wood!=source.wood || g.spentWood!=Settlement.ShedCost ||
                    g.DutyLeft(g.Find(1))!=source.DutyLeft(source.Find(1)))throw new Exception("Unmatched storage control");
                var m=new Sample(g);
                for(int i=1;i<=6000;i++)
                {
                    g.Tick();m.Observe(g);
                    if(i==1800||i==6000)
                    {
                        Reconcile(g);
                        throughput.Add($"{tag},{(retain?"shed":"camp")},{i/10},"+m.Row(g));
                    }
                }
            }
            // A second experiment prices the entire decision, including construction,
            // occupied ground, job queue, work interruptions and real payment timing.
            var control=Settlement.Start(map,Nation.Crown,east);
            var build=Settlement.Start(map,Nation.Crown,east);
            var request=RequestShed(build,x,z);
            LumberCrew(control,true);LumberCrew(build,true);
            int paid=-1,opens=-1,cross=-1,lastShort=-1,minLead=int.MaxValue,high=int.MinValue;
            var left=new Sample(control);var right=new Sample(build);
            for(int i=1;i<=6000;i++)
            {
                control.Tick();build.Tick();
                left.Observe(control);right.Observe(build);
                if(request.paid>0&&paid<0)paid=i;
                if(request.complete)
                {
                    if(opens<0)opens=i;
                    int lead=build.wood-control.wood;
                    if(lead>=0&&cross<0)cross=i;
                    if(lead<0)lastShort=i;
                    high=Math.Max(high,lead);
                    minLead=Math.Min(minLead,lead);
                }
                if(i==1800||i==6000)
                {
                    if(opens<0||paid<0||build.spentWood!=Settlement.ShedCost)
                        throw new InvalidOperationException("Shed funding failed "+tag);
                    Reconcile(build);Reconcile(control);
                    int net=build.wood-control.wood;
                    if(net!=build.woodDelivered-control.woodDelivered-Settlement.ShedCost)throw new InvalidOperationException("Bad cost basis");
                    int durable=net<0?-1:Math.Max(opens,lastShort+1);
                    capital.Add($"{tag},{i/10},{Seconds(paid)},{Seconds(opens)},{Seconds(cross)},{Seconds(durable)},"+
                        $"{control.wood},{build.wood},{net},{minLead},{high},{Seconds(left.waiting)},{Seconds(right.waiting)}");
                }
            }
        }

        static void CompareScouts(Basin map,bool east,int mode,List<string> rows)
        {
            var s=Settlement.Start(map,Nation.Crown,east);
            var four=s.Find(4);var five=s.Find(5);
            int opening=s.discovered;
            LumberCrew(s,false);
            Assign(s,3,Job.Harvester);
            if(mode!=0)Assign(s,4,Job.Scout);
            if(mode!=1)Assign(s,5,Job.Scout);
            if(mode==3){five.bio.training[(int)Job.Scout]=600;SeedWork(five.bio,Job.Scout,75);}
            if(mode==4){four.bio.training[(int)Job.Scout]=600;SeedWork(four.bio,Job.Scout,75);}
            if(mode==5)four.bio.intelligence=five.bio.intelligence=84;
            int first=-1,author=0,firstTile=-1,same=0,parallel=0;
            int[] before=s.people.Select(p=>p.bio.xp).ToArray();
            for(int i=1;i<=1800;i++)
            {
                s.Tick();
                if(s.discovered>opening&&firstTile<0)firstTile=i;
                if(first<0&&s.choices.Count>0){first=i;author=s.choices[0].person;}
                if(four.work==Work.Exploring&&five.work==Work.Exploring)
                {
                    parallel++;
                    if(four.destination==five.destination)same++;
                }
                Answer(s);
                if(i!=600&&i!=1800)continue;
                Reconcile(s);
                string[] labels={"Linn","Edric","Pair","Pair_Linn75","Pair_Edric75","Pair_INT84"};
                string gains=string.Join(",",s.people.Select((p,j)=>p.bio.xp-before[j]));
                rows.Add($"{(east?"east":"west")},{labels[mode]},{i/10},{Seconds(firstTile)},{Seconds(first)},{author},"+
                    $"{s.discovered-opening},{s.discoveries.Count},{parallel},{same},{gains},{s.woodDelivered},{s.foodDelivered}");
            }
        }

        public static string Balance(string folder)
        {
            var map=Crownmere();
            var throughput=new List<string>{"bank,x,z,store,seconds,wood,trips,loadedSteps,woodPerMin,stepsPerTrip,queuePersonSec,peakQueue,treesDepleted,firstDropSec"};
            var cost=new List<string>{"bank,x,z,seconds,reservedSec,openedSec,firstBreakEvenSec,nonnegativeThroughEndFromSec,campStock,shedStock,netWood,minLead,maxLead,campQueuePersonSec,shedQueuePersonSec"};
            var scouts=new List<string>{"bank,crew,seconds,firstNewCellSec,firstChoiceSec,author,addedCells,decisions,bothExploringTicks,duplicateGoalTicks,AdaXP,BramXP,CoraXP,EdricXP,LinnXP,wood,food"};
            foreach(bool east in new[]{false,true})
            {
                foreach(var west in new[]{(14,81),(17,83),(22,85),(28,81)})
                    CompareSite(map,east,east?160-west.Item1:west.Item1,east?160-west.Item2:west.Item2,throughput,cost);
                for(int i=0;i<6;i++)CompareScouts(map,east,i,scouts);
            }
            Directory.CreateDirectory(folder);
            File.WriteAllLines(Path.Combine(folder,"Throughput.csv"),throughput);
            File.WriteAllLines(Path.Combine(folder,"Investment.csv"),cost);
            File.WriteAllLines(Path.Combine(folder,"Scouts.csv"),scouts);
            return $"PASS {throughput.Count-1} throughput, {cost.Count-1} investment and {scouts.Count-1} exploration observations.";
        }
    }
}
