using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public enum PinPhase : byte
    {
        Idle,
        Warning,
        Firing,
        Resetting
    }

    public enum PinNews : byte
    {
        Warns,
        Fires,
        Hits,
        Stops
    }

    /// <summary>Something that a Pin organ did in a step.</summary>
    public readonly struct PinEvent
    {
        public readonly PinNews News;
        /// <summary>Which of its pins, from 0. Not for Warns.</summary>
        public readonly int Pin;
        /// <summary>For Fires and Stops: where the pin's tip is then, across the World.</summary>
        public readonly float X;
        /// <summary>For Hits: whom, and what it takes, after Armour.</summary>
        public readonly Guid Who;
        public readonly int Damage;
        /// <summary>Which time the organ went off.</summary>
        public readonly Guid Activation;

        public PinEvent(Guid activation, PinNews news, int pin = 0, float x = 0, Guid who = default, int damage = 0)
        {
            Activation = activation;
            News = news;
            Pin = pin;
            X = x;
            Who = who;
            Damage = damage;
        }
    }

    /// <summary>
    /// All of a Pin organ that a save has to keep. Its seconds are of the Host's steps, never of a clock on the wall. Which
    /// pin leaves next, and how far one in the air has got, follow from them.
    /// It refuses, with an ArgumentException, what no organ saves: the one check for a state that is read from a file. A
    /// damaged trap must not keep a World from opening, so whoever reads it catches that and puts a new, idle organ in its
    /// place.
    /// </summary>
    public readonly struct PinOrganState
    {
        public readonly PinPhase Phase;
        /// <summary>Seconds of play since the key began to turn, and how many of them had passed when the last pin so far stopped.</summary>
        public readonly double Elapsed, LastStop;
        /// <summary>One bit for each pin that flies no more.</summary>
        public readonly int Stopped;
        /// <summary>Which time it went off. Empty while it is idle.</summary>
        public readonly Guid Activation;
        /// <summary>Used up for good. Nothing spends a machine such as this one.</summary>
        public readonly bool Spent;
        private readonly Guid[] hit;

        public PinOrganState(PinPhase phase, double elapsed, double lastStop, int stopped, IEnumerable<Guid> hit,
            Guid activation = default, bool spent = false)
        {
            if (hit == null)
                throw new ArgumentNullException(nameof(hit));
            Guid[] hurt = hit.ToArray();
            if (phase > PinPhase.Resetting)
                throw new ArgumentOutOfRangeException(nameof(phase), phase, "There is no such phase.");
            if (!(lastStop >= 0 && lastStop <= elapsed + PinOrgan.Soon && double.IsFinite(elapsed)))
                throw new ArgumentOutOfRangeException(nameof(elapsed), elapsed, "No time runs like that.");
            int left = 0;
            while (left < PinOrgan.Pins && PinOrgan.Left(left, elapsed))
                left++;
            if ((stopped & ~((1 << left) - 1)) != 0)
                throw new ArgumentOutOfRangeException(nameof(stopped), stopped, "No pin stops before it has left.");
            if (stopped == 0 && (lastStop != 0 || hurt.Length > 0))
                throw new ArgumentException("No pin has stopped, so there is no time of it and nobody is hurt.", nameof(stopped));
            bool idle = phase == PinPhase.Idle;
            if (idle != (activation == Guid.Empty) || idle && elapsed != 0)
                throw new ArgumentException("An idle organ has nothing left over, and a busy one has its activation.", nameof(activation));
            if (!idle && (phase == PinPhase.Warning) == left > 0)
                throw new ArgumentException("The key turns until the first pin leaves.", nameof(phase));
            if (phase == PinPhase.Resetting && stopped != PinOrgan.Every)
                throw new ArgumentException("It rests only when every pin has stopped.", nameof(stopped));
            if (hurt.Contains(Guid.Empty) || hurt.Distinct().Count() != hurt.Length)
                throw new ArgumentException("Each of the hurt is somebody, and is there once.", nameof(hit));
            Activation = activation;
            Spent = spent;
            Phase = phase;
            Elapsed = elapsed;
            LastStop = lastStop;
            Stopped = stopped;
            this.hit = hurt;
        }

        /// <summary>The characters that this activation has hurt already, by their ids.</summary>
        public IReadOnlyList<Guid> Hit => hit ?? Array.Empty<Guid>();
    }

    /// <summary>
    /// The Pin organ (docs/sandbox/step-3-numbers.md, 3C), only on the Host. Whoever enters the two cells ahead of it turns
    /// its red key. It changes nothing in the World and takes no health itself: it says what happened.
    /// </summary>
    public sealed class PinOrgan
    {
        /// <summary>How far ahead of the muzzle it notices, how far a pin flies, in Blocks, and how fast.</summary>
        public const float Senses = 2, Far = 12, Speed = 16;
        public const int Pins = 5;
        /// <summary>How long the red key turns, the time between two pins, and the rest after the last one stopped.</summary>
        public const double Turns = 0.6, Apart = 0.1, ResetsFor = 2;
        /// <summary>What a pin takes. Of a player, after Armour, never more than so many hundredths of full health.</summary>
        public const int ToPlayers = 26, ToMobs = 21, Most = 60;

        /// <summary>When this pin leaves, in seconds after the key began to turn.</summary>
        public static double FiresAt(int pin) => Turns + pin * Apart;

        // So much over the edge of a cell or a body is not in it, as for a shot.
        private const double Hair = CellCast.Hair;
        // Times that are added up fall short by a hair.
        internal const double Soon = 1e-6;
        internal const int Every = (1 << Pins) - 1;

        public readonly Spot At;
        public readonly bool FacesRight;
        private PinPhase phase;
        private double elapsed, lastStop;
        // One bit for each pin that flies no more.
        private int stopped;
        private Guid activation;
        private readonly bool spent;
        // A thread sets it off, or whoever steps the devices of a World: it does not look for itself.
        private readonly bool wired;
        /// <summary>Whom this activation has hurt somewhere else: by another organ of the same thread.</summary>
        internal Func<Guid, bool> HurtElsewhere;
        // Whom this activation has hurt, and which of them no save keeps.
        private readonly HashSet<Guid> hit = new HashSet<Guid>(), passing = new HashSet<Guid>();

        /// <summary>
        /// saved: what Save gave, for one that was at work. A launch that has happened does not happen again. wired: it
        /// goes off at a Signal and at nothing else.
        /// </summary>
        public PinOrgan(Spot at, bool facesRight, PinOrganState saved = default, bool wired = false)
        {
            At = at;
            FacesRight = facesRight;
            phase = saved.Phase;
            elapsed = saved.Elapsed;
            lastStop = saved.LastStop;
            stopped = saved.Stopped;
            activation = saved.Activation;
            spent = saved.Spent;
            hit.UnionWith(saved.Hit);
            this.wired = wired;
        }

        /// <summary>Whether somebody comes into the two cells ahead in this step.</summary>
        public bool Enters(IReadOnlyList<TrapBody> bodies) => SetsOff(bodies);

        /// <summary>Its key turns from now on, under this activation. False if it is at work, resting or used up.</summary>
        public bool Signal(Guid id)
        {
            if (phase != PinPhase.Idle || spent || id == Guid.Empty)
                return false;
            phase = PinPhase.Warning;
            activation = id;
            return true;
        }

        /// <summary>
        /// A player's own PC says that this pin hit them, and the Host has found that it may: they are hurt for this
        /// activation, and the pin flies no more. at: when, in seconds since the key began to turn.
        /// </summary>
        internal void Claim(int pin, Guid who, double at)
        {
            if (phase == PinPhase.Idle || !Left(pin, elapsed))
                return;
            hit.Add(who);
            if ((stopped & 1 << pin) != 0)
                return;
            stopped |= 1 << pin;
            lastStop = Math.Max(lastStop, Math.Min(elapsed, at));
        }

        public PinOrganState Save()
        {
            var characters = new HashSet<Guid>(hit);
            characters.ExceptWith(passing);
            return new PinOrganState(phase, elapsed, lastStop, stopped, characters, activation, spent);
        }

        public PinPhase Phase => phase;

        /// <summary>Which time it has gone off, for as long as that lasts; else empty.</summary>
        public Guid Activation => activation;

        /// <summary>Where the tip of this pin is across the World while it is in the air, else null.</summary>
        public float? PinAt(int pin) => pin >= 0 && pin < Pins && phase != PinPhase.Idle && Left(pin, elapsed)
            && (stopped & 1 << pin) == 0
            ? Across(Math.Min(Far, Math.Max(0, elapsed - FiresAt(pin)) * Speed))
            : (float?)null;

        internal static bool Left(int pin, double time) => time >= FiresAt(pin) - Soon;

        private int Muzzle => At.X + (FacesRight ? 1 : 0);

        // A distance from the muzzle as a place across the World.
        private float Across(double distance) => (float)(Muzzle + (FacesRight ? distance : -distance));

        /// <summary>
        /// Call it in every step with all that is near, with where each was at the step before. Somebody who has just
        /// appeared or was put somewhere was there all along: give the same place twice.
        /// </summary>
        public IReadOnlyList<PinEvent> Passes(World world, double seconds, IReadOnlyList<TrapBody> bodies)
        {
            var news = new List<PinEvent>();
            if (!(seconds > 0 && double.IsFinite(seconds)))
                return news;
            // Only what was idle as the step began takes an entry, so that none is saved up.
            if (phase == PinPhase.Idle)
            {
                if (!wired && !spent && SetsOff(bodies))
                {
                    phase = PinPhase.Warning;
                    activation = Guid.NewGuid();
                    news.Add(new PinEvent(activation, PinNews.Warns));
                }
                return news;
            }

            double before = elapsed;
            elapsed += seconds;
            for (int pin = 0; pin < Pins; pin++)
            {
                if ((stopped & 1 << pin) != 0 || !Left(pin, elapsed))
                    continue;
                if (!Left(pin, before))
                    news.Add(new PinEvent(activation, PinNews.Fires, pin, Muzzle));
                Fly(world, pin, before, seconds, bodies, news);
            }

            if (phase == PinPhase.Warning && Left(0, elapsed))
                phase = PinPhase.Firing;
            if (phase == PinPhase.Firing && stopped == Every)
                phase = PinPhase.Resetting;
            if (phase == PinPhase.Resetting && elapsed >= lastStop + ResetsFor - Soon)
            {
                phase = PinPhase.Idle;
                elapsed = lastStop = 0;
                stopped = 0;
                activation = Guid.Empty;
                hit.Clear();
                passing.Clear();
            }
            return news;
        }

        // The part of this step in which a pin is in the air, and what it meets on that way.
        private void Fly(World world, int pin, double before, double seconds, IReadOnlyList<TrapBody> bodies,
            List<PinEvent> news)
        {
            double fired = FiresAt(pin), lands = fired + Far / Speed;
            double start = Math.Max(before, fired), end = Math.Max(start, Math.Min(elapsed, lands));
            double from = Math.Min(Far, (start - fired) * Speed), to = Math.Min(Far, (end - fired) * Speed);
            double startPart = Math.Min(1, Math.Max(0, (start - before) / seconds)),
                endPart = Math.Min(1, Math.Max(0, (end - before) / seconds));

            double wall = WallAt(world, from, to), met = wall;
            TrapBody? struck = null;
            foreach (TrapBody body in bodies)
            {
                if (body.Kind != TrapBodyKind.Player && body.Kind != TrapBodyKind.Mob)
                    continue;
                InLane was = Lane(body.From), now = Lane(body.To);
                if (!Meets(InLane.Between(was, now, startPart), InLane.Between(was, now, endPart), from, to, from, to,
                        Hair, out double part))
                    continue;
                double there = from + (to - from) * part;
                if (there < met || struck == null && there <= met)
                {
                    struck = body;
                    met = there;
                }
            }

            if (struck == null && double.IsPositiveInfinity(wall))
            {
                if (elapsed < lands - Soon)
                    return;
                met = Far;
            }
            if (struck is TrapBody whom && HurtElsewhere?.Invoke(whom.Id) != true && hit.Add(whom.Id))
            {
                if (whom.Kind == TrapBodyKind.Mob)
                    passing.Add(whom.Id);
                news.Add(new PinEvent(activation, PinNews.Hits, pin, who: whom.Id, damage: Takes(whom)));
            }
            stopped |= 1 << pin;
            // Never later than now, though a wall right ahead is a hair further on than a pin that has only just left.
            lastStop = Math.Max(lastStop, Math.Min(elapsed, fired + met / Speed));
            news.Add(new PinEvent(activation, PinNews.Stops, pin, Across(met)));
        }

        // How far from the muzzle a solid Block stands in the way, among the ones that the pin comes to now.
        private double WallAt(World world, double from, double to)
        {
            // Not back into the cell of the organ, which may be a hole in a wall.
            from = Math.Max(from, 2 * Hair);
            to = Math.Max(from, to);
            float height = At.Y + 0.5f;
            CellHit? wall = CellCast.First(world, Across(from), height, Across(to), height, 0, platformsStop: false);
            return wall is CellHit found ? Math.Abs(found.X - Muzzle) : double.PositiveInfinity;
        }

        private static int Takes(TrapBody body) => body.Kind == TrapBodyKind.Mob
            ? ToMobs
            : TakesFromPlayer(body.ArmourPoints, body.FullHealth);

        // What a pin takes of a player who has so much Armour and full health.
        internal static int TakesFromPlayer(int armourPoints, int fullHealth) =>
            Math.Min(Armour.Leaves(ToPlayers, armourPoints, fullHealth, isBoss: false), fullHealth * Most / 100);

        // For a player's own PC: whether this pin, flying by the clock alone, meets somebody who goes from the one place to
        // the other while the time goes from before to now, both in seconds since the key began to turn. part: how far along
        // that way it first does.
        internal bool Reaches(World world, int pin, double before, double now, Body from, Body to, out double part)
        {
            part = 0;
            double fired = FiresAt(pin), lands = fired + Far / Speed;
            if (!(now > before && now >= fired && before < lands))
                return false;
            double start = Math.Max(before, fired), end = Math.Min(now, lands);
            double near = (start - fired) * Speed, far = (end - fired) * Speed;
            double startPart = (start - before) / (now - before), endPart = (end - before) / (now - before);
            InLane was = Lane(from), at = Lane(to);
            if (!Meets(InLane.Between(was, at, startPart), InLane.Between(was, at, endPart), near, far, near, far, Hair,
                    out double first)
                || near + (far - near) * first > WallAt(world, 0, far))
                return false;
            part = startPart + (endPart - startPart) * first;
            return true;
        }

        // Coming in counts, being there does not.
        private bool SetsOff(IReadOnlyList<TrapBody> bodies)
        {
            foreach (TrapBody body in bodies)
            {
                if (body.Kind == TrapBodyKind.Ghost || body.Kind == TrapBodyKind.SmallAnimal)
                    continue;
                InLane from = Lane(body.From), to = Lane(body.To);
                if (!Meets(from, from, 0, 0, Senses, Senses, -Hair, out _)
                    && Meets(from, to, 0, 0, Senses, Senses, -Hair, out _))
                    return true;
            }
            return false;
        }

        // A body as the pins see it: how far from the muzzle its near and far side are, and how high it is.
        private readonly struct InLane
        {
            public readonly double Near, Far, Bottom, Top;

            public InLane(double near, double far, double bottom, double top)
            {
                Near = near;
                Far = far;
                Bottom = bottom;
                Top = top;
            }

            // False for a body that is nowhere, as a broken message could bring.
            public bool IsSomewhere => double.IsFinite(Near + Far + Bottom + Top);

            public static InLane Between(InLane a, InLane b, double part) => new InLane(a.Near + (b.Near - a.Near) * part,
                a.Far + (b.Far - a.Far) * part, a.Bottom + (b.Bottom - a.Bottom) * part, a.Top + (b.Top - a.Top) * part);
        }

        private InLane Lane(Body body)
        {
            double left = body.X - body.Width / 2.0, right = body.X + body.Width / 2.0;
            return new InLane(FacesRight ? left - Muzzle : Muzzle - right, FacesRight ? right - Muzzle : Muzzle - left,
                body.Y - body.Height / 2.0, body.Y + body.Height / 2.0);
        }

        // Whether a body that goes straight from the one place to the other comes into the row of the pins, between two
        // distances from the muzzle, which may move too. part says how far along its way that first was, from 0 to 1.
        // nearest: how far past the higher distance its near side may still be.
        private bool Meets(InLane from, InLane to, double startLow, double endLow, double startHigh, double endHigh,
            double nearest, out double part)
        {
            part = 0;
            if (!from.IsSomewhere || !to.IsSomewhere)
                return false;
            double first = 0, last = 1;
            Narrow(from.Near - startHigh - nearest, to.Near - endHigh - nearest, ref first, ref last);
            Narrow(startLow - from.Far + Hair, endLow - to.Far + Hair, ref first, ref last);
            Narrow(from.Bottom - (At.Y + 1) + Hair, to.Bottom - (At.Y + 1) + Hair, ref first, ref last);
            Narrow(At.Y - from.Top + Hair, At.Y - to.Top + Hair, ref first, ref last);
            part = first;
            return first <= last;
        }

        // Keeps of the way the part where a number that changes evenly, from the one to the other, is 0 or less.
        internal static void Narrow(double start, double end, ref double first, ref double last)
        {
            if (start > 0 && end > 0)
                last = -1;
            else if (start > 0)
                first = Math.Max(first, start / (start - end));
            else if (end > 0)
                last = Math.Min(last, start / (start - end));
        }
    }
}
