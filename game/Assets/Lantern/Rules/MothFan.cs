using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// The moths of one pour, flying straight from where they left towards what was brightest at that moment. The Host's.
    /// How fast and how far they fly and how large each is are the Moth Lamp's numbers.
    /// </summary>
    public sealed class MothFan
    {
        private struct Moth
        {
            public float X, Y, Right, Up, Gone;
            public bool Flies;
        }

        private readonly Moth[] moths = new Moth[MothLamp.Moths];
        private readonly HashSet<int> hurt = new HashSet<int>();

        public MothFan(float fromX, float fromY, float toX, float toY, FanShape shape) : this(fromX, fromY, toX, toY) { }

        public MothFan(float fromX, float fromY, float toX, float toY)
        {
            double toward = Math.Atan2(toY - fromY, toX - fromX);
            for (int i = 0; i < moths.Length; i++)
            {
                double angle = toward + (i - (MothLamp.Moths - 1) / 2.0) * MothLamp.ApartDegrees * Math.PI / 180;
                moths[i] = new Moth
                {
                    X = fromX, Y = fromY, Right = (float)Math.Cos(angle), Up = (float)Math.Sin(angle), Flies = true
                };
            }
        }

        public int Count => moths.Length;

        public bool IsFlying(int moth) => moths[moth].Flies;

        public (float X, float Y) At(int moth) => (moths[moth].X, moths[moth].Y);

        public bool IsOver
        {
            get
            {
                foreach (Moth moth in moths)
                    if (moth.Flies)
                        return false;
                return true;
            }
        }

        private static float Radius => Mob.Of(MobKind.MothLamp).ShotWidth / 2;

        /// <summary>A moth ends at a solid Block and after its way; a Platform lets it through.</summary>
        public void Passes(World world, double seconds)
        {
            Mob lamp = Mob.Of(MobKind.MothLamp);
            for (int i = 0; i < moths.Length; i++)
            {
                ref Moth moth = ref moths[i];
                if (!moth.Flies)
                    continue;
                float go = (float)Math.Min(lamp.AttackSpeed * seconds, lamp.AttackFar - moth.Gone);
                float x = moth.X + moth.Right * go, y = moth.Y + moth.Up * go;
                if (CellCast.First(world, moth.X, moth.Y, x, y, Radius, platformsStop: false) != null)
                {
                    moth.Flies = false;
                    continue;
                }
                moth.X = x;
                moth.Y = y;
                moth.Gone += go;
                moth.Flies = moth.Gone < lamp.AttackFar - CellCast.Hair;
            }
        }

        /// <summary>
        /// True when a moth hurts this player now: that moth is gone. One fan hurts a player once, so the others pass
        /// through them.
        /// </summary>
        public bool Hurts(int player, Body body)
        {
            if (hurt.Contains(player))
                return false;
            for (int i = 0; i < moths.Length; i++)
                if (moths[i].Flies && body.Touches(moths[i].X, moths[i].Y, Radius))
                {
                    moths[i].Flies = false;
                    hurt.Add(player);
                    return true;
                }
            return false;
        }

        /// <summary>A blow, a shot or a flame of a player: every moth it touches is gone. Gives how many.</summary>
        public int Clear(Body area)
        {
            int cleared = 0;
            for (int i = 0; i < moths.Length; i++)
                if (moths[i].Flies && area.Touches(moths[i].X, moths[i].Y, Radius))
                {
                    moths[i].Flies = false;
                    cleared++;
                }
            return cleared;
        }
    }
}
