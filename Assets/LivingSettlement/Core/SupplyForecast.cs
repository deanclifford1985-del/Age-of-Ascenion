using System;

namespace Ascension.Settlers
{
    // Explicit planning inputs only. No clock, stock, population or save mutation.
    public readonly struct SupplyForecast
    {
        public readonly int Residents, Available, Remainder;
        public readonly long Demand, Unmet;
        public readonly bool CanRecruit;

        internal SupplyForecast(int residents,int available,long demand,int remainder,bool canRecruit)
        {
            Residents=residents;
            Available=available;
            Demand=demand;
            Unmet=Math.Max(0L,demand-available);
            Remainder=remainder;
            CanRecruit=canRecruit;
        }
    }

    public sealed partial class Settlement
    {
        // Assume a constant population throughout the horizon. Split at arrivals
        // and departures. Reserved food is already part of the pantry total.
        public SupplyForecast Forecast(int ticksAhead, int ticksPerPortion, int housing,
            int remainder=0, int foodReserved=0, int arrivalsReserved=0, int recruitCost=0)
        {
            if(ticksAhead<0) throw new ArgumentOutOfRangeException(nameof(ticksAhead));
            if(ticksPerPortion<=0) throw new ArgumentOutOfRangeException(nameof(ticksPerPortion));
            if(remainder<0 || remainder>=ticksPerPortion) throw new ArgumentOutOfRangeException(nameof(remainder));
            if(housing<0) throw new ArgumentOutOfRangeException(nameof(housing));
            if(foodReserved<0 || foodReserved>food) throw new ArgumentOutOfRangeException(nameof(foodReserved));
            if(arrivalsReserved<0) throw new ArgumentOutOfRangeException(nameof(arrivalsReserved));
            if(recruitCost<0) throw new ArgumentOutOfRangeException(nameof(recruitCost));
            int residents=checked(Population+arrivalsReserved);
            long portions=(long)residents*ticksAhead+remainder;
            int available=food-foodReserved;
            long afterAdmission=(portions+ticksAhead)/ticksPerPortion;
            bool fits=founded && residents<housing && afterAdmission+recruitCost<=available;
            return new SupplyForecast(residents,available,portions/ticksPerPortion,
                (int)(portions%ticksPerPortion),fits);
        }
    }
}
