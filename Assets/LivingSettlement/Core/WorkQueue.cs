using System;
using System.Collections.Generic;
using static System.Math;

namespace Ascension.Settlers
{
    public enum Goods { None, Wood, Food, Stone, Gold }
    public enum SiteType { Tree, Berries, Project, Stone, Gold, Deer, Fish, Crop }
    public enum Mining { Auto, Stone, Gold }
    public enum Facility { LumberShed, Granary, Excavation, Farm, Cottage, TrainingGrounds, ArcheryRange, Watchtower, Keep,
        Blacksmith, Fletcher, Armorsmith, Armory, SiegeWorkshop }

    [Serializable]
    public sealed class Ticket
    {
        public SiteType type;
        public AccessReport lastAccess;
        public Facility facility;
        public int attempts, availableTick;
        public int farm, ripeTick; // Crop links to project ID + 1, zero means no planting.
        public int id, cell, access = -1, owner, remaining, paid;
        public bool legacyCottage;
        public bool cancelled, complete, clearing;
        public string restriction="";
        public int progress, laborRemainder, damage;
        public List<Labour> contributions;
        public bool Open => !cancelled && !complete;
    }

    [Serializable]
    public sealed class Store
    {
        public int id, cell, door, nextUnloadTick;
        public bool active = true;
        public Facility facility;
        public bool Camp => id == 0;
        [NonSerialized] internal string promoted;
        public string Name => Camp ? promoted??"Campfire" : Settlement.BuildingName(facility);
        public bool Accepts(Goods cargo) => active && cargo!=Goods.None && (Camp ||
            facility==Facility.LumberShed && cargo==Goods.Wood || facility==Facility.Granary && cargo==Goods.Food ||
            facility==Facility.Excavation && cargo is Goods.Stone or Goods.Gold);
        [NonSerialized] internal KnownPaths paths;
        [NonSerialized] internal int revision = -1;
        internal KnownPaths Routes(Settlement game)
        {
            if (paths == null) paths = new KnownPaths(game.Map.n);
            if (revision != game.revision)
            {
                paths.Search(game, door, true);
                revision = game.revision;
            }
            return paths;
        }
    }

    public sealed partial class Person
    {
        public int ticket = -1, store = -1, destination = -1, cursor, plans, nextDetour, unloadSince;
        public float fraction, due, workDone, workNeeded;
        public Goods cargo;
        public Job cargoTrade;
        public Mining priority;
        public int lifetimeStone, lifetimeGold, liftedTick;
        public Job lastFoodMethod;
        public bool reconsider;
        public int load, batch, lastPaid, carriedSteps, lifetimeWood, lifetimeFood, trips;
        public List<int> route = new List<int>();
        public string reason = "";
        public int Next => cursor < route.Count ? route[cursor] : -1;
        public float Speed => (load > 0 ? 17 : 25) + bio.agility * .12f;
        public int Skill => bio.SkillNow;
        public bool Busy => work == Work.Harvesting || work == Work.Building || work == Work.Drilling || work==Work.Repairing || work==Work.Crafting;
    }

    public sealed partial class Settlement
    {
        [NonSerialized] internal Basin map;
        public Basin Map => map;
        public List<Ticket> jobs = new List<Ticket>();
        public List<Store> stores = new List<Store>();
        public byte[] fog;
        public int discovered, revision, wood, food, woodDelivered, foodDelivered, woodTrips,
            haulSteps, completedProjects, nextPlanner;
        public int stone, stoneDelivered, goldDelivered, foodTrips, foodHaulSteps, foodHaulTicks;
        public List<string> journal = new List<string>();
        [NonSerialized] internal bool[] obstacles, cleared;
        [NonSerialized] internal KnownPaths paths;
        [NonSerialized] internal Dictionary<int, Ticket> nodeAt;
        [NonSerialized] internal Dictionary<int, int> sitesByCell;
        [NonSerialized] internal List<int> visible;
        [NonSerialized] internal bool sightDirty;
        [NonSerialized] bool plannedThisTick;
        // Render invalidation counters restart on Bind. The .NET test runner's
        // System.Text.Json ignores NonSerialized on public fields.
        [NonSerialized] internal int visualRevision;
        [NonSerialized] internal int fogRevision;
        public const int TicksPerSecond=10;
        public const float Step = 1f/TicksPerSecond;
        public int Home => stores[0].cell;
        public int HomeDoor => stores[0].door;

        public static Settlement Start(Basin map, Nation faction = Nation.Crown, bool east = false, bool wagon = false,
            PlaytestSettings settings=null,bool practice=false)
        {
            var s = new Settlement { seed = map.seed, expansion=1, foodSchema=1, growthSchema=2, commandSchema=1, mindSchema=1, rules=(settings??new PlaytestSettings()).CheckedCopy() };
            s.practice=practice;
            s.suppliesPending=true;
            if (wagon)
            {
                if (faction != Nation.Crown) throw new ArgumentException("The settlement wagon belongs to the Crown");
                s.wagon = true;
                s.CreateFounders(faction,east);
            }
            else s.Found(faction, east);
            int camp = map.StartCell(east);
            int[] offsets = { -4 - map.n, -2 - 3*map.n, -3*map.n, 3 - 2*map.n, 4 };
            for (int i = 0; i < s.people.Count; i++) s.people[i].cell = camp + (east ? -1 : 1) * offsets[i];
            s.stores.Add(new Store { cell = camp, door = camp - map.n*2, active = !wagon });
            s.fog = new byte[map.cost.Length];
            s.Bind(map);
            s.UpdateSight();
            return s;
        }

        public void Bind(Basin world)
        {
            if (world == null || fog == null || world.n != 161 || fog.Length != world.cost.Length)
                throw new ArgumentException("Crownmere data required");
            map = world;
            paths = new KnownPaths(map.n);
            nodeAt = new Dictionary<int, Ticket>();
            sitesByCell = new Dictionary<int, int>();
            for (int index = 0; index < map.sites.Length; index++)
                sitesByCell[map.Site(map.sites[index])] = index;
            visible = new List<int>(768);
            obstacles = new bool[fog.Length];
            cleared = new bool[fog.Length];
            for (int i = 0; i < fog.Length; i++) if (fog[i] == 255) visible.Add(i);
            foreach (var store in stores)
            {
                store.paths = null;
                store.revision = -1;
            }
            int savedRevision = revision;
            Footprint(Home, true);
            foreach (var job in jobs)
            {
                if (job.type == SiteType.Project) { if (!job.cancelled && !job.clearing && job.facility!=Facility.Keep) Footprint(job.cell, true); }
                else if(job.type!=SiteType.Crop)
                {
                    nodeAt.Add(job.cell, job);
                    if (job.type == SiteType.Tree && job.complete) cleared[job.cell] = true;
                }
            }
            stores[0].promoted=HomeName;
            revision = savedRevision;
            orders??=new List<Directive>();
            BindWorld();
            RebuildViews();
            RestoreResources();
            expansion=1;
            sightDirty = true;
            visualRevision++;
            fogRevision++;
        }

        partial void BindWorld();
        partial void Learned(int cell);
        partial void ScoutStep(Person p);
        partial void PlanWorker(Person p);
        partial void PlanBuilder(Person p);
        partial void PlanScout(Person p);
        partial void WorkNode(Person p);
        partial void BuildProject(Person p);
        partial void ResolveArrival(Person p);

        internal void Footprint(int center, bool blocked)
        {
            for (int z = -1; z <= 1; z++)
            for (int x = -1; x <= 1; x++) obstacles[center + x + z * map.n] = blocked;
            revision++;
        }

        public int X(int cell) => cell % map.n;
        public int Z(int cell) => cell / map.n;
        public string Tile(int cell) => cell < 0 ? "None" : X(cell) + ", " + Z(cell);
        public int Taxicab(int i, int j) => Abs(X(i) - X(j)) + Abs(Z(i) - Z(j));
        public int MoveCost(int cell) => cleared[cell] ? 12 : map.cost[cell];
        public bool KnownWalkable(int cell) => (uint)cell < (uint)fog.Length && fog[cell] > 0
            && !obstacles[cell] && MoveCost(cell) > 0;
        public bool Felled(int cell) => cleared[cell];

        internal int Illuminate(int center,int radius,bool memory=false)=>
            Reveal(center,radius*1000,memory,0);

        internal static int SightLimit(int milli)=>(int)(((long)milli*milli-1)/1000000);
        internal int ScoutRadius(Person p)=>ScoutSight*Rates.Sight(p.bio);
        public float ScoutRange(Person p)=>ScoutRadius(p)/1000f;

        // The simulation samples the actual terrain only when a real observer
        // is present. Planning uses only the known fog mask. A beacon or
        // scripted memory reveal has no observer height.
        int Reveal(int center,int milli,bool memory,float height)
        {
            int radius=(milli+999)/1000,limit=SightLimit(milli);
            int added = 0;
            for (int dz = 1 - radius; dz < radius; dz++)
            for (int dx = 1 - radius; dx < radius; dx++)
            {
                if (dx*dx+dz*dz>limit)continue;
                int x = X(center) + dx, z = Z(center) + dz;
                if ((uint)x >= map.n || (uint)z >= map.n) continue;
                int i = map.ID(x,z);
                if(fog[i]==255 || height>0 && !SightLine(center,i,true,height))continue;
                if (fog[i] == 0)
                {
                    added++;
                    discovered++;
                    fog[i] = 139;
                    Learned(i);
                }
                if (!memory && fog[i] != 255) { visible.Add(i); fog[i] = 255; }
            }
            if (added > 0){revision++;RefreshApproaches();}
            return added;
        }

        public int ScoutSight => farSight ? 18 : 11;
        public bool farSight, swiftStep;

        internal void UpdateSight()
        {
            foreach (var i in visible) fog[i] = 139;
            visible.Clear();
            foreach (var store in stores)
                if (store.active) Illuminate(store.cell, store.Camp ? 11 : 5);
            // Passive observation precedes Scout XP. A tower never visits a
            // landmark, settles a choice or awards experience to a resident.
            foreach (int id in projects)
            {
                var tower=jobs[id];
                if(tower.facility==Facility.Watchtower && tower.complete && !tower.cancelled)
                    Reveal(tower.cell,rules.growth.towerSight*1000,false,3.3f);
            }
            foreach (var p in people)
                if (!p.bio.dead && (p.Role != Job.Scout || p.bio.commanding || p.Enrolled)) Illuminate(p.cell, 5);
            foreach (var p in people)
                if (!p.bio.dead && !p.bio.commanding && !p.Enrolled && p.Role == Job.Scout)
                {
                    int radius=ScoutRadius(p);
                    int gain=Reveal(p.cell,radius,false,Rates.comparisonRates?0:1.55f);
                    RecordView(p.cell,SightLimit(radius));
                    if (gain > 0) p.bio.Survey(gain, council);
                }
            sightDirty = false;
            fogRevision++;
        }

        internal Ticket Enqueue(SiteType type, int cell, int quantity)
        {
            var t = new Ticket { type = type, id = jobs.Count, cell = cell, remaining = quantity };
            jobs.Add(t);
            if (type != SiteType.Project && type != SiteType.Crop) nodeAt.Add(cell, t);
            return t;
        }

        internal bool Reserve(Person p, Ticket t, int access)
        {
            if (p.ticket != -1 || !t.Open || t.owner != 0 || !KnownWalkable(access) || HeldForAnother(t,p)) return false;
            foreach (var other in people)
                if (other != p && (other.ticket >= 0 && jobs[other.ticket].access == access ||
                    other.Enrolled && other.destination==access)) return false;
            t.owner = p.Id;
            p.ticket = t.id;
            t.access = access;
            return true;
        }

        internal void Log(Person p, string message)
        {
            if (journal.Count >= 64) journal.RemoveAt(0);
            journal.Add((int)clock + "s " + p.bio.name + "  " + message);
        }

        partial void ReleaseWork(Person p)
        {
            if(p.commission>0)ReleaseBench(p);
            if (p.ticket >= 0)
            {
                var job = jobs[p.ticket];
                if (job.owner == p.Id) job.owner = 0;
                p.ticket = -1;
            }
            p.route.Clear();
            p.cursor = 0;
            p.nextDetour = p.unloadSince = 0;
            p.fraction = p.workDone = p.workNeeded = 0;
            p.destination = p.store = -1;
            p.reason = "";
        }

        partial void ResumeDuty(Person p)
        {
            p.due = clock;
            p.blocked = "";
            // A sealed consignment takes priority over every subsequent job.
            if (p.load > 0) p.work = Work.Planning;
            sightDirty = true;
        }

        // Retry offsets have a resolution of 0.01s. Compare this existing
        // save field at that resolution. After 1024s a float increment can
        // exceed the old 0.0001s tolerance and delay work by a whole tick.
        internal static bool DueAt(float due,int tick) =>
            Round((double)due*100)<=tick*(100L/TicksPerSecond);

        internal void Wait(Person p, string reason, float seconds = 1.7f)
        {
            ReleaseWork(p);
            p.work = Work.Waiting;
            p.blocked = reason;
            p.due = (float)((ticks*(100L/TicksPerSecond)+Round((double)seconds*100)+9L*(1+(p.Id-1)%8))/100.0);
        }

        // Finished builders and exhausted workers leave the unloading lane free.
        // Only search the immediate area and never send an idle founder wandering.
        bool ClearEntrance(Person p)
        {
            if (p.load > 0 || !stores.Exists(s => s.active && s.door == p.cell)) return false;
            paths.Search(this, p.cell, false, 44);
            int rest = -1, highest = int.MinValue;
            foreach (int i in paths.reached)
            {
                if (Taxicab(i,p.cell) < 2 || sitesByCell.ContainsKey(i) || map.Water(i)) continue;
                int score = -paths.Cost(i);
                foreach (var s in stores)
                    if (s.active && Taxicab(s.door,i) < 2) score -= 200;
                foreach (var other in people)
                    if (other != p && (other.cell == i || other.destination == i || other.Next == i)) score -= 200;
                foreach (var job in jobs)
                    if (job.Open && Taxicab(i,job.cell) < 3) score -= 30;
                if (score > highest && score > -180) { rest = i; highest = score; }
            }
            if (rest == -1) return false;
            Travel(p, Work.SteppingAside, rest, paths);
            return true;
        }

        internal void Travel(Person p, Work purpose, int target, KnownPaths route, bool backward = false)
        {
            p.work = purpose;
            p.blocked = "";
            p.destination = target;
            p.cursor = 0;
            p.fraction = 0;
            route.CopyRoute(backward ? p.cell : target, p.route, backward);
            if (p.Next == -1) Arrive(p);
        }

        const int UnloadTicks = 6;
        internal Store Nearest(int origin, Goods cargo, out int distance, Person carrier = null)
        {
            Store best = null;
            distance = int.MaxValue;
            float estimate = float.MaxValue;
            foreach (var s in stores)
            {
                if (!s.Accepts(cargo)) continue;
                int cost = s.Routes(this).Cost(origin);
                if (cost == int.MaxValue) continue;
                float duration = cost;
                if (carrier != null)
                {
                    float known = carrier.bio.intelligence / 100f;
                    float speed = 17 + carrier.bio.agility * .12f;
                    float rough = Taxicab(origin, s.door) * 11;
                    float congestion = Max(0, (s.nextUnloadTick-ticks)*Step - cost/speed);
                    foreach (var p in people)
                        if (p != carrier && p.load > 0 && p.store == s.id) congestion += UnloadTicks * Step;
                    duration = rough*(1-known) + (cost + TeamCost(carrier,congestion)*speed)*known;
                }
                if (duration < estimate) { best = s; distance = cost; estimate = duration; }
            }
            return best;
        }

        internal void SendHome(Person p, Goods cargo)
        {
            p.reconsider = false;
            var store = Nearest(p.cell, cargo, out _, p);
            if (store == null) { Wait(p, "No reachable storage"); return; }
            p.store = store.id;
            Travel(p, Work.Hauling, store.door, store.Routes(this), true);
        }

        internal void Seal(Person p, Goods goods, int quantity)
        {
            if (p.load > 0 || quantity <= 0 || goods == Goods.None)
                throw new InvalidOperationException("Invalid pickup");
            p.cargo = goods;
            p.liftedTick=ticks;
            p.cargoTrade=goods==Goods.Wood?Job.Lumber:goods!=Goods.Food?Job.Miner:
                p.ticket>=0?Method(jobs[p.ticket].type):Job.Gatherer;
            if(goods==Goods.Food)p.lastFoodMethod=p.cargoTrade;
            p.load = quantity;
            p.carriedSteps = 0;
            p.batch++;
            ReleaseWork(p);
            p.work = Work.Planning;
            p.due = clock;
        }

        internal bool Deposit(Person p)
        {
            if (p.load <= 0 || p.cargo == Goods.None || p.batch <= p.lastPaid) return false;
            var drop = stores.Find(s => s.id == p.store && s.door == p.cell && s.Accepts(p.cargo));
            if (drop == null || !KnownWalkable(p.cell) || drop.nextUnloadTick > ticks) return false;
            drop.nextUnloadTick = ticks + UnloadTicks;
            if(!drop.Camp)DamageBuilding(drop.id-1,1);
            p.unloadSince=0;
            p.lastPaid = p.batch;
            if (p.cargo == Goods.Wood)
            {
                wood += p.load;
                woodDelivered += p.load;
                p.lifetimeWood += p.load;
                haulSteps += p.carriedSteps;
                woodTrips++;
            }
            else if(p.cargo==Goods.Food)
            {
                food += p.load;
                foodDelivered += p.load;
                p.lifetimeFood += p.load;
                foodTrips++;
                foodHaulSteps+=p.carriedSteps;
                foodHaulTicks+=ticks-p.liftedTick;
            }
            else if(p.cargo==Goods.Stone)
            {
                stone+=p.load;
                stoneDelivered+=p.load;
                p.lifetimeStone+=p.load;
            }
            else
            {
                gold+=p.load;
                goldDelivered+=p.load;
                p.lifetimeGold+=p.load;
            }
            p.trips++;
            p.RememberDelivery(ticks);
            Log(p, $"Delivered {p.load} {p.cargo} to {drop.Name} after {p.carriedSteps} steps");
            p.bio.Contribute(p.cargoTrade, p.load * 2, council, DeliveryLabor(p));
            p.cargoTrade=Job.Idle;
            p.liftedTick=0;
            p.load = p.carriedSteps = 0;
            p.cargo = Goods.None;
            p.store = -1;
            p.destination = -1;
            p.work = Work.Planning;
            p.due = (ticks+3)/(float)TicksPerSecond;
            CheckDeliveryQuote(p);
            return true;
        }

        void Arrive(Person p)
        {
            if(p.work==Work.Moving){ArriveOnFoot(p);return;}
            if(p.work==Work.ToWorkshop){p.work=Work.Crafting;return;}
            if(p.work==Work.ToRepair){p.work=Work.Repairing;return;}
            p.route.Clear();
            p.cursor = 0;
            p.fraction = 0;
            if (p.work == Work.Mustering)
            {
                if (p.Enrolled && DrillPlace(p,p.cell)) p.work = Work.Drilling;
                else Wait(p, "Training place changed");
                return;
            }
            if (p.work == Work.SteppingAside)
            {
                ReleaseWork(p);
                p.work = Work.Planning;
                p.due = clock;
                return;
            }
            if (p.work == Work.Hauling || p.work == Work.Unloading)
            {
                var drop = stores.Find(s => s.id == p.store && s.door == p.cell && s.Accepts(p.cargo));
                if(p.work!=Work.Unloading)p.unloadSince=ticks;
                if(drop!=null && (drop.nextUnloadTick>ticks || EarlierDelivery(p)))
                {
                    p.work = Work.Unloading;
                    p.blocked = "Storage entrance in use";
                    p.due = Max(ticks+1,drop.nextUnloadTick)/(float)TicksPerSecond;
                    return;
                }
                if (!Deposit(p)) Wait(p, "Storage changed", .1f);
                else p.blocked = "";
                return;
            }
            if (p.work == Work.Approach)
            {
                if (p.ticket < 0 || jobs[p.ticket].owner != p.Id || !jobs[p.ticket].Open)
                { Wait(p, "Work site changed"); return; }
                p.work = jobs[p.ticket].type == SiteType.Project ? Work.Building : Work.Harvesting;
                return;
            }
            ResolveArrival(p);
        }

        // Serve an entrance in arrival order even if later arrivals have lower IDs.
        bool EarlierDelivery(Person p)
        {
            foreach(var q in people)
                if(q!=p && q.work==Work.Unloading && !q.bio.dead && q.store==p.store &&
                    (q.unloadSince<p.unloadSince || q.unloadSince==p.unloadSince && q.Id<p.Id))return true;
            return false;
        }

        [NonSerialized] HashSet<int> laneBlockers;
        [NonSerialized] List<int> bypass;

        // Do not walk through a stationary worker. Try one short local bypass.
        // If the lane is narrow, wait until the work cell becomes available.
        bool YieldToWorker(Person p, int target)
        {
            foreach (var other in people)
            {
                if (p == other || other.bio.dead || other.cell != target || !other.Busy && !other.InTransit) continue;
                p.blocked = "Waiting for " + other.bio.name + " to clear";
                if (p.destination == target || plannedThisTick || p.nextDetour > ticks) return true;
                plannedThisTick = true;
                p.nextDetour=ticks+5;
                // Rejoin the next clear section, even if the final depot is
                // much further away than this bounded local search can reach.
                (laneBlockers??=new HashSet<int>()).Clear();
                foreach(var q in people)
                    if(q!=p && !q.bio.dead && (q.Busy || q.InTransit))laneBlockers.Add(q.cell);
                int join=Min(p.cursor+6,p.route.Count-1);
                while(join>p.cursor && laneBlockers.Contains(p.route[join]))join--;
                if(join==p.cursor)return true;
                int at=p.route[join];
                paths.Search(this,p.cell,budget:260,toward:at,closed:laneBlockers);
                if(paths.Found(at))
                {
                    bypass??=new List<int>();
                    paths.CopyRoute(at,bypass);
                    for(int i=join+1;i<p.route.Count;i++)bypass.Add(p.route[i]);
                    p.route.Clear();
                    p.route.AddRange(bypass);
                    p.fraction=0;
                    p.cursor=0;
                    p.blocked="";
                }
                return true;
            }
            return false;
        }

        public float TravelRate(Person p) =>
            p.Role==Job.Scout && !p.bio.commanding && !p.Enrolled && p.load==0 &&
            (p.work==Work.Exploring || p.work==Work.Returning) ?
            (swiftStep?74:52)*Rates.Walk(p.bio)/1000f : p.Speed;

        // Rates have up to three decimal places. Work in thousandths of
        // cost per second through a tick, preserving the existing save field
        // as a fraction of the current tile. Carry the excess to the next tile.
        const int CostUnits=1000*TicksPerSecond;
        internal static int AdvanceTravel(float fraction,int cost,float speed) =>
            (int)Round((double)fraction*(cost*CostUnits))+(int)Round((double)speed*1000);
        internal static float FractionOfTile(int units,int cost) => (float)((double)units/(cost*CostUnits));

        void Move(Person p)
        {
            int target = p.Next;
            if (!KnownWalkable(target) || Taxicab(p.cell, target) != 1)
            {
                if(p.work==Work.Moving)
                {
                    ReleaseWork(p);
                    p.work=Work.Pausing;
                    p.reason="Checking another route";
                    return;
                }
                if(p.marker>0)PathFailure(p,Order(p.marker));
                p.lookingFor=0;
                Wait(p, "Path blocked", .2f);
                return;
            }
            if (p.work==Work.Moving ? YieldInFormation(p,target) : YieldToWorker(p,target))
            {
                if(p.marker>0 && ++p.stalledAt>=40) PathFailure(p,Order(p.marker));
                return;
            }
            p.stalledAt=0;
            p.blocked = "";
            int cost=MoveCost(target);
            int travelled=AdvanceTravel(p.fraction,cost,TravelRate(p));
            if(travelled<cost*CostUnits)
            {
                p.fraction=FractionOfTile(travelled,cost);
                return;
            }
            p.cell = target;
            p.cursor++;
            p.fraction=p.Next<0?0:FractionOfTile(travelled-cost*CostUnits,Max(1,MoveCost(p.Next)));
            if (p.load > 0) p.carriedSteps++;
            sightDirty = true;
            if (p.work == Work.Hauling && p.reconsider)
            {
                ReleaseWork(p);
                p.work = Work.Planning;
                p.due = clock;
                return;
            }
            if (p.work == Work.Exploring || p.work == Work.Returning || p.work==Work.Moving && CanScout(p)) ScoutStep(p);
            if (p.Next == -1 && p.work != Work.Discovering && p.work != Work.Waiting) Arrive(p);
        }

        void Decide(Person p)
        {
            p.plans++;
            p.blocked = "";
            if (p.load > 0) { SendHome(p, p.cargo); return; }
            if (p.bio.commanding) { p.work = Work.Command; return; }
            if (p.Enrolled) { PlanDrill(p); return; }
            if (p.Military) { p.work=Work.Ready; return; }
            if (p.Role == Job.Idle) { p.work = Work.Idle; return; }
            p.work = Work.Planning;
            if(TryPriority(p))return;
            switch (p.Role)
            {
                case Job.Lumber:
                case Job.Miner: PlanWorker(p); break;
                case Job.Harvester: PlanFood(p); break;
                case Job.Builder: PlanBuilder(p); break;
                case Job.Artisan: PlanArtisan(p); break;
                case Job.Scout: PlanScout(p); break;
            }
            if (p.work == Work.Planning) Wait(p, "Looking for available work");
        }

        // Decisions are staggered. Movement and work run on every fixed tick.
        public void Tick()
        {
            ticks++;
            if (wagon) { Unpack(); return; }
            plannedThisTick = false;
            Dispatch();
            council.Tick(clock);
            foreach (var p in people)
            {
                if (p.bio.dead)
                {
                    if(p.Enrolled)CancelCourse(p.Id);
                    continue;
                }
                if(p.confirmService || ProcessOrders(p))continue;
                if (p.Next >= 0) Move(p);
                else if (p.work==Work.Crafting)Manufacture(p);
                else if (p.work==Work.Repairing)Repair(p);
                else if (p.work == Work.Drilling) Drill(p);
                else if (p.work == Work.Harvesting) WorkNode(p);
                else if (p.work == Work.Building) BuildProject(p);
                else if (p.work == Work.Unloading && DueAt(p.due,ticks)) Arrive(p);
            }
            if (sightDirty) UpdateSight();
            if(ticks%5==0)AdvanceClearings();
            AdvanceCrops();
            ServeMeals();
            AdvanceRecruit();
            PlanTurn();
        }

        // A planning result may be older than the current stock, clearing or crop.
        // Read live counters without running a path search or advancing a paused game.
        public string WaitReason(Person p)
        {
            string reason=p.blocked;
            if (p.work!=Work.Waiting || p.Enrolled || p.load>0 || string.IsNullOrEmpty(reason)) return reason;
            if (p.Role==Job.Harvester && reason.StartsWith("Growing",StringComparison.Ordinal)) return FieldWait();
            if (p.Role!=Job.Builder || !(reason.StartsWith("Need ",StringComparison.Ordinal) ||
                reason.StartsWith("Clearing  ·",StringComparison.Ordinal) ||
                reason.StartsWith("Needs Lumber  ·",StringComparison.Ordinal) ||
                reason=="Rechecking access" || reason=="Waiting for a blueprint")) return reason;

            Ticket unfunded=null, clearing=null;
            foreach (int id in projects)
            {
                var t=jobs[id];
                if (!t.Open || t.owner!=0) continue;
                if (t.clearing) { clearing=t; continue; }
                if (t.paid!=0 || wood>=Price(t.facility)) return "Checking the building site";
                unfunded=t;
            }
            // When multiple projects are waiting, follow the last one examined by
            // PlanBuilder. No wood is reserved until the planner actually runs.
            if (clearing!=null && (unfunded==null || clearing.id>unfunded.id)) return ClearingStatus(clearing);
            return unfunded==null ? "Waiting for a blueprint" : $"Need {Price(unfunded.facility)-wood} more wood";
        }

        public string Action(Person p) => p.work switch
        {
            _ when p.Next >= 0 && !string.IsNullOrEmpty(p.blocked) => p.blocked,
            _ when wagon => deploymentTicks == 0 ? "Ready to make camp" : "Unpacking the wagon",
            Work.Moving => (p.Current.kind==InstructionKind.Home?"Returning home":"Moving to "+Tile(p.destination)),
            Work.ToWorkshop => "Walking to "+DisplayName(jobs[Commission(p.commission).station-1].facility),
            Work.Crafting => Commission(p.commission).Name+"  ·  "+Commission(p.commission).Percent(Forge)+"%",
            Work.ToRepair => "Walking to repairs",
            Work.Repairing => "Repairing "+DisplayName(jobs[p.Current.reference-1].facility),
            Work.Holding => "Holding position",
            Work.Pausing => p.Current==null ? p.reason+"  ·  "+Max(0,(p.resumeTick-ticks+9)/10)+"s" : "Checking route",
            Work.Idle => "Awaiting a role",
            Work.Planning when p.load > 0 => "Finding storage",
            Work.Planning when p.Enrolled => "Finding a training place",
            Work.Mustering => "Joining "+p.course+" training",
            Work.Drilling => "Training "+p.course+"   "+p.drillTicks*100/TrainingTicks+"%",
            Work.Ready => "On reserve duty",
            Work.Planning when p.Role == Job.Lumber => "Searching for timber",
            Work.Planning when p.Role == Job.Harvester => "Comparing food sources",
            Work.Planning when p.Role==Job.Miner => "Looking for deposits",
            Work.Planning => "Considering next task",
            Work.Waiting => WaitReason(p),
            Work.Approach when p.Role == Job.Builder => "Walking to blueprint",
            Work.Approach when p.Role==Job.Harvester => FoodAction(jobs[p.ticket],true),
            Work.Approach when p.Role==Job.Miner => "Walking to "+jobs[p.ticket].type,
            Work.Approach => p.Role == Job.Lumber ? "Walking to timber" : "Walking to berries",
            Work.Harvesting when p.Role==Job.Harvester => FoodAction(jobs[p.ticket],false),
            Work.Harvesting when p.Role==Job.Miner => "Mining "+jobs[p.ticket].type,
            Work.Harvesting => p.Role == Job.Lumber ? "Cutting timber" : "Gathering berries",
            Work.Hauling => $"Delivering {p.load} {p.cargo} to " + (stores.Find(d=>d.id==p.store)?.Name??"storage"),
            Work.Unloading => p.blocked,
            Work.SteppingAside => "Clearing storage entrance",
            Work.Building => "Building "+DisplayName(jobs[p.ticket].facility),
            Work.Exploring when p.marker>0 => Order(p.marker)?.Label ?? "Exploring",
            Work.Exploring when p.lookingFor>0 => "Investigating "+map.sites[p.lookingFor-1].k,
            Work.Exploring => "Exploring " + Direction(p.destination) + " frontier",
            Work.Returning => "Returning to camp",
            Work.Discovering => "Awaiting discovery choice",
            Work.Command => "On command duty",
            _ => "Waiting"
        };

        public string Direction(int cell)
        {
            int dx = X(cell) - X(Home), dz = Z(cell) - Z(Home);
            return Abs(dx) > Abs(dz) ? dx < 0 ? "western" : "eastern" : dz < 0 ? "southern" : "northern";
        }
    }
}
