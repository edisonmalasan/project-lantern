using System;
using System.Collections.Generic;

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

    /// <summary>
    /// Only on the Host: answers every player's request to hang from a Block, also the Host's own, in the manner of
    /// BlockHost. It remembers no threads; ask ThreadAim.Holds when a cell changes.
    /// </summary>
    public sealed class ThreadHost
    {
        // How far a player may be from where the Host sees them: what the Host sees is older.
        private const float Behind = 3f;
        // Room for the rounding of the two PCs' numbers.
        private const float Hair = 0.01f;

        private readonly World world;
        private readonly ThreadTuning tuning;
        // The last request of each player that was answered.
        private readonly Dictionary<int, int> answered = new Dictionary<int, int>();

        public ThreadHost(World world, ThreadTuning tuning)
        {
            this.world = world ?? throw new ArgumentNullException(nameof(world));
            this.tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
        }

        /// <summary>player is a number of the caller's choice; seen is where the Host sees that player.</summary>
        public ThreadAnswer Decide(int player, ThreadRequest request, Body seen) =>
            new ThreadAnswer(request.Number, request.Spot, request.Side, Judge(player, request, seen), world[request.Spot]);

        private ThreadRefusal Judge(int player, ThreadRequest request, Body seen)
        {
            if (answered.TryGetValue(player, out int last) && request.Number <= last)
                return ThreadRefusal.AlreadyAnswered;
            answered[player] = request.Number;

            // A place that is no number is near nobody.
            if (!seen.IsWithin(Behind, request.FromX, request.FromY))
                return ThreadRefusal.TooFar;
            Block block = world[request.Spot];
            // Outside the World is Frame, which Holds knows nothing of.
            if (!block.CarriesFeet)
                return ThreadRefusal.NothingThere;
            if (!block.HoldsThread)
                return ThreadAim.Why(block);
            if (!(ThreadAim.Holds(world, request.Spot, request.Side) is ThreadHold hold))
                return ThreadRefusal.NothingThere;
            float x = hold.X - request.FromX, y = hold.Y - request.FromY;
            if (x * x + y * y > (tuning.Reach + Hair) * (tuning.Reach + Hair))
                return ThreadRefusal.TooFar;
            // With nothing between, and the side towards the player.
            return ThreadAim.IsInView(world, request.FromX, request.FromY, hold) ? ThreadRefusal.None : ThreadRefusal.Covered;
        }

        /// <summary>The player has left. If they come back, their requests are counted from the start again.</summary>
        public void Forget(int player) => answered.Remove(player);
    }
}
