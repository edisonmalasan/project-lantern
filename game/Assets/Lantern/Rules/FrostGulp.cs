using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// What is the Frost Gulp's own, one for each, the Host's: whether it is warm, and what its warning promises. When it is
    /// cross, and how it hops, is as with the Gulp. docs/sandbox/first-lands-mobs.md has it in detail.
    /// </summary>
    public sealed class FrostGulp
    {
        /// <summary>A lit lamp so near makes it soft at once. So does a player, once they have held still.</summary>
        public const float WarmWithin = 3;
        /// <summary>So long, in seconds, and no further than this from where they stood. Every jump goes further.</summary>
        public const double WarmsAfter = 1;
        public const float StillWithin = 0.5f;

        private static Mob Its => Mob.Of(MobKind.FrostGulp);

        public static LeapShape Hard => (LeapShape)Its.Attack;
        public static readonly LeapShape Soft = new LeapShape(far: 3, high: Hard.High, takes: Hard.Takes);

        // Of everybody who stands: where they stopped, and how long ago.
        private readonly Dictionary<int, (float X, float Y, double For)> still = new Dictionary<int, (float, float, double)>();
        // What its last warning promised.
        private bool leapsSoft, leapsRight;
        private Body? fixedAim;

        /// <summary>Whether it is soft now. Its next warning goes by that.</summary>
        public bool IsWarm { get; private set; }

        /// <summary>
        /// Call it in every step, whatever it is doing. players: all of them, for whoever has held still long enough warms it
        /// as soon as it comes near. lamps: WorldHost.WarmLamps.
        /// </summary>
        public void Passes(double seconds, Body gulp, IEnumerable<SeenPlayer> players, IEnumerable<Warm> lamps)
        {
            SeenPlayer[] standing = players.Where(one => !one.HasFallen).ToArray();
            foreach (int gone in still.Keys.Where(id => standing.All(one => one.Id != id)).ToArray())
                still.Remove(gone);
            foreach (SeenPlayer one in standing)
                still[one.Id] = still.TryGetValue(one.Id, out (float X, float Y, double For) it) && IsWithin(StillWithin, one.Body, it.X, it.Y)
                    ? (it.X, it.Y, it.For + seconds)
                    : (one.Body.X, one.Body.Y, 0);
            // A hair, so that ten steps of 0.1 are 1.
            IsWarm = lamps.Any(lamp => IsWithin(WarmWithin, gulp, lamp.X, lamp.Y))
                || standing.Any(one => still[one.Id].For >= WarmsAfter - 1e-9 && IsWithin(WarmWithin, gulp, one.Body.X, one.Body.Y));
        }

        /// <summary>Whether it begins its warning because of this player: when soft it does not leap so far.</summary>
        public bool MayBegin(World world, Body gulp, Body player) => Leap.MayBegin(world, IsWarm ? Soft : Hard, gulp, player);

        /// <summary>
        /// It begins its warning because of this player: from now on neither its warmth nor its direction changes. Its aim says
        /// which way its skater leans (LeansTo).
        /// </summary>
        public MobState Warns(MobState gulp, Body player, double now)
        {
            fixedAim = gulp.AttackAim(now) is (float x, float y) ? new Body(x, y, player.Width, player.Height) : null;
            player = fixedAim ?? player;
            leapsSoft = IsWarm;
            leapsRight = player.X == gulp.X ? gulp.FacesRight : player.X > gulp.X;
            return gulp.At(gulp.X, gulp.Y, leapsRight).Doing(MobAct.Warns, now, leapsSoft ? gulp.X : gulp.X + (leapsRight ? 1 : -1), gulp.Y);
        }

        /// <summary>
        /// For the picture of its warning, on every PC: 1 if it will slide to the right, -1 to the left, 0 if it is soft and will
        /// not slide.
        /// </summary>
        public static int LeansTo(MobState warns) => Math.Sign(warns.AimX - warns.FromX);

        /// <summary>
        /// Its warning is over, and it leaps as it promised: at the player, but straight up if they are on its other side by now.
        /// Null if there is no ground to come down on; then it does not leap. Every PC makes its FrostLeap out of this.
        /// </summary>
        public MobState? Leaps(World world, MobState gulp, Body player, double now)
        {
            player = fixedAim ?? player;
            float x = leapsRight ? Math.Max(gulp.X, player.X) : Math.Min(gulp.X, player.X);
            if (!(Leap.Target(world, leapsSoft ? Soft : Hard, gulp.Room, new Body(x, player.Y, player.Width, player.Height)) is (float toX, float toFeet)))
                return null;
            return gulp.At(gulp.X, gulp.Y, leapsRight).Doing(leapsSoft ? MobAct.Strikes : MobAct.Slides, now, toX, toFeet);
        }

        private static bool IsWithin(float far, Body body, float x, float y) =>
            (body.X - x) * (body.X - x) + (body.Y - y) * (body.Y - y) <= far * far;
    }

    /// <summary>
    /// One attack of a Frost Gulp, the same on every PC: its leap, and its slide if it was not soft. Both have one act and one
    /// beginning, so they hurt each player once. When it is over, or the Gulp is stopped or beaten, the Host's ice lies where it
    /// slid: WorldHost.LeavesIce with its Slide.
    /// </summary>
    public sealed class FrostLeap
    {
        private readonly Leap leap;
        private readonly bool right, slides;
        private readonly HashSet<int> hurt = new HashSet<int>();

        /// <summary>gulp: in the act that FrostGulp.Leaps gave it.</summary>
        public FrostLeap(MobState gulp)
        {
            slides = gulp.Act == MobAct.Slides;
            right = gulp.FacesRight;
            leap = new Leap(slides ? FrostGulp.Hard : FrostGulp.Soft, new Body(gulp.FromX, gulp.FromY, gulp.Line.Width, gulp.Line.Height), gulp.AimX, gulp.AimY);
        }

        /// <summary>Null until it has come down, and always if it is soft.</summary>
        public Slide Slide { get; private set; }

        public Body Body => Slide?.Body ?? leap.Body;

        public bool IsOver => slides ? Slide != null && Slide.IsOver : leap.IsOver;

        public void Passes(World world, double seconds)
        {
            bool hadLanded = leap.IsOver;
            leap.Passes(world, hadLanded ? 0 : seconds);
            if (!slides || !leap.IsOver)
                return;
            Slide ??= new Slide(leap.Body, right);
            Slide.Passes(world, hadLanded ? seconds : leap.Left);
        }

        /// <summary>True once for each player: whom it came down on, or slid into, in the last Passes.</summary>
        public bool TryHit(int player, Body body) => (leap.Meets(body) || Slide != null && Slide.Meets(body)) && hurt.Add(player);
    }
}
