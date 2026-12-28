using System;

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

        public Refusal Start(Spot spot, int recipe, Body latest, Bag bag) => Refusal.TooFast;
    }
}
