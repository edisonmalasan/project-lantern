using System;
using System.Collections.Generic;
using System.Linq;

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

        private readonly SortedDictionary<int, Bee> beesOut = new SortedDictionary<int, Bee>();
        private readonly Dictionary<int, BeeState> bees = new Dictionary<int, BeeState>();
        private readonly Dictionary<int, (float X, float Y)> coins = new Dictionary<int, (float X, float Y)>();
        // In the order in which they came to lie there.
        private readonly Queue<(int Coin, double GoneAt)> oldestCoins = new Queue<(int, double)>();
        private int lastBee, lastCoin;

        /// <summary>The bees on their way, by a number that is never given twice.</summary>
        public IReadOnlyDictionary<int, BeeState> Bees => bees;

        /// <summary>The coins on the ground, likewise. They are never saved.</summary>
        public IReadOnlyDictionary<int, (float X, float Y)> Coins => coins;

        /// <summary>This player hit a Gulp with a beehive in it here, and it is not beaten.</summary>
        public void LetBeesOut(int mob, int player, float x, float y)
        {
            if (MobsThere[mob].Inside != Swallowed.Beehive)
                throw new ArgumentException("There are no bees in it.", nameof(mob));
            ThrowIfNoPlace(x, y);
            Body at = guests.TryGetValue(player, out Guest hit) && hit.Seen is Body seen ? seen : new Body(x, y, 0, 0);
            for (int number = 0; number < Bee.EachHit; number++)
            {
                int bee = ++lastBee;
                beesOut.Add(bee, new Bee(player, x, y, number));
                bees.Add(bee, new BeeState(mob, player, x, y, at.X, at.Y, clock + Bee.Warning + number * Bee.Apart, false));
                foreach (Guest guest in Everybody())
                    if (guest.Mobs.ContainsKey(mob))
                    {
                        guest.Bees.Add(bee);
                        TellBee(guest, bee);
                    }
            }
        }

        public void ShakeOak(int mob, Rolls rolls) { }

        /// <summary>
        /// Call it in every step. standing says where a player is, null for whoever has fallen or gone. flames are all that
        /// burn.
        /// </summary>
        public void BeesPass(double seconds, Func<int, Body?> standing, IReadOnlyCollection<(float X, float Y)> flames)
        {
            foreach (KeyValuePair<int, Bee> one in beesOut.ToList())
            {
                BeeStep step = one.Value.Passes(world, seconds, standing(one.Value.Player), flames);
                if (step == BeeStep.Over)
                    EndBee(one.Key);
                if (step != BeeStep.Leaves)
                    continue;
                BeeState was = bees[one.Key];
                bees[one.Key] = new BeeState(was.Mob, was.Player, was.FromX, was.FromY, one.Value.ToX, one.Value.ToY, clock, true);
                foreach (Guest guest in Everybody())
                    if (guest.Bees.Contains(one.Key))
                        TellBee(guest, one.Key);
            }
        }

        /// <summary>It has stung whom it was after: their own PC checks that.</summary>
        public void BeeStung(int bee)
        {
            if (beesOut.ContainsKey(bee))
                EndBee(bee);
        }

        private void EndBee(int bee)
        {
            beesOut.Remove(bee);
            bees.Remove(bee);
            foreach (Guest guest in Everybody())
                if (guest.Bees.Remove(bee))
                    guest.Send(Messages.Write(MessageKind.BeeOver, writer => writer.Write(bee)));
        }

        private void TellBee(Guest guest, int bee) => guest.Send(Messages.Write(MessageKind.Bee, writer =>
        {
            writer.Write(bee);
            Messages.Write(writer, bees[bee]);
        }));

        /// <summary>One coin stays here: each time LuckyRun.Hopped says so.</summary>
        public void DropCoin(float x, float y)
        {
            ThrowIfNoPlace(x, y);
            coins.Add(++lastCoin, (x, y));
            oldestCoins.Enqueue((lastCoin, clock + CoinsLieFor));
            while (coins.Count > MostCoinsThere)
                TakeCoin(oldestCoins.Dequeue().Coin, null);
        }

        private static void ThrowIfNoPlace(float x, float y)
        {
            if (!float.IsFinite(x) || !float.IsFinite(y))
                throw new ArgumentException("That is no place.");
        }

        /// <summary>This player stands here, so the coins they touch are theirs. Not for a Ghost.</summary>
        public void TouchCoins(int player, Body body)
        {
            if (!guests.TryGetValue(player, out Guest guest) || guest.Who == null)
                return;
            int[] touched = coins.Where(coin => body.Touches(coin.Value.X, coin.Value.Y, CoinRadius)).Select(coin => coin.Key).ToArray();
            if (touched.Length == 0)
                return;
            foreach (int coin in touched)
                TakeCoin(coin, player);
            guest.Who.Coins = Owed.Sum(guest.Who.Coins, touched.Length);
            TellCharacter(guest);
        }

        private void TakeOldCoins()
        {
            while (oldestCoins.Count > 0 && oldestCoins.Peek().GoneAt <= clock)
                TakeCoin(oldestCoins.Dequeue().Coin, null);
        }

        // Nothing if somebody has had it. player: who has it now.
        private void TakeCoin(int coin, int? player)
        {
            if (!coins.Remove(coin))
                return;
            foreach (Guest guest in Everybody())
                if (guest.Coins.Remove(coin))
                    guest.Send(Messages.Write(MessageKind.CoinGone, writer =>
                    {
                        writer.Write(coin);
                        writer.Write(player != null);
                        writer.Write(player ?? 0);
                    }));
        }

        private void TellCoins(Guest guest)
        {
            if (!(guest.Seen is Body seen))
                return;
            foreach (KeyValuePair<int, (float X, float Y)> coin in coins)
                if (!guest.Coins.Contains(coin.Key) && IsNear(seen, coin.Value.X, coin.Value.Y, 0))
                {
                    guest.Coins.Add(coin.Key);
                    guest.Send(Messages.Write(MessageKind.Coin, writer =>
                    {
                        writer.Write(coin.Key);
                        writer.Write(coin.Value.X);
                        writer.Write(coin.Value.Y);
                    }));
                }
        }
    }
}
