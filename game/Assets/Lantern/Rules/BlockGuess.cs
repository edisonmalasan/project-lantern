using System;
using System.Collections.Generic;
using System.Linq;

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
        private sealed class Pending
        {
            public int Number;
            public BlockRequest Block;
            public PaintStroke Stroke;
            public Body Player;
            public int Spent;
        }

        internal SavedCharacter Painter { get; set; }
        private readonly List<Pending> waiting = new List<Pending>();
        // Only Spots with an unanswered request need a second copy.
        private readonly Dictionary<Spot, Block> known = new Dictionary<Spot, Block>();
        private int latestBlockAnswer;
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
            Wait(request);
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
            Wait(request);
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
            Wait(request);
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
            Wait(request);
            world[spot] = world[spot].Walled(wall);
            return Refusal.None;
        }

        private void Wait(BlockRequest request)
        {
            known.TryAdd(request.Spot, world[request.Spot]);
            waiting.Add(new Pending { Number = request.Number, Block = request });
        }

        internal int Spent(byte colour) => waiting.Where(one => one.Stroke?.Colour == colour).Sum(one => one.Spent);

        internal Refusal Paint(int number, PaintStroke stroke, Body player)
        {
            foreach (Spot at in stroke.Spots)
                known.TryAdd(at, world[at]);
            waiting.Add(new Pending { Number = number, Stroke = stroke, Player = player });
            Refusal why = Replay();
            if (why != Refusal.None)
                AnswerPaint(number, stroke, null);
            return why;
        }

        internal void AnswerPaint(int number, PaintStroke stroke, Block?[] result)
        {
            waiting.RemoveAll(one => one.Number == number);
            if (result != null)
                for (int i = 0; i < stroke.Spots.Length; i++)
                {
                    Spot at = stroke.Spots[i];
                    known[at] = result[i] ?? stroke.Over(known[at]);
                }
            Replay();
        }

        internal void Painted(PaintStroke stroke, ArrivedChunks ground)
        {
            bool redraw = false;
            foreach (Spot at in stroke.Spots)
            {
                // One of the Chunks sent may have arrived damaged and be on its way again.
                if (ground.IsUnknown(at))
                    continue;
                if (known.TryGetValue(at, out Block before))
                {
                    known[at] = stroke.Over(before);
                    redraw = true;
                }
                else
                    world[at] = stroke.Over(world[at]);
            }
            if (redraw)
                Replay();
        }

        internal void Refresh(Chunk chunk)
        {
            if (known.Count == 0)
                return;
            foreach (Spot at in known.Keys.Where(at => Chunk.Of(at) == chunk).ToArray())
                known[at] = world[at];
            Replay();
        }

        /// <summary>The Host's answer to a request of this PC.</summary>
        public void Hear(BlockAnswer answer)
        {
            latestBlockAnswer = Math.Max(latestBlockAnswer, answer.Number);
            waiting.RemoveAll(request => request.Number == answer.Number);
            Hear(answer.Spot, answer.Truth);
        }

        /// <summary>The Host says what is at a Spot now, because somebody else or the World itself changed it.</summary>
        public void Hear(Spot spot, Block truth)
        {
            if (known.ContainsKey(spot))
            {
                known[spot] = truth;
                Replay();
            }
            else if (world.Contains(spot))
            {
                world[spot] = truth;
                // This Spot may have held up a neighbouring placement.
                if (waiting.Any(one => one.Stroke == null && !one.Block.IsDig))
                    Replay();
            }
        }

        // Replay against the latest ground, never the picture of a previous guess. Publish only the
        // final Blocks so an older reply cannot make a Chunk flicker or change its version twice.
        private Refusal Replay()
        {
            var shown = new Dictionary<Spot, Block>(known);
            Block Read(Spot at) => shown.TryGetValue(at, out Block value) ? value : world[at];
            var stillWaiting = new HashSet<Spot>();
            Painting paint = null;
            Bag bag = null;
            PaintPots pots = null;
            Refusal last = Refusal.None;
            foreach (Pending one in waiting)
            {
                if (one.Stroke is PaintStroke stroke)
                {
                    if (paint == null)
                    {
                        paint = new Painting(world, objects);
                        bag = Painter.Bag.Copy();
                        pots = new PaintPots();
                        pots.TakeOver(Painter.PaintPots);
                    }
                    stillWaiting.UnionWith(stroke.Spots);
                    var result = paint.Apply((bag, pots), one.Player, stroke.Spots, stroke.Side, stroke.Colour,
                        at => shown[at], (at, block) => shown[at] = block);
                    last = result.Refusal;
                    one.Spent = result.Changed.Count;
                    continue;
                }

                BlockRequest request = one.Block;
                Spot spot = request.Spot;
                stillWaiting.Add(spot);
                Block block = shown[spot];
                // A later dig may already have removed the support. It says nothing about
                // what held this earlier placement when the player asked for it.
                bool overtaken = request.Number < latestBlockAnswer;
                if (request.IsWall)
                {
                    if (block.Wall == request.Seen.Wall && (request.Wall == WallKind.None
                        || block.Kind == BlockKind.None && (overtaken || WallPlacing.HasHold(Read, spot))))
                        shown[spot] = block.Walled(request.Wall);
                }
                else if (request.IsDig)
                {
                    if (block.Kind == request.Seen.Kind && block.Shape == request.Seen.Shape && block.IsPlaced == request.Seen.IsPlaced)
                        shown[spot] = block.Dug();
                }
                else if (block.Kind == BlockKind.None && (overtaken || Placing.HasHold(Read, spot)))
                    shown[spot] = block.Placed(request.Kind, request.Shape);
            }
            foreach (var pair in shown)
            {
                world[pair.Key] = pair.Value;
                if (!stillWaiting.Contains(pair.Key))
                    known.Remove(pair.Key);
            }
            return last;
        }
    }
}
