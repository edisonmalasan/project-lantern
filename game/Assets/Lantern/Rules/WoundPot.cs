using System;

namespace Lantern.Rules
{
    /// <summary>The lizard's second body. One on the Host, driven like other Hopping Mobs.</summary>
    public sealed class WoundPot
    {
        private readonly Hopping hops;

        public WoundPot(Spot at) => hops = new Hopping(Mob.WoundPot, at);

        /// <summary>After a pull or a push, start again from the new place.</summary>
        public void Put(Spot at) => hops.Put(at);

        /// <summary>
        /// Give this to MobsThere.Set. Keep the same act on the ground and in the air. A hop names its
        /// destination, as for Hop.Of. A standing pot has no aim.
        /// </summary>
        public MobState Step(World world, MobState it, Body target, double now, double seconds, bool held)
        {
            HopStep step = hops.Passes(world, seconds, held);
            Body here = hops.Body;
            it = it.At(here.X, here.Y, it.FacesRight);
            if (step != HopStep.Nothing || hops.Now == null && it.AimX != 0)
                return it.Doing(MobAct.WoundPot, now);
            if (!hops.IsReady || it.IsStuck(now) || !hops.Start(world, MobWalking.Way(world, it.Line, hops.At, target).Next, it, now, held))
                return it;
            Body to = hops.Now.At(hops.Now.Seconds);
            return it.At(here.X, here.Y, target.X >= here.X).Doing(MobAct.WoundPot, now, to.X, to.Y);
        }

        internal static bool Landed(MobState before, MobState after) =>
            before.Kind == MobKind.LooseEnd && before.Act == MobAct.WoundPot && after.Act == MobAct.WoundPot
            && before.AimX != 0 && after.AimX == 0 && before.AimX == after.X && before.AimY == after.Y;

        /// <summary>On the player's own PC at PotLanded. How far to move them, stopping at a wall.</summary>
        public static int Push(MobState pot, Body player)
        {
            Body body = pot.Room;
            if (Math.Abs(body.X - player.X) > (body.Width + player.Width) / 2
                || Math.Abs(body.Y - player.Y) >= (body.Height + player.Height) / 2)
                return 0;
            return player.X > body.X || player.X == body.X && pot.FacesRight ? 1 : -1;
        }
    }
}
