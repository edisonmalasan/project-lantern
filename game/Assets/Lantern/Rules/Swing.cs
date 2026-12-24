using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// One swing to one side, the Host's: a SwingShape, first the Crowcoat's hayfork. It takes the Mob's Hit. Make it when
    /// the warning begins, for its side is where the player it is after stands then. Ask it from the moment the warning
    /// ends, and let time pass in it from then.
    /// </summary>
    public sealed class Swing
    {
        private readonly SwingShape shape;
        private readonly float left, bottom, right, above;
        private readonly HashSet<int> hurt = new HashSet<int>();
        private double age;

        /// <summary>For the picture.</summary>
        public readonly bool IsToRight;

        /// <summary>mob is its body, which stands still through warning and swing.</summary>
        public Swing(SwingShape shape, Body mob, Body player)
        {
            this.shape = shape ?? throw new ArgumentNullException(nameof(shape));
            IsToRight = player.X >= mob.X;
            left = IsToRight ? mob.X + mob.Width / 2 : mob.X - mob.Width / 2 - shape.Far;
            right = left + shape.Far;
            bottom = mob.Y - mob.Height / 2;
            above = mob.Y + mob.Height / 2;
        }

        public bool IsOver => age >= shape.LastsFor;

        public bool Covers(Body body) => body.Overlaps(left, bottom, right, above);

        /// <summary>True once for each player it hurts.</summary>
        public bool TryHit(int player, Body body) => !IsOver && Covers(body) && hurt.Add(player);

        public void Passes(double seconds) => age += seconds;
    }
}
