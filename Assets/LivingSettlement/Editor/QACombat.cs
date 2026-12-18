using System;
using System.Collections.Generic;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static readonly int[] Whole=Enumerable.Range(1,Crossing.Size).ToArray();

        static void AdvanceField(Crossing b,int limit,Func<bool> done=null)
        {
            for(int n=0;n<limit && !b.Finished && (done==null || !done());n++)
            {
                b.Tick();
                // Throws on double booking or disconnected terrain.
                b.Populate();
            }
        }

        static Crossing Exercise(Basin m)
        {
            var b=Crossing.Begin(m);
            b.computer=false;
            b.Stop(b.crown,Whole,true);
            b.Stop(b.grove,Whole,true);
            return b;
        }

        static void Stage(Crossing b,Fighter u,int x,int z)
        {
            u.Person.cell=b.map.ID(x,z);
            u.next=-1;
            u.travel=0;
            u.Army.moved=true;
            u.Army.Sight();
            b.Populate();
        }

        static string Positions(Crossing b,FieldCompany a)=>String.Join(" ",a.units.Select(f=>f.id+":"+a.Roster.Tile(f.Cell)+
            (f.Goal==null?"":" to "+a.Roster.Tile(f.Goal.cell))+" "+f.reason+" "+f.blocked));

        static void CombatChecks()
        {
            var m=Crownmere();
            var b=Exercise(m);
            var a=b.crown;
            var e=b.grove;
            var c=a.Find(1);
            var t=e.Find(1);
            Check(a.Survivors==12 && e.Survivors==12 && a.kit.Count==24 && e.kit.Count==24 &&
                a.units.All(f=>f.Cell%m.n<56) && e.units.All(f=>f.Cell%m.n>104),
                "Two equipped companies deploy on opposite banks");
            Check(!a.Sees(t.Cell) && b.Direct(a,Whole,FieldAction.Attack,t.Cell,t.Key)==0 &&
                b.Direct(a,Whole,FieldAction.Move,m.ID(10,10))==0 && t.Person.bio.nation==Nation.Grove,
                "Refuse a hidden attack target and orders outside the survey");
            var preview=new List<int>();
            b.Preview(a,c.Cell,m.ID(76,80),preview);
            Check(!b.CanStand(b.Center) && preview.Last()==m.ID(76,80) && preview.All(b.CanStand) && preview.Count(k=>m.tiles[k]==5)>=11,
                "Weighted paths use the existing bridge and never path through water");
            Check(b.Direct(a,Whole,FieldAction.Move,b.Center)==12 &&
                a.units.Select(f=>f.Goal.cell).Distinct().Count()==12 &&
                a.units.Take(5).Average(f=>f.Goal.cell%m.n)>a.units.Skip(5).Take(5).Average(f=>f.Goal.cell%m.n),
                "Formation assigns twelve separate destinations and puts shields ahead of bows");
            AdvanceField(b,900,()=>a.units.All(f=>f.Goal==null));
            Check(a.units.All(f=>f.Goal==null && b.Distance2(f.Cell,b.Center)<=72),
                "Move a whole company across three lanes without overlapping or stalling. "+Positions(b,a));
            log.Add("MEASURE west transit "+b.ticks+" ticks");
            b.Direct(a,Whole,FieldAction.Move,a.Home);
            b.Direct(a,Whole,FieldAction.AttackMove,b.Center,append:true);
            b.Tick();
            b.Stop(a,new[]{1},true);
            AdvanceField(b,50);
            int held=c.Cell;
            AdvanceField(b,10);
            Check(c.hold && c.Cell==held && c.Goal==null && a.Find(2).orders.Count==2,
                "Queued attack-move retains the march. Immediate Hold cancels only the selected orders");

            b=Exercise(m);
            a=b.crown;
            e=b.grove;
            c=a.Find(1);
            t=e.Find(1);
            Stage(b,c,79,76);
            Stage(b,t,80,76);
            b.Direct(a,new[]{1},FieldAction.Attack,t.Cell,t.Key);
            AdvanceField(b,c.stats.windup);
            Check(c.release>b.ticks && c.strikes==0 && t.hp==t.stats.health,"Melee damage waits for windup");
            b.Tick();
            Check(c.strikes==1 && t.injured==b.ticks && t.received==b.tuning.Hit(c.stats.physical,0,t.stats),
                "One physical hit after armor mitigation");
            AdvanceField(b,c.stats.period-1);
            Check(c.strikes==1,"Cannot repeat a hit during recovery");
            b.Tick();
            Check(c.strikes==2,"Attack period includes the next windup");
            AdvanceField(b,500);
            log.Add($"MEASURE duel crown {a.Survivors} hp {c.hp}/{c.stats.health} dealt {c.damage} rec {c.received} kills {c.kills} | grove {e.Survivors} hp {t.hp}/{t.stats.health} dealt {t.damage} rec {t.received} kills {t.kills}");
            Check(a.Survivors+e.Survivors==22 && c.kills==1 && t.kills==1 &&
                c.damage==t.received && t.damage==c.received && t.damage==c.stats.health &&
                c.damage==t.stats.health && c.fellAt==t.fellAt && c.fellAt>0,
                "Two lethal blows released together both land with exactly the available health");
            var lost=t;
            Check(lost.Person.bio.dead && lost.Army.Roster.FreeBeds==1 &&
                !lost.Army.Roster.Fallen(lost.id) && lost.Army.kit.Count(k=>k.lostWith==lost.id)==2 &&
                lost.Person.weapon==0 && lost.Person.armor==0,"Release a bed and lose each item once");
            lost.Army.Roster.CheckFieldKit();

            b=Exercise(m);
            var archer=b.crown.Find(6);
            var mage=b.crown.Find(11);
            t=b.grove.Find(1);
            Stage(b,archer,76,80);
            Stage(b,t,84,80);
            Check(!b.InReach(archer,t),"The surveyed keep blocks fire between the two bridgeheads");
            Stage(b,archer,74,76);
            Stage(b,mage,74,77);
            Stage(b,t,81,76);
            AdvanceField(b,archer.stats.windup+1);
            Check(b.flying.Count==1 && b.flying[0].source==archer.Key && t.received==0 &&
                b.flying[0].land>b.ticks,"Arrow exists in flight before the target loses health");
            AdvanceField(b,1);
            Check(b.flying.Count==2 && b.flying.Any(s=>s.source==mage.Key),"Spell and arrow use separate timing");
            AdvanceField(b,10);
            Check(b.flying.Count==0 && t.received>0 && t.received==mage.damage+archer.damage,
                "Each projectile resolves at most once");
            AdvanceField(b,400);
            Check(b.grove.Survivors==11 && t.hp==0 && archer.kills+mage.kills==1 &&
                t.stats.health==mage.damage+archer.damage && archer.received+mage.received==0,
                "One ranged casualty, one kill and no excess damage across two attackers");
            b=Exercise(m);
            c=b.crown.Find(1);
            t=b.grove.Find(1);
            Stage(b,c,79,76);
            Stage(b,t,80,76);
            b.Direct(b.crown,new[]{1},FieldAction.Attack,t.Cell,t.Key);
            b.Tick();
            Stage(b,t,105,80);
            b.Tick();
            Check(c.strikes==0 && c.Goal?.action==FieldAction.AttackMove && c.Goal.cell==m.ID(80,76) &&
                c.enemy==0 && !b.crown.Sees(t.Cell),"Fog cancels aim and ends tracking at last sight");
            b.Stop(b.crown,new[]{1},false);
            c.injured=b.ticks;
            c.nerve=1;
            AdvanceField(b,20);
            Check(c.withdrawals==1 && c.retreatUntil>b.ticks && c.Cell%m.n<79,
                "A shaken soldier autonomously falls back along walkable ground");
            b.Direct(b.crown,new[]{1},FieldAction.Move,b.Center);
            Check(c.retreatUntil==0 && b.CanStand(c.Goal.cell) && b.Distance2(c.Goal.cell,b.Center)<=36,"Direct intervention overrides panic immediately");

            var g=Settlement.Start(m);
            g.RememberGroup(1,new[]{1,2});
            var p=g.Find(1);
            g.Issue(1,CivilianOrder.AssignRole,Job.Lumber);
            Until(g,()=>p.ticket>=0);
            var node=g.jobs[p.ticket];
            Check(g.Fallen(1) && node.owner==0 && !g.Controllable(p) && g.Population==4 &&
                g.RecallGroup(1).SequenceEqual(new[]{2}),"A fallen civilian leaves the workforce and releases a real job and group");
            g.Issue(2,CivilianOrder.AssignRole,Job.Lumber);
            Until(g,()=>g.Find(2).load>0);
            int timber=g.wood;
            g.Fallen(2);
            Run(g,100);
            Check(g.wood==timber && Settlement.Restore(m,g.DiskSnapshot()).Population==3,
                "No cargo payout or revived worker after civilian casualties and save/load");
            g=Settlement.Start(m,practice:true);
            timber=g.wood;
            Check(g.BeginCourse(1,Job.Melee) && g.Fallen(1) && g.wood==timber &&
                !g.Find(1).Enrolled && !g.Find(1).bio.InheritanceApplied,"A casualty cancels a training reservation once");
            g.Validate();
        }
    }
}
