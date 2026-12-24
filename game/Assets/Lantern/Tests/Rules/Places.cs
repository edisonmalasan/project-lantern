using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>What a player's body may stand in, worked out here once more and in the plainest way, so that the rules are not asked about themselves.</summary>
    internal static class Places
    {
        public const float Wide = 0.8f, High = 1.8f;

        /// <summary>A player who stands on the bottom of this Spot, in its middle.</summary>
        public static Body Standing(int x, int y) => new Body(x + 0.5f, y + High / 2f, Wide, High);

        public static Spot Feet(Body body) => new Spot((int)Math.Floor(body.X), (int)Math.Floor(body.Y - body.Height / 2f + 0.05f));

        public static bool IsWall(World world, WorldObjects objects, Spot spot)
        {
            Block block = world[spot];
            bool isShut = objects?[spot] is WorldObject there && there.Kind == ObjectKind.Door && !there.IsOpen;
            return isShut || block.Kind != BlockKind.None && !block.IsOff && block.Shape != BlockShape.Platform;
        }

        /// <summary>Two Spots high is what a player needs.</summary>
        public static bool HasRoom(World world, WorldObjects objects, Spot feet) =>
            !IsWall(world, objects, feet) && !IsWall(world, objects, new Spot(feet.X, feet.Y + 1));

        public static bool CanGoOn(World world, WorldObjects objects, Spot feet) =>
            new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }.Select(side => new Spot(feet.X + side.Item1, feet.Y + side.Item2))
                .Any(beside => HasRoom(world, objects, beside)
                    || world.Contains(beside) && world[beside].Kind != BlockKind.Frame && IsWall(world, null, beside));

        /// <summary>How many Spots one falls from there until something carries. The World stands on Frame.</summary>
        public static int Drop(World world, Spot feet)
        {
            int drop = 0;
            while (world[new Spot(feet.X, feet.Y - 1 - drop)] is Block below && (below.Kind == BlockKind.None || below.IsOff))
                drop++;
            return drop;
        }

        public static bool IsGood(World world, WorldObjects objects, Spot feet) =>
            HasRoom(world, objects, feet) && Drop(world, feet) <= 3 && CanGoOn(world, objects, feet);

        public static float Away(Spot a, Spot b) => MathF.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

        /// <summary>All stone, with these Spots free.</summary>
        public static World Solid(int width, int height)
        {
            var world = new World(width, height);
            Fill(world, 0, 0, width - 1, height - 1, new Block(BlockKind.Stone));
            return world;
        }

        public static void Fill(World world, int left, int bottom, int right, int top, Block block)
        {
            for (int y = bottom; y <= top; y++)
                for (int x = left; x <= right; x++)
                    world[new Spot(x, y)] = block;
        }
    }
}
