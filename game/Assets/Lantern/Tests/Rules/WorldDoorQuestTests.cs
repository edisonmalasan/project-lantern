using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // #99, slice 5: Peg marks the door, takes it down when asked, finishes when a Door is hung there, and pays pots + coins.
    public sealed partial class WorldMessagesTests
    {
        private void MoveResidentsIntoTwoRooms()
        {
            FreshBothByTheLamp();
            House(220);
            House(190, toTheRight: false);
            now += 1;
            host.Tick(now);
            now += 10;
            host.Tick(now);
            Assert.AreEqual(ResidentAct.Housed, host.Crumb.Value.Act);
            Assert.AreEqual(ResidentAct.Housed, Peg.Act);
            Assert.AreEqual(OnGround(190), harbour.Quests.Mark);
        }

        private static bool NeedsDoorFrameHelp(Pc pc) =>
            pc.Guest.Quests.Mark is Spot mark && !pc.Guest.Quests.DoorDone
            && pc.Guest.Objects[mark]?.Kind != ObjectKind.Door && pc.Body.Reaches(mark);

        [Test]
        public void AskingAboutDoorTakesMarkedDoorDownOnceAndOnlyWhileHoused()
        {
            // 1. At the lamp -> no mark; ask Door -> Changed & state re-sent.
            FreshBothByTheLamp();
            Pc a = Joined(1, 211.5f, Customer(0));
            Assert.IsNull(a.Guest.Quests.Mark);
            int qBefore = a.ToGuest.Sent.Count(b => b[0] == 139);
            Assert.AreEqual(Refusal.Changed, AskQuestSync(a, QuestWish.Door));
            Assert.AreEqual(qBefore + 1, a.ToGuest.Sent.Count(b => b[0] == 139));
            Assert.IsNull(a.Guest.Quests.Mark);

            // 2. Walking ToRoom -> still Changed.
            PutPlayerAt(a, 150f);
            House(220);
            House(190, toTheRight: false);
            now += 1;
            host.Tick(now);
            Assert.AreEqual(ResidentAct.ToRoom, Peg.Act);
            (float px, float py) = Peg.FeetAt(now);
            PutPlayerAt(a, px, py + 1f);
            Assert.AreEqual(Refusal.Changed, AskQuestSync(a, QuestWish.Door));

            // 3. Housed in 190 -> all PCs see mark at (190, Ground); nobody asks for an hour -> door stays, no help.
            now += 10;
            host.Tick(now);
            Assert.AreEqual(ResidentAct.Housed, Peg.Act);
            Spot mark = OnGround(190);
            Pc b = Joined(2, 188.5f, Customer(0));
            Assert.AreEqual(mark, a.Guest.Quests.Mark);
            Assert.AreEqual(mark, b.Guest.Quests.Mark);
            harbour.Clock.Passes(WorldClock.DayLasts / 2);
            now += 1;
            host.Tick(now);
            Assert.AreEqual(ObjectKind.Door, objects[mark]?.Kind);
            Assert.IsFalse(harbour.Quests.DoorDone);
            Assert.IsFalse(NeedsDoorFrameHelp(b));

            // 4. Healing -> NotYet; too far -> TooFar; fallen -> TooFast.
            (px, py) = Peg.FeetAt(now);
            PutPlayerAt(a, px + 6f, py + 1f);
            Assert.AreEqual(Refusal.TooFar, AskQuestSync(a, QuestWish.Door));
            PutPlayerAt(a, px, py + 1f);
            host.Hurt(a.Player, 1, HurtFrom.Boss);
            Play(0.3);
            a.Guest.Heal(a.Body);
            Play(0.15);
            Assert.AreEqual(Refusal.NotYet, AskQuestSync(a, QuestWish.Door));
            a.Guest.StopHeal(a.Body);
            Play(0.3);
            Pc c = Joined(3, px, Customer(0));
            host.Hurt(c.Player, 100, HurtFrom.Boss);
            Assert.AreEqual(Refusal.TooFast, AskQuestSync(c, QuestWish.Door));

            // 5. A and B ask in the same Tick -> door falls once at mark, room is open, Peg stays, both see help.door_frame.
            Opens(b, mark);
            PutPlayerAt(b, px, py + 1f);
            var aRef = new List<Refusal>();
            var bRef = new List<Refusal>();
            a.Guest.HostRefused += aRef.Add;
            b.Guest.HostRefused += bRef.Add;
            a.Guest.AskQuest(QuestWish.Door, a.Body);
            b.Guest.AskQuest(QuestWish.Door, b.Body);
            Play(1);
            Assert.AreEqual(Refusal.None, aRef.SingleOrDefault(Refusal.None));
            Assert.AreEqual(Refusal.None, bRef.SingleOrDefault(Refusal.None));
            Assert.IsNull(objects[mark]);
            Assert.IsNull(a.Guest.Objects[mark]);
            Assert.IsNull(b.Guest.Objects[mark]);
            int doorId = loose.Ids.Single(id => loose[id].Kind == ItemKind.Door);
            Assert.AreEqual(mark, loose.At(doorId));
            Assert.AreEqual((true, ResidentAct.Housed, false),
                (harbour.Rooms.HomeOf(Carpenter).HasValue, Peg.Act, b.Guest.IsDoorWatched));
            Assert.IsTrue(NeedsDoorFrameHelp(a), "empty frame within reach even with no door in bag");
            Assert.AreEqual(mark, a.Guest.Quests.Mark);

            // 6. Asking again while door is already off -> None (only line), still one loose door.
            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.Door));
            Assert.AreEqual(1, loose.Ids.Count(id => loose[id].Kind == ItemKind.Door));

            // 7. Room loses footing and Peg falls -> returns to lamp (Waiting) while Mark stays -> Door at lamp returns Changed.
            MoveResidentsIntoTwoRooms();
            for (int rx = 180; rx <= 189; rx++)
            for (int ry = Ground; ry <= Ground + 2; ry++)
                truth[new Spot(rx, ry)] = new Block(BlockKind.Stone);
            Assert.IsTrue(host.ResidentFalls(Carpenter));
            harbour.Clock.Passes(WorldClock.DayLasts);
            now += 1;
            host.Tick(now);
            Assert.AreEqual(ResidentAct.Waiting, Peg.Act);
            Pc atLamp = JoinedHere(1, Peg.Feet.X + 0.5f, Customer(0));
            Assert.AreEqual(Refusal.Changed, AskQuestSync(atLamp, QuestWish.Door));
            Assert.AreEqual(ObjectKind.Door, objects[OnGround(190)]?.Kind);
        }

        [Test]
        public void HangingAnyDoorAtMarkedSpotOnlyFinishesQuestAcrossSavesMovesAndRepairs()
        {
            // 1. Crooked house (two doors): Peg comes through left door 220; open/shut & other door do nothing;
            //    without ever asking Peg, take 220 down, reopen, fail while top block missing, mend & hang -> done!
            PegWorld(crumb: true);
            House(220, isDoorAtBothEnds: true);
            FreePeg();
            host.Tick(35);
            ClearPcs();
            now = 35;
            Assert.AreEqual(ResidentAct.Housed, Peg.Act);
            Spot mark = OnGround(220), otherDoor = OnGround(231);
            Assert.AreEqual(mark, harbour.Quests.Mark);

            truth[new Spot(217, Ground + 2)] = new Block(BlockKind.Stone);
            Pc a = Joined(1, 218.5f, Customer(0, new Stack(ItemKind.Door, 3), new Stack(ItemKind.Stone, 2)));
            Pc b = Joined(2, 224.5f, Customer(0, new Stack(ItemKind.Door, 1)));
            // Open and shut marked door -> nothing.
            Assert.AreEqual(Refusal.None, Asked(a, a.Guest.UseDoor(mark, true, a.Body)));
            Assert.AreEqual(Refusal.None, Asked(a, a.Guest.UseDoor(mark, false, a.Body)));
            Assert.IsFalse(harbour.Quests.DoorDone);

            // Take down & rehang the OTHER door (231) -> nothing!
            PutPlayerAt(a, 232.5f);
            Assert.AreEqual(Refusal.None, Asked(a, a.Guest.TakeObject(otherDoor, a.Body)));
            Assert.AreEqual(Refusal.None, Asked(a, a.Guest.PutObject(10, otherDoor, a.Body, Nobody)));
            Assert.IsFalse(harbour.Quests.DoorDone);
            // Hang a door at an unrelated spot (217, inside loaded chunk with stone overhead) -> nothing!
            PutPlayerAt(a, 215.5f);
            Assert.AreEqual(Refusal.None, Asked(a, a.Guest.PutObject(10, OnGround(217), a.Body, Nobody)));
            Assert.IsFalse(harbour.Quests.DoorDone);

            // Nobody asked Peg: A takes marked door 220 down; save & reopen -> mark stays, otherDoor still does nothing.
            PutPlayerAt(a, 218.5f);
            Assert.AreEqual(Refusal.None, Asked(a, a.Guest.TakeObject(mark, a.Body)));
            Assert.AreEqual((mark, false), (a.Guest.Quests.Mark, harbour.Quests.DoorDone));
            // Break block over marked frame, dig -> PutObject refused until mended!
            Spot overFrame = new Spot(mark.X, mark.Y + 2);
            Assert.AreEqual(Refusal.None, a.Guest.Dig(overFrame, a.Body));
            Play(0.5);
            Assert.AreEqual(Refusal.NothingToHoldOn, a.Guest.PutObject(10, mark, a.Body, Nobody));

            // Save & reopen while door is off and frame broken.
            Reopen();
            pcs.Clear();
            Assert.AreEqual((mark, false), (harbour.Quests.Mark, harbour.Quests.DoorDone));
            Pc a2 = Joined(1, 218.5f, Customer(0, new Stack(ItemKind.Door, 1), new Stack(ItemKind.Stone, 1), new Stack(ItemKind.Chair, 1)));
            Pc b2 = Joined(2, 232.5f, Customer(0, new Stack(ItemKind.Door, 1)));
            Assert.AreEqual(mark, a2.Guest.Quests.Mark);
            // Hang at otherDoor after reopen -> still nothing.
            Assert.AreEqual(Refusal.None, Asked(b2, b2.Guest.TakeObject(otherDoor, b2.Body)));
            Assert.AreEqual(Refusal.None, Asked(b2, b2.Guest.PutObject(10, otherDoor, b2.Body, Nobody)));
            Assert.IsFalse(harbour.Quests.DoorDone);

            // Mend block over frame, then A hangs their door (Wait: mark stays even after fall!) -> Peg falls & wakes first.
            Assert.IsTrue(host.ResidentFalls(Carpenter));
            harbour.Clock.Passes(WorldClock.DayLasts);
            now += 1;
            host.Tick(now);
            Assert.AreEqual(mark, harbour.Quests.Mark);
            Assert.AreEqual(Refusal.None, a2.Guest.Place(11, overFrame, BlockShape.Full, a2.Body, Nobody));
            Play(0.5);
            Assert.AreEqual(Refusal.None, Asked(a2, a2.Guest.PutObject(12, mark, a2.Body, Nobody)));
            Assert.IsFalse(harbour.Quests.DoorDone, "placing a Chair at mark does not finish");
            Assert.AreEqual(Refusal.None, Asked(a2, a2.Guest.TakeObject(mark, a2.Body)));
            int dSlot = FindPlace(a2, ItemKind.Door);
            int saves = 0;
            host.ResidentChanged += () => saves++;
            Assert.AreEqual(Refusal.None, Asked(a2, a2.Guest.PutObject(dSlot, mark, a2.Body, Nobody)));
            Play(0.3);
            Assert.AreEqual(1, saves, "completion asks for save");
            Assert.IsTrue(harbour.Quests.DoorDone);
            Assert.IsNull(harbour.Quests.Mark);
            Assert.IsNull(a2.Guest.Quests.Mark);
            Assert.IsFalse(NeedsDoorFrameHelp(a2));

            // After done: take door down and hang again -> nothing, no mark, AskQuest(Door) -> Changed.
            Assert.AreEqual(Refusal.None, Asked(a2, a2.Guest.TakeObject(mark, a2.Body)));
            int looseDoor = loose.Ids.Last(id => loose[id].Kind == ItemKind.Door);
            Assert.AreEqual(Refusal.None, Asked(a2, a2.Guest.PickUp(looseDoor, a2.Body)));
            Play(0.3);
            int rehang = FindPlace(a2, ItemKind.Door);
            Assert.AreEqual(Refusal.None, Asked(a2, a2.Guest.PutObject(rehang, mark, a2.Body, Nobody)));
            Play(0.3);
            Assert.IsNull(harbour.Quests.Mark);
            Assert.AreEqual(60, Coins(a2));
            (float pegX, float pegY) = Peg.FeetAt(now);
            PutPlayerAt(a2, pegX, pegY + 1f);
            Assert.AreEqual(Refusal.Changed, AskQuestSync(a2, QuestWish.Door));

            // 2. Peg moves to another room -> mark moves to the new door; old door does nothing, new door finishes!
            MakeWorld(320);
            PegWorld(crumb: true);
            House(220);
            Pc mover = FreePeg();
            host.Tick(35);
            Assert.AreEqual(OnGround(220), harbour.Quests.Mark);
            House(190, toTheRight: false);
            truth[new Spot(225, Ground + 1)] = default;
            host.Changed(new Spot(225, Ground + 1));
            Assert.IsTrue(harbour.Rooms.Vacate(Carpenter));
            Assert.IsTrue(host.ResidentFalls(Carpenter));
            harbour.Clock.Passes(WorldClock.DayLasts);
            host.Tick(36);
            host.Tick(37);
            host.Tick(55);
            now = 55;
            Assert.AreEqual(ResidentAct.Housed, Peg.Act);
            Assert.AreEqual(OnGround(190), harbour.Quests.Mark);
            Assert.AreEqual(OnGround(190), mover.Guest.Quests.Mark);
            Pc a3 = Joined(2, 218.5f, Customer(0, new Stack(ItemKind.Door, 1), new Stack(ItemKind.Door, 1)));
            Assert.AreEqual(Refusal.None, Asked(a3, a3.Guest.TakeObject(OnGround(220), a3.Body)));
            Assert.AreEqual(Refusal.None, Asked(a3, a3.Guest.PutObject(10, OnGround(220), a3.Body, Nobody)));
            Assert.IsFalse(harbour.Quests.DoorDone);
            PutPlayerAt(a3, 188.5f);
            Assert.AreEqual(Refusal.None, Asked(a3, a3.Guest.TakeObject(OnGround(190), a3.Body)));
            Assert.AreEqual(Refusal.None, Asked(a3, a3.Guest.PutObject(10, OnGround(190), a3.Body, Nobody)));
            Assert.IsTrue(harbour.Quests.DoorDone);
            Assert.IsNull(harbour.Quests.Mark);
        }

        [Test]
        public void DoorRewardGivesEachPresentThreeDistinctPlainColoursWithOwedAndConcurrentPlaceOnce()
        {
            // 1. A asks, B hangs; 4 players (C fallen Ghost with full bag, D with 1 free slot); each gets own 3 distinct
            //    plain colours (1..12) + 60 coins; full-bag Ghost still gets Reward colours & Owed -> freed slots receive exact colours!
            MoveResidentsIntoTwoRooms();
            Spot mark = OnGround(190);
            var rollSeq = new Queue<int>(new[] { 0, 0, 0, 5, 5, 5, 11, 9, 7, 3, 2, 1 });
            host.Rolls = new Rolls(n => rollSeq.Count > 0 ? rollSeq.Dequeue() % n : n - 1);

            Pc a = Joined(1, 189.5f, Customer(0));
            Pc b = Joined(2, 188.5f, Customer(0));
            Pc c = Joined(3, 185.5f, FullBag(0));
            SavedCharacter dChar = FullBag(0);
            dChar.Bag.Put(12, default); // 1 free slot -> 1 pot in bag, 2 in Owed!
            Pc d = Joined(4, 186.5f, dChar);
            host.Hurt(c.Player, 100, HurtFrom.Boss); // c is a fallen Ghost!

            var rewards = new Dictionary<int, List<QuestReward>>();
            foreach (Pc pc in new[] { a, b, c, d })
            {
                rewards[pc.Player] = new List<QuestReward>();
                pc.Guest.QuestDone += r => rewards[pc.Player].Add(r);
            }

            // A asks Peg -> door drops; A leaves door on floor, B picks it up and hangs it.
            (float pegX, float pegY) = Peg.FeetAt(now);
            PutPlayerAt(a, pegX, pegY + 1f);
            Assert.AreEqual(Refusal.None, AskQuestSync(a, QuestWish.Door));
            int looseDoor = loose.Ids.Last(id => loose[id].Kind == ItemKind.Door);
            PutPlayerAt(b, 190.5f);
            Assert.AreEqual(Refusal.None, Asked(b, b.Guest.PickUp(looseDoor, b.Body)));
            Play(0.3);
            PutPlayerAt(b, 188.5f);
            int bDoorSlot = FindPlace(b, ItemKind.Door);
            Assert.AreEqual(Refusal.None, Asked(b, b.Guest.PutObject(bDoorSlot, mark, b.Body, Nobody)));
            Play(0.5);

            Assert.IsTrue(harbour.Quests.DoorDone);
            Assert.IsNull(harbour.Quests.Mark);
            foreach (Pc pc in new[] { a, b, c, d })
            {
                Assert.AreEqual(1, rewards[pc.Player].Count, $"player {pc.Player} paid once");
                QuestReward r = rewards[pc.Player][0];
                Assert.AreEqual((b.Player, true), (r.By, r.Door));
                byte[] cols = { r.First, r.Second, r.Third };
                Assert.AreEqual(3, cols.Distinct().Count());
                Assert.IsTrue(cols.All(col => col >= 1 && col <= 12));
                Assert.AreEqual(60, Coins(pc));
                Assert.AreEqual(60, pc.Character.Coins);
            }
            // Different rolls give A and B their own distinct sets ({1,2,3} vs {6,7,8}).
            Assert.AreEqual((1, 2, 3), (rewards[1][0].First, rewards[1][0].Second, rewards[1][0].Third));
            Assert.AreEqual((6, 7, 8), (rewards[2][0].First, rewards[2][0].Second, rewards[2][0].Third));
            Assert.IsFalse(rewards[1][0].Owed);
            Assert.IsFalse(rewards[2][0].Owed);
            Assert.IsTrue(rewards[3][0].Owed);
            Assert.IsTrue(rewards[4][0].Owed);
            Assert.AreEqual(3, HostsBag(a).CountOf(ItemKind.PaintPot));
            Assert.AreEqual(0, HostsBag(c).CountOf(ItemKind.PaintPot));
            Assert.AreEqual(6, c.Character.Owed.Things.Sum(s => s.Count), "3 pots + 3 tools owed");
            Assert.AreEqual(1, HostsBag(d).CountOf(ItemKind.PaintPot));
            Assert.AreEqual(5, d.Character.Owed.Things.Sum(s => s.Count), "2 pots + 3 tools owed");
            foreach (Pc pc in new[] { a, b })
                foreach (ItemKind tool in new[] { ItemKind.Brush, ItemKind.PaintRoller, ItemKind.Scraper })
                    Assert.AreEqual(1, HostsBag(pc).CountOf(tool), $"player {pc.Player}: {tool}");

            // Freeing 3 slots on Ghost C brings exact same 3 colours from Owed into C's bag; 3 more bring the tools!
            Assert.AreEqual(Refusal.None, Asked(c, c.Guest.Throw(10, 1, c.Body.X, c.Body.Y, c.Body)));
            Assert.AreEqual(Refusal.None, Asked(c, c.Guest.Throw(11, 1, c.Body.X, c.Body.Y, c.Body)));
            Assert.AreEqual(Refusal.None, Asked(c, c.Guest.Throw(12, 1, c.Body.X, c.Body.Y, c.Body)));
            Play(0.5);
            Assert.AreEqual(3, c.Character.Bag.CountOf(ItemKind.PaintPot));
            Assert.AreEqual(3, c.Character.Owed.Things.Sum(s => s.Count));
            var cColours = Enumerable.Range(1, Bag.Places - 1)
                .Where(i => c.Character.Bag[i].Kind == ItemKind.PaintPot)
                .Select(i => c.Character.Bag[i].Thing.Colour).OrderBy(x => x).ToArray();
            CollectionAssert.AreEquivalent(new[] { rewards[3][0].First, rewards[3][0].Second, rewards[3][0].Third }, cColours);
            Assert.AreEqual(Refusal.None, Asked(c, c.Guest.Throw(13, 1, c.Body.X, c.Body.Y, c.Body)));
            Assert.AreEqual(Refusal.None, Asked(c, c.Guest.Throw(14, 1, c.Body.X, c.Body.Y, c.Body)));
            Assert.AreEqual(Refusal.None, Asked(c, c.Guest.Throw(15, 1, c.Body.X, c.Body.Y, c.Body)));
            Play(0.5);
            Assert.IsTrue(c.Character.Owed.IsNothing);
            foreach (ItemKind tool in new[] { ItemKind.Brush, ItemKind.PaintRoller, ItemKind.Scraper })
                Assert.AreEqual(1, c.Character.Bag.CountOf(tool), tool.ToString());

            // Late joiner after done gets no reward & no colours; save/reopen keeps done & null mark.
            Leave(d);
            Pc late = Joined(5, 188.5f, Customer(0));
            bool latePaid = false;
            late.Guest.QuestDone += _ => latePaid = true;
            Play(0.5);
            Assert.IsFalse(latePaid);
            Assert.AreEqual((0, 0), (Coins(late), HostsBag(late).CountOf(ItemKind.PaintPot)));
            Assert.IsTrue(late.Guest.Quests.DoorDone);
            Assert.IsNull(late.Guest.Quests.Mark);
            Reopen();
            pcs.Clear();
            Pc reopened = JoinedHere(1, 188.5f, Customer(0));
            Assert.AreEqual((true, (Spot?)null), (reopened.Guest.Quests.DoorDone, reopened.Guest.Quests.Mark));

            // 2. Concurrent slow-line test: 4 players present, 2 hang a Door at mark in the same Tick -> done once, each paid once.
            MoveResidentsIntoTwoRooms();
            Pc p1 = Joined(1, 188.5f, Customer(0, new Stack(ItemKind.Door, 1)));
            Pc p2 = Joined(2, 191.5f, Customer(0, new Stack(ItemKind.Door, 1)));
            Pc p3 = Joined(3, 185.5f, Customer(0));
            Pc p4 = Joined(4, 186.5f, Customer(0));
            Assert.AreEqual(Refusal.None, Asked(p1, p1.Guest.TakeObject(mark, p1.Body)));
            var paidCounts = new Dictionary<int, int> { [1] = 0, [2] = 0, [3] = 0, [4] = 0 };
            var ref1 = new List<Refusal>();
            var ref2 = new List<Refusal>();
            p1.Guest.HostRefused += ref1.Add;
            p2.Guest.HostRefused += ref2.Add;
            foreach (Pc p in new[] { p1, p2, p3, p4 })
                p.Guest.QuestDone += r => { if (r.Door) paidCounts[p.Player]++; };

            int s1 = FindPlace(p1, ItemKind.Door), s2 = FindPlace(p2, ItemKind.Door);
            Assert.AreEqual(Refusal.None, p1.Guest.PutObject(s1, mark, p1.Body, Nobody));
            Assert.AreEqual(Refusal.None, p2.Guest.PutObject(s2, mark, p2.Body, Nobody));
            Play(1.0);
            Assert.IsTrue(harbour.Quests.DoorDone);
            Assert.AreEqual(1, ref1.Count + ref2.Count);
            Assert.AreEqual(Refusal.Taken, ref1.Concat(ref2).Single());
            foreach (Pc p in new[] { p1, p2, p3, p4 })
            {
                Assert.AreEqual((1, 60, 3), (paidCounts[p.Player], Coins(p), HostsBag(p).CountOf(ItemKind.PaintPot)));
                foreach (ItemKind tool in new[] { ItemKind.Brush, ItemKind.PaintRoller, ItemKind.Scraper })
                    Assert.AreEqual(1, HostsBag(p).CountOf(tool), $"player {p.Player}: {tool}");
            }
        }

        [Test]
        public void LongRandomWalkOverSlicesThreeToFiveKeepsInvariants()
        {
            // Two players, slow PretendLine connection, 2,000 random requests across slices 3..5 + throwing, leaving & rejoining.
            FreshTwoCounters();
            var rng = new Random(12345);
            SavedCharacter StartChar(string name) =>
                Customer(600, new Stack(ItemKind.Button, 30), new Stack(ItemKind.Door, 2), new Stack(ItemKind.Felt, 5));

            var savedChars = new Dictionary<int, SavedCharacter> { [1] = StartChar("A"), [2] = StartChar("B") };
            var active = new Dictionary<int, Pc> { [1] = Joined(1, 210.5f, savedChars[1]), [2] = Joined(2, 210.5f, savedChars[2]) };
            var bunRewards = new Dictionary<int, int> { [1] = 0, [2] = 0 };
            var doorRewards = new Dictionary<int, int> { [1] = 0, [2] = 0 };

            void WireRewards(Pc pc)
            {
                pc.Guest.QuestDone += r =>
                {
                    if (r.Door)
                    {
                        doorRewards[pc.Player]++;
                        byte[] cols = { r.First, r.Second, r.Third };
                        Assert.AreEqual(3, cols.Distinct().Count());
                        Assert.IsTrue(cols.All(col => col >= 1 && col <= 12));
                    }
                    else
                        bunRewards[pc.Player]++;
                };
            }
            WireRewards(active[1]);
            WireRewards(active[2]);

            ItemKind[] tracked =
            {
                ItemKind.Door, ItemKind.Table, ItemKind.Chair, ItemKind.Chest, ItemKind.Bed,
                ItemKind.LampOil, ItemKind.RestPotion, ItemKind.Button, ItemKind.PaintPot
            };
            int SellPrice(ItemKind kind) => Prices.Pays(kind).Coins;
            int BuyLoss(ItemKind kind) => Prices.Sold.First(o => o.Thing.Kind == kind).Coins - SellPrice(kind);
            var validLosses = Prices.Sold.Select(o => BuyLoss(o.Thing.Kind))
                .Concat(new[]
                {
                    3 * SellPrice(ItemKind.Button) - SellPrice(ItemKind.LampOil),
                    3 * SellPrice(ItemKind.Button) - SellPrice(ItemKind.RestPotion)
                })
                .Distinct().ToArray();

            int CountInAll(ItemKind kind, out int worldNonMarkDoors)
            {
                int total = 0;
                foreach (Pc pc in active.Values)
                {
                    total += host.WhoIs(pc.Player).Bag.CountOf(kind);
                    total += host.WhoIs(pc.Player).Owed.Things.Where(s => s.Kind == kind).Sum(s => s.Count);
                }
                total += loose.Ids.Where(id => loose[id].Kind == kind).Sum(id => loose[id].Count);
                worldNonMarkDoors = kind == ItemKind.Door
                    ? objects.All.Count(o => o.Kind == ObjectKind.Door && !o.IsOfTheWorld)
                    : 0;
                return total + worldNonMarkDoors;
            }

            long ValueNow()
            {
                long v = active.Values.Sum(pc => (long)host.WhoIs(pc.Player).Coins);
                foreach (ItemKind k in tracked)
                {
                    int c = CountInAll(k, out _);
                    v += (long)c * SellPrice(k);
                }
                return v;
            }

            int TotalBuns() =>
                active.Values.Sum(pc => host.WhoIs(pc.Player).Bag.CountOf(ItemKind.Bun) + host.WhoIs(pc.Player).Bag.CountOf(ItemKind.ColdBun))
                + loose.Ids.Count(id => Item.IsBun(loose[id].Kind));

            bool MayBeBuyLoss(long deficit)
            {
                if (deficit == 0)
                    return true;
                if (deficit < 0 || deficit > 300)
                    return false;
                var ok = new bool[deficit + 1];
                ok[0] = true;
                for (int x = 1; x <= deficit; x++)
                    foreach (int step in validLosses)
                        if (x >= step && ok[x - step])
                        {
                            ok[x] = true;
                            break;
                        }
                return ok[deficit];
            }

            bool prevBunDone = harbour.Quests.BunDone;
            bool prevDoorDone = harbour.Quests.DoorDone;
            int prevPots = CountInAll(ItemKind.PaintPot, out _);
            long prevV = ValueNow();
            bool housesBuilt = false;

            void CheckStep(int step)
            {
                Assert.LessOrEqual(TotalBuns(), 1, $"at most 1 bun at req {step}");
                if (harbour.Quests.BunDone)
                    Assert.AreEqual(0, TotalBuns(), "no bun once BunDone");

                int present = active.Count;
                long questDelta = 0;
                if (!prevBunDone && harbour.Quests.BunDone)
                {
                    prevBunDone = true;
                    questDelta += 72L * present;
                }
                if (!prevDoorDone && harbour.Quests.DoorDone)
                {
                    prevDoorDone = true;
                    questDelta += 69L * present;
                }

                int potsNow = CountInAll(ItemKind.PaintPot, out _);
                Assert.GreaterOrEqual(potsNow, prevPots);
                if (!prevDoorDone)
                    Assert.AreEqual(0, potsNow);
                prevPots = potsNow;

                long vNow = ValueNow();
                long deficit = prevV + questDelta - vNow;
                Assert.IsTrue(MayBeBuyLoss(deficit), $"unexpected value delta at req {step}: deficit={deficit}, quest={questDelta}");
                prevV = vNow;

                Assert.That(bunRewards[1], Is.LessThanOrEqualTo(1));
                Assert.That(bunRewards[2], Is.LessThanOrEqualTo(1));
                Assert.That(doorRewards[1], Is.LessThanOrEqualTo(1));
                Assert.That(doorRewards[2], Is.LessThanOrEqualTo(1));
            }

            for (int req = 0; req < 2000; req++)
            {
                if (req == 250 && !housesBuilt)
                {
                    housesBuilt = true;
                    House(220);
                    House(190, toTheRight: false);
                    for (int hx = 179; hx <= 231; hx++)
                        for (int hy = Ground; hy <= Ground + 3; hy++)
                            host.Changed(new Spot(hx, hy));
                    host.ObjectsChanged(Chunk.Of(OnGround(190)));
                    host.ObjectsChanged(Chunk.Of(OnGround(220)));
                    prevV += 2L * SellPrice(ItemKind.Door);
                }
                if (req == 500)
                    harbour.Clock.Passes(WorldClock.DayLasts);

                int pId = rng.Next(1, 3);
                if (!active.TryGetValue(pId, out Pc pc))
                {
                    // Drain any in-flight packet from the other player before rejoining, keeping ledger exact.
                    Play(0.3);
                    CheckStep(req);
                    SavedCharacter rejoinChar = savedChars[pId];
                    pc = Joined(pId, Peg.Feet.X + 0.5f, rejoinChar);
                    WireRewards(pc);
                    active[pId] = pc;
                    SavedCharacter joinedChar = host.WhoIs(pId);
                    prevPots += joinedChar.Bag.CountOf(ItemKind.PaintPot)
                        + joinedChar.Owed.Things.Where(s => s.Kind == ItemKind.PaintPot).Sum(s => s.Count);
                    prevV += joinedChar.Coins + tracked.Sum(k => (long)joinedChar.Bag.CountOf(k) * SellPrice(k)
                        + (long)joinedChar.Owed.Things.Where(s => s.Kind == k).Sum(s => s.Count) * SellPrice(k));
                }
                else
                {
                    int roll = rng.Next(24);
                    Spot? mark = harbour.Quests.Mark;
                    if (roll < 2)
                    {
                        // Leave & snapshot saved character (strip bun as SaveFile does!).
                        Play(0.3);
                        CheckStep(req);
                        SavedCharacter snap = host.WhoIs(pId);
                        int leavingPots = snap.Bag.CountOf(ItemKind.PaintPot)
                            + snap.Owed.Things.Where(s => s.Kind == ItemKind.PaintPot).Sum(s => s.Count);
                        long leavingV = snap.Coins + tracked.Sum(k => (long)snap.Bag.CountOf(k) * SellPrice(k)
                            + (long)snap.Owed.Things.Where(s => s.Kind == k).Sum(s => s.Count) * SellPrice(k));
                        var bagCopy = new Bag();
                        for (int s = 1; s < Bag.Places; s++)
                            if (!snap.Bag[s].IsNothing && !Item.IsBun(snap.Bag[s].Kind))
                                bagCopy.Put(s, snap.Bag[s], snap.Bag.IsFavourite(s));
                        var nextChar = new SavedCharacter(snap.Id, snap.Name, bagCopy) { Coins = snap.Coins };
                        foreach (Stack ow in snap.Owed.Things)
                            nextChar.Owed.Add(ow);
                        savedChars[pId] = nextChar;
                        Leave(pc);
                        active.Remove(pId);
                        prevPots -= leavingPots;
                        prevV -= leavingV;
                    }
                    else if (roll < 4)
                    {
                        PutPlayerAt(pc, Peg.Feet.X + 0.5f);
                        pc.Guest.OpenShop(Carpenter, pc.Body);
                    }
                    else if (roll < 6)
                    {
                        PutPlayerAt(pc, host.Crumb.Value.Feet.X + 0.5f);
                        pc.Guest.OpenShop(BakerKind, pc.Body);
                    }
                    else if (roll == 6)
                    {
                        pc.Guest.CloseShop(pc.Body);
                    }
                    else if (roll < 9)
                    {
                        ItemKind[] buyChoices = { ItemKind.Door, ItemKind.Table, ItemKind.Chair, ItemKind.Chest, ItemKind.Bed, ItemKind.LampOil, ItemKind.RestPotion };
                        ItemKind buyKind = buyChoices[rng.Next(buyChoices.Length)];
                        pc.Guest.Buy(buyKind, pc.Body);
                    }
                    else if (roll < 11)
                    {
                        int slot = Enumerable.Range(1, Bag.Places - 1).FirstOrDefault(i =>
                            pc.Character.Bag[i].Kind is ItemKind.Button or ItemKind.Table or ItemKind.Chair or ItemKind.Chest or ItemKind.Bed or ItemKind.LampOil or ItemKind.RestPotion);
                        if (slot > 0)
                            pc.Guest.Sell(slot, 1, pc.Body);
                        else if (pc.Guest.Counter.Rows.Count > 0)
                            pc.Guest.TakeBack(pc.Guest.Counter.Rows[0], pc.Body);
                    }
                    else if (roll == 11)
                    {
                        int slot = Enumerable.Range(1, Bag.Places - 1).FirstOrDefault(i => pc.Character.Bag[i].Kind == ItemKind.Button);
                        if (slot > 0)
                            pc.Guest.Swap(slot, rng.Next(2) == 0 ? ItemKind.LampOil : ItemKind.RestPotion, pc.Body);
                    }
                    else if (roll < 14)
                    {
                        PutPlayerAt(pc, host.Crumb.Value.Feet.X + 0.5f);
                        pc.Guest.AskQuest(QuestWish.TakeBun, pc.Body);
                    }
                    else if (roll < 16)
                    {
                        PutPlayerAt(pc, Peg.Feet.X + 0.5f);
                        pc.Guest.AskQuest(QuestWish.GiveBun, pc.Body);
                    }
                    else if (roll < 18)
                    {
                        PutPlayerAt(pc, Peg.Feet.X + 0.5f);
                        pc.Guest.AskQuest(QuestWish.Door, pc.Body);
                    }
                    else if (roll == 18)
                    {
                        int slot = Enumerable.Range(1, Bag.Places - 1).FirstOrDefault(i =>
                            Item.IsBun(pc.Character.Bag[i].Kind) || pc.Character.Bag[i].Kind == ItemKind.Door);
                        if (slot > 0)
                            pc.Guest.Throw(slot, 1, pc.Body.X + 1f, pc.Body.Y, pc.Body);
                    }
                    else if (roll < 21)
                    {
                        int id = pc.Guest.Loose.Keys.FirstOrDefault(k =>
                            Item.IsBun(pc.Guest.Loose[k].Stack.Kind) || pc.Guest.Loose[k].Stack.Kind == ItemKind.Door);
                        if (id != 0)
                        {
                            PutPlayerAt(pc, pc.Guest.Loose[id].Spot.X + 0.5f);
                            pc.Guest.PickUp(id, pc.Body);
                        }
                    }
                    else if (roll == 21 && mark is Spot mTake)
                    {
                        PutPlayerAt(pc, mTake.X - 1.5f);
                        pc.Guest.TakeObject(mTake, pc.Body);
                    }
                    else if (roll == 22 && mark is Spot mHang)
                    {
                        PutPlayerAt(pc, mHang.X - 1.5f);
                        int dSlot = Enumerable.Range(1, Bag.Places - 1).FirstOrDefault(i => pc.Character.Bag[i].Kind == ItemKind.Door);
                        if (dSlot > 0)
                            pc.Guest.PutObject(dSlot, mHang, pc.Body, Nobody);
                    }
                    else if (mark is Spot mUse)
                    {
                        PutPlayerAt(pc, mUse.X - 1.5f);
                        pc.Guest.UseDoor(mUse, rng.Next(2) == 0, pc.Body);
                    }
                }

                Play(0.06);
                CheckStep(req);
            }

            // Rejoin both if away, drain lines, confirm both Quests completed, were paid, and never paid twice.
            Play(0.3);
            CheckStep(2000);
            foreach (int pId in new[] { 1, 2 })
                if (!active.ContainsKey(pId))
                    active[pId] = Joined(pId, Peg.Feet.X + 0.5f, savedChars[pId]);
            Play(1.0);
            Assert.IsTrue(harbour.Quests.BunDone);
            Assert.IsTrue(harbour.Quests.DoorDone);
            Assert.GreaterOrEqual(bunRewards[1] + bunRewards[2], 1);
            Assert.GreaterOrEqual(doorRewards[1] + doorRewards[2], 1);
            Assert.GreaterOrEqual(CountInAll(ItemKind.PaintPot, out _), 3);
            Assert.LessOrEqual(TotalBuns(), 1);
            Assert.That(bunRewards[1], Is.LessThanOrEqualTo(1));
            Assert.That(bunRewards[2], Is.LessThanOrEqualTo(1));
            Assert.That(doorRewards[1], Is.LessThanOrEqualTo(1));
            Assert.That(doorRewards[2], Is.LessThanOrEqualTo(1));
        }
    }
}
