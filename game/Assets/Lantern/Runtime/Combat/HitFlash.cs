using UnityEngine;

namespace Lantern
{
    /// <summary>A drawn thing of many parts, which shows a hit by itself.</summary>
    public interface IShowsHits
    {
        /// <summary>It was hit: it turns as white as this says, for as long as this says.</summary>
        void Flinch(HitFlash how);
    }

    /// <summary>
    /// Turns something white for a moment on this screen. It is added when first needed. Hits that follow
    /// each other quickly flash softly, so that nothing blinks bright more than three times a second.
    /// </summary>
    public sealed class HitFlash : MonoBehaviour
    {
        private SpriteRenderer white;
        private Material material;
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

            if (TryGetComponent(out IShowsHits drawn))
            {
                drawn.Flinch(this);
                return;
            }

            if (white == null)
            {
                SpriteRenderer body = FirstSeen();
                if (body == null)
                    return;

                // A white copy on top, so the colour underneath is left alone.
                white = new GameObject("HitFlash").AddComponent<SpriteRenderer>();
                white.transform.SetParent(body.transform, false);
                white.sprite = body.sprite;
                // Turns a drawing white as well as a plain shape.
                white.sharedMaterial = material = SpiritPictures.NewMaterial(body.sharedMaterial);
                material.SetFloat("_Flash", 1f);
                white.sortingOrder = body.sortingOrder + 2;
            }
            white.color = new Color(1f, 1f, 1f, strength);
            white.enabled = true;
        }

        // Some things keep a see-through shape for the code, and are drawn by a child.
        private SpriteRenderer FirstSeen()
        {
            foreach (SpriteRenderer part in GetComponentsInChildren<SpriteRenderer>())
                if (part.enabled && part.color.a > 0f)
                    return part;
            return null;
        }

        private void Update()
        {
            if (white != null)
                white.enabled = IsFlashing;
        }

        private void OnDestroy() => Destroy(material);
    }
}
