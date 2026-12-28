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
        // What a Spot is to the Block beside it: a kind of Block (above 0), or one of these. Sky is air with no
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

        private int At(Spot spot, CellSide side, out (float From, float To) cover)
        {
            cover = (0, 1);
            if (!world.Contains(spot) || has != null && !has(Chunk.Of(spot)))
                return Unknown;
            Block block = world[spot];
            if (IsWhole(block))
                return (int)block.Kind;
            cover = default;
            if (block.Kind == BlockKind.None)
                return block.Wall == WallKind.None ? Sky : Open;
            if (block.IsOff)
                return Open;
            if (block.Shape == BlockShape.Platform)
                return Board;
            cover = look.Of(block.Shape).Covers[(int)side];
            return (int)block.Kind;
        }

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
            PlainLook.Profile profile = look.Of(block.Shape);
            int kind = (int)block.Kind;
            int above = At(new Spot(spot.X, spot.Y + 1), CellSide.Bottom, out var up);
            At(new Spot(spot.X, spot.Y - 1), CellSide.Top, out var down);
            int left = At(new Spot(spot.X - 1, spot.Y), CellSide.Right, out var west);
            At(new Spot(spot.X + 1, spot.Y), CellSide.Left, out var east);
            bool isGrown = above == Sky;
            bool bare = its.IsGrass && !isGrown;

            // All coordinates are local to this Block until clipping is done.
            void Add(LookShape part)
            {
                if (profile == null)
                    into.Blocks.Add(part.Moved(x, y));
                else
                    Clip(into, part, profile.Fill, x, y);
            }

            // The exposed face of a cut Block need not lie on the boundary of its Spot.
            void Strip(CellSide side, float from, float to, float width, uint colour, bool band = false)
            {
                if (from >= to || width <= 0 || colour == 0)
                    return;
                switch (side)
                {
                    case CellSide.Top: Add(LookShape.Box(from, 1 - width, to, 1, colour)); break;
                    case CellSide.Bottom: Add(LookShape.Box(from, 0, to, width, colour)); break;
                    case CellSide.Left: Add(LookShape.Box(0, from, width, to, colour)); break;
                    case CellSide.Right: Add(LookShape.Box(1 - width, from, 1, to, colour)); break;
                    default:
                        float rise = profile.RightY - profile.LeftY;
                        float a = profile.LeftY + from * rise, b = profile.LeftY + to * rise;
                        float dy = width * (rise == 0 || band ? 1 : look.SlopeScale) * (profile.IsTop ? -1 : 1);
                        Add(LookShape.Four((from, a), (to, b), (to, b + dy), (from, a + dy), colour));
                        break;
                }
            }

            void Top(CellSide side, float from, float to)
            {
                if (isGrown && its.BandHeight > 0)
                    Strip(side, from, to, its.BandHeight, its.Band, band: true);
                uint colour = bare ? its.BareTop : its.Top;
                if (bare ? its.BareBroken : its.IsBroken)
                {
                    foreach (var dash in look.Broken)
                        Strip(side, Math.Max(from, dash.From), Math.Min(to, dash.To), look.TopWidth, colour);
                }
                else
                    Strip(side, from, to, look.TopWidth, colour);
            }

            void Edge(CellSide side, (float From, float To) cover, bool ink)
            {
                var own = profile == null ? (From: 0f, To: 1f) : profile.Covers[(int)side];
                void Exposed(float from, float to)
                {
                    if (from >= to)
                        return;
                    if (ink)
                        Strip(side, from, to, look.InkWidth, look.Ink);
                    else if (side == CellSide.Top)
                        Top(side, from, to);
                    else if (side == CellSide.Bottom)
                        Strip(side, from, to, look.BottomWidth, its.Bottom);
                }
                Exposed(own.From, Math.Min(own.To, cover.From));
                Exposed(Math.Max(own.From, cover.To), own.To);
            }

            void Crack(CellSide side, (float From, float To) cover)
            {
                var own = profile == null ? (From: 0f, To: 1f) : profile.Covers[(int)side];
                Strip(side, Math.Max(own.From, cover.From), Math.Min(own.To, cover.To), look.CrackWidth, look.Crack);
            }

            into.Blocks.Add(profile == null ? LookShape.Box(x, y, x + 1, y + 1, its.Fill)
                : profile.Fill.WithColour(its.Fill).Moved(x, y));
            if (profile == null || profile.Marks)
                foreach (LookShape mark in its.Marks)
                    into.Blocks.Add(mark.Moved(x, y));
            Edge(CellSide.Top, up, false);
            if (profile != null && profile.IsTop)
                Top(CellSide.Slope, 0, 1);
            Edge(CellSide.Bottom, down, false);
            if (profile != null && !profile.IsTop)
                Strip(CellSide.Slope, 0, 1, look.BottomWidth, its.Bottom);
            if (above > 0 && above != kind)
                Crack(CellSide.Top, up);
            if (left > 0 && left != kind)
                Crack(CellSide.Left, west);
            if (!its.HasEdgeLine)
                return;
            Edge(CellSide.Top, up, true);
            if (profile != null)
                Strip(CellSide.Slope, 0, 1, look.InkWidth, look.Ink);
            Edge(CellSide.Bottom, down, true);
            Edge(CellSide.Left, west, true);
            Edge(CellSide.Right, east, true);
        }

        // Clip the strip to each clockwise edge of the fill. A dash near the tip can have five corners.
        private static void Clip(ChunkShapes into, LookShape part, LookShape fill, int x, int y)
        {
            Span<(float X, float Y)> a = stackalloc (float, float)[8];
            Span<(float X, float Y)> b = stackalloc (float, float)[8];
            int count = part.Corners;
            for (int i = 0; i < count; i++)
                a[i] = part.Corner(i);
            for (int edge = 0; edge < fill.Corners; edge++)
            {
                var start = fill.Corner(edge);
                var end = fill.Corner((edge + 1) % fill.Corners);
                float Inside((float X, float Y) p) =>
                    (end.Y - start.Y) * (p.X - start.X) - (end.X - start.X) * (p.Y - start.Y);
                int next = 0;
                var old = a[count - 1];
                float before = Inside(old);
                for (int i = 0; i < count; i++)
                {
                    var p = a[i];
                    float now = Inside(p);
                    if (before * now < 0)
                    {
                        float t = before / (before - now);
                        b[next++] = (old.X + t * (p.X - old.X), old.Y + t * (p.Y - old.Y));
                    }
                    if (now >= 0)
                        b[next++] = p;
                    old = p;
                    before = now;
                }
                if (next < 3)
                    return;
                count = next;
                var swap = a;
                a = b;
                b = swap;
            }
            if (count == 4)
                into.Blocks.Add(LookShape.Four(a[0], a[1], a[2], a[3], part.Colour).Moved(x, y));
            else
                for (int i = 2; i < count; i++)
                    into.Blocks.Add(LookShape.Three(a[0], a[i - 1], a[i], part.Colour).Moved(x, y));
        }

        private void PaintBoard(ChunkShapes into, Spot spot, int x, int y)
        {
            PlainLook.BoardLook board = look.Board;
            int left = At(new Spot(spot.X - 1, spot.Y), CellSide.Right, out _);
            int right = At(new Spot(spot.X + 1, spot.Y), CellSide.Left, out _);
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
            foreach (LookShape part in it.IsOpen ? its.OpenShapes ?? its.Shapes : its.Shapes)
                (its.IsBehind ? into.Behind : into.Objects).Add(part.Moved(x, y, stretch));
        }
    }
}
