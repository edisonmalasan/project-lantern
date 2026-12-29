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
        // Those on which a batch brews, wherever they stand: nobody need be near.
        private readonly HashSet<WorldObject> brewing = new HashSet<WorldObject>();

        public ShelfHost(WorldObjects objects)
        {
            this.objects = objects ?? throw new ArgumentNullException(nameof(objects));
            foreach (WorldObject it in objects.All)
                Watch(it);
            objects.Added += Watch;
            objects.Removed += (it, kept) => brewing.Remove(it);
        }

        private double clock;
        internal event Action<Chunk> Ready;

        // When play resumes after a pause without players, the time left did not change.
        internal void Resume(double now)
        {
            clock = now;
            foreach (WorldObject it in brewing)
                it.Shelf.Until = now + it.Shelf.Left;
        }

        private void Watch(WorldObject it)
        {
            if (it.Shelf?.Brews != null)
                brewing.Add(it);
        }

        /// <summary>So many seconds of play have passed. What is due by now is done, all in this step.</summary>
        public void Passes(double seconds)
        {
            if (!(seconds > 0))
                return;
            clock += seconds;
            if (brewing.Count == 0)
                return;
            WorldObject[] done = brewing.Where(it => it.Shelf.Passes(seconds)).ToArray();
            if (done.Length == 0)
                return;
            foreach (WorldObject it in done)
                IsDone(it);
            foreach (Chunk chunk in done.Select(it => Chunk.Of(it.Spot)).Distinct())
                Ready?.Invoke(chunk);
        }

        private void IsDone(WorldObject it)
        {
            brewing.Remove(it);
            objects.Changed(it);
        }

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
            it.Shelf.Number = objects.NextShelf();
            it.Shelf.Until = clock + it.Shelf.Left;
            brewing.Add(it);
            objects.Changed(it);
            return Refusal.None;
        }

        /// <summary>
        /// Somebody with so much Light finishes the batch that still brews there. The caller takes Brewing.LightToFinish
        /// from them, only after a yes. No batch that brews: Changed, and it costs nothing, also in the very moment at which
        /// its time is up.
        /// </summary>
        public Refusal Finish(Spot spot, int light)
        {
            WorldObject it = objects[spot];
            if (it?.Shelf == null)
                return Refusal.NothingThere;
            if (it.Shelf.Brews == null)
                return Refusal.Changed;
            if (light < Brewing.LightToFinish)
                return Refusal.NoLight;
            it.Shelf.Finish();
            IsDone(it);
            return Refusal.None;
        }

        /// <summary>As many of the bottles that wait there as fit go into this bag. The others stay for anybody.</summary>
        public Refusal Take(Spot spot, Bag bag)
        {
            WorldObject it = objects[spot];
            if (it?.Shelf == null)
                return Refusal.NothingThere;
            Stack waiting = it.Shelf.Waiting;
            if (waiting.IsNothing)
                return Refusal.Changed;
            Stack left = bag.Add(waiting);
            if (left.Count == waiting.Count)
                return Refusal.NoRoom;
            it.Shelf.Waiting = left;
            objects.Changed(it);
            return Refusal.None;
        }
    }
}
