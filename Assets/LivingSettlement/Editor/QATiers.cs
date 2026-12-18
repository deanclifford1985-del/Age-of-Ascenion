using System;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void CheckTiers()
        {
            var g=Foundry(false);
            g.Illuminate(g.Home,60,true);
            Construct(g,Facility.Blacksmith);
            Construct(g,Facility.Fletcher);
            Construct(g,Facility.Armorsmith);
            Assign(g,5,Job.Artisan);
            var test=Book(g,RecipeStep.Refine);
            Until(g,()=>test.effort>0);
            int station=test.station-1,effort=test.effort;
            Check(g.CancelProject(station) && test.Open && test.effort==effort && test.owner==0 &&
                g.heldStone==4 && g.Built(Facility.Blacksmith)==1,"Losing one of two smithies preserves work and inputs");
            g.Validate();
            Until(g,()=>test.station>0 && test.effort>effort);
            Check(test.station-1!=station,"Alternate Blacksmith continues the same order");
            Until(g,()=>test.finished>0);
            Check(g.metal==4 && g.stoneSpent==4 && g.heldStone==0,"Finish the transferred order once");
            int guard=Company(g,1)[0],archer=Company(g,1,Job.Archer)[0];
            Until(g,()=>g.wood>=136 && g.stone>=28,12000);
            for(int i=0;i<7;i++)Book(g,RecipeStep.Refine);
            Book(g,RecipeStep.Research,Kit.Sword,1);
            Until(g,()=>g.OpenOrders==0,2600);
            int wood=g.wood,metal=g.metal;
            var line=Enumerable.Range(0,Settlement.MaxCommissions).Select(_=>Book(g,RecipeStep.Make,Kit.Sword,1).id).ToArray();
            Check(g.OpenOrders==32 && g.heldMetal==32 && g.heldWood==96 &&
                g.ProductionGate(RecipeStep.Refine,Kit.Sword,0)=="Production queue full" &&
                g.CommissionWork(RecipeStep.Refine)==0,"Order 33 refused without reservation");
            g.Validate();
            g=Settlement.Restore(g.Map,g.DiskSnapshot());
            Check(line.Reverse().All(id=>g.CancelWork(id) && !g.CancelWork(id)) && g.OpenOrders==0 &&
                g.wood==wood && g.metal==metal && g.heldWood==0 && g.heldMetal==0,
                "Reload a full queue then refund all 32 reservations exactly once");

            g.SetPolicy(IssuePolicy.Frontline);
            Kit[] kinds={Kit.Sword,Kit.Bow,Kit.Armor,Kit.Helmet};
            for(int tier=1;tier<=4;tier++)
            {
                Until(g,()=>g.wood>=4*g.Forge.studyWood[tier],5000);
                foreach(var kind in kinds)
                    if(g.Unlocked(kind)<tier)Book(g,RecipeStep.Research,kind,tier);
                Until(g,()=>g.OpenOrders==0,3000);
                Check(kinds.All(k=>g.Unlocked(k)==tier) &&
                    g.WeaponBonus(g.Find(guard))==g.Forge.swordAttack[tier-1] &&
                    g.WeaponBonus(g.Find(archer))==g.Forge.bowAttack[tier-1] &&
                    g.ArmorBonus(g.Find(guard))==g.Forge.bodyArmor[tier-1]+g.Forge.headArmor[tier-1],
                    "Tier "+tier+" research leaves every existing bonus unchanged");
                int bars=kinds.Sum(k=>g.Forge.RecipeFor(RecipeStep.Make,k,tier).metal);
                while(g.metal<bars)
                {
                    Until(g,()=>g.wood>=2 && g.stone>=4,6000);
                    var refine=Book(g,RecipeStep.Refine);
                    Until(g,()=>refine.finished>0);
                }
                int due=kinds.Sum(k=>g.Forge.RecipeFor(RecipeStep.Make,k,tier).wood);
                Until(g,()=>g.wood>=due,5000);
                foreach(var kind in kinds)Book(g,RecipeStep.Make,kind,tier);
                Until(g,()=>g.OpenOrders==0,3000);
                g.Validate();
                g=Settlement.Restore(g.Map,g.DiskSnapshot());
                Check(g.WeaponBonus(g.Find(guard))==g.Forge.swordAttack[tier] &&
                    g.WeaponBonus(g.Find(archer))==g.Forge.bowAttack[tier] &&
                    g.ArmorBonus(g.Find(guard))==g.Forge.bodyArmor[tier]+g.Forge.headArmor[tier] &&
                    kinds.All(k=>g.SupplyReport(k,tier).equipped==1) && g.pieces.Count==4+4*tier,
                    "Tier "+tier+" four individual upgrades reconcile after reload");
            }
            Check(g.metalMade==56 && g.metalSpent==55 && g.metal==1 && g.heldMetal==0 &&
                g.pieces.All(x=>x.Stored || g.Find(x.wearer)?.Worn(x.Slot)==x.id) &&
                !g.pieces.Any(x=>x.tier>0 && x.order==0),
                "All four improved tiers consume 55 of 56 refined Metal and retain all 20 pieces");
        }
    }
}
