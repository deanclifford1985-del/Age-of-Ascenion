using System;
using System.Linq;
using static System.Math;

namespace Ascension.Settlers
{
    public enum ServiceOrigin { Civilian, Graduate, PriorService, Hired }

    // Serializable evidence of the first conversion. Order is the attribute ID
    // order in Career.Attributes(). Contributions are hundredths of a point.
    [Serializable]
    public sealed class Inheritance
    {
        public int person, tick, xp, historyLength, tuition;
        public Job course;
        public int[] before=Array.Empty<int>(), earned=Array.Empty<int>(), raw=Array.Empty<int>(), bonus=Array.Empty<int>();
        public static readonly string[] Names={"Strength","Agility","Constitution","Intelligence","Dexterity","Wisdom"};
        public static readonly Job[] Trades={Job.Lumber,Job.Miner,Job.Builder,Job.Scout,Job.Gatherer,Job.Farmer,Job.Hunter,Job.Fisher};
        static readonly int[,] Weights={
            {12,6,3,0,0,0}, {12,0,6,0,3,0}, {3,0,0,12,6,0}, {0,6,0,12,0,3},
            {0,3,0,6,0,12}, {3,0,12,0,0,6}, {0,6,0,0,12,3}, {0,0,3,0,12,6}
        };
        public int Total=>bonus.Sum();
        public int After(int id)=>before[id]+bonus[id];
        public int RawContribution(int row,int attribute)=>Weights[row,attribute]*earned[row];

        public static Inheritance Preview(Career career)
        {
            var result=new Inheritance{person=career.id,xp=career.xp,historyLength=career.history.Count,
                before=career.Attributes(),earned=new int[Trades.Length]};
            if(!career.InService)
                for(int i=0;i<Trades.Length;i++)result.earned[i]=career.Transferable(Trades[i]);
            result.Allocate();
            return result;
        }

        internal void Allocate()
        {
            const int limit=4500;
            int count=Names.Length;
            var capped=new int[count];
            raw=new int[count];
            bonus=new int[count];
            int total=0;
            for(int i=0;i<count;i++)
            {
                for(int j=0;j<Trades.Length;j++)raw[i]+=RawContribution(j,i);
                capped[i]=Min(raw[i],Min(25,Max(0,100-before[i]))*100);
                total+=capped[i];
            }
            int target=(Min(limit,total)+50)/100;
            int denominator=total>limit?total:100;
            int factor=total>limit?45:1;
            var remainders=new int[count];
            for(int i=0;i<count;i++)
            {
                int numerator=factor*capped[i];
                bonus[i]=numerator/denominator;
                target-=bonus[i];
                remainders[i]=numerator%denominator;
            }
            while(target-- > 0)
            {
                int best=0;
                for(int i=1;i<count;i++)if(remainders[i]>remainders[best])best=i;
                bonus[best]++;
                remainders[best]=-1;
            }
        }

        internal bool Valid(Career b,int now)
        {
            if(person!=b.id || tick<0 || tick>now || xp!=b.xp || tuition<0 ||
                historyLength<1 || historyLength>=b.history.Count || b.history[historyLength]!=course ||
                !Settlement.IsService(course) || before?.Length!=9 || earned?.Length!=Trades.Length ||
                raw?.Length!=Names.Length || bonus?.Length!=Names.Length || !before.SequenceEqual(b.civilianBase))return false;
            for(int i=0;i<Trades.Length;i++)if(earned[i]!=b.Transferable(Trades[i]))return false;
            var expected=new Inheritance{before=before,earned=earned};
            expected.Allocate();
            return raw.SequenceEqual(expected.raw) && bonus.SequenceEqual(expected.bonus);
        }
    }

    public sealed partial class Career
    {
        public ServiceOrigin service;
        public Inheritance graduation=new Inheritance();
        public bool InService=>service!=ServiceOrigin.Civilian || Settlement.IsService(job);
        public bool InheritanceApplied=>service==ServiceOrigin.Graduate;

        internal void Graduate(Inheritance record,Job trade,int ticks,int wood)
        {
            if(InService || !Settlement.IsService(trade) || record.person!=id)
                throw new InvalidOperationException("Invalid conversion");
            record.tick=ticks;
            record.tuition=wood;
            record.course=trade;
            graduation=record;
            civilianBase=(int[])record.before.Clone();
            strength=record.After(0);
            agility=record.After(1);
            constitution=record.After(2);
            intelligence=record.After(3);
            dexterity=record.After(4);
            wisdom=record.After(5);
            service=ServiceOrigin.Graduate;
            militaryXP=0;
        }
    }
}
