using System;

namespace Lantern.Rules
{
    /// <summary>
    /// The two balls that a Still Coming pushes and throws (docs/sandbox/first-lands-mobs.md): how large they have grown on its
    /// way, and when each leaves the hand. The Host's, one for each. It goes to its player with MobWalking.Way.
    /// </summary>
    public sealed class RollingBalls
    {
        /// <summary>It throws at whoever is so near across, from middle to middle.</summary>
        public const float Near = 9;
        /// <summary>After so many Blocks they are no longer small, and no longer middling.</summary>
        public const float SmallTo = 5, MiddleTo = 15;
        /// <summary>A drop of so many Blocks breaks them.</summary>
        public const float BreaksFrom = 2;
        /// <summary>How long it warns with the largest.</summary>
        public const float HeavyWarning = 1;

        private static Mob Its => Mob.Of(MobKind.StillComing);

        private MobAttack attack = MobAttack.Of(Its);
        private BallSize thrown;
        private float way, lastX;
        // The height it last stood on.
        private float? ground;
        private bool stood;
        private Body? seen;

        public AttackPhase Phase => attack.Phase;

        /// <summary>How large they are now: say it to WorldHost.MobRolls. From the warning on they stay as large as they were.</summary>
        public BallSize Size => Phase switch
        {
            AttackPhase.Rest => BallSize.None,
            AttackPhase.Ready => way <= SmallTo ? BallSize.Small : way <= MiddleTo ? BallSize.Middle : BallSize.Large,
            _ => thrown
        };

        /// <summary>
        /// Call it in every step, with where it is after it. Every Block across counts that it goes on its feet, also to and
        /// fro. slides: it is carried along on ice.
        /// </summary>
        public void Moves(Body body, bool stands, bool slides = false)
        {
            float feet = JellyCushion.FeetOf(body);
            if (stands)
            {
                if (stood && !slides)
                    way += Math.Abs(body.X - lastX);
                if (!stood && ground - feet >= BreaksFrom - Body.Touch)
                    way = 0;
                ground = feet;
            }
            stood = stands;
            lastX = body.X;
        }

        /// <summary>Its player as it sees them now, in every step. It throws at where it last saw them.</summary>
        public void Sees(World world, Body mob, Body player)
        {
            if (seen == null || MobSight.IsClear(world, mob.X, mob.Y, player.X, player.Y))
                seen = player;
        }

        /// <summary>
        /// Begins the warning if it is ready, this player is near enough, and a ball of this size would get there. If not, it
        /// walks on.
        /// </summary>
        public bool Start(World world, Body mob, Body player)
        {
            BallSize size = Size;
            if (Phase != AttackPhase.Ready || Math.Abs(player.X - mob.X) > Near || !GetsThere(world, size, mob, player))
                return false;
            thrown = size;
            attack = new MobAttack(size == BallSize.Large ? HeavyWarning : Its.Warning, Its.Attack.LastsFor, Its.Rest);
            seen = player;
            return attack.Start();
        }

        /// <summary>
        /// How many balls leave its hand in this time: throw each with WorldHost.ThrowBall, Size before this call large, at
        /// Aim.
        /// </summary>
        public int Passes(double seconds)
        {
            bool wasThrowing = Phase == AttackPhase.Danger;
            int balls = attack.Passes(seconds) ? 1 : 0;
            if ((wasThrowing || balls > 0) && Phase != AttackPhase.Danger)
            {
                balls++;
                way = 0;
            }
            return balls;
        }

        /// <summary>
        /// Something stops it. In the warning it keeps its balls and its way; after the first throw the second does not come,
        /// and it begins again.
        /// </summary>
        public void Stop()
        {
            if (Phase == AttackPhase.Danger)
                way = 0;
            attack.Stop();
        }

        /// <summary>Where it throws a ball of this size now: at where it last saw its player.</summary>
        public (float X, float Y) Aim(BallSize size) => Aim(size, seen ?? throw new InvalidOperationException("It has seen nobody."));

        /// <summary>
        /// The middle of this body, but no lower than half a ball above its feet: else the larger ones would meet the ground
        /// on their way.
        /// </summary>
        public static (float X, float Y) Aim(BallSize size, Body player) =>
            (player.X, Math.Max(player.Y, JellyCushion.FeetOf(player) + SnowBall.WideOf(size) / 2 + Body.Touch));

        /// <summary>Where a ball leaves its hand: the middle of its front.</summary>
        public static (float X, float Y) Front(Body mob, bool facesRight) => (mob.X + (facesRight ? 1 : -1) * mob.Width / 2, mob.Y);

        // Whether its flight ends at them. One who stands at a wall is no safer for that: the ball meets them first.
        private static bool GetsThere(World world, BallSize size, Body mob, Body player)
        {
            (float x, float y) = Front(mob, player.X >= mob.X);
            (float aimX, float aimY) = Aim(size, player);
            float half = SnowBall.WideOf(size) / 2;
            (float toX, float toY) = SnowBall.Furthest(x, y, aimX, aimY);
            if (CellCast.First(world, x, y, toX, toY, half, platformsStop: false) is CellHit hit)
                (toX, toY) = (hit.X, hit.Y);
            return player.Touches(toX, toY, half);
        }
    }
}
