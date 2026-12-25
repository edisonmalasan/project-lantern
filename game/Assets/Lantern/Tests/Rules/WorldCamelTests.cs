using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        [Test]
        public void PantomimeCamelHasTheDunesNumbers()
        {
            var row = Sheets.Table(Sheets.Read("docs/sandbox/first-lands-mobs.md"), "## The numbers")
                .Single(line => line[1] == "Pantomime Camel");
            Mob line = Mob.Of((MobKind)42);
            CollectionAssert.AreEqual(row, new[] { $"{(int)line.Kind}", line.Name, "night", "walk",
                $"{line.Health} ({line.Hits})", $"{line.Hit}", FormattableString.Invariant($"{line.Width} × {line.Height}"),
                $"{line.Speed}", FormattableString.Invariant($"{line.Warning}, then 0.6"),
                FormattableString.Invariant($"{line.Rest}"), $"{line.Sight}", "Noose 5 far, pulls, kicks 2 far" });
            Assert.AreEqual((true, 2, 6), (line.Walks, line.Stage, line.Coins));
        }

        [Test]
        public void CamelRollsBothSpecialsSeparately()
        {
            var drops = MobDrops.LinesOf(MobKind.PantomimeCamel);
            Assert.AreEqual(5, drops.Count);
            Assert.AreEqual((ItemKind.Sacking, 2, 4, Odds.Always), (drops[1].Item, drops[1].Least, drops[1].Most, drops[1].Odds));
            Assert.AreEqual((ItemKind.Button, 3, 3, new Odds(1, 3)), (drops[2].Item, drops[2].Least, drops[2].Most, drops[2].Odds));
            foreach (var pair in new[] { (3, ItemKind.WoodenHead), (4, ItemKind.CamelSpit) })
            {
                var line = drops[pair.Item1];
                Assert.AreEqual(pair.Item2, line.Item);
                Assert.AreEqual(new Odds(1, 25, 50), line.Odds);
                Assert.AreEqual(Counter.Mob(line.Item), line.Counter);
            }
        }

        private int CamelAt(float x = 160) => Mobs.Add(new MobState(MobKind.PantomimeCamel, x, Ground + 0.95f, false));

        private void CamelSteps(AttackTurns turns, int ticks)
        {
            for (int i = 0; i < ticks; i++)
            {
                PlayATick();
                host.StepCamels(turns);
            }
        }

        [Test]
        public void CamelWarnsAlongOneLineAndCatchesTheFirstToCrossIt()
        {
            Pc reed = Joined(1, 165), wick = Joined(2, 169);
            int id = CamelAt();
            var turns = new AttackTurns();
            host.StepCamels(turns);
            Assert.AreEqual((MobAct.Warns, true, 165f, reed.Body.Y), (Mobs[id].Act, Mobs[id].FacesRight, Mobs[id].AimX, Mobs[id].AimY));
            host.See(1, new Body(167, reed.Body.Y, 1, 1));
            host.See(2, wick.Body = new Body(163.5f, Ground + 1, 0.8f, 0.8f));
            CamelSteps(turns, 34);
            Assert.AreEqual((MobAct.Warns, 165f), (Mobs[id].Act, Mobs[id].AimX));
            CamelSteps(turns, 6);
            Assert.AreEqual(MobAct.Noose, Mobs[id].Act);
            CamelSteps(turns, 10);
            Assert.AreEqual((MobAct.Tight, true, 100), (Mobs[id].Act, turns.Has(id), Life(2).Health));
            Assert.AreEqual(2, reed.Guest.CaughtBy(id));
            Body pulled = wick.Guest.StepNoose(wick.Body, now, 0.1f, dash: false);
            Assert.AreEqual(0.5, Math.Sqrt(Math.Pow(pulled.X - wick.Body.X, 2) + Math.Pow(pulled.Y - wick.Body.Y, 2)), 0.0001);
            Assert.AreEqual(reed.Body, reed.Guest.StepNoose(reed.Body, now, 0.1f, dash: false));
            Assert.AreEqual(pulled, wick.Guest.StepNoose(pulled, now, Tick, dash: true));
            Assert.IsNull(wick.Guest.CaughtBy(id));
            CamelSteps(turns, 15);
            Assert.AreEqual((MobAct.Rests, false, 100), (Mobs[id].Act, turns.Has(id), Life(2).Health));
            Assert.IsNull(reed.Guest.CaughtBy(id));
        }

        [Test]
        public void CamelWarnsBothWaysOnReleaseAndOnlyHitsWhoIsThereAtTheKick()
        {
            Pc reed = Joined(1, 165), wick = Joined(2, 153), middle = Joined(3, 170);
            var turns = new AttackTurns();
            int id = CamelAt();
            host.StepCamels(turns);
            CamelSteps(turns, 57);
            Body stopped = reed.Guest.StepNoose(reed.Body, now, 1, dash: false);
            Assert.AreEqual(0.5, Math.Sqrt(Math.Pow(stopped.X - 161.2, 2) + Math.Pow(stopped.Y - Ground - 1.5, 2)), 0.0001);
            host.See(1, stopped);
            host.See(2, new Body(157, Ground + 0.4f, 0.8f, 0.8f));
            host.See(3, new Body(160, Ground + 0.4f, 0.8f, 0.8f));
            CamelSteps(turns, 30);
            Assert.AreEqual((MobAct.Kicks, true, 100), (Mobs[id].Act, turns.Has(id), Life(1).Health));
            CamelSteps(turns, 1);
            Assert.AreEqual((MobAct.Rests, false, 74, 74, 100), (Mobs[id].Act, turns.Has(id), Life(1).Health, Life(2).Health, Life(3).Health));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void AThreadTapOnTheCamelHeadByEitherPlayerBlindsItWithoutAnotherRest(bool captive)
        {
            Pc reed = Joined(1, 165), friend = Joined(2, 169);
            var turns = new AttackTurns();
            int id = CamelAt();
            host.StepCamels(turns);
            CamelSteps(turns, 57);
            Move(friend, 160);
            Pc who = captive ? reed : friend;
            Assert.AreEqual(1, who.Guest.CaughtBy(id));
            Assert.AreEqual(Refusal.NothingThere, who.Guest.Hold(ThreadEnd.OnCamelHead(id), who.Body));
            Assert.AreEqual(Refusal.None, who.Guest.Pull(ThreadEnd.OnCamelHead(id), who.Body));
            CamelSteps(turns, 18);
            Assert.AreEqual((MobAct.Blind, false, 80), (Mobs[id].Act, turns.Has(id), Mobs[id].Health));
            Assert.IsNull(reed.Guest.CaughtBy(id));
            double start = Mobs[id].Since;
            while (now + Tick < start + 3 - 0.0001)
                CamelSteps(turns, 1);
            Assert.AreEqual(MobAct.Blind, Mobs[id].Act);
            CamelSteps(turns, 1);
            Assert.AreEqual(MobAct.Goes, Mobs[id].Act);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void ABlowAcrossTheCamelRopeCutsItAndAButtonHitAlsoHurts(bool buttons)
        {
            Pc reed = Joined(1, 165, Armed()), friend = Joined(2, 169, Armed());
            var turns = new AttackTurns();
            int id = CamelAt();
            host.StepCamels(turns);
            CamelSteps(turns, 57);
            Move(friend, buttons ? 159 : 163);
            Assert.AreEqual(1, friend.Guest.CaughtBy(id));
            HitTarget where = Camel.Touches(id, Mobs[id], new Body(buttons ? 160 : 163, Ground + 1, 0.5f, 1), reed.Body).Value;
            Assert.AreEqual(buttons ? 1 : 2, where.Part);
            Hit(reed, Swing(reed), HitTarget.Mob(id, Camel.Rope));
            Fight(0.24, () => host.StepCamels(turns));
            Assert.AreEqual(MobAct.Tight, Mobs[id].Act, "they cannot cut their own rope");
            Hit(friend, Swing(friend), where);
            Fight(0.5, () => host.StepCamels(turns));
            Assert.AreEqual((MobAct.Rests, false, buttons ? 70 : 80, 100), (Mobs[id].Act, turns.Has(id), Mobs[id].Health, Life(1).Health));
            Assert.IsNull(reed.Guest.CaughtBy(id));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void CamelMissesAtNewCoverOrTheWarnedDistance(bool block)
        {
            Pc reed = Joined(1, 165);
            var turns = new AttackTurns();
            int id = CamelAt();
            host.StepCamels(turns);
            if (block)
                truth[new Spot(163, Ground + 1)] = new Block(BlockKind.Stone);
            else
                Move(reed, 166);
            CamelSteps(turns, 55);
            Assert.AreEqual((MobAct.Rests, false), (Mobs[id].Act, turns.Has(id)));
        }

        [Test]
        public void TheCamelLosesItsTurnEvenIfTheCaughtPlayerNeverAnswers()
        {
            Joined(1, 165);
            var turns = new AttackTurns();
            int id = CamelAt();
            host.StepCamels(turns);
            CamelSteps(turns, 55);
            double since = Mobs[id].Since;
            while (now + Tick < since + 1.2 - 0.0001)
                CamelSteps(turns, 1);
            Assert.AreEqual(MobAct.Tight, Mobs[id].Act);
            CamelSteps(turns, 1);
            Assert.AreEqual((MobAct.Rests, false), (Mobs[id].Act, turns.Has(id)));
        }
    }
}
