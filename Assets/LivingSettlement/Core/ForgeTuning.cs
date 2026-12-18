using System;
using System.IO;

namespace Ascension.Settlers
{
    public enum RecipeStep { Refine, Research, Make }
    public enum Supply { Wood, Stone, Metal, Copper, Tin, Bronze, Iron, Steel }

    // Each array is indexed by tier. Index zero is the basic kit, which
    // cannot be ordered or studied. All new settings are frozen per match.
    public sealed partial class ForgeTuning
    {
        public int[] swordAttack={0,3,6,10,15}, bowAttack={0,3,6,10,15},
            bodyArmor={0,2,4,7,10}, headArmor={0,1,2,3,5};
        public int[] studyWood={0,8,12,18,24}, studySeconds={0,10,15,20,30},
            swordWood={0,3,4,6,8},bowWood={0,5,6,8,10},armorWood={0,2,3,4,6},
            gearMetal={0,1,2,3,5},gearSeconds={0,12,16,20,25};
        public int fuelWood=2,oreStone=4,metalYield=4,smeltSeconds=8;

        internal void CloneRecipes(ForgeTuning target)
        {
            int[] Table(int[] a,bool grows=false)
            {
                if(a?.Length!=5 || a[0]!=0)throw new InvalidDataException("Equipment requires five tiers");
                for(int n=1;n<5;n++)
                    if(a[n]<1 || a[n]>1000 || grows && (a[n]<=a[n-1] || a[n]>100))
                        throw new InvalidDataException("Invalid equipment tier");
                return (int[])a.Clone();
            }
            target.swordAttack=Table(swordAttack,true);target.bowAttack=Table(bowAttack,true);
            target.bodyArmor=Table(bodyArmor,true);target.headArmor=Table(headArmor,true);
            target.studyWood=Table(studyWood);target.studySeconds=Table(studySeconds);
            target.swordWood=Table(swordWood);target.bowWood=Table(bowWood);target.armorWood=Table(armorWood);
            target.gearMetal=Table(gearMetal);target.gearSeconds=Table(gearSeconds);
            foreach(int value in new[]{fuelWood,oreStone,metalYield,smeltSeconds})
                if(value<1 || value>1000)throw new InvalidDataException("Invalid metal refining recipe");
        }

        public int Bonus(Kit kind,int tier)=>kind switch
        {
            Kit.Sword=>swordAttack[tier],Kit.Bow=>bowAttack[tier],
            Kit.Armor=>bodyArmor[tier],Kit.Helmet=>headArmor[tier],_=>0
        };

        public Recipe RecipeFor(RecipeStep step,Kit kind=Kit.Sword,int tier=0)
        {
            if(step==RecipeStep.Refine && kind==Kit.Sword && tier==0)
                return new Recipe(Facility.Blacksmith,fuelWood,oreStone,0,metalYield,smeltSeconds);
            if((uint)kind>(uint)Kit.Helmet || tier<1 || tier>4)return default;
            Facility workshop=kind==Kit.Sword?Facility.Blacksmith:kind==Kit.Bow?Facility.Fletcher:Facility.Armorsmith;
            if(step==RecipeStep.Research)return new Recipe(workshop,studyWood[tier],0,0,0,studySeconds[tier]);
            if(step!=RecipeStep.Make)return default;
            int timber=(kind==Kit.Sword?swordWood:kind==Kit.Bow?bowWood:armorWood)[tier];
            return new Recipe(workshop,timber,0,gearMetal[tier]*(kind==Kit.Armor?2:1),0,gearSeconds[tier]);
        }
    }

    // The first economy refines mineral deliveries into a single alloy.
    // Only Wood, Stone and Metal can be debited by the current catalog.
    public readonly struct Recipe
    {
        public readonly Facility facility;
        public readonly int wood,stone,metal,output,seconds;
        public bool Valid=>seconds!=0;
        public int Effort=>seconds*10000;
        public int Cost(Supply material)=>material switch
        {
            Supply.Wood=>wood,Supply.Stone=>stone,Supply.Metal=>metal,_=>0
        };
        internal Recipe(Facility hall,int lumber,int mineral,int bars,int result,int time)
        {facility=hall;wood=lumber;stone=mineral;metal=bars;output=result;seconds=time;}
    }

    public sealed partial class Settlement
    {
        public ForgeTuning Forge=>rules.forge;
        public static string Quality(int tier)=>tier switch
        {
            0=>"Basic",1=>"Bronze",2=>"Iron",3=>"Steel",4=>"Masterwork",_=>"Unknown"
        };
        public static string ItemName(Kit kind,int tier)=>Quality(tier)+" "+kind;
        public int GearBonus(int serial)=>Item(serial) is Piece q && q.wearer!=0?Forge.Bonus(q.kind,q.tier):0;
        public int WeaponBonus(Person p)=>GearBonus(p.weapon);
        public int ArmorBonus(Person p)=>GearBonus(p.armor)+GearBonus(p.helmet);
        public static GearSlot SlotFor(Kit kind)=>kind==Kit.Armor?GearSlot.Body:kind==Kit.Helmet?GearSlot.Head:GearSlot.Weapon;
        public int EquippedTier(Person p,Kit kind)
        {
            var piece=Item(p.Worn(SlotFor(kind)));
            return piece!=null && piece.kind==kind?piece.tier:0;
        }

        public bool Eligible(Person p,Kit kind)=>p!=null && p.Military && !p.bio.dead &&
            (SlotFor(kind)!=GearSlot.Weapon || kind==WeaponFor(p.Role));
    }
}
