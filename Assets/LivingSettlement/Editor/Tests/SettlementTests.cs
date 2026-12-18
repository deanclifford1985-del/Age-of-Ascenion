using System;
using System.Reflection;
using NUnit.Framework;

namespace Ascension.Tests
{
    public sealed class SettlementTests
    {
        // Test assembly definitions cannot reference the predefined project
        // assemblies directly. Keep the existing M1A assembly boundary intact.
        [TestCase("Careers")]
        [TestCase("Jobs")]
        [TestCase("Skills")]
        [TestCase("Practice")]
        [TestCase("Commitments")]
        [TestCase("Ranking")]
        [TestCase("Harvest")]
        [TestCase("Construction")]
        [TestCase("Exploration")]
        [TestCase("Integration")]
        [TestCase("Orders")]
        [TestCase("Control")]
        [TestCase("Utility")]
        [TestCase("Equipment")]
        [TestCase("Crossing")]
        [TestCase("Tactics")]
        [TestCase("Officers")]
        [TestCase("FieldService")]
        [TestCase("Combat")]
        [TestCase("CombatStats")]
        [TestCase("Tiers")]
        [TestCase("Distribution")]
        [TestCase("Manufacturing")]
        [TestCase("Workshops")]
        [TestCase("Artisan")]
        [TestCase("Encounters")]
        [TestCase("Reports")]
        [TestCase("Knowledge")]
        [TestCase("Clearing")]
        [TestCase("Courses")]
        [TestCase("Inheritance")]
        [TestCase("ServiceSaves")]
        [TestCase("Welcome")]
        [TestCase("Housing")]
        [TestCase("Recruitment")]
        [TestCase("Campfire")]
        [TestCase("Towers")]
        [TestCase("Upgrades")]
        [TestCase("Facilities")]
        [TestCase("Production")]
        [TestCase("Food")]
        public void Crownmere(string group)
        {
            var checks = Type.GetType("Ascension.Settlers.QualityChecks, Assembly-CSharp-Editor", true);
            try
            {
                string report = (string)checks.GetMethod("RunGroup").Invoke(null, new object[] { group });
                StringAssert.Contains("passed, 0 failed", report);
                TestContext.WriteLine(report);
            }
            catch (TargetInvocationException error) { Assert.Fail(error.InnerException?.ToString() ?? error.Message); }
        }
    }
}
