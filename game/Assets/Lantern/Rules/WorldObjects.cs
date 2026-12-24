using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// Everything that stands in one World and is no Block, found by any of its Spots. The Host's list is the true
    /// one; a Guest has a copy. It knows what is where and what holds it. Who may change it is ObjectHost's to say.
    /// Use it from one thread.
    /// </summary>
    public sealed class WorldObjects
    {
        private readonly World world;
        private readonly Dictionary<Spot, WorldObject> bySpot = new Dictionary<Spot, WorldObject>();

        public WorldObjects(World world) => this.world = world ?? throw new ArgumentNullException(nameof(world));

        /// <summary>Each object once.</summary>
        public IEnumerable<WorldObject> All => bySpot.Where(pair => pair.Key == pair.Value.Spot).Select(pair => pair.Value);

        /// <summary>The object that has this Spot, or null.</summary>
        public WorldObject this[Spot spot] => bySpot.TryGetValue(spot, out WorldObject there) ? there : null;

        /// <summary>
        /// Puts it there, whether or not anything holds it: for the World maker, for loading and for a Guest's copy.
        /// Throws if one of its Spots is taken by another object or outside the World.
        /// </summary>
        public void Put(WorldObject it)
        {
            if (it == null)
                throw new ArgumentNullException(nameof(it));
            foreach (Spot spot in it.Spots)
                if (!world.Contains(spot) || bySpot.ContainsKey(spot))
                    throw new ArgumentException($"There is no room for {it}.", nameof(it));
            foreach (Spot spot in it.Spots)
                bySpot.Add(spot, it);
        }

        /// <summary>
        /// Whether this player may put such an object there, with its lowest left Spot at this one. others are all
        /// other players and Mobs near by, never null. Whether they have such a thing is a question for the bag.
        /// </summary>
        public Refusal MayPlace(ObjectKind kind, Spot spot, Body player, IEnumerable<Body> others)
        {
            if (others == null)
                throw new ArgumentNullException(nameof(others));
            if (!ObjectType.IsKnown(kind) || ObjectType.Of(kind).Item == ItemKind.None)
                return Refusal.CannotBePlaced;
            ObjectType type = ObjectType.Of(kind);
            Spot[] spots = WorldObject.SpotsOf(spot, type.Width, type.Height).ToArray();
            if (!spots.Any(player.Reaches))
                return Refusal.TooFar;
            if (!spots.All(world.Contains))
                return Refusal.Protected;
            if (spots.Any(one => world[one].Kind != BlockKind.None || bySpot.ContainsKey(one)))
                return Refusal.Taken;
            if (!IsHeld(type, spot, type.Height))
                return Refusal.NothingToHoldOn;
            // It is shut at first. Everything else can be walked through.
            if (kind == ObjectKind.Door && others.Append(player).Any(body => IsIn(body, spots)))
                return Refusal.SomebodyThere;
            return Refusal.None;
        }

        /// <summary>
        /// For BlockHost and BlockGuess: no Block goes into an object, and what carries a chest or anything the World
        /// maker set is not dug. The Block a Street Lamp lies in may be.
        /// </summary>
        public bool IsProtected(Spot spot)
        {
            if (world[spot].Kind == BlockKind.None)
                return bySpot.ContainsKey(spot);
            return Beside(spot).Any(it => (it.IsOfTheWorld || it.Chest != null) && Carries(it, spot));
        }

        internal static bool IsIn(Body body, IEnumerable<Spot> spots) => spots.Any(spot => body.IsIn(spot, BlockShape.Full));

        /// <summary>
        /// Takes away what the World maker set to be used up: a tree that is felled, a pot that breaks. True only the
        /// first time, so that it gives what it has once. Its ground is not protected any longer.
        /// </summary>
        public bool UseUp(Spot spot, ObjectKind seen)
        {
            WorldObject there = this[spot];
            if (there == null || there.Kind != seen || !there.Type.IsUsedUp)
                return false;
            return true;
        }

        /// <summary>So far away may a station or a chest be, in Blocks, to be of use.</summary>
        internal const float Near = 16f;

        internal bool Reaches(Body player, WorldObject it, float distance) =>
            it.Spots.Any(spot => player.IsWithin(distance, spot.X + 0.5f, spot.Y + 0.5f));

        internal void Remove(WorldObject it)
        {
            foreach (Spot spot in it.Spots)
                bySpot.Remove(spot);
        }

        /// <summary>
        /// The Block at this Spot has gone, however that came. What a player had put there and what has lost its hold
        /// by it becomes a loose Item. A chest and what the World maker set stay, whatever happens to their ground.
        /// </summary>
        public IReadOnlyList<Drop> LetGo(Spot spot, LooseItems loose) => Beside(spot)
            .Where(it => !it.IsOfTheWorld && it.Chest == null && !IsHeld(it.Type, it.Spot, it.Height)).ToList()
            .ConvertAll(it => Fall(it, loose));

        /// <summary>Out of the World and among the loose Items, in one step.</summary>
        internal Drop Fall(WorldObject it, LooseItems loose)
        {
            Remove(it);
            return new Drop(loose.Add(new Stack(it.Thing, 1)), it.Spot);
        }

        /// <summary>Those that touch this Spot from a side, above or below, each once, without the one in it.</summary>
        private IEnumerable<WorldObject> Beside(Spot spot) =>
            Around(spot).Select(one => this[one]).Where(it => it != null && it != this[spot]).Distinct();

        private static Spot[] Around(Spot spot) => new[] { Up(spot, -1), Up(spot, 1), Across(spot, -1), Across(spot, 1) };

        private static Spot Up(Spot spot, int by) => new Spot(spot.X, spot.Y + by);
        private static Spot Across(Spot spot, int by) => new Spot(spot.X + by, spot.Y);

        /// <summary>Whether all it needs is there. A platform is ground, but nothing hangs from it or on its side.</summary>
        private bool IsHeld(ObjectType type, Spot spot, int height)
        {
            Spot[] below = WorldObject.SpotsOf(Up(spot, -1), type.Width, 1).ToArray();
            Spot[] above = WorldObject.SpotsOf(Up(spot, height), type.Width, 1).ToArray();
            return type.Hold switch
            {
                Hold.Ground => below.All(IsGround),
                Hold.Above => above.All(IsSolid),
                Hold.GroundAndAbove => below.All(IsGround) && above.All(IsSolid),
                Hold.Anything => HasWall(spot) || Around(spot).Any(IsSolid),
                _ => IsSolid(Across(spot, -1)) || IsSolid(Across(spot, type.Width))
            };
        }

        /// <summary>Whether this Block, which touches it, is one of those that hold it.</summary>
        private bool Carries(WorldObject it, Spot block)
        {
            bool isBelow = block.Y < it.Spot.Y, isAbove = block.Y >= it.Spot.Y + it.Height;
            return it.Type.Hold switch
            {
                Hold.Ground => isBelow,
                Hold.Above => isAbove,
                Hold.GroundAndAbove => isBelow || isAbove,
                Hold.Anything => !HasWall(it.Spot) && IsSolid(block),
                _ => !isBelow && !isAbove && IsSolid(block)
            };
        }

        private bool HasWall(Spot spot) => world[spot].Wall != WallKind.None;
        private bool IsGround(Spot spot) => world[spot].Kind != BlockKind.None;
        private bool IsSolid(Spot spot) => world[spot].IsSolid;
    }
}
