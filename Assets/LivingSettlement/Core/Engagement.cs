using System;
using System.Collections.Generic;
using static System.Math;

namespace Ascension.Settlers
{
    [Serializable]
    public sealed class Shot
    {
        public int source,victim,from,to,fire,land,number,roll;
    }

    public sealed partial class Fighter
    {
        public int lastDamage,lastMiss=-1,rallied;
    }

    public sealed partial class Crossing
    {
        public List<Shot> flying=new List<Shot>();
        public int victor;
        public string ending="";
        public bool Finished=>victor!=0;
        public bool Won=>victor==1+(int)player;
        public bool InReach(Fighter f,Fighter other)
        {
            if(Distance2(f.Cell,other.Cell)*100>f.stats.range*f.stats.range)return false;
            // A bow or spell cannot shoot through the existing Crown keep.
            int x=f.Cell%map.n,z=f.Cell/map.n;
            int dx=other.Cell%map.n-x,dz=other.Cell/map.n-z;
            int steps=Max(Abs(dx),Abs(dz));
            for(int k=1;k<steps;k++)
            {
                int xx=x+(int)Round((double)k*dx/steps);
                int zz=z+(int)Round((double)k*dz/steps);
                if(f.Army.Roster.obstacles[map.ID(xx,zz)])return false;
            }
            return true;
        }

        // Fixed simulation steps. First complete reserved travel, then select
        // with the resulting shared sight. Every attack due this tick leaves
        // its source before any of those blows are resolved.
        public void Tick()
        {
            if(Finished)return;
            ticks++;
            crown.Roster.ticks=grove.Roster.ticks=ticks;
            AdvanceSteps(crown);
            AdvanceSteps(grove);
            Commanders();
            for(int i=0;i<2*Size;i++)
            {
                int pair=(i/2+ticks)%Size;
                var a=((ticks+i)&1)==0?crown:grove;
                var f=a.units[pair];
                if(f.Alive && f.next<0)Act(f);
            }
            for(int i=0;i<flying.Count;)
            {
                var shot=flying[i];
                if(shot.land>ticks){i++;continue;}
                flying.RemoveAt(i);
                Resolve(shot);
            }
            crown.Sight();
            grove.Sight();
            if(crown.Survivors==0 || grove.Survivors==0)
            {
                victor=crown.Survivors==grove.Survivors?3:crown.Survivors>0?1:2;
                ending=victor==3?"Both armies fell":"Elimination";
            }
            else ScoreCrossing();
        }

        partial void Commanders();
        partial void ScoreCrossing();
        partial void FallenOfficer(Fighter casualty);
        partial void Credit(Fighter attacker,Fighter defender,Shot shot,int amount,bool lethal);

        Fighter Pick(Fighter f,bool stationary)
        {
            var a=f.Army;
            Fighter best=null;
            int score=int.MaxValue;
            foreach(var t in Rival(a).units)
            {
                if(!t.Alive || !a.Sees(t.Cell))continue;
                bool ready=InReach(f,t);
                int d=Distance2(f.Cell,t.Cell);
                if(!ready && (stationary || d>64))continue;
                int value=(ready?0:5000)+d*9+t.HealthPercent*f.Person.bio.intelligence/25;
                if(t.Key==f.enemy)value-=80;
                if(value<score){score=value;best=t;}
            }
            return best;
        }

        void Act(Fighter f)
        {
            var a=f.Army;
            var order=f.Goal;
            if(f.release>0)
            {
                var victim=SeenBy(a,f.enemy);
                if(victim==null || !InReach(f,victim))f.release=0;
                else
                {
                    f.facing=victim.Cell;
                    if(ticks>=f.release)Strike(f,victim);
                    return;
                }
            }
            if(ticks%10==0 && f.injured+30<ticks)f.nerve=Min(f.stats.morale,f.nerve+2);
            if(f.retreatUntil>0 && f.retreatUntil<=ticks)
            {
                f.retreatUntil=0;
                f.nerve=Max(f.nerve,f.stats.morale/2);
                f.rallied=ticks+120;
                f.ClearPath();
            }
            if(!f.hold && order==null && f.retreatUntil==0 && f.rallied<=ticks &&
                f.injured>=0 && f.nerve<tuning.retreatMorale)
            {
                f.withdrawals++;
                f.retreatUntil=ticks+35+f.Person.bio.wisdom/4;
                f.CancelAction();
            }
            if(f.retreatUntil>ticks)
            {
                f.reason="Falling back to recover nerve";
                Approach(f,a.Home);
                return;
            }

            bool march=order!=null && order.action is FieldAction.Move or FieldAction.FallBack;
            Fighter foe=null;
            if(order?.action==FieldAction.Attack)
            {
                foe=SeenBy(a,order.target);
                if(foe!=null)order.cell=foe.Cell;
                else
                {
                    // Continue only to the last observed location. A hidden
                    // target cannot steer the field company from behind fog.
                    order.action=FieldAction.AttackMove;
                    order.target=0;
                }
            }
            if(!march && foe==null)foe=Pick(f,f.hold || ticks<f.rest);
            f.enemy=foe?.Key??0;
            if(foe!=null)
            {
                f.facing=foe.Cell;
                if(InReach(f,foe))
                {
                    f.ClearPath();
                    if(f.untilReady>ticks){f.reason="Recovering after a strike";return;}
                    f.release=ticks+f.stats.windup;
                    f.reason=f.stats.missile==0?"Striking":f.stats.magic>0?"Casting":"Drawing a bow";
                    return;
                }
                f.reason="Closing on "+foe.Person.Name;
                Approach(f,foe.Cell);
                return;
            }
            if(order==null)
            {
                f.reason=f.hold?"Holding ground":ticks<f.rest?"Stopped":"Watching for enemies";
                return;
            }
            if(f.Cell==order.cell || f.blocked>=4 && Distance2(f.Cell,order.cell)<=4)
            {
                f.orders.RemoveAt(0);
                f.ClearPath();
                f.reason="In position";
                if(order.action==FieldAction.FallBack)
                {
                    f.rest=ticks+40;
                    f.rallied=ticks+100;
                    f.nerve=Max(f.stats.morale/2,f.nerve);
                    if(f.orders.Count==0)f.hold=true;
                }
                return;
            }
            f.reason=order.action==FieldAction.Move?"Moving to position":
                order.action==FieldAction.FallBack?"Retreating to safety":"Searching on the advance";
            Approach(f,order.cell);
        }

        static int Roll(int attacker,int number,int seed)
        {
            unchecked
            {
                uint x=(uint)(attacker*195461+number*69069+seed*2654435761L);
                x=(x^(x>>16))*0x7feb352du;
                x=(x^(x>>15))*0x846ca68bu;
                return 1+(int)((x^(x>>16))%100);
            }
        }

        void Strike(Fighter source,Fighter victim)
        {
            var st=source.stats;
            source.release=0;
            source.castAt=ticks;
            source.untilReady=ticks+st.period-st.windup;
            int time=st.missile==0?0:Max(1,(int)Ceiling(Sqrt(Distance2(source.Cell,victim.Cell))*1000/st.missile));
            flying.Add(new Shot {source=source.Key,victim=victim.Key,fire=ticks,land=ticks+time,
                from=source.Cell,to=victim.Cell,number=++source.strikes,roll=Roll(source.Key,source.strikes,map.seed)});
        }

        void Resolve(Shot shot)
        {
            var source=AtKey(shot.source);
            var target=AtKey(shot.victim);
            if(!target.Alive)return;
            // Fixed aim during flight. Sprinting more than a cell clear
            // actually evades a bolt, even when the shooter has high accuracy.
            if(Distance2(target.Cell,shot.to)>1 || shot.roll>tuning.Chance(source.stats,target.stats))
            {
                target.lastMiss=ticks;
                return;
            }
            int amount=Min(target.hp,tuning.Hit(source.stats.physical,source.stats.magic,target.stats));
            if(amount<=0)return;
            source.hits++;
            source.damage+=amount;
            target.hp-=amount;
            target.injured=ticks;
            target.lastDamage=amount;
            target.received+=amount;
            target.nerve=Max(0,target.nerve-Max(1,amount*tuning.pressure/(30+target.Person.bio.willpower/4)));
            Credit(source,target,shot,amount,!target.Alive);
            if(target.Alive)return;
            source.kills++;
            var a=target.Army;
            foreach(var other in a.units)
                if(other.Alive && Distance2(other.Cell,target.Cell)<=64)
                    other.nerve=Max(0,other.nerve-(target.Person.bio.commanding?18:6));
            occupied.Remove(target.Cell);
            if(target.next>=0)occupied.Remove(target.next);
            target.next=-1;
            target.travel=0;
            target.ResetOrders();
            target.fellAt=ticks;
            target.reason="Fallen at Crownmere";
            a.roster.Fallen(target.id);
            a.moved=true;
            FallenOfficer(target);
        }
    }
}
