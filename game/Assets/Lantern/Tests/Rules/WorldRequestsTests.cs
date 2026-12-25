using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What a Guest asks for that changes only when the Host has said so: objects, chests, the bag and crafting.
    public sealed partial class WorldMessagesTests
    {
        private static readonly Spot Box = new Spot(162, Ground);

        private Chest ChestWith(params Stack[] stacks)
        {
            var it = new WorldObject(ItemKind.Chest, Box);
            for (int i = 0; i < stacks.Length; i++)
                it.Chest.Put(i, stacks[i]);
            objects.Put(it);
            return it.Chest;
        }

        private Bag HostsBag(Pc pc) => host.WhoIs(pc.Player).Bag;

        // ---- Objects

        [Test]
        public void ALampIsPutDownAndTakenAwayOnlyWhenTheHostHasSaidSo()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            var spot = new Spot(161, Ground);
            Assert.AreEqual(Refusal.None, reed.Guest.PutObject(2, spot, reed.Body, Nobody));
            Assert.IsNull(reed.Guest.Objects[spot], "not before the answer");
            Play(1);
            Assert.AreEqual(ObjectKind.Lamp, objects[spot].Kind);
            Assert.AreEqual(1, HostsBag(reed).CountOf(ItemKind.Lamp));
            AssertTheSame(reed);
            AssertTheSame(wick);

            Assert.AreEqual(Refusal.None, wick.Guest.TakeObject(spot, wick.Body));
            Assert.IsNotNull(wick.Guest.Objects[spot]);
            Play(1);
            Assert.IsNull(objects[spot]);
            Assert.AreEqual(1, loose.Ids.Count(id => loose[id].Kind == ItemKind.Lamp));
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void NobodyPutsDownMoreThanTheyHave()
        {
            Pc reed = Joined(1);
            for (int i = 0; i < 2; i++)
                Assert.AreEqual(Refusal.None, reed.Guest.PutObject(2, new Spot(161 + i, Ground), reed.Body, Nobody));
            Assert.AreEqual(Refusal.NotInTheBag, reed.Guest.PutObject(2, new Spot(163, Ground), reed.Body, Nobody));
            Play(1);
            AssertTheSame(reed);
            Assert.AreEqual(0, HostsBag(reed).CountOf(ItemKind.Lamp));

            reed = Joined(3, character: With(new Stack(ItemKind.Lamp, 1)));
            Assert.AreEqual(Refusal.None, reed.Guest.PutObject(10, new Spot(159, Ground), reed.Body, Nobody));
            Play(1);
            Assert.AreEqual(Refusal.None, reed.Guest.PutObject(10, new Spot(158, Ground), reed.Body, Nobody), "what was answered counts no more");
        }

        [Test]
        public void WhatCannotBePutDownIsNotAskedFor()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Felt, 1)));
            int sent = reed.ToHost.Sent.Count;
            Assert.AreEqual(Refusal.CannotBePlaced, reed.Guest.PutObject(10, new Spot(161, Ground), reed.Body, Nobody));
            Assert.AreEqual(Refusal.NotInTheBag, reed.Guest.PutObject(11, new Spot(161, Ground), reed.Body, Nobody));
            Assert.AreEqual(Refusal.NotInTheBag, reed.Guest.PutObject(-1, new Spot(161, Ground), reed.Body, Nobody));
            Assert.AreEqual(Refusal.Taken, reed.Guest.PutObject(2, new Spot(161, Ground - 1), reed.Body, Nobody));
            Assert.AreEqual(Refusal.Protected, reed.Guest.PutObject(2, new Spot(5, Ground), new Body(5.5f, Ground + 0.4f, 0.8f, 0.8f), Nobody), "unknown ground");
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.TakeObject(new Spot(161, Ground), reed.Body));
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.UseDoor(new Spot(161, Ground), true, reed.Body));
            Assert.AreEqual(sent, reed.ToHost.Sent.Count);
        }

        [Test]
        public void AnObjectThatReachesIntoUnknownGroundIsNotAskedFor()
        {
            truth[new Spot(161, 157)] = new Block(BlockKind.Stone);
            Pc reed = Connect(1, character: With(new Stack(ItemKind.LampPost, 1)));
            // The Chunk above never comes.
            reed.ToGuest = new PretendLine(7, bytes =>
            {
                if (bytes[0] != 66 || bytes[1] != 5 || bytes[3] != 5)
                    reed.Guest.Hear(bytes);
            });
            reed.Guest.Join();
            Play(5);
            Assert.IsTrue(reed.Guest.Ground.IsUnknown(new Spot(161, 160)) && !reed.Guest.Ground.IsUnknown(new Spot(161, 158)));
            int sent = reed.ToHost.Sent.Count;

            Assert.AreEqual(Refusal.Protected, reed.Guest.PutObject(10, new Spot(161, 158), new Body(160.5f, 157.4f, 0.8f, 0.8f), Nobody));

            Assert.AreEqual(sent, reed.ToHost.Sent.Count);
        }

        [Test]
        public void WhatLosesItsHoldByDiggingFallsForEverybody()
        {
            var spot = new Spot(161, Ground);
            objects.Put(new WorldObject(ItemKind.Lamp, spot));
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            Assert.IsNotNull(wick.Guest.Objects[spot]);
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(new Spot(161, Ground - 1), reed.Body));
            Play(1);
            Assert.IsNull(objects[spot]);
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void ADoorOpensAndShutsForEverybody()
        {
            truth[new Spot(162, Ground + 2)] = new Block(BlockKind.Timber);
            objects.Put(new WorldObject(ItemKind.Door, new Spot(162, Ground)));
            Pc reed = Joined(1), wick = Joined(2, 164.5f);
            foreach (bool open in new[] { true, false })
            {
                Assert.AreEqual(Refusal.None, reed.Guest.UseDoor(new Spot(162, Ground + 1), open, reed.Body));
                Play(1);
                Assert.AreEqual(open, objects[new Spot(162, Ground)].IsOpen);
                AssertTheSame(reed);
                AssertTheSame(wick);
            }
        }

        // It belongs to the Chunk of its lowest Spot, whichever Spot of it somebody names.
        [Test]
        public void ADoorOverTheEdgeOfTwoChunksIsToldAsOneOfTheLower()
        {
            // The World is stone below 150: so a pit, and in it a door from row 127 to 128.
            for (int y = 127; y < Ground; y++)
                for (int x = 159; x <= 164; x++)
                    truth[new Spot(x, y)] = default;
            truth[new Spot(162, 129)] = new Block(BlockKind.Timber);
            objects.Put(new WorldObject(ItemKind.Door, new Spot(162, 127)));
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            var below = new Body(160.5f, 127.4f, 0.8f, 0.8f);
            host.See(1, below);
            Assert.AreEqual(Refusal.None, reed.Guest.UseDoor(new Spot(162, 128), true, below));
            Play(1);
            Assert.IsTrue(objects[new Spot(162, 127)].IsOpen);
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void ATreeThatFellByItselfIsToldToWhoHasItsChunk()
        {
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(161, Ground)));
            Pc reed = Joined(1);
            int sent = reed.ToGuest.Sent.Count;
            host.ObjectsChanged(new Chunk(0, 0));
            Assert.AreEqual(sent, reed.ToGuest.Sent.Count, "a Chunk they do not have");
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(163, Ground)));
            host.ObjectsChanged(Chunk.Of(new Spot(163, Ground)));
            Play(1);
            AssertTheSame(reed);
        }

        [Test]
        public void DamagedObjectsAreAskedForAgain()
        {
            Pc reed = Joined(1);
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(161, Ground)));
            host.ObjectsChanged(Chunk.Of(new Spot(161, Ground)));
            var damaged = (byte[])reed.ToGuest.Sent.Last().Clone();
            damaged[damaged.Length - 1] ^= 1;
            reed.ToGuest.Cut();
            reed.Guest.Hear(damaged);
            Assert.IsNull(reed.Guest.Objects[new Spot(161, Ground)]);
            Play(2);
            Assert.IsNotNull(reed.Guest.Objects[new Spot(161, Ground)]);
            AssertTheSame(reed);
        }

        // ---- Chests

        [Test]
        public void ThingsGoBetweenBagAndChestInOneStepAndBothSeeIt()
        {
            Chest chest = ChestWith(new Stack(ItemKind.Felt, 9));
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 5))), wick = Joined(2, 163.5f);

            Assert.AreEqual(Refusal.None, reed.Guest.MoveInChest(Box, Place.InBag(10), Place.InChest(3), false, reed.Body));
            Assert.AreEqual(5, reed.Character.Bag[10].Count, "it is still moving");
            Assert.IsTrue(reed.Guest.Objects[Box].Chest[3].IsNothing);
            Play(1);
            Assert.AreEqual(new Stack(ItemKind.Brick, 5), chest[3]);
            Assert.IsTrue(HostsBag(reed)[10].IsNothing);
            AssertTheSame(reed);
            AssertTheSame(wick);

            Assert.AreEqual(Refusal.None, wick.Guest.MoveInChest(Box, Place.InChest(0), Place.InBag(20), true, wick.Body));
            Assert.AreEqual(Refusal.None, reed.Guest.SendToOtherSide(Box, Place.InChest(3), reed.Body));
            Play(1);
            Assert.AreEqual(5, HostsBag(wick)[20].Count, "half of nine, rounded up");
            Assert.AreEqual(4, chest[0].Count);
            Assert.AreEqual(5, HostsBag(reed).CountOf(ItemKind.Brick));
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void TwoWhoTakeTheSameThingDoNotBothGetIt()
        {
            Chest chest = ChestWith(new Stack(ItemKind.BellPick, 1));
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            foreach (Pc pc in new[] { reed, wick })
                Assert.AreEqual(Refusal.None, pc.Guest.MoveInChest(Box, Place.InChest(0), Place.InBag(20), false, pc.Body));
            Play(1);
            Assert.IsTrue(chest.IsEmpty);
            Assert.AreEqual(1, HostsBag(reed).CountOf(ItemKind.BellPick) + HostsBag(wick).CountOf(ItemKind.BellPick));
            CollectionAssert.AreEquivalent(new[] { Refusal.None, Refusal.Changed },
                new[] { reed, wick }.Select(pc => (Refusal)pc.ToGuest.Sent.Last(message => message[0] == 71)[5]), "one hears no");
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void AWholeChestIsUsedAtOnce()
        {
            Chest chest = ChestWith(new Stack(ItemKind.Felt, 9));
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 5), new Stack(ItemKind.Felt, 2)));

            Do(ChestWish.AddToWhatIsHere);
            Assert.AreEqual((11, 0), (chest[0].Count, HostsBag(reed).CountOf(ItemKind.Felt)));
            Assert.AreEqual(5, HostsBag(reed).CountOf(ItemKind.Brick));
            Do(ChestWish.PutAllIn);
            Assert.AreEqual(0, HostsBag(reed).CountOf(ItemKind.Brick));
            chest.Put(30, new Stack(ItemKind.Brick, 1));
            Do(ChestWish.Sort);
            Assert.IsTrue(chest[30].IsNothing);
            Do(ChestWish.NotForCrafting);
            Assert.IsTrue(chest.NotForCrafting);
            Do(ChestWish.ForCrafting);
            Assert.IsFalse(chest.NotForCrafting);
            Do(ChestWish.TakeAll);
            Assert.IsTrue(chest.IsEmpty);
            Assert.AreEqual((11, 6), (HostsBag(reed).CountOf(ItemKind.Felt), HostsBag(reed).CountOf(ItemKind.Brick)));

            void Do(ChestWish wish)
            {
                Assert.AreEqual(Refusal.None, reed.Guest.UseWholeChest(Box, wish, reed.Body));
                Play(1);
                AssertTheSame(reed);
            }
        }

        [Test]
        public void AChestOutOfReachStaysAsItIs()
        {
            Chest chest = ChestWith(new Stack(ItemKind.Felt, 9));
            Pc far = Joined(1, 170.5f);
            Assert.AreEqual(Refusal.None, far.Guest.UseWholeChest(Box, ChestWish.TakeAll, far.Body));
            // They say that they are near. The Host sees that they are not.
            Assert.AreEqual(Refusal.None, far.Guest.UseWholeChest(Box, ChestWish.TakeAll, new Body(163.5f, Ground + 0.4f, 0.8f, 0.8f)));
            Play(1);
            Assert.AreEqual(9, chest[0].Count);
            AssertTheSame(far);
        }

        [Test]
        public void WhatCannotBeMovedIsNotAskedFor()
        {
            Pc reed = Joined(1);
            int sent = reed.ToHost.Sent.Count;
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.UseWholeChest(Box, ChestWish.Sort, reed.Body));
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.SendToOtherSide(Box, Place.InBag(1), reed.Body));
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.MoveInChest(Box, Place.InBag(1), Place.InChest(1), false, reed.Body));
            ChestWith(new Stack(ItemKind.Felt, 9));
            host.ObjectsChanged(Chunk.Of(Box));
            Play(1);
            foreach (Place nothing in new[] { Place.InBag(0), Place.InBag(30), Place.InBag(300), Place.InBag(-1), Place.InChest(1), Place.InChest(40), default })
            {
                Assert.AreEqual(Refusal.Changed, reed.Guest.MoveInChest(Box, nothing, Place.InChest(5), false, reed.Body), nothing.ToString());
                Assert.AreEqual(Refusal.Changed, reed.Guest.SendToOtherSide(Box, nothing, reed.Body), nothing.ToString());
            }
            Assert.AreEqual(Refusal.Changed, reed.Guest.MoveInChest(Box, Place.InBag(1), Place.InChest(296), false, reed.Body));
            Assert.AreEqual(sent, reed.ToHost.Sent.Count);
        }

        // ---- The bag

        [Test]
        public void TheBagIsOrderedOnTheHostAndTheOwnerSeesIt()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 5), new Stack(ItemKind.Felt, 2), new Stack(ItemKind.BellPick, 1)));

            Assert.AreEqual(Refusal.None, reed.Guest.MoveInBag(10, 30, false, reed.Body));
            Assert.AreEqual(5, reed.Character.Bag[10].Count, "not before the answer");
            Finish();
            Assert.AreEqual(5, HostsBag(reed)[30].Count);
            Assert.AreEqual(Refusal.None, reed.Guest.MoveInBag(30, 31, true, reed.Body));
            Finish();
            Assert.AreEqual((2, 3), (HostsBag(reed)[30].Count, HostsBag(reed)[31].Count));
            Assert.AreEqual(Refusal.None, reed.Guest.Mark(11, true, reed.Body));
            Finish();
            Assert.IsTrue(HostsBag(reed).IsFavourite(11));
            Assert.AreEqual(Refusal.None, reed.Guest.Mark(11, false, reed.Body));
            Finish();
            Assert.IsFalse(HostsBag(reed).IsFavourite(11));
            Assert.AreEqual(Refusal.None, reed.Guest.Wear(12, reed.Body));
            Finish();
            Assert.AreEqual(3, HostsBag(reed).PowerOf(Tool.Pick));
            Assert.AreEqual(Refusal.None, reed.Guest.SortBag(reed.Body));
            Finish();
            Assert.AreEqual(5, HostsBag(reed)[Bag.QuickPlaces].Count, "the bricks are first and in one place");

            void Finish()
            {
                Play(1);
                AssertTheSame(reed);
            }
        }

        [Test]
        public void WhoPutsOnABetterPickDigsWithItOnBothPcs()
        {
            var spot = new Spot(161, Ground - 1);
            truth[spot] = new Block(BlockKind.HardStone);
            Pc reed = Joined(1, character: With(new Stack(ItemKind.BellPick, 1)));
            Assert.AreEqual(Refusal.PickTooWeak, reed.Guest.Dig(spot, reed.Body));
            reed.Guest.Wear(10, reed.Body);
            Play(1);
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(spot, reed.Body));
            Play(1);
            Assert.AreEqual(BlockKind.None, truth[spot].Kind);
            AssertTheSame(reed);
        }

        [Test]
        public void ABagThatOnlyTheirPcBelievesInIsPutRight()
        {
            Pc cheat = Joined(1);
            cheat.Character.Bag.Put(20, new Stack(ItemKind.BellPick, 1));
            Assert.AreEqual(Refusal.None, cheat.Guest.Wear(20, cheat.Body));
            Play(1);
            Assert.AreEqual(1, HostsBag(cheat).PowerOf(Tool.Pick));
            AssertTheSame(cheat);
        }

        [Test]
        public void AnEmptyPlaceOrNoneIsNotAskedFor()
        {
            Pc reed = Joined(1);
            int sent = reed.ToHost.Sent.Count;
            foreach (int nothing in new[] { -1, 0, 30, 48, 257 })
            {
                Assert.AreEqual(Refusal.Changed, reed.Guest.MoveInBag(nothing, 5, false, reed.Body));
                Assert.AreEqual(Refusal.Changed, reed.Guest.Mark(nothing, true, reed.Body));
                Assert.AreEqual(Refusal.Changed, reed.Guest.Wear(nothing, reed.Body));
                Assert.AreEqual(Refusal.Changed, reed.Guest.Upgrade(25, nothing, reed.Body));
            }
            Assert.AreEqual(Refusal.Changed, reed.Guest.MoveInBag(1, 256 + 5, false, reed.Body));
            foreach (int recipe in new[] { -1, Recipe.All.Count, 65536 })
            {
                Assert.AreEqual(Refusal.Changed, reed.Guest.Make(recipe, reed.Body));
                Assert.AreEqual(Refusal.Changed, reed.Guest.Upgrade(recipe, 1, reed.Body));
            }
            Assert.AreEqual(sent, reed.ToHost.Sent.Count);
        }

        // ---- Crafting

        [Test]
        public void SomethingIsMadeFromTheBagAndTheChestNearBy()
        {
            Chest chest = ChestWith(new Stack(ItemKind.Timber, 9));
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Timber, 3))), wick = Joined(2, 163.5f);
            Assert.AreEqual(Refusal.None, reed.Guest.Make(0, reed.Body));
            Play(1);
            Assert.AreEqual(1, HostsBag(reed).CountOf(ItemKind.Workbench));
            Assert.AreEqual(2, chest[0].Count);
            AssertTheSame(reed);
            AssertTheSame(wick);

            Assert.AreEqual(Refusal.None, reed.Guest.Make(0, reed.Body), "there is not enough left, says the Host");
            Play(1);
            Assert.AreEqual(1, HostsBag(reed).CountOf(ItemKind.Workbench));
            AssertTheSame(reed);
        }

        [Test]
        public void AChestThatGaveNothingIsNotSent()
        {
            ChestWith(new Stack(ItemKind.Felt, 9));
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Timber, 30))), wick = Joined(2, 163.5f);
            int sent = wick.ToGuest.Sent.Count;
            reed.Guest.Make(0, reed.Body);
            reed.Guest.UseWholeChest(Box, ChestWish.ForCrafting, reed.Body);
            Play(1);
            Assert.AreEqual(1, HostsBag(reed).CountOf(ItemKind.Workbench));
            Assert.AreEqual(sent, wick.ToGuest.Sent.Count);
        }

        [Test]
        public void AWeaponIsMadeStrongerAtTheForge()
        {
            objects.Put(new WorldObject(ItemKind.Forge2, new Spot(162, Ground)));
            Pc reed = Joined(1, character: With(new Stack(ItemKind.BrassBar, 8)));
            int upgrade = Recipe.All.Single(recipe => recipe.UpgradesTo == 2).Number;
            Assert.AreEqual(Refusal.None, reed.Guest.Upgrade(upgrade, 1, reed.Body));
            Play(1);
            Assert.AreEqual(2, HostsBag(reed)[1].Thing.Stage);
            Assert.AreEqual(0, HostsBag(reed).CountOf(ItemKind.BrassBar));
            AssertTheSame(reed);
        }

        // ---- All of them

        [Test]
        public void NothingIsAskedBeforeTheyAreIn()
        {
            Pc reed = Connect(1);
            Assert.AreNotEqual(Refusal.None, reed.Guest.PutObject(2, new Spot(161, Ground), reed.Body, Nobody));
            Assert.AreNotEqual(Refusal.None, reed.Guest.Place(2, new Spot(161, Ground), BlockShape.Full, reed.Body, Nobody));
            Assert.AreEqual(Refusal.Protected, reed.Guest.PlaceWall(new Spot(161, Ground), WallKind.BuiltStone, reed.Body));
            Assert.AreEqual(Refusal.Protected, reed.Guest.BreakWall(new Spot(161, Ground), reed.Body));
            Assert.AreNotEqual(Refusal.None, reed.Guest.TakeObject(Box, reed.Body));
            Assert.AreNotEqual(Refusal.None, reed.Guest.UseDoor(Box, true, reed.Body));
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.WatchDoor(Box, reed.Body));
            reed.Guest.StopWatching(reed.Body);
            Assert.IsNull(reed.Guest.DoorSays);
            Assert.AreNotEqual(Refusal.None, reed.Guest.UseWholeChest(Box, ChestWish.Sort, reed.Body));
            Assert.AreNotEqual(Refusal.None, reed.Guest.MoveInBag(1, 5, false, reed.Body));
            Assert.AreNotEqual(Refusal.None, reed.Guest.Mark(1, true, reed.Body));
            Assert.AreNotEqual(Refusal.None, reed.Guest.Wear(1, reed.Body));
            Assert.AreNotEqual(Refusal.None, reed.Guest.SortBag(reed.Body));
            Assert.AreNotEqual(Refusal.None, reed.Guest.Make(0, reed.Body));
            Assert.AreNotEqual(Refusal.None, reed.Guest.Upgrade(25, 1, reed.Body));
            Assert.IsEmpty(reed.ToHost.Sent);
        }

        /// <summary>One of each kind of request, all of which the Host would do.</summary>
        private List<byte[]> OneOfEach(Pc reed)
        {
            int before = reed.ToHost.Sent.Count;
            foreach (Refusal refusal in new[]
            {
                reed.Guest.Dig(new Spot(160, Ground - 1), reed.Body),
                reed.Guest.Place(10, new Spot(158, Ground), BlockShape.Full, reed.Body, Nobody),
                reed.Guest.PlaceWall(new Spot(157, Ground), WallKind.BuiltBrick, reed.Body),
                reed.Guest.BreakWall(new Spot(162, Ground), reed.Body),
                reed.Guest.PutObject(2, new Spot(161, Ground), reed.Body, Nobody),
                reed.Guest.TakeObject(new Spot(159, Ground), reed.Body),
                reed.Guest.UseDoor(new Spot(163, Ground), true, reed.Body),
                reed.Guest.MoveInChest(Box, Place.InChest(0), Place.InBag(20), true, reed.Body),
                reed.Guest.SendToOtherSide(Box, Place.InChest(1), reed.Body),
                reed.Guest.UseWholeChest(Box, ChestWish.NotForCrafting, reed.Body),
                reed.Guest.MoveInBag(10, 40, true, reed.Body),
                reed.Guest.Mark(1, true, reed.Body),
                reed.Guest.Wear(12, reed.Body),
                reed.Guest.SortBag(reed.Body),
                reed.Guest.Make(2, reed.Body),
                reed.Guest.Throw(2, 1, 0, 0, reed.Body),
                reed.Guest.PickUp(reed.Guest.Loose.Keys.Single(), reed.Body),
                reed.Guest.Upgrade(Recipe.All.Single(recipe => recipe.UpgradesTo == 2).Number, 1, reed.Body),
                reed.Guest.TakeOff(WearPlace.Of(Tool.Axe), reed.Body)
            })
                Assert.AreEqual(Refusal.None, refusal);
            return reed.ToHost.Sent.Skip(before).ToList();
        }

        private Pc AmongEverything()
        {
            ChestWith(new Stack(ItemKind.Felt, 9), new Stack(ItemKind.Button, 9));
            truth[new Spot(163, Ground + 2)] = new Block(BlockKind.Timber);
            truth[new Spot(162, Ground)] = default(Block).Walled(WallKind.Stone);
            objects.Put(new WorldObject(ItemKind.Door, new Spot(163, Ground)));
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(159, Ground)));
            objects.Put(new WorldObject(ItemKind.Forge2, new Spot(164, Ground)));
            loose.Add(new Stack(ItemKind.Button, 2), new Spot(161, Ground));
            return Joined(1, character: With(new Stack(ItemKind.Brick, 5), new Stack(ItemKind.Timber, 5), new Stack(ItemKind.BellPick, 1), new Stack(ItemKind.BrassBar, 8)));
        }

        [Test]
        public void EveryRequestIsReadWholeOrNotAtAllAndCountsOnce()
        {
            Pc reed = AmongEverything();
            List<byte[]> requests = OneOfEach(reed);
            reed.ToHost.Cut();
            Assert.AreEqual(19, requests.Select(request => request[0]).Distinct().Count());
            foreach (byte[] request in requests)
            {
                byte[] bag = HostsBag(reed).Pack();
                byte[] around = Around();
                int blocks = truth.Chunks.Sum(truth.VersionOf);
                for (int length = 0; length < request.Length; length++)
                    host.Hear(1, request.Take(length).ToArray());
                host.Hear(1, request.Append((byte)0).ToArray());
                var another = (byte[])request.Clone();
                another[1]++;
                host.Hear(1, another);
                Assert.IsTrue(IsAsBefore(), $"kind {request[0]}, in pieces or of another stay");

                host.Hear(1, request);
                Assert.IsFalse(IsAsBefore(), $"kind {request[0]}, whole");
                (bag, around, blocks) = (HostsBag(reed).Pack(), Around(), truth.Chunks.Sum(truth.VersionOf));
                int sent = reed.ToGuest.Sent.Count;
                host.Hear(1, request);
                Assert.IsTrue(IsAsBefore(), $"kind {request[0]}, once more");
                Assert.AreEqual(sent, reed.ToGuest.Sent.Count);

                bool IsAsBefore() => bag.SequenceEqual(HostsBag(reed).Pack()) && around.SequenceEqual(Around())
                    && blocks == truth.Chunks.Sum(truth.VersionOf);
            }
            Play(1);
            AssertTheSame(reed);

            // The lamp stands in the Chunk beside that of the chest.
            byte[] Around() => objects.Pack(Chunk.Of(Box)).Concat(objects.Pack(Chunk.Of(new Spot(159, Ground)))).ToArray();
        }

        // ---- What the screens show meanwhile

        [Test]
        public void WhatWasAskedForShowsAsMovingUntilTheHostHasAnswered()
        {
            Pc reed = AmongEverything();
            WorldGuest guest = reed.Guest;
            int lies = guest.Loose.Keys.Single(), upgrade = Recipe.All.Single(recipe => recipe.UpgradesTo == 2).Number;
            Assert.IsFalse(Enumerable.Range(0, Bag.Places).Any(guest.IsMoving));

            Moves(guest.Place(10, new Spot(158, Ground), BlockShape.Full, reed.Body, Nobody), () => guest.IsMoving(10));
            Moves(guest.PutObject(2, new Spot(161, Ground), reed.Body, Nobody), () => guest.IsMoving(2));
            Moves(guest.MoveInChest(Box, Place.InChest(0), Place.InBag(20), true, reed.Body), () => guest.IsMoving(Box, 0), () => guest.IsMoving(20));
            Moves(guest.SendToOtherSide(Box, Place.InChest(1), reed.Body), () => guest.IsMoving(Box, 1));
            Moves(guest.SendToOtherSide(Box, Place.InBag(20), reed.Body), () => guest.IsMoving(20));
            Moves(guest.MoveInBag(11, 40, true, reed.Body), () => guest.IsMoving(11), () => guest.IsMoving(40));
            Moves(guest.Wear(12, reed.Body), () => guest.IsMoving(12));
            Moves(guest.Throw(10, 1, 0, 0, reed.Body), () => guest.IsMoving(10));
            Moves(guest.PickUp(lies, reed.Body), () => guest.IsPickingUp(lies));
            Moves(guest.Make(2, reed.Body), () => guest.IsMaking(2));
            Moves(guest.Upgrade(upgrade, 1, reed.Body), () => guest.IsMaking(upgrade), () => guest.IsMoving(1));
            Assert.AreEqual(Refusal.None, guest.Mark(1, true, reed.Body));
            Assert.AreEqual(Refusal.None, guest.UseWholeChest(Box, ChestWish.NotForCrafting, reed.Body));
            Assert.AreEqual(Refusal.None, guest.UseWholeChest(Box, ChestWish.ForCrafting, reed.Body));
            Assert.IsFalse(guest.IsMoving(1) || guest.IsMoving(Box, 0), "a mark moves nothing");
            Assert.AreEqual(Refusal.None, guest.UseWholeChest(Box, ChestWish.Sort, reed.Body));
            Assert.IsTrue(guest.IsMoving(Box, 0) && !guest.IsMoving(10));
            Play(1);
            Moves(guest.SortBag(reed.Body), () => guest.IsMoving(10));
            foreach (ChestWish wish in new[] { ChestWish.AddToWhatIsHere, ChestWish.PutAllIn, ChestWish.TakeAll })
                Moves(guest.UseWholeChest(Box, wish, reed.Body), () => guest.IsMoving(Box, 0), () => guest.IsMoving(10));

            void Moves(Refusal asked, params Func<bool>[] shown)
            {
                Assert.AreEqual(Refusal.None, asked);
                foreach (Func<bool> isShown in shown)
                    Assert.IsTrue(isShown());
                Assert.IsFalse(guest.IsMoving(new Spot(159, Ground), 0) || guest.IsMaking(99) || guest.IsPickingUp(99));
                Play(1);
                foreach (Func<bool> isShown in shown)
                    Assert.IsFalse(isShown(), "it was answered");
            }
        }

        [Test]
        public void OnlyWhatWasAskedForShowsAsMoving()
        {
            Pc reed = AmongEverything();
            reed.Guest.MoveInChest(Box, Place.InChest(0), Place.InBag(20), true, reed.Body);
            CollectionAssert.AreEqual(new[] { 20 }, Enumerable.Range(0, Bag.Places).Where(reed.Guest.IsMoving));
            CollectionAssert.AreEqual(new[] { 0 }, Enumerable.Range(0, Chest.Places).Where(place => reed.Guest.IsMoving(Box, place)));
            // A chest that is gone by now: the answer is no, and it moves no longer.
            objects.Unpack(Chunk.Of(Box), new WorldObjects(truth).Pack(Chunk.Of(Box)));
            Play(1);
            Assert.IsFalse(reed.Guest.IsMoving(20));

            Assert.AreEqual(Refusal.None, reed.Guest.MoveInBag(11, 40, true, reed.Body));
            CollectionAssert.AreEqual(new[] { 11, 40 }, Enumerable.Range(0, Bag.Places).Where(reed.Guest.IsMoving));
        }

        [Test]
        public void WhoWasNeverSeenHearsNoAndNothingKeepsMoving()
        {
            var answers = new List<byte[]>();
            WorldGuest reed = null;
            host.Connect(5, bytes =>
            {
                answers.Add(bytes);
                reed.Hear(bytes);
            });
            reed = new WorldGuest(NewCharacter("Reed"), bytes => host.Hear(5, bytes));
            reed.Join();
            var body = new Body(160.5f, Ground + 0.4f, 0.8f, 0.8f);

            Assert.AreEqual(Refusal.None, reed.Throw(1, 1, 0, 0, body));

            Assert.AreEqual((byte)Refusal.TooFar, answers.Last()[5]);
            Assert.AreEqual(71, answers.Last()[0]);
            Assert.IsFalse(reed.IsMoving(1));
            Assert.IsEmpty(loose.Ids);
        }

        // ----

        [Test]
        public void ThingsAndWishesThatThisGameDoesNotKnowAreNoRequests()
        {
            Pc reed = AmongEverything();
            List<byte[]> requests = OneOfEach(reed);
            reed.ToHost.Cut();
            byte[] whole = requests.Single(request => request[0] == 10), door = requests.Single(request => request[0] == 7);
            int sent = reed.ToGuest.Sent.Count;
            whole[whole.Length - 1] = 7;
            host.Hear(1, whole);
            door[door.Length - 1] = 2;
            host.Hear(1, door);
            door[0] = 63;
            host.Hear(1, door);
            Assert.AreEqual(sent, reed.ToGuest.Sent.Count, "none is answered");

            whole[whole.Length - 1] = 0;
            host.Hear(1, whole);
            Assert.IsFalse(objects[Box].Chest.NotForCrafting);
        }
    }
}
