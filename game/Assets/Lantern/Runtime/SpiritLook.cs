using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Tells this player's Lantern Spirit and a friend's apart on one screen, by shape and by colour. Your own is
    /// drawn as Wick, small and gold with a round lamp and a white arrow head over it; a friend's is drawn as Reed,
    /// tall and green with a long lamp.
    /// </summary>
    public sealed class SpiritLook : MonoBehaviour
    {
        private static readonly Color FriendColour = new Color(0.45f, 0.88f, 0.5f);
        private static readonly Color Marker = new Color(1f, 1f, 1f, 0.9f);
        private const string OwnFigure = "wick", FriendFigure = "reed";
        // Over the lamp of the tallest move.
        private const float MarkerAbove = 1.15f;

        private static Sprite square;

        private SpriteRenderer body;
        private SpiritFigure figure;
        private SpriteRenderer[] marker;
        private Color ownColour;
        private bool own, tintedGhost;

        /// <summary>Whether this screen shows it as this player's own.</summary>
        public bool ShowsOwn => marker != null && marker[0].enabled;

        /// <summary>Whether this screen shows it as a friend's.</summary>
        public bool ShowsFriend => figure != null && figure.Character == FriendFigure;

        internal void Show(bool isOwn)
        {
            if (body == null)
                Build();

            own = isOwn;
            // The plain shape is see-through under the figure. It keeps its colour, which tells the two apart in code.
            Color colour = own ? ownColour : FriendColour;
            body.color = new Color(colour.r, colour.g, colour.b, 0f);
            figure.Show(own ? OwnFigure : FriendFigure);
            foreach (SpriteRenderer bar in marker)
                bar.enabled = own;
        }

        private void Build()
        {
            body = GetComponent<SpriteRenderer>();
            ownColour = body.color;
            figure = gameObject.AddComponent<SpiritFigure>();
            // A small V, pointing down at the player.
            marker = new[]
            {
                Shape("OwnMarker", new Vector2(-0.09f, MarkerAbove), new Vector2(0.27f, 0.09f), -45f, Marker, 3),
                Shape("OwnMarker", new Vector2(0.09f, MarkerAbove), new Vector2(0.27f, 0.09f), 45f, Marker, 3)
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
