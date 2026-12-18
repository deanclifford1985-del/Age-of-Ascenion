using System;
using System.IO;

namespace Ascension.Settlers
{
    public enum Disposition { Courageous, Cautious, Ambitious, Industrious, Protective, Curious, Resourceful }

    [Serializable]
    public sealed class DecisionTuning
    {
        // Percentage points of the relevant utility term. All zeros are a
        // supported baseline for comparison. Order follows Disposition.
        public int[] traits={4,5,3,4,5,4,5};
        public int improvement=7, cooldownTicks=4, localTicks=100;
        public int unitsPerPlanner=32, knownDangerRadius=7, shortageSeconds=60;
        public int mineralBuffer=48;
        internal DecisionTuning CheckedCopy()
        {
            if(traits==null || traits.Length!=7 || (uint)improvement>35 || (uint)cooldownTicks>30 ||
                (uint)localTicks>600 || unitsPerPlanner<8 || unitsPerPlanner>128 ||
                knownDangerRadius<1 || knownDangerRadius>24 || (uint)shortageSeconds>600 ||
                mineralBuffer<1 || mineralBuffer>10000)
                throw new InvalidDataException("Invalid decision settings");
            foreach(int amount in traits)if((uint)amount>10)throw new InvalidDataException("Trait strength must be 0–10");
            var copy=(DecisionTuning)MemberwiseClone();
            copy.traits=(int[])traits.Clone();
            return copy;
        }
    }
}
