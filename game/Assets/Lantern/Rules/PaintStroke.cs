using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    // One window on the wire. In memory each Spot occurs once, in the order the pot runs out.
    internal sealed class PaintStroke
    {
        public const int Across = 11;
        public readonly Spot[] Spots;
        public readonly PaintSide Side;
        public readonly byte Colour;
        private readonly Spot corner;
        private readonly int width, height;

        public PaintStroke(IEnumerable<Spot> spots, PaintSide side, byte colour)
        {
            Spots = spots.Distinct().OrderBy(at => at.Y).ThenBy(at => at.X).ToArray();
            if (Spots.Length == 0 || side > PaintSide.Wall || colour > Block.LastColour)
                throw new ArgumentException("A stroke needs ground, a side and a known colour.");
            Side = side;
            Colour = colour;
            corner = new Spot(Spots.Min(at => at.X), Spots[0].Y);
            width = Spots.Max(at => at.X) - corner.X + 1;
            height = Spots[Spots.Length - 1].Y - corner.Y + 1;
            if (width > Across || height > Across)
                throw new ArgumentException("The stroke is wider than a player's reach.");
        }

        public byte On(Block block) => Side == PaintSide.Block ? block.Paint : block.WallPaint;

        // A colour alone can never restore a surface that went away while the stroke travelled.
        public Block Over(Block block) => !Painting.Takes(block, Side) ? block
            : Side == PaintSide.Block ? block.Painted(Colour) : block.WallPainted(Colour);

        public void Write(BinaryWriter writer)
        {
            Messages.Write(writer, corner);
            writer.Write((byte)width);
            writer.Write((byte)height);
            writer.Write((byte)Side);
            writer.Write(Colour);
            WriteBits(writer, width * height, Spots.Select(at => (at.Y - corner.Y) * width + at.X - corner.X));
        }

        public static PaintStroke Read(BinaryReader reader, World world)
        {
            Spot start = Messages.ReadSpot(reader);
            int w = Messages.ReadUpTo(reader, Across), h = Messages.ReadUpTo(reader, Across);
            if (w == 0 || h == 0)
                throw new InvalidDataException("An empty paint window.");
            var side = (PaintSide)Messages.ReadUpTo(reader, (int)PaintSide.Wall);
            byte colour = Messages.ReadUpTo(reader, Block.LastColour);
            bool[] bits = ReadBits(reader, w * h);
            var spots = new List<Spot>();
            for (int i = 0; i < bits.Length; i++)
                if (bits[i])
                {
                    var at = new Spot(start.X + i % w, start.Y + i / w);
                    if (!world.Contains(at))
                        throw new InvalidDataException("A stroke outside the World.");
                    spots.Add(at);
                }
            return new PaintStroke(spots, side, colour);
        }

        // The reply packs just the Spots asked for, skipping holes in the window.
        public void WriteResult(BinaryWriter writer, World world)
        {
            WriteBits(writer, Spots.Length, Enumerable.Range(0, Spots.Length).Where(i => On(world[Spots[i]]) == Colour));
            foreach (Spot at in Spots)
                if (On(world[at]) != Colour)
                    Messages.Write(writer, world[at]);
        }

        public Block?[] ReadResult(BinaryReader reader)
        {
            bool[] same = ReadBits(reader, Spots.Length);
            var blocks = new Block?[Spots.Length];
            for (int i = 0; i < same.Length; i++)
                if (!same[i])
                    blocks[i] = Messages.ReadBlock(reader);
            return blocks;
        }

        private static void WriteBits(BinaryWriter writer, int count, IEnumerable<int> set)
        {
            var bits = new byte[(count + 7) / 8];
            foreach (int i in set)
                bits[i / 8] |= (byte)(1 << (i % 8));
            writer.Write(bits);
        }

        private static bool[] ReadBits(BinaryReader reader, int count)
        {
            var bits = new bool[count];
            for (int i = 0; i < count; i += 8)
            {
                int part = reader.ReadByte();
                for (int j = i; j < count && j < i + 8; j++, part >>= 1)
                    bits[j] = (part & 1) != 0;
                if (part != 0)
                    throw new InvalidDataException("Extra bits after the last Spot.");
            }
            return bits;
        }
    }
}
