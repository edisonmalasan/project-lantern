using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What becomes of the fallen, and what everybody hears of it (#47, #63): docs/sandbox/modes-and-together.md, section 2.
    // Where exactly somebody wakes or gets up is WakingTests' and GettingUpTests' matter.
    public sealed partial class WorldMessagesTests
    {
        // As the game does it: a PC puts its own player where the Host says, before anything else.
        private static void GoesWhereTheHostSays(Pc pc) => pc.Guest.Moved += (player, place, why) =>
        {
            if (player == pc.Player)
                pc.Body = place;
        };

        // One of the World's own: they wake there too who never touched any.
        private WorldObject LampAt(int x)
        {
            var lamp = new WorldObject(ObjectKind.Lamp, new Spot(x, Ground));
            objects.Put(lamp);
            return lamp;
        }

        private void WalkTo(Pc pc, float x)
        {
            pc.Body = new Body(x, Ground + 0.4f, 0.8f, 0.8f);
            host.See(pc.Player, pc.Body);
            Play(0.1);
        }

        private static void AssertAt(float x, Body body) =>
            Assert.AreEqual((x, Ground + 0.4f), (body.X, (float)Math.Round(body.Y, 3)));

        private void AssertStands(int player, int health, int light) =>
            Assert.AreEqual((LifeState.Stands, health, light), (Life(player).State, Life(player).Health, Life(player).Light));

        private static List<(int Player, MovedWhy Why)> MovesOn(Pc pc)
        {
            var moves = new List<(int, MovedWhy)>();
            pc.Guest.Moved += (player, place, why) => moves.Add((player, why));
            return moves;
        }

        // The place of this fight reaches from 30 to 229.
        private void AFightAllAround()
        {
            host.SetBoss(new BossState(Hush.Number, new Area(30, Ground, 200, 20), BossPhase.Waiting, now, 2, 100, 10));
            host.SetBoss(Now.In(BossPhase.Fighting, now));
        }

        // ---- At a lamp

        [Test]
        public void AloneTheyWakeAtTheLampTheyTouchedLast([Values] bool isTheHosts)
        {
            LampAt(165);
            LampAt(170);
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, With()) : Joined(1), friend = Joined(2, 240.5f);
            var moves = MovesOn(friend);
            var onTheHost = new List<(int, float, MovedWhy)>();
            host.Moved += (player, place, why) => onTheHost.Add((player, place.X, why));
            foreach (float x in new[] { 170.5f, 165.5f, 170.5f, 160.5f })
                WalkTo(reed, x);
            host.GiveLight(1, -2);
            host.Hurt(1, 100, HurtFrom.Boss);
            Assert.AreEqual(LifeState.Waits, Life(1).State);
            Play(2.9);
            Assert.AreEqual(LifeState.Waits, Life(1).State);
            Assert.IsEmpty(moves);
            Play(0.4);
            AssertStands(1, 100, 3);
            AssertAt(171.5f, reed.Body);
            CollectionAssert.AreEqual(new[] { (1, MovedWhy.Woke) }, moves);
            CollectionAssert.AreEqual(new[] { (1, 171.5f, MovedWhy.Woke) }, onTheHost);
            AssertTheSameLives(friend);
            AssertTheSameLives(reed);
            Assert.IsFalse(host.Hurt(1, 5, HurtFrom.Boss), "nothing hurts them at once");
        }

        [Test]
        public void OfTwoLampsAtOnceTheOneTheyTouchedBeforeStaysTheLast()
        {
            LampAt(170);
            LampAt(171);
            Pc reed = Joined(1);
            foreach ((float x, int last) in new[] { (169.7f, 170), (171f, 170), (171.6f, 171), (171f, 171), (170.4f, 170) })
            {
                WalkTo(reed, x);
                Assert.AreEqual(last, harbour.Lamps.Of(reed.Character.Id)[0].X, $"at {x}");
            }
        }

        [Test]
        public void WhatIsNoLampBesideOneIsNotTouched()
        {
            LampAt(170);
            objects.Put(new WorldObject(ObjectKind.Chair, new Spot(171, Ground)));
            Pc reed = Joined(1);
            WalkTo(reed, 171f);
            CollectionAssert.AreEqual(new[] { new Spot(170, Ground) }, harbour.Lamps.Of(reed.Character.Id));
        }

        private ObjectKind? KindOn(Pc pc, int x) => pc.Guest.Objects[new Spot(x, Ground)]?.Kind;

        [Test]
        public void WhoeverWalksPastLightsAnUnlitLampForEverybodyAndWakesThere()
        {
            objects.Put(new WorldObject(ObjectKind.UnlitLamp, new Spot(170, Ground)));
            Pc reed = Joined(1), friend = Joined(2, 162.5f);
            Play(0.5);
            Assert.AreEqual(ObjectKind.UnlitLamp, KindOn(friend, 170));
            WalkTo(reed, 168.5f);
            Assert.AreEqual(ObjectKind.UnlitLamp, objects[new Spot(170, Ground)].Kind, "beside it is not enough");
            WalkTo(reed, 170.5f);
            Play(0.2);
            Assert.AreEqual((ObjectKind.Lamp, true), (objects[new Spot(170, Ground)].Kind, objects[new Spot(170, Ground)].IsOfTheWorld));
            Assert.AreEqual((ObjectKind.Lamp, ObjectKind.Lamp), (KindOn(reed, 170), KindOn(friend, 170)));
            CollectionAssert.AreEqual(new[] { new Spot(170, Ground) }, harbour.Lamps.Of(reed.Character.Id));
            Assert.IsEmpty(harbour.Lamps.Of(friend.Character.Id));
        }

        [Test]
        public void AGhostLightsNoLamp()
        {
            objects.Put(new WorldObject(ObjectKind.UnlitLamp, new Spot(165, Ground)));
            Pc reed = Joined(1);
            Joined(2, 162.5f);
            host.Hurt(1, 100, HurtFrom.Boss);
            WalkTo(reed, 165.5f);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            Assert.AreEqual(ObjectKind.UnlitLamp, objects[new Spot(165, Ground)].Kind);
        }

        [Test]
        public void ALampLightsItselfWhenTheHostSaysSoAndOnlyOnce()
        {
            objects.Put(new WorldObject(ObjectKind.UnlitLamp, new Spot(170, Ground)));
            LampAt(172);
            Pc reed = Joined(1);
            Play(0.5);
            Assert.IsTrue(host.LightLamp(new Spot(170, Ground)));
            Play(0.2);
            Assert.AreEqual(ObjectKind.Lamp, KindOn(reed, 170));
            Assert.IsEmpty(harbour.Lamps.Of(reed.Character.Id), "nobody touched it");
            foreach (int x in new[] { 170, 171, 172 })
                Assert.IsFalse(host.LightLamp(new Spot(x, Ground)), $"at {x}");
        }

        [Test]
        public void JumpCountsATenthOfASecondEarly()
        {
            Pc reed = JoinedHere(1, 160.5f, With());
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(0.86);
            reed.Guest.ToLamp(reed.Body);
            Assert.AreEqual(LifeState.Waits, Life(1).State);
            Play(0.08);
            reed.Guest.ToLamp(reed.Body);
            Assert.AreEqual(LifeState.Stands, Life(1).State);
        }

        [Test]
        public void ALampIsTouchedWithTheHeadToo()
        {
            truth[new Spot(165, Ground)] = new Block(BlockKind.Stone);
            objects.Put(new WorldObject(ObjectKind.Lamp, new Spot(165, Ground + 1)));
            Pc reed = Joined(1);
            WalkTo(reed, 165.5f);
            Assert.IsEmpty(harbour.Lamps.Of(reed.Character.Id));
            // In a jump: the feet are in the Spot below the lamp.
            host.See(1, new Body(165.5f, Ground + 0.8f, 0.8f, 0.8f));
            Play(0.1);
            CollectionAssert.AreEqual(new[] { new Spot(165, Ground + 1) }, harbour.Lamps.Of(reed.Character.Id));
        }

        [Test]
        public void AGhostTouchesNoLamp()
        {
            LampAt(165);
            Pc reed = Joined(1);
            Joined(2, 162.5f);
            host.Hurt(1, 100, HurtFrom.Boss);
            WalkTo(reed, 165.5f);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            Assert.IsEmpty(harbour.Lamps.Of(reed.Character.Id));
        }

        [Test]
        public void JumpSkipsTheRestAfterASecond([Values] bool isTheHosts)
        {
            LampAt(165);
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, With()) : Joined(1);
            var moves = MovesOn(reed);
            reed.Guest.ToLamp(reed.Body);
            Play(0.3);
            Assert.IsEmpty(moves, "they stand");
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(0.5);
            reed.Guest.ToLamp(reed.Body);
            Play(0.3);
            Assert.AreEqual(LifeState.Waits, Life(1).State, "too soon");
            Play(0.3);
            reed.Guest.ToLamp(reed.Body);
            Play(0.3);
            AssertStands(1, 100, 3);
            AssertAt(166.5f, reed.Body);
            reed.Guest.ToLamp(reed.Body);
            Play(0.3);
            AssertAt(166.5f, reed.Body);
        }

        [Test]
        public void FarAwayTheGroundComesFirstAndNothingCountsFromTheOldPlace()
        {
            WorldObject lamp = LampAt(20);
            Pc reed = Joined(1);
            harbour.Lamps.Touch(reed.Character.Id, truth, lamp);
            bool? hadGround = null;
            reed.Guest.Moved += (player, place, why) => hadGround = reed.Guest.Ground.Has(place);
            Body old = reed.Body;
            host.Hurt(1, 100, HurtFrom.Boss);
            for (int i = 0; i < 200 && Life(1).State != LifeState.Stands; i++)
                PlayATick();
            // They have not heard of it yet. Their own movement still says the old place, and they dig there.
            var spot = new Spot(161, Ground - 1);
            Assert.IsNull(hadGround);
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(spot, old));
            // What the Host says from here on is long on its way, so their PC still has the ground of the old place.
            reed.ToGuest.StandStillUntil(now + 0.5);
            for (int i = 0; i < 5; i++)
            {
                host.See(1, old);
                PlayATick();
            }
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(new Spot(160, Ground - 1), old), "as if their PC did not listen");
            Play(5);
            Assert.AreEqual(BlockKind.Stone, truth[spot].Kind);
            Assert.AreEqual(BlockKind.Stone, truth[new Spot(160, Ground - 1)].Kind);
            Assert.AreEqual(false, hadGround);
            AssertAt(21.5f, reed.Body);
            Assert.IsTrue(reed.Guest.Ground.Has(reed.Body));
            AssertTheSame(reed);

            Assert.AreEqual(Refusal.None, reed.Guest.Dig(new Spot(22, Ground - 1), reed.Body));
            Play(1);
            Assert.AreEqual(BlockKind.None, truth[new Spot(22, Ground - 1)].Kind);
            // From now on their movement counts again.
            WalkTo(reed, 28.5f);
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(new Spot(32, Ground - 1), reed.Body));
            Play(1);
            Assert.AreEqual(BlockKind.None, truth[new Spot(32, Ground - 1)].Kind);
        }

        [Test]
        public void OnlyTheAnswerToTheLastOrderSaysThatTheyAreThere()
        {
            LampAt(20);
            Pc reed = Joined(1);
            host.Hurt(1, 100, HurtFrom.Boss);
            for (int i = 0; i < 200 && Life(1).State != LifeState.Stands; i++)
                PlayATick();
            Body old = reed.Body;
            reed.Guest.BeHit(HurtBy.Host, now, old);
            byte[] request = reed.ToHost.Sent.Last();
            reed.ToHost.Cut();
            reed.ToGuest.Cut();
            // Stay, number and place as they are; then which order it answers.
            byte[] Here(int number, int order) => new byte[] { 39 }.Concat(request.Skip(1).Take(2)).Concat(BitConverter.GetBytes(number))
                .Concat(request.Skip(7).Take(8)).Concat(BitConverter.GetBytes(order)).ToArray();

            host.Hear(1, Here(1000, 0));
            host.Hear(1, Here(1001, 2));
            Assert.IsFalse(Digs(1002));
            host.Hear(1, Here(1003, 1));
            Assert.IsTrue(Digs(1004));

            // The next order has a number of its own: an old answer that comes late does not count for it.
            truth[new Spot(161, Ground - 1)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            Play(2.2);
            Assert.IsTrue(host.Hurt(1, 100, HurtFrom.Boss));
            for (int i = 0; i < 200 && Life(1).State != LifeState.Stands; i++)
                PlayATick();
            Assert.AreEqual(LifeState.Stands, Life(1).State);
            reed.ToHost.Cut();
            reed.ToGuest.Cut();
            host.Hear(1, Here(1005, 1));
            Assert.IsFalse(Digs(1006));
            host.Hear(1, Here(1007, 2));
            Assert.IsTrue(Digs(1008));

            bool Digs(int number)
            {
                host.See(1, old);
                var spot = new Spot(161, Ground - 1);
                using var bytes = new System.IO.MemoryStream();
                using var writer = new System.IO.BinaryWriter(bytes);
                writer.Write(Here(number, 0).Take(15).ToArray());
                writer.Write((ushort)spot.X);
                writer.Write((ushort)spot.Y);
                Block saw = truth[spot];
                writer.Write((ushort)saw.Kind);
                writer.Write((ushort)saw.Wall);
                writer.Write((byte)saw.Shape);
                writer.Write((byte)0); // No marks.
                writer.Write(saw.Paint);
                writer.Write(saw.WallPaint);
                writer.Flush();
                byte[] message = bytes.ToArray();
                Assert.AreEqual(27, message.Length);
                message[0] = 3;
                host.Hear(1, message);
                return truth[spot].Kind == BlockKind.None;
            }
        }

        // ---- A friend brings them back

        [Test]
        public void AFriendBringsAGhostBackBesideThem([Values] bool onThread, [Values] bool isTheHosts)
        {
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, With()) : Joined(1), friend = Joined(2, 163.5f), third = Joined(3, 168.5f);
            var back = new List<(int, int)>();
            host.BroughtBack += (player, by) => back.Add((player, by));
            var moves = MovesOn(third);
            host.GiveLight(1, 1);
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(0.7);
            if (onThread)
                Assert.AreEqual(Refusal.None, friend.Guest.Hold(ThreadEnd.OnPlayer(1), friend.Body));
            Play(0.3);
            Assert.IsNull(Life(1).Rescue, "too far off");
            double takes = onThread ? 1.5 : 2.5, from = now;
            WalkTo(friend, 161.9f);
            Play(0.3);
            Rescue rescue = third.Guest.Lives[1].Rescue.Value;
            Assert.AreEqual((2, takes), (rescue.By, rescue.Takes));
            Assert.AreEqual(from + takes, rescue.At, 0.05);
            Assert.AreEqual((now - from) / takes, rescue.DoneAt(now), 0.05);
            Play(takes - 0.5);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            Play(0.5);
            AssertStands(1, 40, 4);
            AssertAt(162.5f, reed.Body); // The friend is in the Spot from 161 to 162.
            CollectionAssert.AreEqual(new[] { (1, 2) }, back);
            CollectionAssert.AreEqual(new[] { (1, MovedWhy.GotUp) }, moves);
            Assert.IsTrue(friend.Guest.Held.IsNothing);
            Assert.IsFalse(friend.ToHost.Sent.Concat(third.ToHost.Sent).Any(message => message[0] == 39), "only their own PC answers");
            Assert.IsFalse(host.Hurt(1, 5, HurtFrom.Boss), "nothing hurts them at once");
            foreach (Pc pc in pcs)
                AssertTheSameLives(pc);
        }

        [Test]
        public void WhatIsDoneStaysDoneWhenTheThreadTakesHold()
        {
            Joined(1);
            Pc friend = Joined(2, 161.5f);
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(1.25);
            friend.Guest.Hold(ThreadEnd.OnPlayer(1), friend.Body);
            Play(0.3);
            Assert.AreEqual(1.5, Life(1).Rescue.Value.Takes);
            // Half of it is left, at most: 0.75 s from when the Host heard of the thread.
            Assert.That(Life(1).Rescue.Value.At - now, Is.InRange(0.4, 0.65));
            Play(0.7);
            Assert.AreEqual(LifeState.Stands, Life(1).State);
        }

        [Test]
        public void ItBreaksOffWhenTheFriendGoesAndBeginsAgainWhenTheyAreHit([Values] bool byAMob)
        {
            Pc reed = Joined(1), friend = Joined(2, 161.5f);
            int mob = Dummy(168);
            Play(1);
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(2);
            WalkTo(friend, 163.5f);
            Play(0.3);
            Assert.IsNull(reed.Guest.Lives[1].Rescue);
            WalkTo(friend, 161.5f);
            Play(1.5);
            Assert.AreEqual(LifeState.Ghost, Life(1).State, "from the start again");
            if (byAMob)
                friend.Guest.BeHit(Strike(friend, mob), now, friend.Body);
            else
                host.Hurt(2, 5, HurtFrom.Boss);
            Play(1);
            Assert.AreEqual(LifeState.Ghost, Life(1).State, "and again");
            Assert.Less(Life(1).Rescue.Value.DoneAt(now), 0.6);
            Play(2);
            AssertStands(1, 40, 3);
        }

        [Test]
        public void AFriendWhoFallsOrLeavesBringsNobodyBack([Values] bool leaves)
        {
            LampAt(165);
            Joined(1);
            Pc friend = Joined(2, 161.5f);
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(2.4);
            Assert.AreEqual(2, Life(1).Rescue.Value.By);
            if (leaves)
                Leave(friend);
            else
                host.Hurt(2, 100, HurtFrom.Boss);
            Play(0.3);
            Assert.AreEqual(LifeState.Waits, Life(1).State);
            Assert.IsNull(Life(1).Rescue);
            Play(3);
            AssertStands(1, 100, 3);
        }

        [Test]
        public void TheQuickerOfTwoFriendsCountsAndThenWhoeverIsLeft()
        {
            Joined(1);
            Pc friend = Joined(2, 161.5f), third = Joined(3, 159.5f);
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(1);
            Assert.AreEqual(2, Life(1).Rescue.Value.By);
            WalkTo(friend, 165.5f);
            Assert.AreEqual(3, Life(1).Rescue.Value.By);
            WalkTo(friend, 161.5f);
            Assert.AreEqual(3, Life(1).Rescue.Value.By, "no change without a reason");
            friend.Guest.Hold(ThreadEnd.OnPlayer(1), friend.Body);
            Play(0.3);
            Assert.AreEqual((2, 1.5), (Life(1).Rescue.Value.By, Life(1).Rescue.Value.Takes));
            Assert.IsTrue(third.Guest.Lives[1].Rescue.HasValue);
        }

        [Test]
        public void OverAHoleTheyGetUpWhereTheFriendStoodLast()
        {
            for (int x = 170; x < 190; x++)
                for (int y = Ground - 30; y < Ground; y++)
                    truth[new Spot(x, y)] = new Block(BlockKind.None);
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            WalkTo(friend, 167.5f);
            friend.Body = new Body(180.5f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(2, friend.Body);
            reed.Body = new Body(180.5f, Ground + 1, 0.8f, 0.8f);
            host.See(1, reed.Body);
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(3);
            AssertStands(1, 40, 3);
            AssertAt(167.5f, reed.Body);
        }

        // ---- A Ghost

        [Test]
        public void WhoeverWaitsForTheirLampIsHeldByNobody([Values] bool isPulled)
        {
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(1);
            friend.Guest.Hold(ThreadEnd.OnPlayer(1), friend.Body);
            Play(0.3);
            Assert.IsFalse(host.ThreadOf(2).IsNothing, "a Ghost may be held");
            reed.Guest.ToLamp(reed.Body);
            Play(0.5);
            Assert.AreEqual(LifeState.Waits, Life(1).State);
            Assert.IsTrue(host.ThreadOf(2).IsNothing);
            int pulls = 0;
            host.Pulled += (end, by) => pulls++;
            // Longer than a friend who was let go cannot be held.
            Play(1);
            if (isPulled)
                friend.Guest.Pull(ThreadEnd.OnPlayer(1), friend.Body);
            else
                friend.Guest.Hold(ThreadEnd.OnPlayer(1), friend.Body);
            Play(0.3);
            Assert.AreEqual((LifeState.Waits, true, 0), (Life(1).State, host.ThreadOf(2).IsNothing, pulls));
        }

        [Test]
        public void AGhostMayGoToItsLampButNotInABossFight([Values] bool inAFight)
        {
            LampAt(165);
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            if (inAFight)
                AFightAllAround();
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(1);
            reed.Guest.ToLamp(reed.Body);
            Play(0.3);
            Assert.AreEqual(inAFight ? LifeState.Ghost : LifeState.Waits, Life(1).State);
            Assert.AreEqual(inAFight ? Refusal.NotYet : Refusal.None, LastAnswer(reed));
            if (inAFight)
            {
                // It has floated out of the place, and the friend has run away.
                WalkTo(reed, 10.5f);
                WalkTo(friend, 300.5f);
                reed.Guest.ToLamp(reed.Body);
                Play(1);
                Assert.AreEqual(LifeState.Ghost, Life(1).State);
                host.SetBoss(Now.In(BossPhase.Beaten, now));
                Play(0.1);
                Assert.AreEqual(LifeState.Waits, Life(1).State, "the fight is over");
            }
            Play(2.5);
            Assert.AreEqual(LifeState.Waits, Life(1).State, "as if they had been alone");
            Play(0.7);
            AssertStands(1, 100, 3);
        }

        [Test]
        public void AGhostWhoseFriendsAreAllFarAwayGoesToItsLampByItself()
        {
            LampAt(165);
            Joined(1);
            Pc friend = Joined(2, 163.5f);
            host.Hurt(1, 100, HurtFrom.Boss);
            WalkTo(friend, 220f);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            WalkTo(friend, 221f);
            Assert.AreEqual(LifeState.Waits, Life(1).State);
        }

        [Test]
        public void WhenAllFallWithinATenthOfASecondEachWakesAtTheirOwnLamp()
        {
            WorldObject one = LampAt(165), other = LampAt(170);
            Pc reed = Joined(1), wick = JoinedHere(2, 163.5f, With()), third = Joined(3, 158.5f);
            harbour.Lamps.Touch(reed.Character.Id, truth, one);
            harbour.Lamps.Touch(third.Character.Id, truth, one);
            harbour.Lamps.Touch(wick.Character.Id, truth, other);
            foreach (int player in new[] { 2, 1, 3 })
            {
                host.Hurt(player, 100, HurtFrom.Boss);
                Play(0.04);
            }
            Assert.IsTrue(new[] { 1, 2, 3 }.All(player => Life(player).State == LifeState.Waits));
            Play(3.3);
            foreach (Pc pc in pcs)
            {
                AssertStands(pc.Player, 100, 3);
                AssertTheSameLives(pc);
            }
            AssertAt(166.5f, reed.Body);
            AssertAt(171.5f, wick.Body);
            AssertAt(166.5f, third.Body);
        }

        [Test]
        public void AGhostShovesOnceInSixSecondsAndTheOthersSeeIt([Values] bool isTheHosts)
        {
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, With()) : Joined(1), friend = Joined(2, 163.5f);
            var shoves = new List<(int, float)>();
            host.Shoved += (player, from) => shoves.Add((player, from.X));
            int seen = 0, own = 0;
            friend.Guest.Shoved += player => seen += player;
            reed.Guest.Shoved += player => own++;
            reed.Guest.Shove(reed.Body);
            Play(0.3);
            Assert.IsEmpty(shoves, "they stand");
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(0.3);
            reed.Guest.Shove(reed.Body);
            Play(5.5);
            reed.Guest.Shove(reed.Body);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { (1, 160.5f) }, shoves);
            Play(0.2);
            reed.Guest.Shove(new Body(400, 0, 0.8f, 0.8f));
            Play(0.3);
            CollectionAssert.AreEqual(new[] { (1, 160.5f), (1, 160.5f) }, shoves, "from where the Host sees them");
            Assert.AreEqual((2, 0), (seen, own));
        }

        [Test]
        public void WhoeverHasFallenDigsPlacesHoldsAndStrikesNothing([Values] bool isTheHosts)
        {
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(162, Ground)));
            SavedCharacter who = Armed();
            who.Bag.Put(20, new Stack(ItemKind.Brick, 5));
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, who) : Joined(1, character: who), friend = Joined(2, 163.5f);
            int lies = loose.Add(new Stack(ItemKind.Button, 1), new Spot(160, Ground));
            Play(1);
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(0.5);
            int blows = 0, refused = 0;
            friend.Guest.WeaponUsed += blow => blows++;
            reed.Guest.WeaponRefused += (what, number, why) => refused++;
            var lost = new List<ThreadLoss>();
            reed.Guest.ThreadLost += lost.Add;
            reed.Guest.Dig(new Spot(161, Ground - 1), reed.Body);
            reed.Guest.Place(20, new Spot(161, Ground), BlockShape.Full, reed.Body, Nobody);
            reed.Guest.TakeObject(new Spot(162, Ground), reed.Body);
            reed.Guest.PickUp(lies, reed.Body);
            reed.Guest.Hold(ThreadEnd.OnPlayer(2), reed.Body);
            reed.Guest.Heal(reed.Body);
            Swing(reed);
            Assert.AreEqual(Refusal.None, reed.Guest.MoveInBag(20, 21, false, reed.Body));
            Play(1);
            Assert.AreEqual(BlockKind.Stone, truth[new Spot(161, Ground - 1)].Kind);
            Assert.AreEqual(BlockKind.None, truth[new Spot(161, Ground)].Kind);
            Assert.IsNotNull(objects[new Spot(162, Ground)]);
            Assert.IsFalse(loose[lies].IsNothing);
            Assert.IsTrue(host.ThreadOf(1).IsNothing);
            CollectionAssert.AreEqual(new[] { ThreadLoss.Refused }, lost);
            Assert.AreEqual((0, 1), (blows, refused));
            Assert.AreEqual(5, HostsBag(reed)[21].Count, "but they may tidy their bag");
            AssertTheSame(reed);
            AssertTheSameLives(reed);
        }

        [Test]
        public void WhatTheyStruckBeforeTheyFellCounts()
        {
            Pc reed = Joined(1, character: Armed());
            Joined(2, 163.5f);
            int mob = Dummy(162);
            Fight(1);
            Blow blow = Swing(reed);
            Fight(0.2);
            host.Hurt(1, 100, HurtFrom.Boss);
            Hit(reed, blow, HitTarget.Mob(mob));
            Fight(0.5);
            Assert.Less(Mobs[mob].Health, 60_000);
            Assert.AreEqual(3, Life(1).Light, "a fallen one finds no Light");
        }

        [Test]
        public void AGhostKeepsNoLidDown()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.GrumpyBox)), friend = Joined(2, 164.5f);
            PutBox(reed, new Spot(162, Ground));
            Dummy(164);
            var up = new List<bool>();
            reed.Guest.BoxPunches += (owner, isUp, side) => up.Add(isUp);
            host.See(2, new Body(162.5f, Ground + 1.4f, 0.8f, 0.8f));
            Fight(4);
            CollectionAssert.Contains(up, true, "somebody stands on it");
            host.Hurt(2, 100, HurtFrom.Boss);
            Assert.AreEqual(LifeState.Ghost, Life(2).State);
            Fight(0.3);
            up.Clear();
            Fight(3.5);
            Assert.AreEqual(LifeState.Ghost, Life(2).State);
            CollectionAssert.Contains(up, false);
            CollectionAssert.DoesNotContain(up, true);
        }

        [Test]
        public void AGhostIsInNobodysWay()
        {
            Pc reed = Joined(1), friend = Joined(2, 163.5f, With(new Stack(ItemKind.Brick, 5)));
            var spot = new Spot(160, Ground);
            friend.Guest.Place(10, spot, BlockShape.Full, friend.Body, Nobody);
            Play(0.5);
            Assert.AreEqual(BlockKind.None, truth[spot].Kind, "they stand there");
            host.Hurt(1, 100, HurtFrom.Boss);
            friend.Guest.Place(10, spot, BlockShape.Full, friend.Body, Nobody);
            Play(0.5);
            Assert.AreNotEqual(BlockKind.None, truth[spot].Kind);
            AssertTheSame(reed);
        }

        // ---- Coming, going and starting again

        [Test]
        public void WhoeverLeavesAsAGhostWakesAtTheirLampButNotSooner()
        {
            LampAt(165);
            SavedCharacter who = With();
            Pc reed = JoinedHere(1, 160.5f, who), friend = Joined(2, 163.5f);
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(0.5);
            pcs.Remove(reed);
            host.Disconnect(1);
            Play(1);
            reed = JoinedHere(1, 160.5f, new SavedCharacter(who.Id, "Reed", Bag.ToStartWith()));
            Assert.AreEqual(LifeState.Waits, Life(1).State);
            Play(1.8);
            Assert.AreEqual(LifeState.Waits, Life(1).State);
            Play(0.4);
            AssertStands(1, 100, 3);
            AssertAt(166.5f, reed.Body);
            AssertTheSameLives(friend);
        }

        [Test]
        public void AfterALostFightAllWakeAtItsDoorAndTheirWeaponsAreInTheirHands()
        {
            WorldObject own = LampAt(165);
            LampAt(150);
            Pc reed = Joined(1, character: Armed(ItemKind.GrumpyBox, ItemKind.StreetLamp)), friend = Joined(2, 163.5f), third = Joined(3, 240.5f, Armed(ItemKind.StreetLamp));
            harbour.Lamps.Touch(reed.Character.Id, truth, own);
            Plant(third, new Spot(242, Ground));
            PutBox(reed, new Spot(162, Ground));
            Plant(reed, new Spot(158, Ground));
            var again = new List<int>();
            int times = 0;
            third.Guest.StartsAgain += again.AddRange;
            third.Guest.StartsAgain += players => times++;
            AFightAllAround();
            bool sulks = false;
            reed.Guest.BoxPunches += (owner, up, side) => sulks = true;
            int mob = Dummy(163);
            for (int i = 0; i < 200 && !sulks; i++)
                Fight(0.02);
            Assert.IsTrue(sulks);
            host.MobTakenAway(mob);
            foreach (int player in new[] { 1, 2 })
                host.Hurt(player, 100, HurtFrom.Boss);
            Assert.AreEqual((LifeState.Ghost, LifeState.Waits), (Life(1).State, Life(2).State));
            host.SetBoss(Now.In(BossPhase.Lost, now));
            host.StartAgain(new[] { 1, 2, 3, 9 }, new Spot(150, Ground));
            Assert.AreEqual((LifeState.Waits, LifeState.Waits), (Life(1).State, Life(2).State));
            Play(0.3);
            CollectionAssert.AreEqual(new[] { 1, 2 }, again, "the third stands");
            foreach (GrumpyBoxes boxes in new[] { objects.Boxes, reed.Guest.Objects.Boxes })
            {
                Assert.IsEmpty(boxes.All);
                Assert.IsTrue(boxes.Stand(truth, 1, new Spot(162, Ground), null, now));
                Assert.IsTrue(boxes.Of(1).Start(now), "it does not sulk");
                boxes.Remove(1);
            }
            Assert.AreEqual(3, objects.Lamps.All.Single().Player);
            Play(3);
            AssertAt(151.5f, reed.Body);
            AssertAt(151.5f, friend.Body);
            Assert.AreEqual(own.Spot, harbour.Lamps.Of(reed.Character.Id)[0], "it stays the one it was");
            Assert.AreEqual(100, Life(2).Health);
            // The next time they fall, that is over.
            Play(2);
            host.SetBoss(Now.In(BossPhase.Waiting, now));
            WalkTo(third, 300.5f);
            WalkTo(friend, 300.5f);
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(3.4);
            AssertAt(166.5f, reed.Body);
            host.StartAgain(new[] { 1 });
            Play(0.3);
            Assert.AreEqual((2, 1), (again.Count, times), "nobody has fallen");
        }

        // ---- Light along the thread

        [TestCase(5, 3, 3)]
        [TestCase(2, 3, 2)]
        [TestCase(5, 8, 1)]
        [TestCase(5, 9, 0)]
        [TestCase(0, 3, 0)]
        public void LightGoesAlongTheThreadToAFriend(int has, int friendHas, int moves)
        {
            Pc reed = Joined(1), friend = JoinedHere(2, 163.5f, With());
            host.GiveLight(1, has - 3);
            host.GiveLight(2, friendHas - 3);
            var passed = new List<(int, int, int)>();
            host.LightPassed += (from, to, many) => passed.Add((from, to, many));
            reed.Guest.Hold(ThreadEnd.OnPlayer(2), reed.Body);
            Play(0.3);
            reed.Guest.PassLight(reed.Body);
            Play(0.3);
            Assert.AreEqual(moves > 0, friend.Guest.Lives[1].PassesAt.HasValue);
            Assert.AreEqual((has, friendHas), (Life(1).Light, Life(2).Light));
            double? arrives = Life(1).PassesAt;
            int told = reed.ToGuest.Sent.Count(message => message[0] == 104);
            reed.Guest.PassLight(reed.Body);
            Play(0.2);
            Assert.AreEqual(told + 1, reed.ToGuest.Sent.Count(message => message[0] == 104), "they hear how it truly is");
            Assert.AreEqual(arrives, Life(1).PassesAt, "it goes on as it began");
            Play(0.8);
            Assert.AreEqual((has - moves, friendHas + moves), (Life(1).Light, Life(2).Light));
            CollectionAssert.AreEqual(moves > 0 ? new[] { (1, 2, moves) } : new (int, int, int)[0], passed);
            Play(1);
            Assert.LessOrEqual(passed.Count, 1, "one press passes once");
            AssertTheSameLives(reed);
            AssertTheSameLives(friend);
        }

        [Test]
        public void NothingMovesWhenItIsBrokenOff([Range(0, 5)] int how)
        {
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            LampAt(166);
            if (how != 5)
                reed.Guest.Hold(ThreadEnd.OnPlayer(2), reed.Body);
            Play(0.3);
            reed.Guest.PassLight(reed.Body);
            Play(0.3);
            Assert.AreEqual(how != 5, reed.Guest.Lives[1].PassesAt.HasValue);
            switch (how)
            {
                case 0: reed.Guest.StopPassing(reed.Body); break;
                case 1: reed.Guest.LetGo(reed.Body); break;
                case 2: friend.Guest.ShakeOff(friend.Body); break;
                case 3: host.Hurt(1, 100, HurtFrom.Boss); break;
                case 4: host.Hurt(2, 100, HurtFrom.Boss); break;
            }
            Play(0.3);
            Assert.IsNull(friend.Guest.Lives[1].PassesAt);
            if (how == 1)
                // Another thread is another beginning.
                reed.Guest.Hold(ThreadEnd.OnObject(new Spot(166, Ground)), reed.Body);
            Play(1);
            Assert.AreEqual((3, 3), (Life(1).Light, Life(2).Light));
        }

        // ---- What cannot be

        [Test]
        public void ADamagedMessageAboutTheFallenChangesNothing()
        {
            LampAt(165);
            Pc reed = Joined(1), friend = Joined(2, 161.5f);
            friend.Guest.Hold(ThreadEnd.OnPlayer(1), friend.Body);
            Play(0.3);
            friend.Guest.PassLight(friend.Body);
            Play(0.3);
            byte[] passing = reed.ToGuest.Sent.Last(message => message[0] == 104);
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(0.3);
            byte[] rescue = friend.ToGuest.Sent.Last(message => message[0] == 104);
            reed.Guest.Shove(reed.Body);
            Play(0.3);
            host.Hurt(2, 100, HurtFrom.Boss);
            host.StartAgain(new[] { 1, 2 });
            Play(4);
            byte[] Last(byte kind) => friend.ToGuest.Sent.Last(message => message[0] == kind);
            byte[] moved = Last(107), shoved = Last(108), again = Last(109);
            Assert.AreEqual((1 + 4 + 14 + 1 + 9 + 1 + 1 + 4, 1 + 4 + 14 + 1 + 1 + 1 + 20 + 1 + 4), (passing.Length, rescue.Length));

            int events = 0;
            friend.Guest.Moved += (player, place, why) => events++;
            friend.Guest.Shoved += player => events++;
            friend.Guest.StartsAgain += players => events++;
            int asked = friend.ToHost.Sent.Count;
            foreach (byte[] message in new[] { passing, rescue, moved, shoved, again })
                for (int length = 1; length <= message.Length + 1; length++)
                    if (length != message.Length)
                        friend.Guest.Hear(message.Concat(new byte[1]).Take(length).ToArray());
            byte[] nan = BitConverter.GetBytes(double.NaN), nanF = BitConverter.GetBytes(float.NaN);
            // Who stands is not brought back, a Ghost passes nothing; no time, no time at all; why, and where.
            foreach ((byte[] of, int at, byte[] wrong) in new[]
            {
                (passing, 5, new byte[] { 2 }), (rescue, 5, new byte[] { 1 }), (rescue, 5, new byte[] { 3 }), (passing, 21, nan),
                (rescue, 26, nan), (rescue, 34, nan), (rescue, 34, new byte[8]), (rescue, 34, BitConverter.GetBytes(double.PositiveInfinity)),
                (moved, 9, new byte[] { 0 }), (moved, 9, new byte[] { 3 }),
                (moved, 10, nanF), (moved, 14, nanF), (moved, 18, nanF), (moved, 22, nanF), (again, 1, new byte[] { 1 }), (again, 1, new byte[] { 3 })
            })
            {
                var message = (byte[])of.Clone();
                Array.Copy(wrong, 0, message, at, wrong.Length);
                friend.Guest.Hear(message);
            }
            Assert.AreEqual((0, asked), (events, friend.ToHost.Sent.Count));
            AssertTheSameLives(friend);
            foreach (byte[] message in new[] { moved, shoved, again })
                friend.Guest.Hear(message);
            Assert.AreEqual(3, events);
        }

        [Test]
        public void WhoeverIsNotInAsksNothingAboutFalling()
        {
            Pc reed = Connect(1);
            reed.Guest.ToLamp(reed.Body);
            reed.Guest.Shove(reed.Body);
            reed.Guest.PassLight(reed.Body);
            reed.Guest.StopPassing(reed.Body);
            Assert.IsEmpty(reed.ToHost.Sent);
            Assert.Throws<ArgumentNullException>(() => host.StartAgain(null));
        }

        // ---- All of it at once

        [Test]
        public void FourWhoFallGetUpWakeAndLeaveAgreeInTheEnd([Range(1, 6)] int seed)
        {
            var random = new Random(seed);
            LampAt(150);
            LampAt(170);
            for (int player = 1; player <= 3; player++)
                Joined(player, 157.5f + player * 2, seed: seed);
            JoinedHere(4, 165.5f, With());
            int back = 0, woke = 0, passed = 0, next = 5;
            host.Moved += (player, place, why) => woke += why == MovedWhy.Woke ? 1 : 0;
            host.BroughtBack += (player, by) => back++;
            host.LightPassed += (from, to, many) => passed++;
            for (double end = now + 90; now < end;)
            {
                PlayATick();
                foreach (Pc pc in pcs.ToList())
                {
                    host.See(pc.Player, pc.Body);
                    Pc other = pcs[random.Next(pcs.Count)];
                    switch (random.Next(300))
                    {
                        case 0: host.Hurt(pc.Player, 30 + random.Next(80), HurtFrom.Boss); break;
                        case 2: pc.Guest.Heal(pc.Body); break;
                        case 3: pc.Body = new Body(145.5f + random.Next(30), Ground + 0.4f, 0.8f, 0.8f); break;
                        // To a friend, and they stay there for a while.
                        case 4: pc.Body = other.Body; break;
                        case 7: pc.Guest.Hold(ThreadEnd.OnPlayer(other.Player), pc.Body); break;
                        case 8: case 9: pc.Guest.PassLight(pc.Body); break;
                        case 10 when random.Next(4) == 0: pc.Guest.LetGo(pc.Body); break;
                        case 11: pc.Guest.ToLamp(pc.Body); break;
                        case 12: pc.Guest.Shove(pc.Body); break;
                        case 13: host.GiveLight(pc.Player, 2); break;
                        case 14 when random.Next(6) == 0 && pc.ToHost != null:
                            Leave(pc);
                            Pc again = Connect(next++, 160.5f, new SavedCharacter(pc.Character.Id, "Reed", Bag.ToStartWith()), seed);
                            again.Guest.Join();
                            break;
                    }
                }
            }
            Play(5);
            Assert.AreEqual(4, pcs.Count(pc => pc.Guest.IsIn));
            foreach (Pc pc in pcs)
            {
                AssertTheSameLives(pc);
                Assert.AreNotEqual(LifeState.Waits, Life(pc.Player).State, "nobody waits for ever");
            }
            Assert.That(new[] { back, woke, passed }, Has.All.GreaterThan(0), "otherwise it was too tame");
        }
    }
}
