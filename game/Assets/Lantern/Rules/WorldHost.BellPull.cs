using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // Two who pulled together (#80): the lamps they share flash once more, by the Host's word alone.
    public sealed partial class WorldHost
    {
        private void FlashLamps()
        {
            foreach (PullFlash flash in Weapons.FlashesDue(clock))
            {
                if (!guests.TryGetValue(flash.Player, out Guest owner))
                    continue;
                // One that has been taken away since does not flash.
                PullLamp[] lamps = BellPull.Lit(objects).Where(lamp => flash.Lamps.Contains(lamp.Spot)).ToArray();
                // Nobody aimed it: like a Helper it passes over what those leave alone, and a boss that still waits.
                // A boss and what is on him are one.
                var struck = new HashSet<int>();
                // Those whom only a gate kept it from, and from where. Said once, and not of whom another lamp or leg reached.
                var stopped = new Dictionary<int, (int Mob, Body From)>();
                foreach ((HitTarget target, int enemy, Body _) in WhatHelpersSee().SelectMany(WithLegs).ToList())
                {
                    // A blow before this one may have beaten it.
                    if (struck.Contains(enemy) || !(BodyOf(target, flash.Player) is Body body))
                        continue;
                    IEnumerable<PullLamp> open = target.On == HitOn.Mob
                        ? lamps.Where(lamp => !IsGuarded(target.Number, new Body(lamp.X, lamp.Y, 0, 0)))
                        : lamps;
                    if (!(BellPull.Striking(world, open, body) is PullLamp by))
                    {
                        if (target.On == HitOn.Mob && BellPull.Striking(world, lamps, body) is PullLamp unopened)
                            stopped[enemy] = (target.Number, new Body(unopened.X, unopened.Y, 0, 0));
                        continue;
                    }
                    struck.Add(enemy);
                    owner.HitLast = (enemy, clock);
                    Hurt(target, flash.Player, Weapons.Doors.Raised(enemy, BellPull.FlashDamage, clock), by.X, fromY: by.Y,
                        origin: new Body(by.X, by.Y, 0, 0));
                }
                foreach (var one in stopped.Where(shut => !struck.Contains(shut.Key)))
                    TellMobHit(one.Value.Mob, one.Value.From, blocked: true);
            }
        }

        // The legs of a Kind Shade after its head: a lamp on the ground may reach only those.
        private IEnumerable<(HitTarget Target, int Enemy, Body Body)> WithLegs((HitTarget Target, int Enemy, Body Body) one)
        {
            yield return one;
            if (one.Target.On != HitOn.Mob || MobsThere[one.Target.Number].Kind != MobKind.KindShade)
                yield break;
            for (byte leg = 1; leg <= 2; leg++)
                yield return (HitTarget.Mob(one.Target.Number, leg), one.Enemy, KindShade.Part(MobsThere[one.Target.Number], leg).Value);
        }
    }
}
