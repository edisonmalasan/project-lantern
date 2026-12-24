using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>What becomes of somebody who fell, and how a Ghost moves: docs/sandbox/modes-and-together.md, section 2.</summary>
    public sealed class FallingTests
    {
        private static readonly Body Fallen = new Body(100.5f, 50.5f, Places.Wide, Places.High);
        private static readonly Block Frame = new Block(BlockKind.Frame);

        private static StandingFriend Friend(float across, float up = 0, bool sameFight = false) =>
            // Taller, so that it matters that middles are compared.
            new StandingFriend(new Body(Fallen.X + across, Fallen.Y + up, 1, 4), sameFight);

        [TestCase(60, 0, true)]
        [TestCase(-60, 0, true)]
        [TestCase(0, 60, true)]
        [TestCase(36, 48, true)]
        [TestCase(60.1f, 0, false)]
        [TestCase(43, 43, false)]
        public void AFriendWithinSixtyBlocksMakesAGhost(float across, float up, bool isGhost)
        {
            Assert.AreEqual(isGhost, Falling.BecomesGhost(Fallen, new[] { Friend(across, up) }));
            Assert.AreEqual(isGhost, Falling.BecomesGhost(Fallen, new[] { Friend(500), Friend(across, up) }), "One of them is enough.");
            Assert.AreEqual(!isGhost, Falling.GhostGoesToItsLamp(Fallen, false, new[] { Friend(500), Friend(across, up) }));
        }

        [Test]
        public void AFriendInTheSameFightDoesHoweverFar()
        {
            Assert.IsTrue(Falling.BecomesGhost(Fallen, new[] { Friend(500, 0, true) }));
            Assert.IsFalse(Falling.BecomesGhost(Fallen, new StandingFriend[0]), "Nobody stands.");
        }

        [Test]
        public void InAFightAGhostNeverGoesToItsLampByItself()
        {
            Assert.IsFalse(Falling.GhostGoesToItsLamp(Fallen, true, new[] { Friend(500) }));
            Assert.IsFalse(Falling.GhostGoesToItsLamp(Fallen, true, new StandingFriend[0]));
            Assert.IsTrue(Falling.GhostGoesToItsLamp(Fallen, false, new StandingFriend[0]));
        }

        [TestCase(0.99, false, false)]
        [TestCase(0.99, true, false)]
        [TestCase(1, true, true)]
        [TestCase(1, false, false)]
        [TestCase(2.99, false, false)]
        [TestCase(3, false, true)]
        public void OnePlaysAgainAfterThreeSecondsOrAfterOneWithJump(double since, bool jump, bool plays) =>
            Assert.AreEqual(plays, Falling.PlaysAgain(since, jump));

        // How a Ghost moves

        private const float Second = 1f;

        private static Body Ghost(float x, float y) => new Body(x, y, 0.8f, 1.8f);

        private static void IsAt(float x, float y, Body ghost)
        {
            Assert.AreEqual(x, ghost.X, 0.001f, "across");
            Assert.AreEqual(y, ghost.Y, 0.001f, "up");
            Assert.AreEqual((0.8f, 1.8f), (ghost.Width, ghost.Height));
        }

        [Test]
        public void AGhostGoesThroughAllGroundButFrame()
        {
            World world = Places.Solid(100, 60);
            IsAt(70, 40, GhostFloat.Move(world, Ghost(10, 10), 70, 40, null, Second));

            // Thinner than one step, at the height of its feet or of its head.
            world[new Spot(30, 10)] = Frame;
            IsAt(29.6f, 10, GhostFloat.Move(world, Ghost(10, 10), 70, 10, null, Second));
            IsAt(29.6f, 11, GhostFloat.Move(world, Ghost(10, 11), 70, 11, null, Second));
            IsAt(31.4f, 11, GhostFloat.Move(world, Ghost(50, 11), 2, 11, null, Second));
            IsAt(30.5f, 11.9f, GhostFloat.Move(world, Ghost(30.5f, 40), 30.5f, 2, null, Second));
            IsAt(30.5f, 9.1f, GhostFloat.Move(world, Ghost(30.5f, 3), 30.5f, 40, null, Second));
            IsAt(70, 11.9f, GhostFloat.Move(world, Ghost(10, 11.9f), 70, 11.9f, null, Second));
        }

        [Test]
        public void ItSlidesAlongFrameAndStaysAgainstIt()
        {
            var world = new World(100, 60);
            Places.Fill(world, 30, 0, 30, 59, Frame);
            Body ghost = GhostFloat.Move(world, Ghost(29, 10), 32, 12, null, Second);
            IsAt(29.6f, 12, ghost);

            for (int i = 0; i < 100; i++)
                ghost = GhostFloat.Move(world, ghost, ghost.X + 0.3f, ghost.Y + 0.1f, null, 0.02f);
            IsAt(29.6f, 22, ghost);
            IsAt(20, 22, GhostFloat.Move(world, ghost, 20, 22, null, Second));
        }

        [Test]
        public void ItGoesAcrossFirstAndThenUp()
        {
            var world = new World(100, 60);
            world[new Spot(60, 20)] = Frame;

            IsAt(60.5f, 19.1f, GhostFloat.Move(world, Ghost(50, 10), 60.5f, 40, null, Second));
            IsAt(50, 40, GhostFloat.Move(world, Ghost(60.5f, 10), 50, 40, null, Second));
        }

        [Test]
        public void ItStaysInTheWorld()
        {
            var world = new World(100, 60);

            IsAt(0.4f, 0.9f, GhostFloat.Move(world, Ghost(50, 30), -1e30f, -1e30f, null, Second));
            IsAt(99.6f, 59.1f, GhostFloat.Move(world, Ghost(50, 30), 1e30f, 1e30f, null, Second));
        }

        [Test]
        public void ItStaysWithinTwentyBlocksOfItsFriend()
        {
            var world = new World(100, 60);
            Body friend = new Body(50, 30, 1, 4);

            IsAt(70, 30, GhostFloat.Move(world, Ghost(68, 30), 75, 30, friend, Second));
            IsAt(62, 46, GhostFloat.Move(world, Ghost(60, 40), 74, 62, friend, 0.1f));
            IsAt(69, 30, GhostFloat.Move(world, Ghost(68, 30), 69, 30, friend, Second));
        }

        [Test]
        public void WhenTheFriendIsFurtherAwayItIsDrawnAlongWithoutAJump()
        {
            var world = new World(100, 60);
            Body friend = Ghost(60, 30);

            IsAt(13, 30, GhostFloat.Move(world, Ghost(10, 30), 10, 30, friend, 0.1f));
            IsAt(40, 30, GhostFloat.Move(world, Ghost(39, 30), 39, 30, friend, 0.1f));
            IsAt(13, 30, GhostFloat.Move(world, Ghost(10, 30), 50, 30, friend, 0.1f));

            Places.Fill(world, 20, 0, 20, 59, Frame);
            Body ghost = Ghost(10, 30);
            for (int i = 0; i < 100; i++)
                ghost = GhostFloat.Move(world, ghost, ghost.X, ghost.Y, friend, 0.1f);
            Assert.AreEqual(19.6f, ghost.X, 0.001f, "Not even then over Frame.");
        }

        /// <summary>Whoever falls while pressed into a wall by a hair is still at this side of it.</summary>
        [TestCase(0.01f)]
        [TestCase(0.03f)]
        [TestCase(0.3f)]
        public void AGhostThatIsALittleInFrameIsPutBesideItAndNotThroughIt(float into)
        {
            var world = new World(100, 60);
            Places.Fill(world, 30, 0, 32, 59, Frame);
            IsAt(29.6f, 20, GhostFloat.Move(world, Ghost(29.6f + into, 20), 70, 20, null, Second));
            IsAt(33.4f, 20, GhostFloat.Move(world, Ghost(33.4f - into, 20), 2, 20, null, Second));
            // Along the wall it is not thrown back, and it gets away from it.
            IsAt(29.6f, 20.5f, GhostFloat.Move(world, Ghost(29.6f + into, 20), 29.6f, 20.5f, null, Second));
            IsAt(20, 20, GhostFloat.Move(world, Ghost(29.6f + into, 20), 20, 20, null, Second));

            Places.Fill(world, 40, 20, 60, 22, Frame);
            IsAt(50, 19.1f, GhostFloat.Move(world, Ghost(50, 19.1f + into), 50, 50, null, Second));
            IsAt(50, 23.9f, GhostFloat.Move(world, Ghost(50, 23.9f - into), 50, 2, null, Second));
            IsAt(55, 23.9f, GhostFloat.Move(world, Ghost(50, 23.9f - into), 55, 23.9f, null, Second));
        }

        [Test]
        public void AGhostInACornerOfTheWorldByAHairStaysInIt()
        {
            var world = new World(100, 60);

            IsAt(0.4f, 0.9f, GhostFloat.Move(world, Ghost(0.37f, 0.87f), -50, -50, null, Second));
            IsAt(99.6f, 59.1f, GhostFloat.Move(world, Ghost(99.63f, 59.13f), 1e30f, 1e30f, null, Second));
            IsAt(5, 7, GhostFloat.Move(world, Ghost(0.37f, 0.87f), 5, 7, null, Second));
        }

        [Test]
        public void AGhostDeepInFrameGoesNowhereThroughIt()
        {
            var world = new World(100, 60);
            Places.Fill(world, 30, 0, 39, 59, Frame);

            IsAt(35, 20, GhostFloat.Move(world, Ghost(35, 20), 70, 50, null, Second));
            IsAt(-5, 20, GhostFloat.Move(world, Ghost(-5, 20), 70, 20, null, Second));
        }

        [Test]
        public void AFarPlaceIsAsGoodAsANearOneWithAFriend()
        {
            var world = new World(100, 60);
            Body friend = new Body(50, 30, 1, 4);

            IsAt(70, 30, GhostFloat.Move(world, Ghost(60, 30), 1e30f, 30, friend, Second));
            IsAt(30, 30, GhostFloat.Move(world, Ghost(60, 30), -float.MaxValue, 30, friend, Second));
        }

        [Test]
        public void ATimeOrAFriendThatIsNoneMovesNobody()
        {
            var world = new World(100, 60);
            Body friend = Ghost(60, 30);
            foreach (float none in new[] { float.NaN, float.PositiveInfinity, float.NegativeInfinity })
            {
                IsAt(10, 30, GhostFloat.Move(world, Ghost(10, 30), 10, 30, friend, none));
                IsAt(10, 30, GhostFloat.Move(world, Ghost(10, 30), 12, 30, Ghost(none, 30), Second));
                IsAt(10, 30, GhostFloat.Move(world, Ghost(10, 30), 12, 30, Ghost(60, none), Second));
            }
            IsAt(10, 30, GhostFloat.Move(world, Ghost(10, 30), 10, 30, friend, -1));
        }

        [Test]
        public void APlaceThatIsNoneMovesNobody()
        {
            var world = new World(100, 60);
            foreach (float none in new[] { float.NaN, float.PositiveInfinity, float.NegativeInfinity })
            {
                IsAt(50, 30, GhostFloat.Move(world, Ghost(50, 30), none, 30, null, Second));
                IsAt(50, 30, GhostFloat.Move(world, Ghost(50, 30), 50, none, null, Second));
            }
        }
    }
}
