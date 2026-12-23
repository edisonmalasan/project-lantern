using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Draws the thread of light in place of the plain line of LanternTether: a dark edge, the light in the line's own
    /// colour and width, a white core, a soft glow, and a knot of light where it holds on. The line itself still says
    /// where the thread is; it is only not drawn.
    /// </summary>
    [DefaultExecutionOrder(50)] // After LanternTether has placed the line.
    public sealed class ThreadLook : MonoBehaviour
    {
        // Over the Bell, its rings and the floor, and behind the players.
        private const int Order = 4;
        // The beam's picture is 0.32 units wide, with clear pixels beside it, so that a slanted thread has smooth sides.
        private const float SnapSeconds = 0.16f, KnotRadius = 0.42f, BeamWide = 0.32f;

        private static readonly Color Ink = new(0.04f, 0.07f, 0.11f, 0.85f), Core = new(1f, 1f, 1f, 0.95f);

        private LineRenderer line;
        private Transform holder;
        private SpriteRenderer glow, edge, body, core, knot;
        private float beamLong, age;
        private bool wasOn;

        /// <summary>Whether the thread is drawn now.</summary>
        public bool IsShown => holder != null && holder.gameObject.activeSelf;

        private void Awake()
        {
            line = GetComponent<LineRenderer>();
            line.forceRenderingOff = true;
            Build();
        }

        private void Build()
        {
            Sprite beam = PictureSheet.For("signs")["beam"];
            beamLong = beam.bounds.size.x;
            // Not under the Lantern Spirit: that is scaled, and holds its pictures still for a moment on a hit.
            holder = new GameObject("Thread").transform;
            // Of the same order, so what is nearer to the camera is in front.
            glow = Part("Glow", PictureSheet.For("signs")["beam-glow"], 0.04f);
            edge = Part("Edge", beam, 0.03f);
            knot = Part("Knot", PictureSheet.For("dangers")["glow"], 0.02f);
            body = Part("Body", beam, 0.01f);
            core = Part("Core", beam, 0f);
            holder.gameObject.SetActive(false);
        }

        private SpriteRenderer Part(string name, Sprite sprite, float back)
        {
            var part = new GameObject(name).AddComponent<SpriteRenderer>();
            part.transform.SetParent(holder, false);
            part.transform.localPosition = new Vector3(0f, 0f, back);
            part.sprite = sprite;
            part.sharedMaterial = line.sharedMaterial;
            part.sortingOrder = Order;
            return part;
        }

        private void LateUpdate()
        {
            // The scene it was made in can go while the Lantern Spirit stays.
            if (line.enabled && holder == null)
                Build();
            if (line.enabled && !wasOn)
                age = 0f;
            wasOn = line.enabled;
            if (line.enabled != IsShown)
                holder.gameObject.SetActive(line.enabled);
            if (!line.enabled)
                return;

            Vector2 from = line.GetPosition(0), to = line.GetPosition(1), along = to - from;
            holder.SetPositionAndRotation(from, Quaternion.Euler(0f, 0f, Mathf.Atan2(along.y, along.x) * Mathf.Rad2Deg));

            // It snaps tight: thick at first, then at its own width.
            float snap = 1f - Mathf.Clamp01(age / SnapSeconds);
            age += Time.deltaTime;
            float length = along.magnitude, wide = line.widthMultiplier * (1f + 0.9f * snap * snap);
            Color light = line.startColor;
            Stretch(glow, length, 0.3f + wide * 1.6f, new Color(light.r, light.g, light.b, 0.5f + 0.3f * snap));
            Stretch(edge, length, wide + 0.08f, Ink);
            Stretch(body, length, wide, light);
            Stretch(core, length, wide * 0.4f, Core);
            knot.transform.localPosition = new Vector3(length, 0f, knot.transform.localPosition.z);
            knot.transform.localScale = Vector3.one * (KnotRadius * (1f + 0.8f * snap));
            knot.color = new Color(light.r, light.g, light.b, 0.7f);
        }

        private void Stretch(SpriteRenderer part, float length, float width, Color colour)
        {
            part.transform.localPosition = new Vector3(length / 2f, 0f, part.transform.localPosition.z);
            part.transform.localScale = new Vector3(length / beamLong, width / BeamWide, 1f);
            part.color = colour;
        }

        private void OnDisable()
        {
            wasOn = false;
            if (holder != null)
                holder.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (holder != null)
                Destroy(holder.gameObject);
        }
    }
}
