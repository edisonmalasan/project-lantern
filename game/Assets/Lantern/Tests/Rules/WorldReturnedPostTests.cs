using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Returned Post online (#96, docs/sandbox/ticket-postman.md, section 5). Its numbers and its flight are ReturnedPostTests' matter.
    public sealed partial class WorldMessagesTests
    {
        // What the game of a PC does with shots: they fly there, and its own say whom they hit.
        private sealed class Sky
        {
            public Pc Pc;
            public readonly ShotsInTheAir Air = new ShotsInTheAir();
            public readonly List<Blow> Heard = new List<Blow>(), Straight = new List<Blow>();
            public readonly List<Shot> Ended = new List<Shot>();

            public (HitTarget, Body)[] Seen => Pc.Guest.Mobs.Select(one => (HitTarget.Mob(one.Key), new Body(one.Value.X, one.Value.Y, one.Value.Line.Width, one.Value.Line.Height))).ToArray();
        }

        private Sky SkyOf(Pc pc)
        {
            var sky = new Sky { Pc = pc };
            pc.Guest.WeaponUsed += blow =>
            {
                sky.Heard.Add(blow);
                sky.Air.Add(new Shot(blow));
            };
            pc.Guest.ShotFliesStraight += blow =>
            {
                sky.Straight.Add(blow);
                sky.Air.Add(new Shot(blow));
            };
            return sky;
        }

        private void FlyAll(double seconds, params Sky[] skies) => Fight(seconds, () =>
        {
            foreach (Sky sky in skies)
            {
                var seen = sky.Seen;
                IReadOnlyList<Shot> ended = sky.Air.Advance(sky.Pc.Guest.World, now, seen);
                sky.Ended.AddRange(ended);
                foreach (Shot shot in ended.Concat(sky.Air.Flying).Where(one => one.Blow.Player == sky.Pc.Player).ToList())
                {
                    HitTarget? hit = shot.Struck;
                    if (shot.Follows.IsNobody)
                        foreach ((HitTarget target, Body body) in seen)
                            if (shot.Strikes(body))
                                hit = target;
                    if (!(hit is HitTarget on))
                        continue;
                    sky.Pc.Guest.Hit(new WeaponHit(shot.Blow.Player, shot.Blow.Use, on, now), now, sky.Pc.Body);
                    sky.Air.Remove(shot.Blow.Player, shot.Blow.Use);
                }
            }
        });

        // forged: what this PC says, whatever it knows.
        private Blow Shoots(Sky sky, float dirX, ItemKind weapon = ItemKind.ReturnedPost, HitTarget? forged = null)
        {
            Pc pc = sky.Pc;
            Blow Made(params HitTarget[] aims) => new Blow(pc.Player, lastUse, weapon, weapon, pc.Body.X, pc.Body.Y, dirX, 0, now, aims: aims);
            lastUse++;
            Blow blow = forged is HitTarget aim ? Made(aim) : sky.Air.Ways.Aim(pc.Guest.World, pc.Guest.Marks, Made(), sky.Seen);
            sky.Air.Add(new Shot(blow));
            pc.Guest.Use(blow, pc.Body);
            return blow;
        }

        private Address[] AddressesOn(HitTarget body) => host.Weapons.Marks.AddressesOn(body).ToArray();

        private Pc Poster(bool isTheHosts, float x = 160.5f, params ItemKind[] also) => Attacker(isTheHosts, x, also.Prepend(ItemKind.ReturnedPost).ToArray());

        private void AssertTheSameAddresses(params HitTarget[] bodies)
        {
            foreach (Pc pc in pcs)
                foreach (HitTarget body in bodies)
                    CollectionAssert.AreEqual(AddressesOn(body), pc.Guest.Marks.AddressesOn(body), $"player {pc.Player}: {body}");
        }

        [Test]
        public void TheFirstHitWritesAnAddressForFiveSecondsAndEverybodyHearsOfIt([Values] bool isTheHosts)
        {
            Pc reed = Poster(isTheHosts), glim = Joined(2, 158.5f, Armed());
            HitTarget mob = HitTarget.Mob(Dummy(163));
            Fight(0.5);
            Stabs(reed, mob, ItemKind.ReturnedPost);
            for (int tick = 0; tick < 20 && AddressesOn(mob).Length == 0; tick++)
                Fight(Tick);
            Assert.AreEqual(1, AddressesOn(mob).Length);
            Assert.AreEqual(reed.Player, AddressesOn(mob)[0].Player);
            double wrote = AddressesOn(mob)[0].Until - 5;
            // What a Guest says is heard before the Host's clock goes on.
            Assert.That(wrote, Is.InRange(now - Tick - 1e-6, now + 1e-6));
            Assert.AreEqual(60_000 - 14, Mobs[mob.Number].Health);
            Pc late = Joined(3, 157, Armed());
            Fight(0.3);
            AssertTheSameAddresses(mob);
            Assert.AreEqual((true, false), (late.Guest.Marks.IsAddressed(mob, wrote + 4.9), late.Guest.Marks.IsAddressed(mob, wrote + 5.1)));
            Fight(wrote + 6.3 - now);
            Assert.IsEmpty(AddressesOn(mob));
            AssertTheSameAddresses(mob);
        }

        [Test]
        public void EachFurtherHitWritesItAgainAndAnotherBodyTakesIt()
        {
            Pc wick = Poster(true);
            HitTarget first = HitTarget.Mob(Dummy(163)), second = HitTarget.Mob(Dummy(163, up: 2));
            Fight(0.1);
            Stabs(wick, first, ItemKind.ReturnedPost);
            Fight(2);
            Stabs(wick, first, ItemKind.ReturnedPost);
            Assert.AreEqual(now + 5, AddressesOn(first).Single().Until);
            Fight(0.5);
            Stabs(wick, second, ItemKind.ReturnedPost);
            Fight(0.1);
            Assert.AreEqual((0, 1), (AddressesOn(first).Length, AddressesOn(second).Length));
            AssertTheSameAddresses(first, second);
        }

        [Test]
        public void NoOtherWeaponWritesOne()
        {
            Pc wick = Poster(true, 160.5f, ItemKind.Springbow, ItemKind.StayThere, ItemKind.PocketCandle);
            HitTarget mob = HitTarget.Mob(Dummy(163));
            foreach (ItemKind weapon in new[] { ItemKind.Springbow, ItemKind.StayThere, ItemKind.PocketCandle })
            {
                Fight(0.5);
                Stabs(wick, mob, weapon);
            }
            Assert.Less(Mobs[mob.Number].Health, 60_000 - 20);
            Assert.IsEmpty(AddressesOn(mob));
        }

        [Test]
        public void ThrownAwayItTurnsOnEveryPcAndHits([Values] bool isTheHosts)
        {
            Pc reed = Poster(isTheHosts), glim = Joined(2, 158.5f, Armed());
            Sky his = SkyOf(reed), hers = SkyOf(glim);
            HitTarget mob = HitTarget.Mob(Dummy(166));
            var answers = AnswersOf(reed);
            Fight(0.5);
            Shoots(his, 1);
            FlyAll(1.5, his, hers);
            Assert.AreEqual(60_000 - 14, Mobs[mob.Number].Health);
            Blow blow = Shoots(his, -1);
            CollectionAssert.AreEqual(new[] { mob }, blow.Aims);
            FlyAll(1.5, his, hers);
            Assert.AreEqual(60_000 - 28, Mobs[mob.Number].Health);
            CollectionAssert.AreEqual(new[] { HitRefusal.None, HitRefusal.None }, Whys(answers));
            CollectionAssert.AreEqual(new[] { mob }, hers.Heard.Last().Aims);
            Assert.AreEqual(mob, hers.Ended.Last().Struck, "on the friend's screen too");
            Assert.IsEmpty(his.Straight);
        }

        [Test]
        public void AFriendsBowTurnsToItAndAFlameDoesNot()
        {
            Pc wick = Poster(true), reed = Joined(1, 159.5f, Armed(ItemKind.Springbow, ItemKind.PocketCandle));
            Sky his = SkyOf(wick), theirs = SkyOf(reed);
            HitTarget mob = HitTarget.Mob(Dummy(163));
            var answers = AnswersOf(reed);
            Fight(0.1);
            Stabs(wick, mob, ItemKind.ReturnedPost);
            Fight(0.3);
            Blow bow = Shoots(theirs, -1, ItemKind.Springbow);
            CollectionAssert.AreEqual(new[] { mob }, bow.Aims);
            FlyAll(1.5, his, theirs);
            Assert.AreEqual((HitRefusal.None, 4), (answers.Single().Answer.Refusal, answers.Single().Answer.Damage));
            Assert.AreEqual(1, AddressesOn(mob).Length);

            CollectionAssert.IsEmpty(Shoots(theirs, -1, ItemKind.PocketCandle).Aims);
            Shoots(theirs, -1, ItemKind.PocketCandle, forged: mob);
            FlyAll(1, his, theirs);
            Assert.AreEqual(3, his.Heard.Count);
            CollectionAssert.IsEmpty(his.Heard.Last().Aims, "the Host does not pass it on");
            Assert.AreEqual(1, answers.Count);
        }

        [Test]
        public void AForgedAimGoesAndTheThrowerHearsIt([Values] bool isTheHosts)
        {
            Pc reed = Poster(isTheHosts), glim = Joined(2, 158.5f, Armed());
            Sky his = SkyOf(reed), hers = SkyOf(glim);
            HitTarget behind = HitTarget.Mob(Dummy(155)), before = HitTarget.Mob(Dummy(167));
            var refused = RefusedOf(reed);
            var answers = AnswersOf(reed);
            Fight(0.5);
            Blow blow = Shoots(his, 1, forged: behind);
            FlyAll(1.5, his, hers);
            Assert.IsEmpty(refused, "the use counts");
            Assert.AreEqual((blow.Use, 0), (his.Straight.Single().Use, his.Straight.Single().Aims.Count));
            Assert.IsEmpty(his.Heard);
            Assert.AreEqual(0, hers.Heard.Single().Aims.Count);
            Assert.IsEmpty(hers.Straight);
            Assert.AreEqual((60_000, 60_000 - 14), (Mobs[behind.Number].Health, Mobs[before.Number].Health));
            Assert.AreEqual(HitRefusal.None, answers.Last().Answer.Refusal);
        }

        [Test]
        public void AHitOnSomebodyElseDoesNotCount()
        {
            Pc wick = Poster(true);
            Sky sky = SkyOf(wick);
            HitTarget named = HitTarget.Mob(Dummy(163)), other = HitTarget.Mob(Dummy(163, up: 2));
            var answers = AnswersOf(wick);
            Fight(0.1);
            Stabs(wick, named, ItemKind.ReturnedPost);
            Fight(0.5);
            Blow blow = Shoots(sky, 1);
            CollectionAssert.AreEqual(new[] { named }, blow.Aims);
            Fight(0.2);
            Hit(wick, blow, other);
            Fight(0.2);
            Hit(wick, blow, named);
            Fight(0.2);
            CollectionAssert.AreEqual(new[] { HitRefusal.None, HitRefusal.UnknownUse, HitRefusal.None }, Whys(answers));
            Assert.AreEqual((60_000 - 28, 60_000), (Mobs[named.Number].Health, Mobs[other.Number].Health));
        }

        [Test]
        public void ABeatenMobTakesItsAddressWithIt()
        {
            Pc wick = Poster(true), reed = Joined(1, 159.5f, Armed());
            HitTarget mob = HitTarget.Mob(Dummy(163, 20));
            Fight(0.1);
            Stabs(wick, mob, ItemKind.ReturnedPost);
            Assert.AreEqual(1, AddressesOn(mob).Length);
            Fight(0.5);
            Stabs(wick, mob, ItemKind.ReturnedPost);
            Fight(0.3);
            Assert.IsFalse(Mobs.Has(mob.Number));
            Assert.IsEmpty(AddressesOn(mob));
            AssertTheSameAddresses(mob);
        }

        [Test]
        public void WhoeverLeavesTakesTheirAddressAlong()
        {
            Pc wick = Poster(true), reed = Joined(1, 159.5f, Armed(ItemKind.ReturnedPost));
            HitTarget mob = HitTarget.Mob(Dummy(163));
            Fight(0.1);
            Stabs(wick, mob, ItemKind.ReturnedPost);
            Stabs(reed, mob, ItemKind.ReturnedPost);
            Fight(0.3);
            CollectionAssert.AreEquivalent(new[] { 9, 1 }, AddressesOn(mob).Select(one => one.Player), "one for each");
            Leave(reed);
            Fight(0.1);
            Assert.AreEqual(9, AddressesOn(mob).Single().Player);
        }

        [Test]
        public void ABossAndHisPartHaveOneEachUntilTheyAreGone()
        {
            Pc wick = Poster(true), reed = Joined(1, 159.5f, Armed(ItemKind.ReturnedPost));
            HitTarget him = HitTarget.Boss(7), part = HitTarget.BossPart(7);
            var state = new BossState(7, new Area(150, Ground, 30, 9), BossPhase.Fighting, now, 1, 500, 50);
            Begins();
            Stabs(wick, him, ItemKind.ReturnedPost);
            Stabs(reed, part, ItemKind.ReturnedPost);
            Fight(0.3);
            Assert.AreEqual((9, 1), (AddressesOn(him).Single().Player, AddressesOn(part).Single().Player));
            AssertTheSameAddresses(him, part);
            host.SetBoss(state.With(480, 0));
            Assert.AreEqual((1, 0), (AddressesOn(him).Length, AddressesOn(part).Length), "his part is broken");
            Begins();
            Stabs(reed, part, ItemKind.ReturnedPost);
            Fight(0.3);
            Assert.AreEqual((1, 1), (AddressesOn(him).Length, AddressesOn(part).Length));
            host.SetBoss(state.In(BossPhase.Lost, now));
            Assert.AreEqual((0, 0), (AddressesOn(him).Length, AddressesOn(part).Length));

            // The blow that breaks it writes nothing there.
            Begins();
            host.BossStruck = (target, player, damage) =>
            {
                host.SetBoss(state.With(500, 0));
                return damage;
            };
            Stabs(reed, part, ItemKind.ReturnedPost);
            Fight(0.3);
            Assert.IsEmpty(AddressesOn(part));

            void Begins()
            {
                host.SetBoss(state);
                host.SeeBoss(7, new Body(163, Ground + 2, 2, 4), new Body(163, Ground + 1, 1, 1));
                Fight(0.1);
            }
        }

        [Test]
        public void ADamagedMessageAboutAnAddressChangesNothing()
        {
            Pc wick = Poster(true), reed = Joined(1, 158.5f, Armed());
            HitTarget mob = HitTarget.Mob(Dummy(163));
            Fight(0.1);
            Stabs(wick, mob, ItemKind.ReturnedPost);
            Fight(0.3);
            byte[] sent = reed.ToGuest.Sent.Last(message => message[0] == AboutMarks);
            // Nothing else on this body, and one address of 12 bytes.
            Assert.AreEqual(8 + 3 * 2 + 2 + 12, sent.Length);
            for (int length = 1; length <= sent.Length + 1; length++)
                if (length != sent.Length)
                    reed.Guest.Hear(sent.Concat(new byte[1]).Take(length).ToArray());
            var wrong = (byte[])sent.Clone();
            BitConverter.GetBytes(double.NaN).CopyTo(wrong, 20);
            reed.Guest.Hear(wrong);
            Assert.AreEqual(1, reed.Guest.Marks.AddressesOn(mob).Count);
            AssertTheSameAddresses(mob);
        }

        [Test]
        public void WhatFollowsSomebodySendsNoBallOn()
        {
            Pc wick = Poster(true, 160.5f, ItemKind.SnowRoller);
            Sky sky = SkyOf(wick);
            var answers = AnswersOf(wick);
            Fight(0.1);
            Swing(wick, ItemKind.SnowRoller);
            Fight(2.1);
            HitTarget ball = HitTarget.Roller(host.Rollers.Single().Number);
            wick.Body = new Body(175.4f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(wick.Player, wick.Body);
            HitTarget mob = HitTarget.Mob(Dummy(179));
            Stabs(wick, mob, ItemKind.ReturnedPost);
            Fight(0.4);
            Blow follows = Shoots(sky, 1);
            CollectionAssert.AreEqual(new[] { mob }, follows.Aims);
            Hit(wick, follows, ball);
            Fight(0.4);
            Hit(wick, Shoots(sky, 1, forged: HitTarget.Mob(99)), ball);
            Fight(0.1);
            CollectionAssert.AreEqual(new[] { HitRefusal.None, HitRefusal.UnknownUse, HitRefusal.None }, Whys(answers));
        }

        // An ordinary shot takes it down: OnlyASwingSendsAPostmanLetterBack.
        [Test]
        public void APostmansLetterIsPassedByWhatFollowsSomebody()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.ReturnedPost, ItemKind.Springbow)), friend = Joined(2);
            HitTarget mob = HitTarget.Mob(Dummy(163));
            Fight(0.3);
            Stabs(reed, mob, ItemKind.ReturnedPost);
            int id = ThrowLetters();
            var heard = new List<LetterTurn>();
            var used = new List<Blow>();
            friend.Guest.LetterTurned += heard.Add;
            friend.Guest.WeaponUsed += used.Add;
            var blow = new Blow(1, ++lastUse, ItemKind.Springbow, ItemKind.Springbow, reed.Body.X, reed.Body.Y, 1, 0, now, aims: new[] { mob });
            reed.Guest.Use(blow, reed.Body);
            reed.Guest.ReturnLetter(HurtBy.Mob(id, reed.Guest.Mobs[id]), blow, 2, now, reed.Body);
            Play(1);
            CollectionAssert.AreEqual(new[] { mob }, used.Single().Aims);
            Assert.IsEmpty(heard);
        }
    }
}
