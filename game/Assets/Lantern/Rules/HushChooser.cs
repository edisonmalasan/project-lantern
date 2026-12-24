using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public enum HushMove
    {
        Slam,
        Sweep,
        Toll,
        Snare
    }

    /// <summary>One player as a boss sees them. The Id is a number of the caller's.</summary>
    public readonly struct BossPlayer
    {
        public readonly int Id;
        public readonly Body Body;
        /// <summary>Fallen: a Ghost, or waiting to begin again.</summary>
        public readonly bool IsDown;

        public BossPlayer(int id, Body body, bool isDown = false)
        {
            Id = id;
            Body = body;
            IsDown = isDown;
        }
    }

    /// <summary>
    /// The Host's: what Old Hush does next, and to whom. Never the same three times in a row, no Toll once the Clapper is
    /// broken, and no Snare without a friend who can help. But while somebody stands in a doorway it is the Toll, as often
    /// as it takes (decision 53).
    /// </summary>
    public sealed class HushChooser
    {
        private readonly HushHall hall;
        private readonly BossTurns turns;
        private double snareFrom;

        /// <summary>Given n, draw gives a whole number from 0 to n - 1.</summary>
        public HushChooser(HushHall hall, Func<int, int> draw)
        {
            this.hall = hall;
            turns = new BossTurns(draw);
        }

        /// <summary>A fight begins: nothing of the last one counts.</summary>
        public void Begin(double now)
        {
            turns.Forget();
            snareFrom = now + Hush.FirstSnare;
        }

        /// <summary>
        /// players are all in this fight, wherever they are. Who stands outside his place is no target and no help. Null if
        /// nobody stands in it.
        /// </summary>
        public (HushMove Move, int Target)? Next(double now, bool isClapperBroken, IReadOnlyList<BossPlayer> players)
        {
            List<BossPlayer> standing = players.Where(player => !player.IsDown && hall.Holds(player.Body)).ToList();
            if (standing.Count == 0)
                return null;

            HushMove move = standing.Exists(player => hall.IsInDoorway(player.Body))
                ? HushMove.Toll
                : Any(isClapperBroken, now >= snareFrom && standing.Count >= 2 && !players.Any(player => player.IsDown));
            turns.Did((int)move);
            if (move == HushMove.Snare)
                snareFrom = now + Hush.SnareAgainAfter;

            return (move, turns.Next(standing.Select(player => player.Id)));
        }

        private HushMove Any(bool isClapperBroken, bool maySnare)
        {
            var allowed = new List<int> { (int)HushMove.Slam, (int)HushMove.Sweep };
            if (!isClapperBroken)
                allowed.Add((int)HushMove.Toll);
            if (maySnare)
                allowed.Add((int)HushMove.Snare);
            return (HushMove)turns.Any(allowed.ToArray());
        }
    }
}
