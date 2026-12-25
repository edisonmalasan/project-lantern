using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // Stuck, one of the lasting effects: docs/sandbox/weapons-and-rarity.md. So far only Mobs and bosses can be.
    public sealed partial class WorldHost
    {
        private const double StuckFor = 3;
        // A boss feels every lasting effect for half the time.
        private const double BossStuckFor = StuckFor / 2;

        /// <summary>
        /// Until then this body of a boss is Stuck: it does not go, hop or fly on, but it can attack. The boss's own code sees
        /// to it. The second is the number of its BossPart, 0 for the boss himself; never a bulge, but the body it is in.
        /// A Mob's is in MobState.StuckUntil.
        /// </summary>
        public event Action<int, byte, double> BossSticks;

        // Until when each body of a boss is Stuck, by HitTarget.Enemy.
        private readonly Dictionary<int, double> bossesStuck = new Dictionary<int, double>();

        private void HoldFast(HitTarget target)
        {
            int enemy = target.Enemy;
            // The blow may have beaten it.
            if (!MobStops.MayStop(enemy, clock) || (target.IsBoss ? !StillFights(target)
                : target.On != HitOn.Mob || !MobsThere.Has(enemy) || !WallJelly.CanBeStopped(world, MobsThere[enemy])))
                return;
            double until = clock + (target.IsBoss ? BossStuckFor : StuckFor);
            MobStops.Stops(enemy, until);
            if (target.IsBoss)
            {
                bossesStuck[enemy] = until;
                BossSticks?.Invoke(target.Number, target.Part, until);
            }
            else
                MobsThere.Change(enemy, MobsThere[enemy].Stuck(until));
        }

        private bool IsStuck(HitTarget body) => body.IsBoss
            ? bossesStuck.TryGetValue(body.Enemy, out double until) && clock < until
            : MobsThere[body.Number].IsStuck(clock);

        // This body of a boss is gone, or his fight is over: whoever gets its number was never stopped.
        private void ForgetStop(HitTarget body)
        {
            MobStops.Gone(body.Enemy);
            jars.Gone(body);
            bossesStuck.Remove(body.Enemy);
        }

        private bool StillFights(HitTarget body) => bosses.TryGetValue(body.Number, out BossThere there)
            && there.Now.Phase == BossPhase.Fighting && (body.Part == 0 || there.Parts.Any(part => part.Number == body.Part));

        // A thread has pulled it. Nothing if it was not Stuck.
        private void ComeLoose(int mob)
        {
            if (!MobsThere[mob].IsStuck(clock))
                return;
            MobStops.Stops(mob, clock);
            MobsThere.Change(mob, MobsThere[mob].Stuck(0));
        }
    }
}
