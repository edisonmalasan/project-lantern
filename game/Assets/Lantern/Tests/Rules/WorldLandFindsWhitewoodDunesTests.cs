using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // #91, last box — Slice B (Whitewood & Singing Dunes finds, recipes, lamps, Thumb Skates, Parasol Hat):
    // docs/sandbox/ticket-land-weapons.md, section 8.
    public sealed partial class WorldMessagesTests
    {
        private static ObjectKind LampObject(ItemKind kind) => kind switch
        {
            ItemKind.ConeLamp => ObjectKind.ConeLamp,
            ItemKind.ShadeLamp => ObjectKind.ShadeLamp,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
        };

        private static Recipe BenchRecipe(ItemKind made) => Recipe.All.Single(recipe =>
            recipe.At == ItemKind.Workbench && recipe.Makes.Count == 1 && recipe.Makes[0].Kind == made);

        private static SavedCharacter WithExactStacks(params ItemCount[] needs) =>
            With(needs.Select(need => new Stack(need.Kind, need.Count)).ToArray());

        private static SavedCharacter WearingAccessory(ItemKind kind, bool hidden = false)
        {
            SavedCharacter who = NewCharacter("Reed");
            who.Bag.Wear(new WearPlace(WearKind.Accessory), new Thing(kind, 2));
            if (hidden)
                who.Bag.SetHidden(new WearPlace(WearKind.Accessory), true);
            return who;
        }

        [Test]
        public void WhitewoodAndDunesLampsHaveShapeRarityPriceAndNoLightInBag(
            [Values(ItemKind.ConeLamp, ItemKind.ShadeLamp)] ItemKind kind)
        {
            Item item = Item.Of(kind);
            ObjectType type = ObjectType.Of(LampObject(kind));

            Assert.AreEqual((ItemGroup.Block, 2, Item.Many, true, Rarity.Quiet),
                (item.Group, item.Stage, item.Most, item.PlacesObject, item.Rarity));
            Assert.AreEqual((1, 1, Hold.Ground, kind, 12, true, PondHead.Shining),
                (type.Width, type.Height, type.Hold, type.Item, type.Shines, type.IsRoomLight, type.Head));
            Assert.AreEqual(kind == ItemKind.ConeLamp ? 3 : 8, Prices.Pays(new Thing(kind, 1)).Coins);

            Pc reed = Joined(1, 160.5f, With(new Stack(kind, 1)));
            Assert.IsFalse(reed.Guest.Objects.Lights.Any());
        }

        [TestCase(ItemKind.ConeLamp)]
        [TestCase(ItemKind.ShadeLamp)]
        [TestCase(ItemKind.ThumbSkates)]
        [TestCase(ItemKind.ParasolHat)]
        public void CraftingWhitewoodAndDunesFindsCoversMissingExactFavouriteFullBagFreedAndTwoPlayers(ItemKind made)
        {
            Recipe recipe = BenchRecipe(made);
            ItemCount[] needs = recipe.Needs.ToArray();
            Stands(ItemKind.Workbench, 158);

            // 1. One ingredient short.
            var shortStacks = needs.Select((need, index) => new Stack(need.Kind, index == 0 ? need.Count - 1 : need.Count))
                .Where(stack => stack.Count > 0).ToArray();
            Pc tooShort = Joined(1, 158.5f, With(shortStacks));
            Assert.AreEqual(Refusal.NotEnough, tooShort.Guest.Make(recipe.Number, tooShort.Body));
            Assert.AreEqual(0, HostsBag(tooShort).CountOf(made));

            // 2. Exact ingredients succeed cleanly.
            Pc reed = JoinedHere(2, 158.5f, WithExactStacks(needs));
            Assert.AreEqual(Refusal.None, reed.Guest.Make(recipe.Number, reed.Body));
            Play(0.1);
            Assert.AreEqual(1, HostsBag(reed).CountOf(made));
            foreach (ItemCount need in needs)
                Assert.AreEqual(0, HostsBag(reed).CountOf(need.Kind));

            // 3. Favourite-marked stacks still count for crafting.
            SavedCharacter favWho = NewCharacter("Reed");
            for (int i = 0; i < needs.Length; i++)
                favWho.Bag.Put(i + 1, new Stack(needs[i].Kind, needs[i].Count), favourite: true);
            Pc almost = Joined(3, 158.5f, favWho);
            Assert.AreEqual(Refusal.None, almost.Guest.Make(recipe.Number, almost.Body));
            Play(0.3);
            Assert.AreEqual(1, HostsBag(almost).CountOf(made));
            foreach (ItemCount need in needs)
                Assert.AreEqual(0, HostsBag(almost).CountOf(need.Kind));

            // 4. Full bag where spending exact ingredients frees room for the crafted item.
            Stack[] exactBag = needs.Select(need => new Stack(need.Kind, need.Count)).ToArray();
            Pc full = Joined(4, 158.5f, FullBag(0, exactBag));
            Assert.AreEqual(Refusal.None, full.Guest.Make(recipe.Number, full.Body));
            Play(0.3);
            Assert.AreEqual(1, HostsBag(full).CountOf(made));
            Assert.IsEmpty(HostsBag(full).Owed);

            // 5. Two players taking the last shared ingredient from one chest: only one gets the craft.
            var chestObj = new WorldObject(ItemKind.Chest, new Spot(160, Ground));
            for (int i = 0; i < needs.Length; i++)
                chestObj.Chest.Put(i, new Stack(needs[i].Kind, needs[i].Count));
            objects.Put(chestObj);
            Pc a = Joined(5, 158.5f, NewCharacter("A"));
            Pc b = Joined(6, 159.5f, NewCharacter("B"));
            Assert.AreEqual(Refusal.None, a.Guest.Make(recipe.Number, a.Body));
            Assert.AreEqual(Refusal.None, b.Guest.Make(recipe.Number, b.Body));
            Play(0.3);
            Assert.AreEqual(1, HostsBag(a).CountOf(made) + HostsBag(b).CountOf(made));
            foreach (ItemCount need in needs)
                Assert.AreEqual(0, chestObj.Chest.CountOf(need.Kind));
        }

        [Test]
        public void WhitewoodAndDunesLampsLightWarmRoomBellPullWakeSaveAndBreakForSelf(
            [Values(ItemKind.ConeLamp, ItemKind.ShadeLamp)] ItemKind kind,
            [Values] bool isTheHosts)
        {
            ObjectKind objectKind = LampObject(kind);
            var spot = new Spot(162, Ground);

            // Closed room (inside x = 159..168, y = Ground..Ground+4) with Door, Table and Chair, no other light.
            for (int x = 158; x <= 169; x++)
                for (int y = Ground; y <= Ground + 5; y++)
                {
                    bool wall = x == 158 || x == 169 || y == Ground + 5;
                    truth[new Spot(x, y)] = wall
                        ? new Block(BlockKind.Stone, wall: WallKind.Stone)
                        : new Block(BlockKind.None, wall: WallKind.Stone);
                }
            var door = new Spot(158, Ground);
            truth[door] = new Block(BlockKind.None, wall: WallKind.Stone);
            truth[new Spot(158, Ground + 1)] = new Block(BlockKind.None, wall: WallKind.Stone);
            objects.Put(new WorldObject(ItemKind.Door, door));
            objects.Put(new WorldObject(ItemKind.Table, new Spot(164, Ground)));
            objects.Put(new WorldObject(ItemKind.Chair, new Spot(166, Ground)));

            Assert.IsFalse(RoomCheck.FromDoor(truth, objects, door, 160.5f).Report.IsRoom, "no light before placing");

            SavedCharacter who = With(new Stack(kind, 1), new Stack(ItemKind.BellPull, 1));
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, who) : Joined(1, 160.5f, who);
            Assert.AreEqual(Refusal.None, reed.Guest.PutObject(FindPlace(reed, kind), spot, reed.Body, Nobody));
            Play(0.3);

            // Placed lamp casts 12-radius light, warms, is hit by Pond on a Stick, strikes with Bell Pull, counts for room & LastLamps.
            Assert.AreEqual(objectKind, objects[spot]?.Kind);
            Assert.AreEqual(objectKind, reed.Guest.Objects[spot]?.Kind);
            Assert.Contains(LightSource.Round(spot, 12), objects.Lights.ToArray());
            Assert.IsTrue(host.WarmLamps.Any(warm => Math.Abs(warm.X - 162.5f) < 0.01f && Math.Abs(warm.Y - (Ground + 0.5f)) < 0.01f));

            Assert.IsTrue(PondShape.FirstThing(truth, objects,
                new Blow(1, 1, ItemKind.PondOnAStick, ItemKind.PondOnAStick, 160.5f, Ground + 0.5f, 1, 0, now)) is Spot hitSpot
                && hitSpot == spot);
            Assert.AreEqual(PondHead.Shining, ObjectType.Of(objectKind).Head);

            // Real Bell Pull attack through Host strikes a Mob 1.5 Blocks beside the placed lamp.
            int besideLamp = Dummy(163.5f);
            Fight(0.5);
            BellPull pull = Pulls(reed, isBig: true);
            CollectionAssert.Contains(pull.Lamps.Select(lamp => lamp.Spot).ToArray(), spot);
            Strikes(reed, pull, besideLamp);
            Fight(0.5);
            Assert.Less(Mobs[besideLamp].Health, 60_000);

            FoundRoom room = RoomCheck.FromDoor(truth, objects, door, 160.5f);
            Assert.IsTrue(room.Report.IsRoom);
            Assert.IsTrue(room.Report.HasLight);

            // Waking sends player to spot.X + 1.5f beside the lamp.
            harbour.Lamps.Touch(reed.Character.Id, truth, objects[spot]);
            host.Hurt(reed.Player, 100, HurtFrom.Boss);
            Play(Falling.MaySkipAfter + 0.1);
            reed.Guest.ToLamp(reed.Body);
            Play(0.3);
            AssertStands(reed.Player, 100, 3);
            Assert.AreEqual(162 + 1.5f, Current[reed.Player].Body.X, 0.01f);

            // Save, reopen and let a late friend see the placed lamp.
            SavedWorld saved = SavedAndOpened();
            var reopened = new WorldHost(saved);
            WorldGuest late = reopened.JoinHere(2, NewCharacter("Wick"), new Body(160.5f, Ground + 0.4f, 0.8f, 0.8f));
            Assert.AreEqual(objectKind, reopened.Objects[spot]?.Kind);
            Assert.AreEqual(objectKind, late.Objects[spot]?.Kind);

            // Breaking gives its own Item (not Lamp), removes room light, and replacing works.
            Assert.AreEqual(Refusal.None, reed.Guest.TakeObject(spot, reed.Body));
            Play(0.3);
            Assert.IsNull(objects[spot]);
            Assert.IsFalse(RoomCheck.FromDoor(truth, objects, door, 160.5f).Report.HasLight);
            int droppedId = reed.Guest.Loose.Single(entry => entry.Value.Stack.Kind == kind).Key;
            Assert.AreEqual(Refusal.None, reed.Guest.PickUp(droppedId, reed.Body));
            Play(0.3);
            Assert.AreEqual(1, HostsBag(reed).CountOf(kind));
            Assert.AreEqual(Refusal.None, reed.Guest.PutObject(FindPlace(reed, kind), spot, reed.Body, Nobody));
            Play(0.3);
            Assert.AreEqual(objectKind, objects[spot]?.Kind);
        }

        [Test]
        public void ThumbSkatesKeepGripOnIceClearIceAndFrostGulpStripsOnOwnerPc([Values] bool isTheHosts)
        {
            var stripGround = new Spot(161, Ground - 1);
            var iceSpot = new Spot(170, Ground - 1);
            var clearIceSpot = new Spot(174, Ground - 1);
            truth[iceSpot] = new Block(BlockKind.Ice);
            truth[clearIceSpot] = new Block(BlockKind.ClearIce);
            var onStrip = new Body(161.5f, Ground + 0.4f, 0.8f, 0.8f);
            var onIce = new Body(170.5f, Ground + 0.4f, 0.8f, 0.8f);
            var onClearIce = new Body(174.5f, Ground + 0.4f, 0.8f, 0.8f);

            int frostGulp = Mobs.Add(new MobState(MobKind.FrostGulp, 160f, Ground + 0.5f, true));
            host.LeavesIce(frostGulp, new Slide(new Body(161.4f, Ground + 0.5f, 1.2f, 1f), true));
            Play(0.3);

            // 1. Worn (normal and hidden): full grip everywhere.
            foreach (bool hidden in new[] { false, true })
            {
                Pc worn = isTheHosts
                    ? JoinedHere(1, 161.5f, WearingAccessory(ItemKind.ThumbSkates, hidden))
                    : Joined(1, 161.5f, WearingAccessory(ItemKind.ThumbSkates, hidden));
                Assert.IsFalse(worn.Guest.IsOnIce(onStrip));
                Assert.IsFalse(worn.Guest.IsOnIce(onIce));
                Assert.IsFalse(worn.Guest.IsOnIce(onClearIce));
                if (!isTheHosts)
                    Leave(worn);
            }

            // 2. Unworn in bag (including favourite) and Owed: still slippery on all three.
            SavedCharacter unwornBag = NewCharacter("Unworn");
            unwornBag.Bag.Put(1, new Stack(ItemKind.ThumbSkates, 1), favourite: true);
            unwornBag.Bag.Owe(new Thing(ItemKind.ThumbSkates, 2));
            Pc unworn = Joined(2, 161.5f, unwornBag);
            Assert.IsTrue(unworn.Guest.IsOnIce(onStrip));
            Assert.IsTrue(unworn.Guest.IsOnIce(onIce));
            Assert.IsTrue(unworn.Guest.IsOnIce(onClearIce));

            Assert.IsTrue(Slippery.IsUnder(truth, host.Ice, onClearIce, bag: null));
            Assert.IsTrue(Slippery.IsUnder(truth, host.Ice, onClearIce, unwornBag.Bag));
            Assert.IsFalse(Slippery.IsUnder(truth, host.Ice, onClearIce, WearingAccessory(ItemKind.ThumbSkates).Bag));
        }

        [Test]
        public void ParasolHatHalvesFreeFallOnlyWhenWornAndHoldingUp([Values] bool isTheHosts)
        {
            foreach (bool hidden in new[] { false, true })
            {
                Pc worn = isTheHosts
                    ? JoinedHere(1, 160.5f, WearingAccessory(ItemKind.ParasolHat, hidden))
                    : Joined(1, 160.5f, WearingAccessory(ItemKind.ParasolHat, hidden));
                Assert.AreEqual(10f, worn.Guest.FallLimit(20f, up: true, dashing: false, forced: false));
                Assert.AreEqual(20f, worn.Guest.FallLimit(20f, up: false, dashing: false, forced: false));
                Assert.AreEqual(20f, worn.Guest.FallLimit(20f, up: true, dashing: true, forced: false));
                Assert.AreEqual(20f, worn.Guest.FallLimit(20f, up: true, dashing: false, forced: true));
                if (!isTheHosts)
                    Leave(worn);
            }

            SavedCharacter unwornBag = NewCharacter("Unworn");
            unwornBag.Bag.Put(1, new Stack(ItemKind.ParasolHat, 1), favourite: true);
            unwornBag.Bag.Owe(new Thing(ItemKind.ParasolHat, 2));
            Pc unworn = Joined(2, 160.5f, unwornBag);
            Assert.AreEqual(20f, unworn.Guest.FallLimit(20f, up: true, dashing: false, forced: false));
        }
    }
}
