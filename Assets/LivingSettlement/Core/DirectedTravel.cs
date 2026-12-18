using System;
using System.Collections.Generic;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Settlement
    {
        // Temporary path masks are rebuilt from the simulation. They carry no
        // player knowledge across commands and do not affect save determinism.
        [NonSerialized] HashSet<int> hardStops, reservedEnds;
        [NonSerialized] KnownPaths walking;

        void LaneMap(Person p,bool bypass)
        {
            (hardStops??=new HashSet<int>()).Clear();
            (reservedEnds??=new HashSet<int>()).Clear();
            foreach(var q in people)
            {
                if(q==p || q.bio.dead || fog[q.cell]==0)continue;
                if(q.Next<0 || bypass && Taxicab(p.cell,q.cell)<3)hardStops.Add(q.cell);
                if(q.destination>=0 && q.Next>=0)reservedEnds.Add(q.destination);
                if(q.Current is {Travel:true} o)reservedEnds.Add(o.slot);
                if(q.ticket>=0)reservedEnds.Add(jobs[q.ticket].access);
            }
            foreach(var store in stores)if(store.active)reservedEnds.Add(store.door);
            hardStops.Remove(p.cell);
        }

        bool BordersFog(int i)
        {
            int n=map.n;
            return (i%n>0 && fog[i-1]==0) || (i%n<n-1 && fog[i+1]==0) ||
                (i>=n && fog[i-n]==0) || (i<fog.Length-n && fog[i+n]==0);
        }

        // Find the exact cell where possible, expanding only visible or
        // remembered ground. Stop at a frontier, see, then extend the path.
        void PlotCourse(Person p,Instruction o,bool bypass=false)
        {
            walking??=new KnownPaths(map.n);
            LaneMap(p,bypass);
            int aim=o.slot;
            bool unseen=fog[aim]==0, precise=KnownWalkable(aim) &&
                !reservedEnds.Contains(aim) && !hardStops.Contains(aim);
            walking.Search(this,p.cell,toward:precise?aim:-1,closed:hardStops);
            int end=walking.Found(aim) && precise ? aim : -1;
            o.frontier=false;
            if(end<0)
            {
                int near=-1,edge=-1,least=int.MaxValue,fringe=int.MaxValue;
                foreach(int i in walking.reached)
                {
                    if(reservedEnds.Contains(i))continue;
                    int score=Taxicab(i,aim)*10000+walking.Cost(i);
                    if(score<least) { near=i;least=score; }
                    if(unseen && i!=p.cell && score<fringe && BordersFog(i))
                    { edge=i;fringe=score; }
                }
                o.frontier=edge>=0 && (o.lastReveal!=discovered || o.attempts<3);
                end=o.frontier?edge:near;
            }
            if(o.lastReveal==discovered)o.attempts++;
            else o.attempts=0;
            o.lastReveal=discovered;
            if(end<0 || end==p.cell)
            {
                if(bypass && o.attempts<4)
                {
                    p.nextDetour=ticks+4;
                    return;
                }
                FinishInstruction(p,end==aim?"Destination reached":"Nearest accessible ground");
                return;
            }
            p.stalledAt=0;
            p.reason=o.frontier?"Advancing to the edge of known ground":
                end!=aim?"Closest free ground to "+Tile(aim):o.kind==InstructionKind.Home?"Returning to camp":"Move order";
            Travel(p,Work.Moving,end,walking);
        }

        bool YieldInFormation(Person p,int target)
        {
            foreach(var q in people)
            {
                if(q==p || q.bio.dead)continue;
                // One entrant per tile. A unit already crossing the edge has
                // priority, then the stable person ID resolves simultaneous ties.
                if(q.cell!=target && (q.Next!=target || q.fraction<p.fraction ||
                    q.fraction==p.fraction && q.Id>p.Id))continue;
                p.blocked="Making room for "+q.Name;
                if(++p.stalledAt<4 || p.nextDetour>ticks)return true;
                p.nextDetour=ticks+6+p.Id%3;
                PlotCourse(p,p.Current,true);
                return true;
            }
            return false;
        }

        // Assign a square of distinct destinations centered on the click.
        // Match each slot to its closest remaining unit to reduce crossing.
        public int MoveGroup(IReadOnlyList<int> ids,int cell,bool append=false,bool home=false)
        {
            if((uint)cell>=fog.Length)return 0;
            var members=new List<Person>();
            foreach(int id in ids)
            {
                var p=Find(id);
                if(Available(p) && !members.Contains(p))members.Add(p);
            }
            int count=members.Count, accepted=0;
            if(count==0)return 0;
            int width=(int)Ceiling(Sqrt(count)),height=(count+width-1)/width;
            int dx=0,dz=0;
            foreach(var p in members){dx+=X(cell)-X(p.cell);dz+=Z(cell)-Z(p.cell);}
            bool sideways=Abs(dx)>Abs(dz);
            int forward=(sideways?dx:dz)<0?-1:1;
            var used=new HashSet<int>();
            for(int i=0;i<count;i++)
            {
                int row=i/width, length=Min(width,count-row*width);
                int side=2*(i%width)-(length-1), depth=(height-1-2*row)*forward;
                int x=Max(0,Min(map.n-1,X(cell)+(sideways?depth:side)));
                int z=Max(0,Min(map.n-1,Z(cell)+(sideways?side:depth)));
                int aim=map.ID(x,z);
                if(count>1)aim=FreeSlot(aim,used);
                used.Add(aim);
                int closest=0,cost=int.MaxValue;
                for(int j=0;j<members.Count;j++)
                {
                    var q=members[j];
                    int from=append && q.Current!=null?q.instructions[q.instructions.Count-1].slot:q.cell;
                    int d=Taxicab(from,aim);
                    if(d<cost || d==cost && q.Id<members[closest].Id){closest=j;cost=d;}
                }
                var chosen=members[closest];
                members.RemoveAt(closest);
                if(Send(chosen,new Instruction{kind=home?InstructionKind.Home:InstructionKind.Move,
                    slot=aim,target=cell},append))accepted++;
            }
            return accepted;
        }

        int FreeSlot(int aim,HashSet<int> used)
        {
            for(int r=0;r<map.n;r++)
            for(int dz=-r;dz<=r;dz++)
            for(int dx=-r;dx<=r;dx++)
            {
                if(Max(Abs(dx),Abs(dz))!=r)continue;
                int x=X(aim)+dx,z=Z(aim)+dz;
                if((uint)x>=map.n || (uint)z>=map.n)continue;
                int i=map.ID(x,z);
                if(!used.Contains(i) && (fog[i]==0 || KnownWalkable(i)))return i;
            }
            return aim;
        }
    }
}
