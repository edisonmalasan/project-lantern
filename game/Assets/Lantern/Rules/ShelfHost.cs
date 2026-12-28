using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// Only on the Host: decides, one after the other, what players ask of the Brewing Shelves
    /// (docs/sandbox/ticket-brewing-shelf.md), also those of the Host's own player.
    /// </summary>
    public sealed class ShelfHost
    {
        private readonly WorldObjects objects;

        public ShelfHost(WorldObjects objects) => this.objects = objects ?? throw new ArgumentNullException(nameof(objects));

        /// <summary>
        /// Starts a batch on the empty Shelf that has this Spot, paid from this bag and then from the chests near.
        /// latest is where the Host saw the player last. All five things go in together, or nothing changes anywhere.
        /// </summary>
        public Refusal Start(Spot spot, int recipe, Body latest, Bag bag)
        {
            WorldObject it = objects[spot];
            if (it?.Shelf == null)
                return Refusal.NothingThere;
            if (!it.Shelf.IsEmpty)
                return Refusal.Changed;
            var paid = new List<Stack>();
            if (!Crafting.PayForBatch(recipe, bag, objects.ChestsForBrewing(latest), new[] { it.Type.Item }, paid).Yes)
                return Refusal.Changed;
            // In the order of the recipe, wherever each came from.
            Recipe batch = Recipe.All[recipe];
            it.Shelf.Begin(batch, Array.AsReadOnly(batch.Needs.SelectMany(need => paid.Where(stack => stack.Kind == need.Kind)).ToArray()));
            objects.Changed(it);
            return Refusal.None;
        }
    }
}
