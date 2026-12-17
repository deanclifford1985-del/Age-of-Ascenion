using System;
using System.IO;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Career
    {
        internal const int TradeCount=(int)Job.Hunter+1;
        public int[] foodRemainder=new int[4];
        public static readonly Job[] Methods={Job.Gatherer,Job.Farmer,Job.Hunter,Job.Fisher};
        public static bool FoodMethod(Job m)=>m is Job.Gatherer or Job.Farmer or Job.Hunter or Job.Fisher;
        public static string SkillLabel(Job trade)=>trade switch
        {
            Job.Harvester=>"Harvesting", Job.Gatherer=>"Gathering", Job.Farmer=>"Farming",
            Job.Hunter=>"Hunting", Job.Fisher=>"Fishing", Job.Lumber=>"Chopping",
            Job.Builder=>"Building", Job.Miner=>"Mining", Job.Scout=>"Scouting",_=>trade.ToString()
        };
        public static string Profession(Job role)=>role==Job.Lumber?"Lumberjack":role.ToString();

        // Each method stores only the specialist quarter. The remainder
        // reconstructs its exact historical XP without granting it again.
        public int MethodCredit(Job method)
        {
            int i=Array.IndexOf(Methods,method);
            return i<0?0:checked(4*training[(int)method]+foodRemainder[i]);
        }

        public int FoodCredit=>training[(int)Job.Harvester]+training[(int)Job.Gatherer]+
            training[(int)Job.Farmer]+training[(int)Job.Fisher]+training[(int)Job.Hunter];

        public int MethodPractice(Job method)=>Min(100,MethodCredit(method)/8);

        int BestFoodPractice
        {
            get
            {
                int best=0;
                foreach(var m in Methods)best=Max(best,MethodCredit(m));
                return Min(100,best/8);
            }
        }

        int CreditPractice(Job trade,int amount)
        {
            int prior=training[(int)trade];
            if(!FoodMethod(trade))
            {
                training[(int)trade]+=amount;
                return prior;
            }
            int i=Array.IndexOf(Methods,trade);
            int total=MethodCredit(trade);
            int quarters=amount+foodRemainder[i];
            foodRemainder[i]=quarters%4;
            training[(int)trade]+=quarters/4;
            training[(int)Job.Harvester]+=amount-quarters/4;
            return total;
        }

        internal bool ValidPractice()
        {
            if(training?.Length!=TradeCount || foodRemainder?.Length!=4)return false;
            foreach(int credit in training)if(credit<0)return false;
            long general=0;
            for(int i=0;i<Methods.Length;i++)
            {
                if((uint)foodRemainder[i]>3)return false;
                general+=3L*training[(int)Methods[i]]+foodRemainder[i];
            }
            return general==training[(int)Job.Harvester] && general<=int.MaxValue;
        }

        internal void UnifyFood()
        {
            if(training?.Length!=12)throw new InvalidDataException("Invalid legacy career or repeated food migration");
            Array.Resize(ref training,TradeCount);
            foodRemainder=new int[4];
            foreach(Job method in Methods)
            {
                int amount=training[(int)method];
                training[(int)method]=0;
                CreditPractice(method,amount);
            }
            if(!FoodMethod(job))return;
            job=Job.Harvester;
            history.Add(job);
        }
    }
}
