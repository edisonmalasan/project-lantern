using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The Button Mice between the PCs (2P): what they bite off, fetch and bring. How they run is MiceTests' matter.
    public sealed partial class WorldMessagesTests
    {
        private static readonly ItemKind Screw = Mob.Of(MobKind.Trundler).Material;

        private Pc MouseKeeper(bool isTheHosts = false, float x = 160.5f) => Attacker(isTheHosts, x, ItemKind.ButtonMice, ItemKind.GrumpyBox);

        private IReadOnlyList<Helper> CallMice(Pc pc)
        {
            Swing(pc, ItemKind.ButtonMice);
            Fight(0.5);
            IReadOnlyList<Helper> mice = host.Weapons.Helpers.AllOf(pc.Player);
            Assert.AreEqual(3, mice.Count(mouse => mouse.IsOut), "three are out");
            return mice;
        }

        private static Spot OnGround(int x) => new Spot(x, Ground);

        private void AssertTheSameMice()
        {
            foreach (Pc pc in pcs)
                CollectionAssert.AreEqual(
                    host.Weapons.Helpers.All.Select(one => (one.Owner, one.Number, one.X, one.Y, one.Mood, one.Steams, one.Carries)),
                    pc.Guest.HelpersOut.Select(one => (one.Owner, (int)one.Number, one.X, one.Y, one.Mood, one.Steams, one.Carries)), $"player {pc.Player}");
        }

        // Everybody knows of what is there for them, and of nothing else.
        private void AssertTheSameThings()
        {
            foreach (Pc pc in pcs)
                CollectionAssert.AreEquivalent(
                    loose.Ids.Where(id => loose.IsThereFor(id, pc.Player) && (pc.Guest.Ground == null || pc.Guest.Ground.Has(Chunk.Of(loose.At(id)))))
                        .Select(id => (id, loose[id], loose.At(id))),
                    pc.Guest.Loose.Select(one => (one.Key, one.Value.Stack, one.Value.Spot)), $"player {pc.Player}");
        }

        private void Fill(Pc pc)
        {
            for (int place = 1; place < Bag.Places; place++)
                if (HostsBag(pc)[place].IsNothing)
                    HostsBag(pc).Put(place, new Stack(ItemKind.Felt, 1));
        }

        private void PlayUntil(Func<bool> holds, double most = 10)
        {
            for (double end = now + most; !holds(); Fight(Tick))
                Assert.Less(now, end, "It did not happen.");
        }

        // ---- Everybody sees them

        [Test]
        public void ThreeMiceComeAndEveryPcSeesEachWhereTheHostHasIt([Values] bool isTheHosts)
        {
            Pc reed = MouseKeeper(isTheHosts), friend = Joined(2, 163.5f);
            CallMice(reed);
            Move(reed, 168.5f);
            Fight(3);
            AssertTheSameMice();
            Assert.AreEqual(0, friend.Guest.Helpers[reed.Player].Number);
            Assert.AreEqual(1, friend.Guest.Helpers.Count);
            Joined(3, 163.5f);
            AssertTheSameMice();
        }

        [Test]
        public void TheOrderOfABatonIsForAllThreeAndNobodyKicksThem()
        {
            Pc reed = MouseKeeper(), friend = Joined(2, 163.5f, Armed());
            IReadOnlyList<Helper> mice = CallMice(reed);
            var refused = RefusedOf(friend);
            Blow blow = Swing(reed, ItemKind.ButtonMice);
            reed.Guest.Order(blow.Use, OnGround(166), reed.Body);
            Fight(2.5);
            foreach (Helper mouse in mice)
                Assert.AreEqual(166.5f, mouse.X, 0.1f);
            Move(friend, 165.5f);
            Blow kick = Swing(friend);
            friend.Guest.Kick(kick.Use, reed.Player, friend.Body);
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { (WeaponAsk.Kick, kick.Use, HitRefusal.NothingThere) }, refused);
        }

        [Test]
        public void TheirBatonStrikesTwiceAtTheSameMomentWithAnotherThingInTheHand()
        {
            Pc reed = Joined(1, character: With(new Stack(new Thing(ItemKind.ButtonMice, 0, Tuning.None, 0, ItemKind.StrayHand), 1)));
            int dummy = Dummy(162);
            Fight(0.3);
            for (int i = 0; i < 2; i++)
            {
                var blow = new Blow(1, ++lastUse, ItemKind.ButtonMice, ItemKind.StrayHand, reed.Body.X, reed.Body.Y, 1, 0, now, 1);
                reed.Guest.Use(blow, reed.Body);
                Hit(reed, blow, HitTarget.Mob(dummy));
            }
            Fight(0.5);
            Assert.AreEqual(2 * Weapon.StrayHand.Of(1).Damage, 60_000 - Mobs[dummy].Health);
            CollectionAssert.IsEmpty(host.Weapons.Helpers.All, "only their own swing calls them");
        }

        [Test]
        public void WhatOneTakesOrGivesIsToldAtOnceAndNotWithTheNextOfTheTen()
        {
            Pc reed = MouseKeeper(), friend = Joined(2, 163.5f);
            IReadOnlyList<Helper> mice = CallMice(reed);
            Fight(1);
            for (int x = 164; x < 170; x++)
                loose.Add(new Stack(ItemKind.Brick, 1), OnGround(x));
            ItemKind[] carried = mice.Select(mouse => mouse.Carries).ToArray();
            int told = Told(friend), soon = 0;
            double toldAt = 0;
            Fight(5, () =>
            {
                ItemKind[] before = carried;
                carried = mice.Select(mouse => mouse.Carries).ToArray();
                bool isTold = Told(friend) > told;
                if (!carried.SequenceEqual(before))
                {
                    Assert.IsTrue(isTold);
                    if (now - toldAt < 0.09)
                        soon++;
                }
                if (isTold)
                    toldAt = now;
                told = Told(friend);
            });
            Assert.Greater(soon, 0, "at least once right after they were told where the mice are");
            Assert.AreEqual(6, HostsBag(reed).CountOf(ItemKind.Brick));
        }

        [Test]
        public void EachTakesAnotherMobIfThereAreEnough()
        {
            Pc reed = MouseKeeper();
            IReadOnlyList<Helper> mice = CallMice(reed);
            int[] dummies = { Dummy(162.5f), Dummy(164.5f), Dummy(166.5f) };
            Fight(2);
            CollectionAssert.AreEquivalent(dummies.Select(one => (int?)one), mice.Select(mouse => mouse.Target));
        }

        // ---- The bites

        [Test]
        public void TheEighthBiteUnscrewsOneMaterialForTheirPlayerAloneAndNoLaterOne([Values] bool isTheHosts)
        {
            Pc reed = MouseKeeper(isTheHosts), friend = Joined(2, 163.5f);
            CallMice(reed);
            int dummy = Dummy(162.2f), bites = 0;
            var after = new Dictionary<int, int>();
            host.MobStruck += (mob, player, damage) => bites++;
            Fight(9, () => after[bites] = InAll(Screw));
            Assert.Greater(bites, 16);
            foreach (KeyValuePair<int, int> one in after)
                Assert.AreEqual(one.Key < 8 ? 0 : 1, one.Value, $"after {one.Key} bites");
            int id = loose.Ids.Single();
            Assert.AreEqual((new Stack(Screw, 1), OnGround(162)), (loose[id], loose.At(id)));
            Assert.AreEqual((true, false), (reed.Guest.Loose.ContainsKey(id), friend.Guest.Loose.ContainsKey(id)));
            AssertTheSameThings();
            host.MobTakenAway(dummy);
            Fight(3);
            Assert.AreEqual(1, HostsBag(reed).CountOf(Screw), "and then they fetch it");
        }

        // 1.4 high at the eighth bite, and then the general on foot: each bite takes 4, and it is lower from 40 and from 10 on.
        // The three may bite at the same moment, so by the end of it the general can be beaten.
        [TestCase(50, 1.4f)]
        [TestCase(38, 0.7f)]
        public void TheFurOfSevenCoatsLiesAtTheFeetItHasNow(int health, float high)
        {
            Pc reed = MouseKeeper();
            CallMice(reed);
            Coats(162.5f, health, MobAct.Goes);
            int bites = 0;
            (int Health, float High) then = default;
            host.MobStruck += (mob, player, damage) =>
            {
                if (++bites == 8)
                    then = (Mobs[mob].Health, Mobs[mob].Line.Height);
            };
            PlayUntil(() => loose.Ids.Any());
            Assert.AreEqual((health - 8 * 4, high), then);
            int id = loose.Ids.Single();
            Assert.AreEqual((new Stack(ItemKind.Fur, 1), OnGround(162)), (loose[id], loose.At(id)));
        }

        [Test]
        public void TheBitesOfTwoPlayersAreCountedApart()
        {
            Pc reed = MouseKeeper(), wick = Joined(2, 163.5f, Armed(ItemKind.ButtonMice));
            CallMice(reed);
            CallMice(wick);
            Dummy(162.2f);
            var bites = new Dictionary<int, int> { [1] = 0, [2] = 0 };
            host.MobStruck += (mob, player, damage) => bites[player]++;
            Fight(7, () => Assert.AreEqual(bites.Values.Count(many => many >= 8), InAll(Screw)));
            Assert.AreEqual(2, loose.Ids.Count());
            Assert.AreEqual((1, 1), (reed.Guest.Loose.Count, wick.Guest.Loose.Count));
        }

        [Test]
        public void ABiteThatBeatsItUnscrewsToo([Values(28, 32)] int health)
        {
            Pc reed = MouseKeeper();
            CallMice(reed);
            var got = GotBy(reed);
            int dummy = Dummy(162.2f, health);
            PlayUntil(() => !Mobs.Has(dummy));
            // What the Mob left went straight into the bag.
            Assert.AreEqual(health == 32 ? 1 : 0, loose.Ids.Count());
            Fight(0.3);
            Assert.AreEqual(1, got.Count);
        }

        [Test]
        public void WhereAHelperLeavesOnlyCoinsTheMiceUnscrewNothing([Values] bool isStill)
        {
            Pc reed = MouseKeeper();
            CallMice(reed);
            StandForTwoMinutes(reed, isStill);
            Dummy(reed.Body.X + 1.7f);
            Fight(6);
            Assert.AreEqual(isStill ? 0 : 1, InAll(Screw));
        }

        [Test]
        public void AKettleUnscrewsNothing()
        {
            Pc reed = Owner();
            CallKettle(reed);
            Dummy(162.2f);
            int butts = 0;
            host.MobStruck += (mob, player, damage) => butts++;
            Fight(30);
            Assert.GreaterOrEqual(butts, 8);
            Assert.AreEqual(0, InAll(Screw));
        }

        [Test]
        public void AGateThatStopsTheirBitesStopsTheCount()
        {
            Pc reed = MouseKeeper();
            CallMice(reed);
            Dummy(162.2f);
            bool isShut = true;
            int bites = 0;
            host.IsGuarded = (mob, from) => isShut;
            host.MobStruck += (mob, player, damage) => bites++;
            var seen = MobHitsOf(reed);
            Fight(5);
            Assert.AreEqual((0, 0), (bites, InAll(Screw)));
            Assert.IsNotEmpty(seen);
            Assert.IsTrue(seen.All(one => one.Blocked), string.Join(" ", seen));
            isShut = false;
            Fight(5, () => Assert.AreEqual(bites >= 8 ? 1 : 0, InAll(Screw)));
            Assert.Greater(bites, 8);
        }

        // ---- Fetching

        [Test]
        public void AMouseFetchesWhatLiesAboutAndEverybodySeesItCarry([Values] bool isTheHosts)
        {
            Pc reed = MouseKeeper(isTheHosts), friend = Joined(2, 163.5f);
            CallMice(reed);
            int id = loose.Add(new Stack(ItemKind.Brick, 7), OnGround(168));
            bool seen = false;
            PlayUntil(() => loose.IsCarried(id));
            Assert.AreEqual(1, host.Weapons.Helpers.All.Count(mouse => mouse.Carries == ItemKind.Brick), "one alone");
            for (double end = now + 3; !loose[id].IsNothing && now < end;)
            {
                Fight(Tick);
                seen |= friend.Guest.HelpersOut.Any(mouse => mouse.Carries == ItemKind.Brick);
                Assert.AreEqual(7, InAll(ItemKind.Brick));
            }
            Assert.IsTrue(seen);
            Fight(1);
            Assert.AreEqual((7, 0), (HostsBag(reed).CountOf(ItemKind.Brick), Owns(friend, ItemKind.Brick)));
            CollectionAssert.AreEqual(HostsBag(reed).Pack(), reed.Character.Bag.Pack());
            AssertTheSameThings();
            AssertTheSameMice();
        }

        [Test]
        public void EachMouseTakesAnotherThing()
        {
            Pc reed = MouseKeeper();
            CallMice(reed);
            for (int x = 166; x < 169; x++)
                loose.Add(new Stack(ItemKind.Brick, 1), OnGround(x));
            PlayUntil(() => loose.Ids.Count(loose.IsCarried) == 3, 2);
            Assert.AreEqual(3, host.Weapons.Helpers.All.Count(mouse => mouse.Carries == ItemKind.Brick));
            Fight(2);
            Assert.AreEqual(3, HostsBag(reed).CountOf(ItemKind.Brick));
        }

        [Test]
        public void NoTwoRunToTheSameThing()
        {
            Pc reed = MouseKeeper();
            CallMice(reed);
            // All are nearer to the first. If they all ran there, the second would be fetched only after it was brought.
            int near = loose.Add(new Stack(ItemKind.Brick, 1), OnGround(166)), far = loose.Add(new Stack(ItemKind.Brick, 1), OnGround(153));
            PlayUntil(() => loose.IsCarried(near) && loose.IsCarried(far), 5);
            Fight(3);
            Assert.AreEqual(2, HostsBag(reed).CountOf(ItemKind.Brick));
        }

        [Test]
        public void TheyLeaveWhatIsFarOrTheirPlayersOwnThrowOrHasNoRoomOrIsForAnother([Range(1, 4)] int why)
        {
            Pc reed = MouseKeeper(), friend = Joined(2, 163.5f);
            CallMice(reed);
            int id = 0;
            switch (why)
            {
                case 1:
                    id = loose.Add(new Stack(ItemKind.Brick, 1), OnGround(171));
                    break;
                case 2:
                    HostsBag(reed).Put(20, new Stack(ItemKind.Brick, 1));
                    id = loose.Throw(HostsBag(reed), 20, HostsBag(reed)[20].Thing, 1, reed.Player, now, OnGround(166));
                    break;
                case 3:
                    Fill(reed);
                    id = loose.Add(new Stack(ItemKind.Brick, 1), OnGround(166));
                    break;
                default:
                    id = loose.AddFor(friend.Player, new Stack(ItemKind.Brick, 1), OnGround(166));
                    break;
            }
            Fight(4, () => Assert.IsFalse(loose.IsCarried(id)));
            Assert.IsFalse(loose[id].IsNothing);
            if (why == 2)
                return;
            // Without the reason they take it.
            if (why == 1)
                loose.MoveTo(id, OnGround(169));
            else if (why == 3)
                HostsBag(reed).Put(20, default);
            else
                loose.Forget(friend.Player);
            Fight(4);
            Assert.AreEqual(1, HostsBag(reed).CountOf(ItemKind.Brick));
        }

        [Test]
        public void WhatAFriendThrewTheyFetch()
        {
            Pc reed = MouseKeeper(), friend = Joined(2, 163.5f, With(new Stack(ItemKind.Brick, 4)));
            CallMice(reed);
            Assert.AreEqual(Refusal.None, friend.Guest.Throw(10, 4, 165, Ground, friend.Body));
            Fight(4);
            Assert.AreEqual((4, 0), (HostsBag(reed).CountOf(ItemKind.Brick), HostsBag(friend).CountOf(ItemKind.Brick)));
        }

        [Test]
        public void AMobIsBeforeAThingAndWhatIsInTheMouthIsBroughtFirst()
        {
            Pc reed = MouseKeeper();
            CallMice(reed);
            int dummy = Dummy(162.2f);
            Fight(0.1);
            int id = loose.Add(new Stack(ItemKind.Brick, 1), OnGround(167));
            Fight(3, () => Assert.IsFalse(loose.IsCarried(id)));
            host.MobTakenAway(dummy);
            PlayUntil(() => loose.IsCarried(id));
            Dummy(168.2f);
            Fight(2);
            Assert.AreEqual(1, HostsBag(reed).CountOf(ItemKind.Brick));
        }

        [Test]
        public void OneThatFightsOrWasSentKeepsNothingFromTheOthers([Values] bool wasSent)
        {
            Pc reed = MouseKeeper();
            IReadOnlyList<Helper> mice = CallMice(reed);
            // The first alone, which is always asked first. A Mob 12 away they see only if it is marked, and an order,
            // which lasts ten seconds, makes the other two forget the mark.
            if (!wasSent)
            {
                host.Weapons.Helpers.Mark(reed.Player, Dummy(172.5f));
                mice[1].Order(OnGround(161), now);
                mice[2].Order(OnGround(161), now);
                Fight(10.5);
            }
            else
            {
                mice[0].Order(OnGround(169), now);
                Fight(2);
            }
            Assert.AreEqual((wasSent, !wasSent), (mice[0].SentTo != null, mice[0].Target != null));
            Assert.IsTrue(mice.Skip(1).All(mouse => mouse.SentTo == null && mouse.Target == null));
            loose.Add(new Stack(ItemKind.Brick, 1), OnGround(168));
            Fight(4, () => Assert.AreEqual(ItemKind.None, mice[0].Carries));
            Assert.AreEqual(1, HostsBag(reed).CountOf(ItemKind.Brick));
            Assert.AreEqual((wasSent, !wasSent), (mice[0].SentTo != null, mice[0].Target != null), "it still has that to do");
        }

        [Test]
        public void WhatTheyCannotReachTheyLeaveAloneForTenSeconds()
        {
            Pc reed = MouseKeeper();
            IReadOnlyList<Helper> mice = CallMice(reed);
            truth[new Spot(166, Ground + 5)] = new Block(BlockKind.Stone);
            Fight(1);
            loose.Add(new Stack(ItemKind.Brick, 1), new Spot(166, Ground + 6));
            int before = mice.Sum(mouse => mouse.Steams);
            var steams = new List<double>();
            Fight(16, () =>
            {
                if (mice.Sum(mouse => mouse.Steams) == before)
                    return;
                before = mice.Sum(mouse => mouse.Steams);
                steams.Add(now);
            });
            Assert.AreEqual(2, steams.Count, "all three leave it alone");
            Assert.That(steams[1] - steams[0], Is.InRange(11, 12.5));
        }

        [Test]
        public void IfTheBagIsFullWhenItComesTheRestLiesAtTheirFeetForThemAlone()
        {
            Pc reed = MouseKeeper(), friend = Joined(2, 163.5f);
            CallMice(reed);
            int id = loose.Add(new Stack(ItemKind.Brick, 7), OnGround(168));
            PlayUntil(() => loose.IsCarried(id));
            Fill(reed);
            HostsBag(reed).Put(20, new Stack(ItemKind.Brick, 995));
            Fight(3);
            Assert.AreEqual((new Stack(ItemKind.Brick, 3), OnGround(160)), (loose[id], loose.At(id)));
            Assert.AreEqual(999, HostsBag(reed).CountOf(ItemKind.Brick));
            Assert.AreEqual((true, false), (reed.Guest.Loose.ContainsKey(id), friend.Guest.Loose.ContainsKey(id)));
            Assert.IsTrue(host.Weapons.Helpers.All.All(mouse => mouse.Carries == ItemKind.None));
        }

        [Test]
        public void WhoeverAsksForWhatAMouseHasJustTakenHearsThatNothingIsThere()
        {
            Pc reed = MouseKeeper(), friend = Joined(2, 163.5f);
            int id = loose.Add(new Stack(ItemKind.Brick, 1), OnGround(164));
            Fight(0.5);
            Assert.AreEqual(Refusal.None, friend.Guest.PickUp(id, friend.Body));
            loose.Carry(id);
            Fight(0.5);
            Assert.AreEqual(Refusal.NothingThere, AnswerTo(friend));
            Assert.IsFalse(friend.Guest.Loose.ContainsKey(id));
        }

        // ---- Nothing is lost or doubled

        [Test]
        public void BunOnAMouseSurvivesSavingOnlyInTheLiveWorld(
            [Values(ItemKind.Bun, ItemKind.ColdBun)] ItemKind kind, [Values] bool leaves)
        {
            Pc reed = MouseKeeper();
            CallMice(reed);
            int id = loose.Add(new Stack(kind, 1), OnGround(167));
            PlayUntil(() => loose.IsCarried(id));
            Assert.IsTrue(host.Weapons.Helpers.All.Any(mouse => mouse.Carries == kind));
            Assert.IsEmpty(SavedAndOpened().Loose.Ids);
            Assert.IsTrue(loose.IsCarried(id));
            if (leaves)
            {
                Leave(reed);
                Assert.IsTrue(loose[id].IsNothing);
                return;
            }
            PlayUntil(() => HostsBag(reed).CountOf(kind) == 1);
            Fight(0.5);
            Assert.AreEqual(1, reed.Character.Bag.CountOf(kind));
            Assert.IsTrue(loose[id].IsNothing);
        }

        [Test]
        public void WhateverHappensWithAFullMouthTheThingIsThereOnce([Range(1, 6)] int end, [Values] bool isSent)
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.ButtonMice, 1), new Stack(ItemKind.GrumpyBox, 1), new Stack(ItemKind.WalkingKettle, 1),
                new Stack(ItemKind.Brick, isSent ? 7 : 1))), friend = Joined(2, 170.5f);
            CallMice(reed);
            int id;
            if (isSent)
            {
                Assert.AreEqual(Refusal.None, reed.Guest.Throw(13, 6, 0, 0, reed.Body, friend.Player));
                PlayUntil(() => loose.Ids.Any(loose.IsCarried), 1);
                id = loose.Ids.Single();
            }
            else
            {
                id = loose.Add(new Stack(ItemKind.Brick, 6), OnGround(167));
                PlayUntil(() => loose.IsCarried(id));
            }
            Fight(0.2);
            Assert.IsTrue(loose.IsCarried(id));
            Helper mouse = host.Weapons.Helpers.All.Single(one => one.Carries == ItemKind.Brick);
            Assert.AreEqual(new Spot((int)mouse.X, (int)mouse.Y), loose.At(id), "it is where the mouse is");
            if (end == 6)
            {
                // The World is saved, and the game crashes.
                LooseItems opened = SavedAndOpened().Loose;
                Assert.AreEqual((new Stack(ItemKind.Brick, 6), loose.At(id)), (opened[opened.Ids.Single()], opened.At(opened.Ids.Single())));
                Assert.IsTrue(opened.IsThereFor(opened.Ids.Single(), 2));
                return;
            }
            float was = mouse.X;
            switch (end)
            {
                case 1: host.Hurt(reed.Player, 100, HurtFrom.Boss); break;
                case 2: Leave(reed); break;
                case 3: HostsBag(reed).Put(10, default); break;
                case 4: Swing(reed, ItemKind.WalkingKettle); break;
                default: host.Weapons.StartAgain(reed.Player); break;
            }
            Fight(0.6);
            Assert.AreEqual((new Stack(ItemKind.Brick, 6), false), (loose[id], loose.IsCarried(id)));
            Assert.AreEqual(was, loose.At(id).X + 0.5f, 4f, "where the mouse was");
            Assert.AreEqual(end == 2, loose.IsThereFor(id, friend.Player));
            Assert.IsTrue(loose.IsThereFor(id, 1), "for its player, and once they have left for everybody");
            if (end != 2)
                Assert.AreEqual(7, InAll(ItemKind.Brick));
            AssertTheSameThings();
            Fight(1);
            AssertTheSameMice();
        }

        [Test]
        public void WhatLayThereForOneWhoLeavesIsForEverybody()
        {
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            int id = loose.AddFor(reed.Player, new Stack(Screw, 1), OnGround(166));
            Fight(0.3);
            Assert.AreEqual((true, false), (reed.Guest.Loose.ContainsKey(id), friend.Guest.Loose.ContainsKey(id)));
            Leave(reed);
            Fight(0.3);
            Assert.IsTrue(friend.Guest.Loose.ContainsKey(id));
            AssertTheSameThings();
        }

        [Test]
        public void WhoeverComesLaterSeesNothingThatIsCarriedOrForAnother([Values] bool isTheHosts)
        {
            Pc reed = Joined(1);
            int lies = loose.Add(new Stack(ItemKind.Brick, 1), OnGround(165));
            int theirs = loose.AddFor(reed.Player, new Stack(Screw, 1), OnGround(166));
            int carried = loose.Add(new Stack(ItemKind.Brick, 2), OnGround(167));
            loose.Carry(carried);
            Fight(0.3);
            Pc friend = isTheHosts ? JoinedHere(3, 163.5f, With()) : Joined(2, 163.5f);
            CollectionAssert.AreEqual(new[] { lies }, friend.Guest.Loose.Keys);
            CollectionAssert.AreEquivalent(new[] { lies, theirs }, reed.Guest.Loose.Keys);
        }

        // ---- Bringing

        [Test]
        public void AMouseBringsAFriendWhatIsThrownAtThem([Values] bool isTheHosts)
        {
            Pc reed = isTheHosts ? JoinedHere(9, 160.5f, With(new Stack(ItemKind.ButtonMice, 1), new Stack(ItemKind.Brick, 5)))
                : Joined(1, character: With(new Stack(ItemKind.ButtonMice, 1), new Stack(ItemKind.Brick, 5))), friend = Joined(2, 172.5f);
            CallMice(reed);
            int thrown = 0;
            host.Thrown += (player, id, x, y) => thrown++;
            Assert.AreEqual(Refusal.None, reed.Guest.Throw(11, 4, 0, 0, reed.Body, friend.Player));
            Fight(4, () => Assert.AreEqual(5, InAll(ItemKind.Brick)));
            Assert.AreEqual((1, 4, 0), (HostsBag(reed).CountOf(ItemKind.Brick), HostsBag(friend).CountOf(ItemKind.Brick), thrown));
            CollectionAssert.IsEmpty(loose.Ids);
            CollectionAssert.AreEqual(HostsBag(friend).Pack(), friend.Character.Bag.Pack());
            AssertTheSameMice();
        }

        [Test]
        public void WhereNoMouseCanBringItTheThrowIsAnOrdinaryOne([Range(1, 5)] int why)
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.ButtonMice, 1), new Stack(ItemKind.Brick, 5), new Stack(ItemKind.WalkingKettle, 1))),
                friend = Joined(2, why == 3 ? 178.5f : 172.5f), wick = Joined(3, 158.5f);
            if (why == 5)
                Swing(reed, ItemKind.WalkingKettle);
            else if (why != 1)
                CallMice(reed);
            if (why == 2)
                host.Hurt(friend.Player, 100, HurtFrom.Boss);
            Fight(0.5);
            var thrown = new List<(int, float, float)>();
            host.Thrown += (player, id, x, y) => thrown.Add((player, x, y));
            Assert.AreEqual(Refusal.None, reed.Guest.Throw(11, 5, 162, 151, reed.Body, why == 4 ? reed.Player : friend.Player));
            Fight(2);
            CollectionAssert.AreEqual(new[] { (1, 162f, 151f) }, thrown);
            Assert.AreEqual((5, false), (loose[loose.Ids.Single()].Count, loose.IsCarried(loose.Ids.Single())));
            Assert.IsTrue(wick.Guest.Loose.ContainsKey(loose.Ids.Single()));
        }

        [Test]
        public void ThreeAreOnTheirWayAndTheFourthIsThrown()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.ButtonMice, 1), new Stack(ItemKind.Brick, 9))), friend = Joined(2, 172.5f);
            CallMice(reed);
            int thrown = 0;
            host.Thrown += (player, id, x, y) => thrown++;
            for (int i = 0; i < 4; i++)
            {
                Assert.AreEqual(Refusal.None, reed.Guest.Throw(11, 2, 162, 151, reed.Body, friend.Player));
                Fight(0.2);
            }
            Assert.AreEqual((1, 3), (thrown, host.Weapons.Helpers.All.Count(mouse => mouse.Carries == ItemKind.Brick)));
            Fight(4);
            Assert.AreEqual(6, HostsBag(friend).CountOf(ItemKind.Brick));
            Assert.AreEqual(9, InAll(ItemKind.Brick));
        }

        [Test]
        public void WhatCannotArriveComesBackOnce([Range(1, 4)] int why, [Values] bool isFull)
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.ButtonMice, 1), new Stack(ItemKind.Brick, 6))), friend = Joined(2, 172.5f);
            CallMice(reed);
            if (why == 1)
                Fill(friend);
            Assert.AreEqual(Refusal.None, reed.Guest.Throw(11, 6, 0, 0, reed.Body, friend.Player));
            PlayUntil(() => loose.Ids.Any(loose.IsCarried), 1);
            Fight(0.4);
            if (isFull)
                Fill(reed);
            if (why == 2)
                host.Hurt(friend.Player, 100, HurtFrom.Boss);
            else if (why == 3)
                Leave(friend);
            else if (why == 4)
                Move(friend, 185.5f);
            Fight(6, () =>
            {
                Assert.AreEqual(6, InAll(ItemKind.Brick));
                Assert.IsTrue(isFull || loose.Ids.All(loose.IsCarried), "a mouse has it the whole way back");
            });
            Assert.AreEqual(isFull ? 0 : 6, HostsBag(reed).CountOf(ItemKind.Brick));
            if (isFull)
                Assert.AreEqual((OnGround(160), true, false),
                    (loose.At(loose.Ids.Single()), loose.IsThereFor(loose.Ids.Single(), 1), loose.IsThereFor(loose.Ids.Single(), 2)));
            AssertTheSameThings();
        }

        [Test]
        public void AFriendWhoWalksFurtherThanTheLeashStillGetsIt()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.ButtonMice, 1), new Stack(ItemKind.Brick, 6))), friend = Joined(2, 172.5f);
            CallMice(reed);
            reed.Guest.Throw(11, 6, 0, 0, reed.Body, friend.Player);
            Fight(0.3);
            Move(friend, 183.5f);
            Fight(5);
            Assert.AreEqual(6, HostsBag(friend).CountOf(ItemKind.Brick));
        }

        [Test]
        public void AMouseThatCannotGetToTheFriendIsThereAsSteam()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.ButtonMice, 1), new Stack(ItemKind.Brick, 6))), friend = Joined(2, 172.5f);
            for (int y = 0; y < 8; y++)
            {
                truth[new Spot(166, Ground + y)] = new Block(BlockKind.Stone);
                host.Changed(new Spot(166, Ground + y));
            }
            CallMice(reed);
            reed.Guest.Throw(11, 6, 0, 0, reed.Body, friend.Player);
            Fight(4);
            Assert.AreEqual(6, HostsBag(friend).CountOf(ItemKind.Brick));
        }

        [Test]
        public void NothingIsLostOrDoubledWhateverTheyDo([Range(1, 4)] int seed)
        {
            var random = new Random(seed);
            SavedCharacter Character() => With(new Stack(ItemKind.ButtonMice, 1), new Stack(ItemKind.WalkingKettle, 1), new Stack(ItemKind.Brick, 40));
            Joined(1, 160.5f, Character(), seed);
            Joined(2, 164.5f, Character(), seed);
            JoinedHere(3, 168.5f, Character());
            for (int i = 0; i < 20; i++)
                loose.Add(new Stack(ItemKind.Brick, 1), OnGround(random.Next(150, 180)));
            int all = InAll(ItemKind.Brick), carried = 0;
            Assert.AreEqual(140, all);
            for (int i = 0; i < 400; i++)
            {
                Pc pc = pcs[random.Next(pcs.Count)];
                switch (random.Next(9))
                {
                    case 0: Swing(pc, ItemKind.WalkingKettle); break;
                    case 1: case 2: Swing(pc, ItemKind.ButtonMice); break;
                    case 3: case 4: case 5:
                        int place = Enumerable.Range(1, Bag.Places - 1).FirstOrDefault(one => pc.Character.Bag[one].Kind == ItemKind.Brick);
                        if (place > 0)
                            pc.Guest.Throw(place, random.Next(1, 9), 165, 151, pc.Body, random.Next(4) == 0 ? (int?)null : random.Next(1, 5));
                        break;
                    case 6: Move(pc, random.Next(150, 180) + 0.5f); break;
                    case 7 when random.Next(4) == 0 && pcs.All(one => Life(one.Player).State == LifeState.Stands):
                        host.Hurt(pc.Player, 1000, HurtFrom.Boss);
                        break;
                    case 8:
                        foreach (int id in pc.Guest.Loose.Keys.Take(3).ToArray())
                            pc.Guest.PickUp(id, pc.Body);
                        break;
                }
                Fight(0.2, () => Assert.AreEqual(all, InAll(ItemKind.Brick)));
                carried += loose.Ids.Count(loose.IsCarried);
                Assert.AreEqual(loose.Ids.Count(loose.IsCarried), host.Weapons.Helpers.All.Count(mouse => mouse.Carries != ItemKind.None));
            }
            Assert.Greater(carried, 50, "there was something to lose");
            foreach (Pc pc in pcs)
                HostsBag(pc).Put(10, default);
            Fight(3);
            CollectionAssert.IsEmpty(loose.Ids.Where(loose.IsCarried));
            AssertTheSameThings();
            AssertTheSameMice();
            foreach (Pc pc in pcs)
                CollectionAssert.AreEqual(HostsBag(pc).Pack(), pc.Character.Bag.Pack());
        }

        // ---- What cannot be

        [Test]
        public void ThreeMiceAreReadWholeOrNotAtAll()
        {
            Pc reed = MouseKeeper(), friend = Joined(2, 163.5f);
            CallMice(reed);
            Fight(3);
            byte[] list = friend.ToGuest.Sent.Last(message => message[0] == HelpersMessage);
            // Kind, clock, how many; then for each 26 bytes as of a Kettle, its number and what it carries.
            const int First = 10, Each = 29, Number = 26, Carries = 27;
            Assert.AreEqual(First + 3 * Each, list.Length);
            HelperState[] before = friend.Guest.HelpersOut.ToArray();
            double at = friend.Guest.HelpersAt;
            var changed = (byte[])list.Clone();
            changed[1] ^= 1;
            Bad(First + Number, 3);
            Bad(First + Number, 1);
            Bad(First + Carries, 0xFF, 0xFF);
            for (int length = 1; length < changed.Length; length++)
                friend.Guest.Hear(changed.Take(length).ToArray());
            Assert.AreEqual(at, friend.Guest.HelpersAt);
            CollectionAssert.AreEqual(before, friend.Guest.HelpersOut);

            // One Kettle, which is alone and carries nothing.
            byte[] kettle = changed.Take(First + Each).ToArray();
            kettle[9] = 1;
            BitConverter.GetBytes((ushort)ItemKind.WalkingKettle).CopyTo(kettle, First + 4);
            foreach ((int where, byte what) in new[] { (Number, (byte)1), (Carries, (byte)ItemKind.Brick) })
            {
                var wrong = (byte[])kettle.Clone();
                wrong[First + where] = what;
                friend.Guest.Hear(wrong);
                Assert.AreEqual(at, friend.Guest.HelpersAt);
            }
            friend.Guest.Hear(kettle);
            Assert.AreEqual(ItemKind.WalkingKettle, friend.Guest.HelpersOut.Single().Weapon);

            void Bad(int from, params byte[] what)
            {
                var message = (byte[])changed.Clone();
                Array.Copy(what, 0, message, from, what.Length);
                friend.Guest.Hear(message);
            }
        }
    }
}
