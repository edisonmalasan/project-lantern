using System.Collections.Generic;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// What the attacker alone notices on a hit: a sound (GameSound plays it), sparks where the blade landed (Sparks),
    /// and the pictures of the attacker and the thing hit holding still for a moment on this screen. Only still copies
    /// of the pictures are shown meanwhile; game time, physics, input and the network carry on, so nothing else and no other player is slowed.
    /// </summary>
    public sealed class HitFeedback : MonoBehaviour
    {
        private readonly List<(SpriteRenderer real, SpriteRenderer still)> held = new();
        private double pausedUntil;

        public bool IsPaused => held.Count > 0;

        public int SoundsPlayed { get; private set; }

        /// <summary>GameSound plays a clink each time this goes up.</summary>
        public int ClinksPlayed { get; private set; }

        public void Hit(GameObject target)
        {
            CombatSettings settings = CombatSettings.Current;

            SoundsPlayed++;

            // The real clock, not Time.unscaledTime, which lags behind during a physics step on a slow frame.
            // A second hit during the pause moves the end later; pauses do not add up.
            pausedUntil = Time.realtimeSinceStartupAsDouble + settings.hitPauseSeconds;
            Hold(gameObject);
            Hold(target.TryGetComponent(out Damageable hurt) ? hurt.Picture.gameObject : target);

            Vector2 from = transform.position, at = NearestOn(target, hurt, from);
            Vector2 onwards = at - from;
            Sparks.Of(gameObject).Hit(at, onwards == Vector2.zero ? Vector2.up : onwards);
        }

        /// <summary>The nearest place to the attacker on what was hit, but not on another thing that hangs under it.</summary>
        private static Vector2 NearestOn(GameObject target, Damageable hurt, Vector2 from)
        {
            Vector2 nearest = target.transform.position;
            float least = float.MaxValue;
            foreach (Collider2D part in target.GetComponentsInChildren<Collider2D>())
            {
                if (!part.enabled || part.GetComponentInParent<Damageable>() != hurt)
                    continue;
                Vector2 place = part.ClosestPoint(from);
                float distance = Vector2.Distance(place, from);
                if (distance >= least)
                    continue;
                least = distance;
                nearest = place;
            }
            return nearest;
        }

        /// <summary>The swing met something shielded: a clink and a grey spark there, and nothing holds still.</summary>
        public void Clink(Vector2 where)
        {
            ClinksPlayed++;

            Vector2 back = (Vector2)transform.position - where;
            Sparks.Of(gameObject).Clink(where, back == Vector2.zero ? Vector2.up : back);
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
