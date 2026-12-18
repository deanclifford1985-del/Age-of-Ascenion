using System;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Settlement
    {
        public static string BuildingName(Facility type)=>type switch
        {
            Facility.LumberShed=>"Lumber Shed",
            Facility.Excavation=>"Excavation Site",
            Facility.TrainingGrounds=>"Training Grounds",
            Facility.ArcheryRange=>"Archery Range",
            Facility.SiegeWorkshop=>"Siege Workshop",
            _=>type.ToString()
        };

        public static bool Matches(SiteType type,Mining priority) =>
            type==SiteType.Stone && priority!=Mining.Gold ||
            type==SiteType.Gold && priority!=Mining.Stone;

        static Goods Product(Ticket t)=>t.type switch
        {
            SiteType.Tree=>Goods.Wood, SiteType.Stone=>Goods.Stone, SiteType.Gold=>Goods.Gold,
            SiteType.Berries or SiteType.Crop or SiteType.Deer or SiteType.Fish=>Goods.Food,
            _=>throw new InvalidOperationException("No harvest for "+t.type)
        };

        int Batch(Person p,Ticket t)=>Min(t.remaining,CapacityFor(p,Product(t)));

        public bool Prefer(int id,Mining priority)
        {
            var p=Find(id);
            if(p==null || p.Role!=Job.Miner || p.bio.dead || p.bio.commanding || p.Enrolled ||
               (uint)priority>(uint)Mining.Gold || p.priority==priority && !p.suggestedMineral)return false;
            p.suggestedMineral=false;
            p.firstTask=0;
            p.priority=priority;
            // A preference can change the next pickup. Never unseal an existing load.
            if(p.control==Autonomy.Autonomous && p.load==0 && (p.ticket<0 || !Matches(jobs[p.ticket].type,priority)))
            {
                ReleaseWork(p);
                p.work=Work.Planning;
                ResumeDuty(p);
            }
            return true;
        }

        public Ticket Field(Ticket farm)=>farm.facility==Facility.Farm && farm.complete ?
            jobs[farm.farm-1]:null;

        public string FieldReport(Ticket t) => t.ripeTick==0 ? t.owner==0?"Needs planting":"Planting":
            t.ripeTick>ticks?"Growing  ·  "+((t.ripeTick-ticks+9)/10)+"s":
            "Harvest ready  ·  "+t.remaining+" food";

        string FieldWait()
        {
            Ticket next=null;
            bool hasFarm=false;
            foreach(int id in projects)
            {
                var farm=jobs[id];
                if(farm.cancelled || Field(farm) is not Ticket crop)continue;
                hasFarm=true;
                if(crop.owner!=0)continue;
                if(crop.ripeTick==0)return "Checking fields";
                if(crop.ripeTick<=ticks)return "Harvest ready";
                if(next==null || crop.ripeTick<next.ripeTick)next=crop;
            }
            if(next!=null)return FieldReport(next);
            return hasFarm?"All fields in use":"No completed Farm";
        }

        void AdvanceCrops()
        {
            if(nextHerdTick>0 && nextHerdTick<=ticks)
            {
                nextHerdTick=0;
                foreach(var t in jobs)if(t.availableTick>ticks && (nextHerdTick==0 || t.availableTick<nextHerdTick))nextHerdTick=t.availableTick;
                visualRevision++;
                WakeWorkers();
            }
            foreach(int id in projects)
            {
                var farm=jobs[id];
                if(farm.facility!=Facility.Farm || !farm.complete || farm.cancelled)continue;
                int field=farm.farm-1;
                if(field>=0 && jobs[field].ripeTick==ticks)
                {
                    visualRevision++;
                    WakeWorkers();
                }
            }
        }

        // The crop is not inventory. A completed planting starts the growth timer.
        // Another Harvester can bring in the harvest if the planter changed jobs.
        void WorkField(Person p,Ticket t)
        {
            if(t.ripeTick==0)
            {
                t.ripeTick=ticks+rules.growingSeconds*10;
                t.remaining=rules.cropFood;
                visualRevision++;
                ReleaseWork(p);
                p.work=Work.Planning;
                p.due=clock;
                return;
            }
            if(t.ripeTick>ticks){Wait(p,"Still growing");return;}
            int load=Batch(p,t);
            t.remaining-=load;
            if(t.remaining==0)t.ripeTick=0;
            visualRevision++;
            Seal(p,Goods.Food,load);
        }
    }
}
