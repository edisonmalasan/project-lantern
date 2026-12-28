using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private Pc WearingFinds(bool local, params ItemKind[] kinds)
        {
            SavedCharacter who = With(kinds.Select(kind => new Stack(kind, 1)).ToArray());
            for (int i = 0; i < kinds.Length; i++)
            {
                Assert.IsTrue(who.Bag.Wear(10 + i, kinds[i], Accessory(i)));
                Assert.IsTrue(who.Bag.SetHidden(Accessory(i), true));
            }
            return local ? JoinedHere(1, 160.5f, who) : Joined(1, character: who);
        }

        [Test]
        public void FeltSolesSilenceFeetForEveryListenerEvenWhenHidden([Values] bool local)
        {
            Pc reed = WearingFinds(local, ItemKind.FeltSoles, ItemKind.FeltSoles);
            Pc wick = Joined(2, 170);
            foreach (Pc listener in pcs)
            {
                Assert.IsTrue(listener.Guest.SilentFeet(1));
                Assert.IsFalse(listener.Guest.SilentFeet(2));
                Assert.IsFalse(listener.Guest.WornBy(1).ContainsKey(Accessory(0)));
            }
            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(0), reed.Body));
            Play(0.4);
            Assert.IsTrue(wick.Guest.SilentFeet(1));
            wick.ToGuest.StandStillUntil(now + 0.5);
            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(1), reed.Body));
            Play(0.3);
            Assert.IsTrue(wick.Guest.SilentFeet(1));
            Play(0.3);
            Assert.IsFalse(wick.Guest.SilentFeet(1));
            Assert.IsFalse(reed.Guest.SilentFeet(1));
        }

        [Test]
        public void FeltSolesLetAnOwletSleepUntilItSeesAFriend()
        {
            WearingFinds(true, ItemKind.FeltSoles);
            var mind = new OwletMind();
            var here = new Body(162.5f, Ground + 0.4f, 1, 1);
            mind.Passes(Tick, host.OwletSees(mind, here));
            Assert.IsTrue(mind.IsAsleep);
            Pc wick = Joined(2, 176.5f);
            mind.Passes(Tick, host.OwletSees(mind, here));
            Assert.IsFalse(mind.IsAsleep);
            Leave(wick);
            Assert.IsTrue(host.OwletSees(mind, here));
        }

        [Test]
        public void FeltSolesLeaveWithTheWearerAndFallSilentOnlyAfterConfirmation()
        {
            Pc wick = JoinedHere(2, 165, With());
            Pc reed = Joined(1, character: WithAccessories());
            reed.ToHost.StandStillUntil(now + 0.5);
            Assert.AreEqual(Refusal.None, reed.Guest.Wear(10, reed.Body));
            Play(0.3);
            Assert.IsFalse(reed.Guest.SilentFeet(1));
            Assert.IsFalse(wick.Guest.SilentFeet(1));
            Play(0.5);
            Assert.IsTrue(wick.Guest.SilentFeet(1));
            Leave(reed);
            Assert.IsFalse(wick.Guest.SilentFeet(1));
            Joined(1);
            Assert.IsFalse(wick.Guest.SilentFeet(1));
        }

        [Test]
        public void FeltSolesIgnoreBrokenFeetAndLightMessagesAndStopOnFalling()
        {
            WearingFinds(true, ItemKind.FeltSoles);
            Pc wick = Joined(2);
            byte[] state = wick.ToGuest.Sent.Last(b => b[0] == 161 && BitConverter.ToInt32(b, 1) == 1);
            Assert.AreEqual(14, state.Length);
            Assert.IsFalse(wick.ToGuest.Sent.Any(b => b[0] == 161 && BitConverter.ToInt32(b, 1) == 2),
                "Ordinary footsteps and an unlit Fuse are the default on joining.");
            byte[] loud = (byte[])state.Clone();
            loud[5] = 0;
            for (int length = 0; length < loud.Length; length++)
            {
                wick.Guest.Hear(loud.Take(length).ToArray());
                Assert.IsTrue(wick.Guest.SilentFeet(1));
            }
            wick.Guest.Hear(loud.Append((byte)0).ToArray());
            foreach (double bad in new[] { double.NaN, double.PositiveInfinity, -1 })
            {
                BitConverter.GetBytes(bad).CopyTo(loud, 6);
                wick.Guest.Hear(loud);
                Assert.IsTrue(wick.Guest.SilentFeet(1));
            }
            host.Hurt(1, 200, HurtFrom.Boss);
            Play(0.4);
            Assert.IsFalse(wick.Guest.SilentFeet(1));
            state = (byte[])state.Clone();
            state[5] = 2;
            wick.Guest.Hear(state);
            Assert.IsFalse(wick.Guest.SilentFeet(1));
        }

        private Pc ReadyToHeal(bool local, params ItemKind[] worn)
        {
            Pc reed = WearingFinds(local, worn);
            Assert.IsTrue(host.Hurt(1, 50, HurtFrom.Boss));
            host.GiveLight(1, 9);
            Play(0.4);
            return reed;
        }

        private float ReachOf(Pc listener, Pc who, double when) =>
            listener.Guest.Shining(who.Player, who.Body, when).Value.Reach;

        [Test]
        public void SpareFuseDoublesThePaidLightForFiveSecondsAndRefreshes()
        {
            Pc reed = ReadyToHeal(true, ItemKind.SpareFuse, ItemKind.RoundEyes);
            var thief = new Body(170.5f, reed.Body.Y, 1, 1);
            TickAt(9.2);
            reed.Guest.Heal(reed.Body);
            TickAt(9.99);
            Assert.AreEqual(8, ReachOf(reed, reed, now));
            Assert.IsFalse(host.ThiefIsLit(thief));
            TickAt(10);
            Assert.AreEqual(13.2f, ReachOf(reed, reed, now));
            Assert.IsTrue(host.ThiefIsLit(thief));
            Assert.IsFalse(host.ThiefIsLit(new Body(150.5f, reed.Body.Y, 1, 1)));
            Wall(166);
            Assert.IsFalse(host.ThiefIsLit(thief));
            truth[new Spot(166, Ground)] = default;

            TickAt(13.2);
            reed.Guest.Heal(reed.Body);
            TickAt(14);
            Assert.AreEqual(3, Life(1).Light);
            Assert.AreEqual(10.6f, ReachOf(reed, reed, now));
            var picture = new LightPicture(truth);
            var view = new Picture(165, Ground + 1);
            byte LampAtTen()
            {
                picture.Update(view, new[] { reed.Guest.Shining(1, reed.Body, now).Value }, Array.Empty<LightSource>(), 0);
                return picture[new Spot(170, Ground)].Lamp;
            }
            TickAt(18.5);
            Assert.IsTrue(host.ThiefIsLit(thief));
            Assert.AreEqual(10.6f, ReachOf(reed, reed, now));
            Assert.Greater(LampAtTen(), 0);
            TickAt(19);
            Assert.AreEqual(5.3f, ReachOf(reed, reed, now));
            Assert.IsFalse(host.ThiefIsLit(thief));
            Assert.AreEqual(0, LampAtTen());
        }

        [Test]
        public void SpareFuseIsOneClockForBothPCsAndLateFriends([Values] bool local)
        {
            Pc reed = ReadyToHeal(local, ItemKind.SpareFuse, ItemKind.SpareFuse);
            reed.Guest.Heal(reed.Body);
            Play(0.4);
            double at = Life(1).HealsAt.Value;
            TickAt(at);
            Play(0.3);
            Assert.AreEqual(13.2f, ReachOf(reed, reed, now));
            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(0), reed.Body));
            Play(0.4);
            TickAt(at + 4);
            Pc late = Connect(2);
            late.Guest.Join();
            Play(0.5);
            Assert.AreEqual(13.2f, ReachOf(late, reed, now));
            byte[] copy = late.ToGuest.Sent.Last(b => b[0] == 161 && BitConverter.ToInt32(b, 1) == 1);
            Assert.AreEqual(at + 5, BitConverter.ToDouble(copy, 6));
            late.Guest.Hear(copy);
            Assert.AreEqual(6.6f, ReachOf(late, reed, at + 5));
            Play(0.8);
            Assert.AreEqual(6.6f, ReachOf(reed, reed, now));
            Assert.AreEqual(0, BitConverter.ToDouble(late.ToGuest.Sent.Last(b => b[0] == 161 && BitConverter.ToInt32(b, 1) == 1), 6));
        }

        [Test]
        public void SpareFuseNeedsPaymentAndWearAtTheFinish()
        {
            Pc reed = ReadyToHeal(true, ItemKind.SpareFuse);
            reed.Guest.Heal(reed.Body);
            Play(0.3);
            reed.Guest.StopHeal(reed.Body);
            host.GiveHealth(1, 3);
            Play(1);
            Assert.AreEqual(8, ReachOf(reed, reed, now));
            reed.Guest.Heal(reed.Body);
            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(0), reed.Body));
            Play(1);
            Assert.AreEqual(6.6f, ReachOf(reed, reed, now));
            Bag bag = HostsBag(reed);
            int slot = Enumerable.Range(0, Bag.Places).First(i => bag[i].Kind == ItemKind.SpareFuse);
            reed.Guest.Heal(reed.Body);
            Assert.AreEqual(Refusal.None, reed.Guest.Wear(slot, reed.Body));
            Play(1);
            Assert.AreEqual(10.6f, ReachOf(reed, reed, now));
            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(0), reed.Body));
            Assert.AreEqual(5.3f, ReachOf(reed, reed, now));
            Assert.AreEqual(Refusal.None, reed.Guest.Wear(slot, reed.Body));
            Assert.AreEqual(5.3f, ReachOf(reed, reed, now));
        }

        [TestCase(2, 8f, 8.01f)]
        [TestCase(1, 6.66f, 6.68f)]
        public void RoundEyesTakeOneThirdMoreWithoutRounding(int light, float edge, float beyond)
        {
            var spirit = new ShiningPlayer(1, new Body(0, 0, 1, 1), light, 4);
            Assert.IsTrue(spirit.InOutlineRange(new Body(edge, 0, 1, 1)));
            Assert.IsFalse(spirit.InOutlineRange(new Body(beyond, 0, 3, 3)));
        }

        [Test]
        public void RoundEyesReadTheDarkCentreForTheOwnerAlone([Values] bool local)
        {
            Pc reed = WearingFinds(local, ItemKind.RoundEyes);
            Pc wick = Joined(2);
            int mob = Dummy(167, up: 0.4f);
            Play(0.4);
            var view = new Picture(164, Ground + 1);
            var picture = new LightPicture(reed.Guest.World);
            picture.Update(view, Array.Empty<ShiningPlayer>(), Array.Empty<LightSource>(), 0);
            int cell = (Ground - picture.Corner.Y) * picture.Width + 167 - picture.Corner.X;
            bool Outlined(Pc pc, Picture screen) => pc.Guest.Outlines(mob, pc.Body, screen, picture, now);
            picture.Darkness[cell] = 127;
            Assert.IsFalse(Outlined(reed, view));
            picture.Darkness[cell] = 128;
            Assert.IsTrue(Outlined(reed, view));
            Assert.IsFalse(Outlined(wick, view));
            Assert.IsFalse(Outlined(reed, new Picture(160, Ground + 1, 10, 8)));
            Assert.AreEqual(128, picture.Darkness[cell]);
            reed.Guest.World[new Spot(163, Ground)] = new Block(BlockKind.Stone);
            Assert.IsFalse(Outlined(reed, view));
        }

        [Test]
        public void RoundEyesUseTheFuseFirstAndLoseItsReachAtExpiry()
        {
            Pc reed = ReadyToHeal(true, ItemKind.SpareFuse, ItemKind.RoundEyes);
            int near = Dummy(174.63f, up: 0.4f), far = Dummy(174.65f, up: 0.4f);
            TickAt(9.2);
            reed.Guest.Heal(reed.Body);
            TickAt(10);
            TickAt(13.2);
            reed.Guest.Heal(reed.Body);
            TickAt(14);
            var view = new Picture(168, Ground + 1);
            var picture = new LightPicture(truth);
            picture.Update(view, Array.Empty<ShiningPlayer>(), Array.Empty<LightSource>(), 0);
            Assert.IsTrue(reed.Guest.Outlines(near, reed.Body, view, picture, 18.5));
            Assert.IsFalse(reed.Guest.Outlines(far, reed.Body, view, picture, 18.5));
            Assert.IsFalse(reed.Guest.Outlines(near, reed.Body, view, picture, 19));
        }

        [Test]
        public void HoldYourBreathHidesOnlyBeyondSixAndBeforeChoosing([Values] bool local)
        {
            Pc reed = WearingFinds(local, ItemKind.HoldYourBreath);
            Joined(2, 174.51f);
            host.See(1, reed.Body, jumped: true);
            double start = now;
            int? Chosen(float x) => MothLamp.Brightest(truth, new Body(x, reed.Body.Y, 1, 1),
                host.PlayersForMobs(), Array.Empty<Spot>(), false)?.Player;
            TickAt(start + 0.49);
            Assert.AreEqual(1, Chosen(166.51f));
            TickAt(start + 0.5);
            Assert.AreEqual(1, Chosen(166.5f));
            Assert.AreEqual(2, Chosen(166.51f));
            Move(reed, 160.53f);
            Assert.AreEqual(2, Chosen(166.54f));
            Move(reed, 160.56f);
            Assert.AreEqual(1, Chosen(166.57f));
        }

        [Test]
        public void HoldYourBreathLeavesLampWarmthAndIgnoresAStationaryHeal()
        {
            Pc reed = ReadyToHeal(true, ItemKind.HoldYourBreath);
            var nose = new NineBreaths();
            var body = new Body(162.5f, Ground + 0.4f, 1, 1);
            Warm? Feels(params Warm[] lamps) => nose.Nearest(body, host.PlayersForMobs(), lamps);
            reed.Guest.Heal(reed.Body);
            Assert.IsTrue(Feels().Value.IsHot);
            TickAt(0.5);
            Assert.IsNull(Feels());
            Assert.AreEqual(170f, Feels(Warm.Lamp(170, Ground)).Value.X);
            Move(reed, 160.56f);
            Assert.AreEqual(160.56f, Feels().Value.X);
        }

        [Test]
        public void HoldYourBreathStartsOverOnLandingOrLosingTheLastCopy()
        {
            Pc reed = WearingFinds(true, ItemKind.HoldYourBreath, ItemKind.HoldYourBreath);
            var floor = new Spot(160, Ground - 1);
            truth[floor] = default;
            bool Hidden() => host.PlayersForMobs().Single().HoldingBreath;
            TickAt(1);
            Assert.IsFalse(Hidden());
            truth[floor] = new Block(BlockKind.Stone, BlockShape.Platform);
            TickAt(1.1);
            TickAt(1.6);
            Assert.IsTrue(Hidden());
            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(1), reed.Body));
            Assert.IsTrue(Hidden());
            host.See(1, reed.Body, jumped: true);
            Assert.IsFalse(Hidden());
            TickAt(2.1);
            Assert.IsTrue(Hidden());
            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(0), reed.Body));
            Assert.IsFalse(Hidden());
        }

        [Test]
        public void HoldYourBreathHidesThePlayerButKeepsTheirLight()
        {
            Pc reed = WearingFinds(true, ItemKind.HoldYourBreath);
            host.GiveLight(1, 9);
            var there = new Body(167.5f, reed.Body.Y, 1, 1);
            bool Seen() => ButtonThief.Sees(truth, there, host.PlayersForMobs().Single(), false);
            Assert.IsTrue(Seen());
            TickAt(0.5);
            Assert.IsFalse(Seen());
            Assert.IsFalse(host.OwletSees(new OwletMind(), there));
            Assert.IsTrue(host.ThiefIsLit(there));
            Move(reed, 160.56f);
            Assert.IsTrue(host.OwletSees(new OwletMind(), there));
            Assert.IsTrue(Seen());
        }

        private (int Id, Lantern.Rules.UmbrellaBat Mind) StuckBat()
        {
            var bat = new Lantern.Rules.UmbrellaBat(new Spot(163, Ground + 5));
            int id = Mobs.Add(new MobState(MobKind.UmbrellaBat, bat.Body.X, bat.Body.Y, true));
            for (int i = 0; i < 100 && bat.Phase != BatPhase.Sticks; i++)
            {
                bat.Passes(truth, 0.02, Array.Empty<SeenPlayer>());
                host.ShowBat(id, bat);
            }
            Assert.AreEqual(MobAct.Rests, Mobs[id].Act);
            return (id, bat);
        }

        private void RestBat(int id, Lantern.Rules.UmbrellaBat bat, int tenths)
        {
            for (int i = 0; i < tenths; i++)
            {
                bat.Passes(truth, 0.1, Array.Empty<SeenPlayer>());
                host.ShowBat(id, bat);
            }
        }

        private static (float X, float Y)? Knot(Pc pc, double time) =>
            pc.Guest.KnotSwing(time, pc.Body, new ThreadInput { Held = true });

        [Test]
        public void SecondKnotKeepsOnlyTheOldTopUntilHalfASecondAfterOpening([Values] bool local, [Values] bool late)
        {
            Pc reed = WearingFinds(local, ItemKind.SecondKnot);
            Pc wick = Joined(2, 161.5f);
            var (id, bat) = StuckBat();
            var top = Lantern.Rules.UmbrellaBat.HookOf(Mobs[id]);
            double stuck = now;
            Holds(reed, ThreadEnd.OnMob(id));
            Holds(wick, ThreadEnd.OnMob(id));
            if (late)
                foreach (int x in new[] { 162, 164 })
                    truth[new Spot(x, Ground)] = new Block(BlockKind.Stone);
            TickAt(stuck + 2);
            RestBat(id, bat, 20);
            if (late)
            {
                Assert.AreEqual(ThreadEnd.OnMob(id), host.ThreadOf(1));
                truth[new Spot(162, Ground)] = default;
                TickAt(stuck + 3);
                RestBat(id, bat, 10);
            }
            double opened = now;
            Assert.AreEqual(MobAct.Flies, Mobs[id].Act);
            Assert.IsTrue(host.ThreadOf(1).IsNothing && host.ThreadOf(2).IsNothing);
            Play(0.2);
            Assert.IsTrue(reed.Guest.Held.IsNothing && wick.Guest.Held.IsNothing);
            Assert.IsNull(Knot(wick, now));
            Assert.AreEqual(12, wick.ToGuest.Sent.Last(b => b[0] == 79 && BitConverter.ToInt32(b, 1) == 1).Length);
            Assert.IsTrue(reed.Guest.OnThread(Plain(reed, ItemKind.StrayHand), 9, 0).Thread.IsNothing);
            TickAt(opened + 0.3);
            Assert.AreEqual(9f, reed.Guest.OnThread(Plain(reed, ItemKind.Springbow), 9, 0).MovesX);
            TickAt(opened + 0.31);
            Assert.IsTrue(reed.Guest.OnThread(Plain(reed, ItemKind.Springbow), 9, 0).Thread.IsNothing);
            Assert.AreEqual(top, Knot(reed, opened + 0.499));
            Assert.IsNull(Knot(reed, opened + 0.5));
            Assert.IsFalse(reed.Guest.Threads.ContainsKey(1));
        }

        [TestCase("dug")]
        [TestCase("cut")]
        [TestCase("released")]
        [TestCase("replaced")]
        [TestCase("removed")]
        [TestCase("jump")]
        [TestCase("dash")]
        [TestCase("control")]
        [TestCase("wall")]
        [TestCase("let go")]
        public void SecondKnotCannotReturnAfterTheSwingEnds(string why)
        {
            Pc reed = WearingFinds(true, ItemKind.SecondKnot);
            var (id, bat) = StuckBat();
            Holds(reed, ThreadEnd.OnMob(id));
            if (why == "dug") truth[new Spot(163, Ground - 1)] = default;
            if (why == "cut") host.CutThread(1);
            if (why == "released") reed.Guest.LetGo(reed.Body);
            if (why == "replaced") reed.Guest.Hold(ThreadEnd.OnMob(Dummy(165)), reed.Body);
            RestBat(id, bat, why == "dug" ? 1 : 20);
            if (why is "dug" or "cut" or "released" or "replaced")
            {
                Assert.IsNull(Knot(reed, now));
                return;
            }
            Assert.IsNotNull(Knot(reed, now));
            if (why == "removed")
            {
                Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(0), reed.Body));
                int slot = Enumerable.Range(0, Bag.Places).First(i => reed.Character.Bag[i].Kind == ItemKind.SecondKnot);
                Assert.AreEqual(Refusal.None, reed.Guest.Wear(slot, reed.Body));
            }
            var wall = new Spot(161, Ground);
            if (why == "wall") truth[wall] = new Block(BlockKind.Stone);
            Assert.IsNull(reed.Guest.KnotSwing(now + 0.2, reed.Body, new ThreadInput
            {
                Held = why != "let go", Jump = why == "jump", Dash = why == "dash", Controlled = why == "control"
            }));
            truth[wall] = default;
            Assert.IsNull(Knot(reed, now + 0.3));
        }

        [TestCase("late")]
        [TestCase("expired")]
        [TestCase("released")]
        [TestCase("replaced")]
        public void SecondKnotCanOnlyComeOnceForThatHold(string delivery)
        {
            Pc reed = WearingFinds(false, ItemKind.SecondKnot);
            var (id, bat) = StuckBat();
            Holds(reed, ThreadEnd.OnMob(id));
            reed.ToGuest.StandStillUntil(now + 1);
            RestBat(id, bat, 20);
            byte[] grant = reed.ToGuest.Sent.Last(b => b[0] == 79);
            Assert.AreEqual(28, grant.Length);
            void Corrupt(int start, byte[] bytes)
            {
                byte[] bad = (byte[])grant.Clone();
                bytes.CopyTo(bad, start);
                reed.Guest.Hear(bad);
                Assert.AreEqual(ThreadEnd.OnMob(id), reed.Guest.Held);
            }
            Corrupt(10, new byte[] { 1 });
            Corrupt(11, new byte[] { 2 });
            Corrupt(12, BitConverter.GetBytes(float.NaN));
            Corrupt(16, BitConverter.GetBytes(-1f));
            Corrupt(20, BitConverter.GetBytes(double.PositiveInfinity));
            reed.Guest.Hear(grant.Append((byte)0).ToArray());
            reed.Guest.Hear(grant.Take(27).ToArray());
            Assert.AreEqual(ThreadEnd.OnMob(id), reed.Guest.Held);

            if (delivery == "released") reed.Guest.LetGo(reed.Body);
            if (delivery == "replaced") reed.Guest.Hold(ThreadEnd.OnMob(id), reed.Body);
            Play(delivery == "expired" ? 0.6 : 0.15);
            reed.Guest.Hear(grant);
            Assert.AreEqual(delivery == "late", Knot(reed, now).HasValue);
            Assert.AreEqual(delivery == "replaced", !reed.Guest.Held.IsNothing);
            reed.Guest.LetGo(reed.Body);
            reed.Guest.Hear(grant);
            Assert.IsNull(Knot(reed, now));
        }

        [Test]
        public void SecondKnotGivesNoSwingFromEitherEndOfTheCloth()
        {
            Pc reed = WearingFinds(true, ItemKind.SecondKnot);
            int mob = Mummy();
            Holds(reed, ThreadEnd.OnMob(mob));
            reed.Guest.LetGo(reed.Body);
            Assert.IsNull(Knot(reed, now));
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Warns, now));
            Assert.AreEqual(Refusal.None, reed.Guest.Pull(ThreadEnd.OnLooseEnd(mob), reed.Body));
            Assert.AreEqual(MobAct.Spins, Mobs[mob].Act);
            Assert.IsNull(Knot(reed, now));
            double since = Mobs[mob].Since;
            TickAt(since + 1.49);
            Assert.AreEqual(MobAct.Spins, Mobs[mob].Act);
            TickAt(since + 1.51);
            Assert.AreEqual(MobAct.Goes, Mobs[mob].Act);
        }

        [Test]
        public void SecondKnotCannotAimANewLongSting()
        {
            SavedCharacter who = Armed(ItemKind.SecondKnot, ItemKind.LongSting);
            Assert.IsTrue(who.Bag.Wear(10, ItemKind.SecondKnot, Accessory(0)));
            Pc reed = JoinedHere(1, 160.5f, who);
            var (id, bat) = StuckBat();
            ThreadEnd end = ThreadEnd.OnMob(id);
            Holds(reed, end);
            RestBat(id, bat, 20);
            Assert.IsNotNull(Knot(reed, now));
            reed.Guest.Use(new Blow(1, ++lastUse, ItemKind.LongSting, ItemKind.LongSting,
                reed.Body.X, reed.Body.Y, 0, 0, now, thread: end), reed.Body);
            Assert.IsEmpty(reed.Guest.Lines);
        }

        [Test]
        public void SecondKnotNeedsSupportEvenOnTheLastTickOfRest()
        {
            Pc reed = WearingFinds(true, ItemKind.SecondKnot);
            SavedCharacter who = With(new Stack(ItemKind.SecondKnot, 1));
            Assert.IsTrue(who.Bag.Wear(10, ItemKind.SecondKnot, Accessory(0)));
            Pc wick = Joined(2, 161.5f, who);
            var (id, bat) = StuckBat();
            Holds(reed, ThreadEnd.OnMob(id));
            Holds(wick, ThreadEnd.OnMob(id));
            RestBat(id, bat, 19);
            truth[new Spot(163, Ground - 1)] = default;
            RestBat(id, bat, 1);
            Assert.AreEqual(MobAct.Flies, Mobs[id].Act);
            Play(0.2);
            foreach (Pc pc in pcs)
            {
                Assert.IsTrue(pc.Guest.Held.IsNothing);
                Assert.IsNull(Knot(pc, now));
            }
        }

        private static Body Aloft(Pc pc, float up) =>
            new Body(pc.Body.X, pc.Body.Y + up, pc.Body.Width, pc.Body.Height);

        [TestCase(4.99f, 0.12, 3.5f, true, true)]
        [TestCase(4.99f, 0.12, 3.5f, true, false)]
        [TestCase(4.99f, 0.12, 3.5f, false, true)]
        [TestCase(4.99f, 0.12, 3.5f, false, false)]
        [TestCase(5f, 0.12, 4f, true, true)]
        [TestCase(5f, 0.12, 4f, true, false)]
        [TestCase(5f, 0.12, 4f, false, true)]
        [TestCase(5f, 0.12, 4f, false, false)]
        [TestCase(5f, 0.121, 0f, true, true)]
        [TestCase(5f, 0.121, 0f, true, false)]
        [TestCase(5f, 0.121, 0f, false, true)]
        [TestCase(5f, 0.121, 0f, false, false)]
        public void BouncingBootsReadHeightAndOnePressAtTheLanding(float high, double early, float jump,
            bool local, bool platform)
        {
            Pc pc = WearingFinds(local, ItemKind.BouncingBoots, ItemKind.ParasolHat);
            Assert.AreEqual(10, ParasolHat.FallLimit(pc.Character.Bag, 20, up: true, dashing: false, forced: false));
            if (platform)
                pc.Guest.World[new Spot(160, Ground - 1)] = new Block(BlockKind.Stone, BlockShape.Platform);
            var mover = new GridMover(pc.Guest.World, pc.Guest.Objects, pc.Guest.Ground);
            Assert.AreEqual(0, pc.Guest.LandingJump(Aloft(pc, high), now, false, false));
            Assert.AreEqual(0, pc.Guest.LandingJump(Aloft(pc, 1), now + 1, false, true));
            Body feet = mover.UpOrDown(Aloft(pc, 1), -1.2f, false, out bool landed);
            Assert.IsTrue(landed);
            Assert.AreEqual(jump, pc.Guest.LandingJump(feet, now + 1 + early, landed, false));
            Assert.AreEqual(0, pc.Guest.LandingJump(feet, now + 1.13, true, false));
        }

        [Test]
        public void BouncingBootsDoNotSpendThePressPassingThroughAPlatform()
        {
            Pc pc = WearingFinds(true, ItemKind.BouncingBoots);
            truth[new Spot(160, Ground + 1)] = new Block(BlockKind.Stone, BlockShape.Platform);
            var mover = new GridMover(truth, objects);
            pc.Guest.LandingJump(Aloft(pc, 7), now, false, false);
            Body to = mover.UpOrDown(Aloft(pc, 3), -1.4f, true, out bool landed);
            Assert.IsFalse(landed);
            Assert.AreEqual(0, pc.Guest.LandingJump(to, now + 1, landed, true));
            Assert.AreEqual(4, pc.Guest.LandingJump(pc.Body, now + 1.1, true, false));
        }

        [TestCase(1, 3.5f)]
        [TestCase(2, 4f)]
        public void BouncingBootsNeedContinuousWearFromPressToLanding(int pairs, float height)
        {
            Pc pc = WearingFinds(true, Enumerable.Repeat(ItemKind.BouncingBoots, pairs).ToArray());
            pc.Guest.LandingJump(Aloft(pc, 6), now, false, false);
            pc.Guest.LandingJump(Aloft(pc, 1), now + 1, false, true);
            Assert.AreEqual(Refusal.None, pc.Guest.TakeOff(Accessory(0), pc.Body));
            int slot = Enumerable.Range(0, Bag.Places).First(i => pc.Character.Bag[i].Kind == ItemKind.BouncingBoots);
            Assert.AreEqual(Refusal.None, pc.Guest.Wear(slot, pc.Body));
            Assert.AreEqual(height, pc.Guest.LandingJump(pc.Body, now + 1.1, true, false));
        }

        [Test]
        public void BouncingBootsOnlyUseConfirmedWear()
        {
            Pc pc = Joined(1, character: With(new Stack(ItemKind.BouncingBoots, 1)));
            pc.Guest.LandingJump(Aloft(pc, 6), now, false, false);
            pc.ToGuest.StandStillUntil(now + 0.5);
            Assert.AreEqual(Refusal.None, pc.Guest.Wear(10, pc.Body));
            Play(0.3);
            pc.Guest.LandingJump(Aloft(pc, 1), now, false, true);
            Assert.AreEqual(3.5f, pc.Guest.LandingJump(pc.Body, now + 0.1, true, false));
            Play(0.5);
            pc.Guest.LandingJump(Aloft(pc, 6), now, false, false);
            pc.Guest.LandingJump(Aloft(pc, 1), now + 1, false, true);
            Assert.AreEqual(4, pc.Guest.LandingJump(pc.Body, now + 1.1, true, false));
        }

        [Test]
        public void BouncingBootsLeaveTheCushionItsHigherJumpAndSpentLanding()
        {
            Pc pc = WearingFinds(true, ItemKind.BouncingBoots, ItemKind.SoftLanding);
            float FromEight()
            {
                pc.Guest.LandingJump(Aloft(pc, 8), now, false, false);
                Play(1);
                pc.Guest.LandingJump(Aloft(pc, 1), now, false, true);
                Play(0.08);
                return pc.Guest.LandingJump(pc.Body, now, true, false);
            }
            Assert.AreEqual(6, FromEight());
            Assert.IsTrue(pc.Guest.IsOnACushion(pc.Body));
            Play(3.1);
            Assert.AreEqual(4, FromEight());
            Assert.IsFalse(pc.Guest.IsOnACushion(pc.Body));
        }

        [Test]
        public void BouncingBootsRestartAtSupportAndSpendJumpOnTheKnot()
        {
            Pc pc = WearingFinds(true, ItemKind.SecondKnot, ItemKind.BouncingBoots);
            var (id, bat) = StuckBat();
            Holds(pc, ThreadEnd.OnMob(id));
            RestBat(id, bat, 20);
            pc.Guest.LandingJump(Aloft(pc, 6), now, false, false);
            Assert.IsNotNull(Knot(pc, now));
            var hop = new ThreadInput { Jump = true, Held = true };
            Assert.IsNull(pc.Guest.KnotSwing(now + 0.1, pc.Body, hop));
            Assert.AreEqual(0, pc.Guest.LandingJump(Aloft(pc, 1), now + 0.1, false, true, supported: true));
            Assert.AreEqual(0, pc.Guest.LandingJump(pc.Body, now + 0.2, true, false));
            pc.Guest.LandingJump(Aloft(pc, 9), now + 1, false, false);
            pc.Guest.LandingJump(Aloft(pc, 3), now + 1.5, false, false, supported: true);
            pc.Guest.LandingJump(Aloft(pc, 1), now + 2, false, true);
            Assert.AreEqual(3.5f, pc.Guest.LandingJump(pc.Body, now + 2.1, true, false));
        }

        [Test]
        public void BouncingBootsNeedANewPressAndAStandingPlayer()
        {
            Pc pc = WearingFinds(true, ItemKind.BouncingBoots);
            pc.Guest.LandingJump(Aloft(pc, 6), 0, false, false);
            Assert.AreEqual(0, pc.Guest.LandingJump(pc.Body, 1, true, false));
            pc.Guest.LandingJump(Aloft(pc, 5), 2, false, false);
            Assert.AreEqual(4, pc.Guest.LandingJump(pc.Body, 3, true, true));
            Assert.AreEqual(0, pc.Guest.LandingJump(pc.Body, 3.02, true, false));
            pc.Guest.LandingJump(Aloft(pc, 6), 4, false, false);
            pc.Guest.LandingJump(Aloft(pc, 1), 5, false, true);
            Assert.IsTrue(host.Hurt(1, 200, HurtFrom.Boss));
            Assert.AreEqual(0, pc.Guest.LandingJump(pc.Body, 5.1, true, true));
        }

        [Test]
        public void SpareFuseKeepsItsDeadlineAtHomeAndBreathStartsAgain()
        {
            LampAt(170);
            Pc pc = WearingFinds(true, ItemKind.SpareFuse, ItemKind.HoldYourBreath);
            Assert.IsTrue(host.Hurt(1, 10, HurtFrom.Boss));
            host.GiveLight(1, 9);
            TickAt(6); // The five seconds after taking damage have passed.
            pc.Guest.Heal(pc.Body);
            double paid = Life(1).HealsAt.Value;
            TickAt(paid);
            Assert.AreEqual(13.2f, ReachOf(pc, pc, now));
            Assert.AreEqual(HealUse.Begin, HomeKey(pc));
            SendHeld(pc);
            Play(2.9);
            Assert.IsTrue(host.PlayersForMobs().Single().HoldingBreath);
            Play(0.2);
            Assert.AreEqual(HomeResult.Arrived, pc.Guest.HomeAnswer);
            Assert.IsFalse(host.PlayersForMobs().Single().HoldingBreath);
            Assert.AreEqual(13.2f, ReachOf(pc, pc, now));
            Play(0.6);
            Assert.IsTrue(host.PlayersForMobs().Single().HoldingBreath);
            TickAt(paid + 5);
            Assert.AreEqual(6.6f, ReachOf(pc, pc, now));
        }

        // Interactions between the two batches of worn finds.

        [Test]
        public void OneMoreCoatAndSpareFuseKeepIndependentClocks([Values] bool local)
        {
            Pc reed = ReadyToHeal(local, ItemKind.OneMoreCoat, ItemKind.SpareFuse);
            Pc wick = Joined(2, 163.5f);
            Play(13);
            reed.Guest.Heal(reed.Body);
            Play(0.4);
            double paid = Life(1).HealsAt.Value;
            TickAt(paid);
            Play(1.7);
            int healed = Life(1).Health;
            Assert.Greater(healed, 50);
            Assert.AreEqual(13.2f, ReachOf(wick, reed, now));

            // The heal left the Coat charged. The hit must leave the paid Fuse burning.
            Assert.IsTrue(host.Hurt(1, 11, HurtFrom.NoArmourHelps));
            Play(0.3);
            Assert.AreEqual(healed - 6, Life(1).Health);
            foreach (Pc listener in pcs)
            {
                Assert.AreEqual(13.2f, ReachOf(listener, reed, paid + 4.99));
                Assert.AreEqual(6.6f, ReachOf(listener, reed, paid + 5));
            }
            Play(4);
            Assert.IsTrue(host.Hurt(1, 11, HurtFrom.NoArmourHelps));
            Assert.AreEqual(healed - 17, Life(1).Health);
        }

        [Test]
        public void DirtyFingernailsSpeedUpThePickWhileTheThreadHolds([Values] bool local)
        {
            ARoomToSwingIn();
            Set(162, Ground, BlockKind.Silt);
            Set(162, Ground + 1, BlockKind.FrozenSoil);
            Pc reed = WearingFinds(local, ItemKind.DirtyFingernails);
            Pc wick = Joined(2, 163.5f);
            Holds(reed, OnLampPost);
            var hand = new WorldHand(reed.Guest, reed.Character);
            HandInput dig = Point(162.5f, Ground + 0.5f, use: true);
            Use(hand, reed, dig, 0.3);
            Assert.AreEqual(1 / 1.875, hand.Duration, 0.0001);
            Assert.AreEqual(hand.Duration, WatchHand(wick).Duration, 0.0001);
            Use(hand, reed, dig, 0.24);
            Play(0.4);
            Assert.AreEqual(BlockKind.None, KindAt(162, Ground));
            Assert.AreEqual(BlockKind.None, KindAt(162, Ground + 1));
            Assert.AreEqual(OnLampPost, host.ThreadOf(1));
            AssertTheSameThreads(wick);
        }

        [Test]
        public void BouncingBootsKeepAPressThroughAHurtButLoseItOnFalling([Values] bool local)
        {
            Pc reed = WearingFinds(local, ItemKind.BouncingBoots, ItemKind.OneMoreCoat);
            Pc wick = Joined(2, 163.5f);
            Play(20);
            reed.Guest.LandingJump(Aloft(reed, 6), now, false, false);
            reed.Guest.LandingJump(Aloft(reed, 1), now, false, true);
            Assert.IsTrue(host.Hurt(1, 11, HurtFrom.NoArmourHelps));
            for (int step = 0; step < 5; step++)
                PlayATick();
            Assert.AreEqual(4, reed.Guest.LandingJump(reed.Body, now, true, false));
            Play(0.2);
            Assert.AreEqual(94, reed.Guest.Lives[1].Health);

            Play(1.5);
            reed.Guest.LandingJump(Aloft(reed, 6), now, false, false);
            reed.Guest.LandingJump(Aloft(reed, 1), now, false, true);
            Assert.IsTrue(host.Hurt(1, 200, HurtFrom.NoArmourHelps));
            Play(0.3);
            Assert.AreEqual(LifeState.Ghost, reed.Guest.Lives[1].State);
            Assert.AreEqual(0, reed.Guest.LandingJump(reed.Body, now, true, true));
            WalkTo(wick, 161.5f);
            Play(3);
            Assert.AreEqual(LifeState.Stands, reed.Guest.Lives[1].State);
            Assert.AreEqual(0, reed.Guest.LandingJump(reed.Body, now, true, false));
        }

        [TestCase(160.5f)]
        [TestCase(1000.5f)]
        public void HoldYourBreathIncludesFiveHundredthsFromTheFirstCentre(float x)
        {
            MakeWorld(1056);
            Pc reed = WearingFinds(true, ItemKind.HoldYourBreath);
            Move(reed, x);
            TickAt(0.5);
            Assert.IsTrue(host.PlayersForMobs().Single().HoldingBreath);
            Move(reed, x + 0.05f);
            Assert.IsTrue(host.PlayersForMobs().Single().HoldingBreath, "exactly on the boundary");
            Move(reed, x + 0.051f);
            Assert.IsFalse(host.PlayersForMobs().Single().HoldingBreath, "past it");
        }

        // Use this player's confirmed hold number. The ordinary ending has no target, then cut=false, grant=true.
        private byte[] KnotEnding(Pc reed, (float X, float Y) top) =>
            reed.ToGuest.Sent.Last(b => b[0] == 79 && BitConverter.ToInt32(b, 1) == reed.Player).Take(9)
                .Concat(new byte[] { 0, 0, 1 }).Concat(BitConverter.GetBytes(top.X)).Concat(BitConverter.GetBytes(top.Y))
                .Concat(BitConverter.GetBytes(now + 0.5)).ToArray();

        [Test]
        public void SecondKnotRefusesTheBodyOfAMummyBeforeLetGo([Values] bool resting)
        {
            Pc reed = WearingFinds(false, ItemKind.SecondKnot);
            int id = Mummy();
            if (resting)
                Mobs.Set(id, Mobs[id].Doing(MobAct.Rests, now));
            Holds(reed, ThreadEnd.OnMob(id));
            MobState mummy = reed.Guest.Mobs[id];
            Assert.AreEqual(MobKind.LooseEnd, mummy.Kind);
            if (resting)
                Assert.AreEqual(MobAct.Rests, mummy.Act);
            reed.Guest.Hear(KnotEnding(reed, Lantern.Rules.UmbrellaBat.HookOf(mummy)));
            Assert.IsNull(Knot(reed, now));
        }

        [TestCase("x")]
        [TestCase("y")]
        [TestCase("flying")]
        [TestCase("real")]
        public void SecondKnotRequiresTheKnownStuckBatsOwnTop(string point)
        {
            Pc reed = WearingFinds(false, ItemKind.SecondKnot);
            var (id, bat) = StuckBat();
            Holds(reed, ThreadEnd.OnMob(id));
            var top = Lantern.Rules.UmbrellaBat.HookOf(reed.Guest.Mobs[id]);
            if (point == "flying")
            {
                // Deliver the new pose first. A flying bat cannot grant a Knot even at its current top.
                RestBat(id, bat, 20);
                reed.Guest.Hear(reed.ToGuest.Sent.Last(b => b[0] == 75 && BitConverter.ToInt32(b, 1) == id));
                Assert.AreEqual(MobAct.Flies, reed.Guest.Mobs[id].Act);
                top = Lantern.Rules.UmbrellaBat.HookOf(reed.Guest.Mobs[id]);
            }
            Assert.AreEqual(ThreadEnd.OnMob(id), reed.Guest.Held);
            reed.Guest.Hear(KnotEnding(reed, (top.X + (point == "x" ? 0.25f : 0), top.Y + (point == "y" ? 0.25f : 0))));
            Assert.AreEqual(point == "real", Knot(reed, now).HasValue);
        }

        [Test]
        public void SecondKnotOldEndingCannotRemoveANewerConfirmedHold()
        {
            Pc reed = WearingFinds(false, ItemKind.SecondKnot);
            Pc wick = Joined(2, 161.5f);
            var (id, bat) = StuckBat();
            Holds(reed, ThreadEnd.OnMob(id));
            RestBat(id, bat, 20);
            Play(0.3);
            byte[] ending = reed.ToGuest.Sent.Last(b => b[0] == 79);
            byte[] ordinary = wick.ToGuest.Sent.Last(b => b[0] == 79);
            Assert.AreEqual(12, ordinary.Length);
            Assert.IsNotNull(Knot(reed, now));
            ThreadEnd next = ThreadEnd.OnMob(Mummy());
            Holds(reed, next);
            Assert.AreEqual(next, reed.Guest.Threads[1]);
            AssertTheSameThreads(wick);
            wick.Guest.Hear(ordinary);
            reed.Guest.Hear(ending);
            Assert.AreEqual(next, reed.Guest.Held);
            Assert.IsNull(Knot(reed, now));
            AssertTheSameThreads(reed);
            AssertTheSameThreads(wick);
        }

        [Test]
        public void SecondKnotAnEndedHoldCannotReturnOnEitherPc()
        {
            Pc reed = WearingFinds(false, ItemKind.SecondKnot);
            Pc wick = Joined(2, 161.5f);
            var (id, bat) = StuckBat();
            Holds(reed, ThreadEnd.OnMob(id));
            byte[] live = wick.ToGuest.Sent.Last(b => b[0] == 79);
            RestBat(id, bat, 20);
            Play(0.3);
            foreach (Pc pc in new[] { reed, wick })
            {
                AssertTheSameThreads(pc);
                pc.Guest.Hear(live);
                AssertTheSameThreads(pc);
            }
            Assert.IsNotNull(Knot(reed, now));
        }

        [Test]
        public void SecondKnotAReusedPlayerNumberCanHoldAgain()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1), wick = Joined(2, 161.5f);
            Holds(reed, OnLampPost);
            Holds(reed, OnHook);
            Leave(reed);
            Play(0.3);
            AssertTheSameThreads(wick);
            Pc next = Joined(1);
            Holds(next, OnCeiling);
            AssertTheSameThreads(wick);
        }

        [Test]
        public void SpareFuseLightsWhenASecondStartPaysEarlyThenRefreshesOnTheNextPayment()
        {
            Pc reed = ReadyToHeal(true, ItemKind.SpareFuse);
            double start = now;
            reed.Guest.Heal(reed.Body);
            TickAt(start + 0.72);
            Assert.AreEqual(9, Life(1).Light);
            reed.Guest.Heal(reed.Body);
            Assert.AreEqual(6, Life(1).Light);
            Assert.AreEqual(13.2f, ReachOf(reed, reed, now));
            double first = now;
            Assert.AreEqual(6.6f, ReachOf(reed, reed, first + 5));
            double second = Life(1).HealsAt.Value;
            TickAt(second);
            Assert.AreEqual(3, Life(1).Light);
            Assert.AreEqual(10.6f, ReachOf(reed, reed, first + 5));
            Assert.AreEqual(10.6f, ReachOf(reed, reed, second + 4.99));
            Assert.AreEqual(5.3f, ReachOf(reed, reed, second + 5));
        }
    }
}
