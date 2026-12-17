using System;
using System.Collections.Generic;
using static System.Math;
using static AgeOfAscension.Progression.HeroOffers;

namespace Ascension.Settlers
{
    // Values are persisted in saved matches. Keep the numeric values stable across careers and saved matches.
    public enum Job { Idle, Lumber, Gatherer, Builder, Scout, Farmer, Fisher, Miner, Melee, Archer, Caster, Centaur, Harvester, Hunter }
    public enum Nation { Crown, Grove }
    public enum Hero { None, Mira, Michael, Elara, Orin, Thorn, Ilyon }
    public enum Deed { Discovery, Hold, Interrupt, Escort, ProtectGrove, Save, Objective }

    [Serializable]
    public sealed class OfferCheck
    {
        public int level, chance, roll;
        public Hero hero;
        public bool offered, declined;
    }

    [Serializable]
    public sealed partial class Career
    {
        public int id, potential, xp, strength, agility, wisdom, intelligence, leadership, constitution,
            dexterity, willpower, loyalty = 75, stars, scoutRemainder;
        public string name;
        public Nation nation;
        public Job job;
        public int[] training = new int[TradeCount];
        public List<string> names = new List<string>();
        public List<string> deeds = new List<string>();
        public List<Job> history = new List<Job>();
        public List<OfferCheck> checks = new List<OfferCheck>();
        public List<int> earned = new List<int>();
        public bool nominated, dead, commanding;
        public Hero title, offer, preference = Hero.Mira;
        public int epicFailures, legendaryFailures;
        public const int XpPerLevel=100;
        public int Level => 1 + xp / XpPerLevel;
        public int LevelXp => xp%XpPerLevel;
        public int Skill(Job role) => Min(100, training[(int)role] / 8);
        public int SkillNow => Skill(job);
        // Hero thresholds still use earned practice, including historical
        // grants. Natural aptitude cannot unlock a promotion.
        public int EligibilitySkill => job==Job.Harvester?Max(SkillNow,BestFoodPractice):SkillNow;
        public string DisplayName => title == Hero.None ? name : Council.Name(title);
        public int Capacity => commanding ? Seats[stars] : 0;
        static readonly int[] Seats = { 0, 8, 16, 24, 36 };
        static readonly int[] Targets = { 0, 0, 2, 5, 9 };

        public int Count(Deed kind)
        {
            string prefix = kind + "/";
            int count = 0;
            foreach (string id in deeds)
                if (id.StartsWith(prefix, StringComparison.Ordinal)) count++;
            return count;
        }

        internal int CommandLevel => (stars+1)*5;
        internal int CommandLeadership => 35+15*stars;
        internal int CommandObjectives => stars<4 ? Targets[stars+1] : 0;
        public bool CanPromote => !dead && stars < 4 && Level >= CommandLevel
            && leadership >= CommandLeadership && Count(Deed.Objective) >= CommandObjectives;

        public bool Appoint()
        {
            if (!CanPromote) return false;
            stars++;
            commanding = true;
            return true;
        }

        public bool StandDown()
        {
            if (!commanding || dead) return false;
            commanding = false;
            return true;
        }

        public bool Recall()
        {
            if (dead || commanding || stars == 0) return false;
            commanding = true;
            return true;
        }

        public void Contribute(Job trade, int amount, Council council)
        {
            // Food credit must identify a method so a delivery can never be counted twice.
            if (dead || trade is Job.Idle or Job.Harvester || (uint)trade>=TradeCount || amount <= 0) return;
            int originalLevel = Level;
            int prior = CreditPractice(trade,amount);
            xp += amount;
            int gain = (prior + amount) / 54 - prior / 54;
            switch (trade)
            {
                case Job.Lumber:   strength += gain; agility += gain; break;
                case Job.Gatherer: wisdom += gain; intelligence += gain; break;
                case Job.Builder:  agility += gain; intelligence += gain; break;
                case Job.Scout:    intelligence += gain; break;
                case Job.Farmer:   wisdom += gain; constitution += gain; break;
                case Job.Fisher:   dexterity += gain; wisdom += gain; break;
                case Job.Hunter:   agility += gain; dexterity += gain; break;
                case Job.Miner:    strength += gain; constitution += gain; break;
            }
            strength = Min(strength, 100);
            agility = Min(agility, 100);
            wisdom = Min(wisdom, 100);
            intelligence = Min(intelligence, 100);
            dexterity = Min(dexterity, 100);
            constitution = Min(constitution, 100);
            leadership = Min(100, leadership + Level - originalLevel);
            if (!nominated || title != Hero.None || council.ranked) return;
            for (int level = 5; level <= 20; level += 5)
                if (originalLevel < level && level <= Level) earned.Add(level);
            council.Evaluate(this);
        }

        public void Survey(int newlySeen, Council council)
        {
            scoutRemainder += newlySeen;
            Contribute(Job.Scout, scoutRemainder / 12, council);
            scoutRemainder %= 12;
        }
    }

    [Serializable]
    public sealed class Council
    {
        public int seed = 120091, luck = 50, development = 60;
        public bool ranked;
        public int[] slots = new int[2], meter = new int[2];
        public bool[] offered = new bool[2];
        public List<Hero> identities = new List<Hero>();
        public float lastMeter = -31, unlockLegendary;
        public int[] pendingFor = new int[2];

        public static string Name(Hero h) => h switch
        {
            Hero.Elara => "Elara Venn", Hero.Orin => "Orin Stormglass",
            Hero.Thorn => "Thorn Ashstride", Hero.Ilyon => "Ilyon of the Rain",
            Hero.Mira => "Mira Wayfinder", Hero.Michael => "Michael the Archangel",
            _ => ""
        };

        public static bool Legendary(Hero hero) =>
            hero == Hero.Michael || hero == Hero.Orin || hero == Hero.Ilyon;

        public static Hero[] Paths(Nation nation) => nation == Nation.Crown ? Crown : Grove;
        static readonly Hero[] Crown = { Hero.Mira, Hero.Michael, Hero.Elara, Hero.Orin };
        static readonly Hero[] Grove = { Hero.Mira, Hero.Michael, Hero.Thorn, Hero.Ilyon };

        public bool Nominate(Career p, bool value, IEnumerable<Person> people)
        {
            if (p.dead || p.title != Hero.None || p.offer != Hero.None || p.nominated == value) return false;
            int total = 0;
            foreach (var other in people) if (other.bio.nominated) total++;
            if (value && total >= 3) return false;
            p.nominated = value;
            return true;
        }

        static int Index(Hero h) => Legendary(h) ? 1 : 0;
        public int Chance(Career p, Hero hero)
        {
            bool legendary = Legendary(hero);
            int a = hero switch
            {
                Hero.Mira or Hero.Ilyon => p.wisdom, Hero.Michael => p.willpower,
                Hero.Orin => p.intelligence, _ => p.leadership
            };
            int b = hero switch
            {
                Hero.Elara => p.constitution, Hero.Michael => p.leadership, Hero.Orin => p.wisdom,
                Hero.Ilyon => p.intelligence, _ => p.agility
            };
            return ChanceBasisPoints(legendary, luck, development, p.EligibilitySkill, p.potential, a, b,
                ranked ? 0 : legendary ? p.legendaryFailures : p.epicFailures);
        }

        // Empty explanation means eligible. Check the selected identity, never a random alternative.
        public string Requirement(Career p, Hero h, int threshold = 0)
        {
            if (p.dead || p.title != Hero.None) return "Unavailable";
            if (Array.IndexOf(Paths(p.nation), h) < 0) return "Different faction";
            int index = Index(h);
            if (identities.Contains(h)) return "Already appeared this match";
            if (slots[index] != 0 || pendingFor[index] != 0 || ranked && offered[index]) return "Slot taken";
            bool legend = Legendary(h);
            if (!MeetsTraining(legend, threshold > 0 ? threshold : p.Level, p.EligibilitySkill, p.potential))
                return legend ? "Needs Lv 10, skill 60, potential 55" : "Needs Lv 5, skill 35, potential 30";
            switch (h)
            {
                case Hero.Mira:
                    if (p.job != Job.Scout && p.job != Job.Harvester && p.job != Job.Builder)
                        return "Scout, harvest or build";
                    if (p.Count(Deed.Discovery) < 3) return "Resolve three discovery types";
                    break;
                case Hero.Michael:
                    if (p.Count(Deed.Save) < 5 || p.Count(Deed.Objective) < 2) return "Save 5 allies across 2 defenses";
                    break;
                case Hero.Elara:
                    if (!p.commanding && p.job != Job.Melee) return "Melee or General";
                    if (p.Count(Deed.Hold) < 1) return "Hold a contested site for 30 s";
                    break;
                case Hero.Thorn:
                    if (!p.commanding && p.job != Job.Centaur) return "Centaur or General";
                    if (p.Count(Deed.Escort) < 3) return "Escort 3 civilians to safety";
                    break;
                case Hero.Orin:
                    if (p.job != Job.Caster || p.Count(Deed.Interrupt) < 2) return "Caster, interrupt 2 casts";
                    break;
                case Hero.Ilyon:
                    if (p.job != Job.Caster || p.Count(Deed.ProtectGrove) < 2) return "Caster, repel 2 attacks";
                    break;
            }
            return "";
        }

        // A match, person and threshold always produce the same unbiased check.
        int Draw(int id, int level)
        {
            uint x = unchecked((uint)(seed * 1664525 + id * 7919 + level * 1013904223));
            do
            {
                x = unchecked(x + 0x9E3779B9u);
                x ^= x >> 16; x = unchecked(x * 0x7feb352du);
                x ^= x >> 15; x = unchecked(x * 0x846ca68bu);
                x ^= x >> 16;
            } while (x >= 4294960000u);
            return (int)(x % 10000);
        }

        internal void Evaluate(Career p)
        {
            if (ranked || p.dead || !p.nominated) return;
            while (p.earned.Count > 0 && p.offer == Hero.None && p.title == Hero.None)
            {
                int level = p.earned[0];
                p.earned.RemoveAt(0);
                var h = p.preference;
                if (p.checks.Exists(c => c.level == level) || Requirement(p, h, level) != "") continue;
                int failed = Legendary(h) ? p.legendaryFailures : p.epicFailures;
                var check = new OfferCheck { level = level, hero = h, roll = Draw(p.id, level), chance = Chance(p, h) };
                p.checks.Add(check);
                check.offered = CasualOffer(level, failed, check.chance, check.roll);
                if (check.offered) Offer(p, h);
                else if (Legendary(h)) p.legendaryFailures++;
                else p.epicFailures++;
            }
        }

        void Offer(Career p, Hero hero)
        {
            p.offer = hero;
            pendingFor[Index(hero)] = p.id;
            offered[Index(hero)] = true;
        }

        public bool Resolve(Career p, bool accept)
        {
            Hero h = p.offer;
            int i = Index(h);
            if (p.dead || h == Hero.None || pendingFor[i] != p.id || slots[i] != 0) return false;
            pendingFor[i] = 0;
            p.offer = Hero.None;
            if (accept)
            {
                p.title = h;
                p.names.Add(Name(h));
                p.nominated = false;
                p.earned.Clear();
                slots[i] = p.id;
                identities.Add(h);
            }
            else
            {
                if (!ranked) p.checks[p.checks.Count - 1].declined = true;
                Evaluate(p);
            }
            return true;
        }

        // The caller supplies a verified, distinct encounter identifier. Combat
        // validation belongs to the future objective system, outside the civilian loop.
        public bool Record(Career p, Deed kind, string identifier, float matchTime)
        {
            string key = kind + "/" + identifier;
            if (p.dead || string.IsNullOrEmpty(identifier) || p.deeds.Contains(key)) return false;
            p.deeds.Add(key);
            if (!ranked || !p.nominated || p.offer != Hero.None || matchTime - lastMeter < 30) return true;
            var h = p.preference;
            var qualifying = h switch
            {
                Hero.Elara => Deed.Hold, Hero.Thorn => Deed.Escort, Hero.Orin => Deed.Interrupt,
                Hero.Ilyon => Deed.ProtectGrove, Hero.Michael => Deed.Save, _ => Deed.Discovery
            };
            if (kind != qualifying || Requirement(p, h) != "") return true;
            lastMeter = matchTime;
            int i = Index(h);
            meter[i] = RankedCredit(meter[i], Chance(p, h));
            if (meter[i] == 100000) Offer(p, h);
            return true;
        }

        public void Retire(Career p, float matchTime)
        {
            if (p.dead) return;
            p.dead = true;
            p.nominated = p.commanding = false;
            if (p.offer != Hero.None) pendingFor[Index(p.offer)] = 0;
            p.offer = Hero.None;
            if (p.title == Hero.None) return;
            if (Legendary(p.title)) { slots[1] = -1; unlockLegendary = matchTime + 120; }
            else slots[0] = 0;
        }

        public void Tick(float matchTime)
        {
            if (slots[1] == -1 && matchTime >= unlockLegendary) slots[1] = 0;
        }
    }
}
