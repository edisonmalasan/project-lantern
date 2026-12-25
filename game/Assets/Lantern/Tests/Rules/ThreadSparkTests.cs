using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The Pocket Candle and the Low Note along a thread (slice 0 of ticket-land-weapons.md, "Spark arrival").</summary>
    public sealed class ThreadSparkTests
    {
        private const int Anna = 1, Ben = 2;
        private static readonly ThreadEnd Hook = ThreadEnd.OnObject(new Spot(20, 12)), OnMob = ThreadEnd.OnMob(7), OnFriend = ThreadEnd.OnPlayer(Ben),
            OnPart = ThreadEnd.OnBossPart(3, 2);

        private WeaponHost host;
        private World world;
        private Bag bag;
        private double now;
        private int uses;

        [SetUp]
        public void AnnaWithHerLights()
        {
            host = new WeaponHost();
            world = new World(60, 40);
            bag = new Bag();
            int place = 1;
            foreach (ItemKind weapon in new[] { ItemKind.PocketCandle, ItemKind.LowNote, ItemKind.PorchLight, ItemKind.TenDrops, ItemKind.WalkingKettle })
                bag.Put(place++, new Stack(weapon, 1));
            now = 100;
            uses = 0;
        }

        private static Body Point(float x, float y = 10) => new Body(x, y, 0, 0);

        // From 10, 10.
        private Blow Use(ItemKind weapon, ThreadEnd thread, int strength = 1, bool isBig = false, ThreadHistory? history = null)
        {
            var said = new Blow(Anna, ++uses, weapon, weapon, 10, 10, 1, 0, now, strength, isBig: isBig, thread: thread, movesX: 5, movesY: 6);
            Assert.AreEqual(HitRefusal.None, host.Use(said, bag, new Body(10, 10, 0.8f, 0.8f), now, out Blow accepted, 9, history ?? new ThreadHistory(thread, default, 0)));
            return accepted;
        }

        private HitAnswer Hit(HitTarget target, Body at, Body? end, int piece = 0) =>
            host.Hit(Anna, new WeaponHit(Anna, uses, target, now, piece), at, world, now, end: end);

        // ---- Which, when and where

        [Test]
        public void TheNumbersAreTheSheets()
        {
            string sheet = Sheets.Read("docs/sandbox/first-weapons.md");
            float Number(string pattern) => float.Parse(Regex.Match(sheet, pattern).Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
            Assert.AreEqual(Number(@"\*\*runs along the thread\*\* at (\d+) a second"), ThreadSpark.Speed);
            Assert.AreEqual(Number(@"aim along it \(within (\d+) degrees\)"), ThreadSpark.Along);
            Assert.AreEqual(Number(@"A hook: it leaps on to a Mob within (\d+) Blocks"), ThreadSpark.FromHook);
            Assert.AreEqual(Number(@"leaps from them to the nearest Mob within (\d+) Blocks"), ThreadSpark.FromFriend);
            Assert.AreEqual(Number(@"strikes with full strength ([\d.]+) round it"), ThreadSpark.Round);
        }

        [TestCase(ItemKind.PocketCandle, false, true)]
        [TestCase(ItemKind.LowNote, false, true)]
        [TestCase(ItemKind.PocketCandle, true, false)]
        [TestCase(ItemKind.LowNote, true, false)]
        [TestCase(ItemKind.PorchLight, false, false)]
        [TestCase(ItemKind.TenDrops, false, false)]
        [TestCase(ItemKind.WalkingKettle, false, false)]
        public void OnlyThePlainCandleAndNoteRunAlongAThread(ItemKind weapon, bool isBig, bool runs)
        {
            Blow blow = Use(weapon, Hook, isBig: isBig);
            Assert.AreEqual((runs, runs ? Hook : default, 0f, 0f), (ThreadSpark.Runs(blow), blow.Thread, blow.MovesX, blow.MovesY));
        }

        [Test]
        public void TheThreadMustBeThereAtThatMoment()
        {
            Assert.IsTrue(ThreadSpark.Runs(Use(ItemKind.PocketCandle, Hook, history: new ThreadHistory(default, Hook, 100.01))), "the Host heard late");
            foreach (ThreadHistory history in new[] { new ThreadHistory(default, Hook, 100), new ThreadHistory(OnMob, default, 0), default })
            {
                now += 1;
                Assert.IsFalse(ThreadSpark.Runs(Use(ItemKind.PocketCandle, Hook, history: history)));
            }
        }

        [TestCase(0, true)]
        [TestCase(19.9, true)]
        [TestCase(20, true)]
        [TestCase(20.1, false)]
        [TestCase(90, false)]
        [TestCase(180, false)]
        public void TheAimMayBeTwentyDegreesOff(double degrees, bool isAlong)
        {
            foreach (int side in new[] { -1, 1 })
            {
                // The thread goes up to the left.
                double way = (135 + side * degrees) * Math.PI / 180;
                Assert.AreEqual(isAlong, ThreadSpark.IsAlong(10, 10, 5, 15, (float)(3 * Math.Cos(way)), (float)(3 * Math.Sin(way))));
            }
        }

        [Test]
        public void WithoutAnAimItIsAlongUnlessThereIsNoWay()
        {
            Assert.IsTrue(ThreadSpark.IsAlong(10, 10, 5, 15, 0, 0));
            Assert.IsFalse(ThreadSpark.IsAlong(10, 10, 10, 10, 0, 0));
            Assert.IsFalse(ThreadSpark.IsAlong(10, 10, 10, 10, 1, 0));
        }

        [Test]
        public void ItRunsTwentyTwoBlocksASecondToWhereTheEndIsNow()
        {
            Blow blow = Use(ItemKind.LowNote, Hook);
            Assert.AreEqual(0f, ThreadSpark.Part(blow, 21, 10, 99));
            Assert.AreEqual(0.5f, ThreadSpark.Part(blow, 21, 10, 100.25), 1e-5);
            Assert.AreEqual(0.25f, ThreadSpark.Part(blow, 10, 32, 100.25), 1e-5, "it went further off meanwhile");
            Assert.Less(ThreadSpark.Part(blow, 21, 10, 100.49), 1);
            Assert.AreEqual(1f, ThreadSpark.Part(blow, 21, 10, 100.51));
            Assert.AreEqual(1f, ThreadSpark.Part(blow, 21, 10, 110));
            Assert.AreEqual(1f, ThreadSpark.Part(blow, 10, 10, 100));
        }

        // ---- Whom it hits, on their PC. The end is at 20, 10.

        private HitTarget[] Struck(ItemKind weapon, ThreadEnd thread, bool hasLetGo, params (HitTarget, Body)[] there)
        {
            now += 1;
            return ThreadSpark.Struck(world, Use(weapon, thread), 20, 10, hasLetGo, there).ToArray();
        }

        private static (HitTarget, Body) A(int mob, float x, float y = 10) => (HitTarget.Mob(mob), Point(x, y));

        [Test]
        public void TheFlameHitsWhatTheThreadIsTiedTo()
        {
            CollectionAssert.AreEqual(new[] { HitTarget.Mob(7) }, Struck(ItemKind.PocketCandle, OnMob, false, A(8, 20), A(7, 20.4f)));
            CollectionAssert.IsEmpty(Struck(ItemKind.PocketCandle, OnMob, false, A(8, 20)), "it leaps on to nobody else");
            (HitTarget, Body) Of(int boss, byte part) => (HitTarget.BossPart(boss, part), Point(20));
            CollectionAssert.AreEqual(new[] { HitTarget.BossPart(3, 2) }, Struck(ItemKind.PocketCandle, OnPart, false, A(3, 20), Of(3, 1), Of(4, 2),
                (HitTarget.Boss(3), Point(20)), Of(3, 2)));
        }

        [Test]
        public void FromAHookAndAFriendItLeapsToTheNearestThatItSees()
        {
            foreach ((ThreadEnd end, bool hasLetGo, float far) in new[] { (Hook, false, 3f), (OnFriend, false, 5f), (OnFriend, true, 3f), (OnMob, true, 3f), (OnPart, true, 3f) })
            {
                CollectionAssert.AreEqual(new[] { HitTarget.Mob(8) }, Struck(ItemKind.PocketCandle, end, hasLetGo, A(7, 20 - far + 0.02f), A(8, 20, 10 + far - 0.05f)));
                CollectionAssert.IsEmpty(Struck(ItemKind.PocketCandle, end, hasLetGo, A(7, 20 + far + 0.01f)), $"{end}, {hasLetGo}");
                // Not to what holds a friend fast.
                CollectionAssert.AreEqual(new[] { HitTarget.Mob(8) }, Struck(ItemKind.PocketCandle, end, hasLetGo, (HitTarget.Snare(1), Point(20)), A(8, 21)));
            }
            // As far to his side.
            CollectionAssert.AreEqual(new[] { HitTarget.Mob(8) }, Struck(ItemKind.PocketCandle, Hook, false, (HitTarget.Mob(8), new Body(25, 10, 4.2f, 1))));
            world[new Spot(21, 10)] = world[new Spot(21, 9)] = new Block(BlockKind.Stone);
            CollectionAssert.AreEqual(new[] { HitTarget.Mob(8) }, Struck(ItemKind.PocketCandle, OnFriend, false, A(7, 22.5f), A(8, 17)));
        }

        [Test]
        public void AFlameLeavesTheFaceThatItsHookIsOn()
        {
            // The thread is tied to the left face of this one, and to the lower face of that.
            world[new Spot(20, 10)] = new Block(BlockKind.Stone);
            Blow blow = Use(ItemKind.PocketCandle, ThreadEnd.OnBlock(new Spot(20, 10), CellSide.Left));
            CollectionAssert.AreEqual(new[] { HitTarget.Mob(7) }, ThreadSpark.Struck(world, blow, 20, 10.5f, false, new[] { A(7, 18, 11) }));
        }

        [Test]
        public void TheNoteStrikesAllRoundTheEndAlsoThroughBlocks()
        {
            world[new Spot(21, 10)] = world[new Spot(21, 9)] = new Block(BlockKind.Stone);
            foreach (ThreadEnd end in new[] { Hook, OnMob, OnFriend })
                foreach (bool hasLetGo in new[] { false, true })
                    CollectionAssert.AreEquivalent(new[] { HitTarget.Mob(7), HitTarget.Mob(8), HitTarget.Snare(1) },
                        Struck(ItemKind.LowNote, end, hasLetGo, A(7, 20), A(8, 21.49f), A(9, 20, 11.51f), (HitTarget.Snare(1), Point(20, 9))));
        }

        [Test]
        public void OfABossAndHisPartTheNoteStrikesOne()
        {
            HitTarget boss = HitTarget.Boss(3), part = HitTarget.BossPart(3);
            CollectionAssert.AreEqual(new[] { part }, Struck(ItemKind.LowNote, Hook, false, (boss, Point(20.5f)), (part, Point(19.5f))), "as near");
            CollectionAssert.AreEqual(new[] { boss }, Struck(ItemKind.LowNote, Hook, false, (part, Point(21)), (boss, Point(20.5f))));
        }

        [Test]
        public void WhatRunsAlongNoThreadStrikesNobodyThere() =>
            Assert.Throws<ArgumentException>(() => ThreadSpark.Struck(world, Use(ItemKind.LowNote, default), 20, 10, false, new[] { A(7, 20) }));

        // ---- What the Host says to it

        [Test]
        public void TheFlameHasOneTargetAndTheNoteEachOnce()
        {
            Use(ItemKind.PocketCandle, Hook);
            now += 0.5;
            HitAnswer answer = Hit(HitTarget.Mob(7), Point(20), Point(20));
            Assert.AreEqual((HitRefusal.None, 8, 1), (answer.Refusal, answer.Damage, answer.Light));
            Assert.AreEqual(HitRefusal.AlreadyHit, Hit(HitTarget.Mob(8), Point(20), Point(20)).Refusal);

            Use(ItemKind.LowNote, Hook);
            now += 0.5;
            answer = Hit(HitTarget.Mob(7), Point(20), Point(20));
            Assert.AreEqual((HitRefusal.None, 26, 1), (answer.Refusal, answer.Damage, answer.Light));
            answer = Hit(HitTarget.Mob(8), Point(20), Point(20));
            Assert.AreEqual((HitRefusal.None, 26, 0), (answer.Refusal, answer.Damage, answer.Light));
            Assert.AreEqual(HitRefusal.AlreadyHit, Hit(HitTarget.Mob(7), Point(20), Point(20)).Refusal);
            Assert.AreEqual(HitRefusal.UnknownUse, Hit(HitTarget.Mob(9), Point(20), Point(20), piece: 1).Refusal);
            Assert.AreEqual(HitRefusal.NothingThere, Hit(HitTarget.Mob(9), Point(20), null).Refusal, "the end is gone");
        }

        [Test]
        public void ABrokenOffOrAnOldOneHitsNobody()
        {
            Use(ItemKind.LowNote, Hook);
            Assert.IsTrue(host.Stopped(Anna, uses));
            Assert.AreEqual(HitRefusal.UnknownUse, Hit(HitTarget.Mob(7), Point(12), Point(12)).Refusal);
            now += 1;
            Use(ItemKind.LowNote, Hook);
            now += 5;
            Assert.AreEqual(HitRefusal.UnknownUse, Hit(HitTarget.Mob(7), Point(12), Point(12)).Refusal);
        }

        // 2.5 more than it says, for the Host sees a late picture.
        [TestCase(ItemKind.PocketCandle, ThreadTo.Object, 5.5f)]
        [TestCase(ItemKind.PocketCandle, ThreadTo.Player, 7.5f)]
        [TestCase(ItemKind.LowNote, ThreadTo.Object, 4f)]
        [TestCase(ItemKind.LowNote, ThreadTo.Player, 4f)]
        [TestCase(ItemKind.LowNote, ThreadTo.Mob, 4f)]
        public void ItReachesOnlySoFarFromTheEnd(ItemKind weapon, ThreadTo to, float far)
        {
            ThreadEnd end = to == ThreadTo.Object ? Hook : to == ThreadTo.Player ? OnFriend : OnMob;
            Use(weapon, end);
            now += 0.5;
            Assert.AreEqual(HitRefusal.TooFar, Hit(HitTarget.Mob(8), Point(20 + far + 0.05f), Point(20)).Refusal);
            Assert.AreEqual(HitRefusal.None, Hit(HitTarget.Mob(8), Point(20 + far - 0.05f), Point(20)).Refusal);
        }

        [Test]
        public void WhileItIsTiedToAMobOrAPartTheFlameHitsNobodyElse()
        {
            Use(ItemKind.PocketCandle, OnMob);
            Assert.AreEqual(HitRefusal.TooFar, Hit(HitTarget.Mob(8), Point(12), Point(12)).Refusal);
            Assert.AreEqual(HitRefusal.None, Hit(HitTarget.Mob(7), Point(12), Point(12)).Refusal);
            now += 1;
            Use(ItemKind.PocketCandle, OnPart);
            Assert.AreEqual(HitRefusal.TooFar, Hit(HitTarget.BossPart(3, 1), Point(12), Point(12)).Refusal);
            Assert.AreEqual(HitRefusal.None, Hit(HitTarget.BossPart(3, 2), Point(12), Point(12)).Refusal);
        }

        [Test]
        public void ItCannotBeThereBeforeItHasRunThere()
        {
            // 2.2 for how unsure the time is, and 2.5 for the late picture; after 0.1 s 2.2 more.
            Use(ItemKind.LowNote, Hook);
            Assert.AreEqual(HitRefusal.TooFar, Hit(HitTarget.Mob(7), Point(14.8f), Point(14.8f)).Refusal);
            Assert.AreEqual(HitRefusal.None, Hit(HitTarget.Mob(7), Point(14.6f), Point(14.6f)).Refusal);
            now += 0.1;
            Assert.AreEqual(HitRefusal.TooFar, Hit(HitTarget.Mob(8), Point(17), Point(17)).Refusal);
            Assert.AreEqual(HitRefusal.None, Hit(HitTarget.Mob(8), Point(16.8f), Point(16.8f)).Refusal);
        }

        [Test]
        public void ItDoesNothingElseOnItsWay([Values] bool runs)
        {
            ThreadEnd thread = runs ? Hook : default;
            var wall = new Spot(12, 10);
            world[wall] = new Block(BlockKind.Stone);
            Use(ItemKind.PocketCandle, thread);
            now += Hand.StickHold;
            Assert.AreEqual(2, Use(ItemKind.PocketCandle, thread, strength: 2).Strength);
            now += 0.1;
            Assert.AreEqual(runs ? HitRefusal.UnknownUse : HitRefusal.None, host.Stick(Anna, uses, world, wall, CellSide.Left, now), "it sticks to nothing");

            now += 1;
            Assert.IsTrue(host.Flames.Stick(world, Ben, wall, CellSide.Left, now));
            Use(ItemKind.PocketCandle, thread);
            now += 0.1;
            Assert.AreEqual(runs ? HitRefusal.TooFar : HitRefusal.None, host.HitFlame(Anna, uses, world, wall, CellSide.Left, now), "it sets no flame leaping");

            now += 1;
            var stones = new Bag();
            stones.Put(1, new Stack(ItemKind.NineSkips, 1));
            Assert.AreEqual(HitRefusal.None, host.Use(new Blow(Ben, 1, ItemKind.NineSkips, ItemKind.NineSkips, 11, 10.5f, 0, 1, now), stones, new Body(11, 10.5f, 0.8f, 0.8f), now, out _));
            Use(ItemKind.PocketCandle, thread);
            now += 0.1;
            StoneState stone = new SkipStone(new Blow(Ben, 1, ItemKind.NineSkips, ItemKind.NineSkips, 11, 10.5f, 0, 1, now - 0.1)).At(world, now);
            Assert.AreEqual(runs ? HitRefusal.UnknownUse : HitRefusal.None,
                host.Bat(Anna, uses, Ben, 1, 0, stone.X, stone.Y, 1, 0, false, now, stone.Skips, world, now, out _), "it bats no stone");
        }
    }
}
