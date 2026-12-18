using System;
using System.Collections.Generic;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Assembly-CSharp-Editor")]

namespace Ascension.Settlers
{
    public enum CivilianOrder { AssignRole, Move, Waypoint, Harvest, Scout, Build, TargetTree }
    public enum Work
    {
        Idle, Planning, Approach, Harvesting, Hauling, Building, Exploring,
        Discovering, Returning, Waiting, Command, Unloading, SteppingAside, Mustering, Drilling, Ready,
        Moving, Holding, Pausing, ToRepair, Repairing, ToWorkshop, Crafting
    }

    [Serializable]
    public sealed partial class Person
    {
        public Career bio;
        public Work work;
        public int cell;
        public string blocked = "";
        public int Id => bio.id;
        public Job Role => bio.job;
        public string Name => bio.DisplayName;
    }

    [Serializable]
    public sealed partial class Settlement
    {
        public const int Version = 1;
        public int version = Version;
        public Nation nation;
        public bool east, founded;
        public int ticks, seed;
        public float clock => ticks * Step;
        public List<Person> people = new List<Person>();
        public Council council = new Council();
        public int refugees;
        public int Population
        {
            get
            {
                int count = refugees;
                foreach (var p in people) if (!p.bio.dead) count++;
                return count;
            }
        }
        [field: NonSerialized] public event Action<int, Job> RoleChanged;
        static readonly string[] Names = { "Ada", "Bram", "Cora", "Edric", "Linn" };
        static readonly int[] Potential = { 78, 52, 65, 48, 86 };
        static readonly int[] Intelligence = { 81, 56, 72, 62, 84 };

        // Default saves with no wagon fields remain founded. The optional Crown
        // start reserves the same footprint and door from arrival through B02.
        // Earlier saves already include stock, even while packed. Only a new
        // match carries an unclaimed grant into the founding transaction.
        public bool wagon, suppliesPending;
        void EstablishCamp()
        {
            founded=true;
            if(!suppliesPending)return;
            food=openingSupply=rules.openingFood;
            suppliesPending=false;
        }

        public int deploymentTicks;
        public const int DeployDuration = 24;
        public bool Found(Nation faction, bool onEastBank)
        {
            if (founded || wagon || people.Count != 0) return false;
            CreateFounders(faction,onEastBank);
            EstablishCamp();
            return true;
        }

        public bool DeployWagon()
        {
            if (!wagon || founded || deploymentTicks != 0 || !KnownWalkable(HomeDoor)) return false;
            deploymentTicks = DeployDuration;
            return true;
        }

        void Unpack()
        {
            if (deploymentTicks == 0 || --deploymentTicks > 0) return;
            wagon = false;
            EstablishCamp();
            stores[0].active = true;
            UpdateSight();
            visualRevision++;
            Log(people[0],"Campsite founded");
        }

        void CreateFounders(Nation faction, bool onEastBank)
        {
            nation = faction;
            east = onEastBank;
            rosterVersion = RosterSchema;
            careerSchema=serviceSchema=equipmentSchema=1;
            NewWorkshops();
            nextPersonId = Names.Length + 1;
            for (int i = 0; i < Names.Length; i++) people.Add(NewResident(i+1,Names[i]));
        }

        Person NewResident(int id,string name)
        {
            int i = (id-1) % Names.Length;
            var bio = new Career
            {
                id = id, name = name, nation = this.nation, potential = Potential[i],
                strength = 51 + i * 4, agility = 60 - i * 2, intelligence = Intelligence[i],
                wisdom = 47 + i * 5, dexterity = 53 + i, constitution = 68 - 3 * i,
                willpower = 56 + 3 * i, leadership = 32 + i * 2
            };
            if(id>Names.Length)
            {
                // Stable, bank-independent variation. No career, rank or XP is copied.
                bio.strength=45+id*19%32;
                bio.intelligence=51+id*11%33;
                bio.agility=48+id*7%26;
                bio.wisdom=45+id*9%32;
                bio.leadership=28+id*13%27;
                bio.constitution=54+id*5%22;
            }
            bio.civilianBase=bio.Attributes();
            bio.names.Add(bio.name);
            bio.history.Add(Job.Idle);
            return new Person { bio = bio, trait=Temperament(id) };
        }

        public Person Find(int id)
        {
            if(id<=0)return null;
            if(id<=people.Count && people[id-1]?.Id==id)return people[id-1];
            for (int i = 0; i < people.Count; i++)
                if (people[i].Id == id) return people[i];
            return null;
        }

        public static bool Civilian(Job trade) => trade is Job.Idle or Job.Harvester or Job.Lumber or Job.Builder or Job.Scout or Job.Miner or Job.Artisan;

        // Every interface, including the first-target shortcut, assigns the profession here.
        public bool Issue(int id, CivilianOrder order, Job role = Job.Idle) => AssignJob(id,order,role,false);

        bool AssignJob(int id,CivilianOrder order,Job role,bool keepOrders)
        {
            var p = Find(id);
            if (order != CivilianOrder.AssignRole || RoleGate(p,role)!="") return false;
            if (p.Enrolled) CancelCourse(id);
            else if (p.Role == role) return false;
            if (p.Role == role) return true;
            bool hold=!keepOrders && p.control==Autonomy.Hold;
            if(!keepOrders)ForgetInstructions(p);
            LeaveScout(p);
            ReleaseWork(p);
            p.firstTask=0;
            if(p.suggestedMineral){p.suggestedMineral=false;p.priority=Mining.Auto;}
            p.dutyUntil=role==Job.Idle?0:ticks+DutyTicks;
            p.lastChoice=p.reconsiderAt=0;
            p.bio.job = role;
            p.bio.history.Add(role);
            p.blocked = "";
            p.work = role == Job.Idle ? Work.Idle : Work.Planning;
            ResumeDuty(p);
            if(hold){p.control=Autonomy.Hold;p.work=Work.Holding;p.reason="Holding this position until released";}
            RoleChanged?.Invoke(p.Id, role);
            return true;
        }

        partial void ReleaseWork(Person p);
        partial void ResumeDuty(Person p);

        public bool ChangeCommand(int id, bool standDown, bool advance)
        {
            var p = Find(id);
            if (!founded || p == null || p.bio.dead || p.Enrolled) return false;
            if (!(standDown ? p.bio.StandDown() : advance ? p.bio.Appoint() : p.bio.Recall())) return false;
            ForgetInstructions(p);
            LeaveScout(p);
            ReleaseWork(p);
            p.firstTask=0;
            p.work = p.bio.commanding ? Work.Command : p.Military ? Work.Ready : Work.Planning;
            ResumeDuty(p);
            return true;
        }
    }
}
