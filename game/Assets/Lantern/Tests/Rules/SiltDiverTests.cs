using System.Collections.Generic;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    public sealed class SiltDiverTests
    {
        private static readonly Spot Bed = new Spot(2, 1);

        // A bed of silt and rubble from column 2 to 7. The Diver at (2, 1) has its middle at 3 across.
        private static World Beach() => Draw(
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
            "..ssssrr........",
            "################");

        private static Spot Follow(World world, Spot from, float x, float y)
        {
            for (int step = 0; step < 100; step++)
            {
                Spot next = SiltDiver.SwimTowards(world, from, x, y);
                if (next == from)
                    return from;
                Assert.IsTrue(SiltDiver.IsIn(world, next), $"{next} is not in loose ground.");
                Assert.AreEqual(1, System.Math.Abs(next.X - from.X) + System.Math.Abs(next.Y - from.Y));
                from = next;
            }
            Assert.Fail("It never stops.");
            return from;
        }

        [Test]
        public void ItSwimsInLooseGroundWithItsWholeBody()
        {
            World world = Beach();

            Assert.IsTrue(SiltDiver.IsIn(world, Bed));
            Assert.IsTrue(SiltDiver.IsIn(world, new Spot(6, 1)), "Rubble is loose too.");
            Assert.IsFalse(SiltDiver.IsIn(world, new Spot(7, 1)), "Its right half would be in the air.");
            Assert.IsFalse(SiltDiver.IsIn(world, new Spot(1, 1)));
            Assert.IsFalse(SiltDiver.IsIn(world, new Spot(2, 0)), "Stone is firm.");
            Assert.IsFalse(SiltDiver.IsIn(world, new Spot(2, 2)));
        }

        [Test]
        public void ItSwimsToTheLoosePlaceNearestToWhatItIsAfter()
        {
            World world = Beach();

            Assert.AreEqual(new Spot(3, 1), SiltDiver.SwimTowards(world, Bed, 15, 2));
            Assert.AreEqual(new Spot(6, 1), Follow(world, Bed, 15, 2));
            Assert.AreEqual(Bed, Follow(world, new Spot(6, 1), 0, 2));
            Assert.AreEqual(new Spot(4, 3), SiltDiver.SwimTowards(world, new Spot(4, 3), 15, 2), "In the air it cannot.");
        }

        [Test]
        public void ItSwimsUpAndDownAndNeverThroughFirmGround()
        {
            World world = Draw(
                "ss...........",
                "ss...........",
                "sssss#ssssss.",
                "#############");

            Assert.AreEqual(new Spot(0, 3), Follow(world, new Spot(3, 1), 1, 9));
            Assert.AreEqual(new Spot(3, 1), Follow(world, new Spot(0, 3), 9, 1), "The stone is in the way.");
        }

        [Test]
        public void ItSeesAlongAFreeLineFromOverTheSilt()
        {
            World world = Beach();
            Mob diver = Mob.Of(MobKind.SiltDiver);

            Assert.IsTrue(SiltDiver.Sees(world, Bed, On(9, 2), inTheDark: false));
            Assert.IsFalse(SiltDiver.Sees(world, Bed, On(13, 2), false), $"Further than {diver.Sight}.");
            Assert.IsTrue(SiltDiver.Sees(world, Bed, On(13, 2), true), "In the dark half as far again.");
            Assert.IsFalse(SiltDiver.Sees(world, Bed, On(9, 2, fallen: true), false));

            for (int y = 2; y < 8; y++)
                world[new Spot(6, y)] = new Block(BlockKind.Stone);
            Assert.IsFalse(SiltDiver.Sees(world, Bed, On(9, 2), false), "A wall.");
        }

        [Test]
        public void WithSomethingFirmOnItsSiltItSeesNothing()
        {
            World world = Beach();
            world[new Spot(2, 2)] = new Block(BlockKind.Stone);
            Assert.IsTrue(SiltDiver.Sees(world, Bed, On(9, 2), false), "One side of it looks out.");

            world[new Spot(3, 2)] = new Block(BlockKind.Stone);
            Assert.IsFalse(SiltDiver.Sees(world, Bed, On(3, 3), false));
            Assert.IsFalse(SiltDiver.Sees(world, Bed, On(9, 2), false));
        }

        [Test]
        public void UnderMoreSiltItStillLooksOutFromTheTop()
        {
            World world = Beach();
            world[new Spot(2, 2)] = new Block(BlockKind.Silt);
            world[new Spot(3, 2)] = new Block(BlockKind.Silt);

            Assert.IsTrue(SiltDiver.Sees(world, Bed, On(9, 2), false));
        }

        [TestCase(2, 2, true)]
        [TestCase(3, 2, true)]
        [TestCase(1, 2, false)]
        [TestCase(4, 2, false)]
        [TestCase(2, 5, true)]
        [TestCase(2, 6, false)]
        public void ItBurstsUnderWhoIsNoMoreThanOneAcrossAndFourUp(int x, int y, bool bursts) =>
            Assert.AreEqual(bursts, SiltDiver.BurstsAt(Beach(), Bed, On(x, y)));

        [Test]
        public void ItBurstsOnlyWhereItCanGoUpAndSeeWho()
        {
            World world = Beach();
            Assert.IsFalse(SiltDiver.BurstsAt(world, Bed, On(2, 2, fallen: true)));
            Assert.IsFalse(SiltDiver.BurstsAt(world, new Spot(7, 1), On(7, 2)), "It is not in the silt.");

            world[new Spot(3, 2)] = new Block(BlockKind.Timber, BlockShape.Platform);
            Assert.IsTrue(SiltDiver.BurstsAt(world, Bed, On(2, 3)), "A Platform hides nothing.");
            world[new Spot(3, 2)] = new Block(BlockKind.Stone);
            Assert.IsFalse(SiltDiver.BurstsAt(world, Bed, On(2, 3)), "No room over its right half.");

            world = Beach();
            world[new Spot(2, 3)] = new Block(BlockKind.Timber, BlockShape.Platform);
            world[new Spot(3, 3)] = new Block(BlockKind.Timber, BlockShape.Platform);
            Assert.IsTrue(SiltDiver.BurstsAt(world, Bed, On(2, 4)), "Nor do boards between.");

            world = Beach();
            world[new Spot(2, 3)] = new Block(BlockKind.Stone);
            world[new Spot(3, 3)] = new Block(BlockKind.Stone);
            Assert.IsFalse(SiltDiver.BurstsAt(world, Bed, On(2, 4)), "A floor between.");
        }

        [Test]
        public void TheBurstIsTwoWideAndFourHighAndHurtsEachPlayerOnce()
        {
            var burst = new Burst(Beach(), Bed);
            SeenPlayer high = On(2, 5), beside = On(4, 2);

            Assert.IsTrue(burst.Covers(On(2, 2).Body));
            Assert.IsTrue(burst.Covers(high.Body));
            Assert.IsFalse(burst.Covers(On(2, 6).Body));
            Assert.IsFalse(burst.Covers(beside.Body));
            Assert.IsFalse(burst.Covers(On(1, 2).Body));

            Assert.IsTrue(burst.TryHit(1, high.Body));
            Assert.IsFalse(burst.TryHit(1, high.Body), "Once.");
            Assert.IsFalse(burst.TryHit(2, beside.Body));
            Assert.IsTrue(burst.TryHit(2, On(3, 2).Body), "Who steps into it later.");

            Assert.IsFalse(burst.IsOver);
            burst.Passes(0.29);
            Assert.IsTrue(burst.TryHit(3, high.Body));
            burst.Passes(0.02);
            Assert.IsTrue(burst.IsOver);
            Assert.IsFalse(burst.TryHit(4, high.Body));
        }

        [Test]
        public void ASolidBlockEndsItsColumnOfTheBurstAndAPlatformDoesNot()
        {
            World world = Beach();
            world[new Spot(3, 3)] = new Block(BlockKind.Stone);
            world[new Spot(2, 3)] = new Block(BlockKind.Timber, BlockShape.Platform);
            var burst = new Burst(world, Bed);

            Assert.IsTrue(burst.Covers(On(2, 5).Body), "Its left column goes on.");
            Assert.IsFalse(burst.Covers(On(3, 4).Body), "Its right one has ended under the stone.");
            Assert.IsTrue(burst.Covers(On(3, 1).Body));

            world[new Spot(3, 2)] = new Block(BlockKind.Stone);
            Assert.IsFalse(new Burst(world, Bed).Covers(new Body(3.5f, 2, 1, 1)), "A column with no room hurts nobody.");
        }

        [Test]
        public void ItHearsDiggingWithinFifteenForEightSeconds()
        {
            var ear = new DigHearing();
            Body diver = Mob.Of(MobKind.SiltDiver).BodyAt(Bed);
            Assert.IsNull(ear.Following);

            ear.Dug(new Spot(19, 1), diver);
            Assert.IsNull(ear.Following, "16.5 away.");
            ear.Dug(new Spot(17, 1), diver);
            Assert.AreEqual(new Spot(17, 1), ear.Following);

            ear.Passes(7);
            ear.Dug(new Spot(12, 5), diver);
            ear.Passes(7);
            Assert.AreEqual(new Spot(12, 5), ear.Following, "Each new Block begins the time again.");
            ear.Dug(new Spot(40, 1), diver);
            ear.Passes(1);
            Assert.IsNull(ear.Following, "What it does not hear begins nothing.");
        }

        [Test]
        public void OfThoseItSeesItSwimsToTheNearer()
        {
            var players = new[] { On(0, 2, id: 1), On(9, 2, id: 2) };

            Assert.AreEqual(Bed, SiltDiver.Swim(Beach(), Bed, new DigHearing(), players, false));
        }

        [Test]
        public void SoundGoesBeforeSight()
        {
            World world = Beach();
            var ear = new DigHearing();
            var players = new List<SeenPlayer> { On(9, 2) };

            Assert.AreEqual(new Spot(3, 1), SiltDiver.Swim(world, Bed, ear, players, false), "To who it sees.");
            var from = new Spot(4, 1);
            ear.Dug(new Spot(0, 1), Mob.Of(MobKind.SiltDiver).BodyAt(from));
            Assert.AreEqual(new Spot(3, 1), SiltDiver.Swim(world, from, ear, players, false), "To what it hears.");
            ear.Passes(8);
            Assert.AreEqual(new Spot(5, 1), SiltDiver.Swim(world, from, ear, players, false));
            players.Clear();
            Assert.AreEqual(from, SiltDiver.Swim(world, from, ear, players, false), "Nothing to go to.");
        }
    }
}
