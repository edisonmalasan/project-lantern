using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// Whether every World holds what two friends need who make everything (docs/sandbox/crafting-and-home.md, "Is there
    /// enough"). Counted is what lies in the World; how long the way to it is, only play can show.
    /// </summary>
    public sealed class EnoughTests
    {
        private const int Seeds = 100, Friends = 2;

        // Mobs bring these, as long as somebody plays. No World can run out of them.
        private static readonly ItemKind[] FromMobs = { ItemKind.Scrap, ItemKind.LeadPipe, ItemKind.ThreadWax, ItemKind.Felt, ItemKind.Button };

        private static Dictionary<ItemKind, int> Needed()
        {
            var kinds = Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Skip(1).ToDictionary(kind => Item.Of(kind).Name.ToLowerInvariant());
            return Sheets.Table(Sheets.Read("docs/sandbox/crafting-and-home.md"), "| Raw material")
                .Where(row => row[0] != "All").ToDictionary(row => kinds[row[0].ToLowerInvariant()], row => int.Parse(row[1]));
        }

        /// <summary>
        /// Pots broken with nobody near, so that one of the two gets something: the fewest. A heap and a bed give to both.
        /// </summary>
        private static Dictionary<ItemKind, int> In(MadeWorld made, int seed)
        {
            var stock = new Dictionary<ItemKind, int>();
            void Add(ItemKind kind, int many) => stock[kind] = stock.GetValueOrDefault(kind) + many;

            for (int x = 0; x < made.World.Width; x++)
                for (int y = 0; y < made.World.Height; y++)
                    if (made.World[new Spot(x, y)] is { Kind: BlockKind.Stone or BlockKind.Silt or BlockKind.BrassOre } block)
                        Add(Item.Dug(block).Kind, 1);
            var rolls = new Rolls(new Random(seed).Next);
            foreach (Find find in made.Plan.Finds)
                switch (find.Kind)
                {
                    case FindKind.Tree:
                        Add(ItemKind.Timber, find.Size);
                        break;
                    case FindKind.Lampcap:
                        Add(ItemKind.Lampcap, 1);
                        break;
                    case FindKind.FlatStone:
                        Add(ItemKind.FlatStone, 1);
                        break;
                    case FindKind.Bed:
                        Add(Finds.OldBed.Kind, Finds.OldBed.Count * Friends);
                        break;
                    case FindKind.Pot:
                        foreach (Stack stack in Finds.Pot(Finds.UnderStreets, 1, false, rolls, 0).Things)
                            Add(stack.Kind, stack.Count);
                        break;
                }
            return stock;
        }

        [Test]
        public void EachOfAHundredWorldsHasWhatTwoFriendsNeed()
        {
            Dictionary<ItemKind, int> needed = Needed();
            CollectionAssert.IsSubsetOf(FromMobs, needed.Keys, "The sheet needs all of these.");
            var fewest = needed.Keys.Except(FromMobs).ToDictionary(kind => kind, kind => int.MaxValue);
            for (int seed = 1; seed <= Seeds; seed++)
            {
                Dictionary<ItemKind, int> stock = In(WorldMaker.Make((ulong)seed, WorldRecipe.First), seed);
                foreach (ItemKind kind in fewest.Keys.ToArray())
                {
                    int there = stock.GetValueOrDefault(kind);
                    Assert.GreaterOrEqual(there, needed[kind], $"{kind} in the World of seed {seed}");
                    fewest[kind] = Math.Min(fewest[kind], there);
                }
            }
            TestContext.Progress.WriteLine($"ENOUGH: the fewest of {Seeds} Worlds, and what is needed: "
                + string.Join(", ", fewest.Select(one => $"{one.Key} {one.Value} of {needed[one.Key]}")));
        }

        [Test]
        public void WhatIsMissingIsSeen()
        {
            MadeWorld made = WorldMaker.Make(1, WorldRecipe.First);
            made.Plan.Finds.RemoveAll(find => find.Kind != FindKind.Tree);

            Dictionary<ItemKind, int> stock = In(made, 1);

            Assert.IsTrue(stock.ContainsKey(ItemKind.Timber) && stock.ContainsKey(ItemKind.BrassOre));
            foreach (ItemKind kind in new[] { ItemKind.LampOil, ItemKind.BedSpring, ItemKind.Lampcap, ItemKind.FlatStone })
                Assert.IsFalse(stock.ContainsKey(kind), kind.ToString());
        }
    }
}
