using System;
using System.IO;

namespace Ascension.Settlers
{
    // Facility values are append-only save IDs. The paired architecture IDs
    // remain independent of enum order and of the presentation language.
    [Serializable]
    public sealed partial class ForgeTuning
    {
        public int blacksmithWood=60, fletcherWood=48, armorsmithWood=60, armoryWood=72;
        public int craftPerThousand=2;
        public int workshopSeconds=24, armorySeconds=30;

        internal ForgeTuning CheckedCopy()
        {
            foreach(int n in new[]{blacksmithWood,fletcherWood,armorsmithWood,armoryWood,workshopSeconds,armorySeconds})
                if(n<1 || n>10000)throw new InvalidDataException("Invalid workshop price or duration");
            if((uint)craftPerThousand>20)throw new InvalidDataException("Invalid Artisan specialty bonus");
            var result=(ForgeTuning)MemberwiseClone();
            CloneRecipes(result);
            return result;
        }
    }

    public sealed partial class Settlement
    {
        public static string CatalogId(Facility f)=>f switch
        {
            Facility.Blacksmith=>"B15", Facility.SiegeWorkshop=>"B23",
            Facility.Armory=>"B24", Facility.Fletcher=>"B42", Facility.Armorsmith=>"B43",
            _=>""
        };

        public static bool Workshop(Facility f)=>f is Facility.Blacksmith or Facility.Fletcher or Facility.Armorsmith;
        public static string TradeHall(Facility f,Nation side)=>side==Nation.Grove?f switch
        {
            Facility.Blacksmith=>"Thornforge", Facility.SiegeWorkshop=>"Awakening Grove",
            Facility.Armory=>"Barkforge", Facility.Fletcher=>"Bowyer’s Bower",
            Facility.Armorsmith=>"Barkweaver", _=>BuildingName(f)
        }:BuildingName(f);
    }
}
