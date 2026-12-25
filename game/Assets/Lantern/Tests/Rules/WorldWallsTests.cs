using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Back walls over the line: docs/sandbox/ticket-back-walls.md, slice 2C-3 (#89).
    public sealed partial class WorldMessagesTests
    {
        private static readonly Spot WallAt = new Spot(162, Ground), High = new Spot(162, Ground + 2);

        private void PutWall(Spot spot, WallKind wall) => truth[spot] = truth[spot].Walled(wall);

        private static WallKind WallOn(Pc pc, Spot spot) => pc.Guest.World[spot].Wall;

        [Test]
        public void ABackWallIsThereAtOnceAndLeavesTheBagWhenTheHostHasSaidYes()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 2))), wick = Joined(2, 163.5f);

            Assert.AreEqual(Refusal.None, reed.Guest.PlaceWall(WallAt, WallKind.BuiltBrick, reed.Body));
            Assert.AreEqual((WallKind.BuiltBrick, WallKind.None), (WallOn(reed, WallAt), truth[WallAt].Wall));
            Assert.AreEqual((2, 0), (reed.Character.Bag.CountOf(ItemKind.Brick), reed.Character.Bag.CountOf(ItemKind.BrickWall)));
            Play(0.14);
            Assert.AreEqual((WallKind.BuiltBrick, 1, 3), (truth[WallAt].Wall, HostsBag(reed).CountOf(ItemKind.Brick), HostsBag(reed).CountOf(ItemKind.BrickWall)));
            Play(0.3);
            Assert.AreEqual(WallKind.BuiltBrick, WallOn(wick, WallAt));
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void ABackWallIsGoneAtOnceAndLiesThereForEverybody()
        {
            PutWall(WallAt, WallKind.BuiltGlass);
            Pc reed = Joined(1), wick = Joined(2, 163.5f);

            Assert.AreEqual(Refusal.None, reed.Guest.BreakWall(WallAt, reed.Body));
            Assert.AreEqual((WallKind.None, WallKind.BuiltGlass), (WallOn(reed, WallAt), truth[WallAt].Wall));
            Play(1);

            Assert.AreEqual(WallKind.None, truth[WallAt].Wall);
            Assert.AreEqual((ItemKind.GlassWall, 1, WallAt), (loose[loose.Ids.Single()].Kind, loose[loose.Ids.Single()].Count, loose.At(loose.Ids.Single())));
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void AHookThatHungOnItFallsForEverybody()
        {
            PutWall(High, WallKind.Stone);
            objects.Put(new WorldObject(ItemKind.Hook, High));
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            Assert.IsNotNull(wick.Guest.Objects[High]);

            Assert.AreEqual(Refusal.None, reed.Guest.BreakWall(High, reed.Body));
            Play(1);

            Assert.IsNull(objects[High]);
            Assert.AreEqual(ItemKind.Hook, loose[loose.Ids.Single()].Kind);
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void ALineThatIsSlowNeverPromisesMoreWallsThanTheBagHolds([Values] bool fromABlock)
        {
            Pc reed = Joined(1, character: With(new Stack(fromABlock ? ItemKind.Brick : ItemKind.BrickWall, 1)));
            int may = fromABlock ? 4 : 1;
            for (int x = 157; x < 157 + may; x++)
                Assert.AreEqual(Refusal.None, reed.Guest.PlaceWall(new Spot(x, Ground), WallKind.BuiltBrick, reed.Body));
            int sent = reed.ToHost.Sent.Count;
            Assert.AreEqual(Refusal.NotInTheBag, reed.Guest.PlaceWall(WallAt, WallKind.BuiltBrick, reed.Body));
            if (fromABlock)
                Assert.AreEqual(Refusal.NotInTheBag, reed.Guest.Place(10, new Spot(158, Ground), BlockShape.Full, reed.Body, Nobody), "The Block is in the walls.");
            Assert.AreEqual((sent, WallKind.None), (reed.ToHost.Sent.Count, WallOn(reed, WallAt)));
            Play(1);
            Assert.AreEqual((0, 0), (HostsBag(reed).CountOf(ItemKind.Brick), HostsBag(reed).CountOf(ItemKind.BrickWall)));
            AssertTheSame(reed);
        }

        [Test]
        public void ABlockOnItsWayIsNoWallAnyMore()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 1)));
            Assert.AreEqual(Refusal.None, reed.Guest.Place(10, new Spot(158, Ground), BlockShape.Full, reed.Body, Nobody));
            Assert.AreEqual(Refusal.NotInTheBag, reed.Guest.PlaceWall(WallAt, WallKind.BuiltBrick, reed.Body));
            Play(1);
            AssertTheSame(reed);
        }

        [Test]
        public void ABlockLeavesThePlaceThatItWasTakenFrom()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 1), new Stack(ItemKind.Brick, 1)));
            HostsBag(reed).Mark(10, ItemKind.Brick, true);
            reed.Character.Bag.Mark(10, ItemKind.Brick, true);
            Assert.AreEqual(Refusal.None, reed.Guest.Place(11, new Spot(158, Ground), BlockShape.Full, reed.Body, Nobody));
            Assert.AreEqual(Refusal.NotInTheBag, reed.Guest.PlaceWall(WallAt, WallKind.BuiltBrick, reed.Body), "Only the favourite is left.");
            Play(1);
            Assert.AreEqual((1, ItemKind.Brick, true), (HostsBag(reed).CountOf(ItemKind.Brick), HostsBag(reed)[11].Kind, HostsBag(reed).IsFavourite(11)),
                "The favourite has moved up into the empty place, as Bag.Use does, and is still one.");
            AssertTheSame(reed);
        }

        [Test]
        public void EveryStackCountsOnceFromWhicheverPlaceTheyBuild()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 1), new Stack(ItemKind.Brick, 1), new Stack(ItemKind.Brick, 1)));
            for (int i = 0; i < 3; i++)
                Assert.AreEqual(Refusal.None, reed.Guest.Place(10 + i, new Spot(157 + i, Ground), BlockShape.Full, reed.Body, Nobody), $"stack {i}");
            Assert.AreEqual(Refusal.NotInTheBag, reed.Guest.Place(10, WallAt, BlockShape.Full, reed.Body, Nobody));
            Assert.AreEqual(Refusal.NotInTheBag, reed.Guest.PlaceWall(WallAt, WallKind.BuiltBrick, reed.Body));
            Play(1);
            AssertTheSame(reed);
        }

        [Test]
        public void TheHostLooksIntoItsOwnBagBeforeAWallGoesUp()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.BrickWall, 1)));
            Assert.AreEqual(Refusal.None, reed.Guest.PlaceWall(WallAt, WallKind.BuiltBrick, reed.Body));
            Assert.IsTrue(HostsBag(reed).Mark(10, ItemKind.BrickWall, true), "It is a favourite before the request is there.");
            Play(1);
            Assert.AreEqual((WallKind.None, WallKind.None, 1), (truth[WallAt].Wall, WallOn(reed, WallAt), HostsBag(reed).CountOf(ItemKind.BrickWall)));
            AssertTheSame(reed);
        }

        [Test]
        public void OfTwoWhoBuildTheSameWallOnePaysAndOfTwoWhoTakeItDownOneGetsIt()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.BrickWall, 5))), wick = Joined(2, 163.5f, With(new Stack(ItemKind.GlassWall, 5)));
            Assert.AreEqual(Refusal.None, reed.Guest.PlaceWall(WallAt, WallKind.BuiltBrick, reed.Body));
            Assert.AreEqual(Refusal.None, wick.Guest.PlaceWall(WallAt, WallKind.BuiltGlass, wick.Body));
            Play(1);
            Assert.AreEqual(9, HostsBag(reed).CountOf(ItemKind.BrickWall) + HostsBag(wick).CountOf(ItemKind.GlassWall));
            Assert.AreEqual(truth[WallAt].Wall == WallKind.BuiltBrick ? 4 : 5, HostsBag(reed).CountOf(ItemKind.BrickWall));
            AssertTheSame(reed);
            AssertTheSame(wick);

            Assert.AreEqual(Refusal.None, reed.Guest.BreakWall(WallAt, reed.Body));
            Assert.AreEqual(Refusal.None, wick.Guest.BreakWall(WallAt, wick.Body));
            Play(1);
            Assert.AreEqual((WallKind.None, 1), (truth[WallAt].Wall, loose.Ids.Sum(id => loose[id].Count)));
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void AWallThatIsAnotherByNowStays()
        {
            PutWall(WallAt, WallKind.BuiltGlass);
            Pc reed = Joined(1);
            PutWall(WallAt, WallKind.BuiltBrick);
            host.Changed(WallAt);
            Assert.AreEqual(Refusal.None, reed.Guest.BreakWall(WallAt, reed.Body), "The news is on its way.");
            Play(1);
            Assert.AreEqual((WallKind.BuiltBrick, WallKind.BuiltBrick), (truth[WallAt].Wall, WallOn(reed, WallAt)));
            Assert.IsEmpty(loose.Ids);
        }

        [Test]
        public void WhereTheGroundHasNotArrivedNothingIsAsked()
        {
            PutWall(High, WallKind.Stone);
            Pc reed = Connect(1, character: With(new Stack(ItemKind.BrickWall, 5)));
            reed.Guest.Join();
            // Without a Tick of the Host no Chunk is sent, only the Welcome.
            reed.ToHost.Deliver(1);
            reed.ToGuest.Deliver(2);
            Assert.IsTrue(reed.Guest.IsIn);
            int sent = reed.ToHost.Sent.Count;
            Assert.AreEqual((Refusal.Protected, Refusal.Protected),
                (reed.Guest.PlaceWall(WallAt, WallKind.BuiltBrick, reed.Body), reed.Guest.BreakWall(High, reed.Body)));
            Assert.AreEqual((sent, WallKind.None), (reed.ToHost.Sent.Count, WallOn(reed, WallAt)));
        }

        [Test]
        public void AGhostNeitherBuildsNorTakesDown()
        {
            PutWall(High, WallKind.BuiltGlass);
            Pc reed = Joined(1, character: With(new Stack(ItemKind.BrickWall, 5)));
            Joined(2, 162.5f);
            host.Hurt(1, 100, HurtFrom.Boss);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            reed.Guest.PlaceWall(WallAt, WallKind.BuiltBrick, reed.Body);
            reed.Guest.BreakWall(High, reed.Body);
            Play(1);
            Assert.AreEqual((WallKind.None, WallKind.BuiltGlass, 5), (truth[WallAt].Wall, truth[High].Wall, HostsBag(reed).CountOf(ItemKind.BrickWall)));
            Assert.IsEmpty(loose.Ids);
            AssertTheSame(reed);
        }

        [Test]
        public void ABossKeepsTheWallsOfHisPlace()
        {
            PutWall(new Spot(155, Ground), WallKind.BuiltGlass);
            Pc reed = Joined(1, 156.5f, With(new Stack(ItemKind.BrickWall, 5)));
            host.SetBoss(Sleeping);
            host.BossKeeps(Uncle.Number, new Area(153, Ground, 3, 3));
            Assert.AreEqual(Refusal.None, reed.Guest.BreakWall(new Spot(155, Ground), reed.Body), "Their PC does not know of his place.");
            Assert.AreEqual(Refusal.None, reed.Guest.PlaceWall(new Spot(154, Ground), WallKind.BuiltBrick, reed.Body));
            Assert.AreEqual(Refusal.None, reed.Guest.PlaceWall(new Spot(157, Ground), WallKind.BuiltBrick, reed.Body));
            Play(1);
            Assert.AreEqual((WallKind.BuiltGlass, WallKind.None, WallKind.BuiltBrick, 4),
                (truth[new Spot(155, Ground)].Wall, truth[new Spot(154, Ground)].Wall, truth[new Spot(157, Ground)].Wall, HostsBag(reed).CountOf(ItemKind.BrickWall)));
            AssertTheSame(reed);
        }

        [Test]
        public void WhatThisPCKeepsForItselfIsNotAsked()
        {
            PutWall(High, WallKind.Stone);
            objects.Put(new WorldObject(ObjectKind.Hook, High));
            Pc reed = Joined(1, character: With(new Stack(ItemKind.BrickWall, 5))), wick = JoinedHere(2, 163.5f, With(new Stack(ItemKind.BrickWall, 5)));
            foreach (Pc pc in new[] { reed, wick })
            {
                Assert.AreEqual(Refusal.Protected, pc.Guest.BreakWall(High, pc.Body));
                Assert.AreEqual(Refusal.NothingThere, pc.Guest.BreakWall(WallAt, pc.Body));
                Assert.AreEqual(Refusal.WallThere, pc.Guest.PlaceWall(High, WallKind.BuiltBrick, pc.Body));
                Assert.AreEqual(Refusal.NotInTheBag, pc.Guest.PlaceWall(WallAt, WallKind.BuiltGlass, pc.Body));
                Assert.AreEqual(Refusal.CannotBePlaced, pc.Guest.PlaceWall(WallAt, WallKind.Stone, pc.Body));
            }
            Assert.IsEmpty(loose.Ids);
        }

        [Test]
        public void TheHostsOwnPlayerBuildsAndTakesDownTheTrueWalls()
        {
            Pc reed = Joined(1), wick = JoinedHere(2, 163.5f, With(new Stack(ItemKind.BrickWall, 2)));
            Assert.AreEqual(Refusal.None, wick.Guest.PlaceWall(WallAt, WallKind.BuiltBrick, wick.Body));
            Assert.AreEqual((WallKind.BuiltBrick, 1), (truth[WallAt].Wall, HostsBag(wick).CountOf(ItemKind.BrickWall)));
            Play(1);
            AssertTheSame(reed);
            Assert.AreEqual(Refusal.None, wick.Guest.PlaceWall(new Spot(161, Ground), WallKind.BuiltBrick, wick.Body), "Nothing is on its way any more.");
            Assert.AreEqual(Refusal.None, wick.Guest.BreakWall(WallAt, wick.Body));
            Assert.AreEqual(WallKind.None, truth[WallAt].Wall);
            Play(1);
            AssertTheSame(reed);
        }

        // ---- How fast

        // Five columns of four, all of them in reach.
        private static IEnumerable<Spot> ManyWalls => from x in Enumerable.Range(158, 5) from y in Enumerable.Range(Ground, 4) select new Spot(x, y);

        private int TakesDown(Pc wick)
        {
            foreach (Spot spot in ManyWalls)
                PutWall(spot, WallKind.Stone);
            foreach (Spot spot in ManyWalls)
                Assert.AreEqual(Refusal.None, wick.Guest.BreakWall(spot, wick.Body), "The Host says no, not this PC.");
            return ManyWalls.Count(spot => truth[spot].Wall == WallKind.None);
        }

        private int Digs(Pc wick)
        {
            Spot[] ground = (from x in Enumerable.Range(157, 7) from y in Enumerable.Range(Ground - 3, 3) select new Spot(x, y)).ToArray();
            foreach (Spot spot in ground)
                truth[spot] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            foreach (Spot spot in ground)
                wick.Guest.Dig(spot, wick.Body);
            return ground.Count(spot => truth[spot].Kind == BlockKind.None);
        }

        [Test]
        public void NobodyTakesDownMoreThanTheirHammerCanAndTheBetterOneTakesTwiceAsMany()
        {
            Pc wick = JoinedHere(1, 160.5f, With(new Stack(ItemKind.SnipperHammer, 1)));
            // A second and a half are saved up. Two in a swing, three swings a second.
            Assert.That(TakesDown(wick), Is.InRange(8, 9));
            Play(0.5);
            Assert.That(TakesDown(wick), Is.InRange(2, 4));

            Assert.AreEqual(Refusal.None, wick.Guest.Wear(10, wick.Body));
            Play(3);
            Assert.That(TakesDown(wick), Is.InRange(17, 18));
        }

        [Test]
        public void PickAndHammerShareTheSamePairOfHands()
        {
            Pc wick = JoinedHere(1, 160.5f, With());
            Play(3);
            int fresh = Digs(wick);
            Play(3);
            TakesDown(wick);
            Assert.Less(Digs(wick), fresh);
            Play(3);
            Digs(wick);
            Assert.Less(TakesDown(wick), 8);
        }

        // ---- All together

        [Test]
        public void WhoBuildsBeforeAndBehindAtTheSameTimeAgreesInTheEndAndNothingIsLostAtAnyMoment([Range(1, 4)] int seed)
        {
            var random = new Random(seed);
            SavedCharacter Rich() => With(new Stack(ItemKind.Brick, 40), new Stack(ItemKind.Hook, 5));
            var all = new List<Pc> { JoinedHere(3, 162.5f, Rich()), Joined(1, 160.5f, Rich(), seed), Joined(2, 161.5f, Rich(), seed) };
            Spot[] near = (from x in Enumerable.Range(150, 24) from y in Enumerable.Range(Ground - 8, 20) select new Spot(x, y)).ToArray();
            (int Quarters, int Hooks) atFirst = Count();
            // Also in the middle of each step, when the Host tells it: then a save would find it so.
            foreach (Pc pc in all.Skip(1))
                pc.WhileTold = _ => Assert.AreEqual(atFirst, Count());
            int up = 0, down = 0;
            for (int tick = 0; tick < 900; tick++)
            {
                if (tick == 450)
                    Joined(4, 163.5f, new SavedCharacter(Guid.NewGuid(), "Late", new Bag()), seed);
                PlayATick();
                foreach (Pc pc in all)
                {
                    var spot = new Spot((int)pc.Body.X + random.Next(-4, 5), Ground + random.Next(-2, 4));
                    int brick = Enumerable.Range(1, Bag.Places - 1).FirstOrDefault(place => pc.Character.Bag[place].Kind == ItemKind.Brick);
                    int hook = Enumerable.Range(1, Bag.Places - 1).FirstOrDefault(place => pc.Character.Bag[place].Kind == ItemKind.Hook);
                    switch (random.Next(40))
                    {
                        case 0: pc.Guest.Dig(spot, pc.Body); break;
                        case 1: pc.Guest.Place(brick, spot, BlockShape.Full, pc.Body, Nobody); break;
                        case 2: pc.Guest.PutObject(hook, spot, pc.Body, Nobody); break;
                        case 3: case 4: case 5: case 6: up += pc.Guest.PlaceWall(spot, WallKind.BuiltBrick, pc.Body) == Refusal.None ? 1 : 0; break;
                        case 7: case 8: case 9: down += pc.Guest.BreakWall(spot, pc.Body) == Refusal.None ? 1 : 0; break;
                        case 10: case 11: case 12: case 13:
                            if (pc.Guest.Loose.Count > 0)
                                pc.Guest.PickUp(pc.Guest.Loose.Keys.ElementAt(random.Next(pc.Guest.Loose.Count)), pc.Body);
                            break;
                    }
                }
            }
            Play(5);

            Assert.Greater(up, 50, "otherwise it was too tame");
            Assert.Greater(down, 30, "otherwise it was too tame");
            Assert.AreEqual(atFirst, Count());
            foreach (Pc pc in pcs)
                AssertTheSame(pc);

            (int, int) Count()
            {
                int quarters = 0, hooks = objects.All.Count();
                foreach (Spot spot in near)
                    quarters += (truth[spot].Kind == BlockKind.Brick ? 4 : 0) + (truth[spot].Wall == WallKind.BuiltBrick ? 1 : 0);
                foreach (Bag bag in all.Select(HostsBag))
                    (quarters, hooks) = (quarters + 4 * bag.CountOf(ItemKind.Brick) + bag.CountOf(ItemKind.BrickWall), hooks + bag.CountOf(ItemKind.Hook));
                foreach (int id in loose.Ids)
                    (quarters, hooks) = (quarters + (loose[id].Kind == ItemKind.Brick ? 4 : loose[id].Kind == ItemKind.BrickWall ? 1 : 0) * loose[id].Count,
                        hooks + (loose[id].Kind == ItemKind.Hook ? loose[id].Count : 0));
                return (quarters, hooks);
            }
        }
    }
}
