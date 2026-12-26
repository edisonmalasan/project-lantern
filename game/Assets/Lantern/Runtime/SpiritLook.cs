using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Who a Lantern Spirit is, the same on every screen: the Host's is drawn as Wick, small with a round mask and a
    /// gold fire, and the Guest's as Reed, tall with a long mask and a green fire (SpiritIdentity). On each screen a
    /// white arrow head hangs over the one that is this player's own.
    /// </summary>
    public sealed class SpiritLook : MonoBehaviour
    {
        private static readonly Color GuestColour = new Color(0.45f, 0.88f, 0.5f);
        // Where the tip of the arrow head is over a Ghost or a plain shape, under the bar of a revive.
        private const float MarkerAbove = 1.12f;
        // And how far it stays above the top of a living player's fire.
        private const float MarkerClear = 0.08f;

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
            bool drawn = figure.Show(SpiritIdentity.FaceOf(isHosts));
            body.color = new Color(colour.r, colour.g, colour.b, drawn ? 0f : 1f);
            marker.enabled = isOwn;
        }

        // The arrow head stands still just above the full height of the fire, which differs from flame to flame.
        private void LateUpdate()
        {
            if (marker == null || !marker.enabled)
                return;
            float above = figure.IsShown && !figure.IsGhost ? figure.Crown + MarkerClear : MarkerAbove;
            marker.transform.localPosition = new Vector3(0f, above / transform.lossyScale.y, 0f);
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
