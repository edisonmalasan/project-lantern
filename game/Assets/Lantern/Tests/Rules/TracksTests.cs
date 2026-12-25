using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class TracksTests
    {
        [Test]
        public void EachOfTheThreeHasTheNumbersOfTheDunesSheet()
        {
            string[] row = Sheets.Table(Sheets.Read("docs/sandbox/first-lands-mobs.md"), "## The numbers")
                .Single(line => line[1] == "Nobody's Tracks");
            Mob mob = Mob.Of((MobKind)41);
            LeapShape leap = (LeapShape)mob.Attack;
            CollectionAssert.AreEqual(row, new[] { $"{(int)mob.Kind}", mob.Name, "night, sandstorm", "walk, leap",
                $"{mob.Health} ({mob.Hits}) each, three of them", $"{mob.Hit}",
                FormattableString.Invariant($"{mob.Width} × {mob.Height}"), $"{mob.Speed}",
                FormattableString.Invariant($"{mob.Warning}"), FormattableString.Invariant($"{mob.Rest:0.0}"),
                $"{mob.Sight}", FormattableString.Invariant($"Leaps {leap.Far} far, {leap.High} high, at {leap.Speed}") });
            Assert.AreEqual((2, MobMoves.Walks), (mob.Stage, mob.Moves));
        }

        [Test]
        public void ShortTracksLeapsLastAFifthAndCanHitOnceOnEitherHalf()
        {
            var world = new World(16, 12);
            var strike = new MobState(MobKind.NobodysTracks, 6, 4.5f, true).Doing(MobAct.Strikes, 1, 8, 4.5f);
            var leap = new TrackLeap(strike.At(7, 6.5f, true));
            Assert.AreEqual(0.2, leap.Seconds);
            Assert.AreEqual((7f, 6.5f), (leap.At(0.1).X, leap.At(0.1).Y));
            Assert.IsFalse(leap.TryHit(world, 1, leap.At(0), -0.01));
            Assert.IsFalse(leap.TryHit(world, 1, new Body(4, 4, 1, 1), 0.05));
            Assert.IsTrue(leap.TryHit(world, 1, leap.At(0.05), 0.05));
            Assert.IsFalse(leap.TryHit(world, 1, leap.At(0.16), 0.16));
            Assert.IsTrue(leap.TryHit(world, 2, leap.At(0.16), 0.16));
            Assert.IsFalse(leap.TryHit(world, 3, leap.At(0.2), 0.21));
            world[new Spot(7, 6)] = new Block(BlockKind.Stone);
            Assert.IsFalse(leap.TryHit(world, 4, new Body(7.5f, 6.5f, 1, 1), 0.1));
        }

        [Test]
        public void AWallAcrossTheArcStopsTracksHittingBeyondItEvenBeforeTheNextMessage()
        {
            var world = new World(16, 12);
            var strike = new MobState(MobKind.NobodysTracks, 5, 4.5f, true).Doing(MobAct.Strikes, 1, 10, 4.5f);
            var leap = new TrackLeap(strike);
            world[new Spot(7, 6)] = new Block(BlockKind.Stone);
            Assert.IsFalse(leap.TryHit(world, 1, leap.At(0.35), 0.35));
        }

        [Test]
        public void EvenALuckyFirstDefeatGivesJustSixCoinsAndOneBone()
        {
            var loot = MobDrops.Roll((MobKind)41, Swallowed.Nothing, 0, new BadLuck(), new Rolls(n => 0), 0);
            Assert.AreEqual(6, loot.Coins);
            Assert.AreEqual(new Stack((ItemKind)127, 1), loot.Things.Single());
            Assert.AreEqual(("Thigh Bone", Rarity.Chiming), (Item.Of((ItemKind)128).Name, Item.Of((ItemKind)128).Rarity));
        }
    }
}
