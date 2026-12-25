using System.Collections.Generic;

namespace Lantern.Rules
{
    // What this PC knows of what everybody wears (#76). A stand-in: the tests come first.
    public sealed partial class WorldGuest
    {
        public IReadOnlyDictionary<WearPlace, Thing> WornBy(int player) => new Dictionary<WearPlace, Thing>();
        public Refusal TakeOff(WearPlace where, Body player) => Refusal.Changed;
        public bool IsMoving(WearPlace where) => false;
    }
}
