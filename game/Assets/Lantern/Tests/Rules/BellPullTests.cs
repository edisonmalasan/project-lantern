using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The Bell Pull (#80): docs/sandbox/weapons-by-step.md, "Bell Pull, exactly". Between the PCs: WorldBellPullTests.</summary>
    public sealed class BellPullTests
    {
        private World world;
        private WorldObjects objects;

        // Flat ground: its top is at height 1. Its player's middle is at 30.5, 10.5.
        [SetUp]
        public void FlatGround()
        {
            world = new World(60, 40);
            for (int x = 0; x < 60; x++)
                Put(x, 0);
            objects = new WorldObjects(world);
        }

        private void Put(int x, int y, BlockShape shape = BlockShape.Full) => world[new Spot(x, y)] = new Block(BlockKind.Stone, shape);

        private Spot Lamp(int x, int y, ObjectKind kind = ObjectKind.Lamp)
        {
            var spot = new Spot(x, y);
            objects.Put(new WorldObject(kind, spot));
            return spot;
        }

        private BellPull Pull(bool isBig = true, float dirX = 1, float dirY = 0, float size = 1, int player = 1, double at = 100, params Body[] targets) =>
            new BellPull(world, objects, new Blow(player, 1, ItemKind.BellPull, ItemKind.BellPull, 30.5f, 10.5f, dirX, dirY, at, size: size, isBig: isBig), targets);

        private static Body Small(float x, float y) => new Body(x, y, 0.8f, 0.8f);

        private static void HangsAt(float x, float y, BellPull pull)
        {
            Assert.AreEqual(x, pull.Cord.X, 0.06f);
            Assert.AreEqual(y, pull.Cord.Y, 0.06f);
        }

        // ---- Its numbers are the sheet's

        private static float[] Says(string pattern)
        {
            string sheet = Sheets.Read("docs/sandbox/weapons-by-step.md");
            string own = sheet.Substring(sheet.IndexOf("#### Bell Pull, exactly", StringComparison.Ordinal));
            own = own.Substring(0, own.IndexOf("**Tests:**", StringComparison.Ordinal)).Replace("*", "");
            Match match = Regex.Match(own, pattern);
            Assert.IsTrue(match.Success, $"The sheet no longer says: {pattern}");
            return match.Groups.Cast<Group>().Skip(1).Select(group => float.Parse(group.Value, CultureInfo.InvariantCulture)).ToArray();
        }

        [Test]
        public void TheNumbersAreTheSheets()
        {
            Weapon weapon = Weapon.BellPull;
            Assert.AreEqual(WeaponClass.Spark, weapon.Class);
            Match row = Regex.Match(Sheets.Read("docs/sandbox/weapons-by-step.md"),
                @"\| 42 \| \*\*Bell Pull\*\* \| Spark 2 \| ([0-9.]+) \| ([0-9.]+) \| ([0-9.]+) \| [0-9.]+ \| ([0-9]+) \| 0 \| ([0-9]+), a ring of ([0-9.]+)");
            Assert.IsTrue(row.Success);
            CollectionAssert.AreEqual(row.Groups.Cast<Group>().Skip(1).Select(group => float.Parse(group.Value, CultureInfo.InvariantCulture)),
                new[] { (float)weapon.Start, (float)weapon.Hit, (float)weapon.Rest, weapon.Of(1).Damage, weapon.Of(1).Reach, BellPull.CordRound });
            CollectionAssert.AreEqual(Says("([0-9]+) Blocks at most.*There the cord hangs: ([0-9]+) damage to all within ([0-9.]+) in clear view"),
                new[] { weapon.Of(1).Reach, weapon.Of(1).Damage, BellPull.CordRound });
            CollectionAssert.AreEqual(Says("([0-9]+) Light, start ([0-9.]+), hit ([0-9.]+), rest ([0-9]+\\.[0-9]+)"),
                new[] { BigSpark.Costs, (float)weapon.Big.Start, (float)weapon.Big.Hit, (float)weapon.Big.Rest });
            CollectionAssert.AreEqual(Says("the ([0-9]+) lit lamps nearest to you in a box ([0-9]+) wide and ([0-9]+) high"),
                new[] { BellPull.MostLamps, BellPull.BoxWide, BellPull.BoxHigh });
            CollectionAssert.AreEqual(Says("([0-9]+) damage to everything within ([0-9.]+) of the lamp or cord"),
                new[] { weapon.Big.Power.Damage, BellPull.StrikeRound });
            CollectionAssert.AreEqual(Says("pull within ([0-9.]+) s.*([0-9]\\.[0-9]) s after the second, the lamps that struck in both flash once more, ([0-9]+) damage"),
                new[] { (float)BellPull.Apart, (float)BellPull.FlashAfter, BellPull.FlashDamage });
            Assert.AreEqual((HandStyle.Pull, 1, weapon.Of(1).Reach), (weapon.Style, weapon.Strengths, weapon.Big.Power.Reach));
        }

        [Test]
        public void ItIsAStrikingWeaponOfTheSecondStage()
        {
            Item item = Item.Of(ItemKind.BellPull);
            Assert.AreEqual(("Bell Pull", ItemGroup.Weapon, 2, Rarity.Striking), (item.Name, item.Group, item.Stage, item.Rarity));
        }

        [Test]
        public void HoldingRepeatsAPlainPullAndNoBigOne([Values] bool isBig)
        {
            var hand = new Hand(Weapon.BellPull, canPay: () => true);
            var heard = hand.Press(10, isBig).Concat(hand.Advance(12)).Where(one => one.Kind == HandEventKind.Blow).Select(one => Math.Round(one.At - 10, 2));
            CollectionAssert.AreEqual(isBig ? new[] { 0.3 } : new[] { 0.3, 1.14, 1.98 }, heard);
        }

        // ---- The cord

        [Test]
        public void TheCordHangsAtTheEndOfItsLineAndWithTheMouseAtThePointer()
        {
            HangsAt(36.5f, 10.5f, Pull());
            HangsAt(30.5f + 3.6f, 10.5f + 4.8f, Pull(dirX: 3, dirY: 4));
            HangsAt(32, 10.5f, Pull(size: 0.25f));
            HangsAt(24.5f, 10.5f, Pull(isBig: false, dirX: -1));
        }

        [Test]
        public void ItHangsAtTheFirstBlockAndSeesFromThere()
        {
            Put(34, 10);
            HangsAt(34, 10.5f, Pull());
            // Beside the Block, in clear view.
            Assert.AreEqual(0, Pull(isBig: false).By(Small(33.2f, 11.5f)));
            // Along a floor, nearly level: it still sees.
            for (int x = 30; x < 40; x++)
                Put(x, 9);
            BellPull along = Pull(isBig: false, dirX: 4, dirY: -0.6f);
            Assert.AreEqual(0, along.By(Small(along.Cord.X - 1, 10.4f)));
        }

        [Test]
        public void APlatformDoesNotStopIt()
        {
            Put(30, 13, BlockShape.Platform);
            HangsAt(30.5f, 16.5f, Pull(dirX: 0, dirY: 1));
        }

        [Test]
        public void ItHangsAtTheFirstTarget()
        {
            Body near = Small(33, 10.7f), far = Small(35, 10.5f), aside = Small(32, 12);
            HangsAt(32.6f, 10.5f, Pull(targets: new[] { far, near, aside }));
            HangsAt(27.4f, 10.5f, Pull(dirX: -1, targets: new[] { near, Small(27, 10.5f) }));
            HangsAt(30.5f, 12.6f, Pull(dirX: 0, dirY: 1, targets: new[] { near, Small(30.5f, 13) }));
            HangsAt(30.5f, 10.5f, Pull(targets: new[] { Small(30.6f, 10.4f) }));
            Put(32, 10);
            HangsAt(32, 10.5f, Pull(targets: new[] { near }));
        }

        [TestCase(false, 1.4f, true)]
        [TestCase(false, 1.6f, false)]
        [TestCase(true, 2.4f, true)]
        [TestCase(true, 2.6f, false)]
        public void WithoutALampTheCordAloneStrikesAndABigOneFurther(bool isBig, float away, bool isHit)
        {
            BellPull pull = Pull(isBig);
            Assert.IsEmpty(pull.Lamps);
            Assert.AreEqual(isHit ? 0 : (int?)null, pull.By(Small(36.5f + 0.4f + away, 10.5f)));
        }

        [Test]
        public void TheCordStrikesNothingBehindABlock()
        {
            Body behind = Small(36.5f, 12.5f);
            Assert.AreEqual(0, Pull().By(behind));
            for (int x = 34; x < 40; x++)
                Put(x, 11);
            Assert.IsNull(Pull().By(behind));
        }

        // ---- The lamps

        [Test]
        public void OfNineLampsTheFurthestIsDark()
        {
            // So far to the right or left, in no order.
            int[] away = { 5, -3, 12, -9, 1, 7, -11, 10, -2 };
            foreach (int one in away)
                Lamp(30 + one, 12);
            CollectionAssert.AreEqual(new[] { 31, 28, 27, 35, 37, 21, 40, 19 }, Pull().Lamps.Select(lamp => lamp.Spot.X));
            Assert.IsEmpty(Pull(isBig: false).Lamps);
        }

        [Test]
        public void OnlyLampsInTheBoxStrike()
        {
            foreach ((int x, int y) in new[] { (42, 10), (43, 10), (18, 10), (17, 10), (30, 17), (30, 18), (30, 3), (30, 2) })
                Lamp(x, y);
            CollectionAssert.AreEquivalent(new[] { (42, 10), (18, 10), (30, 17), (30, 3) }, Pull().Lamps.Select(lamp => (lamp.Spot.X, lamp.Spot.Y)));
        }

        [Test]
        public void WhatIsALitLampForMobsStrikesFromItsLight()
        {
            Lamp(24, 8, ObjectKind.Lampcap);
            Lamp(25, 8, ObjectKind.Glowbud);
            Lamp(28, 8, ObjectKind.LampPost);
            Lamp(33, 8, ObjectKind.MemoryLamp);
            // Something lies in its light.
            Lamp(27, 8);
            Put(27, 8);
            Put(38, 7);
            Assert.IsTrue(objects.Lamps.Stand(world, 9, new Spot(38, 8), objects));
            CollectionAssert.AreEquivalent(new[] { (28, 8, 28.5f, 10.5f), (33, 8, 33.5f, 8.5f), (38, 8, 38.5f, 10.5f) },
                Pull().Lamps.Select(lamp => (lamp.Spot.X, lamp.Spot.Y, lamp.X, lamp.Y)));
        }

        [Test]
        public void ATargetBetweenTwoLampsIsHitOnceByTheNearer()
        {
            Lamp(22, 10);
            Lamp(26, 10);
            BellPull pull = Pull();
            int? left = pull.By(Small(23.9f, 10.5f)), right = pull.By(Small(25.1f, 10.5f));
            Assert.IsTrue(left > 0 && right > 0 && left != right);
            Assert.AreEqual(left, pull.By(Small(22.5f, 10.5f)));
            Assert.AreEqual(right, pull.By(Small(26.5f, 10.5f)));
            Assert.IsNull(pull.By(Small(26.5f, 13.6f)));
            Assert.AreEqual(right, pull.By(Small(26.5f, 13.3f)));
        }

        [Test]
        public void BlocksBetweenYouAndALampDoNotMatterButThoseBetweenItAndItsTargetDo()
        {
            Lamp(23, 10);
            for (int y = 5; y < 16; y++)
                Put(24, y);
            BellPull pull = Pull();
            Assert.AreEqual(1, pull.Lamps.Count);
            Assert.IsNotNull(pull.By(Small(22, 10.5f)));
            Assert.IsNull(pull.By(Small(25.5f, 10.5f)), "behind the wall");
        }

        // ---- Two together

        [TestCase(0.49, true)]
        [TestCase(0.5, true)]
        [TestCase(0.51, false)]
        [TestCase(-0.49, true)]
        [TestCase(-0.51, false)]
        public void TwoWhoPullTogetherShareTheirLamps(double apart, bool share)
        {
            Lamp(27, 12);
            Lamp(33, 12);
            BellPull first = Pull();
            Lamp(30, 12);
            BellPull second = Pull(player: 2, at: 100 + apart);
            CollectionAssert.AreEquivalent(share ? new[] { 27, 33 } : new int[0], first.SharedWith(second).Select(lamp => lamp.Spot.X));
            CollectionAssert.AreEquivalent(share ? new[] { 27, 33 } : new int[0], second.SharedWith(first).Select(lamp => lamp.Spot.X));
        }

        [Test]
        public void NobodyPullsTogetherWithThemselvesOrWithAPlainPull()
        {
            Lamp(27, 12);
            Assert.IsEmpty(Pull().SharedWith(Pull(at: 100.2)));
            Assert.IsEmpty(Pull().SharedWith(Pull(isBig: false, player: 2)));
        }
    }
}
