using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // The falling boot of The Other Boot, the Host's alone: docs/sandbox/ticket-boot.md, section 3.
    public sealed partial class WorldHost
    {
        // One boot on its way down.
        private sealed class Sole
        {
            internal readonly BootShadow Is;
            internal readonly float ToeY;
            // The highest that was in its way as it left. More than its landing where the toe is over the low part of a slope.
            internal readonly float Ground;
            // Which way it moves a lost thing that is right under its middle.
            internal readonly bool FacesLeft;
            // How high it was when somebody last looked, and whether anybody has.
            internal float High;
            internal bool HasBegun;
            // Whom it has met, as Weapons knows them, and what came of those since. A cross lost thing goes by its calm number.
            internal readonly HashSet<int> Met = new HashSet<int>();

            internal Sole(BootShadow it, float toeY, float ground, bool facesLeft)
            {
                Is = it;
                ToeY = toeY;
                Ground = ground;
                FacesLeft = facesLeft;
                High = it.Top;
            }
        }

        /// <summary>
        /// The one blow of this weapon, for whatever plays it again: the boot at its full width comes down over this toe in the
        /// same moment, for this player and with this damage. Nothing of it stays. facesLeft: which way it moves a calm lost
        /// thing that is right under its middle.
        /// </summary>
        public void DropsBoot(int player, float toeX, float toeY, int damage, bool facesLeft = false)
        {
            if (OtherBoot.Shadow(world, objects, toeX, toeY, 0, OtherBoot.Most, clock) is BootShadow it)
                SoleMeets(player, new Sole(it, toeY, it.Landing, facesLeft), it.Landing, damage, () => true);
        }

        // As far down as it is by the Host's clock.
        private void Falls(int player, Kicker one)
        {
            Sole sole = one.Sole;
            bool isDown = one.Boots.At(clock).Falling == null;
            float low = isDown ? sole.Is.Landing : sole.Is.HeightAt(clock);
            if (sole.HasBegun && low >= sole.High)
                return;
            // What was built under it since. What was dug away changes nothing.
            float cover = OtherBoot.Cover(world, objects, sole.Is, sole.ToeY, sole.High);
            bool stops = cover > sole.Ground && cover >= low;
            SoleMeets(player, sole, stops ? cover : low, OtherBoot.DamageOf(sole.Is.Count), () => one.Sole == sole);
            if (stops && one.Sole == sole)
                one.Boots = new Boots(one.Boots.LastUse, one.Boots.Waiting, null);
        }

        // Everything between where the sole was and low. goesOn: a blow may have ended it.
        private void SoleMeets(int player, Sole sole, float low, int damage, Func<bool> goesOn)
        {
            float high = sole.High;
            sole.High = low;
            sole.HasBegun = true;
            var from = new Body((sole.Is.Left + sole.Is.Right) / 2, sole.Is.Top, 0, 0);
            foreach ((HitTarget target, int enemy) in UnderTheSole(sole.Is, high, low))
            {
                if (!goesOn() || !guests.TryGetValue(player, out Guest guest))
                    return;
                // A blow before this one may have beaten it.
                if (!IsUnderSole(target) || !sole.Met.Add(AsALostThing(target) ?? enemy) || Stopped(target, from))
                    continue;
                if (target.On == HitOn.LostThing)
                {
                    Shoves(target.Number, player, from.X, sole.FacesLeft);
                    continue;
                }
                guest.HitLast = (enemy, clock);
                if (target.On == HitOn.Mob && MobsThere[target.Number].Kind == MobKind.FourHump)
                {
                    TellMobHit(target.Number, from, blocked: false);
                    IntoADune(target.Number);
                    continue;
                }
                if (target.On == HitOn.Mob && target.Part == Camel.Buttons && MobsThere[target.Number].Act == MobAct.Tight)
                    StopCamel(target.Number);
                int newest = MobsThere.Newest;
                Hurt(target, player, Weapons.Doors.Raised(enemy, damage, clock), from.X, fromY: from.Y, origin: from);
                // What this blow made of somebody has had its share.
                foreach (int made in MobsThere.Ids.Where(mob => mob > newest))
                    sole.Met.Add(made);
            }
        }

        // The same for a lost thing in every mood: one sweep does not both calm it and move it.
        private int? AsALostThing(HitTarget target) => target.On == HitOn.Mob && crossTwins.TryGetValue(target.Number, out CrossFight fight)
            ? HitTarget.LostThing(fight.Twin).Enemy : (int?)null;

        // One for each body: the part that the sole meets first. Whom it meets first comes first.
        private List<(HitTarget Target, int Enemy)> UnderTheSole(BootShadow sole, float high, float low) =>
            WhatASoleMayMeet().Where(IsUnderSole)
                .Select(target => (Target: target, At: OtherBoot.Meets(sole, high, low, BodyOf(target, NoPlayer).Value)))
                .Where(one => one.At.HasValue)
                .OrderByDescending(one => one.At.Value).ThenBy(one => IsWholeBody(one.Target)).ThenBy(one => one.Target.Part)
                // The number now: a hit may change whose part something is.
                .Select(one => (one.Target, Enemy: EnemyOf(one.Target)))
                .GroupBy(one => one.Enemy).Select(same => same.First()).ToList();

        private IEnumerable<HitTarget> WhatASoleMayMeet()
        {
            foreach (int mob in MobsThere.Ids)
            {
                yield return HitTarget.Mob(mob);
                if (MobsThere[mob].Kind == MobKind.KindShade || MobsThere[mob].Kind == MobKind.PantomimeCamel)
                    for (byte part = 1; part <= 2; part++)
                        yield return HitTarget.Mob(mob, part);
            }
            foreach (int twin in night.TwinIds)
                yield return HitTarget.LostThing(twin);
            foreach (KeyValuePair<int, BossThere> one in bosses)
            {
                yield return HitTarget.Boss(one.Key);
                yield return HitTarget.BossPart(one.Key);
                foreach (int part in one.Value.PartBodies.Keys)
                    yield return HitTarget.BossPart(one.Key, (byte)part);
            }
        }

        // Whether it is there to be hit. A boss that sleeps or waits is not woken, and it ends no Postman's peace: it falls by itself.
        private bool IsUnderSole(HitTarget target) =>
            (!target.IsBoss || BossNow(target.Number)?.Phase == BossPhase.Fighting) && BodyOf(target, NoPlayer) != null
            && !(target.On == HitOn.Mob && MobsThere[target.Number].Act == MobAct.Follows);

        // Not a weak part of one.
        private bool IsWholeBody(HitTarget target) => target.On == HitOn.Boss
            || target.On == HitOn.BossPart && target.Part > 0 && PartAt(target.Number, target.Part)?.Of == null
            || target.On == HitOn.Mob && target.Part == 0 && MobsThere[target.Number].Kind == MobKind.PantomimeCamel;
    }
}
