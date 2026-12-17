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
            _=>type.ToString()
        };

        public static bool Matches(SiteType type,Mining priority) =>
            type==SiteType.Stone && priority!=Mining.Gold ||
            type==SiteType.Gold && priority!=Mining.Stone;

        static Goods Product(Ticket t)=>t.type switch
        {
            SiteType.Tree=>Goods.Wood, SiteType.Stone=>Goods.Stone, SiteType.Gold=>Goods.Gold,
            SiteType.Berries or SiteType.Crop=>Goods.Food,
            _=>throw new InvalidOperationException("No harvest for "+t.type)
        };

        static int Batch(Person p,Ticket t)=>Min(t.remaining,Product(t)==Goods.Food?6+p.bio.wisdom/25:p.Capacity);

        public bool Prefer(int id,Mining priority)
        {
            var p=Find(id);
            if(p==null || p.Role!=Job.Miner || p.bio.dead || p.bio.commanding || p.Enrolled ||
               (uint)priority>(uint)Mining.Gold || p.priority==priority)return false;
            p.priority=priority;
            // A preference can change the next pickup. Never unseal an existing load.
            if(p.load==0 && (p.ticket<0 || !Matches(jobs[p.ticket].type,priority)))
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
            return hasFarm?"All fields in use":"Needs a completed Farm";
        }

        void AdvanceCrops()
        {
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

        void PlanFarmer(Person p)
        {
            Ticket chosen=null;
            float best=float.MaxValue;
            int total=0,inUse=0,growing=0,earliest=int.MaxValue;
            paths.Search(this,p.cell);
            foreach(int id in projects)
            {
                var farm=jobs[id];
                if(farm.facility!=Facility.Farm || farm.cancelled || !farm.complete)continue;
                var field=jobs[farm.farm-1];
                total++;
                if(field.owner!=0){inUse++;continue;}
                if(field.ripeTick>ticks){growing++;earliest=Min(earliest,field.ripeTick);continue;}
                if(!paths.Found(farm.access))continue;
                if(Nearest(farm.access,Goods.Food,out int haul,p)==null)continue;
                float certainty=p.bio.intelligence*.01f;
                float distance=certainty*(paths.Cost(farm.access)+haul)+(1-certainty)*Taxicab(p.cell,farm.access)*11;
                if(field.ripeTick==0)distance+=rules.growingSeconds*p.Speed;
                if(distance>=best)continue;
                best=distance;
                chosen=field;
            }
            if(chosen==null || !Reserve(p,chosen,chosen.access))
            {
                if(!ClearEntrance(p))Wait(p,total==0?"Needs a completed Farm":inUse==total?"All fields in use":
                    growing+inUse==total?"Growing  ·  "+((earliest-ticks+9)/10)+"s":"Field or store inaccessible");
                return;
            }
            p.workNeeded=chosen.ripeTick==0?rules.plantingSeconds/(1+p.Skill*.008f):
                p.WorkSeconds(Goods.Food,Batch(p,chosen));
            Travel(p,Work.Approach,chosen.access,paths);
        }

        // The crop is not inventory. A completed planting starts the growth timer.
        // Another Farmer can bring in the harvest if the planter changed jobs.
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
