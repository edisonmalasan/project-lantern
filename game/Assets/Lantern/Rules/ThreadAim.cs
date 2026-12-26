using System;

namespace Lantern.Rules
{
    /// <summary>
    /// Which Block the thread takes: docs/sandbox/world.md, "Which Block it takes". It is chosen on the owner's PC, by
    /// the rules hooks are chosen by, so that both feel alike. Places are in Blocks.
    /// </summary>
    public static class ThreadAim
    {
        // Without mouse or right stick the thread's end is at least this far above the player's middle.
        private const float RoughlyAbove = 1f;

        // One side of one cell that could be taken, or could be the reason why nothing is.
        private readonly struct Face
        {
            public readonly ThreadHold Hold;
            public readonly float Distance, Degrees;

            public Face(ThreadHold hold, float distance, float degrees)
            {
                Hold = hold;
                Distance = distance;
                Degrees = degrees;
            }
        }

        // Where the player is and aims.
        internal readonly struct Look
        {
            public readonly float X, Y, AlongX, AlongY, Widest;
            public readonly bool Rough;

            public Look(float x, float y, float aimX, float aimY, bool pointed, int facing, ThreadTuning tuning,
                bool forBlocks = true)
            {
                X = x;
                Y = y;
                Rough = !pointed || aimX == 0 && aimY == 0;
                // Flat or downward steering means forwards and up only for Blocks.
                if (Rough && (forBlocks ? aimY <= 0 : aimX == 0 && aimY == 0))
                {
                    aimX = aimX > 0 ? 1 : aimX < 0 ? -1 : facing < 0 ? -1 : 1;
                    aimY = 1;
                }
                float length = (float)Math.Sqrt(aimX * aimX + aimY * aimY);
                AlongX = aimX / length;
                AlongY = aimY / length;
                Widest = Rough ? tuning.LooseDegrees : tuning.HelpDegrees;
            }

            public float Degrees(float dx, float dy, float distance) => distance == 0 ? 0
                : (float)(Math.Acos(Math.Clamp((dx * AlongX + dy * AlongY) / distance, -1, 1)) * 180 / Math.PI);

            public float Score(float degrees, float distance, ThreadTuning tuning) =>
                degrees / Widest + tuning.NearnessWeight * distance / tuning.Reach;
        }

        /// <summary>
        /// The hold that the player at (x, y), their middle, would take now. aim is the mouse or right stick if
        /// pointed; else it is Move as it is held, (0, 0) for not at all, and facing is 1 to the right, -1 to the
        /// left. held is what is chosen or tied now, which only a clearly better one takes the place of.
        /// </summary>
        public static ThreadChoice Choose(World world, float x, float y, float aimX, float aimY, bool pointed,
            int facing, ThreadTuning tuning, ThreadHold? held, ArrivedChunks ground = null)
        {
            if (world == null)
                throw new ArgumentNullException(nameof(world));
            if (tuning == null)
                throw new ArgumentNullException(nameof(tuning));
            var look = new Look(x, y, aimX, aimY, pointed, facing, tuning);
            // An aim that is no number points nowhere.
            if (!float.IsFinite(look.AlongX + look.AlongY))
                return new ThreadChoice(ThreadRefusal.None, default);

            // This runs in every picture, so no list is made: the best so far is kept, and the clear view, which costs
            // the most, is asked only of one that would be better.
            ThreadHold? best = null;
            float bestScore = 0, bestRank = 0;
            Area near = Around(world, x, y, tuning.Reach);
            for (int cx = near.X; cx <= near.Right; cx++)
                for (int cy = near.Y; cy <= near.Top; cy++)
                {
                    var spot = new Spot(cx, cy);
                    Block block = world[spot];
                    if (!block.HoldsThread)
                        continue;
                    foreach (CellShape.Side side in CellShape.Of(block.Shape).Sides)
                    {
                        if (!Seen(world, look, spot, side, tuning.Reach, out Face face))
                            continue;
                        float score = look.Score(face.Degrees, face.Distance, tuning);
                        bool isHeld = held is ThreadHold now && now.Spot == spot && now.Side == side.Name;
                        float rank = isHeld ? score - tuning.Stickiness : score;
                        if (best is ThreadHold other
                            && (rank > bestRank || rank == bestRank && Order(face.Hold, other) > 0))
                            continue;
                        if (!IsInView(world, x, y, face.Hold, ground))
                            continue;
                        best = face.Hold;
                        bestScore = score;
                        bestRank = rank;
                    }
                }
            return best is ThreadHold taken ? new ThreadChoice(taken, bestScore) : WhyNot(world, look, tuning, ground);
        }

        /// <summary>
        /// The hold on this side of this cell as it is now, or null: there is nothing to hang on. Ask again when the
        /// cell changes, and let go on null.
        /// </summary>
        public static ThreadHold? Holds(World world, Spot spot, CellSide side)
        {
            if (world == null)
                throw new ArgumentNullException(nameof(world));
            // The Frame beyond the edge of the World is nothing to hang from.
            if (!world.Contains(spot) || !world[spot].HoldsThread)
                return null;
            foreach (CellShape.Side one in CellShape.Of(world[spot].Shape).Sides)
                if (one.Name == side)
                    return On(spot, one);
            return null;
        }

        /// <summary>
        /// Whether a hook or lamp post is taken in place of the Block, by their scores. Whichever of the two is chosen
        /// now keeps it unless the other is clearly better.
        /// </summary>
        public static bool HookWins(float hook, bool hookIsChosen, float block, bool blockIsChosen, ThreadTuning tuning)
        {
            if (tuning == null)
                throw new ArgumentNullException(nameof(tuning));
            return hook - tuning.HookMargin - (hookIsChosen ? tuning.Stickiness : 0)
                <= block - (blockIsChosen ? tuning.Stickiness : 0);
        }

        // Whether this side faces the player, is within reach and within the help.
        private static bool Seen(World world, Look look, Spot spot, CellShape.Side side, float reach, out Face face)
        {
            ThreadHold hold = On(spot, side);
            float toX = hold.X - look.X, toY = hold.Y - look.Y;
            float distance = (float)Math.Sqrt(toX * toX + toY * toY);
            float degrees = look.Degrees(toX, toY, distance);
            face = new Face(hold, distance, degrees);
            // The player must be out in front of the side, as it looks out of its cell.
            return toX * (side.ToY - side.Y) - toY * (side.ToX - side.X) < 0 && distance <= reach && degrees <= look.Widest
                && MayTake(look, hold, side);
        }

        // Without mouse or right stick: nothing low down and nothing that faces up, so that no runner catches the ground.
        private static bool MayTake(Look look, ThreadHold hold, CellShape.Side side) =>
            !look.Rough || hold.Y >= look.Y + RoughlyAbove && side.ToX >= side.X;

        // Whether the straight way to the end meets nothing before it. The Host asks the same, so that it grants what was
        // chosen. Meeting the cell itself by another of its sides means the side faces away.
        internal static bool IsInView(World world, float x, float y, ThreadHold hold, ArrivedChunks ground = null)
        {
            if (ground != null && ground.IsUnknown(hold.Spot))
                return false;
            CellHit? hit = CellCast.First(world, x, y, hold.X, hold.Y, 0, platformsStop: false, ground);
            return !(hit is CellHit met) || met.Spot == hold.Spot && met.Side == hold.Side;
        }

        // Nothing that holds was to be had: the reason of the Block nearest to the aim, or none.
        private static ThreadChoice WhyNot(World world, Look look, ThreadTuning tuning, ArrivedChunks ground)
        {
            float far = 2 * tuning.Reach;
            // What the aim itself runs into is the nearest there can be.
            CellHit? ahead = CellCast.First(world, look.X, look.Y, look.X + look.AlongX * far,
                look.Y + look.AlongY * far, 0, platformsStop: false, ground);
            if (ahead is CellHit met && world.Contains(met.Spot))
            {
                if (ground != null && ground.IsUnknown(met.Spot))
                    return new ThreadChoice(ThreadRefusal.None, default);
                foreach (CellShape.Side side in CellShape.Of(world[met.Spot].Shape).Sides)
                {
                    if (side.Name != met.Side)
                        continue;
                    // The aim reaches it, though not the middle of its side, maybe. One a rough aim never takes is
                    // passed over, whatever it is.
                    Seen(world, look, met.Spot, side, tuning.Reach, out Face face);
                    if (MayTake(look, face.Hold, side))
                        return new ThreadChoice(Refused(world[met.Spot], face.Distance, tuning), met.Spot);
                }
            }

            Face? nearest = null;
            Area near = Around(world, look.X, look.Y, far);
            for (int cx = near.X; cx <= near.Right; cx++)
                for (int cy = near.Y; cy <= near.Top; cy++)
                {
                    var spot = new Spot(cx, cy);
                    Block block = world[spot];
                    // A Platform is not in the thread's way, so it is no reason either.
                    if (!block.CarriesFeet || block.Shape == BlockShape.Platform)
                        continue;
                    if (ground != null && ground.IsUnknown(spot))
                        continue;
                    foreach (CellShape.Side side in CellShape.Of(block.Shape).Sides)
                    {
                        if (!Seen(world, look, spot, side, far, out Face face))
                            continue;
                        if (nearest is Face best && (face.Degrees > best.Degrees
                            || face.Degrees == best.Degrees && face.Distance >= best.Distance))
                            continue;
                        nearest = face;
                    }
                }
            if (!(nearest is Face found))
                return new ThreadChoice(ThreadRefusal.None, default);
            Spot at = found.Hold.Spot;
            return new ThreadChoice(Refused(world[at], found.Distance, tuning), at);
        }

        // Why a Block that was not taken was not: it does not hold, or is too far, or else something is in the way.
        private static ThreadRefusal Refused(Block block, float distance, ThreadTuning tuning) =>
            !block.HoldsThread ? Why(block)
            : distance > tuning.Reach ? ThreadRefusal.TooFar : ThreadRefusal.Covered;

        // Why a Block that no thread holds does not.
        internal static ThreadRefusal Why(Block block) =>
            Digging.GroundOf(block.Kind) == Ground.Loose ? ThreadRefusal.Loose : ThreadRefusal.DoesNotHold;

        private static ThreadHold On(Spot spot, CellShape.Side side) => new ThreadHold(spot, side.Name,
            spot.X + (float)(side.X + side.ToX) / 2, spot.Y + (float)(side.Y + side.ToY) / 2);

        // The Spots of the World that could have something within this far of the place.
        internal static Area Around(World world, float x, float y, float far)
        {
            int left = Math.Max(0, (int)Math.Floor(x - far) - 1), right = Math.Min(world.Width - 1, (int)Math.Floor(x + far) + 1);
            int low = Math.Max(0, (int)Math.Floor(y - far) - 1), high = Math.Min(world.Height - 1, (int)Math.Floor(y + far) + 1);
            return new Area(left, low, right - left + 1, high - low + 1);
        }

        // Which of two holds that are as good comes first: the same on every PC.
        private static int Order(ThreadHold a, ThreadHold b) =>
            a.Spot.X != b.Spot.X ? a.Spot.X.CompareTo(b.Spot.X)
            : a.Spot.Y != b.Spot.Y ? a.Spot.Y.CompareTo(b.Spot.Y)
            : a.Side.CompareTo(b.Side);
    }
}
