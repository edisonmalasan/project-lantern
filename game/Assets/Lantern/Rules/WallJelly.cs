using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// A small Mob is pushed to a side, for a moment and as far as there is room. Over nothing it falls, which is for
    /// whoever moves it to see to.
    /// </summary>
    public readonly struct MobPush
    {
        public const double Lasts = 0.2;

        public readonly float FromX, ToX;
        public readonly bool Right;
        /// <summary>The Host's clock.</summary>
        public readonly double Since;

        internal MobPush(float fromX, float toX, bool right, double since)
        {
            FromX = fromX;
            ToX = toX;
            Right = right;
            Since = since;
        }

        /// <summary>Whether it gets anywhere: there may be a wall beside it.</summary>
        internal bool Moves => Right ? ToX > FromX : ToX < FromX;

        /// <summary>The same, and no further than this.</summary>
        internal MobPush AtMost(float far) =>
            new MobPush(FromX, Right ? Math.Min(ToX, FromX + far) : Math.Max(ToX, FromX - far), Right, Since);

        public bool IsOver(double now) => now >= Since + Lasts;

        /// <summary>Where its middle is then.</summary>
        public float At(double now) => FromX + (ToX - FromX) * (float)Math.Max(0, Math.Min(1, (now - Since) / Lasts));
    }

    /// <summary>
    /// What the jelly of Stay There does with small Mobs, on the Host: it pushes them to a side, and one that then stands
    /// beside a wall hangs there for a while: docs/sandbox/uncle-weapons.md, section 1.
    /// </summary>
    internal sealed class WallJelly
    {
        /// <summary>So long after a hit a wall still holds it.</summary>
        public const double Sticks = 0.5;
        public const double Hangs = 2;
        /// <summary>From the beginning of one hanging to the next.</summary>
        public const double Again = 6;
        public const double PushEvery = 2;
        public const float PushFar = 2;
        /// <summary>A shot steeper than so many degrees pushes nobody.</summary>
        public const double Steepest = 70;

        private sealed class Jelly
        {
            public double HitAt = double.NegativeInfinity, PushedAt = double.NegativeInfinity, HungAt = double.NegativeInfinity;
            /// <summary>How it hangs; null while it does not.</summary>
            public MobState? Hanging;
        }

        private readonly Dictionary<int, Jelly> all = new Dictionary<int, Jelly>();

        /// <summary>Those that hang, or may be about to.</summary>
        public IReadOnlyList<int> Watched(double now) =>
            all.Where(one => one.Value.Hanging != null || IsFresh(one.Value, now)).Select(one => one.Key).ToList();

        /// <summary>How this one hangs; null if it does not.</summary>
        public MobState? HangingOf(int mob) => all.TryGetValue(mob, out Jelly jelly) ? jelly.Hanging : null;

        /// <summary>The jelly has hit it: from now on a wall may take hold of it. False for one that nothing moves.</summary>
        public bool Hit(World world, int mob, MobState it, double now)
        {
            if (!CanBeMoved(world, it))
                return false;
            if (!all.TryGetValue(mob, out Jelly jelly))
                all.Add(mob, jelly = new Jelly());
            jelly.HitAt = now;
            return true;
        }

        /// <summary>The push of that hit; null if nothing moves it, and then a later one may at once. Ask it after TryHang: one that hangs is not pushed.</summary>
        public MobPush? Push(World world, WorldObjects objects, int mob, MobState it, float dirX, float dirY, double now)
        {
            Jelly jelly = all[mob];
            // Its warning shows where the attack will be.
            if (jelly.Hanging != null || it.Act == MobAct.Warns || it.Act == MobAct.Strikes || it.Act == MobAct.Slides
                || Camel.IsAttack(it.Act) || !MayPush(mob, now)
                || Math.Abs(dirY) > Math.Abs(dirX) * Math.Tan(Steepest * Math.PI / 180))
                return null;
            var push = new MobPush(it.X, FarthestX(world, objects, it, dirX > 0), dirX > 0, now);
            if (!push.Moves)
                return null;
            Pushed(mob, now);
            return push;
        }

        /// <summary>Whether its last push is long enough ago, whoever's that was and with whichever weapon.</summary>
        public bool MayPush(int mob, double now) => !all.TryGetValue(mob, out Jelly jelly) || now >= jelly.PushedAt + PushEvery;

        /// <summary>It is pushed. No wall holds it for that: only Hit puts jelly on.</summary>
        public void Pushed(int mob, double now)
        {
            if (!all.TryGetValue(mob, out Jelly jelly))
                all.Add(mob, jelly = new Jelly());
            jelly.PushedAt = now;
        }

        /// <summary>
        /// A push by something else than the jelly: as far, and as little for a large one, one on a wall or in its attack. Null if
        /// it is not pushed.
        /// </summary>
        public static MobPush? OrdinaryPush(World world, WorldObjects objects, MobState it, bool right, double now,
            float far = PushFar) =>
            !CanBeMoved(world, it) || it.Act is MobAct.OnWall or MobAct.Warns or MobAct.Strikes or MobAct.Slides or MobAct.Along || Camel.IsAttack(it.Act)
                ? (MobPush?)null
                : new MobPush(it.X, FarthestX(world, objects, it, right, far), right, now);

        /// <summary>Whether a wall takes hold of it now. Then it hangs as it is, until LetGo.</summary>
        public bool TryHang(World world, WorldObjects objects, int mob, MobState it, MobStops stops, double now)
        {
            Jelly jelly = all[mob];
            if (jelly.Hanging != null || !IsFresh(jelly, now) || now < jelly.HungAt + Again || !stops.MayStop(mob, now)
                || it.Act == MobAct.BuildsUp || it.Act == MobAct.Spins
                || !CanBeMoved(world, it) || !IsAtAWall(world, objects, it))
                return false;
            jelly.HungAt = now;
            jelly.Hanging = it.Doing(MobAct.OnWall, now);
            stops.Stops(mob, now + Hangs);
            return true;
        }

        /// <summary>Whether its time is up, or its wall is gone.</summary>
        public bool IsLoose(World world, WorldObjects objects, int mob, double now) =>
            HangingOf(mob) is MobState hanging && (now >= hanging.Since + Hangs || !IsAtAWall(world, objects, hanging));

        /// <summary>It hangs no longer.</summary>
        public void LetGo(int mob, MobStops stops, double now)
        {
            all[mob].Hanging = null;
            stops.Stops(mob, now);
        }

        public void Gone(int mob) => all.Remove(mob);

        private static bool IsFresh(Jelly jelly, double now) => now <= jelly.HitAt + Sticks;

        // A spring shares the sideways push clock without making a wall sticky.
        public bool Spring(World world, int mob, MobState it, double now)
        {
            if (!CanBeMoved(world, it) || it.Act is MobAct.Warns or MobAct.Strikes or MobAct.Slides || Camel.IsAttack(it.Act))
                return false;
            if (!all.TryGetValue(mob, out Jelly jelly))
                all.Add(mob, jelly = new Jelly());
            if (now < jelly.PushedAt + PushEvery)
                return false;
            jelly.PushedAt = now;
            return true;
        }

        // Nothing moves a large one.
        private static bool CanBeMoved(World world, MobState it)
        {
            // An Umbrella Bat moves itself, and may be the hook that somebody swings from.
            Mob mob = it.Line;
            return mob.IsSmall && mob.Moves != MobMoves.Hangs && CanBeStopped(world, it);
        }

        /// <summary>
        /// Nothing holds one in its pipe or in the ground, nor what is no Mob at this moment, nor an Umbrella Bat but in its
        /// flight.
        /// </summary>
        public static bool CanBeStopped(World world, MobState it)
        {
            Mob mob = it.Line;
            return mob.Moves != MobMoves.Pipes && it.Act != MobAct.Hidden && it.Act != MobAct.Thing && it.Act != MobAct.Flag
                && (mob.Moves != MobMoves.Hangs || it.Act == MobAct.Flies) && !SiltDiver.IsBuried(world, it);
        }

        // A whole Block or a shut door beside its middle. A Mob stands in the middle of its Spots, so one that is
        // narrower than those is at the wall too when nothing but that gap is between them.
        private static bool IsAtAWall(World world, WorldObjects objects, MobState it)
        {
            Mob mob = it.Line;
            float half = mob.Width / 2, gap = (mob.Columns - mob.Width) / 2 + Body.Touch;
            int row = (int)Math.Floor(it.Y);
            int right = (int)Math.Ceiling(it.X + half - Body.Touch), left = (int)Math.Floor(it.X - half + Body.Touch);
            return right - (it.X + half) <= gap && IsWall(world, objects, new Spot(right, row))
                || it.X - half - left <= gap && IsWall(world, objects, new Spot(left - 1, row));
        }

        private static bool IsWall(World world, WorldObjects objects, Spot spot) =>
            world[spot].IsSolid && world[spot].Shape == BlockShape.Full || objects.IsShutDoor(spot);

        private static float FarthestX(World world, WorldObjects objects, MobState it, bool right, float far = PushFar)
        {
            Mob mob = it.Line;
            int way = right ? 1 : -1;
            float nose = it.X + way * mob.Width / 2, end = nose + way * far;
            int low = (int)Math.Floor(it.Y - mob.Height / 2 + Body.Touch), high = (int)Math.Ceiling(it.Y + mob.Height / 2 - Body.Touch) - 1;
            // The columns that its nose comes into, one after the other.
            int first = right ? (int)Math.Ceiling(nose - Body.Touch) : (int)Math.Floor(nose + Body.Touch) - 1;
            for (int x = first; right ? x < end : x + 1 > end; x += way)
                for (int y = low; y <= high; y++)
                    if (world[new Spot(x, y)].IsSolid || objects.IsShutDoor(new Spot(x, y)))
                        return (right ? x : x + 1) - way * mob.Width / 2;
            return it.X + way * far;
        }
    }
}
