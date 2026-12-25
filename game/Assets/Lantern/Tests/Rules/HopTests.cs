using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// Hopping, for every Mob that does: docs/sandbox/meadow-mobs.md, "How it hops". The Gulp is two Blocks wide and the
    /// Lucky one one, so between them they stand for the others.
    /// </summary>
    public sealed class HopTests
    {
        private static readonly MobKind[] Hoppers = Enum.GetValues(typeof(MobKind)).Cast<MobKind>().Skip(1)
            .Where(kind => Mob.Of(kind).Moves == MobMoves.Hops).ToArray();

        private static readonly Mob Gulp = Mob.Of(MobKind.Gulp), Lucky = Mob.Of(MobKind.LuckyGulp);

        private static Body PlayerOn(int x, int y) => On(x, y).Body;

        private static void Fill(World world, int left, int right, int bottom, int top, BlockKind kind = BlockKind.Stone)
        {
            for (int x = left; x <= right; x++)
                for (int y = bottom; y <= top; y++)
                    world[new Spot(x, y)] = kind == BlockKind.None ? default : new Block(kind);
        }

        // Every place it lands on until it goes nowhere.
        private static List<Spot> Follow(World world, Mob mob, Spot from, Body player)
        {
            var path = new List<Spot> { from };
            for (int hop = 0; hop < 200; hop++)
            {
                Spot next = MobWalking.Way(world, mob, path[path.Count - 1], player).Next;
                if (next == path[path.Count - 1])
                    return path;
                path.Add(next);
            }
            Assert.Fail("It never stops: " + string.Join(" ", path.Take(20)));
            return path;
        }

        // ---- Where to

        [Test]
        public void OnlyWhatHopsHasTheNumbersOfAHop()
        {
            CollectionAssert.AreEqual(new[] { MobKind.Gulp, MobKind.LuckyGulp, MobKind.FrostGulp }, Hoppers);
            foreach (MobKind kind in Enum.GetValues(typeof(MobKind)).Cast<MobKind>().Skip(1))
            {
                Assert.AreEqual(Hoppers.Contains(kind), Mob.Of(kind).Hop != null, kind.ToString());
                if (Hoppers.Contains(kind))
                    Assert.LessOrEqual(Mob.Of(kind).Height, 1f, "Hop is only for bodies so high.");
            }
        }

        [Test]
        public void OnLevelGroundItGoesAsFarAsItHopsAndNoFurther()
        {
            World world = Hall();
            List<Spot> path = Follow(world, Gulp, new Spot(3, 1), PlayerOn(14, 1));
            CollectionAssert.AreEqual(new[] { 3, 5, 7, 9, 11, 13 }, path.Select(spot => spot.X), "Under them, two wide.");

            path = Follow(world, Lucky, new Spot(3, 1), PlayerOn(20, 1));
            CollectionAssert.AreEqual(new[] { 3, 7, 11, 15, 19 }, path.Select(spot => spot.X));
        }

        [Test]
        public void AGapOfTwoItHopsOverAndThreeStopIt([ValueSource(nameof(Hoppers))] MobKind kind)
        {
            Mob mob = Mob.Of(kind);
            foreach (int wide in new[] { 1, 2, 3, 4 })
            {
                World world = Hall(60, 40);
                Fill(world, 0, 59, 0, 25);
                Fill(world, 20, 19 + wide, 1, 25, BlockKind.None);
                foreach (bool right in new[] { true, false })
                {
                    MobWay way = MobWalking.Way(world, mob, new Spot(right ? 10 : 32, 26), PlayerOn(right ? 32 : 10, 26));
                    Assert.AreEqual(wide <= 2, way.Reaches, $"{wide} wide, {(right ? "to the right" : "to the left")}");
                }
            }
        }

        [Test]
        public void AStepOfTwoItHopsUpAndThreeStopIt([ValueSource(nameof(Hoppers))] MobKind kind)
        {
            foreach (int high in new[] { 1, 2, 3 })
            {
                World world = Hall();
                Fill(world, 20, 39, 1, high);
                Assert.AreEqual(high <= 2, MobWalking.Way(world, Mob.Of(kind), new Spot(10, 1), PlayerOn(28, high + 1)).Reaches, $"{high} high");
            }
        }

        [Test]
        public void ItGoesThroughATunnelTwoHigh([ValueSource(nameof(Hoppers))] MobKind kind)
        {
            World world = Hall();
            Fill(world, 10, 25, 3, 15);
            Mob mob = Mob.Of(kind);
            Assert.IsTrue(MobWalking.Way(world, mob, new Spot(5, 1), PlayerOn(30, 1)).Reaches);
            foreach ((Spot from, Spot to) in Pairs(Follow(world, mob, new Spot(5, 1), PlayerOn(30, 1))))
                IsFreeAllTheWay(world, mob, from, to);
        }

        [Test]
        public void ItHopsAwayFromThePlayers()
        {
            World world = Hall();
            Assert.AreEqual(new Spot(24, 1), MobWalking.Away(world, Lucky, new Spot(20, 1), new[] { PlayerOn(15, 1) }).Next);
            Assert.AreEqual(new Spot(18, 1), MobWalking.Away(world, Gulp, new Spot(20, 1), new[] { PlayerOn(25, 1) }).Next);
        }

        [Test]
        public void AndItAppearsOnGround([ValueSource(nameof(Hoppers))] MobKind kind)
        {
            World world = Hall(80, 16);
            var players = new[] { new PlayerThere(On(20, 1).Body, MobPlace.LitSurface) };
            bool May(Spot at) => MobSpawning.MayAppear(world, Mob.Of(kind), at, players, new Body[0], new Spot[0]);
            Assert.IsTrue(May(new Spot(40, 1)));
            Assert.IsFalse(May(new Spot(40, 5)), "Not in the air.");
        }

        // ---- One hop

        private static IEnumerable<(Spot, Spot)> Pairs(List<Spot> path) => path.Zip(path.Skip(1), (from, to) => (from, to));

        private static float Feet(Body body) => body.Y - body.Height / 2;

        private static bool IsInABlock(World world, Body body)
        {
            const float Hair = 0.001f;
            for (int x = (int)Math.Floor(body.X - body.Width / 2 + Hair); x < body.X + body.Width / 2 - Hair; x++)
                for (int y = (int)Math.Floor(Feet(body) + Hair); y < body.Y + body.Height / 2 - Hair; y++)
                    if (world[new Spot(x, y)] is { Kind: not BlockKind.None, Shape: not BlockShape.Platform })
                        return true;
            return false;
        }

        private static void IsFreeAllTheWay(World world, Mob mob, Spot from, Spot to)
        {
            var hop = new Hop(world, mob, from, to);
            Assert.Greater(hop.Seconds, 0);
            Body was = hop.At(0);
            for (int i = 0; i <= 200; i++)
            {
                Body body = hop.At(hop.Seconds * i / 200);
                Assert.IsFalse(IsInABlock(world, body), $"{mob.Name} from {from} to {to}, {i / 2.0} %: {body.X}, {body.Y}");
                Assert.Less(Math.Abs(body.X - was.X), 0.6f, "It does not jump from place to place.");
                was = body;
            }
        }

        private static void IsAt(Body wanted, Body body)
        {
            Assert.AreEqual(wanted.X, body.X, 0.001);
            Assert.AreEqual(wanted.Y, body.Y, 0.001);
            Assert.AreEqual((wanted.Width, wanted.Height), (body.Width, body.Height));
        }

        [Test]
        public void AHopOnLevelGroundTakesItsTimeAndRisesAsHighAsItSays([ValueSource(nameof(Hoppers))] MobKind kind)
        {
            World world = Hall();
            Mob mob = Mob.Of(kind);
            Spot from = new Spot(10, 1), to = new Spot(10 + mob.Hop.Far, 1);
            var hop = new Hop(world, mob, from, to);

            Assert.AreEqual((from, to), (hop.From, hop.To));
            Assert.AreEqual(mob.Hop.Air, hop.Seconds, 0.001);
            Assert.AreEqual(mob.Hop.High, hop.High, 0.001);
            IsAt(mob.BodyAt(from), hop.At(0));
            IsAt(mob.BodyAt(to), hop.At(hop.Seconds));
            Body top = hop.At(hop.Seconds / 2);
            Assert.AreEqual(1 + mob.Hop.High, Feet(top), 0.001);
            Assert.AreEqual((mob.BodyAt(from).X + mob.BodyAt(to).X) / 2, top.X, 0.001);
            Assert.AreEqual(mob.Speed, mob.Hop.Far / mob.Hop.Every, 0.001, "That is its speed.");
            IsAt(mob.BodyAt(from), hop.At(-1));
            IsAt(mob.BodyAt(to), hop.At(99));
        }

        [Test]
        public void AHopUpAStepGoesHigherAndNotThroughIt([ValueSource(nameof(Hoppers))] MobKind kind, [Values(1, 2)] int high)
        {
            World world = Hall();
            Fill(world, 20, 39, 1, high);
            Mob mob = Mob.Of(kind);
            Spot from = new Spot(20 - mob.Columns, 1), to = new Spot(21 - mob.Columns, 1 + high);
            var hop = new Hop(world, mob, from, to);
            Assert.AreEqual(Math.Max(mob.Hop.High, high + 0.5), hop.High, 0.001, "Half a Block over the step.");
            IsFreeAllTheWay(world, mob, from, to);
            IsAt(mob.BodyAt(to), hop.At(hop.Seconds));

            // And down again.
            IsFreeAllTheWay(world, mob, to, from);
            IsAt(mob.BodyAt(from), new Hop(world, mob, to, from).At(9));
        }

        [Test]
        public void UnderARoofItHopsLower()
        {
            World world = Hall();
            Fill(world, 10, 25, 3, 3);
            var hop = new Hop(world, Gulp, new Spot(14, 1), new Spot(16, 1));
            Assert.AreEqual(1, hop.High, 0.001);
            Assert.Less(hop.Seconds, Gulp.Hop.Air);
            Assert.AreEqual(1, new Hop(world, Lucky, new Spot(14, 1), new Spot(16, 1)).High, 0.001, "That one is small.");
            // Where only its landing is under it.
            hop = new Hop(world, Gulp, new Spot(8, 1), new Spot(10, 1));
            Assert.AreEqual(1, hop.High, 0.001);
        }

        [Test]
        public void ALongFallTakesLonger()
        {
            World world = Hall(40, 30);
            Fill(world, 0, 10, 1, 20);
            Mob mob = Gulp;
            var hop = new Hop(world, mob, new Spot(9, 21), new Spot(11, 1));
            Assert.Greater(hop.Seconds, 2 * mob.Hop.Air);
            IsFreeAllTheWay(world, mob, new Spot(9, 21), new Spot(11, 1));

            // Straight down, as when the ground under it was dug away: no hop up.
            var fall = new Hop(world, mob, new Spot(20, 11), new Spot(20, 1));
            Assert.AreEqual(0, fall.High, 0.001);
            Assert.AreEqual(Math.Sqrt(2 * 10 / (8 * 1.5 / 0.25)), fall.Seconds, 0.001, "As fast as in a hop.");
            Assert.AreEqual(mob.BodyAt(new Spot(20, 1)).X, fall.At(0.2).X, 0.001);
        }

        // Every way on many random pieces of ground: no hop ever leads through a Block.
        [Test]
        public void NoHopGoesThroughABlock([Range(1, 12)] int seed)
        {
            var random = new Random(seed);
            for (int round = 0; round < 20; round++)
            {
                World world = Hall(40, 24);
                int height = 4;
                for (int x = 0; x < 40; x++)
                {
                    height = Math.Max(0, Math.Min(12, height + random.Next(-2, 3)));
                    Fill(world, x, x, 0, height);
                    if (random.Next(5) == 0)
                        world[new Spot(x, height + random.Next(2, 6))] = new Block(BlockKind.Timber);
                    if (random.Next(8) == 0)
                        world[new Spot(x, height + 3)] = new Block(BlockKind.Timber, BlockShape.Platform);
                }
                foreach (Mob mob in new[] { Gulp, Lucky })
                {
                    Spot from = new Spot(random.Next(2, 36), 23);
                    while (from.Y > 0 && !MobWalking.CanStand(world, mob, from))
                        from = new Spot(from.X, from.Y - 1);
                    if (from.Y == 0)
                        continue;
                    foreach ((Spot was, Spot next) in Pairs(Follow(world, mob, from, PlayerOn(random.Next(1, 39), 14))))
                        IsFreeAllTheWay(world, mob, was, next);
                }
            }
        }

        // ---- One after the other

        [Test]
        public void ItLandsAndRestsAndIsReadyAgain()
        {
            World world = Hall();
            var hopping = new Hopping(Gulp, new Spot(10, 1));
            Assert.IsTrue(hopping.IsReady);
            IsAt(Gulp.BodyAt(new Spot(10, 1)), hopping.Body);
            Assert.IsFalse(hopping.Start(world, new Spot(10, 1)), "It is there already.");
            Assert.IsTrue(hopping.Start(world, new Spot(12, 1)));
            Assert.IsFalse(hopping.IsReady);
            Assert.IsFalse(hopping.Start(world, new Spot(14, 1)));
            Assert.AreEqual((new Spot(10, 1), new Spot(12, 1)), (hopping.Now.From, hopping.Now.To));

            Assert.AreEqual(HopStep.Nothing, hopping.Passes(world, 0.25));
            Assert.AreEqual(2.5f, Feet(hopping.Body), 0.001);
            Assert.AreEqual(new Spot(10, 1), hopping.At);
            Assert.AreEqual(HopStep.Landed, hopping.Passes(world, 0.3));
            Assert.AreEqual(new Spot(12, 1), hopping.At);
            Assert.IsNull(hopping.Now);
            IsAt(Gulp.BodyAt(new Spot(12, 1)), hopping.Body);
            Assert.IsFalse(hopping.IsReady, "0.05 of its 0.3 on the ground have passed.");
            Assert.AreEqual(HopStep.Nothing, hopping.Passes(world, 0.2));
            Assert.IsFalse(hopping.IsReady);
            hopping.Passes(world, 0.06);
            Assert.IsTrue(hopping.IsReady);
        }

        private static int HopsIn(double seconds, Mob mob, bool isHeld)
        {
            World world = Hall(200);
            var hopping = new Hopping(mob, new Spot(5, 1));
            int hops = 0;
            for (int i = 0; i < seconds * 100; i++)
            {
                if (hopping.IsReady)
                {
                    Assert.IsTrue(hopping.Start(world, new Spot(hopping.At.X + mob.Hop.Far, 1)));
                    hops++;
                }
                hopping.Passes(world, 0.01, isHeld);
            }
            return hops;
        }

        [Test]
        public void OnAThreadItGetsAboutHalfAsFast()
        {
            Assert.AreEqual(10, HopsIn(8, Gulp, false), 1);
            Assert.AreEqual(5, HopsIn(8, Gulp, true), 1);
            Assert.AreEqual(24, HopsIn(12, Lucky, false), 1);
            Assert.AreEqual(12, HopsIn(12, Lucky, true), 1);
        }

        [Test]
        public void ABlockPutInItsWayStopsItAndItFallsThere()
        {
            World world = Hall();
            var hopping = new Hopping(Gulp, new Spot(10, 1));
            hopping.Start(world, new Spot(12, 1));
            hopping.Passes(world, 0.05);
            Fill(world, 12, 12, 1, 6);
            HopStep step = HopStep.Nothing;
            for (int i = 0; i < 30 && step == HopStep.Nothing; i++)
                step = hopping.Passes(world, 0.02);
            Assert.AreEqual(HopStep.Stopped, step);
            Assert.IsNull(hopping.Now);
            Assert.AreEqual(10, hopping.At.X);
            Assert.Greater(hopping.At.Y, 1);
            Assert.IsFalse(IsInABlock(world, hopping.Body));
            Assert.IsTrue(hopping.IsReady, "It falls at once.");
            Assert.AreEqual(new Spot(10, 1), MobWalking.Way(world, Gulp, hopping.At, PlayerOn(5, 1)).Next);
        }

        [Test]
        public void WhereTheGroundIsGoneWhenItLandsItFallsAtOnce([Values] bool isHeld)
        {
            World world = Hall();
            Fill(world, 5, 20, 1, 4);
            var hopping = new Hopping(Gulp, new Spot(10, 5));
            hopping.Start(world, new Spot(12, 5));
            hopping.Passes(world, 0.25, isHeld);
            Fill(world, 12, 13, 1, 4, BlockKind.None);
            Assert.AreEqual(HopStep.Landed, hopping.Passes(world, 0.3, isHeld));
            Assert.AreEqual(new Spot(12, 5), hopping.At);
            Assert.IsTrue(hopping.IsReady, "It does not rest in the air.");
        }

        [Test]
        public void AlsoWhenTheBlockIsPutWhereItIs()
        {
            World world = Hall();
            var hopping = new Hopping(Gulp, new Spot(10, 1));
            hopping.Start(world, new Spot(12, 1));
            hopping.Passes(world, 0.3);
            Fill(world, 11, 12, 1, 6);
            Assert.AreEqual(HopStep.Stopped, hopping.Passes(world, 0.02));
            Assert.IsFalse(IsInABlock(world, hopping.Body));
        }

        [Test]
        public void AHitPushesItAsFarAsThereIsRoomAndEndsItsHop()
        {
            World world = Hall();
            var hopping = new Hopping(Gulp, new Spot(10, 1));
            hopping.Push(world, right: false, blocks: 1);
            Assert.AreEqual(new Spot(9, 1), hopping.At);
            Assert.IsFalse(hopping.IsReady, "It rests as after a hop.");

            hopping = new Hopping(Gulp, new Spot(10, 1));
            hopping.Start(world, new Spot(12, 1));
            hopping.Passes(world, 0.25);
            hopping.Push(world, right: true, blocks: 3);
            Assert.IsNull(hopping.Now);
            Assert.AreEqual(new Spot(14, 3), hopping.At, "From where it was in the air.");
            Assert.IsTrue(hopping.IsReady, "Over nothing it falls at once.");

            Fill(world, 13, 13, 1, 9);
            hopping = new Hopping(Gulp, new Spot(10, 1));
            hopping.Push(world, right: true, blocks: 3);
            Assert.AreEqual(new Spot(11, 1), hopping.At, "Two wide, and the wall is at 13.");
        }

        [Test]
        public void ItCanBePutSomewhere()
        {
            World world = Hall();
            var hopping = new Hopping(Lucky, new Spot(10, 1));
            hopping.Start(world, new Spot(14, 1));
            hopping.Passes(world, 0.1);
            hopping.Put(new Spot(20, 1));
            Assert.IsNull(hopping.Now);
            Assert.AreEqual(new Spot(20, 1), hopping.At);
            Assert.IsFalse(hopping.IsReady);
            hopping.Passes(world, 0.11);
            Assert.IsTrue(hopping.IsReady);
        }
    }
}
