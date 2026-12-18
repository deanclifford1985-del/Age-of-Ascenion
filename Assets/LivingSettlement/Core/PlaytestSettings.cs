using System;
using System.IO;

namespace Ascension.Settlers
{
    // Copy into each new match. A saved campaign keeps its own prices, yields
    // and timing even when the local JSON defaults change between launches.
    [Serializable]
    public sealed class PlaytestSettings
    {
        public WorkTuning work=new WorkTuning();
        public SettlementTuning growth=new SettlementTuning();
        public ForgeTuning forge=new ForgeTuning();
        public DecisionTuning decisions=new DecisionTuning();
        public CombatTuning combat=new CombatTuning();
        public int resumeDelayTicks=20;
        public int campCapacity=8, cottageCapacity=5;
        public int openingFood=40, foodPerMinute=3, welcomePerPerson=12, coverageSeconds=60;
        public int fishFood=144, deerFood=64, escapeEvery=5;
        public int fishSeconds=8, huntSeconds=9;
        public bool noFishingTackle, noHuntingKit;
        public int treeWood=24, bushFood=48, stoneYield=144, goldYield=96;
        public int granaryWood=60, excavationWood=90, farmWood=120, cottageWood=60;
        public int groundsWood=140, rangeWood=140, traineeWood=40, trainingSeconds=40;
        public int farmFertility=45, plantingSeconds=4, growingSeconds=12, cropFood=16;
        public int cottagesForGrounds=1, cottagesForRange=1, shedsForRange=1;

        public PlaytestSettings CheckedCopy(bool legacyRecruitment=false)
        {
            foreach(int value in new[]{campCapacity,cottageCapacity,treeWood,bushFood,stoneYield,goldYield,
                granaryWood,excavationWood,farmWood,cottageWood,groundsWood,rangeWood,
                trainingSeconds,plantingSeconds,growingSeconds,cropFood,fishFood,deerFood,fishSeconds,huntSeconds})
                if(value<1||value>10000)throw new InvalidDataException("Expected positive trial settings up to 10000");
            foreach(int value in new[]{openingFood,foodPerMinute,welcomePerPerson,coverageSeconds,traineeWood,
                cottagesForGrounds,cottagesForRange,shedsForRange,escapeEvery})
                if(value<0||value>10000)throw new InvalidDataException("Expected non-negative trial settings up to 10000");
            if(resumeDelayTicks<0||resumeDelayTicks>300)throw new InvalidDataException("Use a movement pause between 0 and 30 seconds");
            if(farmFertility<0||farmFertility>100)throw new InvalidDataException("Fertility is a percentage");
            if(work==null)throw new InvalidDataException("Missing job settings");
            var result=(PlaytestSettings)MemberwiseClone();
            result.work=work.CheckedCopy();
            if(forge==null)throw new InvalidDataException("Missing workshop settings");
            result.forge=forge.CheckedCopy();
            if(decisions==null)throw new InvalidDataException("Missing decision settings");
            result.decisions=decisions.CheckedCopy();
            if(combat==null)throw new InvalidDataException("Missing combat settings");
            result.combat=combat.CheckedCopy();
            if(growth==null)throw new InvalidDataException("Missing settlement settings");
            result.growth=growth.CheckedCopy(legacyRecruitment);
            return result;
        }
    }

    public sealed partial class Settlement
    {
        public PlaytestSettings rules;
        public bool originalTerrain;
        public int foodSchema;

        void MigrateFood()
        {
            if(foodSchema==1)return;
            if(foodSchema!=0)throw new InvalidDataException("Unsupported food ledger");
            foreach(var p in people)p.bio.UnifyFood();
            // Until V4 an observed shoal or herd was a one-bit record.
            // It could never be harvested by a worker.
            foreach(var job in jobs)if(job.type is SiteType.Fish or SiteType.Deer && !job.complete)
                job.remaining=InitialYield(job.type,job.cell);
            foodSchema=1;
        }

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
            else
            {
                if(foodSchema==0)
                {
                    // JsonUtility initializes absent fields as zero.
                    var defaults=new PlaytestSettings();
                    rules.work=defaults.work;
                    rules.fishFood=defaults.fishFood;
                    rules.deerFood=defaults.deerFood;
                    rules.fishSeconds=defaults.fishSeconds;
                    rules.huntSeconds=defaults.huntSeconds;
                    rules.escapeEvery=defaults.escapeEvery;
                }
                if(equipmentSchema==0)
                {
                    rules.forge=new ForgeTuning();
                    if(rules.work!=null)rules.work.artisan=new WorkTuning().artisan;
                }
                rules.combat??=new CombatTuning();
                if(mindSchema==0)rules.decisions=new DecisionTuning();
                if(growthSchema==0)rules.growth=new SettlementTuning();
                rules=rules.CheckedCopy(growthSchema==1);
            }
        }
    }
}
