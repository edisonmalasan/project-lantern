// Stand-ins for the parts of the game that the drawing classes read. A scene sets their values by hand.
// The real ones need Unity's physics and FishNet's network.
using System;
using UnityEngine;

namespace Lantern.Rules
{
    // These scenes all use room ground.
    public readonly struct Body { }
    public sealed class GridMover
    {
        public float? RockAbove(float x, float y, float reach) => null;
        public bool StandsOn(Body body, float probe, bool drop) => false;
    }
}

namespace FishNet.Object
{
    public class NetworkManager { public bool IsServerStarted; }
    public class NetworkObject : MonoBehaviour { public bool IsOwner; public NetworkManager NetworkManager = new(); }
}

namespace Lantern
{
    using FishNet.Object;

    public enum BellPhase { Waiting, Fighting, Breaking, Defeated }

    public enum SwingDirection { Left, Right, Up, Down }

    public sealed class BellBoss : MonoBehaviour
    {
        public event Action Defeated;
        public bool IsSpawned = true, IsClapperBroken, IsWeakPointOpen, CanPullWeakPoint;
        public BellPhase Phase = BellPhase.Fighting;
        public int Health = 80, FullHealth = 80;
        public BellPattern Pattern;
        public float PatternTime;
        public NetworkObject Snared;
        public Damageable Snare;
        public Transform MarkedForSnare;
        public void Beat() => Defeated?.Invoke();
    }

    public class TetherTarget : MonoBehaviour { public SpriteRenderer glow; public bool IsHighlighted; public int Number; public virtual bool CanTether => true; }
    public sealed class RoomBounds : MonoBehaviour { public Rect Area => new(-15, -1, 30, 14); }
    public sealed class Damageable : MonoBehaviour { public int Health = 3; }
    public sealed class LanternVitals : MonoBehaviour { public int Health = 5; public bool ShowsHealing; }
    public sealed class ThreadNumbers { public Color lineColor = new(0.65f, 0.95f, 1f, 0.95f); }

    public sealed class LanternTether : MonoBehaviour
    {
        public TetherTarget Shown;
        public bool ShowsThread => Shown != null;
        public bool IsSpawned = true, CanBeHeld = true, IsHeld, IsOwner;
        public readonly ThreadNumbers Settings = new();
    }
    public sealed class LanternGhost : MonoBehaviour { public float ReviveProgress; }
    public sealed class GhostView : MonoBehaviour { public bool ShowsGhost; }

    public sealed class LanternBlade : MonoBehaviour
    {
        public event Action<SwingDirection> Swung;
        public void Swing(SwingDirection way) => Swung?.Invoke(way);
    }

    public sealed class MovementNumbers { public float dashSpeed = 22, cameraCutDistance = 5; }

    public sealed class LanternMovement : MonoBehaviour
    {
        public Rules.GridMover Grid => null;
        public Rules.Body WorldBody => default;
        public Vector2 Velocity;
        public bool IsGrounded = true, IsDashing;
        public float Facing = 1;
        public readonly MovementNumbers Settings = new();
        public event System.Action Teleported { add { } remove { } }
    }

    public sealed class BossArena : MonoBehaviour { public const float RailHeight = 12f; }
    public static class HudText { public const string Wick = "Wick", Reed = "Reed"; }
    public static class PauseMenu { public static bool IsCovering => false; }
    public static class WinSound { public static AudioClip Clip => null; }
    public static class UiText { public const string HitTheClapper = "", BellSilenced = ""; }
}
