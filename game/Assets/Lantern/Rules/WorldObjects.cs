using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// Everything that stands in one World and is no Block, found by any of its Spots. The Host's list is the true
    /// one; a Guest has a copy. It knows what is where and what holds it. Who may change it is ObjectHost's to say.
    /// Use it from one thread.
    /// </summary>
    public sealed class WorldObjects : ILampRoom
    {
        private readonly World world;
        private readonly Dictionary<Spot, WorldObject> bySpot = new Dictionary<Spot, WorldObject>();
        private readonly Dictionary<Chunk, int> versions = new Dictionary<Chunk, int>();

        /// <summary>The Street Lamps that stand. They are in no file and in no Chunk's bytes.</summary>
        public PlantedLamps Lamps { get; } = new PlantedLamps();
        /// <summary>The Grumpy Boxes that stand. They too are in no file.</summary>
        public GrumpyBoxes Boxes { get; } = new GrumpyBoxes();

        /// <summary>For a Street Lamp and a Grumpy Box: nothing stands there, neither of this list nor one of them.</summary>
        public bool IsFree(Spot spot) => this[spot] == null && !Lamps.Takes(spot) && !Boxes.Takes(spot);

        /// <summary>Whether a door there is shut: nobody gets through.</summary>
        public bool IsShutDoor(Spot spot) => this[spot] is WorldObject there && there.Kind == ObjectKind.Door && !there.IsOpen;

        public WorldObjects(World world) => this.world = world ?? throw new ArgumentNullException(nameof(world));

        /// <summary>
        /// What the World maker strewed, each thing at its Spot. Throws if two share one, which no World that passed
        /// its checks has.
        /// </summary>
        public static WorldObjects Of(World world, WorldPlan plan)
        {
            var objects = new WorldObjects(world);
            foreach (Find find in (plan ?? throw new ArgumentNullException(nameof(plan))).Finds)
                objects.Put(ObjectOf(find));
            return objects;
        }

        /// <summary>For the World maker's checks: false, and nothing put, if there is no room for it.</summary>
        internal bool TryPut(Find find)
        {
            WorldObject it = ObjectOf(find);
            bool fits = HasRoomFor(it);
            if (fits)
                Put(it);
            return fits;
        }

        private static WorldObject ObjectOf(Find find) => new WorldObject(KindOf(find.Kind), find.Spot, find.Size);

        private static ObjectKind KindOf(FindKind find) => find switch
        {
            FindKind.Start => ObjectKind.Start,
            FindKind.Lamp => ObjectKind.Lamp,
            FindKind.Hook => ObjectKind.Hook,
            FindKind.Tree => ObjectKind.Tree,
            FindKind.ScrapHeap => ObjectKind.ScrapHeap,
            FindKind.Glowbud => ObjectKind.Glowbud,
            // It keeps one Spot free and gives springs. The bed of a player is another one, and wider.
            FindKind.Bed => ObjectKind.OldBed,
            FindKind.Lampcap => ObjectKind.Lampcap,
            FindKind.FlatStone => ObjectKind.FlatStone,
            FindKind.Pot => ObjectKind.Pot,
            FindKind.Chest => ObjectKind.Chest,
            FindKind.SpareFlame => ObjectKind.SpareFlame,
            FindKind.StreetLamp => ObjectKind.StreetLamp,
            FindKind.PipeMouth => ObjectKind.PipeMouth,
            FindKind.Crumb => ObjectKind.Crumb,
            FindKind.EmptyPlot => ObjectKind.EmptyPlot,
            FindKind.UnlitLamp => ObjectKind.UnlitLamp,
            FindKind.Signpost => ObjectKind.Signpost,
            FindKind.Peg => ObjectKind.Peg,
            FindKind.Fir => ObjectKind.Fir,
            FindKind.Palm => ObjectKind.Palm,
            FindKind.Cactus => ObjectKind.Cactus,
            FindKind.FrostMint => ObjectKind.FrostMint,
            FindKind.Saltwort => ObjectKind.Saltwort,
            _ => throw new ArgumentOutOfRangeException(nameof(find), find, "No object stands for this find.")
        };

        /// <summary>
        /// A number that changes whenever an object of this Chunk comes, goes or changes, as World.VersionOf does for
        /// its Blocks: for the pictures.
        /// </summary>
        public int VersionOf(Chunk chunk) => versions.TryGetValue(chunk, out int version) ? version : 0;

        // Assigned here for newly placed and loaded Shelves only. A Guest keeps the Host's number.
        private int lastShelf;
        internal int NextShelf() => checked(++lastShelf);

        internal void Changed(WorldObject it) => versions[Chunk.Of(it.Spot)] = VersionOf(Chunk.Of(it.Spot)) + 1;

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
            if (!HasRoomFor(it))
                throw new ArgumentException($"There is no room for {it}.", nameof(it));
            if (it.Shelf?.Number == 0)
                it.Shelf.Number = NextShelf();
            foreach (Spot spot in it.Spots)
                bySpot.Add(spot, it);
            Changed(it);
            Added?.Invoke(it);
        }

        private bool HasRoomFor(WorldObject it) => it.Spots.All(spot => world.Contains(spot) && !bySpot.ContainsKey(spot));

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
            if (spots.Any(one => world[one].Kind != BlockKind.None || bySpot.ContainsKey(one) || Lamps.Takes(one) || Boxes.Takes(one)))
                return Refusal.Taken;
            if (!IsHeld(type, spot, type.Height))
                return Refusal.NothingToHoldOn;
            // It is shut at first. Everything else can be walked through.
            if (kind == ObjectKind.Door && others.Append(player).Any(body => IsIn(body, spots)))
                return Refusal.SomebodyThere;
            return Refusal.None;
        }

        /// <summary>
        /// For BlockHost and BlockGuess: no Block goes into an object, except into a pipe mouth, which that shuts. And
        /// what carries a chest or anything the World maker set is not dug. The Block a Street Lamp lies in may be, and
        /// the one a planted Street Lamp stands on.
        /// </summary>
        public bool IsProtected(Spot spot)
        {
            if (world[spot].Kind == BlockKind.None)
                return Lamps.Takes(spot) || Boxes.Takes(spot)
                    || bySpot.TryGetValue(spot, out WorldObject there) && there.Kind != ObjectKind.PipeMouth;
            return Beside(spot).Any(it => (it.IsOfTheWorld || it.Chest != null) && Carries(it, spot));
        }

        /// <summary>
        /// The back of this Spot stays as it is: an empty plot waits there for its cottage. What else stands before a wall is
        /// not in the way of whoever puts one up.
        /// </summary>
        public bool IsWallProtected(Spot spot) => this[spot]?.Kind == ObjectKind.EmptyPlot;

        /// <summary>The back wall there stays: so it is protected, or something of the World maker's hangs on it alone.</summary>
        public bool NeedsWall(Spot spot) => IsWallProtected(spot)
            || this[spot] is WorldObject there && there.IsOfTheWorld && there.Type.Hold == Hold.Anything && !Around(spot).Any(IsSolid);

        /// <summary>For Regrowth: whether a wild plant, one Spot large, has its place there.</summary>
        internal bool MayGrow(ObjectKind plant, Spot spot, IEnumerable<Body> standing) =>
            world[spot].Kind == BlockKind.None && IsFree(spot) && !Lamps.Takes(spot)
            && IsHeld(ObjectType.Of(plant), spot, 1) && !standing.Any(body => IsIn(body, new[] { spot }));

        /// <summary>
        /// For Regrowth: the cactus as it is once it has one Spot more, which may be its first. Null if it is as high as it
        /// was made, or if something is in the way.
        /// </summary>
        internal WorldObject NextOf(Find cactus, IEnumerable<Body> standing)
        {
            WorldObject there = this[cactus.Spot];
            if (there == null)
                return MayGrow(ObjectKind.Cactus, cactus.Spot, standing) ? new WorldObject(ObjectKind.Cactus, cactus.Spot) : null;
            if (there.Kind != ObjectKind.Cactus || there.Height >= cactus.Size)
                return null;
            Spot top = Up(cactus.Spot, there.Height);
            return world[top].Kind == BlockKind.None && IsFree(top) && !standing.Any(body => IsIn(body, new[] { top }))
                ? new WorldObject(ObjectKind.Cactus, cactus.Spot, there.Height + 1) : null;
        }

        /// <summary>In place of what stands at its lowest Spot, if anything does.</summary>
        internal void Replace(WorldObject it)
        {
            if (this[it.Spot] is WorldObject before)
                Remove(before);
            Put(it);
        }

        /// <summary>For BossGround: whether there is room for such an object, and whether something holds it there.</summary>
        internal bool HasRoomFor(ObjectType type, Spot spot) => WorldObject.SpotsOf(spot, type.Width, type.Height)
            .All(one => world.Contains(one) && world[one].Kind == BlockKind.None && IsFree(one));

        internal bool IsHeldAt(ObjectType type, Spot spot) => IsHeld(type, spot, type.Height);

        internal static bool IsIn(Body body, IEnumerable<Spot> spots) => spots.Any(spot => body.IsIn(spot, BlockShape.Full));

        /// <summary>
        /// Takes away what the World maker set to be used up: a tree that is felled, a pot that breaks. Not what
        /// is there for each player. True only the first time, so that it gives what it has once. Its ground is not protected
        /// any longer. Of a tree this Spot and all above it come down; what is below stays, as a lower tree.
        /// </summary>
        public bool UseUp(Spot spot, ObjectKind seen) => UseUp(spot, seen, out _);

        /// <summary>down: how many Spots of it came down.</summary>
        public bool UseUp(Spot spot, ObjectKind seen, out int down)
        {
            down = 0;
            WorldObject there = this[spot];
            if (there == null || there.Kind != seen || !there.Type.IsUsedUp)
                return false;
            Remove(there);
            int stays = spot.Y - there.Spot.Y;
            down = there.Height - stays;
            if (stays > 0)
                Put(new WorldObject(there.Kind, there.Spot, stays));
            return true;
        }

        /// <summary>Makes a lit Lamp of an unlit one. False if there is none.</summary>
        internal bool LightUp(Spot spot)
        {
            WorldObject there = this[spot];
            if (there?.Kind != ObjectKind.UnlitLamp)
                return false;
            Remove(there);
            Put(new WorldObject(ObjectKind.Lamp, spot));
            return true;
        }

        /// <summary>So far away may a station or a chest be, in Blocks, to be of use.</summary>
        private const float Near = 16f;

        /// <summary>For Crafting: the stations near this player, each kind once. The Host asks from where it sees them.</summary>
        public IEnumerable<ItemKind> StationsNear(Body player) =>
            All.Where(it => it.Type.IsStation && Reaches(player, it, Near)).Select(it => it.Type.Item).Distinct();

        /// <summary>For Crafting: the station of this very kind nearest to this player, or null if none is near.</summary>
        public WorldObject StationNear(Body player, ItemKind station) =>
            All.Where(it => it.Type.IsStation && it.Type.Item == station && Reaches(player, it, Near))
                .OrderBy(it => Distance(player, it)).ThenBy(it => it.Spot.Y).ThenBy(it => it.Spot.X).FirstOrDefault();

        /// <summary>For Crafting: the chests near this player, the nearest first.</summary>
        public IEnumerable<Chest> ChestsNear(Body player) =>
            All.Where(it => it.Chest != null && Reaches(player, it, Near))
                .OrderBy(it => Distance(player, it)).ThenBy(it => it.Spot.Y).ThenBy(it => it.Spot.X).Select(it => it.Chest);

        /// <summary>For the card of "What is this for?": the chests near that a player put down. None of the World maker's.</summary>
        public IEnumerable<Chest> PlacedChestsNear(Body player) =>
            All.Where(it => it.Chest != null && !it.IsOfTheWorld && Reaches(player, it, Near)).Select(it => it.Chest);

        /// <summary>
        /// The chests that pay for a batch on a Brewing Shelf, in the order in which they are used: those near that a
        /// player put down. The Host and the Shelf's page both ask here.
        /// </summary>
        public IEnumerable<Chest> ChestsForBrewing(Body player)
        {
            var placed = new HashSet<Chest>(PlacedChestsNear(player));
            return ChestsNear(player).Where(placed.Contains);
        }

        // From the middle of a chest or a station. Squared.
        private static float Distance(Body player, WorldObject it)
        {
            float across = it.Spot.X + it.Type.Width / 2f - player.X, up = it.Spot.Y + it.Height / 2f - player.Y;
            return across * across + up * up;
        }

        /// <summary>For Light: all that shine, planted Street Lamps too. A Street Lamp of the World maker's only once it
        /// is dug out.</summary>
        public IEnumerable<LightSource> Lights =>
            (from it in All
                where IsLit(it)
                select LightSource.Round(Top(it), it.Type.Shines))
            .Concat(Lamps.All.Select(lamp => lamp.Light));

        /// <summary>A lamp that any player put down shines so near, or a planted Street Lamp: from middle to middle. Walls
        /// do not matter.</summary>
        internal bool HasPlayersLampNear(Body player, float distance) =>
            All.Any(it => !it.IsOfTheWorld && IsLit(it)
                && player.IsWithin(distance, it.Spot.X + it.Type.Width / 2f, it.Spot.Y + it.Height / 2f))
            || Lamps.All.Any(lamp => player.IsWithin(distance, lamp.Foot.X + 0.5f, lamp.Foot.Y + StreetLamp.Spots / 2f));

        /// <summary>The lit lamps that somebody put down or the World maker set. A Lampcap is a mushroom.</summary>
        internal IEnumerable<WorldObject> LitLamps => All.Where(it => it.Kind != ObjectKind.Lampcap && IsLit(it));

        private bool IsLit(WorldObject it) => it.Type.Shines > 0 && world[Top(it)].Kind == BlockKind.None;

        private static Spot Top(WorldObject it) => Up(it.Spot, it.Height - 1);

        internal bool Reaches(Body player, WorldObject it, float distance) =>
            it.Spots.Any(spot => player.IsWithin(distance, spot.X + 0.5f, spot.Y + 0.5f));

        /// <summary>An object stands there now, however it came.</summary>
        internal event Action<WorldObject> Added;

        /// <summary>For LooseFalls: an object is gone, and its Spots are free. With the Spots at it that stayed while it stood.</summary>
        internal event Action<WorldObject, IReadOnlyList<Spot>> Removed;

        internal void Remove(WorldObject it)
        {
            Spot[] kept = it.Spots.SelectMany(spot => Around(spot).Append(spot)).Distinct().Where(Stays).ToArray();
            foreach (Spot spot in it.Spots)
                bySpot.Remove(spot);
            Changed(it);
            Removed?.Invoke(it, kept);
        }

        /// <summary>
        /// The Block at this Spot has gone, however that came. What a player had put there and what has lost its hold
        /// by it becomes a loose Item. A chest and what the World maker set stay, whatever happens to their ground.
        /// </summary>
        public IReadOnlyList<Drop> LetGo(Spot spot, LooseItems loose) => Beside(spot)
            .Where(it => !it.IsOfTheWorld && it.Chest == null && !IsHeld(it.Type, it.Spot, it.Height)).ToList()
            .SelectMany(it => Fall(it, loose)).ToList();

        /// <summary>The back wall of this Spot has gone. What a player had hung on it alone becomes a loose Item.</summary>
        public IReadOnlyList<Drop> LetGoOfWall(Spot spot, LooseItems loose) =>
            this[spot] is WorldObject it && !it.IsOfTheWorld && !IsHeld(it.Type, it.Spot, it.Height)
                ? Fall(it, loose)
                : Array.Empty<Drop>();

        /// <summary>Out of the World and among the loose Items, in one step.</summary>
        internal IReadOnlyList<Drop> Fall(WorldObject it, LooseItems loose)
        {
            IReadOnlyList<Stack> contents = it.Shelf?.Spill();
            Remove(it);
            var drops = new List<Drop> { new Drop(loose.Add(new Stack(it.Thing, 1), it.Spot), it.Spot) };
            if (contents != null)
                loose.Spill(contents, it.Spot, drops);
            return drops;
        }

        /// <summary>
        /// Those that belong to this Chunk, as bytes for a Guest. An object over the edge of two Chunks belongs to the
        /// one with its lowest left Spot.
        /// </summary>
        public byte[] Pack(Chunk chunk) => PackedObjects.Write(In(chunk), withNames: false);

        /// <summary>
        /// For a Guest: makes the objects of this Chunk what the bytes say. Whatever else stands in their way is of a
        /// Chunk that this PC has not heard of for longer, and goes. Throws InvalidDataException, and changes nothing,
        /// if they are damaged, made by a newer game, over the edge of the World or in each other's way. A chest that
        /// stands there before and after stays the same Chest, for somebody may have it open.
        /// </summary>
        public void Unpack(Chunk chunk, byte[] packed)
        {
            Replace(chunk, Read(chunk, packed));
        }

        /// <summary>The first half of Unpack: it may throw, and changes nothing.</summary>
        internal List<WorldObject> Read(Chunk chunk, byte[] packed)
        {
            List<WorldObject> read = PackedObjects.Read(chunk, packed, PackedObjects.Format.Wire);
            var taken = new HashSet<Spot>();
            foreach (WorldObject it in read)
                if (!it.Spots.All(spot => world.Contains(spot) && taken.Add(spot)))
                    throw new InvalidDataException($"There is no room for {it}.");
            return read;
        }

        /// <summary>The second half, which never throws.</summary>
        internal void Replace(Chunk chunk, List<WorldObject> read)
        {
            List<WorldObject> before = In(chunk).ToList();
            before.ForEach(Remove);
            foreach (Spot spot in read.SelectMany(it => it.Spots).Where(bySpot.ContainsKey))
                Remove(bySpot[spot]);
            foreach (WorldObject it in read)
            {
                Chest there = it.Chest == null ? null : before.Find(old => old.Spot == it.Spot)?.Chest;
                Put(there == null ? it : new WorldObject(it, there));
            }
        }

        private IEnumerable<WorldObject> In(Chunk chunk) => WorldObject.SpotsOf(chunk.Corner, Chunk.Size, Chunk.Size)
            .Where(spot => this[spot]?.Spot == spot).Select(spot => this[spot]);

        /// <summary>
        /// For the World's file, all as it is now: how many Chunks have any, and of each its column, its row and its
        /// objects.
        /// </summary>
        internal void WriteAll(BinaryWriter writer)
        {
            var chunks = All.GroupBy(it => Chunk.Of(it.Spot)).OrderBy(group => group.Key.Y).ThenBy(group => group.Key.X).ToList();
            writer.Write(chunks.Count);
            foreach (IGrouping<Chunk, WorldObject> chunk in chunks)
            {
                writer.Write((ushort)chunk.Key.X);
                writer.Write((ushort)chunk.Key.Y);
                SaveFile.WritePart(writer, PackedObjects.Write(chunk, withNames: true));
            }
        }

        /// <summary>For a World that is being opened and has no objects yet. Throws if there is no room for one.</summary>
        internal void ReadAll(BinaryReader reader, bool shelves)
        {
            var format = shelves ? PackedObjects.Format.Save : PackedObjects.Format.OldSave;
            (int Y, int X) last = (-1, -1);
            for (int left = PackedRecord.ReadCount(reader); left > 0; left--)
            {
                int x = reader.ReadUInt16(), y = reader.ReadUInt16();
                // Each Chunk once, in order.
                if ((y, x).CompareTo(last) <= 0)
                    throw new InvalidDataException($"The objects of Chunk ({x}, {y}) come too late.");
                var chunk = new Chunk(x, y);
                if (!world.Contains(chunk.Corner))
                    throw new InvalidDataException($"Chunk ({x}, {y}) is not in this World.");
                foreach (WorldObject it in PackedObjects.Read(chunk, SaveFile.ReadPart(reader), format))
                    Put(it);
                last = (y, x);
            }
        }

        /// <summary>Those that touch this Spot from a side, above or below, each once.</summary>
        private IEnumerable<WorldObject> Beside(Spot spot) =>
            Around(spot).Select(one => this[one]).Where(it => it != null).Distinct();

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

        /// <summary>For LooseGround: a Block that something stands on, or that has something lying in it, stays.</summary>
        internal bool Keeps(Spot block)
        {
            WorldObject inside = this[block], on = this[Up(block, 1)];
            if (inside != null && inside.Kind != ObjectKind.PipeMouth)
                return true;
            // What lies inside a Block stands on nothing.
            return on != null && world[Up(block, 1)].Kind == BlockKind.None
                && (on.Type.Hold is Hold.Ground or Hold.GroundAndAbove
                    || on.Type.Hold == Hold.Anything && !HasWall(on.Spot));
        }

        // All that holds loose ground.
        private bool Stays(Spot block) => Keeps(block) || IsProtected(block);

        private bool HasWall(Spot spot) => world[spot].Wall != WallKind.None;
        private bool IsGround(Spot spot) => world[spot].CarriesFeet;
        private bool IsSolid(Spot spot) => world[spot].IsSolid;
    }
}
