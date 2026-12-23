using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// A friend as something a Tether can attach to. Every Lantern Spirit adds one to itself. It also is the
    /// friend's glow: brighter and inside the same turning ring as a hook when they would be chosen, and lit on their
    /// own screen while they are held.
    /// </summary>
    public sealed class FriendTarget : TetherTarget
    {
        /// <summary>No hook or other target in a room uses a negative number.</summary>
        public const int FriendNumber = -1;

        // The pictures of the glow and the ring are 1 and 0.54 units from the middle to the edge.
        private const float GlowRadius = 0.9f, GlowAlpha = 0.34f, RingRadius = 0.78f, RingTurns = 20f;
        // The middle of the drawn figure, from the middle of its body.
        private const float Middle = 0.2f;

        private SpriteRenderer ring;

        public LanternTether Friend { get; private set; }

        public override bool CanTether => base.CanTether && Friend != null && Friend.IsSpawned && Friend.CanBeHeld;

        /// <summary>True while the glow shows.</summary>
        public bool IsGlowing => glow != null && glow.enabled;

        internal void Belongs(LanternTether friend)
        {
            Friend = friend;
            Number = FriendNumber;

            glow = Behind("Tether glow", PictureSheet.For("dangers")["glow"], GlowRadius);
            Color colour = friend.Settings.lineColor;
            glow.color = new Color(colour.r, colour.g, colour.b, GlowAlpha);
            ring = Behind("Tether ring", PictureSheet.For("signs")["hook-ring"], RingRadius / 0.54f);
        }

        /// <summary>A picture behind the friend. size: how many times larger than it was drawn.</summary>
        private SpriteRenderer Behind(string called, Sprite picture, float size)
        {
            var body = Friend.GetComponent<SpriteRenderer>();
            var part = new GameObject(called).AddComponent<SpriteRenderer>();
            float unscale = 1f / transform.lossyScale.y;
            part.transform.SetParent(transform, false);
            // It has the same order as a Slam's wave, so it is a little further from the camera, behind it.
            part.transform.localPosition = new Vector3(0f, Middle * unscale, 0.02f);
            part.transform.localScale = Vector3.one * (size * unscale);
            part.sprite = picture;
            part.sharedMaterial = body.sharedMaterial;
            part.sortingOrder = body.sortingOrder - 1;
            part.enabled = false;
            return part;
        }

        private void LateUpdate()
        {
            if (glow == null)
                return;

            glow.enabled = IsHighlighted || (Friend.IsOwner && Friend.IsHeld);
            ring.enabled = IsHighlighted;
            ring.transform.localRotation = Quaternion.Euler(0f, 0f, -RingTurns * Time.time);
        }
    }
}
