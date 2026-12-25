using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>His place, how he is woken, and how he goes about: docs/sandbox/boss-fights.md, sections 1, 3 and 8.</summary>
    public sealed class UnclePlaceTests
    {
        // Between the walls lie the columns 11 to 56, his bed is 11 to 24, and one stands at 20.
        private static readonly UncleGreen Green = new UncleGreen(new Area(10, 20, 48, 18), 19),
            Mirrored = new UncleGreen(new Area(10, 20, 48, 18), 19, isMirrored: true);

        private SavedWorld saved;
        private World world;
        private LooseItems loose;
        private UnclePond pond;

        [SetUp]
        public void AFlatGreen()
        {
            world = new World(70, 45);
            for (int x = 0; x < 70; x++)
                for (int y = 0; y < 20; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Silt);
            saved = new SavedWorld(Guid.NewGuid(), "Old Harbour", world);
            loose = saved.Loose;
            pond = new UnclePond(saved, Green);
        }

        /// <summary>A step on this day.</summary>
        private bool Eats(long day)
        {
            saved.Clock.Passes(Math.Max(0, day * WorldClock.DayLasts - saved.Clock.Time));
            return pond.Eats();
        }

        private static UncleForm Form(UncleShape shape, int thingsOut = 0) => new UncleForm(shape, false, thingsOut);

        // ---- His place

        [Test]
        public void TheNumbersOfHisPlaceAreTheSheets()
        {
            string text = Sheets.Read("docs/sandbox/boss-fights.md");
            StringAssert.Contains($"within {Uncle.Near} columns of his body and {Uncle.NearHigh} rows above or below it for {Uncle.GoesToBed} s", text);
            StringAssert.Contains($"soil {Uncle.SoilDeep} deep without a stone", text);
            StringAssert.Contains("throw three different things into the pond on one day", text);
            Assert.AreEqual(3, Uncle.Meals);
            StringAssert.Contains($"He needs {BossFight.AgainAfterLoss} s in bed first.", text);
        }

        [Test]
        public void ThePondHasOneBlockOfGroundRoundItAndHisGroundEndsAtTheRock()
        {
            Assert.AreEqual((new Area(10, 16, 16, 4), new Area(42, 16, 16, 4)), (Green.Pond, Mirrored.Pond));
            Assert.AreEqual(new Area(10, 12, 48, 26), Green.Ground);
        }

        [TestCase(34 + 7 + 40, 20, true)]
        [TestCase(34 + 7 + 40.1f, 20, false)]
        [TestCase(34 - 7 - 40, 20, true)]
        [TestCase(34 - 7 - 40.1f, 20, false)]
        [TestCase(34, 0, true)]
        [TestCase(34, -0.1f, false)]
        [TestCase(34, 49, true)]
        [TestCase(34, 49.1f, false)]
        public void SoNearToHisBodyIsInTheFight(float x, float y, bool isNear) =>
            Assert.AreEqual(isNear, Green.IsNear(new Body(x, y, 0.8f, 0.8f), 34, (14, 9)));

        [Test]
        public void HeGoesToBedWhenNobodyHasBeenNearForTenSeconds()
        {
            float him = 34;
            var fight = new BossFight(body => Green.IsNear(body, him, (14, 9)), Uncle.GoesToBed);
            BossPlayer ann = new BossPlayer(1, HushPlace.Standing(34, 20)), ben = new BossPlayer(2, HushPlace.Standing(85, 20));
            Assert.IsTrue(fight.Begin(new[] { ann, ben }));
            Assert.AreEqual((1, false), (fight.Players, fight.IsIn(2)));
            // He has hopped towards Ben.
            him = 40;
            Assert.AreEqual((BossNews.Joined, 2), (fight.Look(1, new[] { ann, ben }), fight.Players));
            Assert.AreEqual(BossNews.Leaving, fight.Look(2, new BossPlayer[0]));
            Assert.AreEqual(BossNews.None, fight.Look(11.9, new BossPlayer[0]));
            Assert.AreEqual(BossNews.Healed, fight.Look(12, new BossPlayer[0]));
        }

        // ---- Feeding him

        private int Throw(ItemKind kind, Spot to, int count = 1)
        {
            var bag = new Bag();
            bag.Put(1, new Stack(kind, count));
            return loose.Throw(bag, 1, bag[1].Thing, count, 1, 0, to);
        }

        private static readonly Spot InThePond = new Spot(15, 17);

        [Test]
        public void ThreeDifferentThingsOnOneDayWakeHim()
        {
            Assert.IsFalse(Eats(4));
            Throw(ItemKind.Honey, InThePond);
            Assert.IsFalse(Eats(4));
            Assert.AreEqual((1, false), (pond.EyesOpen, pond.IsFed));
            Throw(ItemKind.Stone, new Spot(24, 19));
            Assert.IsFalse(Eats(4));
            Assert.AreEqual(2, pond.EyesOpen);
            Assert.IsEmpty(loose.Ids);
            Throw(ItemKind.Jelly, new Spot(11, 17));
            Assert.IsTrue(Eats(4));
            Assert.AreEqual((0, true), (pond.EyesOpen, pond.IsFed));
            Assert.IsEmpty(loose.Ids);
            Assert.IsFalse(Eats(4), "Only once.");
        }

        [Test]
        public void ThreeAtOnceDoToo()
        {
            Throw(ItemKind.Honey, InThePond);
            Throw(ItemKind.Stone, InThePond);
            Throw(ItemKind.Jelly, InThePond);
            int fourth = Throw(ItemKind.Glowbud, InThePond);
            Assert.IsTrue(Eats(0));
            CollectionAssert.AreEqual(new[] { fourth }, loose.Ids);
        }

        [Test]
        public void WhatHeSpitsOutLiesOnTopOfWhatIsBuiltThere()
        {
            foreach (int y in new[] { 20, 21 })
                world[new Spot(25, y)] = default(Block).Placed(BlockKind.Timber, BlockShape.Full);
            int first = Throw(ItemKind.Glowbud, InThePond), same = Throw(ItemKind.Glowbud, InThePond);
            Assert.IsFalse(Eats(4));
            CollectionAssert.AreEqual(new[] { same }, loose.Ids, $"{first} is eaten.");
            Assert.AreEqual(new Spot(25, 22), loose.At(same));
        }

        [Test]
        public void ANewBrightAndHeHasForgottenIt()
        {
            Throw(ItemKind.Honey, InThePond);
            Throw(ItemKind.Stone, InThePond);
            Assert.IsFalse(Eats(4));
            Assert.IsFalse(Eats(5));
            Assert.AreEqual(0, pond.EyesOpen);
            Throw(ItemKind.Jelly, InThePond);
            Assert.IsFalse(Eats(5));
        }

        [Test]
        public void WhatHeHasHadAlreadyAndWhatIsTooMuchComesBackOntoTheGrass([Values] bool isMirrored)
        {
            UncleGreen green = isMirrored ? Mirrored : Green;
            pond = new UnclePond(saved, green);
            var inIt = new Spot(green.Bed.X + 3, green.Bed.Y);
            int five = Throw(ItemKind.Honey, inIt, 5);
            Assert.IsFalse(Eats(4));
            Assert.AreEqual((4, 1), (loose[five].Count, pond.EyesOpen));
            var grass = new Spot(isMirrored ? 42 : 25, 20);
            Assert.AreEqual(grass, loose.At(five));

            int another = Throw(ItemKind.Honey, inIt);
            Assert.IsFalse(Eats(4));
            Assert.AreEqual((1, grass, 1), (loose[another].Count, loose.At(another), pond.EyesOpen));
        }

        [TestCase(ItemKind.NineSkips)]
        [TestCase(ItemKind.Axe)]
        [TestCase(ItemKind.BouncingBoots)]
        [TestCase(ItemKind.BellBronze)]
        [TestCase(ItemKind.SoftLanding)]
        [TestCase(ItemKind.LittleUncle)]
        [TestCase(ItemKind.Boat)]
        [TestCase(ItemKind.AppleTree)]
        public void HeSpitsOutWhatNobodyShouldLose(ItemKind kind)
        {
            int thing = Throw(kind, InThePond);
            Assert.IsFalse(Eats(4));
            Assert.AreEqual((1, new Spot(25, 20), 0), (loose[thing].Count, loose.At(thing), pond.EyesOpen));
        }

        [Test]
        public void WhatFallsInByItselfOrLiesBesideItDoesNotCount()
        {
            int fell = loose.Add(new Stack(ItemKind.Honey, 1), InThePond), beside = Throw(ItemKind.Stone, new Spot(25, 19)), above = Throw(ItemKind.Jelly, new Spot(15, 20));
            Assert.IsFalse(Eats(4));
            Assert.AreEqual(0, pond.EyesOpen);
            Assert.AreEqual((InThePond, new Spot(25, 19), new Spot(15, 20)), (loose.At(fell), loose.At(beside), loose.At(above)));
        }

        [Test]
        public void OnceFedHeNeedsNoFoodUntilHeIsBeatenAndThenNotBeforeTheNextBright()
        {
            void Feed()
            {
                foreach (ItemKind kind in new[] { ItemKind.Honey, ItemKind.Stone, ItemKind.Jelly })
                    Throw(kind, InThePond);
            }
            Feed();
            Assert.IsTrue(Eats(4));
            Feed();
            Assert.IsFalse(Eats(6));
            Assert.AreEqual((3, true), (loose.Ids.Count(), pond.IsFed), "He is not hungry, and may be struck on any day.");

            Assert.IsTrue(pond.IsBeaten(), "The first time.");
            Assert.IsFalse(Eats(6));
            Assert.AreEqual((3, false), (loose.Ids.Count(), pond.IsFed));
            Assert.IsTrue(Eats(7));
            Assert.IsFalse(pond.IsBeaten());
            Assert.IsFalse(pond.IsFed);
        }

        // ---- More friends

        [Test]
        public void WhenAFriendComesHeKeepsHisShareAndNeverShrinks()
        {
            var uncle = new UncleHealth(1);
            uncle.Hurt(0, 525, false);
            uncle.Grows(2);
            Assert.AreEqual((1400, 700, true), (uncle.Full, uncle.Health, uncle.IsBelowHalf));
            uncle.Grows(1);
            Assert.AreEqual((1400, 700), (uncle.Full, uncle.Health));
            uncle.ComesOutAsThree();
            uncle.Hurt(1, 100, false);
            uncle.Grows(3);
            Assert.AreEqual((2100, 351, 200, 350), (uncle.Full, uncle.HealthOf(0), uncle.HealthOf(1), uncle.HealthOf(2)));
        }

        [Test]
        public void WhatHeHasBackGrowsAsWell()
        {
            var uncle = new UncleHealth(1);
            BossPlayer[] ann = { new BossPlayer(1, HushPlace.Standing(30, 20)) };
            var bodies = new Dictionary<int, float> { [0] = 40 };
            uncle.Hurt(0, 263, false);
            uncle.Grows(4);
            Assert.AreEqual(2099, uncle.Health);
            uncle.Passes(0.05f, UncleShape.Hill, 0, bodies, ann);
            Assert.AreEqual(UncleNews.SuckedIn, uncle.Passes(9, UncleShape.Hill, 0, bodies, ann));
            Assert.AreEqual(2099 + 106, uncle.Health);

            // And as one of three he may have as much more as before.
            uncle = new UncleHealth(1);
            uncle.Hurt(0, 263, false);
            uncle.ComesOutAsThree();
            uncle.Passes(0.05f, UncleShape.Three, 0, new Dictionary<int, float> { [0] = 30, [1] = 44, [2] = 50 }, ann);
            uncle.Hurt(0, 13, false);
            uncle.Grows(2);
            Assert.AreEqual(UncleNews.SuckedIn, uncle.Passes(9, UncleShape.Three, 0, bodies, ann));
            Assert.AreEqual(351, uncle.HealthOf(0));
        }

        [Test]
        public void WhatIsStillInHimFallsOutAtTheEnd()
        {
            var uncle = new UncleHealth(1);
            CollectionAssert.AreEqual(new[] { UncleThing.HayCart, UncleThing.Boat, UncleThing.AppleTree }, uncle.Inside);
            BossPlayer[] both = { new BossPlayer(1, HushPlace.Standing(30, 20)), new BossPlayer(2, HushPlace.Standing(31, 20)) };
            uncle.Hurt(0, 1000, false);
            foreach (int thing in new[] { 1, 2, 3 })
            {
                uncle.Passes(5, UncleShape.Hill, 0, new Dictionary<int, float> { [0] = 40 }, both);
                Assert.AreEqual(UncleNews.CameOut, uncle.Passes(2, UncleShape.Hill, 1, new Dictionary<int, float> { [0] = 40 }, both));
                CollectionAssert.AreEqual(new[] { UncleThing.HayCart, UncleThing.Boat, UncleThing.AppleTree }.Skip(thing), uncle.Inside);
            }
        }

        // ---- On his way

        [TestCase(0, 34, 60, 1, 36.5f)]
        [TestCase(0, 34, 10, 1, 31.5f)]
        [TestCase(0, 34, 35, 1, 35)]
        [TestCase(0, 34, 33.5f, 1, 33.5f)]
        [TestCase(3, 34, 60, 0.8f, 37.2f)]
        [TestCase(1, 34, 60, 0.5f, 35.5f)]
        [TestCase(0, 49, 60, 1, 50)]
        [TestCase(3, 14, 10, 1, 15)]
        public void HeHopsTowardsTheNearestAndNoFurtherThanOverThem(int thingsOut, float x, float toPlayer, float seconds, float lands) =>
            Assert.AreEqual(lands, UncleWalk.Hop(Green, thingsOut, x, toPlayer, seconds), 1e-4f);

        private void Open(int left, int right, int deep = 4)
        {
            for (int x = left; x <= right; x++)
                for (int y = 20 - deep; y < 20; y++)
                    world[new Spot(x, y)] = default;
        }

        [Test]
        public void OverANarrowHoleHeStandsAndOutOfAWideOneHeClimbsToTheNearestPlayer()
        {
            float Out(UncleForm form, int column, float toPlayer) => UncleWalk.OutOf(world, Green, column, form, toPlayer);
            Open(30, 33);
            foreach (int column in new[] { 30, 32, 33 })
            {
                Assert.AreEqual((36.5f, 27.5f), (Out(Form(UncleShape.Ball), column, 50), Out(Form(UncleShape.Ball), column, 12)), $"column {column}");
                Assert.AreEqual(32, Out(Form(UncleShape.Hill), column, 50));
                Assert.AreEqual(35.5f, Out(Form(UncleShape.Three), column, 50));
            }
            Assert.AreEqual(36.5f, Out(Form(UncleShape.Ball), 30, 32), "Somebody right over the middle.");
            Open(40, 42);
            Assert.AreEqual((41.5f, 44.5f), (Out(Form(UncleShape.Ball), 41, 50), Out(Form(UncleShape.Three), 41, 50)));
            Open(45, 46);
            Assert.AreEqual(46, Out(Form(UncleShape.Three), 45, 50));
            Assert.AreEqual(50, Out(Form(UncleShape.Hill), 55, 50), "No hole there: where he lies, as the wall lets him.");
            world[new Spot(32, 19)] = new Block(BlockKind.Silt);
            Assert.AreEqual(32.5f, Out(Form(UncleShape.Ball), 32, 50), "Its mouth is closed.");
        }

        [Test]
        public void BesideAGardenWallHeClimbsOutOnTheOtherSide()
        {
            float Ball(int column, float toPlayer) => UncleWalk.OutOf(world, Green, column, Form(UncleShape.Ball), toPlayer);
            Open(50, 53);
            Assert.AreEqual(47.5f, Ball(51, 56));
            Open(15, 18);
            Assert.AreEqual(21.5f, Ball(16, 12));
            // What is open under the wall and beyond it is no part of the hole: 3 wide, it carries him.
            Open(9, 13);
            Assert.AreEqual(13.5f, Ball(12, 50));
            // A hole from wall to wall.
            Open(11, 56);
            Assert.AreEqual(34, Ball(30, 12));
        }

        [Test]
        public void TowerAndPancakeRiseOverTheirHole()
        {
            Open(30, 40, 3);
            Assert.AreEqual(35.5f, UncleWalk.OutOf(world, Green, 30, new UncleForm(UncleShape.Pancake, false, 0, (30, 11, 30)), 50));
            Open(41, 50, 3);
            Assert.AreEqual(35.5f, UncleWalk.OutOf(world, Green, 30, new UncleForm(UncleShape.Pancake, false, 0, (30, 11, 30)), 50), "Dug wider since.");
        }

        [Test]
        public void OnHisWayHeGoesEvenly()
        {
            UncleWalk walk = UncleOrders.Walks(new BossAttack(1, (int)UncleMove.Hop, 1, 0, 34, UncleOrders.Details(true, Form(UncleShape.Hill), 0, 36.5f)), Green).Single();
            Assert.AreEqual((34f, 36.5f, 1f), (walk.FromX, walk.ToX, walk.Takes));
            Assert.AreEqual((34f, 34f, 35.25f, 36.5f, 36.5f), (walk.XAt(-1), walk.XAt(0), walk.XAt(0.5f), walk.XAt(1), walk.XAt(9)));
        }

        [Test]
        public void AnOrderSaysWhereEachOfThemClimbsOutAndWhereHeHops()
        {
            IReadOnlyList<UncleWalk> Walks(UncleMove move, UncleShape shape, int thingsOut, params float[] targets) =>
                UncleOrders.Walks(new BossAttack(1, (int)move, 1, 0, 34, UncleOrders.Details(true, Form(shape, thingsOut), 0, targets)), Green);
            (float, float, float)[] All(IReadOnlyList<UncleWalk> walks) => walks.Select(walk => (walk.FromX, walk.ToX, walk.Takes)).ToArray();

            CollectionAssert.AreEqual(new[] { (30f, 33f, Uncle.Climbs), (40f, 41f, Uncle.Climbs), (54f, 55.5f, Uncle.Climbs) },
                All(Walks(UncleMove.ClimbsOut, UncleShape.Three, 0, UncleOrders.ClimbsOut((30, 33), (40, 41), (54, 1e30f)))));
            CollectionAssert.AreEqual(new[] { (30f, 36f, Uncle.Climbs) }, All(Walks(UncleMove.ClimbsOut, UncleShape.Ball, 1, UncleOrders.ClimbsOut((30, 36)))));
            CollectionAssert.AreEqual(new[] { (34f, 38f, 1f) }, All(Walks(UncleMove.Hop, UncleShape.Hill, 3, 38)));

            Assert.IsNull(Walks(UncleMove.ClimbsOut, UncleShape.Three, 0, 30, 33));
            Assert.IsNull(Walks(UncleMove.ClimbsOut, UncleShape.Ball, 0, 30));
            Assert.IsNull(Walks(UncleMove.Hop, UncleShape.Ball, 0, 30));
            Assert.IsNull(Walks(UncleMove.Hop, UncleShape.Hill, 0));
            Assert.IsNull(Walks(UncleMove.Flop, UncleShape.Hill, 0, 30));
            Assert.IsNull(UncleOrders.Walks(new BossAttack(1, (int)UncleMove.Hop, 1, 0, 34, new float[] { 1, 0, 0 }), Green));
            Assert.IsNull(UncleOrders.Strike(new BossAttack(1, (int)UncleMove.Hop, 1, 0, 34, UncleOrders.Details(true, Form(UncleShape.Hill), 0, 38)), world, Green));
            // As far as the wall lets him, whatever is said.
            UncleWalk wild = UncleOrders.Walks(new BossAttack(1, (int)UncleMove.Hop, 1, 0, 1e30f, UncleOrders.Details(true, Form(UncleShape.Hill), 0, 1e30f)), Green).Single();
            Assert.AreEqual((50f, 50f, 50f, 50f, 50f), (wild.FromX, wild.ToX, wild.XAt(-1), wild.XAt(0), wild.XAt(1)));
        }
    }
}
