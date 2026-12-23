using System.Collections.Generic;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// What the attacker alone notices on a hit: a sound (GameSound plays it), and the pictures of the attacker and the thing hit
    /// holding still for a moment on this screen. Only still copies of the pictures are shown meanwhile; game
    /// time, physics, input and the network carry on, so nothing else and no other player is slowed.
    /// </summary>
    public sealed class HitFeedback : MonoBehaviour
    {
        // How long the grey spark of a clink is seen.
        private const float SparkSeconds = 0.12f;

        private static Sprite square;

        private readonly List<(SpriteRenderer real, SpriteRenderer still)> held = new();
        private double pausedUntil;

        public bool IsPaused => held.Count > 0;

        public int SoundsPlayed { get; private set; }

        /// <summary>GameSound plays a clink each time this goes up.</summary>
        public int ClinksPlayed { get; private set; }

        // Entering Play mode does not reset static fields.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastRun()
        {
            square = null;
        }

        public void Hit(GameObject target)
        {
            CombatSettings settings = CombatSettings.Current;

            SoundsPlayed++;

            // The real clock, not Time.unscaledTime, which lags behind during a physics step on a slow frame.
            // A second hit during the pause moves the end later; pauses do not add up.
            pausedUntil = Time.realtimeSinceStartupAsDouble + settings.hitPauseSeconds;
            Hold(gameObject);
            Hold(target.TryGetComponent(out Damageable hurt) ? hurt.Picture.gameObject : target);
        }

        /// <summary>The swing met something shielded: a clink and a grey spark there, and nothing holds still.</summary>
        public void Clink(Vector2 where)
        {
            ClinksPlayed++;

            var spark = new GameObject("ClinkSpark");
            spark.transform.position = where;
            Material material = TryGetComponent(out SpriteRenderer body) ? body.sharedMaterial : null;
            if (square == null)
                square = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 4f);
            for (int i = 0; i < 3; i++)
            {
                var bar = new GameObject("Bar").AddComponent<SpriteRenderer>();
                bar.transform.SetParent(spark.transform, false);
                bar.transform.localRotation = Quaternion.Euler(0f, 0f, 15f + 60f * i);
                bar.transform.localScale = new Vector3(0.7f, 0.08f, 1f);
                bar.sprite = square;
                if (material != null)
                    bar.sharedMaterial = material;
                bar.color = new Color(0.75f, 0.77f, 0.8f);
                bar.sortingOrder = 20;
            }
            Destroy(spark, SparkSeconds);
        }

        /// <summary>Shows a still copy of each picture in place of the real one.</summary>
        private void Hold(GameObject thing)
        {
            thing.TryGetComponent(out SpiritFigure figure);
            foreach (SpriteRenderer real in thing.GetComponentsInChildren<SpriteRenderer>())
            {
                // One already held is hidden this way. A figure has many parts and holds them still by itself.
                if (!real.enabled || real.forceRenderingOff || (figure != null && figure.Draws(real)))
                    continue;

                var still = new GameObject("Held picture").AddComponent<SpriteRenderer>();
                still.transform.SetPositionAndRotation(real.transform.position, real.transform.rotation);
                still.transform.localScale = real.transform.lossyScale;
                still.sprite = real.sprite;
                still.sharedMaterial = real.sharedMaterial;
                still.color = real.color;
                still.flipX = real.flipX;
                still.flipY = real.flipY;
                still.sortingLayerID = real.sortingLayerID;
                still.sortingOrder = real.sortingOrder;

                real.forceRenderingOff = true;
                held.Add((real, still));
            }
        }

        private void LateUpdate()
        {
            if (held.Count > 0 && Time.realtimeSinceStartupAsDouble >= pausedUntil)
                LetGo();
        }

        private void OnDisable() => LetGo();

        private void LetGo()
        {
            foreach ((SpriteRenderer real, SpriteRenderer still) in held)
            {
                if (real != null)
                    real.forceRenderingOff = false;
                if (still != null)
                    Destroy(still.gameObject);
            }
            held.Clear();
        }
    }
}
