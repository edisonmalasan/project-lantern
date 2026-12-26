using System;

namespace Lantern.Rules
{
    /// <summary>
    /// Turns a Chunk into coloured shapes: its back walls, its Blocks with their edges, and the objects whose lowest left
    /// Spot lies in it. A Block asks its neighbours for its edges, also over the Chunk's border. How bright anything is,
    /// and how deep ground sinks into the dark, is the light picture's to say.
    /// </summary>
    public sealed class ChunkPainter
    {
        // What a Spot is to the Block beside it: a kind of whole Block (above 0), or one of these. Sky is air with no
        // back wall.
        private const int Open = 0, Board = -1, Unknown = -2, Sky = -3;

        private readonly PlainLook look;
        private readonly World world;
        private readonly WorldObjects objects;
        private readonly Func<Chunk, bool> has;

        /// <summary>has: ArrivedChunks.Has on a Guest's PC, null on the Host's, where all ground is there.</summary>
        public ChunkPainter(PlainLook look, World world, WorldObjects objects, Func<Chunk, bool> has = null)
        {
            this.look = look ?? throw new ArgumentNullException(nameof(look));
            this.world = world ?? throw new ArgumentNullException(nameof(world));
            this.objects = objects ?? throw new ArgumentNullException(nameof(objects));
            this.has = has;
        }

        /// <summary>into is cleared first.</summary>
        public void Paint(Chunk chunk, ChunkShapes into)
        {
            into.Clear();
            Spot corner = chunk.Corner;
            for (int y = 0; y < Chunk.Size; y++)
                for (int x = 0; x < Chunk.Size; x++)
                {
                    var spot = new Spot(corner.X + x, corner.Y + y);
                    if (!world.Contains(spot))
                        continue;
                    Block block = world[spot];
                    if (block.Wall != WallKind.None && !IsWhole(block))
                    {
                        int start = into.Walls.Count;
                        PaintWall(into, block.Wall, x, y);
                        if (block.Wall == WallKind.BuiltTimber)
                            Brown(into.Walls, start);
                    }
                    if (block.Kind != BlockKind.None && !block.IsOff)
                    {
                        int start = into.Blocks.Count;
                        PaintBlock(into, block, spot, x, y);
                        if (block.Shape == BlockShape.Platform || block.Kind is BlockKind.Silt or BlockKind.BrassOre
                            or BlockKind.Timber or BlockKind.HouseTimber)
                            Brown(into.Blocks, start);
                    }
                    WorldObject it = objects[spot];
                    if (it != null && it.Spot == spot)
                    {
                        int front = into.Objects.Count, behind = into.Behind.Count;
                        PaintObject(into, it, x, y);
                        Brown(into.Objects, front);
                        Brown(into.Behind, behind);
                    }
                }
        }

        private static void Brown(System.Collections.Generic.List<LookShape> shapes, int start)
        {
            for (int i = start; i < shapes.Count; i++)
                shapes[i] = shapes[i].Brown();
        }

        private static bool IsWhole(Block block) => block.Kind != BlockKind.None && !block.IsOff && block.Shape == BlockShape.Full;

        private int At(Spot spot)
        {
            if (!world.Contains(spot) || has != null && !has(Chunk.Of(spot)))
                return Unknown;
            Block block = world[spot];
            if (IsWhole(block))
                return (int)block.Kind;
            if (block.Kind == BlockKind.None)
                return block.Wall == WallKind.None ? Sky : Open;
            return !block.IsOff && block.Shape == BlockShape.Platform ? Board : Open;
        }

        private static bool IsOpen(int beside) => beside == Open || beside == Board || beside == Sky;

        private void PaintWall(ChunkShapes into, WallKind kind, int x, int y)
        {
            PlainLook.WallLook wall = look.Of(kind);
            into.Walls.Add(LookShape.Box(x, y, x + 1, y + 1, wall.Fill));
            foreach (LookShape seam in wall.Seams)
                into.Walls.Add(seam.Moved(x, y));
        }

        private void PaintBlock(ChunkShapes into, Block block, Spot spot, int x, int y)
        {
            if (block.Shape == BlockShape.Platform)
            {
                PaintBoard(into, spot, x, y);
                return;
            }
            PlainLook.BlockLook its = look.Of(block.Kind);
            float right = x + 1, top = y + 1;
            if (block.Shape != BlockShape.Full)
            {
                // The sheet has no slopes yet: their fill alone.
                (float, float) lowerLeft = (x, y), upperLeft = (x, top), upperRight = (right, top), lowerRight = (right, y);
                into.Blocks.Add(block.Shape switch
                {
                    BlockShape.RisesRight => LookShape.Three(lowerLeft, upperRight, lowerRight, its.Fill),
                    BlockShape.RisesLeft => LookShape.Three(lowerLeft, upperLeft, lowerRight, its.Fill),
                    BlockShape.CeilingRisesRight => LookShape.Three(lowerLeft, upperLeft, upperRight, its.Fill),
                    BlockShape.CeilingRisesLeft => LookShape.Three(upperLeft, upperRight, lowerRight, its.Fill),
                    _ => LookShape.Box(x, y, right, y + 0.5f, its.Fill)
                });
                return;
            }

            int kind = (int)block.Kind;
            int above = At(new Spot(spot.X, spot.Y + 1)), below = At(new Spot(spot.X, spot.Y - 1));
            int left = At(new Spot(spot.X - 1, spot.Y)), beside = At(new Spot(spot.X + 1, spot.Y));
            bool openUp = IsOpen(above), openDown = IsOpen(below), openLeft = IsOpen(left), openRight = IsOpen(beside);
            // Grass grows under the sky only (docs/design-system/turf.md), so a dug hole stays bare.
            bool isGrown = above == Sky;

            into.Blocks.Add(LookShape.Box(x, y, right, top, its.Fill));
            if (isGrown && its.BandHeight > 0)
                into.Blocks.Add(LookShape.Box(x, top - its.BandHeight, right, top, its.Band));
            foreach (LookShape mark in its.Marks)
                into.Blocks.Add(mark.Moved(x, y));
            if (its.IsGrass ? isGrown : openUp)
            {
                if (its.IsBroken)
                    foreach ((float from, float to) in look.Broken)
                        into.Blocks.Add(LookShape.Box(x + from, top - look.TopWidth, x + to, top, its.Top));
                else
                    into.Blocks.Add(LookShape.Box(x, top - look.TopWidth, right, top, its.Top));
            }
            if (openDown)
                into.Blocks.Add(LookShape.Box(x, y, right, y + look.BottomWidth, its.Bottom));
            // Where two kinds meet, the lower one and the one on the right draw the crack.
            if (above > 0 && above != kind)
                into.Blocks.Add(LookShape.Box(x, top - look.CrackWidth, right, top, look.Crack));
            if (left > 0 && left != kind)
                into.Blocks.Add(LookShape.Box(x, y, x + look.CrackWidth, top, look.Crack));
            if (!its.HasEdgeLine)
                return;
            float ink = look.InkWidth;
            if (openUp)
                into.Blocks.Add(LookShape.Box(x, top - ink, right, top, look.Ink));
            if (openDown)
                into.Blocks.Add(LookShape.Box(x, y, right, y + ink, look.Ink));
            if (openLeft)
                into.Blocks.Add(LookShape.Box(x, y, x + ink, top, look.Ink));
            if (openRight)
                into.Blocks.Add(LookShape.Box(right - ink, y, right, top, look.Ink));
        }

        private void PaintBoard(ChunkShapes into, Spot spot, int x, int y)
        {
            PlainLook.BoardLook board = look.Board;
            int left = At(new Spot(spot.X - 1, spot.Y)), right = At(new Spot(spot.X + 1, spot.Y));
            bool endsLeft = left != Board && left != Unknown, endsRight = right != Board && right != Unknown;
            foreach (LookShape part in board.Beam)
                into.Blocks.Add(part.Moved(x, y));
            if (endsLeft)
                foreach (LookShape part in board.AtTheLeftEnd)
                    into.Blocks.Add(part.Moved(x, y));
            if (endsRight)
                foreach (LookShape part in board.AtTheRightEnd)
                    into.Blocks.Add(part.Moved(x, y));
            if (!board.HasEdgeLine)
                return;
            float ink = look.InkWidth, top = y + 1, bottom = top - board.Height;
            into.Blocks.Add(LookShape.Box(x, top - ink, x + 1, top, look.Ink));
            into.Blocks.Add(LookShape.Box(x, bottom, x + 1, bottom + ink, look.Ink));
            if (endsLeft)
                into.Blocks.Add(LookShape.Box(x, bottom, x + ink, top, look.Ink));
            if (endsRight)
                into.Blocks.Add(LookShape.Box(x + 1 - ink, bottom, x + 1, top, look.Ink));
        }

        private void PaintObject(ChunkShapes into, WorldObject it, int x, int y)
        {
            PlainLook.ObjectLook its = look.Of(it.Kind);
            if (its == null)
                return;
            // A tree that is lower or higher than drawn is squashed or stretched.
            float stretch = it.Type.IsAsHighAsMade ? it.Height / its.Height : 1;
            foreach (LookShape part in its.Shapes)
                (its.IsBehind ? into.Behind : into.Objects).Add(part.Moved(x, y, stretch));
        }
    }
}
