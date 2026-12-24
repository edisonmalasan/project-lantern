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
    /// <summary>The Street Lamp: docs/sandbox/first-weapons.md, section 6.</summary>
    public sealed class StreetLampTests
    {
        private const int Anna = 1, Ben = 2;

        private sealed class Room : ILampRoom
        {
            public readonly HashSet<Spot> Taken = new HashSet<Spot>();
            public bool IsFree(Spot spot) => !Taken.Contains(spot);
        }

        private World world;
        private PlantedLamps lamps;
        private Room room;

        // Flat ground: its top is at height 3. Who stands on it has their middle at 3.4.
        [SetUp]
        public void FlatGround()
        {
            world = new World(40, 20);
            for (int x = 0; x < 40; x++)
                for (int y = 0; y < 3; y++)
                    Put(x, y);
            lamps = new PlantedLamps();
            room = new Room();
        }

        private void Put(int x, int y, BlockShape shape = BlockShape.Full, BlockKind kind = BlockKind.Stone) =>
            world[new Spot(x, y)] = new Block(kind, shape);

        private void Dig(int x, int y) => world[new Spot(x, y)] = default;

        private static Body Player(float x, float y = 3.4f) => new Body(x, y, 0.8f, 0.8f);

        private Spot? Where(float x = 10.5f, bool facesLeft = false, float y = 3.4f) =>
            lamps.Where(world, Player(x, y), facesLeft, room);

        private static HandEventKind[] Kinds(IReadOnlyList<HandEvent> heard) => heard.Select(one => one.Kind).ToArray();

        [Test]
        public void TheNumbersAreTheSheets()
        {
            string sheet = Sheets.Read("docs/sandbox/first-weapons.md");
            string own = sheet.Substring(sheet.IndexOf("## 6. Street Lamp", StringComparison.Ordinal));
            own = own.Substring(0, own.IndexOf("## 7.", StringComparison.Ordinal));
            double[] Says(string pattern) => Regex.Match(own, pattern).Groups.Cast<Group>().Skip(1)
                .Select(group => double.Parse(group.Value, CultureInfo.InvariantCulture)).ToArray();
            Weapon weapon = Weapon.StreetLamp;

            Assert.AreSame(weapon, Weapon.Find(ItemKind.StreetLamp));
            Assert.AreEqual((HandStyle.Lamp, 2), (weapon.Style, weapon.Strengths));
            CollectionAssert.AreEqual(Says("Start ([0-9.]+) \\(it rises behind you\\), hit ([0-9.]+) \\(it comes over\\), rest ([0-9]+\\.[0-9]+)"),
                new[] { weapon.Start, weapon.Hit, weapon.Rest });
            CollectionAssert.AreEqual(Says("([0-9.]+) long, ([0-9.]+) wide"), new double[] { weapon.Of(1).Reach, StreetLamp.Width },
                new Close());
            CollectionAssert.AreEqual(Says("A light ([0-9]+) Blocks round and \\*\\*a hook ([0-9.]+) Blocks up"),
                new double[] { StreetLamp.Shines, StreetLamp.HookHigh }, new Close());
            CollectionAssert.AreEqual(Says("Attack within ([0-9]+) Blocks of it: start ([0-9.]+), then an upward swing of ([0-9.]+) s"),
                new double[] { StreetLamp.Near, StreetLamp.PullStart, StreetLamp.PullSwing });
            CollectionAssert.AreEqual(Says("([0-9.]+) high, \\*\\*([0-9]+) damage\\*\\*. Small Mobs fly 4 Blocks up. Rest ([0-9.]+)"),
                new double[] { StreetLamp.PullUp, weapon.Of(2).Damage, StreetLamp.PullRest }, new Close());
            CollectionAssert.AreEqual(Says("Hold attack ([0-9.]+) s and it comes back"), new[] { StreetLamp.CallHold });
            CollectionAssert.AreEqual(Says("([0-9]+) cells above are free"), new double[] { StreetLamp.Spots });
            CollectionAssert.AreEqual(Says("([0-9]+) columns ahead of you"), new double[] { StreetLamp.Ahead });
            CollectionAssert.AreEqual(Says("hits ([0-9.]+) to each side of your middle"), new double[] { StreetLamp.PullSide }, new Close());
            Assert.AreEqual(35, weapon.Of(1).Damage);
            StringAssert.Contains("| 4 | Street Lamp | Steel 2 | 0.24 | 0.14 | 0.46 | 1.2 | 35 | 2.8 |", sheet);
        }

        private sealed class Close : System.Collections.IComparer
        {
            public int Compare(object a, object b) => Math.Abs((double)a - (double)b) < 1e-6 ? 0 : 1;
        }

        [Test]
        public void HeldOverItIsPlantedOnceAndDoesNotRepeat()
        {
            var hand = new Hand(Weapon.StreetLamp);
            var heard = hand.Press(100).Concat(hand.Advance(100.5)).ToList();

            CollectionAssert.AreEqual(new[] { HandEventKind.Started, HandEventKind.Blow, HandEventKind.Over, HandEventKind.Plant },
                Kinds(heard));
            Assert.AreEqual(100.38, heard.Last().At, 1e-6);
            CollectionAssert.AreEqual(new[] { HandEventKind.Ready }, Kinds(hand.Advance(103)));
        }

        [Test]
        public void AfterPlantNothingFurtherHappensUntilTheCallerAsksAgain()
        {
            var hand = new Hand(Weapon.StreetLamp);

            var heard = hand.Press(100).Concat(hand.Advance(103)).ToArray();

            Assert.AreEqual(HandEventKind.Plant, heard.Last().Kind);
            CollectionAssert.AreEqual(new[] { HandEventKind.Ready }, Kinds(hand.Advance(103)));
        }

        [Test]
        public void ATapRememberedForAFarLampCallsNothing()
        {
            var hand = new Hand(Weapon.StreetLamp);
            hand.Press(100);
            hand.Advance(100.5);
            hand.Lamp = LampAt.Far;
            hand.Release(100.7);
            hand.Press(100.75);
            hand.Release(100.8);

            CollectionAssert.DoesNotContain(Kinds(hand.Advance(103)), HandEventKind.Recall);
        }

        [Test]
        public void LetGoBeforeTheSwingIsOverItStaysInTheHand()
        {
            var hand = new Hand(Weapon.StreetLamp);
            hand.Press(100);
            hand.Release(100.3);

            CollectionAssert.DoesNotContain(Kinds(hand.Advance(103)), HandEventKind.Plant);
        }

        [TestCase(0.1, false)]
        [TestCase(0.3, true)]
        public void ADashInTheStartStopsItAndInTheHitDoesNot(double dash, bool plants)
        {
            var hand = new Hand(Weapon.StreetLamp);
            var heard = hand.Press(100).Concat(hand.Dash(100 + dash)).Concat(hand.Advance(101)).ToArray();

            Assert.AreEqual(plants, Kinds(heard).Contains(HandEventKind.Blow));
            Assert.AreEqual(plants, Kinds(heard).Contains(HandEventKind.Plant));
        }

        [TestCase(0.1)]
        [TestCase(0.3)]
        public void AKnockbackBeforeTheHitIsOverStopsThePlanting(double knock)
        {
            var hand = new Hand(Weapon.StreetLamp);
            var heard = hand.Press(100).Concat(hand.Knockback(100 + knock)).Concat(hand.Advance(101)).ToArray();

            CollectionAssert.DoesNotContain(Kinds(heard), HandEventKind.Plant);
        }

        [Test]
        public void NearItAPressPullsItOutAndHoldingDoesNothingMore()
        {
            var hand = new Hand(Weapon.StreetLamp) { Lamp = LampAt.Near };
            var heard = hand.Press(100).Concat(hand.Advance(103)).ToArray();

            CollectionAssert.AreEqual(new[] { HandEventKind.Started, HandEventKind.Blow, HandEventKind.Over, HandEventKind.Ready },
                Kinds(heard));
            CollectionAssert.AreEqual(new[] { 100.0, 100.1, 100.3, 100.8 }, heard.Select(one => Math.Round(one.At, 6)));
            Assert.AreEqual(2, heard[1].Strength);
        }

        [Test]
        public void FromFarOffHoldingCallsItBackAndATapDoesNothing()
        {
            var hand = new Hand(Weapon.StreetLamp) { Lamp = LampAt.Far };
            CollectionAssert.IsEmpty(hand.Press(100).Concat(hand.Release(100.4)).Concat(hand.Advance(102)));

            CollectionAssert.IsEmpty(hand.Press(103).Concat(hand.Advance(103.49)));
            CollectionAssert.AreEqual(new[] { HandEventKind.Recall }, Kinds(hand.Advance(103.6)));
            // The caller has taken it back: holding on does nothing until a new press.
            hand.Lamp = LampAt.InHand;
            CollectionAssert.IsEmpty(hand.Advance(106));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void AKnockbackOrABreakEndsTheCalling(bool knockback)
        {
            var hand = new Hand(Weapon.StreetLamp) { Lamp = LampAt.Far };
            hand.Press(100);
            if (knockback)
                hand.Knockback(100.2);
            else
                hand.Break(100.2);

            CollectionAssert.IsEmpty(hand.Advance(102));
        }

        [Test]
        public void APressRememberedWhileItIsPlantedPullsItOut()
        {
            var hand = new Hand(Weapon.StreetLamp);
            hand.Press(100);
            var heard = hand.Advance(100.5);
            Assert.AreEqual(HandEventKind.Plant, heard.Last().Kind);
            hand.Lamp = LampAt.Near;
            hand.Release(100.7);
            hand.Press(100.75);

            heard = hand.Advance(101);

            Assert.AreEqual((HandEventKind.Blow, 2), (heard.Last().Kind, heard.Last().Strength));
        }

        [TestCase(false, 12)]
        [TestCase(true, 8)]
        public void ItPlants2ColumnsAheadTheWayYouFace(bool facesLeft, int column) =>
            Assert.AreEqual(new Spot(column, 3), Where(facesLeft: facesLeft));

        [Test]
        public void Else1AheadElseInYourOwnColumn()
        {
            Dig(12, 2);
            Dig(12, 1);
            Assert.AreEqual(new Spot(11, 3), Where());
            // At the edge of a hole, looking into it.
            Dig(11, 2);
            Dig(11, 1);
            Assert.AreEqual(new Spot(10, 3), Where());
        }

        // The middle is past the edge, but the back foot still stands on column 10.
        [TestCase(false, 11.2f, 11)]
        [TestCase(true, 9.8f, 7)]
        public void OnTheVeryEdgeItStandsUnderTheBackFoot(bool facesLeft, float x, int hole)
        {
            for (int column = hole; column < hole + 3; column++)
            {
                Dig(column, 2);
                Dig(column, 1);
            }

            Assert.AreEqual(new Spot(10, 3), Where(x, facesLeft));
        }

        [TestCase(LampAt.InHand)]
        [TestCase(LampAt.Near)]
        public void ACallThatNoLongerMakesSenseDoesNothing(LampAt now)
        {
            var hand = new Hand(Weapon.StreetLamp) { Lamp = LampAt.Far };
            hand.Press(100);
            hand.Advance(100.2);
            hand.Lamp = now;

            CollectionAssert.IsEmpty(hand.Advance(102));
        }

        [Test]
        public void From1BlockAboveYourFeetTo1Below()
        {
            Put(12, 3);
            Assert.AreEqual(new Spot(12, 4), Where(), "On a step up.");
            Put(12, 4);
            Assert.AreEqual(new Spot(11, 3), Where(), "Two up is too high.");
            Dig(12, 4);
            Dig(12, 3);
            Dig(12, 2);
            Assert.AreEqual(new Spot(12, 2), Where(), "A step down.");
            Dig(12, 1);
            Assert.AreEqual(new Spot(11, 3), Where(), "Two down is too low.");
        }

        [TestCase(BlockShape.Half, BlockKind.Stone)]
        [TestCase(BlockShape.RisesRight, BlockKind.Stone)]
        [TestCase(BlockShape.Platform, BlockKind.Timber)]
        [TestCase(BlockShape.Full, BlockKind.Silt)]
        public void OnlyOnTheFlatTopOfAFirmBlock(BlockShape shape, BlockKind kind)
        {
            Put(12, 2, shape, kind);

            Assert.IsFalse(lamps.CanStand(world, new Spot(12, 3), room));
        }

        [TestCase(3)]
        [TestCase(4)]
        [TestCase(5)]
        public void ItNeedsThreeFreeSpots(int height)
        {
            Put(12, height);
            Assert.IsFalse(lamps.CanStand(world, new Spot(12, 3), room));
            Dig(12, height);
            room.Taken.Add(new Spot(12, height));
            Assert.IsFalse(lamps.CanStand(world, new Spot(12, 3), room));
            room.Taken.Clear();
            Assert.IsTrue(lamps.CanStand(world, new Spot(12, 3), room));
        }

        [Test]
        public void ItTakesItsThreeSpotsAndShinesFromTheTop()
        {
            Assert.IsTrue(lamps.Stand(world, Anna, new Spot(12, 3), room));
            PlantedLamp lamp = lamps.All.Single();

            Assert.IsTrue(lamps.Takes(new Spot(12, 3)) && lamps.Takes(new Spot(12, 5)));
            Assert.IsFalse(lamps.Takes(new Spot(12, 6)) || lamps.Takes(new Spot(12, 2)) || lamps.Takes(new Spot(11, 3)));
            Assert.IsFalse(lamps.CanStand(world, new Spot(12, 3), room));
            Assert.AreEqual(new Spot(12, 5), lamp.Top);
            Assert.AreEqual(LightSource.Round(lamp.Top, 8), lamp.Light);
            Assert.AreEqual((12.5f, 5.6f), lamp.Hook);
            Assert.AreEqual(2f, lamp.Distance(10.5f, 4f), 1e-6f);
            Assert.AreEqual(5f, lamp.Distance(9.5f, 10f), 1e-6f);
        }

        [Test]
        public void EachPlayerHasOne()
        {
            lamps.Stand(world, Anna, new Spot(12, 3), room);
            lamps.Stand(world, Ben, new Spot(20, 3), room);
            lamps.Stand(world, Anna, new Spot(30, 3), room);

            CollectionAssert.AreEquivalent(new[] { (Ben, new Spot(20, 3)), (Anna, new Spot(30, 3)) },
                lamps.All.Select(one => (one.Player, one.Foot)));
            Assert.AreEqual(new Spot(30, 3), lamps.Of(Anna).Value.Foot);
            Assert.IsTrue(lamps.Remove(Anna));
            Assert.IsFalse(lamps.Remove(Anna));
            Assert.IsNull(lamps.Of(Anna));
            lamps.Clear();
            CollectionAssert.IsEmpty(lamps.All);
        }

        [Test]
        public void DigTheBlockUnderItAndItComesBack()
        {
            lamps.Stand(world, Anna, new Spot(12, 3), room);
            lamps.Stand(world, Ben, new Spot(20, 3), room);
            CollectionAssert.IsEmpty(lamps.Unheld(world));

            Dig(12, 2);

            CollectionAssert.AreEqual(new[] { Anna }, lamps.Unheld(world));
            Assert.AreEqual(Ben, lamps.All.Single().Player);
        }

        [Test]
        public void TheListArrivesAsItWasAndADamagedOneIsRefused()
        {
            lamps.Stand(world, Anna, new Spot(12, 3), room);
            lamps.Stand(world, Ben, new Spot(20, 3), room);
            byte[] bytes = lamps.Pack();

            CollectionAssert.AreEqual(lamps.All.Select(one => (one.Player, one.Foot)),
                PlantedLamps.Unpack(bytes).All.Select(one => (one.Player, one.Foot)));
            Assert.Throws<InvalidDataException>(() => PlantedLamps.Unpack(bytes.Take(bytes.Length - 1).ToArray()));
            Assert.Throws<InvalidDataException>(() => PlantedLamps.Unpack(bytes.Concat(new byte[1]).ToArray()));
            Assert.Throws<InvalidDataException>(() => PlantedLamps.Unpack(new byte[2]));
            byte[] forged = (byte[])bytes.Clone();
            BitConverter.GetBytes(int.MaxValue).CopyTo(forged, 0);
            Assert.Throws<InvalidDataException>(() => PlantedLamps.Unpack(forged));
            // The same player twice.
            byte[] twice = (byte[])bytes.Clone();
            Array.Copy(twice, 4, twice, 16, 4);
            Assert.Throws<InvalidDataException>(() => PlantedLamps.Unpack(twice));
        }

        [TestCase(12.5f, 4f, true)]
        [TestCase(7.3f, 3.4f, true)]
        [TestCase(6.7f, 3.4f, false)]
        [TestCase(10f, 6.3f, false)]
        [TestCase(10f, 2.4f, false)]
        public void ThePullOutHitsBothSidesAndUp(float x, float y, bool hit) =>
            Assert.AreEqual(hit, StreetLamp.PullHits(Player(10f), new Body(x, y, 0.8f, 0.8f)));
    }
}
