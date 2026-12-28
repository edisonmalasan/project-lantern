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
        private void WakeResident(ResidentKind who, Spot feet, int player = 4)
        {
            Pc helper = JoinedHere(player, feet.X + 0.5f, With());
            Assert.AreEqual(Refusal.None, helper.Guest.Hold(ThreadEnd.OnObject(feet), helper.Body));
            now += 0.5;
            host.Tick(now);
            Leave(helper);
            Assert.AreNotEqual(ResidentAct.Stopped, harbour.Residents.All[who].Act);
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
            float bakerX = host.Counters(BakerKind).Value.X;
            Pc alone = Joined(1, bakerX);
            Assert.IsNull(alone.Guest.Quests.PegRight);
            Assert.AreEqual(BunStage.NotYet, alone.Guest.Quests.Bun);
            Assert.AreEqual(Refusal.Changed, AskQuestSync(alone, QuestWish.TakeBun));
            Assert.AreEqual(0, HostsBag(alone).CountOf(ItemKind.Bun));

            // Peg awake while Crumb sleeps -> TooFar, no bun.
            PegWorld(side, crumb: true);
            FreePeg(side);
            Pc early = Joined(2, Cellar(side, 105).X + 0.5f);
            Assert.AreEqual(Refusal.TooFar, AskQuestSync(early, QuestWish.TakeBun));
            Assert.AreEqual(BunStage.NotYet, early.Guest.Quests.Bun);

            // Crumb awake, Peg sleeps -> A asks (side + directions, quick bar slot 5 when 1..4 taken).
            PegWorld(side, crumb: true);
            Spot bakerSpot = Cellar(side, 105);
            WakeResident(BakerKind, bakerSpot);
            Play(4); // walk to lamp
            float crumbX = host.Counters(BakerKind).Value.X;
            Assert.AreEqual(BunStage.Ready, JoinedHere(9, crumbX, With()).Guest.Quests.Bun);

            SavedCharacter aChar = With();
            for (int p = 1; p <= 4; p++)
                aChar.Bag.Put(p, new Stack(ItemKind.Brick, 1));
            Pc a = Joined(1, crumbX, aChar);
            Assert.AreEqual((side < 0, 0), (a.Guest.Quests.PegRight, a.Guest.Quests.Depth));

            // Too far at 3.1 Blocks, healing NotYet, fallen TooFast.
            PutPlayerAt(a, crumbX + 3.1f);
            Assert.AreEqual(Refusal.TooFar, AskQuestSync(a, QuestWish.TakeBun));
            PutPlayerAt(a, crumbX);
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
            PegWorld(1, crumb: true);
            WakeResident(BakerKind, Cellar(1, 105));
            FreePeg(1);
            Play(4);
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
            PegWorld(1, crumb: true);
            WakeResident(BakerKind, Cellar(1, 105));
            FreePeg(1);
            Play(4);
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
            a.Guest.Throw(bunPlace, a.Character.Bag[bunPlace].Thing, 1, crumbX + 1f, Ground + 0.4f, a.Body);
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
            PegWorld(1, crumb: true);
            WakeResident(BakerKind, Cellar(1, 105));
            FreePeg(1);
            Play(4);
            crumbX = host.Counters(BakerKind).Value.X;
            Pc thrower = Joined(2, crumbX);
            Pc keeper = MouseKeeper(x: crumbX + 2f);
            IReadOnlyList<Helper> mice = CallMice(keeper);
            double taken3 = now;
            Assert.AreEqual(Refusal.None, AskQuestSync(thrower, QuestWish.TakeBun));
            int tSlot = FindPlace(thrower, ItemKind.Bun);
            thrower.Guest.Throw(tSlot, thrower.Character.Bag[tSlot].Thing, 1, crumbX + 10f, Ground + 0.4f, thrower.Body);
            Play(0.5);
            int mLooseId = loose.Ids.Single(id => loose[id].Kind == ItemKind.Bun);
            loose.MoveTo(mLooseId, OnGround((int)crumbX + 10));
            PlayUntil(() => mice.Any(m => m.Carries == ItemKind.Bun), 5);
            Helper carrierMouse = mice.Single(m => m.Carries == ItemKind.Bun);
            now = taken3 + 300.1;
            host.Tick(now);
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
            PegWorld(1, crumb: true);
            WakeResident(BakerKind, Cellar(1, 105));
            FreePeg(1);
            Play(4);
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
            b.Guest.Throw(bPlace, b.Character.Bag[bPlace].Thing, 1, crumbX + 2f, Ground + 0.4f, b.Body);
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
    }
}
