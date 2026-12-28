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
            recipe.Station == ItemKind.Workbench && recipe.Makes.Count == 1 && recipe.Makes[0].Kind == made);

        private static SavedCharacter WearingAccessory(ItemKind kind, bool hidden = false)
        {
            SavedCharacter who = NewCharacter("Reed");
            who.Bag.Put(1, new Stack(kind, 1));
            Assert.IsTrue(who.Bag.Wear(1, kind));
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

            Assert.AreEqual((ItemGroup.Block, 2, 999, true, Rarity.Quiet),
                (item.Group, item.Stage, item.Largest, item.PlacesObject, item.Rarity));
            Assert.AreEqual((1, 1, Hold.Ground, kind, 12, true, PondHead.Shining),
                (type.Width, type.Height, type.Hold, type.Item, type.Shines, type.IsRoomLight, type.Head));
            Assert.AreEqual(kind == ItemKind.ConeLamp ? 3 : 8, Prices.Pays(new Thing(kind, 2)).Coins);

            Pc reed = Joined(1, 160.5f, With(new Stack(new Thing(kind, 2), 1)));
            Assert.IsFalse(reed.Guest.Objects.Lights.Any());
        }

        [TestCase(ItemKind.ConeLamp)]
        [TestCase(ItemKind.ShadeLamp)]
        [TestCase(ItemKind.ThumbSkates)]
        [TestCase(ItemKind.ParasolHat)]
        public void CraftingWhitewoodAndDunesFindsCoversMissingExactFavouriteFullBagFreedAndTwoPlayers(ItemKind made)
        {
            Recipe recipe = BenchRecipe(made);
            Stack[] needs = recipe.Needs.Select(need => new Stack(need.Kind, need.Count)).ToArray();
            Stands(ItemKind.Workbench, 158);

            // 1. Favourite-only stack does not count and changes nothing.
            SavedCharacter favOnly = With(needs.Skip(1).ToArray());
            favOnly.Bag.Put(20, needs[0], favourite: true);
            Pc fav = Joined(1, 159.5f, favOnly);
            Assert.AreEqual(Refusal.None, fav.Guest.Make(recipe.Number, fav.Body));
            Play(0.5);
            Assert.AreEqual(Refusal.Changed, AnswerTo(fav));
            Assert.AreEqual(0, HostsBag(fav).CountOf(made));
            Assert.AreEqual(needs[0].Count, HostsBag(fav).CountOf(needs[0].Kind));

            // 2. One ingredient short changes nothing.
            SavedCharacter oneShort = With(needs.Skip(1).ToArray());
            if (needs[0].Count > 1)
                oneShort.Bag.Add(new Stack(needs[0].Kind, needs[0].Count - 1));
            Pc almost = Joined(2, 160.5f, oneShort);
            Assert.AreEqual(Refusal.None, almost.Guest.Make(recipe.Number, almost.Body));
            Play(0.5);
            Assert.AreEqual(Refusal.Changed, AnswerTo(almost));
            Assert.AreEqual(0, HostsBag(almost).CountOf(made));

            // 3. Exact ingredients succeed cleanly.
            Pc exact = JoinedHere(3, 158.5f, With(needs));
            Assert.AreEqual(Refusal.None, exact.Guest.Make(recipe.Number, exact.Body));
            Play(0.1);
            Assert.AreEqual(1, HostsBag(exact).CountOf(made));
            foreach (Stack need in needs)
                Assert.AreEqual(0, HostsBag(exact).CountOf(need.Kind));

            // 4. Full bag where spending all exact ingredients frees room for the crafted item.
            Pc full = Joined(4, 161.5f, FullBag(0, needs));
            Assert.AreEqual(Refusal.None, full.Guest.Make(recipe.Number, full.Body));
            Play(0.5);
            Assert.AreEqual(Refusal.None, AnswerTo(full));
            Assert.AreEqual(1, HostsBag(full).CountOf(made));
            Assert.IsTrue(host.WhoIs(full.Player).Owed.IsNothing);
            foreach (Stack need in needs)
                Assert.AreEqual(0, HostsBag(full).CountOf(need.Kind));

            // 5. Two players taking the last shared ingredient from one chest: first wins, second gets Changed.
            Chest chest = ChestWith(needs[0]);
            Pc a = Joined(5, 159.5f, With(needs.Skip(1).ToArray()));
            Pc b = Joined(6, 160.5f, With(needs.Skip(1).ToArray()));
            Assert.AreEqual(Refusal.None, a.Guest.Make(recipe.Number, a.Body));
            Assert.AreEqual(Refusal.None, b.Guest.Make(recipe.Number, b.Body));
            Play(0.5);
            Assert.AreEqual((Refusal.None, Refusal.Changed), (AnswerTo(a), AnswerTo(b)));
            Assert.AreEqual((1, 0), (HostsBag(a).CountOf(made), HostsBag(b).CountOf(made)));
            Assert.AreEqual(0, chest[0].Count);
            foreach (Stack need in needs.Skip(1))
                Assert.AreEqual(need.Count, HostsBag(b).CountOf(need.Kind));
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
                        ? new Block(BlockKind.Stone, wall: WallKind.BuiltStone)
                        : new Block(BlockKind.None, wall: WallKind.BuiltStone);
                }
            var door = new Spot(158, Ground);
            truth[door] = new Block(BlockKind.None, wall: WallKind.BuiltStone);
            truth[new Spot(158, Ground + 1)] = new Block(BlockKind.None, wall: WallKind.BuiltStone);
            objects.Put(new WorldObject(ItemKind.Door, door));
            objects.Put(new WorldObject(ItemKind.Table, new Spot(164, Ground)));
            objects.Put(new WorldObject(ItemKind.Chair, new Spot(166, Ground)));

            Assert.IsFalse(RoomCheck.FromDoor(truth, objects, door, 160.5f).Report.IsRoom, "no light before placing");

            SavedCharacter who = With(new Stack(new Thing(kind, 2), 1), new Stack(ItemKind.BellPull, 1));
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
            Assert.AreEqual(162 + 1.5f, reed.Body.X, 0.01f);

            // Save, reopen, let a late friend join over PretendLine, verify lamp & light before changes, then break & replace in that reopened World.
            Reopen();
            pcs.Clear();
            Pc late = Joined(2, 160.5f, NewCharacter("Wick"));
            Assert.AreEqual(objectKind, objects[spot]?.Kind);
            Assert.AreEqual(objectKind, late.Guest.Objects[spot]?.Kind);
            Assert.Contains(LightSource.Round(spot, 12), late.Guest.Objects.Lights.ToArray());

            // Breaking gives its own Item (not Lamp), removes room light, and replacing works in the reopened World.
            Assert.AreEqual(Refusal.None, late.Guest.TakeObject(spot, late.Body));
            Play(0.3);
            Assert.IsNull(objects[spot]);
            Assert.IsNull(late.Guest.Objects[spot]);
            Assert.IsFalse(RoomCheck.FromDoor(truth, objects, door, 160.5f).Report.HasLight);
            int droppedId = late.Guest.Loose.Single(entry => entry.Value.Stack.Kind == kind).Key;
            Assert.AreEqual(Refusal.None, late.Guest.PickUp(droppedId, late.Body));
            Play(0.3);
            Assert.AreEqual(1, HostsBag(late).CountOf(kind));
            Assert.AreEqual(Refusal.None, late.Guest.PutObject(FindPlace(late, kind), spot, late.Body, Nobody));
            Play(0.3);
            Assert.AreEqual(objectKind, objects[spot]?.Kind);
            Assert.AreEqual(objectKind, late.Guest.Objects[spot]?.Kind);
            Assert.Contains(LightSource.Round(spot, 12), late.Guest.Objects.Lights.ToArray());
            Assert.IsTrue(RoomCheck.FromDoor(truth, objects, door, 160.5f).Report.HasLight);
        }

        [Test]
        public void ThumbSkatesKeepGripOnIceClearIceAndFrostGulpStripsOnOwnerPc([Values] bool isTheHosts, [Values] bool hidden)
        {
            var iceSpot = new Spot(170, Ground - 1);
            var clearIceSpot = new Spot(174, Ground - 1);
            truth[iceSpot] = new Block(BlockKind.Ice);
            truth[clearIceSpot] = new Block(BlockKind.ClearIce);
            var onStrip = new Body(162.5f, Ground + 0.4f, 0.8f, 0.8f);
            var onIce = new Body(170.5f, Ground + 0.4f, 0.8f, 0.8f);
            var onClearIce = new Body(174.5f, Ground + 0.4f, 0.8f, 0.8f);

            Pc worn = isTheHosts
                ? JoinedHere(1, 162.5f, WearingAccessory(ItemKind.ThumbSkates, hidden))
                : Joined(1, 162.5f, WearingAccessory(ItemKind.ThumbSkates, hidden));
            SavedCharacter unwornBag = NewCharacter("Unworn");
            unwornBag.Bag.Put(1, new Stack(ItemKind.ThumbSkates, 1), favourite: true);
            Pc unworn = Joined(2, 162.5f, unwornBag);

            SavedCharacter owedFull = FullBag(0);
            owedFull.Owed.Add(new Stack(ItemKind.ThumbSkates, 1));
            Pc owed = Joined(3, 162.5f, owedFull);

            int frostGulp = Mobs.Add(new MobState(MobKind.FrostGulp, 160f, Ground + 0.5f, true));
            var slide = new Slide(new Body(161.4f, Ground + 0.5f, 1.2f, 1f), true);
            slide.Passes(truth, 1);
            host.LeavesIce(frostGulp, slide);
            Play(0.3);
            Assert.IsNotEmpty(unworn.Guest.Ice);
            Assert.IsNotEmpty(owed.Guest.Ice);

            // 1. Worn (normal and hidden): full grip everywhere.
            Assert.IsFalse(worn.Guest.IsOnIce(onStrip));
            Assert.IsFalse(worn.Guest.IsOnIce(onIce));
            Assert.IsFalse(worn.Guest.IsOnIce(onClearIce));

            // 2. Unworn favourite in bag: still slippery on all three.
            Assert.IsTrue(unworn.Guest.IsOnIce(onStrip));
            Assert.IsTrue(unworn.Guest.IsOnIce(onIce));
            Assert.IsTrue(unworn.Guest.IsOnIce(onClearIce));

            // 3. Owed with a full bag: stays owed, in neither gear nor bag, and gives no grip.
            Assert.IsFalse(host.WhoIs(owed.Player).Owed.IsNothing);
            Assert.AreEqual(1, host.WhoIs(owed.Player).Owed.Things.Count(s => s.Kind == ItemKind.ThumbSkates));
            Assert.IsFalse(owedFull.Bag.IsWearing(ItemKind.ThumbSkates));
            Assert.AreEqual(0, owedFull.Bag.CountOf(ItemKind.ThumbSkates));
            Assert.IsFalse(HostsBag(owed).IsWearing(ItemKind.ThumbSkates));
            Assert.AreEqual(0, HostsBag(owed).CountOf(ItemKind.ThumbSkates));
            Assert.IsTrue(owed.Guest.IsOnIce(onStrip));
            Assert.IsTrue(owed.Guest.IsOnIce(onIce));
            Assert.IsTrue(owed.Guest.IsOnIce(onClearIce));

            Assert.IsTrue(Slippery.IsUnder(truth, host.Ice, onClearIce, bag: null));
            Assert.IsTrue(Slippery.IsUnder(truth, host.Ice, onClearIce, unwornBag.Bag));
            Assert.IsFalse(Slippery.IsUnder(truth, host.Ice, onClearIce, WearingAccessory(ItemKind.ThumbSkates).Bag));
        }

        [Test]
        public void ParasolHatHalvesFreeFallOnlyWhenWornAndHoldingUp([Values] bool isTheHosts, [Values] bool hidden)
        {
            Pc worn = isTheHosts
                ? JoinedHere(1, 160.5f, WearingAccessory(ItemKind.ParasolHat, hidden))
                : Joined(1, 160.5f, WearingAccessory(ItemKind.ParasolHat, hidden));
            Assert.AreEqual(10f, worn.Guest.FallLimit(20f, up: true, dashing: false, forced: false));
            Assert.AreEqual(20f, worn.Guest.FallLimit(20f, up: false, dashing: false, forced: false));
            Assert.AreEqual(20f, worn.Guest.FallLimit(20f, up: true, dashing: true, forced: false));
            Assert.AreEqual(20f, worn.Guest.FallLimit(20f, up: true, dashing: false, forced: true));

            SavedCharacter unwornBag = NewCharacter("Unworn");
            unwornBag.Bag.Put(1, new Stack(ItemKind.ParasolHat, 1), favourite: true);
            Pc unworn = Joined(2, 160.5f, unwornBag);
            Assert.AreEqual(20f, unworn.Guest.FallLimit(20f, up: true, dashing: false, forced: false));

            SavedCharacter owedFull = FullBag(0);
            owedFull.Owed.Add(new Stack(ItemKind.ParasolHat, 1));
            Pc owed = Joined(3, 160.5f, owedFull);
            Assert.IsFalse(host.WhoIs(owed.Player).Owed.IsNothing);
            Assert.AreEqual(1, host.WhoIs(owed.Player).Owed.Things.Count(s => s.Kind == ItemKind.ParasolHat));
            Assert.IsFalse(owedFull.Bag.IsWearing(ItemKind.ParasolHat));
            Assert.AreEqual(0, owedFull.Bag.CountOf(ItemKind.ParasolHat));
            Assert.IsFalse(HostsBag(owed).IsWearing(ItemKind.ParasolHat));
            Assert.AreEqual(0, HostsBag(owed).CountOf(ItemKind.ParasolHat));
            Assert.AreEqual(20f, owed.Guest.FallLimit(20f, up: true, dashing: false, forced: false));
        }
    }
}
