using System;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>An attack is a shape with numbers, named in the Mob's line of the table.</summary>
    public sealed class AttackShapeTests
    {
        [Test]
        public void TheLinesOfTheTableNameTheirShapes()
        {
            var burst = (BurstShape)Mob.Of(MobKind.SiltDiver).Attack;
            Assert.AreEqual((2, 4f, 0.3f), (burst.Wide, burst.Far, burst.LastsFor));
            var fan = (FanShape)Mob.Of(MobKind.MothLamp).Attack;
            Assert.AreEqual((5, 60f, 6f, 9f, 0.4f), (fan.Shots, fan.Degrees, fan.Speed, fan.Far, fan.Across));
            var rush = (RushShape)Mob.Of(MobKind.Trundler).Attack;
            Assert.AreEqual((8f, 12f), (rush.Far, rush.Speed));
            foreach (MobKind notBuilt in new[] { MobKind.WickSnipper, MobKind.Downpipe, MobKind.ButtonThief })
                Assert.IsNull(Mob.Of(notBuilt).Attack, notBuilt.ToString());
        }

        private static bool Covers(Burst burst, float x, float y) => burst.Covers(new Body(x, y, 0.2f, 0.2f));

        [Test]
        public void ABurstOfOtherNumbers()
        {
            var burst = new Burst(Hall(40, 20), new Spot(10, 1), new BurstShape(wide: 3, high: 2, lasts: 0.5f));
            Assert.IsTrue(Covers(burst, 12.5f, 3.5f));
            Assert.IsFalse(Covers(burst, 13.5f, 2.5f), "Three wide.");
            Assert.IsFalse(Covers(burst, 12.5f, 4.5f), "Two high.");
            burst.Passes(0.4);
            Assert.IsFalse(burst.IsOver);
            burst.Passes(0.2);
            Assert.IsTrue(burst.IsOver);
        }

        [Test]
        public void AFanOfOtherNumbers()
        {
            World world = Hall(40, 20);
            var shape = new FanShape(shots: 3, degrees: 90, speed: 10, far: 4, across: 1);
            var fan = new MothFan(10, 8, 30, 8, shape);
            Assert.AreEqual(3, fan.Count);
            Assert.IsTrue(fan.Hurts(1, new Body(10.9f, 8, 1, 2)), "Each is 1 across.");

            fan = new MothFan(10, 8, 30, 8, shape);
            fan.Passes(world, 0.2);
            for (int i = 0; i < 3; i++)
            {
                double angle = (i - 1) * 45 * Math.PI / 180;
                Assert.AreEqual(10 + 2 * Math.Cos(angle), fan.At(i).X, 0.01);
                Assert.AreEqual(8 + 2 * Math.Sin(angle), fan.At(i).Y, 0.01);
            }
            fan.Passes(world, 0.19);
            Assert.IsTrue(fan.IsFlying(1));
            fan.Passes(world, 0.02);
            Assert.IsTrue(fan.IsOver);
        }

        [Test]
        public void OneShotGoesStraight()
        {
            var fan = new MothFan(10, 8, 30, 8, new FanShape(shots: 1, degrees: 0, speed: 10, far: 4, across: 1));
            fan.Passes(Hall(40, 20), 0.2);
            Assert.AreEqual(12, fan.At(0).X, 0.01);
            Assert.AreEqual(8, fan.At(0).Y, 0.01);
            fan.Passes(Hall(40, 20), 1);
            Assert.AreEqual(14, fan.At(0).X, 0.01, "It ends after its way, not after the whole step.");
        }

        [Test]
        public void ShapesRefuseWhatNoMobCouldDo()
        {
            foreach (TestDelegate nonsense in new TestDelegate[]
            {
                () => new BurstShape(wide: 0, high: 4, lasts: 0.3f),
                () => new LeapShape(far: 0, high: 3, takes: 0.7f),
                () => new LeapShape(far: 3, high: 0, takes: 0.7f),
                () => new LeapShape(far: 3, high: 3, takes: 0),
                () => new BurstShape(wide: 2, high: 0, lasts: 0.3f),
                () => new BurstShape(wide: 2, high: 4, lasts: 0),
                () => new FanShape(shots: 0, degrees: 60, speed: 6, far: 9, across: 0.4f),
                () => new FanShape(shots: 5, degrees: -1, speed: 6, far: 9, across: 0.4f),
                () => new FanShape(shots: 5, degrees: 60, speed: 0, far: 9, across: 0.4f),
                () => new FanShape(shots: 5, degrees: 60, speed: 6, far: 0, across: 0.4f),
                () => new FanShape(shots: 5, degrees: 60, speed: 6, far: 9, across: 0),
                () => new RushShape(far: 0, speed: 12),
                () => new RushShape(far: 8, speed: 0),
                () => new RushShape(far: float.NaN, speed: 12)
            })
                Assert.Throws<ArgumentOutOfRangeException>(nonsense);
            Assert.Throws<ArgumentNullException>(() => new Burst(Hall(40, 20), new Spot(10, 1), null));
            Assert.Throws<ArgumentNullException>(() => new MothFan(10, 8, 30, 8, null));
        }

        private static MobAttack Rushing()
        {
            var attack = MobAttack.Of(Mob.Of(MobKind.Trundler));
            attack.Start();
            Assert.IsTrue(attack.Passes(0.7));
            return attack;
        }

        [Test]
        public void ARushLastsUntilTheHostSaysThatItIsOver()
        {
            MobAttack attack = Rushing();
            attack.Passes(100);
            Assert.AreEqual(AttackPhase.Danger, attack.Phase);

            attack.Over(2.4);
            Assert.AreEqual(AttackPhase.Rest, attack.Phase);
            attack.Passes(2.3);
            Assert.AreEqual(AttackPhase.Rest, attack.Phase);
            attack.Passes(0.2);
            Assert.AreEqual(AttackPhase.Ready, attack.Phase);

            attack.Start();
            attack.Passes(500);
            Assert.AreEqual(AttackPhase.Danger, attack.Phase, "The next one runs as long as it runs, too.");
        }

        [Test]
        public void OnlyADangerCanBeOver()
        {
            var attack = MobAttack.Of(Mob.Of(MobKind.Trundler));
            attack.Start();
            attack.Over(9);
            Assert.AreEqual(AttackPhase.Warning, attack.Phase);
            attack.Passes(0.7);
            Assert.AreEqual(AttackPhase.Danger, attack.Phase, "The danger is still to come.");

            attack = Rushing();
            attack.Over(1);
            attack.Passes(0.5);
            attack.Over(9);
            attack.Passes(0.6);
            Assert.AreEqual(AttackPhase.Ready, attack.Phase, "A rest does not begin again.");

            attack = Rushing();
            attack.Over(0);
            Assert.AreEqual(AttackPhase.Ready, attack.Phase, "No rest: ready at once.");
        }
    }
}
