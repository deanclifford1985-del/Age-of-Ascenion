using System;
namespace AgeOfAscension.Progression
{
    // The match owns nominations, deed IDs, consumed thresholds, slots and saved rolls.
    public static class HeroOffers
    {
        public static bool MeetsTraining(bool legendary, int level, int skill, int potential)
        {
            return level >= (legendary ? 10 : 5)
                && skill >= (legendary ? 60 : 35)
                && potential >= (legendary ? 55 : 30);
        }

        public static int ChanceBasisPoints(bool legendary, int luck, int development,
            int skill, int potential, int firstAttribute, int secondAttribute, int priorFailures)
        {
            if (priorFailures < 0) throw new ArgumentOutOfRangeException(nameof(priorFailures));
            int chance = (legendary ? 100 : 800)
                + 6 * Score(luck) + 8 * Score(development) + 8 * Score(skill)
                + 6 * Score(potential) + 3 * (Score(firstAttribute) + Score(secondAttribute))
                + 500 * Math.Min(10, priorFailures);
            return Math.Min(legendary ? 3500 : 5000, chance);
        }

        // Call after career, deed, eligibility, nomination and open-slot checks.
        public static bool CasualOffer(int threshold, int priorFailures, int chanceBasisPoints, int savedRoll)
        {
            if (threshold != 5 && threshold != 10 && threshold != 15 && threshold != 20)
                throw new ArgumentOutOfRangeException(nameof(threshold));
            if (savedRoll < 0 || savedRoll >= 10000)
                throw new ArgumentOutOfRangeException(nameof(savedRoll));
            if (threshold == 20 && priorFailures >= 2) return true;
            return savedRoll < chanceBasisPoints;
        }

        // Ranked meter is expressed in thousandths of a point. 100000 is full.
        public static int RankedCredit(int meter, int chanceWithNoFailures)
        {
            if (meter < 0 || meter > 100000 || chanceWithNoFailures < 0 || chanceWithNoFailures > 5000)
                throw new ArgumentOutOfRangeException();
            return Math.Min(100000, meter + 20000 + 2 * chanceWithNoFailures);
        }

        private static int Score(int value)
        {
            if (value < 0 || value > 100) throw new ArgumentOutOfRangeException(nameof(value));
            return value;
        }
    }
}
