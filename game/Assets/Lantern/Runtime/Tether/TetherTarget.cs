using System.Collections.Generic;
using FishNet.Object;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Something a Tether can attach to. Put it on a glowing hook, or on anything with a NetworkObject
    /// that moves. It is found on both PCs by the NetworkObject it belongs to (none for a hook that is
    /// part of the room) and its number.
    /// </summary>
    public class TetherTarget : MonoBehaviour
    {
        private const float HighlightSize = 1.5f;
        private const float HighlightAlpha = 2.5f;

        private static readonly List<TetherTarget> all = new();

        [Tooltip("Tells targets apart on both PCs. No two in the room, or on one object, may share a number.")]
        [SerializeField] private int number;
        [Tooltip("Optional soft shape around the target, brightened when it would be chosen.")]
        [SerializeField] protected SpriteRenderer glow;

        private Vector3 glowScale;
        private Color glowColor;

        /// <summary>Every target that currently exists.</summary>
        public static IReadOnlyList<TetherTarget> All => all;

        public int Number
        {
            get => number;
            set => number = value;
        }

        /// <summary>The networked object this target is part of, or none for a fixed part of the room.</summary>
        public NetworkObject Owner => GetComponentInParent<NetworkObject>();

        /// <summary>Where the Tether ties on. It may move.</summary>
        public Vector2 Position => transform.position;

        /// <summary>False while nothing may attach, and anything attached lets go.</summary>
        public virtual bool CanTether => isActiveAndEnabled;

        /// <summary>TRIAL: which side of a test this belongs to.</summary>
        public virtual bool IsFor(FishNet.Managing.NetworkManager side) => true;

        /// <summary>True while this PC's player would attach to it by pressing the Tether button.</summary>
        public bool IsHighlighted { get; private set; }

        public void Highlight(bool on)
        {
            if (on == IsHighlighted)
                return;

            IsHighlighted = on;
            if (glow == null)
                return;

            if (on)
            {
                glowScale = glow.transform.localScale;
                glowColor = glow.color;
                glow.transform.localScale = glowScale * HighlightSize;
                glow.color = new Color(glowColor.r, glowColor.g, glowColor.b, glowColor.a * HighlightAlpha);
            }
            else
            {
                glow.transform.localScale = glowScale;
                glow.color = glowColor;
            }
        }

        /// <summary>
        /// The target with this identity, if it exists here and can be attached to. networked says the
        /// target is part of a networked object: once that is gone, a room hook with the same number
        /// is not a match.
        /// </summary>
        public static TetherTarget Find(bool networked, NetworkObject owner, int number, FishNet.Managing.NetworkManager side = null)
        {
            if (networked && owner == null)
                return null;

            // A networked owner has its own copy on each side, so look inside it.
            IReadOnlyList<TetherTarget> candidates =
                owner != null ? owner.GetComponentsInChildren<TetherTarget>() : All;
            foreach (TetherTarget target in candidates)
                if (target.number == number && target.CanTether && target.Owner == owner && (side == null || target.IsFor(side)))
                    return target;
            return null;
        }

        protected virtual void OnEnable() => all.Add(this);

        protected virtual void OnDisable()
        {
            Highlight(false);
            all.Remove(this);
        }
    }
}
