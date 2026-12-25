using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class KindShadeTests
    {
        [Test]
        public void TheBirdHasTheNumbersOfTheDunesSheet()
        {
            string[] row = Sheets.Table(Sheets.Read("docs/sandbox/first-lands-mobs.md"), "## The numbers")
                .Single(line => line[1] == "Kind Shade");
            Mob mob = Mob.Of((MobKind)40);
            CollectionAssert.AreEqual(row, new[] { $"{(int)mob.Kind}", mob.Name, "day", "walk, fly",
                $"{mob.Health} ({mob.Hits})", $"heavy {mob.Hit}",
                FormattableString.Invariant($"{mob.Width} × {mob.Height}"), $"{mob.Speed}; flying 7",
                FormattableString.Invariant($"{mob.Warning}"), FormattableString.Invariant($"{mob.Rest:0.0}, head down"),
                $"who is hurt, {mob.Sight}", "Beak straight down, 1 wide" });
            Assert.AreEqual((2, true, 1), (mob.Stage, mob.Walks, mob.MostNearOne));
        }
    }
}
