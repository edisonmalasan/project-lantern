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
        // What the boss has swallowed or leaves behind, and where it is to stand after the fight.
        private readonly List<(ItemKind Kind, Spot Spot)> toStand = new List<(ItemKind, Spot)>();
        // If its place is taken by then, it stands as near by as it can, at most so many columns away.
        private const int FarAside = 40;

        /// <summary>before: what waits already, from a file.</summary>
        public BossGround(World world, WorldObjects objects, LooseItems loose, Dictionary<Spot, Block> before = null)
        {
            this.world = world;
            this.objects = objects;
            this.loose = loose;
            this.before = before ?? new Dictionary<Spot, Block>();
        }

        /// <summary>All of it has gone back.</summary>
        public bool IsWhole => before.Count == 0 && toStand.Count == 0;

        /// <summary>
        /// Whether what is there now will go back. Until then natural ground gives nothing there, or it would be there twice.
        /// </summary>
        public bool IsLent(Spot spot) => before.ContainsKey(spot);

        /// <summary>The Spots that are not as they were, each with what was there: all that a file has to know.</summary>
        internal IEnumerable<(Spot Spot, Block Was)> Changed() =>
            before.Where(one => !IsSame(world[one.Key], one.Value) || world[one.Key].Wall != one.Value.Wall).Select(one => (one.Key, one.Value));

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

        /// <summary>What does not stand in the World until the fight is over.</summary>
        internal IReadOnlyList<(ItemKind Kind, Spot Spot)> ToStand => toStand;

        /// <summary>This stands there after the fight, when all the ground under it is back.</summary>
        public void Leaves(ItemKind kind, Spot spot) => toStand.Add((kind, spot));

        /// <summary>
        /// The boss wakes: what players have put there of these kinds is gone until the fight is over. Gives the Chunks of
        /// what went.
        /// </summary>
        public IReadOnlyCollection<Chunk> Swallows(Area place, IReadOnlyCollection<ItemKind> kinds)
        {
            var gone = objects.All.Where(it => it.Shelf == null && !it.IsOfTheWorld && kinds.Contains(it.Thing.Kind) && it.Spots.Any(place.Contains)).ToList();
            foreach (WorldObject it in gone)
            {
                objects.Remove(it);
                Leaves(it.Thing.Kind, it.Spot);
            }
            return gone.Select(it => Chunk.Of(it.Spot)).Distinct().ToList();
        }

        /// <summary>
        /// The fight is over. Call it until all IsWhole. bodies: everybody near by; a hole waits while somebody is in it, and
        /// so does a Spot where a thing lies or stands, with those above it. What was placed since then falls as a thing. A back
        /// wall waits for nobody: a natural one is back at once, and one that a player had built is a thing once it is down.
        /// Gives the Blocks that changed, and the Chunks in which an object lost its hold or stands again. isClosing: nobody
        /// plays here any longer. Then only what stands in a hole keeps it open, and what lies there comes up.
        /// </summary>
        public (IReadOnlyList<Spot> Blocks, IReadOnlyCollection<Chunk> Objects) GoesBack(IEnumerable<Body> bodies, bool isClosing = false)
        {
            var changed = new List<Spot>();
            var letGo = new HashSet<Chunk>();
            var holes = new HashSet<Spot>();
            foreach (Spot spot in before.Keys.ToList())
            {
                WallKind hangs = world[spot].Wall, hung = before[spot].Wall;
                if (hangs != hung)
                {
                    if (WallType.Of(hung).IsBuilt)
                        hung = WallKind.None;
                    if (WallType.Of(hangs).IsBuilt)
                        loose.Add(new Stack(WallType.Of(hangs).Item, 1), spot);
                    if (hung == WallKind.None)
                        before[spot] = before[spot].Walled(hung);
                    world[spot] = world[spot].Walled(hung).WallPainted(before[spot].WallPaint);
                    changed.Add(spot);
                    letGo.UnionWith(objects.LetGoOfWall(spot, loose).Select(drop => Chunk.Of(drop.Spot)));
                }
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
            foreach ((ItemKind Kind, Spot Spot) one in toStand.ToList())
                if (PlaceFor(ObjectType.Of(one.Kind), one.Spot, isClosing) is Spot stands)
                {
                    objects.Put(new WorldObject(new Thing(one.Kind), stands));
                    toStand.Remove(one);
                    letGo.Add(Chunk.Of(stands));
                }
            return (changed.Distinct().ToList(), letGo);
        }

        // Its own place, or the nearest that is free, on the first ground from there down. Null: it waits, also for ground
        // that has still to go back there, unless nobody plays here any longer.
        private Spot? PlaceFor(ObjectType type, Spot wanted, bool isClosing)
        {
            bool HasGround(Spot at) => !WorldObject.SpotsOf(new Spot(at.X, at.Y - 1), type.Width, type.Height + 1).Any(before.ContainsKey);
            if (!HasGround(wanted) && !isClosing)
                return null;
            for (int i = 0; i <= 2 * FarAside; i++)
                for (var at = new Spot(wanted.X + (i % 2 == 0 ? -i / 2 : (i + 1) / 2), wanted.Y); objects.HasRoomFor(type, at); at = new Spot(at.X, at.Y - 1))
                    if (objects.IsHeldAt(type, at) && HasGround(at))
                        return at;
            return null;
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
