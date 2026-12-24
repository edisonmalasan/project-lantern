using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// Only on the Host, one for each Guest: which Chunk of the World to send next. A new one for a Guest who joins
    /// again, so that they start from nothing.
    /// What it gives must go to the Guest at once, on the same reliable and ordered way as the changed Spots. Send a
    /// changed Spot only to a Guest who HasSent it, asked as the change happens: then no change arrives before its
    /// Chunk, and a Guest without the Chunk gets the change inside it.
    /// </summary>
    public sealed class ChunkSender
    {
        /// <summary>How many Chunks each way round the Guest's own are sent: 5 x 5 in all.</summary>
        private const int Around = 2;

        private readonly World world;
        // Never forgotten: the Guest's World is in memory whole anyway, and keeping a far Chunk true costs a few
        // changed Spots, sending it again a few thousand bytes.
        private readonly HashSet<Chunk> sent = new HashSet<Chunk>();

        public ChunkSender(World world) => this.world = world;

        /// <summary>The next Chunk for this Guest, packed, or null.</summary>
        public byte[] Next(Body guest, double now)
        {
            if (!Nearest(guest, out Chunk chunk))
                return null;
            sent.Add(chunk);
            return world.Pack(chunk);
        }

        /// <summary>Whether the Guest has this Chunk, or will have it before anything sent from now on arrives.</summary>
        public bool HasSent(Chunk chunk) => sent.Contains(chunk);

        public bool HasSent(Spot spot) => HasSent(Chunk.Of(spot));

        // Looked for anew each time, so a Guest who is suddenly somewhere else is served there first.
        private bool Nearest(Body guest, out Chunk nearest)
        {
            Chunk own = Chunk.Of(new Spot((int)guest.X, (int)guest.Y));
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
