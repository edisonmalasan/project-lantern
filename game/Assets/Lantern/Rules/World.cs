using System;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    /// <summary>
    /// Every Block of one World, as plain numbers: six bytes each. The Host's World is the true one; a Guest has
    /// their own copy. It knows what is where, not who may change it.
    /// Use it from one thread.
    /// </summary>
    public sealed class World
    {
        /// <summary>240 MB. The largest World we plan, 5000 x 1200, has 6 million.</summary>
        private const int MostBlocks = 40_000_000;

        public readonly int Width, Height;

        private int skyFrom;
        private readonly int chunksWide, chunksHigh;
        private readonly Block[] blocks;
        private readonly int[] versions;

        // A save that has not copied everything yet.
        private WorldMoment moment;

        /// <summary>A World full of air.</summary>
        public World(int width, int height)
        {
            if (width < 1 || width > ushort.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(width), width, "A World is 1 to 65535 Blocks wide.");
            if (height < 1 || height > ushort.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(height), height, "A World is 1 to 65535 Blocks high.");
            if ((long)width * height > MostBlocks)
                throw new ArgumentOutOfRangeException(nameof(height), height, $"A World has at most {MostBlocks} Blocks, and {width} x {height} is more.");

            Width = width;
            Height = height;
            blocks = new Block[width * height];
            Chunk last = Chunk.Of(new Spot(width - 1, height - 1));
            chunksWide = last.X + 1;
            chunksHigh = last.Y + 1;
            versions = new int[chunksWide * chunksHigh];
            Array.Fill(versions, 1);
        }

        /// <summary>
        /// The lowest row that sees the sky, for Light and ViewBehind. At Height there is no sky at all. The World maker
        /// sets it once, for nobody can work it out again when players have dug.
        /// </summary>
        public int SkyFrom
        {
            get => skyFrom;
            set => skyFrom = value >= 0 && value <= Height
                ? value
                : throw new ArgumentOutOfRangeException(nameof(value), value, $"The sky begins in a row from 0 to {Height}.");
        }

        private int lowestGround;
        private readonly List<FixedPlace> fixedPlaces = new List<FixedPlace>();

        /// <summary>
        /// The lowest row in which one stands on dry ground, for LandTable: from here up is the surface. Not SkyFrom,
        /// which the bed of a sea pulls down. The World maker sets it once, and it never changes once the World is open: a
        /// Guest hears it only as they come in.
        /// </summary>
        public int LowestGround
        {
            get => lowestGround;
            set => lowestGround = value >= 0 && value <= Height
                ? value
                : throw new ArgumentOutOfRangeException(nameof(value), value, $"The lowest ground is in a row from 0 to {Height}.");
        }

        /// <summary>The places whose land never changes. Like LowestGround they are set before anybody comes in.</summary>
        public IReadOnlyList<FixedPlace> FixedPlaces => fixedPlaces;

        /// <summary>For the World maker. Throws if it is not wholly in the World, or its land is not known.</summary>
        public void Fix(LandKind land, Area area)
        {
            if (Width > 0)
                return;
            if (!LandTable.Real.Has(land))
                throw new ArgumentOutOfRangeException(nameof(land), land, "There is no such land.");
            if (area.Width < 1 || area.Height < 1 || area.X < 0 || area.Y < 0
                || (long)area.X + area.Width > Width || (long)area.Y + area.Height > Height)
                throw new ArgumentOutOfRangeException(nameof(area), area, "It is not in this World.");
            if (fixedPlaces.Count == byte.MaxValue)
                throw new InvalidOperationException("A World has at most 255 of them.");
            fixedPlaces.Add(new FixedPlace(land, area));
        }

        /// <summary>For the World maker's first World and for every older one: all of it is the Sunk City.</summary>
        internal void MakeAllSunkCity()
        {
            LowestGround = SkyFrom;
            Fix(LandKind.SunkCity, new Area(0, 0, Width, Height));
        }

        /// <summary>The fixed place a Spot is in, or null. Of several the smallest; of equal ones the first.</summary>
        internal FixedPlace? FixedPlaceAt(Spot spot)
        {
            FixedPlace? smallest = null;
            foreach (FixedPlace place in fixedPlaces)
                if (place.Area.Contains(spot) && (smallest == null || SizeOf(place.Area) < SizeOf(smallest.Value.Area)))
                    smallest = place;
            return smallest;
        }

        private static int SizeOf(Area area) => area.Width * area.Height;

        /// <summary>LowestGround and the fixed places, the same for a file and for a Guest.</summary>
        internal void WriteLands(BinaryWriter writer)
        {
            if (Width > 0)
                return;
            writer.Write((ushort)LowestGround);
            writer.Write((byte)fixedPlaces.Count);
            foreach (FixedPlace place in fixedPlaces)
            {
                writer.Write((byte)place.Land);
                writer.Write((ushort)place.Area.X);
                writer.Write((ushort)place.Area.Y);
                writer.Write((ushort)place.Area.Width);
                writer.Write((ushort)place.Area.Height);
            }
        }

        /// <summary>Into a new World. What Fix refuses is refused here too, with an ArgumentException.</summary>
        internal void ReadLands(BinaryReader reader)
        {
            if (Width > 0)
                return;
            LowestGround = reader.ReadUInt16();
            for (int left = reader.ReadByte(); left > 0; left--)
                Fix((LandKind)reader.ReadByte(), new Area(reader.ReadUInt16(), reader.ReadUInt16(), reader.ReadUInt16(), reader.ReadUInt16()));
        }

        /// <summary>
        /// What a Guest must know of the World before its first Chunk: width, height, where the sky begins, the lowest
        /// ground and the fixed places. The Host sends it once to everybody who joins.
        /// </summary>
        public byte[] PackFacts()
        {
            using var facts = new MemoryStream();
            using var writer = new BinaryWriter(facts);
            writer.Write((ushort)Width);
            writer.Write((ushort)Height);
            writer.Write((ushort)SkyFrom);
            WriteLands(writer);
            return facts.ToArray();
        }

        /// <summary>
        /// On a Guest's PC: the World those facts are about, still full of air. Throws InvalidDataException if there can
        /// be no such World.
        /// </summary>
        public static World FromFacts(byte[] facts)
        {
            if (facts == null)
                throw new ArgumentNullException(nameof(facts));
            using var reader = new BinaryReader(new MemoryStream(facts));
            try
            {
                int width = reader.ReadUInt16(), height = reader.ReadUInt16(), sky = reader.ReadUInt16();
                if (!CanBe(width, height))
                    throw new InvalidDataException($"There is no World of {width} x {height}.");
                var world = new World(width, height) { SkyFrom = sky };
                world.ReadLands(reader);
                if (reader.BaseStream.Position != facts.Length)
                    throw new InvalidDataException("There is more behind the facts about a World.");
                return world;
            }
            catch (Exception wrong) when (wrong is ArgumentException or EndOfStreamException)
            {
                throw new InvalidDataException("These are no facts about a World: " + wrong.Message, wrong);
            }
        }

        /// <summary>Whether the constructor would take this size.</summary>
        internal static bool CanBe(int width, int height) => width >= 1 && width <= ushort.MaxValue
            && height >= 1 && height <= ushort.MaxValue && (long)width * height <= MostBlocks;

        public bool Contains(Spot spot) => spot.X >= 0 && spot.X < Width && spot.Y >= 0 && spot.Y < Height;

        /// <summary>
        /// What is at a Spot. Reading outside the World gives Frame, so nobody has to look at the edges first.
        /// Writing there throws: ask Contains before using a Spot that came from another PC.
        /// </summary>
        public Block this[Spot spot]
        {
            get => Contains(spot) ? blocks[IndexOf(spot)] : new Block(BlockKind.Frame);
            set
            {
                if (!Contains(spot))
                    throw new ArgumentOutOfRangeException(nameof(spot), spot, "Outside the World.");
                int index = IndexOf(spot);
                if (blocks[index] == value)
                    return;
                int chunk = IndexOf(Chunk.Of(spot));
                moment?.Keep(chunk);
                blocks[index] = value;
                versions[chunk]++;
            }
        }

        /// <summary>Every Chunk, those at the right and top edges too, which may be only partly inside.</summary>
        public IEnumerable<Chunk> Chunks
        {
            get
            {
                for (int y = 0; y < chunksHigh; y++)
                    for (int x = 0; x < chunksWide; x++)
                        yield return new Chunk(x, y);
            }
        }

        /// <summary>
        /// A number above 0 that changes whenever anything in the Chunk does. Colliders, pictures, light and saving
        /// each remember the last one they worked with, and work again when it is another.
        /// </summary>
        public int VersionOf(Chunk chunk) => versions[IndexOf(chunk)];

        /// <summary>
        /// The Chunk as bytes, to be sent to a Guest or written to a file. They hold their own place, so they cannot
        /// be unpacked at a wrong one.
        /// </summary>
        public byte[] Pack(Chunk chunk)
        {
            int index = IndexOf(chunk); // Throws outside the World.
            var copy = new Block[Chunk.Size * Chunk.Size];
            CopyOut(index, copy);
            return PackedChunk.Write(this, index, copy);
        }

        /// <summary>
        /// Puts a packed Chunk in its place and says which it was. Throws InvalidDataException, and changes nothing,
        /// if the bytes are damaged, belong to a World of another size or were made by a newer game.
        /// </summary>
        public Chunk Unpack(byte[] packed) => PackedChunk.Read(this, packed);

        /// <summary>The same, and refused in the same way too if the bytes are of another Chunk than this.</summary>
        public void Unpack(byte[] packed, Chunk chunk) => PackedChunk.Read(this, packed, chunk);

        internal int ChunkCount => versions.Length;
        internal int VersionAt(int chunk) => versions[chunk];
        internal Chunk ChunkAt(int chunk) => new Chunk(chunk % chunksWide, chunk / chunksWide);

        /// <summary>Until it is null again, this one hears of every Chunk before it changes.</summary>
        internal void Hold(WorldMoment by)
        {
            if (by != null && moment != null)
                throw new InvalidOperationException("Another save is copying this World.");
            moment = by;
        }

        /// <summary>The Blocks of one Chunk, row by row from below. What is outside the World is Frame.</summary>
        internal void CopyOut(int chunk, Block[] into)
        {
            Spot corner = ChunkAt(chunk).Corner;
            int wide = Math.Min(Chunk.Size, Width - corner.X), high = Math.Min(Chunk.Size, Height - corner.Y);
            if (wide < Chunk.Size || high < Chunk.Size)
                Array.Fill(into, new Block(BlockKind.Frame));
            for (int y = 0; y < high; y++)
                Array.Copy(blocks, (corner.Y + y) * Width + corner.X, into, y * Chunk.Size, wide);
        }

        private int IndexOf(Spot spot) => spot.Y * Width + spot.X;

        private int IndexOf(Chunk chunk) => chunk.X >= 0 && chunk.X < chunksWide && chunk.Y >= 0 && chunk.Y < chunksHigh
            ? chunk.Y * chunksWide + chunk.X
            : throw new ArgumentOutOfRangeException(nameof(chunk), chunk, "Outside the World.");
    }
}
