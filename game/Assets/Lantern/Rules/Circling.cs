using System;

namespace Lantern.Rules
{
    /// <summary>The numbers of the circle a flying Mob flies: how high over the player its middle is, and how far it reaches.</summary>
    public sealed class CircleShape
    {
        public readonly float Over, Aside;
        /// <summary>How far up and down from that height.</summary>
        public readonly float UpAndDown;

        public CircleShape(float over, float aside, float upAndDown)
        {
            Over = over;
            Aside = aside;
            UpAndDown = upAndDown;
        }
    }

    /// <summary>
    /// The circle of one flying Mob over the player it is after, the Host's. It hurts nobody there. Where it is on it goes
    /// on by itself, and is no faster than Mob.Speed; the Mob follows it as Next says, round what is in its way.
    /// </summary>
    public sealed class Circling
    {
        // As near as the middle of a Spot is to any place in it.
        private const float There = 0.75f;

        private readonly Mob mob;
        private double turned;

        public Circling(Mob mob) => this.mob = mob.Circle == null
            ? throw new ArgumentException("It does not circle.", nameof(mob))
            : mob;

        public void Passes(double seconds) => turned += seconds * mob.Speed / mob.Circle.Aside;

        public void Passes(double seconds, MobState it, double now, bool held = false) =>
            turned += seconds * it.TravelSpeed(now, held) / mob.Circle.Aside;

        /// <summary>The place it wants to be at now.</summary>
        public (float X, float Y) Over(Body player) => (player.X + mob.Circle.Aside * (float)Math.Cos(turned),
            player.Y + mob.Circle.Over + mob.Circle.UpAndDown * (float)Math.Sin(turned));

        /// <summary>
        /// Its next step there, one Spot. Where the circle has no room, as in a cave, it goes as near to it as it can. Ask
        /// when it has finished a step, never every frame.
        /// </summary>
        public Spot Next(World world, Spot from, Body player)
        {
            (float x, float y) = Over(player);
            return MobFloating.Way(world, mob, from, x, y, There);
        }
    }
}
