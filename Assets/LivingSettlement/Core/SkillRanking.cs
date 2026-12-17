using System.Collections.Generic;

namespace Ascension.Settlers
{
    // A presentation-only ordering. Never change the turn order, assignment,
    // identity or clock to inspect a different job.
    internal sealed class SkillRanking : IComparer<SkillRanking.Entry>
    {
        internal readonly struct Entry
        {
            public readonly Person person;
            public readonly int score;
            public Entry(Person p,int value){person=p;score=value;}
        }

        internal Job trade;
        internal readonly List<Entry> rows=new();
        internal bool Active=>trade!=Job.Idle;
        internal bool Food=>trade==Job.Harvester || Career.FoodMethod(trade);
        internal void Toggle(Job job)
        {
            if(!Settlement.Civilian(job) && !Career.FoodMethod(job))return;
            trade=job==trade?Job.Idle:job;
        }

        internal void Refresh(Settlement s)
        {
            rows.Clear();
            foreach(var p in s.people)
                if(!p.bio.dead)rows.Add(new Entry(p,Active?s.JobSkill(p,trade):0));
            if(Active)rows.Sort(this);
        }

        internal int IndexOf(int id)
        {
            for(int i=0;i<rows.Count;i++)if(rows[i].person.Id==id)return i;
            return -1;
        }

        public int Compare(Entry a,Entry b)
        {
            int order=b.score.CompareTo(a.score);
            return order==0?a.person.Id.CompareTo(b.person.Id):order;
        }
    }
}
