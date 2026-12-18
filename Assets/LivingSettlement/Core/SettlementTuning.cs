using System;
using System.IO;

namespace Ascension.Settlers
{
    [Serializable]
    public sealed class SettlementTuning
    {
        // B02 through B05. Only B02 and B03 are playable in this cycle.
        // Gold is read only to migrate paid orders. New quotes always cost zero Gold.
        public int[] gold={0,0,0,0},food={25,22,20,18},seconds={30,27,24,20};
        public int autoReserveSeconds=60;
        public int towerWood=95,towerSeconds=35,towerSight=16,keepWood=360,keepSeconds=100;
        public SettlementTuning CheckedCopy(bool legacy=false)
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
            if(autoReserveSeconds<0 || autoReserveSeconds>10000)
                throw new InvalidDataException("Invalid automatic recruitment reserve");
            if(!legacy && (gold?.Length!=4 || Array.Exists(gold,g=>g!=0)))
                throw new InvalidDataException("New civilian orders require zero Gold");
            copy.gold=legacy ? Tier(gold,true) : new int[4];
            copy.food=Tier(food,true);
            copy.seconds=Tier(seconds,false);
            return copy;
        }
    }
}
