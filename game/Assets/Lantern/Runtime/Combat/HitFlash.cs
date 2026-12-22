using UnityEngine;

namespace Lantern
{
    /// <summary>Turns something white for a moment on this screen. It is added when first needed.</summary>
    public sealed class HitFlash : MonoBehaviour
    {
        private SpriteRenderer white;
        private float until;

        public bool IsFlashing => Time.time < until;

        public static void Show(GameObject thing)
        {
            if (!thing.TryGetComponent(out HitFlash flash))
                flash = thing.AddComponent<HitFlash>();
            flash.Flash();
        }

        private void Flash()
        {
            until = Time.time + CombatSettings.Current.flashSeconds;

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
            white.enabled = true;
        }

        private void Update()
        {
            if (white != null)
                white.enabled = IsFlashing;
        }
    }
}
