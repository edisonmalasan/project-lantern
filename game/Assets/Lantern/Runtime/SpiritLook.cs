using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Tells this player's Lantern Spirit and a friend's apart on one screen, by shape and by colour. Your own
    /// has a small arrow head over it; a friend's is green with a notch cut into its top.
    /// </summary>
    public sealed class SpiritLook : MonoBehaviour
    {
        private static readonly Color FriendColour = new Color(0.45f, 0.88f, 0.5f);
        private static readonly Color Marker = new Color(1f, 1f, 1f, 0.9f);
        // The camera's own background, so that the notch reads as a piece missing.
        private static readonly Color Gap = new Color(0.06f, 0.07f, 0.11f);

        private static Sprite square;

        private SpriteRenderer body, notch;
        private SpriteRenderer[] marker;
        private Color ownColour;
        private bool own, tintedGhost;

        /// <summary>Whether this screen shows it as this player's own.</summary>
        public bool ShowsOwn => marker != null && marker[0].enabled;

        /// <summary>Whether this screen shows it as a friend's.</summary>
        public bool ShowsFriend => notch != null && notch.enabled;

        internal void Show(bool isOwn)
        {
            if (body == null)
                Build();

            own = isOwn;
            body.color = own ? ownColour : FriendColour;
            notch.enabled = !own;
            foreach (SpriteRenderer bar in marker)
                bar.enabled = own;
        }

        private void Build()
        {
            body = GetComponent<SpriteRenderer>();
            ownColour = body.color;
            notch = Shape("Notch", new Vector2(0f, 0.4f), new Vector2(0.3f, 0.3f), 45f, Gap, 1);
            // A small V, pointing down at the player.
            marker = new[]
            {
                Shape("OwnMarker", new Vector2(-0.09f, 0.7f), new Vector2(0.27f, 0.09f), -45f, Marker, 3),
                Shape("OwnMarker", new Vector2(0.09f, 0.7f), new Vector2(0.27f, 0.09f), 45f, Marker, 3)
            };
        }

        // A friend's Ghost is green too. GhostView draws it, the first time this player falls.
        private void LateUpdate()
        {
            if (tintedGhost || own)
                return;

            Transform ghost = transform.Find("GhostShape");
            if (ghost == null)
                return;

            foreach (SpriteRenderer part in ghost.GetComponentsInChildren<SpriteRenderer>(true))
                part.color = new Color(0.7f, 1f, 0.75f, part.color.a);
            tintedGhost = true;
        }

        /// <summary>A part with a position and size in world units.</summary>
        private SpriteRenderer Shape(string name, Vector2 position, Vector2 size, float turned, Color colour, int above)
        {
            var part = new GameObject(name).AddComponent<SpriteRenderer>();
            part.transform.SetParent(transform, false);
            Vector2 scale = transform.lossyScale;
            part.transform.localPosition = position / scale;
            part.transform.localScale = size / scale;
            part.transform.localRotation = Quaternion.Euler(0f, 0f, turned);
            part.sprite = Square;
            part.sharedMaterial = body.sharedMaterial;
            part.color = colour;
            part.sortingOrder = body.sortingOrder + above;
            return part;
        }

        private static Sprite Square => square != null
            ? square
            : square = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 4f);
    }
}
