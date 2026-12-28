using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // The Helpers that walk (#56): the Host steps them and tells everybody, as it does with Mobs.
    public sealed partial class WorldHost
    {
        // After a long pause of the game it goes on by no more than this, in seconds.
        private const double LongestStep = 0.25;

        // Where each was a moment ago, for the kicker sees it late. A new one, or one that turned to steam, begins anew.
        private readonly Dictionary<int, (Helper Helper, byte Steams, Trail Trail)> helperTrails =
            new Dictionary<int, (Helper, byte, Trail)>();

        // What a Helper can go for and hit. None of them waits for a boss that sleeps.
        private List<(HitTarget Target, int Enemy, Body Body)> WhatHelpersSee(Body? from = null) =>
            MobsThere.Ids.Where(mob => !MobsThere[mob].Line.IsLeftAlone).Select(mob => HelperTarget(mob, from))
                .Where(one => one.Body.HasValue).Select(one => (one.Target, one.Body.Value))
                .Concat(bossBodies.Where(one => one.Value.Body.HasValue && bosses[one.Key].Now.Phase == BossPhase.Fighting)
                    .Select(one => (HitTarget.Boss(one.Key), one.Value.Body.Value)))
                .Concat(BodiesOfBosses())
                // The number now: a hit may change whose part something is.
                .Select(one => (one.Item1, EnemyOf(one.Item1), one.Item2)).ToList();

        // Offer one target per Mob, keeping the part for damage and the Mob number for repeats.
        private (HitTarget Target, Body? Body) HelperTarget(int mob, Body? from)
        {
            MobState it = MobsThere[mob];
            Body? body = BodyOf(it);
            byte part = 0;
            if (it.Kind == MobKind.KindShade && from is Body helper && body.HasValue)
            {
                float gap = WeaponHost.Gap(body.Value, helper.X, helper.Y);
                for (byte leg = 1; leg <= 2; leg++)
                {
                    Body foot = KindShade.Part(it, leg).Value;
                    float distance = WeaponHost.Gap(foot, helper.X, helper.Y);
                    if (distance < gap)
                        (gap, part, body) = (distance, leg, foot);
                }
            }
            return (HitTarget.Mob(mob, part), body);
        }

        private void StepHelpers(double passed)
        {
            double dt = Math.Min(passed, LongestStep);
            TendLoads();
            foreach (Helper helper in Weapons.Helpers.All.ToArray())
            {
                if (dt <= 0 || !guests.TryGetValue(helper.Owner, out Guest guest) || !(guest.Seen is Body seen))
                    continue;
                if (helper.Nose != null && StepNose(helper, seen, dt))
                    continue;
                List<(HitTarget Target, int Enemy, Body Body)> near = WhatHelpersSee(helper.Body);
                HelperStep step = helper.Step(world, new HelperOwner(seen, guest.FacesLeft, !guest.Stands),
                    near.Select(one => (one.Enemy, one.Body)).ToList(), clock, dt, ErrandOf(helper, guest, seen),
                    helper.Kind.Many > 1 ? Weapons.Helpers.AllOf(helper.Owner) : null, objects.IsShutDoor, objects);
                Follows(helper, guest, step);
                // Only what can be kicked.
                if (helper.Kind.HitsToBoil > 0)
                    TrailOf(helper);
                foreach ((int enemy, int damage) in step.Hits)
                    HelperHits(near, enemy, helper.Owner, damage, helper.Body, helper.Body.X, helper.Kind.Fetches && !step.Comes,
                        nose: !step.Comes && helper.Nose != null ? helper : null);
            }
        }

        // from: where it is now, for a gate. fromX: the column it came from, for a weak back. bites: it is a mouse's. fromAbove: it fell on it.
        private void HelperHits(List<(HitTarget Target, int Enemy, Body Body)> near, int enemy, int owner, int damage, Body from, float? fromX,
            bool bites = false, bool fromAbove = false, Helper nose = null)
        {
            HitTarget target = near.Find(one => one.Enemy == enemy).Target;
            // An earlier hit may have beaten it.
            if (BodyOf(target, owner) == null || Stopped(target, from))
                return;
            Stack unscrewed = default;
            Spot under = default;
            if (bites && target.On == HitOn.Mob)
            {
                unscrewed = UnscrewedBy(guests[owner], target.Number);
                under = FeetOf(MobsThere[target.Number]);
            }
            var hit = Hurt(target, owner, Weapons.HelperHit(owner, enemy, damage, clock).Damage, fromX, byHelper: true, fromAbove ? float.PositiveInfinity : (float?)null,
                origin: fromAbove ? (Body?)null : from);
            if (nose != null && hit.Damage > 0 && !hit.NewBody && target.On == HitOn.Mob && target.Part == 0)
                Haul(nose, target.Number);
            if (!unscrewed.IsNothing)
                loose.AddFor(owner, unscrewed, under);
        }

        // All the room it was in a moment ago, up to where it is now.
        private Trail TrailOf(Helper helper)
        {
            if (!helperTrails.TryGetValue(helper.Owner, out var was) || was.Helper != helper || was.Steams != helper.Steams)
                helperTrails[helper.Owner] = was = (helper, helper.Steams, new Trail());
            was.Trail.Add(helper.Body, clock);
            return was.Trail;
        }

        // The whole list, for they are few. Where they only walked on, ten times a second is enough.
        private void TellHelpers(Guest guest)
        {
            HelperState[] there = Weapons.Helpers.All.Where(helper => helper.IsOut).Select(HelperState.Of).ToArray();
            HelperState[] told = guest.Helpers;
            if (there.SequenceEqual(told))
                return;
            bool onlyWalked = there.Length == told.Length && there.Zip(told, (now, before) => now.DiffersOnlyInPlace(before)).All(same => same);
            // The Host's own player has no line that could be too full.
            if (onlyWalked && !guest.IsOfTheHost && clock < guest.HelpersNext)
                return;
            guest.Helpers = there;
            guest.HelpersNext = clock + MobsEvery;
            guest.Send(Messages.Write(MessageKind.Helpers, writer =>
            {
                writer.Write(clock);
                writer.Write((byte)there.Length);
                foreach (HelperState helper in there)
                    Messages.Write(writer, helper);
            }));
        }

        // ---- What they ask of one

        // Everybody hears what came of it with the next Tick.
        private void Order(Asked asked, int use, Spot spot) => IsRefused(asked, WeaponAsk.Order, use,
            asked.IsTooFast ? HitRefusal.TooOften : Weapons.Order(asked.Player, use, world, spot, asked.Seen, clock, objects));

        private void Kick(Asked asked, int use, int owner)
        {
            Helper helper = Weapons.Helpers.Of(owner);
            Trail trail = helper?.IsOut == true ? TrailOf(helper) : null;
            HitRefusal refusal = asked.IsTooFast ? HitRefusal.TooOften
                : Weapons.Kick(asked.Player, use, owner, world, clock, trail?.Room(), objects, trail?.Bodies);
            if (IsRefused(asked, WeaponAsk.Kick, use, refusal))
                return;
            // Whoever kicks a friend's Kettle has helped them, and shares in what it beats (TakingPart).
            TakingPart.Helped(asked.Player, owner, clock);
            // The blow of a pull-out took the lamp out of the ground.
            TellWhatStands();
        }
    }
}
