namespace Lantern.Rules
{
    /// <summary>Why no thread is tied to a Block. The numbers are sent: never change one.</summary>
    public enum ThreadRefusal : byte
    {
        /// <summary>One is, or there was nothing to say no to.</summary>
        None = 0,
        /// <summary>No Block there, or it has no such side.</summary>
        NothingThere = 1,
        /// <summary>A Block that no thread holds, such as a Platform.</summary>
        DoesNotHold = 2,
        /// <summary>Loose ground.</summary>
        Loose = 3,
        TooFar = 4,
        /// <summary>Something is in the way.</summary>
        Covered = 5,
        /// <summary>This request, or a later one of the same player, was answered before.</summary>
        AlreadyAnswered = 6
    }

    /// <summary>
    /// A thread tied to a Block: which one, on which side, and where that is. The cell and the side say the place, so
    /// every PC finds the same one.
    /// </summary>
    public readonly struct ThreadHold
    {
        public readonly Spot Spot;
        public readonly CellSide Side;
        /// <summary>The middle of that side, in Blocks.</summary>
        public readonly float X, Y;

        public ThreadHold(Spot spot, CellSide side, float x, float y)
        {
            Spot = spot;
            Side = side;
            X = x;
            Y = y;
        }
    }

    /// <summary>
    /// The numbers of the choice and of the Host's answer. The first four are those of hooks, in the Tether asset; the
    /// others are in docs/sandbox/world.md, "Which Block it takes".
    /// </summary>
    public sealed class ThreadTuning
    {
        /// <summary>In Blocks.</summary>
        public float Reach = 6;
        /// <summary>How far off the aim a side may be, with mouse or right stick, and without.</summary>
        public float HelpDegrees = 40, LooseDegrees = 80;
        /// <summary>How much the nearer one is preferred.</summary>
        public float NearnessWeight = 0.5f;
        /// <summary>How much better another must be before the choice moves to it.</summary>
        public float Stickiness = 0.08f;
        /// <summary>How much better a Block must be to be taken in place of a hook or lamp post.</summary>
        public float HookMargin = 0.25f;

        // The button's and a friend's, for ThreadHand: those of Step 0, in the Tether asset. Seconds and Blocks.
        public float MinLength = 1.5f, BreakStretch = 1.5f, PressEarly = 0.15f;
        public float TapTime = 0.18f, PullTime = 0.5f, ReattachDelay = 0.5f, FriendPointDegrees = 10;
    }

    /// <summary>What a player's thread would take: a hold, or why none.</summary>
    public readonly struct ThreadChoice
    {
        public readonly ThreadHold? Hold;
        /// <summary>Smaller is better, counted as a hook's is: to weigh the two against each other.</summary>
        public readonly float Score;
        /// <summary>Without a hold: why, and of which Block. None where there is nothing to say no to.</summary>
        public readonly ThreadRefusal Refusal;
        public readonly Spot RefusedAt;

        public ThreadChoice(ThreadHold hold, float score)
        {
            Hold = hold;
            Score = score;
            Refusal = ThreadRefusal.None;
            RefusedAt = default;
        }

        public ThreadChoice(ThreadRefusal refusal, Spot at)
        {
            Hold = null;
            Score = float.MaxValue;
            Refusal = refusal;
            RefusedAt = at;
        }
    }
}
