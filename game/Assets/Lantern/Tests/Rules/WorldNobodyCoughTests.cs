using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Nobody Home's Cough between Host and Guest (#93): docs/sandbox/ticket-nobody-home.md, section 4.
    public sealed partial class WorldMessagesTests
    {
        // His first attack is then a Cough.
        private Pc BeforeACough(int player = 1)
        {
            OpenTheCrookedHouse();
            host.Rolls = new Rolls(n => n - 1);
            Pc pc = Comes(player, 9);
            Stand(pc, ByTheStove);
            Play(0.2);
            Assert.IsTrue(IsFighting);
            return pc;
        }

        // One that has only just begun to warn: whoever was busy joining may hold an old one.
        private BossAttack NextCough(Pc pc, int after = 0)
        {
            WaitFor(() => pc.Guest.Attacks.TryGetValue(NobodyHome.Number, out BossAttack attack)
                && attack.Move == (int)NobodyMove.Cough && attack.Number > after && now - attack.Begins < 0.3, 30);
            return AttackOn(pc);
        }

        // Each PC flies the balls for its own player, and says every hit three times.
        private void FliesOut(BossAttack cough, params Pc[] all)
        {
            WaitFor(() => all.All(pc => pc.Guest.Attacks.TryGetValue(NobodyHome.Number, out BossAttack heard)
                && heard.Number == cough.Number));
            var flights = all.Select(pc => new CoughFlight((NobodyCough)NobodyOrders.Strike(AttackOn(pc), house), truth)).ToList();
            float since = (float)(now - cough.Begins);
            while (since < 1.5f)
            {
                Fight(Tick);
                float time = (float)(now - cough.Begins);
                for (int i = 0; i < all.Length; i++)
                    if (flights[i].Step(all[i].Body, since, time, true))
                        for (int report = 0; report < 3; report++)
                            all[i].Guest.BeHit(HurtBy.Boss(NobodyHome.Number, cough.Number), now, all[i].Body);
                since = time;
            }
            Fight(0.3);
        }

        [Test]
        public void EachPlayerTakes20OnceForACoughAndTheNextCanHitAgain()
        {
            Pc reed = BeforeACough(), wick = Comes(2, 8.5f);
            // In front of the stove: behind it nothing flies.
            Stand(reed, 7);
            BossAttack first = NextCough(wick);
            int reeds = Life(1).Health, wicks = Life(2).Health;
            FliesOut(first, reed, wick);
            Assert.AreEqual((reeds - 20, wicks - 20), (Life(1).Health, Life(2).Health));

            BossAttack second = NextCough(wick, first.Number);
            reeds = Life(1).Health;
            FliesOut(second, reed);
            Assert.AreEqual(reeds - 20, Life(1).Health);
        }

        [Test]
        public void TheStoveOpensWhenTheLastBallIsGoneAndStands25Seconds()
        {
            Pc reed = BeforeACough();
            BossAttack cough = NextCough(reed);
            Assert.IsEmpty(cough.Details);
            double opened = WhenTrue(IsStoveOpen);
            Assert.AreEqual(0.7 + 5.0 / 9, opened - cough.Begins, 0.05);
            Assert.AreEqual(2.5, WhenTrue(() => !IsStoveOpen()) - opened, 0.05);
        }

        [Test]
        public void NoSwarmStopsSootAndARefusalSpendsNothing()
        {
            OpenTheCrookedHouse(isDim: false);
            host.Rolls = new Rolls(n => n - 1);
            Pc reed = Comes(1, 8, Armed(ItemKind.PorchLight)), friend = Comes(2, 10.5f), wick = Comes(3, 14);
            HoldsLamp(reed);
            Fight(2.8);
            Holds(reed, ThreadEnd.OnPlayer(2));
            HoldsLamp(reed);
            Fight(1.3);
            int moths = wick.Guest.Swarms.Single().Moths;
            Assert.AreEqual(3, friend.Guest.StopsLeft(now));
            var heard = new List<int>();
            reed.Guest.ShotStopped += (what, shot) => heard.Add(shot);
            wick.Guest.ShotStopped += (what, shot) => heard.Add(shot);

            TheDimBegins();
            BossAttack cough = NextCough(friend);
            HurtBy by = HurtBy.Boss(NobodyHome.Number, cough.Number);
            foreach (int ball in new[] { 0, 1, 2 })
                Assert.IsTrue(friend.Guest.StopShot(by, ball, now, friend.Body));
            Fight(0.3);
            Assert.IsTrue(friend.Guest.StopShot(by, 1, now, friend.Body), "the earlier refusals made room for another request");
            Fight(0.5);

            Assert.AreEqual(3, friend.Guest.StopsLeft(now));
            Assert.AreEqual(moths, wick.Guest.Swarms.Single().Moths);
            Assert.IsEmpty(heard);

            // A Moth Lamp's fan is still stopped.
            int lamp = Mobs.Add(new MobState(MobKind.MothLamp, house.Whole.X + 12, house.Inside.Y + 1.5f, true));
            Play(0.5);
            Assert.IsTrue(friend.Guest.StopShot(Strike(friend, lamp), 0, now, friend.Body));
            Fight(0.5);
            Assert.AreEqual(2, friend.Guest.StopsLeft(now));
        }
    }
}
