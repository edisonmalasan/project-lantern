using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// Open: the little door in a target, through which everybody's hits do a quarter more. Only on the Host. A target is
    /// a number of the caller's choice, the same for a boss and its Boss Part. Times are network times.
    /// </summary>
    public sealed class OpenDoors
    {
        /// <summary>So many knocks open, each within Within of the one before.</summary>
        public const int Knocks = 3;
        public const double Within = 1.0;
        /// <summary>How long it stays open, and how long after it opened it cannot open again.</summary>
        public const double Open = 3.0, BossOpen = 1.5, Again = 5.0;

        // Times are sums of broken numbers: this near is the same moment.
        private const double Same = 1e-6;
        // A knock this much older than the newest can be in no chain any more, however late its news.
        private const double Old = Knocks * Within + 1;

        private sealed class Door
        {
            public double Opened = double.NegativeInfinity, Shuts = double.NegativeInfinity;
            // When each swing that knocked began, in order.
            public readonly List<double> Knocked = new List<double>();
        }

        private readonly Dictionary<int, Door> doors = new Dictionary<int, Door>();

        /// <summary>A knock of a swing that began at `struck`. True if it opened the target now.</summary>
        public bool Knock(int target, bool boss, double struck, double now)
        {
            Door door = Of(target);
            // For a while after it opened, knocks count for nothing.
            if (!(struck >= door.Opened + Again - Same))
                return false;
            // News may come late, so it is put where its swing belongs.
            int place = door.Knocked.FindLastIndex(at => at <= struck) + 1;
            door.Knocked.Insert(place, struck);
            double newest = door.Knocked[door.Knocked.Count - 1];
            door.Knocked.RemoveAll(at => at < newest - Old);

            int chain = 1;
            for (int i = 1; i < door.Knocked.Count; i++)
            {
                chain = door.Knocked[i] - door.Knocked[i - 1] <= Within + Same ? chain + 1 : 1;
                if (chain >= Knocks)
                    return TryOpen(target, boss, now);
            }
            return false;
        }

        /// <summary>Opens without knocks, for whatever else gives Open. False if it opened too short a while ago.</summary>
        public bool TryOpen(int target, bool boss, double now) => TryOpen(target, boss ? BossOpen : Open, now);

        /// <summary>A delivered Thigh Bone shares the last opening with every knock.</summary>
        public bool TryOpen(int target, double duration, double now)
        {
            Door door = Of(target);
            if (!(now >= door.Opened + Again - Same))
                return false;
            if (IsOpen(target, now))
                return false;
            door.Opened = now;
            door.Shuts = now + duration;
            return true;
        }

        public bool IsOpen(int target, double now) => doors.TryGetValue(target, out Door door) && now < door.Shuts;

        /// <summary>What a hit of this damage does there: a quarter more if it is open, halves rounded up.</summary>
        public int Raised(int target, int damage, double now) => IsOpen(target, now) ? (damage * 5 + 2) / 4 : damage;

        /// <summary>It is gone, or its fight has ended: all about it is forgotten.</summary>
        public void Gone(int target) => doors.Remove(target);

        public void Clear() => doors.Clear();

        private Door Of(int target)
        {
            if (!doors.TryGetValue(target, out Door door))
                doors.Add(target, door = new Door());
            return door;
        }
    }
}
