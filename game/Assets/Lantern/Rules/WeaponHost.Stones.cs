using System;

namespace Lantern.Rules
{
    public sealed partial class WeaponHost
    {
        /// <summary>The Host's copy of a stone that is, or was until a moment ago, in the air; null if it knows none.</summary>
        public SkipStone StoneOf(int thrower, int throwUse) => throw new NotImplementedException();

        /// <summary>
        /// A player's PC says that the use `use` of theirs batted a stone. x, y: where it was held; leaves: when it flew
        /// on; skips: how many their PC counted.
        /// </summary>
        public HitRefusal Bat(int player, int use, int thrower, int throwUse, int flight, float x, float y, float dirX,
            float dirY, bool facesLeft, double leaves, int skips, World world, double now) => throw new NotImplementedException();

        /// <summary>A player's PC says that a stone of theirs hit, in this flight, at this time.</summary>
        public HitAnswer HitStone(int player, int thrower, int throwUse, int flight, int enemy, Body target, double time,
            World world, double now) => throw new NotImplementedException();
    }
}
