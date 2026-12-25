using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // docs/sandbox/weapons-and-rarity.md, "Burning, exactly", and the stuck flame that leaps (#82). What everybody hears of
    // it is WorldBurningTests' matter.
    public sealed class BurningTests
    {
        private const int Anna = 1, Bert = 2;
        private static readonly HitTarget Ram = HitTarget.Mob(7), Hush = HitTarget.Boss(0);

        // ---- One fire

        [Test]
        public void SixOverFourSecondsHurtsTwiceASecondInWholePoints()
        {
            CollectionAssert.AreEqual(new[] { 0, 0, 1, 2, 3, 3, 4, 5, 6, 6 }, Enumerable.Range(0, 10).Select(i => Burn.Candle.DoneAfter(i * 0.5)));
            Assert.AreEqual(0, Burn.Candle.DoneAfter(0.99));
            Assert.AreEqual(1, Burn.Candle.DoneAfter(1.01));
            Assert.AreEqual(0, Burn.Candle.DoneAfter(-1));
            Assert.AreEqual(6, Burn.Candle.DoneAfter(99));
        }

        [Test]
        public void ABossBurnsAsStronglyForHalfTheTime()
        {
            Burn boss = Burn.Candle.OnABoss;
            Assert.AreEqual((3, 2.0, Burn.Candle.Strength), (boss.Damage, boss.Lasts, boss.Strength));
            CollectionAssert.AreEqual(new[] { 0, 0, 1, 2, 3, 3 }, Enumerable.Range(0, 6).Select(i => boss.DoneAfter(i * 0.5)));
            Assert.AreEqual(1, new Burn(1, 1).OnABoss.Damage, "never nothing");
        }

        [Test]
        public void WhatIsNoFireIsNone()
        {
            Assert.Throws<ArgumentException>(() => new Burn(0, 4));
            Assert.Throws<ArgumentException>(() => new Burn(6, 0.4));
            Assert.Throws<ArgumentException>(() => new Burn(6, double.NaN));
        }

        private static int Took(Fires fires, double from, double to, double step = 0.05)
        {
            int all = 0;
            for (double now = from + step; now <= to + 1e-9; now += step)
                all += fires.Step(now).Sum(one => one.Damage);
            return all;
        }

        [Test]
        public void HoweverOftenItIsAskedItTakesTheSame([Values(0.01, 0.05, 0.25, 3, 9)] double step)
        {
            var fires = new Fires();
            Assert.IsTrue(fires.Light(Ram, Anna, Burn.Candle, 100));
            Assert.AreEqual(6, Took(fires, 100, 109, step));
            Assert.IsEmpty(fires.Step(200));
        }

        [Test]
        public void LitAgainItBeginsAnewAndBelongsToWhoLitItLast()
        {
            var fires = new Fires();
            fires.Light(Ram, Anna, Burn.Candle, 100);
            Assert.AreEqual(3, Took(fires, 100, 102.2));
            Assert.IsTrue(fires.Light(Ram, Bert, Burn.Candle, 102.2));
            Assert.IsEmpty(fires.Step(103.1), "1 only after a second");
            CollectionAssert.AreEqual(new[] { (Ram, (int?)Bert, 1) }, fires.Step(103.25));
            Assert.AreEqual(5, Took(fires, 103.25, 110));
        }

        [Test]
        public void AWeakerOneDoesNothingUntilTheStrongerIsOut()
        {
            var fires = new Fires();
            var weak = new Burn(5, 4);
            fires.Light(Ram, Anna, Burn.Candle, 100);
            Assert.IsFalse(fires.Light(Ram, Bert, weak, 101));
            Assert.IsTrue(fires.Step(102).All(one => one.Owner == Anna));
            Assert.AreEqual(3, Took(fires, 102, 104));
            Assert.IsTrue(fires.Light(Ram, Bert, weak, 104));
            Assert.AreEqual(5, Took(fires, 104, 110));
        }

        [Test]
        public void AFireWhoseTimeIsUpHoldsNoWeakerOneUp()
        {
            // Between two steps of the Host.
            var fires = new Fires();
            fires.Light(Ram, Anna, Burn.Candle, 100);
            Assert.IsFalse(fires.Light(Ram, Bert, new Burn(5, 4), 103.99));
            Assert.IsTrue(fires.Light(Ram, Bert, new Burn(5, 4), 104.01));
        }

        [Test]
        public void StrongIsDamageASecondAndNotInAll()
        {
            var fires = new Fires();
            fires.Light(Ram, Anna, Burn.Candle, 100);
            Assert.IsFalse(fires.Light(Ram, Bert, new Burn(12, 10), 100.1), "more in all, and slower");
            Assert.IsTrue(fires.Light(Ram, Bert, new Burn(4, 2), 100.1), "less in all, and faster");
        }

        [Test]
        public void EachBurnsByItselfAndOneThatIsOutBurnsNoLonger()
        {
            var fires = new Fires();
            fires.Light(Ram, Anna, Burn.Candle, 100);
            fires.Light(Hush, Bert, Burn.Candle.OnABoss, 100);
            CollectionAssert.AreEqual(new[] { (Hush, 102.0, Bert) }, fires.OnBosses().Select(one => (one.Target, one.Lasting.BurnsUntil, one.Lasting.BurnsBy)));
            CollectionAssert.AreEquivalent(new[] { (Ram, (int?)Anna, 1), (Hush, (int?)Bert, 1) }, fires.Step(101));
            fires.Out(Ram);
            CollectionAssert.AreEqual(new[] { (Hush, (int?)Bert, 2) }, fires.Step(105));
            Assert.IsEmpty(fires.OnBosses());
        }

        [Test]
        public void WhoseFireItIsIsADifferenceAlsoIfItEndsAtTheSameTime()
        {
            var fires = new Fires();
            fires.Light(Hush, Anna, Burn.Candle, 100);
            Lasting annas = fires.OnBosses().Single().Lasting;
            Assert.AreEqual(annas, fires.OnBosses().Single().Lasting);
            fires.Light(Hush, Bert, Burn.Candle, 100);
            Assert.AreNotEqual(annas, fires.OnBosses().Single().Lasting);
        }

        [Test]
        public void ItBurnsOnWhenItsPlayerHasLeftAndIsNobodysThen()
        {
            var fires = new Fires();
            fires.Light(Ram, Anna, Burn.Candle, 100);
            fires.Light(HitTarget.Mob(8), Bert, Burn.Candle, 100);
            fires.Forget(Anna);
            CollectionAssert.AreEquivalent(new[] { (Ram, (int?)null, 6), (HitTarget.Mob(8), (int?)Bert, 6) }, fires.Step(105));
        }

        // ---- The leap

        private static World Flat()
        {
            var world = new World(60, 24);
            for (int x = 0; x < 60; x++)
                for (int y = 0; y < 5; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
            return world;
        }

        private static Body Small(float x, float y = 5.5f) => new Body(x, y, 0.8f, 0.8f);

        private static (int, Body)[] There(params Body[] bodies) => bodies.Select((body, i) => (i + 1, body)).ToArray();

        [TestCase(18.8f, true)]
        [TestCase(19f, false)]
        public void ItSeesEightBlocksFar(float x, bool sees) =>
            Assert.AreEqual(sees ? 1 : (int?)null, FlameLeap.Nearest(Flat(), 10.5f, 5.5f, There(Small(x))));

        [Test]
        public void TheNearestThatItCanSee()
        {
            World world = Flat();
            (int, Body)[] there = There(Small(16), Small(7), Small(13));
            Assert.AreEqual(3, FlameLeap.Nearest(world, 10.5f, 5.5f, there));
            world[new Spot(11, 5)] = new Block(BlockKind.Stone, BlockShape.Platform);
            Assert.AreEqual(3, FlameLeap.Nearest(world, 10.5f, 5.5f, there), "through Platforms");
            world[new Spot(11, 5)] = new Block(BlockKind.Stone);
            Assert.AreEqual(2, FlameLeap.Nearest(world, 10.5f, 5.5f, there));
            Assert.IsNull(FlameLeap.Nearest(world, 10.5f, 5.5f, There()));
            Assert.AreEqual(1, FlameLeap.Nearest(world, 10.5f, 5.5f, There(Small(9), Small(9))), "of two as near the first");
        }

        // When, and whom.
        private static (double At, int? Hit) Fly(FlameLeap leap, World world, Func<double, (int, Body)[]> there, double step = 0.01)
        {
            for (double now = 100 + step; now < 110; now += step)
            {
                int? hit = leap.Step(world, there(now), now);
                if (leap.IsOver)
                    return (now - 100, hit);
                Assert.IsNull(hit);
            }
            throw new AssertionException("It never ends.");
        }

        [Test]
        public void ItFliesSixteenASecond([Values(0.01, 0.05, 0.25)] double step)
        {
            // From 10.5 to where it touches: 0.4 and 0.25 before the middle.
            (double at, int? hit) = Fly(new FlameLeap(Anna, 10.5f, 5.5f, 1, 100), Flat(), now => There(Small(17.55f)), step);
            Assert.AreEqual(1, hit);
            Assert.AreEqual(6.4 / 16, at, step + 0.01);
        }

        [Test]
        public void ItFollowsWhoeverRuns()
        {
            Body Runs(double now) => Small(13 + (float)(now - 100) * 6, 5.5f + (float)(now - 100) * 4);
            Assert.AreEqual(1, Fly(new FlameLeap(Anna, 10.5f, 5.5f, 1, 100), Flat(), now => There(Runs(now))).Hit);
        }

        [Test]
        public void AfterTwelveBlocksItIsLost()
        {
            (double at, int? hit) = Fly(new FlameLeap(Anna, 10.5f, 5.5f, 1, 100), Flat(), now => There(Small(14 + (float)(now - 100) * 16)));
            Assert.IsNull(hit);
            Assert.AreEqual(12 / 16.0, at, 0.03);
        }

        [Test]
        public void ItHitsWhomeverItTouchesFirst() =>
            Assert.AreEqual(2, Fly(new FlameLeap(Anna, 10.5f, 5.5f, 1, 100), Flat(), now => There(Small(17), Small(14))).Hit);

        [Test]
        public void ABlockPutInItsWayStopsItButNoPlatform([Values] bool platform)
        {
            World world = Flat();
            world[new Spot(13, 5)] = new Block(BlockKind.Stone, platform ? BlockShape.Platform : BlockShape.Full);
            Assert.AreEqual(platform ? 1 : (int?)null, Fly(new FlameLeap(Anna, 10.5f, 5.5f, 1, 100), world, now => There(Small(17))).Hit);
        }

        [Test]
        public void FromAboveAPlatformStopsNeitherItsLookNorItself()
        {
            World world = Flat();
            world[new Spot(10, 7)] = new Block(BlockKind.Stone, BlockShape.Platform);
            Assert.AreEqual(1, FlameLeap.Nearest(world, 10.5f, 9.5f, There(Small(10.5f))));
            Assert.AreEqual(1, Fly(new FlameLeap(Anna, 10.5f, 9.5f, 1, 100), world, now => There(Small(10.5f))).Hit);
        }

        [Test]
        public void ItIsLostWhenItsTargetIsGone()
        {
            var leap = new FlameLeap(Anna, 10.5f, 5.5f, 1, 100);
            Assert.IsNull(leap.Step(Flat(), new[] { (2, Small(12)) }, 100.5));
            Assert.IsTrue(leap.IsOver);
        }

        [TestCase(BlockShape.Full, CellSide.Left, 9.75f, 5.5f)]
        [TestCase(BlockShape.Full, CellSide.Right, 11.25f, 5.5f)]
        [TestCase(BlockShape.Full, CellSide.Top, 10.5f, 6.25f)]
        [TestCase(BlockShape.Full, CellSide.Bottom, 10.5f, 4.75f)]
        [TestCase(BlockShape.Half, CellSide.Top, 10.5f, 5.75f)]
        [TestCase(BlockShape.RisesRight, CellSide.Slope, 10.323f, 5.677f)]
        [TestCase(BlockShape.RisesLeft, CellSide.Slope, 10.677f, 5.677f)]
        public void ItsMiddleIsALittleOffItsSide(BlockShape shape, CellSide side, float x, float y)
        {
            World world = Flat();
            world[new Spot(10, 5)] = new Block(BlockKind.Stone, shape);
            (float X, float Y) middle = new StuckFlame(new Spot(10, 5), side, Anna, 200).Middle(world);
            Assert.AreEqual(x, middle.X, 0.001f);
            Assert.AreEqual(y, middle.Y, 0.001f);
        }

        // ---- What the Host says to a hit on it

        private static readonly Spot Wall = new Spot(13, 5);

        private static WeaponHost Kindled(World world, params CellSide[] sides)
        {
            var host = new WeaponHost();
            world[Wall] = new Block(BlockKind.Stone);
            foreach (CellSide side in sides)
                Assert.IsTrue(host.Flames.Stick(world, Bert, Wall, side, 100));
            return host;
        }

        private static HitRefusal Use(WeaponHost host, ItemKind weapon, int use, int strength = 1, bool big = false, double at = 100, float x = 11.5f)
        {
            var bag = new Bag();
            bag.Put(1, new Stack(weapon, 1));
            return host.Use(new Blow(Anna, use, weapon, weapon, x, 5.4f, 1, 0, at, strength, isBig: big), bag, new Body(x, 5.4f, 0.8f, 0.8f), at, out _, 9);
        }

        [Test]
        public void OneSwingAsksEachFlameItReachesOnce()
        {
            World world = Flat();
            WeaponHost host = Kindled(world, CellSide.Left, CellSide.Top);
            Assert.AreEqual(HitRefusal.None, Use(host, ItemKind.StrayHand, 1));
            Assert.AreEqual(HitRefusal.UnknownUse, host.HitFlame(Anna, 2, world, Wall, CellSide.Left, 100));
            Assert.AreEqual(HitRefusal.UnknownUse, host.HitFlame(Anna, 1, world, Wall, CellSide.Left, 106), "long ago");
            Assert.AreEqual(HitRefusal.NothingThere, host.HitFlame(Anna, 1, world, Wall, CellSide.Right, 100));
            Assert.AreEqual(HitRefusal.None, host.HitFlame(Anna, 1, world, Wall, CellSide.Left, 100));
            Assert.AreEqual(HitRefusal.AlreadyHit, host.HitFlame(Anna, 1, world, Wall, CellSide.Left, 100));
            Assert.AreEqual(HitRefusal.None, host.HitFlame(Anna, 1, world, Wall, CellSide.Top, 100));
            Assert.AreEqual(2, host.Flames.All.Count, "whether they leap is not said here");
        }

        [Test]
        public void AUseThatWasRefusedOrIsTooFarOffHitsNone()
        {
            World world = Flat();
            WeaponHost host = Kindled(world, CellSide.Left);
            Assert.AreEqual(HitRefusal.None, Use(host, ItemKind.StrayHand, 1, x: 6));
            Assert.AreEqual(HitRefusal.TooFar, host.HitFlame(Anna, 1, world, Wall, CellSide.Left, 100));
            Assert.AreEqual(HitRefusal.NotCarried, host.Use(new Blow(Anna, 2, ItemKind.StrayHand, ItemKind.StrayHand, 11.5f, 5.4f, 1, 0, 100), new Bag(),
                new Body(11.5f, 5.4f, 0.8f, 0.8f), 100, out _));
            Assert.AreEqual(HitRefusal.NotCarried, host.HitFlame(Anna, 2, world, Wall, CellSide.Left, 100));
        }

        [Test]
        public void AShotIsUsedUpWhenItLeapsAndABigFlameIsNot([Values] bool big)
        {
            World world = Flat();
            WeaponHost host = Kindled(world, CellSide.Left, CellSide.Top);
            Assert.AreEqual(HitRefusal.None, Use(host, ItemKind.PocketCandle, 1, big: big));
            Assert.AreEqual(HitRefusal.None, host.HitFlame(Anna, 1, world, Wall, CellSide.Left, 100.2));
            host.UseUp(Anna, 1);
            HitRefusal then = big ? HitRefusal.None : HitRefusal.AlreadyHit;
            Assert.AreEqual(then, host.HitFlame(Anna, 1, world, Wall, CellSide.Top, 100.2));
            Assert.AreEqual(then, host.Hit(Anna, 1, 7, Small(12.5f), 100.2).Refusal);
        }

        [Test]
        public void AShotAtAFlameThatOnlyFlickersGoesOn()
        {
            World world = Flat();
            WeaponHost host = Kindled(world, CellSide.Left, CellSide.Top);
            Use(host, ItemKind.PocketCandle, 1);
            Assert.AreEqual(HitRefusal.None, host.HitFlame(Anna, 1, world, Wall, CellSide.Left, 100.2));
            Assert.AreEqual(HitRefusal.AlreadyHit, host.HitFlame(Anna, 1, world, Wall, CellSide.Left, 100.2));
            Assert.AreEqual(HitRefusal.None, host.HitFlame(Anna, 1, world, Wall, CellSide.Top, 100.2));
            Assert.AreEqual(HitRefusal.None, host.Hit(Anna, 1, 7, Small(12.5f), 100.2).Refusal);
        }

        [Test]
        public void AShotThatHasHitSomebodyHitsNoFlameButABigFlameDoes([Values] bool big)
        {
            World world = Flat();
            WeaponHost host = Kindled(world, CellSide.Left);
            Use(host, ItemKind.PocketCandle, 1, big: big);
            Assert.AreEqual(HitRefusal.None, host.Hit(Anna, 1, 7, Small(12.5f), 100.2).Refusal);
            Assert.AreEqual(big ? HitRefusal.None : HitRefusal.AlreadyHit, host.HitFlame(Anna, 1, world, Wall, CellSide.Left, 100.2));
        }

        // Before the next step of the Host puts it out.
        [TestCase(BlockKind.None, BlockShape.Full, 0)]
        [TestCase(BlockKind.Stone, BlockShape.Platform, 0)]
        [TestCase(BlockKind.Stone, BlockShape.RisesRight, 0)]
        [TestCase(BlockKind.Stone, BlockShape.Full, StuckFlames.Burns)]
        public void AFlameThatIsOutOrHasLostItsSideIsNotThere(BlockKind kind, BlockShape shape, double later)
        {
            World world = Flat();
            CellSide side = shape == BlockShape.RisesRight ? CellSide.Top : CellSide.Left;
            WeaponHost host = Kindled(world, side);
            double now = 100 + later;
            Assert.AreEqual(HitRefusal.None, Use(host, ItemKind.StrayHand, 1, at: now));
            world[Wall] = kind == BlockKind.None ? default : new Block(kind, shape);
            Assert.AreEqual(HitRefusal.NothingThere, host.HitFlame(Anna, 1, world, Wall, side, now));
        }

        [Test]
        public void APullOutThatHitsItTakesTheLampUp()
        {
            World world = Flat();
            WeaponHost host = Kindled(world, CellSide.Left, CellSide.Top);
            var bag = new Bag();
            bag.Put(1, new Stack(ItemKind.StreetLamp, 1));
            var seen = new Body(11.5f, 5.4f, 0.8f, 0.8f);
            Blow With(int use, int strength, double at) => new Blow(Anna, use, ItemKind.StreetLamp, ItemKind.StreetLamp, 11.5f, 5.4f, 1, 0, at, strength);
            Assert.AreEqual(HitRefusal.None, host.Use(With(1, 1, 100), bag, seen, 100, out _));
            Assert.AreEqual(HitRefusal.None, host.Plant(Anna, 1, world, new Spot(12, 5), null, seen, 100.2));
            Assert.AreEqual(HitRefusal.None, host.Use(With(2, 2, 102), bag, seen, 102, out _));
            Assert.AreEqual(HitRefusal.None, host.HitFlame(Anna, 2, world, Wall, CellSide.Left, 102.05));
            Assert.IsNull(host.Lamps.Of(Anna));
            Assert.AreEqual(HitRefusal.None, host.HitFlame(Anna, 2, world, Wall, CellSide.Top, 102.05), "the same blow");
        }

        [Test]
        public void WhoeverGetsTheNumberOfOneWhoHasLeftHasNoneOfTheirFlames()
        {
            World world = Flat();
            WeaponHost host = Kindled(world, CellSide.Left, CellSide.Top, CellSide.Right);
            StuckFlame There(CellSide side) => host.Flames.Of(world, Wall, side, 105).Value;
            host.Flames.Forget(Anna);
            Assert.IsFalse(There(CellSide.Left).OwnerHasLeft);
            host.Flames.Forget(Bert);
            Assert.IsTrue(There(CellSide.Left).OwnerHasLeft);
            // Three of their own, and the old ones stay; one that is lit again is still nobody's.
            for (int x = 20; x < 24; x++)
            {
                world[new Spot(x, 5)] = new Block(BlockKind.Stone);
                Assert.IsTrue(host.Flames.Stick(world, Bert, new Spot(x, 5), CellSide.Top, 101));
            }
            host.Flames.Stick(world, Bert, Wall, CellSide.Left, 102);
            CollectionAssert.AreEquivalent(new[] { (13, true), (13, true), (13, true), (21, false), (22, false), (23, false) },
                host.Flames.All.Select(one => (one.Spot.X, one.OwnerHasLeft)));
        }

        [Test]
        public void AStoneAndANoteReachItAndGoOn([Values(ItemKind.NineSkips, ItemKind.LowNote)] ItemKind weapon)
        {
            World world = Flat();
            WeaponHost host = Kindled(world, CellSide.Left, CellSide.Top);
            Assert.AreEqual(HitRefusal.None, Use(host, weapon, 1));
            var hit = new List<CellSide>();
            for (double now = 100; now < 101; now += 0.02)
                foreach (CellSide side in new[] { CellSide.Left, CellSide.Top })
                    if (host.HitFlame(Anna, 1, world, Wall, side, now) == HitRefusal.None)
                        hit.Add(side);
            CollectionAssert.AreEquivalent(new[] { CellSide.Left, CellSide.Top }, hit);
            // One that is far out of its way.
            var far = new Spot(13, 12);
            world[far] = new Block(BlockKind.Stone);
            Assert.IsTrue(host.Flames.Stick(world, Bert, far, CellSide.Left, 101));
            Assert.AreEqual(HitRefusal.TooFar, host.HitFlame(Anna, 1, world, far, CellSide.Left, 101));
        }

        [Test]
        public void TheFlameThatSticksMakesNoneLeapAndMothsOfABigSparkNeither()
        {
            World world = Flat();
            WeaponHost host = Kindled(world, CellSide.Left);
            Use(host, ItemKind.PocketCandle, 1);
            Assert.AreEqual(HitRefusal.None, Use(host, ItemKind.PocketCandle, 2, strength: 2, at: 101));
            Assert.AreEqual(HitRefusal.UnknownUse, host.HitFlame(Anna, 2, world, Wall, CellSide.Left, 101.2));
            Assert.AreEqual(HitRefusal.None, host.Stick(Anna, 2, world, Wall, CellSide.Left, 101.2), "it burns as if new");
            Assert.AreEqual(HitRefusal.None, Use(host, ItemKind.PorchLight, 3, big: true, at: 103));
            Assert.AreEqual(HitRefusal.TooFar, host.HitFlame(Anna, 3, world, Wall, CellSide.Left, 103.2));
        }

        [Test]
        public void OnlyTheCandlesBigSparkSetsOnFire()
        {
            foreach (ItemKind kind in new[] { ItemKind.PocketCandle, ItemKind.LowNote, ItemKind.PorchLight })
                foreach (bool big in new[] { false, true })
                {
                    var host = new WeaponHost();
                    Assert.AreEqual(HitRefusal.None, Use(host, kind, 1, big: big));
                    Assert.AreEqual(big && kind == ItemKind.PocketCandle ? 6 : (int?)null, host.BurnOf(Anna, 1)?.Damage, $"{kind} {big}");
                    Assert.IsNull(host.BurnOf(Anna, 2));
                }
        }
    }
}
