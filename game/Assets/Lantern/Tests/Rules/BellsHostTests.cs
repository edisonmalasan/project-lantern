using System;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The Sleepy Bells as a weapon, before the Host: how they are called, and when they go.</summary>
    public sealed class BellsHostTests
    {
        private const int Anna = 1, Ben = 2, Dummy = 7;

        private World world;
        private WorldObjects objects;
        private WeaponHost host;
        private Bag bag;
        private int uses;

        [SetUp]
        public void InAHall()
        {
            world = Drawing.Hall(60, 20);
            objects = new WorldObjects(world);
            host = new WeaponHost(objects.Lamps, objects.Boxes);
            bag = new Bag();
            bag.Put(1, new Stack(ItemKind.SleepyBells, 1));
            bag.Put(2, new Stack(ItemKind.WalkingKettle, 1));
            bag.Put(3, new Stack(ItemKind.GrumpyBox, 1));
            bag.Put(4, new Stack(ItemKind.StrayHand, 1));
            uses = 0;
        }

        private static readonly Body Seen = new Body(10.5f, 1.4f, 0.8f, 0.8f);

        private int Use(double now, ItemKind weapon = ItemKind.SleepyBells, int player = Anna)
        {
            Assert.AreEqual(HitRefusal.None, host.Use(new Blow(player, ++uses, weapon, weapon, 10.5f, 1.4f, 1, 0, now), bag, Seen, now, out _));
            return uses;
        }

        private void PutBox(double now) => Assert.AreEqual(HitRefusal.None,
            host.PlaceBox(Anna, Use(now, ItemKind.GrumpyBox), world, new Spot(12, 1), objects, Seen, now + 0.3));

        [Test]
        public void TheyAreATickingWeaponOfTheSecondStageWithTheNumber87AndTheBatonOfTheSheet()
        {
            Item item = Item.Of(ItemKind.SleepyBells);
            Assert.AreEqual(87, (int)ItemKind.SleepyBells);
            Assert.AreEqual(("Sleepy Bells", ItemGroup.Weapon, 2, Rarity.Ticking), (item.Name, item.Group, item.Stage, item.Rarity));

            Weapon baton = Weapon.Find(ItemKind.SleepyBells);
            Match sheet = Regex.Match(Sheets.Read("docs/sandbox/weapons-by-step.md"), "3 times a second, ([0-9.]+) far: ([0-9]+),");
            Assert.IsTrue(sheet.Success);
            Assert.AreEqual((HandStyle.Baton, 1), (baton.Style, baton.Strengths));
            Assert.AreEqual((sheet.Groups[1].Value, sheet.Groups[2].Value),
                (baton.Of(1).Reach.ToString(System.Globalization.CultureInfo.InvariantCulture), baton.Of(1).Damage.ToString()));
            Assert.AreEqual(1 / 3.0, baton.Start + baton.Hit + baton.Rest, 0.01);
        }

        [Test]
        public void ASwingCallsThemOnceAndTheyStayWhenYouHoldSomethingElse()
        {
            Assert.IsNull(host.Bells.Of(Anna));
            Use(100);
            SleepyBells first = host.Bells.Of(Anna);
            Assert.IsNotNull(first);
            Use(101);
            Use(102, ItemKind.StrayHand);
            Assert.AreSame(first, host.Bells.Of(Anna));
            Use(103, player: Ben);
            CollectionAssert.AreEqual(new[] { Anna, Ben }, host.Bells.All.Select(one => one.Owner));
            CollectionAssert.AreEqual(new[] { Anna, Ben }, host.Helpers.Owners);
        }

        [Test]
        public void OneHelperKeyForBellsKettleAndBox()
        {
            Use(100, ItemKind.WalkingKettle);
            Use(101);
            Assert.IsNull(host.Helpers.Of(Anna), "the bells send the Kettle back");
            Use(102, ItemKind.WalkingKettle);
            Assert.IsNull(host.Bells.Of(Anna), "and the Kettle the bells");
            PutBox(103);
            Use(104);
            Assert.IsNull(objects.Boxes.Of(Anna), "the bells send the box back");
            Assert.IsNotNull(host.Bells.Of(Anna));
            int box = Use(105, ItemKind.GrumpyBox);
            Assert.IsNotNull(host.Bells.Of(Anna), "a swing of its baton alone does not");
            Assert.AreEqual(HitRefusal.None, host.PlaceBox(Anna, box, world, new Spot(12, 1), objects, Seen, 105.3));
            Assert.IsNull(host.Bells.Of(Anna), "and the box the bells");
        }

        [Test]
        public void OnesOwnBellsLeaveThoseOfAFriendAlone()
        {
            Use(100, ItemKind.WalkingKettle, Ben);
            Use(100);
            Assert.IsNotNull(host.Helpers.Of(Ben));
            Use(101, player: Ben);
            Use(102, ItemKind.WalkingKettle);
            Assert.IsNotNull(host.Bells.Of(Ben));
        }

        [Test]
        public void ABlowOfAWeaponJoinedToTheirBatonCallsNobody()
        {
            bag.Put(9, new Stack(new Thing(ItemKind.SleepyBells, 0, Tuning.None, 0, ItemKind.StrayHand), 1));
            Assert.AreEqual(HitRefusal.None, host.Use(new Blow(Anna, ++uses, ItemKind.SleepyBells, ItemKind.StrayHand,
                10.5f, 1.4f, 1, 0, 101), bag, Seen, 101, out _));
            Assert.IsNull(host.Bells.Of(Anna));
        }

        [Test]
        public void WhatTheBatonHitIsTakenFirst([Values] bool hits)
        {
            int use = Use(100);
            // Floating at 4.8 over 10.5: the other is nearer.
            (int, Body)[] enemies = { (Dummy, new Body(11.6f, 1.4f, 0.8f, 0.8f)), (Dummy + 1, new Body(9.6f, 2f, 0.8f, 0.8f)) };
            if (hits)
                Assert.AreEqual(HitRefusal.None, host.Hit(Anna, use, Dummy, enemies[0].Item2, 100.1).Refusal);
            // The other two are in rock, and see nobody.
            foreach (int x in new[] { 8, 12 })
                for (int y = 1; y < 7; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
            var struck = Enumerable.Range(1, 60).SelectMany(i => host.Bells.Of(Anna).Step(world, Seen, true, enemies, 100.2 + i * 0.02, 0.02)).ToList();
            Assert.AreEqual(hits ? Dummy : Dummy + 1, struck.Single().Enemy);
        }

        [Test]
        public void AnOrderDoesNothing()
        {
            int use = Use(100);
            Assert.AreEqual(HitRefusal.UnknownUse, host.Order(Anna, use, world, new Spot(14, 1), Seen, 100.3));
        }

        [Test]
        public void TheyGoWhenTheyAreNoLongerCarriedWhenTheirPlayerLeavesAndAtARestart()
        {
            Use(100);
            Assert.IsFalse(host.CheckHelper(Anna, bag));
            Assert.IsFalse(host.CheckHelper(Ben, new Bag()));
            Assert.IsNotNull(host.Bells.Of(Anna));
            Assert.IsTrue(host.CheckHelper(Anna, new Bag()));
            Assert.IsNull(host.Bells.Of(Anna));

            foreach (Action goes in new Action[] { () => host.Forget(Anna), () => host.StartAgain(Anna), () => host.Helpers.Clear() })
            {
                Use(200 + uses);
                Assert.IsNotNull(host.Bells.Of(Anna));
                goes();
                Assert.IsNull(host.Bells.Of(Anna));
                CollectionAssert.IsEmpty(host.Helpers.Owners);
            }
        }

        [Test]
        public void ARefusedSwingCallsNone()
        {
            Assert.AreEqual(HitRefusal.NotCarried, host.Use(
                new Blow(Anna, 1, ItemKind.SleepyBells, ItemKind.SleepyBells, 10.5f, 1.4f, 1, 0, 100), new Bag(), Seen, 100, out _));
            Assert.IsNull(host.Bells.Of(Anna));
        }
    }
}
