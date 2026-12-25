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
            Assert.AreEqual(3, Draw(99).Things.Count);
            Assert.AreEqual(2, Draw(100).Things.Count);
            Assert.IsEmpty(Draw(0, true).Things);
        }
    }
}
