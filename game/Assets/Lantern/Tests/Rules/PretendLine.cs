using System;
using System.Collections.Generic;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// One way between two PCs, 75 ms long. It keeps the order. One message in fifty is lost, which on a reliable way
    /// only means that it comes later, and that those behind it wait for it.
    /// </summary>
    internal sealed class PretendLine
    {
        public const double OneWay = 0.075;
        private const double LostComesLater = 0.045;

        private readonly Random random;
        private readonly Action<byte[]> arrives;
        private readonly Queue<(double When, byte[] What)> messages = new Queue<(double, byte[])>();
        private double last;

        /// <summary>Everything that was ever sent, for tests that send it again.</summary>
        public readonly List<byte[]> Sent = new List<byte[]>();

        public PretendLine(int seed, Action<byte[]> arrives)
        {
            random = new Random(seed);
            this.arrives = arrives;
        }

        /// <summary>How many bytes were ever sent.</summary>
        public int Bytes { get; private set; }

        public bool IsQuiet => messages.Count == 0;

        // Force one reliable retry in addition to the usual losses.
        public byte? LoseNext;

        public void Send(double now, byte[] what)
        {
            bool retry = random.Next(50) == 0;
            if (LoseNext != null && what[0] == LoseNext)
            {
                retry = true;
                LoseNext = null;
            }
            last = Math.Max(last, now + OneWay + (retry ? LostComesLater : 0));
            messages.Enqueue((last, what));
            Sent.Add(what);
            Bytes += what.Length;
        }

        /// <summary>Nothing arrives before that, and then all of it at once.</summary>
        public void StandStillUntil(double when) => last = Math.Max(last, when);

        public void Deliver(double now)
        {
            while (messages.Count > 0 && messages.Peek().When <= now)
                arrives(messages.Dequeue().What);
        }

        /// <summary>The connection broke: what was on its way is gone.</summary>
        public void Cut() => messages.Clear();
    }
}
