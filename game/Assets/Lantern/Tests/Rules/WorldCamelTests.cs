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
    }
}
