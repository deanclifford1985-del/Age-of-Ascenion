using System;
using System.IO;
using static System.Math;

namespace Ascension.Settlers
{
    // 10 ticks/s. Range is tenths of a map cell, speeds hundredths of
    // a cell per second. Avoid floating-point drift in all combat timing.
    [Serializable]
    public sealed class FightingStyle
    {
        public int health,physical,magic,armor,resistance,period,windup,range,
            speed,accuracy,evasion,morale,missile;

        internal FightingStyle Copy(bool armed=true)
        {
            if(health<1 || health>2000 || physical<0 || physical>300 || magic<0 || magic>300 ||
                armed!=(physical+magic>0) || armor<0 || armor>150 || resistance<0 || resistance>150 ||
                windup<1 || windup>60 || period<=windup || period>180 || range<10 || range>140 ||
                speed<50 || speed>495 || accuracy<0 || accuracy>100 || evasion<0 || evasion>90 ||
                morale<1 || morale>100 || missile<0 || missile>5000 ||
                (missile>0 && missile<100) || (range>30 && missile==0))
                throw new InvalidDataException("Invalid combat style");
            return (FightingStyle)MemberwiseClone();
        }
    }

    [Serializable]
    public sealed class CombatTuning
    {
        public FightingStyle infantry=new FightingStyle{health=100,physical=15,magic=0,armor=6,resistance=2,period=17,windup=4,range=16,speed=176,accuracy=82,evasion=6,morale=58,missile=0};
        public FightingStyle longbow=new FightingStyle{health=59,physical=14,magic=0,armor=1,resistance=3,period=22,windup=6,range=83,speed=182,accuracy=81,evasion=9,morale=52,missile=1320};
        public FightingStyle archmage=new FightingStyle{health=60,physical=0,magic=23,armor=0,resistance=10,period=26,windup=7,range=74,speed=158,accuracy=86,evasion=6,morale=59,missile=1000};
        public FightingStyle centaur=new FightingStyle{health=89,physical=16,magic=0,armor=4,resistance=2,period=18,windup=5,range=19,speed=241,accuracy=81,evasion=7,morale=56,missile=0};
        public FightingStyle dryad=new FightingStyle{health=56,physical=13,magic=0,armor=1,resistance=4,period=20,windup=5,range=80,speed=189,accuracy=83,evasion=10,morale=53,missile=1380};
        public FightingStyle treewalker=new FightingStyle{health=171,physical=21,magic=6,armor=8,resistance=7,period=25,windup=7,range=24,speed=134,accuracy=82,evasion=1,morale=72,missile=0};
        public FightingStyle commander=new FightingStyle{health=121,physical=16,magic=0,armor=7,resistance=6,period=17,windup=4,range=17,speed=180,accuracy=85,evasion=8,morale=68,missile=0};
        public FightingStyle civilian=new FightingStyle{health=32,physical=0,magic=0,armor=0,resistance=0,period=20,windup=5,range=10,speed=170,accuracy=45,evasion=3,morale=38,missile=0};

        // Attribute weights are points per 100 attributes.
        public int constitutionHealth=110,physicalPower=12,spellPower=16,armorScale=4,
            wardScale=7,quickness=5,mobility=70,aim=16,
            dodge=9,resolve=26,defensePercent=90,minHit=15,
            maxHit=98,pressure=22,retreatMorale=23;

        internal CombatTuning CheckedCopy()
        {
            if(infantry==null || longbow==null || archmage==null || centaur==null || dryad==null || treewalker==null || commander==null || civilian==null)
                throw new InvalidDataException("Missing combat style");
            var r=(CombatTuning)MemberwiseClone();
            r.infantry=infantry.Copy();
            r.longbow=longbow.Copy();
            r.archmage=archmage.Copy();
            r.centaur=centaur.Copy();
            r.dryad=dryad.Copy();
            r.treewalker=treewalker.Copy();
            r.commander=commander.Copy();
            r.civilian=civilian.Copy(false);
            foreach(int scale in new[]{constitutionHealth,physicalPower,spellPower,armorScale,wardScale,
                quickness,mobility,aim,dodge,resolve,defensePercent,pressure})
                if(scale<0 || scale>200)throw new InvalidDataException("Combat weights must be 0 to 200");
            if(minHit<1 || minHit>maxHit || maxHit>100 || retreatMorale<0 || retreatMorale>60)
                throw new InvalidDataException("Check accuracy limits and morale threshold");
            return r;
        }

        internal FightingStyle Style(Person person)
        {
            if(!person.Military)return civilian;
            if(person.standardBearer)return commander;
            if(person.treewalker)return treewalker;
            return person.Role switch
            {
                Job.Centaur=>centaur, Job.Archer=>person.bio.nation==Nation.Grove?dryad:longbow,
                Job.Caster=>archmage,_=>infantry
            };
        }

        public int Chance(BattleStats attacker,BattleStats defender)=>Max(minHit,Min(maxHit,attacker.accuracy-defender.evasion));
        public int Hit(int physical,int magic,BattleStats target)
        {
            int Armor(int value,int resist)=>value<=0?0:Max(1,value-(resist*defensePercent+50)/100);
            return Armor(physical,target.armor)+Armor(magic,target.resistance);
        }
    }

    public sealed partial class Person
    {
        // Scenario silhouettes are independent of promotions or hero status.
        public bool standardBearer,treewalker;
    }

    public readonly struct BattleStats
    {
        public readonly int health,physical,magic,armor,resistance,period,windup,range,
            speed,accuracy,evasion,morale,missile;
        public bool Armed=>physical+magic>0;
        public float AttacksPerSecond=>Settlement.TicksPerSecond/(float)period;
        internal BattleStats(Settlement roster,Person p)
        {
            var f=roster.rules.combat;
            var b=p.bio;
            var style=f.Style(p);
            int Weighted(int score,int scale)=>(score*scale+50)/100;
            health=style.health+Weighted(b.constitution,f.constitutionHealth);
            physical=style.physical==0?0:style.physical+Weighted(b.strength,f.physicalPower)+roster.WeaponBonus(p);
            magic=style.magic==0?0:style.magic+Weighted(b.intelligence,f.spellPower);
            armor=style.armor+Weighted(b.constitution,f.armorScale)+roster.ArmorBonus(p);
            resistance=style.resistance+Weighted(b.wisdom,f.wardScale);
            windup=style.windup;
            period=Max(windup+1,style.period-Weighted(b.agility,f.quickness));
            range=style.range;
            speed=style.speed+Weighted(b.agility,f.mobility);
            accuracy=Min(100,style.accuracy+Weighted(b.dexterity,f.aim));
            evasion=Min(90,style.evasion+Weighted(b.agility,f.dodge));
            morale=Min(100,style.morale+Weighted(b.willpower,f.resolve)+b.loyalty/10);
            missile=style.missile;
        }
    }

    public sealed partial class Settlement
    {
        public BattleStats Stats(Person p)=>new BattleStats(this,p);
    }
}
