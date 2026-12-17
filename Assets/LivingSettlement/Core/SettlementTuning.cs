using System;
using System.IO;

namespace Ascension.Settlers
{
    [Serializable]
    public sealed class SettlementTuning
    {
        // B02 through B05. Only B02 and B03 are playable in this cycle.
        public int[] gold={40,32,26,20},food={40,32,26,20},seconds={60,60,60,60};
        public int towerWood=95,towerSeconds=35,towerSight=16,keepWood=360,keepSeconds=100;
        public SettlementTuning CheckedCopy()
        {
            int[] Tier(int[] prices,bool lower)
            {
                if(prices?.Length!=4)throw new InvalidDataException("Four tier values required");
                for(int i=0;i<4;i++)
                    if(prices[i]<1 || prices[i]>10000 || lower && i>0 && prices[i]>=prices[i-1])
                        throw new InvalidDataException("Use positive costs that fall at each upgrade and positive queue times");
                return (int[])prices.Clone();
            }
            foreach(int n in new[]{towerWood,towerSeconds,keepWood,keepSeconds})
                if(n<=0 || n>10000)throw new InvalidDataException("Invalid upgrade or Watchtower settings");
            if(towerSight<1 || towerSight>40)throw new InvalidDataException("Tower sight must be 1–40");
            var copy=(SettlementTuning)MemberwiseClone();
            copy.gold=Tier(gold,true);copy.food=Tier(food,true);copy.seconds=Tier(seconds,false);
            return copy;
        }
    }
}
