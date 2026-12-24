using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// What each Block is, asked through the rules that players meet and not in the table itself: a change in the table
    /// that a player could notice shows up here.
    /// </summary>
    public sealed class BlockTypeTests
    {
        // Seconds are for the weakest pick that opens it, in natural ground and where a player put it.
        private static readonly string[] Expected =
        {
            "None: Air, never dug, never dug placed, gives nothing, as a platform nothing, no thread, not built with, open to light, not natural, .",
            "Frame: Shell, never dug, never dug placed, gives nothing, as a platform nothing, thread, not built with, dark, not natural, E",
            "Stone: Firm, pick 1 in 0.67, pick 1 in 0.67 placed, gives Stone, as a platform nothing, thread, built with, dark, natural, #",
            "Rubble: Loose, pick 1 in 0.33, pick 1 in 0.33 placed, gives Rubble, as a platform nothing, no thread, built with, dark, natural, r",
            "Silt: Loose, pick 1 in 0.33, pick 1 in 0.33 placed, gives Silt, as a platform nothing, no thread, built with, dark, natural, s",
            "Timber: Firm, pick 1 in 0.67, pick 1 in 0.67 placed, gives Timber, as a platform Platform, thread, built with also as a platform, dark, not natural, t",
            "BrassOre: Firm, pick 1 in 0.67, pick 1 in 0.67 placed, gives BrassOre, as a platform nothing, thread, built with, dark, natural, v",
            "HardStone: Firm, pick 3 in 0.75, pick 1 in 1.00 placed, gives HardStone, as a platform nothing, thread, built with, dark, natural, h",
            "ColdIronOre: Firm, pick 3 in 0.75, pick 1 in 1.00 placed, gives ColdIronOre, as a platform nothing, thread, built with, dark, natural, i",
            "HouseTimber: Firm, pick 1 in 0.67, pick 1 in 0.67 placed, gives Timber, as a platform Platform, thread, not built with, dark, not natural, w",
            "Brick: Firm, pick 1 in 0.67, pick 1 in 0.67 placed, gives Brick, as a platform nothing, thread, built with, dark, not natural",
            "Glass: Firm, pick 1 in 0.67, pick 1 in 0.67 placed, gives Glass, as a platform nothing, thread, built with, open to light, not natural"
        };

        [Test]
        public void WhatEachBlockIsToThePlayers()
        {
            string[] now = Enum.GetValues(typeof(BlockKind)).Cast<BlockKind>().Select(Told).ToArray();

            Assert.AreEqual(string.Join("\n", Expected), string.Join("\n", now));
        }

        private static string Told(BlockKind kind)
        {
            string letter = LetterOf(kind);
            bool isBuiltWith = MayPlace(kind, BlockShape.Full), isPlatform = MayPlace(kind, BlockShape.Platform);
            return $"{kind}: {Digging.GroundOf(kind)}, {Dug(new Block(kind))}, {Dug(default(Block).Placed(kind))} placed, "
                + $"gives {Given(kind, BlockShape.Full)}, as a platform {Given(kind, BlockShape.Platform)}, "
                + (new Block(kind).HoldsThread ? "thread, " : "no thread, ")
                + (isBuiltWith ? "built with" : "not built with") + (isPlatform ? " also as a platform, " : ", ")
                + (LetsLightThrough(kind) ? "open to light, " : "dark, ")
                + (Slopes.IsNatural(kind) ? "natural" : "not natural")
                + (letter == null ? "" : ", " + letter);
        }

        private static string Dug(Block block)
        {
            for (int pick = 1; pick <= 10; pick++)
                if (Digging.SecondsFor(block, pick) is float seconds)
                    return FormattableString.Invariant($"pick {pick} in {seconds:0.00}");
            return "never dug";
        }

        private static string Given(BlockKind kind, BlockShape shape)
        {
            Stack given = Item.Dug(new Block(kind, shape));
            return given.IsNothing ? "nothing" : given.Kind.ToString();
        }

        private static bool MayPlace(BlockKind kind, BlockShape shape)
        {
            var world = new World(20, 20);
            world[new Spot(10, 9)] = new Block(BlockKind.Stone);
            return Placing.MayPlace(world, new Spot(10, 10), kind, shape, new Body(8.5f, 10.4f, 0.8f, 0.8f), new List<Body>()) == Refusal.None;
        }

        // A lamp in a tunnel one Block high, and behind the Block it is as bright as with nothing in the way, or not.
        private static bool LetsLightThrough(BlockKind kind)
        {
            int Behind(BlockKind between)
            {
                var world = new World(60, 20);
                for (int x = 0; x < 60; x++)
                    for (int y = 0; y < 20; y++)
                        world[new Spot(x, y)] = new Block(y == 10 ? BlockKind.None : BlockKind.Stone, wall: WallKind.Stone);
                world[new Spot(28, 10)] = new Block(between, wall: WallKind.Stone);
                var light = new Light(world);
                light.Update(new Spot(0, 0), 60, 20, new[] { LightSource.Lamp(new Spot(20, 10)) }, 0);
                return light[new Spot(29, 10)];
            }
            return Behind(kind) == Behind(BlockKind.None);
        }

        // In the drawing of a World. The World maker sets no Brick and no Glass yet.
        private static string LetterOf(BlockKind kind)
        {
            var world = new World(20, 20);
            world[new Spot(0, 19)] = new Block(kind);
            string letter = WorldText.Draw(world, new WorldPlan()).Substring(0, 1);
            return letter == "?" ? null : letter;
        }
    }
}
