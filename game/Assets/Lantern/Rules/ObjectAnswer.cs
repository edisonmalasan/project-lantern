namespace Lantern.Rules
{
    /// <summary>What the Host says to an ObjectRequest.</summary>
    public readonly struct ObjectAnswer
    {
        /// <summary>The number of the request.</summary>
        public readonly int Number;
        public readonly Spot Spot;

        /// <summary>None means yes. If anything has changed, everybody else must hear of it too.</summary>
        public readonly Refusal Refusal;

        /// <summary>What stands at the Spot now, or null.</summary>
        public readonly WorldObject Truth;

        /// <summary>After taking something away: its Item, which lies there now.</summary>
        public readonly Drop? Dropped;

        internal ObjectAnswer(ObjectRequest request, Refusal refusal, WorldObject truth, Drop? dropped = null)
        {
            Number = request.Number;
            Spot = request.Spot;
            Refusal = refusal;
            Truth = truth;
            Dropped = dropped;
        }
    }
}
