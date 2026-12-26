using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The traps between the Host and the PCs (3C.2): the owner's PC says that it crossed a thread and that a pin hit it.
    public sealed partial class WorldMessagesTests
    {
        // The organ in a hole at column 150 shoots right: its muzzle is at 151 and a pin flies to 163. Its thread hangs
        // in column 158 and reaches from the floor four rows up. Both stand on the stone.
        private (int Thread, int Organ) TrapCellar()
        {
            int thread = harbour.Traps.AddThread(new Spot(158, Ground), new Spot(158, Ground + 3));
            return (thread, harbour.Traps.AddOrgan(new Spot(150, Ground), true, thread));
        }

        private PinPhase TrapPhase(int organ) => harbour.Traps.Find(organ).Organ.Phase;

        // They go there on their own PC at once: the Host sees it, and their PC looks at what they came past.
        private void TrapWalk(Pc pc, float x)
        {
            Body was = pc.Body;
            pc.Body = new Body(x, was.Y, was.Width, was.Height);
            host.See(pc.Player, pc.Body);
            TrapSweep(pc, was, now - Tick);
        }

        // What their PC finds in a step, and what it says: the game does this when something can hurt them.
        private void TrapSweep(Pc pc, Body was, double before)
        {
            foreach ((HurtBy by, double struck) in pc.Guest.SweepTraps(was, pc.Body, before, now))
                pc.Guest.BeHit(by, struck, pc.Body);
        }

        private void TrapPlay(double seconds, params Pc[] looking)
        {
            for (double end = now + seconds; now < end;)
            {
                double before = now;
                PlayATick();
                foreach (Pc pc in looking)
                    TrapSweep(pc, pc.Body, before);
            }
        }

        private Pc TrapHostsOwn(float x = 160.5f)
        {
            var pc = new Pc { Player = 0, Body = new Body(x, Ground + 0.4f, 0.8f, 0.8f), Character = NewCharacter("Wren") };
            pc.Guest = host.JoinHere(0, pc.Character, pc.Body);
            pcs.Add(pc);
            // So that where they came in is not forgotten with the first step.
            Play(0.5);
            return pc;
        }

        private static int TrapHealth(WorldGuest guest, int player) => guest.Lives[player].Health;

        private static List<(HurtOf, int)> TrapHurts(Pc pc)
        {
            var hurts = new List<(HurtOf, int)>();
            pc.Guest.WasHurt += (by, damage) => hurts.Add((by.Of, damage));
            return hurts;
        }

        // ---- What everybody hears

        [Test]
        public void TrapsAreToldToThoseWhoAreThereAndToWhoComesLater()
        {
            (int thread, int organ) = TrapCellar();
            Pc reed = Joined(1);
            CollectionAssert.AreEquivalent(new[] { thread, organ }, reed.Guest.Traps.Keys);
            TrapSeen seen = reed.Guest.Traps[organ];
            Assert.AreEqual((TrapKind.PinOrgan, new Spot(150, Ground), true, PinPhase.Idle), (seen.Kind, seen.At, seen.FacesRight, seen.Phase));
            seen = reed.Guest.Traps[thread];
            Assert.AreEqual((TrapKind.TripThread, new Spot(158, Ground), new Spot(158, Ground + 3)), (seen.Kind, seen.At, seen.End));

            TrapWalk(reed, 156.5f);
            Play(0.4);
            Assert.AreEqual(PinPhase.Warning, reed.Guest.Traps[organ].Phase);
            Pc wick = Connect(2, 170.5f);
            wick.Guest.Join();
            Play(0.5);
            Assert.AreEqual((PinPhase.Firing, reed.Guest.Traps[organ].Began), (wick.Guest.Traps[organ].Phase, wick.Guest.Traps[organ].Began));
        }

        [Test]
        public void TrapJoiningFiresNothingAgain()
        {
            (_, int organ) = TrapCellar();
            Pc reed = Joined(1);
            TrapWalk(reed, 156.5f);
            Play(6);
            Assert.AreEqual(PinPhase.Idle, TrapPhase(organ));
            Pc wick = Joined(2, 170.5f);
            Assert.AreEqual((PinPhase.Idle, PinPhase.Idle), (TrapPhase(organ), wick.Guest.Traps[organ].Phase));
        }

        [Test]
        public void TrapThatIsGoneWithItsBlockIsGoneForEverybody()
        {
            (int thread, int organ) = TrapCellar();
            Pc reed = Joined(1);
            var under = new Spot(150, Ground - 1);
            truth[under] = default;
            host.Changed(under);
            Play(1);
            Assert.IsNull(harbour.Traps.Find(organ));
            CollectionAssert.AreEquivalent(new[] { thread }, reed.Guest.Traps.Keys);
        }

        // ---- Crossing a thread

        [Test]
        public void TrapThreadFiresOnceForWhoWalksThroughIt()
        {
            (_, int organ) = TrapCellar();
            Pc reed = Joined(1);
            TrapWalk(reed, 156.5f);
            Play(0.3);
            Assert.AreEqual(PinPhase.Warning, TrapPhase(organ));
            Guid activation = harbour.Traps.Find(organ).Organ.Activation;
            int said = reed.ToHost.Sent.Count;
            TrapWalk(reed, 157);
            TrapWalk(reed, 156);
            Assert.AreEqual(said, reed.ToHost.Sent.Count, "Beside it there is nothing to say.");
            TrapWalk(reed, 160.5f);
            Play(0.3);
            Assert.AreEqual(activation, harbour.Traps.Find(organ).Organ.Activation);
        }

        // What their PC would say, said in their name whether it is so or not.
        private void TrapClaimsCrossing(Pc pc, int thread, float from, float to)
        {
            float y = pc.Body.Y;
            pc.Guest.CrossLine(thread, new Body(from, y, 0.8f, 0.8f), new Body(to, y, 0.8f, 0.8f));
        }

        [TestCase(true, 0, 160.5f, 158, 160.5f, true, "The honest one.")]
        [TestCase(false, 99, 160.5f, 158, 160.5f, false, "No such thread.")]
        [TestCase(false, 1, 160.5f, 158, 160.5f, false, "That is the organ.")]
        [TestCase(true, 0, float.NaN, 158, 160.5f, false, "From nowhere.")]
        [TestCase(true, 0, 160.5f, float.PositiveInfinity, 160.5f, false, "To nowhere.")]
        [TestCase(true, 0, 160.5f, 158, 175.5f, false, "They are far from there.")]
        [TestCase(true, 0, 150, 160.5f, 160.5f, false, "They were never where it began.")]
        [TestCase(true, 0, 160.5f, 159.5f, 160.5f, false, "That way crosses nothing.")]
        public void TrapCrossingThatCannotBeIsRefused(bool thread, int other, float from, float to, float seen, bool fires, string why)
        {
            (int line, int organ) = TrapCellar();
            Assert.AreEqual(1, line, "The case of the organ counts on that.");
            Pc reed = Joined(1, seen);
            TrapClaimsCrossing(reed, thread ? line : other == 1 ? organ : other, from, to);
            Play(0.5);
            Assert.AreEqual(fires ? PinPhase.Warning : PinPhase.Idle, TrapPhase(organ), why);
        }

        [Test]
        public void TrapCrossingOfWhoHasFallenCountsForNothing()
        {
            (int thread, int organ) = TrapCellar();
            Pc reed = Joined(1);
            host.Hurt(1, 100, HurtFrom.Boss);
            TrapClaimsCrossing(reed, thread, 160.5f, 158);
            Play(0.5);
            Assert.AreEqual(PinPhase.Idle, TrapPhase(organ));
        }

        [Test]
        public void TrapCrossingBeforeTheGroundHasArrivedCountsForNothing()
        {
            (int thread, int organ) = TrapCellar();
            Pc reed = Joined(1, 40.5f);
            // Put there in one go, and their word is at the Host before any step of its.
            reed.Body = new Body(160.5f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(1, reed.Body);
            TrapClaimsCrossing(reed, thread, 160.5f, 158);
            host.Hear(1, reed.ToHost.Sent.Last());
            PlayATick();
            Assert.AreEqual(PinPhase.Idle, TrapPhase(organ));
        }

        [Test]
        public void TrapHostsOwnPlayerCrossesAndSaysSoTheSameWay()
        {
            (_, int organ) = TrapCellar();
            Pc wren = TrapHostsOwn();
            CollectionAssert.Contains(wren.Guest.Traps.Keys.ToList(), organ);
            List<(HurtOf, int)> hurts = TrapHurts(wren);
            TrapWalk(wren, 156.5f);
            TrapPlay(2.5, wren);
            Assert.AreEqual(100 - PinOrgan.ToPlayers, TrapHealth(wren.Guest, 0));
            CollectionAssert.AreEqual(new[] { (HurtOf.Trap, PinOrgan.ToPlayers) }, hurts);
        }

        [Test]
        public void TrapThreadsCrossedInOneStepGoByRowAndNotByWhoIsHeardFirst()
        {
            int first = harbour.Traps.AddThread(new Spot(158, Ground), new Spot(158, Ground + 3));
            int second = harbour.Traps.AddThread(new Spot(162, Ground), new Spot(162, Ground + 3));
            int others = harbour.Traps.AddThread(new Spot(170, Ground), new Spot(170, Ground + 3));
            for (int i = 0; i < WorldTraps.MostMoving - 1; i++)
                harbour.Traps.AddOrgan(new Spot(150, Ground + 3 + i), true, others);
            int high = harbour.Traps.AddOrgan(new Spot(150, Ground + 2), true, first);
            int low = harbour.Traps.AddOrgan(new Spot(150, Ground + 1), true, second);
            Pc reed = Joined(1);
            Pc wick = Joined(2, 164.5f);
            Assert.IsTrue(harbour.Traps.Cross(others, now, null));
            // One place is left. The one for the higher organ is said, and heard, first.
            TrapWalk(reed, 156.5f);
            TrapWalk(wick, 160.5f);
            Play(0.5);
            Assert.AreEqual((PinPhase.Warning, PinPhase.Idle), (TrapPhase(low), TrapPhase(high)));
        }

        // ---- Who says that a pin hit

        [Test]
        public void TrapPinHurtsOnceThroughTheOwnersOwnWord()
        {
            (_, int organ) = TrapCellar();
            Pc reed = Joined(1);
            Pc wick = Joined(2, 170.5f);
            List<(HurtOf, int)> hurts = TrapHurts(reed);
            TrapWalk(reed, 156.5f);
            TrapPlay(1.2, reed, wick);
            Assert.AreEqual(1, wick.Guest.Traps[organ].Stopped & 1, "The pin flies no more for anybody.");
            TrapPlay(1.3, reed, wick);
            Assert.AreEqual((100 - PinOrgan.ToPlayers, 100), (TrapHealth(wick.Guest, 1), TrapHealth(wick.Guest, 2)));
            CollectionAssert.AreEqual(new[] { (HurtOf.Trap, PinOrgan.ToPlayers) }, hurts);
        }

        [Test]
        public void TrapPinThatWasDodgedOnTheOwnersScreenDoesNotHit()
        {
            (_, int organ) = TrapCellar();
            Pc reed = Joined(1);
            TrapWalk(reed, 156.5f);
            // The Host sees them in the way all along. Their own PC has them out of it, and says nothing.
            Play(2.5);
            Assert.AreEqual(100, TrapHealth(reed.Guest, 1));
        }

        // The thread is crossed at once, and the clock runs on to where pin 0 is past them and pin 3 has not left.
        private (int Organ, double Began, List<(HurtOf, int)> Hurts) TrapInFlight(out Pc reed)
        {
            (_, int organ) = TrapCellar();
            reed = Joined(1);
            List<(HurtOf, int)> hurts = TrapHurts(reed);
            TrapWalk(reed, 156.5f);
            Play(1);
            return (organ, reed.Guest.Traps[organ].Began, hurts);
        }

        private void TrapClaim(Pc pc, int organ, double began, int pin, double after) =>
            pc.Guest.BeHit(HurtBy.Trap(organ, began, pin), began + after, pc.Body);

        [TestCase(4, 0.7, 0, "That pin had not left.")]
        [TestCase(1, 0.72, 0, "It was still far from them.")]
        [TestCase(0, 0.93, -1, "Another time that it went off.")]
        [TestCase(5, 0.93, 0, "There is no such pin.")]
        public void TrapClaimThatCannotBeHurtsNobody(int pin, double after, double otherTime, string why)
        {
            (int organ, double began, _) = TrapInFlight(out Pc reed);
            TrapClaim(reed, organ, began + otherTime, pin, after - otherTime);
            Play(0.5);
            Assert.AreEqual(100, TrapHealth(reed.Guest, 1), why);
        }

        [Test]
        public void TrapClaimForAPinThatAWallStoppedHurtsNobody()
        {
            truth[new Spot(153, Ground)] = new Block(BlockKind.Stone);
            (int organ, double began, _) = TrapInFlight(out Pc reed);
            TrapClaim(reed, organ, began, 0, 0.93);
            Play(0.5);
            Assert.AreEqual(100, TrapHealth(reed.Guest, 1));
        }

        [Test]
        public void TrapClaimSaidTwiceHurtsOnce()
        {
            (int organ, double began, List<(HurtOf, int)> hurts) = TrapInFlight(out Pc reed);
            TrapClaim(reed, organ, began, 0, 0.93);
            TrapClaim(reed, organ, began, 0, 0.93);
            // Past the second in which nothing hurts, and still the same going-off.
            Play(1.3);
            TrapClaim(reed, organ, began, 1, 1.03);
            Play(0.5);
            Assert.AreEqual(100 - PinOrgan.ToPlayers, TrapHealth(reed.Guest, 1));
            CollectionAssert.AreEqual(new[] { (HurtOf.Trap, PinOrgan.ToPlayers), (HurtOf.Trap, 0), (HurtOf.Trap, 0) }, hurts);
        }

        [Test]
        public void TrapPinGoesToTheFirstWhoseWordReachesTheHost()
        {
            (_, int organ) = TrapCellar();
            Pc reed = Joined(1);
            Pc wick = Joined(2);
            TrapWalk(reed, 156.5f);
            TrapWalk(wick, 156.5f);
            Play(1);
            double began = reed.Guest.Traps[organ].Began;
            TrapClaim(reed, organ, began, 0, 0.93);
            Play(0.5);
            TrapClaim(wick, organ, began, 0, 0.93);
            Play(0.5);
            Assert.AreEqual((100 - PinOrgan.ToPlayers, 100), (TrapHealth(wick.Guest, 1), TrapHealth(wick.Guest, 2)));
        }

        [Test]
        public void TrapPinFliesOnPastWhomNothingHurtsYet()
        {
            (int organ, double began, _) = TrapInFlight(out Pc reed);
            host.Hurt(1, 5, HurtFrom.NoArmourHelps);
            TrapClaim(reed, organ, began, 0, 0.93);
            Play(0.2);
            Assert.AreEqual(95, TrapHealth(reed.Guest, 1));
            Assert.IsNotNull(harbour.Traps.Find(organ).Organ.PinAt(0));
        }

        [Test]
        public void TrapDamageHasTheArmourInItOnce()
        {
            (_, int organ) = TrapCellar();
            SavedCharacter who = Dressed(8);
            Pc reed = Joined(1, character: who);
            TrapWalk(reed, 156.5f);
            TrapPlay(2.5, reed);
            int once = Armour.Leaves(PinOrgan.ToPlayers, 100, 100, isBoss: false);
            Assert.AreNotEqual(once, Armour.Leaves(once, 100, 100, isBoss: false), "Or this test could not tell.");
            Assert.AreEqual(100 - once, TrapHealth(reed.Guest, 1));
        }

        // ---- The Host's own part: Mobs, and who sets an organ off by coming before it

        private int TrapMob(float x = 155) => Mobs.Add(new MobState(MobKind.MothLamp, x, Ground + 0.95f, false));

        [Test]
        public void TrapPinsStopAtAMobAndNotAtWhoStandsBehindIt()
        {
            TrapCellar();
            Pc reed = Joined(1);
            int mob = TrapMob();
            int health = Mobs[mob].Health;
            TrapWalk(reed, 157);
            TrapPlay(2.5, reed);
            Assert.AreEqual((health - PinOrgan.ToMobs, 100), (Mobs[mob].Health, TrapHealth(reed.Guest, 1)));
        }

        [Test]
        public void TrapThreadIsCrossedByAMobThatTheHostMoves()
        {
            (_, int organ) = TrapCellar();
            Joined(1, 170.5f);
            int mob = TrapMob(160.5f);
            Play(0.1);
            Mobs.Set(mob, Mobs[mob].At(156.5f, Ground + 0.95f, false));
            Play(0.1);
            Assert.AreEqual(PinPhase.Warning, TrapPhase(organ));
        }

        // Pins beat it in two goes, for it has 40 health.
        private int TrapBeatsAMob(bool hitByReed)
        {
            (int thread, _) = TrapCellar();
            Pc reed = Joined(1, 170.5f);
            long coins = host.WhoIs(1).Coins;
            int mob = TrapMob();
            for (int i = 0; i < 2; i++)
            {
                if (hitByReed)
                    host.TakingPart.Hit(mob, 1);
                Assert.IsTrue(harbour.Traps.Cross(thread, now, null));
                Play(4);
            }
            Assert.IsFalse(Mobs.Has(mob));
            return (int)(host.WhoIs(1).Coins - coins);
        }

        [Test]
        public void TrapThatBeatsAMobPaysNobodyWhoDidNotHitIt() => Assert.AreEqual(0, TrapBeatsAMob(hitByReed: false));

        [Test]
        public void TrapThatBeatsAMobPaysWhoHitItLately() => Assert.Greater(TrapBeatsAMob(hitByReed: true), 0);

        [Test]
        public void TrapOrganOnItsOwnSeesWhoWalksIn()
        {
            int organ = harbour.Traps.AddOrgan(new Spot(150, Ground), true);
            Pc reed = Joined(1, 155.5f);
            Assert.AreEqual(PinPhase.Idle, TrapPhase(organ));
            TrapWalk(reed, 152);
            Play(0.1);
            Assert.AreEqual(PinPhase.Warning, TrapPhase(organ));
        }

        [Test]
        public void TrapOrganIsNotSetOffByWhoIsSimplyThere()
        {
            int organ = harbour.Traps.AddOrgan(new Spot(150, Ground), true);
            Joined(1, 152);
            Assert.AreEqual(PinPhase.Idle, TrapPhase(organ));
        }

        [Test]
        public void TrapOrganIsNotSetOffByWhoALampPutsThere()
        {
            int organ = harbour.Traps.AddOrgan(new Spot(150, Ground), true);
            WorldObject lamp = LampAt(151);
            Pc reed = Joined(1, 170.5f);
            harbour.Lamps.Touch(reed.Character.Id, truth, lamp);
            host.Hurt(1, 100, HurtFrom.Boss);
            for (int i = 0; i < 600 && Life(1).State != LifeState.Stands; i++)
                PlayATick();
            Play(1);
            Assert.AreEqual(LifeState.Stands, Life(1).State);
            Assert.That(reed.Body.X, Is.InRange(151, 154), "The lamp is in the organ's mark.");
            Assert.AreEqual(PinPhase.Idle, TrapPhase(organ));
        }

        // ---- Land that nobody is near

        [Test]
        public void TrapInLandThatNobodyIsNearStandsStill()
        {
            (_, int organ) = TrapCellar();
            Pc reed = Joined(1);
            TrapWalk(reed, 156.5f);
            Play(0.8);
            var far = new Body(20.5f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(1, far);
            Play(0.1);
            float? tip = harbour.Traps.Find(organ).Organ.PinAt(0);
            Assert.IsNotNull(tip);
            Play(3);
            Assert.AreEqual(tip, harbour.Traps.Find(organ).Organ.PinAt(0));
            host.See(1, reed.Body);
            Play(0.1);
            Assert.Greater(harbour.Traps.Find(organ).Organ.PinAt(0) ?? 999, tip.Value);
        }
    }
}
