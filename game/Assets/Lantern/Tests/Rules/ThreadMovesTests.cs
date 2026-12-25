using System;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>What a thread adds to Steel and to Shot, and when the Host allows it (slice 0 of ticket-land-weapons.md).</summary>
    public sealed class ThreadMovesTests
    {
        private const int Anna = 1, Dummy = 7;
        private static readonly ThreadEnd Hook = ThreadEnd.OnObject(new Spot(3, 14)), Other = ThreadEnd.OnObject(new Spot(9, 14));

        private WeaponHost host;
        private Bag bag;
        private double now;
        private int uses;

        [SetUp]
        public void AnnaWithEverything()
        {
            host = new WeaponHost();
            bag = new Bag();
            int place = 1;
            foreach (ItemKind weapon in new[] { ItemKind.StrayHand, ItemKind.Doorknocker, ItemKind.StreetLamp, ItemKind.PondOnAStick, ItemKind.Springbow,
                ItemKind.StayThere, ItemKind.NineSkips, ItemKind.PocketCandle, ItemKind.WalkingKettle })
                bag.Put(place++, new Stack(weapon, 1));
            now = 100;
            uses = 0;
        }

        private static ThreadHistory Hangs => new ThreadHistory(Hook, Other, 50);

        private Blow Use(ItemKind weapon, float movesX, float movesY, ThreadHistory? history = null, ThreadEnd? named = null, int strength = 1)
        {
            var said = new Blow(Anna, ++uses, weapon, weapon, 0, 10, 1, 0, now, strength, thread: named ?? Hook, movesX: movesX, movesY: movesY);
            Assert.AreEqual(HitRefusal.None, host.Use(said, bag, new Body(0, 10, 0.8f, 1.8f), now, out Blow accepted, 0, history ?? Hangs));
            return accepted;
        }

        private HitAnswer Hit(float near = 0.5f, int enemy = Dummy) => host.Hit(Anna, uses, enemy, new Body(near + 0.5f, 10, 1, 1), now);

        private static void IsOrdinary(Blow blow, string why = null) =>
            Assert.AreEqual((default(ThreadEnd), 0f, 0f), (blow.Thread, blow.MovesX, blow.MovesY), why);

        [Test]
        public void TheNumbersAreTheSheets()
        {
            string sheet = Sheets.Read("docs/sandbox/first-weapons.md");
            Match steel = Regex.Match(sheet, @"from 100% standing still to (\d+)% at (\d+) a second");
            Assert.AreEqual(ThreadMoves.Fastest, float.Parse(steel.Groups[2].Value));
            Assert.AreEqual(int.Parse(steel.Groups[1].Value), ThreadMoves.Steel(100, new Blow(Anna, 1, ItemKind.StrayHand, ItemKind.StrayHand, 0, 0, 1, 0, 0, movesX: 22)));
            StringAssert.Contains("or within 0.3 s of letting go", sheet);
            Assert.AreEqual(0.3, ThreadMoves.Lately);
            float bow = float.Parse(Regex.Match(sheet, @"The fastest it can ever be is (\d+) a second").Groups[1].Value);
            for (int click = 1; click <= 3; click++)
                Assert.AreEqual(bow, Weapon.Springbow.Of(click).Fastest);
            Assert.AreEqual(28, Weapon.NineSkips.Of(1).Fastest);
        }

        [TestCase(ItemKind.StrayHand, 0f, 0f, 10)]
        // 10.45 and 10.5: the half goes up.
        [TestCase(ItemKind.StrayHand, 2f, 0f, 10)]
        [TestCase(ItemKind.StrayHand, -2.2f, 0f, 11)]
        [TestCase(ItemKind.StrayHand, 0f, 11f, 13)]
        [TestCase(ItemKind.StrayHand, 13.2f, -17.6f, 15)]
        [TestCase(ItemKind.StrayHand, 300f, 400f, 15)]
        [TestCase(ItemKind.Doorknocker, 22f, 0f, 14)]
        [TestCase(ItemKind.StreetLamp, 22f, 0f, 53)]
        [TestCase(ItemKind.PondOnAStick, 22f, 0f, 54)]
        // Neither its baton nor a flame does more.
        [TestCase(ItemKind.WalkingKettle, 22f, 0f, 7)]
        [TestCase(ItemKind.PocketCandle, 22f, 0f, 8)]
        [TestCase(ItemKind.Springbow, 22f, 0f, 4)]
        public void OnlySteelHitsHarderWithTheSpeed(ItemKind weapon, float movesX, float movesY, int damage)
        {
            Blow accepted = Use(weapon, movesX, movesY);
            if (weapon == ItemKind.PocketCandle || weapon == ItemKind.WalkingKettle)
                Assert.AreEqual((0f, 0f), (accepted.MovesX, accepted.MovesY), "and neither of them takes the speed along");
            HitAnswer answer = Hit();
            Assert.AreEqual((HitRefusal.None, damage), (answer.Refusal, answer.Damage));
        }

        [Test]
        public void AnOpenTargetTakesAQuarterMoreOfWhatSteelThenDoes()
        {
            for (int knock = 0; knock < 3; knock++)
            {
                Use(ItemKind.Doorknocker, 0, 0);
                Hit();
                now += 0.24;
            }
            Use(ItemKind.StrayHand, 11, 0);
            // 12.5 are 13, and a quarter more is 16.25.
            Assert.AreEqual(16, Hit().Damage);
            Use(ItemKind.Doorknocker, 22, 0);
            // 13.5 are 14, and a quarter more is 17.5. In one it would be 16.9.
            Assert.AreEqual(18, Hit().Damage);
        }

        [Test]
        public void SteelNeedsAThreadThatIsThereAtThatMoment()
        {
            Assert.AreEqual((Hook, 22f), (Use(ItemKind.StrayHand, 22, 0).Thread, Use(ItemKind.StrayHand, 22, 0).MovesX));
            // The Host heard of it a little late: it was still there when they swung.
            Assert.AreEqual(22f, Use(ItemKind.StrayHand, 22, 0, new ThreadHistory(default, Hook, 100.01)).MovesX);
            Assert.AreEqual(22f, Use(ItemKind.StrayHand, 22, 0, new ThreadHistory(Other, Hook, 100.01)).MovesX);
            IsOrdinary(Use(ItemKind.StrayHand, 22, 0, new ThreadHistory(default, Hook, 100)), "gone at that moment");
            Assert.AreEqual(10, Hit().Damage);
            IsOrdinary(Use(ItemKind.StrayHand, 22, 0, new ThreadHistory(Other, default, 0)), "it hangs from something else");
        }

        [Test]
        public void AShotTakesTheSpeedAlongUpToThreeTenthsAfterLettingGo()
        {
            Assert.AreEqual((Hook, 6f, 8f), (Use(ItemKind.Springbow, 6, 8).Thread, Use(ItemKind.Springbow, 6, 8).MovesX, Use(ItemKind.Springbow, 6, 8).MovesY));
            now = 100.3;
            Assert.AreEqual(6f, Use(ItemKind.Springbow, 6, 8, new ThreadHistory(default, Hook, 100)).MovesX, "exactly then too");
            Assert.AreEqual(6f, Use(ItemKind.Springbow, 6, 8, new ThreadHistory(Other, Hook, 100)).MovesX);
            now = 103;
            IsOrdinary(Use(ItemKind.Springbow, 6, 8, new ThreadHistory(default, Hook, 102.69)), "later");
            IsOrdinary(Use(ItemKind.Springbow, 6, 8, new ThreadHistory(default, Other, 103)), "of something else");
        }

        [Test]
        public void WhatCannotBeIsAnOrdinaryUse([Values(ItemKind.StrayHand, ItemKind.Springbow)] ItemKind weapon)
        {
            foreach (float wrong in new[] { float.NaN, float.PositiveInfinity, float.NegativeInfinity })
            {
                IsOrdinary(Use(weapon, wrong, 0), $"across {wrong}");
                IsOrdinary(Use(weapon, 0, wrong), $"up {wrong}");
            }
            IsOrdinary(Use(weapon, 5, 0, named: default(ThreadEnd)), "on no thread");
            now += 3;
            IsOrdinary(Use(weapon, 5, 0, default(ThreadHistory), default(ThreadEnd)), "and they had none");
            Blow most = Use(weapon, float.MaxValue, -float.MaxValue);
            Assert.AreEqual(22 / Math.Sqrt(2), most.MovesX, 1e-4);
            Assert.AreEqual(-22 / Math.Sqrt(2), most.MovesY, 1e-4);
        }

        [Test]
        public void TheSpeedOfThePlayerIsAddedToThatOfTheShot()
        {
            ShotPath Flies(ItemKind weapon, int strength, float movesX, float movesY)
            {
                now += 2;
                return new Shot(Use(weapon, movesX, movesY, strength: strength)).Path;
            }
            ShotPath path = Flies(ItemKind.Springbow, 2, 0, 15);
            Assert.AreEqual((20f, 15f, 6f), (path.SpeedX, path.SpeedY, path.Falls));
            path = Flies(ItemKind.Springbow, 2, -5, 0);
            Assert.AreEqual((15f, 0f), (path.SpeedX, path.SpeedY), "also what takes from it");
            path = Flies(ItemKind.Springbow, 3, 15, 0);
            Assert.AreEqual(43f, path.SpeedX);
            path = Flies(ItemKind.Springbow, 3, 22, 0);
            Assert.AreEqual(45f, path.SpeedX, 1e-4, "no faster than that");
            // 28 + 13.2 and 17.6 are 44.8 together.
            path = Flies(ItemKind.Springbow, 3, 13.2f, 17.6f);
            Assert.AreEqual((41.2, 17.6), (Math.Round(path.SpeedX, 3), Math.Round(path.SpeedY, 3)));
            path = Flies(ItemKind.StayThere, 1, 22, 0);
            Assert.AreEqual(42f, path.SpeedX);
        }

        [Test]
        public void TheHostKnowsHowFarSuchAShotGets()
        {
            // 14 a second for 0.7 s are 9.8 Blocks, and with 10 more 16.8.
            Use(ItemKind.Springbow, 0, 0);
            now += 0.7;
            Assert.AreEqual(HitRefusal.TooFar, Hit(16).Refusal);
            Use(ItemKind.Springbow, 10, 0);
            now += 0.7;
            Assert.AreEqual((HitRefusal.None, 4), (Hit(16).Refusal, Weapon.Springbow.Of(1).Damage));
        }

        [Test]
        public void AStoneLeavesWithTheSpeedOfTheSwingButNoFasterThanABattedOne()
        {
            var world = new World(60, 20);
            for (int x = 0; x < 60; x++)
                world[new Spot(x, 0)] = new Block(BlockKind.Stone);
            SkipStone Thrown(float movesX, float movesY) => new SkipStone(new Blow(Anna, 1, ItemKind.NineSkips, ItemKind.NineSkips, 5, 2, 1, 0, 100,
                thread: Hook, movesX: movesX, movesY: movesY));

            SkipStone stone = Thrown(6, 0);
            Assert.AreEqual(20f, stone.Speed);
            Assert.AreEqual(7f, stone.At(world, 100.1).X, 1e-3);
            Assert.AreEqual(20f * 1.25f, Batted(stone).Speed);

            stone = Thrown(22, 0);
            Assert.AreEqual(28f, stone.Speed, 1e-4);
            Assert.AreEqual(7.8f, stone.At(world, 100.1).X, 1e-3);

            stone = Thrown(0, 10);
            Assert.AreEqual(2 + 1 - 0.2f, stone.At(world, 100.1).Y, 1e-3);

            // Thrown back as fast as they fly forward it drops, and hops on with its own speed.
            stone = Thrown(-14, 0);
            Assert.AreEqual(14f, stone.Speed);
            Assert.AreEqual(5f, stone.At(world, 100.1).X, 1e-3);
            Assert.Greater(stone.At(world, 100.4).X, 7);

            SkipStone Batted(SkipStone one)
            {
                one.Bat(world, 2, 6, 2, 1, 0, false, 100.3, 0);
                return one;
            }
        }
    }
}
