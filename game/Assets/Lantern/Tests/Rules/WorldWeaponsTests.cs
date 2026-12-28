using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What everybody does with weapons, and hears of it (#63). Which use and which hit can be is WeaponHostTests' matter.
    public sealed partial class WorldMessagesTests
    {
        private int lastUse;

        private static SavedCharacter Armed(params ItemKind[] weapons) =>
            With(weapons.Append(ItemKind.StrayHand).Select(weapon => new Stack(weapon, 1)).ToArray());

        // One that nothing here beats, unless its health says so.
        private int Dummy(float x, int health = 60_000, float up = 0.6f) =>
            Mobs.Add(new MobState(MobKind.Trundler, x, Ground + up, true).With(health));

        private Blow Swing(Pc pc, ItemKind weapon = ItemKind.StrayHand, int strength = 1, float dirX = 1)
        {
            var blow = new Blow(pc.Player, ++lastUse, weapon, weapon, pc.Body.X, pc.Body.Y, dirX, 0, now, strength);
            pc.Guest.Use(blow, pc.Body);
            return blow;
        }

        private void Hit(Pc pc, Blow by, HitTarget target, int piece = 0) =>
            pc.Guest.Hit(new WeaponHit(pc.Player, by.Use, target, now, piece), now, pc.Body);

        // As Play, and every PC sends the hits that waited.
        private void Fight(double seconds, Action everyTick = null)
        {
            for (double end = now + seconds; now < end;)
            {
                PlayATick();
                everyTick?.Invoke();
                foreach (Pc pc in pcs.ToList())
                    pc.Guest.SendHits(now, pc.Body);
            }
        }

        private static List<(WeaponHit Hit, HitAnswer Answer)> AnswersOf(Pc pc)
        {
            var answers = new List<(WeaponHit, HitAnswer)>();
            pc.Guest.HitAnswered += (hit, answer) => answers.Add((hit, answer));
            return answers;
        }

        private static List<(WeaponAsk, int, HitRefusal)> RefusedOf(Pc pc)
        {
            var refused = new List<(WeaponAsk, int, HitRefusal)>();
            pc.Guest.WeaponRefused += (what, number, why) => refused.Add((what, number, why));
            return refused;
        }

        private HitRefusal[] Whys(List<(WeaponHit Hit, HitAnswer Answer)> answers) => answers.Select(one => one.Answer.Refusal).ToArray();

        private static (int, int, ItemKind, ItemKind, float, float, float, float, double, int, float, bool) All(Blow blow) =>
            (blow.Player, blow.Use, blow.Held, blow.Weapon, blow.X, blow.Y, blow.DirX, blow.DirY, blow.Time, blow.Strength, blow.Size, blow.FacesLeft);

        private void AssertTheSameStands(Pc pc)
        {
            CollectionAssert.AreEqual(objects.Lamps.All, pc.Guest.Objects.Lamps.All, $"player {pc.Player}: the lamps");
            CollectionAssert.AreEqual(objects.Boxes.All.Select(box => (box.Owner, box.Cell)),
                pc.Guest.Objects.Boxes.All.Select(box => (box.Owner, box.Cell)), $"player {pc.Player}: the boxes");
            IReadOnlyList<StuckFlame> there = host.Weapons.Flames.All, here = pc.Guest.Flames.All;
            CollectionAssert.AreEqual(there.Select(one => (one.Spot, one.Side, one.Player)), here.Select(one => (one.Spot, one.Side, one.Player)),
                $"player {pc.Player}: the flames");
            for (int i = 0; i < here.Count; i++)
                Assert.AreEqual(there[i].Until, here[i].Until, 1e-3);
        }

        private Pc Attacker(bool isTheHosts, float x, params ItemKind[] weapons) =>
            isTheHosts ? JoinedHere(9, x, Armed(weapons)) : Joined(1, x, Armed(weapons));

        // ---- The tests that every weapon gets

        [Test]
        public void TenSecondsBesideADummyAreCountedTheSameByEverybody([Values] bool isTheHosts)
        {
            Pc reed = Attacker(isTheHosts, 160.5f), friend = Joined(2, 163.5f), wick = JoinedHere(3, 158.5f, With());
            int dummy = Dummy(162.2f), light = 0;
            var answers = AnswersOf(reed);
            var seen = new Dictionary<Pc, List<int>>();
            foreach (Pc pc in pcs)
            {
                seen[pc] = new List<int>();
                pc.Guest.WeaponUsed += blow => seen[pc].Add(blow.Use);
            }
            host.LightWon += (player, much) => light += player == reed.Player ? much : 1000;
            Fight(1);
            var uses = new List<int>();
            double next = now;
            Fight(10, () =>
            {
                if (now < next)
                    return;
                next = now + 0.34;
                Blow blow = Swing(reed);
                uses.Add(blow.Use);
                // A PC that tells of it twice gains nothing.
                Hit(reed, blow, HitTarget.Mob(dummy));
                Hit(reed, blow, HitTarget.Mob(dummy));
            });
            Fight(1);

            Assert.That(uses.Count, Is.InRange(28, 30));
            Assert.AreEqual(60_000 - 10 * uses.Count, Mobs[dummy].Health);
            CollectionAssert.AreEqual(uses.SelectMany(use => new[] { HitRefusal.None, HitRefusal.AlreadyHit }), Whys(answers));
            Assert.IsTrue(answers.Where(one => one.Answer.Refusal == HitRefusal.None).All(one => one.Answer.Damage == 10));
            Assert.AreEqual(uses.Count, light);
            CollectionAssert.IsEmpty(seen[reed], "their own they know");
            CollectionAssert.AreEqual(uses, seen[friend]);
            CollectionAssert.AreEqual(uses, seen[wick]);
            AssertTheSameMobs(reed);
            AssertTheSameMobs(friend);
        }

        [Test]
        public void TheOthersSeeAUseJustAsTheHostTookIt()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.Springbow)), friend = Joined(2, 163.5f), wick = JoinedHere(3, 158.5f, With());
            var seen = new List<Blow>();
            friend.Guest.WeaponUsed += seen.Add;
            wick.Guest.WeaponUsed += seen.Add;
            var said = new Blow(77, ++lastUse, ItemKind.Springbow, ItemKind.Springbow, 160.75f, Ground + 0.5f, -3, 4, now, 9, 0.5f, true);
            reed.Guest.Use(said, reed.Body);
            Fight(0.5);
            var taken = (1, said.Use, ItemKind.Springbow, ItemKind.Springbow, 160.75f, Ground + 0.5f, -0.6f, 0.8f, said.Time, 3, 0.5f, true);
            CollectionAssert.AreEqual(new[] { taken, taken }, seen.Select(blow => All(blow)));
        }

        [Test]
        public void AMadeUpHitIsRefusedAndHurtsNobody([Values] bool isTheHosts)
        {
            Pc reed = Attacker(isTheHosts, 160.5f);
            int near = Dummy(162), far = Dummy(170);
            var answers = AnswersOf(reed);
            var refused = RefusedOf(reed);
            Fight(1);
            Blow blow = Swing(reed), bow = Swing(reed, ItemKind.Springbow);
            foreach (HitTarget target in new[]
            {
                HitTarget.Mob(far), HitTarget.Mob(0), HitTarget.Mob(-2), HitTarget.Mob(99), HitTarget.Boss(1), HitTarget.BossPart(1), HitTarget.Snare(1)
            })
                Hit(reed, blow, target);
            Hit(reed, bow, HitTarget.Mob(near));
            Hit(reed, new Blow(1, 5000, ItemKind.StrayHand, ItemKind.StrayHand, 0, 0, 1, 0, 0), HitTarget.Mob(near));
            Hit(reed, blow, HitTarget.Mob(near), piece: 1);
            // Somebody else's use, and a turn that was none.
            reed.Guest.Hit(new WeaponHit(2, blow.Use, HitTarget.Mob(near), now), now, reed.Body);
            reed.Guest.Hit(new WeaponHit(reed.Player, blow.Use, HitTarget.Mob(near), now, flight: 1), now, reed.Body);
            Fight(1);

            CollectionAssert.AreEqual(new[]
            {
                HitRefusal.TooFar, HitRefusal.NothingThere, HitRefusal.NothingThere, HitRefusal.NothingThere, HitRefusal.NothingThere,
                HitRefusal.NothingThere, HitRefusal.NothingThere, HitRefusal.NotCarried, HitRefusal.UnknownUse, HitRefusal.UnknownUse,
                HitRefusal.UnknownUse, HitRefusal.UnknownUse
            }, Whys(answers));
            CollectionAssert.AreEqual(new[] { (WeaponAsk.Use, bow.Use, HitRefusal.NotCarried) }, refused);
            Assert.AreEqual((60_000, 60_000), (Mobs[near].Health, Mobs[far].Health));
            Hit(reed, blow, HitTarget.Mob(near));
            Fight(1);
            Assert.AreEqual(59_990, Mobs[near].Health, "the use itself was a true one");
        }

        [Test]
        public void TooManyUsesAreRefusedAndTheOthersDoNotSeeThem()
        {
            Pc reed = Joined(1, character: Armed()), friend = Joined(2, 163.5f);
            var refused = RefusedOf(reed);
            int seen = 0;
            friend.Guest.WeaponUsed += blow => seen++;
            for (int i = 0; i < 30; i++)
                Swing(reed);
            Fight(1);
            Assert.That(seen, Is.InRange(7, 10));
            Assert.AreEqual(30 - seen, refused.Count);
            Assert.IsTrue(refused.All(one => one.Item1 == WeaponAsk.Use && one.Item3 == HitRefusal.TooOften));
        }

        [Test]
        public void ABrokenOffUseHitsNothingAndTheOthersHearOfItOnce([Values] bool isTheHosts)
        {
            Pc reed = Attacker(isTheHosts, 160.5f), friend = Joined(2, 163.5f);
            int dummy = Dummy(162);
            var answers = AnswersOf(reed);
            var broken = new List<(int, int)>();
            friend.Guest.UseBrokenOff += (player, use) => broken.Add((player, use));
            reed.Guest.UseBrokenOff += (player, use) => Assert.Fail("their own they know");
            Blow blow = Swing(reed);
            reed.Guest.BreakOff(blow.Use, reed.Body);
            reed.Guest.BreakOff(blow.Use, reed.Body);
            reed.Guest.BreakOff(blow.Use + 7, reed.Body);
            Hit(reed, blow, HitTarget.Mob(dummy));
            Fight(1);
            CollectionAssert.AreEqual(new[] { (reed.Player, blow.Use) }, broken);
            CollectionAssert.AreEqual(new[] { HitRefusal.UnknownUse }, Whys(answers));
            Assert.AreEqual(60_000, Mobs[dummy].Health);
        }

        [Test]
        public void ABrokenOffStoneIsGoneButNotOneThatWasBatted()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.NineSkips)), wick = JoinedHere(2, 163.5f, Armed());
            int mob = Dummy(162.5f);
            Fight(1);
            var answers = AnswersOf(reed);
            var refused = RefusedOf(wick);
            int broken = 0;
            wick.Guest.UseBrokenOff += (player, use) => broken++;
            Blow first = Swing(reed, ItemKind.NineSkips);
            reed.Guest.BreakOff(first.Use, reed.Body);
            Fight(0.14);
            Hit(reed, first, HitTarget.Mob(mob));
            StoneState at = new SkipStone(first).At(truth, now);
            wick.Guest.Bat(Swing(wick, dirX: -1).Use, 1, first.Use, 0, new StoneBat(2, at.X, at.Y, -1, 0, true, now, at.Skips), wick.Body);
            Fight(0.6);
            Assert.AreEqual(1, broken);
            CollectionAssert.AreEqual(new[] { HitRefusal.UnknownUse }, Whys(answers));
            CollectionAssert.AreEqual(new[] { HitRefusal.NothingThere }, refused.Select(one => one.Item3));
            Assert.AreEqual(60_000, Mobs[mob].Health);

            Blow second = Swing(reed, ItemKind.NineSkips);
            Fight(0.14);
            at = new SkipStone(second).At(truth, now);
            wick.Guest.Bat(Swing(wick, dirX: -1).Use, 1, second.Use, 0, new StoneBat(2, at.X, at.Y, -1, 0, true, now, at.Skips), wick.Body);
            reed.Guest.BreakOff(second.Use, reed.Body);
            Fight(0.2);
            Assert.AreEqual(1, refused.Count);
            Assert.AreEqual(1, broken, "it is the friend's now");
            Assert.AreEqual(1, host.Weapons.StoneOf(1, second.Use).Flight);
        }

        // On a thread, to and fro at up to 22 Blocks a second, past Mobs that stand and one that runs 12 a second. The PC
        // sees that one late, and the Host sees the player late, as their movement comes on another way and is smoothed.
        [Test]
        public void NoHonestHitIsRefusedInAMinuteOnAThread([Values] bool isTheHosts, [Values(1, 2)] int seed)
        {
            Pc reed = isTheHosts ? JoinedHere(1, 161, Armed()) : Joined(1, 161, Armed(), seed);
            foreach (float x in new[] { 152f, 157f, 161f, 165f, 170f })
                Dummy(x, up: 3);
            int runner = Dummy(161, up: 3.5f);
            var answers = AnswersOf(reed);
            var refused = RefusedOf(reed);
            var struck = new HashSet<int>();
            var was = new Queue<Body>();
            Blow blow = default;
            double began = now, next = now;
            int onRunner = 0;
            Fight(60, () =>
            {
                double passed = now - began;
                reed.Body = new Body((float)(161 + 11 * Math.Sin(2 * passed)), Ground + 3, 0.8f, 0.8f);
                was.Enqueue(reed.Body);
                Body seen = was.Count > (isTheHosts ? 0 : 9) ? was.Dequeue() : was.Peek();
                host.See(1, seen);
                double way = passed * 12 % 40;
                Mobs.Set(runner, Mobs[runner].At((float)(151 + (way < 20 ? way : 40 - way)), Ground + 3.5f, way < 20));
                if (now >= next)
                {
                    next = now + 0.34;
                    struck.Clear();
                    blow = Swing(reed);
                }
                // It hurts for 0.10 s, around them as they fly on.
                if (now <= blow.Time + 0.1)
                    foreach (KeyValuePair<int, MobState> mob in reed.Guest.Mobs)
                        if (Math.Abs(mob.Value.X - reed.Body.X) <= 1.6f + Mob.Of(mob.Value.Kind).Width / 2 && struck.Add(mob.Key))
                        {
                            onRunner += mob.Key == runner ? 1 : 0;
                            Hit(reed, blow, HitTarget.Mob(mob.Key));
                        }
            });
            Fight(1);
            CollectionAssert.IsEmpty(refused);
            CollectionAssert.IsEmpty(answers.Where(one => one.Answer.Refusal != HitRefusal.None)
                .Select(one => $"{one.Answer.Refusal} on {one.Hit.Target}").GroupBy(text => text).Select(group => $"{group.Count()} times {group.Key}"));
            Assert.Greater(answers.Count, 100);
            Assert.Greater(onRunner, 10);
            AssertTheSameMobs(reed);
        }

        // ---- How hits travel

        [Test]
        public void TheFirstHitGoesAtOnceAndThoseOfTheNextMomentTogether()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.StreetLamp));
            int[] dummies = Enumerable.Range(0, 20).Select(i => Dummy(161.5f)).ToArray();
            Fight(1);
            Blow blow = Swing(reed, ItemKind.StreetLamp);
            Hit(reed, blow, HitTarget.Mob(dummies[0]));
            Assert.AreEqual(1, Sent(), "at once");
            int told = 1;
            Fight(0.5, () =>
            {
                if (told < dummies.Length)
                    Hit(reed, blow, HitTarget.Mob(dummies[told++]));
            });
            Fight(1);
            Assert.That(Sent(), Is.InRange(4, 6));
            Assert.IsTrue(dummies.All(dummy => Mobs[dummy].Health == 60_000 - 35), "every one of them once");

            int Sent() => reed.ToHost.Sent.Count(message => message[0] == 26);
        }

        [Test]
        public void ACrowdOfHitsIsSentInListsThatAreNotTooLong()
        {
            Pc reed = Joined(1, character: Armed());
            int[] dummies = Enumerable.Range(0, 70).Select(i => Dummy(161.5f)).ToArray();
            Fight(1);
            Blow blow = Swing(reed);
            foreach (int dummy in dummies)
                Hit(reed, blow, HitTarget.Mob(dummy));
            Fight(1);
            Assert.IsTrue(dummies.All(dummy => Mobs[dummy].Health == 60_000 - 10));
            CollectionAssert.AreEqual(new[] { 1, 32, 32, 5 }, reed.ToHost.Sent.Where(message => message[0] == 26).Select(message => (int)message[15]));
        }

        [Test]
        public void WhoeverFightsAndDoesOtherThingsAtOnceIsNeverTooFast()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.Doorknocker));
            int dummy = Dummy(162);
            var answers = AnswersOf(reed);
            var refused = RefusedOf(reed);
            Fight(1);
            double next = now, press = now, began = now;
            bool hasStood = false;
            Fight(20, () =>
            {
                if (now >= press)
                {
                    press = now + 0.07;
                    reed.Guest.SortBag(reed.Body);
                }
                if (now < next)
                    return;
                next = now + 0.25;
                // The line stands still for a while: then all of it comes at once.
                if (!hasStood && now > began + 5)
                {
                    hasStood = true;
                    reed.ToHost.StandStillUntil(now + 0.9);
                }
                Hit(reed, Swing(reed, ItemKind.Doorknocker), HitTarget.Mob(dummy));
            });
            Fight(2);
            CollectionAssert.IsEmpty(refused);
            Assert.Greater(answers.Count, 70);
            Assert.IsTrue(answers.All(one => one.Answer.Refusal == HitRefusal.None));
            Assert.IsFalse(reed.ToGuest.Sent.Any(message => message[0] == 71 && message[5] == (byte)Refusal.TooFast));
        }

        [Test]
        public void AnEndlessStreamIsNotServedButABreakOffAlwaysIs()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.StreetLamp, ItemKind.PocketCandle, ItemKind.GrumpyBox)), friend = Joined(2, 163.5f);
            Dummy(170);
            Fight(1);
            var answers = AnswersOf(reed);
            var refused = RefusedOf(reed);
            int broken = 0;
            friend.Guest.UseBrokenOff += (player, use) => broken++;
            Blow blow = Swing(reed);
            for (int i = 0; i < 1000; i++)
                reed.Guest.Hit(new WeaponHit(1, 3000, HitTarget.Mob(1), now), now + i, reed.Body);
            Blow second = Swing(reed);
            reed.Guest.Bat(second.Use, 1, 1, 0, new StoneBat(1, 160, Ground, 1, 0, false, now, 0), reed.Body);
            reed.Guest.Leave(LeftThing.Flame, blow.Use, new Spot(161, Ground), reed.Body);
            reed.Guest.PullOut(blow.Use, reed.Body);
            reed.Guest.CallBack(reed.Body);
            reed.Guest.BreakOff(blow.Use, reed.Body);
            Fight(0.5);
            Assert.That(Whys(answers).Count(why => why == HitRefusal.UnknownUse), Is.InRange(40, 60));
            Assert.AreEqual(1000, answers.Count, "each has its answer");
            CollectionAssert.AreEqual(new[] { WeaponAsk.Use, WeaponAsk.Turn, WeaponAsk.Leave, WeaponAsk.PullOut, WeaponAsk.CallBack }, refused.Select(one => one.Item1));
            Assert.IsTrue(refused.All(one => one.Item3 == HitRefusal.TooOften));
            Assert.AreEqual(1, broken);
            // It comes back with the time.
            Fight(2);
            answers.Clear();
            reed.Guest.Hit(new WeaponHit(1, 3000, HitTarget.Mob(1), now), now + 2000, reed.Body);
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { HitRefusal.UnknownUse }, Whys(answers));
            // Nor does a break-off cost anything.
            refused.Clear();
            for (int i = 0; i < 100; i++)
                reed.Guest.BreakOff(blow.Use, reed.Body);
            Swing(reed);
            Fight(0.5);
            Assert.IsEmpty(refused);
        }

        // ---- What a hit does

        [Test]
        public void ABeatenMobGivesToAllWhoHitItAndTheNextBlowFindsNothing()
        {
            Pc reed = Joined(1, character: Armed()), friend = Joined(2, 163.5f, Armed()), idle = Joined(3, 158.5f, Armed());
            int mob = Dummy(162, 15);
            var struck = new List<(int, int, int, int)>();
            host.MobStruck += (which, player, damage) => struck.Add((which, player, damage, Mobs[which].Health));
            var got = new List<int>();
            var gone = new List<(int, MobEnd)>();
            foreach (Pc pc in pcs)
                pc.Guest.MobGone += (which, last, how) => gone.Add((which, how));
            Fight(1);
            var answers = AnswersOf(friend);
            Hit(reed, Swing(reed), HitTarget.Mob(mob));
            Fight(0.3);
            Hit(friend, Swing(friend, dirX: -1), HitTarget.Mob(mob));
            Fight(0.3);
            CollectionAssert.AreEqual(new[] { (mob, 1, 10, 5), (mob, 2, 10, 0) }, struck);
            Assert.IsFalse(Mobs.Has(mob));
            CollectionAssert.AreEqual(Enumerable.Repeat((mob, MobEnd.Beaten), 3), gone);
            Assert.AreEqual((1, 1, 0), (Got(reed), Got(friend), Got(idle)));
            Hit(friend, Swing(friend, dirX: -1), HitTarget.Mob(mob));
            Fight(0.3);
            CollectionAssert.AreEqual(new[] { (HitRefusal.None, 10), (HitRefusal.NothingThere, 0) }, answers.Select(one => (one.Answer.Refusal, one.Answer.Damage)));
            CollectionAssert.IsEmpty(host.TakingPart.Of(mob, now), "forgotten");

            int Got(Pc pc) => pc.ToGuest.Sent.Count(message => message[0] == 78);
        }

        [Test]
        public void ALuckyGulpGivesNoCoinTwice()
        {
            Pc reed = Joined(1, character: Armed());
            int lucky = Mobs.Add(new MobState(MobKind.LuckyGulp, 162, Ground + 0.3f, true, Swallowed.WishingWell));
            host.Rolls = new Rolls(below => below - 1);
            host.CoinsBehind = mob => mob == lucky ? 24 : 1000;
            for (int i = 0; i < 40 && Mobs.Has(lucky); i++)
            {
                Hit(reed, Swing(reed), HitTarget.Mob(lucky));
                Fight(0.4);
            }
            Assert.IsFalse(Mobs.Has(lucky));
            Assert.AreEqual(56, host.WhoIs(1).Coins);
        }

        [Test]
        public void WhoeverHearsOfAHitMayTakeTheMobAway()
        {
            Pc reed = JoinedHere(1, 160.5f, Armed());
            int mob = Dummy(162, 5);
            host.MobStruck += (which, player, damage) => host.MobTakenAway(which);
            var answers = AnswersOf(reed);
            Hit(reed, Swing(reed), HitTarget.Mob(mob));
            CollectionAssert.AreEqual(new[] { HitRefusal.None }, Whys(answers));
            Assert.IsFalse(Mobs.Has(mob));
        }

        [Test]
        public void WhoeverLeavesTakesNoPartAnyLonger()
        {
            Pc reed = Joined(1, character: Armed());
            int mob = Dummy(162);
            Fight(1);
            Hit(reed, Swing(reed), HitTarget.Mob(mob));
            Fight(0.3);
            CollectionAssert.AreEqual(new[] { 1 }, host.TakingPart.Of(mob, now));
            Leave(reed);
            CollectionAssert.IsEmpty(host.TakingPart.Of(mob, now));
            // The next one with that number counts their uses from the start.
            lastUse = 0;
            Pc again = Joined(1, character: Armed());
            Hit(again, Swing(again), HitTarget.Mob(mob));
            Fight(0.3);
            Assert.AreEqual(60_000 - 20, Mobs[mob].Health);
        }

        [Test]
        public void WhatAMobCarriesStopsABlowThatIsNotUsedUp()
        {
            Pc reed = Joined(1, character: Armed());
            int mob = Dummy(162);
            Fight(1);
            var answers = AnswersOf(reed);
            var seen = MobHitsOf(reed);
            bool isShut = true;
            host.IsGuarded = (which, from) => isShut && which == mob && from.Equals(reed.Body);
            Blow blow = Swing(reed);
            Hit(reed, blow, HitTarget.Mob(mob));
            Fight(0.3);
            isShut = false;
            Hit(reed, blow, HitTarget.Mob(mob));
            Fight(0.3);
            CollectionAssert.AreEqual(new[] { HitRefusal.Guarded, HitRefusal.None }, Whys(answers));
            Assert.AreEqual(60_000 - 10, Mobs[mob].Health);
            CollectionAssert.AreEqual(new[] { (mob, MobSide.Left, true), (mob, MobSide.Left, false) }, seen);
        }

        [Test]
        public void AGateStopsWhatCameFromItsSideWhereverTheAttackerIsNow()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.Springbow));
            int mob = Dummy(163);
            Fight(1);
            var answers = AnswersOf(reed);
            host.IsGuarded = (which, from) => from.X < 163;
            Blow shot = Swing(reed, ItemKind.Springbow);
            Fight(0.2);
            reed.Body = new Body(165.5f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(1, reed.Body);
            Hit(reed, shot, HitTarget.Mob(mob));
            Fight(0.5);
            shot = Swing(reed, ItemKind.Springbow, dirX: -1);
            Fight(0.2);
            reed.Body = new Body(160.5f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(1, reed.Body);
            Hit(reed, shot, HitTarget.Mob(mob));
            Fight(0.5);
            Hit(reed, new Blow(1, 9999, ItemKind.Springbow, ItemKind.Springbow, 160, Ground, 1, 0, now, 1), HitTarget.Mob(mob));
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { HitRefusal.Guarded, HitRefusal.None, HitRefusal.UnknownUse }, Whys(answers));
        }

        // Its bare back is weak: Mob.WeakBack.
        private int Ram(float x, bool facesRight)
        {
            Mob ram = Mob.Of(MobKind.HillRam);
            return Mobs.Add(new MobState(ram.Kind, x, Ground + ram.Height / 2, facesRight).With(60_000));
        }

        [Test]
        public void ABlowOnTheBareBackOfAHillRamHurtsItHalfAsMuchAgain([Values] bool fromBehind)
        {
            Pc reed = Joined(1, character: Armed());
            int ram = Ram(162, facesRight: fromBehind);
            Fight(1);
            var answers = AnswersOf(reed);
            Hit(reed, Swing(reed), HitTarget.Mob(ram));
            Fight(0.5);
            int takes = fromBehind ? 15 : 10;
            Assert.AreEqual(60_000 - takes, Mobs[ram].Health);
            Assert.AreEqual((HitRefusal.None, takes), (answers.Single().Answer.Refusal, answers.Single().Answer.Damage), "they are told the same");
        }

        [Test]
        public void AShotIsFromBehindWhereItWasShotAndNotWhereTheAttackerIsNow()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.Springbow));
            int ram = Ram(163, facesRight: true);
            Fight(1);
            var answers = AnswersOf(reed);
            foreach ((int dirX, float to) in new[] { (1, 165.5f), (-1, 160.5f) })
            {
                Blow shot = Swing(reed, ItemKind.Springbow, dirX: dirX);
                Fight(0.2);
                reed.Body = new Body(to, Ground + 0.4f, 0.8f, 0.8f);
                host.See(1, reed.Body);
                Hit(reed, shot, HitTarget.Mob(ram));
                Fight(0.5);
            }
            CollectionAssert.AreEqual(new[] { HitRefusal.None, HitRefusal.None }, Whys(answers));
            int inItsFace = answers[1].Answer.Damage;
            Assert.AreEqual(Mob.Of(MobKind.HillRam).DamageFrom(inItsFace, fromBehind: true), answers[0].Answer.Damage);
            Assert.Greater(answers[0].Answer.Damage, inItsFace);
        }

        // ---- What cannot be hit

        [TestCase(MobAct.Thing)]
        [TestCase(MobAct.Hidden)]
        public void AThingOfTheLandscapeAndWhatIsHiddenAreNotHitAndTheBlowIsNotUsedUp(MobAct act)
        {
            Pc reed = Joined(1, character: Armed());
            int mob = Dummy(162);
            Mobs.Set(mob, Mobs[mob].Doing(act, now));
            Fight(1);
            var answers = AnswersOf(reed);
            Blow blow = Swing(reed);
            Hit(reed, blow, HitTarget.Mob(mob));
            Fight(0.2);
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Goes, now));
            Hit(reed, blow, HitTarget.Mob(mob));
            Fight(0.3);
            CollectionAssert.AreEqual(new[] { HitRefusal.NothingThere, HitRefusal.None }, Whys(answers));
            Assert.AreEqual(60_000 - 10, Mobs[mob].Health);
        }

        [TestCase(MobAct.Thing)]
        [TestCase(MobAct.Hidden)]
        public void ABoxPlaysForNoThingOfTheLandscapeAndForNothingHidden(MobAct act)
        {
            Pc reed = Joined(1, character: Armed(ItemKind.GrumpyBox));
            PutBox(reed, new Spot(162, Ground));
            int mob = Dummy(164);
            Mobs.Set(mob, Mobs[mob].Doing(act, now));
            int tunes = 0;
            reed.Guest.TunePlays += (owner, from) => tunes++;
            Fight(2);
            Assert.AreEqual((0, 60_000), (tunes, Mobs[mob].Health));
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Goes, now));
            Fight(1);
            Assert.AreEqual(60_000 - 38, Mobs[mob].Health);
        }

        // In the row under everybody's feet, in ground of that kind.
        private int Buried(MobKind kind, BlockKind ground)
        {
            var at = new Spot(161, Ground - 1);
            for (int x = 0; x < 2; x++)
                truth[new Spot(at.X + x, at.Y)] = new Block(ground);
            Body body = Mob.Of(kind).BodyAt(at);
            return Mobs.Add(new MobState(kind, body.X, body.Y, true).With(60_000));
        }

        [TestCase(MobKind.ChimneyMole, BlockKind.MeadowSoil, MobAct.Goes)]
        [TestCase(MobKind.ChimneyMole, BlockKind.MeadowSoil, MobAct.Warns)]
        [TestCase(MobKind.SiltDiver, BlockKind.Silt, MobAct.Warns)]
        public void NoWeaponReachesADiggerInItsGroundUntilItIsDugOut(MobKind kind, BlockKind ground, MobAct act)
        {
            Pc reed = Joined(1, character: Armed());
            foreach (int open in new[] { 161, 162 })
            {
                int digger = Buried(kind, ground);
                Mobs.Set(digger, Mobs[digger].Doing(act, now));
                Fight(1);
                var answers = AnswersOf(reed);
                Blow blow = Swing(reed);
                Hit(reed, blow, HitTarget.Mob(digger));
                Fight(0.2);
                truth[new Spot(open, Ground - 1)] = default;
                Hit(reed, blow, HitTarget.Mob(digger));
                Fight(0.3);
                CollectionAssert.AreEqual(new[] { HitRefusal.NothingThere, HitRefusal.None }, Whys(answers), $"with {open} open");
                host.MobTakenAway(digger);
            }
        }

        // Between two Spots as well: on its way up, down or aside. The middle of its body is that far from its place.
        [TestCase(0, 0.45f, 161, 0)]
        [TestCase(0, 0.45f, 162, 0)]
        [TestCase(0, -0.45f, 161, -2)]
        [TestCase(0.49f, 0, 163, -1)]
        [TestCase(-0.49f, 0, 160, -1)]
        public void ADiggerIsBuriedOnlyWithItsWholeBody(float aside, float up, int openX, int openRow)
        {
            for (int x = 159; x <= 164; x++)
                for (int y = Ground - 3; y <= Ground + 1; y++)
                    truth[new Spot(x, y)] = new Block(BlockKind.MeadowSoil);
            Body place = Mob.Of(MobKind.ChimneyMole).BodyAt(new Spot(161, Ground - 1));
            var still = new MobState(MobKind.ChimneyMole, place.X, place.Y, true);
            MobState moves = still.At(place.X + aside, place.Y + up, true);
            Assert.IsTrue(SiltDiver.IsBuried(truth, still));
            Assert.IsTrue(SiltDiver.IsBuried(truth, moves));
            truth[new Spot(openX, Ground + openRow)] = default;
            Assert.IsTrue(SiltDiver.IsBuried(truth, still), "It only lies beside the hole.");
            Assert.IsFalse(SiltDiver.IsBuried(truth, moves), "It looks out.");
        }

        [Test]
        public void WhoeverDoesNotDigIsNeverBuried()
        {
            for (int x = 159; x <= 164; x++)
                for (int y = Ground - 3; y <= Ground + 1; y++)
                    truth[new Spot(x, y)] = new Block(BlockKind.Silt);
            Assert.IsTrue(SiltDiver.IsBuried(truth, new MobState(MobKind.SiltDiver, 162, Ground - 0.5f, true)), "The same place for one that digs.");
            Assert.IsFalse(SiltDiver.IsBuried(truth, new MobState(MobKind.Trundler, 162, Ground - 0.5f, true)));
        }

        [Test]
        public void ADiggerHalfOutOfTheGroundIsHit()
        {
            Pc reed = Joined(1, character: Armed());
            int mole = Buried(MobKind.ChimneyMole, BlockKind.MeadowSoil);
            Mobs.Set(mole, Mobs[mole].At(Mobs[mole].X, Mobs[mole].Y + 0.45f, true));
            Fight(1);
            var answers = AnswersOf(reed);
            Hit(reed, Swing(reed), HitTarget.Mob(mole));
            Fight(0.3);
            CollectionAssert.AreEqual(new[] { HitRefusal.None }, Whys(answers));
        }

        [Test]
        public void WhoeverCannotDigIsHitAlsoInLooseGround()
        {
            Pc reed = Joined(1, character: Armed());
            int mob = Buried(MobKind.Trundler, BlockKind.Silt);
            Fight(1);
            var answers = AnswersOf(reed);
            Hit(reed, Swing(reed), HitTarget.Mob(mob));
            Fight(0.3);
            CollectionAssert.AreEqual(new[] { HitRefusal.None }, Whys(answers));
        }

        [Test]
        public void ABossDecidesItselfWhatABlowDoesAndOneBlowIsOnHimOrHisPart()
        {
            Pc reed = Joined(1, character: Armed());
            Assert.Throws<InvalidOperationException>(() => host.SeeBoss(Hush.Number, reed.Body, null));
            host.SetBoss(Hanging);
            Body bell = new Body(162, Ground + 3, 2.4f, 3.2f), clapper = new Body(162, Ground + 1, 0.8f, 0.8f);
            host.SeeBoss(Hush.Number, bell, clapper);
            Fight(1);
            var struck = new List<(HitTarget, int, int)>();
            host.BossStruck = (target, player, damage) =>
            {
                struck.Add((target, player, damage));
                if (Now.Phase == BossPhase.Waiting)
                    host.SetBoss(Now.In(BossPhase.Fighting, now));
                return damage * 2;
            };
            HitTarget him = HitTarget.Boss(Hush.Number), part = HitTarget.BossPart(Hush.Number);
            var answers = AnswersOf(reed);

            // Hanging, only his Clapper wakes him, and the blow on the Bell is not used up.
            Blow first = Swing(reed);
            Hit(reed, first, him);
            Hit(reed, first, part);
            Hit(reed, first, him);
            Fight(0.5);
            Expect((HitRefusal.NothingThere, 0), (HitRefusal.None, 20), (HitRefusal.AlreadyHit, 0));
            CollectionAssert.AreEqual(new[] { (part, 1, 10) }, struck);
            Assert.AreEqual(BossPhase.Fighting, reed.Guest.Bosses[Hush.Number].Phase);

            Blow second = Swing(reed);
            Hit(reed, second, him);
            Hit(reed, second, part);
            Fight(0.5);
            Expect((HitRefusal.None, 20), (HitRefusal.AlreadyHit, 0));

            // Broken, then out of reach, then gone, then beaten.
            host.SetBoss(Now.With(500, 0));
            Blow third = Swing(reed);
            Hit(reed, third, part);
            Fight(0.5);
            host.SeeBoss(Hush.Number, new Body(180, Ground + 3, 2.4f, 3.2f), null);
            Fight(1);
            Hit(reed, third, him);
            Fight(0.5);
            host.SeeBoss(Hush.Number, null, null);
            Fight(0.1);
            Hit(reed, third, him);
            Fight(0.5);
            Expect((HitRefusal.NothingThere, 0), (HitRefusal.TooFar, 0), (HitRefusal.NothingThere, 0));
            host.SeeBoss(Hush.Number, bell, null);
            foreach (BossPhase over in new[] { BossPhase.Lost, BossPhase.Beaten })
            {
                host.SetBoss(Now.In(over, now));
                Hit(reed, third, him);
                Fight(0.3);
                Expect((HitRefusal.NothingThere, 0));
            }
            // One without a part waits for a blow on himself.
            host.SetBoss(Now.In(BossPhase.Waiting, now));
            Hit(reed, Swing(reed), him);
            Fight(0.5);
            Expect((HitRefusal.None, 20));

            void Expect(params (HitRefusal, int)[] expected)
            {
                CollectionAssert.AreEqual(expected, answers.Select(one => (one.Answer.Refusal, one.Answer.Damage)));
                answers.Clear();
            }
        }

        [Test]
        public void ThreeHitsByFriendsFreeWhoeverIsSnared([Values(ItemKind.StrayHand, ItemKind.Doorknocker)] ItemKind weapon)
        {
            Pc reed = Joined(1, character: Armed(weapon)), wick = JoinedHere(2, 162.5f, Armed());
            HushFights();
            var over = new List<(int, SnareEnd, int?)>();
            reed.Guest.SnareOver += (boss, player, how, by) => over.Add((player, how, by));
            HitTarget snare = HitTarget.Snare(Hush.Number);
            reed.Guest.Opened += (target, until) => Assert.Fail("there is nothing to open");
            reed.Guest.HitAnswered += (hit, answer) => Assert.AreEqual((HitRefusal.None, 0, false), (answer.Refusal, answer.Damage, answer.Opens));
            for (int round = 1; round <= 2; round++)
            {
                Assert.IsTrue(host.Snare(Hush.Number, 2));
                Fight(1);
                var answers = AnswersOf(wick);
                Hit(wick, Swing(wick), snare);
                CollectionAssert.AreEqual(new[] { HitRefusal.NothingThere }, Whys(answers), "nobody frees themselves");
                for (int hit = 1; hit <= 3; hit++)
                {
                    Assert.IsNotNull(host.SnareOf(Hush.Number), $"round {round}, before hit {hit}");
                    Hit(reed, Swing(reed, weapon), snare);
                    Fight(0.5);
                }
                Assert.IsNull(host.SnareOf(Hush.Number));
                Assert.AreEqual(round, over.Count);
                Assert.AreEqual((2, SnareEnd.Freed, (int?)1), over.Last());
                // Two of a snare that ends otherwise do not count for the next.
                Assert.IsTrue(host.Snare(Hush.Number, 2));
                Hit(reed, Swing(reed, weapon), snare);
                Fight(0.5);
                Hit(reed, Swing(reed, weapon), snare);
                Fight(0.5);
                host.EndSnare(Hush.Number, SnareEnd.TimeUp);
                Fight(0.5);
                over.RemoveAll(one => one.Item2 == SnareEnd.TimeUp);
            }
        }

        [Test]
        public void ABossIsHitWhereHeWasAMomentAgo([Values] bool onHisPart)
        {
            Pc reed = Joined(1, character: Armed());
            HushFights();
            Body near = new Body(162, Ground + 1, 1, 1), far = new Body(180, Ground + 1, 1, 1);
            host.SeeBoss(Hush.Number, onHisPart ? far : near, onHisPart ? near : far);
            host.BossStruck = (target, player, damage) => damage;
            Fight(1);
            var answers = AnswersOf(reed);
            HitTarget target = onHisPart ? HitTarget.BossPart(Hush.Number) : HitTarget.Boss(Hush.Number);
            host.SeeBoss(Hush.Number, far, far);
            // Their PC still shows him near.
            Hit(reed, Swing(reed), target);
            Fight(1);
            Hit(reed, Swing(reed), target);
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { HitRefusal.None, HitRefusal.TooFar }, Whys(answers));
        }

        [Test]
        public void OneSwingIsOnTheSnareAndOnTheBossBehindIt()
        {
            Pc reed = Joined(1, character: Armed());
            JoinedHere(2, 162, Armed());
            HushFights();
            host.SeeBoss(Hush.Number, new Body(162, Ground + 2, 2.4f, 3.2f), null);
            host.BossStruck = (target, player, damage) => damage;
            Assert.IsTrue(host.Snare(Hush.Number, 2));
            Fight(1);
            var answers = AnswersOf(reed);
            Blow swing = Swing(reed);
            Hit(reed, swing, HitTarget.Snare(Hush.Number));
            Hit(reed, swing, HitTarget.Boss(Hush.Number));
            Hit(reed, swing, HitTarget.Snare(Hush.Number));
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { (HitRefusal.None, 0), (HitRefusal.None, 10), (HitRefusal.AlreadyHit, 0) },
                answers.Select(one => (one.Answer.Refusal, one.Answer.Damage)));
        }

        [Test]
        public void ThreeKnocksOfTwoFriendsOpenItForEverybody([Values] bool isABoss)
        {
            Pc reed = Joined(1, character: Armed(ItemKind.Doorknocker)), wick = JoinedHere(2, 163.5f, Armed(ItemKind.Doorknocker));
            HushFights();
            host.SeeBoss(Hush.Number, new Body(162, Ground + 1, 1, 1), null);
            int mob = Dummy(162);
            HitTarget target = isABoss ? HitTarget.Boss(Hush.Number) : HitTarget.Mob(mob);
            host.BossStruck = (which, player, damage) => damage;
            Fight(1);
            var opened = new List<(HitTarget, double)>();
            reed.Guest.Opened += (which, till) => opened.Add((which, till));
            wick.Guest.Opened += (which, till) => opened.Add((which, till));
            var answers = AnswersOf(wick);
            Hit(wick, Swing(wick, ItemKind.Doorknocker), target);
            Hit(reed, Swing(reed, ItemKind.Doorknocker), target);
            Fight(0.3);
            Assert.IsEmpty(opened);
            Hit(wick, Swing(wick, ItemKind.Doorknocker), target);
            double until = now + (isABoss ? 1.5 : 3);
            Hit(wick, Swing(wick, ItemKind.Doorknocker), target);
            Fight(0.3);
            CollectionAssert.AreEqual(new[] { (target, until), (target, until) }, opened);
            CollectionAssert.AreEqual(new[] { (9, false), (9, true), (11, false) }, answers.Select(one => (one.Answer.Damage, one.Answer.Opens)));
            if (!isABoss)
                return;
            // Another fight begins with him shut.
            host.SetBoss(Now.In(BossPhase.Waiting, now));
            host.SetBoss(Now.In(BossPhase.Fighting, now));
            Hit(wick, Swing(wick, ItemKind.Doorknocker), target);
            Assert.AreEqual(9, answers.Last().Answer.Damage);
        }

        // Made-up numbers: a blade that also sends something flying.
        [Test]
        public void OneUseMayBringForthPiecesOfTwoKinds()
        {
            Weapon both = Weapon.StrayHand.And(new AttackPiece(AttackKind.Flies, new Power(7, 12f, 20f, 0.6f)));
            Assert.Throws<ArgumentException>(() => both.And(new AttackPiece(AttackKind.Runs, new Power(1, 1))));
            Assert.AreEqual((2, 1), (both.Pieces, Weapon.StrayHand.Pieces));
            host = new WorldHost(truth, objects, loose, visits, weapons: kind => kind == ItemKind.StrayHand ? both : Weapon.Find(kind));
            Pc reed = Joined(1, character: Armed());
            int near = Dummy(162), far = Dummy(170), further = Dummy(171), light = 0;
            host.LightWon += (player, much) => light += much;
            Fight(1);
            var answers = AnswersOf(reed);
            Blow blow = Swing(reed);
            Hit(reed, blow, HitTarget.Mob(near));
            Hit(reed, blow, HitTarget.Mob(far));
            Fight(0.6);
            Hit(reed, blow, HitTarget.Mob(far), piece: 1);
            Hit(reed, blow, HitTarget.Mob(further), piece: 1);
            Hit(reed, blow, HitTarget.Mob(near), piece: 2);
            Fight(0.6);
            CollectionAssert.AreEqual(new[]
            {
                (HitRefusal.None, 10), (HitRefusal.TooFar, 0), (HitRefusal.None, 7), (HitRefusal.AlreadyHit, 0), (HitRefusal.UnknownUse, 0)
            }, answers.Select(one => (one.Answer.Refusal, one.Answer.Damage)));
            Assert.AreEqual(1, light, "once for the use");

            // Both pieces may be on the same one.
            Blow next = Swing(reed);
            Hit(reed, next, HitTarget.Mob(near));
            Hit(reed, next, HitTarget.Mob(near), piece: 1);
            Fight(0.6);
            Assert.AreEqual(60_000 - 27, Mobs[near].Health);
        }

        [Test]
        public void ANoteAndAShotReachWhatTheyAreOn()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.LowNote, ItemKind.Springbow));
            int mob = Dummy(164);
            Fight(1);
            var answers = AnswersOf(reed);
            Blow note = Swing(reed, ItemKind.LowNote);
            Fight(0.3);
            Hit(reed, note, HitTarget.Mob(mob));
            Blow shot = Swing(reed, ItemKind.Springbow, 3);
            Fight(0.3);
            Hit(reed, shot, HitTarget.Mob(mob));
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { (HitRefusal.None, 26), (HitRefusal.None, 12) }, answers.Select(one => (one.Answer.Refusal, one.Answer.Damage)));
        }

        // ---- A stone

        [Test]
        public void ABattedStoneFliesTheSameForEverybodyAndHitsForWhoeverBattedIt()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.NineSkips)), wick = JoinedHere(2, 166.5f, Armed()), friend = Joined(3, 170.5f, Armed());
            int mob = Dummy(163);
            Fight(1);
            var copies = new Dictionary<Pc, SkipStone>();
            foreach (Pc pc in pcs)
            {
                pc.Guest.WeaponUsed += blow =>
                {
                    if (blow.Weapon == ItemKind.NineSkips)
                        copies[pc] = new SkipStone(blow);
                };
                pc.Guest.Turned += (thrower, use, bat) =>
                {
                    Assert.AreEqual((1, copies[pc].Use), (thrower, use));
                    copies[pc].Bat(pc.Guest.World, bat.Player, bat.X, bat.Y, bat.DirX, bat.DirY, bat.FacesLeft, bat.Leaves, bat.Skips);
                };
            }
            Blow thrown = Swing(reed, ItemKind.NineSkips);
            copies[reed] = new SkipStone(thrown);
            for (int i = 0; i < 100 && !(copies.TryGetValue(wick, out SkipStone near) && near.At(truth, now).X > 165.5f); i++)
                Fight(Tick);
            StoneState there = copies[wick].At(truth, now);
            Assert.That(there.X, Is.InRange(165.5f, 166.5f));
            Blow swing = Swing(wick, dirX: -1);
            var mine = new StoneBat(2, there.X, there.Y, -1, 0.25f, true, now + SkipStone.Held, there.Skips);
            wick.Guest.Bat(swing.Use, 1, thrown.Use, 0, mine, wick.Body);
            copies[wick].Bat(truth, 2, mine.X, mine.Y, mine.DirX, mine.DirY, mine.FacesLeft, mine.Leaves, mine.Skips);
            // A second bat of the same flight is too late.
            var refused = RefusedOf(friend);
            Blow late = Swing(friend, dirX: -1);
            friend.Guest.Bat(late.Use, 1, thrown.Use, 0, mine, friend.Body);
            Fight(0.25);
            CollectionAssert.AreEqual(new[] { (WeaponAsk.Turn, late.Use, HitRefusal.TooLate) }, refused);
            SkipStone truly = host.Weapons.StoneOf(1, thrown.Use);
            Assert.AreEqual((1, 2), (truly.Flight, truly.Owner));
            Assert.AreEqual(3, copies.Count);
            StoneState at = truly.At(truth, now);
            foreach (KeyValuePair<Pc, SkipStone> copy in copies)
            {
                StoneState its = copy.Value.At(copy.Key.Guest.World, now);
                Assert.AreEqual((1, 2, at.Skips), (copy.Value.Flight, copy.Value.Owner, its.Skips), $"player {copy.Key.Player}");
                Assert.AreEqual(at.X, its.X, 0.01f, $"player {copy.Key.Player}");
                Assert.AreEqual(at.Y, its.Y, 0.01f, $"player {copy.Key.Player}");
            }

            var answers = AnswersOf(wick);
            var hit = new WeaponHit(1, thrown.Use, HitTarget.Mob(mob), now, flight: 1);
            var from = new List<float>();
            host.IsGuarded = (which, body) =>
            {
                from.Add(body.X);
                return false;
            };
            wick.Guest.Hit(hit, now, wick.Body);
            Assert.AreEqual(HitRefusal.None, answers.Single().Answer.Refusal);
            Assert.AreEqual(mine.X, from.Single(), 0.01f, "where it was batted");
            Assert.AreEqual(60_000 - answers.Single().Answer.Damage, Mobs[mob].Health);
            // It is no longer the thrower's.
            var theirs = AnswersOf(reed);
            reed.Guest.Hit(hit, now, reed.Body);
            // And these flights never were.
            foreach (int flight in new[] { -1, 2, 99 })
                reed.Guest.Hit(new WeaponHit(1, thrown.Use, HitTarget.Mob(mob), now, flight: flight), now, reed.Body);
            Fight(0.5);
            CollectionAssert.AreEqual(Enumerable.Repeat(HitRefusal.UnknownUse, 4), Whys(theirs));
        }

        // ---- What stands

        [Test]
        public void AFlameSticksTheSameForEverybodyUntilItsBlockIsDugOrItsTimeIsOver()
        {
            var block = new Spot(163, Ground);
            truth[block] = new Block(BlockKind.Stone);
            Pc reed = Joined(1, character: Armed(ItemKind.PocketCandle)), friend = Joined(2, 164.5f), wick = JoinedHere(3, 158.5f, With());
            Stick();
            Assert.AreEqual(1, host.Weapons.Flames.All.Count);
            Everybody();
            AssertTheSameStands(Joined(4, 159.5f));
            AssertTheSameStands(JoinedHere(5, 159.5f, With()));
            double until = host.Weapons.Flames.All[0].Until;
            Stick();
            Assert.Greater(host.Weapons.Flames.All.Single().Until, until, "it burns as if new");
            Everybody();

            Assert.AreEqual(Refusal.None, friend.Guest.Dig(block, friend.Body));
            Fight(0.5);
            Assert.IsEmpty(host.Weapons.Flames.All);
            Everybody();

            truth[block] = new Block(BlockKind.Stone);
            host.Changed(block);
            Fight(1);
            Stick();
            Assert.AreEqual(1, friend.Guest.Flames.All.Count);
            now += 121;
            Fight(0.5);
            Assert.IsEmpty(friend.Guest.Flames.All);
            Everybody();
            Stick();
            Assert.AreEqual(1, friend.Guest.Flames.All.Count);
            host.Weapons.Flames.Clear();
            Fight(0.5);
            Assert.IsEmpty(friend.Guest.Flames.All);
            Everybody();
            var refused = RefusedOf(reed);
            reed.Guest.Leave(LeftThing.Flame, 5000, block, reed.Body, CellSide.Left);
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { (WeaponAsk.Leave, 5000, HitRefusal.UnknownUse) }, refused);

            void Stick()
            {
                Swing(reed, ItemKind.PocketCandle);
                Fight(0.5);
                Blow second = Swing(reed, ItemKind.PocketCandle, 2);
                Fight(0.25);
                reed.Guest.Leave(LeftThing.Flame, second.Use, block, reed.Body, CellSide.Left);
                Fight(0.5);
            }

            void Everybody()
            {
                foreach (Pc pc in pcs)
                    AssertTheSameStands(pc);
            }
        }

        private void Plant(Pc pc, Spot foot)
        {
            Blow blow = Swing(pc, ItemKind.StreetLamp);
            Fight(0.4);
            pc.Guest.Leave(LeftThing.Lamp, blow.Use, foot, pc.Body);
            Fight(0.5);
            Assert.AreEqual(new PlantedLamp(pc.Player, foot), objects.Lamps.Of(pc.Player));
            foreach (Pc one in pcs)
                AssertTheSameStands(one);
        }

        [Test]
        public void ALampStandsForEverybodyAndAFriendMaySwingFromItUntilItIsGone([Values] bool isTheHosts, [Range(1, 6)] int end)
        {
            Pc reed = Attacker(isTheHosts, 160.5f, ItemKind.StreetLamp), friend = Joined(2, 163.5f), wick = JoinedHere(3, 158.5f, With());
            var foot = new Spot(162, Ground);
            int player = reed.Player;
            Plant(reed, foot);
            AssertTheSameStands(Joined(4, 159.5f));
            var lost = new List<ThreadLoss>();
            friend.Guest.ThreadLost += lost.Add;
            friend.Guest.ThreadLost += why => Assert.AreEqual(why == ThreadLoss.Ended, friend.Guest.Objects.Lamps.Of(player) != null, "the thread first");
            ThreadEnd hook = ThreadEnd.OnLamp(player);
            Assert.AreEqual(Refusal.None, friend.Guest.Hold(hook, friend.Body));
            Fight(0.5);
            Assert.AreEqual(hook, host.ThreadOf(2));
            Assert.AreEqual(hook, wick.Guest.Threads[2]);
            Assert.AreEqual(hook, friend.Guest.Held);
            CollectionAssert.IsEmpty(lost);
            Assert.IsTrue(friend.Guest.Objects.IsProtected(foot), "no Block goes there");
            List<byte> heard = Joined(5, 159.5f).ToGuest.Sent.Select(message => message[0]).ToList();
            Assert.Less(heard.IndexOf(99), heard.IndexOf(79), "the lamp before the thread that is on it");

            if (end == 1)
            {
                Blow pull = Swing(reed, ItemKind.StreetLamp, 2);
                Fight(0.1);
                reed.Guest.PullOut(pull.Use, reed.Body);
            }
            else if (end == 2)
                reed.Guest.CallBack(reed.Body);
            else if (end == 3)
                friend.Guest.Dig(new Spot(162, Ground - 1), friend.Body);
            else if (end == 4)
            {
                int sent = friend.ToGuest.Sent.Count;
                if (isTheHosts)
                    host.Disconnect(player);
                else
                    Leave(reed);
                pcs.Remove(reed);
                Assert.IsTrue(friend.ToGuest.Sent.Skip(sent).Any(message => message[0] == 99), "at once");
            }
            else if (end == 5)
                HostsBag(reed).Put(10, new Stack(ItemKind.Brick, 1));
            else
                host.Weapons.Lamps.Clear();
            Fight(0.5);
            Assert.IsNull(objects.Lamps.Of(player));
            foreach (Pc pc in pcs)
                AssertTheSameStands(pc);
            Assert.IsTrue(host.ThreadOf(2).IsNothing);
            Assert.IsEmpty(wick.Guest.Threads);
            CollectionAssert.AreEqual(new[] { ThreadLoss.Ended }, lost);
            friend.Guest.Hold(hook, friend.Body);
            Fight(0.5);
            Assert.AreEqual(ThreadLoss.Refused, lost.Last(), "nothing there");
        }

        [Test]
        public void ALampIsHeldOnlyFromNearAndNotThroughAWall()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.StreetLamp)), friend = Joined(2, 169.5f);
            Plant(reed, new Spot(162, Ground));
            Assert.AreEqual(ThreadEnd.OnLamp(1), Held(168f), "a little nearer");
            Assert.IsTrue(Held(168.6f).IsNothing, "too far");
            for (int up = 0; up < 6; up++)
            {
                truth[new Spot(164, Ground + up)] = new Block(BlockKind.Stone);
                host.Changed(new Spot(164, Ground + up));
            }
            Assert.IsTrue(Held(166.5f).IsNothing, "through a wall");

            ThreadEnd Held(float x)
            {
                friend.Body = new Body(x, Ground + 0.4f, 0.8f, 0.8f);
                host.See(2, friend.Body);
                friend.Guest.Hold(ThreadEnd.OnLamp(1), friend.Body);
                Fight(0.5);
                return host.ThreadOf(2);
            }
        }

        [Test]
        public void ANoToALampIsHeard()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.StreetLamp));
            var refused = RefusedOf(reed);
            Blow blow = Swing(reed, ItemKind.StreetLamp);
            reed.Guest.Leave(LeftThing.Lamp, blow.Use, new Spot(162, Ground + 1), reed.Body);
            reed.Guest.PullOut(blow.Use, reed.Body);
            reed.Guest.CallBack(reed.Body);
            Fight(0.5);
            CollectionAssert.AreEqual(new[]
            {
                (WeaponAsk.Leave, blow.Use, HitRefusal.NothingThere), (WeaponAsk.PullOut, blow.Use, HitRefusal.UnknownUse),
                (WeaponAsk.CallBack, 0, HitRefusal.NothingThere)
            }, refused);
        }

        private void PutBox(Pc pc, Spot cell)
        {
            Blow blow = Swing(pc, ItemKind.GrumpyBox);
            Fight(0.3);
            pc.Guest.Leave(LeftThing.Box, blow.Use, cell, pc.Body);
            Fight(0.5);
            Assert.AreEqual(cell, objects.Boxes.Of(pc.Player)?.Cell);
        }

        [Test]
        public void ABoxPlaysForAMobAndItsFistHurtsIt()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.GrumpyBox)), wick = JoinedHere(2, 158.5f, With());
            PutBox(reed, new Spot(162, Ground));
            var tunes = new Dictionary<Pc, List<double>>();
            var fists = new List<(int, bool, int)>();
            foreach (Pc pc in pcs)
            {
                tunes[pc] = new List<double>();
                pc.Guest.TunePlays += (owner, from) => tunes[pc].Add(from);
                pc.Guest.BoxPunches += (owner, up, side) => fists.Add((owner, up, side));
            }
            var struck = new List<(int, int, int)>();
            host.MobStruck += (which, player, damage) => struck.Add((which, player, damage));
            Fight(2);
            Assert.IsEmpty(tunes[wick], "nobody is there");
            int mob = Dummy(164);
            Fight(0.3);
            Assert.AreEqual(1, tunes[reed].Count);
            Assert.AreEqual(objects.Boxes.Of(1).TuneFrom, reed.Guest.Objects.Boxes.Of(1).TuneFrom, "at the true time");
            // Every 3 seconds.
            Fight(10.1);
            Assert.AreEqual(4, tunes[wick].Count);
            CollectionAssert.AreEqual(tunes[wick], tunes[reed]);
            CollectionAssert.AreEqual(Enumerable.Repeat((1, false, 1), 8), fists);
            CollectionAssert.AreEqual(Enumerable.Repeat((mob, 1, 38), 4), struck);
            Assert.AreEqual(60_000 - 4 * 38, Mobs[mob].Health);

            var seen = MobHitsOf(wick);
            host.IsGuarded = (which, from) => from.X == 162.5f;
            Fight(3);
            Assert.AreEqual(4, struck.Count, "a gate is in the way");
            Assert.AreEqual((mob, true), seen.Select(one => (one.Mob, one.Blocked)).Single());
            Assert.IsNull(reed.Guest.Objects.Boxes.Of(1).TuneFrom, "it sulks there too");
        }

        [Test]
        public void AFistInTheBackOfAHillRamHurtsItHalfAsMuchAgain([Values] bool fromBehind)
        {
            Pc reed = Joined(1, character: Armed(ItemKind.GrumpyBox));
            PutBox(reed, new Spot(162, Ground));
            var struck = new List<int>();
            host.MobStruck += (which, player, damage) => struck.Add(damage);
            Ram(164.2f, facesRight: fromBehind);
            Fight(1);
            CollectionAssert.AreEqual(new[] { fromBehind ? 57 : 38 }, struck);
        }

        [Test]
        public void ABoxStrikesABossOnlyWhileHeFights()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.GrumpyBox));
            host.SetBoss(Hanging);
            host.SeeBoss(Hush.Number, new Body(164.5f, Ground + 1.6f, 2.4f, 3.2f), null);
            PutBox(reed, new Spot(162, Ground));
            var struck = new List<(HitTarget, int, int)>();
            host.BossStruck = (target, player, damage) =>
            {
                struck.Add((target, player, damage));
                return damage;
            };
            Fight(2);
            Assert.IsNull(objects.Boxes.Of(1).TuneFrom);
            host.SetBoss(Now.In(BossPhase.Fighting, now));
            Fight(1);
            CollectionAssert.AreEqual(new[] { (HitTarget.Boss(Hush.Number), 1, 38) }, struck);
        }

        [Test]
        public void AFistMayBeatOneOfTwoAndTheOtherIsHurtAllTheSame()
        {
            Pc reed = JoinedHere(1, 160.5f, Armed(ItemKind.GrumpyBox));
            PutBox(reed, new Spot(162, Ground));
            int weak = Dummy(164, 20), strong = Dummy(164.2f);
            // Whoever hears of the first may take the second away.
            int last = Dummy(164.4f);
            host.MobStruck += (which, player, damage) =>
            {
                if (which == strong)
                    host.MobTakenAway(last);
            };
            Fight(1);
            Assert.IsFalse(Mobs.Has(weak));
            Assert.AreEqual(60_000 - 38, Mobs[strong].Health);
        }

        [Test]
        public void WhoeverStepsOnALidStartsTheTuneAtOnceAndEverybodyHearsTheSame([Values] bool isTheHosts)
        {
            Pc reed = Attacker(isTheHosts, 160.5f, ItemKind.GrumpyBox), friend = Joined(2, 163.5f), wick = JoinedHere(3, 158.5f, With());
            int owner = reed.Player;
            Assert.AreEqual(HitRefusal.NothingThere, friend.Guest.StartTune(owner, now, friend.Body));
            PutBox(reed, new Spot(162, Ground));
            double from = now;
            Assert.AreEqual(HitRefusal.None, friend.Guest.StartTune(owner, from, friend.Body));
            Assert.AreEqual(from, friend.Guest.Objects.Boxes.Of(owner).TuneFrom);
            Fight(0.3);
            foreach (Pc pc in pcs)
                Assert.AreEqual(from, pc.Guest.Objects.Boxes.Of(owner).TuneFrom, $"player {pc.Player}");
            Fight(1);
            foreach (Pc pc in pcs)
                Assert.IsNull(pc.Guest.Objects.Boxes.Of(owner).TuneFrom, $"player {pc.Player}");
            Assert.AreEqual(HitRefusal.TooOften, friend.Guest.StartTune(owner, now, friend.Body), "it sulks");
            Fight(3);
            Assert.AreEqual(HitRefusal.None, wick.Guest.StartTune(owner, now, wick.Body), "asked");
            Assert.IsNull(objects.Boxes.Of(owner).TuneFrom, "from too far away");
        }

        [Test]
        public void ANoToATuneSilencesItUnlessItPlaysForSomebodyElse()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.GrumpyBox)), friend = Joined(2, 172.5f);
            PutBox(reed, new Spot(162, Ground));
            var refused = RefusedOf(friend);
            GrumpyBox there = friend.Guest.Objects.Boxes.Of(1);
            Assert.AreEqual(HitRefusal.None, friend.Guest.StartTune(1, now, friend.Body));
            Assert.IsNotNull(there.TuneFrom);
            Fight(0.5);
            Assert.IsNull(there.TuneFrom);
            CollectionAssert.AreEqual(new[] { (WeaponAsk.Tune, 1, HitRefusal.TooFar) }, refused);

            Assert.AreEqual(HitRefusal.None, friend.Guest.StartTune(1, now, friend.Body));
            reed.Guest.StartTune(1, now, reed.Body);
            Fight(0.5);
            Assert.AreEqual(2, refused.Count);
            Assert.IsNotNull(objects.Boxes.Of(1).TuneFrom);
            Assert.AreEqual(objects.Boxes.Of(1).TuneFrom, there.TuneFrom);
        }

        [Test]
        public void ATuneIsToldToAllOnlyWhenItChanges()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.GrumpyBox)), far = Joined(2, 172.5f), wick = JoinedHere(3, 158.5f, With());
            PutBox(reed, new Spot(162, Ground));
            var heard = new List<double>();
            wick.Guest.TunePlays += (owner, from) => heard.Add(from);
            double first = now;
            reed.Guest.StartTune(1, first, reed.Body);
            Fight(0.2);
            int before = reed.ToGuest.Sent.Count(message => message[0] == 102);
            for (int i = 0; i < 40; i++)
                far.Guest.StartTune(1, now, far.Body);
            Fight(0.2);
            Assert.AreEqual(before, reed.ToGuest.Sent.Count(message => message[0] == 102), "a no is nobody else's");
            reed.Guest.StartTune(1, now, reed.Body);
            Fight(0.2);
            CollectionAssert.AreEqual(new[] { first }, heard);
            Assert.AreEqual(first, far.Guest.Objects.Boxes.Of(1).TuneFrom, "it plays for somebody else");
            reed.Guest.StartTune(1, first - 0.1, reed.Body);
            Fight(0.15);
            CollectionAssert.AreEqual(new[] { first, first - 0.1 }, heard, "of two starts the earlier");
        }

        [Test]
        public void WhoeverJoinsHearsATuneThatPlays()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.GrumpyBox));
            PutBox(reed, new Spot(162, Ground));
            Pc late = Connect(2, 163.5f);
            var heard = new List<double>();
            late.Guest.TunePlays += (owner, at) => heard.Add(at);
            double from = now;
            Assert.AreEqual(HitRefusal.None, reed.Guest.StartTune(1, from, reed.Body));
            Fight(0.2);
            late.Guest.Join();
            Fight(0.4);
            Assert.IsTrue(late.Guest.IsIn);
            CollectionAssert.AreEqual(new[] { from }, heard);
            Assert.AreEqual(from, late.Guest.Objects.Boxes.Of(1).TuneFrom);
        }

        [Test]
        public void TheHostsWordOnATuneCountsAfterARestartButNotWhenItsFistHasCome()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.GrumpyBox));
            PutBox(reed, new Spot(162, Ground));
            reed.Guest.StartTune(1, now, reed.Body);
            Fight(1.2);
            Assert.IsNull(reed.Guest.Objects.Boxes.Of(1).TuneFrom);
            reed.Guest.Hear(reed.ToGuest.Sent.Last(message => message[0] == 102));
            Assert.IsNull(reed.Guest.Objects.Boxes.Of(1).TuneFrom, "that tune is over");

            host.Weapons.Boxes.Clear();
            Fight(0.1);
            PutBox(reed, new Spot(162, Ground));
            Assert.AreEqual(HitRefusal.TooOften, reed.Guest.StartTune(1, now, reed.Body), "otherwise this shows nothing");
            Dummy(164);
            Fight(0.3);
            Assert.IsNotNull(objects.Boxes.Of(1).TuneFrom);
            Assert.AreEqual(objects.Boxes.Of(1).TuneFrom, reed.Guest.Objects.Boxes.Of(1).TuneFrom);
        }

        [Test]
        public void ABoxThatMovesFallsOrGoesDoesSoForEverybody()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.GrumpyBox)), friend = Joined(2, 163.5f), wick = JoinedHere(3, 158.5f, With());
            PutBox(reed, new Spot(162, Ground));
            Same();
            GrumpyBox there = friend.Guest.Objects.Boxes.Of(1);
            PutBox(reed, new Spot(161, Ground));
            Same();
            Assert.AreSame(there, friend.Guest.Objects.Boxes.Of(1), "the same box, moved");
            AssertTheSameStands(Joined(4, 159.5f));

            Assert.AreEqual(Refusal.None, friend.Guest.Dig(new Spot(161, Ground - 1), friend.Body));
            Fight(0.5);
            Assert.AreEqual(new Spot(161, Ground - 1), objects.Boxes.Of(1).Cell);
            Same();
            HostsBag(reed).Put(10, new Stack(ItemKind.Brick, 1));
            Fight(0.5);
            Assert.IsEmpty(objects.Boxes.All);
            Same();
            HostsBag(reed).Put(10, new Stack(ItemKind.GrumpyBox, 1));
            PutBox(reed, new Spot(162, Ground));
            Leave(reed);
            Assert.IsEmpty(wick.Guest.Objects.Boxes.All);
            Fight(0.5);
            Same();

            void Same()
            {
                foreach (Pc pc in pcs)
                    AssertTheSameStands(pc);
            }
        }

        // ---- What cannot be

        // One of each request about weapons, as a PC sends it.
        private List<byte[]> OneOfEachWithWeapons(Pc pc, int mob)
        {
            int from = pc.ToHost.Sent.Count;
            Blow blow = Swing(pc);
            Hit(pc, blow, HitTarget.Mob(mob));
            pc.Guest.Bat(blow.Use, 1, 1, 0, new StoneBat(1, 160.5f, Ground, 1, 0, false, now, 0), pc.Body);
            pc.Guest.Leave(LeftThing.Flame, blow.Use, new Spot(161, Ground), pc.Body);
            pc.Guest.PullOut(blow.Use, pc.Body);
            pc.Guest.CallBack(pc.Body);
            pc.Guest.StartTune(1, now, pc.Body);
            pc.Guest.BreakOff(blow.Use, pc.Body);
            return pc.ToHost.Sent.Skip(from).ToList();
        }

        [Test]
        public void ARequestWithAWeaponIsReadWholeOrNotAtAllAndCountsOnce()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.GrumpyBox)), wick = JoinedHere(2, 158.5f, With());
            PutBox(reed, new Spot(162, Ground));
            int mob = Dummy(168);
            Mobs.Set(mob, Mobs[mob].At(161.5f, Ground + 5, true));
            Fight(1);
            List<byte[]> requests = OneOfEachWithWeapons(reed, mob);
            CollectionAssert.AreEquivalent(Enumerable.Range(24, 8), requests.Select(request => (int)request[0]));
            reed.ToHost.Cut();
            int heard = 0;
            wick.Guest.WeaponUsed += blow => heard++;
            int answers = reed.ToGuest.Sent.Count;
            foreach (byte[] request in requests)
            {
                for (int length = 1; length < request.Length; length++)
                    host.Hear(1, request.Take(length).ToArray());
                host.Hear(1, request.Append((byte)0).ToArray());
            }
            Assert.AreEqual((0, answers, 60_000), (heard, reed.ToGuest.Sent.Count, Mobs[mob].Health), "nothing of it was done");
            foreach (byte[] request in requests)
            {
                host.Hear(1, request);
                host.Hear(1, request);
            }
            Assert.AreEqual((1, 60_000 - 10), (heard, Mobs[mob].Health), "each once");
        }

        [Test]
        public void ARequestThatThisGameDoesNotKnowIsNotAnsweredAndDoesNotCount()
        {
            Pc reed = Joined(1, character: Armed()), wick = JoinedHere(2, 158.5f, With());
            int uses = 0;
            wick.Guest.WeaponUsed += blow => uses++;
            Swing(reed);
            byte[] good = reed.ToHost.Sent.Last();
            reed.ToHost.Cut();
            int answers = reed.ToGuest.Sent.Count;
            foreach (byte kind in new byte[] { 0, 63, 255 })
            {
                // No more than who asks, the number and the place.
                byte[] unknown = good.Take(15).ToArray();
                unknown[0] = kind;
                host.Hear(1, unknown);
            }
            Assert.AreEqual((0, answers), (uses, reed.ToGuest.Sent.Count));
            host.Hear(1, good);
            Assert.AreEqual(1, uses, "its number is still free");
        }

        [Test]
        public void ARequestThatNamesWhatIsNotIsDropped()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.GrumpyBox)), wick = JoinedHere(2, 158.5f, With());
            PutBox(reed, new Spot(162, Ground));
            // Too far to start the box, which would refuse the tune while it sulks.
            int mob = Dummy(168);
            Fight(1);
            Dictionary<byte, byte[]> good = OneOfEachWithWeapons(reed, mob).ToDictionary(request => request[0]);
            reed.ToHost.Cut();
            int answers = reed.ToGuest.Sent.Count;
            int uses = 0;
            wick.Guest.WeaponUsed += blow => uses++;
            // Behind kind, stay, number and place, which are 15 bytes.
            byte[] nan = BitConverter.GetBytes(float.NaN), never = BitConverter.GetBytes(double.PositiveInfinity);
            Bad(24, 4, 255, 255);
            Bad(24, 6, 255, 255);
            foreach (int at in new[] { 8, 12, 16, 20, 33 })
                Bad(24, at, nan);
            Bad(24, 16, new byte[8]);
            Bad(24, 24, never);
            Bad(24, 37, 2);
            Bad(26, 0, 0);
            Bad(26, 0, 33);
            Bad(26, 23, never);
            foreach (int at in new[] { 16, 20, 24, 28 })
                Bad(27, at, nan);
            Bad(27, 24, new byte[8]);
            Bad(27, 32, 2);
            Bad(27, 33, never);
            Bad(28, 0, 0);
            Bad(28, 0, 5);
            Bad(28, 9, (byte)(CellSide.Slope + 1));
            Bad(31, 4, never);
            // On nothing, and on what has no name: they have no part, the byte after the number of a Mob.
            foreach (byte on in new byte[] { 0, (byte)(HitOn.LostThing + 1) })
                host.Hear(1, good[26].Take(32).Append(on).Concat(good[26].Skip(33).Take(4)).Concat(good[26].Skip(38)).ToArray());
            // A list whose length is right and whose count is not.
            host.Hear(1, good[26].Take(15).Append((byte)0).ToArray());
            host.Hear(1, good[26].Take(15).Append((byte)33).Concat(Enumerable.Range(0, 33).SelectMany(i => good[26].Skip(16))).ToArray());
            Assert.AreEqual(answers, reed.ToGuest.Sent.Count);
            Assert.AreEqual(0, uses, "a use that cannot be");
            // Each was dropped for that alone.
            foreach (byte kind in new byte[] { 24, 26, 27, 28, 31 })
                host.Hear(1, good[kind]);
            Assert.AreEqual(1, uses);
            Assert.Greater(reed.ToGuest.Sent.Count, answers);

            void Bad(byte kind, int at, params byte[] what)
            {
                var message = (byte[])good[kind].Clone();
                Array.Copy(what, 0, message, 15 + at, what.Length);
                CollectionAssert.AreNotEqual(good[kind], message);
                host.Hear(1, message);
                Assert.AreEqual(answers, reed.ToGuest.Sent.Count, $"kind {kind}, at {at}");
            }
        }

        [Test]
        public void WhatTheHostSaysIsReadWholeOrNotAtAll()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.NineSkips)), wick = JoinedHere(2, 163.5f,
                Armed(ItemKind.GrumpyBox, ItemKind.StreetLamp, ItemKind.PocketCandle, ItemKind.Doorknocker));
            int mob = Dummy(162);
            Fight(1);
            int from = reed.ToGuest.Sent.Count;
            truth[new Spot(165, Ground)] = new Block(BlockKind.Stone);
            Plant(wick, new Spot(164, Ground));
            Swing(wick, ItemKind.PocketCandle);
            Fight(0.5);
            wick.Guest.Leave(LeftThing.Flame, Swing(wick, ItemKind.PocketCandle, 2).Use, new Spot(165, Ground), wick.Body, CellSide.Left);
            PutBox(wick, new Spot(163, Ground));
            for (int i = 0; i < 3; i++)
                Hit(wick, Swing(wick, ItemKind.Doorknocker), HitTarget.Mob(mob));
            wick.Guest.BreakOff(lastUse, wick.Body);
            Blow thrown = Swing(reed, ItemKind.NineSkips);
            Fight(0.14);
            StoneState at = new SkipStone(thrown).At(truth, now);
            wick.Guest.Bat(Swing(wick, dirX: -1).Use, 1, thrown.Use, 0, new StoneBat(2, at.X, at.Y, -1, 0, true, now, at.Skips), wick.Body);
            Hit(reed, thrown, HitTarget.Mob(mob));
            reed.Guest.CallBack(reed.Body);
            Fight(1.5);
            Dictionary<byte, byte[]> all = reed.ToGuest.Sent.Skip(from).Where(message => message[0] >= 93 && message[0] <= 103).GroupBy(message => message[0])
                .ToDictionary(group => group.Key, group => group.Last());
            CollectionAssert.AreEquivalent(Enumerable.Range(93, 11), all.Keys.Select(kind => (int)kind), "otherwise it was too tame");

            int events = 0;
            reed.Guest.WeaponUsed += blow => events++;
            reed.Guest.UseBrokenOff += (player, use) => events++;
            reed.Guest.Turned += (thrower, use, bat) => events++;
            reed.Guest.HitAnswered += (hit, answer) => events++;
            reed.Guest.WeaponRefused += (what, number, why) => events++;
            reed.Guest.Opened += (target, until) => events++;
            reed.Guest.TunePlays += (owner, when) => events++;
            reed.Guest.BoxPunches += (owner, up, side) => events++;
            foreach (byte[] message in all.Values)
            {
                for (int length = 1; length < message.Length; length++)
                    reed.Guest.Hear(message.Take(length).ToArray());
                reed.Guest.Hear(message.Append((byte)0).ToArray());
            }
            foreach ((byte kind, int place, byte wrong) in new (byte, int, byte)[]
            {
                (97, 1, 0), (97, 1, 12), (97, 6, 0), (97, 6, 12), (103, 13, 2), (103, 14, 2), (103, 14, 0xFE), (96, 32, 12)
            })
            {
                var message = (byte[])all[kind].Clone();
                message[place] = wrong;
                reed.Guest.Hear(message);
            }
            // Nothing opened, and what has no name: they have no part, the byte after the number of a Mob. All else is as it should be.
            foreach (byte on in new byte[] { 0, (byte)(HitOn.LostThing + 1) })
                reed.Guest.Hear(new byte[] { 101, on }.Concat(all[101].Skip(2).Take(4)).Concat(all[101].Skip(7)).ToArray());
            Assert.AreEqual(0, events);
            AssertTheSameStands(reed);
            foreach (byte[] message in all.Values)
                reed.Guest.Hear(message);
            Assert.AreEqual(8, events, "each says something when it is whole");
        }

        [Test]
        public void NoWeaponIsToldOfBeforeTheyAreIn()
        {
            Pc reed = Connect(1, character: Armed());
            Blow blow = Swing(reed);
            Hit(reed, blow, HitTarget.Mob(1));
            reed.Guest.BreakOff(blow.Use, reed.Body);
            reed.Guest.Bat(1, 1, 1, 0, default, reed.Body);
            reed.Guest.Leave(LeftThing.Box, 1, default, reed.Body);
            reed.Guest.PullOut(1, reed.Body);
            reed.Guest.CallBack(reed.Body);
            Assert.AreEqual(HitRefusal.NothingThere, reed.Guest.StartTune(1, now, reed.Body));
            Assert.IsEmpty(reed.ToHost.Sent);
        }

        // ---- All together

        [Test]
        public void EverybodySeesTheSameInTheEndHoweverTheyFight([Range(1, 6)] int seed)
        {
            var random = new Random(seed);
            ItemKind[] weapons =
            {
                ItemKind.StrayHand, ItemKind.Springbow, ItemKind.PocketCandle, ItemKind.NineSkips, ItemKind.LowNote, ItemKind.StreetLamp,
                ItemKind.GrumpyBox, ItemKind.Doorknocker
            };
            var here = new List<Pc>();
            for (int player = 1; player <= 3; player++)
                here.Add(Joined(player, 157.5f + player * 2, Armed(weapons), seed));
            here.Add(JoinedHere(4, 165.5f, Armed(weapons)));
            HushFights();
            host.BossStruck = (target, player, damage) => damage;
            var stood = new HashSet<string>();
            var said = new HashSet<HitRefusal>();
            int beaten = 0, seen = 0;
            foreach (Pc pc in here)
            {
                pc.Guest.HitAnswered += (hit, answer) => said.Add(answer.Refusal);
                pc.Guest.WeaponUsed += blow => seen++;
            }
            here[3].Guest.MobGone += (mob, last, how) => beaten += how == MobEnd.Beaten ? 1 : 0;
            var lately = new Dictionary<int, Blow>();
            var later = new List<(double Time, Action Do)>();
            Fight(40, () =>
            {
                foreach ((double Time, Action Do) due in later.Where(one => one.Time <= now).ToList())
                {
                    later.Remove(due);
                    due.Do();
                }
                while (Mobs.Ids.Count() < 4)
                    Dummy(158 + random.Next(10), 60);
                host.SeeBoss(Hush.Number, new Body(155 + random.Next(12), Ground + 3, 2.4f, 3.2f), null);
                foreach (Pc pc in here)
                {
                    lately.TryGetValue(pc.Player, out Blow blow);
                    switch (random.Next(50))
                    {
                        case 0: case 1: case 2:
                            lately[pc.Player] = Swing(pc, weapons[random.Next(weapons.Length)], 1 + random.Next(3), random.Next(2) * 2 - 1);
                            break;
                        case 3: case 4: case 5: case 6:
                            Hit(pc, blow, random.Next(5) == 0 ? HitTarget.Boss(Hush.Number) : HitTarget.Mob(Mobs.Ids.ElementAtOrDefault(random.Next(4))));
                            break;
                        case 7:
                            pc.Guest.Leave((LeftThing)(1 + random.Next(3)), blow.Use, new Spot(158 + random.Next(10), Ground - random.Next(2)), pc.Body, CellSide.Top);
                            break;
                        case 8: pc.Guest.PullOut(blow.Use, pc.Body); break;
                        case 9: pc.Guest.StartTune(1 + random.Next(4), now, pc.Body); break;
                        case 10: pc.Guest.BreakOff(blow.Use, pc.Body); break;
                        case 11 when random.Next(4) == 0: pc.Guest.CallBack(pc.Body); break;
                        case 12:
                            pc.Guest.Bat(blow.Use, 1 + random.Next(4), lastUse - random.Next(4), random.Next(2),
                                new StoneBat(0, pc.Body.X, pc.Body.Y, 1, 0, false, now, 0), pc.Body);
                            break;
                        case 13: LeaveAsOneShould(pc, (LeftThing)(1 + random.Next(3))); break;
                    }
                }
                if (random.Next(100) == 0)
                {
                    var spot = new Spot(158 + random.Next(10), Ground - 1);
                    truth[spot] = truth[spot].Kind == BlockKind.None ? new Block(BlockKind.Stone) : default;
                    host.Changed(spot);
                }
                if (objects.Lamps.All.Count > 0) stood.Add("lamp");
                if (objects.Boxes.All.Count > 0) stood.Add("box");
                if (host.Weapons.Flames.All.Count > 0) stood.Add("flame");
            });
            Leave(here[0]);
            here[0] = Joined(1, 160.5f, Armed(weapons), seed + 20);
            // Or their fists go on.
            host.Weapons.Boxes.Clear();
            Fight(2);
            CollectionAssert.IsSupersetOf(stood, new[] { "lamp", "box", "flame" }, "otherwise it was too tame");
            CollectionAssert.IsSupersetOf(said, new[] { HitRefusal.None, HitRefusal.AlreadyHit, HitRefusal.TooFar, HitRefusal.UnknownUse }, "otherwise it was too tame");
            Assert.Greater(beaten, 3, "otherwise it was too tame");
            Assert.Greater(seen, 100, "otherwise it was too tame");
            foreach (Pc pc in here)
            {
                AssertTheSameStands(pc);
                AssertTheSameMobs(pc);
                AssertTheSameCharacter(pc);
            }

            // By chance alone nobody gets the second flame, or the right weapon at the right time.
            void LeaveAsOneShould(Pc pc, LeftThing what)
            {
                int way = random.Next(2) * 2 - 1;
                var floor = new Spot((int)Math.Floor(pc.Body.X) + way * (1 + random.Next(2)), Ground - 1);
                if (what == LeftThing.Flame)
                {
                    Swing(pc, ItemKind.PocketCandle, 1, way);
                    later.Add((now + 0.5, () =>
                    {
                        int use = Swing(pc, ItemKind.PocketCandle, 2, way).Use;
                        later.Add((now + 0.3, () => pc.Guest.Leave(what, use, floor, pc.Body, CellSide.Top)));
                    }));
                    return;
                }
                int one = Swing(pc, what == LeftThing.Lamp ? ItemKind.StreetLamp : ItemKind.GrumpyBox, 1, way).Use;
                later.Add((now + 0.4, () => pc.Guest.Leave(what, one, new Spot(floor.X, Ground), pc.Body)));
            }
        }
    }
}
