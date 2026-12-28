using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>One or two shadows. Each pair in Details is the kind and left column in the house.</summary>
    public sealed class NobodyFetch : BossStrike
    {
        private readonly float floor;
        public IReadOnlyList<(NobodyPart Kind, int Column)> Drops { get; }
        public override IReadOnlyList<DangerStrip> Warned { get; }

        /// <summary>First aim at each player's column. Leave a way between the two, even from column 11.</summary>
        public static int[] Columns(float first, float? second, Func<int, bool> free)
        {
            int Near(float at) => Math.Clamp((int)Math.Floor(at), 8, 14);
            int a = Near(first);
            bool pair = second.HasValue;
            if (pair && a == 11)
                a = first <= 11 ? 10 : 12;
            // Prefer clear floor. When none is free the shadow goes in front of what stands there.
            int[] columns = Enumerable.Range(8, 7).ToArray();
            int left = columns.Where(x => !pair || x != 11).OrderByDescending(free)
                .ThenBy(x => Math.Abs(x - a)).First();
            if (!pair)
                return new[] { left };
            int other = columns.Where(x => Math.Abs(x - left) >= 4).OrderByDescending(free)
                .ThenBy(x => Math.Abs(x - Near(second.Value))).First();
            return new[] { left, other };
        }

        internal NobodyFetch(NobodyHouse house, IReadOnlyList<float> details)
        {
            Warning = 0.8f;
            Length = Warning + Uncle.PipFalls;
            floor = house.Inside.Y;
            var drops = new List<(NobodyPart, int)>();
            var strips = new List<DangerStrip>();
            for (int i = 0; i < details.Count; i += 2)
            {
                int column = (int)details[i + 1];
                drops.Add(((NobodyPart)details[i], column));
                float left = house.Whole.X + column, top = house.Inside.Top + 1;
                strips.Add(new DangerStrip(left, left + 2, floor, floor, top, top));
            }
            Drops = drops;
            Warned = strips;
        }

        public override IEnumerable<DangerStrip> Hurting(float time)
        {
            if (time < Warning || time > Length)
                yield break;
            foreach (DangerStrip way in Warned)
            {
                float bottom = Between(way.TopLeft - 2, floor, Math.Min(1, (time - Warning) / Uncle.PipFalls));
                yield return new DangerStrip(way.Left, way.Right, bottom, bottom, bottom + 2, bottom + 2);
            }
        }

        protected override IEnumerable<DangerStrip> Breaking(float time) => Nothing;
    }
}
