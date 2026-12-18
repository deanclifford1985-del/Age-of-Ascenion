using System;
using System.Collections.Generic;
using static System.Math;

namespace Ascension.Settlers
{
    [Serializable]
    public sealed partial class Crossing
    {
        public const int Size=12,LowX=32,HighX=128,LowZ=54,HighZ=106;
        public FieldCompany crown,grove;
        public Nation player;
        public int ticks;
        public CombatTuning tuning;
        [NonSerialized] internal Basin map;
        [NonSerialized] bool[] connected;
        [NonSerialized] HashSet<int> occupied;
        [NonSerialized] HashSet<int> avoided;
        public int Center=>map.ID(80,80);
        public FieldCompany Side(Nation n)=>n==Nation.Crown?crown:grove;
        public FieldCompany Rival(FieldCompany side)=>side==crown?grove:crown;
        public FieldCompany Own=>Side(player);
        public FieldCompany Opponent=>Rival(Own);
        public Fighter AtKey(int key)=>key<=Size?crown.Find(key):grove.Find(key-Size);
        public int Distance2(int a,int b)
        {
            int dx=a%map.n-b%map.n,dz=a/map.n-b/map.n;
            return dx*dx+dz*dz;
        }
        public bool OnField(int cell)=>(uint)cell<connected.Length && crown.Roster.fog[cell]>0;
        public bool CanStand(int cell)=>(uint)cell<connected.Length && connected[cell];

        public static Crossing Begin(Basin map,Nation player=Nation.Crown,CombatTuning tuning=null)
        {
            var b=new Crossing { player=player,tuning=(tuning??new CombatTuning()).CheckedCopy(),
                crown=new FieldCompany{nation=Nation.Crown},grove=new FieldCompany{nation=Nation.Grove} };
            b.BindField(map,true);
            b.ReadyOfficers();
            return b;
        }

        partial void ReadyOfficers();

        void BindField(Basin world,bool start)
        {
            if(world==null || world.seed!=12 || world.n!=161)throw new ArgumentException("Crownmere Crossing requires the Crownmere basin");
            map=world;
            occupied=new HashSet<int>();
            avoided=new HashSet<int>();
            crown.Bind(map,tuning,ticks,start);
            grove.Bind(map,tuning,ticks,start);
            var r=crown.Roster;
            connected=new bool[map.cost.Length];
            r.paths.Search(r,crown.Home);
            foreach(int cell in r.paths.reached)connected[cell]=true;
            Populate();
        }

        internal void Populate()
        {
            occupied.Clear();
            Register(crown);
            Register(grove);
            void Register(FieldCompany side)
            {
                foreach(var f in side.units)if(f.Alive)
                {
                    if(!CanStand(f.Cell) || !occupied.Add(f.Cell) ||
                       f.next>=0 && (!CanStand(f.next) || !occupied.Add(f.next)))
                        throw new InvalidOperationException("Occupied field cell");
                }
            }
        }

        public Fighter SeenBy(FieldCompany a,int key)
        {
            var t=AtKey(key);
            return t!=null && t.Alive && t.Army!=a && a.Sees(t.Cell)?t:null;
        }

        // Use the nearest reachable point in the public survey. Ignore the
        // opposing army here. The shape of a preview must not reveal it.
        public int Nearby(int cell,HashSet<int> taken=null)
        {
            if(CanStand(cell) && (taken==null || !taken.Contains(cell)))return cell;
            if((uint)cell>=connected.Length)return -1;
            int x=cell%map.n,z=cell/map.n;
            for(int r=1;r<=map.n;r++)
            {
                int best=-1,min=int.MaxValue;
                for(int j=Max(LowZ,z-r);j<=Min(HighZ,z+r);j++)
                for(int i=Max(LowX,x-r);i<=Min(HighX,x+r);i++)
                {
                    if(Abs(j-z)!=r && Abs(i-x)!=r)continue;
                    int k=map.ID(i,j);
                    if(!connected[k] || taken!=null && taken.Contains(k))continue;
                    int d=Distance2(k,cell);
                    if(d<min){best=k;min=d;}
                }
                if(best>=0)return best;
            }
            return -1;
        }

        // Across the river, shield ranks precede archers. Within a rank the
        // sorted lateral positions minimise crossings. IDs break every tie.
        public List<Fighter> Force(FieldCompany side,IEnumerable<int> ids)
        {
            var line=new List<Fighter>();
            foreach(int id in ids)
            {
                var f=side.Find(id);
                if(f!=null && f.Alive && !line.Contains(f))line.Add(f);
            }
            line.Sort((a,b)=>{
                int order=(a.stats.missile>0).CompareTo(b.stats.missile>0);
                if(order!=0)return order;
                order=(a.Cell/map.n).CompareTo(b.Cell/map.n);
                return order!=0?order:a.id.CompareTo(b.id);
            });
            return line;
        }

        public int Slot(FieldCompany side,int center,int index,int count,HashSet<int> taken,int spacing=2)
        {
            int width=Min(5,count),row=index/width;
            int length=Min(width,count-row*width);
            int x=center%map.n+side.Sign*((count-1)/width-2*row);
            int z=center/map.n+((index%width)*2-length+1)*spacing/2;
            int k=Nearby(map.ID(x,z),taken);
            taken.Add(k);
            return k;
        }

        partial void Detach(Fighter f);
        public int Direct(FieldCompany a,IEnumerable<int> ids,FieldAction action,int cell,int target=0,bool append=false)
        {
            if(Finished || !OnField(cell) || (uint)action>(uint)FieldAction.FallBack)return 0;
            if(action==FieldAction.Attack)
            {
                var foe=SeenBy(a,target);
                if(foe==null)return 0;
                cell=foe.Cell;
            }
            else target=0;
            var line=Force(a,ids);
            if(append)line.RemoveAll(f=>f.orders.Count>=Settlement.QueueLimit);
            var taken=new HashSet<int>();
            int center=target==0 && Distance2(cell,Center)<=4?map.ID(80-4*a.Sign,80):Nearby(cell);
            for(int i=0;i<line.Count;i++)
            {
                var f=line[i];
                Detach(f);
                int slot=target>0?cell:Slot(a,center,i,line.Count,taken);
                f.NewOrder(action,slot,target,append);
            }
            return line.Count;
        }

        public void Stop(FieldCompany a,IEnumerable<int> ids,bool hold)
        {
            if(Finished)return;
            foreach(var f in Force(a,ids))
            {
                Detach(f);
                f.ResetOrders();
                f.hold=hold;
                f.rest=ticks+10;
                f.reason=hold?"Holding ground":"Stopped";
            }
        }

        public void Preview(FieldCompany side,int from,int cell,List<int> result)
        {
            result.Clear();
            if(!CanStand(from) || !OnField(cell))return;
            var g=side.Roster;
            int anchor=Nearby(cell);
            g.paths.Search(g,from,toward:anchor);
            if(g.paths.Found(anchor))g.paths.CopyRoute(anchor,result);
        }

        void AdvanceSteps(FieldCompany a)
        {
            foreach(var f in a.units)
            {
                if(!f.Alive || f.next<0)continue;
                f.travel+=f.stats.speed;
                if(f.travel<100*a.Roster.MoveCost(f.next))continue;
                occupied.Remove(f.Cell);
                f.Person.cell=f.next;
                a.moved=true;
                f.next=-1;
                f.travel=0;
            }
            a.Sight();
        }

        // Reserve both ends of an edge until the arrival tick. Replan
        // against known bodies after a short wait. If a bridge queue seals
        // every lane, advance to the best reachable point and retry there.
        void Approach(Fighter f,int goal)
        {
            if(goal<0 || goal==f.Cell || ticks<f.retry)return;
            var a=f.Army;
            var g=a.Roster;
            if(f.destination!=goal || f.path.Count==0 || f.blocked>=4)
            {
                var paths=g.paths;
                bool detour=f.blocked>=4;
                if(detour)
                {
                    avoided.Clear();
                    Include(a,true);
                    Include(Rival(a),false);
                    void Include(FieldCompany side,bool own)
                    {
                        foreach(var u in side.units)
                        {
                            if(!u.Alive || u==f || !own && !a.Sees(u.Cell))continue;
                            avoided.Add(u.Cell);
                            if(u.next>=0 && (own || a.Sees(u.next)))avoided.Add(u.next);
                        }
                    }
                }
                int aim=goal;
                if(detour && avoided.Contains(aim))aim=Nearby(aim,avoided);
                paths.Search(g,f.Cell,toward:aim,closed:detour?avoided:null);
                if(!paths.Found(aim))
                {
                    int score=Distance2(f.Cell,goal);
                    aim=f.Cell;
                    foreach(int c in paths.reached)
                    {
                        int value=Distance2(c,goal);
                        if(value<score){score=value;aim=c;}
                    }
                }
                paths.CopyRoute(aim,f.path);
                f.destination=goal;
                if(f.path.Count==0)
                {
                    f.retry=ticks+4+f.id%3;
                    f.reason="Waiting for a lane";
                    return;
                }
            }
            int next=f.path[0];
            if(!occupied.Add(next))
            {
                f.blocked++;
                f.reason="Yielding a lane";
                return;
            }
            f.next=f.facing=next;
            f.path.RemoveAt(0);
            f.travel=f.blocked=0;
        }
    }
}
