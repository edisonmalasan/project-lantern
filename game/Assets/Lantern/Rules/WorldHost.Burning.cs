using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // Burning, one of the lasting effects, and the stuck flames that leap (#82).
    public sealed partial class WorldHost
    {
        private readonly Fires fires = new Fires();
        private readonly List<FlameLeap> leaps = new List<FlameLeap>();
        private BossFire[] bossFiresTold = Array.Empty<BossFire>();

        /// <summary>
        /// Fire took so much of this Mob, by that player's doing, or nobody's if they have left. It is no hit: it knocks, pushes
        /// and rings nothing. Its health is less already; if it is 0, it is beaten right after this.
        /// </summary>
        public event Action<int, int?, int> MobBurnt;

        /// <summary>
        /// The same of a boss, or of a body of his that has its own health. His own code takes it off and says so with SetBoss.
        /// Nobody Home is different: the Host has taken it off already, and this only tells.
        /// </summary>
        public event Action<HitTarget, int?, int> BossBurnt;

        /// <summary>
        /// Something that a lasting effect ends, such as water: this Mob or boss burns no longer.
        /// </summary>
        public void PutOut(HitTarget target)
        {
            HitTarget body = WhatBurns(target);
            fires.Out(body);
            if (body.On == HitOn.Mob && MobsThere.Has(body.Number))
                MobsThere.Change(body.Number, MobsThere[body.Number].Under(MobsThere[body.Number].Lasting.Burning(0, 0)));
        }

        // A bulge is the body it is in, and a boss burns as a whole, whichever of him was hit.
        private HitTarget WhatBurns(HitTarget target)
        {
            HitTarget body = BodyWith(target);
            return body.On == HitOn.BossPart && body.Part == 0 ? HitTarget.Boss(body.Number) : body;
        }

        private bool CanBurn(HitTarget body)
        {
            switch (body.On)
            {
                case HitOn.Mob:
                    return MobsThere.Has(body.Number) && MobsThere[body.Number].Health > 0 && MobsThere[body.Number].Act != MobAct.Thing
                        && MobsThere[body.Number].Act != MobAct.Flag;
                case HitOn.Snare:
                    return false;
                default:
                    return StillFights(body);
            }
        }

        // What WhatBurns said before the blow. That blow may have beaten it.
        private void SetAlight(HitTarget body, int player, Burn burn)
        {
            if (!CanBurn(body))
                return;
            if (IsStuck(body))
                burn = burn.OnTheStuck;
            if (body.IsBoss)
                burn = burn.OnABoss;
            if (fires.Light(body, player, burn, clock) && body.On == HitOn.Mob)
                MobsThere.Change(body.Number, MobsThere[body.Number].Under(MobsThere[body.Number].Lasting.Burning(clock + burn.Lasts, player)));
        }

        private void StepFires()
        {
            foreach ((HitTarget body, int? owner, int damage) in fires.Step(clock))
            {
                // One before it may have ended the fight.
                if (!CanBurn(body))
                    PutOut(body);
                else if (body.IsBoss)
                {
                    if (IsHome(body))
                        HurtsHome(damage);
                    BossBurnt?.Invoke(body, owner, damage);
                }
                else
                    Burns(body.Number, owner, damage);
            }
            TellBossFires();
        }

        private void Burns(int mob, int? owner, int damage)
        {
            MobState it = MobsThere[mob];
            MobsThere.Change(mob, it.Taking(damage, clock));
            if (owner is int player)
                TakingPart.Hit(mob, player);
            MobBurnt?.Invoke(mob, owner, damage);
            if (MobsThere.Has(mob) && MobsThere[mob].Health == 0)
                MobBeaten(mob, TakingPart.Of(mob, clock), Rolls, Luck, CoinsBehind(mob));
            else if (MobsThere.Has(mob))
                SplitCamel(mob);
        }

        // ---- The flames that leap

        private void HitFlame(Asked asked, int use, Spot spot, CellSide side)
        {
            HitRefusal refusal = asked.IsTooFast ? HitRefusal.TooOften : Weapons.HitFlame(asked.Player, use, world, spot, side, clock, objects);
            if (IsRefused(asked, WeaponAsk.HitFlame, use, refusal))
                return;
            StuckFlame flame = Weapons.Flames.Of(world, spot, side, clock).Value;
            (float x, float y) = flame.Middle(world);
            List<(HitTarget Target, int Enemy, Body Body)> there = WhatHelpersSee();
            // With nobody there it only flickers.
            if (!(FlameLeap.Nearest(world, x, y, EnemiesNow(there)) is int enemy))
                return;
            int player = flame.OwnerHasLeft ? asked.Player : flame.Player;
            // As whoever kicks a friend's Kettle.
            if (player != asked.Player)
                TakingPart.Helped(asked.Player, player, clock);
            Weapons.UseUp(asked.Player, use);
            Weapons.Flames.Remove(spot, side);
            leaps.Add(new FlameLeap(player, x, y, enemy, clock));
            var leaping = new LeapingFlame(x, y, there.Find(one => one.Enemy == enemy).Target, player, clock);
            // First that it is gone from there.
            TellWhatStands();
            TellEverybody(Messages.Write(MessageKind.FlameLeaps, writer => Messages.Write(writer, leaping)));
        }

        private void StepLeaps()
        {
            foreach (FlameLeap leap in leaps.ToArray())
            {
                List<(HitTarget Target, int Enemy, Body Body)> there = WhatHelpersSee();
                if (leap.Step(world, EnemiesNow(there), clock) is int enemy)
                    Lands(leap, there.Find(one => one.Enemy == enemy).Target, enemy);
            }
            leaps.RemoveAll(leap => leap.IsOver);
        }

        private void Lands(FlameLeap leap, HitTarget target, int enemy)
        {
            // What its gate stops is lost.
            var leapsFrom = new Body(leap.X, leap.Y, 0, 0);
            if (Stopped(target, leapsFrom))
                return;
            HitTarget burns = WhatBurns(target);
            if (Hurt(target, leap.Player, Weapons.Doors.Raised(enemy, FlameLeap.Damage, clock), leap.FromX, origin: leapsFrom).NewBody)
                return;
            SetAlight(burns, leap.Player, Burn.Candle);
        }

        // ---- What goes out

        // The whole list, if anything of it changed: they are few.
        private void TellBossFires()
        {
            BossFire[] now = fires.OnBosses();
            if (now.SequenceEqual(bossFiresTold))
                return;
            bossFiresTold = now;
            TellEverybody(AboutBossFires());
        }

        private byte[] AboutBossFires() => Messages.Write(MessageKind.BossFires, writer =>
        {
            writer.Write((byte)bossFiresTold.Length);
            foreach (BossFire fire in bossFiresTold)
                Messages.Write(writer, fire);
        });
    }
}
