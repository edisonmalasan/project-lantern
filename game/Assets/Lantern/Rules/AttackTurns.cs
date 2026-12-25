using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// Who may attack right now: at most three Mobs go for one player at once, and the others wait; of some kinds fewer
    /// (Mob.MostAtOnce). The Host's. A turn
    /// is given back when the attack ends or the Mob is gone. Mobs and players are told by numbers of the caller's.
    /// </summary>
    public sealed class AttackTurns
    {
        public const int AtOnce = 3;

        // For each Mob with a turn, whom it attacks, and which kind it is if somebody said.
        private readonly Dictionary<int, (int Player, MobKind Kind)> turns = new Dictionary<int, (int, MobKind)>();

        public bool Has(int mob) => turns.ContainsKey(mob);

        /// <summary>
        /// Whether this Mob may attack this player now. A turn it had for another player is over either way. Say its kind
        /// if that has a rule of its own.
        /// </summary>
        public bool TryTake(int mob, int player, MobKind kind = MobKind.None)
        {
            turns.Remove(mob);
            int taken = 0, alike = 0;
            foreach ((int Player, MobKind Kind) other in turns.Values)
                if (other.Player == player)
                {
                    taken++;
                    if (other.Kind == kind)
                        alike++;
                }
            int most = kind == MobKind.None ? 0 : Mob.Of(kind).MostAtOnce;
            if (taken >= AtOnce || most > 0 && alike >= most)
                return false;
            turns.Add(mob, (player, kind));
            return true;
        }

        public void Give(int mob) => turns.Remove(mob);

        /// <summary>A player left: the turns for them are over.</summary>
        public void Forget(int player)
        {
            var theirs = new List<int>();
            foreach (KeyValuePair<int, (int Player, MobKind Kind)> turn in turns)
                if (turn.Value.Player == player)
                    theirs.Add(turn.Key);
            foreach (int mob in theirs)
                turns.Remove(mob);
        }
    }
}
