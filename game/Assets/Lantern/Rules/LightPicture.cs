using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>A player whose own light shines in the picture, a friend or yourself.</summary>
    public readonly struct ShiningPlayer
    {
        public readonly int Id;
        public readonly Body Body;
        /// <summary>The Light they hold, and the most they can: the more, the further they shine.</summary>
        public readonly int Light, MostLight;

        public readonly bool Fused;
        public float Reach => LightSource.Spirit(default, Light, MostLight, Fused).Reach;

        /// <summary>Round Eyes measures from centre to centre, after the Spare Fuse.</summary>
        public bool InOutlineRange(Body mob) => Body.IsWithin(Reach * 4 / 3, mob.X, mob.Y);

        public ShiningPlayer(int id, Body body, int light, int mostLight, bool fused = false)
        {
            Id = id;
            Body = body;
            Light = light;
            MostLight = mostLight;
            Fused = fused;
        }
    }

    /// <summary>
    /// How the light falls on what one PC sees. Darkness is one byte per cell. For colour, Day and Lamp are how strong
    /// each is there, 255 as strong as it gets; Brightness says what colour the two make. Deep is how much of the ink
    /// ground has sunk into, for Blocks only. The light itself is Light's: nothing here works it out a second time.
    ///
    /// The rectangle is larger than the view and moves only when the view reaches its edge, and what a cell shows never
    /// hangs on where the rectangle is. One for each World.
    /// </summary>
    public sealed class LightPicture
    {
        /// <summary>How many cells the view can move before the rectangle does.</summary>
        public const int Around = 8;
        /// <summary>A player's light leaves its cell when their middle is this far beyond it, in Blocks.</summary>
        public const float Stick = 0.25f;

        // Ground sinks into ink from this far from the air, over so many Blocks more, and no further than this.
        private const float SinkFrom = 1f, SinkOver = 2.8f, MostSunk = 0.74f;
        // No ground with air further off than this many cells is less sunk than any other.
        private const int Reach = 3;

        private readonly World world;
        private readonly Func<Chunk, bool> has;
        private readonly Light light;
        private readonly List<LightSource> shining = new List<LightSource>();
        // The cell each player shines from.
        private Dictionary<int, Spot> held = new Dictionary<int, Spot>(), before = new Dictionary<int, Spot>();

        // Unknown ground hides the air like a whole Block but must be redrawn even if solid stone arrives.
        private enum Ground : byte { Unknown, Air, Solid, Frame }
        private Ground[] ground = Array.Empty<Ground>();
        private readonly List<(Chunk Chunk, int Version, bool There)> seen = new List<(Chunk, int, bool)>();

        /// <summary>has: ArrivedChunks.Has on a Guest's PC, null on the Host's.</summary>
        public LightPicture(World world, Func<Chunk, bool> has = null)
        {
            this.world = world ?? throw new ArgumentNullException(nameof(world));
            this.has = has;
            light = new Light(world, world.SkyFrom, has: has);
        }

        /// <summary>The lowest cell on the left of the rectangle.</summary>
        public Spot Corner { get; private set; }

        public int Width { get; private set; }
        public int Height { get; private set; }

        /// <summary>
        /// Day, Lamp and Deep of each cell, row by row from the lowest. Only the first Width x Height x 3 bytes count.
        /// Ground that has not come, and what is outside the World, reads 0, 0, 255: all ink.
        /// </summary>
        public byte[] Cells { get; private set; } = new byte[0];

        /// <summary>One byte per cell in the same order. 255 in darkness, 0 in full day or lamp light.
        /// The colour blend and the depth of solid ground need the separate channels in Cells.</summary>
        public byte[] Darkness { get; private set; } = Array.Empty<byte>();

        /// <summary>How many Spots the last Update had Light work out again.</summary>
        public int WorkedOut => light.WorkedOut;

        public (byte Day, byte Lamp, byte Deep) this[Spot spot]
        {
            get
            {
                int x = spot.X - Corner.X, y = spot.Y - Corner.Y;
                if (x < 0 || x >= Width || y < 0 || y >= Height)
                    throw new ArgumentOutOfRangeException(nameof(spot), spot, "Not in the rectangle.");
                int at = (y * Width + x) * 3;
                return (Cells[at], Cells[at + 1], Cells[at + 2]);
            }
        }

        /// <summary>
        /// What shines beside the players: the World's lit lamps, the flames that stick to Blocks and the Porch Lights
        /// that hang (WorldGuest.Flames and HungLamps).
        /// </summary>
        public static IEnumerable<LightSource> Lamps(World world, WorldObjects objects, StuckFlames flames = null,
            IReadOnlyList<HungLamp> hung = null)
        {
            IEnumerable<LightSource> all = objects.Lights;
            if (flames != null)
                all = all.Concat(flames.All.Select(flame => flame.LightIn(world)));
            if (hung != null)
                all = all.Concat(hung.Select(lamp => lamp.Light));
            return all;
        }

        /// <summary>
        /// Ask in every picture: it does nothing when nothing is new. daylight is how far the day reaches,
        /// WorldClock.Daylight. Returns the rectangle of cells that are not as they were, empty when none is: all of it
        /// when Corner, Width or Height changed.
        /// </summary>
        public (Spot Corner, int Width, int Height) Update(Picture view, IReadOnlyList<ShiningPlayer> players,
            IEnumerable<LightSource> lamps, int daylight)
        {
            // The view, and a cell round it, so that the shell can smooth from cell to cell up to its edge.
            int left = (int)Math.Floor(view.X - view.Width / 2) - 1, right = (int)Math.Ceiling(view.X + view.Width / 2) + 1;
            int bottom = (int)Math.Floor(view.Y - view.Height / 2) - 1, top = (int)Math.Ceiling(view.Y + view.Height / 2) + 1;
            bool moved = left < Corner.X || bottom < Corner.Y || right > Corner.X + Width || top > Corner.Y + Height;
            if (moved || Width == 0)
            {
                moved = true;
                Corner = new Spot(left - Around, bottom - Around);
                Width = (int)Math.Ceiling(view.Width) + 3 + 2 * Around;
                Height = (int)Math.Ceiling(view.Height) + 3 + 2 * Around;
                if (Cells.Length < Width * Height * 3)
                {
                    Cells = new byte[Width * Height * 3];
                    Darkness = new byte[Width * Height];
                    Array.Fill(Darkness, byte.MaxValue);
                }
            }

            Gather(players, lamps);
            (Spot Corner, int Width, int Height) lit = light.Update(Corner, Width, Height, shining, daylight);
            (Spot Corner, int Width, int Height) sunk = ReadGround(moved);

            int fromX = int.MaxValue, fromY = int.MaxValue, toX = int.MinValue, toY = int.MinValue;
            void Show((Spot Corner, int Width, int Height) part, bool depthChanged)
            {
                for (int y = Math.Max(part.Corner.Y, Corner.Y); y < Math.Min(part.Corner.Y + part.Height, Corner.Y + Height); y++)
                    for (int x = Math.Max(part.Corner.X, Corner.X); x < Math.Min(part.Corner.X + part.Width, Corner.X + Width); x++)
                    {
                        int at = ((y - Corner.Y) * Width + x - Corner.X) * 3;
                        (byte day, byte lamp, byte deep) = Of(new Spot(x, y), depthChanged, Cells[at + 2]);
                        if (Cells[at] == day && Cells[at + 1] == lamp && Cells[at + 2] == deep)
                            continue;
                        Cells[at] = day;
                        Cells[at + 1] = lamp;
                        Cells[at + 2] = deep;
                        Darkness[at / 3] = (byte)(255 - Math.Max(day, lamp));
                        fromX = Math.Min(fromX, x);
                        fromY = Math.Min(fromY, y);
                        toX = Math.Max(toX, x);
                        toY = Math.Max(toY, y);
                    }
            }

            if (moved)
            {
                Show((Corner, Width, Height), true);
                return (Corner, Width, Height);
            }
            Show(lit, false);
            Show(sunk, true);
            return fromX > toX ? default : (new Spot(fromX, fromY), toX - fromX + 1, toY - fromY + 1);
        }

        private void Gather(IReadOnlyList<ShiningPlayer> players, IEnumerable<LightSource> lamps)
        {
            shining.Clear();
            shining.AddRange(lamps);
            (held, before) = (before, held);
            held.Clear();
            for (int i = 0; i < players.Count; i++)
            {
                ShiningPlayer player = players[i];
                // Crossing a column must not shake the light between rows, or the other way round.
                Spot cell = before.TryGetValue(player.Id, out Spot previous)
                    ? new Spot(Follow(player.Body.X, previous.X), Follow(player.Body.Y, previous.Y))
                    : new Spot((int)Math.Floor(player.Body.X), (int)Math.Floor(player.Body.Y));
                held[player.Id] = cell;
                shining.Add(LightSource.Spirit(cell, player.Light, player.MostLight, player.Fused));
            }
        }

        private static int Follow(float place, int previous) =>
            Math.Abs(place - (previous + 0.5f)) <= 0.5f + Stick ? previous : (int)Math.Floor(place);

        private static Ground KindOf(Block block)
        {
            if (block.Kind == BlockKind.None || block.IsOff || block.Shape != BlockShape.Full)
                return Ground.Air;
            return block.Kind == BlockKind.Frame ? Ground.Frame : Ground.Solid;
        }

        private int GroundAt(int x, int y) => (y - Corner.Y + Reach) * (Width + 2 * Reach) + x - Corner.X + Reach;

        // Only read Chunks that came, went or changed. The rim matters when a hole just outside changes the depth inside.
        private (Spot Corner, int Width, int Height) ReadGround(bool moved)
        {
            int left = Math.Max(Corner.X - Reach, 0), bottom = Math.Max(Corner.Y - Reach, 0);
            int right = Math.Min(Corner.X + Width + Reach, world.Width), top = Math.Min(Corner.Y + Height + Reach, world.Height);
            if (moved)
            {
                int size = (Width + 2 * Reach) * (Height + 2 * Reach);
                if (ground.Length < size)
                    ground = new Ground[size];
                else
                    Array.Clear(ground, 0, size);
                seen.Clear();
                Chunk first = Chunk.Of(new Spot(left, bottom)), last = Chunk.Of(new Spot(right - 1, top - 1));
                for (int y = first.Y; y <= last.Y; y++)
                    for (int x = first.X; x <= last.X; x++)
                        seen.Add((new Chunk(x, y), 0, false));
            }

            int fromX = int.MaxValue, fromY = int.MaxValue, toX = int.MinValue, toY = int.MinValue;
            for (int i = 0; i < seen.Count; i++)
            {
                (Chunk chunk, int version, bool there) = seen[i];
                int current = world.VersionOf(chunk);
                bool here = has == null || has(chunk);
                if (!moved && current == version && here == there)
                    continue;
                seen[i] = (chunk, current, here);
                Spot start = chunk.Corner;
                for (int y = Math.Max(start.Y, bottom); y < Math.Min(start.Y + Chunk.Size, top); y++)
                    for (int x = Math.Max(start.X, left); x < Math.Min(start.X + Chunk.Size, right); x++)
                    {
                        Ground now = here ? KindOf(world[new Spot(x, y)]) : Ground.Unknown;
                        int at = GroundAt(x, y);
                        if (ground[at] == now)
                            continue;
                        ground[at] = now;
                        fromX = Math.Min(fromX, x);
                        fromY = Math.Min(fromY, y);
                        toX = Math.Max(toX, x);
                        toY = Math.Max(toY, y);
                    }
            }
            return fromX > toX ? default
                : (new Spot(fromX - Reach, fromY - Reach), toX - fromX + 1 + 2 * Reach, toY - fromY + 1 + 2 * Reach);
        }

        private (byte Day, byte Lamp, byte Deep) Of(Spot spot, bool depthChanged, byte depth)
        {
            if (ground[GroundAt(spot.X, spot.Y)] == Ground.Unknown)
                return (0, 0, 255);
            int sky = light.OpenSky;
            int day = sky == 0 ? 0 : (light.DaylightAt(spot) * 255 + sky / 2) / sky;
            int lamp = (light.LampsAt(spot) * 255 + Light.Full / 2) / Light.Full;
            return ((byte)day, (byte)lamp, depthChanged ? Sunk(spot) : depth);
        }

        // How far ground has sunk into the ink, by how far the nearest cell is that is not ground.
        private byte Sunk(Spot spot)
        {
            // The World's frame is drawn as it is.
            if (ground[GroundAt(spot.X, spot.Y)] != Ground.Solid)
                return 0;
            float nearest = float.MaxValue;
            for (int y = -Reach; y <= Reach; y++)
                for (int x = -Reach; x <= Reach; x++)
                {
                    if (ground[GroundAt(spot.X + x, spot.Y + y)] != Ground.Air)
                        continue;
                    int across = Math.Abs(x), up = Math.Abs(y);
                    // Straight steps, and slanting ones for what is left.
                    float far = Math.Max(across, up) + 0.41421356f * Math.Min(across, up);
                    nearest = Math.Min(nearest, far);
                }
            float sunk = Math.Max(0, Math.Min(1, (nearest - SinkFrom) / SinkOver));
            return (byte)Math.Round(sunk * MostSunk * 255);
        }
    }
}
