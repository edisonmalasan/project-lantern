using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// The inside of the Bell as something a Tether can attach to, once the Clapper is broken and while the
    /// Bell is stuck in the floor. Holding it keeps the Bell down and open (BellBoss). It glows while it can
    /// be got hold of.
    /// </summary>
    public sealed class BellWeakPoint : TetherTarget
    {
        private BellBoss boss;

        private void Awake() => boss = GetComponentInParent<BellBoss>();

        public override bool CanTether => base.CanTether && boss != null && boss.CanPullWeakPoint;

        private void LateUpdate()
        {
            if (glow != null)
                glow.enabled = CanTether;
        }
    }
}
