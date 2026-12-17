using System;
using System.Collections.Generic;
using System.IO;
#if UNITY_5_3_OR_NEWER
using UnityEngine;
#else
using System.Text.Json;
#endif

namespace Ascension.Settlers
{
    public sealed partial class Settlement
    {
        static string WriteJson<T>(T value)
        {
#if UNITY_5_3_OR_NEWER
            return JsonUtility.ToJson(value);
#else
            return JsonSerializer.Serialize(value, new JsonSerializerOptions { IncludeFields = true, IgnoreReadOnlyProperties = true });
#endif
        }

        static T ReadJson<T>(string json)
        {
#if UNITY_5_3_OR_NEWER
            return JsonUtility.FromJson<T>(json);
#else
            return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { IncludeFields = true });
#endif
        }

        // Preserve the expanded V1 snapshot for reloads and exact comparisons.
        public string Snapshot() => WriteJson(this);

        public static Settlement Restore(Basin world, string json)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new InvalidDataException("Empty settlement file");
            var s = ReadJson<Settlement>(json);
            if (s?.version == DiskVersion || s?.version==2) s = Expand(world, ReadJson<DiskSave>(json));
            if (s == null || s.version != Version || s.founded == s.wagon || s.seed != world.seed
                || s.stores == null || s.stores.Count == 0 || s.stores[0].cell != world.StartCell(s.east))
                throw new InvalidDataException("This save is not a matching Crownmere settlement");
            s.RestoreSettings();
            s.MigrateRoster();
            s.Bind(world);
            s.Validate();
            return s;
        }

        // The replacement is committed only after serialization. Loading builds
        // and checks a separate simulation before the live game changes hands.
        public void Save(string file)
        {
            Validate();
            string path = Path.GetFullPath(file);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temp = path + ".writing";
            File.WriteAllText(temp, DiskSnapshot());
            if (File.Exists(path)) File.Replace(temp, path, path + ".bak");
            else File.Move(temp, path);
        }

        public static Settlement Load(Basin world, string file) => Restore(world, File.ReadAllText(file));

        internal void Validate()
        {
            void Require(bool ok, string item)
            {
                if (!ok) throw new InvalidDataException("Inconsistent settlement " + item);
            }

            Require(ticks >= 0 && people.Count >= Names.Length && stores[0].Camp && HomeDoor == Home - 2 * map.n, "founders");
            Require(rosterVersion == RosterSchema && nextPersonId > Names.Length &&
                nextPersonId == people.Count + 1 && refugees >= 0 && refugees <= int.MaxValue-people.Count &&
                (!wagon || people.Count == Names.Length && refugees == 0), "resident ledger");
            Require(founded != wagon && (wagon
                ? nation == Nation.Crown && deploymentTicks >= 0 && deploymentTicks <= DeployDuration &&
                    stores.Count == 1 && !stores[0].active && !jobs.Exists(t => t.type == SiteType.Shed || t.owner != 0 || t.complete) && projects.Count == 0 &&
                    choices.Count == 0 && KnownWalkable(HomeDoor)
                : deploymentTicks == 0), "founding state");
            int timber = 0, berries = 0, paid = 0, held = 0, visibleCount = 0;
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
                var b = p.bio;
                Require(p.Id <= Names.Length ? p.admissionKey == 0 && !p.fromHousehold :
                    p.admissionKey > 0 && admissions.Add(p.admissionKey), "admission key");
                Require(p.Id >= 1 && p.Id < nextPersonId && ids.Add(p.Id) && b.training.Length == 12 &&
                    b.names.Count > 0 && b.history.Count > 0 && b.job == b.history[b.history.Count-1], "person");
                Require((uint)b.stars <= 4 && (!b.commanding || b.stars>0), "command rank");
                Require(b.nation==nation && ((uint)b.job<=(uint)Job.Scout || ValidCourse(b.job)),
                    "current career");
                bool drill=p.work==Work.Drilling, muster=p.work==Work.Mustering;
                Require(p.Enrolled
                    ? founded && ValidCourse(p.course) && p.course!=p.Role && !b.dead && !b.commanding &&
                        p.ticket<0 && p.drillTicks>=0 && p.drillTicks<CourseTicks &&
                        (drill || muster || p.work==Work.Planning || p.work==Work.Waiting ||
                            (p.work==Work.Hauling || p.work==Work.Unloading) && p.load>0)
                    : p.drillTicks==0 && !muster && !drill, "training course");
                if(muster||drill) Require(p.load==0 && DrillPlace(p.destination) &&
                    (drill ? p.cell==p.destination && p.Next<0 : p.Next>=0 &&
                        p.route[p.route.Count-1]==p.destination), "training station");
                Require(p.work!=Work.Ready || p.Military && !p.Enrolled && !b.commanding && p.Next<0 && p.load==0, "reserve duty");
                if (wagon) Require(b.job == Job.Idle && !b.commanding && p.work == Work.Idle &&
                    p.ticket < 0 && p.load == 0 && p.Next < 0, "wagon passenger");
                Require(p.cell >= 0 && p.cell < fog.Length && fog[p.cell] != 0 && !obstacles[p.cell] &&
                    p.cursor >= 0 && p.cursor <= p.route.Count && p.fraction >= 0 && p.fraction < 1, "position");
                Require(p.load >= 0 && p.lastPaid >= 0 && p.batch == p.lastPaid + (p.load > 0 ? 1 : 0)
                    && p.trips == p.lastPaid && (p.load == 0 ? p.cargo == Goods.None : p.cargo == Goods.Wood || p.cargo == Goods.Food),
                    "consignment");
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
                timber += p.lifetimeWood;
                berries += p.lifetimeFood;
            }
            var unique = new HashSet<int>();
            foreach (int id in projects)
                Require(unique.Add(id) && jobs[id].type == SiteType.Shed, "blueprint");
            for (int i = 0; i < jobs.Count; i++)
            {
                var t = jobs[i];
                Require(t.id == i && fog[t.cell] != 0 && (t.owner == 0 || t.Open && Find(t.owner)?.ticket == i), "reservation");
                if (t.type != SiteType.Shed)
                {
                    Require(t.remaining>=0 && (t.remaining==0)==t.complete &&
                        (uint)t.lastAccess<=(uint)AccessReport.Depleted &&
                        (t.type==SiteType.Tree?map.tiles[t.cell]==1:t.type==SiteType.Berries?fruitCells.Contains(t.cell):
                        sitesByCell.TryGetValue(t.cell,out int site) && map.sites[site].k==t.type.ToString()),"resource");
                    continue;
                }
                Require(!t.clearing || !t.complete && t.progress==0 && t.paid==0 && t.owner==0, "clearing");
                Require(unique.Contains(i) && t.access == Door(t.cell) && (t.paid == 0 || t.paid == ShedCost)
                    && t.progress >= 0 && t.progress <= BuildUnits && (t.progress == BuildUnits) == t.complete, "construction");
                if (t.complete) paid += t.paid;
                else if (t.Open) held += t.paid;
            }
            Require(wood >= 0 && food >= 0 && woodDelivered == timber && foodDelivered == berries && food == berries
                && wood + held + paid == timber && spentWood == paid && heldWood == held, "inventory");
            unique.Clear();
            foreach (var store in stores)
            {
                Require(unique.Add(store.id), "storage ID");
                if (store.Camp) continue;
                var t = jobs[store.id-1];
                Require(t.type == SiteType.Shed && t.complete && t.cancelled != store.active
                    && store.door == t.access && store.cell == t.cell, "storage");
            }
            Require(completedProjects == stores.Count - 1 && paid == completedProjects * ShedCost, "completed sheds");
            unique.Clear();
            foreach(var m in orders)
            {
                Require(m.id>0 && m.id<=lastMarker && unique.Add(m.id) && (uint)m.cell<fog.Length &&
                    (uint)m.goal<=(uint)SurveyGoal.Investigate && m.failures>=0 && m.failures<=3 &&
                    (m.preferred==0 || CanScout(Find(m.preferred))) &&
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
                Require(unique.Add(c.site) && map.sites[c.site].k == c.kind && fog[map.Site(map.sites[c.site])] > 0
                    && Find(c.person) != null, "encounter choice");
        }
    }
}
