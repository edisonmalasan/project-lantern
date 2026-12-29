using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // #99, slice 4 (second half): asking Crumb for the bun, 300 s timer, carrying it, handing over to Peg, and rewards.
    public sealed partial class WorldMessagesTests
    {
        private void WakeResident(ResidentKind who, Spot feet, int player = 9)
        {
            Pc helper = JoinedHere(player, feet.X + 0.5f, With());
            Assert.AreEqual(Refusal.None, helper.Guest.Hold(ThreadEnd.OnObject(feet), helper.Body));
            now += 0.5;
            host.Tick(now);
            host.Disconnect(player);
            pcs.Remove(helper);
            Assert.AreNotEqual(ResidentAct.Stopped, harbour.Residents.All[who].Act);
        }

        // They stay where they are: whoever has a home and stands by the lamp does not set out. The door is at 20.
        private void CrumbMovesInFarAway() => MovesInFarAway(BakerKind);

        private void MovesInFarAway(ResidentKind who)
        {
            House(20);
            Assert.AreEqual(Refusal.None, harbour.Rooms.Assign(who, OnGround(20), 22));
        }

        private void ClearPcs()
        {
            foreach (Pc pc in pcs.ToArray())
                host.Disconnect(pc.Player);
            pcs.Clear();
        }

        private void SetupPegAndCrumb(int side = 1, bool wakePeg = true)
        {
            MakeWorld(320);
            PegWorld(side, crumb: true);
            if (wakePeg)
                WakeResident(Carpenter, Cellar(side));
            WakeResident(BakerKind, Cellar(side, 105));
            Play(4);
            CrumbMovesInFarAway();
        }

        private void FreshBothByTheLamp()
        {
            MakeWorld(320);
            BothByTheLamp();
            ClearPcs();
            now = 34;
        }

        private void FreshTwoCounters()
        {
            MakeWorld(320);
            TwoCounters();
            ClearPcs();
        }

        private Refusal AskQuestSync(Pc pc, QuestWish wish)
        {
            Refusal seen = Refusal.None;
            void OnRefused(Refusal r) => seen = r;
            pc.Guest.HostRefused += OnRefused;
            pc.Guest.AskQuest(wish, pc.Body);
            if (pc.ToHost != null)
                Play(1);
            pc.Guest.HostRefused -= OnRefused;
            return seen;
        }

        private void PutPlayerAt(Pc pc, float x, float y = Ground + 0.4f)
        {
            pc.Body = new Body(x, y, pc.Body.Width, pc.Body.Height);
            host.See(pc.Player, pc.Body);
        }

        private int FindPlace(Pc pc, ItemKind kind) =>
            Enumerable.Range(1, Bag.Places - 1).FirstOrDefault(i => HostsBag(pc)[i].Kind == kind);

        private void CrumbOnlyWorld()
        {
            MakeWorld(320);
            var plan = new WorldPlan
            {
                Surface = new int[truth.Width], LayerBorder = new int[truth.Width],
                Start = OnGround(160), Belfry = new Area(1, 1, 3, 3)
            };
            plan.Finds.Add(new Find(FindKind.Lamp, OnGround(155)));
            plan.Finds.Add(new Find(FindKind.Crumb, OnGround(160)));
            objects.Put(new WorldObject(ObjectKind.Lamp, OnGround(155)));
            objects.Put(new WorldObject(ObjectKind.Crumb, OnGround(160)));
            typeof(SavedWorld).GetProperty(nameof(SavedWorld.Plan)).SetValue(harbour, plan);
            var from = typeof(WorldResidents).GetMethod("From", BindingFlags.NonPublic | BindingFlags.Static);
            typeof(SavedWorld).GetProperty(nameof(SavedWorld.Residents)).SetValue(harbour,
                from.Invoke(null, new object[] { plan, truth, objects, harbour.Rooms }));
            host = new WorldHost(harbour);
        }

        // ---- Step 1: Asking Crumb and the 300 s Host timer

        [Test]
        public void AskingCrumbGivesDirectionsAndPlacesBunInQuickBarOrBag([Values(-1, 1)] int side)
        {
            // World without Peg -> Changed, no ask.bun directions.
            CrumbOnlyWorld();
            WakeResident(BakerKind, OnGround(160));
            Play(1);
            CrumbMovesInFarAway();
            float bakerX = host.Counters(BakerKind).Value.X;
            Pc alone = Joined(1, bakerX);
            Assert.IsNull(alone.Guest.Quests.PegRight);
            Assert.AreEqual(BunStage.NotYet, alone.Guest.Quests.Bun);
            Assert.AreEqual(Refusal.Changed, AskQuestSync(alone, QuestWish.TakeBun));
            Assert.AreEqual(0, HostsBag(alone).CountOf(ItemKind.Bun));

            // Peg awake while Crumb sleeps -> TooFar, no bun.
            MakeWorld(320);
            PegWorld(side, crumb: true);
            WakeResident(Carpenter, Cellar(side));
            Pc early = Joined(2, Cellar(side, 105).X + 0.5f);
            Assert.AreEqual(Refusal.TooFar, AskQuestSync(early, QuestWish.TakeBun));
            Assert.AreEqual(BunStage.NotYet, early.Guest.Quests.Bun);

            // Crumb awake, Peg sleeps -> A asks (side + directions, quick bar slot 5 when 1..4 taken).
            SetupPegAndCrumb(side, wakePeg: false);
            float crumbX = host.Counters(BakerKind).Value.X;
            SavedCharacter aChar = With();
            for (int p = 1; p <= 4; p++)
                aChar.Bag.Put(p, new Stack(ItemKind.Brick, 1));
            Pc a = Joined(1, crumbX, aChar);
            Assert.AreEqual(BunStage.Ready, a.Guest.Quests.Bun);
            Assert.AreEqual((side < 0, 0), (a.Guest.Quests.PegRight, a.Guest.Quests.Depth));

            // Too far at 3.1 Blocks, healing NotYet, fallen TooFast.
            PutPlayerAt(a, crumbX + 3.1f);
            Assert.AreEqual(Refusal.TooFar, AskQuestSync(a, QuestWish.TakeBun));
            PutPlayerAt(a, crumbX);
            host.Hurt(a.Player, 1, HurtFrom.Boss);
            Play(0.2);
            a.Guest.Heal(a.Body);
            Play(0.2);
            Assert.AreEqual(Refusal.NotYet, AskQuestSync(a, QuestWish.TakeBun));
            a.Guest.StopHeal(a.Body);
            Play(0.2);

            Pc fallen = JoinedHere(3, crumbX, With());
            host.Hurt(3, 100, HurtFrom.Boss);
            Assert.AreEqual(Refusal.TooFast, AskQuestSync(fallen, QuestWish.TakeBun));

            // Successful TakeBun places Bun in quick bar slot 5 and sets 300 s Warm on all PCs.
            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.TakeBun));
            Assert.AreEqual(ItemKind.Bun, HostsBag(a)[5].Kind);
            Assert.AreEqual((BunStage.Warm, (int?)1), (a.Guest.Quests.Bun, a.Guest.Quests.Carrier));
            Assert.That(a.Guest.Quests.Seconds, Is.InRange(298f, 300f));
            AssertAsTold(a);

            // While A carries warm bun, A and B asking both get Changed and Quests is resent.
            Pc b = Joined(2, crumbX);
            int aQuests = a.ToGuest.Sent.Count(bytes => bytes[0] == 139);
            int bQuests = b.ToGuest.Sent.Count(bytes => bytes[0] == 139);
            Assert.AreEqual(Refusal.Changed, AskQuestSync(a, QuestWish.TakeBun));
            Assert.AreEqual(Refusal.Changed, AskQuestSync(b, QuestWish.TakeBun));
            Assert.AreEqual(aQuests + 1, a.ToGuest.Sent.Count(bytes => bytes[0] == 139));
            Assert.AreEqual(bQuests + 1, b.ToGuest.Sent.Count(bytes => bytes[0] == 139));
            Assert.AreEqual(0, HostsBag(b).CountOf(ItemKind.Bun));
        }

        [Test]
        public void WhenTheRoomIsBuiltAtCrumbsFeetTheGuestHearsOfTheBun()
        {
            FreshBothByTheLamp();
            MovesInFarAway(Carpenter);
            Pc reed = Joined(1, 150f);
            Assert.AreEqual(BunStage.NotYet, reed.Guest.Quests.Bun);
            Assert.AreEqual(ResidentAct.Waiting, Walker.Act);
            Spot feet = Walker.Feet;
            House(feet.X - 1);
            PlayUntil(() => Walker.Act == ResidentAct.Housed, 5);
            Play(0.3);
            Assert.AreEqual(feet, Walker.Feet);
            Assert.AreEqual(ResidentAct.Housed, reed.Guest.Residents[BakerKind].Act);
            Assert.AreEqual(BunStage.Ready, reed.Guest.Quests.Bun);
        }

        // Peg was found first: that is no reason to run down there, and nothing is lost by it.
        [Test]
        public void CrumbHasTheBunOnlyOnceCrumbHasARoom()
        {
            FreshBothByTheLamp();
            MovesInFarAway(Carpenter);
            Pc a = Joined(1, host.Counters(BakerKind).Value.X);
            Assert.AreEqual(BunStage.NotYet, a.Guest.Quests.Bun);
            Assert.AreEqual(Refusal.Changed, AskQuestSync(a, QuestWish.TakeBun));
            Assert.AreEqual(0, HostsBag(a).CountOf(ItemKind.Bun));

            PutPlayerAt(a, 150f);
            House(220);
            PlayUntil(() => host.Crumb.Value.Act == ResidentAct.ToRoom, 5);
            Play(0.3);
            Assert.AreEqual(BunStage.NotYet, a.Guest.Quests.Bun, "on the way is not there");
            PlayUntil(() => host.Crumb.Value.Act == ResidentAct.Housed, 20);
            Play(0.3);
            Assert.AreEqual(BunStage.Ready, a.Guest.Quests.Bun, "nobody has asked");
            PutPlayerAt(a, host.Crumb.Value.Feet.X + 0.5f);
            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.TakeBun));
            Assert.AreEqual(1, HostsBag(a).CountOf(ItemKind.Bun));
        }

        [Test]
        public void MirroredAndUnmirroredLargerWorldsGiveSideAndFiftyDepth([Values] bool mirrored)
        {
            SavedWorld made = null;
            for (ulong seed = 1; seed <= 30; seed++)
            {
                var candidate = new SavedWorld(Guid.NewGuid(), "Larger", WorldMaker.Make(seed, WorldRecipe.Larger));
                bool isMirrored = candidate.Plan.Belfry.X < candidate.Plan.Start.X;
                if (isMirrored == mirrored)
                {
                    made = candidate;
                    break;
                }
            }
            Assert.IsNotNull(made);
            harbour = made;
            truth = harbour.World;
            objects = harbour.Objects;
            loose = harbour.Loose;
            visits = harbour.Visits;
            pcs.Clear();
            now = 0;
            host = new WorldHost(harbour);

            Spot crumbSpot = harbour.Residents.Crumb.Value.Feet;
            Spot pegSpot = harbour.Residents.All[Carpenter].Feet;
            Spot lamp = harbour.Plan.Finds.Single(f => f.Kind == FindKind.Lamp && f.Spot.Y == harbour.Plan.Start.Y
                && Math.Abs(f.Spot.X - harbour.Plan.Start.X) <= 6).Spot;
            Pc player = JoinedHere(1, crumbSpot.X + 0.5f, With());
            // Before waking Crumb, PegRight and Depth (50) are already in Quests.
            Assert.AreEqual((pegSpot.X > lamp.X, 50), (player.Guest.Quests.PegRight, player.Guest.Quests.Depth));
        }

        [Test]
        public void QuickBarFullGoesToRowFullBagRefusesNoRoomAndTwoAtOnceGivesOneBun()
        {
            SetupPegAndCrumb(1, wakePeg: true);
            float crumbX = host.Counters(BakerKind).Value.X;

            // Quick bar 1..7 full -> goes into bag row place 8.
            SavedCharacter rowOnly = With();
            for (int p = 1; p < Bag.QuickPlaces; p++)
                rowOnly.Bag.Put(p, new Stack(ItemKind.Brick, 1));
            Pc a = JoinedHere(1, crumbX, rowOnly);

            // Full bag (1..47) -> NoRoom, Crumb still Ready.
            SavedCharacter fullChar = With();
            for (int p = 1; p < Bag.Places; p++)
                fullChar.Bag.Put(p, new Stack(ItemKind.Brick, 1));
            Pc full = JoinedHere(2, crumbX, fullChar);
            Assert.AreEqual(Refusal.NoRoom, AskQuestSync(full, QuestWish.TakeBun));
            Assert.AreEqual(BunStage.Ready, full.Guest.Quests.Bun);

            // Two players ask in the exact same Tick -> first gets bun, second gets Changed!
            Refusal r1 = Refusal.None, r2 = Refusal.None;
            a.Guest.HostRefused += r => r1 = r;
            full.Guest.HostRefused += r => r2 = r;
            HostsBag(full).Put(10, default); // open one slot
            a.Guest.AskQuest(QuestWish.TakeBun, a.Body);
            full.Guest.AskQuest(QuestWish.TakeBun, full.Body);
            Assert.AreEqual((Refusal.None, Refusal.Changed), (r1, r2));
            Assert.AreEqual(ItemKind.Bun, HostsBag(a)[8].Kind);
            Assert.AreEqual(0, HostsBag(full).CountOf(ItemKind.Bun));
        }

        [Test]
        public void WarmBunTurnsColdAtThreeHundredPointOneOnHostClockAcrossBagGroundAndMouse()
        {
            // 1. In a bag (favourite kept at slot 5), Host clock vs faster WorldClock.
            SetupPegAndCrumb(1, wakePeg: true);
            float crumbX = host.Counters(BakerKind).Value.X;
            SavedCharacter aChar = With();
            for (int p = 1; p <= 4; p++)
                aChar.Bag.Put(p, new Stack(ItemKind.Brick, 1));
            Pc a = Joined(1, crumbX, aChar);

            double takenAt = now;
            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.TakeBun));
            int slot = FindPlace(a, ItemKind.Bun);
            Assert.AreEqual(5, slot);
            HostsBag(a).Put(slot, new Stack(ItemKind.Bun, 1), favourite: true);

            int questPacketsBefore = a.ToGuest.Sent.Count(bytes => bytes[0] == 139);
            // World clock runs fast (300 World s) while only 60 Host s pass -> 240 s left, nothing sent!
            harbour.Clock.Passes(300);
            Play(60);
            Assert.AreEqual(questPacketsBefore, a.ToGuest.Sent.Count(bytes => bytes[0] == 139), "no 139 while time passes");
            Assert.AreEqual(ItemKind.Bun, HostsBag(a)[slot].Kind);

            // Exactly at 300.0 Host s: still warm!
            now = takenAt + 300.0;
            host.Tick(now);
            Assert.AreEqual(ItemKind.Bun, HostsBag(a)[slot].Kind);

            // At 300.1 Host s: turns ColdBun in exact same slot & keeps favourite!
            now = takenAt + 300.1;
            host.Tick(now);
            Assert.AreEqual(ItemKind.ColdBun, HostsBag(a)[slot].Kind);
            Assert.IsTrue(HostsBag(a).IsFavourite(slot));
            Play(0.2);
            Assert.AreEqual((BunStage.Cold, (int?)1), (a.Guest.Quests.Bun, a.Guest.Quests.Carrier));
            Assert.AreEqual(ItemKind.ColdBun, a.Character.Bag[slot].Kind);

            // 2. On the ground -> turns ColdBun at exact same Spot & id, synced to Guest!
            Leave(a);
            a = Joined(1, crumbX, With());
            double taken2 = now;
            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.TakeBun));
            int bunPlace = FindPlace(a, ItemKind.Bun);
            a.Guest.Throw(bunPlace, 1, crumbX + 1f, Ground + 0.4f, a.Body);
            Play(0.5);
            int looseId = loose.Ids.Single(id => loose[id].Kind == ItemKind.Bun);
            Spot groundSpot = loose.At(looseId);
            now = taken2 + 300.1;
            host.Tick(now);
            Assert.AreEqual((ItemKind.ColdBun, groundSpot), (loose[looseId].Kind, loose.At(looseId)));
            Play(0.2);
            Assert.AreEqual(ItemKind.ColdBun, a.Guest.Loose[looseId].Stack.Kind);
            Assert.AreEqual((BunStage.Cold, (int?)null), (a.Guest.Quests.Bun, a.Guest.Quests.Carrier));

            // 3. Carried by a Button Mouse -> mouse and loose both turn ColdBun, then replacing removes it from mouse!
            SetupPegAndCrumb(1, wakePeg: true);
            crumbX = host.Counters(BakerKind).Value.X;
            Pc thrower = JoinedHere(2, crumbX, With());
            Pc keeper = MouseKeeper(x: crumbX + 9f);
            IReadOnlyList<Helper> mice = CallMice(keeper);
            double taken3 = now;
            Assert.AreEqual(Refusal.None, AskQuestSync(thrower, QuestWish.TakeBun));
            int tSlot = FindPlace(thrower, ItemKind.Bun);
            now = taken3 + 298.0;
            host.Tick(now);
            thrower.Guest.Throw(tSlot, 1, crumbX + 2f, Ground + 0.4f, thrower.Body);
            Play(0.2);
            int mLooseId = loose.Ids.Single(id => loose[id].Kind == ItemKind.Bun);
            loose.MoveTo(mLooseId, OnGround((int)crumbX + 2));
            PlayUntil(() => mice.Any(m => m.Carries == ItemKind.Bun), 2.5);
            Helper carrierMouse = mice.Single(m => m.Carries == ItemKind.Bun);
            PutPlayerAt(keeper, carrierMouse.X + 13f);
            while (now < taken3 + 300.1)
                PlayATick();
            Assert.AreEqual(ItemKind.ColdBun, carrierMouse.Carries);
            Assert.AreEqual(ItemKind.ColdBun, loose[mLooseId].Kind);

            // Replacing cold bun on a mouse removes it from both mouse and loose!
            Assert.AreEqual(Refusal.None, AskQuestSync(thrower, QuestWish.TakeBun));
            Play(0.3);
            Assert.AreEqual(ItemKind.None, carrierMouse.Carries);
            Assert.IsTrue(loose[mLooseId].IsNothing);
        }

        [Test]
        public void ReplacingColdOrUncarriedBunCleansBagGroundAndMouseInOneStep()
        {
            // 1. A's ColdBun in place 3, all else 1..47 full -> A asks -> new warm Bun lies in place 3!
            SetupPegAndCrumb(1, wakePeg: true);
            float crumbX = host.Counters(BakerKind).Value.X;
            SavedCharacter aChar = With();
            for (int p = 1; p < Bag.Places; p++)
                if (p != 3)
                    aChar.Bag.Put(p, new Stack(ItemKind.Brick, 1));
            Pc a = Joined(1, crumbX, aChar);
            double t0 = now;
            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.TakeBun));
            Assert.AreEqual(ItemKind.Bun, HostsBag(a)[3].Kind);
            now = t0 + 300.1;
            host.Tick(now);
            Assert.AreEqual(ItemKind.ColdBun, HostsBag(a)[3].Kind);
            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.TakeBun));
            Assert.AreEqual(ItemKind.Bun, HostsBag(a)[3].Kind);
            Assert.That(a.Guest.Quests.Seconds, Is.InRange(298f, 300f));

            // 2. A has ColdBun, B asks -> A's ColdBun removed & synced, B has warm Bun.
            Pc b = Joined(2, crumbX);
            double t1 = now;
            now = t1 + 300.1;
            host.Tick(now);
            Assert.AreEqual(ItemKind.ColdBun, HostsBag(a)[3].Kind);
            Assert.AreEqual(Refusal.None, AskQuestSync(b, QuestWish.TakeBun));
            Play(0.3);
            Assert.IsTrue(HostsBag(a)[3].IsNothing);
            Assert.IsTrue(a.Character.Bag[3].IsNothing, "A's PC sees ColdBun removed");
            Assert.AreEqual(1, HostsBag(b).CountOf(ItemKind.Bun));

            // 3. Warm bun lies on ground with ~200 s left: full-bag A gets NoRoom and old bun stays; freeing a slot replaces it!
            int bPlace = FindPlace(b, ItemKind.Bun);
            b.Guest.Throw(bPlace, 1, crumbX + 2f, Ground + 0.4f, b.Body);
            Play(0.5);
            int looseBun = loose.Ids.Single(id => loose[id].Kind == ItemKind.Bun);
            HostsBag(a).Put(3, new Stack(ItemKind.Brick, 1)); // A's bag is now 100% full
            Play(50);
            float leftBefore = a.Guest.Quests.Seconds;
            Assert.AreEqual(Refusal.NoRoom, AskQuestSync(a, QuestWish.TakeBun));
            Assert.AreEqual(ItemKind.Bun, loose[looseBun].Kind);
            Assert.AreEqual(leftBefore, a.Guest.Quests.Seconds, 2f);

            HostsBag(a).Put(3, default);
            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.TakeBun));
            Assert.IsTrue(loose[looseBun].IsNothing, "old warm ground bun is gone");
            Assert.IsFalse(b.Guest.Loose.ContainsKey(looseBun));
            Assert.AreEqual(ItemKind.Bun, HostsBag(a)[3].Kind);
        }

        // ---- Step 2: Who carries the bun

        [Test]
        public void CarrierChangesOnThrowPickUpMouseAndSilenceWhileWalking()
        {
            SetupPegAndCrumb(1, wakePeg: true);
            float crumbX = host.Counters(BakerKind).Value.X;

            Pc c = MouseKeeper(x: crumbX + 7f);
            IReadOnlyList<Helper> mice = CallMice(c);
            Pc a = Joined(2, crumbX, With());
            SavedCharacter bChar = new SavedCharacter(Guid.NewGuid(), "B", new Bag());
            bChar.Bag.Put(1, new Stack(ItemKind.Brick, 1));
            Pc b = Joined(3, crumbX + 1f, bChar);

            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.TakeBun));
            int aSlot = FindPlace(a, ItemKind.Bun);
            Assert.AreEqual((BunStage.Warm, (int?)2), (b.Guest.Quests.Bun, b.Guest.Quests.Carrier));

            // Walking for a minute sends ZERO 139 messages!
            int bQuests = b.ToGuest.Sent.Count(bytes => bytes[0] == 139);
            for (int step = 0; step < 60; step++)
            {
                PutPlayerAt(a, crumbX + (step % 2 == 0 ? 1f : -1f));
                Play(1);
            }
            Assert.AreEqual(bQuests, b.ToGuest.Sent.Count(bytes => bytes[0] == 139));

            // A throws it -> all PCs see Carrier = null; B picks up -> B's place 2 & Carrier = 3!
            a.Guest.Throw(aSlot, 1, crumbX + 1f, Ground + 0.4f, a.Body);
            Play(0.5);
            Assert.AreEqual((BunStage.Warm, (int?)null), (a.Guest.Quests.Bun, a.Guest.Quests.Carrier));
            Assert.AreEqual((BunStage.Warm, (int?)null), (b.Guest.Quests.Bun, b.Guest.Quests.Carrier));
            int groundBun = loose.Ids.Single(id => loose[id].Kind == ItemKind.Bun);
            Assert.AreEqual(Refusal.None, Asked(b, b.Guest.PickUp(groundBun, b.Body)));
            Play(0.3);
            Assert.AreEqual(ItemKind.Bun, HostsBag(b)[2].Kind);
            Assert.AreEqual((BunStage.Warm, (int?)3), (a.Guest.Quests.Bun, a.Guest.Quests.Carrier));
            Assert.AreEqual((BunStage.Warm, (int?)3), (b.Guest.Quests.Bun, b.Guest.Quests.Carrier));

            // Late joiner D sees Carrier = 3 and accurate remaining seconds!
            Pc d = Joined(4, crumbX);
            Assert.AreEqual((BunStage.Warm, (int?)3), (d.Guest.Quests.Bun, d.Guest.Quests.Carrier));
            Assert.That(d.Guest.Quests.Seconds, Is.InRange(230f, 240f));

            // Throw onto ground, C's mouse fetches it -> all PCs see C (player 1) carries it; A asking gets Changed!
            b.Guest.Throw(2, 1, crumbX + 2f, Ground + 0.4f, b.Body);
            Play(0.3);
            int thrownId = loose.Ids.Single(id => loose[id].Kind == ItemKind.Bun);
            loose.MoveTo(thrownId, OnGround((int)crumbX + 2));
            PlayUntil(() => mice.Any(m => m.Carries == ItemKind.Bun), 5);
            Play(0.3);
            Assert.AreEqual((BunStage.Warm, (int?)c.Player), (a.Guest.Quests.Bun, a.Guest.Quests.Carrier));
            Assert.AreEqual(Refusal.Changed, AskQuestSync(a, QuestWish.TakeBun));

            // When C's mouse delivers to C's bag (or drops if full), Carrier updates properly.
            PlayUntil(() => HostsBag(c).CountOf(ItemKind.Bun) == 1, 10);
            Assert.AreEqual((BunStage.Warm, (int?)c.Player), (a.Guest.Quests.Bun, a.Guest.Quests.Carrier));

            // C throws directly to friend A via mouse -> Carrier = C while mouse flies, then A once delivered!
            int cSlot = FindPlace(c, ItemKind.Bun);
            PutPlayerAt(a, crumbX + 7f + 8f);
            c.Guest.Throw(cSlot, 1, a.Body.X, a.Body.Y, c.Body, a.Player);
            Play(0.3);
            Assert.AreEqual((BunStage.Warm, (int?)c.Player), (a.Guest.Quests.Bun, a.Guest.Quests.Carrier));
            PlayUntil(() => HostsBag(a).CountOf(ItemKind.Bun) == 1, 10);
            Play(0.3);
            Assert.AreEqual((BunStage.Warm, (int?)2), (b.Guest.Quests.Bun, b.Guest.Quests.Carrier));
        }

        [Test]
        public void PickUpAndTakeBunInSameTickAndDisconnectSaveLeaveOneBun([Values] bool pickUpFirst)
        {
            SetupPegAndCrumb(1, wakePeg: true);
            float crumbX = host.Counters(BakerKind).Value.X;

            Pc a = JoinedHere(1, crumbX, With());
            Pc b = JoinedHere(2, crumbX, With());
            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.TakeBun));
            int aSlot = FindPlace(a, ItemKind.Bun);
            a.Guest.Throw(aSlot, 1, crumbX, Ground + 0.4f, a.Body);
            int looseBun = loose.Ids.Single(id => loose[id].Kind == ItemKind.Bun);
            Play(2.0); // ThrowerWaits elapsed so A may pick up

            Refusal bRefusal = Refusal.None;
            b.Guest.HostRefused += r => bRefusal = r;
            if (pickUpFirst)
            {
                Assert.AreEqual(Refusal.None, a.Guest.PickUp(looseBun, a.Body));
                b.Guest.AskQuest(QuestWish.TakeBun, b.Body);
                Assert.AreEqual(Refusal.Changed, bRefusal);
                Assert.AreEqual((1, 0), (HostsBag(a).CountOf(ItemKind.Bun), HostsBag(b).CountOf(ItemKind.Bun)));
            }
            else
            {
                b.Guest.AskQuest(QuestWish.TakeBun, b.Body);
                Assert.AreEqual(Refusal.None, bRefusal);
                // Loose bun is gone -> A's PickUp is NothingThere!
                Assert.AreEqual(Refusal.NothingThere, a.Guest.PickUp(looseBun, a.Body));
                Assert.AreEqual((0, 1), (HostsBag(a).CountOf(ItemKind.Bun), HostsBag(b).CountOf(ItemKind.Bun)));
            }

            // Carrier falls (with Ghost friend) & wakes at lamp -> still carries bun!
            Pc holder = HostsBag(a).CountOf(ItemKind.Bun) == 1 ? a : b;
            Pc friend = holder == a ? b : a;
            host.Hurt(holder.Player, 100, HurtFrom.Boss);
            Play(1);
            Assert.AreEqual(1, HostsBag(holder).CountOf(ItemKind.Bun));
            Assert.AreEqual((BunStage.Warm, (int?)holder.Player), (friend.Guest.Quests.Bun, friend.Guest.Quests.Carrier));

            // Carrier disconnects -> bun gone, Crumb ready at once!
            host.Disconnect(holder.Player);
            Play(0.2);
            Assert.AreEqual((BunStage.Ready, (int?)null), (friend.Guest.Quests.Bun, friend.Guest.Quests.Carrier));
            Assert.AreEqual(Refusal.None, AskQuestSync(friend, QuestWish.TakeBun));

            // Save & reopen while bun on ground -> nowhere; Crumb ready!
            int fSlot = FindPlace(friend, ItemKind.Bun);
            friend.Guest.Throw(fSlot, 1, crumbX, Ground + 0.4f, friend.Body);
            Play(0.2);
            SavedCharacter staleCarry = With();
            staleCarry.Bag.Put(1, new Stack(ItemKind.Bun, 1));
            Reopen();
            pcs.Clear();
            Assert.IsEmpty(harbour.Loose.Ids.Where(id => Item.IsBun(harbour.Loose[id].Kind)));
            Pc rejoined = JoinedHere(1, crumbX, staleCarry);
            Assert.AreEqual(0, HostsBag(rejoined).CountOf(ItemKind.Bun));
            Assert.AreEqual(BunStage.Ready, rejoined.Guest.Quests.Bun);
            Assert.AreEqual(Refusal.None, AskQuestSync(rejoined, QuestWish.TakeBun));
        }

        // ---- Step 3: Handing over, Peg's 4 s pause, rewards and Owed

        [Test]
        public void HandingOverChecksReachBoundariesWakesAndFallsTime()
        {
            // 1. Taken 200 s ago while Peg sleeps -> A wakes Peg (1 Light less) and hands over; done & Peg walks after 4 s.
            SetupPegAndCrumb(1, wakePeg: false);
            float crumbX = host.Counters(BakerKind).Value.X;
            Pc a = JoinedHere(1, crumbX, With());
            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.TakeBun));
            now += 200;
            host.Tick(now);

            Spot pegSpot = Cellar(1);
            PutPlayerAt(a, pegSpot.X + 0.5f);
            Assert.AreEqual(Refusal.TooFar, AskQuestSync(a, QuestWish.GiveBun), "sleeping Peg refuses GiveBun");
            Assert.AreEqual(Refusal.None, a.Guest.Hold(ThreadEnd.OnObject(pegSpot), a.Body));
            now += 0.5;
            host.Tick(now);
            Assert.AreEqual(2, Life(1).Light);
            Assert.AreEqual(ResidentAct.ToLamp, Peg.Act);
            Assert.IsNull(a.Guest.Quests.PegRight);

            // Reach check: 3.1 Blocks away -> TooFar; 3.0 Blocks away -> done!
            (float pegPx, float pegPy) = Peg.FeetAt(now);
            PutPlayerAt(a, pegPx + 3.1f, pegPy + 1f);
            Assert.AreEqual(Refusal.TooFar, AskQuestSync(a, QuestWish.GiveBun));
            PutPlayerAt(a, pegPx + 3.0f, pegPy + 1f);
            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.GiveBun));
            Assert.AreEqual(BunStage.Done, a.Guest.Quests.Bun);
            Assert.AreEqual(0, HostsBag(a).CountOf(ItemKind.Bun));
            (pegPx, pegPy) = Peg.FeetAt(now);
            PutPlayerAt(a, pegPx, pegPy + 1f);
            Assert.AreEqual(Refusal.Changed, AskQuestSync(a, QuestWish.GiveBun));
            PutPlayerAt(a, crumbX);
            Assert.AreEqual(Refusal.Changed, AskQuestSync(a, QuestWish.TakeBun));

            // 2. Boundary 300.0 warm vs 300.1 cold on GiveBun; healing NotYet, fallen TooFast, friend throws at 200 & hands over at 390.
            SetupPegAndCrumb(1, wakePeg: true);
            crumbX = host.Counters(BakerKind).Value.X;
            Pc p1 = JoinedHere(1, crumbX, With());
            Pc p2 = JoinedHere(2, crumbX, With());

            double taken = now;
            Assert.AreEqual(Refusal.None, AskQuestSync(p1, QuestWish.TakeBun));
            now = taken + 200;
            host.Tick(now);
            (pegPx, pegPy) = Peg.FeetAt(now);
            PutPlayerAt(p2, pegPx, pegPy + 1f);
            int p1Slot = FindPlace(p1, ItemKind.Bun);
            p1.Guest.Throw(p1Slot, 1, pegPx, Ground + 0.4f, p1.Body);
            int id = loose.Ids.Single(x => loose[x].Kind == ItemKind.Bun);
            loose.MoveTo(id, OnGround(Peg.Feet.X));
            Assert.AreEqual(Refusal.None, p2.Guest.PickUp(id, p2.Body));
            now = taken + 300.0;
            host.Tick(now);
            (pegPx, pegPy) = Peg.FeetAt(now);
            PutPlayerAt(p2, pegPx, pegPy + 1f);
            // At exact 300.0 still warm! First check healing/fallen refusal before handing over.
            host.Hurt(p2.Player, 1, HurtFrom.Boss);
            p2.Guest.Heal(p2.Body);
            Assert.AreEqual(Refusal.NotYet, AskQuestSync(p2, QuestWish.GiveBun));
            p2.Guest.StopHeal(p2.Body);
            Assert.AreEqual(Refusal.None, AskQuestSync(p2, QuestWish.GiveBun));
            Assert.AreEqual(BunStage.Done, p1.Guest.Quests.Bun);

            // Separate run: Peg falls while carrying -> time runs on, TooFar while fallen; awake at 300.1 -> Changed & ColdBun.
            SetupPegAndCrumb(1, wakePeg: true);
            crumbX = host.Counters(BakerKind).Value.X;
            Pc holder = JoinedHere(1, crumbX, With());
            double t0 = now;
            Assert.AreEqual(Refusal.None, AskQuestSync(holder, QuestWish.TakeBun));
            Assert.IsTrue(host.ResidentFalls(Carpenter));
            PutPlayerAt(holder, Peg.Feet.X + 0.5f, Peg.Feet.Y + 1f);
            Assert.AreEqual(Refusal.TooFar, AskQuestSync(holder, QuestWish.GiveBun));
            now = t0 + 250;
            host.Tick(now);
            Assert.That(JoinedHere(2, crumbX, With()).Guest.Quests.Seconds, Is.InRange(49f, 51f));
            now = t0 + 300.1;
            host.Tick(now);
            Assert.AreEqual(ItemKind.ColdBun, HostsBag(holder)[FindPlace(holder, ItemKind.ColdBun)].Kind);

            SetupPegAndCrumb(1, wakePeg: true);
            crumbX = host.Counters(BakerKind).Value.X;
            Pc coldHolder = JoinedHere(1, crumbX, With());
            double t1 = now;
            Assert.AreEqual(Refusal.None, AskQuestSync(coldHolder, QuestWish.TakeBun));
            now = t1 + 300.1;
            host.Tick(now);
            (float coldPegX, float coldPegY) = Peg.FeetAt(now);
            PutPlayerAt(coldHolder, coldPegX, coldPegY + 1f);
            Assert.AreEqual(Refusal.Changed, AskQuestSync(coldHolder, QuestWish.GiveBun));
        }

        [Test]
        public void PegStopsFourSecondsAfterStepBreaksGroundBossWakeAndLampWait([Values] bool readerLeaves)
        {
            // 1. Mid-step GiveBun -> finishes that step, stands still 4.0 s, B joins at +2 s, then walks on together!
            SetupPegAndCrumb(1, wakePeg: true);
            float crumbX = host.Counters(BakerKind).Value.X;
            Pc a = JoinedHere(1, crumbX, With());
            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.TakeBun));

            // Advance until Peg is mid-step toward lamp.
            PlayUntil(() => Peg.Next.HasValue, 5);
            Spot finishSpot = Peg.Next.Value;
            double stepEnd = Peg.Since + ResidentState.StepSeconds;
            PutPlayerAt(a, finishSpot.X + 0.5f);
            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.GiveBun));

            now = stepEnd;
            host.Tick(now);
            Assert.AreEqual((finishSpot, (Spot?)null), (Peg.Feet, Peg.Next));

            // Save & open within the 4 s -> 4 s not saved, Peg walks immediately on reopen!
            Reopen();
            pcs.Clear();
            JoinedHere(1, finishSpot.X + 0.5f, With());
            host.Tick(now + 0.3);
            Assert.IsNotNull(Peg.Next, "4 s pause is not saved");

            // Fresh run for full 4.0 s pause + B joining 2 s later.
            SetupPegAndCrumb(1, wakePeg: true);
            a = JoinedHere(1, host.Counters(BakerKind).Value.X, With());
            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.TakeBun));
            PlayUntil(() => Peg.Next.HasValue, 5);
            finishSpot = Peg.Next.Value;
            stepEnd = Peg.Since + ResidentState.StepSeconds;
            PutPlayerAt(a, finishSpot.X + 0.5f);
            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.GiveBun));
            now = stepEnd;
            host.Tick(now);

            now = stepEnd + 2.0;
            host.Tick(now);
            Pc b = Connect(2, finishSpot.X + 0.5f);
            b.Guest.Join();
            Play(0.5);
            Assert.IsTrue(b.Guest.IsIn);
            Assert.IsNull(b.Guest.Residents[Carpenter].Next);
            Assert.AreEqual(finishSpot, b.Guest.Residents[Carpenter].Feet);

            now = stepEnd + 3.9;
            host.Tick(now);
            Assert.IsNull(Peg.Next);

            now = stepEnd + 4.0;
            host.Tick(now);
            Assert.IsNotNull(Peg.Next);
            Play(0.2);
            Assert.AreEqual(Peg.Feet, b.Guest.Residents[Carpenter].Feet);

            // 2. Peg waits at lamp with room ready and A standing within 3 -> sets out 14 s later (or 4 s if A leaves!).
            FreshBothByTheLamp();
            CrumbMovesInFarAway();
            House(220);
            House(190, toTheRight: false);
            Pc giver = JoinedHere(1, host.Counters(BakerKind).Value.X, With());
            Assert.AreEqual(Refusal.None, AskQuestSync(giver, QuestWish.TakeBun));
            PutPlayerAt(giver, Peg.Feet.X + 0.5f);
            double handAt = now;
            Assert.AreEqual(Refusal.None, AskQuestSync(giver, QuestWish.GiveBun));
            if (readerLeaves)
                PutPlayerAt(giver, 150f);
            host.Tick(handAt + 3.9);
            Assert.AreEqual(ResidentAct.Waiting, Peg.Act);
            host.Tick(handAt + 4.0);
            if (readerLeaves)
                Assert.AreEqual(ResidentAct.ToRoom, Peg.Act);
            else
            {
                Assert.AreEqual(ResidentAct.Waiting, Peg.Act);
                host.Tick(handAt + 13.9);
                Assert.AreEqual(ResidentAct.Waiting, Peg.Act);
                host.Tick(handAt + 14.0);
                Assert.AreEqual(ResidentAct.ToRoom, Peg.Act);
            }

            // 3. Digging ground under Peg while thanking drops immediately; fall / boss wake do not wait.
            FreshBothByTheLamp();
            CrumbMovesInFarAway();
            Pc digger = JoinedHere(1, host.Counters(BakerKind).Value.X, With());
            Assert.AreEqual(Refusal.None, AskQuestSync(digger, QuestWish.TakeBun));
            PutPlayerAt(digger, Peg.Feet.X + 0.5f);
            Assert.AreEqual(Refusal.None, AskQuestSync(digger, QuestWish.GiveBun));
            Spot underPeg = new Spot(Peg.Feet.X, Peg.Feet.Y - 1);
            for (int dx = -1; dx <= 1; dx++)
            {
                Spot hole = new Spot(Peg.Feet.X + dx, Peg.Feet.Y - 1);
                truth[hole] = default;
                host.Changed(hole);
            }
            host.Tick(now + 0.3);
            Assert.AreEqual(underPeg, Peg.Next, "starts dropping at once without waiting 4 s");
            host.Tick(now + 0.3 + ResidentState.StepSeconds);
            Assert.Less(Peg.Feet.Y, Ground, "drops immediately during 4 s thank pause");

            // Fall and boss-wake do not wait for the 4 s pause.
            SetupPegAndCrumb(1, wakePeg: true);
            Pc g2 = JoinedHere(1, host.Counters(BakerKind).Value.X, With());
            Assert.AreEqual(Refusal.None, AskQuestSync(g2, QuestWish.TakeBun));
            PutPlayerAt(g2, Peg.Feet.X + 0.5f);
            Assert.AreEqual(Refusal.None, AskQuestSync(g2, QuestWish.GiveBun));
            host.SetBoss(NearBaker(Peg.Feet.X));
            Assert.AreEqual(ResidentAct.Waiting, Peg.Act, "boss wake puts walking Peg at lamp at once without waiting 4 s");

            FreshBothByTheLamp();
            CrumbMovesInFarAway();
            Pc g3 = JoinedHere(1, host.Counters(BakerKind).Value.X, With());
            Assert.AreEqual(Refusal.None, AskQuestSync(g3, QuestWish.TakeBun));
            PutPlayerAt(g3, Peg.Feet.X + 0.5f);
            Assert.AreEqual(Refusal.None, AskQuestSync(g3, QuestWish.GiveBun));
            Assert.IsTrue(host.ResidentFalls(Carpenter));
            Assert.AreEqual(ResidentAct.Fallen, Peg.Act, "fall happens at once without waiting 4 s");
        }

        [Test]
        public void RewardPaysAllPresentIncludingFallenWithOwedAndLimitsAndSlowLine()
        {
            // 1. Three players (one Ghost), one full bag, one with 98 potions & rest full; D joins later -> nothing.
            FreshTwoCounters();
            CrumbMovesInFarAway();
            float crumbX = host.Counters(BakerKind).Value.X;
            float pegX = host.Counters(Carpenter).Value.X;

            Pc a = Joined(1, crumbX, Customer(0));
            SavedCharacter bChar = Customer(0);
            for (int p = 1; p < Bag.Places; p++)
                bChar.Bag.Put(p, new Stack(ItemKind.Brick, 1));
            Pc b = Joined(2, pegX, bChar); // 100% full

            SavedCharacter cChar = Customer(0);
            for (int p = 1; p < Bag.Places; p++)
                cChar.Bag.Put(p, p == 10 ? new Stack(ItemKind.RestPotion, 98) : new Stack(ItemKind.Brick, 1));
            Pc c = Joined(3, pegX, cChar); // 98 potions in slot 10, all else full!
            host.Hurt(3, 100, HurtFrom.Boss); // c is a Ghost!

            var rewards = new Dictionary<int, QuestReward>();
            foreach (Pc pc in new[] { a, b, c })
                pc.Guest.QuestDone += r => rewards[pc.Player] = r;

            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.TakeBun));
            PutPlayerAt(a, pegX);
            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.GiveBun));
            Play(0.5);

            // All 3 receive 60 coins; A gets 2 Rest potions (not owed); B gets 0 in bag + 2 owed; C gets 99 + 1 owed!
            Assert.AreEqual((60, 2, false), (Coins(a), HostsBag(a).CountOf(ItemKind.RestPotion), rewards[a.Player].Owed));
            Assert.AreEqual((60, 0, true), (Coins(b), HostsBag(b).CountOf(ItemKind.RestPotion), rewards[b.Player].Owed));
            Assert.AreEqual((60, 99, true), (Coins(c), HostsBag(c).CountOf(ItemKind.RestPotion), rewards[c.Player].Owed));
            Assert.AreEqual((60, 60, 60), (a.Character.Coins, b.Character.Coins, c.Character.Coins));
            Assert.AreEqual(2, b.Character.Owed.Things.Single().Count);
            Assert.AreEqual(1, c.Character.Owed.Things.Single().Count);
            Assert.AreEqual((a.Player, false), (rewards[b.Player].By, rewards[b.Player].Door));

            // Freeing one slot on B triggers TakeOwed -> 2 Rest potions move from Owed to bag!
            Assert.AreEqual(Refusal.None, Asked(b, b.Guest.Throw(1, 1, pegX, Ground + 0.4f, b.Body)));
            Play(0.5);
            Assert.AreEqual(2, b.Character.Bag.CountOf(ItemKind.RestPotion));
            Assert.IsTrue(b.Character.Owed.IsNothing);

            // Potions do NOT count toward Crumb's 5-a-day Rest potion limit!
            Assert.AreEqual(Refusal.None, Asked(a, a.Guest.OpenShop(BakerKind, a.Body)));
            Play(0.3);
            host.WhoIs(a.Player).Coins = 150;
            for (int buy = 0; buy < 5; buy++)
                Assert.AreEqual(Refusal.None, Buys(a, ItemKind.RestPotion));
            Assert.AreEqual(7, HostsBag(a).CountOf(ItemKind.RestPotion));

            // Late joiner D gets nothing and Quest stays Done across save/reopen!
            Pc d = Joined(4, crumbX, Customer(0));
            bool dGotReward = false;
            d.Guest.QuestDone += _ => dGotReward = true;
            Play(0.5);
            Assert.IsFalse(dGotReward);
            Assert.AreEqual((0, 0), (Coins(d), HostsBag(d).CountOf(ItemKind.RestPotion)));
            Reopen();
            pcs.Clear();
            Pc afterReopen = JoinedHere(1, crumbX, Customer(0));
            Assert.AreEqual(BunStage.Done, afterReopen.Guest.Quests.Bun);
            Assert.AreEqual(Refusal.Changed, AskQuestSync(afterReopen, QuestWish.TakeBun));

            // 2. Slow/lossy line at 299.9 s: reaches Host in time -> Done, or past 300.0 -> Changed/Cold; never paid twice!
            foreach (double sendAtOffset in new[] { 299.85, 299.99 })
            {
                FreshTwoCounters();
            CrumbMovesInFarAway();
                float cx = host.Counters(BakerKind).Value.X;
                float px = host.Counters(Carpenter).Value.X;
                Pc slow = Joined(1, cx, Customer(0));
                int doneCount = 0;
                slow.Guest.QuestDone += _ => doneCount++;
                double start = now;
                Assert.AreEqual(Refusal.None, AskQuestSync(slow, QuestWish.TakeBun));
                PutPlayerAt(slow, px);
                now = start + sendAtOffset;
                host.Tick(now);
                slow.Guest.AskQuest(QuestWish.GiveBun, slow.Body);
                Play(1.0);
                if (slow.Guest.Quests.Bun == BunStage.Done)
                {
                    Assert.AreEqual((1, 60, 2), (doneCount, Coins(slow), HostsBag(slow).CountOf(ItemKind.RestPotion)));
                    Assert.AreEqual(Refusal.Changed, AskQuestSync(slow, QuestWish.GiveBun));
                    Assert.AreEqual((1, 60, 2), (doneCount, Coins(slow), HostsBag(slow).CountOf(ItemKind.RestPotion)));
                }
                else
                {
                    Assert.AreEqual((0, 0, 0), (doneCount, Coins(slow), HostsBag(slow).CountOf(ItemKind.RestPotion)));
                    Assert.AreEqual(ItemKind.ColdBun, HostsBag(slow)[FindPlace(slow, ItemKind.ColdBun)].Kind);
                }
            }
        }
    }
}
