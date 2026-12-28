using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    // A shot that follows an address round corners: docs/sandbox/ticket-postman.md, "How it flies".
    public sealed partial class Shot
    {
        /// <summary>So long it flies on as it was aimed, in seconds.</summary>
        public const double Straight = 0.1;

        // A thread can take almost all of its speed. The Host remembers no use much longer.
        private const double Longest = 4;
        // So much further from a wall it picks its way, so that no rounding lets it graze one.
        private const float Spare = 0.01f;
        private const double Nothing = 1e-3;

        private double wayX, wayY, speed;
        private bool isLost;

        /// <summary>Whom it follows; nobody if it is an ordinary shot. Only this one it hits, and says so in Struck.</summary>
        public HitTarget Follows { get; private set; }

        /// <summary>What of the one it follows it has hit. It is gone then.</summary>
        public HitTarget? Struck { get; private set; }

        /// <summary>How many Blocks it has flown, if it follows somebody.</summary>
        public double Flown { get; private set; }

        private bool HasFollowed => Struck.HasValue || isLost || Flown >= ShotWays.Farthest - 1e-6 || Age >= Longest;

        private void StartFollowing()
        {
            if (Blow.Aims.Count == 0 || Weapon.Find(Blow.Weapon)?.Turns != true)
                return;
            Follows = Blow.Aims[0];
            speed = Math.Sqrt((double)Path.SpeedX * Path.SpeedX + (double)Path.SpeedY * Path.SpeedY);
            if (speed > 0)
                (wayX, wayY) = (Path.SpeedX / speed, Path.SpeedY / speed);
        }

        private void Follow(World world, double age, IReadOnlyList<(HitTarget Target, Body Body)> seen, ShotWays ways, WorldObjects objects)
        {
            Body? target = null;
            for (int i = 0; i < (seen?.Count ?? 0) && target == null; i++)
                if (IsWhole(seen[i].Target))
                    target = seen[i].Body;
            if (!(target is Body to))
            {
                isLost = true;
                return;
            }
            double end = Math.Min(age, Longest), now = Blow.Time + age;
            while (!Gone && Age < end)
            {
                bool isStraight = Age < Straight;
                double next = Math.Min(Age + Piece, isStraight ? Math.Min(end, Straight) : end);
                double far = Math.Min((next - Age) * speed, ShotWays.Farthest - Flown);
                Age = next;
                // Past a corner in the middle of a piece too.
                for (int turns = 0; turns < 8 && far > 1e-6 && !Gone; turns++)
                    far -= Go(world, far, isStraight ? null : Towards(world, to, ways, now, objects), seen, objects);
            }
        }

        private bool IsWhole(HitTarget target) => TenDrops.CountAs(target).Equals(Follows);

        // Not past that place. How far it went.
        private double Go(World world, double far, (float X, float Y)? place, IReadOnlyList<(HitTarget Target, Body Body)> seen,
            WorldObjects objects)
        {
            if (place is (float toX, float toY))
            {
                double x = (double)toX - X, y = (double)toY - Y, away = Math.Sqrt(x * x + y * y);
                (wayX, wayY) = (x / away, y / away);
                far = Math.Min(far, away);
            }
            float endX = (float)(X + wayX * far), endY = (float)(Y + wayY * far);
            Stuck = CellCast.First(world, X, Y, endX, endY, Radius, false, objects: objects);
            X = Stuck?.X ?? endX;
            Y = Stuck?.Y ?? endY;
            Flown += far * (Stuck?.Along ?? 1);
            foreach ((HitTarget target, Body body) in seen)
                if (Struck == null && IsWhole(target) && body.Touches(X, Y, Power.Round))
                    Struck = target;
            return far;
        }

        // Straight to it, else to the next Spot, else to the middle of its own. Null: on as it flies.
        private (float X, float Y)? Towards(World world, Body to, ShotWays ways, double now, WorldObjects objects)
        {
            if (IsFree(world, to.X, to.Y, Radius + Spare, objects))
                return (to.X, to.Y);
            Spot own = ShotWays.At(X, Y);
            Spot? next = ways.Next(world, Follows, to, own, now, objects);
            // Closed since the search: it flies into that Block or door, as every shot.
            if (next is Spot shut && ShotWays.IsClosed(world, shut, objects))
                next = null;
            // Only where it is so near a wall already that this counts for nothing.
            foreach (float radius in new[] { Radius + Spare, Radius })
            {
                if (radius == Radius && IsFree(world, to.X, to.Y, radius, objects))
                    return (to.X, to.Y);
                if (!(next is Spot spot))
                    continue;
                if (IsFree(world, spot.X + 0.5f, spot.Y + 0.5f, radius, objects))
                    return (spot.X + 0.5f, spot.Y + 0.5f);
                if (IsFree(world, own.X + 0.5f, own.Y + 0.5f, radius, objects))
                    return (own.X + 0.5f, own.Y + 0.5f);
            }
            return null;
        }

        private bool IsFree(World world, float x, float y, float radius, WorldObjects objects) =>
            Math.Abs(x - X) + Math.Abs(y - Y) > Nothing && CellCast.First(world, X, Y, x, y, radius, false, objects: objects) == null;
    }
}
