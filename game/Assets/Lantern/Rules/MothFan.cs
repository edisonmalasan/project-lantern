using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// Shots fanned out, flying straight from where they left towards what was aimed at in that moment: a FanShape, first
    /// the moths of one pour of the Moth Lamp. The Host's.
    /// </summary>
    public sealed class MothFan
    {
        private struct Moth
        {
            public float X, Y, Right, Up, Gone;
            public bool Flies;
        }

        private readonly FanShape shape;
        private readonly Moth[] moths;
        private readonly HashSet<int> hurt = new HashSet<int>();

        /// <summary>The Moth Lamp's.</summary>
        public MothFan(float fromX, float fromY, float toX, float toY)
            : this(fromX, fromY, toX, toY, (FanShape)Mob.Of(MobKind.MothLamp).Attack) { }

        public MothFan(float fromX, float fromY, float toX, float toY, FanShape shape)
        {
            this.shape = shape ?? throw new ArgumentNullException(nameof(shape));
            moths = new Moth[shape.Shots];
            double apart = shape.Shots > 1 ? shape.Degrees / (shape.Shots - 1) : 0;
            double toward = Math.Atan2(toY - fromY, toX - fromX);
            for (int i = 0; i < moths.Length; i++)
            {
                double angle = toward + (i - (shape.Shots - 1) / 2.0) * apart * Math.PI / 180;
                moths[i] = new Moth
                {
                    X = fromX, Y = fromY, Right = (float)Math.Cos(angle), Up = (float)Math.Sin(angle), Flies = true
                };
            }
        }

        public int Count => moths.Length;

        public bool IsFlying(int moth) => moths[moth].Flies;

        public (float X, float Y) At(int moth) => (moths[moth].X, moths[moth].Y);

        // The Host keeps the uninterrupted flight for delayed reports. A wall that changed since then
        // must not change which part of the way this shot actually travelled.
        internal double FlewFor(int shot) => moths[shot].Gone / shape.Speed;

        internal Body? AtTime(int shot, double age)
        {
            Moth moth = moths[shot];
            if (age < 0 || age >= shape.Far / shape.Speed || !moth.Flies && age >= FlewFor(shot))
                return null;
            float back = moth.Gone - (float)(age * shape.Speed);
            return new Body(moth.X - back * moth.Right, moth.Y - back * moth.Up, shape.Across, shape.Across);
        }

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

        private float Radius => shape.Across / 2;

        /// <summary>
        /// A moth ends at a solid Block and after its way; a Platform lets it through. With the objects a shut door stops it
        /// too: give them for the letters of the Lost Postman.
        /// </summary>
        public void Passes(World world, double seconds, WorldObjects objects = null)
        {
            for (int i = 0; i < moths.Length; i++)
            {
                ref Moth moth = ref moths[i];
                if (!moth.Flies)
                    continue;
                float go = (float)Math.Min(shape.Speed * seconds, shape.Far - moth.Gone);
                float x = moth.X + moth.Right * go, y = moth.Y + moth.Up * go;
                if (CellCast.First(world, moth.X, moth.Y, x, y, Radius, platformsStop: false, objects: objects) is CellHit wall)
                {
                    moth.X = wall.X;
                    moth.Y = wall.Y;
                    moth.Gone += go * wall.Along;
                    moth.Flies = false;
                    continue;
                }
                moth.X = x;
                moth.Y = y;
                moth.Gone += go;
                moth.Flies = moth.Gone < shape.Far - CellCast.Hair;
            }
        }

        /// <summary>
        /// True when a moth hurts this player now: that moth is gone. One fan hurts a player once, so the others pass
        /// through them.
        /// </summary>
        public bool Hurts(int player, Body body) => Hurts(player, body, out _);

        /// <summary>Also gives the shot to name in HurtBy.Letter, or -1 if none hit.</summary>
        public bool Hurts(int player, Body body, out int shot)
        {
            shot = -1;
            if (hurt.Contains(player))
                return false;
            for (int i = 0; i < moths.Length; i++)
                if (moths[i].Flies && body.Touches(moths[i].X, moths[i].Y, Radius))
                {
                    moths[i].Flies = false;
                    hurt.Add(player);
                    shot = i;
                    return true;
                }
            return false;
        }

        /// <summary>
        /// The Porch Light's moths round this player stop one that would hurt them now: which one, or null. It is gone,
        /// and the others may still hurt them. The caller asks first whether they can (WorldGuest.StopsLeft).
        /// </summary>
        public int? Stops(int player, Body body)
        {
            if (!hurt.Contains(player))
                for (int i = 0; i < moths.Length; i++)
                    if (moths[i].Flies && body.Touches(moths[i].X, moths[i].Y, Radius))
                    {
                        moths[i].Flies = false;
                        return i;
                    }
            return null;
        }

        /// <summary>The Host says that somebody stopped this one.</summary>
        public void TakeOut(int moth)
        {
            if (moth >= 0 && moth < moths.Length)
                moths[moth].Flies = false;
        }

        /// <summary>A blow, a shot or a flame of a player: every moth it touches is gone. Gives how many.</summary>
        public int Clear(Body area) => Clear(area, out _);

        /// <summary>Each bit names one shot taken out by this blow, for ReturnLetter.</summary>
        public int Clear(Body area, out int mask)
        {
            mask = 0;
            int cleared = 0;
            for (int i = 0; i < moths.Length; i++)
                if (moths[i].Flies && area.Touches(moths[i].X, moths[i].Y, Radius))
                {
                    moths[i].Flies = false;
                    mask |= 1 << i;
                    cleared++;
                }
            return cleared;
        }
    }
}
