using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>The Summer Beetle, held to docs/sandbox/first-lands-mobs.md (#85).</summary>
    public sealed class SummerBeetleTests
    {
        private static readonly Mob Its = Mob.Of(MobKind.SummerBeetle);
        private const double Tick = 0.02;

        private World world;
        private SummerBeetle it;
        // Its body, which goes after It.At as fast as it is.
        private float x, y;
        private double clock;
        private bool isOpen;
        private readonly List<Spot> melted = new List<Spot>();
        private readonly Dictionary<int, SeenPlayer> players = new Dictionary<int, SeenPlayer>();

        private void Begin(World where, Climb at)
        {
            world = where;
            it = new SummerBeetle(at);
            Body body = MobClimbing.BodyAt(Its, at);
            (x, y, clock, isOpen) = (body.X, body.Y, 0, false);
            players.Clear();
            melted.Clear();
        }

        private void Someone(float atX, float atY = 1.4f, int id = 1, bool fallen = false) =>
            players[id] = new SeenPlayer(id, new Body(atX, atY, 0.8f, 0.8f), 0, 9, false, true, fallen);

        private void Step()
        {
            clock += Tick;
            var body = new Body(x, y, Its.Width, Its.Height);
            isOpen |= it.Passes(world, Tick, body, players.Values);
            foreach (Spot spot in it.Melts(world, body))
            {
                Assert.AreEqual(BlockKind.ClearIce, world[spot].Kind);
                world[spot] = world[spot].Dug();
                melted.Add(spot);
            }
            float left = it.Speed * (float)Tick;
            for (int i = 0; i < 3 && left > 0; i++)
            {
                Body to = MobClimbing.BodyAt(Its, it.At);
                float across = to.X - x, up = to.Y - y, far = (float)Math.Sqrt(across * across + up * up);
                if (far > left)
                {
                    x += across / far * left;
                    y += up / far * left;
                    return;
                }
                (x, y) = (to.X, to.Y);
                left -= far;
                it.Next(world);
            }
        }

        private void Play(double seconds)
        {
            for (double end = clock + seconds - Tick / 2; clock < end;)
                Step();
        }

        // How long until then.
        private double Until(BeetlePhase phase, double atMost = 20)
        {
            double from = clock;
            while (it.Phase != phase)
            {
                Assert.Less(clock - from, atMost, $"never {phase}, but {it.Phase}");
                Step();
            }
            return clock - from;
        }

        // It has fled to the right and begins to look round.
        private void LooksRound(float width = 80)
        {
            Begin(Hall((int)width), new Climb(new Spot(20, 1)));
            Someone(x - 6);
            Until(BeetlePhase.Looks);
            players.Clear();
        }

        private static string Sheet => Sheets.Read("docs/sandbox/first-lands-mobs.md");

        private static float[] Said(string pattern)
        {
            Match match = Regex.Match(Sheet, pattern);
            Assert.IsTrue(match.Success, $"The sheet no longer says: {pattern}");
            return match.Groups.Cast<Group>().Skip(1).Select(group => float.Parse(group.Value, CultureInfo.InvariantCulture)).ToArray();
        }

        // ---- The sheet

        [Test]
        public void ItsLineInTheTable()
        {
            string[] row = Sheets.Table(Sheet, "## The numbers").Single(line => line[1] == "Summer Beetle");
            Assert.AreEqual(row[0], $"{(int)MobKind.SummerBeetle}");
            Assert.AreEqual(("Summer Beetle", 2, MobMoves.Climbs, 0), (Its.Name, Its.Stage, Its.Moves, Its.Coins));
            Assert.AreEqual(row[4], $"{Its.Health} ({Its.Hits})");
            Assert.AreEqual((row[5], 0, 0), ("none", Its.Hit, Its.HeavyHit));
            Assert.AreEqual(row[6], FormattableString.Invariant($"{Its.Width} × {Its.Height}"));
            Assert.AreEqual(row[7], $"{Its.Speed}; frightened {SummerBeetle.FleesAt}");
            Assert.AreEqual(row[10], $"{Its.Sight}");
            Assert.AreEqual("None", row[11]);
            Assert.IsNull(Its.Attack);
        }

        [Test]
        public void WhatItsEntrySays()
        {
            CollectionAssert.AreEqual(Said(@"whom it sees within (\d+), moving or not.*keeps it for (\d+) s, at (\d+)\."),
                new[] { Its.Sight, (float)SummerBeetle.FleesFor, SummerBeetle.FleesAt });
            CollectionAssert.AreEqual(Said(@"It stands for (\d+) s, .*somebody within (\d+), it stays"), new[] { (float)SummerBeetle.LooksFor, SummerBeetle.Near });
            CollectionAssert.AreEqual(Said(@"within (\d+) who has held still for (\d+) s"), new[] { SummerBeetle.Near, (float)SummerBeetle.CalmAfter });
            StringAssert.Contains("more than half a Block from where they stood", Sheet);
            Assert.AreEqual(0.5f, SummerBeetle.StillWithin);
            CollectionAssert.AreEqual(Said(@"It stops (\d+) from them.*opens its case after (\d+) s"), new[] { SummerBeetle.StopsAt, (float)SummerBeetle.OpensFor });
            CollectionAssert.AreEqual(Said(@"Each standing player within (\d+): a \*summer gem\*"), new[] { WorldHost.CaseFar });
            CollectionAssert.AreEqual(Said(@"the summer goes out, (\d+) glass"), new float[] { WorldHost.CaseGlass });
            CollectionAssert.AreEqual(Said(@"Stays \| (\d+) s from when it first sees somebody"), new[] { (float)SummerBeetle.StaysFor });
        }

        [Test]
        public void ItGivesOneGemAndNothingElse()
        {
            LootLine line = MobDrops.LinesOf(MobKind.SummerBeetle).Single();
            Assert.AreEqual((ItemKind.SummerGem, 1, 1, Odds.Always, (Counter?)null), (line.Item, line.Least, line.Most, line.Odds, line.Counter));
            Assert.AreEqual((Rarity.Quiet, ItemGroup.Material, 2), (Item.Of(ItemKind.SummerGem).Rarity, Item.Of(ItemKind.SummerGem).Group, Item.Of(ItemKind.SummerGem).Stage));
        }

        // ---- Undisturbed and frightened

        [Test]
        public void UndisturbedItGoesAtThreeAndTurnsRoundWhereItsWayEnds()
        {
            Begin(Hall(12), new Climb(new Spot(5, 1)));
            Play(1);
            Assert.AreEqual(8.5f, x, 0.1f);
            Play(2);
            Assert.AreEqual((BeetlePhase.Goes, MobAct.Goes, false), (it.Phase, it.Act, it.At.Forwards));
            Play(3);
            Assert.Less(x, 5);
            Play(200);
            Assert.AreEqual(BeetlePhase.Goes, it.Phase, "it only counts from when it has seen somebody");
        }

        [TestCase(8f, true)]
        [TestCase(8.1f, false)]
        public void WhoeverStandsWithinEightFrightensIt(float far, bool flees)
        {
            Begin(Hall(80), new Climb(new Spot(30, 1)));
            Someone(x + far);
            Step();
            Assert.AreEqual(flees ? (BeetlePhase.Flees, MobAct.Flees) : (BeetlePhase.Goes, MobAct.Goes), (it.Phase, it.Act));
        }

        [Test]
        public void AFallenPlayerAndOneBehindAWallDoNot()
        {
            Begin(Hall(80), new Climb(new Spot(30, 1)));
            Someone(x + 5, fallen: true);
            Someone(x - 5, id: 2);
            for (int up = 1; up < 16; up++)
                world[new Spot(27, up)] = new Block(BlockKind.Stone);
            Step();
            Assert.AreEqual(BeetlePhase.Goes, it.Phase);
        }

        [TestCase(6, -1)]
        [TestCase(-6, 1)]
        public void ItFleesFromTheNearestAtSixForThreeSeconds(float from, int way)
        {
            Begin(Hall(80), new Climb(new Spot(40, 1), ClimbsOn.Floor, from > 0));
            float began = x;
            Someone(x + from);
            Someone(x - from * 1.3f, id: 2);
            Assert.AreEqual(3, Until(BeetlePhase.Looks), 0.1);
            Assert.AreEqual(18, (x - began) * way, 1.2f);
        }

        [Test]
        public void WhereItCanGetNoFurtherItWaitsAndDoesNotTurnBack()
        {
            Begin(Hall(80), new Climb(new Spot(5, 1)));
            Someone(x + 6);
            Play(2.9);
            Assert.AreEqual((BeetlePhase.Flees, 0.5f), (it.Phase, x));
        }

        [Test]
        public void ItFallsUnhurtWithItsBlockAndIsFrightened()
        {
            World hall = Hall(40);
            hall[new Spot(20, 9)] = new Block(BlockKind.Stone);
            Begin(hall, new Climb(new Spot(20, 8), ClimbsOn.Ceiling));
            world[new Spot(20, 9)] = default;
            Assert.IsFalse(it.Passes(world, Tick, new Body(x, y, 1, 0.8f), players.Values));
            Assert.AreEqual((new Spot(20, 1), BeetlePhase.Flees), (it.At.At, it.Phase));
        }

        [Test]
        public void ItFallsAlsoIfItsCeilingGoesOnBesideTheHole([Values] bool forwards, [Values] bool isLeftThere, [Values] bool isRightThere)
        {
            World hall = Hall(40);
            for (int column = isLeftThere ? 15 : 20; column <= (isRightThere ? 25 : 20); column++)
                hall[new Spot(column, 9)] = new Block(BlockKind.Stone);
            Begin(hall, new Climb(new Spot(20, 8), ClimbsOn.Ceiling, forwards));
            world[new Spot(20, 9)] = default;
            Step();
            Assert.AreEqual((new Spot(20, 1), BeetlePhase.Flees), (it.At.At, it.Phase));
        }

        [Test]
        public void OnFrameItLiesAndDoesAllTheRest()
        {
            World hall = Hall(40);
            for (int column = 0; column < 40; column++)
                hall[new Spot(column, 0)] = new Block(BlockKind.Frame);
            hall[new Spot(20, 9)] = new Block(BlockKind.Stone);
            Begin(hall, new Climb(new Spot(20, 8), ClimbsOn.Ceiling));
            world[new Spot(20, 9)] = default;
            Assert.AreEqual(3, Until(BeetlePhase.Looks), 0.1);
            Assert.AreEqual(20.5f, x, 0.001f);
            Assert.AreEqual(1.4f, y, 0.001f);
            Someone(x + 3);
            Until(BeetlePhase.Gone);
            Assert.IsTrue(isOpen);
        }

        [Test]
        public void ItDoesNotGoIntoABlockPutInItsWay()
        {
            Begin(Hall(80), new Climb(new Spot(40, 1)));
            it.Next(world);
            Assert.AreEqual(new Spot(41, 1), it.At.At);
            x += 0.2f;
            world[new Spot(41, 1)] = new Block(BlockKind.Stone);
            Step();
            Assert.AreEqual(new Climb(new Spot(40, 1)), it.At);
            Play(0.35);
            Assert.AreEqual(40.5f, x, 0.001f);
            Assert.Greater(y, 2, "up what they built");
        }

        // ---- Looking round

        [Test]
        public void WhileItLooksRoundNobodyFrightensIt()
        {
            LooksRound();
            float stands = x;
            for (float far = 7; it.Phase == BeetlePhase.Looks; far = Math.Max(1, far - 0.1f))
            {
                Someone(x - far);
                Step();
            }
            Assert.AreEqual(BeetlePhase.Waits, it.Phase);
            Assert.AreEqual(3 + 2, clock, 0.1);
            Assert.AreEqual((stands, MobAct.Frozen), (x, it.Act));
        }

        [TestCase(6f, BeetlePhase.Flees)]
        [TestCase(9f, BeetlePhase.Goes)]
        [TestCase(3.95f, BeetlePhase.Waits)]
        [TestCase(4.05f, BeetlePhase.Flees)]
        public void AtItsEndItMattersWhoIsWhere(float far, BeetlePhase then)
        {
            LooksRound();
            Someone(x - far);
            Play(2.05);
            Assert.AreEqual(then, it.Phase);
        }

        // ---- Calm

        [Test]
        public void ItComesToWhoeverHoldsStillForThreeSecondsAndOpensTwoBeforeThem()
        {
            LooksRound();
            Someone(x + 3.8f);
            Assert.AreEqual(3, Until(BeetlePhase.Comes), 0.05);
            Assert.AreEqual(MobAct.Goes, it.Act);
            float from = x;
            double took = Until(BeetlePhase.Opens);
            Assert.AreEqual(3, (x - from) / took, 0.4);
            Assert.That(players[1].Body.X - x, Is.InRange(1.9f, 2f));
            float stands = x;
            Assert.AreEqual((false, MobAct.Rests), (isOpen, it.Act));
            Assert.AreEqual(2, Until(BeetlePhase.Gone), 0.05);
            Assert.IsTrue(isOpen);
            Assert.AreEqual(stands, x, "it stands while it opens");
            isOpen = false;
            Play(5);
            Assert.IsFalse(isOpen, "once");
        }

        [Test]
        public void TheyCountFromWhenTheyStoppedAlsoWhileItLooksRound()
        {
            LooksRound();
            Someone(x + 3);
            Play(1.5);
            Someone(x + 2.4f);
            Assert.AreEqual(3, Until(BeetlePhase.Comes), 0.05);
        }

        [Test]
        public void StandingStillBeforeItLooksRoundDoesNotCount()
        {
            Begin(Hall(80), new Climb(new Spot(20, 1)));
            Someone(x - 6);
            // Where it will come to.
            Someone(41.5f, id: 2);
            Until(BeetlePhase.Looks);
            players.Remove(1);
            Assert.AreEqual(3, Until(BeetlePhase.Comes), 0.05);
        }

        [TestCase(0.45f, false)]
        [TestCase(0.55f, true)]
        public void MoreThanHalfABlockFrightensIt(float moves, bool flees)
        {
            LooksRound();
            Someone(x + 3);
            Play(2.2);
            Someone(x + 3, 1.4f + moves);
            Step();
            Assert.AreEqual(flees ? BeetlePhase.Flees : BeetlePhase.Waits, it.Phase);
        }

        [Test]
        public void EverybodyWithinFourMustHoldStillAndNobodyFurtherOff([Values(BeetlePhase.Waits, BeetlePhase.Comes, BeetlePhase.Opens)] BeetlePhase phase,
            [Values] bool isNear)
        {
            LooksRound();
            Someone(x + 3.9f);
            Until(phase);
            Someone(x - (isNear ? 3 : 5), id: 2);
            Step();
            Assert.AreEqual(phase, it.Phase);
            Someone(x - (isNear ? 2.3f : 5.7f), id: 2);
            Step();
            Assert.AreEqual(isNear ? BeetlePhase.Flees : phase, it.Phase);
        }

        [Test]
        public void AfterAFrightItAllBeginsAgain()
        {
            LooksRound();
            Someone(x + 3);
            Play(2.5);
            Someone(x + 2);
            Step();
            Assert.AreEqual(3, Until(BeetlePhase.Looks), 0.05);
            Someone(x + 3);
            Assert.AreEqual(3, Until(BeetlePhase.Comes), 0.05);
        }

        [Test]
        public void ItComesToTheOneWhoHasHeldStillLongest([Values] bool leftIsFirst)
        {
            LooksRound();
            Someone(x - 3.5f, id: leftIsFirst ? 1 : 2);
            Someone(x + 3.5f, id: leftIsFirst ? 2 : 1);
            Play(1);
            // The other one moves once more.
            Someone(leftIsFirst ? x + 2.9f : x - 2.9f, id: 2);
            float from = x;
            Until(BeetlePhase.Opens);
            Assert.AreEqual(leftIsFirst, x < from);
        }

        [Test]
        public void IfWhoeverItComesToFallsItWaitsForAnother()
        {
            LooksRound();
            Someone(x + 3.9f);
            Someone(x - 3.5f, id: 2);
            Until(BeetlePhase.Comes);
            players.Remove(1);
            Until(BeetlePhase.Opens);
            Assert.AreEqual(2, x - players[2].Body.X, 0.1f);
            players.Remove(2);
            Step();
            Assert.AreEqual(BeetlePhase.Goes, it.Phase);
        }

        [Test]
        public void IfWhoeverItComesToIsGoneTheNextOneMustHoldStillAsLong()
        {
            LooksRound();
            Someone(x + 3.9f);
            Play(2);
            Someone(x - 3.5f, id: 2);
            Until(BeetlePhase.Comes);
            players.Remove(1);
            Step();
            Assert.AreEqual(BeetlePhase.Waits, it.Phase);
            Assert.AreEqual(2, Until(BeetlePhase.Comes), 0.1);
            Until(BeetlePhase.Opens);
            Assert.AreEqual(2, x - players[2].Body.X, 0.1f);
        }

        [TestCase(3.5f)]
        [TestCase(2.9f)]
        public void WhoeverItLostSightOfBeginsAgainAndHasNotMoved(float backAt)
        {
            LooksRound();
            float stands = x;
            Someone(stands + 3.5f);
            Play(2.4);
            Someone(stands - 3, id: 2);
            Play(0.1);
            players.Remove(1);
            Play(1);
            Someone(stands + backAt);
            Play(0.7);
            Assert.AreEqual(BeetlePhase.Waits, it.Phase);
            Until(BeetlePhase.Opens);
            Assert.Less(x, stands, "to the other one");
        }

        [Test]
        public void OnItsWayToOneItDoesNotTurnToAnotherWhoWasStillLonger()
        {
            LooksRound();
            Someone(x + 5, id: 2);
            Play(0.5);
            Someone(x + 3.9f);
            Until(BeetlePhase.Opens);
            Assert.That(players[1].Body.X - x, Is.InRange(1.9f, 2f));
        }

        [Test]
        public void OnACeilingItOpensWhereItsNextStepWouldLeadAway()
        {
            World hall = Hall(80);
            for (int column = 0; column < 80; column++)
                hall[new Spot(column, 5)] = new Block(BlockKind.Stone);
            Begin(hall, new Climb(new Spot(30, 4), ClimbsOn.Ceiling));
            Someone(x - 5);
            Until(BeetlePhase.Looks);
            Someone(x + 2);
            Until(BeetlePhase.Opens);
            Assert.AreEqual(players[1].Body.X, x, 0.51f);
            Assert.AreEqual(4.6f, y, 0.001f);
            Until(BeetlePhase.Gone);
            Assert.IsTrue(isOpen);
        }

        // ---- Between two places

        [Test]
        public void ItNeverGoesOnTowardsWhomItFlees([Range(0, 9)] int sooner)
        {
            Begin(Hall(80), new Climb(new Spot(40, 1)));
            Play(0.3 + sooner * 0.04);
            Someone(x + 6);
            for (float far = 6; it.Phase != BeetlePhase.Looks; far = players[1].Body.X - x)
            {
                Step();
                Assert.GreaterOrEqual(players[1].Body.X - x, far - 0.001f);
            }
        }

        [Test]
        public void ItNeverGoesAwayFromWhomItComesTo([Range(0, 9)] int sooner, [Values(-3.9f, 3.9f)] float from)
        {
            Begin(Hall(80), new Climb(new Spot(20, 1)));
            Play(0.3 + sooner * 0.04);
            Someone(x - 6);
            Until(BeetlePhase.Looks);
            players.Clear();
            Someone(x + from);
            Until(BeetlePhase.Comes);
            while (it.Phase == BeetlePhase.Comes)
            {
                float far = Math.Abs(players[1].Body.X - x);
                Step();
                Assert.LessOrEqual(Math.Abs(players[1].Body.X - x), far + 0.001f);
            }
            Until(BeetlePhase.Gone);
            Assert.IsTrue(isOpen);
        }

        [Test]
        public void ItDoesNotTurnBackIntoABlock()
        {
            Begin(Hall(80), new Climb(new Spot(40, 1)));
            it.Next(world);
            Assert.AreEqual(41, it.At.At.X);
            world[new Spot(40, 1)] = new Block(BlockKind.Stone);
            Someone(x + 7);
            x += 0.6f;
            Step();
            Assert.AreEqual((BeetlePhase.Flees, new Spot(41, 1), false), (it.Phase, it.At.At, it.At.Forwards));
        }

        // ---- Clear ice

        // Two rows of ground, and clear ice in some of it.
        private static World Ground(params (int X, int Y)[] ice)
        {
            World hall = Hall(80);
            for (int column = 0; column < 80; column++)
                hall[new Spot(column, 1)] = new Block(BlockKind.Stone);
            foreach ((int column, int row) in ice)
                hall[new Spot(column, row)] = new Block(BlockKind.ClearIce);
            return hall;
        }

        [Test]
        public void ClearIceMeltsBehindItAndOnlyWhatItTouched()
        {
            Begin(Ground((22, 1), (23, 1), (22, 0), (24, 3)), new Climb(new Spot(20, 2)));
            var at = new List<float>();
            while (x < 27)
            {
                int before = melted.Count;
                Step();
                for (int i = before; i < melted.Count; i++)
                    at.Add(x - Its.Width / 2);
            }
            CollectionAssert.AreEqual(new[] { new Spot(22, 1), new Spot(23, 1) }, melted);
            Assert.That(at[0], Is.InRange(23f, 23.3f), "as soon as it is past it");
            Assert.That(at[1], Is.InRange(24f, 24.3f));
            Assert.AreEqual(BeetlePhase.Goes, it.Phase, "it never lost its hold");
        }

        [Test]
        public void ItNeverMeltsItsOwnGroundAway([Values] bool forwards)
        {
            var air = new World(20, 20);
            for (int column = 8; column < 12; column++)
                for (int row = 8; row < 11; row++)
                    air[new Spot(column, row)] = new Block(BlockKind.ClearIce);
            Begin(air, new Climb(new Spot(9, 11), ClimbsOn.Floor, forwards));
            for (double end = clock + 60; clock < end;)
            {
                Step();
                Assert.AreEqual(BeetlePhase.Goes, it.Phase, $"{it.At} after {clock} s");
            }
            Assert.GreaterOrEqual(melted.Count, 8);
            Assert.Less(melted.Count, 12);
        }

        [Test]
        public void WhereItStandsTheIceStaysUntilItIsGone()
        {
            Begin(Ground(Enumerable.Range(0, 80).Select(column => (column, 1)).ToArray()), new Climb(new Spot(20, 2)));
            Someone(x - 6, 2.4f);
            Until(BeetlePhase.Looks);
            players.Clear();
            Someone(x + 1.5f, 2.4f);
            Until(BeetlePhase.Opens);
            var under = new Spot((int)Math.Floor(x), 1);
            Assert.AreEqual(BlockKind.ClearIce, world[under].Kind);
            Until(BeetlePhase.Gone);
            Assert.IsTrue(isOpen);
            Assert.AreEqual(BlockKind.None, world[under].Kind);
            int many = melted.Count;
            Play(1);
            Assert.AreEqual(many, melted.Count, "once");
        }

        [Test]
        public void ClearIceThatIsGoneAlreadyDoesNotMelt()
        {
            Begin(Ground((21, 1)), new Climb(new Spot(20, 2)));
            Step();
            Play(0.2);
            world[new Spot(21, 1)] = new Block(BlockKind.Stone);
            Play(2);
            Assert.IsEmpty(melted);
        }

        // ---- Its time

        [Test]
        public void NinetySecondsAfterItFirstSawSomebodyItIsGone()
        {
            Begin(Hall(80), new Climb(new Spot(30, 1)));
            Play(10);
            Someone(x + 6);
            Step();
            players.Clear();
            Assert.AreEqual(90, Until(BeetlePhase.Gone, 100), 0.1);
            Assert.IsFalse(isOpen);
        }

        // It looks round 86.7 or 87.3 s after it first saw somebody, and comes 3 s later.
        [TestCase(83.7, true)]
        [TestCase(84.3, false)]
        public void IfItIsJustComingItFinishesThat(double again, bool opens)
        {
            Begin(Hall(80), new Climb(new Spot(30, 1)));
            Someone(x + 6);
            Step();
            players.Clear();
            Play(again);
            Assert.AreEqual(BeetlePhase.Goes, it.Phase);
            Someone(x + 6);
            Step();
            Until(BeetlePhase.Looks);
            Someone(x + (x < 40 ? 3.9f : -3.9f));
            Until(BeetlePhase.Gone);
            Assert.AreEqual(opens, isOpen);
        }
    }
}
