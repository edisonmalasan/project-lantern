using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>How it stands between the players and a boss. The numbers are sent: never change one.</summary>
    public enum BossPhase : byte
    {
        /// <summary>It is whole and does nothing until somebody wakes it. Old Hush hangs still until his Clapper is hit.</summary>
        Waiting = 0,
        Fighting = 1,
        /// <summary>Everybody in the fight fell. They wake at its door, and it is whole again.</summary>
        Lost = 2,
        /// <summary>It is beaten until somebody wakes it again.</summary>
        Beaten = 3
    }

    /// <summary>
    /// What everybody must know of a boss between its attacks. Bosses are told apart by a number each has in its own
    /// code, such as Hush.Number, so that a new one changes nothing here.
    /// </summary>
    public readonly struct BossState
    {
        public readonly int Boss;

        /// <summary>The whole place with its frame, as in the WorldPlan, which Guests do not have.</summary>
        public readonly Area Place;

        public readonly BossPhase Phase;

        /// <summary>When this phase began, on the Host's clock.</summary>
        public readonly double Since;

        /// <summary>For how many players its health is.</summary>
        public readonly int Players;

        /// <summary>Its health, and that of its Boss Part. A part without any is broken.</summary>
        public readonly int Health, PartHealth;

        public BossState(int boss, Area place, BossPhase phase, double since, int players, int health, int partHealth)
        {
            if (boss < 0 || boss > ushort.MaxValue || players < 1 || players > byte.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(boss), "There is no such boss, or it is for nobody.");
            if (place.X < 0 || place.Y < 0 || place.Width < 1 || place.Height < 1 || place.Right > ushort.MaxValue || place.Top > ushort.MaxValue
                || place.Width > ushort.MaxValue || place.Height > ushort.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(place), place, "That is in no World.");
            if (phase > BossPhase.Beaten || !double.IsFinite(since))
                throw new ArgumentOutOfRangeException(nameof(phase), phase, "There is no such phase or no such time.");
            if (health < 0 || partHealth < 0)
                throw new ArgumentOutOfRangeException(nameof(health), "Nothing has less than no health.");
            Boss = boss;
            Place = place;
            Phase = phase;
            Since = since;
            Players = players;
            Health = health;
            PartHealth = partHealth;
        }

        public BossState In(BossPhase phase, double since) => new BossState(Boss, Place, phase, since, Players, Health, PartHealth);

        public BossState With(int health, int partHealth) => new BossState(Boss, Place, Phase, Since, Players, health, partHealth);

        public BossState For(int players) => new BossState(Boss, Place, Phase, Since, players, Health, PartHealth);

        /// <summary>
        /// Whether at most the numbers of its health differ, which may wait a moment. told may also be a state that nobody
        /// can make, all zeros.
        /// </summary>
        internal bool IsOnlyHurtSince(BossState told) =>
            (PartHealth == 0) == (told.PartHealth == 0) && Place.Equals(told.Place)
            && (Phase, Since, Players) == (told.Phase, told.Since, told.Players);
    }

    /// <summary>
    /// One attack of a boss, chosen by the Host and played by every PC by itself. What Move and Details mean is written in
    /// the boss's own code: see HushOrders.
    /// </summary>
    public readonly struct BossAttack
    {
        public const int MostDetails = 16;

        /// <summary>Told apart by it from every other attack in this World.</summary>
        public readonly int Number;

        public readonly int Move;

        /// <summary>The player it is meant for.</summary>
        public readonly int Target;

        /// <summary>When its warning begins, on the Host's clock.</summary>
        public readonly double Begins;

        /// <summary>Where the boss is then.</summary>
        public readonly float FromX;

        public readonly IReadOnlyList<float> Details;

        public BossAttack(int number, int move, int target, double begins, float fromX, IReadOnlyList<float> details)
        {
            if (move < 0 || move > byte.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(move), move, "A move is told in one byte.");
            if (!double.IsFinite(begins) || !float.IsFinite(fromX) || !details.All(float.IsFinite))
                throw new ArgumentException("Something in it is no number.", nameof(details));
            if (details.Count > MostDetails)
                throw new ArgumentException($"More than {MostDetails} details.", nameof(details));
            Number = number;
            Move = move;
            Target = target;
            Begins = begins;
            FromX = fromX;
            Details = details;
        }
    }

    /// <summary>Who is held fast by a boss, and since when on the Host's clock.</summary>
    public readonly struct BossSnare
    {
        public readonly int Player;
        public readonly double Since;

        public BossSnare(int player, double since)
        {
            Player = player;
            Since = since;
        }
    }

    /// <summary>Why nobody is snared any longer. The numbers are sent: never change one.</summary>
    public enum SnareEnd : byte
    {
        /// <summary>A friend helped them out, or they jumped: then they freed themselves.</summary>
        Freed = 1,
        /// <summary>Nobody came in time.</summary>
        TimeUp = 2,
        /// <summary>The fight is over, or they left.</summary>
        Over = 3
    }

    /// <summary>What there is to say after a lost fight: how close it was, and one thing the team did.</summary>
    public readonly struct BossLoss
    {
        /// <summary>How many normal hits would still have beaten it.</summary>
        public readonly int HitsLeft;

        /// <summary>Its health left, from 0 to 1.</summary>
        public readonly float HealthShareLeft;

        /// <summary>What the team did, by the number the game gives it, and how often. 0 is nothing to tell.</summary>
        public readonly int Deed, Count;

        /// <summary>The players in it, if the deed names any.</summary>
        public readonly int Helper, Helped;

        public BossLoss(int hitsLeft, float healthShareLeft, int deed, int count, int helper, int helped)
        {
            if (hitsLeft < 0 || count < 0 || deed < 0 || deed > byte.MaxValue || !(healthShareLeft >= 0 && healthShareLeft <= 1))
                throw new ArgumentOutOfRangeException(nameof(hitsLeft), "No fight is lost like that.");
            HitsLeft = hitsLeft;
            HealthShareLeft = healthShareLeft;
            Deed = deed;
            Count = count;
            Helper = helper;
            Helped = helped;
        }
    }
}
