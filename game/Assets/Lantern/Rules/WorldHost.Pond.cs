using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        private const float SpringHeight = 5;
        private static readonly Arc SpringArc = new Arc(SpringHeight, Arc.PullFor(SpringHeight, 2 * Helper.TimeToApex), 0);

        private sealed class Jump
        {
            public Body Body;
            public double Began, Height;
            public float From;
            public bool Peaked;
        }

        private readonly Dictionary<int, Jump> sprung = new Dictionary<int, Jump>();

        /// <summary>
        /// While the spring moves this Mob, leave its movement to the Host: end its hop and begin no attack. MobLetGo says when
        /// it is over, also when a thread's pull ends it in the air.
        /// </summary>
        public bool IsSprung(int mob) => sprung.ContainsKey(mob);

        private void Spring(int mob)
        {
            MobState it = MobsThere[mob];
            if (!MobStops.MayStop(mob, clock) || IsCaught(mob) || taken.ContainsKey(mob)
                || !jelly.Spring(world, mob, it, clock))
                return;
            // Three seconds from the impulse, shared across players.
            MobStops.Stops(mob, clock);
            sprung[mob] = new Jump { Body = it.Room, Began = clock, From = it.Y };
            MobsThere.Set(mob, it.Doing(MobAct.Rests, clock));
        }

        // Always visit the apex, even when a whole jump fits between two ticks. A low roof clips the rise.
        private void StepSpring(GridMover mover, int mob, Jump jump)
        {
            double age = clock - jump.Began;
            double height = SpringArc.HeightAt(age);
            if (age >= SpringArc.Rises && !jump.Peaked)
            {
                jump.Body = mover.UpOrDown(jump.Body, (float)(SpringHeight - jump.Height), false, out _);
                jump.Peaked = true;
                jump.Height = SpringHeight;
            }
            bool down = height < jump.Height;
            jump.Body = mover.UpOrDown(jump.Body, (float)(height - jump.Height), false, out bool stopped);
            jump.Height = height;
            MobState it = MobsThere[mob];
            // What stays up by itself is back where it was, over the ground.
            if (down && jump.Body.Y <= jump.From && it.Line.Moves is MobMoves.Floats or MobMoves.Flies)
            {
                jump.Body = new Body(jump.Body.X, jump.From, jump.Body.Width, jump.Body.Height);
                stopped = true;
            }
            MobsThere.Set(mob, it.At(jump.Body.X, jump.Body.Y, it.FacesRight));
            if (down && (stopped || mover.StandsOn(jump.Body, Body.Touch, false)))
                LetGoOfSpring(mob);
        }

        // Nothing if no spring moves it.
        private void LetGoOfSpring(int mob)
        {
            if (sprung.Remove(mob))
                MobLetGo?.Invoke(mob);
        }

        private const float HeadSpeed = 8, HeadFar = 6;

        private sealed class RollingHead
        {
            public Blow Blow;
            public Body Body;
            // The middle of the head where it left the stick.
            public float From;
            // Measure the whole rise, even when a single step is shorter than Body.Touch.
            public float Lowest;
            public double TellAt;
            // Whose gate stopped it. That counts for the whole roll, also once it is past the gate.
            public readonly HashSet<int> Blocked = new HashSet<int>();
            public double Begins => Blow.Time + Weapon.PondOnAStick.Hit;
        }

        private readonly Dictionary<int, RollingHead> heads = new Dictionary<int, RollingHead>();

        // The Host checks the actual feet, not a claim about the ground in the Use.
        private void RollHead(Blow blow, Body player)
        {
            ReturnHead(blow.Player);
            if (blow.Strength != PondShape.StrengthOf(PondHead.Round) || blow.DirY != 0 || blow.DirX == 0)
                return;
            var mover = new GridMover(world, objects);
            if (!mover.StandsOn(player, Body.Touch, false))
                return;
            // It is wider than the player, who may have a wall at their back or stand on a slope.
            var under = new Body(player.X, player.Y - player.Height / 2 + 0.5f, player.Width, 1);
            if (mover.Widened(under, 1) is Body body)
                heads.Add(blow.Player, new RollingHead { Blow = blow, Body = body, From = body.X, Lowest = body.Y });
        }

        private void StepPonds()
        {
            if (sprung.Count == 0 && heads.Count == 0)
                return;
            var mover = new GridMover(world, objects);
            foreach (var one in sprung.ToArray())
                if (sprung.ContainsKey(one.Key))
                    StepSpring(mover, one.Key, one.Value);
            foreach (RollingHead head in heads.Values.ToArray())
            {
                if (clock < head.Begins)
                    continue;
                int player = head.Blow.Player;
                if (!RollOn(mover, head))
                    ReturnHead(player);
                else if (clock >= head.TellAt)
                {
                    head.TellAt = clock + MobsEvery;
                    TellEverybody(AboutHead(player, head));
                }
            }
        }

        // Check the floor again each step. A fall can have landed in the head, or a player dug below it.
        private bool RollOn(GridMover mover, RollingHead head)
        {
            if (!mover.IsFree(head.Body))
                return false;
            double far = Math.Min(HeadFar, HeadSpeed * (clock - head.Begins));
            float to = head.From + (float)far * Math.Sign(head.Blow.DirX);
            var targets = WhatHelpersSee(head.Body);
            do
            {
                float across = Math.Clamp(to - head.Body.X, -0.25f, 0.25f);
                Body next = mover.Across(head.Body, across, true, false, out bool wall);
                if (wall || next.Y > head.Lowest + Body.Touch)
                    return false;
                if (!mover.StandsOn(next, Body.Touch, false))
                {
                    next = mover.UpOrDown(next, -1, false, out _);
                    if (!mover.StandsOn(next, Body.Touch, false))
                        return false;
                }
                head.Lowest = Math.Min(head.Lowest, next.Y);
                head.Body = next;
                foreach ((HitTarget target, int enemy, Body body) in targets)
                    if (target.On == HitOn.Mob && body.Overlaps(next.X - 0.5f, next.Y - 0.5f, next.X + 0.5f, next.Y + 0.5f)
                        && MobsThere.Has(target.Number) && !head.Blocked.Contains(enemy))
                    {
                        if (Stopped(target, next))
                            head.Blocked.Add(enemy);
                        else
                            HeadHits(head, target, enemy);
                    }
            } while (Math.Abs(to - head.Body.X) > 0.0001f);
            return clock < head.Begins + HeadFar / HeadSpeed;
        }

        private void HeadHits(RollingHead head, HitTarget target, int enemy)
        {
            HitAnswer answer = Weapons.RoundHit(head.Blow, enemy, clock);
            if (answer.Refusal != HitRefusal.None)
                return;
            int player = head.Blow.Player;
            Hurt(target, player, answer.Damage, head.Body.X, fromY: head.Body.Y, origin: head.Body);
            if (answer.Light > 0)
            {
                GiveLight(player, answer.Light);
                LightWon?.Invoke(player, answer.Light);
            }
        }

        private void ReturnHead(int player)
        {
            if (heads.Remove(player))
                TellEverybody(AboutHead(player, null));
        }

        private void TellAllHeads(Guest guest)
        {
            foreach (var pair in heads)
                if (clock >= pair.Value.Begins)
                    guest.Send(AboutHead(pair.Key, pair.Value));
        }

        private byte[] AboutHead(int player, RollingHead head) => Messages.Write(MessageKind.PondRoll, writer =>
        {
            writer.Write(player);
            writer.Write(head != null);
            if (head == null)
                return;
            writer.Write(head.Blow.Use);
            Messages.Write(writer, head.Body);
            writer.Write(head.Blow.DirX > 0);
            writer.Write(clock);
        });
    }
}
