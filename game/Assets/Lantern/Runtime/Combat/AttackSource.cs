using FishNet.Object;

namespace Lantern
{
    /// <summary>
    /// Something whose attacks hurt Lantern Spirits: the training dummy, and later the boss.
    /// The Host numbers each attack and tells everyone; each player's PC then decides whether the attack
    /// touched its own Lantern Spirit and calls LanternVitals.Touched with that number.
    /// Numbers only ever go up: each one hurts a player once.
    /// </summary>
    public abstract class AttackSource : NetworkBehaviour
    {
        /// <summary>Host: what this attack costs. False if there is no such attack now, so the report is ignored.</summary>
        public abstract bool TryGetDamage(int attack, out int damage);
    }
}
