using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// The ground on which a boss fights in open land, for every such boss: docs/sandbox/boss-fights.md, section 1. However
    /// the fight ends, it goes back to how it stood when the boss woke. Only on the Host.
    /// </summary>
    public sealed class BossGround
    {
        private readonly World world;
        private readonly WorldObjects objects;
        private readonly LooseItems loose;
        // What has not gone back yet, as it was.
        private readonly Dictionary<Spot, Block> before;

        /// <summary>before: what waits already, from a file.</summary>
        public BossGround(World world, WorldObjects objects, LooseItems loose, Dictionary<Spot, Block> before = null)
        {
            this.world = world;
            this.objects = objects;
            this.loose = loose;
            this.before = before ?? new Dictionary<Spot, Block>();
        }

        /// <summary>All of it has gone back.</summary>
        public bool IsWhole => before.Count == 0;

        /// <summary>
        /// Whether what is there now will go back. Until then natural ground gives nothing there, or it would be there twice.
        /// </summary>
        public bool IsLent(Spot spot) => before.ContainsKey(spot);

        /// <summary>The Spots that are not as they were, each with what was there: all that a file has to know.</summary>
        internal IEnumerable<(Spot Spot, Block Was)> Changed() =>
            before.Where(one => !IsSame(world[one.Key], one.Value)).Select(one => (one.Key, one.Value));

        /// <summary>The boss wakes in this place. What has not gone back since the last fight goes back to how it was before that one.</summary>
        public void Remember(Area place)
        {
            for (int x = place.X; x <= place.Right; x++)
                for (int y = place.Y; y <= place.Top; y++)
                {
                    var spot = new Spot(x, y);
                    if (!before.ContainsKey(spot))
                        before.Add(spot, world[spot]);
                }
        }

        /// <summary>
        /// The fight is over. Call it until all IsWhole. bodies: everybody near by; a hole waits while somebody is in it, and
        /// so does a Spot where a thing lies or stands, with those above it. What was placed since then falls as a thing.
        /// Gives the Blocks that changed, and the Chunks in which an object lost its hold. isClosing: nobody plays here any
        /// longer. Then only what stands in a hole keeps it open, and what lies there comes up.
        /// </summary>
        public (IReadOnlyList<Spot> Blocks, IReadOnlyCollection<Chunk> Objects) GoesBack(IEnumerable<Body> bodies, bool isClosing = false)
        {
            var changed = new List<Spot>();
            var letGo = new HashSet<Chunk>();
            var holes = new HashSet<Spot>();
            foreach (Spot spot in before.Keys.ToList())
            {
                Block now = world[spot], was = before[spot];
                if (!IsSame(now, was) && now.Kind != BlockKind.None)
                {
                    if (now.IsPlaced)
                        loose.Add(Item.Dug(now), spot);
                    world[spot] = now = now.Dug();
                    changed.Add(spot);
                    letGo.UnionWith(objects.LetGo(spot, loose).Select(drop => Chunk.Of(drop.Spot)));
                }
                // A Block that a player had put there is a thing by now, wherever it lies.
                if (!was.IsPlaced && !IsSame(now, was))
                    holes.Add(spot);
                else
                    before.Remove(spot);
            }

            if (isClosing)
                foreach (int id in loose.Ids.Where(id => holes.Contains(loose.At(id))).ToList())
                {
                    Spot open = loose.At(id);
                    while (holes.Contains(open) || world.Contains(open) && world[open].IsSolid)
                        open = new Spot(open.X, open.Y + 1);
                    loose.MoveTo(id, open);
                }

            HashSet<Spot> waiting = Waiting(holes, bodies.ToList());
            foreach (Spot spot in holes.Where(spot => !waiting.Contains(spot)))
            {
                world[spot] = before[spot];
                before.Remove(spot);
                changed.Add(spot);
            }
            return (changed.Distinct().ToList(), letGo);
        }

        private HashSet<Spot> Waiting(HashSet<Spot> holes, List<Body> bodies)
        {
            var waiting = new HashSet<Spot>();
            var next = new Queue<Spot>(holes.Where(spot => bodies.Any(body => body.IsIn(spot, BlockShape.Full))));
            waiting.UnionWith(next);
            while (next.Count > 0)
            {
                Spot at = next.Dequeue();
                foreach (var beside in new[] { new Spot(at.X - 1, at.Y), new Spot(at.X + 1, at.Y), new Spot(at.X, at.Y - 1), new Spot(at.X, at.Y + 1) })
                    if (holes.Contains(beside) && waiting.Add(beside))
                        next.Enqueue(beside);
            }
            // Or it would lie under the ground.
            foreach (Spot spot in loose.Ids.Select(loose.At).Concat(holes.Where(spot => !objects.IsFree(spot))).ToList())
                for (Spot above = spot; holes.Contains(above); above = new Spot(above.X, above.Y + 1))
                    waiting.Add(above);
            return waiting;
        }

        // An evil or a machine may have turned it meanwhile.
        private static bool IsSame(Block a, Block b) => a.Kind == b.Kind && a.Shape == b.Shape && a.IsPlaced == b.IsPlaced;
    }
}
