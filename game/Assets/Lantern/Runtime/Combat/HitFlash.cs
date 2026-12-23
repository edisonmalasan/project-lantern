using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Turns something white for a moment on this screen. It is added when first needed. Hits that follow
    /// each other quickly flash softly, so that nothing blinks bright more than three times a second.
    /// </summary>
    public sealed class HitFlash : MonoBehaviour
    {
        private SpriteRenderer white;
        private float until;
        private float brightAt = float.NegativeInfinity;
        private float strength;

        public bool IsFlashing => Time.time < until;

        /// <summary>How many times it has been told to flash.</summary>
        public int Shown { get; private set; }

        /// <summary>How white it is now: 1 is a bright flash, 0 is none.</summary>
        public float Strength => IsFlashing ? strength : 0f;

        public static void Show(GameObject thing)
        {
            if (!thing.TryGetComponent(out HitFlash flash))
                flash = thing.AddComponent<HitFlash>();
            flash.Flash();
        }

        private void Flash()
        {
            CombatSettings settings = CombatSettings.Current;
            Shown++;
            // A hit during a flash only makes it last longer.
            if (!IsFlashing)
            {
                bool bright = Time.time - brightAt >= settings.brightFlashGapSeconds;
                if (bright)
                    brightAt = Time.time;
                strength = bright ? 1f : settings.softFlashStrength;
            }
            until = Time.time + settings.flashSeconds;

            // A figure has many parts and turns them white by itself.
            if (TryGetComponent(out SpiritFigure figure))
            {
                figure.Flinch(this);
                return;
            }

            if (white == null)
            {
                SpriteRenderer body = GetComponentInChildren<SpriteRenderer>();
                if (body == null)
                    return;

                // A white copy on top, so the colour underneath is left alone.
                white = new GameObject("HitFlash").AddComponent<SpriteRenderer>();
                white.transform.SetParent(body.transform, false);
                white.sprite = body.sprite;
                white.sharedMaterial = body.sharedMaterial;
                white.sortingOrder = body.sortingOrder + 2;
            }
            white.color = new Color(1f, 1f, 1f, strength);
            white.enabled = true;
        }

        private void Update()
        {
            if (white != null)
                white.enabled = IsFlashing;
        }
    }
}
