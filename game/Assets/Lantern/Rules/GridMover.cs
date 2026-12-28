using System;

namespace Lantern.Rules
{
    /// <summary>
    /// How far a box gets among the Blocks of a World. It answers from the World's numbers what LanternMovement asks of
    /// Unity's box cast today, so that a World needs no colliders for walking (decision 77).
    ///
    /// Solid are Blocks by their shape, shut doors, ground that has not arrived and all that is past the World. A
    /// Platform carries feet that come from above, and nothing else. A move goes one way at a time, as in
    /// LanternMovement: across, then up or down. Across, a slope of the floor is walked up, and down too by whoever
    /// stands: the feet rise or fall no further than the box has gone, so a square step stops it as a wall does.
    ///
    /// Places are in Blocks, as Body's. It keeps nothing about anybody: one can serve a whole World.
    /// </summary>
    public sealed class GridMover
    {
        /// <summary>No step of a move is longer, so that nothing is passed through: every shape is at least half a Block thick.</summary>
        private const float Step = 0.25f;
        /// <summary>How far a box may reach into what stops it. It also keeps touching apart from being inside.</summary>
        private const float Flush = 0.001f;

        private readonly World world;
        private readonly WorldObjects objects;
        private readonly ArrivedChunks ground;

        /// <summary>On a Guest's PC give what has arrived; the Host has all the ground.</summary>
        public GridMover(World world, WorldObjects objects, ArrivedChunks ground = null)
        {
            this.world = world ?? throw new ArgumentNullException(nameof(world));
            this.objects = objects ?? throw new ArgumentNullException(nameof(objects));
            this.ground = ground;
        }

        /// <summary>How many Spots have been looked at so far: what moving costs, without a clock.</summary>
        public long SpotsLooked { get; private set; }

        /// <summary>
        /// Moves the box this far to the right, or to the left below zero, as far as it gets. stands: it is on the
        /// ground, so it follows a slope downwards too. dropThrough: it is falling through a Platform.
        /// </summary>
        public Body Across(Body body, float change, bool stands, bool dropThrough, out bool blocked) =>
            Move(body, change, true, stands, dropThrough, out blocked);

        /// <summary>The same upwards, or downwards below zero.</summary>
        public Body UpOrDown(Body body, float change, bool dropThrough, out bool blocked) =>
            Move(body, change, false, false, dropThrough, out blocked);

        /// <summary>Whether something carries the box within this distance under it, of a quarter Block at most.</summary>
        public bool StandsOn(Body body, float probe, bool dropThrough) =>
            Stops(body, -Math.Min(probe, Step), false, false, dropThrough, out _);

        /// <summary>Whether the box is in nothing solid. To touch is not to be in. Platforms do not count.</summary>
        public bool IsFree(Body body) => !Overlaps(body, Body.Touch);

        /// <summary>
        /// The box made so wide on the same feet, in the middle of the first if that is free, otherwise as little to a side as
        /// needed. It still covers all of the first, so that it never gets through a wall. Null without room.
        /// </summary>
        public Body? Widened(Body body, float width)
        {
            float spare = Math.Max(0f, (width - body.Width) / 2f);
            for (int n = 0; ; n++)
            {
                float aside = Math.Min(n * WidenStep, spare);
                foreach (float x in new[] { aside, -aside })
                {
                    var there = new Body(body.X + x, body.Y, width, body.Height);
                    if (!Overlaps(there, Flush))
                        return there;
                }
                if (aside >= spare)
                    return null;
            }
        }

        // Up first, then to a side, then down.
        private static readonly (float X, float Y)[] Ways = { (0, 1), (-1, 0), (1, 0), (0, -1), (-1, 1), (1, 1) };
        private const float WidenStep = 0.01f, PushStep = 0.05f, PushFarthest = 2f;

        /// <summary>
        /// For a box that something has come into, such as a Block that somebody else placed: the nearest free place,
        /// or the same one if there is none within 2 Blocks. A box in ground that has not arrived stays: it is held.
        /// </summary>
        public Body PushedOut(Body body)
        {
            if (IsFree(body) || IsInUnknown(body))
                return body;
            for (int n = 1; n * PushStep <= PushFarthest; n++)
                foreach ((float x, float y) in Ways)
                {
                    Body there = Moved(body, x * n * PushStep, y * n * PushStep);
                    if (!Overlaps(there, Flush))
                        return there;
                }
            return body;
        }

        private Body Move(Body body, float change, bool across, bool stands, bool dropThrough, out bool blocked)
        {
            blocked = false;
            // A change or a place that is no number goes nowhere.
            if (!float.IsFinite(change) || !float.IsFinite(body.X) || !float.IsFinite(body.Y))
                return body;
            float sign = Math.Sign(change), left = Math.Abs(change);
            while (left > 0f)
            {
                float step = Math.Min(left, Step);
                if (Stops(body, sign * step, across, stands, dropThrough, out Body there))
                {
                    blocked = true;
                    // As near to what is in the way as can be told.
                    float free = 0f, not = step;
                    Body nearest = body;
                    while (not - free > Flush / 2f)
                    {
                        float half = (free + not) / 2f;
                        if (Stops(body, sign * half, across, stands, dropThrough, out there))
                            not = half;
                        else
                        {
                            free = half;
                            nearest = there;
                        }
                    }
                    return nearest;
                }
                body = there;
                left -= step;
            }
            return body;
        }

        // Where one short step leads, and whether something is in the way there.
        private bool Stops(Body from, float change, bool across, bool stands, bool dropThrough, out Body there)
        {
            if (across)
            {
                there = OnTheGround(from, Moved(from, change, 0f), Math.Abs(change), stands, dropThrough);
                return Overlaps(there, Flush);
            }
            there = Moved(from, 0f, change);
            return Overlaps(there, Flush) || change < 0f && !dropThrough && LandsOnAPlatform(from, there);
        }

        private static Body Moved(Body body, float x, float y) => new Body(body.X + x, body.Y + y, body.Width, body.Height);

        // After a step across: up a floor slope that has risen under it, and for whoever stands down with whatever has
        // sunk. Never further than the step was long, which is as steep as a slope is. Nothing but a slope lifts anybody,
        // so that a square ledge is never a hand up.
        private Body OnTheGround(Body from, Body to, float far, bool stands, bool dropThrough)
        {
            float bottom = to.Y - to.Height / 2f, cameFrom = from.Y - from.Height / 2f;
            float left = to.X - to.Width / 2f + Flush, right = to.X + to.Width / 2f - Flush;
            float reach = far + 2f * Flush, most = float.NegativeInfinity, slope = float.NegativeInfinity;
            for (int y = Floor(bottom - reach) - 1; y <= Floor(bottom + reach); y++)
                for (int x = Floor(left); x <= Floor(right); x++)
                {
                    if (!IsThere(new Spot(x, y), out BlockShape shape))
                        continue;
                    float top;
                    if (shape == BlockShape.Platform)
                    {
                        if (dropThrough || cameFrom < y + 1 - Body.Touch)
                            continue;
                        top = y + 1;
                    }
                    else
                    {
                        float near = Math.Max(left - x, 0f), until = Math.Min(right - x, 1f);
                        if (until <= near)
                            continue;
                        top = y + HighestOf(shape, near, until);
                    }
                    if (top > bottom + reach)
                        continue;
                    most = Math.Max(most, top);
                    if (shape == BlockShape.RisesRight || shape == BlockShape.RisesLeft)
                        slope = Math.Max(slope, top);
                }
            if (slope > bottom + Flush / 2f)
                return Moved(to, 0f, slope - bottom);
            bool sinks = stands && most < bottom - Flush / 2f && most >= bottom - reach;
            return sinks ? Moved(to, 0f, most - bottom) : to;
        }

        // Whether it sinks through the top of a Platform that it was on or above.
        private bool LandsOnAPlatform(Body from, Body to)
        {
            float before = from.Y - from.Height / 2f, after = to.Y - to.Height / 2f;
            float left = to.X - to.Width / 2f + Flush, right = to.X + to.Width / 2f - Flush;
            for (int y = Floor(after + Flush); y <= Floor(before + Body.Touch) - 1; y++)
                for (int x = Floor(left); x <= Floor(right); x++)
                    if (IsThere(new Spot(x, y), out BlockShape shape) && shape == BlockShape.Platform)
                        return true;
            return false;
        }

        // Whether the box, drawn in by this much on every side, reaches into something solid.
        private bool Overlaps(Body body, float inset)
        {
            float left = body.X - body.Width / 2f + inset, right = body.X + body.Width / 2f - inset;
            float bottom = body.Y - body.Height / 2f + inset, above = body.Y + body.Height / 2f - inset;
            for (int y = Floor(bottom); y <= Floor(above); y++)
                for (int x = Floor(left); x <= Floor(right); x++)
                {
                    if (!IsThere(new Spot(x, y), out BlockShape shape) || shape == BlockShape.Platform)
                        continue;
                    // The part of this Spot that the box is over, from 0 at its left side to 1 at its right.
                    float from = Math.Max(left - x, 0f), to = Math.Min(right - x, 1f);
                    if (to > from && right > x && left < x + 1
                        && bottom < y + HighestOf(shape, from, to) && above > y + LowestOf(shape, from, to))
                        return true;
                }
            return false;
        }

        // How high the solid part of a shape reaches over this part of its Spot, and how low.
        private static float HighestOf(BlockShape shape, float from, float to) => shape switch
        {
            BlockShape.RisesRight => to,
            BlockShape.RisesLeft => 1f - from,
            BlockShape.Half => 0.5f,
            _ => 1f
        };

        private static float LowestOf(BlockShape shape, float from, float to) => shape switch
        {
            BlockShape.CeilingRisesRight => from,
            BlockShape.CeilingRisesLeft => 1f - to,
            _ => 0f
        };

        // Whether something stands in this Spot, and which part of it that fills.
        private bool IsThere(Spot spot, out BlockShape shape)
        {
            SpotsLooked++;
            shape = BlockShape.Full;
            if (!world.Contains(spot) || ground != null && ground.IsUnknown(spot) || objects.IsShutDoor(spot))
                return true;
            Block block = world[spot];
            shape = block.Shape;
            return block.CarriesFeet;
        }

        private bool IsInUnknown(Body body)
        {
            if (ground == null)
                return false;
            // Drawn in as in IsFree: somebody who was stopped at such ground touches it and is not in it.
            float left = body.X - body.Width / 2f + Body.Touch, right = body.X + body.Width / 2f - Body.Touch;
            float bottom = body.Y - body.Height / 2f + Body.Touch, above = body.Y + body.Height / 2f - Body.Touch;
            for (int y = Floor(bottom); y <= Floor(above); y++)
                for (int x = Floor(left); x <= Floor(right); x++)
                    if (ground.IsUnknown(new Spot(x, y)))
                        return true;
            return false;
        }

        private static int Floor(float at) => (int)Math.Floor(at);
    }
}
