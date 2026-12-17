using System;
using System.Collections.Generic;
using static System.Math;

namespace Ascension.Settlers
{
    public enum AccessReport { Unchecked, Open, Blocked, Depleted }

    public sealed partial class Settlement
    {
        public int expansion;
        [NonSerialized] HashSet<int> recentResources;
        [NonSerialized] internal HashSet<int> fruitCells;

        // A deterministic Crownmere overlay leaves the shared M1A map and all
        // original landmark indices untouched. Validate the whole trio together.
        void PrepareFruit()
        {
            fruitCells=new HashSet<int>();
            if(originalTerrain)
            {
                foreach(var l in map.sites)if(l.k=="Berries")fruitCells.Add(map.Site(l));
                return;
            }
            var reached=new bool[map.cost.Length];
            var q=new Queue<int>();
            reached[HomeDoor]=true;
            q.Enqueue(HomeDoor);
            while(q.Count>0)
            {
                int a=q.Dequeue();
                void Add(int b)
                {
                    if((uint)b>=reached.Length || reached[b] || Taxicab(a,b)!=1 ||
                        map.cost[b]<=0 || Inside(map,Home,b))return;
                    reached[b]=true;
                    q.Enqueue(b);
                }
                Add(a-1);Add(a+1);Add(a-map.n);Add(a+map.n);
            }
            void Trio(int x,int z,int sign)
            {
                int a=map.ID(x,z),b=a-sign,c=a-map.n*sign;
                bool Suitable(int id)=>reached[id] && map.tiles[id]==0 && !fruitCells.Contains(id) &&
                    (!sitesByCell.TryGetValue(id,out int k)||map.sites[k].k=="Berries");
                if(!Suitable(a)||!Suitable(b)||!Suitable(c))return;
                fruitCells.Add(a);fruitCells.Add(b);fruitCells.Add(c);
            }
            foreach(var site in map.sites)
                if(site.k=="Berries")Trio(site.x,site.z,site.x<=80?1:-1);
            foreach(var pair in new[]{(36,77),(18,55),(15,102),(38,100),(45,55)})
            {
                Trio(pair.Item1,pair.Item2,1);
                Trio(160-pair.Item1,160-pair.Item2,-1);
            }
        }

        static bool ObservedResource(string type,out SiteType resource)
        {
            switch(type)
            {
                case "Berries":resource=SiteType.Berries;return true;
                case "Stone":resource=SiteType.Stone;return true;
                case "Gold":resource=SiteType.Gold;return true;
                case "Fish":resource=SiteType.Fish;return true;
                case "Deer":resource=SiteType.Deer;return true;
                default:resource=default;return false;
            }
        }

        // Tickets are faction knowledge, created on sight, never a list of
        // hidden map nodes. Each side retains the last quantity and the last
        // observed approach. Workers still verify their whole trip on dispatch.
        partial void Learned(int cell)
        {
            bool landmark=sitesByCell.TryGetValue(cell,out int index);
            if(landmark){knownSites.Add(index);knownSites.Sort();Spot(index);}
            if(map.tiles[cell]==1)ObserveResource(SiteType.Tree,cell);
            else if(fruitCells.Contains(cell))ObserveResource(SiteType.Berries,cell);
            else if(landmark && ObservedResource(map.sites[index].k,out var kind))
                ObserveResource(kind,cell);
            QueueApproaches(cell);
        }

        public int InitialYield(SiteType type,int cell) => type switch
        {
            SiteType.Tree=>originalTerrain?56+(cell*73%5)*8:rules.treeWood,
            SiteType.Berries=>originalTerrain?128:rules.bushFood, SiteType.Stone=>rules.stoneYield, SiteType.Gold=>rules.goldYield,
            _=>1
        };

        void ObserveResource(SiteType kind,int cell)
        {
            if(nodeAt.ContainsKey(cell))return;
            Enqueue(kind,cell,InitialYield(kind,cell));
            if(kind==SiteType.Berries || kind==SiteType.Gold || kind==SiteType.Stone)visualRevision++;
            WakeWorkers();
        }

        void WakeWorkers()
        {
            foreach(var p in people)
                if(p.work==Work.Waiting && (p.load>0 || p.Role is Job.Lumber or Job.Gatherer or Job.Miner or Job.Farmer))
                    p.due=clock;
        }

        void QueueApproaches(int cell)
        {
            if(nodeAt.ContainsKey(cell))recentResources.Add(cell);
            if(nodeAt.ContainsKey(cell+1))recentResources.Add(cell+1);
            if(nodeAt.ContainsKey(cell-1))recentResources.Add(cell-1);
            if(nodeAt.ContainsKey(cell+map.n))recentResources.Add(cell+map.n);
            if(nodeAt.ContainsKey(cell-map.n))recentResources.Add(cell-map.n);
        }

        void RefreshApproaches()
        {
            foreach(int i in recentResources)
            {
                var t=nodeAt[i];
                if(t.complete){t.lastAccess=AccessReport.Depleted;continue;}
                bool Link(int a)=>KnownWalkable(a) && Taxicab(i,a)==1;
                bool ok=Link(i+1)||Link(i-1)||Link(i+map.n)||Link(i-map.n);
                t.lastAccess=ok?AccessReport.Open:AccessReport.Blocked;
            }
            if(recentResources.Count>0)WakeWorkers();
            recentResources.Clear();
        }

        void RestoreResources()
        {
            recentResources=new HashSet<int>();
            PrepareFruit();
            if(expansion!=0)return;
            // Never renumber V1/V2 tickets. Register only previously observed
            // minerals and wildlife, then preserve every stored harvest amount.
            foreach(int i in knownSites)
            {
                var a=map.sites[i];
                if(ObservedResource(a.k,out var kind) && kind!=SiteType.Berries)
                    ObserveResource(kind,map.Site(a));
            }
            foreach(var item in nodeAt.Keys)recentResources.Add(item);
            RefreshApproaches();
        }

        public string ResourceDescription(int cell)
        {
            if((uint)cell>=fog.Length || fog[cell]==0 || Node(cell) is not Ticket t)return "";
            string source=t.type switch { SiteType.Tree=>"Timber",SiteType.Fish=>"Fish shoal",_=>t.type.ToString() };
            string amount=t.type is SiteType.Deer or SiteType.Fish?"Recorded only":
                t.complete?"Depleted":t.remaining+" remaining";
            string prefix=fog[cell]==255?"":"Last seen  ·  ";
            string state=t.owner>0?"  ·  "+Find(t.owner).bio.name:
                t.lastAccess==AccessReport.Blocked?"  ·  No known approach":"";
            return prefix+source+"  ·  "+amount+state;
        }
    }
}
