using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>Where a skipping stone is at one time, and what it has been through.</summary>
    public readonly struct StoneState
    {
        public readonly float X, Y;
        public readonly int Skips;
        /// <summary>Whether a wall or a ceiling has turned it since the last bat.</summary>
        public readonly bool Turned;

        public StoneState(float x, float y, int skips, bool turned)
        {
            X = x;
            Y = y;
            Skips = skips;
            Turned = turned;
        }
    }

    /// <summary>A bat as the Host took it: what SkipStone.Bat of every other PC is given.</summary>
    public readonly struct StoneBat
    {
        public readonly int Player, Skips;
        public readonly float X, Y, DirX, DirY;
        public readonly bool FacesLeft;
        public readonly double Leaves;

        public StoneBat(int player, float x, float y, float dirX, float dirY, bool facesLeft, double leaves, int skips)
        {
            Player = player;
            X = x;
            Y = y;
            DirX = dirX;
            DirY = dirY;
            FacesLeft = facesLeft;
            Leaves = leaves;
            Skips = skips;
        }
    }

    /// <summary>
    /// A stone of the Nine Skips (docs/sandbox/first-weapons.md, section 7). Every PC works out its flight from the throw,
    /// the bats and its own Blocks, and gets the same however often it asks. Times are network times.
    /// </summary>
    public sealed class SkipStone
    {
        public const int MostSkips = 9;
        public const float Up = 4f, Faster = 1.25f, Fastest = 28f;
        /// <summary>How long a bat holds it before it leaves.</summary>
        public const double Held = 0.10;
        /// <summary>A batted stone with nine skips lasts this long after its last bat.</summary>
        public const double LastsAfterBat = 1.8;
        /// <summary>It is gone this long after its last touch or bat.</summary>
        public const double Idle = 3;

        // The flight is followed in straight pieces of this many seconds, counted from where its arc began.
        private const double Piece = 0.02;
        // How far off a face a skip puts it, so that it does not touch the same face again at once.
        private const float Off = 0.002f;
        // So many touches without any time passing: it is wedged between two Blocks.
        private const int Wedged = 4;

        // One arc, from a throw, a skip or a bat until the next of them; or, held by a bat, one place.
        private struct Arc
        {
            internal double Time;
            internal float X, Y, SpeedX, SpeedY, Falls;
            internal int Skips;
            internal bool Turned;
        }

        private readonly List<Arc> arcs = new List<Arc>();
        private readonly List<(int Owner, double Left)> flights = new List<(int, double)>();
        private readonly float falls;
        private bool facesLeft;
        private double ends = double.PositiveInfinity, touched;
        private int pieces, atOnce;
        private int predictedHold;

        public SkipStone(Blow thrown)
        {
            if (thrown.Weapon != ItemKind.NineSkips)
                throw new ArgumentException($"A {thrown.Weapon} throws no skipping stone.", nameof(thrown));
            (float wayX, float wayY) = ShotPath.Way(thrown.DirX, thrown.DirY);
            if (wayX == 0f && wayY == 0f)
                throw new ArgumentException($"A stone goes some way, not ({thrown.DirX}, {thrown.DirY}).", nameof(thrown));
            Power power = Weapon.NineSkips.Of(1);
            Thrower = thrown.Player;
            Use = thrown.Use;
            var path = new ShotPath(thrown, power);
            // On a swing it leaves as fast as both together. Its hops and bats never go by less than its own.
            Speed = Math.Max(power.Speed, (float)Math.Sqrt((double)path.SpeedX * path.SpeedX + (double)path.SpeedY * path.SpeedY));
            falls = power.Falls;
            facesLeft = thrown.FacesLeft;
            touched = thrown.Time;
            flights.Add((thrown.Player, thrown.Time));
            arcs.Add(new Arc { Time = thrown.Time, X = thrown.X, Y = thrown.Y, SpeedX = path.SpeedX, SpeedY = path.SpeedY,
                Falls = falls });
        }

        /// <summary>Who threw it, and in which use: what tells it apart.</summary>
        public int Thrower { get; }
        public int Use { get; }
        /// <summary>0 as thrown, one more for each bat.</summary>
        public int Flight => flights.Count - 1;
        /// <summary>Who touched it last: its hits are theirs.</summary>
        public int Owner => OwnerOf(Flight);
        public float Speed { get; private set; }
        /// <summary>When it was gone; endless while it is not, as far as it has been flown.</summary>
        public double EndsAt => ends;

        public int OwnerOf(int flight) => flights[flight].Owner;
        /// <summary>When this flight left, and when the bat that began it touched the stone.</summary>
        public double LeftAt(int flight) => flights[flight].Left;
        public double TouchedAt(int flight) => flight == 0 ? LeftAt(0) : LeftAt(flight) - Held;

        /// <summary>Works the flight out up to this time.</summary>
        public void FlyTo(World world, double time)
        {
            if (world == null)
                throw new ArgumentNullException(nameof(world));
            while (double.IsPositiveInfinity(ends))
            {
                Arc arc = arcs[arcs.Count - 1];
                double from = arc.Time + pieces * Piece, to = from + Piece, limit = Limit(arc.Skips);
                if (limit <= from && limit <= time)
                    ends = limit;
                if (from > time || !double.IsPositiveInfinity(ends))
                    return;

                (float x, float y) = Place(arc, pieces * Piece);
                // Thrown or batted into a Block: there it stays.
                if (pieces == 0 && arc.Skips == 0 && Flight == 0 && CellCast.First(world, x, y, x, y, 0f, false) != null)
                {
                    ends = arc.Time;
                    return;
                }
                (float nextX, float nextY) = Place(arc, (pieces + 1) * Piece);
                // A Platform stops only what comes down on to it from above.
                CellHit? hit = CellCast.First(world, x, y, nextX, nextY, Shot.Radius, nextY < y);
                if (hit is CellHit board && world[board.Spot].Shape == BlockShape.Platform && y < board.Spot.Y + 1)
                    hit = CellCast.First(world, x, y, nextX, nextY, Shot.Radius, false);

                double at = hit is CellHit met ? from + met.Along * Piece : to;
                if (limit <= at && limit <= time)
                {
                    ends = limit;
                    return;
                }
                if (at > time)
                    return;
                if (hit is CellHit touch)
                    Skip(world, arc, touch, at);
                else
                    pieces++;
            }
        }

        /// <summary>As it was, or is, at this time; after its end, as it ended.</summary>
        public StoneState At(World world, double time)
        {
            FlyTo(world, time);
            double asked = Math.Min(time, ends);
            int index = arcs.Count - 1;
            while (index > 0 && arcs[index].Time > asked)
                index--;
            Arc arc = arcs[index];
            (float x, float y) = Place(arc, Math.Max(0, asked - arc.Time));
            return new StoneState(x, y, arc.Skips, arc.Turned);
        }

        /// <summary>A bat: held at this place, it leaves at this time where the batter aims, with so many skips.</summary>
        public void Bat(World world, int player, float x, float y, float dirX, float dirY, bool facesLeft, double leaves,
            int skips)
        {
            (float wayX, float wayY) = ShotPath.Way(dirX, dirY);
            if (wayX == 0f && wayY == 0f)
                throw new ArgumentException($"A stone goes some way, not ({dirX}, {dirY}).");
            double touch = leaves - Held;
            FlyTo(world, touch);
            // What this PC made of it after the touch never happened: the arcs from here on hide it.
            Speed = Math.Min(Speed * Faster, Fastest);
            flights.Add((player, leaves));
            predictedHold = arcs.Count;
            StartBat(x, y, wayX, wayY, facesLeft, leaves, skips);
        }

        /// <summary>Replace the predicted hold and flight once, including any skips since. Ignore stale answers.</summary>
        public bool CorrectBat(int flight, StoneBat bat)
        {
            if (predictedHold == 0 || flight != Flight || bat.Player != Owner || !double.IsPositiveInfinity(ends))
                return false;
            arcs.RemoveRange(predictedHold, arcs.Count - predictedHold);
            predictedHold = 0;
            flights[flight] = (bat.Player, bat.Leaves);
            StartBat(bat.X, bat.Y, bat.DirX, bat.DirY, bat.FacesLeft, bat.Leaves, bat.Skips);
            return true;
        }

        private void StartBat(float x, float y, float wayX, float wayY, bool facesLeft, double leaves, int skips)
        {
            this.facesLeft = facesLeft;
            arcs.Add(new Arc { Time = leaves - Held, X = x, Y = y, Skips = skips });
            arcs.Add(new Arc { Time = leaves, X = x, Y = y, SpeedX = wayX * Speed, SpeedY = wayY * Speed, Falls = falls,
                Skips = skips });
            ends = double.PositiveInfinity;
            touched = leaves;
            pieces = atOnce = 0;
        }

        /// <summary>What it does with so many skips.</summary>
        public static int Damage(int skips) =>
            Weapon.NineSkips.Of(1).Damage + 2 * Math.Max(0, Math.Min(MostSkips, skips));

        private static (float X, float Y) Place(Arc arc, double seconds) =>
            ((float)(arc.X + arc.SpeedX * seconds),
                (float)(arc.Y + arc.SpeedY * seconds - arc.Falls / 2.0 * seconds * seconds));

        // When it is gone unless something touches it first.
        private double Limit(int skips) => Flight > 0 && skips >= MostSkips
            ? Math.Min(touched + Idle, LeftAt(Flight) + LastsAfterBat)
            : touched + Idle;

        // Every touch of a Block is a skip: on top it hops, a side turns it round, a ceiling turns it down.
        private void Skip(World world, Arc arc, CellHit touch, double time)
        {
            BlockShape shape = world[touch.Spot].Shape;
            float x = touch.X, y = touch.Y;
            float way = arc.SpeedX > 0 ? 1f : arc.SpeedX < 0 ? -1f : facesLeft ? -1f : 1f;
            float sideways = way * Speed, up = Up;
            bool turned = arc.Turned;

            float rise = shape == BlockShape.RisesRight || shape == BlockShape.CeilingRisesRight ? 1f
                : shape == BlockShape.RisesLeft || shape == BlockShape.CeilingRisesLeft ? -1f : 0f;
            bool floorSlope = shape == BlockShape.RisesRight || shape == BlockShape.RisesLeft;
            float top = touch.Spot.Y + (shape == BlockShape.Half ? 0.5f : 1f);
            float bottom = shape == BlockShape.Platform ? top : touch.Spot.Y;
            float beside = Math.Max(Math.Max(touch.Spot.X - x, x - touch.Spot.X - 1), 0f);

            if (touch.Side == CellSide.Slope && floorSlope)
            {
                // Along the slope, up it or down it.
                up += rise * sideways;
                y += 1.5f * Off;
            }
            else if (touch.Side == CellSide.Slope)
            {
                up = -Up + Math.Min(0f, rise * sideways);
                y -= 1.5f * Off;
                turned = true;
            }
            else if (shape == BlockShape.Platform || y - top >= 0f && y - top >= beside)
                y = top + Shot.Radius + Off;
            else if (bottom - y >= 0f && bottom - y >= beside)
            {
                y = bottom - Shot.Radius - Off;
                up = -Up;
                turned = true;
            }
            else
            {
                bool left = x < touch.Spot.X + 0.5f;
                x = left ? touch.Spot.X - Shot.Radius - Off : touch.Spot.X + 1 + Shot.Radius + Off;
                sideways = left ? -Speed : Speed;
                turned = true;
            }

            int skips = arc.Skips + 1;
            atOnce = time - arc.Time < 1e-6 ? atOnce + 1 : 0;
            arcs.Add(new Arc { Time = time, X = x, Y = y, SpeedX = sideways, SpeedY = up, Falls = falls, Skips = skips,
                Turned = turned });
            touched = time;
            pieces = 0;
            // A thrown stone breaks at the ninth; a batted one only once it has had its time.
            if (atOnce >= Wedged || skips >= MostSkips && (Flight == 0 || time >= LeftAt(Flight) + LastsAfterBat))
                ends = time;
        }
    }
}
