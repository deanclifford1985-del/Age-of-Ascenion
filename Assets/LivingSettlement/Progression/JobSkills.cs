using System;
using System.IO;
using static System.Math;

namespace Ascension.Settlers
{
    // These weights belong to a match. Old saves retain their chosen rates
    // and attribute order is shared by the calculation and the tooltip.
    [Serializable]
    public sealed class WorkTuning
    {
        public bool comparisonRates;
        public int naturalPercent=40, methodPercent=25;
        public int laborPerThousand=5, walkPerThousand=3, sightPerThousand=2;
        public int woodBase=3, foodBase=3, stoneBase=3, goldBase=3;
        public int nominalBatch=8, chopping=6, gathering=6, stone=18, gold=24;
        public int shed=12, granary=20, excavation=30, farm=45, cottage=30, grounds=50, range=50;
        public int[] artisan={40,40,20}, building={40,35,25}, harvesting={40,35,25}, mining={50,35,15},
            lumber={55,30,15}, scouting={40,35,25}, berries={45,30,25},
            farming={40,35,25}, hunting={40,35,25}, fishing={45,35,20};

        internal WorkTuning CheckedCopy()
        {
            if((uint)naturalPercent>100 || (uint)methodPercent>100 ||
                (uint)laborPerThousand>30 || (uint)walkPerThousand>8 || (uint)sightPerThousand>10)
                throw new InvalidDataException("Invalid skill coefficient");
            foreach(int value in new[]{woodBase,foodBase,stoneBase,goldBase,nominalBatch,
                chopping,gathering,stone,gold,shed,granary,excavation,farm,cottage,grounds,range})
                if(value<1 || value>10000)throw new InvalidDataException("Positive work settings must be 1–10000");
            int[] Copy(int[] weights)
            {
                if(weights?.Length!=3 || (uint)weights[0]>100 || (uint)weights[1]>100 ||
                    (uint)weights[2]>100 || weights[0]+weights[1]+weights[2]!=100)
                    throw new InvalidDataException("Three attribute weights must total 100");
                return (int[])weights.Clone();
            }
            var result=(WorkTuning)MemberwiseClone();
            result.artisan=Copy(artisan);
            result.building=Copy(building);result.harvesting=Copy(harvesting);result.mining=Copy(mining);
            result.lumber=Copy(lumber);result.scouting=Copy(scouting);result.berries=Copy(berries);
            result.farming=Copy(farming);result.hunting=Copy(hunting);result.fishing=Copy(fishing);
            return result;
        }

        public readonly struct Aptitude
        {
            readonly int[] weights;
            readonly string a,b,c;
            readonly int v1,v2,v3;
            public int Hundredths=>weights==null?0:weights[0]*v1+weights[1]*v2+weights[2]*v3;
            public string Explanation=>weights==null?"":
                $"{weights[0]}% {a} {v1}  +  {weights[1]}% {b} {v2}  +  {weights[2]}% {c} {v3}";
            internal Aptitude(int[] w,string a,int v1,string b,int v2,string c,int v3)
            {
                weights=w;
                this.a=a;this.b=b;this.c=c;
                this.v1=v1;this.v2=v2;this.v3=v3;
            }
        }

        public Aptitude Natural(Career b,Job j)
        {
            const string i="Intelligence",s="Strength",d="Dexterity",c="Constitution",a="Agility",w="Wisdom";
            // The roster can still compare a veteran's former trade. An
            // inherited military attribute must never improve that record.
            var baseline=b.InheritanceApplied?b.civilianBase:null;
            int str=baseline?[0]??b.strength,agi=baseline?[1]??b.agility,con=baseline?[2]??b.constitution;
            int intel=baseline?[3]??b.intelligence,dex=baseline?[4]??b.dexterity,wis=baseline?[5]??b.wisdom;
            return j switch
            {
                Job.Artisan=>new Aptitude(artisan,i,intel,d,dex,s,str),
                Job.Builder=>new Aptitude(building,i,intel,d,dex,s,str),
                Job.Lumber=>new Aptitude(lumber,s,str,a,agi,c,con),
                Job.Miner=>new Aptitude(mining,s,str,c,con,d,dex),
                Job.Scout=>new Aptitude(scouting,i,intel,a,agi,w,wis),
                Job.Harvester=>new Aptitude(harvesting,a,agi,i,intel,w,wis),
                Job.Gatherer=>new Aptitude(berries,a,agi,d,dex,w,wis),
                Job.Farmer=>new Aptitude(farming,w,wis,c,con,i,intel),
                Job.Hunter=>new Aptitude(hunting,a,agi,d,dex,i,intel),
                Job.Fisher=>new Aptitude(fishing,d,dex,w,wis,i,intel),
                _=>default
            };
        }

        // A score is never persisted. Keep four decimal places through
        // the optional food blend, then round half up exactly once.
        int Raw(Career b,Job job)
        {
            if(job==Job.Idle)return 0;
            if(!Settlement.Civilian(job) && !Career.FoodMethod(job))return b.Skill(job)*10000;
            return Min(1000000,Max(0,Natural(b,job).Hundredths*naturalPercent+
                b.Skill(job)*100*(100-naturalPercent)));
        }

        public int Score(Career b,Job job)=>(Raw(b,job)+5000)/10000;

        public int TaskScore(Career b,Job job)=>Career.FoodMethod(job)?
            (Raw(b,Job.Harvester)*(100-methodPercent)+Raw(b,job)*methodPercent+500000)/1000000:
            Score(b,job);

        public int Rate(Career b,Job j)=>1000+laborPerThousand*TaskScore(b,j);
        public float Seconds(Career b,Job j,float raw)=>raw*1000/Rate(b,j);
        public int ScoutPlan(Career b)=>comparisonRates?b.Skill(Job.Scout):Score(b,Job.Scout);
        public int Walk(Career b)=>1000+(comparisonRates?0:walkPerThousand*Score(b,Job.Scout));
        public int Sight(Career b)=>1000+(comparisonRates?0:sightPerThousand*Score(b,Job.Scout));
        public int Capacity(Career b,Goods good)
        {
            if(comparisonRates)return 6+(good==Goods.Food?b.wisdom:b.strength)/25;
            return b.strength/10+(good switch
            {
                Goods.Wood=>woodBase,Goods.Food=>foodBase,Goods.Stone=>stoneBase,Goods.Gold=>goldBase,
                _=>throw new ArgumentException("Unrecognized load")
            });
        }
    }

    public sealed partial class Settlement
    {
        public WorkTuning Rates=>rules.work;
        public int JobSkill(Person p,Job job)=>Rates.Score(p.bio,job);
        public int CapacityFor(Person p,Goods product)=>Rates.Capacity(p.bio,product);
    }
}
