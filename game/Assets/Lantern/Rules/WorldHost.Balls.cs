using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    // The balls of Still Coming: how large they have grown, and those that it has thrown.
    public sealed partial class WorldHost
    {
        /// <summary>So many thrown balls of one Mob are there at the most.</summary>
        public const int MostBalls = 2;

        private readonly Dictionary<int, BallSize> rolled = new Dictionary<int, BallSize>();
        // By their numbers, the oldest first. The aim is as far as it would fly without any Block.
        private readonly SortedDictionary<int, (int Mob, float AimX, float AimY, SnowBall Ball)> balls =
            new SortedDictionary<int, (int, float, float, SnowBall)>();
        private int lastBall;

        /// <summary>The thrown balls that are there now.</summary>
        public IEnumerable<SnowBall> Balls => balls.Values.Select(one => one.Ball);

        /// <summary>The balls that this Mob pushes are so large now: RollingBalls.Size. Call it as often as you like.</summary>
        public void MobRolls(int mob, BallSize size)
        {
            if (!MobsThere.Has(mob))
                throw new ArgumentException("There is no such Mob.", nameof(mob));
            if (rolled.TryGetValue(mob, out BallSize before) && before == size)
                return;
            rolled[mob] = size;
            foreach (Guest guest in Everybody())
                if (guest.Mobs.ContainsKey(mob))
                    TellRolled(guest, mob);
        }

        /// <summary>
        /// This Mob throws a ball now, from the middle of its front to where RollingBalls.Aim says. Its oldest goes if there
        /// would be too many. Gives its number.
        /// </summary>
        public int ThrowBall(int mob, BallSize size, float aimX, float aimY)
        {
            if (size == BallSize.None)
                throw new ArgumentOutOfRangeException(nameof(size), size, "It has none.");
            MobState it = MobsThere[mob];
            List<int> its = balls.Where(one => one.Value.Mob == mob).Select(one => one.Key).ToList();
            if (its.Count >= MostBalls)
                RemoveBall(its[0]);
            bool right = it.FacesRight;
            if (it.AttackAim(clock) is (float tx, float ty))
            {
                (aimX, aimY) = (tx, ty);
                right = tx >= it.X;
            }
            (float x, float y) = RollingBalls.Front(it.Room, right);
            (float farX, float farY) = SnowBall.Furthest(x, y, aimX, aimY);
            SnowBall ball = SnowBall.Thrown(world, size, x, y, farX, farY, clock);
            balls.Add(++lastBall, (mob, farX, farY, ball));
            // At once: right in front of it the flight is over before the next step.
            BallHurts(lastBall, ball);
            TellEverybody(AboutBall(lastBall));
            return lastBall;
        }

        private void BallHurts(int number, SnowBall ball) =>
            dangers[HurtBy.Ball(number)] = (null, null, clock, SnowBall.DamageOf(ball.Size));

        private void StepBalls()
        {
            foreach (int number in balls.Keys.ToList())
            {
                (int mob, float aimX, float aimY, SnowBall before) = balls[number];
                if (!(before.Now(world, aimX, aimY, clock) is SnowBall ball))
                    RemoveBall(number);
                else if (!ball.Equals(before))
                {
                    balls[number] = (mob, aimX, aimY, ball);
                    TellEverybody(AboutBall(number));
                }
            }
        }

        private void RemoveBall(int number)
        {
            balls.Remove(number);
            TellEverybody(AboutBall(number));
        }

        // Whether it is still there, and then all of it.
        private byte[] AboutBall(int number) => Messages.Write(MessageKind.Ball, writer =>
        {
            writer.Write(number);
            bool isThere = balls.TryGetValue(number, out (int, float, float, SnowBall Ball) one);
            writer.Write(isThere);
            if (isThere)
                Messages.Write(writer, one.Ball);
        });

        private void TellAllBalls(Guest guest)
        {
            foreach (int number in balls.Keys)
                guest.Send(AboutBall(number));
        }

        private void TellRolled(Guest guest, int mob)
        {
            if (rolled.TryGetValue(mob, out BallSize size))
                guest.Send(Messages.Write(MessageKind.Rolled, writer =>
                {
                    writer.Write(mob);
                    writer.Write((byte)size);
                }));
        }
    }
}
