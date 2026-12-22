namespace Lantern
{
    /// <summary>The boss's own health. A hit counts for more while its weak point is open.</summary>
    public sealed class BellHealth : Damageable
    {
        public override bool TakeHit(int damage, LanternBlade attacker) =>
            base.TakeHit(damage * GetComponent<BellBoss>().DamageMultiplier(attacker), attacker);
    }
}
