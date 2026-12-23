using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>What the player sees: the camera cuts after instant moves and stays inside the room.</summary>
    public sealed class CameraTests
    {
        private const float RestingY = -0.6f;

        private readonly List<GameObject> scenery = new List<GameObject>();
        // Made afresh for every test: NUnit runs them all on one object, and a held button would carry over.
        private ScriptedInput hostInput, guestInput;
        private ScriptedTether guestThread;
        private HostGuestRig rig;
        private LanternMovement guest;
        private Camera view;
        private RoomBounds room;
        private bool shakeWasOn;

        [SetUp]
        public void CreateRig()
        {
            shakeWasOn = GameOptions.CameraShake;
            GameOptions.CameraShake = true;
            rig = new HostGuestRig();
            hostInput = new ScriptedInput();
            guestInput = new ScriptedInput();
            guestThread = new ScriptedTether();
        }

        [UnityTearDown]
        public IEnumerator ShutDownRig()
        {
            GameOptions.CameraShake = shakeWasOn;
            foreach (GameObject thing in scenery)
                Object.Destroy(thing);
            scenery.Clear();
            yield return rig.Shutdown();
        }

        [UnityTest]
        public IEnumerator AnInstantMoveCutsStraightThere()
        {
            yield return Play();
            foreach (Vector2 place in new[] { new Vector2(30f, RestingY), new Vector2(-10f, RestingY) })
            {
                // Only the movement is told, as a respawn would.
                guest.Teleport(place);
                yield return new WaitForFixedUpdate();
                yield return null;
                yield return null;
                AssertCloseTo(Expected(guest.transform.position), $"one frame after moving to {place}");
            }
        }

        [UnityTest]
        public IEnumerator TheViewStaysInsideTheRoom()
        {
            yield return Play();
            foreach ((Vector2 place, float run) in new[]
                     {
                         (new Vector2(-10f, RestingY), -1f), (new Vector2(30f, RestingY), 1f),
                         (new Vector2(3f, 9f), 0f), (new Vector2(5f, RestingY), 1f),
                     })
            {
                // The last one runs off into the gap, falls and is brought back.
                guest.Teleport(place);
                guestInput.Move = run;
                float began = Time.time;
                while (Time.time - began < 1.5f)
                {
                    yield return null;
                    AssertInsideRoom($"starting at {place}");
                }
                guestInput.Move = 0f;
            }

            // A room narrower and lower than the view is shown centred.
            room.Set(new Vector2(-2f, -2f), new Vector2(4f, 2f));
            guest.Teleport(new Vector2(0f, RestingY));
            yield return new WaitForSeconds(0.5f);
            AssertCloseTo(room.Area.center, "a tiny room");
        }

        [UnityTest]
        public IEnumerator AShakeMovesTheViewNeverLeavesTheRoomAndEnds()
        {
            yield return Play();
            // The room the Bell is in is no taller than the view: the camera has no space to move up or down.
            room.Set(new Vector2(-15f, -1f), new Vector2(15f, 13f));
            view.aspect = 16f / 9f;
            var follow = view.GetComponent<FollowCamera>();
            foreach (float x in new[] { -10f, 0f, 7f })
            {
                guest.Teleport(new Vector2(x, RestingY));
                yield return new WaitForSeconds(0.5f);
                Vector2 before = view.transform.position;

                follow.Shake(0.4f, 0.5f);
                follow.Shake(0.1f, 5f);
                float up = 0f, began = Time.time;
                while (Time.time - began < 0.7f)
                {
                    yield return null;
                    AssertInsideRoom($"shaking at {x}");
                    up = Mathf.Max(up, Mathf.Abs(view.transform.position.y - before.y));
                }

                Assert.Greater(up, 0.05f, "it shook up and down");
                Assert.AreEqual(0f, follow.ShakeNow, "a weaker shake does not make a stronger one longer");
                Assert.AreEqual(guest.Settings.cameraSize, view.orthographicSize);
                Assert.Less(Vector2.Distance(before, view.transform.position), 0.01f, "back where it was");
            }
        }

        // Written, not run.
        [UnityTest]
        public IEnumerator TurningTheShakeOffStopsOneThatIsRunningForGood()
        {
            yield return Play();
            var follow = view.GetComponent<FollowCamera>();
            yield return new WaitForSeconds(0.5f);
            Vector2 before = view.transform.position;
            follow.Shake(0.4f, 5f);
            yield return null;
            Assert.Greater(follow.ShakeNow, 0.1f);

            GameOptions.CameraShake = false;
            yield return null;
            yield return null;
            Assert.AreEqual(0f, follow.ShakeNow);
            Assert.AreEqual(guest.Settings.cameraSize, view.orthographicSize);
            Assert.Less(Vector2.Distance(before, view.transform.position), 0.01f, "back where it was");

            GameOptions.CameraShake = true;
            yield return null;
            Assert.AreEqual(0f, follow.ShakeNow, "The rest of it does not come back.");
        }

        [UnityTest]
        public IEnumerator APlayerCanTurnTheShakeOff()
        {
            yield return Play();
            GameOptions.CameraShake = false;
            var follow = view.GetComponent<FollowCamera>();

            follow.Shake(1f, 1f);

            Assert.AreEqual(0f, follow.ShakeNow);
            yield return null;
            Assert.AreEqual(guest.Settings.cameraSize, view.orthographicSize);
        }

        [UnityTest]
        public IEnumerator TheCameraGlidesThroughAFastSwing()
        {
            yield return Play();
            guest.Teleport(new Vector2(-3f, 9f));
            yield return new WaitForSeconds(0.2f);
            // Falls past the practice hook, is caught and swings.
            yield return new WaitUntil(() => guest.Position.y < 1f);
            guestThread.Press();
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            var tether = guest.GetComponent<LanternTether>();
            Assert.IsTrue(tether.IsAttached, "the Tether did not attach");

            // The camera moves after this test in each frame, so a step seen now was made in the frame before, and is
            // compared with how long that one lasted. Only a whole frame has a length to compare with.
            yield return null;
            float fastest = 0f, began = Time.time, lasted = Time.deltaTime;
            Vector2 was = view.transform.position;
            while (Time.time - began < 2f)
            {
                yield return null;
                fastest = Mathf.Max(fastest, guest.Velocity.magnitude);
                float step = Vector2.Distance(view.transform.position, was);
                was = view.transform.position;
                // The camera never moves further in a frame than the fastest the player can, plus a little.
                Assert.LessOrEqual(step, tether.Settings.maxSpeed * lasted * 1.5f + 0.05f,
                    "the camera jumped");
                lasted = Time.deltaTime;
            }
            Assert.Greater(fastest, 12f, "the swing was fast");
        }

        private IEnumerator Play()
        {
            GameObject testRoom = Object.Instantiate(Resources.Load<GameObject>("TestRoom"));
            rig.AlsoForGuest(testRoom);
            scenery.Add(testRoom);
            room = testRoom.GetComponent<RoomBounds>();
            yield return rig.Connect();

            var holder = new GameObject("Test camera", typeof(Camera));
            scenery.Add(holder);
            holder.transform.position = new Vector3(0f, 0f, -10f);
            view = holder.GetComponent<Camera>();
            view.orthographic = true;
            holder.AddComponent<FollowCamera>().Network = rig.Guest;

            LanternSpirit own = HostGuestRig.SpiritsSeenBy(rig.Guest).Single(spirit => spirit.IsOwner);
            guest = own.Movement;
            guest.InputSource = guestInput;
            guest.GetComponent<LanternTether>().InputSource = guestThread;
            HostGuestRig.SpiritsSeenBy(rig.Host).Single(spirit => spirit.IsOwner).Movement.InputSource = hostInput;
            yield return HostGuestRig.WaitUntil(() => guest.IsGrounded, "the Guest to land");
            yield return new WaitForSeconds(0.5f);
        }

        /// <summary>Where the camera should rest for a player here.</summary>
        private Vector2 Expected(Vector2 player)
        {
            Rect area = room.Area;
            float halfHeight = view.orthographicSize, halfWidth = halfHeight * view.aspect;
            Vector2 goal = player + Vector2.up * guest.Settings.cameraHeightOffset;
            return new Vector2(
                Mathf.Clamp(goal.x, area.xMin + halfWidth, area.xMax - halfWidth),
                Mathf.Clamp(goal.y, area.yMin + halfHeight, area.yMax - halfHeight));
        }

        private void AssertCloseTo(Vector2 expected, string when) =>
            Assert.Less(Vector2.Distance(view.transform.position, expected), 0.1f,
                $"{when}: camera at {view.transform.position}, expected {expected}");

        private void AssertInsideRoom(string when)
        {
            Rect area = room.Area;
            Vector2 centre = view.transform.position;
            float halfHeight = view.orthographicSize, halfWidth = halfHeight * view.aspect;
            Assert.GreaterOrEqual(centre.x - halfWidth, area.xMin - 0.001f, $"{when}: past the left side");
            Assert.LessOrEqual(centre.x + halfWidth, area.xMax + 0.001f, $"{when}: past the right side");
            Assert.GreaterOrEqual(centre.y - halfHeight, area.yMin - 0.001f, $"{when}: below the room");
            Assert.LessOrEqual(centre.y + halfHeight, area.yMax + 0.001f, $"{when}: above the room");
        }
    }
}
