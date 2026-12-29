using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // The Snow Roller (#64): what the Host says to a hit of a ball that has just left the hand, and to a blow on one that lies there.
    public sealed partial class WeaponHost
    {
        private sealed class FirstRun
        {
            internal RollerBall Ball;
            internal readonly HashSet<int> Struck = new HashSet<int>();
        }

        // Of each use that sent a ball its first run, also once a blow has sent that ball on.
        private readonly Dictionary<(int Player, int Use), FirstRun> rolls = new Dictionary<(int, int), FirstRun>();

        /// <summary>This use sent this ball, or a Block has changed the way of its first run.</summary>
        internal void Rolls(RollerBall ball)
        {
            if (rolls.TryGetValue((ball.Maker, ball.Use), out FirstRun run))
                run.Ball = ball;
            else
                rolls.Add((ball.Maker, ball.Use), new FirstRun { Ball = ball });
        }

        private RollerBall RollOf(int player, int use) => rolls.TryGetValue((player, use), out FirstRun run) ? run.Ball : null;

        private HitAnswer HitRoll(int player, int use, int enemy, Body target, double time, double now)
        {
            FirstRun run = rolls[(player, use)];
            RollerBall ball = run.Ball;
            if (!(now - time <= Late) || Math.Min(time, now + Ahead) > ball.Lies + Ahead)
                return new HitAnswer(HitRefusal.TooLate);
            if (run.Struck.Contains(enemy))
                return new HitAnswer(HitRefusal.AlreadyHit);
            time = Math.Max(ball.Rolls, Math.Min(ball.Lies, Math.Min(now + Ahead, time)));
            // One that rolls nowhere hurts nobody.
            if (ball.Speed == 0 || !(RollGap(ball, target, time - Look, time + Ahead) <= Beyond))
                return new HitAnswer(HitRefusal.TooFar);
            int light = run.Struck.All(HitTarget.IsNoEnemy) ? 1 : 0;
            run.Struck.Add(enemy);
            return new HitAnswer(HitRefusal.None, Doors.Raised(enemy, ball.DamageAt(time), now), light);
        }

        // The least distance between the two while it rolls in this time.
        private static float RollGap(RollerBall ball, Body target, double from, double to)
        {
            from = Math.Max(from, ball.Rolls);
            to = Math.Min(to, ball.Lies);
            float nearest = float.PositiveInfinity;
            if (from > to)
                return nearest;
            for (double at = from; ; at = Math.Min(to, at + FlightStep))
            {
                (float x, float feet, _) = ball.PlaceAt(at);
                float half = ball.WideAt(at) / 2;
                nearest = Math.Min(nearest, Gap(target, x, feet + half) - half);
                if (at >= to)
                    return nearest;
            }
        }

        /// <summary>
        /// A player's PC says that a use hit a ball that lies there, anybody's. If the answer is None the use has done it: each use
        /// does it once to one ball, and an ordinary shot ends there.
        /// </summary>
        internal HitRefusal SendsOn(int player, int use, int ball, Body room, World world, double now, WorldObjects objects)
        {
            Made made = Find(player, use);
            if (made == null || made.Stopped || made.Arrived <= now - Keep)
                return HitRefusal.UnknownUse;
            if (made.Refusal != HitRefusal.None)
                return made.Refusal;
            // It passes this too.
            if (made.Follows)
                return HitRefusal.UnknownUse;
            bool shot = Weapon.Find(made.Blow.Weapon).Shoots && !made.Blow.IsBig;
            if (made.SentOn.Contains(ball) || shot && (made.Struck.Count > 0 || made.Stuck))
                return HitRefusal.AlreadyHit;
            if (!CanReach(player, made, room, world, now, objects))
                return made.Blow.Weapon == ItemKind.OtherBoot ? HitRefusal.NothingThere : HitRefusal.TooFar;
            // A hit of a pull-out is its blow.
            if (made.Blow.Weapon == ItemKind.StreetLamp && made.Blow.Strength >= 2 && !TakeUp(made))
                return HitRefusal.NothingThere;
            made.SentOn.Add(ball);
            made.Stuck |= shot;
            return HitRefusal.None;
        }

        private void ClearRolls(double now)
        {
            foreach ((int, int) gone in rolls.Where(one => now - one.Value.Ball.Lies > Keep).Select(one => one.Key).ToList())
                rolls.Remove(gone);
        }

        private void ForgetRolls(int player)
        {
            foreach ((int, int) gone in rolls.Keys.Where(one => one.Player == player).ToList())
                rolls.Remove(gone);
        }
    }
}
