using System.Collections.Generic;

namespace Lantern.Rules
{
    public sealed class CoatMind
    {
        public CoatMind(bool hangs) { }
        public bool Hangs => false;
        public bool IsStiff => false;
        public bool LeavesWhenUnseen => false;
        public bool MayAct(MobAttack attack) => false;
        public void Passes(bool isDay, bool isNear, bool isLit, bool goesFor, MobAttack attack) { }
        public static bool GoesFor(int id, Body player, IReadOnlyDictionary<int, Body> coats) => false;
    }
}
