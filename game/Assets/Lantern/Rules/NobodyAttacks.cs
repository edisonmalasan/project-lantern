using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>What Nobody Home does. The numbers are sent: never change one.</summary>
    public enum NobodyMove
    {
        Slam = 0,
        Gust = 1,
        Cough = 2,
        Fetch = 3,
        Calm = 4,
        Tilt = 5
    }

    /// <summary>The kinds of his Boss Parts. The numbers are sent: never change one.</summary>
    public enum NobodyPart : byte
    {
        /// <summary>The little door of his stove, a part only while it is open.</summary>
        Door = 1,
        Set = 2,
        // One sign per kind of furniture. Its position is the middle of the lower edge.
        GlowLight = 3, GlowTable = 4, GlowChair = 5,
        CountedLight = 6, CountedTable = 7, CountedChair = 8,
        TippedLight = 9, TippedTable = 10, TippedChair = 11,
        TippedTurnLight = 12, TippedTurnTable = 13, TippedTurnChair = 14,
        HenHouse = 15, Bench = 16, Barrel = 17, LetterBox = 18,
        Calm = 19, Spent = 20
    }

    /// <summary>
    /// The Host's: what Nobody Home does next, and to whom. Never a Slam after a Slam, never the same three times, a Gust
    /// after three attacks without one, and below half a Fetch after two without one; if both are due, the Gust first. A
    /// Fetch only below half. Only what is built is ever chosen.
    /// </summary>
    public sealed class NobodyChooser
    {
        private readonly NobodyMove[] built;
        private readonly BossTurns turns;
        private NobodyMove? last;
        private int sinceGust, sinceFetch;

        /// <summary>Given n, draw gives a whole number from 0 to n - 1. built: the moves that there are so far.</summary>
        public NobodyChooser(Func<int, int> draw, params NobodyMove[] built)
        {
            this.built = built.Where(move => (int)move <= (int)NobodyMove.Fetch).ToArray();
            turns = new BossTurns(draw);
        }

        /// <summary>A fight begins: nothing of the last one counts.</summary>
        public void Begin()
        {
            turns.Forget();
            last = null;
            sinceGust = sinceFetch = 0;
        }

        /// <summary>standing: the players who stand in the house. Null if none does.</summary>
        public (NobodyMove Move, int Target)? Next(bool belowHalf, IReadOnlyList<int> standing)
        {
            if (standing.Count == 0)
                return null;
            NobodyMove move = Choose(belowHalf);
            turns.Did((int)move);
            last = move;
            sinceGust = move == NobodyMove.Gust ? 0 : sinceGust + 1;
            sinceFetch = !belowHalf || move == NobodyMove.Fetch ? 0 : sinceFetch + 1;
            return (move, turns.Next(standing));
        }

        private NobodyMove Choose(bool belowHalf)
        {
            if (sinceGust >= 3 && built.Contains(NobodyMove.Gust))
                return NobodyMove.Gust;
            if (belowHalf && sinceFetch >= 2 && built.Contains(NobodyMove.Fetch))
                return NobodyMove.Fetch;
            int[] allowed = built.Where(move => (belowHalf || move != NobodyMove.Fetch) && !(move == NobodyMove.Slam && last == move))
                .Select(move => (int)move).ToArray();
            // With nothing else built it is the Slam again; and whatever else is alone is not asked about.
            return allowed.Length == 0 ? NobodyMove.Slam : (NobodyMove)(allowed.Length == 1 ? allowed[0] : turns.Any(allowed));
        }
    }

    /// <summary>
    /// What Move and Details of a BossAttack mean for Nobody Home. Move is a NobodyMove. The Host and every Guest make the
    /// attack from the same order with Strike, at once when they hear of it.
    /// </summary>
    public static class NobodyOrders
    {
        /// <summary>setLeft: the column of the sliding set's left edge when he begins.</summary>
        public static float[] Slam(float setLeft) => new[] { setLeft };

        /// <summary>setLeft as for a Slam. The set goes to the end of the room that is said.</summary>
        public static float[] Gust(float setLeft, bool toTheRight) => new[] { setLeft, toTheRight ? 1f : 0 };

        /// <summary>A Cough always flies the same way: the order says nothing.</summary>
        public static float[] Cough() => new float[0];

        /// <summary>Null if it is no order of his.</summary>
        public static BossStrike Strike(BossAttack attack, NobodyHouse house) => ((NobodyMove)attack.Move, attack.Details.Count) switch
        {
            (NobodyMove.Slam, 1) => new NobodySlam(house, attack.Details[0]),
            (NobodyMove.Gust, 2) => new NobodyGust(house, attack.Details[0], attack.Details[1] != 0),
            (NobodyMove.Cough, 0) => new NobodyCough(house),
            (NobodyMove.Fetch, 2 or 4) => new NobodyFetch(house, attack.Details),
            _ => null
        };
    }

    /// <summary>The floor of the house, and the top of the sliding set, hurt whoever is not in the air.</summary>
    public sealed class NobodySlam : BossStrike
    {
        private const float Warn = 1, Hurts = 0.15f, High = 0.5f - Boss.Margin;
        public NobodySlam(NobodyHouse house, float setLeft)
        {
            Area inside = house.Inside;
            float floor = inside.Y, left = inside.X, right = inside.Right + 1;
            var strips = new List<DangerStrip> { Level(left, right, floor) };
            // Its column is counted in the house, as all columns are.
            float from = Math.Max(left, house.Whole.X + setLeft + Boss.Margin),
                to = Math.Min(right, house.Whole.X + setLeft + NobodyHouse.SetWide - Boss.Margin);
            if (from < to)
                strips.Add(Level(from, to, floor + NobodyHouse.SetHigh));
            Warned = strips;
            Warning = Warn;
            Length = Warn + Hurts;
        }

        public override IReadOnlyList<DangerStrip> Warned { get; }

        public override IEnumerable<DangerStrip> Hurting(float time) => time >= Warning && time <= Length ? Warned : Nothing;

        protected override IEnumerable<DangerStrip> Breaking(float time) => Hurting(time);

        private static DangerStrip Level(float left, float right, float bottom) =>
            new DangerStrip(left, right, bottom, bottom, bottom + High, bottom + High);
    }
}
