using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// The kick of The Other Boot, and where its shadow waits: docs/sandbox/ticket-boot.md. Its player's PC and the Host work
    /// both out by the same rules here.
    /// </summary>
    public static class OtherBoot
    {
        /// <summary>From the middle of the player, and across that, in Blocks.</summary>
        public const float Reach = 1.4f, Wide = 1;
        /// <summary>So far a kick pushes a small Mob to the side at the most.</summary>
        public const float Pushes = 0.25f;

        /// <summary>So many kicks make it as large as it gets.</summary>
        public const int Most = 8;
        /// <summary>So long after the last kick it leaves the ceiling, and so long it falls, in seconds.</summary>
        public const double Quiet = 0.60, Falls = 0.20;
        /// <summary>It starts so high over its landing, and looks so deep under the toe for one.</summary>
        public const float High = 4;

        /// <summary>So much each kick adds to what it does when it lands.</summary>
        public const int EachKick = 16;

        // The toe stops so far before a Block.
        private const float Short = 0.01f;
        // A strip of a column that is thinner comes from rounding.
        private const float Sliver = 0.002f;

        /// <summary>Which of the four ways a kick with this aim goes: a slanting one to the side it leans to, else level. (0, 0) for no aim.</summary>
        public static (float X, float Y) Way(float dirX, float dirY)
        {
            (float x, float y) = ShotPath.Way(dirX, dirY);
            return Math.Abs(y) > Math.Abs(x) ? (0f, Math.Sign(y)) : (Math.Sign(x), 0f);
        }

        /// <summary>
        /// Whether this kick touches that body, for its player's PC: before them, or all round them on a thread
        /// (WorldGuest.OnThread first), and not through Blocks or a shut door.
        /// </summary>
        public static bool Touches(World world, WorldObjects objects, Blow kick, Body target)
        {
            if (!kick.Thread.IsNothing)
                return Icicle.Meets(world, kick, target, Reach, (0f, 0f), objects);
            (float x, float y) = Way(kick.DirX, kick.DirY);
            if (x == 0 && y == 0)
                return false;
            // The part of it that is in the box of the kick.
            float side = Wide / 2;
            float left = Math.Max(target.X - target.Width / 2, kick.X + (x == 0 ? -side : Math.Min(0, x * Reach)));
            float right = Math.Min(target.X + target.Width / 2, kick.X + (x == 0 ? side : Math.Max(0, x * Reach)));
            float bottom = Math.Max(target.Y - target.Height / 2, kick.Y + (y == 0 ? -side : Math.Min(0, y * Reach)));
            float top = Math.Min(target.Y + target.Height / 2, kick.Y + (y == 0 ? side : Math.Max(0, y * Reach)));
            return left <= right && bottom <= top
                && Icicle.Meets(world, kick, new Body((left + right) / 2, (bottom + top) / 2, right - left, top - bottom), Reach + side, (0f, 0f), objects);
        }

        /// <summary>Whether its player bounces off this hit: the first one of a kick downwards. before: how many this kick has hit already.</summary>
        public static bool Bounces(Blow kick, int before) => before == 0 && Way(kick.DirX, kick.DirY).Y < 0;

        /// <summary>Whether this use counts for a shadow: the Boot's own kick, from the hand.</summary>
        internal static bool Casts(Blow kick) => kick.Held == ItemKind.OtherBoot && kick.Weapon == ItemKind.OtherBoot;

        /// <summary>How wide the sole is after so many kicks.</summary>
        public static float WidthOf(int count) => 2 + 3f * (count - 1) / (Most - 1);

        /// <summary>
        /// The place that this kick leaves its shadow at: as far as it reaches, or just before the first Block or shut door. On a
        /// thread too it is where it was aimed. ground: a Guest's.
        /// </summary>
        public static (float X, float Y) Toe(World world, WorldObjects objects, Blow kick, ArrivedChunks ground = null)
        {
            (float x, float y) = Way(kick.DirX, kick.DirY);
            CellHit? met = CellCast.First(world, kick.X, kick.Y, kick.X + x * Reach, kick.Y + y * Reach, 0f, platformsStop: y < 0, ground, objects);
            float far = met is CellHit hit ? Math.Max(0, hit.Along * Reach - Short) : Reach;
            return (kick.X + x * far, kick.Y + y * far);
        }

        /// <summary>
        /// What the sole of so many kicks sweeps over this toe, as the Blocks are now. Null if the toe is in a Block, or there is
        /// no room to fall.
        /// </summary>
        public static BootShadow? Shadow(World world, WorldObjects objects, float toeX, float toeY, int use, int count, double leaves,
            ArrivedChunks ground = null)
        {
            var cells = new Cells(world, objects, ground);
            if (cells.IsInside(toeX, toeY))
                return null;
            float half = WidthOf(count) / 2;
            float left = cells.Side(toeX, toeY, -half), right = cells.Side(toeX, toeY, half);
            float landing = toeY - High;
            for (int column = (int)Math.Floor(left); column < right; column++)
                if (IsInColumn(column, toeX, left, right, out float from, out float to))
                    landing = Math.Max(landing, cells.Floor(column, from, to, toeY));
            float top = landing + High;
            for (int column = (int)Math.Floor(left); column < right; column++)
                if (IsInColumn(column, toeX, left, right, out float from, out float to))
                    top = Math.Min(top, cells.Ceiling(column, from, to, toeY, top));
            return top - landing > Short ? new BootShadow(use, count, left, right, top, landing, leaves) : (BootShadow?)null;
        }

        public static int DamageOf(int count) => EachKick * count;

        /// <summary>
        /// Where the sole meets this body on its way from high down to low, both included. Null if it does not: it is beside it,
        /// has got out of the way, or lies deeper.
        /// </summary>
        public static float? Meets(BootShadow sole, float high, float low, Body body)
        {
            float top = body.Y + body.Height / 2;
            return body.X + body.Width / 2 > sole.Left + Body.Touch && body.X - body.Width / 2 < sole.Right - Body.Touch
                && top >= low && body.Y - body.Height / 2 <= high ? Math.Min(top, high) : (float?)null;
        }

        /// <summary>The highest that is in the way of a sole which is so high now: its landing, or what was built over that since.</summary>
        internal static float Cover(World world, WorldObjects objects, BootShadow sole, float toeY, float high)
        {
            var cells = new Cells(world, objects, null);
            float cover = sole.Landing;
            float toeX = (sole.Left + sole.Right) / 2;
            for (int column = (int)Math.Floor(sole.Left); column < sole.Right; column++)
                if (IsInColumn(column, toeX, sole.Left, sole.Right, out float from, out float to))
                    cover = Math.Max(cover, cells.Floor(column, from, to, high, platformsUpTo: toeY));
            return cover;
        }

        // Which part of the column is under the sole, from 0 to 1.
        private static bool IsInColumn(int column, float toeX, float left, float right, out float from, out float to)
        {
            from = Math.Max(0, left - column);
            to = Math.Min(1, right - column);
            return to - from > Sliver || column == (int)Math.Floor(toeX);
        }

        // The faces of the Blocks round a toe. A shut door and ground that has not arrived are whole Blocks.
        private readonly struct Cells
        {
            private readonly World world;
            private readonly WorldObjects objects;
            private readonly ArrivedChunks ground;

            internal Cells(World world, WorldObjects objects, ArrivedChunks ground)
            {
                this.world = world;
                this.objects = objects;
                this.ground = ground;
            }

            // Null where there is nothing.
            private BlockShape? At(int x, int y)
            {
                var spot = new Spot(x, y);
                if (ground?.IsUnknown(spot) == true || objects.IsShutDoor(spot))
                    return BlockShape.Full;
                Block block = world[spot];
                return block.CarriesFeet ? block.Shape : (BlockShape?)null;
            }

            // Where the solid of a shape begins and ends in this part of its width.
            private static float Under(BlockShape shape, float along) => shape switch
            {
                BlockShape.CeilingRisesRight => along,
                BlockShape.CeilingRisesLeft => 1 - along,
                _ => 0
            };

            private static float Upper(BlockShape shape, float along) => shape switch
            {
                BlockShape.Half => 0.5f,
                BlockShape.RisesRight => along,
                BlockShape.RisesLeft => 1 - along,
                _ => 1
            };

            internal bool IsInside(float x, float y)
            {
                int column = (int)Math.Floor(x), row = (int)Math.Floor(y);
                return At(column, row) is BlockShape shape && shape != BlockShape.Platform
                    && y > row + Under(shape, x - column) && y < row + Upper(shape, x - column);
            }

            // So far to this side the row of the toe is free.
            internal float Side(float x, float y, float far)
            {
                CellHit? met = CellCast.First(world, x, y, x + far, y, 0f, platformsStop: false, ground, objects);
                return met is CellHit hit ? hit.X + (hit.Along > 0 ? Math.Sign(far) * CellCast.Hair : 0) : x + far;
            }

            // The highest floor under the toe's row in this part of a column. A Platform over platformsUpTo is none.
            internal float Floor(int column, float from, float to, float toeY, float platformsUpTo = float.PositiveInfinity)
            {
                for (int row = (int)Math.Floor(toeY); row >= Math.Floor(toeY - High); row--)
                    if (At(column, row) is BlockShape shape)
                    {
                        float top = row + Math.Max(Upper(shape, from), Upper(shape, to));
                        if (shape == BlockShape.Platform ? top <= Math.Min(toeY, platformsUpTo) : row + Math.Min(Under(shape, from), Under(shape, to)) < toeY)
                            return Math.Min(top, toeY);
                    }
                return float.NegativeInfinity;
            }

            // The lowest ceiling over it. A Platform is none.
            internal float Ceiling(int column, float from, float to, float toeY, float top)
            {
                for (int row = (int)Math.Floor(toeY); row < top; row++)
                    if (At(column, row) is BlockShape shape && shape != BlockShape.Platform
                        && row + Math.Min(Under(shape, from), Under(shape, to)) is float under && under >= toeY)
                        return under;
                return float.PositiveInfinity;
            }
        }

        // A late picture can show any body in the trail, but never the space between two of them.
        internal static bool IsInView(World world, WorldObjects objects, Blow kick, Body room, IEnumerable<Body> places = null)
        {
            bool Sees(Body body) => Icicle.Meets(world, kick, body, Reach + WeaponHost.Beyond, (0f, 0f), objects);
            if (places == null)
                return Sees(room);
            foreach (Body body in places)
                if (Sees(body))
                    return true;
            return false;
        }
    }
}
