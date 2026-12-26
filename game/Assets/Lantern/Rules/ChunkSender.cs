using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// Only on the Host, one for each Guest: which Chunk of the World to send next. A new one for a Guest who joins
    /// again, so that they start from nothing.
    /// The Chunks it gives, the changed Spots and the BlockAnswers all go to the Guest on the same reliable, ordered
    /// way, each handed to the network the moment it comes about and in that order, never collected first and sent
    /// later. Ask HasSent(spot) for each changed Spot at the moment it changes, and send it only if so: then no change
    /// arrives before its Chunk, a Guest without the Chunk gets the change inside it, and no older truth arrives after
    /// a newer one.
    /// The same goes for objects. When one has come, gone or changed, or something in a chest, send
    /// WorldObjects.Pack(chunk) of the Chunk it belongs to, Chunk.Of(its Spot), if HasSent says so.
    /// A Guest has only what is near them: ask Leave with where they are, and tell them on the same way, with
    /// MessageKind.Left, which Chunks it gives. Having been sent one once gives nothing.
    /// </summary>
    public sealed class ChunkSender
    {
        /// <summary>docs/sandbox/technical-plan.md: at most 32 KB a second for each Guest.</summary>
        private const int BytesASecond = 32_000;

        /// <summary>
        /// The most that is saved up while nothing is sent, so that no burst follows a pause. A quarter of a second of
        /// sending: whoever asks four times a second gets the whole rate. A painted Chunk may take about 8,200
        /// bytes, and a room full of chests even more. Such a Chunk goes as soon as all this is saved up, and
        /// what it takes too much is paid back before the next one. But for those, no second has more than 40,192 bytes.
        /// </summary>
        private const int MostSaved = 8_192;

        /// <summary>
        /// How often a Chunk is sent again to a Guest who could not use it. What still fails then is not bad luck.
        /// </summary>
        private const int MostAgain = 3;

        /// <summary>How many Chunks each way round the Guest's own are sent: 5 x 5 in all.</summary>
        internal const int Around = 2;

        /// <summary>
        /// How many Blocks further than that a Chunk stays theirs, so that whoever paces over an edge is not sent the
        /// same Chunks again each time.
        /// </summary>
        private const int Margin = 8;

        private readonly World world;
        private readonly WorldObjects objects;
        // Those that are theirs now.
        private readonly HashSet<Chunk> sent = new HashSet<Chunk>();
        private readonly Dictionary<Chunk, int> askedAgain = new Dictionary<Chunk, int>();

        // Bytes that may go now, and what the clock said at the last asking, which is no number before the first.
        private double saved = MostSaved, asked = double.NaN;

        // The Chunk that did not fit, packed, so that it is not packed again each time it is asked for. Its objects are
        // packed again when it goes, for they may have changed.
        private byte[] waiting;
        private int waitingLength;
        private Chunk waitingChunk;
        private int waitingVersion;

        public ChunkSender(World world, WorldObjects objects)
        {
            this.world = world ?? throw new ArgumentNullException(nameof(world));
            this.objects = objects ?? throw new ArgumentNullException(nameof(objects));
        }

        /// <summary>
        /// The next Chunk for this Guest with its objects, for ArrivedChunks.Receive, or null if there is none or it
        /// is too soon. Ask until it gives null, now and then. now is the Host's clock in seconds. chunk says which one
        /// the bytes are: send it beside them, so that the Guest can name it even if they arrive damaged.
        /// </summary>
        public byte[] Next(Body guest, double now, out Chunk chunk)
        {
            // A time that is no number counts as no time passed, and is not remembered. Nor does a clock that has
            // gone back save anything up: sending goes on from what it says now.
            if (double.IsFinite(now))
            {
                if (now > asked)
                    saved = Math.Min(MostSaved, saved + (now - asked) * BytesASecond);
                asked = now;
            }
            if (!Nearest(guest, out chunk))
                return null;
            // What goes out is the Chunk as it is now, however long it has waited.
            if (chunk != waitingChunk || world.VersionOf(chunk) != waitingVersion)
            {
                waiting = world.Pack(chunk);
                waitingLength = SentChunk.Join(waiting, objects.Pack(chunk)).Length;
                waitingChunk = chunk;
                waitingVersion = world.VersionOf(chunk);
            }
            // A chest that was filled meanwhile makes it longer than this says. That does no harm: what goes out is
            // counted in full below, and what was too much is paid back before the next one.
            if (waitingLength > saved && saved < MostSaved)
                return null;
            byte[] joined = SentChunk.Join(waiting, objects.Pack(chunk));
            saved -= joined.Length;
            sent.Add(chunk);
            return joined;
        }

        /// <summary>
        /// The Guest could not use the copy of a Chunk that was sent. True if it counts as not sent again, so that
        /// Next gives it again when its turn comes, within the same rate: until then send no changed Spots of it, they
        /// will be in the copy. False if it was not sent, or has been asked for too often. The Guest may ask for
        /// anything here, and gets no more out of it than this.
        /// </summary>
        public bool AskAgain(Chunk chunk)
        {
            askedAgain.TryGetValue(chunk, out int times);
            if (times >= MostAgain || !sent.Remove(chunk))
                return false;
            askedAgain[chunk] = times + 1;
            return true;
        }

        /// <summary>
        /// The Guest is here: which of the Chunks that were theirs are no longer. They count as not sent, so that
        /// Next gives them again, as they are then, when the Guest comes back.
        /// </summary>
        public IReadOnlyList<Chunk> Leave(Body guest)
        {
            // A place that is no number is nowhere, and nothing is left for it.
            if (!float.IsFinite(guest.X) || !float.IsFinite(guest.Y))
                return Array.Empty<Chunk>();
            List<Chunk> left = sent
                .Where(chunk => !IsKept(chunk.X, guest.X, world.Width) || !IsKept(chunk.Y, guest.Y, world.Height)).ToList();
            left.ForEach(chunk => sent.Remove(chunk));
            return left;
        }

        // Whether somebody there, or up to Margin Blocks from there, would be sent this column or row of Chunks.
        private static bool IsKept(int chunk, float at, int spots) =>
            Chunk.Along(at - Margin, spots) <= chunk + Around && Chunk.Along(at + Margin, spots) >= chunk - Around;

        /// <summary>Whether the Guest has this Chunk, or will have it before anything sent from now on arrives.</summary>
        public bool HasSent(Chunk chunk) => sent.Contains(chunk);

        public bool HasSent(Spot spot) => HasSent(Chunk.Of(spot));

        // Looked for anew each time, so a Guest who is suddenly somewhere else is served there first.
        private bool Nearest(Body guest, out Chunk nearest)
        {
            var own = new Chunk(Chunk.Along(guest.X, world.Width), Chunk.Along(guest.Y, world.Height));
            nearest = default;
            float least = float.PositiveInfinity;
            for (int y = own.Y - Around; y <= own.Y + Around; y++)
                for (int x = own.X - Around; x <= own.X + Around; x++)
                {
                    var chunk = new Chunk(x, y);
                    float across = chunk.Corner.X + Chunk.Size / 2 - guest.X, up = chunk.Corner.Y + Chunk.Size / 2 - guest.Y;
                    float far = across * across + up * up;
                    if (far < least && world.Contains(chunk.Corner) && !sent.Contains(chunk))
                    {
                        nearest = chunk;
                        least = far;
                    }
                }
            return least < float.PositiveInfinity;
        }
    }
}
