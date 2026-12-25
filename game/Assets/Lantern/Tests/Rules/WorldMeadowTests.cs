using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What everybody hears of the Hill Ram, the Crowcoat and the Chimney Mole (#70), and of the Dandelion Owlet (#71).
    public sealed partial class WorldMessagesTests
    {
        private int Meadow(MobKind kind, float x = 161) => Mobs.Add(new MobState(kind, x, Ground + 0.5f, true));

        [TestCase(MobAct.Stamps)]
        [TestCase(MobAct.Thing)]
        public void EverybodyHearsThatItStampsOrIsAThing(MobAct act)
        {
            Pc reed = Joined(1), wick = JoinedHere(2, 163.5f, With());
            int id = Meadow(MobKind.HillRam);
            Play(0.3);
            Mobs.Set(id, Mobs[id].Doing(act, now));
            Play(0.3);
            foreach (Pc pc in new[] { reed, wick })
                Assert.AreEqual(act, pc.Guest.Mobs[id].Act, $"player {pc.Player}");
        }

        [Test]
        public void ACoatOnItsPoleIsNoMobToHold()
        {
            Pc reed = Joined(1);
            int coat = Meadow(MobKind.Crowcoat);
            Holds(reed, ThreadEnd.OnMob(coat));
            Mobs.Set(coat, Mobs[coat].Doing(MobAct.Thing, now));
            Play(0.3);
            Assert.IsTrue(host.ThreadOf(1).IsNothing, "Gone at dawn.");
            HoldsNot(reed, ThreadEnd.OnMob(coat), Refusal.NothingThere);
        }

        [Test]
        public void TheMolesWarningEndsTheThreadForItsChimneySinksAway()
        {
            Pc reed = Joined(1);
            int mole = Meadow(MobKind.ChimneyMole), gulp = Gulp(159, Swallowed.FlowerBed);
            Holds(reed, ThreadEnd.OnMob(mole));
            Mobs.Set(mole, Mobs[mole].Doing(MobAct.Warns, now));
            Play(0.3);
            Assert.IsTrue(host.ThreadOf(1).IsNothing);
            HoldsNot(reed, ThreadEnd.OnMob(mole), Refusal.NothingThere);

            Mobs.Set(mole, Mobs[mole].Doing(MobAct.Rests, now));
            Holds(reed, ThreadEnd.OnMob(mole));
            reed.Guest.LetGo(reed.Body);
            Holds(reed, ThreadEnd.OnMob(gulp));
            Mobs.Set(gulp, Mobs[gulp].Doing(MobAct.Warns, now));
            Play(0.3);
            Assert.AreEqual(ThreadEnd.OnMob(gulp), host.ThreadOf(1), "Another's warning ends nothing.");
        }

        private int AcornsThere => loose.Ids.Where(id => loose[id].Kind == ItemKind.Acorn).Sum(id => loose[id].Count);

        [Test]
        public void ARamShakesAcornsFromItsOwnOakTwice()
        {
            Joined(1);
            var high = new Rolls(below => below - 1);
            int ram = Meadow(MobKind.HillRam), another = Meadow(MobKind.HillRam, 165);
            host.ShakeOak(ram, high);
            Assert.AreEqual(4, AcornsThere);
            host.ShakeOak(ram, high);
            host.ShakeOak(ram, high);
            Assert.AreEqual(8, AcornsThere);
            host.ShakeOak(another, new Rolls(below => 0));
            Assert.AreEqual(10, AcornsThere, "Each has its own.");
        }

        [Test]
        public void AcornsLieAtItsFeetForWhoeverComes()
        {
            Pc reed = Joined(1);
            int ram = Meadow(MobKind.HillRam);
            Mobs.Set(ram, Mobs[ram].At(161, Ground + Mob.Of(MobKind.HillRam).Height / 2, true));
            host.ShakeOak(ram, new Rolls(below => 0));
            Play(1);

            int id = loose.Ids.Single(one => loose[one].Kind == ItemKind.Acorn);
            Assert.AreEqual(new Spot(161, Ground), loose.At(id));
            Assert.AreEqual(2, reed.Guest.Loose[id].Stack.Count);
        }

        [TestCase(MobAct.Sleeps)]
        [TestCase(MobAct.Bare)]
        [TestCase(MobAct.InJar)]
        public void EverybodyHearsThatAnOwletSleepsOrIsBareOrInAJar(MobAct act)
        {
            Pc reed = Joined(1);
            int owlet = Meadow(MobKind.DandelionOwlet);
            Mobs.Set(owlet, Mobs[owlet].Doing(act, now));
            Play(0.3);
            Assert.AreEqual((MobKind.DandelionOwlet, act), (reed.Guest.Mobs[owlet].Kind, reed.Guest.Mobs[owlet].Act));
        }

        [Test]
        public void EveryPcDrawsTheHostsSwoop()
        {
            Pc reed = Joined(1);
            int owlet = Meadow(MobKind.DandelionOwlet);
            Mobs.Set(owlet, Mobs[owlet].At(164, Ground + 6, false));
            Mobs.Set(owlet, Mobs[owlet].Doing(MobAct.Strikes, now, 160.5f, Ground + 1));
            // It has flown on before they draw it.
            Mobs.Set(owlet, Mobs[owlet].At(162, Ground + 3, false));
            Play(0.3);

            var hosts = new Swoop((SwoopShape)Mob.Of(MobKind.DandelionOwlet).Attack, new Body(164, Ground + 6, 1, 0.9f), 160.5f, Ground + 1);
            Swoop theirs = Swoop.Of(reed.Guest.Mobs[owlet]);
            for (int i = 0; i < 4; i++)
            {
                hosts.Passes(truth, 0.1);
                theirs.Passes(reed.Guest.World, 0.1);
                Assert.AreEqual(hosts.Body, theirs.Body);
            }
            Assert.AreNotEqual(164f, theirs.Body.X);
        }

        [Test]
        public void OnlyARamHasAnOak()
        {
            Joined(1);
            int gulp = Gulp(161);
            Assert.Throws<System.ArgumentException>(() => host.ShakeOak(gulp, new Rolls(below => 0)));
        }
    }
}
