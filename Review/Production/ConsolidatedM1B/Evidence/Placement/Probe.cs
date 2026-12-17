using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        // Compiled only in the separate .NET comparison. Each pair is a 180° rotation.
        static int westX,westZ;
        sealed partial class OpeningTrial
        {
            public void ComparePlacement(List<string> rows)
            {
                var other = new OpeningTrial(east,plan);
                var a = Play(false);
                var b = other.Play(true);
                void CheckSame(string first,string second)
                {
                    if (first!=second || !events.SequenceEqual(other.events) ||
                        !delayed.SequenceEqual(other.delayed) || !enlistments.SequenceEqual(other.enlistments) ||
                        s.Snapshot()!=other.s.Snapshot() || ArrivalState!=other.ArrivalState)
                        throw new InvalidDataException("Replay mismatch at "+now);
                }
                CheckSame(a,b);
                string Cell(int cell) => s.Tile(cell);
                var shed = s.jobs[s.projects[0]];
                if (shed.facility!=Facility.LumberShed || !shed.complete || s.woodTrips<=0 ||
                    s.woodDelivered<=0 || switched!=3000)
                    throw new InvalidDataException("Unexpected first structure, delivery or profession timing");
                var first = Csv(westX,westZ,side,east?160-westX:westX,east?160-westZ:westZ,Key,
                    s.woodDelivered,s.woodTrips,s.haulSteps,(s.haulSteps/(double)s.woodTrips).ToString("F3",
                        System.Globalization.CultureInfo.InvariantCulture),s.food,s.wood,s.heldWood,
                    s.goldDelivered,s.shortfall,s.Population,s.graduated,Seconds(arrival),Seconds(soldier),
                    s.completedProjects,string.Join(" / ",s.projects.Select(i=>Cell(s.jobs[i].cell))));
                var c = ContinuePlan(false);
                var d = other.ContinuePlan(true);
                CheckSame(c,d);
                rows.Add(first+","+Csv(Seconds(keepStart),Seconds(keepDone),s.shortfall,s.graduated,11,"identical"));
            }
        }

        // These switches are read only by a separate experimental build.
        public static bool MirrorCamp { get; private set; }
        public static bool MirrorShed { get; private set; }

        static void CheckFacing(string outDir,string header)
        {
            (westX,westZ)=(14,81);
            var trials=new List<string>{"camp,shed,"+header};
            var blocked=new List<string>();
            foreach(bool northCamp in new[]{false,true})
                foreach(bool northShed in new[]{false,true})
                {
                    MirrorCamp=northCamp;
                    MirrorShed=northShed;
                    string prefix=(northCamp?"N":"S")+","+(northShed?"N":"S")+",";
                    var group=new List<string>();
                    try
                    {
                        foreach(Policy plan in Enum.GetValues(typeof(Policy)))
                            new OpeningTrial(true,plan).ComparePlacement(group);
                    }
                    catch(Exception e) when(e.Message.StartsWith("Cannot place shed at ",StringComparison.Ordinal))
                    {
                        blocked.Add(prefix+e.Message);
                        continue;
                    }
                    trials.AddRange(group.Select(row=>prefix+row));
                    Console.WriteLine("Completed East "+prefix+" with three replays");
                }
            File.WriteAllLines(Path.Combine(outDir,"Entrances.csv"),trials);
            File.WriteAllLines(Path.Combine(outDir,"Blocked.txt"),blocked);
        }

        public static void Main(string[] args)
        {
            var results=new List<string>{"west_x,west_z,bank,shed_x,shed_z,policy,wood_delivered,wood_trips,"+
                "loaded_steps,steps_per_trip,food,wood,held,mined,missed,population,soldiers,first_paid_arrival_s,"+
                "first_soldier_s,completed,project_cells_at_600,keep_started_s,keep_finished_s,missed_at_1200,"+
                "soldiers_at_1200,reloads,replay"};
            if(args.Length>1 && args[1]=="--entrances")
            {
                CheckFacing(args[0],results.Single());
                return;
            }
            var rejected=new List<string>();
            foreach(var west in new[]{(14,81),(17,83),(22,85),(28,81),(13,81),(15,81),(14,80),(14,82)})
            {
                (westX,westZ)=west;
                // Discard the entire pair when either placement fails normal validation.
                var pair=new List<OpeningTrial>();
                try
                {
                    foreach(bool east in new[]{false,true})
                        foreach(Policy plan in Enum.GetValues(typeof(Policy)))
                            pair.Add(new OpeningTrial(east,plan));
                }
                catch(Exception e) when(e.Message.StartsWith("Cannot place shed at ",StringComparison.Ordinal))
                {
                    rejected.Add(west+"    "+e.Message);
                    continue;
                }
                foreach(var trial in pair)trial.ComparePlacement(results);
                Console.WriteLine("Verified six openings and replays at "+west);
            }
            if (results.Count<25) throw new InvalidDataException("Missing benchmark sites");
            File.WriteAllLines(Path.Combine(args[0],"Placement.csv"),results);
            File.WriteAllLines(Path.Combine(args[0],"Rejected.txt"),rejected);
        }
    }
}
