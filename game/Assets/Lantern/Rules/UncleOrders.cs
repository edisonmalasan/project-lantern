using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>What he looks like: his shape, whether it has a notch, and how many things are out of him already.</summary>
    public readonly struct UncleForm
    {
        public readonly UncleShape Shape;
        public readonly bool HasNotch;
        public readonly int ThingsOut;

        public UncleForm(UncleShape shape, bool hasNotch, int thingsOut)
        {
            if (shape > UncleShape.Three || thingsOut < 0 || thingsOut >= Uncle.Hill.Length)
                throw new ArgumentOutOfRangeException(nameof(shape), "He never looks like that.");
            Shape = shape;
            HasNotch = hasNotch;
            ThingsOut = thingsOut;
        }

        /// <summary>His box, or that of each little one.</summary>
        public (int Wide, int High) Box => Shape switch
        {
            UncleShape.Tower => (Uncle.TowerWide, Uncle.TowerHigh),
            UncleShape.Pancake => (Uncle.PancakeWide, Uncle.PancakeHigh),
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
        // Which way, his form, which of his bodies; then the targets.
        private const int BeforeTargets = 5;

        /// <summary>
        /// body: which of the three, else 0. targets: only for Pips, where the one or two players stand.
        /// </summary>
        public static float[] Details(bool right, UncleForm form, int body, params float[] targets) =>
            new[] { right ? 1f : 0, (float)form.Shape, form.HasNotch ? 1f : 0, form.ThingsOut, body }.Concat(targets).ToArray();

        /// <summary>How he looks when this attack begins, so that whoever came in late sees it too. Null if it is no order of his.</summary>
        public static UncleForm? Form(BossAttack attack)
        {
            IReadOnlyList<float> said = attack.Details;
            return said.Count >= BeforeTargets && IsUpTo(said[1], (int)UncleShape.Three) && IsUpTo(said[3], Uncle.Hill.Length - 1)
                ? new UncleForm((UncleShape)said[1], said[2] != 0, (int)said[3])
                : (UncleForm?)null;
        }

        /// <summary>Which of the three little ones it is. Only for an order of his.</summary>
        public static int Body(BossAttack attack) => (int)attack.Details[4];

        /// <summary>Null if it is no order of his, or none with a shape.</summary>
        public static BossStrike Strike(BossAttack attack, World world, UncleGreen green)
        {
            if (!(Form(attack) is UncleForm form) || !IsUpTo(attack.Details[4], Uncle.LittleOnes - 1))
                return null;
            bool right = attack.Details[0] != 0;
            (int wide, int high) = form.Box;
            // He is never further out than the walls let him, nor is a player.
            float from = green.AtMost(attack.FromX, wide);
            float[] targets = attack.Details.Skip(BeforeTargets).Select(x => green.AtMost(x, 1)).ToArray();
            return ((UncleMove)attack.Move, form.Shape, targets.Length) switch
            {
                (UncleMove.Flop, UncleShape.Hill, 0) => new UncleFlop(world, green, wide, high, from, right),
                (UncleMove.Pips, UncleShape.Hill, 1) => new UnclePips(world, green, wide, high, from, targets),
                (UncleMove.Pips, UncleShape.Hill, 2) => new UnclePips(world, green, wide, high, from, targets),
                (UncleMove.Pour, _, 0) => new UnclePour(world, green, wide, from, right),
                (UncleMove.Topple, UncleShape.Tower, 0) => UncleFall.Topple(world, green, from, right, form.HasNotch),
                (UncleMove.Clap, UncleShape.Pancake, 0) => UncleFall.Clap(world, green, from, right),
                (UncleMove.Roll, UncleShape.Ball, 0) => new UncleRoll(world, green, from, right, form.HasNotch),
                (UncleMove.LittleFlop, UncleShape.Three, 0) => UncleFlop.Little(world, green, from, right),
                (UncleMove.Bite, UncleShape.Hill, 0) => new UncleBite(green, wide, from, right),
                _ => null
            };
        }

        private static bool IsUpTo(float said, int most) => said >= 0 && said <= most && said == (int)said;
    }
}
