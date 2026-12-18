using System;
using System.Collections.Generic;
using System.IO;

namespace Ascension.Settlers
{
    public sealed partial class Person
    {
        // Zero belongs to the five founders. An admission key comes from
        // the eventual recruitment transaction, never a roster row number.
        public int admissionKey;
        public bool fromHousehold;
    }

    public sealed partial class Settlement
    {
        internal const int RosterSchema = 1;
        public int rosterVersion, nextPersonId;

        void MigrateRoster()
        {
            if (people == null || people.Count < Names.Length)
                throw new InvalidDataException("Missing settlement founders");
            if (rosterVersion != 0) return;
            // An older slot has all five original records, including any
            // deceased people. Never repair an expanded or partial ledger
            // by guessing an ID, renumbering or replaying career events.
            if (nextPersonId != 0 || people.Count != Names.Length)
                throw new InvalidDataException("Missing resident allocation history");
            rosterVersion = RosterSchema;
            nextPersonId = Names.Length + 1;
        }

        // Single-person primitive for roster tests and future external recruitment.
        // Live refugee arrivals use the atomic group transaction in Pantry.
        // Both banks use the same candidate for the next ID. The value can
        // be inspected before admission without spending or advancing it.
        internal int CandidatePotential => Potential[(nextPersonId-1) % Names.Length];

        internal bool TryAdmit(int key, string name, bool household, out int assigned)
        {
            assigned = 0;
            if (!founded || wagon || map == null || rosterVersion != RosterSchema ||
                key <= 0 || nextPersonId <= Names.Length || nextPersonId == int.MaxValue ||
                string.IsNullOrWhiteSpace(name) || (household ? refugees <= 0 : FreeBeds <= 0) ||
                people.Exists(p=>p.admissionKey==key) || !stores[0].active) return false;
            int cell = ArrivalCell();
            if (cell < 0) return false;
            var person = NewResident(nextPersonId, name.Trim());
            person.cell = cell;
            person.admissionKey = key;
            person.fromHousehold = household;
            people.Add(person);
            assigned = nextPersonId++;
            if (household) refugees--;
            sightDirty = true;
            return true;
        }

        int ArrivalCell(HashSet<int> reserved=null,int radius=4)
        {
            // Stay on known ground connected to the store door. Search a
            // short distance in mirrored order and leave entrances free.
            if (!KnownWalkable(HomeDoor)) return -1;
            int side = east ? -1 : 1;
            int[] offsets = {side,-side,-map.n,map.n};
            var queue = new Queue<(int cell,int depth)>();
            var visited = new HashSet<int>{HomeDoor};
            queue.Enqueue((HomeDoor,0));
            while (queue.Count>0)
            {
                var (from,depth)=queue.Dequeue();
                foreach (int step in offsets)
                {
                    int cell=from+step;
                    if (!KnownWalkable(cell) || Taxicab(from,cell)!=1 || !visited.Add(cell)) continue;
                    if ((reserved==null || !reserved.Contains(cell)) &&
                        (!nodeAt.ContainsKey(cell) || Felled(cell)) && !sitesByCell.ContainsKey(cell) &&
                        !stores.Exists(s=>s.door==cell) &&
                        !projects.Exists(i=>!jobs[i].cancelled && jobs[i].access==cell) &&
                        !people.Exists(p=>!p.bio.dead && (p.cell==cell || p.Next==cell ||
                            p.destination==cell || p.ticket>=0 && jobs[p.ticket].access==cell))) return cell;
                    if (depth+1<radius) queue.Enqueue((cell,depth+1));
                }
            }
            return -1;
        }
    }
}
