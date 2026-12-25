using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    // The Sleepy Bells as this PC knows them (#80).
    public sealed partial class WorldGuest
    {
        // While somebody hangs beside one, so often is asked for the same three.
        private const double RingsAskEvery = 0.5;

        private readonly Dictionary<int, IReadOnlyList<SleepyBell>> bells = new Dictionary<int, IReadOnlyList<SleepyBell>>();
        private readonly Dictionary<int, double> ringsAgainFrom = new Dictionary<int, double>();

        /// <summary>
        /// The Sleepy Bells, by their player: the one over them, the left and the right one. Where they are comes ten times a
        /// second while they move, and all else at once. One that falls does so SleepyBells.FallSpeed fast.
        /// </summary>
        public IReadOnlyDictionary<int, IReadOnlyList<SleepyBell>> Bells => bells;

        /// <summary>The Host's clock when it said that.</summary>
        public double BellsAt { get; private set; }

        /// <summary>
        /// Call it in every picture while this player swings on a thread: whoever comes near enough to a bell that hangs,
        /// anybody's, rings it. now is network time. True if the Host was asked; that they drop is in Bells.
        /// </summary>
        public bool RingBells(Body player, double now)
        {
            if (!IsIn || Held.IsNothing || Held.IsWake)
                return false;
            bool asks = false;
            foreach (int owner in bells.Where(one => one.Value.Any(bell => bell.IsUp && WeaponHost.Gap(player, bell.X, bell.Y) <= SleepyBells.RingNear))
                .Select(one => one.Key).ToArray())
            {
                if (ringsAgainFrom.TryGetValue(owner, out double from) && now < from)
                    continue;
                ringsAgainFrom[owner] = now + RingsAskEvery;
                Ask(MessageKind.Ring, player, writer => writer.Write(owner));
                asks = true;
            }
            return asks;
        }

        // Whether it was about these.
        private bool HearOfBells(MessageKind kind, BinaryReader reader)
        {
            if (kind != MessageKind.Bells)
                return false;
            (double at, (int Owner, SleepyBell[] Three)[] all) = Messages.ReadAll(reader, r =>
                (Messages.ReadTime(r), ReadSome(r, r.ReadByte(), one => (one.ReadInt32(), ReadSome(one, SleepyBells.Many, Messages.ReadBell)))));
            BellsAt = at;
            bells.Clear();
            foreach ((int owner, SleepyBell[] three) in all)
                bells[owner] = three;
            return true;
        }
    }
}
