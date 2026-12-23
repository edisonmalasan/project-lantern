namespace Lantern
{
    /// <summary>
    /// The Snare as something the blade can break. It sits on the held player and can only be hurt while there
    /// is one, and never by that player: the friend has to do it.
    /// </summary>
    public sealed class SnareHealth : Damageable
    {
        // While nobody is held it waits, unseen, at the foot of the Bell.
        public override bool Clinks => false;

        public override bool CanBeHurtBy(LanternBlade attacker)
        {
            var held = GetComponentInParent<BellBoss>().Snared;
            if (attacker != null && held != null && attacker.gameObject == held.gameObject)
                return false;

            return base.CanBeHurtBy(attacker);
        }
    }
}
