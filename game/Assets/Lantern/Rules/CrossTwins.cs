using System;

namespace Lantern.Rules
{
    /// <summary>
    /// The kick of a Cross Boot (#98, slice 2R-4). Every PC asks this for its own player while the boot Strikes, and says
    /// WorldGuest.BeHit once.
    /// </summary>
    public static class CrossBoot
    {
        /// <summary>From the middle of the boot, and from its sole upwards.</summary>
        public const float KickFar = 2, KickHigh = 1;
        /// <summary>So far a kicked player flies to the side.</summary>
        public const float Pushes = 4;

        /// <summary>What the kick meets, also for its warning.</summary>
        public static Body Kick(MobState boot) => Kick(boot.Room, boot.FacesRight);

        internal static Body Kick(Body boot, bool right) => new Body(boot.X + (right ? KickFar : -KickFar) / 2,
            boot.Y - boot.Height / 2 + KickHigh / 2, KickFar, KickHigh);

        internal static bool Reaches(Body boot, bool right, Body player) => Meets(Kick(boot, right), player);

        /// <summary>Whether it kicks this player at this moment of the Host's clock.</summary>
        public static bool Hits(MobState boot, Body player, double now) => boot.Kind == MobKind.CrossBoot && boot.Act == MobAct.Strikes
            && now >= boot.Since && now <= boot.Since + boot.Line.Attack.LastsFor && Meets(Kick(boot), player);

        /// <summary>
        /// How far that moves the player to the right, below 0 to the left: the way it kicks, as far as there is room.
        /// </summary>
        public static float Push(World world, MobState boot, Body player)
        {
            const float Piece = 0.25f;
            float way = boot.FacesRight ? 1 : -1, gone = 0;
            while (gone < Pushes && FreeAir.HasRoom(world, new Body(player.X + way * (gone + Piece), player.Y, player.Width, player.Height)))
                gone += Piece;
            return way * gone;
        }

        internal static bool Meets(Body danger, Body player) => player.Overlaps(danger.X - danger.Width / 2, danger.Y - danger.Height / 2,
            danger.X + danger.Width / 2, danger.Y + danger.Height / 2);
    }

    /// <summary>
    /// The dive of a Cross Umbrella (#98, slice 2R-4): straight from where it was to its aim, and every PC draws the same.
    /// </summary>
    public static class CrossUmbrella
    {
        /// <summary>How long this dive takes.</summary>
        public static double Lasts(MobState umbrella) => Far(umbrella) / umbrella.Line.AttackSpeed;

        /// <summary>Where it is then, by the Host's clock, while it Strikes.</summary>
        public static Body At(MobState umbrella, double now)
        {
            double lasts = Lasts(umbrella);
            float part = lasts <= 0 ? 1 : (float)Math.Max(0, Math.Min(1, (now - umbrella.Since) / lasts));
            return new Body(umbrella.FromX + (umbrella.AimX - umbrella.FromX) * part, umbrella.FromY + (umbrella.AimY - umbrella.FromY) * part,
                umbrella.Line.Width, umbrella.Line.Height);
        }

        /// <summary>Whether it runs into this player between these two moments. Ask in every step, and tell a hit once.</summary>
        public static bool Hits(MobState umbrella, Body player, double before, double now)
        {
            if (umbrella.Kind != MobKind.CrossUmbrella || umbrella.Act != MobAct.Strikes || now < umbrella.Since
                || before > umbrella.Since + Lasts(umbrella))
                return false;
            const double Piece = 0.02;
            int pieces = Math.Max(1, (int)Math.Ceiling(Math.Min(1, Math.Max(0, now - before)) / Piece));
            for (int i = 0; i <= pieces; i++)
                if (CrossBoot.Meets(At(umbrella, before + (now - before) * i / pieces), player))
                    return true;
            return false;
        }

        private static double Far(MobState umbrella)
        {
            double across = umbrella.AimX - umbrella.FromX, up = umbrella.AimY - umbrella.FromY;
            return Math.Sqrt(across * across + up * up);
        }

        // Through where they are, and on until the floor, the edge of the plot or so far.
        internal static (float X, float Y) End(Body from, Body player, float far, Area plot)
        {
            double across = player.X - from.X, up = player.Y - from.Y, length = Math.Sqrt(across * across + up * up);
            if (length < 0.01)
                (across, up, length) = (0, -1, 1);
            (across, up) = (across / length, up / length);
            double most = Math.Min(far, Math.Min(
                Until(from.X, across, WorldNight.LeftOf(plot), WorldNight.RightOf(plot)),
                Until(from.Y, up, WorldNight.FloorOf(plot), WorldNight.TopOf(plot))));
            return ((float)(from.X + across * most), (float)(from.Y + up * most));
        }

        private static double Until(double at, double way, double low, double high) =>
            way > 0 ? Math.Max(0, (high - at) / way) : way < 0 ? Math.Max(0, (low - at) / way) : double.PositiveInfinity;
    }
}
