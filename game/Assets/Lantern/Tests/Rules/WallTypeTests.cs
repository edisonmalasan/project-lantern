using System;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>What each back wall is: docs/sandbox/ticket-back-walls.md, 1 (#89).</summary>
    public sealed class WallTypeTests
    {
        private static readonly WallKind[] Kinds = Enum.GetValues(typeof(WallKind)).Cast<WallKind>().ToArray();

        [Test]
        public void WhatEachBackWallIs()
        {
            Assert.AreEqual(string.Join("\n",
                    "0 None: natural, from None, gives None, daylight",
                    "1 Stone: natural, from None, gives None, dark",
                    "2 FrozenSoil: natural, from None, gives None, dark",
                    "3 Sandstone: natural, from None, gives None, dark",
                    "4 BuiltStone: built, from Stone, gives StoneWall, dark",
                    "5 BuiltTimber: built, from Timber, gives TimberWall, dark",
                    "6 BuiltBrick: built, from Brick, gives BrickWall, dark",
                    "7 BuiltGlass: built, from Glass, gives GlassWall, daylight"),
                string.Join("\n", Kinds.Select(WallType.Of).Select(type => $"{(int)type.Kind} {type.Kind}: {(type.IsBuilt ? "built" : "natural")}, "
                    + $"from {type.MadeFrom}, gives {type.Item}, {(type.LetsDaylightThrough ? "daylight" : "dark")}")));
        }

        [Test]
        public void TheItemThatAWallGivesPutsItUpAgainAndNoOtherDoes()
        {
            CollectionAssert.AreEqual(
                Kinds.Select(WallType.Of).Where(type => type.IsBuilt).Select(type => (type.Item, type.Kind)),
                Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Skip(1).Where(kind => Item.Of(kind).Wall != WallKind.None).Select(kind => (kind, Item.Of(kind).Wall)));
        }

        [Test]
        public void EveryWallComesOverTheConnectionAsItIsWithAndWithoutABlockBeforeIt()
        {
            World here = new World(32, 32), there = new World(32, 32);
            foreach (WallKind kind in Kinds)
            {
                here[new Spot((int)kind, 0)] = default(Block).Walled(kind);
                here[new Spot((int)kind, 1)] = default(Block).Walled(kind).Placed(BlockKind.Brick);
            }

            there.Unpack(here.Pack(new Chunk(0, 0)));

            foreach (WallKind kind in Kinds)
                for (int y = 0; y < 2; y++)
                    Assert.AreEqual(here[new Spot((int)kind, y)], there[new Spot((int)kind, y)], $"{kind}, {y}");
        }

        [Test]
        public void ANumberWithoutAWallIsUnknownEverywhere()
        {
            WallKind next = Kinds.Max() + 1;
            World here = new World(32, 32), there = new World(32, 32);
            here[new Spot(3, 3)] = default(Block).Walled(next);

            Assert.Throws<ArgumentOutOfRangeException>(() => WallType.Of(next));
            Assert.Throws<InvalidDataException>(() => there.Unpack(here.Pack(new Chunk(0, 0))));
        }
    }
}
