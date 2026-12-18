using System;
using System.Collections.Generic;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Settlement
    {
        // Keep the identity and ledger. Release the live claims before removing
        // the resident so a cancelled course can still return its reservation.
        internal bool Fallen(int id)
        {
            var p=Find(id);
            if(!Controllable(p))return false;
            if(p.Enrolled)CancelCourse(id);
            ForgetInstructions(p);
            Interrupt(p);
            foreach(var m in orders)if(m.preferred==id)m.preferred=0;
            foreach(var c in choices)if(c.person==id)c.deferred=true;
            foreach(var g in groups)g.members.Remove(id);
            groups.RemoveAll(g=>g.members.Count==0);
            if(p.load>0)
            {
                // An undelivered consignment never reached the stock ledger.
                p.load=p.carriedSteps=0;
                p.batch=p.lastPaid;
                p.cargo=Goods.None;
                p.cargoTrade=Job.Idle;
            }
            p.work=Work.Idle;
            p.blocked="";
            council.Retire(p.bio,clock);
            LoseKit(p);
            sightDirty=true;
            visualRevision++;
            return true;
        }

        internal void CheckFieldKit()=>CheckEquipment();
    }

    public enum FieldAction { Move, AttackMove, Attack, FallBack }
    [Serializable]
    public sealed class FieldGoal
    {
        public FieldAction action;
        public int cell, target;
    }

    [Serializable]
    public sealed partial class Fighter
    {
        public int id,hp,nerve,destination=-1,next=-1,travel,rest,retry,blocked,release,
            untilReady,facing,enemy,injured=-1,castAt=-1,fellAt=-1,retreatUntil,lastDecision;
        public int strikes,hits,damage,received,kills,withdrawals;
        public bool hold;
        public List<FieldGoal> orders=new List<FieldGoal>();
        public List<int> path=new List<int>();
        public string reason="";
        [NonSerialized] internal FieldCompany army;
        [NonSerialized] internal BattleStats stats;
        public BattleStats Stats=>stats;
        public FieldCompany Army=>army;
        public Person Person=>army.Roster.Find(id);
        public int Key=>id+(army.nation==Nation.Grove?Crossing.Size:0);
        public int Cell=>Person.cell;
        public bool Alive=>hp>0;
        public FieldGoal Goal=>orders.Count==0?null:orders[0];
        public int HealthPercent=>100*hp/stats.health;
        public float Fraction=>next<0?0:travel/(100f*army.Roster.MoveCost(next));
        public string Title=>Person.standardBearer?(army.nation==Nation.Crown?"Field General":"Grove Warden"):
            Person.treewalker?"Treewalker":Person.Role switch {
                Job.Centaur=>"Centaur", Job.Archer=>army.nation==Nation.Crown?"Archer":"Dryad",
                Job.Caster=>"Archmage",_=>"Swordsman"};
        internal void ClearPath()
        {
            path.Clear();
            destination=-1;
            retry=blocked=0;
        }
        internal void CancelAction()
        {
            release=enemy=0;
            ClearPath();
        }
        internal void ResetOrders()
        {
            orders.Clear();
            CancelAction();
            hold=false;
            rest=retreatUntil=0;
        }
        internal void NewOrder(FieldAction kind,int cell,int target=0,bool append=false)
        {
            if(!append)ResetOrders();
            else hold=false;
            orders.Add(new FieldGoal{action=kind,cell=cell,target=target});
            if(orders.Count==1)reason=kind switch
            {
                FieldAction.Move=>"Moving to position", FieldAction.Attack=>"Engaging a visible foe",
                FieldAction.FallBack=>"Withdrawing",_=>"Advancing under arms"
            };
        }
    }

    // Campaign operations are suspended in a field exercise. Both armies use
    // the same person, service, issue, control group, fog and routing code.
    [Serializable]
    public sealed partial class FieldCompany
    {
        public Nation nation;
        public List<Fighter> units=new List<Fighter>();
        public List<Person> people;
        public List<Piece> kit;
        public List<ControlGroup> groups;
        public Council council;
        [NonSerialized] internal Settlement roster;
        [NonSerialized] internal bool moved;
        public Settlement Roster=>roster;
        public int Home=>roster.Map.ID(nation==Nation.Crown?48:112,80);
        public int Sign=>nation==Nation.Crown?1:-1;
        public int Survivors=>roster.Population;
        public Fighter Find(int id)=>(uint)(id-1)<units.Count?units[id-1]:null;
        public bool Sees(int cell)=>(uint)cell<roster.fog.Length && roster.fog[cell]==255;

        static readonly string[] CrownNames={"Ada","Bram","Cora","Edric","Linn","Fenn","Osric","Elsa","Ronan","Agnes","Aldwin","Rowena"};
        static readonly string[] GroveNames={"Eiran","Leth","Yara","Venn","Orla","Alder","Faye","Sylvi","Niall","Aster","Oakenheart","Maeve"};

        internal void Bind(Basin map,CombatTuning tuning,int tick,bool start)
        {
            roster=Settlement.Start(map,nation,nation==Nation.Grove,
                settings:new PlaytestSettings{campCapacity=Crossing.Size,combat=tuning});
            if(start)
            {
                people=roster.people;
                groups=roster.groups;
                council=roster.council;
                kit=roster.pieces;
                var names=nation==Nation.Crown?CrownNames:GroveNames;
                for(int i=0;i<Crossing.Size;i++)
                {
                    int id=i+1;
                    if(id>people.Count && !roster.TryAdmit(10000+id,names[i],false,out _))
                        throw new InvalidOperationException("Missing a field appointment");
                    var p=roster.Find(id);
                    var b=p.bio;
                    b.job=i==10?Job.Caster:i==11?Job.Melee:i>=5?Job.Archer:nation==Nation.Grove?Job.Centaur:Job.Melee;
                    b.name=b.names[0]=names[i];
                    b.history.Add(b.job);
                    b.service=ServiceOrigin.Hired;
                    p.standardBearer=i==11;
                    p.treewalker=i==10 && nation==Nation.Grove;
                    int x=i==11?45:i==10?45:i>=5?48:51;
                    int z=i==11?82:i==10?78:76+2*(i%5);
                    p.cell=map.ID(80+Sign*(x-80),80+Sign*(z-80));
                    p.work=Work.Ready;
                    roster.Outfit(p);
                    units.Add(new Fighter{id=id,army=this,facing=map.ID(80,80),reason="Guarding the bank"});
                }
            }
            else
            {
                roster.people=people;
                roster.groups=groups;
                roster.council=council;
                roster.pieces=kit;
            }
            roster.ticks=tick;
            foreach(var f in units)
            {
                f.army=this;
                f.stats=roster.Stats(f.Person);
                if(start){f.hp=f.stats.health;f.nerve=f.stats.morale;}
            }

            // Both sides know the surveyed ground inside the field boundary.
            // Only current sight grants knowledge of enemy presence.
            Array.Clear(roster.fog,0,roster.fog.Length);
            roster.visible.Clear();
            for(int z=Crossing.LowZ;z<=Crossing.HighZ;z++)
            for(int x=Crossing.LowX;x<=Crossing.HighX;x++)roster.fog[map.ID(x,z)]=139;
            // Existing keep at the island landmark has solid towers and stairs.
            for(int z=78;z<=82;z++)
            for(int x=78;x<=82;x++)roster.obstacles[map.ID(x,z)]=true;
            moved=true;
            Sight();
        }

        internal void Sight()
        {
            if(!moved)return;
            moved=false;
            var seen=roster.visible;
            var fog=roster.fog;
            foreach(int cell in seen)fog[cell]=139;
            seen.Clear();
            foreach(var f in units)
            {
                if(!f.Alive)continue;
                int radius=10+f.Person.bio.wisdom/24;
                int cx=roster.X(f.Cell),cz=roster.Z(f.Cell);
                for(int z=-radius;z<=radius;z++)
                for(int x=-radius;x<=radius;x++)
                {
                    if(x*x+z*z>radius*radius)continue;
                    int cell=roster.Map.ID(cx+x,cz+z);
                    if(fog[cell]!=139)continue;
                    fog[cell]=255;
                    seen.Add(cell);
                }
            }
            roster.fogRevision++;
        }
    }
}
