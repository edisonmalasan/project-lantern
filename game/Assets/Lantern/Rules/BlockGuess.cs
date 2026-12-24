using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// On a Guest's PC: its player digs and places at once in this PC's own World, before the Host has answered, and
    /// the Host's answer puts right what was guessed wrong. Answers and changes must be heard in the order in which
    /// the Host sent them.
    /// </summary>
    public sealed class BlockGuess
    {
        private readonly World world;
        private readonly Predicate<Spot> isProtected;
        // Asked and not answered yet, oldest first.
        private readonly List<BlockRequest> waiting = new List<BlockRequest>();
        private int lastNumber;

        public BlockGuess(World world, Predicate<Spot> isProtected = null)
        {
            this.world = world;
            this.isProtected = isProtected;
        }

        /// <summary>Digs here. Send the request to the Host if this returns None, and only then.</summary>
        public Refusal Dig(Spot spot, int pick, Body player, out BlockRequest request)
        {
            request = default;
            Refusal refusal = Digging.MayDig(world, spot, pick, player, isProtected);
            if (refusal != Refusal.None)
                return refusal;

            request = BlockRequest.Dig(++lastNumber, spot, player.X, player.Y, pick, world[spot]);
            waiting.Add(request);
            world[spot] = world[spot].Dug();
            return Refusal.None;
        }

        /// <summary>Places here. Send the request to the Host if this returns None, and only then.</summary>
        public Refusal Place(Spot spot, BlockKind kind, BlockShape shape, Body player, IEnumerable<Body> others, out BlockRequest request)
        {
            request = default;
            Refusal refusal = Placing.MayPlace(world, spot, kind, shape, player, others, isProtected);
            if (refusal != Refusal.None)
                return refusal;

            request = BlockRequest.Place(++lastNumber, spot, player.X, player.Y, kind, shape);
            waiting.Add(request);
            world[spot] = world[spot].Placed(kind, shape);
            return Refusal.None;
        }

        /// <summary>The Host's answer to a request of this PC.</summary>
        public void Hear(BlockAnswer answer)
        {
            waiting.RemoveAll(request => request.Number == answer.Number);
            Hear(answer.Spot, answer.Truth);
        }

        /// <summary>The Host says what is at a Spot now, because somebody else or the World itself changed it.</summary>
        public void Hear(Spot spot, Block truth)
        {
            // While a request for this Spot is on its way, its answer will bring a newer truth than this one.
            if (world.Contains(spot) && !waiting.Exists(request => request.Spot == spot))
                world[spot] = truth;
        }
    }
}
