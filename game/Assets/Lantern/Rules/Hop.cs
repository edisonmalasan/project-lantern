using System;

namespace Lantern.Rules
{
    /// <summary>The numbers of a Mob's hop: how many Blocks far and high, and how long in the air and on the ground.</summary>
    public sealed class HopShape
    {
        public readonly int Far;
        /// <summary>Highest step it can climb, in whole Blocks.</summary>
        public readonly int Step;
        public readonly float High;
        /// <summary>In seconds. In the air: a hop on level ground with nothing over it.</summary>
        public readonly float Air, Ground;

        public HopShape(int far, float high, float air, float ground, int step = MobWalking.JumpUp)
        {
            Far = far;
            Step = step;
            High = high;
            Air = air;
            Ground = ground;
        }

        /// <summary>From one hop to the next.</summary>
        public float Every => Air + Ground;
    }

    /// <summary>Up and down again through the air, pulled down all the time by as much.</summary>
    internal readonly struct Arc
    {
        private readonly double high, pull;

        /// <summary>When it is highest, and when it is over.</summary>
        public readonly double Rises, Seconds;

        /// <summary>high: over the start. ends: how much higher than the start it comes down; below 0 is lower.</summary>
        public Arc(double high, double pull, double ends)
        {
            this.high = high;
            this.pull = pull;
            Rises = Math.Sqrt(2 * high / pull);
            Seconds = Rises + Math.Sqrt(2 * Math.Max(0, high - ends) / pull);
        }

        /// <summary>So that it takes this long, up and down to where it was.</summary>
        public static double PullFor(double high, double takes) => 8 * high / (takes * takes);

        public double HeightAt(double since) => high - pull * (since - Rises) * (since - Rises) / 2;

        /// <summary>How long before and after its highest place it is over this height.</summary>
        public double IsOver(double height) => Math.Sqrt(2 * Math.Max(0, high - height) / pull);
    }

    /// <summary>
    /// One hop from place to place. It is worked out from the Blocks and the two places alone, so every PC draws the
    /// same. It goes the way MobWalking found free: up, across and down.
    /// </summary>
    public sealed class Hop
    {
        /// <summary>How far its feet are over a step at the highest, if there is room.</summary>
        private const double OverAStep = 0.5;

        public readonly Spot From, To;
        private readonly Body starts, lands;
        private readonly Arc arc;
        // It goes across only between these two moments, while its feet are high enough.
        private readonly double leaves, arrives;

        /// <summary>How long it is in the air.</summary>
        public double Seconds => arc.Seconds;

        /// <summary>How high its feet come over where they were.</summary>
        public readonly double High;

        public Hop(World world, Mob mob, Spot from, Spot to, float? startX = null, float? landX = null)
        {
            From = from;
            To = to;
            starts = mob.BodyAt(from);
            lands = mob.BodyAt(to);
            if (startX.HasValue)
                starts = new Body(startX.Value, starts.Y, starts.Width, starts.Height);
            if (landX.HasValue)
                lands = new Body(landX.Value, lands.Y, lands.Width, lands.Height);
            HopShape shape = mob.Hop;
            int over = 0;
            // Straight down it just falls.
            if (starts.X != lands.X || to.Y > from.Y)
            {
                over = Math.Max(0, to.Y - from.Y);
                while (over < MobWalking.JumpUp && !IsFree(world, mob, from, to, over))
                    over++;
                int free = over;
                while (free < over + shape.High + 1 && MobWalking.HasRoom(world, mob, from, to.X, free + 1))
                    free++;
                double roof = free + mob.Rows - mob.Height;
                High = Math.Min(Math.Max(shape.High, over + OverAStep), roof);
            }
            arc = new Arc(High, Arc.PullFor(shape.High, shape.Air), to.Y - from.Y);
            double across = arc.IsOver(over);
            leaves = arc.Rises - across;
            arrives = Math.Min(arc.Rises + across, arc.Seconds);
        }

        /// <summary>
        /// The hop of a Mob that Hops, as the Host said it. Make it once, when that act is heard of, and keep it: made
        /// anew in every picture it would jump when somebody digs or places beside it meanwhile.
        /// </summary>
        public static Hop Of(World world, MobState mob)
        {
            Mob its = mob.Line;
            Spot PlaceOf(float x, float y) => MobWalking.PlaceOf(its, new Body(x, y, its.Width, its.Height));
            return new Hop(world, its, PlaceOf(mob.FromX, mob.FromY), PlaceOf(mob.AimX, mob.AimY), mob.FromX, mob.AimX);
        }

        // Walker needs at least two rows. HasRoom already checks both for a body like the wound pot.
        private static bool IsFree(World world, Mob mob, Spot from, Spot to, int over) =>
            MobWalking.HasRoom(world, mob, from, to.X, over)
            && (mob.Rows >= 2 || MobWalking.HasRoom(world, mob, from, to.X, over + 1));

        /// <summary>The body, so many seconds after the hop began.</summary>
        public Body At(double since)
        {
            if (since <= 0)
                return starts;
            if (since >= Seconds)
                return lands;
            double along = arrives > leaves ? Math.Max(0, Math.Min(1, (since - leaves) / (arrives - leaves))) : 1;
            return new Body((float)(starts.X + (lands.X - starts.X) * along), (float)(starts.Y + arc.HeightAt(since)),
                starts.Width, starts.Height);
        }
    }

    public enum HopStep
    {
        Nothing,
        Landed,
        /// <summary>A Block came in its way. It is where it was last, and falls from there with its next hop.</summary>
        Stopped
    }

    /// <summary>
    /// Where one hopping Mob is, the Host's. When IsReady, ask MobWalking for a way and Start the hop there; say Hops to
    /// the others then, and what Passes gives.
    /// </summary>
    public sealed class Hopping
    {
        // Often enough that it is never deep in a Block when it notices.
        private const double LooksEvery = 0.01;

        private readonly Mob mob;
        // Since its hop began, and how long it still rests.
        private double since, rests;

        /// <summary>Where it stands, or where its hop began.</summary>
        public Spot At { get; private set; }

        /// <summary>The hop it is in; null on the ground.</summary>
        public Hop Now { get; private set; }

        public bool IsReady => Now == null && rests <= 0;

        private Body? landed;
        private bool heldAtStart;
        public Body Body => Now?.At(since) ?? landed ?? mob.BodyAt(At);

        public Hopping(Mob mob, Spot at)
        {
            if (mob.Hop == null)
                throw new ArgumentException("It does not hop.", nameof(mob));
            this.mob = mob;
            At = at;
        }

        /// <summary>False if it is not ready, or is there already.</summary>
        public bool Start(World world, Spot to) => Begin(world, to, 1);

        /// <summary>Sample the travel factor at takeoff. Keep the arc and rest clock at normal speed.</summary>
        public bool Start(World world, Spot to, MobState it, double now, bool held = false) =>
            !it.IsStuck(now) && (it.Lasting.IsSlowed(now)
                ? Begin(world, to, it.Lasting.TravelFactor(now, held), held)
                : Start(world, to));

        private bool Begin(World world, Spot to, float factor, bool held = false)
        {
            if (!IsReady || to == At)
                return false;
            heldAtStart = held;
            float x = Body.X + (to.X - At.X) * factor;
            Now = new Hop(world, mob, At, to, Body.X, x);
            landed = null;
            since = 0;
            return true;
        }

        /// <summary>isHeld: a thread is tied to it, and it gets about half as fast.</summary>
        public HopStep Passes(World world, double seconds, bool isHeld = false)
        {
            if (Now == null)
            {
                rests -= seconds;
                return HopStep.Nothing;
            }
            double until = since + seconds;
            while (since < until)
            {
                Body last = Body;
                since = Math.Min(since + LooksEvery, until);
                if (!IsFree(world, Body))
                {
                    Stand(PlaceNear(world, last), 0);
                    return HopStep.Stopped;
                }
                if (since < Now.Seconds)
                    continue;
                Body end = Body;
                Spot at = MobWalking.PlaceOf(mob, end);
                Stand(at, RestAt(world, at, mob.Hop.Ground + (isHeld && !heldAtStart ? mob.Hop.Every : 0) - (until - Now.Seconds)));
                landed = end;
                return HopStep.Landed;
            }
            return HopStep.Nothing;
        }

        /// <summary>It is here now, as after a leap or a pull: on the ground, and rests as after a hop.</summary>
        public void Put(Spot at) => Stand(at, mob.Hop.Ground);

        /// <summary>A hit pushes it so many Blocks, as far as there is room. It ends its hop.</summary>
        public void Push(World world, bool right, int blocks)
        {
            Spot at = PlaceNear(world, Body);
            for (int gone = 0; gone < blocks; gone++)
            {
                var next = new Spot(at.X + (right ? 1 : -1), at.Y);
                if (!MobWalking.HasRoom(world, mob, next))
                    break;
                at = next;
            }
            Stand(at, RestAt(world, at, mob.Hop.Ground));
        }

        // Over nothing it falls at once.
        private double RestAt(World world, Spot at, double rest) => MobWalking.CanStand(world, mob, at) ? rest : 0;

        private void Stand(Spot at, double rest)
        {
            At = at;
            landed = null;
            Now = null;
            rests = rest;
        }

        // The nearest place with room for it.
        private Spot PlaceNear(World world, Body body)
        {
            const int Around = 3;
            Spot middle = MobWalking.PlaceOf(mob, body), best = At;
            if (MobWalking.HasRoom(world, mob, middle))
                return middle;
            float nearest = float.MaxValue;
            for (int x = middle.X - Around; x <= middle.X + Around; x++)
                for (int y = middle.Y - Around; y <= middle.Y + Around; y++)
                {
                    var at = new Spot(x, y);
                    Body there = mob.BodyAt(at);
                    float away = (there.X - body.X) * (there.X - body.X) + (there.Y - body.Y) * (there.Y - body.Y);
                    if (away >= nearest || !MobWalking.HasRoom(world, mob, at))
                        continue;
                    nearest = away;
                    best = at;
                }
            return best;
        }

        private static bool IsFree(World world, Body body)
        {
            for (int x = (int)Math.Floor(body.X - body.Width / 2); x <= (int)Math.Floor(body.X + body.Width / 2); x++)
                for (int y = (int)Math.Floor(body.Y - body.Height / 2); y <= (int)Math.Floor(body.Y + body.Height / 2); y++)
                    if (world[new Spot(x, y)] is { IsSolid: true } && body.IsIn(new Spot(x, y), BlockShape.Full))
                        return false;
            return true;
        }
    }
}
