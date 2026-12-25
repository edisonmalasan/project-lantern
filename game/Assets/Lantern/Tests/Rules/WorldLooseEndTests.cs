using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private int Mummy(float x = 163.5f, int health = 40, bool right = true) =>
            Mobs.Add(new MobState(MobKind.LooseEnd, x, Ground + 0.95f, right).With(health));

        [Test]
        public void TappingTheClothStopsTheWarningAndSpinsInsteadOfPulling()
        {
            Pc reed = Joined(1, 160.5f), wick = Joined(2, 161);
            int mob = Mummy();
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Warns, now));
            int pulls = 0;
            host.Pulled += (end, by) => pulls++;
            Play(0.3);
            ThreadEnd tip = ThreadEnd.OnLooseEnd(mob);
            Assert.AreEqual(Refusal.None, reed.Guest.Pull(tip, reed.Body));
            Play(0.4);
            Assert.AreEqual(Refusal.None, LastAnswer(reed));
            double began = Mobs[mob].Since;
            Assert.AreEqual((MobAct.Spins, 30, 0), (Mobs[mob].Act, Mobs[mob].Health, pulls));
            Assert.AreEqual((MobAct.Spins, began), (wick.Guest.Mobs[mob].Act, wick.Guest.Mobs[mob].Since));
            wick.Guest.Pull(ThreadEnd.OnMob(mob), wick.Body);
            Play(0.3);
            Assert.AreEqual(Refusal.NotYet, LastAnswer(wick));
            while (now < began + 1.46)
                PlayATick();
            Assert.AreEqual(MobAct.Spins, Mobs[mob].Act);
            Ticks(3);
            Assert.AreEqual(MobAct.Goes, Mobs[mob].Act);
            wick.Guest.Pull(tip, wick.Body);
            Play(0.3);
            Assert.AreEqual(Refusal.NotYet, LastAnswer(wick));
            Assert.AreEqual(30, Mobs[mob].Health);
            while (now < began + 3)
                PlayATick();
            wick.Guest.Pull(tip, wick.Body);
            Play(0.3);
            Assert.AreEqual((MobAct.Spins, 20, 0), (Mobs[mob].Act, Mobs[mob].Health, pulls));
        }

        [Test]
        public void TheEndMustExistBeInReachAndBeFree()
        {
            Pc reed = Joined(1, 160.5f);
            int mob = Mummy();
            void Tap(int id, Refusal why)
            {
                Assert.AreEqual(Refusal.None, reed.Guest.Pull(ThreadEnd.OnLooseEnd(id), reed.Body));
                Play(0.3);
                Assert.AreEqual(why, LastAnswer(reed));
            }
            Tap(Trundler(163), Refusal.NothingThere);
            Tap(88888, Refusal.NothingThere);
            Tap(Mummy(173), Refusal.TooFar);
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Strikes, now));
            Tap(mob, Refusal.NotYet);
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Goes, now));
            Wall(162);
            Tap(mob, Refusal.NothingThere);
            Assert.AreEqual(40, Mobs[mob].Health);
            truth[new Spot(162, Ground)] = default;
            Tap(mob, Refusal.None);
            Assert.AreEqual(30, Mobs[mob].Health);
        }

        [Test]
        public void ALastTapCountsForThePlayerWhoMadeIt()
        {
            Pc reed = Joined(1, 160.5f);
            int mob = Mummy(health: 10);
            Play(0.4);
            reed.Guest.Pull(ThreadEnd.OnLooseEnd(mob), reed.Body);
            Play(0.5);
            Assert.IsFalse(Mobs.Has(mob));
            Assert.Greater(reed.Character.Bag.CountOf(ItemKind.Bandage), 0);
        }

        [Test]
        public void TheWoundPotKeepsTheFightButNotTheThreadAndDropsOnlyOnce()
        {
            Pc reed = Joined(1, 160.5f), wick = Striker(163, 2);
            int mob = Mummy(health: 10);
            var pot = new Spot(164, Ground);
            objects.Put(new WorldObject(ObjectKind.Pot, pot));
            int paid = 0;
            reed.Guest.Got += (id, coins, things) => paid++;
            Play(0.3);
            wick.Guest.Hold(ThreadEnd.OnMob(mob), wick.Body);
            Assert.AreEqual(ThreadEnd.OnMob(mob), host.ThreadOf(2));
            reed.Guest.Pull(ThreadEnd.OnLooseEnd(mob), reed.Body);
            Play(0.5);
            Assert.IsTrue(Mobs.Has(mob));
            Assert.AreEqual((MobAct.WoundPot, 10, 164.5f, Ground + 0.75f),
                (Mobs[mob].Act, Mobs[mob].Health, Mobs[mob].X, Mobs[mob].Y));
            Assert.AreEqual((1f, 1.5f, MobMoves.Hops, 0), (Mobs[mob].Room.Width, Mobs[mob].Room.Height, Mobs[mob].Line.Moves, Mobs[mob].Line.Hit));
            Assert.IsTrue(host.ThreadOf(2).IsNothing);
            Assert.AreEqual(0, paid);
            AssertTheSameMobs(reed);
            Assert.AreEqual(1.5f, reed.Guest.Mobs[mob].Room.Height);
            reed.Guest.Pull(ThreadEnd.OnLooseEnd(mob), reed.Body);
            Play(0.3);
            Assert.AreEqual(Refusal.NothingThere, LastAnswer(reed));
            HitWith(wick, mob);
            Fight(0.4);
            Assert.IsFalse(Mobs.Has(mob));
            Assert.AreEqual(1, paid);
            Assert.Greater(wick.Character.Bag.CountOf(ItemKind.Bandage), 0);
            Assert.AreEqual(ObjectKind.Pot, objects[pot].Kind);
        }

        [TestCase(8, true)]
        [TestCase(9, false)]
        public void AHorizontalPotEightAwayIsInReachOfTheWinding(int away, bool found)
        {
            Pc reed = Striker(162);
            int mob = Mummy(health: 10);
            objects.Put(new WorldObject(ObjectKind.Pot, new Spot(163 + away, Ground)));
            Fight(0.5);
            HitWith(reed, mob);
            Assert.AreEqual(found, Mobs.Has(mob));
            if (found)
                Assert.AreEqual(MobAct.WoundPot, Mobs[mob].Act);
        }

        [Test]
        public void TheWoundPotNeedsRoomAndTiesGoLeft()
        {
            Pc reed = Striker(162);
            int mob = Mummy(health: 10);
            foreach (int x in new[] { 158, 166, 160, 164 })
                objects.Put(new WorldObject(ObjectKind.Pot, new Spot(x, Ground)));
            truth[new Spot(164, Ground + 1)] = new Block(BlockKind.Stone);
            Fight(0.5);
            HitWith(reed, mob);
            Assert.AreEqual(160.5f, Mobs[mob].X);
        }

        [Test]
        public void TheBlowThatBeatsTheMummyDoesNotLightTheWoundPot()
        {
            Pc reed = Striker(162);
            int mob = Mummy(health: 1);
            objects.Put(new WorldObject(ObjectKind.Pot, new Spot(165, Ground)));
            Fight(0.5);
            SetsAlight(reed, HitTarget.Mob(mob));
            reed.Guest.SendHits(now, reed.Body);
            Assert.AreEqual((MobAct.WoundPot, false), (Mobs[mob].Act, Mobs[mob].Lasting.Burns(now)));
            Fight(4.5);
            Assert.AreEqual(10, Mobs[mob].Health);
        }

        [Test]
        public void TheLastHitWhileSpinningWindsThePotAndEndsTheSpin()
        {
            Pc reed = Striker(162);
            int mob = Mummy(health: 20);
            objects.Put(new WorldObject(ObjectKind.Pot, new Spot(165, Ground)));
            Fight(0.5);
            reed.Guest.Pull(ThreadEnd.OnLooseEnd(mob), reed.Body);
            Assert.AreEqual(MobAct.Spins, Mobs[mob].Act);
            HitWith(reed, mob);
            Ticks(3);
            Assert.AreEqual(MobAct.WoundPot, Mobs[mob].Act);
            Assert.AreEqual(10, Mobs[mob].Health);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void EachGuestSeesTheWoundPotHopAndOnePushAtLanding(bool right)
        {
            Pc reed = Joined(1, 160.5f);
            int mob = Mummy();
            var start = new Spot(163, Ground);
            Body body = Mob.WoundPot.BodyAt(start);
            Mobs.Set(mob, new MobState(MobKind.LooseEnd, body.X, body.Y, right)
                .Doing(MobAct.WoundPot, now).With(10));
            int landed = 0;
            reed.Guest.PotLanded += (id, it) =>
            {
                Assert.AreEqual(mob, id);
                landed++;
            };
            Play(0.4);
            var pot = new WoundPot(start);
            int way = right ? 1 : -1;
            Body target = new Body(body.X + way * 6, Ground + 0.5f, 1, 1);
            void Advance()
            {
                Mobs.Set(mob, pot.Step(truth, Mobs[mob], target, now, Tick, false));
                PlayATick();
            }
            Advance();
            MobState jumping = Mobs[mob];
            Assert.AreEqual(body.X + way * 2, jumping.AimX);
            Hop hop = Hop.Of(truth, jumping);
            for (int i = 0; i < 12; i++)
                Advance();
            Assert.AreEqual(hop.At(12 * Tick).Y, Mobs[mob].Y, 0.001);
            Assert.AreEqual(0, landed);
            for (int i = 0; i < 26; i++)
                Advance();
            Assert.AreEqual(1, landed);
            Assert.AreEqual((MobAct.WoundPot, jumping.AimX, body.Y), (Mobs[mob].Act, Mobs[mob].X, Mobs[mob].Y));
            MobState there = reed.Guest.Mobs[mob];
            Assert.AreEqual(way, WoundPot.Push(there, new Body(there.X + way * 0.8f, there.Y, 1, 1)));
            Assert.AreEqual(way, WoundPot.Push(there, new Body(there.X, there.Y, 1, 1)));
            Assert.AreEqual(-way, WoundPot.Push(there, new Body(there.X - way, there.Y, 1, 1)));
            Assert.AreEqual(0, WoundPot.Push(there, target));
            Assert.AreEqual(0, WoundPot.Push(there, new Body(there.X, there.Y + 3, 1, 1)));
        }

        [Test]
        public void TheTapEndsWaxButHoldingTheBodyDoesNotSpinIt()
        {
            Pc reed = Sticky();
            // Give it room to survive both the sticky blow and the tap.
            int mob = Mummy(163, 60);
            Fight(0.5);
            StickTo(reed, HitTarget.Mob(mob));
            Assert.IsTrue(Mobs[mob].IsStuck(now));
            ThreadEnd tip = ThreadEnd.OnLooseEnd(mob);
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.Hold(tip, reed.Body));
            reed.Guest.Hold(ThreadEnd.OnMob(mob), reed.Body);
            Assert.AreEqual(MobAct.Goes, Mobs[mob].Act);
            reed.Guest.Pull(tip, reed.Body);
            Assert.AreEqual((MobAct.Spins, false), (Mobs[mob].Act, Mobs[mob].IsStuck(now)));
            host.MobTakenAway(mob);
            Play(2);
            Assert.IsFalse(Mobs.Has(mob));
        }

        [Test]
        public void ASpinningMummyLetsGoOfTheWall()
        {
            Pc reed = Shooter(162);
            int mob = Mummy();
            Wall(164);
            Fight(0.5);
            Shoot(reed, mob);
            Assert.AreEqual(MobAct.OnWall, Mobs[mob].Act);
            reed.Guest.Pull(ThreadEnd.OnLooseEnd(mob), reed.Body);
            Ticks(4);
            Assert.AreEqual((1, MobAct.Spins), (fell.Count, Mobs[mob].Act));
            Fight(1.6);
            Assert.AreEqual(MobAct.Goes, Mobs[mob].Act);
        }

        [Test]
        public void TheWaxOfTheLastBlowDoesNotHoldTheNewBody()
        {
            Pc reed = Sticky();
            int mob = Mummy(163, 1);
            objects.Put(new WorldObject(ObjectKind.Pot, new Spot(166, Ground)));
            Fight(0.5);
            StickTo(reed, HitTarget.Mob(mob));
            Assert.AreEqual((MobAct.WoundPot, false), (Mobs[mob].Act, Mobs[mob].IsStuck(now)));
        }

        [Test]
        public void StayThereBeatsTheTenHealthPotBeforeTheWallCanHoldIt()
        {
            Pc reed = Shooter(162);
            Wall(164);
            int mob = Mobs.Add(new MobState(MobKind.LooseEnd, 163.5f, Ground + 0.75f, true)
                .Doing(MobAct.WoundPot, now).With(Mob.WoundPot.Health));
            Fight(0.5);
            Shoot(reed, mob);
            Assert.IsFalse(Mobs.Has(mob));
            Assert.IsEmpty(hung);
            Assert.IsEmpty(pushes);
        }

        [Test]
        public void TheJellyOfTheLastBlowDoesNotPushTheNewBody()
        {
            Pc reed = Shooter(162);
            int mob = Mummy(health: 1);
            objects.Put(new WorldObject(ObjectKind.Pot, new Spot(166, Ground)));
            Fight(0.5);
            Shoot(reed, mob);
            Assert.AreEqual((MobAct.WoundPot, 0), (Mobs[mob].Act, pushes.Count));
        }

        [TestCase(8)]
        [TestCase(9)]
        public void ALeapingFlameAndItsFireBothEndWithTheMummy(int health)
        {
            Pc reed = Attacker(true, 157.5f, ItemKind.PocketCandle), friend = Joined(2, 161.5f);
            int mob = Mummy(159, health);
            objects.Put(new WorldObject(ObjectKind.Pot, new Spot(156, Ground)));
            HasStuck(reed);
            LetsOneLeap(friend);
            Fight(5);
            Assert.AreEqual((MobAct.WoundPot, 10), (Mobs[mob].Act, Mobs[mob].Health));
            Assert.IsFalse(SeesItBurn(friend, mob, now));
        }

        [Test]
        public void ANewPlaceInMidHopIsNotALanding()
        {
            Pc reed = Joined(1, 160.5f);
            int mob = Mummy();
            var start = new Spot(163, Ground);
            Body body = Mob.WoundPot.BodyAt(start);
            var it = new MobState(MobKind.LooseEnd, body.X, body.Y, false).Doing(MobAct.WoundPot, now).With(10);
            var pot = new WoundPot(start);
            int landed = 0;
            reed.Guest.PotLanded += (id, there) => landed++;
            Body target = new Body(169, Ground + 1, 1, 2);
            Mobs.Set(mob, pot.Step(truth, it, target, now, Tick, false));
            Play(0.3);
            Assert.IsTrue(reed.Guest.Mobs[mob].FacesRight);
            Assert.AreEqual(165.5f, reed.Guest.Mobs[mob].AimX);
            pot.Put(new Spot(162, Ground));
            Mobs.Set(mob, pot.Step(truth, Mobs[mob], target, now, Tick, false));
            Play(0.3);
            Assert.AreEqual((162.5f, 0f, 0), (reed.Guest.Mobs[mob].X, reed.Guest.Mobs[mob].AimX, landed));
        }
    }
}
