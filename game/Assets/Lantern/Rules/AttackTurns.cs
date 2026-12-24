using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// Who may attack right now: at most three Mobs go for one player at once, and the others wait. The Host's. A turn
    /// is given back when the attack ends or the Mob is gone. Mobs and players are told by numbers of the caller's.
    /// </summary>
    public sealed class AttackTurns
    {
        public const int AtOnce = 3;

        // For each Mob with a turn, whom it attacks.
        private readonly Dictionary<int, int> turns = new Dictionary<int, int>();

        public bool Has(int mob) => turns.ContainsKey(mob);

        /// <summary>
        /// Whether this Mob may attack this player now. A turn it had for another player is over either way.
        /// </summary>
        public bool TryTake(int mob, int player)
        {
            turns.Remove(mob);
            int taken = 0;
            foreach (int other in turns.Values)
                if (other == player)
                    taken++;
            if (taken >= AtOnce)
                return false;
            turns.Add(mob, player);
            return true;
        }

        public void Give(int mob) => turns.Remove(mob);

        /// <summary>A player left: the turns for them are over.</summary>
        public void Forget(int player)
        {
            var theirs = new List<int>();
            foreach (KeyValuePair<int, int> turn in turns)
                if (turn.Value == player)
                    theirs.Add(turn.Key);
            foreach (int mob in theirs)
                turns.Remove(mob);
        }
    }
}
