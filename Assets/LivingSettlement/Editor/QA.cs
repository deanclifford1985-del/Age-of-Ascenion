using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AgeOfAscension.Progression;
#if UNITY_EDITOR
using UnityEngine;
#else
using System.Text.Json;
#endif

namespace Ascension.Settlers
{
    // Execute the same checks against the production systems in Unity and on the
    // pinned Editor's bundled .NET SDK. Only the JSON reader differs on the CLI.
    public static partial class QualityChecks
    {
        static List<string> log;
        static void Check(bool pass, string test)
        {
            if (!pass) throw new InvalidOperationException("FAIL " + test + "\n" +
                string.Join("\n", log.Where(line => line.StartsWith("MEASURE", StringComparison.Ordinal))));
            log.Add("PASS " + test);
        }

        static string Write<T>(T obj)
        {
#if UNITY_EDITOR
            return JsonUtility.ToJson(obj);
#else
            return JsonSerializer.Serialize(obj, new JsonSerializerOptions { IncludeFields = true, IgnoreReadOnlyProperties = true });
#endif
        }

        static T Read<T>(string json)
        {
#if UNITY_EDITOR
            return JsonUtility.FromJson<T>(json);
#else
            return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { IncludeFields = true });
#endif
        }

        public static string RunAll() => RunGroup("All");

        public static string RunGroup(string name)
        {
            log = new List<string>();
            if (name == "All" || name == "Careers") { Careers(); Service(); }
            if (name == "All" || name == "Jobs") Jobs();
            if (name == "All" || name == "Skills") Skills();
            if (name == "All" || name == "Practice") PracticeChecks();
            if (name == "All" || name == "Commitments") Commitments();
            if (name == "All" || name == "Ranking") Ranking();
            if (name == "All" || name == "Harvest") Harvest();
            if (name == "All" || name == "Construction") Construction();
            if (name == "All" || name == "Exploration") Exploration();
            if (name == "All" || name == "Integration") { Integration(); Rations(); Founding(); }
            if (name == "All" || name == "Orders") Orders();
            if (name == "All" || name == "Control") ControlChecks();
            if (name == "All" || name == "Utility") UtilityChecks();
            if (name == "All" || name == "Equipment") EquipmentChecks();
            if (name == "All" || name == "Workshops") WorkshopChecks();
            if (name == "All" || name == "Artisan") ArtisanChecks();
            if (name == "All" || name == "Manufacturing") CheckForge();
            if (name == "All" || name == "Distribution") CheckDistribution();
            if (name == "All" || name == "Tiers") CheckTiers();
            if (name == "All" || name == "CombatStats") CombatStatsChecks();
            if (name == "All" || name == "Combat") CombatChecks();
            if (name == "All" || name == "FieldService") VerifyService();
            if (name == "All" || name == "Officers") CheckRank();
            if (name == "All" || name == "Tactics") TestOrders();
            if (name == "All" || name == "Crossing") CrossingChecks();
            if (name == "Scale") PopulationChecks();
            if (name == "All" || name == "Encounters") Encounters();
            if (name == "All" || name == "Reports") Reports();
            if (name == "All" || name == "Knowledge") Knowledge();
            if (name == "All" || name == "Clearing") Clearing();
            if (name == "All" || name == "Production") Production();
            if (name == "All" || name == "Food") Food();
            if (name == "All" || name == "Facilities") Facilities();
            if (name == "All" || name == "Welcome") Welcome();
            if (name == "All" || name == "Housing") Housing();
            if (name == "All" || name == "Recruitment") Recruitment();
            if (name == "All" || name == "Campfire") Campfire();
            if (name == "All" || name == "Towers") Towers();
            if (name == "All" || name == "Upgrades") Upgrades();
            if (name == "All" || name == "Courses") Courses();
            if (name == "All" || name == "Inheritance") InheritanceChecks();
            if (name == "All" || name == "ServiceSaves") ServiceSaves();
            if (log.Count == 0) throw new ArgumentException("No checks found for " + name);
            return log.Count(s => s.StartsWith("PASS", StringComparison.Ordinal)) + " passed, 0 failed\n" + string.Join("\n", log);
        }

        static partial void Jobs();
        static partial void Harvest();
        static partial void Construction();
        static partial void Exploration();
        static partial void Integration();
        // Historical component fixtures isolate events such as switching
        // midway through the first load. Represent a worker whose old job
        // predates the timer. Verify the same change fails under a real lock.
        // Commitments, endurance and timed openings use Issue directly.
        static void Assign(Settlement s, int id, Job job)
        {
            Person p=s.Find(id);
            if(p!=null && s.DutyLeft(p)>0 && job!=p.Role)
            {
                if(s.Issue(id,CivilianOrder.AssignRole,job))throw new Exception("Commitment bypass");
                p.dutyUntil=0;
            }
            if (!s.Issue(id, CivilianOrder.AssignRole, job)) throw new Exception("Role assignment failed " + id + " " + job);
        }

        static void Careers()
        {
            var s = new Settlement();
            s.Found(Nation.Crown, false);
            Check(!s.Found(Nation.Crown, false) && s.people.Count == 5 && s.people.All(p => p.Role == Job.Idle)
                  && s.people.Select(p => p.Id).Distinct().Count() == 5 && s.people.Select(p => p.Name).Distinct().Count() == 5,
                  "Five unique idle founders, no duplicate start");
            var other = new Settlement();
            other.Found(Nation.Grove, true);
            Check(s.people.Select(p => p.bio.potential).SequenceEqual(other.people.Select(p => p.bio.potential)),
                "Same potential distribution for both factions and banks");
            int changed = 0;
            s.RoleChanged += (id, job) => { if (id == 1 && s.Find(1).Role == job) changed++; };
            Assign(s, 1, Job.Lumber);
            var b = s.Find(1).bio;
            int potential = b.potential;
            b.Contribute(Job.Lumber, 110, s.council,41250);
            Assign(s, 1, Job.Harvester);
            b.Contribute(Job.Gatherer, 54, s.council,20250);
            Assign(s, 1, Job.Builder);
            b.Contribute(Job.Builder, 54, s.council,10800);
            Assign(s, 1, Job.Scout);
            b.Survey(648, s.council);
            Check(changed == 4 && b.history.Count == 5 && b.xp == 272 && b.Level == 3 && b.potential == potential
                && b.strength == 51 && b.agility == 60 && b.wisdom == 47 && b.intelligence == 81 && b.leadership==32 && b.Skill(Job.Lumber)==10,
                "Role events, attributes, XP and retained career skills");
            Check(Enum.GetValues(typeof(CivilianOrder)).Cast<CivilianOrder>().Where(k => k != CivilianOrder.AssignRole)
                .All(k => !s.Issue(1, k)) && !s.Issue(1, CivilianOrder.AssignRole, Job.Melee)
                && !s.Issue(99, CivilianOrder.AssignRole, Job.Lumber) && b.history.Count == 5,
                "Direct move, waypoint, harvest, scout, build and target-tree orders denied");
            var council = s.council;
            Check(council.Nominate(b, true, s.people) && council.Nominate(s.Find(2).bio, true, s.people)
                  && council.Nominate(s.Find(3).bio, true, s.people) && !council.Nominate(s.Find(4).bio, true, s.people),
                  "Three nomination slots");
            foreach (var type in new[] { "Berries", "Chest", "Fish", "Fish" }) council.Record(b, Deed.Discovery, type, 0);
            Check(b.Count(Deed.Discovery) == 3 && HeroOffers.ChanceBasisPoints(true, 50, 60, 80, 70, 75, 75, 0) == 2390
                && HeroOffers.RankedCredit(0,2390) == 24780 && HeroOffers.CasualOffer(20,2,1,9999),
                "Distinct deeds, Orin odds, ranked credit and level 20 guarantee");
            b.Contribute(Job.Scout, 1800, council,360000);
            Check(b.offer == Hero.Mira && b.checks[0].level == 5, "Crossed thresholds processed in order until offer");
            var copy = Read<Settlement>(Write(s));
            var persisted = copy.Find(1).bio;
            Check(persisted.checks.Count == b.checks.Count && persisted.checks[0].roll == b.checks[0].roll
                  && copy.council.Resolve(persisted, true) && !copy.council.Resolve(persisted, true)
                  && persisted.title == Hero.Mira && persisted.xp == b.xp && persisted.names[0] == "Ada" && persisted.stars == 0,
                  "Saved offer accepted once, person retained independently of rank");
            int failures = b.epicFailures;
            int checks = b.checks.Count;
            council.Resolve(b, false);
            Check(b.checks[checks - 1].declined && b.epicFailures == failures + b.checks.Skip(checks).Count(c => !c.offered)
                && b.checks.Select(t => t.level).Distinct().Count() == b.checks.Count, "Decline consumes one window with no failure bonus");
            persisted.leadership=80;
            Check(!copy.ChangeCommand(1,false,true) && persisted.Capacity==0 && persisted.militaryXP==0 &&
                copy.Find(1).Role==Job.Scout && persisted.title==Hero.Mira && persisted.stars==0,
                "Civilian levels and titles never qualify for command stars");
        }
    }
}
