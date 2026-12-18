using System;
using System.IO;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void CombatStatsChecks()
        {
            var map=Crownmere();
            var settings=new PlaytestSettings();
            var g=Settlement.Start(map,practice:true,settings:settings);
            var f=g.rules.combat;
            settings.combat.infantry.health=10;
            Check(f.infantry.health!=10,"A match holds private combat tuning");
            var guard=g.Find(1);
            var b=guard.bio;
            b.Contribute(Job.Lumber,5,g.council,Career.WorkFor(100));
            b.Contribute(Job.Miner,5,g.council,Career.WorkFor(50));
            var grant=Inheritance.Preview(b);
            Check(!g.Stats(guard).Armed && g.Stats(guard).health>0 && grant.Total>0,"Workers have health and no service attack");
            Check(g.BeginCourse(1,Job.Melee) && g.BeginCourse(2,Job.Archer) && g.BeginCourse(3,Job.Caster),"Real graduations for the combat attributes");
            Until(g,()=>g.people.Count(p=>p.Military)==3);
            var melee=g.Stats(guard);
            var archer=g.Stats(g.Find(2));
            var caster=g.Stats(g.Find(3));
            Check(melee.physical==f.infantry.physical+((grant.After(0)*f.physicalPower+50)/100) &&
                melee.health==f.infantry.health+(grant.After(2)*f.constitutionHealth+50)/100 &&
                b.InheritanceApplied && b.militaryXP==0,"Inherited attributes feed combat exactly once");
            Check(melee.armor>archer.armor && melee.AttacksPerSecond>0 && melee.speed>0 &&
                melee.windup<melee.period && melee.missile==0 && archer.range>melee.range &&
                archer.missile>0 && caster.magic>0 && caster.physical==0 &&
                caster.resistance>archer.resistance && caster.morale>0,"Melee, projectile and spell profiles use distinct defenses and ranges");
            Check(f.Chance(archer,melee)==Math.Max(f.minHit,Math.Min(f.maxHit,archer.accuracy-melee.evasion)) &&
                f.Hit(20,0,archer)>f.Hit(20,0,melee) && f.Hit(0,20,archer)>f.Hit(0,20,caster) &&
                f.Hit(0,0,melee)==0,"Physical and magical mitigation, accuracy and evasion");
            var old=g.DiskSnapshot();
            var copy=Settlement.Restore(map,old);
            Check(copy.Snapshot()==g.Snapshot() && copy.Stats(copy.Find(1)).Equals(melee),"Per-person derived combat stats survive reload");
            var bad=new PlaytestSettings();
            bad.combat.archmage.period=bad.combat.archmage.windup;
            bool refused=false;
            try{bad.CheckedCopy();}catch(InvalidDataException){refused=true;}
            Check(refused,"Reject attacks faster than their own windup");
            var town=Settlement.Load(map,"Tools/SettlementChecks/Armory-Practice.json");
            var a=town.Find(8);
            var c=town.Find(10);
            int attack=town.Stats(a).physical,other=town.Stats(c).physical;
            town.SetPolicy(IssuePolicy.Balanced,manual:true);
            var order=Book(town,RecipeStep.Make,Kit.Sword,1);
            Until(town,()=>order.finished>0);
            Check(town.Stats(a).physical==attack && town.Stats(c).physical==other &&
                town.IssuePiece(a.Id,order.serial) && town.Stats(a).physical==attack+3 &&
                town.Stats(c).physical==other,"Moving a forged Bronze Sword from stock gives its wearer alone three Attack");
            Check(town.ReturnPiece(a.Id,GearSlot.Weapon) && town.IssuePiece(c.Id,order.serial) &&
                town.Stats(a).physical==attack && town.Stats(c).physical==other+3,
                "Transfer removes the prior bonus and applies it at the recipient");
            town.Validate();
        }
    }
}
