using System;
using System.IO;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static Settlement Foundry(bool east,bool armory=true)
        {
            var r=new PlaytestSettings{campCapacity=150,openingFood=10000};
            var g=Settlement.Start(Crownmere(),east:east,settings:r);
            g.Illuminate(g.Home,36,true);
            Assign(g,1,Job.Lumber);Assign(g,2,Job.Lumber);
            Assign(g,3,Job.Miner);g.Prefer(3,Mining.Stone);Assign(g,4,Job.Builder);
            Construct(g,Facility.Blacksmith);
            if(armory)Construct(g,Facility.Armory);
            Until(g,()=>g.wood>=42 && g.stone>=12,4500);
            return g;
        }

        static WorkshopOrder Book(Settlement s,RecipeStep step,Kit kind=Kit.Sword,int tier=0)
        {
            int id=s.CommissionWork(step,kind,tier);
            if(id==0)throw new InvalidOperationException(step+" "+kind+" "+tier+" "+s.ProductionGate(step,kind,tier));
            return s.Commission(id);
        }

        static void CheckForge()
        {
            var config=new PlaytestSettings();
            var copy=config.CheckedCopy();
            config.forge.swordAttack[1]=2;
            Check(copy.forge.swordAttack.SequenceEqual(new[]{0,3,6,10,15}) &&
                copy.forge.bodyArmor.SequenceEqual(new[]{0,2,4,7,10}),"Five private levels of weapon and armor bonuses");
            bool refused=false;
            try{config.forge.gearMetal[1]=-1;config.CheckedCopy();}catch(InvalidDataException){refused=true;}
            Check(refused,"Negative recipe rejected");
            var g=Foundry(false,false);
            var site=g.jobs[g.projects.Single()];
            var p=g.Find(5);
            int wood=g.wood,stone=g.stone;
            var q=Book(g,RecipeStep.Refine);
            Check(g.wood==wood-2 && g.stone==stone-4 && g.heldStone==4 && g.heldWood==2 && g.metal==0,
                "Refining reserves delivered stock without creating bars");
            Check(g.ProductionGate(RecipeStep.Make,Kit.Sword,1).Contains("Research") &&
                g.CommissionWork(RecipeStep.Research,Kit.Sword,2)==0 &&
                g.CommissionWork(RecipeStep.Make,Kit.Staff,1)==0,"No skipped or unsupported tiers");
            Check(!g.OrderWork(1,site.cell) && g.OrderWork(5,site.cell) && p.Role==Job.Artisan &&
                g.DutyLeft(p)==3000,"Contextual workshop order checks existing commitments");
            Until(g,()=>p.work==Work.ToWorkshop);
            Check(p.Next>=0 && p.destination==site.access && q.owner==p.Id &&
                g.CurrentThought(p).reason.Contains("selected"),"Walk to the requested workshop and explain the reservation");
            Until(g,()=>q.effort>10000);
            Check(p.cell==site.access && p.work==Work.Crafting && p.bio.xp==0 &&
                g.SetControl(5,Autonomy.Hold),"Only work at the doorway, no early credit");
            int partialEffort=q.effort;
            Run(g,25);
            Check(q.effort==partialEffort && q.station==0 && q.owner==0 && p.commission==0 &&
                p.bio.xp==0,"Hold preserves progress and releases the bench");
            g.Validate();
            var saved=Settlement.Restore(g.Map,g.DiskSnapshot());
            int key=q.id;
            int initialWood=saved.wood;
            Check(saved.CancelWork(key) && !saved.CancelWork(key) && saved.wood==initialWood+2 &&
                saved.heldStone==0 && saved.stone==g.stone+4 && saved.stoneSpent==0,
                "Cancel a suspended order once and return the reservation");
            saved.Validate();
            Check(g.SetControl(5,Autonomy.Autonomous),"Resume after Hold");
            Until(g,()=>p.work==Work.Crafting);
            var replay=Settlement.Restore(g.Map,g.DiskSnapshot());
            Run(g,140);Run(replay,140);
            Check(g.Snapshot()==replay.Snapshot() && q.finished>0 && g.metal==4 && g.stoneSpent==4 &&
                p.bio.xp==16 && !g.CancelWork(q.id),"Mid-cycle replay produces one batch and one practice receipt");
            var study=Book(g,RecipeStep.Research,Kit.Sword,1);
            Check(g.CommissionWork(RecipeStep.Research,Kit.Sword,1)==0 && g.Unlocked(Kit.Sword)==0,"No concurrent repeat research");
            Until(g,()=>study.finished>0);
            Check(g.Unlocked(Kit.Sword)==1 && g.pieces.Count==0 &&
                g.ProductionGate(RecipeStep.Make,Kit.Sword,1).Contains("Armory"),
                "Research unlocks the recipe without creating an item");
            var vault=Construct(g,Facility.Armory);
            Until(g,()=>g.wood>=10);
            var sword=Book(g,RecipeStep.Make,Kit.Sword,1);
            Until(g,()=>sword.effort>0);
            var missing=Settlement.Restore(g.Map,g.DiskSnapshot());
            int hand=missing.wood;
            Check(missing.CancelProject(site.id) && missing.Commission(sword.id).cancelled &&
                missing.wood==hand+3 && missing.metal==4 && missing.heldMetal==0 &&
                !missing.CancelWork(sword.id),"Destroying the last smithy refunds unfinished work once");
            missing.Validate();
            partialEffort=sword.effort;
            Check(g.CancelProject(vault.id),"Remove the active Armory");
            Run(g,100);
            Check(sword.Open && sword.effort==partialEffort && sword.owner==0 && g.heldMetal==1 &&
                g.pieces.Count==0,"Missing Armory suspends the commission without losing metal");
            g.Validate();
            Construct(g,Facility.Armory);
            Until(g,()=>sword.finished>0);
            Check(g.Item(sword.serial).Stored && g.metal==3 && g.metalSpent==1 && g.pieces.Count==1 &&
                g.Forge.Bonus(Kit.Sword,1)==3 && g.WeaponBonus(p)==0 && !g.CancelWork(sword.id),
                "Resumed order finishes one stored sword without a civilian bonus");
            g.Validate();
            foreach(int defect in Enumerable.Range(0,6))
            {
                var broken=Settlement.Restore(g.Map,g.DiskSnapshot());
                switch(defect)
                {
                    case 0:broken.metal++;break;
                    case 1:broken.commissions[0].effort--;break;
                    case 2:broken.blueprints[0]++;break;
                    case 3:broken.pieces[0].madeAt--;break;
                    case 4:broken.commissions.Last().serial=0;break;
                    case 5:broken.heldStone++;break;
                }
                bool rejected=false;
                try{Settlement.Restore(g.Map,broken.DiskSnapshot());}catch(InvalidDataException){rejected=true;}
                Check(rejected,"Reject altered manufacturing receipt "+defect);
            }
        }
    }
}
