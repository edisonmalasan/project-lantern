using System;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    // What the Host says of loose ground in the air. The Spots it leaves and fills come with Changed, as always.
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<int, LooseFall> looseFalls = new Dictionary<int, LooseFall>();

        /// <summary>
        /// The pieces of loose ground in the air, everywhere in the World, by their numbers. Draw the Blocks of each upwards
        /// from FootOf. One that is no longer here lies in the World, or as things.
        /// </summary>
        public IReadOnlyDictionary<int, LooseFall> LooseFalls => looseFalls;

        /// <summary>How high the lower edge of this piece is at this time, by network time. It never falls into one under it.</summary>
        public float FootOf(int number, double now)
        {
            LooseFall piece = looseFalls[number];
            float foot = piece.FootAt(now);
            foreach (KeyValuePair<int, LooseFall> one in looseFalls)
                if (one.Value.From.X == piece.From.X && one.Value.Landing < piece.Landing)
                    foot = Math.Max(foot, FootOf(one.Key, now) + one.Value.Blocks.Count);
            return foot;
        }

        // Whether it was about this.
        private bool HearOfLooseGround(MessageKind kind, BinaryReader reader)
        {
            if (kind != MessageKind.LooseFall)
                return false;
            (int number, LooseFall fall) = Messages.ReadAll(reader, r =>
                (r.ReadInt32(), PackedRecord.ReadYesOrNo(r) ? Messages.ReadLooseFall(r) : null));
            if (fall == null)
                looseFalls.Remove(number);
            // Its lowest Block is never under the World: the message has no such number.
            else if (World.Contains(new Spot(fall.From.X, fall.From.Y + fall.Blocks.Count - 1)))
                looseFalls[number] = fall;
            return true;
        }
    }
}
