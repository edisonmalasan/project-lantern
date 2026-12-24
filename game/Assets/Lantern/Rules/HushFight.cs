using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public enum HushPhase
    {
        /// <summary>He hangs whole and still until somebody hits the Clapper.</summary>
        Waiting,
        Fighting,
        /// <summary>Everybody in the fight fell. They wake at his door, and he hangs whole again.</summary>
        Lost,
        /// <summary>He is beaten until somebody wakes him again.</summary>
        Beaten
    }

    /// <summary>What a look at the fight found, to be shown to the players and done by the Host.</summary>
    public enum HushNews
    {
        None,
        /// <summary>Nobody stands in his place any more: he will heal.</summary>
        Leaving,
        /// <summary>Somebody came back in time.</summary>
        CameBack,
        /// <summary>The fight is over, and he is whole.</summary>
        Healed,
        /// <summary>One more fights: see Grown.</summary>
        Joined,
        Lost,
        /// <summary>After a loss: he can be woken again.</summary>
        HangsAgain
    }

    /// <summary>
    /// When a fight with Old Hush begins, is left, lost or won. The Host's; now is its time in seconds. It does not count
    /// his health, but says for how many players it is.
    /// </summary>
    public sealed class HushFight
    {
        /// <summary>So long he waits for somebody who left, and so long everybody waits after a loss.</summary>
        public const float HealsAfter = 3, AgainAfterLoss = 3;

        /// <summary>How long the effect Open lasts on him, whatever gives it, and how long from then until he can be opened again.</summary>
        public const float OpenFor = 1.5f, OpenAgainAfter = 5;

        private readonly HushHall hall;
        private readonly HashSet<int> fighters = new HashSet<int>();
        private double leftAt, lostAt, openedAt;
        private bool isLeft;

        public HushFight(HushHall hall) => this.hall = hall;

        public HushPhase Phase { get; private set; } = HushPhase.Waiting;

        /// <summary>His health is for this many: everybody who has stood in his place in this fight, each once.</summary>
        public int Players { get; private set; } = 1;

        /// <summary>
        /// Whether this player has stood in his place in this fight. After a loss these wake at the lamp by his door. A
        /// player who leaves the game and comes back must have the same number.
        /// </summary>
        public bool IsIn(int player) => fighters.Contains(player);

        /// <summary>Somebody hit the Clapper. True if the fight begins now, for those who stand in his place.</summary>
        public bool Strike(IReadOnlyList<BossPlayer> players)
        {
            if (Phase != HushPhase.Waiting)
                return false;
            fighters.Clear();
            Join(players);
            if (fighters.Count == 0)
                return false;
            Players = Fighting;
            isLeft = false;
            openedAt = double.NegativeInfinity;
            Phase = HushPhase.Fighting;
            return true;
        }

        /// <summary>The Host looks often. players are all in the World.</summary>
        public HushNews Look(double now, IReadOnlyList<BossPlayer> players)
        {
            if (Phase == HushPhase.Lost && now - lostAt >= AgainAfterLoss)
            {
                Phase = HushPhase.Waiting;
                return HushNews.HangsAgain;
            }
            if (Phase != HushPhase.Fighting)
                return HushNews.None;

            Join(players);
            if (players.Any(player => IsIn(player.Id)) && players.All(player => player.IsDown || !IsIn(player.Id)))
            {
                lostAt = now;
                Phase = HushPhase.Lost;
                return HushNews.Lost;
            }
            if (!players.Any(StandsInside))
                return Leave(now);
            if (isLeft)
            {
                isLeft = false;
                return HushNews.CameBack;
            }
            if (Fighting == Players)
                return HushNews.None;
            Players = Fighting;
            return HushNews.Joined;
        }

        /// <summary>
        /// His health, or the Clapper's, when more players fight: the same share of the new full health as of the old, and
        /// never less than before.
        /// </summary>
        public static int Grown(int health, int fullBefore, int fullNow) =>
            (int)(((long)health * fullNow + fullBefore - 1) / fullBefore);

        /// <summary>His health is gone. True if that ends a fight: then he leaves something for everybody.</summary>
        public bool Beat()
        {
            if (Phase != HushPhase.Fighting)
                return false;
            Phase = HushPhase.Beaten;
            return true;
        }

        /// <summary>Lamp oil was given: he hangs whole again. False if he is not beaten.</summary>
        public bool WakeAgain()
        {
            if (Phase != HushPhase.Beaten)
                return false;
            Phase = HushPhase.Waiting;
            return true;
        }

        /// <summary>Something opens him, as a third knock does. True if it can.</summary>
        public bool TryOpen(double now)
        {
            if (Phase != HushPhase.Fighting || now - openedAt < OpenAgainAfter)
                return false;
            openedAt = now;
            return true;
        }

        public bool IsOpen(double now) => Phase == HushPhase.Fighting && now - openedAt < OpenFor;

        private int Fighting => Math.Min(fighters.Count, Hush.MostPlayers);

        private HushNews Leave(double now)
        {
            if (!isLeft)
            {
                isLeft = true;
                leftAt = now;
                return HushNews.Leaving;
            }
            if (now - leftAt < HealsAfter)
                return HushNews.None;
            Phase = HushPhase.Waiting;
            return HushNews.Healed;
        }

        private void Join(IReadOnlyList<BossPlayer> players) =>
            fighters.UnionWith(players.Where(StandsInside).Select(player => player.Id));

        private bool StandsInside(BossPlayer player) => !player.IsDown && hall.Holds(player.Body);
    }
}
