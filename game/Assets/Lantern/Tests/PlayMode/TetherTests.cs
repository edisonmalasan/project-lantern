using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FishNet.Component.Transforming;
using FishNet.Managing;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using GameRules = Lantern.Rules;

namespace Lantern.Tests
{
    /// <summary>
    /// The Tether, seen from a real Host and Guest: aiming, swinging, letting go, what the friend sees
    /// and every way it ends. Expected values come from the Tether asset where they can.
    /// </summary>
    public sealed class TetherTests
    {
        private const float FloorTop = -1f;
        private const float RestingY = FloorTop + 0.4f;
        // The gap in the test room runs from here to there.
        private const float GapStart = 8f;
        private const float GapEnd = 24f;
        // Past this, a Lantern Spirit has landed on the far side of it.
        private const float FarSide = GapEnd - 0.4f;

        private readonly List<GameObject> scenery = new List<GameObject>();
        // Made afresh for every test: NUnit runs them all on one object, and a held button would carry over.
        private ScriptedInput hostInput, guestInput;
        private ScriptedTether hostThread, guestThread;
        private HostGuestRig rig;
        private LanternMovement host, guest;
        private LanternTether hostTether, guestTether;
        private TetherSettings settings;
        private string originalSettings;
        private int nextNumber;

        [SetUp]
        public void CreateRig()
        {
            rig = new HostGuestRig();
            nextNumber = 100;
            hostInput = new ScriptedInput();
            guestInput = new ScriptedInput();
            hostThread = new ScriptedTether();
            guestThread = new ScriptedTether();
        }

        [UnityTearDown]
        public IEnumerator ShutDownRig()
        {
            Time.captureDeltaTime = 0f;
            // Some tests change the tuning numbers; put the real ones back.
            if (originalSettings != null)
                JsonUtility.FromJsonOverwrite(originalSettings, settings);
            originalSettings = null;
            foreach (GameObject thing in scenery)
                Object.Destroy(thing);
            scenery.Clear();
            yield return rig.Shutdown();
        }

        [UnityTest]
        public IEnumerator WorldGroundAndTheThreadUseBlocksUntilLeaving()
        {
            yield return Play();
            var world = new GameRules.World(40, 40);
            for (int x = 0; x < world.Width; x++)
            {
                world[new GameRules.Spot(x, 8)] = new GameRules.Block(GameRules.BlockKind.Stone);
                world[new GameRules.Spot(x, 11)] = new GameRules.Block(GameRules.BlockKind.Timber, GameRules.BlockShape.Platform);
            }
            var roof = new GameRules.Spot(16, 16);
            world[roof] = new GameRules.Block(GameRules.BlockKind.Stone);
            var server = new GameRules.WorldHost(new GameRules.SavedWorld(System.Guid.NewGuid(), "Room", world));
            LanternSpirit own = OwnSpirit(rig.Host);
            host.Teleport(new Vector2(16.5f, 12.4f));
            Assert.AreEqual(0.8f, host.WorldBody.Width, 0.0001f, "prefab width used by WorldSession");
            Assert.AreEqual(0.8f, host.WorldBody.Height, 0.0001f, "prefab height used by WorldSession");
            var wick = new GameRules.SavedCharacter(System.Guid.NewGuid(), "Wick", GameRules.Bag.ToStartWith());
            GameRules.WorldGuest me = server.JoinHere(1, wick, host.WorldBody);
            own.EnterWorld(me, 1, new Dictionary<int, LanternSpirit> { [1] = own });
            yield return Steps(3);
            Assert.IsTrue(host.IsGrounded);
            Assert.AreEqual(12.4f, host.Reachable(Vector2.down * 5f).y, 0.01f, "a pull stops on the Platform");
            hostThread.Aim = Vector2.up;
            hostThread.Press();
            yield return Steps(3);
            Assert.AreEqual(GameRules.ThreadEnd.OnBlock(roof, GameRules.CellSide.Bottom), server.ThreadOf(1));
            Assert.IsTrue(hostTether.IsAttached);
            yield return null;
            Assert.IsTrue(hostTether.Line.enabled);
            Assert.Less(Vector2.Distance(hostTether.Line.GetPosition(1), new Vector2(16.5f, 16f)), 0.01f);
            world[roof] = world[roof].Dug();
            server.Changed(roof);
            yield return Steps(2);
            Assert.IsFalse(hostTether.IsAttached);
            Assert.IsFalse(host.IsControlled);
            hostThread.LetGo();
            hostInput.Vertical = -1;
            yield return Steps(30);
            Assert.AreEqual(9.4f, host.Position.y, 0.01f, "Down passes the Platform and stops on stone");
            Assert.IsTrue(host.IsGrounded);
            own.LeaveWorld();
            host.Teleport(new Vector2(0f, RestingY));
            yield return Steps(3);
            Assert.IsTrue(host.IsGrounded, "the room's box cast is back");
        }

        [UnityTest]
        public IEnumerator WorldFriendsSeeTheSameThreadAndCanShakeOffAPull()
        {
            yield return Play();
            var world = new GameRules.World(40, 40);
            for (int x = 0; x < world.Width; x++)
                world[new GameRules.Spot(x, 8)] = new GameRules.Block(GameRules.BlockKind.Stone);
            var server = new GameRules.WorldHost(new GameRules.SavedWorld(System.Guid.NewGuid(), "Room", world));
            GameRules.SavedCharacter Character(string name) =>
                new GameRules.SavedCharacter(System.Guid.NewGuid(), name, GameRules.Bag.ToStartWith());
            LanternSpirit own = OwnSpirit(rig.Host), friend = FriendSeenBy(rig.Host);
            host.Teleport(new Vector2(16.5f, 9.4f));
            guest.Teleport(new Vector2(20.5f, 9.4f));
            GameRules.WorldGuest wick = server.JoinHere(1, Character("Wick"), host.WorldBody);
            GameRules.WorldGuest reed = server.JoinHere(2, Character("Reed"), guest.WorldBody);
            var here = new Dictionary<int, LanternSpirit> { [1] = own, [2] = friend };
            var there = new Dictionary<int, LanternSpirit> { [1] = FriendSeenBy(rig.Guest), [2] = OwnSpirit(rig.Guest) };
            foreach (int id in here.Keys)
            {
                here[id].EnterWorld(wick, id, here);
                there[id].EnterWorld(reed, id, there);
            }
            yield return Until(() => Vector2.Distance(friend.transform.position, guest.Position) < 0.1f &&
                Vector2.Distance(there[1].transform.position, host.Position) < 0.1f, "both friends in the World");
            hostThread.Aim = Vector2.right;
            hostThread.Press();
            yield return Steps(2);
            Assert.AreEqual(GameRules.ThreadEnd.OnPlayer(2), server.ThreadOf(1));
            yield return null;
            Assert.IsTrue(there[1].GetComponent<LanternTether>().Line.enabled);
            hostThread.LetGo();
            yield return Steps(2);
            Assert.IsTrue(guestTether.IsPulled);
            // A wall arrives during the pull. There are no colliders on it.
            for (int y = 9; y <= 11; y++)
            {
                var spot = new GameRules.Spot(18, y);
                world[spot] = new GameRules.Block(GameRules.BlockKind.Stone);
                server.Changed(spot);
            }
            yield return Steps(7);
            Assert.AreEqual(19.4f, guest.Position.x, 0.01f, "the pull stops at the new wall");
            Assert.IsTrue(guestTether.IsPulled);
            guestInput.PressJump();
            yield return Steps(2);
            Assert.IsFalse(guestTether.IsPulled);
            Assert.IsFalse(guest.IsControlled);
            foreach (int id in here.Keys)
            {
                here[id].LeaveWorld();
                there[id].LeaveWorld();
            }
        }

        [UnityTest]
        public IEnumerator AttachesInReachButNotOutOfReachOrThroughGround()
        {
            yield return Play();
            TetherTarget hook = Hook(0f, RestingY + settings.reach - 0.2f);
            yield return Steps(2);

            Assert.AreSame(hook, guestTether.Aimed, "the hook that would be chosen, before pressing");
            Assert.IsTrue(hook.IsHighlighted, "it is shown");
            Assert.IsFalse(guestTether.IsAttached, "nothing attaches without the button");
            yield return Attach(guestThread, guestTether);
            Assert.AreSame(hook, guestTether.Shown);
            yield return AssertLine(guestTether, hook);
            guestThread.LetGo();
            yield return Steps(2);
            Assert.IsFalse(guestTether.IsAttached);

            hook.transform.position = new Vector2(0f, RestingY + settings.reach + 0.3f);
            yield return Refused("out of reach");

            hook.transform.position = new Vector2(0f, 3f);
            GameObject roof = Block(-3f, 1f, 3f, 1.5f);
            yield return Refused("behind Ground");
            Assert.IsFalse(hook.IsHighlighted);

            Object.DestroyImmediate(roof);
            yield return Attach(guestThread, guestTether);
        }

        [UnityTest]
        public IEnumerator TheHookNearestTheAimIsChosen()
        {
            yield return Play();
            TetherTarget left = Hook(-3f, 3f);
            TetherTarget right = Hook(3f, 3f);

            yield return Steps(2);
            Assert.AreSame(right, guestTether.Aimed, "no aim given: up and forward");
            guestThread.Steer = Vector2.left;
            yield return Steps(2);
            Assert.AreSame(left, guestTether.Aimed, "the movement direction aims");
            Assert.IsTrue(left.IsHighlighted && !right.IsHighlighted);
            guestThread.Aim = new Vector2(1f, 1f).normalized;
            yield return Steps(2);
            Assert.AreSame(right, guestTether.Aimed, "the mouse or right stick wins over movement");
            guestThread.Aim = Vector2.down;
            yield return Steps(2);
            Assert.IsNull(guestTether.Aimed, "aiming well away from every hook");
        }

        [UnityTest]
        public IEnumerator PressingJustBeforeAHookComesIntoReachStillAttaches()
        {
            yield return Play();
            TetherTarget hook = Hook(0f, 20f);
            yield return Steps(2);
            int early = Mathf.RoundToInt(settings.pressEarlyTime / Time.fixedDeltaTime);

            foreach ((int wait, bool works) in new[] { (early - 2, true), (early + 3, false) })
            {
                hook.transform.position = new Vector2(0f, 20f);
                guestThread.LetGo();
                yield return Steps(2);
                guestThread.Press();
                yield return Steps(wait);
                hook.transform.position = new Vector2(0f, 3f);
                yield return Steps(2);
                Assert.AreEqual(works, guestTether.IsAttached, $"pressed {wait} steps before the hook was in reach");
            }
        }

        [UnityTest]
        public IEnumerator ArrivingSpeedCarriesIntoTheSwingAndTheTetherNeverStretches()
        {
            yield return Play();
            TetherTarget hook = Hook(0f, 20f);
            yield return FallBeside(hook, guest);
            float arriving = guest.Velocity.magnitude;

            yield return Attach(guestThread, guestTether);
            Assert.Greater(guest.Velocity.magnitude, 0.85f * arriving, "speed right after catching");

            float length = guestTether.Length, farthestRight = 0f, fastest = 0f;
            for (int i = 0; i < 120; i++)
            {
                yield return Steps(1);
                float distance = Vector2.Distance(guest.Position, hook.Position);
                Assert.LessOrEqual(distance, length + 0.02f, $"stretched at step {i}");
                if (guest.Position.y < hook.Position.y - 2f)
                    Assert.AreEqual(length, distance, 0.05f, $"the length jitters at step {i}");
                farthestRight = Mathf.Max(farthestRight, guest.Position.x);
                fastest = Mathf.Max(fastest, guest.Velocity.magnitude);
            }
            Assert.Greater(farthestRight, 3f, "swung through to the other side");
            Assert.Greater(fastest, 10f);
        }

        [UnityTest]
        public IEnumerator HoldingLeftAndRightBuildsUpASwingFromHangingButNeverOverTheTop()
        {
            yield return Play();
            TetherTarget hook = Hook(0f, 20f);
            guest.Teleport(new Vector2(0f, 15f));
            yield return Attach(guestThread, guestTether);

            float highest = guest.Position.y;
            for (int i = 0; i < 600; i++)
            {
                guestInput.Move = guest.Velocity.x >= 0f ? 1f : -1f;
                yield return Steps(1);
                highest = Mathf.Max(highest, guest.Position.y);
                Assert.AreEqual(guestTether.Length, Vector2.Distance(guest.Position, hook.Position), 0.1f,
                    $"slack at step {i}");
            }
            Assert.Greater(highest, 17f, "pumped from hanging straight down to a wide swing");
            Assert.Less(highest, hook.Position.y + 0.3f, "but never wound over the top");
        }

        [UnityTest]
        public IEnumerator SpeedNeverPassesTheCapWhileSwingingOrAfterLettingGo()
        {
            yield return Play();
            Change(s => { s.swingPush = 300f; s.swingGravity = 150f; s.releaseJumpSpeed = 100f; });
            TetherTarget hook = Hook(0f, 30f);
            guest.Teleport(new Vector2(0f, 25f));
            yield return Attach(guestThread, guestTether);

            float fastest = 0f;
            for (int i = 0; i < 100; i++)
            {
                guestInput.Move = guest.Velocity.x >= 0f ? 1f : -1f;
                yield return Steps(1);
                fastest = Mathf.Max(fastest, guest.Velocity.magnitude);
            }
            Assert.LessOrEqual(fastest, settings.maxSpeed + 0.01f);
            Assert.Greater(fastest, 0.9f * settings.maxSpeed, "the swing really reached the cap");

            // The jump asks for far more than the cap. Afterwards the fall is an ordinary one.
            guestInput.PressJump();
            for (int i = 0; i < 40; i++)
            {
                yield return Steps(1);
                Vector2 velocity = guest.Velocity;
                string when = $"{i} steps after letting go";
                Assert.LessOrEqual(Mathf.Abs(velocity.x), settings.maxSpeed + 0.01f, when);
                Assert.LessOrEqual(velocity.y, settings.maxSpeed + 0.01f, when);
                Assert.GreaterOrEqual(velocity.y, -guest.Settings.maxFallSpeed - 0.01f, when);
            }
        }

        [UnityTest]
        public IEnumerator LettingGoKeepsTheSpeedAndStillAllowsSteering()
        {
            yield return Play();
            TetherTarget hook = Hook(0f, 30f);
            yield return FallBeside(hook, guest);
            yield return Attach(guestThread, guestTether);
            yield return Until(() => guest.Position.x > 0f, "the swing to pass the bottom");
            float speed = guest.Velocity.x;
            Assert.Greater(speed, settings.releaseAirDrag + guest.Settings.runSpeed, "fast enough to tell");

            guestThread.LetGo();
            yield return Steps(15);
            Assert.IsFalse(guestTether.IsAttached);
            float allowedLoss = settings.releaseAirDrag * 16 * Time.fixedDeltaTime + 0.5f;
            Assert.Greater(guest.Velocity.x, speed - allowedLoss, "normal air slowing would have stopped this");

            float before = guest.Velocity.x;
            guestInput.Move = -1f;
            yield return Steps(5);
            Assert.AreEqual(before - guest.Settings.airAcceleration * 5 * Time.fixedDeltaTime, guest.Velocity.x, 0.5f,
                "holding the other way steers as quickly as usual");
        }

        [UnityTest]
        public IEnumerator JumpAndDashLeaveTheSwingAtOnce()
        {
            yield return Play();
            TetherTarget hook = Hook(0f, 30f);
            yield return FallBeside(hook, guest);
            // Use up the air dash first: catching a hook gives it back.
            guestInput.PressDash();
            yield return Steps(1);
            yield return Attach(guestThread, guestTether);
            yield return Steps(5);

            float upwards = Mathf.Max(guest.Velocity.y, 0f);
            guestInput.PressJump();
            yield return Steps(1);
            Assert.IsFalse(guestTether.IsAttached, "jump lets go");
            float jumped = upwards + settings.releaseJumpSpeed;
            Assert.AreEqual(jumped - guest.Settings.RiseGravity * Time.fixedDeltaTime, guest.Velocity.y, 1.5f,
                "and jumps");
            guestInput.JumpHeld = false;
            yield return Steps(2);
            Assert.Greater(guest.Velocity.y, 0.5f * jumped, "a tap is not cut short like an ordinary jump");

            guestThread.LetGo();
            yield return Steps(1);
            yield return Attach(guestThread, guestTether);
            // Past the dash cooldown, so only the air dash matters.
            yield return Steps(10);
            guestInput.PressDash();
            yield return Steps(1);
            Assert.IsFalse(guestTether.IsAttached, "dash lets go");
            Assert.IsTrue(guest.IsDashing, "and dashes in the same step");
        }

        [UnityTest]
        public IEnumerator TheTestRoomGapCannotBeCrossedByRunningJumpingAndDashing()
        {
            yield return PlayInTestRoom();

            // Where to jump, how many steps later to dash (-1 for never), and where to dash along the
            // ground first. The last ones are the furthest reaching found.
            foreach ((float jumpAt, int dashAfter, float groundDashAt) in new[]
            {
                (7.8f, -1, 0f), (9f, -1, 0f), (7.8f, 18, 0f), (9f, 28, 0f),
                (8.6f, 27, 6.5f), (10f, 28, 7.2f), (10f, 31, 7.6f),
            })
                yield return RunAtTheGap(jumpAt, dashAfter, groundDashAt);
        }

        [UnityTest]
        public IEnumerator TheTestRoomGapCanBeCrossedBySwinging()
        {
            yield return PlayInTestRoom();
            TetherTarget near = RoomHook(2), far = RoomHook(3);

            foreach (bool jumpOff in new[] { false, true })
            {
                yield return PutBack(guest, new Vector2(3f, RestingY));
                guestThread.Steer = Vector2.right;
                guestInput.Move = 1f;
                yield return Until(() => guest.Position.x >= 7.6f, "the run up");
                guestInput.PressJump();
                yield return Steps(8);

                foreach (TetherTarget hook in new[] { near, far })
                {
                    yield return Until(() => Vector2.Distance(guest.Position, hook.Position) <= settings.reach,
                        "the hook to come into reach");
                    yield return Attach(guestThread, guestTether);
                    Assert.AreSame(hook, guestTether.Shown);
                    yield return Until(() => SwungPast(hook, 35f), "the swing to come up the other side");
                    if (jumpOff)
                        guestInput.PressJump();
                    else
                        guestThread.LetGo();
                    yield return Steps(1);
                    Assert.IsFalse(guestTether.IsAttached);
                    guestThread.LetGo();
                    yield return Steps(2);
                }

                yield return Until(() => guest.IsGrounded, "a landing");
                Assert.Greater(guest.Position.x, FarSide - 0.2f, $"on the far side (jumping off: {jumpOff})");
                Assert.AreEqual(RestingY, guest.Position.y, 0.05f);
                guestInput.Move = 0f;
                guestInput.JumpHeld = false;
            }
        }

        [UnityTest]
        public IEnumerator FallingInReturnsThePlayerToTheirSideWithoutGlidingOnTheFriendsScreen()
        {
            yield return PlayInTestRoom();
            Transform hostsView = FriendSeenBy(rig.Host).transform;

            // Where to start, which way to run, and where the way back puts you: a few steps from the edge.
            foreach ((float from, float direction, float back) in new[] { (3f, 1f, 5f), (29f, -1f, 27f) })
            {
                yield return PutBack(guest, new Vector2(from, RestingY));
                yield return HostGuestRig.WaitUntil(
                    () => Vector2.Distance(hostsView.position, guest.Position) < 0.05f, "the Host to see the start");
                guestInput.Move = direction;
                yield return Until(() => guest.Position.y < -3f, "the fall");
                guestInput.Move = 0f;
                yield return Until(() => guest.Position.y > -2f, "the return");

                var returnPoint = new Vector2(back, RestingY);
                Assert.Less(Vector2.Distance(guest.Position, returnPoint), 0.1f, "back where they came from");

                float deadline = Time.realtimeSinceStartup + 3f;
                while (Vector2.Distance(hostsView.position, returnPoint) > 0.1f)
                {
                    // A glide would pass under the floor beside the gap on its way back.
                    Vector2 seen = hostsView.position;
                    Assert.IsTrue(seen.y > -1.5f || (seen.x > GapStart - 0.5f && seen.x < GapEnd + 0.5f),
                        $"seen gliding at {seen}");
                    Assert.Less(Time.realtimeSinceStartup, deadline, "the Host never saw the return");
                    yield return null;
                }
            }
        }

        [UnityTest]
        public IEnumerator EachSideSeesTheOtherAttachAndSwingSmoothlyOnABadConnection()
        {
            const float largestStep = 0.75f;
            const float longestStall = 0.12f;

            rig.SimulateBadConnection(roundTripMs: 150, packetLoss: 0.02);
            yield return Play();
            TetherTarget hostHook = Hook(-30f, 20f), guestHook = Hook(30f, 20f);
            yield return PutBack(host, new Vector2(-30f, 15f));
            yield return PutBack(guest, new Vector2(30f, 15f));
            host.Teleport(new Vector2(-30f, 15f));
            guest.Teleport(new Vector2(30f, 15f));
            yield return Attach(hostThread, hostTether);
            yield return Attach(guestThread, guestTether);

            LanternTether hostsView = FriendSeenBy(rig.Host).GetComponent<LanternTether>();
            LanternTether guestsView = FriendSeenBy(rig.Guest).GetComponent<LanternTether>();
            yield return HostGuestRig.WaitUntil(
                () => hostsView.Shown == guestHook && guestsView.Shown == hostHook, "both to see both Tethers");

            int oldFrameRate = Application.targetFrameRate, oldVSync = QualitySettings.vSyncCount;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
            try
            {
                var views = new[] { new Swing(hostsView, guestHook, guestTether.Length),
                                    new Swing(guestsView, hostHook, hostTether.Length) };
                float began = Time.time;
                while (Time.time - began < 5f)
                {
                    hostInput.Move = host.Velocity.x >= 0f ? 1f : -1f;
                    guestInput.Move = guest.Velocity.x >= 0f ? 1f : -1f;
                    yield return null;
                    foreach (Swing view in views)
                        view.Sample(Time.time - began > 0.5f);
                }

                foreach (Swing view in views)
                {
                    Debug.Log($"Swing seen: largest step {view.LargestStep:F3}, longest stall {view.LongestStall:F3} s, " +
                              $"farthest from the hook {view.Farthest:F3}, nearest {view.Nearest:F3}, width {view.Width:F2}");
                    Assert.LessOrEqual(view.LargestStep, largestStep, "largest step in one frame");
                    Assert.LessOrEqual(view.LongestStall, longestStall, "longest stall while swinging");
                    Assert.LessOrEqual(view.Farthest, view.Length + 0.3f, "seen off the circle, outwards");
                    Assert.GreaterOrEqual(view.Nearest, view.Length - 0.6f, "seen off the circle, inwards");
                    Assert.Greater(view.Width, 4f, "really seen swinging");
                }
                yield return AssertLine(hostsView, guestHook);
                yield return AssertLine(guestsView, hostHook);
            }
            finally
            {
                Application.targetFrameRate = oldFrameRate;
                QualitySettings.vSyncCount = oldVSync;
            }

            hostThread.LetGo();
            guestThread.LetGo();
            yield return NothingShown(hostsView, guestsView);
        }

        [UnityTest]
        public IEnumerator ATargetOnAFriendIsShownOnBothScreensFromEachSidesOwnCopy()
        {
            yield return Play();
            host.Teleport(new Vector2(3f, RestingY));
            host.GetComponent<NetworkTransform>().Teleport();
            Transform seenByGuest = FriendSeenBy(rig.Guest).transform;
            for (int i = 0; i < 500 && Vector2.Distance(seenByGuest.position, host.Position) >= 0.1f; i++)
                yield return new WaitForFixedUpdate();
            Assert.Less(Vector2.Distance(seenByGuest.position, host.Position), 0.1f,
                $"the friend is seen at {seenByGuest.position:F3}, not {host.Position:F3}");

            // The Host's copy is put nearer the Guest, so it would be chosen if it were not skipped.
            TetherTarget hostCopy = TargetOn(host.transform, host.Position + Vector2.left);
            TetherTarget guestCopy = TargetOn(seenByGuest, seenByGuest.position);
            // Every spirit is also a friend to tether to. Only the targets added here are wanted.
            seenByGuest.GetComponent<FriendTarget>().enabled = false;

            guestThread.Aim = Vector2.right;
            yield return Attach(guestThread, guestTether);
            Assert.AreSame(guestCopy, guestTether.Shown);
            LanternTether seenByHost = FriendSeenBy(rig.Host).GetComponent<LanternTether>();
            yield return HostGuestRig.WaitUntil(() => seenByHost.Shown == hostCopy, "the Host to see it");

            Object.Destroy(guestCopy);
            yield return Steps(2);
            Assert.IsFalse(guestTether.IsAttached, "the target went");
            yield return NothingShown(guestTether, seenByHost);
        }

        [Test]
        public void ATargetThatIsGoneIsNeverTakenForARoomHookWithTheSameNumber()
        {
            TetherTarget hook = Hook(0f, 4f);
            var link = new TetherLink().AfterAttach(false, null, hook.Number, 1);
            Assert.AreSame(hook, link.Find());

            // What a link to a networked object reads as once that object is gone.
            link = link.AfterAttach(true, null, hook.Number, 2);
            Assert.IsNull(link.Find());
        }

        [Test]
        public void ALateMessageNeverEndsOrReplacesANewerTether()
        {
            TetherLink link = new TetherLink().AfterAttach(false, null, 1, 1).AfterAttach(false, null, 2, 2);

            Assert.IsTrue(link.AfterDetach(1).Attached, "the end of an older one");
            Assert.AreEqual(2, link.AfterAttach(false, null, 1, 1).Number, "an older one");
            Assert.IsFalse(link.AfterDetach(2).Attached, "its own end");
            Assert.IsFalse(link.AfterDetach(2).AfterAttach(false, null, 2, 2).Attached, "after its end");
            Assert.IsTrue(link.AfterDetach(2).AfterAttach(false, null, 3, 3).Attached, "the next one");
        }

        [UnityTest]
        public IEnumerator SomeoneJoiningMidSwingSeesTheTether()
        {
            TetherTarget hook = Hook(0f, 3f);
            Block(-200f, FloorTop - 2f, 200f, FloorTop);
            yield return rig.Connect(beforeGuestJoins: () => HostAttachesAlone(hook));

            LanternTether view = FriendSeenBy(rig.Guest).GetComponent<LanternTether>();
            yield return HostGuestRig.WaitUntil(() => view.Shown == hook, "the late Guest to see the Tether");
            yield return AssertLine(view, hook);
        }

        [UnityTest]
        public IEnumerator EveryEndingLeavesNothingAttachedOnEitherScreen()
        {
            yield return Play();
            TetherTarget hook = Hook(0f, 3f);
            LanternTether view = FriendSeenBy(rig.Host).GetComponent<LanternTether>();

            var endings = new (string name, System.Action end)[]
            {
                ("letting go", () => guestThread.LetGo()),
                ("a push", () => guest.AddVelocity(new Vector2(6f, 8f))),
                ("something else taking control", () => guest.TakeControl(new Lift(5))),
                ("moving the player instantly", () => guest.Teleport(new Vector2(0f, RestingY))),
                ("the pause menu", () => guestThread.Off = true),
                ("being stretched too far", () => hook.transform.position = new Vector2(30f, 3f)),
                ("the hook being switched off", () => hook.enabled = false),
                ("the hook being removed", () => Object.Destroy(hook.gameObject)),
            };

            foreach ((string name, System.Action end) in endings)
            {
                guestThread.Off = false;
                guestThread.LetGo();
                hook.enabled = true;
                hook.transform.position = new Vector2(0f, 3f);
                yield return PutBack(guest, new Vector2(0f, RestingY));
                yield return Steps(20);
                yield return Attach(guestThread, guestTether);
                yield return HostGuestRig.WaitUntil(() => view.Shown == hook, $"the Host to see it, before {name}");

                end();
                yield return Steps(3);
                Assert.IsFalse(guestTether.IsAttached, $"still attached after {name}");
                yield return NothingShown(guestTether, view);

                // The two sides share the hook object, so a switched-off hook hides the Tether whatever was
                // sent. Switched on again, it shows whether the Host was told.
                if (hook != null && !hook.enabled)
                {
                    hook.enabled = true;
                    yield return Steps(3);
                    Assert.IsNull(view.Shown, $"the Host was never told of {name}");
                    Assert.IsFalse(view.Line.enabled, $"the Host draws it again after {name}");
                }
            }
        }

        [UnityTest]
        public IEnumerator DespawningATetheredPlayerLeavesNoLine()
        {
            yield return Play();
            Hook(0f, 3f);
            yield return Attach(guestThread, guestTether);
            yield return HostGuestRig.WaitUntil(() => LinesShown() == 2, "both screens to draw it");

            rig.Host.ServerManager.Despawn(FriendSeenBy(rig.Host).gameObject);
            yield return HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(rig.Guest).Length == 1 && LinesShown() == 0, "the Tether to go");
        }

        [UnityTest]
        public IEnumerator ATetheredGuestDisconnectingLeavesNoLine()
        {
            yield return Play();
            Hook(0f, 3f);
            yield return Attach(guestThread, guestTether);
            yield return HostGuestRig.WaitUntil(() => LinesShown() == 2, "both screens to draw it");

            rig.Guest.ClientManager.StopConnection();
            yield return HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(rig.Host).Length == 1 && LinesShown() == 0, "the Tether to go");
        }

        [UnityTest]
        public IEnumerator TheHostLeavingLeavesNoLine()
        {
            yield return Play();
            Hook(0f, 3f);
            host.Teleport(new Vector2(0f, RestingY));
            yield return Attach(hostThread, hostTether);
            yield return Attach(guestThread, guestTether);
            yield return HostGuestRig.WaitUntil(() => LinesShown() == 4, "both screens to draw both");

            rig.Host.ClientManager.StopConnection();
            rig.Host.ServerManager.StopConnection(true);
            yield return HostGuestRig.WaitUntil(() => LinesShown() == 0, "every Tether to go");
        }

        [UnityTest]
        public IEnumerator SwingingIsTheSameAtLowAndHighFrameRates()
        {
            yield return Play();
            Hook(0f, 4f);
            var slow = new List<Vector2>();
            var fast = new List<Vector2>();

            yield return Record(1f / 25f, slow);
            yield return Record(1f / 240f, fast);

            Assert.AreEqual(slow.Count, fast.Count);
            for (int i = 0; i < slow.Count; i++)
                Assert.Less(Vector2.Distance(slow[i], fast[i]), 0.001f,
                    $"step {i}: {slow[i].ToString("F4")} against {fast[i].ToString("F4")}");
        }

        [UnityTest]
        public IEnumerator TheGapIsWellBeyondRunningAndWellWithinSwinging()
        {
            // The test room's near side and hooks, with no far side, to measure how far each way gets.
            Block(-40f, FloorTop - 2f, GapStart, FloorTop);
            yield return rig.Connect();
            Take();
            host.Teleport(new Vector2(-30f, RestingY));
            yield return Until(() => host.IsGrounded && guest.IsGrounded, "both Lantern Spirits to land");

            float jumping = 0f, dashing = 0f, everything = 0f, swinging = 0f;
            foreach (float jumpAt in new[] { 8.7f, 9f, 9.2f })
            {
                yield return Reach(jumpAt, -1, 0f, width => jumping = Mathf.Max(jumping, width));
                yield return Reach(jumpAt, 28, 0f, width => dashing = Mathf.Max(dashing, width));
            }
            foreach ((float jumpAt, int dashAfter, float groundDashAt) in new[]
                { (10f, 28, 7.2f), (10f, 31, 7.6f), (10.2f, 28, 7.6f), (9.6f, 28, 7f) })
                yield return Reach(jumpAt, dashAfter, groundDashAt, width => everything = Mathf.Max(everything, width));

            TetherTarget near = Hook(11.5f, 4f), far = Hook(19f, 4f);
            foreach ((float first, float second) in new[] { (45f, 40f), (50f, 45f), (35f, 45f) })
                yield return SwingReach(near, far, first, second, width => swinging = Mathf.Max(swinging, width));

            float gap = GapEnd - GapStart;
            Debug.Log($"Reach: run and jump {jumping:F2}, with an air dash {dashing:F2}, " +
                      $"with a ground dash first {everything:F2}, swinging {swinging:F2}. The gap is {gap:F2}.");
            Assert.Greater(gap, everything + 1.5f, "clearly further than anyone gets without the Tether");
            Assert.Less(gap, 0.75f * swinging, "a swing needs only about 0.7 of what a good one can do");
        }

        /// <summary>The widest gap this run and jump could cross, landing level with the take-off.</summary>
        private IEnumerator Reach(float jumpAt, int dashAfter, float groundDashAt, System.Action<float> width)
        {
            yield return PutBack(guest, new Vector2(3f, RestingY));
            guestInput.Move = 1f;
            bool groundDashed = groundDashAt <= 0f, jumped = false;
            int sinceJump = 0;
            float farthest = 0f;
            for (int i = 0; i < 400 && guest.Position.y > FloorTop - 1f; i++)
            {
                if (!groundDashed && guest.Position.x >= groundDashAt)
                {
                    guestInput.PressDash();
                    groundDashed = true;
                }
                if (!jumped && guest.Position.x >= jumpAt)
                {
                    guestInput.PressJump();
                    jumped = true;
                }
                if (jumped && ++sinceJump == dashAfter)
                    guestInput.PressDash();
                yield return Steps(1);
                if (guest.Position.y >= RestingY - 0.02f)
                    farthest = Mathf.Max(farthest, guest.Position.x);
            }
            width(farthest + 0.4f - GapStart);
        }

        /// <summary>The widest gap a two-hook swing could cross, letting go at these angles.</summary>
        private IEnumerator SwingReach(TetherTarget near, TetherTarget far, float first, float second,
            System.Action<float> width)
        {
            guestThread.LetGo();
            yield return PutBack(guest, new Vector2(3f, RestingY));
            guestThread.Steer = Vector2.right;
            guestInput.Move = 1f;
            yield return Until(() => guest.Position.x >= 7.6f, "the run up");
            guestInput.PressJump();
            yield return Steps(8);
            foreach ((TetherTarget hook, float angle) in new[] { (near, first), (far, second) })
            {
                yield return Until(() => Vector2.Distance(guest.Position, hook.Position) <= settings.reach,
                    "the hook to come into reach");
                yield return Attach(guestThread, guestTether);
                yield return Until(() => SwungPast(hook, angle), "the swing to come up the other side");
                guestThread.LetGo();
                yield return Steps(2);
            }

            float farthest = 0f;
            for (int i = 0; i < 400 && guest.Position.y > FloorTop - 1f; i++)
            {
                yield return Steps(1);
                if (guest.Position.y >= RestingY)
                    farthest = Mathf.Max(farthest, guest.Position.x);
            }
            width(farthest + 0.4f - GapStart);
        }

        private IEnumerator Play()
        {
            Block(-200f, FloorTop - 2f, 200f, FloorTop);
            yield return rig.Connect();
            Take();
            // Most tests are about the Guest, in the middle. Keep the Host out of the way.
            host.Teleport(new Vector2(-60f, RestingY));
            guest.Teleport(new Vector2(0f, RestingY));
            yield return Until(() => host.IsGrounded && guest.IsGrounded, "both Lantern Spirits to land");
            // A friend can be tethered to as well, so wait until the Guest sees the Host out of reach.
            Transform friend = FriendSeenBy(rig.Guest).transform;
            yield return Until(() => friend.position.x < -30f, "the Guest to see the Host gone");
        }

        private IEnumerator PlayInTestRoom()
        {
            scenery.Add(Object.Instantiate(Resources.Load<GameObject>("TestRoom")));
            yield return rig.Connect();
            Take();
            yield return Until(() => host.IsGrounded && guest.IsGrounded, "both Lantern Spirits to land");
        }

        private void Take()
        {
            host = OwnSpirit(rig.Host).Movement;
            guest = OwnSpirit(rig.Guest).Movement;
            hostTether = host.GetComponent<LanternTether>();
            guestTether = guest.GetComponent<LanternTether>();
            host.InputSource = hostInput;
            guest.InputSource = guestInput;
            hostTether.InputSource = hostThread;
            guestTether.InputSource = guestThread;
            settings = guestTether.Settings;
        }

        private IEnumerator HostAttachesAlone(TetherTarget hook)
        {
            LanternSpirit own = HostGuestRig.SpiritsSeenBy(rig.Host).Single();
            var tether = own.GetComponent<LanternTether>();
            own.Movement.InputSource = hostInput;
            tether.InputSource = hostThread;
            own.Movement.Teleport(new Vector2(0f, RestingY));
            yield return Attach(hostThread, tether);
            Assert.AreSame(hook, tether.Shown);
            yield return Steps(20);
        }

        private void Change(System.Action<TetherSettings> change)
        {
            originalSettings = JsonUtility.ToJson(settings);
            change(settings);
        }

        private static IEnumerator Attach(ScriptedTether thread, LanternTether tether)
        {
            thread.Press();
            yield return Steps(2);
            Assert.IsTrue(tether.IsAttached, "the Tether did not attach");
        }

        private IEnumerator Refused(string why)
        {
            guestThread.Press();
            yield return Steps(5);
            Assert.IsFalse(guestTether.IsAttached, $"attached {why}");
            Assert.IsNull(guestTether.Aimed, $"offered {why}");
            guestThread.LetGo();
            yield return Steps(1);
        }

        /// <summary>Drops the Lantern Spirit beside the hook until it is falling fast within reach.</summary>
        private IEnumerator FallBeside(TetherTarget hook, LanternMovement who)
        {
            who.Teleport(hook.Position + new Vector2(-4f, 1f));
            yield return Until(() => who.Position.y < hook.Position.y - 3f, "the fall");
        }

        private bool SwungPast(TetherTarget hook, float degrees)
        {
            Vector2 rope = guest.Position - hook.Position;
            return rope.x > 0f && guest.Velocity.x > 0f && Vector2.Angle(Vector2.down, rope) >= degrees;
        }

        private IEnumerator RunAtTheGap(float jumpAt, int dashAfter, float groundDashAt)
        {
            string attempt = $"jumping at {jumpAt}, dashing {dashAfter} steps later, ground dash at {groundDashAt}";
            yield return PutBack(guest, new Vector2(3f, RestingY));
            guestInput.Move = 1f;
            bool groundDashed = groundDashAt <= 0f, jumped = false, fell = false;
            int sinceJump = 0;
            for (int i = 0; i < 400 && !fell; i++)
            {
                if (!groundDashed && guest.Position.x >= groundDashAt)
                {
                    guestInput.PressDash();
                    groundDashed = true;
                }
                if (!jumped && guest.Position.x >= jumpAt)
                {
                    guestInput.PressJump();
                    jumped = true;
                }
                if (jumped && ++sinceJump == dashAfter)
                    guestInput.PressDash();

                yield return Steps(1);
                Assert.IsFalse(guest.IsGrounded && guest.Position.x > 9f, $"crossed {attempt}");
                fell = guest.Position.y < -3f;
            }
            Assert.IsTrue(fell, $"expected to fall in {attempt}");
            guestInput.Move = 0f;
            guestInput.JumpHeld = false;
            yield return Until(() => guest.Position.y > -2f, "the return");
            Assert.Less(guest.Position.x, GapStart, $"returned to the near side, {attempt}");
        }

        private IEnumerator PutBack(LanternMovement who, Vector2 position)
        {
            guestInput.Move = 0f;
            guestInput.JumpHeld = false;
            who.Teleport(position);
            who.GetComponent<NetworkTransform>().Teleport();
            yield return Steps(3);
        }

        private IEnumerator Record(float frameTime, List<Vector2> path)
        {
            guestThread.LetGo();
            yield return PutBack(guest, new Vector2(-3f, RestingY));
            yield return Steps(30);
            Time.captureDeltaTime = frameTime;
            guestThread.Aim = new Vector2(1f, 1f).normalized;
            guestInput.PressJump();
            bool attached = false;
            for (int i = 0; i < 80; i++)
            {
                guestInput.Move = guest.Velocity.x >= 0f ? 1f : -1f;
                if (i == 8)
                    guestThread.Press();
                if (i == 60)
                    guestInput.PressJump();
                attached |= guestTether.IsAttached;
                yield return Steps(1);
                path.Add(guest.Position);
            }
            Assert.IsTrue(attached, "the Tether did not attach");
            guestInput.JumpHeld = false;
            guestInput.Move = 0f;
            Time.captureDeltaTime = 0f;
        }

        private static IEnumerator NothingShown(params LanternTether[] tethers)
        {
            yield return HostGuestRig.WaitUntil(
                () => tethers.All(tether => tether.Shown == null && !tether.Line.enabled),
                "every screen to drop the Tether");
        }

        private static int LinesShown() =>
            Object.FindObjectsByType<LineRenderer>().Count(line => line.enabled);

        /// <summary>The line is drawn at the end of a frame, so this compares it with where things were in that frame.</summary>
        private static IEnumerator AssertLine(LanternTether tether, TetherTarget to)
        {
            Vector2 middle = tether.transform.position, end = to.Position;
            yield return null;
            Assert.IsTrue(tether.Line.enabled, "no line is drawn");
            Assert.Less(Vector2.Distance(tether.Line.GetPosition(0), middle), 0.7f,
                "where the line starts: at the hand, near the middle");
            Assert.Less(Vector2.Distance(tether.Line.GetPosition(1), end), 0.01f, "where the line ends");
        }

        private TetherTarget Hook(float x, float y)
        {
            var hook = new GameObject("Hook");
            hook.transform.position = new Vector2(x, y);
            var target = hook.AddComponent<TetherTarget>();
            target.Number = nextNumber++;
            scenery.Add(hook);
            return target;
        }

        private static TetherTarget TargetOn(Transform owner, Vector2 place)
        {
            var part = new GameObject("Target on a friend");
            part.transform.position = place;
            part.transform.SetParent(owner, true);
            return part.AddComponent<TetherTarget>();
        }

        private static TetherTarget RoomHook(int number) =>
            TetherTarget.All.Single(target => target.Number == number);

        private GameObject Block(float left, float bottom, float right, float top)
        {
            var block = new GameObject("Block") { layer = LayerMask.NameToLayer("Ground") };
            block.transform.position = new Vector2((left + right) / 2f, (bottom + top) / 2f);
            block.AddComponent<BoxCollider2D>().size = new Vector2(right - left, top - bottom);
            Physics2D.SyncTransforms();
            scenery.Add(block);
            return block;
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

        private static LanternSpirit OwnSpirit(NetworkManager side) =>
            HostGuestRig.SpiritsSeenBy(side).Single(spirit => spirit.IsOwner);

        private static LanternSpirit FriendSeenBy(NetworkManager side) =>
            HostGuestRig.SpiritsSeenBy(side).Single(spirit => !spirit.IsOwner);

        /// <summary>Watches a friend's swing frame by frame.</summary>
        private sealed class Swing
        {
            public readonly float Length;
            public float LargestStep, LongestStall, Farthest, Nearest = float.MaxValue;
            private readonly Transform seen;
            private readonly Vector2 hook;
            private Vector2 last;
            private float stall, left = float.MaxValue, right = float.MinValue;

            public Swing(LanternTether view, TetherTarget hook, float length)
            {
                seen = view.transform;
                this.hook = hook.Position;
                Length = length;
                last = seen.position;
            }

            public float Width => right - left;

            public void Sample(bool settled)
            {
                Vector2 now = seen.position;
                float step = Vector2.Distance(now, last);
                last = now;
                if (!settled)
                    return;

                LargestStep = Mathf.Max(LargestStep, step);
                stall = step < 0.001f ? stall + Time.deltaTime : 0f;
                LongestStall = Mathf.Max(LongestStall, stall);
                float distance = Vector2.Distance(now, hook);
                Farthest = Mathf.Max(Farthest, distance);
                Nearest = Mathf.Min(Nearest, distance);
                left = Mathf.Min(left, now.x);
                right = Mathf.Max(right, now.x);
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
