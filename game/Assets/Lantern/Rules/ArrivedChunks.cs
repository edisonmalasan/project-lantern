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
        /// In the World, and not arrived yet. Outside the World is Frame, which everybody knows. Give this to
        /// BlockGuess as its isProtected: then nothing is dug or placed where this PC cannot see.
        /// </summary>
        public bool IsUnknown(Spot spot) => world.Contains(spot) && !Has(Chunk.Of(spot));
    }
}
