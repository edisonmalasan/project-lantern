using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>The Hill Ram, held to docs/sandbox/meadow-mobs.md (#70).</summary>
    public sealed class HillRamTests
    {
        private static Mob Ram => Mob.Of(MobKind.HillRam);

        private static string Sheet => Sheets.Read("docs/sandbox/meadow-mobs.md");

        private static float Said(string pattern, int group = 1)
        {
            Match match = Regex.Match(Sheet, pattern);
            Assert.IsTrue(match.Success, $"The sheet no longer says: {pattern}");
            return float.Parse(match.Groups[group].Value, System.Globalization.CultureInfo.InvariantCulture);
        }

        // ---- The sheet

        [Test]
        public void ItsLineInTheTable()
        {
            string[] row = Sheets.Table(Sheet, "## The numbers").Single(line => line[0] == "Hill Ram");
            var rush = (RushShape)Ram.Attack;

            Assert.AreEqual((int)Said(@"Hill Ram (\d+),"), (int)MobKind.HillRam);
            Assert.AreEqual(("Hill Ram", 1), (Ram.Name, Ram.Stage));
            Assert.AreEqual($"{Ram.Health} ({Ram.Hits})", row[3]);
            Assert.AreEqual($"{Ram.Hit}", row[4]);
            Assert.AreEqual(System.FormattableString.Invariant($"{Ram.Width} × {Ram.Height}, its oak {Ram.Above} more"), row[5]);
            Assert.AreEqual(System.FormattableString.Invariant($"{Ram.Speed}"), row[6]);
            Assert.AreEqual(System.FormattableString.Invariant($"{Ram.Warning}"), row[7]);
            Assert.AreEqual(System.FormattableString.Invariant($"{Ram.Rest}; after a wall {Ram.RestAfterWall}"), row[8]);
            Assert.AreEqual(System.FormattableString.Invariant($"{Ram.Sight}"), row[9]);
            Assert.AreEqual(System.FormattableString.Invariant($"Runs {rush.Far} at {rush.Speed}"), row[10]);
            Assert.AreEqual(MobMoves.Walks, Ram.Moves);
            Assert.IsFalse(Ram.IsOfTheDark);
            Assert.IsTrue(Ram.HoldsThread);
        }

        [Test]
        public void WhatItDrops()
        {
            Assert.AreEqual((ItemKind.MossWool, ItemKind.RootHorn, ItemKind.HardHead), (Ram.Material, Ram.Second, Ram.Special));
            Assert.AreEqual(4, Ram.Coins);
            Assert.AreEqual(Odds.OfSpecial(Rarity.Ticking), MobDrops.LinesOf(MobKind.HillRam).Last().Odds, "1 in 10");
        }

        // ---- It stays above ground

        [Test]
        public void WithItsOakItNeedsFourRows()
        {
            Assert.AreEqual(4, Ram.Rows);
            World world = Hall(20, 8);
            Assert.IsTrue(MobWalking.CanStand(world, Ram, new Spot(5, 1)));
            world[new Spot(6, 4)] = new Block(BlockKind.Stone);
            Assert.IsFalse(MobWalking.CanStand(world, Ram, new Spot(5, 1)), "3.5 Blocks of height");
            world[new Spot(6, 4)] = default;
            world[new Spot(6, 5)] = new Block(BlockKind.Stone);
            Assert.IsTrue(MobWalking.CanStand(world, Ram, new Spot(5, 1)));
        }

        [TestCase(4, RushEnd.Wall)]
        [TestCase(5, RushEnd.Far)]
        public void ItsOakStopsARushUnderABranch(int row, RushEnd end)
        {
            World world = Hall(40, 10);
            world[new Spot(12, row)] = new Block(BlockKind.Stone);
            var rush = new Rush(Ram, new Body(5, 2, Ram.Width, Ram.Height), right: true);

            Assert.AreEqual(end, rush.Passes(world, 2));
        }

        [TestCase(4, false)]
        [TestCase(5, true)]
        public void ItsWayLeadsOnlyWhereItsOakFits(int roof, bool reaches)
        {
            World world = Hall(40, 12);
            for (int x = 12; x < 30; x++)
                world[new Spot(x, roof)] = new Block(BlockKind.Stone);
            MobWay way = MobWalking.Way(world, Ram, new Spot(5, 1), new Body(20.5f, 2, 1, 2));

            Assert.AreEqual(reaches, way.Reaches);
            Assert.IsTrue(MobWalking.CanStand(world, Ram, way.Next), "It goes nowhere it cannot be.");
        }

        [Test]
        public void AMobOneHighStillNeedsTwoFreeRowsToGoThrough()
        {
            // Its hop needs the room above it.
            World world = Hall(40, 12);
            for (int x = 12; x < 20; x++)
                for (int y = 2; y < 12; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);

            Assert.IsFalse(MobWalking.Way(world, Mob.Of(MobKind.Gulp), new Spot(5, 1), new Body(25.5f, 2, 1, 2)).Reaches);
        }

        // ---- After the rush

        [Test]
        public void ItRestsLongerAfterSomethingSolid()
        {
            Assert.AreEqual(Ram.Rest, Ram.RestAfter(RushEnd.Far));
            Assert.AreEqual(Ram.RestAfterWall, Ram.RestAfter(RushEnd.Wall));
            Assert.AreEqual(Ram.RestAfterWall, Ram.RestAfter(RushEnd.Gap), "The Trundler's rule: in a ditch too.");
        }

        // ---- Calm

        private static Temper Calm() => new Temper(inTheDark: false, Ram.StampsFor);

        private static void Sees(Temper temper, double seconds, bool sees = true) =>
            temper.Passes(seconds, sees, hasAWay: true, inTheDark: false);

        [Test]
        public void ItStampsFirstAndIsCrossIfYouStay()
        {
            Assert.AreEqual(Said(@"stamps for (\d+) s"), (float)Ram.StampsFor);
            Temper temper = Calm();
            Sees(temper, 5, sees: false);
            Assert.AreEqual((false, false), (temper.IsCross, temper.IsStamping));

            Sees(temper, 0.1);
            Assert.AreEqual((false, true), (temper.IsCross, temper.IsStamping), "It looks up.");
            Sees(temper, 0.9);
            Assert.IsFalse(temper.IsCross);
            Sees(temper, 0.2);
            Assert.AreEqual((true, false), (temper.IsCross, temper.IsStamping));
        }

        [Test]
        public void WhoHasGoneWhenItHasStampedIsLeftAlone()
        {
            Temper temper = Calm();
            Sees(temper, 0.1);
            Sees(temper, 0.5, sees: false);
            Assert.IsTrue(temper.IsStamping, "It goes on stamping.");
            Sees(temper, 0.6, sees: false);
            Assert.AreEqual((false, false), (temper.IsCross, temper.IsStamping));

            // The next one has the whole second again.
            Sees(temper, 0.1);
            Sees(temper, 0.8);
            Assert.IsFalse(temper.IsCross);
        }

        [Test]
        public void WhoComesBackInTimeStillCounts()
        {
            Temper temper = Calm();
            Sees(temper, 0.1);
            Sees(temper, 0.5, sees: false);
            Sees(temper, 0.6);

            Assert.IsTrue(temper.IsCross);
        }

        [Test]
        public void WhenTheDarkFallsWhileItStampsItStampsNoMore()
        {
            Temper temper = Calm();
            Sees(temper, 0.1);
            temper.Passes(0.5, sees: false, hasAWay: true, inTheDark: true);
            Assert.AreEqual((false, false), (temper.IsCross, temper.IsStamping), "It sees nobody.");

            Sees(temper, 0.1);
            temper.Passes(0.5, sees: true, hasAWay: false, inTheDark: true);
            Assert.AreEqual((false, false), (temper.IsCross, temper.IsStamping), "It cannot get there.");
        }

        [Test]
        public void AHitMakesItCrossAtOnce()
        {
            Temper temper = Calm();
            Sees(temper, 0.1);
            temper.Hit();

            Assert.AreEqual((true, false), (temper.IsCross, temper.IsStamping));
        }

        // ---- Its own oak

        [Test]
        public void TheOakGivesAcornsTheFirstTwoTimes()
        {
            Match said = Regex.Match(Sheet, @"shakes (\d+) to (\d+) acorns");
            Assert.AreEqual((int.Parse(said.Groups[1].Value), int.Parse(said.Groups[2].Value)), (OwnOak.LeastAcorns, OwnOak.MostAcorns));
            StringAssert.Contains("the first two times", Sheet);
            Assert.AreEqual(2, OwnOak.Times);

            var least = new OwnOak();
            var low = new Rolls(below => 0);
            Assert.AreEqual((2, 2, 0, 0), (least.Shake(low), least.Shake(low), least.Shake(low), least.Shake(low)));
            var most = new OwnOak();
            var high = new Rolls(below => below - 1);
            Assert.AreEqual((4, 4, 0), (most.Shake(high), most.Shake(high), most.Shake(high)));
        }

        // ---- A weak back

        [TestCase(10, false, 10)]
        [TestCase(10, true, 15)]
        [TestCase(20, true, 30)]
        [TestCase(5, true, 8)]
        public void ItsBareBackTakesHalfAsMuchAgain(int damage, bool fromBehind, int takes)
        {
            StringAssert.Contains("Its bare back is weak: half as much again", Sheet);
            Assert.AreEqual(takes, Ram.DamageFrom(damage, fromBehind));
        }

        [Test]
        public void OthersTakeTheSameFromBehind() => Assert.AreEqual(10, Mob.Of(MobKind.Gulp).DamageFrom(10, fromBehind: true));

        // ---- Two rams

        [Test]
        public void ItsRushMeetsAnotherRam()
        {
            World world = Hall(40, 10);
            var rush = new Rush(Ram, new Body(5, 2, Ram.Width, Ram.Height), right: true);
            var other = new Body(12, 2, Ram.Width, Ram.Height);

            rush.Passes(world, 0.1);
            Assert.IsFalse(rush.Meets(other), "Not yet there.");
            rush.Passes(world, 0.4);
            Assert.IsTrue(rush.Meets(other));
            Assert.IsTrue(rush.Meets(other), "As often as it is asked.");
            Assert.IsFalse(rush.Meets(new Body(12, 6, Ram.Width, Ram.Height)), "Above it.");
        }

        [Test]
        public void WhoeverIsStunnedRestsWhateverTheyWereDoing()
        {
            foreach (double before in new[] { 0.0, 0.3, 1.0 })
            {
                MobAttack attack = MobAttack.Of(Ram);
                if (before > 0)
                {
                    attack.Start();
                    attack.Passes(before);
                }
                attack.Stun(Ram.RestAfterWall);

                Assert.AreEqual(AttackPhase.Rest, attack.Phase, $"after {before} s");
                Assert.IsFalse(attack.Passes(2.3), "No strike comes of it.");
                Assert.AreEqual(AttackPhase.Rest, attack.Phase, $"after {before} s");
                attack.Passes(0.2);
                Assert.AreEqual(AttackPhase.Ready, attack.Phase, $"after {before} s");
            }
        }
    }
}
