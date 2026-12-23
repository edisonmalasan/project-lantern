using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FishNet.Managing;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>
    /// Running, jumping and dashing, seen from a real Host and Guest. Expected distances come from the
    /// numbers in the Movement asset, so tuning them should not break these tests.
    /// </summary>
    public sealed class MovementTests
    {
        // Far longer than any floor, so nobody walks off by accident.
        private const float FloorTop = -1f;
        private const float HalfSize = 0.4f;
        private const float RestingY = FloorTop + HalfSize;

        private readonly List<GameObject> scenery = new List<GameObject>();
        private readonly ScriptedInput hostInput = new ScriptedInput();
        private readonly ScriptedInput guestInput = new ScriptedInput();
        private HostGuestRig rig;
        private LanternMovement host, guest;
        private MovementSettings settings;

        [SetUp]
        public void CreateRig() => rig = new HostGuestRig();

        [UnityTearDown]
        public IEnumerator ShutDownRig()
        {
            Time.captureDeltaTime = 0f;
            foreach (GameObject thing in scenery)
                Object.Destroy(thing);
            scenery.Clear();
            yield return rig.Shutdown();
        }

        [UnityTest]
        public IEnumerator HostAndGuestRunAndSeeEachOtherArrive()
        {
            yield return Play();
            float hostStart = host.Position.x, guestStart = guest.Position.x;

            hostInput.Move = 1f;
            guestInput.Move = -1f;
            yield return Steps(50);

            // One second of running, less a little for speeding up.
            Assert.AreEqual(settings.runSpeed, host.Position.x - hostStart, 0.7f, "Host run distance");
            Assert.AreEqual(-settings.runSpeed, guest.Position.x - guestStart, 0.7f, "Guest run distance");

            hostInput.Move = guestInput.Move = 0f;
            yield return Steps(15);
            Assert.AreEqual(0f, host.Velocity.x, "Host stops");
            yield return WaitForFriendsViews(host.Position, guest.Position);
        }

        [UnityTest]
        public IEnumerator HeldJumpReachesFullHeightAndATapStaysLow()
        {
            yield return Play();

            float full = 0f, tap = 0f;
            yield return MeasureJump(holdSteps: 40, height => full = height);
            yield return MeasureJump(holdSteps: 1, height => tap = height);

            Assert.AreEqual(settings.jumpHeight, full, 0.1f, "held jump height");
            Assert.That(tap, Is.InRange(0.15f * full, 0.5f * full), "tapped jump height");
        }

        [UnityTest]
        public IEnumerator FallingIsFasterThanRisingAndNeverExceedsTheCap()
        {
            yield return Play();
            guestInput.PressJump();
            int rising = 0, falling = 0;
            yield return Steps(1);
            while (guest.Velocity.y > 0f && rising < 200) { rising++; yield return Steps(1); }
            while (!guest.IsGrounded && falling < 200) { falling++; yield return Steps(1); }
            Assert.Less(falling, rising, "steps falling compared with steps rising");

            guestInput.JumpHeld = false;
            guest.Teleport(new Vector2(0f, 40f));
            yield return Steps(60);
            Assert.AreEqual(-settings.maxFallSpeed, guest.Velocity.y, 0.001f);
        }

        [UnityTest]
        public IEnumerator JumpStillWorksJustAfterWalkingOffALedgeButNotLater()
        {
            yield return Play();
            Block(left: 100f, bottom: 4f, right: 105f, top: 5f);
            int coyoteSteps = Mathf.RoundToInt(settings.coyoteTime / Time.fixedDeltaTime);

            foreach ((int delay, bool works) in new[] { (coyoteSteps, true), (coyoteSteps + 1, false) })
            {
                guestInput.Move = 0f;
                guestInput.JumpHeld = false;
                guest.Teleport(new Vector2(104.5f, 5f + HalfSize));
                yield return Steps(3);
                guestInput.Move = 1f;
                yield return Until(() => !guest.IsGrounded, "the Guest to walk off the ledge");

                // Being noticed as airborne takes one step, and the press is read on the next one.
                yield return Steps(delay - 2);
                guestInput.PressJump();
                yield return Steps(1);

                Assert.AreEqual(works, guest.Velocity.y > 0f, $"jump {delay} steps after leaving the ledge");
            }
        }

        [UnityTest]
        public IEnumerator JumpPressedJustBeforeLandingHappensButMuchEarlierDoesNot()
        {
            yield return Play();
            int bufferSteps = Mathf.RoundToInt(settings.jumpBufferTime / Time.fixedDeltaTime);

            // First count how many steps this fall takes, then press a known time before landing.
            var drop = new Vector2(0f, 4f);
            int fallSteps = 0;
            guest.Teleport(drop);
            do { yield return Steps(1); fallSteps++; } while (!guest.IsGrounded && fallSteps < 200);

            foreach ((int early, bool works) in new[] { (bufferSteps - 1, true), (bufferSteps + 4, false) })
            {
                guestInput.JumpHeld = false;
                guest.Teleport(drop);
                yield return Steps(fallSteps - early);
                Assert.IsFalse(guest.IsGrounded, "still in the air when pressing");
                guestInput.PressJump();

                float highest = float.MinValue;
                bool landed = false;
                for (int i = 0; i < early + 12; i++)
                {
                    yield return Steps(1);
                    landed |= guest.Position.y < RestingY + 0.1f;
                    if (landed) highest = Mathf.Max(highest, guest.Position.y);
                }
                Assert.AreEqual(works, highest > RestingY + 1f, $"jump pressed {early} steps before landing");
            }
        }

        [UnityTest]
        public IEnumerator DashCrossesTheAirLevelAndOnlyOncePerJump()
        {
            yield return Play();
            guest.Teleport(new Vector2(0f, 10f));
            Vector2 start = guest.Position;
            guestInput.Move = 1f;
            guestInput.PressDash();
            int dashSteps = Mathf.RoundToInt(settings.dashTime / Time.fixedDeltaTime);
            yield return Steps(dashSteps);

            Assert.AreEqual(settings.dashSpeed * settings.dashTime, guest.Position.x - start.x, 0.3f, "dash distance");
            Assert.AreEqual(start.y, guest.Position.y, 0.001f, "no falling during a dash");

            yield return Steps(Mathf.RoundToInt(settings.dashCooldown / Time.fixedDeltaTime));
            guestInput.PressDash();
            yield return Steps(1);
            Assert.IsFalse(guest.IsDashing, "a second dash in the air");

            yield return Until(() => guest.IsGrounded, "the Guest to land");
            guestInput.PressDash();
            yield return Steps(1);
            Assert.IsTrue(guest.IsDashing, "dash after landing");
            yield return Steps(dashSteps);
            yield return WaitForFriendsViews(host.Position, null);
        }

        [UnityTest]
        public IEnumerator ADashPressedALittleEarlyHappensAsSoonAsItCan()
        {
            yield return Play();
            int cooldown = Mathf.RoundToInt(settings.dashCooldown / Time.fixedDeltaTime);
            int buffer = Mathf.RoundToInt(settings.dashBufferTime / Time.fixedDeltaTime);
            guestInput.PressDash();
            yield return Steps(1);
            Assert.IsTrue(guest.IsDashing);

            // The next dash is allowed `cooldown` steps after the first. This press is one step too old by then.
            yield return Steps(cooldown - buffer - 2);
            guestInput.PressDash();
            for (int i = 0; i < buffer + 4; i++)
            {
                yield return Steps(1);
                Assert.IsFalse(guest.IsDashing, "pressed far too early");
            }

            guestInput.PressDash();
            yield return Steps(1);
            Assert.IsTrue(guest.IsDashing);
            yield return Steps(cooldown - 4);
            guestInput.PressDash();
            yield return Steps(1);
            Assert.IsFalse(guest.IsDashing, "not allowed yet");
            yield return Steps(3);
            Assert.IsTrue(guest.IsDashing, "dashed once it was");
        }

        [UnityTest]
        public IEnumerator JumpAndDashPressedJustBeforeLandingBothHappen()
        {
            yield return Play();
            guest.Teleport(new Vector2(0f, 10f));
            guestInput.PressDash();
            yield return Steps(1);
            Assert.IsTrue(guest.IsDashing, "the air dash is used");
            for (int i = 0; i < 200 && guest.Position.y > RestingY + 1.4f; i++)
                yield return Steps(1);
            Assert.IsFalse(guest.IsGrounded, "still falling");

            guestInput.PressJump();
            guestInput.PressDash();
            yield return JumpsThenDashes();
        }

        [UnityTest]
        public IEnumerator JumpAndDashPressedTogetherOnTheGroundBothHappen()
        {
            yield return Play();
            guestInput.PressJump();
            guestInput.PressDash();
            yield return JumpsThenDashes();
        }

        private IEnumerator JumpsThenDashes()
        {
            for (int i = 0; i < 10 && guest.Velocity.y <= 0f; i++)
            {
                yield return Steps(1);
                Assert.IsFalse(guest.IsDashing, "the jump comes first");
            }
            Assert.Greater(guest.Velocity.y, 0f, "jumped");
            yield return DashesClearOfAWave();
        }

        /// <summary>The dash comes at once to the eye, but not before the jump has cleared a Slam's wave.</summary>
        private IEnumerator DashesClearOfAWave()
        {
            for (int i = 0; i < 4 && !guest.IsDashing; i++)
                yield return Steps(1);
            Assert.IsTrue(guest.IsDashing, "and dashed within a few steps");
            float wave = BellSettings.Current.waveSize.y;
            while (guest.IsDashing)
            {
                Assert.Greater(guest.Position.y - HalfSize, FloorTop + wave, "dashing into the wave");
                yield return Steps(1);
            }
        }

        [UnityTest]
        public IEnumerator ADashPressedRightAfterAJumpAlsoClearsAWave()
        {
            yield return Play();
            guestInput.PressJump();
            yield return Steps(1);
            guestInput.PressDash();
            yield return DashesClearOfAWave();
        }

        [UnityTest]
        public IEnumerator WallsStopRunningAndDashing()
        {
            yield return Play();
            Block(left: 5f, bottom: FloorTop, right: 6f, top: 8f);
            guest.Teleport(new Vector2(2f, RestingY));

            guestInput.Move = 1f;
            yield return Steps(30);
            guestInput.PressDash();
            yield return Steps(10);

            Assert.AreEqual(5f - HalfSize, guest.Position.x, 0.03f);
        }

        [UnityTest]
        public IEnumerator DelayedGuestMovesAtOnceOnTheirOwnScreen()
        {
            rig.SimulateBadConnection(roundTripMs: 150, packetLoss: 0.02);
            yield return Play();
            LanternSpirit hostsView = FriendSeenBy(rig.Host);
            float ownStart = guest.Position.x, hostsViewStart = hostsView.transform.position.x;

            guestInput.Move = 1f;
            yield return Steps(1);

            Assert.Greater(guest.Position.x, ownStart, "the Guest's own Lantern Spirit, one step after pressing");
            Assert.AreEqual(hostsViewStart, hostsView.transform.position.x, 0.01f, "the Host cannot have seen it yet");

            guestInput.PressJump();
            yield return Steps(1);
            Assert.Greater(guest.Position.y, RestingY + 0.2f, "the Guest's jump, one step after pressing");
        }

        [UnityTest]
        public IEnumerator FriendMovesSmoothlyWithDelayAndPacketLoss()
        {
            // The largest movement allowed between two drawn frames: about two frames of a dash at 60 fps.
            const float largestStep = 0.75f;
            // The longest a friend may stand still on screen while really running.
            const float longestStall = 0.12f;

            rig.SimulateBadConnection(roundTripMs: 150, packetLoss: 0.02);
            yield return Play();
            host.Teleport(new Vector2(-30f, RestingY));
            guest.Teleport(new Vector2(30f, RestingY));
            yield return new WaitForSeconds(1f);

            int oldFrameRate = Application.targetFrameRate, oldVSync = QualitySettings.vSyncCount;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
            try
            {
                Transform hostsView = FriendSeenBy(rig.Host).transform;
                Transform guestsView = FriendSeenBy(rig.Guest).transform;
                var watchHost = new Watch(hostsView);
                var watchGuest = new Watch(guestsView);
                float startX = hostsView.position.x;

                hostInput.Move = 1f;
                guestInput.Move = -1f;
                float began = Time.time;
                bool jumped = false, dashed = false;
                while (Time.time - began < 3f)
                {
                    yield return null;
                    float t = Time.time - began;
                    watchHost.Sample(t > 0.5f && t < 1.5f, largestStep);
                    watchGuest.Sample(t > 0.5f && t < 1.5f, largestStep);
                    if (!jumped && t > 1.6f) { hostInput.PressJump(); guestInput.PressJump(); jumped = true; }
                    if (!dashed && t > 2.4f) { hostInput.PressDash(); guestInput.PressDash(); dashed = true; }
                }
                hostInput.Move = guestInput.Move = 0f;
                hostInput.JumpHeld = guestInput.JumpHeld = false;
                float stopped = Time.time;
                while (Time.time - stopped < 1.5f)
                {
                    yield return null;
                    watchHost.Sample(false, largestStep);
                    watchGuest.Sample(false, largestStep);
                }

                Assert.Greater(startX - hostsView.position.x, 15f, "the Host really saw the Guest travel");
                foreach ((Watch watch, string who) in new[] { (watchHost, "Guest on the Host's screen"), (watchGuest, "Host on the Guest's screen") })
                {
                    Debug.Log($"{who}: largest step {watch.LargestStep:F3}, longest stall {watch.LongestStall:F3} s");
                    Assert.LessOrEqual(watch.LargestStep, largestStep, $"{who}: largest step in one frame");
                    Assert.LessOrEqual(watch.LongestStall, longestStall, $"{who}: longest stall while running");
                }
                Assert.Less(Vector2.Distance(hostsView.position, guest.Position), 0.05f, "final position seen by Host");
                Assert.Less(Vector2.Distance(guestsView.position, host.Position), 0.05f, "final position seen by Guest");
            }
            finally
            {
                Application.targetFrameRate = oldFrameRate;
                QualitySettings.vSyncCount = oldVSync;
            }
        }

        [UnityTest]
        public IEnumerator MovementIsTheSameAtLowAndHighFrameRates()
        {
            yield return Play();
            var slow = new List<Vector2>();
            var fast = new List<Vector2>();

            yield return Record(1f / 25f, slow);
            yield return Record(1f / 240f, fast);

            Assert.AreEqual(slow.Count, fast.Count);
            for (int i = 0; i < slow.Count; i++)
                Assert.Less(Vector2.Distance(slow[i], fast[i]), 0.001f, $"step {i}: {slow[i]} against {fast[i]}");
        }

        [UnityTest]
        public IEnumerator OtherCodeCanPushOrTakeOverMovement()
        {
            yield return Play();

            guest.AddVelocity(new Vector2(0f, 15f));
            yield return Steps(5);
            Assert.Greater(guest.Position.y, RestingY + 1f, "pushed upwards");
            Assert.Greater(guest.Velocity.y, 0f, "a push is not cut short like a released jump");
            yield return Until(() => guest.IsGrounded, "the Guest to land");

            var lift = new Lift(steps: 10);
            guestInput.Move = 1f;
            float x = guest.Position.x;
            guest.TakeControl(lift);
            yield return Steps(10);
            Assert.AreEqual(x, guest.Position.x, 0.001f, "running is ignored while taken over");
            Assert.AreEqual(RestingY + 10 * 5f * Time.fixedDeltaTime, guest.Position.y, 0.01f);

            yield return Steps(3);
            Assert.Greater(guest.Position.x, x, "control comes back afterwards");

            guest.TakeControl(lift = new Lift(steps: 1000));
            yield return Steps(2);
            guest.ReleaseControl(lift);
            x = guest.Position.x;
            yield return Steps(3);
            Assert.Greater(guest.Position.x, x, "control comes back on release");
        }

        [UnityTest]
        public IEnumerator OnlyTheOwnersLanternSpiritIsMovedByThisPc()
        {
            yield return Play();

            Assert.IsFalse(FriendSeenBy(rig.Host).Movement.enabled);
            Assert.IsFalse(FriendSeenBy(rig.Guest).Movement.enabled);
            Assert.IsTrue(host.enabled && guest.enabled);
        }

        [UnityTest]
        public IEnumerator CameraFollowsOnlyTheLocalPlayer()
        {
            yield return Play();
            var holder = new GameObject("Test camera", typeof(Camera));
            scenery.Add(holder);
            holder.transform.position = new Vector3(0f, 0f, -10f);
            var follow = holder.AddComponent<FollowCamera>();
            follow.Network = rig.Guest;
            yield return null;

            Assert.AreSame(OwnSpirit(rig.Guest), follow.Target);
            Assert.AreEqual(guest.Position.x, holder.transform.position.x, 0.05f);
            Assert.AreEqual(-10f, holder.transform.position.z, "the camera keeps its distance");

            // The friend runs away; the camera stays put.
            float x = holder.transform.position.x;
            hostInput.Move = 1f;
            yield return Steps(40);
            yield return null;
            Assert.AreEqual(x, holder.transform.position.x, 0.05f);

            hostInput.Move = 0f;
            guestInput.Move = -1f;
            yield return Steps(100);
            Assert.AreEqual(guest.Position.x, holder.transform.position.x, 1.5f, "keeps up while running");
        }

        [UnityTest]
        public IEnumerator SpiritsLandOnTheFloorOfTheTestRoom()
        {
            GameObject room = Object.Instantiate(Resources.Load<GameObject>("TestRoom"));
            rig.AlsoForGuest(room);
            scenery.Add(room);
            yield return rig.Connect();
            yield return new WaitForSeconds(0.5f);

            foreach (NetworkManager side in new[] { rig.Host, rig.Guest })
            {
                LanternMovement own = OwnSpirit(side).Movement;
                Assert.IsTrue(own.IsGrounded, $"{side.name} is standing");
                Assert.AreEqual(RestingY, own.Position.y, 0.03f, $"{side.name} height");
            }
        }

        [Test]
        public void KeyboardAndControllerBothWork()
        {
            // A test run has no focused window; let the virtual devices through anyway.
            InputSettings inputSettings = InputSystem.settings;
            var background = inputSettings.backgroundBehavior;
            var inEditor = inputSettings.editorInputBehaviorInPlayMode;
            inputSettings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            inputSettings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            var gamepad = InputSystem.AddDevice<Gamepad>();
            var devices = new DeviceInput(InputSystem.actions);
            try
            {
                Send(keyboard, new KeyboardState(Key.D, Key.Space, Key.LeftShift));
                AssertReads(devices.Read(), 1f, "keyboard");
                Assert.IsFalse(devices.Read().JumpPressed, "a press is only reported once");
                Send(keyboard, new KeyboardState(Key.LeftArrow));
                Assert.AreEqual(-1f, devices.Read().Move, "left arrow");
                Send(keyboard, new KeyboardState());
                devices.Read();

                Send(gamepad, new GamepadState { leftStick = new Vector2(-1f, 0f) }
                    .WithButton(GamepadButton.South).WithButton(GamepadButton.RightShoulder));
                AssertReads(devices.Read(), -1f, "controller");
                Send(gamepad, new GamepadState().WithButton(GamepadButton.DpadRight));
                Assert.AreEqual(1f, devices.Read().Move, "controller D-pad");

                // A tap that is over before the next physics step still counts.
                Send(gamepad, new GamepadState());
                devices.Read();
                Send(gamepad, new GamepadState().WithButton(GamepadButton.South));
                Send(gamepad, new GamepadState());
                MovementInput tap = devices.Read();
                Assert.IsTrue(tap.JumpPressed && !tap.JumpHeld, "a quick tap");
            }
            finally
            {
                devices.Dispose();
                InputSystem.RemoveDevice(keyboard);
                InputSystem.RemoveDevice(gamepad);
                inputSettings.backgroundBehavior = background;
                inputSettings.editorInputBehaviorInPlayMode = inEditor;
            }
        }

        private static void Send<T>(InputDevice device, T state) where T : struct, IInputStateTypeInfo
        {
            InputSystem.QueueStateEvent(device, state);
            InputSystem.Update();
        }

        private static void AssertReads(MovementInput input, float move, string from)
        {
            Assert.AreEqual(move, input.Move, 0.01f, $"{from} move");
            Assert.IsTrue(input.JumpHeld && input.JumpPressed, $"{from} jump");
            Assert.IsTrue(input.DashPressed, $"{from} dash");
        }

        private IEnumerator Play()
        {
            Block(left: -200f, bottom: FloorTop - 2f, right: 200f, top: FloorTop);
            yield return rig.Connect();
            host = OwnSpirit(rig.Host).Movement;
            guest = OwnSpirit(rig.Guest).Movement;
            host.InputSource = hostInput;
            guest.InputSource = guestInput;
            settings = guest.Settings;
            yield return Until(() => host.IsGrounded && guest.IsGrounded, "both Lantern Spirits to land");
        }

        private void Block(float left, float bottom, float right, float top)
        {
            var block = new GameObject("Block") { layer = LayerMask.NameToLayer("Ground") };
            block.transform.position = new Vector2((left + right) / 2f, (bottom + top) / 2f);
            block.AddComponent<BoxCollider2D>().size = new Vector2(right - left, top - bottom);
            rig.AlsoForGuest(block);
            Physics2D.SyncTransforms();
            scenery.Add(block);
        }

        private static IEnumerator Steps(int count)
        {
            for (int i = 0; i < count; i++)
                yield return new WaitForFixedUpdate();
        }

        private static IEnumerator Until(System.Func<bool> condition, string what)
        {
            for (int i = 0; i < 500 && !condition(); i++)
                yield return new WaitForFixedUpdate();
            Assert.IsTrue(condition(), $"Waited 500 steps for {what}.");
        }

        private IEnumerator MeasureJump(int holdSteps, System.Action<float> result)
        {
            float ground = guest.Position.y, highest = ground;
            guestInput.PressJump();
            for (int i = 0; i < 100; i++)
            {
                if (i == holdSteps) guestInput.JumpHeld = false;
                yield return Steps(1);
                highest = Mathf.Max(highest, guest.Position.y);
            }
            guestInput.JumpHeld = false;
            result(highest - ground);
        }

        private IEnumerator Record(float frameTime, List<Vector2> path)
        {
            guestInput.Move = 0f;
            guestInput.JumpHeld = false;
            guest.Teleport(new Vector2(0f, RestingY));
            yield return Steps(30);
            Time.captureDeltaTime = frameTime;
            guestInput.Move = 1f;
            guestInput.PressJump();
            for (int i = 0; i < 60; i++)
            {
                if (i == 40) guestInput.PressDash();
                yield return Steps(1);
                path.Add(guest.Position);
            }
            Time.captureDeltaTime = 0f;
        }

        private IEnumerator WaitForFriendsViews(Vector2 hostAt, Vector2? guestAt)
        {
            Transform guestsView = FriendSeenBy(rig.Guest).transform;
            yield return HostGuestRig.WaitUntil(
                () => Vector2.Distance(guestsView.position, hostAt) < 0.05f, "the Guest to see where the Host is");
            if (guestAt == null)
                yield break;
            Transform hostsView = FriendSeenBy(rig.Host).transform;
            yield return HostGuestRig.WaitUntil(
                () => Vector2.Distance(hostsView.position, guestAt.Value) < 0.05f, "the Host to see where the Guest is");
        }

        private static LanternSpirit OwnSpirit(NetworkManager side) =>
            HostGuestRig.SpiritsSeenBy(side).Single(spirit => spirit.IsOwner);

        private static LanternSpirit FriendSeenBy(NetworkManager side) =>
            HostGuestRig.SpiritsSeenBy(side).Single(spirit => !spirit.IsOwner);

        private sealed class Watch
        {
            public float LargestStep, LongestStall;
            private readonly Transform seen;
            private Vector3 last;
            private float stall;

            public Watch(Transform seen)
            {
                this.seen = seen;
                last = seen.position;
            }

            public void Sample(bool runningSteadily, float largestAllowed)
            {
                float step = Vector2.Distance(seen.position, last);
                last = seen.position;
                LargestStep = Mathf.Max(LargestStep, step);
                stall = runningSteadily && step < 0.001f ? stall + Time.deltaTime : 0f;
                LongestStall = Mathf.Max(LongestStall, stall);
            }
        }

        private sealed class Lift : IMovementControl
        {
            private int steps;

            public Lift(int steps) => this.steps = steps;

            public bool Step(ref Vector2 velocity, in MovementInput input, float deltaTime)
            {
                velocity = Vector2.up * 5f;
                return --steps > 0;
            }
        }
    }
}
