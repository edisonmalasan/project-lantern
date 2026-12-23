using UnityEngine;

namespace Lantern
{
    /// <summary>The boss's own health. A hit counts for more while its weak point is open.</summary>
    public sealed class BellHealth : Damageable
    {
        // The bell and its Clapper. Rings, waves and warnings are drawn beside it and go on moving.
        public override Transform Picture => transform.Find("Bell");

        public override bool TakeHit(int damage, LanternBlade attacker) =>
            base.TakeHit(damage * GetComponent<BellBoss>().DamageMultiplier(attacker), attacker);
    }
}
