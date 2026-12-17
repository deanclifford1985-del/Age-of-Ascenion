using System;
using System.Collections.Generic;
using System.IO;

namespace Ascension.Settlers
{
    public sealed partial class Settlement
    {
        // Earned progress comes from durable construction receipts, including
        // removed structures. It is independent of current capacity and career XP.
        public int DistinctWorks
        {
            get
            {
                int mask=0,total=0;
                foreach(int id in projects)
                {
                    var site=jobs[id];
                    if(!site.complete || site.facility==Facility.Cottage || site.facility==Facility.Keep)continue;
                    int bit=1<<(int)site.facility;
                    if((mask&bit)!=0)continue;
                    mask|=bit;
                    total++;
                }
                return total;
            }
        }
        public int SettlementLevel=>!founded?0:!Earned(Facility.Cottage)?1:DistinctWorks<2?2:3;
        public Ticket UpgradeSite
        {
            get
            {
                for(int j=projects.Count-1;j>=0;j--)
                {
                    var t=jobs[projects[j]];
                    if(t.facility==Facility.Keep && !t.cancelled)return t;
                }
                return null;
            }
        }
        public int HomeTier=>UpgradeSite?.complete==true?2:1;
        public string HomeName=>HomeTier==2?UpgradeName:nation==Nation.Grove?"Sacred Clearing":"Encampment";
        public string UpgradeName=>nation==Nation.Grove?"Heartwood Sanctuary":"Keep";

        // Use a work position on the original perimeter. No second building
        // footprint, duplicate depot, changed road costs or closed delivery door.
        bool AtPerimeter(int i)=>i!=HomeDoor && (uint)i<fog.Length &&
            Math.Max(Math.Abs(X(Home)-X(i)),Math.Abs(Z(Home)-Z(i)))==2;

        int Workbench()
        {
            if(!KnownWalkable(HomeDoor))return -1;
            var access=stores[0].Routes(this);
            // Prefer a work face away from the unloading lane. A carrier
            // already using a path keeps priority over that position.
            int best=-1,score=int.MinValue;
            for(int z=-2;z<=2;z++)
            for(int x=-2;x<=2;x++)
            {
                int cell=Home+z*map.n+x;
                if(!AtPerimeter(cell) || !KnownWalkable(cell) || !access.Found(cell))continue;
                bool taken=false;
                foreach(int id in projects)
                    if(!jobs[id].cancelled && jobs[id].access==cell){taken=true;break;}
                foreach(var p in people)
                    if(!p.bio.dead && (p.Enrolled && p.destination==cell ||
                        p.ticket>=0 && jobs[p.ticket].access==cell)){taken=true;break;}
                if(taken)continue;
                int value=Taxicab(HomeDoor,cell)*10;
                foreach(var p in people)
                {
                    if(p.bio.dead)continue;
                    if(p.cell==cell || p.Next==cell || p.route.IndexOf(cell,p.cursor)>=0)value-=100;
                }
                if(value>score){best=cell;score=value;}
            }
            return best;
        }

        public string UpgradeLock
        {
            get
            {
                if(!founded || wagon || !stores[0].active)return "Found the campsite first";
                var t=UpgradeSite;
                if(t!=null)return t.complete?UpgradeName+" complete":"Upgrade in progress";
                if(SettlementLevel<3)return "Reach settlement level 3";
                if(!HasBuilder)return "Assign a Builder first";
                int remaining=Price(Facility.Keep)-wood;
                if(remaining>0)return "Needs "+remaining+" more wood";
                return Workbench()<0?"Clear a route to the camp perimeter":"";
            }
        }

        public bool StartUpgrade()
        {
            if(UpgradeLock!="")return false;
            int access=Workbench();
            if(access<0)return false;
            var site=Enqueue(SiteType.Project,Home,0);
            site.facility=Facility.Keep;
            site.access=access;
            site.contributions=new List<Labour>();
            if(!Fund(site)){jobs.RemoveAt(site.id);return false;}
            projects.Add(site.id);
            WakeBuilders();
            visualRevision++;
            return true;
        }

        void CheckUpgrade()
        {
            bool live=false;
            foreach(int id in projects)
            {
                var t=jobs[id];
                if(t.facility!=Facility.Keep)continue;
                if(!founded || SettlementLevel!=3 || live || t.clearing || t.cell!=Home || !AtPerimeter(t.access) ||
                    (t.cancelled ? t.complete || t.paid!=0 : t.paid!=Price(Facility.Keep)) ||
                    t.Open && !KnownWalkable(t.access))throw new InvalidDataException("Inconsistent settlement upgrade");
                live=!t.cancelled;
            }
        }
    }
}
