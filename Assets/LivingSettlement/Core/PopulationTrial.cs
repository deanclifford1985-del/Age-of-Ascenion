#if CROWNMERE_ACCEPTANCE || UNITY_EDITOR || !UNITY_5_3_OR_NEWER
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Ascension.Settlers
{
    // A repeatable stress population built in memory. Never touches campaign files.
    internal sealed class PopulationTrial
    {
        internal const int Warmup=40,Samples=200;
        internal readonly Settlement game;
        readonly int[] since,positions,previousPlans;
        readonly Work[] states;
        readonly float[] done;
        readonly long initialMemory;
        int firstTick,plans;
        long elapsed,max;
        int[] targets;

        internal PopulationTrial(Basin map,int population)
        {
            // Known working area for a large workforce. No revealed resources
            // outside that footprint are fed into planning.
            var settings=new PlaytestSettings{campCapacity=population,openingFood=10000};
            game=Settlement.Start(map,settings:settings);
            game.Illuminate(game.Home,60,true);
            var field=new KnownPaths(map.n);
            field.Search(game,game.HomeDoor);
            var points=field.reached.Where(i=>game.Taxicab(i,game.Home)>8 && !game.sitesByCell.ContainsKey(i) &&
                game.Node(i)==null && !map.Water(i)).ToList();
            if(points.Count<population)throw new InvalidOperationException("Insufficient reachable working area");
            for(int i=0;i<population;i++)
            {
                int id=i+1;
                if(i>=5 && !game.TryAdmit(200000+i,"Worker "+id,false,out _))throw new InvalidOperationException("Admission "+id);
                var p=game.Find(id);
                p.cell=points[(int)((long)i*points.Count/population)];
                Job job=id<=3?Job.Harvester:id==4?Job.Miner:id==5?Job.Scout:Job.Lumber;
                if(!game.Issue(id,CivilianOrder.AssignRole,job))throw new InvalidOperationException("Job "+id);
            }
            game.UpdateSight();
            game.Validate();
            since=new int[population];
            positions=new int[population];
            previousPlans=new int[population];
            done=new float[population];
            states=new Work[population];
            initialMemory=GC.GetTotalMemory(false);
        }

        void Step()
        {
            game.Tick();
            while(game.NextReport is Decision choice)game.Later(choice.site);
        }

        internal void Start()
        {
            for(int i=0;i<Warmup;i++)Step();
            firstTick=game.ticks;
            game.pathSample=new Settlement.PathSample();
            targets=game.people.Take(5).Select(p=>p.Id).ToArray();
            foreach(var p in game.people)previousPlans[p.Id-1]=p.plans;
        }

        internal void Sample()
        {
            long time=Stopwatch.GetTimestamp();
            Step();
            long duration=Stopwatch.GetTimestamp()-time;
            elapsed+=duration;
            max=Math.Max(max,duration);
            foreach(var p in game.people)
            {
                int i=p.Id-1;
                if(positions[i]!=p.cell || states[i]!=p.work || done[i]!=p.workDone)
                    since[i]=game.ticks;
                positions[i]=p.cell;
                states[i]=p.work;
                done[i]=p.workDone;
                plans+=p.plans-previousPlans[i];
                previousPlans[i]=p.plans;
            }
        }

        static double Ms(long elapsed)=>elapsed*1000.0/Stopwatch.Frequency;
        internal const string Header="residents,ticks,sim_seconds,total_sim_ms,mean_tick_ms,worst_tick_ms,path_ms,path_searches,expanded_cells,decisions,decisions_per_sim_second,managed_mib,managed_delta_mib,stalled_5s,waiting,working,receipts,command_5_ms,replay_ticks";
        internal string SlowParts=>string.Join("  ",game.people.Where(p=>game.ticks-since[p.Id-1]>=50)
            .GroupBy(p=>p.work).Select(g=>g.Key+" x"+g.Count()+" "+g.First().blocked));
        internal string Finish()
        {
            int ticks=game.ticks-firstTick;
            int waiting=game.people.Count(p=>p.work==Work.Waiting);
            int stalls=game.people.Count(p=>p.work!=Work.Waiting && game.ticks-since[p.Id-1]>=50);
            var sample=game.pathSample;
            int trips=game.people.Sum(p=>p.trips);
            long memory=GC.GetTotalMemory(false);
            game.pathSample=null;
            int replay=30;
            var copy=Settlement.Restore(game.Map,game.DiskSnapshot());
            for(int i=0;i<replay;i++)
            {
                Step();
                copy.Tick();
                while(copy.NextReport is Decision c)copy.Later(c.site);
            }
            if(game.Snapshot()!=copy.Snapshot())throw new InvalidOperationException("Population replay diverged");
            long begin=Stopwatch.GetTimestamp();
            int moves=game.MoveGroup(targets,game.HomeDoor);
            double ms=Ms(Stopwatch.GetTimestamp()-begin);
            if(moves!=targets.Length)throw new InvalidOperationException("Direct movement under load");
            double seconds=ticks/(double)Settlement.TicksPerSecond;
            return FormattableString.Invariant($"{game.people.Count},{ticks},{seconds:F1},{Ms(elapsed):F2},{Ms(elapsed)/ticks:F3},{Ms(max):F3},{sample.Milliseconds:F2},{sample.count},{sample.cells},{plans},{plans/seconds:F2},{memory/1048576.0:F2},{(memory-initialMemory)/1048576.0:F2},{stalls},{waiting},{game.people.Count-waiting-stalls},{trips},{ms:F3},{replay}");
        }
    }
}
#endif
