using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The numbers of "The Silt Diver, the Moth Lamp and the Button Thief in detail".</summary>
    public sealed class MobSheetTests
    {
        private static string Section([CallerFilePath] string here = "")
        {
            for (var folder = new FileInfo(Path.GetFullPath(here)).Directory; folder != null; folder = folder.Parent)
            {
                string file = Path.Combine(folder.FullName, "docs", "sandbox", "mob-numbers.md");
                if (!File.Exists(file))
                    continue;
                string text = File.ReadAllText(file);
                int first = text.IndexOf("### The Silt Diver, the Moth Lamp", System.StringComparison.Ordinal);
                Assert.GreaterOrEqual(first, 0, "The part in detail is missing.");
                return text.Substring(first);
            }
            Assert.Ignore("The sources are not here, so there is no sheet to compare with.");
            return null;
        }

        private static float Said(string pattern)
        {
            Match match = Regex.Match(Section(), pattern);
            Assert.IsTrue(match.Success, $"The sheet no longer says: {pattern}");
            return float.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        }

        [Test]
        public void TheSiltDiversNumbers()
        {
            Assert.AreEqual(Said(@"Hears digging \| (\d+)"), SiltDiver.DiggingHeard);
            Assert.AreEqual(Said(@"stays about there for (\d+) s"), DigHearing.LastsFor);
            Assert.AreEqual(Said(@"It hurts for ([\d.]+) s"), Burst.LastsFor, 0.001);
            Assert.AreEqual(Said(@"(\d+) wide and \d+ high from the top"), SiltDiver.BurstWide);
            Assert.AreEqual(Said(@"wide and (\d+) high from the top"), Mob.Of(MobKind.SiltDiver).AttackFar);
            Assert.AreEqual(Said(@"within (\d+) across of its own"), SiltDiver.BurstWide / 2);
            Assert.AreEqual(Said(@"for its rest of ([\d.]+) s"), Mob.Of(MobKind.SiltDiver).Rest);
            Assert.AreEqual(Said(@"the heavy hit,\*\* (\d+) in stage 2"), Mob.Of(MobKind.SiltDiver).HeavyHit);
        }

        [Test]
        public void TheMothLampsNumbers()
        {
            Mob moth = Mob.Of(MobKind.MothLamp);
            Assert.AreEqual(Said(@"stops (\d+) before a lamp"), MothLamp.KeepsOffLamps);
            Assert.AreEqual(Said(@"healing player within (\d+)"), moth.Sight);
            Assert.AreEqual(Said(@"lit lamp within (\d+)"), MothLamp.LampSight);
            Assert.AreEqual(Said(@"A \*\*player\*\* is within (\d+)"), moth.AttackFar);
            Assert.AreEqual(Said(@"(\d+) degrees apart"), MothLamp.ApartDegrees);
            Assert.AreEqual(Said(@"(\d+) moths, \d+ degrees apart"), MothLamp.Moths);
            Assert.AreEqual(Said(@"a circle ([\d.]+) across"), moth.ShotWidth, 0.001);
            Assert.AreEqual(Said(@"After (\d+) Blocks"), moth.AttackFar);
        }

        [Test]
        public void TheButtonThiefsNumbers()
        {
            Assert.AreEqual(Said(@"gets up ([\d.]+) s after"), ThiefMind.GetsUpAfter, 0.001);
            Assert.AreEqual(Said(@"all the same, for (\d+) s"), ThiefMind.RunsOffFor);
            Assert.AreEqual(Said(@"Rests (\d+) s"), ThiefMind.RestsFor);
            Assert.AreEqual(Said(@"one kind at random, never a favourite, (\d+) of it"), ButtonThief.MaterialTaken);
            Assert.AreEqual(Said(@"so (\d+) in stage 2, but never"),
                ButtonThief.MobsWorthOfCoins * Mob.Of(MobKind.ButtonThief).Coins);
            Assert.AreEqual(Said(@"After (\d+) s it gives up"), ButtonThief.GivesUpAfter);
        }

        [TestCase(MobKind.Trundler, false)]
        [TestCase(MobKind.WickSnipper, false)]
        [TestCase(MobKind.Downpipe, false)]
        [TestCase(MobKind.SiltDiver, false)]
        [TestCase(MobKind.MothLamp, true)]
        [TestCase(MobKind.ButtonThief, true)]
        public void MobsOfTheDarkNeverComeOnTheLitSurface(MobKind kind, bool dark)
        {
            Mob mob = Mob.Of(kind);
            Assert.AreEqual(dark, mob.IsOfTheDark);
            Assert.AreEqual(!dark, mob.MayComeIn(MobPlace.LitSurface));
            Assert.IsTrue(mob.MayComeIn(MobPlace.DimOrUnderground) && mob.MayComeIn(MobPlace.Deep));
        }

        [Test]
        public void EachAppearsWhereItGetsAbout()
        {
            var world = Drawing.Hall(80, 16);
            world[new Spot(40, 1)] = new Block(BlockKind.Silt);
            world[new Spot(41, 1)] = new Block(BlockKind.Silt);
            var players = new[] { new PlayerThere(Drawing.On(20, 1).Body, MobPlace.Deep) };

            bool MayAppear(MobKind kind, Spot at) =>
                MobSpawning.MayAppear(world, Mob.Of(kind), at, players, new Body[0], new Spot[0]);

            Assert.IsTrue(MayAppear(MobKind.SiltDiver, new Spot(40, 1)), "In the silt.");
            Assert.IsFalse(MayAppear(MobKind.SiltDiver, new Spot(40, 2)), "Not on it.");
            Assert.IsTrue(MayAppear(MobKind.MothLamp, new Spot(40, 6)), "In the air.");
            Assert.IsFalse(MayAppear(MobKind.MothLamp, new Spot(40, 1)));
            Assert.IsTrue(MayAppear(MobKind.ButtonThief, new Spot(38, 1)), "On its feet.");
            Assert.IsFalse(MayAppear(MobKind.ButtonThief, new Spot(38, 6)));
        }
    }
}
