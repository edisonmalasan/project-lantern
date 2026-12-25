using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class LooseEndTests
    {
        private static Mob Walker => Mob.Of((MobKind)43);

        [Test]
        public void ItsArmAndItsRestAreThoseOfTheDunesSheet()
        {
            string[] row = Sheets.Table(Sheets.Read("docs/sandbox/first-lands-mobs.md"), "## The numbers")
                .Single(line => line[1] == "Loose End");
            Mob mob = Walker;
            CollectionAssert.AreEqual(row, new[] { $"{(int)mob.Kind}", mob.Name, "below", "walk",
                $"{mob.Health} ({mob.Hits})", $"{mob.Hit}", FormattableString.Invariant($"{mob.Width} × {mob.Height}"),
                $"{mob.Speed}", FormattableString.Invariant($"{mob.Warning}"), FormattableString.Invariant($"{mob.Rest}"),
                $"{mob.Sight}", FormattableString.Invariant($"Arm {mob.Attack.Far} far, 1 high, in {mob.Attack.LastsFor} s") });
            Assert.AreEqual((2, MobMoves.Walks, 20f), (mob.Stage, mob.Moves, mob.Attack.Speed));
            Assert.AreSame(mob, mob.At(21));
            Assert.AreSame(mob.Attack, mob.At(20).Attack);
            Assert.AreEqual(2f, mob.At(20).Rest);
            Assert.AreSame(mob.At(20), mob.At(1));
        }
    }
}
