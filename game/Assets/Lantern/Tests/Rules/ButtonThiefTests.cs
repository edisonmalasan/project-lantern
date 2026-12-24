using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    public sealed class ButtonThiefTests
    {
        private static readonly Mob Thief = Mob.Of(MobKind.ButtonThief);
        private static readonly Spot At = new Spot(10, 1);

        private static bool IsLit(World world, params SeenPlayer[] players) =>
            ButtonThief.IsLit(world, Thief.BodyAt(At), players);

        [TestCase(0, 7, true)]
        [TestCase(0, 6, false)]
        [TestCase(100, 3, true)]
        [TestCase(100, 2, false)]
        public void YourCircleReachesFourToEightBlocksWithYourLight(int light, int x, bool lit) =>
            Assert.AreEqual(lit, IsLit(Hall(), On(x, 1, light: light)));

        [Test]
        public void ItIsInYourLightOnlyOnTheSideYouFaceAlongAFreeLine()
        {
            World world = Hall();
            Assert.IsTrue(IsLit(world, On(13, 1, facesRight: false)));
            Assert.IsFalse(IsLit(world, On(13, 1, facesRight: true)), "Your back is to it.");
            Assert.IsFalse(IsLit(world, On(7, 1, facesRight: false)));
            Assert.IsFalse(IsLit(world, On(7, 1, fallen: true)), "A fallen player's Light does not count.");
            Assert.IsTrue(IsLit(world, On(7, 1, id: 1, facesRight: false), On(13, 1, id: 2, facesRight: false)),
                "Any player's Light.");

            for (int y = 1; y < world.Height; y++)
                world[new Spot(9, y)] = new Block(BlockKind.Stone);
            Assert.IsFalse(IsLit(world, On(7, 1)));
        }

        [Test]
        public void ItSeesTenBlocksFarAndHalfAsFarAgainInTheDark()
        {
            World world = Hall();
            Body body = Thief.BodyAt(At);

            Assert.IsTrue(ButtonThief.Sees(world, body, On(19, 1), inTheDark: false));
            Assert.IsFalse(ButtonThief.Sees(world, body, On(21, 1), false));
            Assert.IsTrue(ButtonThief.Sees(world, body, On(24, 1), true));
            Assert.IsFalse(ButtonThief.Sees(world, body, On(12, 1, fallen: true), false));
        }

        [Test]
        public void ItGrabsWithinOneAndAHalf()
        {
            Body body = Thief.BodyAt(At);
            Assert.IsTrue(ButtonThief.CanGrab(body, new Body(11.9f, body.Y, 1, 2)));
            Assert.IsFalse(ButtonThief.CanGrab(body, new Body(12.1f, body.Y, 1, 2)));
        }

        [Test]
        public void ItWarnsGrabsFleesAndGivesUpAfterTwelveSeconds()
        {
            var mind = new ThiefMind();
            Assert.AreEqual(ThiefPhase.Sneaks, mind.Phase);
            Assert.IsTrue(mind.Warn());
            Assert.AreEqual(ThiefPhase.Warns, mind.Phase);
            Assert.AreEqual(ThiefDoes.Nothing, mind.Passes(0.7, isLit: false));
            Assert.AreEqual(ThiefDoes.Grabs, mind.Passes(0.2, false));

            mind.Grabbed(tookSomething: true);
            Assert.AreEqual(ThiefPhase.Flees, mind.Phase);
            Assert.IsFalse(mind.Warn());
            Assert.AreEqual(ThiefDoes.Nothing, mind.Passes(11.9, isLit: true));
            Assert.IsFalse(mind.IsLuggage, "While it holds something no Light stops it.");
            Assert.AreEqual(ThiefDoes.GivesUp, mind.Passes(0.2, true));
            Assert.AreEqual(ThiefPhase.Rests, mind.Phase);

            Assert.AreEqual(ThiefDoes.Nothing, mind.Passes(9.9, false));
            Assert.IsFalse(mind.Warn());
            mind.Passes(0.2, false);
            Assert.AreEqual(ThiefPhase.Sneaks, mind.Phase);
        }

        [Test]
        public void WithNothingTakenItRunsThreeSecondsAndThenRests()
        {
            var mind = new ThiefMind();
            mind.Warn();
            mind.Passes(0.8, false);
            mind.Grabbed(false);

            Assert.AreEqual(ThiefPhase.RunsOff, mind.Phase);
            Assert.AreEqual(ThiefDoes.Nothing, mind.Passes(2.9, false));
            Assert.AreEqual(ThiefPhase.RunsOff, mind.Phase);
            mind.Passes(0.2, false);
            Assert.AreEqual(ThiefPhase.Rests, mind.Phase);
            mind.Passes(10, false);
            Assert.AreEqual(ThiefPhase.Sneaks, mind.Phase);
        }

        [Test]
        public void InLightItIsLuggageAndGetsUpHalfASecondAfter()
        {
            var mind = new ThiefMind();
            mind.Passes(0.1, true);
            Assert.IsTrue(mind.IsLuggage);
            Assert.IsFalse(mind.Warn());

            mind.Passes(0.4, false);
            Assert.IsTrue(mind.IsLuggage);
            mind.Passes(0.2, true);
            mind.Passes(0.4, false);
            Assert.IsTrue(mind.IsLuggage, "The Light was back: half a second again.");
            mind.Passes(0.2, false);
            Assert.IsFalse(mind.IsLuggage);
            Assert.IsTrue(mind.Warn());
        }

        [Test]
        public void LitDuringItsWarningTheGrabIsOff()
        {
            var mind = new ThiefMind();
            mind.Warn();
            mind.Passes(0.5, false);

            Assert.AreEqual(ThiefDoes.Nothing, mind.Passes(0.5, true));
            Assert.AreEqual(ThiefPhase.Sneaks, mind.Phase);
            Assert.AreEqual(ThiefDoes.Nothing, mind.Passes(2, false));
        }

        [Test]
        public void MadeToGiveBackItRests()
        {
            var mind = new ThiefMind();
            mind.Warn();
            mind.Passes(0.8, false);
            mind.Grabbed(true);

            mind.GaveBack();
            Assert.AreEqual(ThiefPhase.Rests, mind.Phase);
        }

        [Test]
        public void AsLuggageOnlyItsLowerPartCanBeHit()
        {
            Body whole = ButtonThief.HitBody(At, isLuggage: false), luggage = ButtonThief.HitBody(At, isLuggage: true);

            Assert.AreEqual((1.5f, 0.9f), (whole.Height, luggage.Height));
            Assert.AreEqual(whole.Y - whole.Height / 2, luggage.Y - luggage.Height / 2, 0.001f, "It stands where it stood.");
            Assert.AreEqual((whole.X, whole.Width), (luggage.X, luggage.Width));
        }

        [Test]
        public void ItRunsAwayAndNeverPastWhoItRunsFrom()
        {
            World world = Hall(20);
            Spot at = At;
            var players = new[] { On(7, 1).Body };
            Assert.AreEqual(new Spot(10, 1), MobWalking.Away(world, Thief, new Spot(10, 5), players).Next, "It falls first.");
            for (int step = 0; step < 40; step++)
            {
                MobWay way = MobWalking.Away(world, Thief, at, players);
                Assert.That(way.Next.X, Is.GreaterThanOrEqualTo(at.X));
                at = way.Next;
            }
            Assert.AreEqual(new Spot(19, 1), at);
            Assert.IsFalse(MobWalking.Away(world, Thief, at, players).Reaches, "Cornered.");
            Assert.AreEqual(at, MobWalking.Away(world, Thief, at, players).Next);
        }

        // A wall behind the Thief, stairs beyond the player and a floor over them both that leads over the wall. The
        // far end of that floor is the farthest there is, and the way to it goes past the player.
        [TestCase(false)]
        [TestCase(true)]
        public void NoStepOfItsWayIsPastThePlayer(bool mirrored)
        {
            string[] chamber =
            {
                "....................",
                "....................",
                "....................",
                "....................",
                "....################",
                "...#........#.......",
                "...#........#.......",
                "..##........#.......",
                "..##........#.......",
                "####################"
            };
            int X(int x) => mirrored ? 19 - x : x;
            World world = Drawing.Draw(mirrored
                ? Array.ConvertAll(chamber, row => new string(row.Reverse().ToArray())) : chamber);
            var players = new[] { On(X(8), 1).Body };
            var at = new Spot(X(10), 1);

            Assert.AreEqual(new Spot(X(11), 1), MobWalking.Away(world, Thief, at, players).Next, "To the wall.");
            Assert.IsFalse(MobWalking.Away(world, Thief, new Spot(X(11), 1), players).Reaches, "Cornered.");
        }

        [Test]
        public void ItRunsFromTheNearestOfThem()
        {
            World world = Hall(40);
            var players = new[] { On(14, 1).Body, On(2, 1).Body };

            Assert.AreEqual(new Spot(9, 1), MobWalking.Away(world, Thief, At, players).Next, "The nearest is to its right.");
        }
    }
}
