using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    public sealed class MothLampTests
    {
        private static readonly Mob Moth = Mob.Of(MobKind.MothLamp);
        private static readonly Spot At = new Spot(10, 1);
        private static readonly Spot[] NoLamps = Array.Empty<Spot>();

        private static Spot Follow(World world, Spot from, float x, float y, float keepOff = 0)
        {
            for (int step = 0; step < 100; step++)
            {
                Spot next = MobFloating.Way(world, Moth, from, x, y, keepOff);
                if (next == from)
                    return from;
                Assert.IsTrue(MobFloating.HasRoom(world, Moth, next), $"It does not fit at {next}.");
                Assert.AreEqual(1, Math.Abs(next.X - from.X) + Math.Abs(next.Y - from.Y));
                from = next;
            }
            Assert.Fail("It never stops.");
            return from;
        }

        private static Lure? Brightest(World world, IReadOnlyList<SeenPlayer> players, IEnumerable<Spot> lamps,
            bool inTheDark = false) => MothLamp.Brightest(world, Moth.BodyAt(At), players, lamps, inTheDark);

        [Test]
        public void ItHangsAHandOverTheGroundAndFitsThroughATunnelTwoHigh()
        {
            Body body = Moth.BodyAt(At);
            Assert.AreEqual(1.1f, body.Y - body.Height / 2, 0.001f);

            World world = Draw(
                "#####",
                ".....",
                ".....",
                "#####");
            Assert.IsTrue(MobFloating.HasRoom(world, Moth, new Spot(2, 1)));
            world[new Spot(2, 2)] = new Block(BlockKind.Stone);
            Assert.IsFalse(MobFloating.HasRoom(world, Moth, new Spot(2, 1)));
        }

        [Test]
        public void ItFloatsOverGapsAndUpShafts()
        {
            World world = Draw(
                ".........",
                ".........",
                "....#....",
                "....#....",
                "....#....",
                "....#....",
                "###.#.###");

            Assert.AreEqual(new Spot(8, 1), Follow(world, new Spot(0, 1), 8.5f, 2));
        }

        [Test]
        public void ItStopsTwoBeforeALamp()
        {
            World world = Hall();
            Spot stops = Follow(world, At, 20.5f, 2, MothLamp.KeepsOffLamps);
            Body body = Moth.BodyAt(stops);

            Assert.That(Math.Abs(body.X - 20.5f), Is.InRange(1f, 2f));
            Assert.AreEqual(stops, MobFloating.Way(world, Moth, stops, 20.5f, 2, MothLamp.KeepsOffLamps));
        }

        [Test]
        public void TheBrightestThingIsAHealingPlayerThenALampThenWhoHasTheMostLight()
        {
            World world = Hall();
            var lamps = new[] { new Spot(25, 1), new Spot(28, 1) };
            var players = new List<SeenPlayer>
            {
                On(4, 1, id: 1, light: 80), On(15, 1, id: 2, light: 50), On(21, 1, id: 3, light: 5, healing: true)
            };

            Lure lure = Brightest(world, players, lamps).Value;
            Assert.AreEqual((3, false), (lure.Player, lure.IsLamp));
            Assert.AreEqual((21.5f, 2f), (lure.X, lure.Y));

            players[2] = On(23, 1, id: 3, light: 5, healing: true);
            lure = Brightest(world, players, lamps).Value;
            Assert.IsTrue(lure.IsLamp, "Healing 13 away does not draw it.");
            Assert.AreEqual((25.5f, 1.5f), (lure.X, lure.Y), "The nearest lamp.");

            Assert.AreEqual(1, Brightest(world, players, NoLamps).Value.Player, "The most Light.");
            Assert.AreEqual(1, Brightest(world, players, new[] { new Spot(31, 1) }).Value.Player,
                "A lamp further than 20 does not count.");

            players[0] = On(4, 1, id: 1, light: 50);
            Assert.AreEqual(2, Brightest(world, players, NoLamps).Value.Player, "Equal Light: the nearer one.");
            players[0] = On(8, 1, id: 1, light: 50);
            Assert.AreEqual(1, Brightest(world, players, NoLamps).Value.Player, "Whoever comes first in the list.");

            var healing = new[] { On(15, 1, id: 2, healing: true), On(21, 1, id: 3, healing: true) };
            Assert.AreEqual(2, Brightest(world, healing, NoLamps).Value.Player, "Of two who heal, the nearer.");
        }

        [Test]
        public void WhatItCannotSeeOrWhoHasFallenDoesNotCount()
        {
            World world = Hall();
            var players = new List<SeenPlayer> { On(2, 1, id: 1, light: 90), On(15, 1, id: 2, healing: true, fallen: true) };
            for (int y = 1; y < world.Height; y++)
                world[new Spot(18, y)] = new Block(BlockKind.Stone);

            Assert.AreEqual(1, Brightest(world, players, new[] { new Spot(20, 1) }).Value.Player, "The lamp is behind a wall.");
            Assert.IsNull(Brightest(world, new[] { On(25, 1, light: 90) }, NoLamps));
            Assert.IsNull(Brightest(world, new List<SeenPlayer>(), NoLamps));
        }

        [Test]
        public void InTheDarkItSeesAPlayerFurtherButNotALamp()
        {
            World world = Hall();
            var players = new[] { On(26, 1, light: 10) };

            Assert.IsNull(Brightest(world, players, NoLamps));
            Assert.IsNotNull(Brightest(world, players, NoLamps, inTheDark: true));
            Assert.IsNull(Brightest(world, new List<SeenPlayer>(), new[] { new Spot(32, 1) }, inTheDark: true));
        }

        [Test]
        public void ItPoursWhenAPlayerIsWithinNineAlongAFreeLine()
        {
            World world = Hall();
            Body body = Moth.BodyAt(At);

            Assert.IsTrue(MothLamp.MayPour(world, body, new[] { On(18, 1) }));
            Assert.IsFalse(MothLamp.MayPour(world, body, new[] { On(20, 1) }));
            Assert.IsFalse(MothLamp.MayPour(world, body, new[] { On(15, 1, fallen: true) }));
            for (int y = 1; y < world.Height; y++)
                world[new Spot(13, y)] = new Block(BlockKind.Stone);
            Assert.IsFalse(MothLamp.MayPour(world, body, new[] { On(15, 1) }));
        }

        [Test]
        public void FiveMothsFanOutSixtyDegreesWideAndGoNineFar()
        {
            World world = Hall(40, 20);
            var fan = new MothFan(10.5f, 8, 30, 8);
            Assert.AreEqual(5, fan.Count);

            fan.Passes(world, 1);
            for (int i = 0; i < fan.Count; i++)
            {
                double angle = (i - 2) * 15 * Math.PI / 180;
                Assert.IsTrue(fan.IsFlying(i));
                (float x, float y) = fan.At(i);
                Assert.AreEqual(10.5 + 6 * Math.Cos(angle), x, 0.01);
                Assert.AreEqual(8 + 6 * Math.Sin(angle), y, 0.01);
            }
            fan.Passes(world, 0.49);
            Assert.IsTrue(fan.IsFlying(2));
            fan.Passes(world, 0.02);
            Assert.IsTrue(Enumerable.Range(0, 5).All(i => !fan.IsFlying(i)));
            Assert.IsTrue(fan.IsOver);
        }

        [Test]
        public void AMothEndsAtASolidBlockAndFliesThroughAPlatform()
        {
            World world = Hall(40, 20);
            world[new Spot(13, 8)] = new Block(BlockKind.Timber, BlockShape.Platform);
            // Down through the board, which lies along the top of its Spot.
            var fan = new MothFan(13.5f, 11, 13.5f, 0);
            fan.Passes(world, 1);
            Assert.IsTrue(fan.IsFlying(2));
            Assert.AreEqual(5, fan.At(2).Y, 0.01);

            world[new Spot(13, 8)] = new Block(BlockKind.Stone);
            fan = new MothFan(10.5f, 8.5f, 30, 8.5f);
            fan.Passes(world, 1);
            Assert.IsFalse(fan.IsFlying(2), "Though one long step would carry it past.");
            Assert.IsTrue(fan.IsFlying(0));
        }

        [Test]
        public void OneFanHurtsAPlayerOnceAndThatMothIsGone()
        {
            var fan = new MothFan(10.5f, 8, 30, 8);
            var body = new Body(10.5f, 8, 1, 2);

            Assert.IsTrue(fan.Hurts(1, body));
            Assert.AreEqual(4, Enumerable.Range(0, 5).Count(fan.IsFlying));
            Assert.IsFalse(fan.Hurts(1, body), "The other moths pass through them.");
            Assert.AreEqual(4, Enumerable.Range(0, 5).Count(fan.IsFlying));
            Assert.IsTrue(fan.Hurts(2, body));
            Assert.IsFalse(fan.Hurts(3, new Body(20, 8, 1, 2)));
            Assert.IsFalse(fan.Hurts(4, new Body(10.5f, 9.25f, 1, 2)), "A moth is 0.4 across: a quarter short.");
            Assert.IsTrue(fan.Hurts(4, new Body(10.5f, 9.15f, 1, 2)));
        }

        [Test]
        public void ABlowClearsTheMothsItTouches()
        {
            World world = Hall(40, 20);
            var fan = new MothFan(10.5f, 8, 30, 8);
            fan.Passes(world, 1);

            Assert.AreEqual(1, fan.Clear(new Body(16.6f, 8, 1, 1)), "Only the middle one is there.");
            Assert.IsFalse(fan.IsFlying(2));
            Assert.AreEqual(4, fan.Clear(new Body(14, 8, 20, 20)));
            Assert.IsTrue(fan.IsOver);
            Assert.IsFalse(fan.Hurts(1, new Body(16.5f, 8, 4, 8)));
        }
    }
}
