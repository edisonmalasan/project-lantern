using System;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    // What the Host says of bees and of coins on the ground.
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<int, BeeState> bees = new Dictionary<int, BeeState>();
        private readonly Dictionary<int, (float X, float Y)> coins = new Dictionary<int, (float X, float Y)>();

        /// <summary>The bees this player sees, by the Host's numbers.</summary>
        public IReadOnlyDictionary<int, BeeState> Bees => bees;

        /// <summary>The coins that lie near.</summary>
        public IReadOnlyDictionary<int, (float X, float Y)> Coins => coins;

        /// <summary>This coin is gone, and this player has it: null if nobody does.</summary>
        public event Action<int, int?> CoinGone;

        // Whether it was about these.
        private bool HearOfGulps(MessageKind kind, BinaryReader reader)
        {
            switch (kind)
            {
                case MessageKind.Bee:
                {
                    (int id, BeeState bee) = Messages.ReadAll(reader, r => (r.ReadInt32(), Messages.ReadBee(r)));
                    bees[id] = bee;
                    return true;
                }
                case MessageKind.BeeOver:
                    bees.Remove(Messages.ReadAll(reader, r => r.ReadInt32()));
                    return true;
                case MessageKind.Coin:
                {
                    (int id, float x, float y) = Messages.ReadAll(reader, r => (r.ReadInt32(), Messages.ReadNumber(r), Messages.ReadNumber(r)));
                    coins[id] = (x, y);
                    return true;
                }
                case MessageKind.CoinGone:
                {
                    (int id, bool isTaken, int player) = Messages.ReadAll(reader, r => (r.ReadInt32(), PackedRecord.ReadYesOrNo(r), r.ReadInt32()));
                    if (coins.Remove(id))
                        CoinGone?.Invoke(id, isTaken ? player : (int?)null);
                    return true;
                }
                default:
                    return false;
            }
        }
    }
}
