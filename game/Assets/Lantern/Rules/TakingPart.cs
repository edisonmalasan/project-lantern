using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// Who gets drops when a Mob falls: who hit it, and who in the last ten seconds healed, freed, pulled or passed
    /// Light to one who did. A Ghost counts. The Host's; docs/sandbox/weapons-and-rarity.md, section 6. Mobs and
    /// players are told by numbers of the caller's, and now is the Host's time in seconds.
    /// </summary>
    public sealed class TakingPart
    {
        public const double HelpCountsFor = 10;

        private readonly HashSet<(int Mob, int Player)> hits = new HashSet<(int, int)>();
        private readonly List<(int Helper, int Helped, double At)> helps = new List<(int, int, double)>();

        public void Hit(int mob, int player) => hits.Add((mob, player));

        public void Helped(int helper, int helped, double now)
        {
            // What is too old to count again is dropped.
            helps.RemoveAll(help => now - help.At > HelpCountsFor);
            helps.Add((helper, helped, now));
        }

        /// <summary>Everybody who takes part in this Mob's fall if it is now, in the order of their numbers.</summary>
        public IReadOnlyList<int> Of(int mob, double now)
        {
            var hitters = new HashSet<int>();
            foreach ((int Mob, int Player) hit in hits)
                if (hit.Mob == mob)
                    hitters.Add(hit.Player);
            var all = new SortedSet<int>(hitters);
            foreach ((int Helper, int Helped, double At) help in helps)
                if (now - help.At <= HelpCountsFor && hitters.Contains(help.Helped))
                    all.Add(help.Helper);
            return new List<int>(all);
        }

        /// <summary>
        /// A player left: their hits and their help are gone, and so is the help they got. Whoever is given their number
        /// next starts with nothing.
        /// </summary>
        public void Forget(int player)
        {
            hits.RemoveWhere(hit => hit.Player == player);
            helps.RemoveAll(help => help.Helper == player || help.Helped == player);
        }

        /// <summary>The Mob is beaten or taken away.</summary>
        public void Gone(int mob) => hits.RemoveWhere(hit => hit.Mob == mob);
    }
}
