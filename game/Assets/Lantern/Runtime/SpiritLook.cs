using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Who a Lantern Spirit is, the same on every screen: the Host's is drawn as Wick, small and gold with a round
    /// lamp, and the Guest's as Reed, tall and green with a long lamp. On each screen a white arrow head hangs over
    /// the one that is this player's own.
    /// </summary>
    public sealed class SpiritLook : MonoBehaviour
    {
        private const string HostFigure = "wick", GuestFigure = "reed";
        private static readonly Color GuestColour = new Color(0.45f, 0.88f, 0.5f);
        // The tip of the arrow head, over the lamp of the tallest move.
        private const float MarkerAbove = 1.12f;

        private SpriteRenderer body, marker;
        private SpiritFigure figure;
        private Color hostColour;

        /// <summary>Whether this screen marks it as this player's own.</summary>
        public bool ShowsOwn => marker != null && marker.enabled;

        internal void Show(bool isOwn, bool isHosts)
        {
            if (body == null)
                Build();

            // The plain shape is see-through under the figure. It keeps its colour, which tells the two apart in code.
            Color colour = isHosts ? hostColour : GuestColour;
            bool drawn = figure.Show(isHosts ? HostFigure : GuestFigure);
            body.color = new Color(colour.r, colour.g, colour.b, drawn ? 0f : 1f);
            marker.enabled = isOwn;
        }

        private void Build()
        {
            body = GetComponent<SpriteRenderer>();
            hostColour = body.color;
            figure = gameObject.AddComponent<SpiritFigure>();

            marker = new GameObject("OwnMarker").AddComponent<SpriteRenderer>();
            marker.transform.SetParent(transform, false);
            // The picture is drawn at the size it has in the world, whatever the size of the Lantern Spirit.
            float scale = transform.lossyScale.y;
            marker.transform.localPosition = new Vector3(0f, MarkerAbove / scale, 0f);
            marker.transform.localScale = Vector3.one / scale;
            marker.sprite = PictureSheet.For("signs")["own-marker"];
            marker.sharedMaterial = body.sharedMaterial;
            marker.sortingOrder = body.sortingOrder + 3;
        }
    }
}
