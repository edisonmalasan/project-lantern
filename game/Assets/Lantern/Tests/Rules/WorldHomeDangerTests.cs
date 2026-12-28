using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What keeps a traveller here: a boss fight, the Night of Lost Things, a fresh hit and a Mob that threatens them.
    public sealed partial class WorldMessagesTests
    {
        // Lets go, presses anew and hears the answer.
        private HomeResult HomeAnswers(Pc pc)
        {
            HomeKey(pc, false);
            Assert.AreEqual(HealUse.Begin, HomeKey(pc));
            if (pc.ToHost != null)
                Play(0.4);
            return pc.Guest.HomeAnswer;
        }

        private void HostTime(double at)
        {
            now = at;
            host.Tick(now);
        }

        [Test]
        public void GoingHomeStopsForAFightAnywhereButNotForASleepingBoss([Values] bool local)
        {
            LampAt(170);
            Pc a = local ? JoinedHere(1, 160.5f, With()) : Joined(1), b = Joined(2, 162.5f);
            host.SetBoss(new BossState(Hush.Number, new Area(230, Ground, 60, 20), BossPhase.Waiting, now, 2, 100, 10));
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a));
            SendHeld(a);
            Play(2.3);
            host.SetBoss(Now.In(BossPhase.Fighting, now));
            Play(1);
            Assert.AreEqual(HomeResult.Boss, a.Guest.HomeAnswer);
            AssertAt(160.5f, a.Body);
            Assert.AreEqual(HomeResult.Boss, HomeAnswers(a));
            Assert.AreEqual(HomeResult.Boss, HomeAnswers(b));
            host.SetBoss(Now.In(BossPhase.Lost, now));
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a));
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(b));
        }

        [Test]
        public void GoingHomeWaitsForDawnOnlyWhileTheNightIsOpen([Values] bool local)
        {
            host = new WorldHost(harbour, stallPlot: new Area(40, Ground - 1, WorldNight.PlotWidth, WorldNight.PlotHeight));
            LampAt(170);
            Pc a = local ? JoinedHere(1, 160.5f, With()) : Joined(1);
            void ClockTo(long day, double intoDay)
            {
                harbour.Clock.Passes(day * WorldClock.DayLasts + intoDay - harbour.Clock.Time);
                PlayATick();
            }

            harbour.Bosses.IsBeaten(Hush.Number);
            ClockTo(1, WorldClock.BrightLasts - WorldNight.WarningSeconds);
            Assert.AreEqual(NightPhase.Warning, host.Night.Phase);
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a));
            SendHeld(a);
            Play(2.3);
            ClockTo(1, WorldClock.BrightLasts);
            Assert.IsTrue(host.IsNightRunning);
            Play(1);
            Assert.AreEqual(HomeResult.Night, a.Guest.HomeAnswer);
            AssertAt(160.5f, a.Body);
            Assert.AreEqual(HomeResult.Night, HomeAnswers(a));
            ClockTo(2, 0);
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a));
            ClockTo(2, WorldClock.BrightLasts);
            Assert.IsTrue(harbour.Clock.IsDim);
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a), "an ordinary Dim");
        }

        [Test]
        public void GoingHomeWaitsFiveSecondsAfterEitherKindOfHit([Values] bool theirPcSaysSo)
        {
            LampAt(170);
            Pc a = JoinedHere(1, 160.5f, With()), b = Joined(2, 162.5f);
            host.GiveLight(1, -3);
            int mob = Mobs.Add(new MobState(MobKind.Trundler, 165.5f, Ground + 0.6f, false));
            Play(0.5);
            HurtBy by = Strike(a, mob);
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Goes, now));
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a));
            SendHeld(a);
            Play(1);
            if (theirPcSaysSo)
                a.Guest.BeHit(by, now, a.Body);
            else
                host.Hurt(1, 20, HurtFrom.NoArmourHelps);
            double hit = now;
            Assert.AreEqual(80, Life(1).Health);
            PlayATick();
            Assert.AreEqual((HomeResult.Hit, 5), (a.Guest.HomeAnswer, a.Guest.HomeSecondsLeft));
            Assert.IsFalse(host.Hurt(1, 5, HurtFrom.NoArmourHelps), "too soon to hurt, so it adds no time");
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(b), "only whoever was hit waits");
            HomeKey(b, false);
            foreach ((double after, int seconds) in new[] { (2.5, 3), (4.99, 1) })
            {
                HostTime(hit + after);
                Assert.AreEqual((HomeResult.Hit, seconds), (HomeAnswers(a), a.Guest.HomeSecondsLeft));
            }
            HostTime(hit + 5);
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a));
            AssertAt(160.5f, a.Body);
        }

        [Test]
        public void ComingBackDoesNotForgetTheHitBeforeGoingHome()
        {
            LampAt(170);
            Pc a = JoinedHere(1, 160.5f, With());
            host.GiveLight(1, -3);
            host.Hurt(1, 20, HurtFrom.NoArmourHelps);
            double hit = now;
            pcs.Remove(a);
            host.Disconnect(1);
            HostTime(hit + 1);
            a = JoinedHere(1, 160.5f, AsTheyWere(a));
            Assert.AreEqual((HomeResult.Hit, 4), (HomeAnswers(a), a.Guest.HomeSecondsLeft));
            HostTime(hit + 5);
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a));
        }

        // Eight Blocks for the short ones, and their whole reach for those who throw.
        [TestCase(MobKind.WickSnipper, 8f, MobAct.Warns, true)]
        [TestCase(MobKind.WickSnipper, 8.01f, MobAct.Warns, false)]
        [TestCase(MobKind.MothLamp, 9f, MobAct.Warns, true)]
        [TestCase(MobKind.MothLamp, 9.01f, MobAct.Warns, false)]
        [TestCase(MobKind.LostPostman, 11f, MobAct.Strikes, true)]
        [TestCase(MobKind.LostPostman, 12f, MobAct.Strikes, true)]
        [TestCase(MobKind.LostPostman, 12.01f, MobAct.Strikes, false)]
        [TestCase(MobKind.Trundler, 3f, MobAct.Hops, true)]
        [TestCase(MobKind.Trundler, 3f, MobAct.Slides, true)]
        [TestCase(MobKind.PantomimeCamel, 3f, MobAct.Noose, true)]
        [TestCase(MobKind.WickSnipper, 3f, MobAct.Goes, false)]
        [TestCase(MobKind.WickSnipper, 3f, MobAct.Rests, false)]
        [TestCase(MobKind.SummerBeetle, 3f, MobAct.Hops, false)]
        public void GoingHomeStopsAtTheLastMomentUnderAThreat(MobKind kind, float away, MobAct act, bool stops)
        {
            LampAt(140);
            Pc a = JoinedHere(1, 160.5f, With());
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a));
            SendHeld(a);
            Play(2.9);
            int mob = Mobs.Add(new MobState(kind, a.Body.X + away, a.Body.Y, false).Doing(act, now, a.Body.X, a.Body.Y));
            Play(0.2);
            Assert.AreEqual(stops ? HomeResult.Fight : HomeResult.Arrived, a.Guest.HomeAnswer);
            AssertAt(stops ? 160.5f : 141.5f, a.Body);
            if (!stops)
                return;
            Assert.AreEqual(HomeResult.Fight, HomeAnswers(a));
            Mobs.Set(mob, Mobs[mob].With(0));
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a), "one without health threatens nobody");
        }

        [TestCase(BlockShape.Full, HomeResult.Lamp)]
        [TestCase(BlockShape.Platform, HomeResult.Fight)]
        public void GoingHomeIsSafeBehindStoneButNotBehindAPlatform(BlockShape between, HomeResult answer)
        {
            LampAt(140);
            Pc a = JoinedHere(1, 160.5f, With()), b = Joined(2, 190.5f);
            truth[new Spot(163, Ground)] = new Block(BlockKind.Timber, between);
            Mobs.Add(new MobState(MobKind.MothLamp, 165.5f, a.Body.Y, false).Doing(MobAct.Warns, now, a.Body.X, a.Body.Y));
            Assert.AreEqual(answer, HomeAnswers(a));
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(b), "it is too far from this one");
        }
    }
}
