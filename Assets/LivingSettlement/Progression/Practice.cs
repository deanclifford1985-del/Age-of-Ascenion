using System;
using System.IO;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Career
    {
        // The XP ledger remains exact. Separate practice units record quarters
        // of a millisecond of delivered or completed base labor, up to mastery.
        public int[] practiceUnits=new int[TradeCount];
        public int[] priorSkill=new int[TradeCount];
        public int[] priorMethods=new int[4];
        public int[] civilianBase=Array.Empty<int>();
        public int militaryXP;
        public bool legacyCareer;
        public int MilitaryLevel=>1+militaryXP/XpPerLevel;
        const int Mastery=900000;
        static readonly int[] TimeMarks={0,60000,180000,300000,600000,Mastery};
        static readonly int[] SkillMarks={0,15,35,54,84,100};

        public int[] Attributes()=>new[]{strength,agility,constitution,intelligence,dexterity,wisdom,leadership,willpower,potential};

        static int Evaluate(int[] xs,int[] ys,int value)
        {
            for(int i=1;i<xs.Length;i++)
            {
                if(value>xs[i])continue;
                int span=xs[i]-xs[i-1];
                return ys[i-1]+((value-xs[i-1])*(ys[i]-ys[i-1])+span/2)/span;
            }
            return ys[ys.Length-1];
        }

        internal static int WorkFor(int score)=>Evaluate(SkillMarks,TimeMarks,score);

        // The method quarter and the general three quarters each have
        // their own scale. Only a method can contribute to inheritance.
        public int PracticeMs(Job trade)=>practiceUnits[(int)trade]/
            (FoodMethod(trade)?1:trade==Job.Harvester?3:4);
        int Practiced(Job trade,int baseline)=>Evaluate(TimeMarks,SkillMarks,WorkFor(baseline)+PracticeMs(trade));
        public int Skill(Job trade)=>Settlement.IsService(trade)?Min(100,training[(int)trade]/8):
            Practiced(trade,priorSkill[(int)trade]);
        public int MethodPractice(Job method)
        {
            int i=Array.IndexOf(Methods,method);
            return i<0?0:Practiced(method,priorMethods[i]);
        }

        // Find the next displayed point on the same rounded curve. The
        // result is productive work, never a countdown on the game clock.
        public int NextWork(Job trade)
        {
            if(trade==Job.Idle || Settlement.IsService(trade))return 0;
            int current=Skill(trade);
            if(current>=100)return 0;
            int low=WorkFor(priorSkill[(int)trade])+PracticeMs(trade),start=low,high=WorkFor(current+1);
            while(high-low>1)
            {
                int mid=(low+high)/2;
                if(Evaluate(TimeMarks,SkillMarks,mid)>current)high=mid;else low=mid;
            }
            return high-start;
        }

        public int Transferable(Job trade)
        {
            int method=Array.IndexOf(Methods,trade);
            if(method>=0)return Max(0,MethodPractice(trade)-priorMethods[method]);
            return trade is Job.Lumber or Job.Miner or Job.Builder or Job.Scout?
                Max(0,Skill(trade)-priorSkill[(int)trade]):0;
        }

        void Practice(Job trade,int milliseconds)
        {
            int ms=Min(Mastery,Max(0,milliseconds));
            void Add(Job job,int parts)
            {
                int index=(int)job;
                practiceUnits[index]=Min(Mastery*parts,practiceUnits[index]+ms*parts);
            }
            if(FoodMethod(trade))
            {
                Add(Job.Harvester,3);
                Add(trade,1);
            }
            else Add(trade,4);
        }

        // The original increments were not stored individually. The exact
        // attributes on disk become the grandfathered civilian baseline.
        internal void ImportPractice()
        {
            if(legacyCareer)throw new InvalidDataException("Practice has already been imported");
            legacyCareer=true;
            civilianBase=Attributes();
            practiceUnits=new int[TradeCount];
            priorSkill=new int[TradeCount];
            priorMethods=new int[4];
            for(int j=1;j<TradeCount;j++)priorSkill[j]=Min(100,training[j]/8);
            for(int j=0;j<4;j++)priorMethods[j]=Min(100,MethodCredit(Methods[j])/8);
        }

        internal bool ValidEffort()
        {
            if(practiceUnits?.Length!=TradeCount || priorSkill?.Length!=TradeCount || priorMethods?.Length!=4 ||
                civilianBase?.Length!=9 || militaryXP<0)return false;
            for(int j=0;j<TradeCount;j++)
            {
                var job=(Job)j;
                int scale=FoodMethod(job)?1:job==Job.Harvester?3:4;
                if((uint)priorSkill[j]>100 || priorSkill[j]>training[j]/8 || !legacyCareer && priorSkill[j]!=0 ||
                    practiceUnits[j]<0 || practiceUnits[j]>Mastery*scale || practiceUnits[j]%scale!=0 ||
                    (job==Job.Idle || Settlement.IsService(job)) && practiceUnits[j]!=0)return false;
            }
            foreach(int value in civilianBase)if((uint)value>100)return false;
            int sum=0;
            for(int j=0;j<4;j++)
            {
                if((uint)priorMethods[j]>100 || priorMethods[j]>MethodCredit(Methods[j])/8 ||
                    !legacyCareer && priorMethods[j]!=0)return false;
                sum+=practiceUnits[(int)Methods[j]];
            }
            return PracticeMs(Job.Harvester)==Min(sum,Mastery) && CraftRecord();
        }
    }

    public sealed partial class Settlement
    {
        public int careerSchema;
        void MigratePractice()
        {
            if(careerSchema==1)return;
            if(careerSchema!=0)throw new InvalidDataException("Unknown practice version");
            foreach(var p in people)
            {
                if(equipmentSchema==0)
                {
                    if(p.bio.training?.Length==Career.TradeCount-1)Array.Resize(ref p.bio.training,Career.TradeCount);
                    p.bio.craftMs=new int[3];
                }
                p.bio.ImportPractice();
            }
            careerSchema=1;
        }

        int DeliveryLabor(Person p)
        {
            int basis=p.cargo switch
            {
                Goods.Wood=>Rates.chopping,Goods.Stone=>Rates.stone,Goods.Gold=>Rates.gold,
                Goods.Food when p.cargoTrade==Job.Hunter=>rules.huntSeconds,
                Goods.Food when p.cargoTrade==Job.Fisher=>rules.fishSeconds,
                _=>Rates.gathering
            };
            return (int)Min(900000,((long)p.load*basis*1000+Rates.nominalBatch/2)/Rates.nominalBatch);
        }
    }
}
