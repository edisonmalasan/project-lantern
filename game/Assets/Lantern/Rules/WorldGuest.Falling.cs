using System;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    // What a fallen player asks for, and what the Host says of those who get up. Who brings a Ghost back, and how far it
    // is, is in Lives.
    public sealed partial class WorldGuest
    {
        /// <summary>
        /// This player is somewhere else at once: everybody shows a jump, not a glide. If it is this player, put them there
        /// before this returns, and hold them still until Ground.Has(them): the ground there may still be on its way. The
        /// Host is told by itself that they are there.
        /// </summary>
        public event Action<int, Body, MovedWhy> Moved;

        // The hand may not have stepped between leaving a Spot and coming back within reach.
        internal int LastMove { get; private set; }

        /// <summary>This Ghost shoved. This player's own is shown at once, and not said here.</summary>
        public event Action<int> Shoved;

        /// <summary>A fight is lost, and these players start it again.</summary>
        public event Action<IReadOnlyList<int>> StartsAgain;

        /// <summary>
        /// To the last lamp: with Jump, from a second after the fall on (Falling.MaySkipAfter), or a Ghost that has held Heal
        /// for a second. Not a Ghost in a boss fight.
        /// </summary>
        public void ToLamp(Body player)
        {
            if (IsIn)
                Ask(MessageKind.ToLamp, player, writer => { });
        }

        /// <summary>A Ghost shoves, once in GhostFloat.ShovesEvery.</summary>
        public void Shove(Body player)
        {
            if (IsIn)
                Ask(MessageKind.Shove, player, writer => { });
        }

        /// <summary>
        /// Heal is held while the thread is on a standing friend: Light goes to them. When it arrives is in Lives; if there
        /// is none to pass, this is said again there. Each press passes once.
        /// </summary>
        public void PassLight(Body player)
        {
            if (IsIn)
                Ask(MessageKind.PassLight, player, writer => { });
        }

        /// <summary>They let go of Heal before it was there.</summary>
        public void StopPassing(Body player)
        {
            if (IsIn)
                Ask(MessageKind.StopPassing, player, writer => { });
        }

        // Whether it was about these.
        private bool HearOfFalling(MessageKind kind, BinaryReader reader)
        {
            switch (kind)
            {
                case MessageKind.Moved:
                {
                    (int player, int number, byte why, Body place) = Messages.ReadAll(reader, r =>
                        (r.ReadInt32(), r.ReadInt32(), Messages.ReadUpTo(r, (int)MovedWhy.Pushed), Messages.ReadBody(r)));
                    if (why == 0)
                        throw new InvalidDataException("Nobody is moved for nothing.");
                    if (player == Player)
                    {
                        LastMove = number;
                        ResetWornMoves();
                        homeArrival = why == (byte)MovedWhy.Home ? place : (Body?)null;
                    }
                    Moved?.Invoke(player, place, (MovedWhy)why);
                    if (player == Player)
                        Ask(MessageKind.Here, place, writer => writer.Write(number));
                    return true;
                }
                case MessageKind.Shoved:
                {
                    int player = Messages.ReadAll(reader, r => r.ReadInt32());
                    Shoved?.Invoke(player);
                    return true;
                }
                case MessageKind.StartsAgain:
                {
                    int[] players = Messages.ReadAll(reader, r =>
                    {
                        var all = new int[r.ReadByte()];
                        for (int i = 0; i < all.Length; i++)
                            all[i] = r.ReadInt32();
                        return all;
                    });
                    // The box itself is gone from the list already.
                    if (Ground != null)
                        foreach (int player in players)
                            Objects.Boxes.StopsSulking(player);
                    StartsAgain?.Invoke(players);
                    return true;
                }
                default:
                    return false;
            }
        }
    }
}
