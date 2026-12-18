using System;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Fighter
    {
        public int priorXP,contest,secured;
        public int FieldXP=>Person.bio.militaryXP-priorXP;
    }

    public sealed partial class FieldCompany
    {
        public int control;
        public bool present;
    }

    public sealed partial class Crossing
    {
        public const int WinTicks=180*Settlement.TicksPerSecond,Radius=6;
        public bool Inside(Fighter f)=>f.Alive && Distance2(f.Cell,Center)<=Radius*Radius;
        public bool Contested=>crown.present && grove.present;
        public string Banner=>Contested?"Contested":crown.present?"Crown control":grove.present?"Grove control":"Unclaimed";

        bool Record(Fighter f,Deed kind,string key,int xp)
        {
            var b=f.Person.bio;
            if(b.dead)
            {
                // A bolt released while alive can land after its archer fell.
                // Keep this receipt without advancing a retired hero offer.
                if(kind is not (Deed.Strike or Deed.Kill or Deed.Interrupt) || !b.Claim(kind,key))return false;
            }
            else if(!f.Army.council.Record(b,kind,key,ticks*Settlement.Step))return false;
            b.militaryXP+=xp;
            return true;
        }

        partial void Credit(Fighter attacker,Fighter defender,Shot shot,int amount,bool lethal)
        {
            if(!Record(attacker,Deed.Strike,"ford-"+shot.number,amount))return;
            if(!lethal)return;
            Record(attacker,Deed.Kill,"foe-"+defender.Key,35);
            if(defender.release>ticks && defender.stats.magic>0)
                Record(attacker,Deed.Interrupt,"cast-"+defender.Key,20);
        }

        public bool challenged;
        partial void ScoreCrossing()
        {
            crown.present=Present(crown);
            grove.present=Present(grove);
            if(Contested)challenged=true;
            Apply(crown);
            Apply(grove);

            bool Present(FieldCompany side)
            {
                foreach(var f in side.units)if(Inside(f))return true;
                return false;
            }

            void Apply(FieldCompany side)
            {
                bool controls=side.present && !Contested;
                if(controls)side.control++;
                foreach(var f in side.units)
                {
                    if(!f.Alive)continue;
                    bool inside=Inside(f);
                    if(inside && Contested)
                    {
                        if(f.contest<300 && ++f.contest==300)Record(f,Deed.Hold,"crossing",100);
                    }
                    else f.contest=0;
                    // Only those who occupy the objective after a challenge
                    // earn its credit. Re-entry cannot create a second site.
                    if(inside && controls && challenged && f.secured<100 && ++f.secured==100)
                        Record(f,Deed.Objective,"crossing",80);
                }
                if(side.control<WinTicks)return;
                victor=1+(int)side.nation;
                ending="Crossing held for 180 seconds";
            }
        }
    }
}
