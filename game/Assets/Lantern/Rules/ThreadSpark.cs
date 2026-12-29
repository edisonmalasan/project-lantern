using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// A Spark that runs along its player's thread and acts at the other end: docs/sandbox/first-weapons.md, "What the thread
    /// does", and "Spark arrival" in ticket-land-weapons.md. The player's PC lets it run and says whom it hit; the Host
    /// checks that. The ordinary Pocket Candle, Low Note and both Camel Spit casts do it.
    /// </summary>
    public static class ThreadSpark
    {
        /// <summary>So fast it runs, in Blocks a second, from the moment that the blow says.</summary>
        public const float Speed = 22;
        /// <summary>So many degrees the aim may be off the thread.</summary>
        public const float Along = 20;
        /// <summary>So far the candle's flame leaps from a hook, or from where they let go, and from a friend.</summary>
        public const float FromHook = 3, FromFriend = 5;
        /// <summary>So far round the end the Low Note strikes, with its full strength.</summary>
        public const float Round = 1.5f;

        // A hook is on the face of its Block, and the look from there begins a little before it.
        private const float Before = 0.1f;

        /// <summary>Whether this use runs along a thread, on every PC: draw no ordinary shot and no line for it.</summary>
        public static bool Runs(Blow blow) => !blow.Thread.IsNothing && MayRun(blow);

        internal static bool MayRun(Blow blow) =>
            blow.Weapon == ItemKind.CamelSpit || !blow.IsBig && Weapon.Find(blow.Weapon)?.Style is HandStyle style && (style == HandStyle.Candle || style == HandStyle.Once);

        /// <summary>Whether somebody here aims along their thread to that end. Without an aim, 0 and 0, they always do.</summary>
        public static bool IsAlong(float x, float y, float endX, float endY, float aimX, float aimY)
        {
            (float toX, float toY) = ShotPath.Way(endX - x, endY - y);
            if (toX == 0f && toY == 0f)
                return false;
            (float wayX, float wayY) = ShotPath.Way(aimX, aimY);
            return wayX == 0f && wayY == 0f || (double)wayX * toX + (double)wayY * toY >= Math.Cos((Along + 1e-3) * Math.PI / 180);
        }

        /// <summary>
        /// How much of the thread it has run through: 1 when it is there. The end: where it is now, or where it was when they
        /// let go. If the Mob, the Boss Part or the friend there is gone before that, the light goes out, also after they let go.
        /// </summary>
        public static float Part(Blow blow, float endX, float endY, double now)
        {
            double x = (double)endX - blow.X, y = (double)endY - blow.Y, far = Math.Sqrt(x * x + y * y), run = Math.Max(0, now - blow.Time) * Speed;
            return run >= far ? 1f : (float)(run / far);
        }

        /// <summary>
        /// Whom it hits when it is there: say each with WorldGuest.Hit. hasLetGo: they let go while it ran, or the thread was
        /// cut, so it ends in the air. there: all that can be hit near by, where this PC sees it.
        /// </summary>
        public static IReadOnlyList<HitTarget> Struck(World world, Blow blow, float endX, float endY, bool hasLetGo,
            IReadOnlyList<(HitTarget Target, Body Body)> there, WorldObjects objects = null)
        {
            if (!Runs(blow))
                throw new ArgumentException("It runs along no thread.", nameof(blow));
            if (blow.Weapon == ItemKind.CamelSpit)
            {
                if (hasLetGo)
                    return Array.Empty<HitTarget>();
                Blow cast = CamelSpit.AtEnd(blow, endX, endY);
                // From a hook or friend the ordinary shot flies on. Use CamelSpit.First for that flight.
                return blow.IsBig
                    ? there.Where(one => CamelSpit.InCone(world, objects, cast, one.Body))
                        .GroupBy(hit => hit.Target.Enemy).Select(group => group.First().Target).ToList()
                    : there.Where(one => IsTiedTo(blow.Thread, one.Target)).Select(one => one.Target).Take(1).ToList();
            }
            float Away(Body body) => WeaponHost.Gap(body, endX, endY);
            if (Weapon.Find(blow.Weapon).Style == HandStyle.Once)
                // Of a boss and his Boss Part only one: the nearer, or the part if both are as near.
                return there.Where(one => Away(one.Body) <= Round).OrderBy(one => Away(one.Body)).ThenBy(one => one.Target.On == HitOn.BossPart ? 0 : 1)
                    .GroupBy(one => one.Target.Enemy).Select(same => same.First().Target).ToList();
            if (IsOnABody(blow.Thread) && !hasLetGo)
                return there.Where(one => IsTiedTo(blow.Thread, one.Target)).Select(one => one.Target).Take(1).ToList();

            float reach = blow.Thread.To == ThreadTo.Player && !hasLetGo ? FromFriend : FromHook;
            (float backX, float backY) = ShotPath.Way(blow.X - endX, blow.Y - endY);
            return there.Where(one => one.Target.On != HitOn.Snare && Away(one.Body) <= reach && CellCast.First(world, endX + backX * Before,
                    endY + backY * Before, one.Body.X, one.Body.Y, 0f, platformsStop: false) == null)
                .OrderBy(one => Away(one.Body)).ThenBy(one => one.Target.On == HitOn.BossPart ? 0 : 1).Select(one => one.Target).Take(1).ToList();
        }

        // What can be hurt itself: there the flame needs no leap.
        internal static bool IsOnABody(ThreadEnd end) => end.To == ThreadTo.Mob || end.To == ThreadTo.BossPart || end.To == ThreadTo.LostThing;

        internal static bool IsHook(ThreadEnd end) => end.To == ThreadTo.Block || end.To == ThreadTo.Object || end.To == ThreadTo.Lamp;

        internal static bool IsTiedTo(ThreadEnd end, HitTarget target) =>
            end.To == ThreadTo.Mob ? target.On == HitOn.Mob && target.Number == end.Id
            : end.To == ThreadTo.LostThing ? target.On == HitOn.LostThing && target.Number == end.Id
            : end.To == ThreadTo.BossPart && target.On == HitOn.BossPart && target.Number == end.Id && target.Part == end.Part;
    }
}
