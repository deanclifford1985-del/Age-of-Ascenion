using System;
using System.IO;

namespace Ascension.Settlers
{
    // Copy into each new match. A saved campaign keeps its own prices, yields
    // and timing even when the local JSON defaults change between launches.
    [Serializable]
    public sealed class PlaytestSettings
    {
        public int campCapacity=5, cottageCapacity=3;
        public int openingFood=8, foodPerMinute=3, welcomePerPerson=12, coverageSeconds=60;
        public int treeWood=24, bushFood=48, stoneYield=144, goldYield=96;
        public int granaryWood=60, excavationWood=90, farmWood=120, cottageWood=80;
        public int groundsWood=140, rangeWood=140, traineeWood=40, trainingSeconds=40;
        public int farmFertility=45, plantingSeconds=4, growingSeconds=12, cropFood=16;
        public int cottagesForGrounds=1, cottagesForRange=1, shedsForRange=1;

        public PlaytestSettings CheckedCopy()
        {
            foreach(int value in new[]{campCapacity,cottageCapacity,treeWood,bushFood,stoneYield,goldYield,
                granaryWood,excavationWood,farmWood,cottageWood,groundsWood,rangeWood,
                trainingSeconds,plantingSeconds,growingSeconds,cropFood})
                if(value<1||value>10000)throw new InvalidDataException("Expected positive trial settings up to 10000");
            foreach(int value in new[]{openingFood,foodPerMinute,welcomePerPerson,coverageSeconds,traineeWood,
                cottagesForGrounds,cottagesForRange,shedsForRange})
                if(value<0||value>10000)throw new InvalidDataException("Expected non-negative trial settings up to 10000");
            if(farmFertility<0||farmFertility>100)throw new InvalidDataException("Fertility is a percentage");
            return (PlaytestSettings)MemberwiseClone();
        }
    }

    public sealed partial class Settlement
    {
        public PlaytestSettings rules;
        public bool originalTerrain;

        void RestoreSettings()
        {
            if(expansion==0)
            {
                rules=new PlaytestSettings();
                originalTerrain=true;
                practice=people.Exists(p=>p.Enrolled || p.Military);
                foreach(var p in people)
                    if(p.load>0)
                    {
                        p.cargoTrade=p.cargo==Goods.Wood?Job.Lumber:Job.Gatherer;
                        p.liftedTick=ticks;
                    }
            }
            else if(expansion!=1 || rules==null)throw new InvalidDataException("Unsupported settlement settings");
            else rules=rules.CheckedCopy();
        }
    }
}
