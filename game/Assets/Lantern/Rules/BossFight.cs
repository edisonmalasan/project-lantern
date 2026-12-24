using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>What a look at a fight with a boss found, to be shown to the players and done by the Host.</summary>
    public enum BossNews
    {
        None,
        /// <summary>Nobody stands in its place any more: it will heal.</summary>
        Leaving,
        /// <summary>Somebody came back in time, or came in for the first time: then the next look says Joined.</summary>
        CameBack,
        /// <summary>The fight is over, and it is whole.</summary>
        Healed,
        /// <summary>One more fights: see Grown.</summary>
        Joined,
        Lost,
        /// <summary>After a loss: it can be woken again.</summary>
        CanBeWoken
    }

    /// <summary>
    /// When a fight with a boss begins, is left, lost or won. The Host's; now is its time in seconds. It does not count its
    /// health, but says for how many players it is.
    /// </summary>
    public sealed class BossFight
    {
        /// <summary>So long everybody waits after a loss.</summary>
        public const float AgainAfterLoss = 3;

        private readonly Predicate<Body> isInItsPlace;
        private readonly float healsAfter;
        private readonly HashSet<int> fighters = new HashSet<int>();
        private double leftAt, lostAt;
        private bool isLeft;

        /// <summary>
        /// isInItsPlace: whether somebody there is in the fight, such as in Old Hush's hall or near Great-Uncle Gulp.
        /// healsAfter: so many seconds it waits when nobody is.
        /// </summary>
        public BossFight(Predicate<Body> isInItsPlace, float healsAfter)
        {
            this.isInItsPlace = isInItsPlace;
            this.healsAfter = healsAfter;
        }

        public BossPhase Phase { get; private set; } = BossPhase.Waiting;

        /// <summary>Its health is for this many: everybody who has stood in its place in this fight, each once.</summary>
        public int Players { get; private set; } = 1;

        /// <summary>
        /// Whether this player has stood in its place in this fight. After a loss these wake at the lamp by its door. A
        /// player who leaves the game and comes back must have the same number.
        /// </summary>
        public bool IsIn(int player) => fighters.Contains(player);

        /// <summary>Somebody woke it. True if the fight begins now, for those who stand in its place.</summary>
        public bool Begin(IReadOnlyList<BossPlayer> players)
        {
            if (Phase != BossPhase.Waiting)
                return false;
            fighters.Clear();
            Join(players);
            if (fighters.Count == 0)
                return false;
            Players = Fighting;
            isLeft = false;
            Phase = BossPhase.Fighting;
            return true;
        }

        /// <summary>The Host looks often. players are all in the World.</summary>
        public BossNews Look(double now, IReadOnlyList<BossPlayer> players)
        {
            if (Phase == BossPhase.Lost && now - lostAt >= AgainAfterLoss)
            {
                Phase = BossPhase.Waiting;
                return BossNews.CanBeWoken;
            }
            if (Phase != BossPhase.Fighting)
                return BossNews.None;

            Join(players);
            if (players.Any(player => IsIn(player.Id)) && players.All(player => player.IsDown || !IsIn(player.Id)))
            {
                lostAt = now;
                Phase = BossPhase.Lost;
                return BossNews.Lost;
            }
            if (!players.Any(StandsInside))
                return Leave(now);
            if (isLeft)
            {
                isLeft = false;
                return BossNews.CameBack;
            }
            if (Fighting == Players)
                return BossNews.None;
            Players = Fighting;
            return BossNews.Joined;
        }

        /// <summary>
        /// Its health, or that of a Boss Part, when more players fight: the same share of the new full health as of the old,
        /// and never less than before.
        /// </summary>
        public static int Grown(int health, int fullBefore, int fullNow) =>
            (int)(((long)health * fullNow + fullBefore - 1) / fullBefore);

        /// <summary>Its health is gone. True if that ends a fight: then it leaves something for everybody.</summary>
        public bool Beat()
        {
            if (Phase != BossPhase.Fighting)
                return false;
            Phase = BossPhase.Beaten;
            return true;
        }

        /// <summary>What wakes it was given: it is there again, whole. False if it is not beaten.</summary>
        public bool WakeAgain()
        {
            if (Phase != BossPhase.Beaten)
                return false;
            Phase = BossPhase.Waiting;
            return true;
        }

        private int Fighting => Math.Min(fighters.Count, Boss.MostPlayers);

        private BossNews Leave(double now)
        {
            if (!isLeft)
            {
                isLeft = true;
                leftAt = now;
                return BossNews.Leaving;
            }
            if (now - leftAt < healsAfter)
                return BossNews.None;
            Phase = BossPhase.Waiting;
            return BossNews.Healed;
        }

        private void Join(IReadOnlyList<BossPlayer> players) =>
            fighters.UnionWith(players.Where(StandsInside).Select(player => player.Id));

        private bool StandsInside(BossPlayer player) => !player.IsDown && isInItsPlace(player.Body);
    }
}
