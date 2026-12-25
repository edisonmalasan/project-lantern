using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>A candle's flame on one side of a Block.</summary>
    public readonly struct StuckFlame
    {
        public readonly Spot Spot;
        public readonly CellSide Side;
        /// <summary>Who threw it.</summary>
        public readonly int Player;
        /// <summary>When it goes out, on the clock of the PC that holds it.</summary>
        public readonly double Until;

        /// <summary>
        /// Only on the Host: who threw it has left, and whoever has their number now has nothing to do with it.
        /// </summary>
        public readonly bool OwnerHasLeft;

        public StuckFlame(Spot spot, CellSide side, int player, double until, bool ownerHasLeft = false)
        {
            OwnerHasLeft = ownerHasLeft;
            Spot = spot;
            Side = side;
            Player = player;
            Until = until;
        }

        /// <summary>What it lights with, from the Spot in front of its side.</summary>
        public LightSource LightIn(World world) => LightSource.Round(Side switch
        {
            CellSide.Left => new Spot(Spot.X - 1, Spot.Y),
            CellSide.Right => new Spot(Spot.X + 1, Spot.Y),
            CellSide.Bottom => new Spot(Spot.X, Spot.Y - 1),
            CellSide.Top => new Spot(Spot.X, Spot.Y + 1),
            _ => BeforeTheSlope(world)
        }, StuckFlames.LightBlocks);

        /// <summary>Its middle, a little off its side, so that it sees past its own Block.</summary>
        public (float X, float Y) Middle(World world)
        {
            CellSide side = Side;
            CellShape.Side edge = Array.Find(CellShape.Of(world[Spot].Shape).Sides, one => one.Name == side);
            double across = edge.ToX - edge.X, up = edge.ToY - edge.Y, off = 0.25 / Math.Sqrt(across * across + up * up);
            return ((float)(Spot.X + (edge.X + edge.ToX) / 2 + up * off), (float)(Spot.Y + (edge.Y + edge.ToY) / 2 - across * off));
        }

        // A slope is solid for light, so what shone from its own Spot would be nearly gone at once. Its face looks up
        // or down, and to one side; if both of those Spots are solid, it shines from its own after all.
        private Spot BeforeTheSlope(World world)
        {
            BlockShape shape = world[Spot].Shape;
            int up = shape == BlockShape.RisesRight || shape == BlockShape.RisesLeft ? 1 : -1;
            int across = shape == BlockShape.RisesLeft || shape == BlockShape.CeilingRisesRight ? 1 : -1;
            var above = new Spot(Spot.X, Spot.Y + up);
            var beside = new Spot(Spot.X + across, Spot.Y);
            return !world[above].IsSolid ? above : !world[beside].IsSolid ? beside : Spot;
        }
    }

    /// <summary>
    /// The candle's flames that are stuck to Blocks (docs/sandbox/first-weapons.md, section 5). The Host keeps the list;
    /// every PC lights its own picture from it, so light itself is never sent. They are not saved with the World.
    /// </summary>
    public sealed class StuckFlames
    {
        public const int EachPlayer = 3, LightBlocks = 5;
        public const double Burns = 120;

        // Count, then for each: the Spot, the side, who threw it and the seconds it has left.
        private const int CountSize = 4, EntrySize = 4 + 4 + 1 + 4 + 4;

        private readonly List<StuckFlame> flames = new List<StuckFlame>();

        /// <summary>The next to go out comes first.</summary>
        public IReadOnlyList<StuckFlame> All => flames;

        /// <summary>
        /// The one that burns on this side of this Block now, if there is one. The Block may have changed since the last
        /// Prune.
        /// </summary>
        public StuckFlame? Of(World world, Spot spot, CellSide side, double now)
        {
            int there = flames.FindIndex(one => one.Spot == spot && one.Side == side && now < one.Until);
            return there >= 0 && Holds(world, spot, side) ? flames[there] : (StuckFlame?)null;
        }

        /// <summary>This player has left. Theirs burn on, and are nobody's.</summary>
        public void Forget(int player)
        {
            for (int i = 0; i < flames.Count; i++)
                if (flames[i].Player == player)
                    flames[i] = new StuckFlame(flames[i].Spot, flames[i].Side, player, flames[i].Until, ownerHasLeft: true);
        }

        /// <summary>It has leapt.</summary>
        public void Remove(Spot spot, CellSide side) => flames.RemoveAll(one => one.Spot == spot && one.Side == side);

        /// <summary>
        /// A flame meets this side of this Block. False if nothing can stick there. A side that has one already keeps it,
        /// whoever threw it, and it burns as if new.
        /// </summary>
        public bool Stick(World world, int player, Spot spot, CellSide side, double now)
        {
            if (!Holds(world, spot, side))
                return false;
            int there = flames.FindIndex(one => one.Spot == spot && one.Side == side);
            bool ownerHasLeft = there >= 0 && flames[there].OwnerHasLeft;
            if (there >= 0)
            {
                player = flames[there].Player;
                flames.RemoveAt(there);
            }
            else if (flames.Count(one => one.Player == player && !one.OwnerHasLeft) >= EachPlayer)
                flames.RemoveAt(flames.FindIndex(one => one.Player == player && !one.OwnerHasLeft));
            // Time only goes on, so the newest is also the last to go out.
            flames.Add(new StuckFlame(spot, side, player, now + Burns, ownerHasLeft));
            return true;
        }

        /// <summary>Puts out what has burned long enough and what has lost its Block. True if any went out.</summary>
        public bool Prune(World world, double now) =>
            flames.RemoveAll(one => now >= one.Until || !Holds(world, one.Spot, one.Side)) > 0;

        /// <summary>A restart, and the World closing.</summary>
        public void Clear() => flames.Clear();

        /// <summary>For somebody who joins late: each flame with the time it has left.</summary>
        public byte[] Pack(double now)
        {
            StuckFlame[] burning = flames.Where(one => (float)(one.Until - now) > 0f).ToArray();
            var bytes = new MemoryStream();
            using (var writer = new BinaryWriter(bytes))
            {
                writer.Write(burning.Length);
                foreach (StuckFlame one in burning)
                {
                    writer.Write(one.Spot.X);
                    writer.Write(one.Spot.Y);
                    writer.Write((byte)one.Side);
                    writer.Write(one.Player);
                    writer.Write((float)Math.Min(Burns, one.Until - now));
                }
            }
            return bytes.ToArray();
        }

        /// <summary>Throws InvalidDataException if it is not such a list.</summary>
        public static StuckFlames Unpack(byte[] bytes, double now)
        {
            if (bytes == null || bytes.Length < CountSize)
                throw Damaged();
            using var reader = new BinaryReader(new MemoryStream(bytes));
            // The length must fit the count before anything is made of it.
            int count = reader.ReadInt32();
            if (count < 0 || bytes.Length - CountSize != (long)count * EntrySize)
                throw Damaged();

            var read = new StuckFlames();
            var sides = new HashSet<(Spot, CellSide)>();
            for (int i = 0; i < count; i++)
            {
                var spot = new Spot(reader.ReadInt32(), reader.ReadInt32());
                var side = (CellSide)reader.ReadByte();
                int player = reader.ReadInt32();
                float left = reader.ReadSingle();
                if (side > CellSide.Slope || !(left > 0f && left <= Burns) || !sides.Add((spot, side)))
                    throw Damaged();
                read.flames.Add(new StuckFlame(spot, side, player, now + left));
            }
            return read;
        }

        private static InvalidDataException Damaged() => new InvalidDataException("This list of flames is damaged.");

        private static bool Holds(World world, Spot spot, CellSide side)
        {
            Block block = world[spot];
            return world.Contains(spot) && block.CarriesFeet && block.Shape != BlockShape.Platform
                && CellShape.Of(block.Shape).Sides.Any(edge => edge.Name == side);
        }
    }
}
