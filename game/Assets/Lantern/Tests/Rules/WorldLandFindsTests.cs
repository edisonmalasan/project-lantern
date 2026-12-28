using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // #91 last box: what the lands give (recipes, Turnip lamp and Hard Head in Slice A).
    public sealed partial class WorldMessagesTests
    {
        private int nextDash;

        private static SavedCharacter WearingHead(bool hidden = false)
        {
            SavedCharacter who = With(new Stack(ItemKind.HardHead, 1));
            Assert.IsTrue(who.Bag.Wear(10, ItemKind.HardHead));
            who.Bag.SetHidden(new WearPlace(WearKind.Accessory), hidden);
            return who;
        }

        private Pc HardHeadDasher(bool isTheHosts, float x = 160.5f, bool hidden = false)
        {
            pushes.Clear();
            nextDash = 0;
            host.MobPushed += (mob, push) => pushes.Add((mob, push));
            return isTheHosts ? JoinedHere(1, x, WearingHead(hidden)) : Joined(1, x, WearingHead(hidden));
        }

        private void DashHead(Pc pc, float? x = null, float? y = null, bool facesLeft = false, double? start = null, int? dash = null) =>
            pc.Guest.DashHead(dash ?? ++nextDash, start ?? now, x ?? pc.Body.X, y ?? pc.Body.Y, facesLeft, pc.Body);

        // ---- Turnip lamp

        [Test]
        public void TurnipLampHasItsShapeRarityPriceSourcesAndCastsNoLightInTheBag()
        {
            Item item = Item.Of(ItemKind.TurnipLamp);
            Assert.AreEqual(("Turnip lamp", ItemGroup.Block, 1, 999, true, Rarity.Quiet),
                (item.Name, item.Group, item.Stage, item.Largest, item.PlacesObject, item.Rarity));

            ObjectType type = ObjectType.Of(ObjectKind.TurnipLamp);
            Assert.AreEqual((1, 1, Hold.Ground, ItemKind.TurnipLamp, 12, true, PondHead.Shining),
                (type.Width, type.Height, type.Hold, type.Item, type.Shines, type.IsRoomLight, type.Head));

            Assert.AreEqual(3, Prices.Pays(ItemKind.TurnipLamp).Coins);
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Workbench) }, Sources.Of(ItemKind.TurnipLamp));
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Workbench), Source.Chests, Source.MobRare(MobKind.HillRam) },
                Sources.Of(ItemKind.HardHead));

            Pc carrier = Joined(1, character: With(new Stack(ItemKind.TurnipLamp, 1)));
            Assert.IsEmpty(objects.Lights);
            Assert.IsEmpty(carrier.Guest.Objects.Lights);
        }

        [TestCase(ItemKind.TurnipLamp)]
        [TestCase(ItemKind.HardHead)]
        public void CraftingLongMeadowFindsCoversMissingExactFavouriteFullBagFreedAndTwoPlayers(ItemKind made)
        {
            int recipe = RecipeFor(made);
            bool isLamp = made == ItemKind.TurnipLamp;
            Stack[] needs = isLamp
                ? new[] { new Stack(ItemKind.TurnipLantern, 1), new Stack(ItemKind.Timber, 2), new Stack(ItemKind.LampOil, 1) }
                : new[] { new Stack(ItemKind.RootHorn, 1), new Stack(ItemKind.MossWool, 4), new Stack(ItemKind.PatchCloth, 2) };

            // 1. One ingredient short (and favourite-only) changes nothing.
            Stands(ItemKind.Workbench, 158);
            SavedCharacter favOnly = With(needs.Skip(1).ToArray());
            favOnly.Bag.Put(20, needs[0], favourite: true);
            Pc reed = Joined(1, 160.5f, favOnly);
            Assert.AreEqual(Refusal.None, reed.Guest.Make(recipe, reed.Body));
            Play(0.5);
            Assert.AreEqual(Refusal.Changed, AnswerTo(reed));
            Assert.AreEqual(0, HostsBag(reed).CountOf(made));
            Assert.AreEqual(needs[0].Count, HostsBag(reed).CountOf(needs[0].Kind));

            SavedCharacter oneShort = With(needs.Skip(1).ToArray());
            if (needs[0].Count > 1)
                oneShort.Bag.Add(new Stack(needs[0].Kind, needs[0].Count - 1));
            Pc almost = Joined(2, 161.5f, oneShort);
            Assert.AreEqual(Refusal.None, almost.Guest.Make(recipe, almost.Body));
            Play(0.5);
            Assert.AreEqual(Refusal.Changed, AnswerTo(almost));
            Assert.AreEqual(0, HostsBag(almost).CountOf(made));

            // 2. Full bag with space freed by spending all exact ingredients succeeds whole.
            Pc full = Joined(3, 162.5f, FullBag(0, needs));
            Assert.AreEqual(Refusal.None, full.Guest.Make(recipe, full.Body));
            Play(0.5);
            Assert.AreEqual(Refusal.None, AnswerTo(full));
            Assert.AreEqual(1, HostsBag(full).CountOf(made));
            foreach (Stack need in needs)
                Assert.AreEqual(0, HostsBag(full).CountOf(need.Kind));

            // 3. Two players competing for the last shared ingredient in a chest: first wins, second gets Changed.
            Chest chest = ChestWith(needs[0]);
            Pc a = Joined(4, 159.5f, With(needs.Skip(1).ToArray())),
                b = Joined(5, 160.5f, With(needs.Skip(1).ToArray()));
            Assert.AreEqual(Refusal.None, a.Guest.Make(recipe, a.Body));
            Assert.AreEqual(Refusal.None, b.Guest.Make(recipe, b.Body));
            Play(0.5);
            Assert.AreEqual((Refusal.None, Refusal.Changed), (AnswerTo(a), AnswerTo(b)));
            Assert.AreEqual((1, 0), (HostsBag(a).CountOf(made), HostsBag(b).CountOf(made)));
            Assert.AreEqual(0, chest[0].Count);
            foreach (Stack need in needs.Skip(1))
                Assert.AreEqual((0, need.Count), (HostsBag(a).CountOf(need.Kind), HostsBag(b).CountOf(need.Kind)));
        }

        [Test]
        public void TurnipLampLightsWarmsCountsInRoomsAndBellPullWakesSavesAndBreaksForItself([Values] bool isTheHosts)
        {
            var spot = new Spot(162, Ground);
            Pc reed = isTheHosts
                ? JoinedHere(1, 160.5f, With(new Stack(ItemKind.TurnipLamp, 1)))
                : Joined(1, 160.5f, With(new Stack(ItemKind.TurnipLamp, 1)));
            Assert.AreEqual(Refusal.None, reed.Guest.PutObject(FindPlace(reed, ItemKind.TurnipLamp), spot, reed.Body, Nobody));
            Play(0.5);

            Assert.AreEqual(ObjectKind.TurnipLamp, objects[spot]?.Kind);
            Assert.AreEqual(ObjectKind.TurnipLamp, reed.Guest.Objects[spot]?.Kind);
            CollectionAssert.AreEqual(new[] { LightSource.Round(spot, 12) }, objects.Lights);
            Assert.IsTrue(host.WarmLamps.Any(warm => Math.Abs(warm.X - 162.5f) < 0.01f && Math.Abs(warm.Y - (Ground + 0.5f)) < 0.01f));
            Assert.AreEqual(PondHead.Shining, PondShape.FirstThing(truth, objects, new Blow(1, 1, ItemKind.PondOnAStick, ItemKind.PondOnAStick, 160.5f, Ground + 0.5f, 1, 0, now)).HasValue
                ? ObjectType.Of(objects[spot].Kind).Head : PondHead.Pond);
            Assert.IsTrue(PondShape.FirstThing(truth, objects, new Blow(1, 1, ItemKind.PondOnAStick, ItemKind.PondOnAStick, 160.5f, Ground + 0.5f, 1, 0, now)) is Spot hitSpot && hitSpot == spot);

            // BellPull strikes from its light just like Lamp.
            var pull = new BellPull(truth, objects, new Blow(1, 1, ItemKind.BellPull, ItemKind.BellPull, 160.5f, Ground + 0.5f, 1, 0, now, isBig: true),
                new[] { new Body(165.5f, Ground + 0.5f, 0.8f, 0.8f) });
            CollectionAssert.AreEqual(new[] { spot }, pull.Lamps.Select(lamp => lamp.Spot));

            // Room light check beside a Door (and no solid block overhead).
            for (int x = 158; x <= 169; x++)
                for (int y = Ground; y <= Ground + 5; y++)
                {
                    bool wall = x == 158 || x == 169 || y == Ground + 5;
                    truth[new Spot(x, y)] = wall ? new Block(BlockKind.Stone, wall: WallKind.Stone) : new Block(BlockKind.None, wall: WallKind.Stone);
                }
            var door = new Spot(158, Ground);
            truth[door] = new Block(BlockKind.None, wall: WallKind.Stone);
            truth[new Spot(158, Ground + 1)] = new Block(BlockKind.None, wall: WallKind.Stone);
            objects.Put(new WorldObject(ItemKind.Door, door));
            FoundRoom room = RoomCheck.FromDoor(truth, objects, door, 160.5f);
            Assert.IsTrue(room.Report.WallsClosed && room.Report.HasLight, "Turnip lamp counts as room light");

            // Touched lamp wakes after falling.
            harbour.Lamps.Touch(reed.Character.Id, truth, objects[spot]);
            host.Hurt(reed.Player, 100, HurtFrom.Boss);
            Play(3.3);
            AssertStands(reed.Player, 100, 3);
            AssertAt(spot.X + 1.5f, reed.Body);

            // Save & reopen preserves TurnipLamp and late joiner sees it.
            SavedWorld saved = SavedAndOpened();
            var reopened = new WorldHost(saved);
            WorldGuest late = reopened.JoinHere(2, NewCharacter("Wick"), new Body(160.5f, Ground + 0.4f, 0.8f, 0.8f));
            Assert.AreEqual(ObjectKind.TurnipLamp, saved.Objects[spot]?.Kind);
            Assert.AreEqual(ObjectKind.TurnipLamp, late.Objects[spot]?.Kind);

            // Break for its own ItemKind.TurnipLamp and replace.
            Assert.AreEqual(Refusal.None, reed.Guest.TakeObject(spot, reed.Body));
            Play(0.5);
            Assert.IsNull(objects[spot]);
            int droppedId = loose.Ids.Single();
            Assert.AreEqual(new Stack(ItemKind.TurnipLamp, 1), loose[droppedId]);
            Assert.AreEqual(Refusal.None, reed.Guest.PickUp(droppedId, reed.Body));
            Play(0.5);
            Assert.AreEqual(1, HostsBag(reed).CountOf(ItemKind.TurnipLamp));
            Assert.AreEqual(Refusal.None, reed.Guest.PutObject(FindPlace(reed, ItemKind.TurnipLamp), spot, reed.Body, Nobody));
            Play(0.5);
            Assert.AreEqual(ObjectKind.TurnipLamp, objects[spot]?.Kind);
        }

        // ---- Hard Head

        [Test]
        public void HardHeadDashRequiresWornStandingFreshNumberPlaceAndUseTimeChecks([Values] bool isTheHosts, [Values] bool hidden)
        {
            // 1. Only in bag / favourite / Owed (not worn) -> NotInTheBag, pushes nothing.
            SavedCharacter inBagOnly = With();
            inBagOnly.Bag.Put(10, new Stack(ItemKind.HardHead, 1), favourite: true);
            inBagOnly.Owed.Add(new Stack(ItemKind.HardHead, 1));
            pushes.Clear();
            nextDash = 0;
            host.MobPushed += (mob, push) => pushes.Add((mob, push));
            Pc unworn = Joined(2, 160.5f, inBagOnly);
            int mob = Dummy(162.5f);
            Play(0.1);
            DashHead(unworn);
            Play(0.3);
            Assert.AreEqual(Refusal.NotInTheBag, AnswerTo(unworn));
            Assert.IsEmpty(pushes);

            // 2. Worn (including hidden) -> succeeds; replay dash number -> AlreadyAnswered; far place -> TooFar; rejoin resets dash number.
            nextDash = 0;
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, WearingHead(hidden)) : Joined(1, 160.5f, WearingHead(hidden));
            var refused = new List<Refusal>();
            reed.Guest.HostRefused += refused.Add;
            Play(0.1);
            DashHead(reed, dash: 1);
            Play(0.3);
            Assert.IsEmpty(refused);
            Assert.AreEqual(1, pushes.Count);

            // Rejoin allows dash 1 again.
            if (!isTheHosts)
            {
                Play(2.0);
                Leave(reed);
                Pc back = Joined(3, 160.5f, WearingHead(hidden));
                DashHead(back, dash: 1);
                Play(0.3);
                Assert.AreEqual(Refusal.None, AnswerTo(back));
                Assert.AreEqual(2, pushes.Count);
                Leave(back);
                reed = Joined(1, 160.5f, WearingHead(hidden));
                reed.Guest.HostRefused += refused.Add;
                DashHead(reed, dash: 1);
                Play(0.3);
                Assert.IsEmpty(refused);
            }
            int expectedPushes = pushes.Count;

            // Same dash number rejected even after cooldown.
            Play(0.5);
            DashHead(reed, dash: 1);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { Refusal.AlreadyAnswered }, refused);
            Assert.AreEqual(expectedPushes, pushes.Count);

            // Place beyond PlaceSlack (4f) refused.
            DashHead(reed, x: reed.Body.X + 4.5f, dash: 2);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { Refusal.AlreadyAnswered, Refusal.TooFar }, refused);
            Assert.AreEqual(expectedPushes, pushes.Count);

            // Standing required: fallen player refused (TooFast).
            Play(2.0);
            host.Hurt(reed.Player, 100, HurtFrom.Boss);
            DashHead(reed, dash: 3);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { Refusal.AlreadyAnswered, Refusal.TooFar, Refusal.TooFast }, refused);
            Assert.AreEqual(expectedPushes, pushes.Count);
        }

        [Test]
        public void HardHeadChecksUseTimeAndThirdPointThreeFiveSecondsBetweenStarts([Values] bool isTheHosts)
        {
            Pc reed = HardHeadDasher(isTheHosts);
            var refused = new List<Refusal>();
            reed.Guest.HostRefused += refused.Add;
            int mob = Dummy(162.5f);
            Play(1.2);

            // Claim up to 0.9s late (within WeaponHost.Late = 1) counts at its claimed time.
            double firstStart = now - 0.9;
            DashHead(reed, start: firstStart, dash: 1);
            Play(0.3);
            Assert.IsEmpty(refused);
            Assert.AreEqual(1, pushes.Count);

            // Claim far ahead is clamped to clock + Ahead (0.1s), so a quick follow-up 0.2s later still falls inside 0.35s.
            Play(2.0);
            DashHead(reed, start: now + 5.0, dash: 2);
            Play(0.1);
            Assert.IsEmpty(refused);
            Assert.AreEqual(2, pushes.Count);

            // Now clock is (lastPushTime - 0.1) + 0.1 == lastStart; trying at +0.2s (even claiming +5s, clamped to +0.1s -> +0.3s total) fails < 0.35s.
            Play(0.2);
            DashHead(reed, start: now + 5.0, dash: 3);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { Refusal.TooFast }, refused);

            // Wait so time is 0.35s after lastStart (lastDashAt was at (t2+0.1); 0.35 after that -> accepted).
            Play(2.0);
            double t0 = now;
            DashHead(reed, start: t0, dash: 4);
            Play(0.3);
            Assert.AreEqual(1, refused.Count);
            Assert.AreEqual(3, pushes.Count);

            // 0.34s after t0 -> refused; 0.35s after t0 -> accepted!
            Play(2.0);
            double t3 = now;
            DashHead(reed, start: t3, dash: 5);
            Play(0.3);
            Assert.AreEqual(1, refused.Count);
            Assert.AreEqual(4, pushes.Count);

            DashHead(reed, start: t3 + 0.34, dash: 6);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { Refusal.TooFast, Refusal.TooFast }, refused);

            Play(0.1);
            DashHead(reed, start: t3 + 0.35, dash: 7);
            Play(0.3);
            // Mob cooldown is 2s, so even though dash 7 succeeded, mob won't be pushed again until 2s; check no new refusal!
            Assert.AreEqual(2, refused.Count);
        }

        [Test]
        public void HardHeadSweepsZeroPointEightAtTwentyTwoClipsAtCoverSkipsWarningsAndPushesThree([Values] bool facesLeft)
        {
            Pc reed = HardHeadDasher(true, x: 160.5f);
            float dir = facesLeft ? -1f : 1f;
            float x = reed.Body.X, y = reed.Body.Y;

            // 1. Open sweep of 3.52 (with 0.4 half-width -> 3.92 from x): hits mobInPath (2.5 away) and secondInPath (1.2 away) once each,
            // misses mobTooFar (5.0 away), skips warning Mob, large HillRam, and glass-jarred Mob.
            int mobInPath = Dummy(x + dir * 2.5f);
            int secondInPath = Dummy(x + dir * 1.2f);
            int mobTooFar = Dummy(x + dir * 5.0f);
            int mobWarning = Dummy(x + dir * 1.5f);
            Mobs.Set(mobWarning, Mobs[mobWarning].Doing(MobAct.Warns, now, x, Ground));
            int ram = Mobs.Add(new MobState(MobKind.HillRam, x + dir * 1.8f, Ground + 1f, !facesLeft));
            int inJar = Dummy(x + dir * 1.9f);
            Pc glazier = Joined(3, x, Armed(ItemKind.UnderGlass));
            Play(0.1);
            Shoot(glazier, inJar, weapon: ItemKind.UnderGlass);
            Fight(0.5);
            Assert.AreEqual(MobAct.InJar, Mobs[inJar].Act);

            int lightBefore = Life(reed.Player).Light;
            DashHead(reed, x: x, y: y, facesLeft: facesLeft);
            Play(0.2);

            Assert.AreEqual(2, pushes.Count, "both eligible small Mobs touched are pushed once each");
            CollectionAssert.AreEquivalent(new[] { mobInPath, secondInPath }, pushes.Select(p => p.Mob));
            MobPush push = pushes.Single(p => p.Mob == mobInPath).Push;
            Assert.AreEqual(!facesLeft, push.Right);
            Assert.AreEqual(dir * 3f, push.ToX - push.FromX, 1e-4f);
            Assert.AreEqual(60_000, Mobs[mobInPath].Health, "Hard Head deals no damage");
            Assert.AreEqual(lightBefore, Life(reed.Player).Light, "no Light earned");
            Assert.AreEqual(x + dir * 2.5f + dir * 3f, push.At(push.Since + MobPush.Lasts), 1e-4f);

            // 2. Cover wall stops the sweep before mobBehindWall (which an unclipped sweep would overlap) and clips push to cover.
            float x2 = 180.5f;
            WalkTo(reed, x2);
            int wallCol = facesLeft ? 177 : 183;
            Wall(wallCol, Ground, Ground + 4);
            int mobBehindWall = Dummy(facesLeft ? 176.0f : 185.0f);
            int mobBeforeWall = Dummy(facesLeft ? 179.5f : 181.5f);
            Play(2.1);
            pushes.Clear();
            DashHead(reed, x: x2, y: y, facesLeft: facesLeft);
            Play(0.2);
            MobPush clipped = pushes.Single(p => p.Mob == mobBeforeWall).Push;
            Assert.AreEqual(1, pushes.Count, "mobBehindWall is shielded by cover");
            float wallEdge = facesLeft ? wallCol + 1f : wallCol;
            Assert.AreEqual(wallEdge - dir * (Mob.Of(MobKind.Trundler).Width / 2f), clipped.ToX, 1e-4f);

            // 3. Mob already flush against cover in push direction moves nothing and invokes no MobPushed.
            int flushCol = facesLeft ? 130 : 200;
            Wall(flushCol, Ground, Ground + 4);
            float flushEdge = facesLeft ? flushCol + 1f : flushCol;
            int flushMob = Dummy(flushEdge - dir * (Mob.Of(MobKind.Trundler).Width / 2f));
            WalkTo(reed, flushEdge - dir * 2.5f);
            Play(2.1);
            pushes.Clear();
            DashHead(reed, x: reed.Body.X, y: reed.Body.Y, facesLeft: facesLeft);
            Play(0.2);
            Assert.IsEmpty(pushes, "zero-distance push fires nothing");
        }

        [Test]
        public void HardHeadSweepPassesPlatformsAndOpenDoorsStopsAtShutDoorAndSharesPushEveryWithWallJelly()
        {
            Pc reed = HardHeadDasher(true, x: 160.5f);
            int friendMob = Dummy(161.6f);

            // Platform in sweep does NOT stop the dash; shut Door at 166 DOES stop sweep for Mob at 166.8 unless opened!
            truth[new Spot(162, Ground)] = new Block(BlockKind.Timber, BlockShape.Platform);
            for (int y = Ground + 2; y <= Ground + 5; y++)
                Wall(165, y, y);
            objects.Put(new WorldObject(ItemKind.Door, new Spot(165, Ground)));
            int behindDoor = Dummy(166.5f);

            Play(0.1);
            DashHead(reed, x: reed.Body.X, y: reed.Body.Y, facesLeft: false);
            Play(0.2);
            // Only friendMob pushed (past Platform at 162, stopped at shut door at 165 before behindDoor at 166.5)!
            Assert.AreEqual(new[] { friendMob }, pushes.Select(p => p.Mob).ToArray());
            // Push of friendMob at 163.5 clips against shut door at 165 (edge 165 - width/2 = 165 - 0.8 = 164.2)!
            Assert.AreEqual(164.2f, pushes.Single().Push.ToX, 1e-4f);

            // Open the door (walking in reach first) within 2 s -> friendMob STILL on WallJelly.PushEvery cooldown (NOT pushed!), behindDoor IS pushed!
            WalkTo(reed, 163.0f);
            Assert.AreEqual(Refusal.None, reed.Guest.UseDoor(new Spot(165, Ground), true, reed.Body));
            Play(1.5);
            Assert.IsFalse(objects.IsShutDoor(new Spot(165, Ground)), "door should be open");
            pushes.Clear();
            DashHead(reed, x: 163.0f, y: reed.Body.Y, facesLeft: false);
            Play(0.2);
            Assert.AreEqual(new[] { behindDoor }, pushes.Select(p => p.Mob).ToArray());

            // Stay There (WallJelly) hits behindDoor within 2s -> cannot push; after 2s from Hard Head push -> WallJelly pushes!
            Pc shooter = Shooter(x: 164.5f, player: 2);
            pushes.Clear();
            Shoot(shooter, behindDoor);
            Assert.IsEmpty(pushes, "Hard Head spent WallJelly.PushEvery for 2 s");

            Play(2.0);
            pushes.Clear();
            Shoot(shooter, behindDoor);
            Assert.AreEqual(1, pushes.Count, "WallJelly pushes again at 2 s");

            // And vice versa: WallJelly push blocks Hard Head within 2 s, allows at 2.0 s.
            Play(0.5);
            pushes.Clear();
            DashHead(reed, x: 163.0f, y: reed.Body.Y, facesLeft: false);
            Play(0.2);
            Assert.IsEmpty(pushes, "WallJelly push blocks Hard Head within 2 s");

            Play(1.6);
            pushes.Clear();
            DashHead(reed, x: 163.0f, y: reed.Body.Y, facesLeft: false);
            Play(0.2);
            Assert.AreEqual(new[] { behindDoor }, pushes.Select(p => p.Mob).ToArray());
        }
    }
}
