using FishNet.Component.Transforming;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Put under a gap, on a trigger collider. A player who falls in is put back on the side they last
    /// stood on. Only that player's own PC moves them (ADR 0001).
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class FallReturn : MonoBehaviour
    {
        [Tooltip("Places to come back to. The one nearest to where the player last stood is used.")]
        [SerializeField] private Transform[] returnPoints;

        private void OnTriggerEnter2D(Collider2D other) => Return(other);

        private void OnTriggerStay2D(Collider2D other) => Return(other);

        private void Return(Collider2D other)
        {
            if (!other.TryGetComponent(out LanternSpirit spirit) || !spirit.IsOwner)
                return;
            // A Ghost does not fall: it may float down here, and floats out again by itself.
            if (spirit.TryGetComponent(out LanternGhost ghost) && ghost.IsGhost)
                return;

            LanternMovement movement = spirit.Movement;
            Vector2 stood = movement.LastGroundedPosition;
            Vector2 best = returnPoints[0].position;
            foreach (Transform point in returnPoints)
                if (Mathf.Abs(point.position.x - stood.x) < Mathf.Abs(best.x - stood.x))
                    best = point.position;

            movement.Teleport(best);
            // So that friends see them appear there, not glide through the floor.
            spirit.GetComponent<NetworkTransform>().Teleport();
        }
    }
}
