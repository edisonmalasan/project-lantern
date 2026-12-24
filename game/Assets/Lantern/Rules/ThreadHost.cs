namespace Lantern.Rules
{
    /// <summary>
    /// "My thread is on this cell." Anything may stand in it, because it comes from another PC.
    /// </summary>
    public readonly struct ThreadRequest
    {
        /// <summary>Each request of a player has a higher number than the one before.</summary>
        public readonly int Number;
        public readonly Spot Spot;
        public readonly CellSide Side;
        /// <summary>The middle of the player on their own PC as the thread took hold.</summary>
        public readonly float FromX, FromY;

        public ThreadRequest(int number, Spot spot, CellSide side, float fromX, float fromY)
        {
            Number = number;
            Spot = spot;
            Side = side;
            FromX = fromX;
            FromY = fromY;
        }
    }

    /// <summary>What the Host says to it. After a no, whoever asked knows what is truly at that Spot.</summary>
    public readonly struct ThreadAnswer
    {
        public readonly int Number;
        public readonly Spot Spot;
        public readonly CellSide Side;
        /// <summary>None means yes.</summary>
        public readonly ThreadRefusal Refusal;
        public readonly Block Truth;

        public ThreadAnswer(int number, Spot spot, CellSide side, ThreadRefusal refusal, Block truth)
        {
            Number = number;
            Spot = spot;
            Side = side;
            Refusal = refusal;
            Truth = truth;
        }
    }

    /// <summary>Only on the Host: answers every player's request to hang from a Block. Not written yet.</summary>
    public sealed class ThreadHost
    {
        public ThreadHost(World world, ThreadTuning tuning)
        {
        }

        public ThreadAnswer Decide(int player, ThreadRequest request, Body seen) => default;

        public void Forget(int player)
        {
        }
    }
}
