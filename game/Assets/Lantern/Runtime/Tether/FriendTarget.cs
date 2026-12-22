using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// A friend as something a Tether can attach to. Every Lantern Spirit adds one to itself. It also is the
    /// friend's glow: brighter when they would be chosen, and lit on their own screen while they are held.
    /// </summary>
    public sealed class FriendTarget : TetherTarget
    {
        /// <summary>No hook or other target in a room uses a negative number.</summary>
        public const int FriendNumber = -1;

        private const float GlowSize = 1.8f;
        private const float GlowAlpha = 0.3f;

        public LanternTether Friend { get; private set; }

        public override bool CanTether => base.CanTether && Friend != null && Friend.IsSpawned && Friend.CanBeHeld;

        /// <summary>True while the glow shows.</summary>
        public bool IsGlowing => glow != null && glow.enabled;

        internal void Belongs(LanternTether friend)
        {
            Friend = friend;
            Number = FriendNumber;

            // A larger, faint copy of the spirit behind it, so no picture file is needed.
            var body = friend.GetComponent<SpriteRenderer>();
            glow = new GameObject("Tether glow").AddComponent<SpriteRenderer>();
            glow.transform.SetParent(transform, false);
            glow.transform.localScale = Vector3.one * GlowSize;
            glow.sprite = body.sprite;
            glow.sharedMaterial = body.sharedMaterial;
            glow.sortingOrder = body.sortingOrder - 1;
            Color colour = friend.Settings.lineColor;
            glow.color = new Color(colour.r, colour.g, colour.b, GlowAlpha);
            glow.enabled = false;
        }

        private void LateUpdate()
        {
            if (glow != null)
                glow.enabled = IsHighlighted || (Friend.IsOwner && Friend.IsHeld);
        }
    }
}
