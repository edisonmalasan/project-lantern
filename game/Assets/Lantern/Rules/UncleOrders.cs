using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// What he looks like: his shape, whether it has a notch, how many things are out of him already, and as a tower or a
    /// pancake the hole he stays rooted in until his next Pour.
    /// </summary>
    public readonly struct UncleForm
    {
        public readonly UncleShape Shape;
        public readonly bool HasNotch;
        public readonly int ThingsOut;
        /// <summary>
        /// The first column of that hole, its width, and the column of its mouth, where his water came in; 0 if he has none.
        /// </summary>
        public readonly (int X, int Wide, int Mouth) Hole;

        public UncleForm(UncleShape shape, bool hasNotch, int thingsOut, (int X, int Wide, int Mouth) hole = default)
        {
            if (shape > UncleShape.Three || thingsOut < 0 || thingsOut >= Uncle.Hill.Length)
                throw new ArgumentOutOfRangeException(nameof(shape), "He never looks like that.");
            if (IsRooted(shape) != hole.Wide >= UncleHole.Least || hole.X < 0 || IsRooted(shape) && !IsIn(hole))
                throw new ArgumentOutOfRangeException(nameof(hole), "A tower and a pancake stand in a hole, and nobody else.");
            Shape = shape;
            HasNotch = hasNotch;
            ThingsOut = thingsOut;
            Hole = hole;
        }

        /// <summary>As he comes out of what his wave found.</summary>
        public static UncleForm Of(UncleMould mould, int thingsOut) => new UncleForm(mould.Shape, mould.HasNotch, thingsOut,
            IsRooted(mould.Shape) ? (mould.Holes[0].Area.X, mould.Holes[0].Area.Width, mould.Holes[0].Mouth) : default);

        internal static bool IsRooted(UncleShape shape) => shape == UncleShape.Tower || shape == UncleShape.Pancake;

        // Whether its mouth is one of its columns.
        internal static bool IsIn((int X, int Wide, int Mouth) hole) => hole.Mouth >= hole.X && hole.Mouth < hole.X + hole.Wide;

        /// <summary>The hole that does not count for his next Pour, by its mouth.</summary>
        public int? Leaves => IsRooted(Shape) ? Hole.Mouth : (int?)null;

        /// <summary>The middle of his box: over his hole, or else at x; moved aside only as far as a garden wall asks.</summary>
        public float Middle(UncleGreen green, float x) => green.AtMost(Hole.Wide > 0 ? Hole.X + Hole.Wide / 2f : x, Box.Wide);

        /// <summary>His box, or that of each little one.</summary>
        public (int Wide, int High) Box => Shape switch
        {
            UncleShape.Tower => (Uncle.TowerWide, Uncle.TowerHigh),
            UncleShape.Pancake => (Math.Max(Uncle.PancakeWide, Hole.Wide), Uncle.PancakeHigh),
            UncleShape.Ball => (Uncle.BallSize, Uncle.BallSize),
            UncleShape.Three => (Uncle.LittleSize, Uncle.LittleSize),
            _ => Uncle.Hill[ThingsOut]
        };
    }

    /// <summary>
    /// What Move and Details of a BossAttack mean for Great-Uncle Gulp. Move is an UncleMove. The Host and every Guest make
    /// the attack from the same order with Strike, each from its own World and at once when they hear of it.
    /// </summary>
    public static class UncleOrders
    {
        // Which way, his shape, notch and size, which of his bodies, his hole and its mouth; then the targets.
        private const int BeforeTargets = 8;

        /// <summary>
        /// body: which of the three, else 0. targets: for Pips where the one or two players stand, for a Hop where he hops
        /// to, and for ClimbsOut what that gives.
        /// </summary>
        public static float[] Details(bool right, UncleForm form, int body, params float[] targets) =>
            new[] { right ? 1f : 0, (float)form.Shape, form.HasNotch ? 1f : 0, form.ThingsOut, body, form.Hole.X, form.Hole.Wide, form.Hole.Mouth }.Concat(targets).ToArray();

        /// <summary>How he looks when this attack begins, so that whoever came in late sees it too. Null if it is no order of his.</summary>
        public static UncleForm? Form(BossAttack attack)
        {
            IReadOnlyList<float> said = attack.Details;
            if (said.Count < BeforeTargets || !IsUpTo(said[1], (int)UncleShape.Three) || !IsUpTo(said[3], Uncle.Hill.Length - 1)
                || !IsUpTo(said[4], Uncle.LittleOnes - 1) || !IsUpTo(said[5], ushort.MaxValue) || !IsUpTo(said[6], ushort.MaxValue) || !IsUpTo(said[7], ushort.MaxValue))
                return null;
            var shape = (UncleShape)said[1];
            (int, int Wide, int) hole = ((int)said[5], (int)said[6], (int)said[7]);
            bool isRooted = UncleForm.IsRooted(shape);
            return isRooted == hole.Wide >= UncleHole.Least && (!isRooted || UncleForm.IsIn(hole)) ? new UncleForm(shape, said[2] != 0, (int)said[3], hole) : (UncleForm?)null;
        }

        /// <summary>Which of the three little ones it is. Only for an order that has a Form.</summary>
        public static int Body(BossAttack attack) => (int)attack.Details[4];

        /// <summary>Null if it is no order of his, or none with a shape. things: what lies on the green.</summary>
        public static BossStrike Strike(BossAttack attack, World world, UncleGreen green, IReadOnlyList<UncleProp> things = null)
        {
            if (!(Form(attack) is UncleForm form))
                return null;
            bool right = attack.Details[0] != 0;
            (int wide, int high) = form.Box;
            // He is never further out than the walls let him, nor is a player.
            float from = form.Middle(green, attack.FromX);
            float[] targets = attack.Details.Skip(BeforeTargets).Select(x => green.AtMost(x, 1)).ToArray();
            return ((UncleMove)attack.Move, form.Shape, targets.Length) switch
            {
                (UncleMove.Flop, UncleShape.Hill, 0) => new UncleFlop(world, green, wide, high, from, right),
                (UncleMove.Pips, UncleShape.Hill or UncleShape.Tower or UncleShape.Pancake, 1 or 2) => new UnclePips(world, green, wide, high, from, targets, things),
                (UncleMove.Pour, _, 0) => new UnclePour(world, green, wide, from, right, form.Leaves),
                (UncleMove.Topple, UncleShape.Tower, 0) => UncleFall.Topple(world, green, from, right, form.HasNotch),
                (UncleMove.Clap, UncleShape.Pancake, 0) => UncleFall.Clap(world, green, wide, from, right),
                (UncleMove.Roll, UncleShape.Ball, 0) => new UncleRoll(world, green, from, right, form.HasNotch),
                (UncleMove.LittleFlop, UncleShape.Three, 0) => UncleFlop.Little(world, green, from, right),
                (UncleMove.Slurp, UncleShape.Hill, 0) => new UncleSlurp(green, wide, high, from, right),
                (UncleMove.Bite, UncleShape.Hill, 0) => new UncleBite(green, wide, from, right),
                _ => null
            };
        }

        /// <summary>
        /// The targets of UncleMove.ClimbsOut for each of his bodies, in the order of their numbers: from where he sets, and
        /// where he then stands.
        /// </summary>
        public static float[] ClimbsOut(params (float FromX, float ToX)[] bodies) => bodies.SelectMany(body => new[] { body.FromX, body.ToX }).ToArray();

        /// <summary>
        /// His way in a ClimbsOut, one for each of his bodies, or in a Hop, whose only target is where he hops to. Null if it
        /// is neither, or no order of his.
        /// </summary>
        public static IReadOnlyList<UncleWalk> Walks(BossAttack attack, UncleGreen green)
        {
            if (!(Form(attack) is UncleForm form))
                return null;
            float[] targets = attack.Details.Skip(BeforeTargets).Select(x => green.AtMost(x, form.Box.Wide)).ToArray();
            int bodies = form.Shape == UncleShape.Three ? Uncle.LittleOnes : 1;
            switch ((UncleMove)attack.Move)
            {
                case UncleMove.ClimbsOut when targets.Length == 2 * bodies:
                    return Enumerable.Range(0, bodies).Select(body => new UncleWalk(targets[2 * body], targets[2 * body + 1], Uncle.Climbs)).ToArray();
                case UncleMove.Hop when targets.Length == 1 && form.Shape == UncleShape.Hill:
                    float from = form.Middle(green, attack.FromX);
                    return new[] { new UncleWalk(from, targets[0], Math.Abs(targets[0] - from) / Uncle.HopSpeed[form.ThingsOut]) };
                default:
                    return null;
            }
        }

        private static bool IsUpTo(float said, int most) => said >= 0 && said <= most && said == (int)said;
    }
}
