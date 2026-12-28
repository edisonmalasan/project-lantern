using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>One part of a recipe, and how much of it a player can use: in their bag and in the chests near.</summary>
    public readonly struct CraftPart
    {
        public readonly ItemKind Kind;
        public readonly int Need, InBag, InChests;

        internal CraftPart(ItemKind kind, int need, int inBag, int inChests)
        {
            Kind = kind;
            Need = need;
            InBag = inBag;
            InChests = inChests;
        }
    }

    /// <summary>One line of the crafting page: a recipe, and how it stands for this player here.</summary>
    public sealed class CraftRow
    {
        public readonly Recipe Recipe;
        /// <summary>What Crafting.Check says: how often, what is missing, and which station is not near.</summary>
        public readonly CraftAnswer Answer;
        public readonly IReadOnlyList<CraftPart> Parts;
        /// <summary>How many of what it makes they have in the bag already. For an upgrade 0.</summary>
        public readonly int Have;

        internal CraftRow(Recipe recipe, CraftAnswer answer, IReadOnlyList<CraftPart> parts, int have)
        {
            Recipe = recipe;
            Answer = answer;
            Parts = parts;
            Have = have;
        }

        /// <summary>The tab it stands on, besides "All": the same pages as the bag's.</summary>
        public ItemGroup Tab => Recipe.UpgradesTo > 0 ? ItemGroup.Weapon : Item.Of(Recipe.Makes[0].Kind).Group;

        /// <summary>For "What can this become?" on a thing in the bag.</summary>
        public bool Uses(ItemKind thing) => Recipe.Needs.Any(need => need.Kind == thing);
    }

    /// <summary>
    /// The crafting page as plain data (docs/sandbox/screens-two.md, Crafting): a screen only draws it. It holds no
    /// words, only kinds and numbers.
    /// </summary>
    public sealed class CraftPage
    {
        /// <summary>The stations near this player: "At: Workbench".</summary>
        public readonly IReadOnlyList<ItemKind> Stations;
        /// <summary>From how many chests near things are taken.</summary>
        public readonly int Chests;
        public readonly IReadOnlyList<CraftRow> Rows;

        private CraftPage(IReadOnlyList<ItemKind> stations, int chests, IReadOnlyList<CraftRow> rows)
        {
            Stations = stations;
            Chests = chests;
            Rows = rows;
        }

        /// <summary>
        /// Every recipe of whose materials they have held one, but those of a Brewing Shelf, which has a page of its own. What can be made now stands first, then what only lacks
        /// something, then what needs a station that is not near.
        /// </summary>
        public static CraftPage Of(SavedCharacter character, IEnumerable<Chest> chests, IEnumerable<ItemKind> stations)
        {
            if (character == null)
                throw new ArgumentNullException(nameof(character));
            Chest[] near = Crafting.Usable(chests);
            ItemKind[] here = stations.ToArray();
            var held = new HashSet<ItemKind>(character.Known);

            CraftRow Row(Recipe recipe)
            {
                CraftPart Part(ItemCount need)
                {
                    (int inBag, int inChests) = Crafting.Have(character.Bag, near, need.Kind);
                    return new CraftPart(need.Kind, need.Count, inBag, inChests);
                }

                return new CraftRow(recipe, Crafting.Check(recipe.Number, character.Bag, near, here),
                    recipe.Needs.Select(Part).ToArray(), recipe.UpgradesTo > 0 ? 0 : character.Bag.CountOf(recipe.Makes[0].Kind));
            }

            // Rows of one rank stay in the order of the recipes.
            int Rank(CraftRow row) => row.Answer.Yes ? 0 : row.Answer.Station == ItemKind.None ? 1 : 2;
            return new CraftPage(here, near.Length,
                Recipe.All.Where(recipe => !recipe.IsBatch && recipe.Needs.Any(need => held.Contains(need.Kind))).Select(Row).OrderBy(Rank).ToArray());
        }
    }
}
