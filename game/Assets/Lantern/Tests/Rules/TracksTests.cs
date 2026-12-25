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
        public void EvenALuckyFirstDefeatGivesJustSixCoinsAndOneBone()
        {
            var loot = MobDrops.Roll((MobKind)41, Swallowed.Nothing, 0, new BadLuck(), new Rolls(n => 0), 0);
            Assert.AreEqual(6, loot.Coins);
            Assert.AreEqual(new Stack((ItemKind)127, 1), loot.Things.Single());
            Assert.AreEqual(("Thigh Bone", Rarity.Chiming), (Item.Of((ItemKind)128).Name, Item.Of((ItemKind)128).Rarity));
        }
    }
}
