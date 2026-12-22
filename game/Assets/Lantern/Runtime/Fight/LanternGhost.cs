using FishNet.Component.Transforming;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// A Lantern Spirit's side of falling. The Host decides whether it is a Ghost and how far a revive has got
    /// (FightDirector). The owning player's PC floats the Ghost, asks for shoves and moves back to the start
    /// (ADR 0001).
    /// </summary>
    [RequireComponent(typeof(LanternMovement), typeof(LanternVitals))]
    public sealed class LanternGhost : NetworkBehaviour, IMovementControl
    {
        private const int JumpTicks = 3;

        private readonly SyncVar<bool> isGhost = new();
        private readonly SyncVar<float> reviveProgress = new();

        // Host only.
        private FightDirector director;
        private float hostNextShoveAt;

        // Owning player only.
        private MovementInput held;
        private float nextShoveAt;
        private Bounds? room;
        private int jumpTicksLeft;

        private LanternMovement movement;
        private GhostView view;

        /// <summary>Fallen with a friend still standing: floating, safe, and able to shove.</summary>
        public bool IsGhost => isGhost.Value;

        /// <summary>From 0 to 1 while a friend is reviving this Ghost.</summary>
        public float ReviveProgress => reviveProgress.Value;

        /// <summary>Host only: where this player is put when the fight starts again. Where they appeared, unless changed.</summary>
        public Vector2 StartPlace { get; set; }

        public LanternVitals Vitals { get; private set; }

        /// <summary>No health left, whether or not the Host has made this player a Ghost.</summary>
        internal bool IsDown => Vitals.IsFallen;

        private static FallSettings Settings => FallSettings.Current;

        private void Awake()
        {
            movement = GetComponent<LanternMovement>();
            Vitals = GetComponent<LanternVitals>();
            view = gameObject.AddComponent<GhostView>();
            // Listening from the start puts this ahead of combat, which holds back a fallen player's steering.
            movement.InputRead += OnInput;
        }

        private void OnDestroy() => movement.InputRead -= OnInput;

        public override void OnStartNetwork()
        {
            hostNextShoveAt = nextShoveAt = 0f;
            held = default;
        }

        public override void OnStartServer()
        {
            StartPlace = transform.position;
            director = FightDirector.For(NetworkManager);
            director.Add(this);
            Vitals.WasHit += OnWasHit;
        }

        public override void OnStopServer()
        {
            Vitals.WasHit -= OnWasHit;
            director.Remove(this);
        }

        public override void OnStopClient() => TimeManager.OnPostTick -= SayJumpAgain;

        internal void SetGhost(bool value) => isGhost.Value = value;

        internal void SetReviveProgress(float value) => reviveProgress.Value = value;

        internal void FadeOut() => FadeOutOnOwner(Owner, Settings.fadeOutSeconds);

        internal void ReturnToStart()
        {
            hostNextShoveAt = 0f;
            ReturnOnOwner(Owner, StartPlace, Settings.fadeInSeconds);
        }

        private void OnWasHit() => director.PlayerWasHit(this);

        /// <summary>One physics step's input, before movement uses it.</summary>
        private void OnInput(ref MovementInput input)
        {
            // Nothing pressed while the screen goes black may act when control comes back.
            if (view.IsFadingOut)
                input = default;

            if (!IsGhost)
            {
                room = null;
                movement.ReleaseControl(this);
                return;
            }

            held = input;
            // Every step, so that a Ghost goes on floating after anything else has taken or dropped control.
            movement.TakeControl(this);
            if (input.AttackPressed)
                Shove();
        }

        // The input given here has a fallen player's steering removed, so the copy taken above is used.
        bool IMovementControl.Step(ref Vector2 velocity, in MovementInput input, float deltaTime)
        {
            var steer = new Vector2(held.Move, held.Vertical);
            steer = steer.magnitude > movement.Settings.stickThreshold ? Vector2.ClampMagnitude(steer, 1f) : Vector2.zero;
            velocity = Vector2.MoveTowards(velocity, steer * Settings.ghostSpeed, Settings.ghostAcceleration * deltaTime);
            StayInRoom(ref velocity, deltaTime);
            return true;
        }

        private void StayInRoom(ref Vector2 velocity, float deltaTime)
        {
            room ??= RoomAround();
            Vector2 half = Vitals.Body.extents;
            Vector2 lowest = (Vector2)room.Value.min + half - movement.Position;
            Vector2 highest = (Vector2)room.Value.max - half - movement.Position;
            float back = Settings.ghostSpeed;

            // No faster than would reach the edge this step. A Ghost already outside floats back in.
            for (int axis = 0; axis < 2; axis++)
                velocity[axis] = Mathf.Clamp(velocity[axis],
                    Mathf.Min(lowest[axis] / deltaTime, back), Mathf.Max(highest[axis] / deltaTime, -back));
        }

        /// <summary>The outer edges of everything solid. Walls and floors inside it block a Ghost as they do anyone.</summary>
        private static Bounds RoomAround()
        {
            int ground = LayerMask.NameToLayer("Ground");
            Bounds? all = null;
            float lowestFloor = float.MaxValue;
            foreach (Collider2D solid in FindObjectsByType<Collider2D>())
            {
                if (solid.gameObject.layer != ground || solid.isTrigger)
                    continue;

                Bounds bounds = solid.bounds;
                lowestFloor = Mathf.Min(lowestFloor, bounds.max.y);
                if (all is Bounds sofar)
                    bounds.Encapsulate(sofar);
                all = bounds;
            }

            // Nothing solid at all: there is no room to stay in.
            if (all is not Bounds room)
                return new Bounds(Vector3.zero, Vector3.one * 100000f);

            Vector3 top = room.max;
            top.y = Mathf.Max(top.y, lowestFloor + Settings.minimumRoomHeight);
            room.SetMinMax(room.min, top);
            return room;
        }

        /// <summary>Owning player only: shown at once; the Host decides whether it counts.</summary>
        private void Shove()
        {
            if (Time.unscaledTime < nextShoveAt)
                return;

            nextShoveAt = Time.unscaledTime + Settings.shoveCooldownSeconds;
            view.ShowShove();
            RequestShove();
        }

        internal void RequestShove() => ShoveOnHost();

        [ServerRpc]
        private void ShoveOnHost()
        {
            // Two presses can arrive a little closer together than they were made.
            if (!IsGhost || director.IsRestarting
                || Time.unscaledTime < hostNextShoveAt - CombatSettings.Current.hostGraceSeconds)
                return;

            hostNextShoveAt = Time.unscaledTime + Settings.shoveCooldownSeconds;
            ShowShoveOnOtherScreens();
            director.Shove(transform.position);
        }

        [ObserversRpc(ExcludeOwner = true)]
        private void ShowShoveOnOtherScreens() => view.ShowShove();

        [TargetRpc]
        private void FadeOutOnOwner(NetworkConnection owner, float seconds) => view.FadeTo(1f, seconds);

        [TargetRpc]
        private void ReturnOnOwner(NetworkConnection owner, Vector2 place, float fadeSeconds)
        {
            MoveAtOnce(place);
            nextShoveAt = 0f;
            view.FadeTo(0f, fadeSeconds);
        }

        /// <summary>Moves there so that friends see a jump, not a glide.</summary>
        private void MoveAtOnce(Vector2 place)
        {
            GetComponent<NetworkTransform>().Teleport();
            movement.Teleport(place);
            // FishNet puts "this is a jump" in one packet only. If the Host loses or ignores it, the next
            // one is shown as a glide, so the next few ticks say it too.
            jumpTicksLeft = JumpTicks;
            TimeManager.OnPostTick -= SayJumpAgain;
            TimeManager.OnPostTick += SayJumpAgain;
        }

        // Runs after the NetworkTransform has sent this tick, so the mark goes with the next one.
        private void SayJumpAgain()
        {
            GetComponent<NetworkTransform>().Teleport();
            if (--jumpTicksLeft <= 0)
                TimeManager.OnPostTick -= SayJumpAgain;
        }
    }
}
