using System;
using System.Collections.Generic;

namespace Ascension.Settlers
{
    internal enum Column { Name, Role, Stars, Level, Strength, Speed, Skill, Potential, Eligibility }

    [Flags]
    internal enum Eligible { None = 0, Command = 1, Hero = 2 }

    // This projection never sorts the simulation's people list. Its order
    // matters to the bounded planner, the save format and contention rules.
    internal sealed class RosterQuery : IComparer<RosterQuery.Row>
    {
        internal readonly struct Row
        {
            internal readonly Person person;
            internal readonly int skill;
            internal readonly float speed;
            internal readonly Eligible ready;

            internal Row(Settlement s, Person p, Job? trade)
            {
                var b = p.bio;
                person = p;
                skill = trade.HasValue ? b.Skill(trade.Value) : b.SkillNow;
                speed = s.TravelRate(p);
                ready = b.CanPromote ? Eligible.Command : Eligible.None;
                // Qualifying for a future check isn't a nomination or a roll.
                if (b.offer != Hero.None || b.Level < 20 && s.council.Requirement(b,b.preference) == "")
                    ready |= Eligible.Hero;
            }

            internal float Value(Column col) => col switch
            {
                Column.Role => (int)person.Role,
                Column.Stars => person.bio.stars,
                Column.Level => person.bio.Level,
                Column.Strength => person.bio.strength,
                Column.Speed => speed,
                Column.Skill => skill,
                Column.Potential => person.bio.potential,
                Column.Eligibility => (int)ready,
                _ => person.Id
            };
        }

        internal readonly List<Row> rows = new();
        internal readonly int[] minimum = new int[(int)Column.Eligibility];
        internal Job? role, trade;
        internal Eligible eligibility;
        internal Column sort;
        internal bool descending;
        internal int count;

        internal void Clear()
        {
            role = trade = null;
            eligibility = Eligible.None;
            sort = Column.Name;
            descending = false;
            Array.Clear(minimum,0,minimum.Length);
            rows.Clear();
            count = 0;
        }

        internal void Refresh(Settlement game)
        {
            count = 0;
            rows.Clear();
            foreach (var p in game.people)
            {
                if (p.bio.dead) continue;
                count++;
                if (role.HasValue && role.Value != p.Role) continue;
                var row = new Row(game,p,trade);
                if (eligibility != Eligible.None && (row.ready & eligibility)==0) continue;
                int i=(int)Column.Stars;
                while (i < minimum.Length && row.Value((Column)i) >= minimum[i]) i++;
                if (i == minimum.Length) rows.Add(row);
            }
            rows.Sort(this);
        }

        public int Compare(Row a, Row b)
        {
            int order = sort == Column.Name
                ? string.Compare(a.person.Name,b.person.Name,StringComparison.OrdinalIgnoreCase)
                : a.Value(sort).CompareTo(b.Value(sort));
            if (order == 0) return a.person.Id.CompareTo(b.person.Id);
            return descending ? -order : order;
        }
    }
}
