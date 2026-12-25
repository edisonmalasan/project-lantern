using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// A ball of the Snow Roller (docs/sandbox/ticket-land-weapons.md, section 3): it rolls along the ground, grows, and then
    /// lies there as a step, until a blow sends it on. All of a run follows from these numbers and the Host's clock, so that every
    /// PC has it at the same place; the Host says so when a Block changes any of them. Its place is the middle of its lowest side.
    /// </summary>
    public sealed class RollerBall
    {
        public const float SmallestWide = 0.5f, GrowsBy = 0.125f;
        /// <summary>It grows after every so many Blocks across, so often at the most, and each time it does so much more damage.</summary>
        public const int GrowsEvery = 2, Steps = 8, DamageMore = 2;
        /// <summary>So far across a run goes: further if it begins on Snow.</summary>
        public const int FarAcross = 16, FarOnSnow = 24;
        /// <summary>With the speed of a thread it is never faster, in Blocks a second, and it falls so fast.</summary>
        public const float Fastest = 30, FallSpeed = 8;
        /// <summary>So long it lies there, and so long it takes a Mob along, in seconds.</summary>
        public const double LiesFor = 5, TakesFor = 2;
        /// <summary>So many of one player are there at the most.</summary>
        public const int MostOfOne = 3;

        // Sums of broken numbers are not quite what they should be.
        private const double Hair = 1e-4;
        // It looks whom it touches so often on its way.
        private const double Piece = 0.1;

        /// <summary>The Host's number, for HitTarget.Roller. 0 for one that only its player's PC knows so far.</summary>
        public readonly int Number;
        /// <summary>Whose it is, and in which use they sent it off.</summary>
        public readonly int Maker, Use;
        /// <summary>0 as it left the hand, one more each time a blow has sent it on.</summary>
        public readonly int Run;
        /// <summary>When and where this run began.</summary>
        public readonly double At;
        public readonly float FromX, FromFeet;
        /// <summary>The height that it first rolls on. It falls there from where it began.</summary>
        public readonly int Row;
        /// <summary>To the right, or to the left if it is less than 0.</summary>
        public readonly float Speed;
        /// <summary>How often it had grown before this run, and can in it.</summary>
        internal readonly int StartSteps, MostSteps;
        /// <summary>So far across it gets.</summary>
        public readonly double Far;
        /// <summary>After so much of its way it falls by 1.</summary>
        internal readonly IReadOnlyList<double> Drops;
        /// <summary>The Mobs that it takes along now. RiderAt says where to draw them.</summary>
        public readonly IReadOnlyList<int> Riders;

        internal RollerBall(int number, int maker, int use, int run, double at, float fromX, float fromFeet, int row, float speed,
            int startSteps, int mostSteps, double far, IReadOnlyList<double> drops, IReadOnlyList<int> riders)
        {
            Number = number;
            Maker = maker;
            Use = use;
            Run = run;
            At = at;
            FromX = fromX;
            FromFeet = fromFeet;
            Row = row;
            Speed = speed;
            StartSteps = startSteps;
            MostSteps = mostSteps;
            Far = far;
            Drops = drops;
            Riders = riders;
        }

        // How far this run would go if nothing stopped it: by the ground it began on, whatever becomes of that. Only the Host asks.
        private int goesFor;

        private int Way => Speed < 0 ? -1 : 1;

        /// <summary>When it has come down and begins to roll, when it lies there, and when it is gone.</summary>
        public double Rolls => At + (FromFeet - Row) / FallSpeed;
        public double Lies => Rolls + (Speed == 0 ? 0 : Far / Math.Abs(Speed)) + Drops.Count / (double)FallSpeed;
        public double Until => Lies + LiesFor;

        /// <summary>Where it is at this time, and whether it is falling.</summary>
        public (float X, float Feet, bool Falls) PlaceAt(double now)
        {
            double since = now - Rolls;
            if (since < 0)
                return (FromX, (float)Math.Min(FromFeet, Row - since * FallSpeed), true);
            int fallen = 0;
            if (Speed != 0)
                foreach (double drop in Drops)
                {
                    double falls = drop / Math.Abs(Speed) + fallen / (double)FallSpeed;
                    if (since < falls)
                        break;
                    if (since < falls + 1 / (double)FallSpeed)
                        return (XAfter(drop), (float)(Row - fallen - (since - falls) * FallSpeed), true);
                    fallen++;
                }
            return (XAfter(Rolled(since, fallen)), Row - fallen, false);
        }

        /// <summary>As wide as high, in Blocks.</summary>
        public float WideAt(double now) => WideOf(StepsAt(now));

        public int DamageAt(double now) => Weapon.SnowRoller.Of(1).Damage + DamageMore * StepsAt(now);

        /// <summary>From then on it takes small Mobs along.</summary>
        public bool IsFullAt(double now) => StepsAt(now) == Steps;

        /// <summary>
        /// When it first touches this body between two times; null if it does not. For its player's PC, in its first run: tell the
        /// Host once with a WeaponHit of that time. After that the Host alone decides. It rolls on through them.
        /// </summary>
        public double? Meets(Body body, double from, double to)
        {
            from = Math.Max(from, Rolls);
            to = Math.Min(to, Lies);
            if (Speed == 0 || !(from <= to))
                return null;
            int pieces = (int)Math.Ceiling((to - from) * Math.Max(Math.Abs(Speed), FallSpeed) / Piece);
            for (int i = 0; i <= pieces; i++)
            {
                double at = pieces == 0 ? to : from + (to - from) * i / pieces;
                (float x, float feet, bool falls) = PlaceAt(at);
                float half = WideAt(at) / 2;
                if (!falls && body.Touches(x, feet + half, half))
                    return at;
            }
            return null;
        }

        /// <summary>
        /// Whether somebody with this body stands on it. It works as a Platform does: from above it holds them, and else they
        /// go through it. Mobs do not notice it.
        /// </summary>
        public bool Carries(Body stands, double now)
        {
            if (now < Lies || now >= Until)
                return false;
            (float x, float feet, _) = PlaceAt(now);
            float wide = WideAt(now);
            return Math.Abs(stands.X - x) < (wide + stands.Width) / 2 && Math.Abs(JellyCushion.FeetOf(stands) - (feet + wide)) <= 2 * Body.Touch;
        }

        /// <summary>The middle of a Mob that it takes along: before it, on the same ground.</summary>
        public (float X, float Y) RiderAt(Mob line, double now)
        {
            (float x, float feet, _) = PlaceAt(now);
            return (x + Way * (WideAt(now) + line.Width) / 2, feet + line.Height / 2);
        }

        // ---- How a run goes. The Host's word counts; its player's PC works out its own until it hears that

        /// <summary>
        /// The ball of this blow. Null if there is no ground under it within 1: then nothing comes of it. Its player's PC shows it
        /// from the blow until WorldGuest.Rollers has one of this Use, or RollerGone says that there is none.
        /// </summary>
        public static RollerBall Thrown(World world, WorldObjects objects, Blow blow, int number = 0)
        {
            (float wayX, _) = ShotPath.Way(blow.DirX, blow.DirY);
            int way = wayX > 0 ? 1 : wayX < 0 ? -1 : blow.FacesLeft ? -1 : 1;
            float speed = Math.Max(-Fastest, Math.Min(Fastest, way * Weapon.SnowRoller.Of(1).Speed + blow.MovesX));
            return Begin(world, objects, new RollerBall(number, blow.Player, blow.Use, 0, blow.Time, blow.X, blow.Y - LowNote.HalfBody, 0, speed,
                0, Steps, 0, Array.Empty<double>(), Array.Empty<int>()));
        }

        /// <summary>A blow sends it on from where it lies.</summary>
        public RollerBall SentOn(World world, WorldObjects objects, bool right, double now)
        {
            (float x, float feet, _) = PlaceAt(now);
            float speed = Weapon.SnowRoller.Of(1).Speed;
            return Begin(world, objects, new RollerBall(Number, Maker, Use, Run + 1, now, x, feet, 0, right ? speed : -speed,
                StepsAt(now), Steps, 0, Array.Empty<double>(), Array.Empty<int>()));
        }

        /// <summary>The same ball with the Blocks as they are now; null if it is gone.</summary>
        public RollerBall Now(World world, WorldObjects objects, double now)
        {
            if (now >= Until)
                return null;
            if (now < Rolls)
                return Same(Begin(world, objects, this));
            (float x, float feet, bool falls) = PlaceAt(now);
            if (now >= Lies)
            {
                (int first, int last) = Under(Way * x, WideAt(now));
                return IsCarried(world, first, last, (int)Math.Round(feet)) ? this : null;
            }
            // What it has rolled stays, and the rest is worked out anew.
            double rolled = Way * (x - FromX);
            List<double> drops = Drops.Where(drop => drop < rolled - Hair || falls && drop <= rolled + Hair).ToList();
            if (!falls)
                drops = Drops.Take(Row - (int)Math.Round(feet)).ToList();
            return Same(GoesOn(world, objects, rolled, StepsAt(now) - StartSteps, drops));
        }

        /// <summary>The same, and it takes these along.</summary>
        public RollerBall With(IReadOnlyList<int> riders) =>
            new RollerBall(Number, Maker, Use, Run, At, FromX, FromFeet, Row, Speed, StartSteps, MostSteps, Far, Drops, riders) { goesFor = goesFor };

        // This one if nothing has changed, so that nobody is told anything.
        private RollerBall Same(RollerBall other) => other != null && Row == other.Row && Math.Abs(Far - other.Far) < Hair
            && MostStepsMade == other.MostStepsMade && Drops.Count == other.Drops.Count
            && Drops.Zip(other.Drops, (one, two) => Math.Abs(one - two) < Hair).All(isSame => isSame) ? this : other;

        private int MostStepsMade => StepsAfter(Far);

        // From where the start says, down to what is under it.
        private static RollerBall Begin(World world, WorldObjects objects, RollerBall start)
        {
            float feet = start.FromFeet, wide = WideOf(start.StartSteps);
            int top = (int)Math.Floor(feet + Body.Touch);
            // On a half Block or a slope it lies on top.
            if (world[new Spot((int)Math.Floor(start.FromX), top)].IsSolid)
                feet = ++top;
            else if (feet < top + Body.Touch)
                feet = top;
            (int first, int last) = Under(start.Way * start.FromX, wide);
            int row = top;
            if (!start.IsCarried(world, first, last, row) && !start.IsCarried(world, first, last, --row))
                return null;
            if (feet - row > 1 + Body.Touch || !start.HasRoom(world, objects, first, last, row, wide))
                return null;
            return new RollerBall(start.Number, start.Maker, start.Use, start.Run, start.At, start.FromX, feet, row, start.Speed, start.StartSteps,
                Steps, 0, Array.Empty<double>(), start.Riders).GoesOn(world, objects, 0, 0, new List<double>());
        }

        // From so much of its way on, when it has grown so often in this run and fallen after these. Everything is counted along
        // its way: a column to the left of 0 is one of the World that rolls the other way.
        private RollerBall GoesOn(World world, WorldObjects objects, double rolled, int grown, List<double> drops)
        {
            int budget = goesFor > 0 ? goesFor
                : Slippery.IsOnSnow(world, new Body(FromX, Row + WideOf(StartSteps) / 2, WideOf(StartSteps), WideOf(StartSteps))) ? FarOnSnow
                : FarAcross;
            RollerBall Ends(double end, int most) => new RollerBall(Number, Maker, Use, Run, At, FromX, FromFeet, Row, Speed, StartSteps, most,
                Math.Max(0, end), drops, Riders) { goesFor = budget };

            if (Speed == 0)
                return Ends(0, Steps);
            double from = Way * (double)FromX;
            while (true)
            {
                float wide = WideOf(StartSteps + grown);
                (int first, int last) = Under(from + rolled, wide);
                int row = Row - drops.Count;
                if (!IsCarried(world, first, last, row))
                {
                    if (!IsCarried(world, first, last, row - 1) || !HasRoom(world, objects, first, last, row - 1, wide))
                        // Back on to the last of its ground.
                        return Ends(rolled - 2 * Body.Touch, Steps);
                    drops.Add(rolled);
                    continue;
                }
                if (rolled >= budget - Hair)
                    return Ends(budget, Steps);
                double grows = (grown + 1) * GrowsEvery, meets = last + 1 - wide / 2 - from, leaves = first + 1 + wide / 2 - from;
                double next = Math.Max(rolled, Math.Min(grows, Math.Min(meets, leaves)));
                if (grows <= next + Hair)
                {
                    float larger = WideOf(StartSteps + grown + 1);
                    (int left, int right) = Under(from + grows, larger);
                    if (larger > wide && !HasRoom(world, objects, left, right, row, larger))
                        return Ends(grows, grown);
                    grown++;
                    rolled = Math.Max(rolled, grows);
                    continue;
                }
                if (meets <= next + Hair && !HasRoom(world, objects, last + 1, last + 1, row, wide))
                    return Ends(next, Steps);
                rolled = next + 2 * Hair;
            }
        }

        // The columns that it is over, along its way.
        private static (int First, int Last) Under(double middle, float wide) =>
            ((int)Math.Floor(middle - wide / 2 + Hair), (int)Math.Ceiling(middle + wide / 2 - Hair) - 1);

        private Spot SpotAt(int column, int row) => new Spot(Way > 0 ? column : -column - 1, row);

        private bool IsCarried(World world, int first, int last, int row)
        {
            for (int column = first; column <= last; column++)
                if (world[SpotAt(column, row - 1)].CarriesFeet)
                    return true;
            return false;
        }

        private bool HasRoom(World world, WorldObjects objects, int first, int last, int row, float wide)
        {
            for (int column = first; column <= last; column++)
                for (int y = row; y < row + wide - Hair; y++)
                    if (world[SpotAt(column, y)].IsSolid || objects.IsShutDoor(SpotAt(column, y)))
                        return false;
            return true;
        }

        private static float WideOf(int steps) => SmallestWide + GrowsBy * Math.Min(Steps, steps);

        private float XAfter(double rolled) => (float)(FromX + Way * rolled);

        private double Rolled(double since, int fallen) => Math.Min(Far, Math.Max(0, (since - fallen / (double)FallSpeed) * Math.Abs(Speed)));

        // How often it has grown then, at the most Steps in all.
        private int StepsAt(double now)
        {
            double since = now - Rolls;
            if (since < 0 || Speed == 0)
                return StartSteps;
            return StepsAfter(Way * (PlaceAt(now).X - (double)FromX));
        }

        private int StepsAfter(double rolled) => Math.Min(Steps, StartSteps + Math.Min(MostSteps, (int)Math.Floor(rolled / GrowsEvery + Hair)));
    }
}
