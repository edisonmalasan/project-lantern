using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>Flying, and the Dandelion Owlet, held to docs/sandbox/meadow-mobs.md (#71).</summary>
    public sealed class OwletTests
    {
        private static Mob Owlet => Mob.Of(MobKind.DandelionOwlet);
        private static SwoopShape Shape => (SwoopShape)Owlet.Attack;
        private static string Sheet => Sheets.Read("docs/sandbox/meadow-mobs.md");

        private static string Said(string question) =>
            Sheets.Table(Sheet, "## Dandelion Owlet").Single(line => line[0] == question)[1];

        private static string Text(FormattableString text) => FormattableString.Invariant(text);

        private World world;

        [SetUp]
        public void AFloor() => world = Hall(60, 30);

        private static Body OwletAt(float x, float y) => new Body(x, y, Owlet.Width, Owlet.Height);
        private static Body Player(float x, float feet = 1) => new Body(x, feet + 1, 1, 2);
        private void Stone(int x, int y) => world[new Spot(x, y)] = new Block(BlockKind.Stone);

        // ---- The sheet

        [Test]
        public void ItsLineInTheTable()
        {
            string[] row = Sheets.Table(Sheet, "## The numbers").Single(line => line[0] == "Dandelion Owlet");

            Assert.AreEqual(int.Parse(Regex.Match(Sheet, @"Dandelion Owlet (\d+)\.").Groups[1].Value), (int)MobKind.DandelionOwlet);
            Assert.AreEqual(("Dandelion Owlet", 1, "night"), (Owlet.Name, Owlet.Stage, row[2]));
            Assert.AreEqual($"{Owlet.Health} ({Owlet.Hits})", row[3]);
            Assert.AreEqual($"{Owlet.Hit}", row[4]);
            Assert.AreEqual(Text($"{Owlet.Width} × {Owlet.Height}"), row[5]);
            Assert.AreEqual(Text($"{Owlet.Speed}"), row[6]);
            Assert.AreEqual(Text($"{Owlet.Warning}"), row[7]);
            Assert.AreEqual(Text($"{Owlet.Rest}"), row[8]);
            Assert.AreEqual(Text($"{Owlet.Sight}"), row[9]);
            Assert.AreEqual(Text($"Swoops along a curve at {Shape.Speed}"), row[10]);
            Assert.AreEqual(MobMoves.Flies, Owlet.Moves);
            Assert.IsTrue(Owlet.IsOfTheDark, "It comes when it is really dark, as the Crowcoat.");
            Assert.IsTrue(Owlet.HoldsThread);
        }

        [Test]
        public void ItsOwnTable()
        {
            StringAssert.Contains(Text($"within {Owlet.Sight} with a free line"), Said("Waits"));
            StringAssert.StartsWith(Text($"In a circle, {Owlet.Circle.Over} above you and {Owlet.Circle.Aside} to each side, {Owlet.Circle.UpAndDown} up and down"), Said("Flies"));
            StringAssert.Contains(Text($"{Swoop.LeastOver} or more above you and {Swoop.LeastAside} or more to one side"), Said("Begins"));
            StringAssert.Contains(Text($"{Shape.Speed} a second, {Shape.Wide} wide"), Said("The swoop"));
            StringAssert.Contains(Text($"sits on the ground for {OwletMind.SitsFor} s"), Said("Under a roof"));
            StringAssert.Contains(Text($"for {Owlet.Rest} s, {OwletMind.FluttersOver} above the ground"), Said("After it"));
            StringAssert.Contains(Text($"for {OwletMind.SitsFor} s; after {OwletMind.SeedsBackAfter} s it has all its seeds again"), Said("Hit or blown on during its warning"));
            StringAssert.StartsWith("One swoops at a time at each player", Said("How many"));
            Assert.AreEqual(1, Owlet.MostAtOnce);
        }

        [Test]
        public void WhatItDrops()
        {
            Assert.AreEqual((ItemKind.DandelionDown, ItemKind.None, ItemKind.RoundEyes), (Owlet.Material, Owlet.Second, Owlet.Special));
            Assert.AreEqual(4, Owlet.Coins);
            Assert.AreEqual(Odds.OfSpecial(Rarity.Ticking), MobDrops.LinesOf(MobKind.DandelionOwlet).Last().Odds, "1 in 10");
        }

        [Test]
        public void ItComesWhereItCanWaitOnSomething()
        {
            var players = new[] { new PlayerThere(Player(10.5f), MobPlace.DimOrUnderground) };
            bool MayAppear(Spot at) => MobSpawning.MayAppear(world, Owlet, at, players, new Body[0], new Spot[0]);
            Assert.IsTrue(MayAppear(new Spot(32, 1)));
            Assert.IsFalse(MayAppear(new Spot(32, 3)), "in the air");
        }

        // ---- The circle

        [Test]
        public void ItCirclesOverItsPlayerAndIsNoFasterThanItFlies()
        {
            var circle = new Circling(Owlet);
            Body player = Player(20);
            float left = 99, right = 0, low = 99, high = 0, fastest = 0;
            (float X, float Y) last = circle.Over(player);
            for (int i = 0; i < 500; i++)
            {
                circle.Passes(0.01);
                (float X, float Y) now = circle.Over(player);
                fastest = Math.Max(fastest, (float)Math.Sqrt((now.X - last.X) * (now.X - last.X) + (now.Y - last.Y) * (now.Y - last.Y)) * 100);
                (left, right, low, high) = (Math.Min(left, now.X), Math.Max(right, now.X), Math.Min(low, now.Y), Math.Max(high, now.Y));
                last = now;
            }
            Assert.AreEqual((16f, 24f, 6f, 8f), ((float)Math.Round(left, 2), (float)Math.Round(right, 2), (float)Math.Round(low, 2), (float)Math.Round(high, 2)));
            Assert.AreEqual(Owlet.Speed, fastest, 0.05f);
        }

        [Test]
        public void ItGoesThereStepByStepRoundWhatIsInItsWay()
        {
            for (int y = 1; y < 12; y++)
                Stone(25, y);
            var circle = new Circling(Owlet);
            Spot at = new Spot(30, 1);
            int steps = 0;
            for (Spot next = circle.Next(world, at, Player(20)); next != at; next = circle.Next(world, at, Player(20)))
            {
                Assert.AreEqual(1, Math.Abs(next.X - at.X) + Math.Abs(next.Y - at.Y));
                Assert.IsTrue(MobFloating.HasRoom(world, Owlet, next), $"{next}");
                at = next;
                Assert.Less(++steps, 60);
            }
            (float x, float y2) = circle.Over(Player(20));
            Assert.LessOrEqual(Math.Abs(Owlet.BodyAt(at).X - x), 0.75f);
            Assert.LessOrEqual(Math.Abs(Owlet.BodyAt(at).Y - y2), 0.75f);
        }

        [Test]
        public void OnlyOneThatFliesCircles() => Assert.Throws<ArgumentException>(() => new Circling(Mob.Of(MobKind.MothLamp)));

        // ---- When it begins

        [TestCase(4, 5, true)]
        [TestCase(-4, 5, true)]
        [TestCase(2, 5, true)]
        [TestCase(1.9f, 5, false)]
        [TestCase(4, 3, true)]
        [TestCase(4, 2.9f, false)]
        public void ItBeginsAtAnEndOfItsCircle(float aside, float over, bool begins) =>
            Assert.AreEqual(begins, Swoop.MayBegin(world, OwletAt(20 + aside, 2 + over), Player(20)));

        [Test]
        public void ItDoesNotComeUnderARoof()
        {
            for (int x = 14; x <= 22; x++)
                Stone(x, 4);
            Assert.IsFalse(Swoop.MayBegin(world, OwletAt(24, 7), Player(20)));
        }

        // ---- The swoop

        private static Swoop SwoopAt(Body from, Body player)
        {
            (float x, float y) = Swoop.Aim(Shape, from, player);
            return new Swoop(Shape, from, x, y);
        }

        [TestCase(4)]
        [TestCase(-4)]
        [TestCase(9)]
        [TestCase(0)]
        public void ItGoesDownThroughThePlaceAndUpAgainOnTheOtherSide(float aside)
        {
            Body from = OwletAt(30 + aside, 7), player = Player(30);
            Swoop swoop = SwoopAt(from, player);
            float nearest = 99, lowest = 99, way = 0, seconds = 0;
            Body last = from;
            while (!swoop.IsOver)
            {
                swoop.Passes(world, 0.01);
                Body now = swoop.Body;
                float step = (float)Math.Sqrt((now.X - last.X) * (now.X - last.X) + (now.Y - last.Y) * (now.Y - last.Y));
                Assert.LessOrEqual(step, Shape.Speed * 0.01f * 1.1f);
                way += step;
                seconds += 0.01f;
                nearest = Math.Min(nearest, Math.Abs(now.X - 30) + Math.Abs(now.Y - 2));
                lowest = Math.Min(lowest, now.Y);
                last = now;
            }
            Assert.IsFalse(swoop.HasBumped);
            Assert.Less(nearest, 0.2f);
            Assert.GreaterOrEqual(lowest, 1.99f);
            Assert.AreEqual((30 - aside, 7f), ((float)Math.Round(swoop.Body.X, 2), (float)Math.Round(swoop.Body.Y, 2)));
            Assert.AreEqual(way / Shape.Speed, seconds, 0.05f);
        }

        [Test]
        public void EveryPcDrawsTheSameHoweverLongItsPicturesTake()
        {
            Swoop one = SwoopAt(OwletAt(24, 7), Player(20)), other = SwoopAt(OwletAt(24, 7), Player(20));
            for (int i = 0; i < 30; i++)
                one.Passes(world, 0.01);
            for (int i = 0; i < 6; i++)
                other.Passes(world, 0.05);
            Assert.AreEqual((one.Body.X, one.Body.Y), (other.Body.X, other.Body.Y));

            // Pictures no step of its own fits into: what is left over counts for the next one.
            Swoop sixty = SwoopAt(OwletAt(24, 7), Player(20));
            for (int i = 0; i < 18; i++)
                sixty.Passes(world, 1.0 / 60);
            Assert.AreEqual((one.Body.X, one.Body.Y), (sixty.Body.X, sixty.Body.Y));
        }

        [Test]
        public void ItAimsNoFurtherThanItSwoops()
        {
            Assert.AreEqual((34f, 2f), Swoop.Aim(Shape, OwletAt(20, 7), Player(36)));
            Assert.AreEqual((6f, 2f), Swoop.Aim(Shape, OwletAt(20, 7), Player(4)));
            Assert.AreEqual((23f, 2f), Swoop.Aim(Shape, OwletAt(20, 7), Player(23)));
        }

        private int Hits(Swoop swoop, Body player, int number = 1)
        {
            int hits = 0;
            while (!swoop.IsOver)
            {
                swoop.Passes(world, 0.05);
                if (swoop.TryHit(number, player))
                    hits++;
            }
            return hits;
        }

        [Test]
        public void ItHurtsOnce() => Assert.AreEqual(1, Hits(SwoopAt(OwletAt(24, 7), Player(20)), Player(20)));

        [Test]
        public void ItHurtsEachWhoIsInItsCurve()
        {
            Swoop swoop = SwoopAt(OwletAt(24, 7), Player(20));
            var hurt = new List<int>();
            while (!swoop.IsOver)
            {
                swoop.Passes(world, 0.05);
                if (swoop.TryHit(1, Player(20)))
                    hurt.Add(1);
                if (swoop.TryHit(2, Player(16.3f, 5)))
                    hurt.Add(2);
            }
            CollectionAssert.AreEqual(new[] { 1, 2 }, hurt);
        }

        [Test]
        public void ItHurtsWhomItPassedDuringOneLongPicture()
        {
            Swoop swoop = SwoopAt(OwletAt(24, 7), Player(20));
            swoop.Passes(world, 5);
            Assert.IsTrue(swoop.IsOver);
            Assert.IsFalse(swoop.Body.Overlaps(19, 1, 21, 3), "It is far from there by now.");
            Assert.IsTrue(swoop.TryHit(1, Player(20)));
        }

        [Test]
        public void WhereItWasBeforeItHurtsNobody()
        {
            Swoop swoop = SwoopAt(OwletAt(24, 7), Player(20));
            while (swoop.Body.X > 17)
                swoop.Passes(world, 0.05);
            Assert.IsFalse(swoop.IsOver);
            Assert.IsFalse(swoop.TryHit(1, Player(20)));
        }

        [Test]
        public void WhoeverStepsTowardsItIsPassedOver() =>
            Assert.AreEqual(0, Hits(SwoopAt(OwletAt(24, 7), Player(20)), Player(23.6f)));

        [Test]
        public void ItIsAsWideAsItsShapeSays()
        {
            var narrow = new SwoopShape(14, 14, 0.2f);
            Body beside = new Body(20.9f, 2, 1, 2), from = OwletAt(20, 7);
            Assert.AreEqual(1, Hits(new Swoop(Shape, from, 20, 2), beside));
            Assert.AreEqual(0, Hits(new Swoop(narrow, from, 20, 2), beside));
        }

        [Test]
        public void ABlockInItsCurveStopsItAndNobodyBehindIsHurt()
        {
            for (int y = 1; y <= 6; y++)
                Stone(22, y);
            Swoop swoop = SwoopAt(OwletAt(25, 7), Player(20));
            Assert.AreEqual(0, Hits(swoop, Player(21.4f)));
            Assert.IsTrue(swoop.HasBumped);
            Assert.GreaterOrEqual(swoop.Body.X - swoop.Body.Width / 2, 23 - 0.03f);
        }

        [Test]
        public void APlatformStopsNothing()
        {
            for (int x = 10; x < 30; x++)
                world[new Spot(x, 4)] = new Block(BlockKind.Timber, BlockShape.Platform);
            Assert.AreEqual(1, Hits(SwoopAt(OwletAt(24, 7), Player(20)), Player(20)));
        }

        // ---- What it is about

        private static OwletMind Awake()
        {
            var mind = new OwletMind();
            mind.Passes(0.1, seesSomebody: true);
            return mind;
        }

        [Test]
        public void ItSleepsUntilItSeesSomebodyOrIsHit()
        {
            MobAttack attack = MobAttack.Of(Owlet);
            var mind = new OwletMind();
            mind.Passes(60, seesSomebody: false);
            Assert.AreEqual((MobAct.Sleeps, false), (mind.Act(attack), mind.Flies(attack)));
            mind.Passes(0.1, seesSomebody: true);
            mind.Passes(0.1, seesSomebody: false);
            Assert.AreEqual((MobAct.Goes, true), (mind.Act(attack), mind.Flies(attack)));

            var other = new OwletMind();
            Assert.IsFalse(other.Struck(attack));
            Assert.AreEqual((MobAct.Goes, true), (other.Act(attack), other.HasSeeds));
        }

        [Test]
        public void ItWarnsSwoopsAndRestsFluttering()
        {
            MobAttack attack = MobAttack.Of(Owlet);
            OwletMind mind = Awake();
            attack.Start();
            Assert.AreEqual((MobAct.Warns, false), (mind.Act(attack), mind.Flies(attack)));
            Assert.IsFalse(attack.Passes(0.69));
            Assert.IsTrue(attack.Passes(0.02));
            Assert.AreEqual(MobAct.Strikes, mind.Act(attack));
            Swoop swoop = SwoopAt(OwletAt(24, 7), Player(20));
            Hits(swoop, Player(40));
            mind.Ends(swoop, attack);
            Assert.AreEqual((MobAct.Rests, false), (mind.Act(attack), mind.IsDown));
            Body rests = mind.RestsAt(world, swoop.Body);
            Assert.AreEqual((swoop.Body.X, 3f), (rests.X, (float)Math.Round(rests.Y - rests.Height / 2, 3)));
            attack.Passes(1.4);
            Assert.AreEqual(MobAct.Rests, mind.Act(attack));
            attack.Passes(0.2);
            Assert.AreEqual((MobAct.Goes, true), (mind.Act(attack), mind.Flies(attack)));
        }

        [Test]
        public void AfterABumpItSitsOnTheGroundAndKeepsItsSeeds()
        {
            for (int y = 1; y <= 6; y++)
                Stone(22, y);
            MobAttack attack = MobAttack.Of(Owlet);
            OwletMind mind = Awake();
            attack.Start();
            attack.Passes(0.7);
            Swoop swoop = SwoopAt(OwletAt(25, 7), Player(20));
            Hits(swoop, Player(40));
            mind.Ends(swoop, attack);
            Assert.AreEqual((MobAct.Rests, true, true), (mind.Act(attack), mind.IsDown, mind.HasSeeds));
            Body rests = mind.RestsAt(world, swoop.Body);
            Assert.AreEqual(1f, (float)Math.Round(rests.Y - rests.Height / 2, 3));
            attack.Passes(2.4);
            Assert.AreEqual(MobAct.Rests, mind.Act(attack));
            attack.Passes(0.2);
            Assert.AreEqual(MobAct.Goes, mind.Act(attack));
        }

        [Test]
        public void AHitDuringItsWarningBlowsItsSeedsOffAndTheSwoopWithThem()
        {
            MobAttack attack = MobAttack.Of(Owlet);
            OwletMind mind = Awake();
            attack.Start();
            attack.Passes(0.6);
            Assert.IsTrue(mind.Struck(attack));
            Assert.AreEqual((MobAct.Bare, true, false, false), (mind.Act(attack), mind.IsDown, mind.HasSeeds, mind.Flies(attack)));

            void Pass(double seconds)
            {
                mind.Passes(seconds, seesSomebody: true);
                Assert.IsFalse(attack.Passes(seconds), "no swoop");
            }
            Pass(2.4);
            Assert.AreEqual(MobAct.Bare, mind.Act(attack));
            Pass(0.2);
            Assert.AreEqual((MobAct.Flees, false), (mind.Act(attack), mind.Flies(attack)));
            Pass(3.3);
            Assert.AreEqual((MobAct.Flees, false), (mind.Act(attack), mind.Flies(attack)));
            Pass(0.2);
            Assert.AreEqual((MobAct.Goes, true, true), (mind.Act(attack), mind.HasSeeds, mind.Flies(attack)));
        }

        [Test]
        public void AHitAtAnyOtherTimeOnlyHurtsIt()
        {
            MobAttack attack = MobAttack.Of(Owlet);
            OwletMind mind = Awake();
            Assert.IsFalse(mind.Struck(attack));
            attack.Start();
            attack.Passes(0.7);
            Assert.IsFalse(mind.Struck(attack));
            Assert.AreEqual((MobAct.Strikes, true), (mind.Act(attack), mind.HasSeeds));
            attack.Over(1.5);
            Assert.IsFalse(mind.Struck(attack));
            Assert.AreEqual(MobAct.Rests, mind.Act(attack));
        }

        [Test]
        public void WithoutItsSeedsItGoesOnFoot() =>
            Assert.AreEqual(new MobWay(true, new Spot(21, 1)), MobWalking.Away(world, Owlet, new Spot(20, 1), new[] { Player(17) }));

        [Test]
        public void ItSinksNoDeeperThanTheGroundAndNeverRises()
        {
            OwletMind mind = Awake();
            Body Rests(Body body) => mind.RestsAt(world, body);
            Assert.AreEqual(3 + 0.45f, Rests(OwletAt(20.5f, 9)).Y, 0.001f);
            Assert.AreEqual(2.2f, Rests(OwletAt(20.5f, 2.2f)).Y, 0.001f, "It is lower than that already.");
            Stone(21, 5);
            Assert.AreEqual(8 + 0.45f, Rests(OwletAt(20.7f, 9)).Y, 0.001f, "what is under its right half");
            Assert.AreEqual(27f, Rests(OwletAt(40.5f, 27)).Y, 0.001f, "The ground is too far under it.");
        }

        // ---- Whose turn it is

        [Test]
        public void OneSwoopsAtATimeAtEachPlayer()
        {
            var turns = new AttackTurns();
            Assert.IsTrue(turns.TryTake(1, 10, MobKind.DandelionOwlet));
            Assert.IsFalse(turns.TryTake(2, 10, MobKind.DandelionOwlet));
            Assert.IsTrue(turns.TryTake(2, 11, MobKind.DandelionOwlet));
            Assert.IsTrue(turns.TryTake(3, 10, MobKind.Gulp), "Others may.");
            Assert.IsTrue(turns.TryTake(4, 10, MobKind.Gulp));
            Assert.IsFalse(turns.TryTake(5, 10, MobKind.Gulp), "Three at once is still the most.");
            turns.Give(1);
            Assert.IsTrue(turns.TryTake(2, 10, MobKind.DandelionOwlet));
            turns.Forget(10);
            Assert.IsFalse(turns.Has(2));
        }
    }
}
