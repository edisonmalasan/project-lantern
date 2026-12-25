using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// One fall on somebody: straight down from where the Mob hangs, always as fast, to the first thing that carries feet, a
    /// Platform too. It hurts all the way. Where it is depends on the time alone, so that every PC with the same Blocks sees
    /// the same.
    /// </summary>
    public sealed class Plunge
    {
        private readonly float x, width, height, speed;
        private readonly HashSet<int> hurt = new HashSet<int>();
        private float feet;
        // Where the last Passes went: the lowest and the highest of it.
        private (float Bottom, float Top)? swept;

        public Body Body => new Body(x, feet + height / 2, width, height);

        /// <summary>It is down, and stands or sticks there.</summary>
        public bool IsOver { get; private set; }

        /// <summary>from: its body as it hangs.</summary>
        public Plunge(FallShape shape, Body from)
        {
            speed = shape.Speed;
            x = from.X;
            width = from.Width;
            height = from.Height;
            feet = from.Y - from.Height / 2;
        }

        /// <summary>
        /// Whether a Mob that hangs here begins its warning because of this player: under it, not too far to one side, along a
        /// free line, and with nothing between them that would catch it.
        /// </summary>
        public static bool MayBegin(World world, FallShape shape, Body mob, Body player)
        {
            float point = mob.Y - mob.Height / 2;
            return Math.Abs(player.X - mob.X) <= shape.Aside
                && player.Y < point && point - player.Y <= shape.Far
                && MobSight.IsClear(world, mob.X, mob.Y, player.X, player.Y)
                && LandsAt(world, mob, player.Y) == null;
        }

        /// <summary>The row in which its feet come down, if that is over so low; null if it falls further.</summary>
        internal static int? LandsAt(World world, Body body, float low)
        {
            int first = (int)Math.Floor(body.X - body.Width / 2 + Body.Touch), last = (int)Math.Floor(body.X + body.Width / 2 - Body.Touch);
            for (int row = (int)Math.Floor(body.Y - body.Height / 2 + Body.Touch); row >= low; row--)
                for (int column = first; column <= last; column++)
                    if (world[new Spot(column, row - 1)].CarriesFeet)
                        return row;
            return null;
        }

        public void Passes(World world, double seconds)
        {
            swept = null;
            if (IsOver)
                return;
            float top = feet + height, to = feet - speed * (float)seconds;
            int? lands = LandsAt(world, Body, to);
            IsOver = lands != null;
            feet = lands ?? to;
            swept = (feet, top);
        }

        /// <summary>True once for each player whom it fell on in the last Passes.</summary>
        public bool TryHit(int player, Body body) => swept is (float bottom, float top)
            && body.Overlaps(x - width / 2, bottom, x + width / 2, top) && hurt.Add(player);
    }
}
