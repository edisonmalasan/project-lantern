using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// The card of "What is this for?" as plain data: docs/sandbox/ticket-ask-crumb.md, sections 2 to 4 (#100, slice 3). A
    /// screen only draws it. It holds no words, only kinds and numbers. What this character does not know is never named,
    /// only counted. It is of one moment: make it anew when the bag, a chest near, Known or Met has changed.
    /// </summary>
    public sealed class WhatFor
    {
        /// <summary>Stands in Makes for "a stronger weapon" (for.stronger).</summary>
        public const ItemKind Stronger = ItemKind.None;

        public readonly Thing About;

        /// <summary>Of its kind, favourites too. What is worn is not counted.</summary>
        public readonly int InBag, InChests;
        /// <summary>Whether a chest is near that counts. If not, only Have is shown.</summary>
        public readonly bool HasChests;
        public int Have => InBag + InChests;

        /// <summary>"You make from it", in the order of Recipe.All, each thing once. Stronger stands for the recipe that
        /// makes a weapon stronger.</summary>
        public readonly IReadOnlyList<ItemKind> Makes;
        /// <summary>"You can swap it for": higher stage first, then by number. What they do not know is not even counted.</summary>
        public readonly IReadOnlyList<ItemKind> Swaps;
        /// <summary>"Somebody wants it": the coins that Crumb pays for exactly this one. 0: nobody.</summary>
        public readonly int CrumbPays;
        /// <summary>"Somebody wants it" too: the stall of the Night takes it, and Crumb does not (for.stall_takes).</summary>
        public bool StallTakes => Prices.Pays(About).Why == NoSale.Ticket;
        /// <summary>"It comes from", in the order of Sources.Of.</summary>
        public readonly IReadOnlyList<Source> From;

        /// <summary>"And so many things you do not know yet": different things, not lines.</summary>
        public readonly int Unknown;

        /// <summary>No row names anything: Crumb says crumb.for_nothing.</summary>
        public bool IsForNothing => Makes.Count == 0 && Swaps.Count == 0 && CrumbPays == 0 && From.Count == 0;

        private WhatFor(Thing about, int inBag, int inChests, bool hasChests, IReadOnlyList<ItemKind> makes,
            IReadOnlyList<ItemKind> swaps, int crumbPays, IReadOnlyList<Source> from, int unknown)
        {
            About = about;
            InBag = inBag;
            InChests = inChests;
            HasChests = hasChests;
            Makes = makes;
            Swaps = swaps;
            CrumbPays = crumbPays;
            From = from;
            Unknown = unknown;
        }

        /// <summary>
        /// about: the very thing they chose, or a new one (its ItemKind) if they came by its name. chests: those that
        /// players put down near them (WorldObjects.PlacedChestsNear); the ones "not for crafting" are left out here.
        /// </summary>
        public static WhatFor Of(Thing about, SavedCharacter character, IEnumerable<Chest> chests)
        {
            if (about == null)
                throw new ArgumentNullException(nameof(about));
            if (character == null)
                throw new ArgumentNullException(nameof(character));
            if (chests == null)
                throw new ArgumentNullException(nameof(chests));
            Chest[] near = Crafting.Usable(chests);

            // As on the crafting page: a recipe is known once one of its materials was held.
            bool IsKnown(Recipe recipe) => recipe.Needs.Any(need => character.Known.Contains(need.Kind));

            var makes = new List<ItemKind>();
            var hidden = new HashSet<ItemKind>();
            foreach (Recipe recipe in Recipe.All.Where(one => one.Needs.Any(need => need.Kind == about.Kind)))
                foreach (ItemKind made in recipe.UpgradesTo > 0 ? new[] { Stronger } : recipe.Makes.Select(one => one.Kind))
                    if (!IsKnown(recipe))
                        hidden.Add(made);
                    else if (!makes.Contains(made))
                        makes.Add(made);
            hidden.ExceptWith(makes);

            // Trees, pots, chests and the ground are no secret: everybody walks past them.
            bool IsNamed(Source source) => source.Kind switch
            {
                SourceKind.Made => Recipe.All.Any(recipe => recipe.Station == source.Station
                    && recipe.Makes.Any(one => one.Kind == about.Kind) && IsKnown(recipe)),
                SourceKind.MobOften or SourceKind.MobRare => character.Met.Has(source.Mob),
                SourceKind.Boss => character.Met.HasBoss(source.Boss),
                _ => true
            };
            IReadOnlyList<Source> all = Sources.Of(about.Kind);
            Source[] from = all.Where(IsNamed).ToArray();

            return new WhatFor(about, character.Bag.CountOf(about.Kind), near.Sum(chest => chest.CountOf(about.Kind)), near.Length > 0,
                makes,
                character.Known.Where(kind => Prices.MaySwap(about, kind))
                    .OrderByDescending(kind => Item.Of(kind).Stage).ThenBy(kind => kind).ToArray(),
                Prices.Pays(about).Coins, from, hidden.Count + all.Count - from.Length);
        }
    }
}
