using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lantern
{
    /// <summary>
    /// A Lantern Spirit's Tether. The owning player's PC aims, attaches and swings (ADR 0001) and shows it
    /// at once. It tells the Host only what it is attached to; the Host passes that on, so every other
    /// screen, also one that joins later, can draw the line.
    ///
    /// On a hook the Tether never stretches beyond the length it had when attached, but can go slack.
    /// Everything about a Tether to a friend is in LanternTether.Friend.cs, and passing them Light is in
    /// LanternTether.Light.cs.
    /// </summary>
    // Before LanternMovement, so attaching and letting go take effect in the same physics step.
    [DefaultExecutionOrder(-10)]
    [RequireComponent(typeof(LanternMovement), typeof(SpriteRenderer), typeof(LanternVitals))]
    public sealed partial class LanternTether : NetworkBehaviour, IMovementControl
    {
        private const string SolidLayer = "Ground";
        // Within this of its full length the Tether counts as pulled tight.
        private const float Tight = 0.02f;
        // A target is kept while the aim is this much better elsewhere, so the choice does not flicker.
        private const float Stickiness = 0.08f;
        private const long Never = long.MinValue / 2;

        [SerializeField] private TetherSettings settings;

        private readonly SyncVar<TetherLink> link = new(new SyncTypeSettings(0f));

        private LanternMovement movement;
        private LanternVitals vitals;
        private LineRenderer line;
        private TetherDeviceInput devices;
        private TetherTarget target, aimed;
        private bool wasTight;
        private long step, pressedAt = Never;
        // Counts this player's attachments, so that a late message cannot end a newer one.
        private uint attachment;

        public ITetherInput InputSource { get; set; }
        public TetherSettings Settings => settings;

        /// <summary>Owning player only.</summary>
        public bool IsAttached { get; private set; }

        /// <summary>Owning player only: how long the Tether is.</summary>
        public float Length { get; private set; }

        /// <summary>Owning player only: what pressing the Tether button would attach to now.</summary>
        public TetherTarget Aimed => aimed;

        /// <summary>What the Tether is drawn to on this screen, or none.</summary>
        public TetherTarget Shown
        {
            get
            {
                if (!IsSpawned)
                    return null;
                if (IsOwner)
                    return IsAttached ? target : null;

                return link.Value.Find();
            }
        }

        /// <summary>The drawn thread of light.</summary>
        public LineRenderer Line => line;

        private void Awake()
        {
            movement = GetComponent<LanternMovement>();
            vitals = GetComponent<LanternVitals>();

            line = new GameObject("Tether line").AddComponent<LineRenderer>();
            line.transform.SetParent(transform, false);
            line.positionCount = 2;
            line.useWorldSpace = true;
            line.sharedMaterial = GetComponent<SpriteRenderer>().sharedMaterial;
            line.enabled = false;
            line.gameObject.AddComponent<ThreadLook>();
            SetUpFriend();
        }

        private void OnEnable()
        {
            movement.InputRead += OnInputRead;
            movement.InputFiltered += OnInputFiltered;
            movement.Pushed += Drop;
            movement.Teleported += OnTeleported;
            vitals.KnockedBack += OnKnockedBack;
        }

        private void OnDisable()
        {
            Drop();
            ShowAim(null);
            line.enabled = false;
            movement.InputRead -= OnInputRead;
            movement.InputFiltered -= OnInputFiltered;
            movement.Pushed -= Drop;
            movement.Teleported -= OnTeleported;
            vitals.KnockedBack -= OnKnockedBack;
        }

        public override void OnStartClient() => ApplyOwnership();

        public override void OnOwnershipClient(NetworkConnection previousOwner) => ApplyOwnership();

        // A new owner is not attached to whatever the last one was.
        public override void OnOwnershipServer(NetworkConnection previousOwner) => link.Value = default;

        public override void OnStopClient()
        {
            // Too late to tell the Host; it drops the link together with the Lantern Spirit.
            LeaveWorld(disconnected: true);
            Release(keepSpeed: false, share: false);
            ShowAim(null);
            ReleaseDevices();
            ForgetThreads();
        }

        // A game that is torn down may destroy this without stopping it first.
        private void OnDestroy()
        {
            players.Remove(this);
            ReleaseDevices();
        }

        private void ApplyOwnership()
        {
            if (IsOwner)
            {
                devices ??= new TetherDeviceInput(InputSystem.actions);
                InputSource = devices;
            }
            else
            {
                Release(keepSpeed: false, share: false);
                ShowAim(null);
                ReleaseDevices();
            }
        }

        private void ReleaseDevices()
        {
            devices?.Dispose();
            devices = null;
            InputSource = null;
        }

        private void FixedUpdate()
        {
            // World input is read in OnInputFiltered so Jump and Dash arrive with the press.
            if (world != null || !IsSpawned || !IsOwner)
                return;

            step++;
            TetherInput input = InputSource?.Read(movement.Position) ?? default;
            // Nothing takes hold as a restart fades the screen: neither this player's thread nor a friend's pull.
            bool fading = TryGetComponent(out GhostView fade) && fade.IsFadingOut;
            FriendSideStep(input.Off || fading);
            CheckAgainstHost();
            // A fallen player cannot swing, and healing means standing still.
            bool unable = vitals.IsFallen || vitals.ShouldStandStill || fading;
            if (input.Off || !movement.enabled || unable)
            {
                pressedAt = Never;
                tapFriend = null;
                Drop(keepSpeed: !unable);
                ShowAim(null);
                return;
            }

            if (input.Pressed)
            {
                pressedAt = step;
                tapFriend = null;
            }

            LanternTether tapped = TakeTap(input.Held);
            if (IsAttached)
            {
                // A thread to a Ghost drives nothing, so nothing tells it when other code takes over.
                bool lost = !Usable(target) || FriendChanged || (heldAsGhost && movement.IsControlled) ||
                    Vector2.Distance(movement.Position, target.Position) > settings.reach * settings.breakStretch;
                // Lost rather than let go, so it was no tap.
                if (lost)
                    tapFriend = tapped = null;
                if (lost || !input.Held)
                    Release(keepSpeed: true, share: tapped == null);
                if (tapped != null)
                    Tap(tapped);
                return;
            }
            if (tapped != null)
            {
                Tap(tapped);
                return;
            }

            ShowAim(Choose(input));
            bool wanted = input.Held && step - pressedAt <= Steps(settings.pressEarlyTime);
            if (aimed == null || movement.IsControlled)
                return;

            if (aimed is FriendTarget friend && (input.Pressed || wanted))
            {
                ArmTap(friend.Friend);
                // Their own Tether is on us: the button only pulls them, it cannot also hang us from them.
                if (friend.Friend.HangsFrom(this))
                {
                    pressedAt = Never;
                    return;
                }
            }
            if (wanted)
                Attach(aimed);
        }

        private void LateUpdate()
        {
            if (worldHand != null)
                ShowWorldAim();
            if (!ThreadEnd(out Vector3 start, out Vector3 end))
            {
                line.enabled = false;
                return;
            }

            line.enabled = true;
            // Wider as well as gold, so that colour is not the only sign.
            bool gold = world == null ? passingLight.Value :
                world.Lives.TryGetValue(worldPlayer, out Rules.LifeNow life) && life.PassesAt.HasValue;
            line.widthMultiplier = gold ? settings.lightPassWidth : settings.lineWidth;
            line.startColor = line.endColor = gold ? settings.lightPassColor : settings.lineColor;
            line.SetPosition(0, start);
            line.SetPosition(1, end);
        }

        /// <summary>The valid target in reach that best matches the aim, with nothing solid in between.</summary>
        private TetherTarget Choose(in TetherInput input)
        {
            bool pointed = input.Aim != Vector2.zero;
            Vector2 direction = pointed ? input.Aim
                : input.Steer != Vector2.zero ? input.Steer
                : new Vector2(movement.Facing, 1f);
            float widest = pointed ? settings.aimHelpDegrees : settings.looseAimDegrees;

            Vector2 from = movement.Position;
            int solid = LayerMask.GetMask(SolidLayer);
            TetherTarget best = null;
            float bestScore = float.MaxValue;
            foreach (TetherTarget candidate in TetherTarget.All)
            {
                if (!Usable(candidate) || candidate.transform.IsChildOf(transform))
                    continue;
                // Tests run the Host and a Guest in one process, where each sees the other's copies too.
                if (candidate.Owner != null && candidate.Owner.NetworkManager != NetworkManager)
                    continue;

                Vector2 to = candidate.Position - from;
                float distance = to.magnitude;
                float angle = Vector2.Angle(direction, to);
                if (distance > settings.reach || angle > widest || Physics2D.Linecast(from, candidate.Position, solid))
                    continue;
                var friend = candidate as FriendTarget;
                if (friend != null && friend.Friend.MustWaitHere)
                    continue;

                float score = angle / widest + settings.nearnessWeight * distance / settings.reach;
                if (friend != null && pointed && angle <= settings.friendPointDegrees)
                    score -= PointedAt;
                if (candidate == aimed)
                    score -= Stickiness;
                if (score < bestScore)
                {
                    best = candidate;
                    bestScore = score;
                }
            }
            return best;
        }

        private static bool Usable(TetherTarget candidate) => candidate != null && candidate.CanTether;

        private void ShowAim(TetherTarget next)
        {
            if (next == aimed)
                return;

            if (aimed != null)
                aimed.Highlight(false);
            aimed = next;
            if (aimed != null)
                aimed.Highlight(true);
        }

        private void Attach(TetherTarget to)
        {
            target = to;
            HoldIfFriend(to);
            // A Ghost gives no swing: the thread only joins the two, and the holder moves as usual.
            if (!heldAsGhost)
            {
                movement.TakeControl(this);
                movement.RefreshAirDash();
            }
            IsAttached = true;
            wasTight = false;
            pressedAt = Never;
            Length = Mathf.Clamp(Vector2.Distance(movement.Position, to.Position), settings.minLength, settings.reach);
            ShowAim(null);
            NetworkObject owner = to.Owner;
            ShareAttach(owner != null, owner, to.Number, ++attachment);
        }

        // Pushed or taken over: not a tap, whatever the button does next.
        private void Drop()
        {
            if (world != null)
            {
                worldHand?.Drop(movement.WorldBody);
                if (worldAim != null)
                    worldAim.enabled = false;
                Release(keepSpeed: false, share: false);
                return;
            }
            tapFriend = null;
            Drop(keepSpeed: false);
        }

        private void Drop(bool keepSpeed) => Release(keepSpeed, share: true);

        private void Release(bool keepSpeed, bool share)
        {
            if (!IsAttached)
                return;

            bool swung = !heldAsGhost;
            IsAttached = false;
            target = null;
            LetGoOfFriend();
            movement.ReleaseControl(this);
            if (keepSpeed && swung && !movement.IsGrounded)
                movement.KeepMomentum(settings.releaseAirDrag, settings.maxSpeed);
            if (share && IsSpawned && IsClientStarted)
                ShareDetach(attachment);
        }

        /// <summary>
        /// Jump and dash break a friend's hold, even when healing is about to swallow them. They also drop a
        /// thread to a Ghost, which is no swing to launch from: the press is left to do what it usually does.
        /// </summary>
        private void OnInputRead(ref MovementInput input)
        {
            if (world != null)
            {
                ReadWorldLight(ref input);
                return;
            }
            if (input.JumpPressed || input.DashPressed)
            {
                if (!HeldFast)
                    BreakFree();
                if (heldAsGhost)
                    Drop();
            }
            ReadHealForLight(ref input);
        }

        /// <summary>
        /// Jump and dash leave the swing before movement uses them, so both act in the same step. Read after
        /// combat has had its say: a press made as a heal starts must not launch the healing player.
        /// </summary>
        private void OnInputFiltered(ref MovementInput input)
        {
            if (world != null)
            {
                StepWorldThread(ref input);
                return;
            }
            if (!input.JumpPressed && !input.DashPressed)
                return;

            tapFriend = null;
            if (!IsAttached)
                return;

            bool airborne = !movement.IsGrounded;
            bool jumping = airborne && input.JumpPressed;
            Drop(keepSpeed: false);
            if (airborne)
                movement.KeepMomentum(settings.releaseAirDrag, settings.maxSpeed,
                    jumping ? settings.releaseJumpSpeed : 0f);
            // Letting go was the jump. On the ground the press is left for an ordinary jump.
            if (jumping)
                input.JumpPressed = false;
        }

        bool IMovementControl.Step(ref Vector2 velocity, in MovementInput input, float deltaTime)
        {
            if (!IsAttached || (world == null && target == null))
                return false;

            if (heldFriend != null)
            {
                SwingFromFriend(ref velocity, input, deltaTime);
                return true;
            }

            Vector2 position = movement.Position;
            Vector2 anchor = world == null ? target.Position : new Vector2(worldHand.X, worldHand.Y);
            float distance = Vector2.Distance(position, anchor);
            Vector2 next = Swing(ref velocity, input, deltaTime, anchor, Length, 0f, carriesSpeed: true, out _, out _);

            // A wall or ceiling in the way of the swing stops it; following only one axis would stretch it.
            Vector2 reached = movement.Reachable(next - position);
            if (Vector2.Distance(reached, anchor) > Mathf.Max(Length, distance) + 0.005f)
                next = position;

            velocity = Vector2.ClampMagnitude((next - position) / deltaTime, settings.maxSpeed);
            return true;
        }

        /// <summary>
        /// One step of swinging round a point. Changes velocity and returns where this step would end without
        /// leaving the circle. groundShift and carriesSpeed are for a point that moves (a friend): then velocity
        /// is as seen from that point.
        /// </summary>
        private Vector2 Swing(ref Vector2 velocity, in MovementInput input, float deltaTime, Vector2 anchor,
            float length, float groundShift, bool carriesSpeed, out float steer, out bool woundUp)
        {
            Vector2 position = movement.Position;
            Vector2 rope = position - anchor;
            float distance = rope.magnitude;
            Vector2 outward = distance > 0.001f ? rope / distance : Vector2.down;
            var round = new Vector2(-outward.y, outward.x);

            // At the end of the Tether now, or about to reach it during this step.
            bool atEnd = distance >= length - Tight || Vector2.Distance(position + velocity * deltaTime, anchor) > length;
            float speed = velocity.magnitude;
            float outwardSpeed = Vector2.Dot(velocity, outward);
            bool movingIn = outwardSpeed < -0.5f;
            if (atEnd && !movement.IsGrounded && speed > 0.1f)
            {
                if (carriesSpeed && !wasTight && outwardSpeed >= 0f)
                {
                    // Caught at the end of the Tether: arriving speed carries into the swing.
                    float along = Mathf.Abs(Vector2.Dot(velocity, round));
                    float kept = Mathf.Lerp(along, speed, settings.speedKeptWhenCaught * along / speed);
                    velocity = round * (Mathf.Sign(Vector2.Dot(velocity, round)) * kept);
                }
                else if (wasTight && Mathf.Abs(outwardSpeed) < 0.25f * speed)
                {
                    // Last step's straight move, turned to follow the circle without losing speed.
                    velocity = round * (Mathf.Sign(Vector2.Dot(velocity, round)) * speed);
                }
            }

            steer = Mathf.Abs(input.Move) > movement.Settings.stickThreshold ? Mathf.Sign(input.Move) : 0f;
            movement.Face(steer);
            // Pushing stops once a tight swing can already reach level with the target. Wound over
            // the top, the Tether would go slack and the swing would be anyone's guess.
            float height = position.y - (anchor.y - length);
            woundUp = wasTight &&
                0.5f * velocity.sqrMagnitude + settings.swingGravity * height >= settings.swingGravity * length;
            Push(ref velocity, steer, woundUp, groundShift, deltaTime);
            velocity = Vector2.ClampMagnitude(velocity, settings.maxSpeed);

            // Tight while gravity or speed presses outwards. Too slow above the target, it falls slack. So does a
            // walk towards it: judged by speed alone, a walk at a friend on the same floor could never start.
            float roundSpeed = Vector2.Dot(velocity, round);
            bool walkingIn = movement.IsGrounded && steer * outward.x < 0f;
            bool tight = atEnd && !movingIn && !walkingIn &&
                roundSpeed * roundSpeed >= settings.swingGravity * outward.y * length;
            Vector2 next;
            if (tight)
            {
                float angle = roundSpeed * deltaTime / length;
                next = anchor + (outward * Mathf.Cos(angle) + round * Mathf.Sin(angle)) * length;
            }
            else
            {
                next = position + velocity * deltaTime;
                next = anchor + Vector2.ClampMagnitude(next - anchor, length);
            }
            wasTight = tight || Vector2.Distance(next, anchor) >= length - Tight;
            return next;
        }

        /// <summary>Everything that changes a swinger's speed apart from the thread itself.</summary>
        private void Push(ref Vector2 velocity, float steer, bool woundUp, float groundShift, float deltaTime)
        {
            if (movement.IsGrounded)
            {
                velocity.x = Mathf.MoveTowards(velocity.x, steer * movement.Settings.runSpeed + groundShift,
                    movement.Settings.groundAcceleration * deltaTime);
            }
            else
            {
                if (!woundUp)
                    velocity.x += steer * settings.swingPush * deltaTime;
                velocity *= Mathf.Max(0f, 1f - settings.swingDrag * deltaTime);
            }
            velocity.y -= settings.swingGravity * deltaTime;
        }

        private static int Steps(float seconds) => Mathf.RoundToInt(seconds / Time.fixedDeltaTime);

        void IMovementControl.Cancelled() => Drop();

        [ServerRpc]
        private void ShareAttach(bool networked, NetworkObject owner, int number, uint id) =>
            HostAttach(networked, owner, number, id);

        [ServerRpc]
        private void ShareDetach(uint id) => HostDetach(id);
    }

    /// <summary>What a Tether is attached to, in a form that means the same on every PC.</summary>
    public struct TetherLink
    {
        public bool Attached;
        /// <summary>
        /// Whether the target is part of a networked object. Kept apart from Owner, which reads as none
        /// once that object is gone and must not then be taken for a fixed part of the room.
        /// </summary>
        public bool Networked;
        public NetworkObject Owner;
        public int Number;
        /// <summary>Which of the player's attachments this is, counting up.</summary>
        public uint Id;

        /// <summary>The link once attachment id is made. An older one changes nothing.</summary>
        public TetherLink AfterAttach(bool networked, NetworkObject owner, int number, uint id) => id <= Id
            ? this
            : new TetherLink { Attached = true, Networked = networked, Owner = owner, Number = number, Id = id };

        /// <summary>The link once attachment id is over. A newer one is left alone.</summary>
        public TetherLink AfterDetach(uint id) => id < Id ? this : new TetherLink { Id = id };

        /// <summary>The target on this screen, or none.</summary>
        public TetherTarget Find() => Attached ? TetherTarget.Find(Networked, Owner, Number) : null;
    }
}
