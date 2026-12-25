using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// He opens up and breathes in. That moves whoever stands in front of him, on their own PC, and hurts nobody. Whom he
    /// swallows the Host says, by UncleBelly: from then on he breathes no longer.
    /// </summary>
    public sealed class UncleSlurp : BossStrike
    {
        private readonly DangerStrip mouth;
        private readonly float side;

        /// <summary>wide and high are his box, and fromX is its middle.</summary>
        public UncleSlurp(UncleGreen green, int wide, int high, float fromX, bool right)
        {
            side = right ? 1 : -1;
            DangerStrip InFront(float from, float to)
            {
                float a = fromX + side * from, b = fromX + side * to, top = green.Floor + high;
                float left = System.Math.Max(green.LeftWall, System.Math.Min(a, b)), end = System.Math.Min(green.RightWall, System.Math.Max(a, b));
                return new DangerStrip(left, end, green.Floor, green.Floor, top, top);
            }
            float edge = wide / 2f;
            // Players walk through him, so somebody may stand in his open mouth already.
            mouth = InFront(0, edge + Uncle.SlurpCatches);
            Air = InFront(0, edge + Uncle.SlurpFar);
            Bubble = new Body(fromX, green.Floor + Uncle.BubbleHigh / 2, Uncle.BubbleWide, Uncle.BubbleHigh);
            float toLeft = fromX - edge - green.LeftWall, toRight = green.RightWall - fromX - edge;
            SpitsTo = toRight >= toLeft ? green.RightWall - toRight / 2 : green.LeftWall + toLeft / 2;
            Warning = Uncle.SlurpWarning;
            Length = Warning + Uncle.SlurpTakes + Uncle.SlurpOpen;
        }

        /// <summary>Whoever is in it goes into him.</summary>
        public override IReadOnlyList<DangerStrip> Warned => new[] { mouth };

        /// <summary>Where the leaves fly.</summary>
        public DangerStrip Air { get; }

        /// <summary>Where they are while they are inside him. It stands on the grass.</summary>
        public Body Bubble { get; }

        /// <summary>Where he spits them to, over the longer side of the green.</summary>
        public float SpitsTo { get; }

        /// <summary>
        /// How fast this draws a player who is no Ghost, to the right if it is more than 0. hangs: on a hook, by their thread.
        /// That holds, and a push would make it let go.
        /// </summary>
        public float Draws(float time, Body player, bool hangs) =>
            !hangs && Breathes(time) && Air.Meets(player) ? -side * Uncle.SlurpSpeed : 0;

        internal bool Catches(float time, Body player) => Breathes(time) && mouth.Meets(player);

        private bool Breathes(float time) => time >= Warning && time < Warning + Uncle.SlurpTakes;

        /// <summary>Nothing: going in costs health once, and only whom UncleBelly names.</summary>
        public override IEnumerable<DangerStrip> Hurting(float time) => Nothing;

        protected override IEnumerable<DangerStrip> Breaking(float time) => Nothing;
    }
}
