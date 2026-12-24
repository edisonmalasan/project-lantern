using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    // What everybody must know of bees out of a Gulp, and of the coins a Lucky one leaves behind.
    public sealed partial class WorldHost
    {
        /// <summary>So long a coin lies there, in seconds, and no more than so many at once: then the oldest goes.</summary>
        public const double CoinsLieFor = 60;
        public const int MostCoinsThere = 100;

        /// <summary>How far from its middle a coin is touched.</summary>
        public const float CoinRadius = 0.3f;

        /// <summary>The bees on their way, by a number that is never given twice.</summary>
        public IReadOnlyDictionary<int, BeeState> Bees => new Dictionary<int, BeeState>();

        /// <summary>The coins on the ground, likewise. They are never saved.</summary>
        public IReadOnlyDictionary<int, (float X, float Y)> Coins => new Dictionary<int, (float X, float Y)>();

        /// <summary>This player hit a Gulp with a beehive in it here, and it is not beaten.</summary>
        public void LetBeesOut(int mob, int player, float x, float y) { }

        /// <summary>
        /// Call it in every step. standing says where a player is, null for whoever has fallen or gone. flames are all that
        /// burn.
        /// </summary>
        public void BeesPass(double seconds, Func<int, Body?> standing, IReadOnlyCollection<(float X, float Y)> flames) { }

        /// <summary>It has stung whom it was after: their own PC checks that.</summary>
        public void BeeStung(int bee) { }

        /// <summary>One coin stays here: each time LuckyRun.Hopped says so.</summary>
        public void DropCoin(float x, float y) { }

        /// <summary>This player stands here, so the coins they touch are theirs. Not for a Ghost.</summary>
        public void TouchCoins(int player, Body body) { }
    }
}
