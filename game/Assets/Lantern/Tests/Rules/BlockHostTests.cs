using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class BlockHostTests
    {
        private const int Wick = 1, Reed = 2;
        private static readonly Body[] Nobody = new Body[0];
        // On a floor whose top is at 10.
        private static readonly Body Player = new Body(10.5f, 10.4f, 0.8f, 0.8f);
        private static readonly Spot Ground = new Spot(12, 9), Free = new Spot(12, 10);

        private World world;
        private BlockHost host;

        [SetUp]
        public void MakeAFloorWithAWallBehindIt()
        {
            world = new World(20, 20);
            for (int x = 0; x < 20; x++)
                world[new Spot(x, 9)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            host = new BlockHost(world);
        }

        [Test]
        public void AYesToADigChangesTheWorldAndSaysWhatCameOut()
        {
            BlockAnswer answer = host.Decide(Wick, Dig(7), Player, Nobody);

            Assert.AreEqual(Refusal.None, answer.Refusal);
            Assert.AreEqual(7, answer.Number);
            Assert.AreEqual(Ground, answer.Spot);
            Assert.AreEqual(BlockKind.Stone, answer.CameOut);
            Assert.AreEqual(new Block(BlockKind.None, wall: WallKind.Stone), world[Ground]);
            Assert.AreEqual(world[Ground], answer.Truth);
        }

        [Test]
        public void TheAnswerSaysThatAPlatformCameOut()
        {
            world[Ground] = default(Block).Placed(BlockKind.Timber, BlockShape.Platform);
            BlockAnswer placed = host.Decide(Wick, Place(6, BlockKind.Timber, BlockShape.Half), Player, Nobody);
            Assert.AreEqual((Refusal.None, BlockKind.None, BlockShape.Full), (placed.Refusal, placed.CameOut, placed.CameOutShape));

            BlockAnswer answer = host.Decide(Wick, BlockRequest.Dig(7, Ground, Player.X, Player.Y, 1, world[Ground]), Player, Nobody);
            Assert.AreEqual((BlockKind.Timber, BlockShape.Platform), (answer.CameOut, answer.CameOutShape));
        }

        [Test]
        public void AYesToAPlacingPutsThePlayersOwnBlockThere()
        {
            BlockAnswer answer = host.Decide(Wick, Place(7, BlockKind.Timber, BlockShape.Half), Player, Nobody);

            Assert.AreEqual(Refusal.None, answer.Refusal);
            Assert.AreEqual(BlockKind.None, answer.CameOut);
            Assert.AreEqual(default(Block).Placed(BlockKind.Timber, BlockShape.Half), world[Free]);
            Assert.AreEqual(world[Free], answer.Truth);
        }

        [Test]
        public void ANoSaysWhatIsTrulyThereAndChangesNothing()
        {
            world[Ground] = new Block(BlockKind.HardStone).Turned(Sickness.Hush);
            int version = world.VersionOf(Chunk.Of(Ground));

            BlockAnswer dig = host.Decide(Wick, Dig(1, BlockKind.HardStone), Player, Nobody);
            BlockAnswer place = host.Decide(Wick, Place(2, BlockKind.Frame), Player, Nobody);

            Assert.AreEqual(Refusal.PickTooWeak, dig.Refusal);
            Assert.AreEqual(new Block(BlockKind.HardStone).Turned(Sickness.Hush), dig.Truth);
            Assert.AreEqual(BlockKind.None, dig.CameOut);
            Assert.AreEqual(Refusal.CannotBePlaced, place.Refusal);
            Assert.AreEqual(default(Block), place.Truth);
            Assert.AreEqual(version, world.VersionOf(Chunk.Of(Ground)));
        }

        [Test]
        public void ARequestForASpotOutsideTheWorldIsAnsweredNotThrown()
        {
            var atTheEdge = new Body(1f, 10.4f, 0.8f, 0.8f);
            BlockAnswer answer = host.Decide(Wick,
                BlockRequest.Dig(1, new Spot(-1, 10), atTheEdge.X, atTheEdge.Y, 1, new Block(BlockKind.Frame)), atTheEdge, Nobody);

            Assert.AreEqual(Refusal.Protected, answer.Refusal);
            Assert.AreEqual(BlockKind.Frame, answer.Truth.Kind);
        }

        [Test]
        public void TheHostKeepsItsProtectedSpots()
        {
            host = new BlockHost(world, spot => spot == Ground || spot == Free);

            Assert.AreEqual(Refusal.Protected, host.Decide(Wick, Dig(1), Player, Nobody).Refusal);
            Assert.AreEqual(Refusal.Protected, host.Decide(Wick, Place(2), Player, Nobody).Refusal);
        }

        [Test]
        public void OfTwoWhoDigTheSameBlockExactlyOneGetsIt()
        {
            BlockAnswer first = host.Decide(Reed, Dig(1), Player, Nobody), second = host.Decide(Wick, Dig(1), Player, Nobody);

            Assert.AreEqual(BlockKind.Stone, first.CameOut);
            Assert.AreEqual(BlockKind.None, second.CameOut);
            Assert.AreEqual(Refusal.NothingThere, second.Refusal);
            Assert.AreEqual(world[Ground], second.Truth);
        }

        [Test]
        public void ARepeatedDigTakesNothingASecondTime()
        {
            host.Decide(Wick, Dig(1), Player, Nobody);
            // Somebody fills the hole with the very same kind of Block.
            world[Ground] = new Block(BlockKind.Stone, wall: WallKind.Stone);

            BlockAnswer again = host.Decide(Wick, Dig(1), Player, Nobody);

            Assert.AreEqual(Refusal.AlreadyAnswered, again.Refusal);
            Assert.AreEqual(BlockKind.None, again.CameOut);
            Assert.AreEqual(BlockKind.Stone, world[Ground].Kind);
            Assert.AreEqual(world[Ground], again.Truth);
        }

        [Test]
        public void ARepeatedPlacingPutsNothingASecondTime()
        {
            host.Decide(Wick, Place(1), Player, Nobody);
            world[Free] = default;

            Assert.AreEqual(Refusal.AlreadyAnswered, host.Decide(Wick, Place(1), Player, Nobody).Refusal);
            Assert.AreEqual(default(Block), world[Free]);
        }

        [Test]
        public void ARequestOvertakenByALaterOneChangesNothing()
        {
            host.Decide(Wick, Place(5), Player, Nobody);

            Assert.AreEqual(Refusal.AlreadyAnswered, host.Decide(Wick, Dig(4), Player, Nobody).Refusal);
            Assert.AreEqual(BlockKind.Stone, world[Ground].Kind);
        }

        [Test]
        public void ALateDigDoesNotTakeAnotherBlockThanThePlayerSaw()
        {
            world[Ground] = world[Ground].Placed(BlockKind.Timber);

            BlockAnswer answer = host.Decide(Wick, Dig(1), Player, Nobody);

            Assert.AreEqual(Refusal.Changed, answer.Refusal);
            Assert.AreEqual(world[Ground], answer.Truth);
            Assert.AreEqual(BlockKind.Timber, world[Ground].Kind);
        }

        [Test]
        public void AnyDifferenceAPlayerCouldSeeMakesItAnotherBlock()
        {
            Block saw = world[Ground];
            int number = 0;
            foreach (Block now in new[]
            {
                new Block(BlockKind.Timber, saw.Shape, saw.Wall), saw.Shaped(BlockShape.Half), saw.Placed(saw.Kind, saw.Shape)
            })
            {
                world[Ground] = now;
                Assert.AreEqual(Refusal.Changed, host.Decide(Wick, Dig(++number), Player, Nobody).Refusal, now.ToString());
                Assert.AreEqual(now, world[Ground]);
            }
        }

        [Test]
        public void ABlockThatFellSickMeanwhileIsStillTheSameBlock()
        {
            world[Ground] = world[Ground].Turned(Sickness.Crumble).Switched(true);

            Assert.AreEqual(BlockKind.Stone, host.Decide(Wick, Dig(1), Player, Nobody).CameOut);
        }

        [Test]
        public void WhoLeavesAndComesBackIsCountedFromTheStart()
        {
            host.Decide(Wick, Place(50), Player, Nobody);

            host.Forget(Wick);

            Assert.AreEqual(Refusal.None, host.Decide(Wick, Dig(1), Player, Nobody).Refusal);
        }

        [Test]
        public void WhoLeavesTakesNobodyElsesCountAlong()
        {
            host.Decide(Wick, Dig(1), Player, Nobody);
            world[Ground] = new Block(BlockKind.Stone, wall: WallKind.Stone);

            host.Forget(Reed);

            Assert.AreEqual(Refusal.AlreadyAnswered, host.Decide(Wick, Dig(1), Player, Nobody).Refusal);
        }

        [Test]
        public void AnOvertakenRequestDoesNotOpenTheWayForARepeatedOne()
        {
            host.Decide(Wick, Dig(5), Player, Nobody);
            world[Ground] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            host.Decide(Wick, Place(4), Player, Nobody);

            Assert.AreEqual(Refusal.AlreadyAnswered, host.Decide(Wick, Dig(5), Player, Nobody).Refusal);
            Assert.AreEqual(BlockKind.Stone, world[Ground].Kind);
        }

        [Test]
        public void APlayerWhoRanAheadReachesFromWhereTheySayTheyAre()
        {
            // 4.5 from where they are, and 7 from where the Host still sees them.
            var ahead = new Spot(17, 10);
            world[ahead] = new Block(BlockKind.Stone);

            Assert.AreEqual(Refusal.None,
                host.Decide(Wick, BlockRequest.Dig(1, ahead, 13f, 10.4f, 1, world[ahead]), Player, Nobody).Refusal);
        }

        [TestCase(2.9f, Refusal.None)]
        [TestCase(3.1f, Refusal.TooFar)]
        public void TheHostBelievesAPlaceUpToThreeBlocksAway(float away, Refusal expected)
        {
            Assert.AreEqual(expected,
                host.Decide(Wick, BlockRequest.Dig(1, Ground, Player.X + away, Player.Y, 1, world[Ground]), Player, Nobody).Refusal);
        }

        [TestCase(0.8f, 1.6f, Refusal.SomebodyThere, TestName = "SomebodyTallAtTheirOwnPlaceStopsTheirPlacing")]
        [TestCase(1.6f, 0.8f, Refusal.None, TestName = "SomebodyWideIsNotTakenForTall")]
        public void ThePlayerKeepsTheirSizeWhereTheySayTheyAre(float width, float height, Refusal expected)
        {
            // Their middle is at 11.7: only a tall one reaches down into the Spot whose top is 11.
            BlockRequest under = BlockRequest.Place(1, new Spot(10, 10), 10.5f, 11.7f, BlockKind.Stone, BlockShape.Full);

            Assert.AreEqual(expected, host.Decide(Wick, under, new Body(10.5f, 11.7f, width, height), Nobody).Refusal);
        }

        [Test]
        public void APlayerIsWhereTheySayIfThatIsNearWhereTheHostSeesThem()
        {
            // They jumped and put a Block under their feet. The Host still sees them on the floor, in that very Spot.
            var under = new Spot(10, 10);
            BlockRequest jumped = BlockRequest.Place(1, under, 10.5f, 11.6f, BlockKind.Stone, BlockShape.Full);

            Assert.AreEqual(Refusal.None, host.Decide(Wick, jumped, Player, Nobody).Refusal);
        }

        [TestCase(14.4f, Refusal.TooFar, TestName = "NobodyReachesFurtherByNamingAFarPlace")]
        [TestCase(float.NaN, Refusal.TooFar, TestName = "NobodyReachesFurtherByNamingNoPlaceAtAll")]
        public void NobodyReachesFurther(float fromX, Refusal expected)
        {
            var far = new Spot(15, 9);

            Assert.AreEqual(expected,
                host.Decide(Wick, BlockRequest.Dig(1, far, fromX, 10.4f, 1, world[far]), Player, Nobody).Refusal);
        }

        [Test]
        public void NotSayingWhoIsNearIsAnErrorForADigAndAPlacingAndCountsForNothing()
        {
            Assert.Throws<ArgumentNullException>(() => host.Decide(Wick, Dig(1), Player, null));
            Assert.Throws<ArgumentNullException>(() => host.Decide(Wick, Place(1), Player, null));

            Assert.AreEqual(Refusal.None, host.Decide(Wick, Dig(1), Player, Nobody).Refusal);
        }

        [Test]
        public void APipeMouthIsShutWithABlockAndThereAgainWhenItIsDugOut()
        {
            var wall = new Spot(13, 10);
            world[wall] = new Block(BlockKind.Stone);
            var objects = new WorldObjects(world);
            objects.Put(new WorldObject(ObjectKind.PipeMouth, Free));
            var loose = new LooseItems();
            host = new BlockHost(world, objects, loose);

            Assert.AreEqual(Refusal.None, host.Decide(Wick, Place(1), Player, Nobody).Refusal);
            var mouth = new PipeMouth(Free, looksRight: false);
            Assert.IsTrue(PipeMouths.IsShut(world, mouth));
            Assert.AreEqual(Refusal.Protected, host.Decide(Wick, BlockRequest.Dig(2, wall, Player.X, Player.Y, 1, world[wall]), Player, Nobody).Refusal);

            Assert.AreEqual(Refusal.None, host.Decide(Wick, BlockRequest.Dig(3, Free, Player.X, Player.Y, 1, world[Free]), Player, Nobody).Refusal);
            Assert.IsFalse(PipeMouths.IsShut(world, mouth));
            Assert.AreEqual(ObjectKind.PipeMouth, objects[Free].Kind);
            Assert.AreEqual(new Stack(ItemKind.Stone, 1), loose[loose.Ids.Single()], "only the Block");
        }

        [Test]
        public void NoBlockGoesInFrontOfADownpipeThatLeansOutNorIntoItsMouth()
        {
            world[new Spot(13, 10)] = new Block(BlockKind.Stone);
            var objects = new WorldObjects(world);
            objects.Put(new WorldObject(ObjectKind.PipeMouth, Free));
            host = new BlockHost(world, objects, new LooseItems());
            var mouth = new PipeMouth(Free, looksRight: false);
            Body[] leaning = { PipeMouths.LeaningOut(mouth) };
            int number = 0;
            Refusal Put(Spot spot, BlockKind kind, BlockShape shape, Body[] others) =>
                host.Decide(Wick, BlockRequest.Place(++number, spot, Player.X, Player.Y, kind, shape), Player, others).Refusal;

            foreach (Spot spot in new[] { mouth.At, mouth.Front })
            {
                Assert.AreEqual(Refusal.SomebodyThere, Put(spot, BlockKind.Stone, BlockShape.Full, leaning), spot.ToString());
                Assert.AreEqual(Refusal.None, Put(spot, BlockKind.Timber, BlockShape.Platform, leaning), $"a Platform at {spot}");
                world[spot] = default;
                Assert.AreEqual(Refusal.None, Put(spot, BlockKind.Stone, BlockShape.Full, Nobody), $"{spot}, when it is in the pipe");
                world[spot] = default;
                Assert.AreEqual(Refusal.None, Put(spot, BlockKind.Timber, BlockShape.Platform, Nobody), $"a Platform at {spot}, when it is in the pipe");
                world[spot] = default;
            }
        }

        [Test]
        public void SomebodyElseInTheSpotStopsAPlacing()
        {
            var there = new Body(12.5f, 10.4f, 0.8f, 0.8f);

            Assert.AreEqual(Refusal.SomebodyThere, host.Decide(Wick, Place(1), Player, new[] { there }).Refusal);
        }

        [Test]
        public void TheNumbersOfRefusalsNeverChange()
        {
            Assert.AreEqual(
                new[] { "None=0", "TooFar=1", "Protected=2", "NothingThere=3", "PickTooWeak=4", "Taken=5", "NothingToHoldOn=6",
                    "SomebodyThere=7", "CannotBePlaced=8", "Changed=9", "AlreadyAnswered=10",
                    "NotEmpty=11", "NotInTheBag=12", "TooFast=13", "NotYet=14", "NoRoom=15", "HoldsNoThread=16",
                    "CannotBeUsedUp=17", "NotNeeded=18", "TakenAlready=19", "HasEnough=20", "WallThere=21", "NoLight=22",
                    "ShopShut=23", "TooFewCoins=24", "SoldOut=25", "NotForSale=26", "StallProtected=27", "TooFewTickets=28" },
                Enum.GetValues(typeof(Refusal)).Cast<Refusal>().Select(value => $"{value}={(int)value}").ToArray());
        }

        private static BlockRequest Dig(int number, BlockKind seen = BlockKind.Stone) =>
            BlockRequest.Dig(number, Ground, Player.X, Player.Y, 1, new Block(seen, wall: WallKind.Stone));

        private static BlockRequest Place(int number, BlockKind kind = BlockKind.Stone, BlockShape shape = BlockShape.Full) =>
            BlockRequest.Place(number, Free, Player.X, Player.Y, kind, shape);
    }
}
