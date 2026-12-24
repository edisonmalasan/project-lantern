using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>The Gulp and the Lucky Gulp, held to docs/sandbox/meadow-mobs.md.</summary>
    public sealed class GulpTests
    {
        private static readonly MobKind[] Both = { MobKind.Gulp, MobKind.LuckyGulp };
        private static readonly Mob Common = Mob.Of(MobKind.Gulp), Lucky = Mob.Of(MobKind.LuckyGulp);

        private static string Sheet => Sheets.Read("docs/sandbox/meadow-mobs.md");

        private static float Number(string text) => float.Parse(text, System.Globalization.CultureInfo.InvariantCulture);

        private static float Said(string pattern)
        {
            Match match = Regex.Match(Sheet, pattern);
            Assert.IsTrue(match.Success, $"The sheet no longer says: {pattern}");
            return Number(match.Groups[1].Value);
        }

        // ---- The sheet

        [TestCaseSource(nameof(Both))]
        public void ItsLineInTheTable(MobKind kind)
        {
            Mob mob = Mob.Of(kind);
            string[] row = Sheets.Table(Sheet, "## The numbers").Single(line => line[0] == mob.Name);
            Assert.AreEqual((float)kind, Said(mob.Name == "Gulp" ? @"never change\*\*[^:]*: Gulp (\d+)" : @"Lucky Gulp (\d+)"));
            Assert.AreEqual(1, mob.Stage);
            Assert.AreEqual($"{mob.Health} ({mob.Hits})", row[3]);
            Assert.AreEqual(row[4] == "none" ? 0 : Number(row[4]), mob.Hit);
            Assert.AreEqual(FormattableString.Invariant($"{mob.Width} × {mob.Height}"), row[5]);
            Assert.AreEqual(FormattableString.Invariant($"{mob.Speed}, in hops"), row[6]);
            Assert.AreEqual(row[7] == "–" ? 0 : Number(row[7]), mob.Warning);
            Assert.AreEqual(row[8] == "–" ? 0 : Number(row[8]), mob.Rest);
            Assert.AreEqual(Number(row[9]), mob.Sight);
            Assert.AreEqual(MobMoves.Hops, mob.Moves);
            Assert.IsFalse(mob.Walks);
            Assert.IsFalse(mob.IsOfTheDark, "By day too.");
            Assert.IsTrue(mob.HoldsThread);
        }

        [Test]
        public void ItsLeapInTheTable()
        {
            string[] row = Sheets.Table(Sheet, "## The numbers").Single(line => line[0] == "Gulp");
            var leap = (LeapShape)Common.Attack;
            Assert.AreEqual(FormattableString.Invariant($"Leaps {leap.Far} far, {leap.High} high, in {leap.Takes} s"), row[10]);
            Assert.AreEqual(float.PositiveInfinity, leap.LastsFor, "Until it lands.");
            Assert.IsNull(Lucky.Attack);
            Assert.AreEqual(Said(@"at most (\d+) above it"), Leap.MostAbove);
            Assert.AreEqual(Said(@"no ground there down to (\d+) below"), Leap.MostBelow);
        }

        [Test]
        public void ItsHopIsTheSheets()
        {
            HopShape hop = Common.Hop;
            StringAssert.Contains(FormattableString.Invariant(
                $"One hop every {hop.Every:0.0} s: {hop.Air} s in the air, {hop.Ground} s on the ground; {hop.Far} far and {hop.High} high; higher, up to {MobWalking.JumpUp},"), Sheet);
            hop = Lucky.Hop;
            StringAssert.Contains(FormattableString.Invariant(
                $"One hop every {hop.Every:0.0} s, {hop.Air} s of it in the air; {hop.Far} far and {hop.High} high, up to {MobWalking.JumpUp} where"), Sheet);
        }

        // ---- What it ate

        private static List<string[]> Rows => Sheets.Table(Sheet, "| What it ate |");

        private static readonly Dictionary<string, Swallowed> Named = new Dictionary<string, Swallowed>
        {
            ["A flower bed"] = Swallowed.FlowerBed, ["A garden gate"] = Swallowed.GardenGate, ["A stone wall"] = Swallowed.StoneWall,
            ["A beehive"] = Swallowed.Beehive, ["A lamp post"] = Swallowed.LampPost, ["Somebody's lost thing"] = Swallowed.LostThing
        };

        [Test]
        public void TheNumbersOfWhatItAteNeverChange()
        {
            Assert.AreEqual(new[] { "Nothing=0", "FlowerBed=1", "GardenGate=2", "StoneWall=3", "Beehive=4", "LampPost=5", "LostThing=6", "WishingWell=7" },
                Enum.GetValues(typeof(Swallowed)).Cast<Swallowed>().Select(what => $"{what}={(int)what}").ToArray());
        }

        [Test]
        public void WhatItAteIsTheSheets()
        {
            CollectionAssert.AreEqual(Rows.Select(row => Named[row[0]]), GulpInside.All.Select(one => one.What));
            foreach (string[] row in Rows)
            {
                GulpInside inside = GulpInside.Of(Named[row[0]]);
                Assert.AreEqual(Number(row[1]), inside.Share, row[0]);
                Match gives = Regex.Match(row[3], @"^(\d+) (.+)$");
                if (inside.What == Swallowed.LostThing)
                    Assert.IsTrue(inside.Gives.IsNothing);
                else
                    Assert.AreEqual((gives.Groups[1].Value, gives.Groups[2].Value),
                        (inside.Gives.Count.ToString(), Item.Of(inside.Gives.Kind).Name.ToLowerInvariant()), row[0]);
                Match health = Regex.Match(row[2], @"(\d+) health");
                Assert.AreEqual(health.Success ? Number(health.Groups[1].Value) : Common.Health, inside.Health, row[0]);
                Match far = Regex.Match(row[2], @"Leaps only (\d+)");
                Assert.AreEqual(far.Success ? Number(far.Groups[1].Value) : 5, inside.Leap.Far, row[0]);
                Assert.AreEqual((3f, 0.7f), (inside.Leap.High, inside.Leap.Takes), row[0]);
                Match pushes = Regex.Match(row[2], @"landing pushes (\d+)");
                Assert.AreEqual(pushes.Success ? Number(pushes.Groups[1].Value) : 0, inside.Pushes, row[0]);
            }
            Assert.AreEqual(100, GulpInside.All.Sum(one => one.Share));
            Assert.Throws<ArgumentOutOfRangeException>(() => GulpInside.Of(Swallowed.Nothing), "No Gulp is empty.");
        }

        [Test]
        public void WhatIsInItIsDrawnByItsShare()
        {
            var drawn = new List<Swallowed>();
            for (int i = 0; i < 100; i++)
                drawn.Add(GulpInside.Draw(new Rolls(below =>
                {
                    Assert.AreEqual(100, below);
                    return i;
                })));
            foreach (GulpInside one in GulpInside.All)
                Assert.AreEqual(one.Share, drawn.Count(what => what == one.What), one.What.ToString());
        }

        [Test]
        public void OtherNumbersOfTheSheet()
        {
            Assert.AreEqual(Said(@"Shines, (\d+) Blocks"), Gulp.LampReach);
            Assert.AreEqual(Said(@"in the air pushes it (\d+)"), Gulp.PushedInTheAir);
            Assert.AreEqual(Said(@"on the ground (\d+) \|"), Gulp.PushedOnGround);
            Assert.AreEqual(Said(@"half a round in ([\d.]+) s"), GardenGate.TurnsIn, 0.001);
            Assert.AreEqual(Said(@"lets (\d+) bees out"), Bee.EachHit);
            Assert.AreEqual(Said(@"bees out: ([\d.]+) s of warning"), Bee.Warning, 0.001);
            Assert.AreEqual(Said(@"they leave ([\d.]+) s apart"), Bee.Apart, 0.001);
            Assert.AreEqual(Said(@"at that moment, (\d+) far"), Bee.Flight.Far);
            Assert.AreEqual(Said(@"far at (\d+) a second"), Bee.Flight.Speed);
            Assert.AreEqual(Said(@"([\d.]+) wide, \d+ damage"), Bee.Flight.Across, 0.001);
            Assert.AreEqual(Said(@"wide, (\d+) damage"), Bee.Hurt);
            Assert.AreEqual(Said(@"A flame within (\d+) sends"), Bee.FlamesKeepOff);
            Assert.AreEqual(Said(@"hops away for (\d+) s"), LuckyRun.HopsFor);
            Assert.AreEqual(Said(@"in the (\d+) s after that"), LuckyRun.SinksFor);
            Assert.AreEqual(Said(@"on the ground,\*\* at most (\d+)"), LuckyRun.MostCoins);
            Assert.AreEqual(Said(@"gets (\d+) coins, less"), Lucky.Coins);
            Assert.AreEqual(20 * Common.Coins, Lucky.Coins, "What 20 Mobs of its stage give.");
        }

        // ---- The gate

        private static readonly Body Here = Common.BodyAt(new Spot(20, 1));

        private static Body PlayerAt(float x, float feet = 1) => new Body(x, feet + 1, 1, 2);

        [Test]
        public void AHitFromTheGatesSideDoesNothingAndOneFromBehindDoes()
        {
            foreach (bool right in new[] { true, false })
            {
                var gate = new GardenGate(right);
                Assert.AreEqual(right, gate.GuardsRight);
                Assert.AreEqual(right, gate.Stops(Here, PlayerAt(23)));
                Assert.AreEqual(!right, gate.Stops(Here, PlayerAt(18)));
            }
        }

        [Test]
        public void FromAboveAndBelowAHitAlwaysCounts()
        {
            var gate = new GardenGate(true);
            Assert.IsTrue(gate.Stops(Here, PlayerAt(21.5f, 1.8f)), "Its top is at 2.");
            Assert.IsFalse(gate.Stops(Here, PlayerAt(21.5f, 2)));
            Assert.IsFalse(gate.Stops(Here, PlayerAt(21.5f, -1)));
            Assert.IsTrue(gate.Stops(Here, PlayerAt(21.5f, -0.8f)));
        }

        [Test]
        public void ItTurnsInItsTimeAndGuardsTheOldSideUntilThen()
        {
            var gate = new GardenGate(true);
            gate.Passes(0.7, Here, PlayerAt(15));
            Assert.IsTrue(gate.GuardsRight);
            gate.Passes(0.11, Here, PlayerAt(15));
            Assert.IsFalse(gate.GuardsRight);
            gate.Passes(0.7, Here, PlayerAt(25));
            Assert.IsFalse(gate.GuardsRight);
            gate.Passes(0.11, Here, PlayerAt(25));
            Assert.IsTrue(gate.GuardsRight);
        }

        [Test]
        public void WhoIsRightOverItMakesItTurnNeitherWay([Values] bool right)
        {
            var gate = new GardenGate(right);
            for (int i = 0; i < 20; i++)
            {
                gate.Passes(0.1, Here, new Body(Here.X, Here.Y + 3, 0.8f, 1.8f));
                Assert.AreEqual(right, gate.GuardsRight);
            }
        }

        [Test]
        public void WhoGoesBackInTimeFindsItWhereItWas()
        {
            var gate = new GardenGate(true);
            gate.Passes(0.7, Here, PlayerAt(15));
            gate.Passes(0.1, Here, PlayerAt(25));
            gate.Passes(0.7, Here, PlayerAt(15));
            Assert.IsTrue(gate.GuardsRight, "It began anew.");
            gate.Passes(9, Here, null);
            Assert.IsTrue(gate.GuardsRight, "Calm, it stays as it is.");
            gate.Passes(0.7, Here, PlayerAt(15));
            Assert.IsTrue(gate.GuardsRight);
        }

        // ---- Calm and cross

        [Test]
        public void ByDayItIsCalmBesideAPlayerUntilItIsHit()
        {
            var temper = new Temper(inTheDark: false);
            for (int i = 0; i < 60; i++)
                temper.Passes(1, sees: true, hasAWay: true, inTheDark: false);
            Assert.IsFalse(temper.IsCross);
            var other = new Temper(false);
            temper.Hit();
            Assert.IsTrue(temper.IsCross);
            Assert.IsFalse(other.IsCross);
        }

        [Test]
        public void ItIsCalmAgainWhenItHasLostInterest()
        {
            var temper = new Temper(false);
            for (int i = 0; i < 60; i++)
                temper.Passes(1, sees: false, hasAWay: false, inTheDark: false);
            temper.Hit();
            temper.Passes(7.9, true, false, false);
            Assert.IsTrue(temper.IsCross, "What was before the hit does not count.");
            temper.Passes(0.05, true, true, false);
            temper.Passes(7.9, true, false, false);
            Assert.IsTrue(temper.IsCross, "It begins anew.");
            temper.Passes(0.2, true, false, false);
            Assert.IsFalse(temper.IsCross);
            Assert.AreEqual(8, MobPatience.InterestLostAfter);
            temper.Hit();
            temper.Passes(1, true, false, false);
            Assert.IsTrue(temper.IsCross);
        }

        [Test]
        public void InTheDarkItIsCrossFromTheStart()
        {
            var temper = new Temper(inTheDark: true);
            Assert.IsTrue(temper.IsCross);
            temper.Passes(9, sees: true, hasAWay: false, inTheDark: true);
            Assert.IsFalse(temper.IsCross, "It has lost interest.");
            temper.Passes(1, true, false, true);
            Assert.IsFalse(temper.IsCross);
            temper.Passes(1, false, true, true);
            Assert.IsFalse(temper.IsCross);
            temper.Passes(1, true, true, true);
            Assert.IsTrue(temper.IsCross);
        }

        [Test]
        public void AtDawnItStaysCrossUntilItLosesInterest()
        {
            var temper = new Temper(true);
            temper.Passes(5, true, true, inTheDark: false);
            Assert.IsTrue(temper.IsCross);
            temper.Passes(8.1, true, false, false);
            Assert.IsFalse(temper.IsCross);
            temper.Passes(1, true, true, false);
            Assert.IsFalse(temper.IsCross);
            temper.Passes(1, true, true, inTheDark: true);
            Assert.IsTrue(temper.IsCross, "The Dim has fallen.");
        }

        // ---- Bees

        private static readonly (float, float)[] NoFlames = new (float, float)[0];

        [Test]
        public void ABeeWarnsThenFliesStraightAtWhereTheyAreThen()
        {
            World world = Hall(60, 20);
            var bee = new Bee(7, 20, 5, 0);
            Assert.AreEqual(BeeStep.Nothing, bee.Passes(world, 0.5, PlayerAt(24, 4), NoFlames));
            Assert.IsFalse(bee.IsFlying);
            Assert.IsFalse(bee.Stings(7, new Body(20, 5, 1, 2)), "Not while it warns.");
            Assert.AreEqual(BeeStep.Leaves, bee.Passes(world, 0.11, PlayerAt(26, 4), NoFlames));
            Assert.IsTrue(bee.IsFlying);
            Assert.AreEqual((26f, 5f), (bee.ToX, bee.ToY));
            float was = bee.X;
            Assert.AreEqual(BeeStep.Nothing, bee.Passes(world, 0.5, PlayerAt(26, 15), NoFlames));
            Assert.AreEqual(was + 4, bee.X, 0.01);
            Assert.AreEqual(5, bee.Y, 0.01, "It does not follow them.");
            Assert.IsFalse(bee.Stings(8, new Body(bee.X, 5, 1, 2)), "Only whoever hit.");
            Assert.IsTrue(bee.Stings(7, new Body(bee.X, 5, 1, 2)));
            Assert.IsTrue(bee.IsOver);
            Assert.IsFalse(bee.Stings(7, new Body(bee.X, 5, 1, 2)));
            Assert.AreEqual(BeeStep.Nothing, bee.Passes(world, 1, null, NoFlames));
        }

        [Test]
        public void TheThreeLeaveOneAfterTheOther()
        {
            World world = Hall();
            for (int number = 0; number < 3; number++)
            {
                var bee = new Bee(1, 20, 5, number);
                double leaves = 0.6 + number * 0.2;
                Assert.AreEqual(BeeStep.Nothing, bee.Passes(world, leaves - 0.01, PlayerAt(25), NoFlames));
                Assert.AreEqual(BeeStep.Leaves, bee.Passes(world, 0.02, PlayerAt(25), NoFlames));
            }
        }

        [Test]
        public void ItEndsAtABlockAndAfterItsWay()
        {
            World world = Hall(60, 20);
            var bee = new Bee(1, 20, 5, 0);
            bee.Passes(world, 0.6, PlayerAt(40, 4), NoFlames);
            Assert.AreEqual(BeeStep.Nothing, bee.Passes(world, 0.95, PlayerAt(40, 4), NoFlames));
            Assert.AreEqual(BeeStep.Over, bee.Passes(world, 0.1, PlayerAt(40, 4), NoFlames));
            Assert.IsTrue(bee.IsOver);

            world[new Spot(23, 5)] = new Block(BlockKind.Stone);
            bee = new Bee(1, 20, 5.5f, 0);
            bee.Passes(world, 0.6, PlayerAt(40, 4.5f), NoFlames);
            Assert.AreEqual(BeeStep.Over, bee.Passes(world, 0.5, PlayerAt(40, 4.5f), NoFlames));
        }

        [Test]
        public void AFlameSendsItBackAlsoWhileItWarns()
        {
            World world = Hall(60, 20);
            var bee = new Bee(1, 20, 5, 0);
            Assert.AreEqual(BeeStep.Nothing, bee.Passes(world, 0.1, PlayerAt(25), new[] { (22.1f, 5f) }));
            Assert.AreEqual(BeeStep.Over, bee.Passes(world, 0.1, PlayerAt(25), new[] { (30f, 5f), (21.9f, 5f) }));

            bee = new Bee(1, 20, 5, 0);
            var ahead = new[] { (26f, 5f) };
            bee.Passes(world, 0.6, PlayerAt(27, 4), ahead);
            Assert.AreEqual(BeeStep.Nothing, bee.Passes(world, 0.4, PlayerAt(27, 4), ahead));
            Assert.AreEqual(BeeStep.Over, bee.Passes(world, 0.2, PlayerAt(27, 4), ahead));
        }

        [Test]
        public void IfWhoeverHitIsGoneItDoesNotLeave()
        {
            var bee = new Bee(1, 20, 5, 0);
            Assert.AreEqual(BeeStep.Nothing, bee.Passes(Hall(), 0.5, null, NoFlames));
            Assert.AreEqual(BeeStep.Over, bee.Passes(Hall(), 0.2, null, NoFlames));
        }

        // ---- The Lucky one

        [Test]
        public void ItHopsForItsTimeSinksAndIsGone()
        {
            var run = new LuckyRun();
            run.Passes(100, seesSomebody: false);
            Assert.AreEqual(LuckyPhase.Waits, run.Phase);
            Assert.IsFalse(run.Hopped(), "It has not been seen, and loses nothing.");
            run.Passes(0.1, true);
            Assert.AreEqual(LuckyPhase.Hops, run.Phase);
            run.Passes(11.9, false);
            Assert.AreEqual(LuckyPhase.Hops, run.Phase, "Whoever sees it or not.");
            run.Passes(0.2, true);
            Assert.AreEqual(LuckyPhase.Sinks, run.Phase);
            Assert.IsFalse(run.Hopped());
            run.Passes(2.7, true);
            Assert.AreEqual(LuckyPhase.Sinks, run.Phase);
            run.Passes(0.3, true);
            Assert.AreEqual(LuckyPhase.Gone, run.Phase);
        }

        [Test]
        public void EachHopLeavesACoinAndTheTrailComesOffWhatItGives()
        {
            var run = new LuckyRun();
            run.Passes(0.1, true);
            for (int hop = 1; hop <= 30; hop++)
            {
                Assert.AreEqual(hop <= 24, run.Hopped());
                Assert.AreEqual(Math.Min(hop, 24), run.CoinsLeft);
                Loot loot = MobDrops.Roll(MobKind.LuckyGulp, Swallowed.WishingWell, run.CoinsLeft, new BadLuck(), new Rolls(below => below - 1), 0);
                Assert.AreEqual(80, run.CoinsLeft + loot.Coins);
            }
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                MobDrops.Roll(MobKind.LuckyGulp, Swallowed.WishingWell, -1, new BadLuck(), new Rolls(below => 0), 0));
        }

        // ---- Drops

        // Every chance fails and every number is the highest.
        private static Rolls Never => new Rolls(below => below - 1);

        private static Loot Roll(MobKind kind, Swallowed inside, Rolls rolls = null) =>
            MobDrops.Roll(kind, inside, 0, new BadLuck(), rolls ?? Never, 0);

        [Test]
        public void JellyAndWhatItAte()
        {
            Assert.AreEqual((ItemKind.Jelly, ItemKind.None, ItemKind.BouncingBoots), (Common.Material, Common.Second, Common.Special));
            StringAssert.Contains("Always 1 to 3 **jelly** and what it ate. Special: *Bouncing Boots*, 1 in 10", Sheet);
            foreach (GulpInside one in GulpInside.All.Where(one => one.What != Swallowed.LostThing))
            {
                Loot loot = Roll(MobKind.Gulp, one.What);
                Assert.AreEqual(4, loot.Coins);
                CollectionAssert.AreEqual(new[] { new Stack(ItemKind.Jelly, 3), one.Gives }, loot.Things, one.What.ToString());
            }
        }

        [Test]
        public void ALostThingIsAPotOfTheRoofline()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                Loot loot = Roll(MobKind.Gulp, Swallowed.LostThing, new Rolls(new Random(seed).Next));
                Assert.AreEqual(ItemKind.Jelly, loot.Things[0].Kind);
                var again = new Rolls(new Random(seed).Next);
                Loot usual = Loot.Roll(MobDrops.LinesOf(MobKind.Gulp), new BadLuck(), again, 0);
                Loot pot = Finds.Pot(Finds.Roofline, 1, lightIsFull: true, again, 0);
                CollectionAssert.AreEqual(usual.Things.Concat(pot.Things), loot.Things);
                Assert.AreEqual((usual.Coins + pot.Coins, 0), (loot.Coins, loot.Light));
            }
        }

        [Test]
        public void TheBootsComeAsEverySpecialThingAndFromALuckyOneSurely()
        {
            var badLuck = new BadLuck();
            for (int kill = 1; kill <= 20; kill++)
                Assert.AreEqual(kill == 20, MobDrops.Roll(MobKind.Gulp, Swallowed.FlowerBed, 0, badLuck, Never, 0).Things.Any(stack => stack.Kind == ItemKind.BouncingBoots));
            CollectionAssert.AreEqual(new[] { new Stack(ItemKind.BouncingBoots, 1) }, Roll(MobKind.LuckyGulp, Swallowed.WishingWell).Things, "And no jelly.");
        }

        [Test]
        public void TheOthersDropWhatTheyAlwaysDid()
        {
            for (int seed = 0; seed < 50; seed++)
            {
                Loot now = Roll(MobKind.Trundler, Swallowed.Nothing, new Rolls(new Random(seed).Next));
                Loot before = Loot.Roll(MobDrops.LinesOf(MobKind.Trundler), new BadLuck(), new Rolls(new Random(seed).Next), 0);
                Assert.AreEqual(before.Coins, now.Coins);
                CollectionAssert.AreEqual(before.Things, now.Things);
            }
        }
    }
}
