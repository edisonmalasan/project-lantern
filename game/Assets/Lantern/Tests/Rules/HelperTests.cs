using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// A Helper that walks, shown by the Walking Kettle: docs/sandbox/first-weapons.md, section 11, with the Game
    /// Designer's answers of 2026-12-24.
    /// </summary>
    public sealed class HelperTests
    {
        private const int Anna = 1, Ben = 2;
        private const double Tick = 0.02;

        private World world;
        private Helpers helpers;
        private Helper kettle;
        private Body owner;
        private bool left, fallen;
        private readonly List<(int Mob, Body Body)> mobs = new List<(int, Body)>();
        private readonly List<(int Mob, int Damage)> hits = new List<(int, int)>();
        private readonly List<double> steams = new List<double>();
        private double now;

        // Flat ground: its top is at height 1. Anna stands at 20.5 and looks to the right.
        [SetUp]
        public void FlatGround()
        {
            world = new World(60, 30);
            for (int x = 0; x < 60; x++)
                Put(x, 0);
            helpers = new Helpers();
            owner = At(20.5f);
            left = fallen = false;
            mobs.Clear();
            hits.Clear();
            steams.Clear();
            now = 100;
        }

        private void Put(int x, int y, BlockShape shape = BlockShape.Full) =>
            world[new Spot(x, y)] = new Block(BlockKind.Stone, shape);

        private void Wall(int x, int high)
        {
            for (int y = 1; y <= high; y++)
                Put(x, y);
        }

        // A player or a Mob with its feet at this height.
        private static Body At(float x, float feet = 1f) => new Body(x, feet + 0.4f, 0.8f, 0.8f);

        // The Kettle, called and standing where it first appears: behind Anna, at 19.5.
        private void Called()
        {
            kettle = helpers.Call(Anna, HelperKind.WalkingKettle);
            Step();
            steams.Clear();
        }

        private void Step(double dt = Tick)
        {
            now += dt;
            HelperStep step = kettle.Step(world, new HelperOwner(owner, left, fallen), mobs, now, dt);
            if (step.Steamed)
                steams.Add(now);
            hits.AddRange(step.Hits);
        }

        private void Run(double seconds)
        {
            for (int ticks = (int)Math.Round(seconds / Tick); ticks > 0; ticks--)
                Step();
        }

        // Runs until this holds, or fails.
        private void Until(Func<bool> holds, double most = 20)
        {
            double end = now + most;
            while (!holds())
            {
                Assert.Less(now, end, "It did not happen.");
                Step();
            }
        }

        private void AssertAt(float x, float y = 1.4f, float within = 0.05f)
        {
            Assert.AreEqual(x, kettle.X, within, "across");
            Assert.AreEqual(y, kettle.Y, within, "up");
        }

        [Test]
        public void TheNumbersAreTheSheets()
        {
            string sheet = Sheets.Read("docs/sandbox/first-weapons.md");
            string own = sheet.Substring(sheet.IndexOf("## 11. Walking Kettle", StringComparison.Ordinal));
            own = own.Substring(0, own.IndexOf("## 12.", StringComparison.Ordinal)).Replace("*", "");
            double[] Says(string text, string pattern)
            {
                Match said = Regex.Match(text, pattern);
                Assert.IsTrue(said.Success, pattern);
                return said.Groups.Cast<Group>().Skip(1)
                    .Select(group => double.Parse(group.Value, CultureInfo.InvariantCulture)).ToArray();
            }
            HelperKind numbers = HelperKind.WalkingKettle;

            Assert.AreSame(numbers, HelperKind.Find(ItemKind.WalkingKettle));
            Assert.IsNull(HelperKind.Find(ItemKind.GrumpyBox), "The box stands: it is no Helper that walks.");
            CollectionAssert.AreEqual(Says(own, "Runs at ([0-9]+) a second"), new double[] { numbers.Speed });
            CollectionAssert.AreEqual(Says(own, "jumps ([0-9]+\\.[0-9]+) high"), new double[] { numbers.JumpHeight });
            CollectionAssert.AreEqual(Says(own, "Stuck for ([0-9]+) s, or more than ([0-9]+) Blocks from you"),
                new[] { numbers.StuckAfter, numbers.Leash });
            CollectionAssert.AreEqual(Says(own, "nearest within ([0-9]+) Blocks of you"), new double[] { numbers.Sight });
            CollectionAssert.AreEqual(Says(own, "Start ([0-9]+\\.[0-9]+) .*hit ([0-9]+\\.[0-9]+), rest ([0-9]+\\.[0-9]+)"),
                new[] { numbers.Start, numbers.Hit, numbers.Rest });
            CollectionAssert.AreEqual(Says(own, "([0-9]+) damage, reach ([0-9]+\\.[0-9]+)"),
                new[] { numbers.Damage, Math.Round((double)numbers.Reach, 2) });
            StringAssert.Contains("After five hits", own);
            Assert.AreEqual(5, numbers.HitsToBoil);
            CollectionAssert.AreEqual(Says(own, "up to ([0-9]+) s"), new[] { numbers.Whistle });
            CollectionAssert.AreEqual(Says(own, "([0-9]+) a second for ([0-9]+\\.[0-9]+) s, through Mobs, ([0-9]+) damage"),
                new[] { numbers.KickSpeed, numbers.KickTime, numbers.KickDamage });

            // What the Game Designer said in detail.
            CollectionAssert.AreEqual(Says(own, "Spot within ([0-9]+) Blocks of you"), new double[] { numbers.OrderFar });
            CollectionAssert.AreEqual(Says(own, "fights what comes within ([0-9]+) Blocks of the Spot"), new double[] { numbers.Guards });
            CollectionAssert.AreEqual(Says(own, "The order ends after ([0-9]+) s"), new[] { numbers.OrderLasts });
            CollectionAssert.AreEqual(Says(own, "to ([0-9]+\\.[0-9]+) behind your back, and it stands still while it is within ([0-9]+\\.[0-9]+)"),
                new double[] { numbers.TrotsBehind, numbers.StandsWithin });
            CollectionAssert.AreEqual(Says(own, "leaves that Mob alone for ([0-9]+) s"), new[] { numbers.LeftAlone });
            StringAssert.Contains("less than half a Block in 1 s", own);
            CollectionAssert.AreEqual(Says(own, "After ([0-9]+) s without a kick"), new[] { numbers.Whistle });
            StringAssert.Contains("five headbutts that hit", own);

            // The baton that comes with it.
            string[] row = Sheets.Table(sheet, "| Order | Weapon |").Single(one => one[1].StartsWith("Baton"));
            Weapon baton = Weapon.Find(ItemKind.WalkingKettle);
            Assert.AreEqual(HandStyle.Baton, baton.Style);
            StringAssert.Contains(baton.Of(1).Damage + " with the kettle", row[7]);
            CollectionAssert.AreEqual(Says(row[8], "([0-9]+\\.[0-9]+)"), new[] { Math.Round((double)baton.Of(1).Reach, 2) });

            // It jumps and falls as a player does.
            string movement = Sheets.Read("game/Assets/Lantern/Settings/Movement.asset");
            CollectionAssert.AreEqual(Says(movement, "jumpHeight: ([0-9.]+)"), new[] { Math.Round((double)numbers.JumpHeight, 2) });
            CollectionAssert.AreEqual(Says(movement, "timeToApex: ([0-9.]+)"), new[] { Helper.TimeToApex });
            CollectionAssert.AreEqual(Says(movement, "fallGravityMultiplier: ([0-9.]+)"), new[] { Helper.FallFaster });
            CollectionAssert.AreEqual(Says(movement, "maxFallSpeed: ([0-9.]+)"), new[] { Helper.MostFall });
        }

        [Test]
        public void CalledItAppearsBehindYou()
        {
            kettle = helpers.Call(Anna, HelperKind.WalkingKettle);
            Step();

            Assert.AreEqual(1, steams.Count);
            AssertAt(19.5f);
            Assert.AreEqual(HelperMood.Walks, kettle.Mood);
        }

        [Test]
        public void WithNoRoomBehindItAppearsInFrontAndElseWhereYouAre()
        {
            Wall(19, 1);
            Called();
            AssertAt(21.5f);

            Wall(21, 1);
            helpers.Clear();
            Called();
            AssertAt(20.5f);
        }

        [Test]
        public void LookingLeftBehindIsToTheRight()
        {
            left = true;
            Called();
            AssertAt(21.5f);
        }

        [Test]
        public void ItTrotsAtItsSpeedToAPlaceBehindYou()
        {
            Called();
            owner = At(30.5f);

            Run(0.5);
            Assert.AreEqual(24.5f, kettle.X, 0.2f, "10 a second.");
            Run(2);
            AssertAt(29f);
            Assert.IsEmpty(steams);
        }

        [Test]
        public void NearYouItStandsStill()
        {
            Called();
            owner = At(30.5f);
            Run(2);
            // You turn round: its place is now 1.5 on your other side, but it is near enough.
            left = true;
            Run(1);
            AssertAt(29f);

            owner = At(31.4f);
            Run(1);
            AssertAt(29f, within: 0.05f);
            owner = At(31.6f);
            Run(1);
            AssertAt(33.1f);
        }

        [Test]
        public void ItJumpsWhatIsInTheWay()
        {
            Called();
            Wall(24, 3);
            owner = At(30.5f);

            Run(3);

            AssertAt(29f);
            Assert.IsEmpty(steams);
        }

        [Test]
        public void StuckForASecondItTurnsToSteamAndStandsBesideYou()
        {
            Called();
            Wall(24, 5);
            owner = At(30.5f);
            double from = now;

            Until(() => steams.Count > 0);

            // It runs for 0.4 s and then hops against the wall.
            Assert.AreEqual(1.4, steams[0] - from, 0.15);
            AssertAt(29.5f);
        }

        [Test]
        public void FurtherThan15ItTurnsToSteamAtOnce()
        {
            Called();
            owner = At(34.4f);
            Step();
            Assert.IsEmpty(steams, "14.9 away: it runs.");

            owner = At(36.5f);
            Step();
            Assert.AreEqual(1, steams.Count);
            AssertAt(35.5f);
        }

        [Test]
        public void WhereYouAreInTheAirItAppearsThereAndFalls()
        {
            Called();
            owner = At(40.5f, 6f);
            Step();

            AssertAt(39.5f, 6.4f);
            owner = At(40.5f);
            Run(1);
            AssertAt(39f);
        }

        [Test]
        public void OnHalfBlocksItAppearsAtYourHeight()
        {
            for (int x = 17; x < 24; x++)
                Put(x, 1, BlockShape.Half);
            owner = At(20.5f, 1.5f);
            kettle = helpers.Call(Anna, HelperKind.WalkingKettle);

            Run(0.5);

            Assert.AreEqual(1, steams.Count);
            AssertAt(19.5f, 1.9f);
        }

        [Test]
        public void YouOnALedgeOverItAreNotReachedByRunningSoItSteams()
        {
            Called();
            for (int x = 17; x < 24; x++)
                Put(x, 6, BlockShape.Platform);
            owner = At(20.5f, 7f);

            Run(1.2);

            Assert.AreEqual(1, steams.Count);
            AssertAt(19.5f, 7.4f);
        }

        [Test]
        public void ItStandsOnHalfBlocksAndPlatformsAndFallsOffTheirEnds()
        {
            Put(30, 3, BlockShape.Platform);
            Put(31, 3, BlockShape.Platform);
            owner = At(32.5f, 4f);
            Called();
            Run(1);
            AssertAt(31.5f, 4.4f);

            owner = At(40.5f);
            Run(2);
            Assert.AreEqual(1.4f, kettle.Y, 0.05f, "Back down on the ground, over the end of the board.");
        }

        [Test]
        public void ItRunsOnHalfBlocksAndJumpsFromThem()
        {
            for (int x = 0; x < 60; x++)
                Put(x, 1, BlockShape.Half);
            Wall(24, 3);
            owner = At(20.5f, 1.5f);
            Called();
            owner = At(30.5f, 1.5f);

            Run(3);

            AssertAt(29f, 1.9f);
            Assert.IsEmpty(steams);
        }

        [Test]
        public void ItFallsFasterThanItRisesAndNoFasterThanTheMost()
        {
            Called();
            owner = At(40.5f, 20f);
            Step();

            Run(0.3);

            // 0.22 s to its fastest, 20 a second, over 2.2 Blocks, and then 1.6 Blocks more.
            Assert.AreEqual(20.4f - 3.82f, kettle.Y, 0.15f);
        }

        [Test]
        public void FallingIsNotStuck()
        {
            // A shaft of one Block from high up, and its player falls beside it.
            for (int y = 1; y < 30; y++)
            {
                Put(18, y);
                Put(20, y);
            }
            owner = At(20.5f, 27f);
            Called();

            for (int tick = 0; tick < 57; tick++)
            {
                owner = new Body(25.5f, kettle.Y, 0.8f, 0.8f);
                Step();
            }

            Assert.Less(kettle.Y, 10f, "It is still falling after more than a second.");
            Assert.IsEmpty(steams);
        }

        [Test]
        public void ItGoesForTheNearestMobToYouThatYouCanSee()
        {
            Called();
            mobs.Add((8, At(15f)));
            mobs.Add((7, At(27f)));

            Until(() => hits.Count > 0);

            Assert.AreEqual((8, 9), hits[0]);
            Assert.AreEqual(16.1f, kettle.X, 0.15f, "A headbutt reaches 0.8 to the Mob's side.");
        }

        [Test]
        public void NoMobBehindAWallOrFurtherThan10()
        {
            Called();
            Wall(17, 3);
            mobs.Add((7, At(15.5f)));
            mobs.Add((8, At(30.6f)));

            Run(2);

            Assert.IsEmpty(hits);
            AssertAt(19.5f);
            mobs.Add((9, At(30.4f)));
            Until(() => hits.Count > 0);
            Assert.AreEqual(9, hits[0].Mob);
        }

        [Test]
        public void AHeadbuttLeansThenHitsOnceAndOneASecond()
        {
            Called();
            mobs.Add((7, At(18.4f)));

            Step();
            Assert.AreEqual(HelperMood.Butts, kettle.Mood);
            double began = now;
            Run(0.26);
            Assert.IsEmpty(hits, "It leans back first.");
            Until(() => hits.Count > 0);
            Assert.AreEqual(0.3, now - began, 0.03);

            Run(0.96);
            Assert.AreEqual(1, hits.Count);
            Until(() => hits.Count > 1);
            Assert.AreEqual(1.3, now - began, 0.05, "Start, hit and rest are one second.");
        }

        [Test]
        public void StepOutOfReachWhileItLeansAndItMisses()
        {
            Called();
            mobs.Add((7, At(18.4f)));
            Step();
            mobs[0] = (7, At(16f));

            Run(0.35);

            Assert.IsEmpty(hits);
        }

        // A long arm, which never boils.
        private static readonly HelperKind LongArm = new HelperKind(ItemKind.WalkingKettle, width: 0.8f, height: 0.8f,
            speed: 10f, jumpHeight: 3.5f, sight: 10f, leash: 15f, stuckAfter: 1, leftAlone: 3, trotsBehind: 1.5f,
            standsWithin: 2.5f, orderFar: 10f, guards: 4f, orderLasts: 10, start: 0.30, hit: 0.10, rest: 0.60, damage: 4,
            reach: 3f);

        [Test]
        public void ALaterHelperIsOtherNumbersAndHitsThroughNoBlockEither()
        {
            kettle = helpers.Call(Anna, LongArm);
            Step();
            Wall(18, 5);
            mobs.Add((7, At(16.5f)));
            helpers.Mark(Anna, 7);
            Run(0.8);
            Assert.IsEmpty(hits, "In reach of its arm, but behind a Block.");

            for (int y = 1; y <= 5; y++)
                world[new Spot(18, y)] = default;
            Until(() => hits.Count == 7);

            Assert.AreEqual((7, 4), hits[0]);
            Assert.AreNotEqual(HelperMood.Whistles, kettle.Mood);
        }

        [Test]
        public void TheMarkedMobComesFirstSeenOrNot()
        {
            Called();
            mobs.Add((7, At(17f)));
            mobs.Add((8, At(28f)));
            Wall(24, 2);
            helpers.Mark(Anna, 8);

            Until(() => hits.Count > 0);

            Assert.AreEqual(8, hits[0].Mob);
        }

        [Test]
        public void TheMarkIsGoneWithTheMobOrFurtherThan15FromYou()
        {
            Called();
            mobs.Add((7, At(14f)));
            mobs.Add((8, At(36f)));
            helpers.Mark(Anna, 8);

            Step();
            // Further than 15: forgotten, so it does not come back to it when it comes near again.
            mobs[1] = (8, At(29f));
            Until(() => hits.Count > 0);
            Assert.AreEqual(7, hits[0].Mob);
        }

        [Test]
        public void AMarkedMobThatIsGoneIsForgotten()
        {
            Called();
            mobs.Add((7, At(14f)));
            helpers.Mark(Anna, 8);
            Step();

            mobs.Add((8, At(28f)));
            Until(() => hits.Count > 0);

            Assert.AreEqual(7, hits[0].Mob);
        }

        [Test]
        public void StuckOnTheWayItLeavesThatMobAloneFor3Seconds()
        {
            Called();
            Wall(24, 5);
            mobs.Add((7, At(28f)));
            helpers.Mark(Anna, 7);

            Until(() => steams.Count > 0);
            double first = steams[0];
            Run(2.9);
            Assert.AreEqual(1, steams.Count, "Left alone.");
            AssertAt(19.5f);

            Until(() => steams.Count > 1);
            Assert.AreEqual(4.4, steams[1] - first, 0.15, "3 s, and then it runs and hops again.");

            // Hit it again with the baton, and it tries at once.
            helpers.Mark(Anna, 7);
            Step();
            Assert.Greater(kettle.X, 19.55f);
        }

        [Test]
        public void AMobItCannotReachIsLeftAloneMarkedOrNot()
        {
            Called();
            // In view, and high over its head.
            mobs.Add((7, At(18.4f, 6f)));

            Until(() => steams.Count > 0, 2);
            Run(2.5);

            Assert.AreEqual(1, steams.Count);
            AssertAt(19.5f);
        }

        [Test]
        public void SteamEndsAHeadbutt()
        {
            Called();
            mobs.Add((7, At(18.4f)));
            Step();
            Run(0.2);

            owner = At(40.5f);
            mobs[0] = (7, At(38.4f));
            Step();
            Run(0.2);

            Assert.IsEmpty(hits, "It leans back again.");
            Until(() => hits.Count > 0, 1);
        }

        [Test]
        public void SteamForBeingTooFarLeavesNoMobAlone()
        {
            Called();
            owner = At(40.5f);
            mobs.Add((7, At(42.5f)));

            Until(() => hits.Count > 0, 1);
        }

        private void Boil()
        {
            mobs.Clear();
            mobs.Add((7, At(18.4f)));
            Until(() => kettle.Mood == HelperMood.Whistles);
        }

        [Test]
        public void AfterFiveHitsItWhistlesFor8SecondsAndDoesNotFight()
        {
            Called();
            Boil();
            Assert.AreEqual(5, hits.Count);
            double began = now;

            owner = At(30.5f);
            Run(2);
            AssertAt(29f);

            mobs[0] = (7, At(27.9f));
            Run(5.9);
            Assert.AreEqual(5, hits.Count);
            Assert.AreEqual(HelperMood.Whistles, kettle.Mood);

            Until(() => hits.Count > 5);
            Assert.AreEqual(8.3, now - began, 0.1);
            // Four more, and only then it boils again.
            Until(() => kettle.Mood == HelperMood.Whistles);
            Assert.AreEqual(10, hits.Count);
        }

        [Test]
        public void KickedItFliesWhereItIsAimedAndHurtsEachMobOnce()
        {
            Called();
            Boil();
            hits.Clear();
            mobs.Clear();
            mobs.Add((7, At(23f)));
            mobs.Add((8, At(27f)));
            float from = kettle.X;

            Assert.IsTrue(kettle.Kick(2f, 0f, now));
            Assert.AreEqual(HelperMood.Flies, kettle.Mood);
            Assert.IsFalse(kettle.Kick(1f, 0f, now), "The first kick counts.");

            Run(0.4);
            AssertAt(from + 7.2f, within: 0.25f);
            Run(0.4);

            AssertAt(from + 14.4f, within: 0.25f);
            CollectionAssert.AreEqual(new[] { (7, 27), (8, 27) }, hits);
            Assert.AreNotEqual(HelperMood.Flies, kettle.Mood);
        }

        [Test]
        public void EachFlightHurtsAMobOnce()
        {
            Called();
            for (int flight = 0; flight < 2; flight++)
            {
                mobs.Clear();
                Run(2.5);
                Boil();
                mobs[0] = (7, At(kettle.X, 6f));
                hits.Clear();

                Assert.IsTrue(kettle.Kick(0f, 1f, now));
                Run(0.9);

                CollectionAssert.AreEqual(new[] { (7, 27) }, hits);
            }
        }

        [Test]
        public void ACeilingStopsItsFlightAndItFightsAtOnce()
        {
            Called();
            Put(19, 2);
            Boil();
            hits.Clear();

            kettle.Kick(0f, 1f, now);
            Step();

            Assert.AreNotEqual(HelperMood.Flies, kettle.Mood);
            Run(0.35);
            Assert.AreEqual(1, hits.Count);
        }

        [Test]
        public void ABlockPutWhereItFliesEndsTheFlight()
        {
            Called();
            Boil();
            mobs.Clear();
            kettle.Kick(1f, 0f, now);
            Step();

            Put((int)kettle.X, 1);
            Step();

            Assert.AreEqual(1, steams.Count);
            Assert.AreNotEqual(HelperMood.Flies, kettle.Mood);
        }

        [Test]
        public void OnlyAWhistlingKettleCanBeKicked()
        {
            Called();
            Assert.IsFalse(kettle.Kick(1f, 0f, now));
            Boil();
            Assert.IsFalse(kettle.Kick(0f, 0f, now), "No way to go.");
            Assert.IsFalse(kettle.Kick(float.NaN, 0f, now));
            Assert.IsTrue(kettle.Kick(0f, 1f, now));
        }

        [Test]
        public void TheFirstBlockStopsItsFlightAndItFalls()
        {
            Called();
            Boil();
            mobs.Clear();
            Wall(24, 12);
            kettle.Kick(1f, 0.5f, now);

            Until(() => kettle.Mood != HelperMood.Flies, 0.4);
            Assert.AreEqual(23.6f, kettle.X, 0.05f, "Against the wall, not in it.");
            Assert.Greater(kettle.Y, 3f);
            Run(1);
            Assert.AreEqual(1.4f, kettle.Y, 0.05f);
        }

        [Test]
        public void AfterAFlightItFightsAtOnceAndCountsFromNothing()
        {
            Called();
            Boil();
            mobs.Clear();
            kettle.Kick(0f, 1f, now);
            Run(2.5);
            hits.Clear();
            mobs.Add((7, At(18.4f)));

            Until(() => kettle.Mood == HelperMood.Whistles);

            Assert.AreEqual(5, hits.Count);
        }

        [Test]
        public void ATurnToSteamKeepsTheCountAndTheWhistle()
        {
            Called();
            Boil();
            owner = At(40.5f);
            Step();

            Assert.AreEqual(1, steams.Count);
            Assert.AreEqual(HelperMood.Whistles, kettle.Mood);
        }

        [Test]
        public void OrderedToASpotItStandsThereAndFightsWhatComesNear()
        {
            Called();
            mobs.Add((7, At(19f)));
            kettle.Order(new Spot(27, 1), now);

            Run(1.5);
            AssertAt(27.5f);
            Assert.IsEmpty(hits, "That one is not near the Spot.");

            mobs.Add((8, At(31f)));
            Until(() => hits.Count > 0);
            Assert.AreEqual(8, hits[0].Mob);
            mobs.RemoveAt(1);
            Run(1.5);
            AssertAt(27.5f);
        }

        [Test]
        public void OrderedItFightsWhatYouCannotSee()
        {
            Called();
            Wall(24, 2);
            mobs.Add((7, At(29f)));
            kettle.Order(new Spot(27, 1), now);

            Until(() => hits.Count > 0, 3);
        }

        [Test]
        public void AnOrderForgetsTheMark()
        {
            Called();
            // Further than it looks by itself: only the mark would take it there.
            mobs.Add((7, At(32f)));
            helpers.Mark(Anna, 7);
            kettle.Order(new Spot(17, 1), now);

            Run(12);

            Assert.IsEmpty(hits);
        }

        [Test]
        public void UpAgainItComesBackToYouAndNotToTheSpot()
        {
            Called();
            kettle.Order(new Spot(27, 1), now);
            Run(1.5);
            fallen = true;
            Run(1);

            fallen = false;
            Run(2);

            AssertAt(19f);
        }

        [Test]
        public void TheOrderEndsAfter10Seconds()
        {
            Called();
            kettle.Order(new Spot(27, 1), now);
            Run(9.8);
            AssertAt(27.5f);

            Run(1.5);
            AssertAt(19f);
        }

        [Test]
        public void ABatonHitEndsTheOrder()
        {
            Called();
            kettle.Order(new Spot(27, 1), now);
            Run(1.5);
            mobs.Add((7, At(17f)));
            helpers.Mark(Anna, 7);

            Until(() => hits.Count > 0, 3);
        }

        [Test]
        public void ANewOrderCountsAndSteamEndsIt()
        {
            Called();
            kettle.Order(new Spot(27, 1), now);
            Run(1.5);
            kettle.Order(new Spot(24, 1), now);
            Run(1);
            AssertAt(24.5f);

            Wall(21, 5);
            kettle.Order(new Spot(17, 1), now);
            Until(() => steams.Count > 0);
            for (int y = 1; y <= 5; y++)
                world[new Spot(21, y)] = default;
            float beside = kettle.X;
            Run(2);
            AssertAt(beside);
        }

        [Test]
        public void WhileYouAreAGhostItSitsAndWaits()
        {
            Called();
            kettle.Order(new Spot(27, 1), now);
            fallen = true;
            owner = At(50.5f, 8f);
            mobs.Add((7, At(18.4f)));

            Run(3);

            AssertAt(19.5f);
            Assert.IsEmpty(hits);
            Assert.IsEmpty(steams);
            Assert.AreEqual(HelperMood.Sits, kettle.Mood);

            // Up again: the order is gone and it is much too far, so it comes.
            fallen = false;
            owner = At(50.5f);
            Step();
            AssertAt(49.5f);
        }

        [Test]
        public void SittingItsWhistleRunsOnAndItCanBeKicked()
        {
            Called();
            Boil();
            fallen = true;
            Run(4);
            Assert.AreEqual(HelperMood.Whistles, kettle.Mood);
            Assert.IsTrue(kettle.Kick(1f, 0f, now));
            float from = kettle.X;
            Run(0.4);
            Assert.Greater(kettle.X, from + 6);

            Run(1);
            Assert.AreEqual(HelperMood.Sits, kettle.Mood);
        }

        // ---- A tap of the thread calls it (slice 0 of ticket-land-weapons.md)

        // The Kettle, sent to 27.5 and there.
        private void SentAway()
        {
            Called();
            kettle.Order(new Spot(27, 1), now);
            Run(1.5);
            AssertAt(27.5f);
        }

        [Test]
        public void CalledItFliesStraightToItsPlayerAndHitsEachOnTheWayOnce()
        {
            string thread = Regex.Match(Sheets.Read("docs/sandbox/first-weapons.md"), @"flies to you and hits each Mob on the way for (\d+)").Groups[1].Value;
            Assert.AreEqual((18f, 6f), (ThreadMoves.Calls, ThreadMoves.CallsFrom));
            SentAway();
            mobs.Add((7, At(24.5f)));
            mobs.Add((8, At(23f)));
            // Over its way.
            mobs.Add((9, At(23f, 2.5f)));
            double began = now;

            Assert.IsTrue(kettle.Call(now));
            Assert.AreEqual((HelperMood.Comes, began, (Spot?)null), (kettle.Mood, kettle.Since, kettle.SentTo));
            Assert.IsFalse(kettle.Call(now), "it comes already");
            Run(0.2);
            AssertAt(27.5f - 3.6f);
            Assert.IsTrue(kettle.FacesLeft);
            Until(() => kettle.Mood != HelperMood.Comes, 1);

            // Until the two bodies touch: 6.2 Blocks.
            Assert.AreEqual(6.2 / 18, now - began, 0.03);
            AssertAt(21.3f, within: 0.3f);
            int damage = int.Parse(thread);
            CollectionAssert.AreEqual(new[] { (7, damage), (8, damage) }, hits);
            Assert.IsEmpty(steams);
        }

        [Test]
        public void ItFliesToWhereItsPlayerIsByThen()
        {
            SentAway();
            kettle.Call(now);
            for (int i = 0; i < 100 && kettle.Mood == HelperMood.Comes; i++)
            {
                owner = At(20.5f, 1 + i * 0.2f);
                Step();
            }
            Assert.IsTrue(Math.Abs(owner.X - kettle.X) < (owner.Width + kettle.Body.Width) / 2 && Math.Abs(owner.Y - kettle.Y) < (owner.Height + kettle.Body.Height) / 2, $"at {kettle.X}, {kettle.Y}");
            Assert.Greater(kettle.Y, 3.5f);
            float high = kettle.Y;
            Run(0.3);
            Assert.Less(kettle.Y, high, "Nothing carries it any longer.");
        }

        [Test]
        public void TheFirstCoverEndsTheCall([Values] bool isADoor)
        {
            SentAway();
            if (!isADoor)
                Wall(24, 5);
            mobs.Add((7, At(23f)));
            kettle.Call(now);
            for (int i = 0; i < 50 && kettle.Mood == HelperMood.Comes; i++)
            {
                now += Tick;
                hits.AddRange(kettle.Step(world, new HelperOwner(owner, left), mobs, now, Tick, isShut: spot => isADoor && spot.X == 24).Hits);
            }
            Assert.AreNotEqual(HelperMood.Comes, kettle.Mood);
            Assert.IsEmpty(hits);
            AssertAt(25.4f, within: 0.4f);
            Assert.GreaterOrEqual(kettle.X, 25.39f);
        }

        [Test]
        public void OnlyOneThatWalksOrFightsHearsTheCall()
        {
            kettle = helpers.Call(Anna, HelperKind.WalkingKettle);
            Assert.IsFalse(kettle.Call(now), "not out yet");
            Called();
            mobs.Add((7, At(18.4f)));
            Until(() => kettle.Mood == HelperMood.Butts);
            Assert.IsTrue(kettle.Call(now));
            Until(() => kettle.Mood != HelperMood.Comes, 1);

            Boil();
            Assert.IsFalse(kettle.Call(now), "it boils");
            Assert.AreEqual(HelperMood.Whistles, kettle.Mood);
            kettle.Kick(1f, 0f, now);
            Assert.IsFalse(kettle.Call(now), "it was kicked");
            Assert.AreEqual(HelperMood.Flies, kettle.Mood);
            fallen = true;
            Run(1);
            Assert.IsFalse(kettle.Call(now), "it sits by a Ghost");
            Assert.AreEqual(HelperMood.Sits, kettle.Mood);
        }

        [Test]
        public void AFallEndsTheCallOnTheSpotAndSoDoesSteam()
        {
            SentAway();
            kettle.Call(now);
            Run(0.1);
            fallen = true;
            Step();
            float there = kettle.X;
            Assert.AreEqual(HelperMood.Sits, kettle.Mood);
            Run(1);
            fallen = false;
            Step();
            Assert.AreNotEqual(HelperMood.Comes, kettle.Mood, "It does not go on after that.");
            AssertAt(there, within: 0.3f);

            owner = At(20.5f);
            kettle.Call(now);
            owner = At(50.5f);
            Step();
            Assert.AreEqual((1, HelperMood.Walks), (steams.Count, kettle.Mood));
            AssertAt(49.5f);
        }

        [Test]
        public void EachCallHitsAnew()
        {
            for (int call = 1; call <= 2; call++)
            {
                mobs.Clear();
                hits.Clear();
                SentAway();
                mobs.Add((7, At(24.5f)));
                kettle.Call(now);
                Until(() => kettle.Mood != HelperMood.Comes, 1);
                Assert.AreEqual(1, hits.Count, $"call {call}");
            }
        }

        [Test]
        public void ABlockPutWhereItSitsDoesNotSteamItAfterAGhost()
        {
            Called();
            fallen = true;
            owner = At(50.5f, 8f);
            Put(19, 1);

            Run(1);

            Assert.IsEmpty(steams);
            AssertAt(19.5f);

            // Up again it comes out by the ordinary rules.
            fallen = false;
            owner = At(20.5f);
            Step();
            Assert.AreEqual(1, steams.Count);
            AssertAt(21.5f);
        }

        [Test]
        public void YouFallBeforeItIsOutAndItComesWhenYouAreUp()
        {
            kettle = helpers.Call(Anna, HelperKind.WalkingKettle);
            fallen = true;

            Run(1);

            Assert.IsEmpty(steams);
            Assert.IsFalse(kettle.IsOut);

            fallen = false;
            Step();
            Assert.IsTrue(kettle.IsOut);
            AssertAt(19.5f);
        }

        [Test]
        public void YouFallWhileItFliesAndItsOrderEnds()
        {
            Called();
            Boil();
            mobs.Clear();
            kettle.Order(new Spot(27, 1), now);
            Assert.IsTrue(kettle.Kick(1f, 0f, now));

            // Down and up again before it lands.
            fallen = true;
            Step();
            fallen = false;
            Run(4);

            AssertAt(19f);
        }

        [Test]
        public void ABlockPutWhereItIsAndItComesOut()
        {
            Called();
            Put(19, 1);

            Step();

            Assert.AreEqual(1, steams.Count);
            AssertAt(21.5f);
        }

        [Test]
        public void APlayerHasOne()
        {
            Assert.IsNull(helpers.Of(Anna));
            kettle = helpers.Call(Anna, HelperKind.WalkingKettle);
            Assert.AreSame(kettle, helpers.Call(Anna, HelperKind.WalkingKettle), "Called again it is the same one.");
            helpers.Call(Ben, HelperKind.WalkingKettle);
            Assert.AreNotSame(helpers.Of(Ben), helpers.Call(Ben, LongArm));

            Assert.AreEqual(2, helpers.All.Count);
            Assert.AreEqual((Anna, HelperKind.WalkingKettle), (kettle.Owner, kettle.Kind));
            Assert.IsTrue(helpers.Remove(Anna));
            Assert.IsFalse(helpers.Remove(Anna));
            Assert.IsNotNull(helpers.Of(Ben));
            helpers.Mark(Anna, 7);
            helpers.Clear();
            Assert.IsEmpty(helpers.All);
        }

        // Ground with holes dug and Blocks put every second, and an owner who runs about on it.
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        public void InADugWorldItIsNeverInABlockAndNeverStaysBehind(int seed)
        {
            var random = new Random(seed);
            for (int y = 1; y < 16; y++)
                for (int x = 0; x < 60; x++)
                    if (random.Next(100) < 30)
                        Put(x, y, random.Next(5) == 0 ? BlockShape.Platform : BlockShape.Full);
            float x0 = 30.5f, y0 = 20.4f;
            owner = new Body(x0, y0, 0.8f, 0.8f);
            Called();
            double far = 0;
            float goal = x0, height = y0;

            for (int tick = 0; tick < 60 * 50; tick++)
            {
                if (tick % 50 == 0)
                {
                    for (int n = 0; n < 12; n++)
                        world[new Spot(random.Next(60), 1 + random.Next(20))] = default;
                    for (int n = 0; n < 4; n++)
                        Put(random.Next(60), 1 + random.Next(20));
                    goal = 2.5f + random.Next(55);
                    height = 1.4f + random.Next(22);
                }
                // The owner is carried to places that are free, as a player would be.
                float x = owner.X + Math.Clamp(goal - owner.X, -0.18f, 0.18f);
                float y = owner.Y + Math.Clamp(height - owner.Y, -0.3f, 0.3f);
                for (int column = (int)(x - 0.39f); column <= (int)(x + 0.39f); column++)
                    for (int row = (int)(y - 0.39f); row <= (int)(y + 0.39f); row++)
                        world[new Spot(column, row)] = default;
                owner = new Body(x, y, 0.8f, 0.8f);
                left = goal < x;

                Step();

                Assert.IsFalse(InABlock(), $"In a Block at {kettle.X}, {kettle.Y}, tick {tick}.");
                double away = Math.Sqrt(Math.Pow(kettle.X - owner.X, 2) + Math.Pow(kettle.Y - owner.Y, 2));
                far = away > 15 ? far + Tick : 0;
                Assert.Less(far, 1.5, $"Left behind at tick {tick}.");
            }
            Assert.Greater(steams.Count, 0);
        }

        private bool InABlock()
        {
            for (int x = (int)(kettle.X - 0.37f); x <= (int)(kettle.X + 0.37f); x++)
                for (int y = (int)(kettle.Y - 0.37f); y <= (int)(kettle.Y + 0.37f); y++)
                {
                    Block block = world[new Spot(x, y)];
                    if (block.Kind != BlockKind.None && block.Shape != BlockShape.Platform
                        && (block.Shape != BlockShape.Half || kettle.Y - 0.37f < y + 0.5f))
                        return true;
                }
            return false;
        }
    }
}
