using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // The balls of the Snow Roller (#64). The first run's hits are its player's PC's to tell; all else is the Host's alone.
    public sealed partial class WorldHost
    {
        private sealed class Rolling
        {
            internal RollerBall Ball;
            // Whom this run has hit, after the first, and until when that has been looked for.
            internal HashSet<int> Struck = new HashSet<int>();
            internal double LookedTo;

            internal Taker Taker => new Taker(TakerKind.Ball, Ball.Maker, Ball.Number);
        }

        // By their numbers, the oldest first.
        private readonly SortedDictionary<int, Rolling> rollers = new SortedDictionary<int, Rolling>();
        private int lastRoller;

        /// <summary>The balls that roll or lie there now.</summary>
        public IEnumerable<RollerBall> Rollers => rollers.Values.Select(one => one.Ball);

        // This use was accepted.
        private void SendsRoller(Blow blow)
        {
            int number = ++lastRoller;
            RollerBall ball = RollerBall.Thrown(world, objects, blow, number);
            if (ball == null)
            {
                // Its player's PC may have ground there that is gone.
                TellEverybody(AboutRoller(number, blow.Player, blow.Use));
                return;
            }
            List<int> theirs = rollers.Where(one => one.Value.Ball.Maker == blow.Player).Select(one => one.Key).ToList();
            if (theirs.Count >= RollerBall.MostOfOne)
                RemoveRoller(theirs[0]);
            rollers.Add(number, new Rolling { Ball = ball });
            Weapons.Rolls(ball);
            TellRoller(number);
        }

        // A hit on one that lies there. It does no damage, gives no Light and counts for nothing else.
        private HitAnswer SendsOn(Asked asked, WeaponHit hit)
        {
            if (hit.Player != asked.Player)
                return new HitAnswer(HitRefusal.UnknownUse);
            // Of two at once the second finds it rolling.
            if (!rollers.TryGetValue(hit.Target.Number, out Rolling one) || clock < one.Ball.Lies || clock >= one.Ball.Until)
                return new HitAnswer(HitRefusal.NothingThere);
            // Against a wall a new run can end the instant it begins.
            if (one.Ball.Run > 0 && one.Ball.At == clock)
                return new HitAnswer(HitRefusal.NothingThere);
            // Nor does a ball send itself on.
            if (one.Ball.Maker == asked.Player && one.Ball.Use == hit.Use)
                return new HitAnswer(HitRefusal.UnknownUse);
            (float x, float feet, _) = one.Ball.PlaceAt(clock);
            float wide = one.Ball.WideAt(clock);
            Blow? blow = Weapons.BlowOf(asked.Player, hit.Use);
            if (blow?.Weapon == ItemKind.OtherBoot && (hit.Piece != 0 || hit.Flight != 0))
                return new HitAnswer(HitRefusal.UnknownUse);
            // The cord of a Bell Pull sends it on, its lamps do not.
            if (hit.Piece != 0 && blow?.Weapon == ItemKind.BellPull)
                return new HitAnswer(HitRefusal.UnknownUse);
            float from = Weapons.CameFrom(asked.Player, hit, world, objects)?.X ?? x;
            RollerBall next = one.Ball.SentOn(world, objects, from == x ? blow?.FacesLeft != true : from < x, clock);
            // Somebody has built in it.
            if (next == null)
                return new HitAnswer(HitRefusal.NothingThere);
            var room = new Body(x, feet + wide / 2, wide, wide);
            HitRefusal refusal = Weapons.SendsOn(asked.Player, hit.Use, hit.Target.Number, room, world, clock, objects);
            if (refusal != HitRefusal.None)
                return new HitAnswer(refusal);
            // As whoever kicks a friend's Kettle.
            if (next.Maker != asked.Player)
                TakingPart.Helped(asked.Player, next.Maker, clock);
            rollers[next.Number] = new Rolling { Ball = next, LookedTo = clock };
            TellRoller(next.Number);
            return new HitAnswer(HitRefusal.None);
        }

        private void StepRollers()
        {
            foreach (int number in rollers.Keys.ToList())
            {
                // A hit of another may have ended it.
                if (!rollers.TryGetValue(number, out Rolling one))
                    continue;
                RollerBall now = one.Ball.Now(world, objects, clock);
                if (now == null)
                {
                    RemoveRoller(number);
                    continue;
                }
                bool isNew = now != one.Ball;
                one.Ball = now;
                if (isNew && now.Run == 0)
                    Weapons.Rolls(now);
                if (now.Run > 0)
                    RollsInto(one);
                if (MovesRiders(one) || isNew)
                    TellRoller(number);
            }
        }

        // From the last look until now.
        private void RollsInto(Rolling one)
        {
            RollerBall ball = one.Ball;
            (float hereX, float hereFeet, _) = ball.PlaceAt(clock);
            float hereWide = ball.WideAt(clock);
            // Of a Kind Shade it meets a leg, and never the head.
            foreach ((HitTarget target, int enemy, Body _) in WhatHelpersSee(new Body(hereX, hereFeet + hereWide / 2, hereWide, hereWide)))
            {
                // A blow before this one may have beaten it.
                if (one.Struck.Contains(enemy) || !(BodyOf(target, ball.Maker) is Body body) || !(ball.Meets(body, one.LookedTo, clock) is double at))
                    continue;
                (float x, float feet, _) = ball.PlaceAt(at);
                float wide = ball.WideAt(at);
                // Also what a gate stops: else it would hit once the ball has rolled past the middle.
                one.Struck.Add(enemy);
                var rollsFrom = new Body(x, feet + wide / 2, wide, wide);
                if (Stopped(target, rollsFrom))
                    continue;
                Hurt(target, ball.Maker, Weapons.Doors.Raised(enemy, ball.DamageAt(at), clock), ball.FromX, origin: rollsFrom);
                if (target.On == HitOn.Mob)
                    TakesAlong(one, target.Number, at);
            }
            one.LookedTo = clock;
        }

        // The ball of this use has hit that Mob, in its first run.
        private void TakesAlong(int player, int use, int mob, double at)
        {
            foreach (Rolling one in rollers.Values)
                if (one.Ball.Maker == player && one.Ball.Use == use && one.Ball.Run == 0)
                {
                    TakesAlong(one, mob, at);
                    return;
                }
        }

        // Only a full one that still rolls, and only whom the hit has left alive.
        private void TakesAlong(Rolling one, int mob, double at)
        {
            RollerBall ball = one.Ball;
            if (!MobsThere.Has(mob) || !ball.IsFullAt(Math.Min(at, clock)) || clock >= ball.Lies
                || !TakeAlong(mob, one.Taker, Math.Min(ball.Lies, clock + RollerBall.TakesFor)))
                return;
            (float x, float y) = ball.RiderAt(MobsThere[mob].Line, clock);
            CarriesTo(mob, one.Taker, x, y);
        }

        // Whether others ride on it than were told.
        private bool MovesRiders(Rolling one)
        {
            foreach (int mob in RidersOf(one))
                if (clock >= one.Ball.Lies)
                    LetGoOfTaken(mob);
                else
                {
                    (float x, float y) = one.Ball.RiderAt(MobsThere[mob].Line, clock);
                    CarriesTo(mob, one.Taker, x, y);
                }
            int[] riders = RidersOf(one);
            if (riders.SequenceEqual(one.Ball.Riders))
                return false;
            one.Ball = one.Ball.With(riders);
            return true;
        }

        private int[] RidersOf(Rolling one) => taken.Where(mob => mob.Value.By.Equals(one.Taker)).Select(mob => mob.Key).OrderBy(mob => mob).ToArray();

        private void RemoveRoller(int number)
        {
            Rolling one = rollers[number];
            rollers.Remove(number);
            foreach (int mob in RidersOf(one))
                LetGoOfTaken(mob);
            TellEverybody(AboutRoller(number, one.Ball.Maker, one.Ball.Use));
        }

        // They left, or start again.
        private void RemoveRollersOf(int player)
        {
            foreach (int number in rollers.Where(one => one.Value.Ball.Maker == player).Select(one => one.Key).ToList())
                RemoveRoller(number);
        }

        // It was broken off before its blow.
        private void RemoveRollerOf(int player, int use)
        {
            foreach (int number in rollers.Where(one => one.Value.Ball.Maker == player && one.Value.Ball.Use == use).Select(one => one.Key).ToList())
                RemoveRoller(number);
        }

        private void TellRoller(int number) => TellEverybody(AboutRoller(number, rollers[number].Ball.Maker, rollers[number].Ball.Use));

        // Whether it is there, and then all of it.
        private byte[] AboutRoller(int number, int maker, int use) => Messages.Write(MessageKind.Roller, writer =>
        {
            writer.Write(number);
            writer.Write(maker);
            writer.Write(use);
            bool isThere = rollers.TryGetValue(number, out Rolling one);
            writer.Write(isThere);
            if (isThere)
                Messages.Write(writer, one.Ball);
        });

        private void TellAllRollers(Guest guest)
        {
            foreach (KeyValuePair<int, Rolling> one in rollers)
                guest.Send(AboutRoller(one.Key, one.Value.Ball.Maker, one.Value.Ball.Use));
        }
    }
}
