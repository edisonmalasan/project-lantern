using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// What a screen shows of falling, in plain shapes: the Ghost, the bar of a revive, the ring of a shove,
    /// and on the owner's screen the fade to black. It decides nothing.
    /// </summary>
    public sealed class GhostView : MonoBehaviour
    {
        private const int RingDots = 12;
        // The bar is over the arrow head that SpiritLook puts over your own.
        private const float BarWidth = 1.6f, BarHeight = 0.22f, BarAbove = 1.5f;

        private static Sprite square;

        private LanternGhost ghost;
        private SpriteRenderer body;
        private GameObject shape, bar, ring;
        private Transform fill;
        private float fadeTarget, fadeSeconds, shoveShownAt;

        /// <summary>Whether this screen shows a Ghost in place of the living Lantern Spirit.</summary>
        public bool ShowsGhost => shape != null && shape.activeSelf;

        /// <summary>How far the revive bar is filled on this screen, or 0 while there is no bar.</summary>
        public float BarFill => bar != null && bar.activeSelf ? fill.lossyScale.x / BarWidth : 0f;

        public bool IsShowingShove => ring != null && ring.activeSelf;

        /// <summary>How black this screen is, from 0 to 1.</summary>
        public float Black { get; private set; }

        /// <summary>The screen is going black, or is black, and waits to be told that everyone is back.</summary>
        public bool IsFadingOut => fadeTarget > 0f;

        private static FallSettings Settings => FallSettings.Current;

        private void Awake()
        {
            ghost = GetComponent<LanternGhost>();
            body = GetComponent<SpriteRenderer>();
        }

        public void FadeTo(float black, float seconds)
        {
            fadeTarget = black;
            fadeSeconds = seconds;
        }

        public void ShowShove()
        {
            if (ring == null)
            {
                ring = Child("ShoveRing", transform);
                for (int i = 0; i < RingDots; i++)
                    Shape(ring.transform, body.sprite, new Color(0.8f, 0.95f, 1f, 0.9f), 1);
            }
            shoveShownAt = Time.unscaledTime;
            ring.SetActive(true);
            GrowRing();
        }

        // When the player leaves, so no screen is left black. Update puts the shapes right if it appears again.
        private void OnDisable() => fadeTarget = Black = 0f;

        private void Update()
        {
            // Real time: the fade ends even if something stops the game's own clock.
            Black = fadeSeconds > 0f
                ? Mathf.MoveTowards(Black, fadeTarget, Time.unscaledDeltaTime / fadeSeconds)
                : fadeTarget;

            bool isGhost = ghost.IsSpawned && ghost.IsGhost;
            if (isGhost != ShowsGhost)
                Show(isGhost);
            DrawBar(isGhost ? ghost.ReviveProgress : 0f);
            if (IsShowingShove)
                GrowRing();
        }

        /// <summary>A small head under a flat halo, with a tail of diamonds: a different outline, not only a different colour.</summary>
        private void Show(bool isGhost)
        {
            if (shape == null)
            {
                if (!isGhost)
                    return;

                shape = Child("GhostShape", transform);
                var pale = new Color(0.75f, 0.9f, 1f, 0.55f);
                Part(body.sprite, pale, new Vector2(0f, 0.12f), new Vector2(0.7f, 0.7f), 0f);
                Part(Square, pale, new Vector2(0f, 0.66f), new Vector2(0.8f, 0.1f), 0f);
                Part(Square, pale, new Vector2(0f, -0.36f), new Vector2(0.3f, 0.3f), 45f);
                Part(Square, pale, new Vector2(0.1f, -0.66f), new Vector2(0.2f, 0.2f), 45f);
                Part(Square, pale, new Vector2(-0.04f, -0.9f), new Vector2(0.12f, 0.12f), 45f);
            }
            shape.SetActive(isGhost);
            body.enabled = !isGhost;
        }

        private void DrawBar(float progress)
        {
            if (progress <= 0f)
            {
                if (bar != null)
                    bar.SetActive(false);
                return;
            }

            if (bar == null)
            {
                bar = Child("ReviveBar", transform);
                bar.transform.localPosition = new Vector3(0f, BarAbove / transform.lossyScale.y, 0f);
                SpriteRenderer back = Shape(bar.transform, Square, new Color(0f, 0f, 0f, 0.8f), 3);
                back.transform.localScale = Unscaled(new Vector2(BarWidth + 0.1f, BarHeight + 0.1f));
                fill = Shape(bar.transform, Square, Color.white, 4).transform;
            }
            bar.SetActive(true);
            // Grows from the left edge, so its length tells how far the revive is.
            fill.localScale = Unscaled(new Vector2(BarWidth * progress, BarHeight));
            fill.localPosition = new Vector3(-BarWidth * (1f - progress) / 2f / transform.lossyScale.x, 0f, 0f);
        }

        private void GrowRing()
        {
            float done = (Time.unscaledTime - shoveShownAt) / Settings.shoveShowSeconds;
            if (done >= 1f)
            {
                ring.SetActive(false);
                return;
            }

            float radius = Mathf.Lerp(0.3f, Settings.shoveRadius, done);
            for (int i = 0; i < RingDots; i++)
            {
                float angle = 2f * Mathf.PI * i / RingDots;
                Transform dot = ring.transform.GetChild(i);
                dot.localPosition = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius / transform.lossyScale;
                dot.localScale = Unscaled(new Vector2(0.25f, 0.25f));
            }
        }

        private void OnGUI()
        {
            if (Black <= 0f)
                return;

            // In front of the health display.
            GUI.depth = -100;
            GUI.color = new Color(0f, 0f, 0f, Black);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        private static Sprite Square => square != null
            ? square
            : square = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 4f);

        private static GameObject Child(string name, Transform parent)
        {
            var child = new GameObject(name);
            child.transform.SetParent(parent, false);
            return child;
        }

        private SpriteRenderer Shape(Transform parent, Sprite sprite, Color colour, int above)
        {
            SpriteRenderer drawn = Child("Shape", parent).AddComponent<SpriteRenderer>();
            drawn.sprite = sprite;
            drawn.sharedMaterial = body.sharedMaterial;
            drawn.color = colour;
            drawn.sortingOrder = body.sortingOrder + above;
            return drawn;
        }

        private void Part(Sprite sprite, Color colour, Vector2 position, Vector2 size, float turned)
        {
            Transform part = Shape(shape.transform, sprite, colour, 0).transform;
            part.localPosition = position;
            part.localScale = size;
            part.localRotation = Quaternion.Euler(0f, 0f, turned);
        }

        /// <summary>A size in world units, as a scale under the Lantern Spirit's own.</summary>
        private Vector3 Unscaled(Vector2 size)
        {
            Vector2 scale = transform.lossyScale;
            return new Vector3(size.x / scale.x, size.y / scale.y, 1f);
        }
    }
}
