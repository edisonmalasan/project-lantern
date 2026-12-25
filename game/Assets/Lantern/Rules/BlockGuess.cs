using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// On a Guest's PC: its player digs and places, Blocks and back walls, at once in this PC's own World, before the Host has answered, and
    /// the Host's answer puts right what was guessed wrong. Answers and changes must be heard in the order in which
    /// the Host sent them.
    /// </summary>
    public sealed class BlockGuess
    {
        private readonly World world;
        private readonly Predicate<Spot> isProtected;
        private readonly WorldObjects objects;
        // Asked and not answered yet, oldest first.
        private readonly List<BlockRequest> waiting = new List<BlockRequest>();
        private readonly Func<int> nextNumber;
        private int lastNumber;

        /// <summary>
        /// nextNumber gives the number for each request, a higher one each time, if this player asks for other things
        /// too. Without it they are counted here. objects: what this PC knows of them, for the back walls that must stay.
        /// </summary>
        public BlockGuess(World world, Predicate<Spot> isProtected = null, Func<int> nextNumber = null, WorldObjects objects = null)
        {
            this.objects = objects;
            this.nextNumber = nextNumber ?? (() => ++lastNumber);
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

            request = BlockRequest.Dig(nextNumber(), spot, player.X, player.Y, pick, world[spot]);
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

            request = BlockRequest.Place(nextNumber(), spot, player.X, player.Y, kind, shape);
            waiting.Add(request);
            world[spot] = world[spot].Placed(kind, shape);
            return Refusal.None;
        }

        /// <summary>
        /// Takes the back wall down here. Send the request to the Host if this returns None, and only then. What hung on it
        /// falls when the Host says so.
        /// </summary>
        public Refusal BreakWall(Spot spot, int hammer, Body player, out BlockRequest request)
        {
            request = default;
            Refusal refusal = WallDigging.MayBreak(world, spot, hammer, player, one => objects != null && objects.NeedsWall(one));
            if (refusal != Refusal.None)
                return refusal;

            request = BlockRequest.BreakWall(nextNumber(), spot, player.X, player.Y, hammer, world[spot].Wall);
            waiting.Add(request);
            world[spot] = world[spot].Walled(WallKind.None);
            return Refusal.None;
        }

        /// <summary>Puts one up here. Send the request to the Host if this returns None, and only then.</summary>
        public Refusal PlaceWall(Spot spot, WallKind wall, Body player, out BlockRequest request)
        {
            request = default;
            Refusal refusal = WallPlacing.MayPlace(world, spot, wall, player, one => objects != null && objects.IsWallProtected(one));
            if (refusal != Refusal.None)
                return refusal;

            request = BlockRequest.PlaceWall(nextNumber(), spot, player.X, player.Y, wall);
            waiting.Add(request);
            world[spot] = world[spot].Walled(wall);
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
