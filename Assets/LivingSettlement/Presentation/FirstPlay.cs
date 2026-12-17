using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace Ascension.Settlers
{
    // Only the two optional review launches create this observer. It has no
    // simulation commands. Nothing is written by the observer until F8.
    internal sealed class FirstPlay
    {
        const int MaxEvents = 300;
        readonly StringBuilder events = new();
        readonly HashSet<string> markers = new();
        readonly int[] frameMs = new int[1001];
        int lines, omitted, samples, late;
        int priorHeld, priorBuilt;
        double highest;
        bool sampling;
        string source = "opening";
        internal readonly bool east;
        internal string Bank => east ? "East" : "West";
        internal string Slot => "Crownmere-Review-"+Bank+".json";

        internal FirstPlay(bool east) { this.east=east; }

        internal void Begin(Settlement game, string reason)
        {
            markers.Clear();
            waiting.Clear();
            delivered.Clear();
            lanes.Clear();
            sampling = false;
            foreach (var person in game.people)
                if (person.trips>0) delivered.Add(person.Id);
            source = "opening";
            priorHeld = game.heldWood;
            priorBuilt = game.completedProjects;
            Note(game,reason);
        }

        internal void Inspect(Settlement game, int person, string via)
        {
            source = via;
            Once(game,"Inspected #"+person+" via "+via);
        }

        internal void Role(Settlement game, int id, Job role)
        {
            Note(game,"Role #"+id+" to "+role+" via "+source);
        }

        internal void Note(Settlement game, string detail)
        {
            if (lines >= MaxEvents) { omitted++; return; }
            lines++;
            events.Append(game.ticks).Append("    ").AppendLine(detail);
        }

        internal void Once(Settlement game,string text)
        {
            if (markers.Add(text)) Note(game,text);
        }

        internal void Observe(Settlement game)
        {
            if (priorHeld != game.heldWood)
            {
                priorHeld = game.heldWood;
                Note(game,"Reserved wood now "+priorHeld);
            }
            if (priorBuilt != game.completedProjects)
            {
                priorBuilt = game.completedProjects;
                Note(game,"Completed sheds now "+priorBuilt);
            }
            foreach (var p in game.people)
            {
                if (p.trips > 0 && !delivered.Contains(p.Id))
                {
                    delivered.Add(p.Id);
                    Note(game,"First observed delivery by #"+p.Id);
                }
                if (p.work == Work.Waiting && !waiting.Contains(p.Id))
                {
                    waiting.Add(p.Id);
                    Note(game,"First wait #"+p.Id+"  "+game.WaitReason(p));
                }
                if (p.Role != Job.Scout || game.fog[p.cell]==0 || game.X(p.cell)!=80) continue;
                int z=game.Z(p.cell);
                int lane=z>98?2:z<62?0:1;
                if (!lanes.Add((p.Id,lane))) continue;
                string route=lane==1 ? "central island" : lane==2 ? "north bypass" : "south bypass";
                Note(game,"Autonomous Scout #"+p.Id+" at "+game.Tile(p.cell)+"  "+route);
            }
        }
        readonly HashSet<int> delivered = new(), waiting = new();
        readonly HashSet<(int,int)> lanes = new();

        internal void Frame(bool focused,int rate,float delta)
        {
            bool eligible = focused && rate==1;
            if (eligible && sampling)
            {
                double ms = delta*1000d;
                frameMs[Math.Min(frameMs.Length-1,(int)Math.Ceiling(ms))]++;
                highest = Math.Max(highest,ms);
                samples++;
                if (ms>1000d/30) late++;
            }
            sampling=eligible;
        }

        string Percentile(double fraction)
        {
            if (samples==0) return "n/a";
            int pending=(int)Math.Ceiling(samples*fraction);
            for (int i=0; i<frameMs.Length; i++)
            {
                pending-=frameMs[i];
                if (pending<=0) return i==1000 ? "over 999" : i.ToString();
            }
            return "n/a";
        }

        internal string Report(Settlement s,bool automated)
        {
            var text = new StringBuilder();
            text.AppendLine("AGE OF ASCENSION    /    CROWNMERE    /    "+Bank+" bank");
            text.AppendLine(automated ? "Scripted QA only. Exclude from player feedback." :
                "Local match record. Attach the observer's worksheet separately.");
            text.AppendLine("Scout travel is autonomous. The route alone cannot show player intent.");
            text.AppendLine($"Window at export    {Screen.width} x {Screen.height}    {SystemInfo.graphicsDeviceType}");
            text.AppendLine($"Focused 1x frames    {samples}    over 33.33 ms    {late}");
            text.AppendLine("Frame times in ms, rounded up    p50 "+Percentile(.5)+"    p95 "+Percentile(.95)+
                "    max "+(samples==0?"n/a":highest.ToString("F1",CultureInfo.InvariantCulture)));
            text.AppendLine($"Current tick    {s.ticks}    population {s.Population}    sites recorded {s.discoveries.Count}");
            text.AppendLine($"Wood delivered {s.woodDelivered}    free {s.wood}    held {s.heldWood}    spent {s.spentWood}    food {s.food}");
            text.AppendLine($"Loaded wood steps {s.haulSteps}    wood trips {s.woodTrips}    explored tiles {s.discovered}");
            foreach (var p in s.people)
                text.AppendLine($"#{p.Id}    {p.Role}    {p.work}    cargo {p.load} {p.cargo}    trips {p.trips}    {s.WaitReason(p)}");
            text.AppendLine().AppendLine("Tick at event (10 per game second, may rewind on load or reset)");
            text.Append(events);
            if (omitted>0) text.AppendLine("Additional events omitted    "+omitted);
            return text.ToString();
        }

        internal string Export(Settlement game,bool automated)
        {
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath,"..","Review Reports"));
            Directory.CreateDirectory(folder);
            string file = Path.Combine(folder,(automated?"QA-":"")+"Crownmere-"+Bank+"-"+
                DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff",CultureInfo.InvariantCulture)+".txt");
            using var stream = new FileStream(file, FileMode.CreateNew, FileAccess.Write);
            using var writer = new StreamWriter(stream);
            writer.Write(Report(game,automated));
            return file;
        }
    }
}
