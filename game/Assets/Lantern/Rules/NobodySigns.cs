using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// One per PC. Read Nobody Home's parts each picture, including a late join. The glow fills locally.
    /// Only the Host decides when the thing has actually counted.
    /// </summary>
    public sealed class NobodySigns
    {
        public const float GuardReach = 2;
        public const double Seconds = 10;

        public bool Light { get; private set; }
        public bool Table { get; private set; }
        public bool Chair { get; private set; }
        public bool Visible => Light || Table || Chair;

        /// <summary>While Glowing is present, light the floor from Left to Right at Floor.</summary>
        public BossPart? Glowing { get; private set; }
        public float Left => Glowing.Value.X - GuardReach;
        public float Right => Glowing.Value.X + GuardReach;
        public float Floor => Glowing.Value.Y;
        public float Glow { get; private set; }
        private double since;

        public void Read(IReadOnlyList<BossPart> parts, double now)
        {
            Light = Table = Chair = false;
            BossPart? next = null;
            foreach (BossPart part in parts)
                switch ((NobodyPart)part.Kind)
                {
                    case NobodyPart.CountedLight: Light = true; break;
                    case NobodyPart.CountedTable: Table = true; break;
                    case NobodyPart.CountedChair: Chair = true; break;
                    case NobodyPart.GlowLight:
                    case NobodyPart.GlowTable:
                    case NobodyPart.GlowChair:
                        next = part;
                        break;
                }
            if (next?.Number != Glowing?.Number)
                since = now;
            Glowing = next;
            Glow = next.HasValue ? (float)Math.Clamp((now - since) / Seconds, 0, 1) : 0;
        }
    }
}
