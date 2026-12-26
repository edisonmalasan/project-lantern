using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// Only on a Guest's PC: which Chunks of the World have arrived from the Host, and with them their objects. The ground of the others is not
    /// air but unknown, though this PC's World reads air there, or what was there when they left it (Forget). A new one,
    /// with a new World, for each time of joining.
    /// </summary>
    public sealed class ArrivedChunks
    {
        private readonly World world;
        private readonly WorldObjects objects;
        private readonly HashSet<Chunk> arrived = new HashSet<Chunk>();

        /// <summary>objects are those of this PC's World, and none are in it yet.</summary>
        public ArrivedChunks(World world, WorldObjects objects)
        {
            this.world = world ?? throw new ArgumentNullException(nameof(world));
            this.objects = objects ?? throw new ArgumentNullException(nameof(objects));
        }

        /// <summary>
        /// Puts what ChunkSender gave in its place: the Blocks of a Chunk and the objects that belong to it. chunk is
        /// what the Host says it is, beside the bytes. Throws InvalidDataException, and changes nothing, if either is
        /// damaged or cannot be, and also if the bytes are of another Chunk: then ask the Host for chunk again. A Chunk that is here already is taken too, always: what changed
        /// since it was asked for again comes in no other way.
        /// </summary>
        public void Receive(Chunk chunk, byte[] packed)
        {
            (byte[] blocks, byte[] itsObjects) = SentChunk.Split(packed);
            List<WorldObject> read = objects.Read(chunk, itsObjects);
            world.Unpack(blocks, chunk);
            objects.Replace(chunk, read);
            arrived.Add(chunk);
        }

        /// <summary>
        /// Something changed among the objects of this Chunk, and these are all of them, as WorldObjects.Pack gave them
        /// to the Host. Nothing happens if the Chunk is not here: they come with it. Throws InvalidDataException, and
        /// changes nothing, if they are damaged: then ask the Host for the Chunk again.
        /// </summary>
        public void ReceiveObjects(Chunk chunk, byte[] packed)
        {
            if (Has(chunk))
                objects.Unpack(chunk, packed);
        }

        /// <summary>
        /// This Chunk is theirs no longer (ChunkSender.Leave): it is unknown ground again, and nothing stands in it.
        /// </summary>
        public void Forget(Chunk chunk)
        {
            if (arrived.Remove(chunk))
                objects.Replace(chunk, new List<WorldObject>());
        }

        public bool Has(Chunk chunk) => arrived.Contains(chunk);

        /// <summary>Whether all of this rectangle that lies in the World has arrived.</summary>
        internal bool Has(Area area)
        {
            Chunk first = Chunk.Of(new Spot(area.X, area.Y)), last = Chunk.Of(new Spot(area.Right, area.Top));
            for (int x = first.X; x <= last.X; x++)
                for (int y = first.Y; y <= last.Y; y++)
                    if (IsMissing(new Chunk(x, y)))
                        return false;
            return true;
        }

        /// <summary>
        /// Whether all the ground this body is in has arrived. Ask before somebody is put somewhere at once: joining,
        /// waking at a lamp, the Long Thread. Never for a body whose place or size is no number.
        /// </summary>
        public bool Has(Body body)
        {
            if (!float.IsFinite(body.X) || !float.IsFinite(body.Y)
                || !float.IsFinite(body.Width) || !float.IsFinite(body.Height))
                return false;
            (int left, int right) = Under(body.X, Half(body.Width), world.Width);
            (int bottom, int top) = Under(body.Y, Half(body.Height), world.Height);
            for (int x = left; x <= right; x++)
                for (int y = bottom; y <= top; y++)
                    if (IsMissing(new Chunk(x, y)))
                        return false;
            return true;
        }

        /// <summary>
        /// Where a body gets to that wants to move so that its middle is at (toX, toY): first across, then up or down,
        /// each as far as the ground has arrived, however far it is. So it stops at the edge of unknown ground and
        /// still slides along it. It is held where it is while it is in unknown ground, and if it or the target is no
        /// number. It says nothing about Blocks: what is solid is for the game's colliders.
        /// </summary>
        public Body Move(Body body, float toX, float toY)
        {
            if (!float.IsFinite(toX) || !float.IsFinite(toY) || !Has(body))
                return body;
            float x = Furthest(body.X, toX, Half(body.Width), body.Y, Half(body.Height), across: true);
            float y = Furthest(body.Y, toY, Half(body.Height), x, Half(body.Width), across: false);
            return new Body(x, y, body.Width, body.Height);
        }

        // One way only: how far the middle gets from "from" towards "to". half is the body's half size that way, side
        // and sideHalf are its middle and half size the other way.
        private float Furthest(float from, float to, float half, float side, float sideHalf, bool across)
        {
            int spots = across ? world.Width : world.Height;
            (int first, int last) = Under(side, sideHalf, across ? world.Height : world.Width);
            int way = to < from ? -1 : 1;
            float front = from + way * half;
            // Every Chunk that the front of the body goes into, one after the other, so that none is jumped over.
            int end = Chunk.Along(front + (to - from), spots);
            for (int at = Chunk.Along(front - way * Body.Touch, spots) + way; (end - at) * way >= 0; at += way)
                for (int beside = first; beside <= last; beside++)
                    if (IsMissing(across ? new Chunk(at, beside) : new Chunk(beside, at)))
                        // Coming back from past the World, the edge is the World's and not the Chunk's.
                        return (way > 0 ? at * Chunk.Size : Math.Min((at + 1) * Chunk.Size, spots)) - way * half;
            return to;
        }

        /// <summary>
        /// In the World, and not arrived yet. Outside the World is Frame, which everybody knows. Give this to
        /// BlockGuess as its isProtected: then nothing is dug or placed where this PC cannot see.
        /// </summary>
        public bool IsUnknown(Spot spot) => world.Contains(spot) && !Has(Chunk.Of(spot));

        // A Chunk of the World that has not arrived. Past the World there is none to wait for.
        private bool IsMissing(Chunk chunk) => world.Contains(chunk.Corner) && !Has(chunk);

        // Half of a body's size one way, as it counts here: never so thin that it has no ground under it.
        private static float Half(float size) => Math.Max(size / 2f, Body.Touch);

        // The first and last column or row of Chunks under a body, one way. A hair over an edge does not count.
        private static (int First, int Last) Under(float middle, float half, int spots) =>
            (Chunk.Along(middle - (half - Body.Touch), spots), Chunk.Along(middle + (half - Body.Touch), spots));
    }
}
