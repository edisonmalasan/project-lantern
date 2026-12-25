using System;

namespace Lantern.Rules
{
    /// <summary>How large a ball of Still Coming has grown. The numbers are sent: never change one.</summary>
    public enum BallSize : byte
    {
        /// <summary>It has none: it has just thrown them.</summary>
        None = 0,
        Small = 1,
        Middle = 2,
        Large = 3
    }

    /// <summary>
    /// A ball that Still Coming has thrown (docs/sandbox/first-lands-mobs.md): it flies straight, falls straight down, lies
    /// there as a step, and is gone. No Block, and in no file. All of it follows from these numbers and the Host's clock, so
    /// that every PC has it at the same place; the Host says so when a Block changes any of them.
    /// </summary>
    public readonly struct SnowBall : IEquatable<SnowBall>
    {
        private static readonly ThrowShape Shape = (ThrowShape)Mob.Of(MobKind.StillComing).Attack;

        /// <summary>How fast it falls after its flight. Then it hurts nobody.</summary>
        public const float FallSpeed = 12;
        /// <summary>It is gone if there is no ground so near under the end of its flight.</summary>
        public const float DeepestFall = 20;
        /// <summary>So long it lies there, in seconds.</summary>
        public const double LiesFor = 10;

        // It looks whom it touches so often on its way.
        private const float Piece = 0.1f;

        public readonly BallSize Size;
        /// <summary>Where its middle was when it left the hand, and where its flight ends.</summary>
        public readonly float FromX, FromY, ToX, ToY;
        /// <summary>The height of its middle when it lies.</summary>
        public readonly float LiesY;
        /// <summary>When it left the hand.</summary>
        public readonly double At;

        internal SnowBall(BallSize size, float fromX, float fromY, float toX, float toY, float liesY, double at)
        {
            Size = size;
            FromX = fromX;
            FromY = fromY;
            ToX = toX;
            ToY = toY;
            LiesY = liesY;
            At = at;
        }

        /// <summary>As wide as high, in Blocks.</summary>
        public static float WideOf(BallSize size) => size == BallSize.Small ? 0.6f : size == BallSize.Middle ? 1 : 1.6f;

        public static int DamageOf(BallSize size)
        {
            Mob mob = Mob.Of(MobKind.StillComing);
            return size == BallSize.Small ? mob.Hit / 2 : size == BallSize.Middle ? mob.Hit : mob.HeavyHit;
        }

        public float Wide => WideOf(Size);

        /// <summary>When its flight is over, when it lies there, and when it is gone.</summary>
        public double Falls => At + Math.Sqrt((ToX - FromX) * (ToX - FromX) + (ToY - FromY) * (ToY - FromY)) / Shape.Speed;
        public double Lies => Falls + (ToY - LiesY) / FallSpeed;
        public double Until => Lies + LiesFor;

        /// <summary>Its middle at this time.</summary>
        public (float X, float Y) MiddleAt(double now)
        {
            // Also one with no flight at all, because a Block is right in front.
            if (now <= At)
                return (FromX, FromY);
            if (now >= Falls)
                return (ToX, (float)Math.Max(LiesY, ToY - (now - Falls) * FallSpeed));
            float part = (float)((now - At) / (Falls - At));
            return (FromX + (ToX - FromX) * part, FromY + (ToY - FromY) * part);
        }

        /// <summary>
        /// Whether it met this body on its way from one time to the next. For the player of this PC: say so once with
        /// WorldGuest.BeHit and HurtBy.Ball. It flies on through them. Ask first from its At on: a short flight may be over
        /// when they hear of it.
        /// </summary>
        public bool Hurts(Body body, double from, double to)
        {
            from = Math.Max(from, At);
            to = Math.Min(to, Falls);
            if (from > to)
                return false;
            int pieces = (int)Math.Ceiling((to - from) * Shape.Speed / Piece);
            for (int i = 0; i <= pieces; i++)
            {
                (float x, float y) = MiddleAt(pieces == 0 ? to : from + (to - from) * i / pieces);
                if (body.Touches(x, y, Wide / 2))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Whether somebody with this body stands on it. It works as a Platform does: from above it holds them, and else they
        /// go through it. Mobs do not notice it.
        /// </summary>
        public bool Carries(Body stands, double now) => now >= Lies && now < Until
            && Math.Abs(stands.X - ToX) < (Wide + stands.Width) / 2
            && Math.Abs(JellyCushion.FeetOf(stands) - (LiesY + Wide / 2)) <= 2 * Body.Touch;

        // ---- The Host's

        /// <summary>The aim, or as far on the way there as it flies.</summary>
        public static (float X, float Y) Furthest(float x, float y, float aimX, float aimY)
        {
            float across = aimX - x, up = aimY - y, far = (float)Math.Sqrt(across * across + up * up);
            float part = far > Shape.Far ? Shape.Far / far : 1;
            return (x + across * part, y + up * part);
        }

        /// <summary>One that left the hand there at this time: it flies to the first Block on the way, and falls from it.</summary>
        public static SnowBall Thrown(World world, BallSize size, float x, float y, float toX, float toY, double at)
        {
            if (CellCast.First(world, x, y, toX, toY, WideOf(size) / 2, platformsStop: false) is CellHit hit)
                (toX, toY) = (hit.X, hit.Y);
            return new SnowBall(size, x, y, toX, toY, GroundUnder(world, size, toX, toY, toY) ?? toY - DeepestFall, at);
        }

        /// <summary>
        /// The same ball with the Blocks as they are now; null if it is gone. aimX, aimY: Furthest, where it would end
        /// without any Block.
        /// </summary>
        public SnowBall? Now(World world, float aimX, float aimY, double now)
        {
            if (now >= Until)
                return null;
            if (now < Falls)
            {
                SnowBall other = Thrown(world, Size, FromX, FromY, aimX, aimY, At);
                // A Block that was placed behind it changes nothing.
                return other.Falls >= now ? other : this;
            }
            float y = MiddleAt(now).Y;
            if (!(GroundUnder(world, Size, ToX, y, ToY) is float lies) || now >= Lies && lies != LiesY)
                return null;
            return new SnowBall(Size, FromX, FromY, ToX, ToY, lies, At);
        }

        // Where its middle is when it lies on the first thing under y that carries feet. toY: the end of its flight, from which it falls
        // no further than DeepestFall.
        private static float? GroundUnder(World world, BallSize size, float x, float y, float toY)
        {
            float half = WideOf(size) / 2;
            int left = (int)Math.Floor(x - half + Body.Touch), right = (int)Math.Floor(x + half - Body.Touch);
            for (int top = (int)Math.Floor(y - half + Body.Touch); toY - half - top <= DeepestFall; top--)
                for (int column = left; column <= right; column++)
                    if (world[new Spot(column, top - 1)].CarriesFeet)
                        return top + half;
            return null;
        }

        public bool Equals(SnowBall other) => (Size, FromX, FromY, ToX, ToY, LiesY, At)
            == (other.Size, other.FromX, other.FromY, other.ToX, other.ToY, other.LiesY, other.At);
        public override bool Equals(object other) => other is SnowBall ball && Equals(ball);
        public override int GetHashCode() => (Size, FromX, FromY, ToX, ToY, LiesY, At).GetHashCode();
    }
}
