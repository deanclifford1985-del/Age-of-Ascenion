using System;
using System.Collections.Generic;
using static System.Math;

namespace Ascension.Settlers
{
    [Serializable]
    public sealed class Decision
    {
        public int site, person;
        public string kind;
        public string Left => kind switch
        {
            "Ruins" => "Light the beacon",
            "Chest" => "Take 50 gold",
            "Crypt" => "Far sight",
            "Refugees" => "Welcome three",
            _ => "Record"
        };
        public string Right => kind switch
        {
            "Ruins" => "Take 35 gold",
            "Chest" => "Take a key",
            "Crypt" => "Swift step",
            _ => ""
        };
        public string Explanation => kind switch
        {
            "Ruins" => "Reveal 19 tiles around these ruins or take gold.",
            "Chest" => "A key opens a guarded crypt.",
            "Crypt" => "Spend a key for wider sight or faster exploration.",
            "Refugees" => "A family asks to join your settlement.",
            _ => ""
        };
    }

    public sealed partial class Settlement
    {
        public int gold, keys;
        public List<int> discoveries = new List<int>();
        public List<int> guarded = new List<int>();
        public List<Decision> choices = new List<Decision>();
        public string discoveryNote = "";
        [NonSerialized] List<int> knownSites;

        partial void BindWorld()
        {
            unknownRevision = -1;
            knownSites = new List<int>();
            for (int i = 0; i < map.sites.Length; i++)
                if (fog[map.Site(map.sites[i])] != 0) knownSites.Add(i);
        }

        void RecordSite(Person p, int index, string message)
        {
            discoveries.Add(index);
            string type = map.sites[index].k;
            council.Record(p.bio, Deed.Discovery, type, clock);
            p.bio.Contribute(Job.Scout, 24, council);
            discoveryNote = $"{p.bio.name}  /  {message}";
            Log(p, message);
            visualRevision++;
        }

        bool PendingSite(int index)
        {
            foreach (var c in choices) if (c.site == index) return true;
            return false;
        }

        bool CryptAvailable
        {
            get
            {
                if (farSight || swiftStep || keys == 0) return false;
                foreach (var c in choices) if (c.kind == "Crypt") return false;
                return true;
            }
        }

        // Encounters use the observer's local distance, the original survey radius
        // and already known sites. The planner never inspects the data behind fog.
        partial void ScoutStep(Person p)
        {
            foreach (var choice in choices)
                if (choice.person == p.Id) { p.work = Work.Discovering; return; }
            foreach (int i in knownSites)
            {
                if (discoveries.Contains(i) || PendingSite(i)) continue;
                var site = map.sites[i];
                int dx = X(p.cell) - site.x, dz = Z(p.cell) - site.z;
                float dh = map.elevation[p.cell] - map.elevation[map.Site(site)];
                if (dx*dx + dz*dz + dh*dh >= 2.1f * 2.1f) continue;
                if (site.k == "Crypt" && !CryptAvailable)
                {
                    if (!guarded.Contains(i))
                    {
                        guarded.Add(i);
                        discoveryNote = "Guarded crypt  /  A chest key is required";
                        Log(p, discoveryNote);
                    }
                    continue;
                }
                switch (site.k)
                {
                    case "Refugees": case "Ruins": case "Chest": case "Crypt":
                        choices.Add(new Decision { person = p.Id, site = i, kind = site.k });
                        ReleaseWork(p);
                        p.work = Work.Discovering;
                        Log(p, site.k + " discovery awaits a choice");
                        return;
                    case "Fish": RecordSite(p, i, "Silver shoal  /  1.5x fishing potential"); break;
                    case "Island": RecordSite(p, i, "Crownmere island between two bridges"); break;
                    default: RecordSite(p, i, site.k + " recorded at " + Tile(map.Site(site))); break;
                }
            }
        }

        // Stable site IDs make a repeated click after a choice safe, even when
        // another scout is simultaneously awaiting a different decision.
        public bool Resolve(int index, int option)
        {
            var c = choices.Find(q => q.site == index);
            if (c == null || discoveries.Contains(index) || option < 0 || option > 1 || option == 1 && c.Right == "") return false;
            var p = Find(c.person);
            string message;
            switch (c.kind)
            {
                case "Refugees":
                    refugees += 3;
                    message = "Three refugees joined the settlement";
                    break;
                case "Chest":
                    if (option == 0) { gold += 50; message = "Recovered 50 gold"; }
                    else { keys++; message = "Found a crypt key"; }
                    break;
                case "Ruins":
                    if (option == 0)
                    {
                        Illuminate(map.Site(map.sites[index]),19,true);
                        sightDirty = true;
                        message = "The beacon revealed the valley";
                    }
                    else { gold += 35; message = "Recovered 35 gold"; }
                    break;
                case "Crypt":
                    if (keys == 0 || farSight || swiftStep) return false;
                    keys--;
                    farSight = option == 0;
                    swiftStep = option == 1;
                    sightDirty = true;
                    message = farSight ? "Far sight  /  18 tiles" : "Swift step  /  42% faster";
                    break;
                default: return false;
            }
            choices.Remove(c);
            RecordSite(p, index, message);
            if (p.work == Work.Discovering)
            {
                p.work = Work.Planning;
                p.due = clock;
            }
            return true;
        }
    }
}
