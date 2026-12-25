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
    }
}
