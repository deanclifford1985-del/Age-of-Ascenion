using System;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Settlement
    {
        public int Price(Facility type) => type switch
        {
            Facility.LumberShed=>ShedCost, Facility.Granary=>rules.granaryWood,
            Facility.Excavation=>rules.excavationWood, Facility.Farm=>rules.farmWood,
            Facility.Cottage=>rules.cottageWood, Facility.TrainingGrounds=>rules.groundsWood,
            Facility.ArcheryRange=>rules.rangeWood,Facility.Watchtower=>rules.growth.towerWood,
            Facility.Keep=>rules.growth.keepWood,
            Facility.Blacksmith=>rules.forge.blacksmithWood, Facility.Fletcher=>rules.forge.fletcherWood,
            Facility.Armorsmith=>rules.forge.armorsmithWood, Facility.Armory=>rules.forge.armoryWood,
            Facility.SiegeWorkshop=>0,
            _=>throw new ArgumentOutOfRangeException(nameof(type))
        };

        public int Built(Facility type)
        {
            int n=0;
            foreach(int id in projects)
            {
                var t=jobs[id];
                if(t.facility==type && t.complete && !t.cancelled)n++;
            }
            return n;
        }

        public bool HasBuilder=>people.Exists(p=>!p.bio.dead && !p.bio.commanding && p.Role==Job.Builder && !p.Enrolled);
        public string DisplayName(Facility type)=>nation==Nation.Grove && type==Facility.Watchtower?"Sentinel Tree":
            type==Facility.Keep?UpgradeName:TradeHall(type,nation);

        // Completed receipts survive demolition and reload. Multiple copies
        // (including a rebuild) are one milestone per type, never one per site.
        public bool Earned(Facility type)
        {
            foreach(int id in projects)
                if(jobs[id].complete && jobs[id].facility==type)return true;
            return false;
        }

        public string Locked(Facility type)
        {
            if(!founded)return "Found the campsite first";
            if(type==Facility.Keep)return "Upgrade at the camp";
            if(type==Facility.SiegeWorkshop)return "Siege production is planned";
            if((uint)type>(uint)Facility.Armory)return "Unknown building";
            if(type==Facility.Watchtower && !HasBuilder)return "Assign a Builder first";
            if(type!=Facility.TrainingGrounds && type!=Facility.ArcheryRange)return "";
            int cottages=(type==Facility.TrainingGrounds?rules.cottagesForGrounds:rules.cottagesForRange)-Built(Facility.Cottage);
            int sheds=type==Facility.ArcheryRange?rules.shedsForRange-Built(Facility.LumberShed):0;
            string a=cottages<=0?"":cottages==1?"Cottage":cottages+" Cottages";
            string b=sheds<=0?"":sheds==1?"Lumber Shed":sheds+" Lumber Sheds";
            return a=="" && b==""?"":"Needs "+a+(a!="" && b!=""?" + ":"")+b;
        }

        public string Purpose(Facility type)=> type switch
        {
            Facility.LumberShed=>"Stores wood near a forest",
            Facility.Granary=>"Stores gathered, farmed, hunted and fished food",
            Facility.Excavation=>"Stores stone and gold",
            Facility.Farm=>"Harvester  ·  Soil "+rules.farmFertility+"+",
            Facility.Cottage=>"Room for "+rules.cottageCapacity+" residents",
            Facility.TrainingGrounds=>"Trains melee soldiers",
            Facility.ArcheryRange=>"Trains archers",
            Facility.Blacksmith=>"Refines metal and forges swords",
            Facility.Fletcher=>"Makes bows for ranged soldiers",
            Facility.Armorsmith=>"Makes armor and helmets",
            Facility.Armory=>"Stores and issues improved equipment",
            Facility.SiegeWorkshop=>"Reserved for future siege production",
            Facility.Keep=>"Settlement hub  ·  All deliveries welcome",
            Facility.Watchtower=>"Watches up to "+rules.growth.towerSight+" tiles  ·  Terrain blocks sight",
            _=>""
        };

        public string Progress(Ticket t)
        {
            if(t.cancelled)return "Removed";
            if(t.complete)return t.facility==Facility.Farm?FieldReport(Field(t)):Purpose(t.facility);
            if(t.clearing)return ClearingStatus(t);
            if(t.paid==0 && Price(t.facility)>wood)return "Needs "+(Price(t.facility)-wood)+" more wood";
            string who=t.owner>0?Find(t.owner).bio.name:"Waiting for Builder";
            return who+"  ·  "+t.progress*100/BuildUnits+"%";
        }

        // Preview known deposits from the proposed doorway without changing fog,
        // overwriting a worker's path, or treating the building footprint as a road.
        [NonSerialized] KnownPaths preview;
        public string DepositSurvey(int center)
        {
            if((uint)center>=fog.Length || fog[center]==0 || !KnownWalkable(Door(center)))return "Needs a known entrance";
            preview??=new KnownPaths(map.n);
            preview.Search(this,Door(center),true,excludePlot:center);
            int rock=int.MaxValue,ore=int.MaxValue;
            bool any=false;
            foreach(var t in jobs)
            {
                if(!Matches(t.type,Mining.Auto) || !t.Open)continue;
                any=true;
                int closest=int.MaxValue;
                void Test(int i)
                {
                    if(preview.Found(i) && Taxicab(t.cell,i)==1)closest=Min(closest,preview.Cost(i));
                }
                Test(t.cell-1);Test(t.cell+1);Test(t.cell-map.n);Test(t.cell+map.n);
                if(t.type==SiteType.Stone)rock=Min(rock,closest);else ore=Min(ore,closest);
            }
            if(!any)return "Scout for deposits";
            if(rock==int.MaxValue && ore==int.MaxValue)return "No known deposit route";
            string Path(int value)=>value==int.MaxValue?"—":"~"+(value+12)/24+" s";
            return "Stone "+Path(rock)+"   Gold "+Path(ore);
        }

        static bool Depot(Facility type)=>type is Facility.LumberShed or Facility.Granary or Facility.Excavation;
        void OpenFacility(Ticket t)
        {
            if(Workshop(t.facility) || t.facility==Facility.Armory)
            {
                WakeArtisans();
                if(t.facility==Facility.Armory)IssueAvailable();
            }
            if(t.facility==Facility.Keep)stores[0].promoted=UpgradeName;
            else if(Depot(t.facility))
                stores.Add(new Store{id=t.id+1,cell=t.cell,door=t.access,facility=t.facility});
            else if(t.facility==Facility.Farm)
            {
                var crop=Enqueue(SiteType.Crop,t.cell,0);
                crop.access=t.access;
                crop.farm=t.id+1;
                t.farm=crop.id+1;
            }
        }

        void CloseFacility(Ticket t)
        {
            if(Depot(t.facility))stores.Find(d=>d.id==t.id+1).active=false;
            if(t.facility==Facility.Farm)
            {
                var field=Field(t);
                field.cancelled=true;
                if(field.owner!=0)Wait(Find(field.owner),"Farm removed",.1f);
            }
            CloseDrillYard(t);
        }

        partial void CloseDrillYard(Ticket t);
    }
}
