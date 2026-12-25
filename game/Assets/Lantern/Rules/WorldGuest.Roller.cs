using System;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    // What the Host says of the balls of the Snow Roller.
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<int, RollerBall> rollers = new Dictionary<int, RollerBall>();

        /// <summary>
        /// Everybody's balls, by their numbers. Ask each with network time where it is (PlaceAt, WideAt), whether it carries this
        /// player (Carries) and where to draw whom it takes along (Riders, RiderAt).
        /// </summary>
        public IReadOnlyDictionary<int, RollerBall> Rollers => rollers;

        /// <summary>The ball of this player and this use is gone, or there was no ground for it.</summary>
        public event Action<int, int> RollerGone;

        // Whether it was about these.
        private bool HearOfRollers(MessageKind kind, BinaryReader reader)
        {
            if (kind != MessageKind.Roller)
                return false;
            (int number, int maker, int use, RollerBall ball) = Messages.ReadAll(reader, r =>
            {
                (int which, int whose, int by) = (r.ReadInt32(), r.ReadInt32(), r.ReadInt32());
                return (which, whose, by, PackedRecord.ReadYesOrNo(r) ? Messages.ReadRoller(r, which, whose, by) : null);
            });
            if (ball != null)
                rollers[number] = ball;
            else
            {
                rollers.Remove(number);
                RollerGone?.Invoke(maker, use);
            }
            return true;
        }
    }
}
