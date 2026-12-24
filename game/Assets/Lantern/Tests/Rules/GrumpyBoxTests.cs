using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The Grumpy Box itself: docs/sandbox/first-weapons.md, section 9.</summary>
    public sealed class GrumpyBoxTests
    {
        private const int Anna = 1, Ben = 2;

        private World world;
        private WorldObjects objects;
        private GrumpyBoxes boxes;

        // Flat ground: its top is at height 1.
        [SetUp]
        public void FlatGround()
        {
            world = new World(40, 20);
            for (int x = 0; x < 40; x++)
                Put(x, 0);
            objects = new WorldObjects(world);
            boxes = objects.Boxes;
        }

        private void Put(int x, int y, BlockShape shape = BlockShape.Full, BlockKind kind = BlockKind.Stone) =>
            world[new Spot(x, y)] = new Block(kind, shape);

        private void Dig(int x, int y) => world[new Spot(x, y)] = default;

        private static Body Player(float x = 10.5f, float y = 1.4f) => new Body(x, y, 0.8f, 0.8f);

        // With its feet at this height.
        private static Body Mob(float x, float feet = 1f) => new Body(x, feet + 0.4f, 0.8f, 0.8f);

        private bool Stand(int column = 12, int row = 1, int owner = Anna, double now = 0) =>
            boxes.Stand(world, owner, new Spot(column, row), objects, now);

        private Spot? Where(float x, float y, float from = 10.5f) => boxes.Where(world, Player(from), x, y, Anna, objects);

        private GrumpyBox Box
        {
            get
            {
                if (boxes.Of(Anna) == null)
                    Assert.IsTrue(Stand());
                return boxes.Of(Anna);
            }
        }

        [Test]
        public void TheNumbersAreTheSheets()
        {
            string sheet = Sheets.Read("docs/sandbox/first-weapons.md");
            string own = sheet.Substring(sheet.IndexOf("## 9. Baton and Grumpy Box", StringComparison.Ordinal));
            own = own.Substring(0, own.IndexOf("## 10.", StringComparison.Ordinal)).Replace("*", "");
            double[] Says(string pattern)
            {
                Match said = Regex.Match(own, pattern);
                Assert.IsTrue(said.Success, pattern);
                return said.Groups.Cast<Group>().Skip(1)
                    .Select(group => double.Parse(group.Value, CultureInfo.InvariantCulture)).ToArray();
            }
            Weapon baton = Weapon.GrumpyBox;

            Assert.AreSame(baton, Weapon.Find(ItemKind.GrumpyBox));
            Assert.AreEqual((HandStyle.Baton, 1, 0.0), (baton.Style, baton.Strengths, baton.Start));
            CollectionAssert.AreEqual(Says("([0-9]+\\.[0-9]+) long, ([0-9]+\\.[0-9]+) hit and ([0-9]+\\.[0-9]+) rest"),
                new double[] { Math.Round(baton.Of(1).Reach, 2), baton.Hit, baton.Rest });
            string[] row = Sheets.Table(sheet, "| Order | Weapon |").Single(one => one[1].StartsWith("Baton"));
            StringAssert.StartsWith(baton.Of(1).Damage + " with the box", row[7]);

            CollectionAssert.AreEqual(Says("Hold attack ([0-9]+\\.[0-9]+) s"), new[] { Hand.OrderHold });
            CollectionAssert.AreEqual(Says("you point at, within ([0-9]+) Blocks"), new double[] { GrumpyBox.Within });
            CollectionAssert.AreEqual(Says("Mob within ([0-9]+\\.[0-9]+) Blocks at its sides"), new double[] { GrumpyBox.Beside });
            CollectionAssert.AreEqual(Says("The tune \\| ([0-9]+\\.[0-9]+) s"), new[] { GrumpyBox.Tune });
            CollectionAssert.AreEqual(Says("beside it: ([0-9]+\\.[0-9]+) Blocks sideways, ([0-9]+) damage"),
                new double[] { GrumpyBox.FistFar, GrumpyBox.Damage });
            CollectionAssert.AreEqual(Says("([0-9]+) Blocks up, no damage"), new double[] { GrumpyBox.ThrowHeight });
            CollectionAssert.AreEqual(Says("lid at ([0-9]+\\.[0-9]+) a second"), new[] { Math.Round((double)GrumpyBox.ThrowSpeed, 2) });
            CollectionAssert.AreEqual(Says("land again after ([0-9]+\\.[0-9]+) s"), new[] { GrumpyBox.Airborne });
            CollectionAssert.AreEqual(Says("([0-9]+\\.[0-9]+) s of sulking"), new[] { GrumpyBox.Sulk });
            CollectionAssert.AreEqual(Says("one fist every ([0-9]+) s"), new[] { Math.Round(GrumpyBox.Tune + GrumpyBox.FistTime + GrumpyBox.Sulk, 6) });
            CollectionAssert.AreEqual(Says("the point ([0-9]+) Blocks along your aim"), new double[] { GrumpyBoxes.AlongAim });
            CollectionAssert.AreEqual(Says("at most ([0-9]+) Blocks higher"), new double[] { GrumpyBoxes.Higher });
            CollectionAssert.AreEqual(Says("within ([0-9]+) Blocks of the lid"), new double[] { GrumpyBox.NearTheLid });
        }

        [Test]
        public void ItStandsOnTheFlatTopOfAFirmBlockOnly()
        {
            Assert.IsTrue(boxes.CanStand(world, new Spot(12, 1), Anna, objects));
            Assert.IsFalse(boxes.CanStand(world, new Spot(12, 2), Anna, objects), "In the air.");
            Assert.IsFalse(boxes.CanStand(world, new Spot(12, 0), Anna, objects), "In the ground.");
            foreach (BlockShape shape in new[] { BlockShape.Half, BlockShape.Platform, BlockShape.RisesRight })
            {
                Put(12, 1, shape);
                Assert.IsFalse(boxes.CanStand(world, new Spot(12, 2), Anna, objects), shape.ToString());
            }
            Put(12, 1, kind: BlockKind.Rubble);
            Assert.IsFalse(boxes.CanStand(world, new Spot(12, 2), Anna, objects), "Loose ground.");
        }

        [Test]
        public void ItsCellAndTheOneAboveAreFree()
        {
            Put(12, 2);
            Assert.IsFalse(Stand(), "A Block above.");
            Dig(12, 2);
            objects.Put(new WorldObject(ItemKind.Table, new Spot(11, 1)));
            Assert.IsFalse(Stand(), "A table.");
            Assert.IsTrue(objects.Lamps.Stand(world, Ben, new Spot(20, 1), objects));
            Assert.IsFalse(Stand(20), "A lamp.");
            Assert.IsTrue(Stand(25, owner: Ben));
            Assert.IsFalse(Stand(25), "Another box.");
            Assert.IsFalse(boxes.CanStand(world, new Spot(25, 1), Anna, null), "Another box, also where no room is told.");

            Assert.IsTrue(Stand(15));
        }

        [Test]
        public void NothingGoesIntoItsCell()
        {
            Assert.AreEqual(Refusal.None, objects.MayPlace(ObjectKind.Chest, new Spot(12, 1), Player(), new Body[0]));
            Assert.IsFalse(objects.IsProtected(new Spot(12, 1)));
            Stand();

            Assert.AreEqual(Refusal.Taken, objects.MayPlace(ObjectKind.Chest, new Spot(12, 1), Player(), new Body[0]));
            Assert.IsTrue(objects.IsProtected(new Spot(12, 1)), "No Block.");
            Assert.IsFalse(objects.IsProtected(new Spot(12, 2)), "The one above must only be free when it is put down.");
            Assert.IsFalse(objects.IsProtected(new Spot(12, 0)), "The ground may be dug: it falls.");
            Assert.IsFalse(objects.Lamps.Stand(world, Ben, new Spot(12, 1), objects), "No lamp.");
        }

        [Test]
        public void APlayerHasOneAndItMoves()
        {
            Assert.IsNull(boxes.Of(Anna));
            Assert.IsTrue(Stand());
            Assert.IsTrue(Stand(14));
            Assert.IsTrue(Stand(14), "Where it is.");

            Assert.AreEqual(1, boxes.All.Count);
            Assert.AreEqual((Anna, new Spot(14, 1)), (boxes.Of(Anna).Owner, boxes.Of(Anna).Cell));
            Assert.IsTrue(boxes.Takes(new Spot(14, 1)));
            Assert.IsFalse(boxes.Takes(new Spot(12, 1)));
        }

        [Test]
        public void PointingIntoTheAirItGoesStraightDown()
        {
            Assert.AreEqual(new Spot(12, 1), Where(12.5f, 4.5f));
            // Through a Platform, which is no Firm ground.
            Put(12, 3, BlockShape.Platform);
            Assert.AreEqual(new Spot(12, 1), Where(12.5f, 5.5f));
            // Down a hole, where there is nothing at all.
            Dig(12, 3);
            Dig(12, 0);
            Assert.IsNull(Where(12.5f, 4.5f));
            Assert.IsNull(Where(-3f, 4f));
            Assert.IsNull(Where(float.NaN, 4f));
        }

        [Test]
        public void PointingIntoTheGroundItGoesUpToTheFirstFreeTopAtMost2Higher()
        {
            Assert.AreEqual(new Spot(12, 1), Where(12.5f, 0.5f));
            for (int y = 1; y <= 3; y++)
                Put(12, y);
            Assert.AreEqual(new Spot(12, 4), Where(12.5f, 1.5f), "2 higher than the Block pointed at.");
            Assert.IsNull(Where(12.5f, 0.5f), "3 higher.");
        }

        [Test]
        public void ItGoesNoFurtherThan4FromYou()
        {
            Assert.AreEqual(new Spot(14, 1), Where(14.5f, 1.5f, 10.6f));
            Assert.IsNull(Where(14.5f, 1.5f, 10.4f));
        }

        [Test]
        public void WithoutAMouseItGoes3AlongTheAim()
        {
            (float X, float Y) Along(float dirX, float dirY) => GrumpyBoxes.Along(world, Player(), dirX, dirY);
            Spot Cell((float X, float Y) point) => new Spot((int)Math.Floor(point.X), (int)Math.Floor(point.Y));

            Assert.AreEqual(new Spot(13, 1), Cell(Along(2, 0)));
            Assert.AreEqual(new Spot(10, 4), Cell(Along(0, 1)));
            Assert.AreEqual(new Spot(10, 1), Cell(Along(0, -1)), "Aimed down: where you stand.");
            Put(12, 1);
            Assert.AreEqual(new Spot(11, 1), Cell(Along(1, 0)), "Just before the Block.");
        }

        [TestCase(14.89f, true)]
        [TestCase(14.91f, false)]
        [TestCase(10.11f, true)]
        [TestCase(10.09f, false)]
        public void AMobAtMost1AndAHalfFromASideWakesIt(float x, bool wakes) =>
            Assert.AreEqual(wakes, Box.Wakes(world, Mob(x), 0));

        [Test]
        public void OnlyAtTheHeightOfTheBoxAndWithNoBlockBetween()
        {
            Assert.IsFalse(Box.Wakes(world, Mob(14f, 2f), 0), "Above its height.");
            Put(13, 1);
            Assert.IsFalse(Box.Wakes(world, Mob(14.5f), 0));
            Assert.IsTrue(Box.Wakes(world, Mob(11f), 0), "The other side is free.");
        }

        [TestCase(12.5f, 2f, 0f, true)]
        [TestCase(13.3f, 2f, 0f, true)]
        [TestCase(13.5f, 2f, 0f, false)]
        [TestCase(12.5f, 2.2f, 0f, false)]
        [TestCase(12.5f, 2f, 5f, false)]
        [TestCase(12.5f, 2f, -5f, true)]
        public void FeetOnTheLidWakeItButNotOnTheWayUp(float x, float feet, float upSpeed, bool wakes)
        {
            Assert.AreEqual(wakes, Box.IsOnLid(Mob(x, feet), upSpeed));
            Assert.AreEqual(wakes, Box.Wakes(world, Mob(x, feet), upSpeed));
        }

        [Test]
        public void TheFistComes09SecondsAfterTheStartAndThenItSulks()
        {
            Assert.IsNull(Box.TuneFrom);
            Assert.IsFalse(Box.FiresBy(1000), "No tune, no fist.");
            Assert.IsTrue(Box.Start(100));

            Assert.IsFalse(Box.FiresBy(100.89));
            Assert.IsTrue(Box.FiresBy(100.9));
            Assert.IsFalse(Box.FiresBy(101), "Once.");

            Assert.IsFalse(Box.Start(102.9));
            Assert.IsTrue(Box.Start(103), "One fist every 3 s.");
        }

        [Test]
        public void TheEarlierStartCounts()
        {
            Box.Start(100.5);
            Assert.IsTrue(Box.Start(100.2));
            Assert.IsTrue(Box.Start(100.7));

            Assert.AreEqual(100.2, Box.TuneFrom);
        }

        [Test]
        public void MovedDuringTheTuneThereIsNoFistAndASulkGoesOn()
        {
            Box.Start(100);
            Stand(14);
            Assert.IsNull(Box.TuneFrom);
            Assert.IsFalse(Box.FiresBy(105));

            Box.Start(105);
            Box.FiresBy(106);
            Stand(12);
            Assert.IsFalse(Box.Start(107.9));
            Assert.IsTrue(Box.Start(108));
        }

        [Test]
        public void NoTuneBeginsBeforeItStoodThere()
        {
            Assert.IsTrue(Stand(now: 100));
            Assert.IsFalse(Box.Start(99.99), "It was not there yet.");
            Assert.IsNull(Box.TuneFrom);
            Assert.IsTrue(Box.Start(100));

            // Moved: what was begun where it stood before does not count.
            Stand(14, now: 101);
            Assert.IsFalse(Box.Start(100.9));
            Assert.IsNull(Box.TuneFrom);
            Assert.IsTrue(Box.Start(101));

            // Put down again where it already is, it has stood there all along.
            Stand(14, now: 102);
            Assert.AreEqual(101, Box.TuneFrom);
            Assert.IsTrue(Box.Start(101.5));
        }

        [Test]
        public void NoTuneBeginsBeforeItFellThere()
        {
            Put(12, 1);
            Stand(12, 2, now: 100);
            Dig(12, 1);
            boxes.Settle(world, objects, 105);

            Assert.IsFalse(Box.Start(104.9));
            Assert.IsTrue(Box.Start(105));
        }

        [Test]
        public void TakenUpAndPutDownAgainItStillSulks()
        {
            Stand();
            Stand(20, owner: Ben);
            Box.Start(100);
            Assert.IsTrue(Box.FiresBy(100.9));

            boxes.Remove(Anna);
            Assert.IsTrue(Stand(now: 101));
            Assert.IsFalse(Box.Start(102.9), "One fist every 3 s for each player.");
            Assert.IsTrue(Box.Start(103));
            Assert.IsTrue(boxes.Of(Ben).Start(101), "Another player's box is not in a sulk.");
        }

        [Test]
        public void GoneBackForWantOfGroundItStillSulks()
        {
            Stand();
            Box.Start(100);
            Box.FiresBy(100.9);

            Dig(12, 0);
            CollectionAssert.AreEqual(new[] { Anna }, boxes.Settle(world, objects, 101));
            Put(12, 0);
            Stand(now: 101);

            Assert.IsFalse(Box.Start(102.9));
        }

        [Test]
        public void ARestartEndsTheSulk()
        {
            Stand();
            Box.Start(100);
            Box.FiresBy(100.9);

            boxes.Clear();
            Stand(now: 101);

            Assert.IsTrue(Box.Start(101));
        }

        [TestCase(BlockKind.Rubble)]
        [TestCase(BlockKind.Silt)]
        public void ItDoesNotLandOnLooseGround(BlockKind loose)
        {
            Put(12, 1, kind: loose);
            Put(12, 2);
            Assert.IsTrue(Stand(12, 3));
            Dig(12, 2);

            CollectionAssert.AreEqual(new[] { Anna }, boxes.Settle(world, objects, 0));
            Assert.IsNull(boxes.Of(Anna));
        }

        private static List<(int, Body)> Mobs(params (int, float)[] at) =>
            at.Select(one => (one.Item1, Mob(one.Item2))).ToList();

        private Punch Fist(List<(int, Body)> mobs, params Body[] players) => Box.Strikes(world, players, mobs);

        [Test]
        public void SomebodyOnTheLidAndItStrikesOnlyUp()
        {
            var mobs = Mobs((7, 14f));
            mobs.Add((8, Mob(12.5f, 2f)));

            Punch punch = Fist(mobs);
            Assert.AreEqual((true, 0), (punch.Up, punch.Side));
            CollectionAssert.AreEqual(new[] { 8 }, punch.Mobs);

            Punch player = Fist(Mobs((7, 14f)), Mob(12.5f, 2f));
            Assert.AreEqual((true, 0), (player.Up, player.Side));
            CollectionAssert.IsEmpty(player.Mobs);
        }

        [Test]
        public void ElseTowardsTheNearestMobAndAllOnThatSide()
        {
            // 0.6 to the right, 1.1 and 2.4 to the left, 2.6 to the left, and one far to the right.
            Punch punch = Fist(Mobs((7, 14f), (8, 10.5f), (9, 9.2f), (10, 9f), (11, 16f)), Mob(10.5f));
            Assert.AreEqual((false, 1), (punch.Up, punch.Side));
            CollectionAssert.AreEqual(new[] { 7 }, punch.Mobs);

            punch = Fist(Mobs((7, 14.5f), (8, 11f), (9, 9.2f), (10, 9f)));
            Assert.AreEqual((false, -1), (punch.Up, punch.Side));
            CollectionAssert.AreEquivalent(new[] { 8, 9 }, punch.Mobs);
        }

        [Test]
        public void ABlockStopsTheFistAndWithNoMobLeftItPunchesTheAir()
        {
            Put(13, 1);
            Punch punch = Fist(Mobs((7, 14.5f)));

            Assert.AreEqual((false, 0), (punch.Up, punch.Side));
            CollectionAssert.IsEmpty(punch.Mobs);
        }

        [Test]
        public void ABossOfTwoPartsIsHitOnce()
        {
            CollectionAssert.AreEqual(new[] { 7 }, Fist(Mobs((7, 14f), (7, 14.4f))).Mobs);
        }

        [Test]
        public void DugAwayItFallsToTheNextThingAndTheTuneStops()
        {
            for (int y = 1; y <= 4; y++)
                Put(12, y);
            Assert.IsTrue(Stand(12, 5));
            Box.Start(100);
            CollectionAssert.IsEmpty(boxes.Settle(world, objects, 0));
            Assert.AreEqual(100, Box.TuneFrom, "Nothing was dug.");

            Dig(12, 4);
            CollectionAssert.IsEmpty(boxes.Settle(world, objects, 0));

            Assert.AreEqual(new Spot(12, 4), Box.Cell);
            Assert.IsNull(Box.TuneFrom);

            // Also on to a Platform.
            Put(12, 1, BlockShape.Platform);
            Dig(12, 2);
            Dig(12, 3);
            boxes.Settle(world, objects, 0);
            Assert.AreEqual(new Spot(12, 2), Box.Cell);
        }

        [Test]
        public void ASulkGoesOnThroughAFall()
        {
            Put(12, 1);
            Stand(12, 2);
            Box.Start(100);
            Box.FiresBy(101);

            Dig(12, 1);
            boxes.Settle(world, objects, 0);

            Assert.IsFalse(Box.Start(102.9));
        }

        [TestCase(null)]
        [TestCase(BlockShape.Half)]
        [TestCase(BlockShape.RisesLeft)]
        public void WithNothingToFallToItGoesBack(BlockShape? below)
        {
            Stand();
            Stand(20, owner: Ben);
            if (below is BlockShape shape)
                Put(12, 0, shape);
            else
                Dig(12, 0);

            CollectionAssert.AreEqual(new[] { Anna }, boxes.Settle(world, objects, 0));

            Assert.IsNull(boxes.Of(Anna));
            Assert.IsNotNull(boxes.Of(Ben));
        }

        [Test]
        public void WithNoFreeCellThereItGoesBackToo()
        {
            Put(12, 2);
            Stand(12, 3);
            // A table comes to stand where it would land.
            objects.Put(new WorldObject(ItemKind.Table, new Spot(11, 1)));
            Dig(12, 2);

            CollectionAssert.AreEqual(new[] { Anna }, boxes.Settle(world, objects, 0));
        }

        [Test]
        public void ItIsTakenAwayAndCleared()
        {
            Stand();
            Stand(20, owner: Ben);

            Assert.IsTrue(boxes.Remove(Anna));
            Assert.IsFalse(boxes.Remove(Anna));
            Assert.IsNotNull(boxes.Of(Ben));
            boxes.Clear();
            CollectionAssert.IsEmpty(boxes.All);
        }

        [Test]
        public void SomebodyWhoJoinsLateGetsTheSameList()
        {
            Stand();
            Stand(20, owner: Ben);

            GrumpyBoxes read = GrumpyBoxes.Unpack(boxes.Pack());

            CollectionAssert.AreEqual(boxes.All.Select(one => (one.Owner, one.Cell)), read.All.Select(one => (one.Owner, one.Cell)));
        }

        [Test]
        public void ADamagedListIsNotRead()
        {
            Stand();
            byte[] good = boxes.Pack();
            byte[] twice = good.Concat(good.Skip(4)).ToArray();
            twice[0] = 2;

            foreach (byte[] bad in new[] { null, new byte[3], good.Take(good.Length - 1).ToArray(), twice })
                Assert.Throws<InvalidDataException>(() => GrumpyBoxes.Unpack(bad));
        }
    }
}
