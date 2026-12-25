using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Taking a small Mob along, the rule that the Thigh Bone, the Snow Roller and the Cold Nose share:
    // docs/sandbox/ticket-land-weapons.md. A Trundler is 1.6 wide and 1.2 high.
    public sealed partial class WorldMessagesTests
    {
        private static readonly Taker Ball = new Taker(TakerKind.Ball, 1, 7);

        private readonly List<int> takenAlong = new List<int>();

        // The Host's own player, who hears what becomes of the Mobs.
        private Pc Taking(float x = 161)
        {
            takenAlong.Clear();
            host.MobTaken += mob => takenAlong.Add(mob);
            return Shooter(x);
        }

        [Test]
        public void AMobThatIsTakenAlongGoesWithItsTakerAndEverybodySeesIt()
        {
            Taking();
            Pc friend = Joined(2, 158.5f);
            int mob = Dummy(163);
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Warns, now, 160, Ground));
            Assert.IsNull(host.TakerOf(mob));
            double from = now;

            Assert.IsTrue(host.TakeAlong(mob, Ball, now + 2));

            Assert.AreEqual((MobAct.Along, from, 163f), (Mobs[mob].Act, Mobs[mob].Since, Mobs[mob].X));
            Assert.AreEqual(Ball, host.TakerOf(mob));
            CollectionAssert.AreEqual(new[] { mob }, takenAlong);
            Assert.IsTrue(host.CarriesTo(mob, Ball, 166, Ground + 3));
            for (int i = 0; i < 30; i++)
            {
                // Whoever moves it does not know yet.
                Mobs.Set(mob, Mobs[mob].At(160 - i, Ground + 0.6f, false).Doing(MobAct.Strikes, now));
                PlayATick();
                Assert.AreEqual((166f, Ground + 3f, true, MobAct.Along, from), (Mobs[mob].X, Mobs[mob].Y, Mobs[mob].FacesRight, Mobs[mob].Act, Mobs[mob].Since));
            }
            Play(0.5);
            AssertTheSameMobs(friend);
            Assert.AreEqual(MobAct.Along, friend.Guest.Mobs[mob].Act);
            Assert.IsEmpty(fell);
        }

        [Test]
        public void ItIsLetGoWhenItsTimeIsUpAndIsThenFreeForThreeSeconds()
        {
            Taking();
            int mob = Dummy(163);
            double from = now;
            Assert.IsTrue(host.TakeAlong(mob, Ball, from + 2));
            Assert.IsFalse(host.MobStops.MayStop(mob, now), "nothing else stops it on the way");
            Assert.IsTrue(host.CarriesTo(mob, Ball, 165, Ground + 2));
            while (fell.Count == 0 && now < from + 3)
                PlayATick();
            double end = now;
            Assert.AreEqual(from + 2, end, 0.03);
            Assert.AreEqual((mob, end), fell.Single());
            Assert.AreEqual((165f, Ground + 2f, MobAct.Rests, end), (Mobs[mob].X, Mobs[mob].Y, Mobs[mob].Act, Mobs[mob].Since));
            Assert.IsNull(host.TakerOf(mob));
            Assert.IsFalse(host.CarriesTo(mob, Ball, 163, Ground + 2), "it has it no more");
            Mobs.Set(mob, Mobs[mob].At(164, Ground + 0.6f, false).Doing(MobAct.Goes, now));
            PlayATick();
            Assert.AreEqual((164f, MobAct.Goes), (Mobs[mob].X, Mobs[mob].Act), "it is free again");
            Assert.AreEqual((false, true), (host.MobStops.MayStop(mob, end + 2.99), host.MobStops.MayStop(mob, end + 3)));
            while (now < end + 2.9)
                PlayATick();
            Assert.IsFalse(host.TakeAlong(mob, Ball, now + 2));
            Play(0.2);
            Assert.IsTrue(host.TakeAlong(mob, Ball, now + 2));
        }

        [Test]
        public void LetGoSoonerItsThreeSecondsBeginThen()
        {
            Taking();
            int mob = Dummy(163), other = Dummy(166);
            host.TakeAlong(mob, Ball, now + 2);
            host.TakeAlong(other, Ball, now + 2);
            Play(0.5);
            host.LetGoOfTaken(mob);
            host.LetGoOfTaken(mob);
            Assert.AreEqual((mob, now), fell.Single(), "once");
            Assert.AreEqual((true, false), (host.MobStops.MayStop(mob, now + 3), host.MobStops.MayStop(mob, now + 2.9)));
            Assert.AreEqual((MobAct.Rests, MobAct.Along), (Mobs[mob].Act, Mobs[other].Act));
        }

        [Test]
        public void TheFirstGetsItAndNobodyElseMovesIt()
        {
            Taking();
            JoinedHere(2, 160, With());
            int mob = Dummy(163);
            Assert.IsTrue(host.TakeAlong(mob, Ball, now + 2));
            foreach (Taker other in new[] { new Taker(TakerKind.Ball, 1, 8), new Taker(TakerKind.Ball, 2, 7), new Taker(TakerKind.Nose, 1, 7) })
            {
                Assert.IsFalse(host.TakeAlong(mob, other, now + 9));
                Assert.IsFalse(host.CarriesTo(mob, other, 165, Ground + 0.6f));
            }
            Assert.AreEqual((Ball, 163f, 1), (host.TakerOf(mob).Value, Mobs[mob].X, takenAlong.Count));
        }

        [TestCase(MobAct.Goes, true)]
        [TestCase(MobAct.Warns, true)]
        [TestCase(MobAct.Rests, true)]
        [TestCase(MobAct.Flees, true)]
        [TestCase(MobAct.Frozen, true)]
        [TestCase(MobAct.Hops, true)]
        [TestCase(MobAct.Stamps, true)]
        [TestCase(MobAct.Sleeps, true)]
        [TestCase(MobAct.Bare, true)]
        [TestCase(MobAct.Blind, true)]
        [TestCase(MobAct.Noose, false)]
        [TestCase(MobAct.Tight, false)]
        [TestCase(MobAct.Kicks, false)]
        [TestCase(MobAct.Strikes, false)]
        [TestCase(MobAct.Slides, false)]
        [TestCase(MobAct.Hidden, false)]
        [TestCase(MobAct.Thing, false)]
        public void NothingTakesOneAlongInItsAttackOrWhereNothingHoldsIt(MobAct act, bool may)
        {
            Taking();
            int mob = Dummy(163);
            Mobs.Set(mob, Mobs[mob].Doing(act, now));
            Assert.AreEqual(may, host.MayTakeAlong(mob, 1));
            Assert.AreEqual(may, host.TakeAlong(mob, Ball, now + 2));
            Assert.AreEqual((may ? 1 : 0, may ? MobAct.Along : act), (takenAlong.Count, Mobs[mob].Act));
        }

        [Test]
        public void OnlySmallOnesThatAThreadHoldsAreTakenAlong([ValueSource(nameof(EveryMob))] MobKind kind)
        {
            Taking();
            Mob line = Mob.Of(kind);
            // High in the air, so that no digger is in the ground.
            int mob = Mobs.Add(New(kind, 163, Ground + 6, true));
            bool may = line.Width <= 2 && line.Height <= 2 && line.HoldsThread && line.Moves != MobMoves.Hangs && line.Moves != MobMoves.Pipes;
            Assert.AreEqual(may, host.MayTakeAlong(mob, 1));
        }

        // While it rests a thread holds it, as a hook.
        [Test]
        public void AnUmbrellaBatThatSticksIsNotTakenAlong()
        {
            Taking();
            int bat = UmbrellaBat(MobAct.Rests);
            Assert.IsTrue(Mobs[bat].HoldsThread && Mobs[bat].Line.IsSmall, "nothing else forbids it");
            Assert.IsFalse(host.TakeAlong(bat, Ball, now + 2));
            Assert.AreEqual((0, MobAct.Rests), (takenAlong.Count, Mobs[bat].Act));
        }

        [TestCase(MobKind.ChimneyMole, BlockKind.MeadowSoil)]
        [TestCase(MobKind.SiltDiver, BlockKind.Silt)]
        public void ADiggerIsTakenAlongOnlyWhenItLooksOut(MobKind kind, BlockKind ground)
        {
            for (int x = 164; x <= 168; x++)
                for (int y = Ground - 3; y < Ground; y++)
                    truth[new Spot(x, y)] = new Block(ground);
            Taking();
            int mob = Mobs.Add(New(kind, 166, Ground - 0.5f, true));
            Assert.IsFalse(host.TakeAlong(mob, Ball, now + 2), "in the ground");
            Mobs.Set(mob, Mobs[mob].At(166, Ground, true));
            Assert.IsTrue(host.TakeAlong(mob, Ball, now + 2), "half out of it");
        }

        [Test]
        public void WhoeverIsDownOrNotThereTakesNoneAndATimeThatIsOverIsNone()
        {
            Taking();
            Pc friend = JoinedHere(2, 160, With());
            int mob = Dummy(163);
            Assert.IsFalse(host.TakeAlong(mob, new Taker(TakerKind.Ball, 5, 1), now + 2));
            Assert.IsFalse(host.TakeAlong(mob, Ball, now));
            Assert.IsFalse(host.TakeAlong(mob + 1, Ball, now + 2));
            host.Hurt(2, 200, HurtFrom.Boss);
            Assert.IsFalse(host.TakeAlong(mob, new Taker(TakerKind.Ball, 2, 1), now + 2));
            Assert.IsTrue(host.TakeAlong(mob, Ball, now + 2));
        }

        [Test]
        public void ItsTakersFallOrLeavingLetsItGoAndNotThatOfAnother([Values] bool leaves)
        {
            Taking();
            Pc friend = JoinedHere(2, 160, With());
            int mob = Dummy(163), other = Dummy(166);
            Assert.IsTrue(host.TakeAlong(mob, new Taker(TakerKind.Nose, 2, 0), now + 5));
            Assert.IsTrue(host.TakeAlong(other, Ball, now + 5));
            if (leaves)
            {
                pcs.Remove(friend);
                host.Disconnect(2);
            }
            else
                host.Hurt(2, 200, HurtFrom.Boss);
            Assert.AreEqual(mob, fell.Single().Mob);
            Assert.AreEqual((MobAct.Rests, MobAct.Along), (Mobs[mob].Act, Mobs[other].Act));
        }

        [Test]
        public void AThreadPullsItAway()
        {
            Pc reed = Taking();
            int mob = Dummy(163);
            var said = new List<string>();
            host.MobLetGo += which => said.Add("let go");
            host.Pulled += (end, player) => said.Add("pulled");
            Fight(0.5);
            Assert.IsTrue(host.TakeAlong(mob, Ball, now + 2));
            Assert.AreEqual(Refusal.None, reed.Guest.Pull(ThreadEnd.OnMob(mob), reed.Body));
            Assert.AreEqual(MobAct.Rests, Mobs[mob].Act);
            CollectionAssert.AreEqual(new[] { "let go", "pulled" }, said, "so that the pull finds it free");
        }

        // The last place it fits: its right side at the wall, to half a Block.
        [Test]
        public void ItGetsAsFarAsThereIsRoomAndIsLetGoThere([Values] bool isADoor)
        {
            if (isADoor)
                objects.Put(new WorldObject(ObjectKind.Door, new Spot(168, Ground)));
            else
                Wall(168);
            Taking();
            int mob = Dummy(163);
            Assert.IsTrue(host.TakeAlong(mob, Ball, now + 2));
            Assert.IsTrue(host.CarriesTo(mob, Ball, 164, Ground + 0.6f));
            // Beyond the wall there would be room again.
            Assert.IsFalse(host.CarriesTo(mob, Ball, 172, Ground + 0.6f));
            Assert.AreEqual((mob, now), fell.Single());
            Assert.AreEqual((MobAct.Rests, 167f), (Mobs[mob].Act, Mobs[mob].X));
            Assert.IsNull(host.TakerOf(mob));
        }

        [Test]
        public void ItCanBeHitAndBeatenOnTheWay()
        {
            Pc reed = Taking();
            int mob = Dummy(163, 25);
            Fight(0.5);
            host.TakeAlong(mob, Ball, now + 2);
            Shoot(reed, mob, weapon: ItemKind.StrayHand);
            Fight(0.1);
            Assert.AreEqual((15, MobAct.Along), (Mobs[mob].Health, Mobs[mob].Act));
            host.CarriesTo(mob, Ball, 163.5f, Ground + 0.6f);
            Assert.AreEqual(15, Mobs[mob].Health);
            Shoot(reed, mob, weapon: ItemKind.StrayHand);
            Fight(0.5);
            Shoot(reed, mob, weapon: ItemKind.StrayHand);
            Fight(0.5);
            Assert.IsFalse(Mobs.Has(mob));
            Assert.IsNull(host.TakerOf(mob));
            Assert.IsFalse(host.CarriesTo(mob, Ball, 164, Ground + 0.6f));
            Assert.IsEmpty(fell);
        }

        [Test]
        public void JellyNeitherPushesNorHangsIt()
        {
            Wall(164);
            Pc reed = Taking();
            int mob = Dummy(163.2f);
            Fight(0.5);
            host.TakeAlong(mob, Ball, now + 0.2);
            Shoot(reed, mob);
            Fight(0.6);
            Assert.AreEqual((60_000 - 12, 0, 0, 1), (Mobs[mob].Health, hung.Count, pushes.Count, fell.Count));
        }

        [Test]
        public void OneThatHangsOnAWallIsNotTaken()
        {
            Wall(164);
            Pc reed = Taking();
            int mob = Dummy(163.2f);
            Fight(0.5);
            Shoot(reed, mob);
            Assert.AreEqual(1, hung.Count);
            Assert.IsFalse(host.TakeAlong(mob, Ball, now + 2));
        }

        // ---- With the Mobs and weapons that came later

        [Test]
        public void NoGlassCatchesOneOnABallAndADraggedJarHurtsItOnly()
        {
            Pc reed = Glazier();
            int rider = Dummy(166);
            int mob = CaughtAndHeldFrom(reed, 170);
            Assert.IsTrue(host.TakeAlong(rider, Ball, now + 3));
            Ticks(25);
            Assert.AreEqual((10, MobAct.Along, 0), (Lost(rider), Mobs[rider].Act, pushes.Count));
            ThrowsAt(reed, rider);
            Assert.AreEqual((MobAct.Along, mob), (Mobs[rider].Act, host.Jars.Single().On.Number));
        }

        [Test]
        public void ASandGulpOnABallDoesNotRunApart()
        {
            Pc reed = Taking();
            int mob = SandGulpAt();
            Fight(0.5);
            Floor(130, 190);
            Assert.IsTrue(host.TakeAlong(mob, Ball, now + 2));
            HitWith(reed, mob);
            Assert.AreEqual((MobAct.Along, 10), (Mobs[mob].Act, Lost(mob)));
        }

        [Test]
        public void ALooseEndOnABallCannotBeSpun()
        {
            Pc friend = Joined(2, 160.5f);
            Taking();
            int mob = Mummy();
            Fight(0.5);
            Assert.IsTrue(host.TakeAlong(mob, Ball, now + 2));
            friend.Guest.Pull(ThreadEnd.OnLooseEnd(mob), friend.Body);
            Fight(0.3);
            Assert.AreEqual((Refusal.NotYet, MobAct.Along), (LastAnswer(friend), Mobs[mob].Act));
        }

        [Test]
        public void TheWoundPotIsOnNoBall()
        {
            Pc reed = Taking();
            int mob = Mummy(health: 10);
            objects.Put(new WorldObject(ObjectKind.Pot, new Spot(165, Ground)));
            Fight(0.5);
            Assert.IsTrue(host.TakeAlong(mob, Ball, now + 2));
            HitWith(reed, mob);
            Assert.IsNull(host.TakerOf(mob));
            Fight(0.3);
            Assert.AreEqual((MobAct.WoundPot, 165.5f), (Mobs[mob].Act, Mobs[mob].X));
        }
    }
}
