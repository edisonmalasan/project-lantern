using System;
using System.Collections.Generic;
using FishNet.Connection;
using FishNet.Object;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// The Tether between two players (docs/tether-between-players.md). The holder is whoever's thread it is,
    /// the friend is who it is attached to.
    ///
    /// Each PC moves only its own player: the holder's PC swings the holder, the friend's PC pulls the friend.
    /// The Host decides which Tethers exist. The friend's PC has the last word on being pulled.
    /// </summary>
    public sealed partial class LanternTether
    {
        // How long the holder's PC and the Host may disagree before the holder gives up.
        private const float DisagreeSeconds = 1f;
        // The friend's PC learns of endings late and unevenly, so it is this much more lenient than the Host.
        private const float NetworkSlack = 0.1f;
        // The thread flies out on a tap, which hides the wait for the pull to begin.
        private const float FlySeconds = 0.25f;
        private const float FlyOutSeconds = 0.08f;
        // Added to a pointed-at friend's score, so that no hook can beat them.
        private const float PointedAt = 10f;

        // Every Lantern Spirit's Tether in this process. Tests run a Host and a Guest in one.
        private static readonly List<LanternTether> players = new();

        // The holder's side, on the holder's PC.
        private LanternTether heldFriend, tapFriend;
        // Whether they were a Ghost when the thread took hold.
        private bool heldAsGhost;
        private Vector2 tie, tieSpeed;
        private long tapPressedAt;
        private double agreedAt;
        private Transform flyTo;
        private float flyFrom;

        // The friend's side, on the friend's PC.
        private LanternTether heldBy;
        private uint heldById;
        private FriendPull pull;
        private Transform pullHolder;
        private bool pulledAsGhost;
        private float ownFreeAt;
        private bool controlsOff;

        // On every PC: the thread from a pulled friend to the one who tapped.
        private Transform pullThread;
        private float pullThreadUntil;

        // On the holder's PC, set on its copy of the friend: until then it does not offer them.
        private float waitHereUntil;

        // Host only.
        private float hostFreeAt, hostPulledUntil;
        // Whether the friend this player's link is on was a Ghost when it was made.
        private bool hostFriendWasFallen;

        /// <summary>Whether a friend's Tether may hold this player. A Ghost may be held, to revive faster.</summary>
        public bool CanBeHeld => true;

        /// <summary>Whether a tap may pull this player, asked on every PC. A Ghost may be pulled to safety.</summary>
        public bool CanBePulled => true;

        /// <summary>Owning player only: a friend's Tether has this player, or is pulling them.</summary>
        public bool IsHeld => pull != null || heldBy != null;

        /// <summary>Owning player only.</summary>
        public bool IsPulled => pull != null;

        /// <summary>Owning player only: how many pulls have moved this player.</summary>
        public int PullsStarted { get; private set; }

        /// <summary>Owning player only: how often this player has heard a friend's thread take hold.</summary>
        public int SoundsPlayed { get; private set; }

        /// <summary>Host only: this friend's pull of this player has just been allowed.</summary>
        internal event Action<LanternTether> PulledByFriend;

        /// <summary>
        /// Owning player only: while true, jumping and dashing do not shake off a friend, so that a player who is
        /// held fast cannot refuse to be rescued by mashing them.
        /// </summary>
        internal bool HeldFast { get; set; }

        private bool IsFallen => vitals.IsFallen;

        internal bool MustWaitHere => Time.time < waitHereUntil;

        // Entering Play mode does not reset static fields.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastRun() => players.Clear();

        private void SetUpFriend()
        {
            gameObject.AddComponent<FriendTarget>().Belongs(this);
        }

        public override void OnStartNetwork()
        {
            players.Add(this);
            ForgetThreads();
            waitHereUntil = hostFreeAt = hostPulledUntil = ownFreeAt = 0f;
            agreedAt = Time.realtimeSinceStartupAsDouble;
        }

        public override void OnStopNetwork() => players.Remove(this);

        public override void OnStopServer()
        {
            // When the whole game is ending there is nobody left to tell.
            if (!ServerManager.Started)
                return;

            HostNoteEnd(link.Value);
            HostEndHoldersOf(this);
        }

        private void ForgetThreads()
        {
            HeldFast = heldAsGhost = false;
            // A held Heal belongs only to the session in which it began.
            lightPress = false;
            heldFriend = tapFriend = heldBy = null;
            flyTo = pullThread = pullHolder = null;
            pull = null;
            line.enabled = false;
        }

        // ---- The holder's side ----

        /// <summary>True when this player's Tether, as this screen knows it, is on that one.</summary>
        private bool HangsFrom(LanternTether other) => FriendOf(link.Value, other) != null;

        /// <summary>Host only: true while this player's Tether is on that one.</summary>
        internal bool HostHolds(LanternTether friend) => friend != null && HangsFrom(friend);

        private void HoldIfFriend(TetherTarget to)
        {
            heldFriend = to is FriendTarget friend ? friend.Friend : null;
            heldAsGhost = heldFriend != null && heldFriend.IsFallen;
            tie = to.Position;
            tieSpeed = Vector2.zero;
        }

        private void LetGoOfFriend()
        {
            if (heldFriend != null)
                heldFriend.WaitHere(settings.reattachDelay);
            heldFriend = null;
            heldAsGhost = false;
        }

        /// <summary>Falling or getting up ends a Tether: a swing and a hold on a Ghost are not the same thing.</summary>
        private bool FriendChanged => heldFriend != null && heldFriend.IsFallen != heldAsGhost;

        private void WaitHere(float seconds) => waitHereUntil = Mathf.Max(waitHereUntil, Time.time + seconds);

        /// <summary>
        /// Swings as from a hook, seen from a tie point that follows the friend smoothly. The thread can only
        /// change the speed so much in one step; what is left over stretches it and is taken back gently.
        /// </summary>
        private void SwingFromFriend(ref Vector2 velocity, in MovementInput input, float deltaTime)
        {
            Vector2 position = movement.Position;
            Vector2 pivot = tie;
            // Never the drawn friend itself: it moves once a frame, which physics steps read unevenly.
            Vector2 point = world == null ? target.Position : new Vector2(worldHand.X, worldHand.Y);
            tie = Vector2.SmoothDamp(tie, point, ref tieSpeed, settings.friendSmoothing,
                settings.maxSpeed, deltaTime);
            Vector2 pivotVelocity = (tie - pivot) / deltaTime;
            float radius = Mathf.Max(Length,
                Vector2.Distance(position, pivot) - settings.friendCatchUp * deltaTime);

            Vector2 seen = velocity - pivotVelocity;
            Vector2 free = seen;
            // No arriving speed is carried into the swing: a moving friend would throw a player who was still.
            Vector2 next = Swing(ref seen, input, deltaTime, pivot, radius, -pivotVelocity.x, carriesSpeed: false,
                out float steer, out bool woundUp);
            Push(ref free, steer, woundUp, -pivotVelocity.x, deltaTime);
            Vector2 thread = (next - position) / deltaTime - free;
            seen = free + Vector2.ClampMagnitude(thread, settings.friendPullLimit * deltaTime);
            velocity = Vector2.ClampMagnitude(seen + pivotVelocity, settings.maxSpeed);
        }

        private void ArmTap(LanternTether friend)
        {
            if (tapFriend != null)
                return;

            tapFriend = friend;
            tapPressedAt = pressedAt;
        }

        /// <summary>The friend to pull, if the button has just been let go soon after pressing on them.</summary>
        private LanternTether TakeTap(bool held)
        {
            if (tapFriend == null)
                return null;

            bool soon = step - tapPressedAt <= Steps(settings.tapTime);
            if (held && soon)
                return null;

            LanternTether friend = tapFriend;
            tapFriend = null;
            return !held && soon && friend.IsSpawned && friend.CanBePulled ? friend : null;
        }

        private void Tap(LanternTether friend)
        {
            pressedAt = Never;
            flyTo = friend.transform;
            flyFrom = Time.time;
            friend.WaitHere(settings.pullTime + settings.reattachDelay);
            RequestPull(friend.NetworkObject);
        }

        /// <summary>A safety net: a holder who has disagreed with the Host for too long gives up.</summary>
        private void CheckAgainstHost()
        {
            TetherLink shared = link.Value;
            // The real clock: the network runs on it, and physics steps can race ahead of it after a hitch.
            double clock = Time.realtimeSinceStartupAsDouble;
            if (IsAttached ? shared.Attached && shared.Id == attachment : !shared.Attached)
                agreedAt = clock;
            else if (clock - agreedAt > DisagreeSeconds)
            {
                agreedAt = clock;
                Release(keepSpeed: true, share: false);
                ShareDetach(attachment);
            }
        }

        [TargetRpc]
        private void EndTether(NetworkConnection connection, uint id, bool refused)
        {
            if (!IsAttached || id != attachment)
                return;

            // Nothing ended for the friend, so there is nothing to wait for. The button may still make a tap:
            // the Host also refuses a swing that only a pull can follow. A hold it ended cannot.
            if (refused)
                heldFriend = null;
            else
                tapFriend = null;
            Release(keepSpeed: true, share: false);
        }

        // ---- The friend's side ----

        private void FriendSideStep(bool off)
        {
            controlsOff = off;
            if (pull != null && (off || !CanBePulled || IsFallen != pulledAsGhost || Gone(pullHolder)))
                EndPull(keepSpeed: true);

            LanternTether holder = null;
            foreach (LanternTether other in players)
                if (other != this && other.NetworkManager == NetworkManager && FriendOf(other.link.Value, this) != null)
                    holder = other;

            uint id = holder != null ? holder.link.Value.Id : 0;
            if (holder == heldBy && id == heldById)
                return;

            heldBy = holder;
            heldById = id;
            if (holder == null)
                return;

            if (Time.time < ownFreeAt - NetworkSlack)
                ShakeOff();
            else
                Chime();
        }

        /// <summary>This player jumped, dashed or was moved: whoever holds or pulls them stops.</summary>
        private void BreakFree()
        {
            if (!IsSpawned || !IsOwner)
                return;

            if (pull != null)
            {
                EndPull(keepSpeed: true);
            }
            else if (heldBy != null)
            {
                ownFreeAt = Time.time + settings.reattachDelay;
                ShakeOff();
            }
        }

        // A thread to a Ghost drives nothing, so being moved or knocked back has to drop it here.
        private void OnTeleported()
        {
            if (world != null)
            {
                Drop();
                if (worldHand != null)
                    world.ShakeOff(movement.WorldBody);
                return;
            }
            BreakFree();
            if (heldAsGhost)
                Drop();
        }

        private void OnKnockedBack(Vector2 push)
        {
            if (heldAsGhost)
                Drop();
        }

        private void EndPull(bool keepSpeed)
        {
            FriendPull ended = pull;
            pull = null;
            pullThread = null;
            movement.ReleaseControl(ended);
            if (IsFallen)
                // A Ghost stops where the pull leaves it, instead of drifting on out of its friend's reach.
                movement.KeepMomentum(0f, 0f);
            else if (keepSpeed && !movement.IsGrounded)
                movement.KeepMomentum(settings.releaseAirDrag, settings.pullEndSpeed);
            ownFreeAt = Time.time + settings.reattachDelay;
            // Tells the Host when the free time starts.
            if (world != null)
                world.ShakeOff(movement.WorldBody);
            else if (IsSpawned && IsClientStarted)
                ShakeOff();
        }

        [ObserversRpc]
        private void Pull(NetworkObject holder)
        {
            if (holder == null)
                return;
            StartPull(holder.transform);
        }

        private void StartPull(Transform holder)
        {
            if (IsOwner)
            {
                // Ignored while dashing, paused or fading to a restart, and just after breaking free.
                if (!CanBePulled || controlsOff || movement.IsDashing || Time.time < ownFreeAt - NetworkSlack)
                    return;

                pullHolder = holder;
                var next = new FriendPull(movement, settings, holder.position, over =>
                {
                    // Something else taking control ends it without touching the speed it gave.
                    if (pull != null)
                        EndPull(keepSpeed: over);
                });
                // Before pull is set: anything replaced is told, and must not end this one.
                movement.TakeControl(next);
                pull = next;
                pulledAsGhost = IsFallen;
                PullsStarted++;
                // At once, not at the next step: the Host must not finish the heal in flight. The Light is kept.
                if (world == null)
                    vitals.SetHealing(false);
                else if (world.Lives.TryGetValue(worldPlayer, out Rules.LifeNow life) && life.HealsAt.HasValue)
                    world.StopHeal(movement.WorldBody);
                Chime();
            }

            pullThread = holder;
            pullThreadUntil = Time.time + settings.pullTime;
        }

        // GameSound plays it when it sees the number go up.
        private void Chime() => SoundsPlayed++;

        // ---- What is drawn ----

        /// <summary>
        /// Where this player's thread starts and ends on this screen, if one is drawn. It runs from the hand of whoever
        /// holds it to the chest of whoever is held.
        /// </summary>
        private bool ThreadEnd(out Vector3 start, out Vector3 end)
        {
            TetherTarget shown = Shown;
            if (Time.time < pullThreadUntil && !Gone(pullThread))
            {
                // This is the player being pulled, and the other one holds the thread.
                start = Heart(transform);
                end = Hand(pullThread);
            }
            else if (world != null && WorldPoint(out end))
                start = Hand(transform);
            else if (shown != null)
            {
                start = Hand(transform);
                end = Heart(shown.transform);
            }
            else if (Time.time < flyFrom + FlySeconds && !Gone(flyTo))
            {
                start = Hand(transform);
                end = Vector3.Lerp(start, Heart(flyTo), (Time.time - flyFrom) / FlyOutSeconds);
            }
            else
            {
                start = end = default;
                return false;
            }
            return true;
        }

        /// <summary>Where a thread takes hold: a player's chest, or the middle of anything else.</summary>
        private static Vector3 Heart(Transform thing) =>
            thing.TryGetComponent(out SpiritFigure figure) ? figure.Heart : thing.position;

        /// <summary>Where a player's thread begins: in the free hand.</summary>
        private static Vector3 Hand(Transform player) =>
            player.TryGetComponent(out SpiritFigure figure) ? figure.Hand : player.position;

        // A player who left may be kept, switched off, for reuse instead of destroyed.
        private static bool Gone(Transform player) => player == null || !player.gameObject.activeInHierarchy;

        // ---- The Host's rules ----

        /// <summary>The player a link is attached to, or none. Given only, none unless it is that player.</summary>
        private static LanternTether FriendOf(in TetherLink shared, LanternTether only = null)
        {
            if (!shared.Attached || shared.Owner == null || shared.Number != FriendTarget.FriendNumber)
                return null;

            var friend = shared.Owner.GetComponent<LanternTether>();
            return only == null || friend == only ? friend : null;
        }

        private void HostAttach(bool networked, NetworkObject owner, int number, uint id)
        {
            TetherLink old = link.Value;
            if (id <= old.Id)
                return;

            // The old one is over even if the new one is refused.
            HostNoteEnd(old);
            TetherLink wanted = old.AfterAttach(networked, owner, number, id);
            if (HostAllows(wanted))
            {
                link.Value = wanted;
                LanternTether friend = FriendOf(wanted);
                hostFriendWasFallen = friend != null && friend.IsFallen;
                return;
            }

            link.Value = new TetherLink { Id = id };
            EndTether(Owner, id, refused: true);
        }

        private bool HostAllows(in TetherLink wanted)
        {
            if (IsFallen)
                return false;
            if (!wanted.Networked || wanted.Number != FriendTarget.FriendNumber)
                return true;

            LanternTether friend = FriendOf(wanted);
            if (friend == null || !friend.CanBeHeld || Time.time < friend.hostFreeAt)
                return false;

            // A ring of Tethers, such as two players holding each other, would hold everyone still.
            for (LanternTether next = friend; next != null; next = FriendOf(next.link.Value))
                if (next == this)
                    return false;
            return true;
        }

        private void HostDetach(uint id)
        {
            if (link.Value.Attached && id >= link.Value.Id)
                HostNoteEnd(link.Value);
            link.Value = link.Value.AfterDetach(id);
        }

        /// <summary>Starts the free time of the friend a link that is ending was on.</summary>
        private void HostNoteEnd(in TetherLink ending)
        {
            LanternTether friend = FriendOf(ending);
            if (friend != null)
                friend.hostFreeAt = Mathf.Max(friend.hostFreeAt, Time.time + settings.reattachDelay);
        }

        /// <summary>Host only: ends this player's own Tether and tells their PC.</summary>
        private void HostEnd()
        {
            TetherLink old = link.Value;
            if (!old.Attached)
                return;

            HostNoteEnd(old);
            link.Value = old.AfterDetach(old.Id);
            if (Owner.IsActive)
                EndTether(Owner, old.Id, refused: false);
        }

        private void HostEndHoldersOf(LanternTether friend)
        {
            foreach (LanternTether other in players)
                if (other != friend && other.IsSpawned && other.NetworkManager == friend.NetworkManager &&
                    FriendOf(other.link.Value, friend) != null)
                    other.HostEnd();
        }

        /// <summary>Host only: ends every Tether to and from this player, for example on a restart.</summary>
        public void EndTethers()
        {
            if (!IsServerStarted)
                return;

            HostEnd();
            HostEndHoldersOf(this);
        }

        private void Update()
        {
            if (world != null || !IsSpawned || !IsServerStarted)
                return;

            HostPassLight();
            if (!link.Value.Attached)
                return;

            // Someone who becomes a Ghost loses every Tether, to them and from them. A revive ends one too.
            LanternTether friend = FriendOf(link.Value);
            if (IsFallen || (friend != null && friend.IsFallen != hostFriendWasFallen))
                HostEnd();
        }

        [ServerRpc]
        private void RequestPull(NetworkObject friendObject)
        {
            LanternTether friend = friendObject != null ? friendObject.GetComponent<LanternTether>() : null;
            // One pull at a time between two players. Neither may be in the middle of one.
            bool allowed = friend != null && friend != this && friend.CanBePulled && !IsFallen &&
                Time.time >= friend.hostFreeAt && Time.time >= friend.hostPulledUntil &&
                Time.time >= hostPulledUntil;

            // Sent instead of ShareDetach, so it ends this Tether whether or not the pull happens.
            if (friend != null && FriendOf(link.Value, friend) != null)
                HostDetach(link.Value.Id);
            if (!allowed)
                return;

            if (FriendOf(friend.link.Value, this) != null)
                friend.HostEnd();
            friend.hostPulledUntil = Time.time + settings.pullTime;
            // A pull counts as its whole time of pull, then the free time.
            friend.hostFreeAt = Mathf.Max(friend.hostFreeAt, friend.hostPulledUntil + settings.reattachDelay);
            friend.PulledByFriend?.Invoke(this);
            friend.Pull(NetworkObject);
        }

        [ServerRpc]
        private void ShakeOff()
        {
            hostPulledUntil = 0f;
            hostFreeAt = Mathf.Max(hostFreeAt, Time.time + settings.reattachDelay);
            HostEndHoldersOf(this);
            PullOver();
        }

        /// <summary>A pull can end early, and the other screens would draw its thread for the whole time.</summary>
        [ObserversRpc(ExcludeOwner = true)]
        private void PullOver() => pullThread = null;

        // ---- For tests ----

        /// <summary>What this screen has been told this player's Tether is on.</summary>
        internal TetherLink Shared => link.Value;

        /// <summary>Owning player only: which of their attachments is the latest.</summary>
        internal uint AttachmentId => attachment;

        /// <summary>Forgets this PC's own waiting, so that only the Host's rules are left.</summary>
        internal void ForgetWaitsHere()
        {
            waitHereUntil = 0f;
            ownFreeAt = 0f;
        }

        /// <summary>Host only: ends the link without telling the holder, as a lost message would.</summary>
        internal void DropLinkWithoutTelling() => link.Value = link.Value.AfterDetach(link.Value.Id);
    }
}
