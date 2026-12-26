using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>What a Gulp has swallowed. The numbers are sent: never change one. Every land's Gulps use it.</summary>
    public enum Swallowed : byte
    {
        Nothing = 0,
        FlowerBed = 1,
        GardenGate = 2,
        StoneWall = 3,
        Beehive = 4,
        LampPost = 5,
        LostThing = 6,
        /// <summary>The Lucky Gulp's.</summary>
        WishingWell = 7
    }

    /// <summary>What is true for a Gulp with this in it: docs/sandbox/meadow-mobs.md, "It is what it ate".</summary>
    public sealed class GulpInside
    {
        public readonly Swallowed What;
        /// <summary>How many of 100 have it.</summary>
        public readonly int Share;
        public readonly int Health;
        public readonly LeapShape Leap;
        /// <summary>How far its landing pushes whom it hurts, in Blocks.</summary>
        public readonly float Pushes;
        /// <summary>What lies there when it is beaten. Nothing for a lost thing: MobDrops rolls that as a pot.</summary>
        public readonly Stack Gives;

        // What is left out is as in the Gulp's line in Mob.
        private GulpInside(Swallowed what, int share, Stack gives, int health = 0, LeapShape leap = null, float pushes = 0)
        {
            What = what;
            Share = share;
            Gives = gives;
            Health = health > 0 ? health : Mob.Of(MobKind.Gulp).Health;
            Leap = leap ?? (LeapShape)Mob.Of(MobKind.Gulp).Attack;
            Pushes = pushes;
        }

        public static readonly IReadOnlyList<GulpInside> All = new[]
        {
            new GulpInside(Swallowed.FlowerBed, 40, new Stack(ItemKind.FlowerSeed, 1)),
            new GulpInside(Swallowed.GardenGate, 20, new Stack(ItemKind.Timber, 3)),
            new GulpInside(Swallowed.StoneWall, 15, new Stack(ItemKind.Stone, 5), health: 50,
                leap: new LeapShape(far: 3, high: 3, takes: 0.7f), pushes: 4),
            new GulpInside(Swallowed.Beehive, 10, new Stack(ItemKind.Honey, 1)),
            new GulpInside(Swallowed.LampPost, 10, new Stack(ItemKind.Glowbud, 1)),
            new GulpInside(Swallowed.LostThing, 5, default)
        };

        private static readonly int[] shares = All.Select(one => one.Share).ToArray();

        public static GulpInside Of(Swallowed what) => All.FirstOrDefault(one => one.What == what)
            ?? throw new ArgumentOutOfRangeException(nameof(what), what, "No Gulp has that in it.");

        /// <summary>No Gulp is empty, a wishing well is only in a Lucky one, and the other Mobs have swallowed nothing.</summary>
        internal static bool MayBeIn(MobKind kind, Swallowed what) => kind switch
        {
            MobKind.Gulp => All.Any(one => one.What == what),
            MobKind.LuckyGulp => what == Swallowed.WishingWell,
            _ => what == Swallowed.Nothing
        };

        internal static int HealthOf(MobKind kind, Swallowed what) =>
            kind == MobKind.Gulp && MayBeIn(kind, what) ? Of(what).Health : Mob.Of(kind).Health;

        /// <summary>What a Gulp of the Meadow has in it when it comes. The Host's.</summary>
        public static Swallowed Draw(Rolls rolls) => All[rolls.OneOf(shares)].What;
    }

    /// <summary>What is the Gulp's own. How it gets about is Hopping, how it attacks Leap, when Temper.</summary>
    public static class Gulp
    {
        /// <summary>How far a hit pushes it, in Blocks.</summary>
        public const int PushedOnGround = 1, PushedInTheAir = 3;

        /// <summary>How far the lamp post in it shines.</summary>
        public const int LampReach = 4;
    }

    /// <summary>
    /// The gate in a Gulp, the Host's: it guards one side, always turned to whom it is cross with, and takes its time to
    /// turn.
    /// </summary>
    public sealed class GardenGate
    {
        /// <summary>For half a round.</summary>
        public const double TurnsIn = 0.8;

        // Since it began to turn.
        private double turning;

        public bool GuardsRight { get; private set; }

        /// <summary>How long it has been turning, in seconds; 0 while it stands still.</summary>
        internal double Turning => turning;

        public GardenGate(bool guardsRight) => GuardsRight = guardsRight;

        /// <summary>nearest: where the nearest player it is cross with is; null while it is calm.</summary>
        public void Passes(double seconds, Body gulp, Body? nearest)
        {
            // Right over or under it they are on neither side, so it stays as it is.
            if (!(nearest is { } player) || player.X == gulp.X || Guards(gulp, player))
            {
                turning = 0;
                return;
            }
            turning += seconds;
            if (turning < TurnsIn)
                return;
            GuardsRight = !GuardsRight;
            turning = 0;
        }

        /// <summary>Whether a hit from there does nothing. From above and from below it always counts.</summary>
        public bool Stops(Body gulp, Body from) =>
            Guards(gulp, from)
            && from.Y - from.Height / 2 < gulp.Y + gulp.Height / 2 - Body.Touch
            && from.Y + from.Height / 2 > gulp.Y - gulp.Height / 2 + Body.Touch;

        private bool Guards(Body gulp, Body from) => GuardsRight ? from.X > gulp.X : from.X < gulp.X;
    }
}
