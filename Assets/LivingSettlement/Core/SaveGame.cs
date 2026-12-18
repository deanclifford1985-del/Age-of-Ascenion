using System;
using System.Collections.Generic;
using System.IO;
#if UNITY_5_3_OR_NEWER
using UnityEngine;
#else
using System.Text.Json;
using System.Text.Json.Serialization;
#endif

namespace Ascension.Settlers
{
    public sealed partial class Settlement
    {
        internal static string WriteJson<T>(T value)
        {
#if UNITY_5_3_OR_NEWER
            return JsonUtility.ToJson(value);
#else
            return JsonSerializer.Serialize(value, new JsonSerializerOptions { IncludeFields = true, IgnoreReadOnlyProperties = true });
#endif
        }

#if !UNITY_5_3_OR_NEWER
        // JsonUtility writes byte arrays as integers. The command-line
        // checker also reads its own historical base64 fixtures.
        sealed class SavedBytes : JsonConverter<byte[]>
        {
            public override byte[] Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)
            {
                if(reader.TokenType==JsonTokenType.String)return reader.GetBytesFromBase64();
                if(reader.TokenType!=JsonTokenType.StartArray)throw new JsonException("Expected saved bytes");
                var data=new List<byte>();
                while(reader.Read())
                {
                    if(reader.TokenType==JsonTokenType.EndArray)return data.ToArray();
                    data.Add(reader.GetByte());
                }
                throw new JsonException("Truncated saved array");
            }

            public override void Write(Utf8JsonWriter writer,byte[] value,JsonSerializerOptions options)
                =>writer.WriteBase64StringValue(value);
        }
        static readonly JsonSerializerOptions ReadOptions=new JsonSerializerOptions
        {
            IncludeFields=true,Converters={new SavedBytes()}
        };
#endif

        internal static T ReadJson<T>(string json)
        {
#if UNITY_5_3_OR_NEWER
            return JsonUtility.FromJson<T>(json);
#else
            return JsonSerializer.Deserialize<T>(json,ReadOptions);
#endif
        }

        // Preserve the expanded V1 snapshot for reloads and exact comparisons.
        public string Snapshot() => WriteJson(this);

        public static Settlement Restore(Basin world, string json)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new InvalidDataException("Empty settlement file");
            var s = ReadJson<Settlement>(json);
            if (s!=null && s.version>=2 && s.version<=DiskVersion) s = Expand(world, ReadJson<DiskSave>(json));
            if (s == null || s.version != Version || s.founded == s.wagon || s.seed != world.seed
                || s.stores == null || s.stores.Count == 0 || s.stores[0].cell != world.StartCell(s.east))
                throw new InvalidDataException("This save is not a matching Crownmere settlement");
            s.RestoreSettings();
            s.MigrateRoster();
            s.RestoreControls();
            s.RestoreMinds();
            s.MigrateFood();
            if(s.equipmentSchema==0 && s.careerSchema==1)
                foreach(var p in s.people)p.bio.ExtendTrades();
            s.MigratePractice();
            s.Bind(world);
            s.EnrolLegacyHouseholds();
            s.MigrateService();
            s.MigrateRecruitment();
            s.RestoreEquipment();
            s.Validate();
            return s;
        }

        // The replacement is committed only after serialization. Loading builds
        // and checks a separate simulation before the live game changes hands.
        public void Save(string file)
        {
            Validate();
            StoreFile(file,DiskSnapshot());
        }

        internal static void StoreFile(string file,string snapshot)
        {
            string path = Path.GetFullPath(file);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temp = path + ".writing";
            File.WriteAllText(temp, snapshot);
            if (File.Exists(path)) File.Replace(temp, path, path + ".bak");
            else File.Move(temp, path);
        }

        public static Settlement Load(Basin world, string file) => Restore(world, File.ReadAllText(file));

        static void Require(bool ok,string item)
        {
            if (!ok) throw new InvalidDataException("Inconsistent settlement " + item);
        }

        internal void Validate()
        {
            CheckEquipment();
            Require(mindSchema==1,"decision schema");
            Require(commandSchema==1 && groups!=null && groups.Count<=9,"control groups");
            var numbers=new HashSet<int>();
            foreach(var g in groups)
            {
                Require(g!=null && g.number>=1 && g.number<=9 && numbers.Add(g.number) &&
                    g.members!=null && g.members.Count>0,"control group");
                var members=new HashSet<int>();
                foreach(int id in g.members)Require(Find(id)!=null && members.Add(id),"control group member");
            }

            Require(ticks >= 0 && people.Count >= Names.Length && stores[0].Camp && HomeDoor == Home - 2 * map.n, "founders");
            Require(serviceSchema==1 && careerSchema==1 && foodSchema==1 && rosterVersion == RosterSchema && nextPersonId > Names.Length &&
                nextPersonId == people.Count + 1 && refugees==0 &&
                (!wagon || people.Count == Names.Length && refugees == 0), "resident ledger");
            Require(!suppliesPending || wagon && openingSupply==0 && food==0,"opening supply");
            Require(founded != wagon && (wagon
                ? nation == Nation.Crown && deploymentTicks >= 0 && deploymentTicks <= DeployDuration &&
                    stores.Count == 1 && !stores[0].active && !jobs.Exists(t => t.type == SiteType.Project || t.owner != 0 || t.complete) && projects.Count == 0 &&
                    choices.Count == 0 && KnownWalkable(HomeDoor)
                : deploymentTicks == 0), "founding state");
            Require(graduated>=0 && (long)graduated*Tuition<=int.MaxValue,"training receipts");
            int rocks=0, bullion=0;
            var stations=new HashSet<int>();
            int timber = 0, berries = 0, paid = 0, held = 0, visibleCount = 0;
            paid=graduated*Tuition;
            var ids = new HashSet<int>();
            var admissions = new HashSet<int>();
            foreach (byte reveal in fog)
            {
                Require(reveal == 0 || reveal == 139 || reveal == 255, "fog");
                if (reveal > 0) visibleCount++;
            }
            Require(visibleCount == discovered, "discovery count");
            foreach (var p in people)
            {
                Require(p?.bio != null, "missing career");
                CheckInstructions(p);
                Require((uint)p.trait<=6 && p.lastChoice>=0 && p.lastChoice<=jobs.Count &&
                    p.reconsiderAt>=0 && p.choiceTick>=0 && p.choiceTick<=ticks,"decision memory");
                var b = p.bio;
                Require(p.Id <= Names.Length ? p.admissionKey == 0 && !p.fromHousehold :
                    p.admissionKey > 0 && admissions.Add(p.admissionKey), "admission key");
                Require(p.Id >= 1 && p.Id < nextPersonId && ids.Add(p.Id) && b.ValidPractice() && b.ValidEffort() &&
                    b.names.Count > 0 && b.history.Count > 0 && b.job == b.history[b.history.Count-1], "person");
                Require(ValidService(p),"service record");
                Require(ValidDeliveries(p),"deliveries");
                Require((uint)b.stars <= 4 && (!b.commanding || b.stars>0), "command rank");
                Require(b.nation==nation && (Civilian(b.job) || ValidCourse(b.job)),
                    "current career");
                bool drill=p.work==Work.Drilling, muster=p.work==Work.Mustering;
                Require(p.Enrolled
                    ? founded && ValidCourse(p.course) && (p.course!=p.Role || b.service==ServiceOrigin.PriorService) && !b.dead && !b.commanding &&
                        p.ticket<0 && p.drillTicks>=0 && p.drillTicks<TrainingTicks &&
                        p.tuition==Tuition && RightYard(p) &&
                        (drill || muster || p.InTransit || p.work==Work.Planning || p.work==Work.Waiting ||
                            (p.work==Work.Hauling || p.work==Work.Unloading) && p.load>0)
                    : p.drillTicks==0 && p.tuition==0 && p.yard==0 && !muster && !drill, "training course");
                held+=p.tuition;
                if(muster||drill) Require(p.load==0 && stations.Add(p.destination) && DrillPlace(p,p.destination) &&
                    (drill ? p.cell==p.destination && p.Next<0 : p.Next>=0 &&
                        p.route[p.route.Count-1]==p.destination), "training station");
                Require(p.work!=Work.Ready || p.Military && !p.Enrolled && !b.commanding && p.Next<0 && p.load==0, "reserve duty");
                if (wagon) Require(b.job == Job.Idle && !b.commanding && p.work == Work.Idle &&
                    p.ticket < 0 && p.load == 0 && p.Next < 0, "wagon passenger");
                Require(p.cell >= 0 && p.cell < fog.Length && fog[p.cell] != 0 && !obstacles[p.cell] &&
                    p.cursor >= 0 && p.cursor <= p.route.Count && p.fraction >= 0 && p.fraction < 1, "position");
                Require(p.load >= 0 && p.lastPaid >= 0 && p.batch == p.lastPaid + (p.load > 0 ? 1 : 0)
                    && p.trips == p.lastPaid && (p.load == 0 ? p.cargo == Goods.None && p.cargoTrade==Job.Idle :
                        p.liftedTick>=0 && p.liftedTick<=ticks &&
                        (p.cargo==Goods.Wood && p.cargoTrade==Job.Lumber ||
                        p.cargo==Goods.Food && Career.FoodMethod(p.cargoTrade) ||
                        p.cargo is Goods.Stone or Goods.Gold && p.cargoTrade==Job.Miner)),
                    "consignment");
                Require(p.dutyUntil>=0 && p.dutyUntil-ticks<=DutyTicks &&
                    (DutyLeft(p)==0 || !p.Enrolled && !p.Military && p.Role!=Job.Idle),"commitment");
                Require(p.firstTask==0 || (uint)(p.firstTask-1)<jobs.Count && !p.Enrolled && !b.commanding &&
                    jobs[p.firstTask-1].Open && jobs[p.firstTask-1].owner==0 &&
                    !HeldForAnother(jobs[p.firstTask-1],p) && TargetJob(jobs[p.firstTask-1])==p.Role,"first task");
                Require(p.ticket == -1 || (uint)p.ticket < jobs.Count && jobs[p.ticket].owner == p.Id
                    && jobs[p.ticket].Open && p.load == 0, "assignment");
                Require(!(p.work == Work.Building || p.work == Work.Harvesting || p.work == Work.Approach) || p.ticket >= 0, "work");
                Require(p.work != Work.Discovering || choices.Exists(c => c.person == p.Id), "decision");
                for (int k = p.cursor; k < p.route.Count; k++)
                {
                    int target = p.route[k];
                    Require((uint)target < fog.Length && fog[target] > 0 &&
                        Taxicab(k == p.cursor ? p.cell : p.route[k-1], target) == 1, "route");
                }
                Require((uint)p.priority<=(uint)Mining.Gold && p.lifetimeStone>=0 && p.lifetimeGold>=0,"mining");
                rocks+=p.lifetimeStone;
                bullion+=p.lifetimeGold;
                timber += p.lifetimeWood;
                berries += p.lifetimeFood;
            }
            var unique = new HashSet<int>();
            int finished=0,depots=0;
            foreach (int id in projects)
                Require(unique.Add(id) && jobs[id].type == SiteType.Project, "blueprint");
            for (int i = 0; i < jobs.Count; i++)
            {
                var t = jobs[i];
                Require(t.id == i && fog[t.cell] != 0 && (t.owner == 0 || t.Open && Find(t.owner)?.ticket == i), "reservation");
                if(t.type==SiteType.Crop)
                {
                    Require(t.farm>0 && t.farm<=jobs.Count,"crop origin");
                    var farm=jobs[t.farm-1];
                    Require(farm.type==SiteType.Project && farm.facility==Facility.Farm && farm.complete &&
                        t.cancelled==farm.cancelled && t.cell==farm.cell && t.access==farm.access &&
                        farm.farm==t.id+1 && !t.complete && t.remaining>=0 && t.remaining<=rules.cropFood &&
                        t.ripeTick>=0 && (t.remaining==0)==(t.ripeTick==0),"field");
                    continue;
                }
                if (t.type != SiteType.Project)
                {
                    Require(t.remaining>=0 && (t.remaining==0)==t.complete &&
                        (uint)t.lastAccess<=(uint)AccessReport.Depleted &&
                        (t.type==SiteType.Tree?map.tiles[t.cell]==1:t.type==SiteType.Berries?fruitCells.Contains(t.cell):
                        sitesByCell.TryGetValue(t.cell,out int site) && map.sites[site].k==t.type.ToString()),"resource");
                    continue;
                }
                Require(t.damage>=0 && t.damage<=100 && (t.complete || t.damage==0),"condition");
                Require(!t.clearing || !t.complete && t.progress==0 && t.paid==0 && t.owner==0, "clearing");
                Require((uint)t.facility<=(uint)Facility.Armory && unique.Contains(i) &&
                    (t.facility==Facility.Keep || t.access==Door(t.cell)) && (!t.complete && t.paid==0 || t.paid==ProjectCost(t))
                    && (!t.legacyCottage || t.facility==Facility.Cottage && previousCottageWood>0 &&
                        (t.cancelled || t.paid==previousCottageWood))
                    && t.laborRemainder>=0 && t.laborRemainder<BaseBuildSeconds(t.facility)*10000
                    && (!t.complete || t.laborRemainder==0) && t.progress >= 0 && t.progress <= BuildUnits && (t.progress == BuildUnits) == t.complete, "construction");
                if (t.complete)
                {
                    paid+=t.paid;
                    finished++;
                    if(Depot(t.facility))depots++;
                    if(t.facility==Facility.Farm)Require(t.farm>0 && t.farm<=jobs.Count &&
                        Field(t).type==SiteType.Crop && Field(t).farm==t.id+1,"farm");
                }
                else if (t.Open) held += t.paid;
            }
            CheckUpgrade();
            AuditRecruits();
            CheckWorkshops(ref held,ref paid);
            Require(rocks==(long)stone+heldStone+stoneSpent && rocks==stoneDelivered && goldDelivered==bullion && gold>=0,"minerals");
            Require(wood >= 0 && food >= 0 && woodDelivered == timber && foodDelivered == berries && FoodBalanced &&
                mealRemainder>=0 && mealRemainder<600 && shortfall>=0
                && wood + held + paid == timber && spentWood == paid && heldWood == held, "inventory");
            unique.Clear();
            foreach (var store in stores)
            {
                Require(unique.Add(store.id), "storage ID");
                if (store.Camp) continue;
                var t = jobs[store.id-1];
                Require(t.type == SiteType.Project && t.complete && Depot(t.facility) && t.facility==store.facility && t.cancelled != store.active
                    && store.door == t.access && store.cell == t.cell, "storage");
            }
            Require(completedProjects==finished && depots==stores.Count-1,"completed structures");
            unique.Clear();
            foreach(var m in orders)
            {
                Require(m.id>0 && m.id<=lastMarker && unique.Add(m.id) && (uint)m.cell<fog.Length &&
                    (uint)m.goal<=(uint)SurveyGoal.Investigate && m.failures>=0 && m.failures<=3 &&
                    (m.preferred==0 || CanScout(Find(m.preferred))) &&
                    m.blockedScouts!=null && m.blockedScouts.Count<=people.Count &&
                    m.blockedScouts.TrueForAll(id=>Find(id) is Person worker && worker.marker!=m.id) &&
                    (m.goal==SurveyGoal.Sweep ? m.radius>=6 && m.radius<=48 && m.mapped>=0 && m.mapped<=m.total :
                        m.radius==0 && AssignedScouts(m)<=1) &&
                    (m.goal!=SurveyGoal.Investigate || (uint)m.site<map.sites.Length &&
                       fog[m.cell]>0 && map.Site(map.sites[m.site])==m.cell && IsEncounter(map.sites[m.site].k)), "Scout marker");
            }
            foreach(var p in people)
                Require((p.marker==0 || CanScout(p) && Order(p.marker)!=null) &&
                    (uint)p.sweepTarget<=fog.Length && (uint)p.lookingFor<=map.sites.Length,"Scout claim");
            unique.Clear();
            foreach (int index in discoveries)
                Require(unique.Add(index) && fog[map.Site(map.sites[index])] > 0, "encounter");
            foreach (var c in choices)
            {
                Require(c!=null && unique.Add(c.site) && Current(c), "encounter choice");
                // Older campaigns have neither a timestamp nor a view.
                Require(c.observedTick>=0 && c.observedTick<=ticks && c.seenSwords>=0 && c.seenBows>=0 &&
                    (c.observation==null ||
                    c.observation.Length==0 || c.observation.Length==ViewSide*ViewSide &&
                    Array.TrueForAll(c.observation,b=>b==0 || b==139 || b==255)), "Scout observation");
            }
        }
    }
}
