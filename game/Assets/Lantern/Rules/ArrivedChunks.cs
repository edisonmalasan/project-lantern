using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// Only on a Guest's PC: which Chunks of the World have arrived from the Host. The ground of the others is not
    /// air but unknown, though this PC's World reads air there. A new one, with a new World, for each time of joining.
    /// </summary>
    public sealed class ArrivedChunks
    {
        private readonly World world;
        private readonly HashSet<Chunk> arrived = new HashSet<Chunk>();

        public ArrivedChunks(World world) => this.world = world;

        /// <summary>
        /// Puts a packed Chunk from the Host in its place and says which it was. Throws InvalidDataException, and
        /// changes nothing, as World.Unpack does.
        /// </summary>
        public Chunk Receive(byte[] packed)
        {
            Chunk chunk = world.Unpack(packed);
            arrived.Add(chunk);
            return chunk;
        }

        public bool Has(Chunk chunk) => arrived.Contains(chunk);

        /// <summary>
        /// Whether all the ground this body is in has arrived. Ask before somebody is put somewhere at once: joining,
        /// waking at a lamp, the Long Thread.
        /// </summary>
        public bool Has(Body body)
        {
            int left = ChunkAt(body.X - body.Width / 2f + Body.Touch), right = ChunkAt(body.X + body.Width / 2f - Body.Touch);
            int bottom = ChunkAt(body.Y - body.Height / 2f + Body.Touch), top = ChunkAt(body.Y + body.Height / 2f - Body.Touch);
            for (int x = left; x <= right; x++)
                for (int y = bottom; y <= top; y++)
                    if (IsMissing(new Chunk(x, y)))
                        return false;
            return true;
        }

        /// <summary>
        /// Where a body gets to that wants to move so that its middle is at (toX, toY): first across, then up or down,
        /// each as far as the ground has arrived, however far it is. So it stops at the edge of unknown ground and
        /// still slides along it. A body already in unknown ground is held where it is until that has arrived.
        /// It says nothing about Blocks: what is solid is for the game's colliders.
        /// </summary>
        public Body Move(Body body, float toX, float toY)
        {
            if (!Has(body))
                return body;
            float x = Furthest(body.X, toX, body.Width / 2f, body.Y, body.Height / 2f, across: true);
            float y = Furthest(body.Y, toY, body.Height / 2f, x, body.Width / 2f, across: false);
            return new Body(x, y, body.Width, body.Height);
        }

        // One way only: how far the middle gets from "from" towards "to". half is the body's half size that way, side
        // and sideHalf are its middle and half size the other way.
        private float Furthest(float from, float to, float half, float side, float sideHalf, bool across)
        {
            int first = ChunkAt(side - sideHalf + Body.Touch), last = ChunkAt(side + sideHalf - Body.Touch);
            int way = to < from ? -1 : 1;
            float front = from + way * half;
            // Every Chunk that the front of the body goes into, one after the other, so that none is jumped over.
            int end = ChunkAt(front + (to - from));
            for (int at = ChunkAt(front - way * Body.Touch) + way; (end - at) * way >= 0; at += way)
                for (int beside = first; beside <= last; beside++)
                    if (IsMissing(across ? new Chunk(at, beside) : new Chunk(beside, at)))
                        return (way > 0 ? at : at + 1) * Chunk.Size - way * half;
            return to;
        }

        /// <summary>
        /// In the World, and not arrived yet. Outside the World is Frame, which everybody knows. Give this to
        /// BlockGuess as its isProtected: then nothing is dug or placed where this PC cannot see.
        /// </summary>
        public bool IsUnknown(Spot spot) => world.Contains(spot) && !Has(Chunk.Of(spot));

        // A Chunk of the World that has not arrived. Past the World there is none to wait for.
        private bool IsMissing(Chunk chunk) => world.Contains(chunk.Corner) && !Has(chunk);

        private static int ChunkAt(float at) => Chunk.Of(new Spot((int)MathF.Floor(at), 0)).X;
    }
}
