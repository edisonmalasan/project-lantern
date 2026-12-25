using System;

namespace Lantern.Rules
{
    /// <summary>
    /// What hour it is in one World: the Bright, then the Dim, for ever (docs/sandbox/world.md, section 5). The Host's
    /// runs the game. A Guest's PC makes its own from the Host's Time and lets it pass, so both show the same hour.
    /// </summary>
    public sealed class WorldClock
    {
        /// <summary>In seconds.</summary>
        public const double BrightLasts = 15 * 60, DimLasts = 9 * 60, DayLasts = BrightLasts + DimLasts;

        /// <summary>How long the one takes to look like the other. It lies at the start of the new one.</summary>
        public const double ChangeLasts = 30;

        /// <summary>How many times as fast the clock runs while all players lie in beds.</summary>
        public const double InBedFaster = 5;

        /// <summary>
        /// How fast the clock runs now: give Passes the seconds times this, on a Guest's PC too. eventOrBoss: an Event
        /// or a boss fight is on.
        /// </summary>
        public static double Speed(int players, int lying, bool eventOrBoss) =>
            players > 0 && lying >= players && !eventOrBoss ? InBedFaster : 1;

        /// <summary>Seconds since the World's first Bright began. All that there is to save or send.</summary>
        public double Time { get; private set; }

        public WorldClock(double time = 0) => Time = Checked(time, nameof(time));

        /// <summary>For a World that is opened. Throws as the constructor does.</summary>
        internal void StartAt(double time) => Time = Checked(time, nameof(time));

        public void Passes(double seconds) => Time += Checked(seconds, nameof(seconds));

        /// <summary>Whole days gone by since the start.</summary>
        public long Day => (long)(Time / DayLasts);

        /// <summary>Seconds since this day's Bright began.</summary>
        public double IntoDay => Time % DayLasts;

        public bool IsDim => IntoDay >= BrightLasts;

        /// <summary>
        /// For the picture: 0 is the Bright, 1 the Dim, between them while one becomes the other. A new World is
        /// bright at once.
        /// </summary>
        public float Dimness
        {
            get
            {
                if (IsDim)
                    return (float)Math.Min(1, (IntoDay - BrightLasts) / ChangeLasts);
                return Day == 0 ? 0 : (float)Math.Max(0, 1 - IntoDay / ChangeLasts);
            }
        }

        /// <summary>How far daylight reaches now: give it to Light.Update. It goes a Block at a time.</summary>
        public int Daylight => (int)Math.Round(
            Light.DaylightInTheBright + (Light.DaylightInTheDim - Light.DaylightInTheBright) * Dimness,
            MidpointRounding.AwayFromZero);

        /// <summary>
        /// What the surface counts as, for how many Mobs come and which. Give Dimness with it, to PlayerThere and
        /// Mob.MayComeIn: the Dim's Mobs come little by little as it gets dark, and the Bright's rules at once.
        /// </summary>
        public MobPlace SurfacePlace => IsDim ? MobPlace.DimOrUnderground : MobPlace.LitSurface;

        private static double Checked(double seconds, string name) =>
            seconds >= 0 && !double.IsPositiveInfinity(seconds) ? seconds
                : throw new ArgumentOutOfRangeException(name, seconds, "Time runs from 0 on.");
    }
}
