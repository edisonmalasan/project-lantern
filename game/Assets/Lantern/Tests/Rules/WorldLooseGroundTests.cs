using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Sand and rubble fall for everybody (#75). How they fall is LooseFallsTests' matter.
    public sealed partial class WorldMessagesTests
    {
        private void Pile(int x, int from, int many)
        {
            for (int y = from; y < from + many; y++)
                truth[new Spot(x, y)] = new Block(BlockKind.Rubble);
        }

        private string RubbleIn(World world, int x) =>
            string.Join(" ", Enumerable.Range(0, world.Height).Where(y => world[new Spot(x, y)].Kind == BlockKind.Rubble));

        // Its only Block of stone goes, and everybody hears of it.
        private void Undercut(int x, int y)
        {
            truth[new Spot(x, y)] = truth[new Spot(x, y)].Dug();
            host.Changed(new Spot(x, y));
        }

        [Test]
        public void WhoeverDigsUnderRubbleBringsItDownForEverybody()
        {
            Pile(161, Ground, 2);
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(new Spot(161, Ground - 1), reed.Body));
            Play(0.4);
            Assert.AreEqual($"{Ground} {Ground + 1}", RubbleIn(friend.Guest.World, 161), "first there is only dust");
            Play(3);
            foreach (Pc pc in new[] { reed, friend })
            {
                Assert.AreEqual($"{Ground - 1} {Ground}", RubbleIn(pc.Guest.World, 161));
                AssertTheSame(pc);
            }
        }

        [Test]
        public void WhoeverJoinsDuringAFallSeesItLand()
        {
            Pile(161, Ground + 60, 3);
            truth[new Spot(161, Ground + 59)] = new Block(BlockKind.Stone);
            Pc reed = Joined(1);
            Undercut(161, Ground + 59);
            Play(1);
            Pc late = Connect(2, 163.5f);
            late.Guest.Join();
            Play(1);
            Assert.AreEqual("", RubbleIn(truth, 161), "it is in the air");
            Play(6);
            Assert.AreEqual($"{Ground} {Ground + 1} {Ground + 2}", RubbleIn(truth, 161));
            AssertTheSame(reed);
            AssertTheSame(late);
        }

        [Test]
        public void NobodyPutsABlockOrAnObjectIntoWhatFalls([Values] bool isObject)
        {
            for (int y = Ground; y < Ground + 17; y++)
                truth[new Spot(162, y)] = new Block(BlockKind.None, wall: WallKind.Stone);
            for (int y = Ground + 6; y < Ground + 16; y++)
                truth[new Spot(162, y)] = new Block(BlockKind.Rubble, wall: WallKind.Stone);
            truth[new Spot(162, Ground + 5)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 5), new Stack(ItemKind.Hook, 2)));
            Undercut(162, Ground + 5);
            // Its lower end is past that Spot when the Host hears of it, and its upper end is not.
            Play(0.92);
            var spot = new Spot(162, Ground + 3);
            Assert.AreEqual(Refusal.None, isObject
                ? reed.Guest.PutObject(11, spot, reed.Body, Nobody)
                : reed.Guest.Place(10, spot, BlockShape.Full, reed.Body, Nobody), "Their PC does not know of it.");
            Play(4);
            Assert.AreEqual(string.Join(" ", Enumerable.Range(Ground, 10)), RubbleIn(truth, 162));
            Assert.IsEmpty(objects.All);
            Assert.AreEqual((5, 2), (HostsBag(reed)[10].Count, HostsBag(reed)[11].Count));
            AssertTheSame(reed);
        }

        // Undercut, then a lamp or a box is asked for while the lower end of what falls is in its upper part.
        [TestCase(ItemKind.StreetLamp, 0.5)]
        [TestCase(ItemKind.GrumpyBox, 0.6)]
        public void NobodyPlantsALampOrABoxIntoWhatFalls(ItemKind stands, double after)
        {
            Pile(162, Ground + 6, 10);
            truth[new Spot(162, Ground + 5)] = new Block(BlockKind.Stone);
            Pc reed = Joined(1, character: Armed(ItemKind.StreetLamp, ItemKind.GrumpyBox));
            var refused = RefusedOf(reed);
            Undercut(162, Ground + 5);
            Fight(after);
            Blow blow = Swing(reed, stands);
            Fight(0.4);
            reed.Guest.Leave(stands == ItemKind.StreetLamp ? LeftThing.Lamp : LeftThing.Box, blow.Use, new Spot(162, Ground), reed.Body);
            Fight(3);
            CollectionAssert.AreEqual(new[] { (WeaponAsk.Leave, blow.Use, HitRefusal.NothingThere) }, refused);
            Assert.AreEqual((0, 0), (objects.Lamps.All.Count, objects.Boxes.All.Count));
            Assert.AreEqual(string.Join(" ", Enumerable.Range(Ground, 10)), RubbleIn(truth, 162));
        }

        [Test]
        public void RubbleThatSomebodyPutsOverAHoleFallsForEverybody()
        {
            truth[new Spot(162, Ground + 3)] = new Block(BlockKind.None, wall: WallKind.Stone);
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Rubble, 5)));
            Assert.AreEqual(Refusal.None, reed.Guest.Place(10, new Spot(162, Ground + 3), BlockShape.Full, reed.Body, Nobody));
            Play(3);
            Assert.AreEqual($"{Ground}", RubbleIn(truth, 162));
            AssertTheSame(reed);
        }

        [Test]
        public void AHookOnItsSideIsAThingForEverybody()
        {
            Pile(162, Ground + 3, 1);
            truth[new Spot(162, Ground + 2)] = new Block(BlockKind.Stone);
            objects.Put(new WorldObject(ItemKind.Hook, new Spot(161, Ground + 3)));
            Pc reed = Joined(1);
            Undercut(162, Ground + 2);
            Play(3);
            Assert.IsEmpty(objects.All);
            Assert.AreEqual(1, loose.Ids.Count());
            AssertTheSame(reed);
        }

        [TestCase(ItemKind.StreetLamp)]
        [TestCase(ItemKind.GrumpyBox)]
        [TestCase(ItemKind.None)]
        public void WhatGoesFromUnderItLetsItFall(ItemKind stands)
        {
            var foot = new Spot(164, Ground);
            Pc reed = Joined(1, character: Armed(ItemKind.StreetLamp, ItemKind.GrumpyBox));
            int over = Ground + 1;
            if (stands == ItemKind.StreetLamp)
            {
                Assert.IsTrue(objects.Lamps.Stand(truth, 1, foot, objects));
                over = objects.Lamps.All.Single().Top.Y + 1;
            }
            else if (stands == ItemKind.GrumpyBox)
                Assert.IsTrue(objects.Boxes.Stand(truth, 1, foot, objects, now));
            else
                objects.Put(new WorldObject(ObjectKind.Pot, foot));
            Pile(164, over, 1);
            host.Changed(new Spot(164, over));
            Play(3);
            Assert.AreEqual($"{over}", RubbleIn(truth, 164));

            objects.Lamps.Clear();
            objects.Boxes.Clear();
            if (stands == ItemKind.None && objects.UseUp(foot, ObjectKind.Pot))
                host.ObjectsChanged(Chunk.Of(foot));
            Play(3);
            Assert.AreEqual($"{Ground}", RubbleIn(truth, 164));
            AssertTheSame(reed);
        }

        [Test]
        public void ASleepingBosssGroundDoesNotFall()
        {
            Pile(162, Ground + 3, 2);
            truth[new Spot(162, Ground + 2)] = new Block(BlockKind.Stone);
            host.SetBoss(Sleeping);
            host.BossKeeps(Uncle.Number, new Area(162, Ground + 3, 1, 1));
            Undercut(162, Ground + 2);
            Play(3);
            Assert.AreEqual($"{Ground + 3} {Ground + 4}", RubbleIn(truth, 162));
        }

        [Test]
        public void WhatFallsOnABosssGroundInAFightIsAThingAfterIt()
        {
            Pile(162, Ground + 30, 1);
            truth[new Spot(162, Ground + 29)] = new Block(BlockKind.Stone);
            Pc reed = Joined(1);
            host.SetBoss(Sleeping);
            HeWakes();
            Undercut(162, Ground + 29);
            Play(4);
            Assert.AreEqual($"{Ground}", RubbleIn(truth, 162));
            host.SetBoss(Sleeping);
            Play(2);
            Assert.AreEqual("", RubbleIn(truth, 162));
            Assert.AreEqual(ItemKind.Rubble, loose[loose.Ids.Single()].Kind);
            AssertTheSame(reed);
        }

        [Test]
        public void ASaveDuringAFallHasAllOfIt()
        {
            Pile(161, Ground + 30, 20);
            truth[new Spot(161, Ground + 29)] = new Block(BlockKind.Stone);
            Pc reed = Joined(1), wick = JoinedHere(2, 158.5f, With());
            Undercut(161, Ground + 29);
            // Sixteen are in the air, and four wait.
            Play(0.8);
            Assert.AreEqual(4, RubbleIn(truth, 161).Split(' ').Length);
            host.LooseGroundLandsNow();

            var disk = new PretendDisk();
            var saver = new Saver(new Saves(disk), wick.Character, harbour);
            Saving saving = saver.Ask();
            saver.Finish(new DateTime(2026, 12, 25, 12, 0, 0, DateTimeKind.Utc));
            Assert.IsNull(saving.Wrong);
            World opened = new Saves(new PretendDisk(disk.Files)).OpenWorld(harbour.Id).It.World;
            Assert.AreEqual(string.Join(" ", Enumerable.Range(Ground, 20)), RubbleIn(opened, 161));
            Play(2);
            Assert.AreEqual(string.Join(" ", Enumerable.Range(Ground, 20)), RubbleIn(truth, 161));
            AssertTheSame(reed);
        }
    }
}
