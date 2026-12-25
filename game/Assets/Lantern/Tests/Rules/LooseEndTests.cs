using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class LooseEndTests
    {
        private static Mob Walker => Mob.Of(MobKind.LooseEnd);

        [Test]
        public void ItsArmAndItsRestAreThoseOfTheDunesSheet()
        {
            string[] row = Sheets.Table(Sheets.Read("docs/sandbox/first-lands-mobs.md"), "## The numbers")
                .Single(line => line[1] == "Loose End");
            Mob mob = Walker;
            CollectionAssert.AreEqual(row, new[] { $"{(int)mob.Kind}", mob.Name, "below", "walk",
                $"{mob.Health} ({mob.Hits})", $"{mob.Hit}", FormattableString.Invariant($"{mob.Width} × {mob.Height}"),
                $"{mob.Speed}", FormattableString.Invariant($"{mob.Warning}"), FormattableString.Invariant($"{mob.Rest}"),
                $"{mob.Sight}", FormattableString.Invariant($"Arm {mob.Attack.Far} far, {((ArmShape)mob.Attack).High} high, in {mob.Attack.LastsFor} s") });
            Assert.AreEqual((2, MobMoves.Walks, 20f), (mob.Stage, mob.Moves, mob.Attack.Speed));
            Assert.AreSame(mob, mob.At(21));
            Assert.AreSame(mob.Attack, mob.At(20).Attack);
            Assert.AreEqual(2f, mob.At(20).Rest);
            Assert.AreSame(mob.At(20), mob.At(1));
        }

        [Test]
        public void BandageAndListAndOnePotInThree()
        {
            var lines = MobDrops.LinesOf(Walker.Kind);
            Assert.AreEqual(6, Walker.Coins);
            Assert.AreEqual((ItemKind.Bandage, 1, 3), (lines[1].Item, lines[1].Least, lines[1].Most));
            Assert.AreEqual((ItemKind.ShoppingList, 1, 10), (lines[2].Item, lines[2].Odds.A, lines[2].Odds.B));
            Assert.AreEqual(Rarity.Ticking, Item.Of(ItemKind.ShoppingList).Rarity);
            Loot Draw(int roll, bool coinsOnly = false) => MobDrops.Roll(Walker.Kind, Swallowed.Nothing, 0,
                new BadLuck(), new Rolls(n => n == 300 ? roll : 0), 0, coinsOnly);
            Assert.AreEqual((3, 7), (Draw(99).Things.Count, Draw(99).Coins));
            Assert.AreEqual((2, 6), (Draw(100).Things.Count, Draw(100).Coins));
            Assert.IsEmpty(Draw(0, true).Things);
        }

        private static Arm Unwind(World world, WorldObjects objects, float x, float y = 5.5f) =>
            new Arm((ArmShape)Walker.Attack, world, objects, new Body(8.5f, 5.5f, 1, 1.9f), new Body(x, y, 1, 1));

        [TestCase(1)]
        [TestCase(-1)]
        public void ItUnwindsOnlyOnTheWarnedSideAndHitsEachPlayerOnce(int way)
        {
            var world = new World(20, 12);
            var objects = new WorldObjects(world);
            Arm arm = Unwind(world, objects, 8.5f + way);
            Body At(float x, float y = 5.5f) => new Body(8.5f + way * x, y, 0.5f, 0.5f);
            Assert.AreEqual(4, arm.Warned);
            Assert.IsFalse(arm.TryHit(1, At(3), 0.1));
            Assert.IsFalse(arm.TryHit(1, At(-1), 0.2));
            Assert.IsFalse(arm.TryHit(1, At(4.75f), 0.2));
            Assert.IsFalse(arm.TryHit(1, At(2, 6.25f), 0.2));
            Assert.IsTrue(arm.TryHit(1, At(4.7f), 0.2));
            Assert.IsFalse(arm.TryHit(1, At(2), 0.2));
            Assert.IsTrue(arm.TryHit(2, At(2), 0.2));
            Assert.IsFalse(arm.TryHit(3, At(2), 0.21));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void ABlockCanOnlyShortenWhatWasWarned(int way)
        {
            var world = new World(20, 12);
            var objects = new WorldObjects(world);
            Spot At(int steps) => new Spot(8 + steps * way, 5);
            world[At(3)] = new Block(BlockKind.Stone);
            Arm arm = Unwind(world, objects, 8.5f + way);
            Assert.AreEqual(2, arm.Warned);
            world[At(3)] = default;
            Assert.AreEqual(2, arm.Reach(0.2));
            world[At(2)] = new Block(BlockKind.Stone, BlockShape.Platform);
            Assert.AreEqual(2, arm.Reach(0.2));
            world[At(2)] = new Block(BlockKind.Stone);
            Assert.AreEqual(1, arm.Reach(0.2));
            world[At(2)] = default;
            objects.Put(new WorldObject(ObjectKind.Door, At(1)));
            Assert.AreEqual(0, arm.Reach(0.2));
            Assert.IsFalse(arm.TryHit(1, new Body(8.5f + way * 0.5f, 5.5f, 1, 1), 0.2));
        }

        [Test]
        public void TheArmAimsAtThePlayerButStaysWithinTheHeightOfItsBody()
        {
            var world = new World(20, 12);
            var objects = new WorldObjects(world);
            Assert.AreEqual(5.95f, Unwind(world, objects, 10, 9).Height, 0.001);
            Assert.AreEqual(5.05f, Unwind(world, objects, 10, 1).Height, 0.001);
            Assert.AreEqual(5.7f, Unwind(world, objects, 10, 5.7f).Height);
            world[new Spot(10, 6)] = new Block(BlockKind.Stone);
            Assert.AreEqual(1, Unwind(world, objects, 10, 9).Warned);
        }

        [TestCase(true, 6.5f)]
        [TestCase(false, 10.5f)]
        public void TheTipIsBehindItsBack(bool right, float expected)
        {
            var world = new World(20, 12);
            var it = new MobState(MobKind.LooseEnd, 8.5f, 5.95f, right);
            Body tip = LooseEnd.Tip(world, it).Value;
            Assert.AreEqual(expected, tip.X);
            Assert.AreEqual(5.5f, tip.Y, 0.001);
            Assert.IsNull(LooseEnd.Tip(world, it.Doing(MobAct.WoundPot, 1)));
            world[new Spot(right ? 7 : 9, 5)] = new Block(BlockKind.Stone);
            Assert.IsNull(LooseEnd.Tip(world, it));
        }

        [TestCase(false, 0, 0.5)]
        [TestCase(false, 1, 1.5)]
        [TestCase(true, 0, 1.0)]
        public void AHeightOfTwoAboveTheLandingIsEnoughForAHop(bool gulp, int rise, double high)
        {
            var world = new World(20, 12);
            for (int x = 0; x < world.Width; x++)
            {
                world[new Spot(x, 5)] = world[new Spot(x, 8 + rise)] = new Block(BlockKind.Stone);
                if (rise == 1 && x >= 5)
                    world[new Spot(x, 6)] = new Block(BlockKind.Stone);
            }
            Mob mob = gulp ? Mob.Of(MobKind.Gulp) : Mob.WoundPot;
            var from = new Spot(4, 6);
            var target = new Body(10.5f, 6.5f + rise, 1, 1);
            MobWay way = MobWalking.Way(world, mob, from, target);
            Assert.AreEqual(new Spot(6, 6 + rise), way.Next);
            var hops = new Hopping(mob, from);
            Assert.IsTrue(hops.Start(world, way.Next));
            double peak = hops.Now.High;
            Assert.AreEqual(HopStep.Landed, hops.Passes(world, 1));
            Assert.AreEqual(way.Next, hops.At);
            Assert.AreEqual(high, peak);
        }

        [Test]
        public void ThePotCannotHopOntoATwoBlockStep()
        {
            var world = new World(20, 12);
            for (int x = 0; x < world.Width; x++)
            {
                world[new Spot(x, 5)] = new Block(BlockKind.Stone);
                if (x >= 6)
                    world[new Spot(x, 6)] = world[new Spot(x, 7)] = new Block(BlockKind.Stone);
            }
            MobWay way = MobWalking.Way(world, Mob.WoundPot, new Spot(4, 6), new Body(10.5f, 8.5f, 1, 1));
            Assert.IsFalse(way.Reaches);
            Assert.AreEqual(new Spot(5, 6), way.Next);
        }

        [Test]
        public void AShortHopClearsTwoMissingBlocksButNotThree()
        {
            var world = new World(20, 12);
            for (int x = 0; x < world.Width; x++)
                world[new Spot(x, 6)] = new Block(BlockKind.Stone);
            Spot from = new Spot(4, 7);
            MobWay Way() => MobWalking.Way(world, Mob.WoundPot, from, new Body(12.5f, 7.5f, 1, 1));
            Assert.AreEqual(new Spot(6, 7), Way().Next);
            world[new Spot(5, 6)] = world[new Spot(6, 6)] = default;
            Assert.IsTrue(Way().Reaches);
            Assert.AreEqual(new Spot(7, 7), Way().Next);
            world[new Spot(7, 6)] = default;
            Assert.IsFalse(Way().Reaches);
        }
    }
}
