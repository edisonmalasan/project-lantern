using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Lantern.Tests
{
    /// <summary>What a fallen player with a friend still standing is, can do and cannot do.</summary>
    public sealed class GhostTests : FallTestBase
    {
        // Above the Guest's start place, in reach from the floor.
        private static readonly Vector2 HookPlace = new Vector2(4f, 5.4f);
        /// <summary>Hanging from the hook, clear of the floor.</summary>
        private static readonly Vector2 Hanging = new Vector2(4f, 1.2f);

        private GameObject room, hook;

        [TearDown]
        public void RemoveTheScenery()
        {
            Object.Destroy(room);
            Object.Destroy(hook);
        }

        [UnityTest]
        public IEnumerator AGuestWhoFallsBecomesAGhostThatLooksDifferentOnBothScreens()
        {
            yield return Connect(badConnection: true);
            Assert.IsTrue(guest.GetComponent<SpriteRenderer>().enabled);

            yield return GuestBecomesAGhost();
            yield return null;

            foreach (LanternVitals seen in new[] { guest, guestOnHost })
            {
                Assert.IsFalse(seen.GetComponent<SpriteRenderer>().enabled, "The living shape is gone.");
                Assert.IsTrue(seen.GetComponent<SpiritFigure>().IsGhost);
                string[] parts = seen.GetComponentsInChildren<SpriteRenderer>()
                    .Where(part => part.enabled && part.name == "Part").Select(part => part.sprite.name).ToArray();
                CollectionAssert.IsSubsetOf(new[] { "ghost-lamp", "ember", "smoke0" }, parts);
                CollectionAssert.IsEmpty(parts.Intersect(new[] { "flame", "torso", "thigh", "weapon" }),
                    "No flame, body, legs or blade: another outline, not only another colour.");
                Assert.IsTrue(seen.IsFallen, "A Ghost is not a living player.");
            }
            Assert.IsFalse(Ghost(host).IsGhost || Ghost(hostOnGuest).IsGhost, "The friend is still standing.");
            Assert.IsFalse(View(host).ShowsGhost);
            Assert.IsFalse(Fight.IsRestarting);
        }

        [UnityTest]
        public IEnumerator TheHostCanBeAGhostToo()
        {
            yield return Connect(badConnection: true);

            yield return HostBecomesAGhost();

            hostInput.Vertical = 1f;
            hostInput.Move = -1f;
            float height = host.transform.position.y, across = host.transform.position.x;
            yield return HostGuestRig.WaitUntil(
                () => hostOnGuest.transform.position.y > height + 1f && hostOnGuest.transform.position.x < across - 1f,
                "the Guest to see the Host's Ghost float up and left");
            Assert.IsFalse(Ghost(guest).IsGhost);
        }

        [UnityTest]
        public IEnumerator AGhostFloatsSlowlyInAnyDirectionAndStaysWhereItIsLeft()
        {
            yield return Connect(badConnection: true);
            yield return GuestBecomesAGhost();
            LanternMovement movement = Movement(guest);

            foreach (Vector2 way in new[] { Vector2.up, Vector2.right, new Vector2(-1f, -1f), new Vector2(1f, 1f) })
            {
                Vector2 from = movement.Position;
                guestInput.Move = way.x;
                guestInput.Vertical = way.y;
                yield return new WaitForSeconds(0.6f);
                Vector2 moved = movement.Position - from;
                Assert.Greater(Vector2.Dot(moved, way.normalized), 0.5f, $"Floats towards {way}.");
                Assert.LessOrEqual(movement.Velocity.magnitude, settings.ghostSpeed + 0.01f, "Slowly.");
            }
            Assert.Less(settings.ghostSpeed, movement.Settings.runSpeed);

            guestInput.Vertical = 1f;
            guestInput.Move = 0f;
            yield return new WaitForSeconds(0.5f);
            guestInput.Vertical = 0f;
            yield return new WaitForSeconds(0.5f);
            Vector2 left = movement.Position;
            yield return new WaitForSeconds(0.5f);

            Assert.Greater(left.y, 1f);
            Assert.Less(Vector2.Distance(left, movement.Position), 0.05f, "No gravity.");
            yield return HostGuestRig.WaitUntil(
                () => Vector2.Distance(guestOnHost.transform.position, left) < 0.1f, "the Host to see it there");
        }

        [UnityTest]
        public IEnumerator AGhostCannotBeHurtAttackOrHeal()
        {
            yield return Connect(badConnection: true);
            yield return SpawnDummy(FarAway, (onHost, onGuest) => { });
            TrainingDummy onHostSide = Dummy(rig.Host), onGuestSide = Dummy(rig.Guest);
            guestOnHost.AddLight(9);
            yield return GuestBecomesAGhost();
            int attack = onHostSide.StartAttack();
            yield return HostGuestRig.WaitUntil(() => onGuestSide.IsWarning, "the attack to reach the Guest");

            Assert.IsFalse(guestOnHost.Hurt(1), "Not by the Host's own damage.");
            Assert.IsFalse(guest.Touched(onGuestSide, attack, FarAway), "Not by an attack on its own screen.");
            guest.ReportBeingHit(onGuestSide, attack);
            Assert.IsFalse(guest.GetComponent<LanternBlade>().Swing(SwingDirection.Right));
            Assert.IsFalse(guest.SetHealing(true));
            guest.RequestHeal();
            yield return new WaitForSeconds(1.2f);

            Assert.AreEqual(0, guestOnHost.Health);
            Assert.IsTrue(Ghost(guestOnHost).IsGhost, "Nothing but a friend brings a Ghost back.");
        }

        [UnityTest]
        public IEnumerator AGhostStaysInsideTheRoom()
        {
            // Fast, so that a few seconds cross the whole room.
            settings.ghostSpeed = 30f;
            settings.ghostAcceleration = 300f;
            yield return Connect();
            // The real game room instead of the endless test floor.
            GameObject.Find("Floor").SetActive(false);
            room = Object.Instantiate(Resources.Load<GameObject>("TestRoom"));
            rig.AlsoForGuest(room);
            Physics2D.SyncTransforms();
            // A spot with no ledge above it.
            Place(guest, Vector2.zero);
            yield return HostGuestRig.WaitUntil(() => Movement(guest).IsGrounded, "the Guest to stand");
            yield return GuestBecomesAGhost();

            // Where a Ghost must stop, read from the room's own walls.
            Bounds left = Wall("Left wall"), right = Wall("Right wall");
            Vector2 half = guest.GetComponent<BoxCollider2D>().bounds.extents;
            float west = left.max.x + half.x, east = right.min.x - half.x;
            float north = right.max.y - half.y, south = right.min.y + half.y;

            yield return Float(Vector2.up, 1f);
            Assert.AreEqual(north, guest.transform.position.y, 0.1f, "No higher than the walls.");
            yield return Float(Vector2.left, 1.5f);
            Assert.AreEqual(west, guest.transform.position.x, 0.1f, "The left wall.");
            yield return Float(Vector2.right, 2.5f);
            Assert.AreEqual(east, guest.transform.position.x, 0.1f, "The right wall.");
            yield return Float(Vector2.down, 1f);
            Assert.GreaterOrEqual(guest.transform.position.y, south, "The floor.");
            yield return Float(new Vector2(1f, 1f), 1f);
            Assert.LessOrEqual(guest.transform.position.x, east + 0.05f);
            Assert.LessOrEqual(guest.transform.position.y, north + 0.05f);

            // Down the gap, past where a falling player is put back: it is neither moved nor lost.
            const float overTheGap = 16f;
            Place(guest, new Vector2(overTheGap, 2f));
            yield return Steps(2);
            yield return Float(Vector2.down, 1f);
            Assert.AreEqual(overTheGap, guest.transform.position.x, 0.1f, "Not put back on a ledge.");
            Assert.AreEqual(south, guest.transform.position.y, 0.1f, "No lower than the walls.");
            yield return Float(Vector2.up, 0.5f);
            Assert.Greater(guest.transform.position.y, 0f, "Out again.");
        }

        private Bounds Wall(string name) => room.transform.Find(name).GetComponent<BoxCollider2D>().bounds;

        [UnityTest]
        public IEnumerator AGhostShovesOnceAndThenHasToWait()
        {
            yield return Connect(badConnection: true);
            yield return GuestBecomesAGhost();
            var near = new Pebble(Fight, GuestStart + new Vector2(1f, 0f));
            var far = new Pebble(Fight, GuestStart + new Vector2(6f, 0f));

            guestInput.PressAttack();
            yield return HostGuestRig.WaitUntil(() => View(guest).IsShowingShove, "the ring on the Ghost's screen", 0.1f);
            yield return HostGuestRig.WaitUntil(() => View(guestOnHost).IsShowingShove, "the ring on the friend's screen");
            Assert.AreEqual(1, near.Shoves);
            Assert.Greater(near.Position.x, GuestStart.x + 1f, "Knocked away from the Ghost.");
            Assert.AreEqual(0, far.Shoves, "Out of reach.");

            // Too soon: ignored by the Ghost's own PC, and by the Host if a PC asks anyway.
            yield return new WaitForSeconds(0.4f);
            guestInput.PressAttack();
            yield return Steps(2);
            Assert.IsFalse(View(guest).IsShowingShove);
            Ghost(guest).RequestShove();
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(1, near.Shoves + far.Shoves);

            near.Position = GuestStart + new Vector2(1f, 0f);
            yield return new WaitForSeconds(0.6f);
            guestInput.PressAttack();
            yield return HostGuestRig.WaitUntil(() => near.Shoves == 2, "a second shove after the wait");
        }

        [UnityTest]
        public IEnumerator TheHostsGhostCanShoveAndTheLivingCannot()
        {
            yield return Connect(badConnection: true);
            var pebble = new Pebble(Fight, HostStart + new Vector2(1f, 0f));

            hostInput.PressAttack();
            Ghost(host).RequestShove();
            Ghost(guest).RequestShove();
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(0, pebble.Shoves, "A living player's attack button swings the blade instead.");
            Assert.IsFalse(View(host).IsShowingShove);

            yield return HostBecomesAGhost();
            hostInput.PressAttack();
            yield return HostGuestRig.WaitUntil(() => View(hostOnGuest).IsShowingShove, "the ring on the Guest's screen");
            Assert.AreEqual(1, pebble.Shoves);
        }

        [UnityTest]
        public IEnumerator AGuestsGhostLetsGoOfTheTetherAndCannotAttach()
        {
            yield return Connect(badConnection: true);
            yield return TheTetherIsNoUseToAGhost(guest, guestOnHost, guest, guestInput, host);
        }

        [UnityTest]
        public IEnumerator TheHostsGhostLetsGoOfTheTetherAndCannotAttach()
        {
            yield return Connect(badConnection: true);
            yield return TheTetherIsNoUseToAGhost(host, host, hostOnGuest, hostInput, guestOnHost);
        }

        [UnityTest]
        public IEnumerator AStandingPlayerCannotAttachWhileAnAskedForRestartFades()
        {
            yield return Connect(badConnection: true);
            hook = new GameObject("Hook");
            hook.transform.position = HookPlace;
            hook.AddComponent<TetherTarget>().Number = 500;
            var thread = new ScriptedTether { Steer = Vector2.up };
            var tether = guest.GetComponent<LanternTether>();
            tether.InputSource = thread;
            Place(guest, Hanging);
            yield return Steps(2);

            Fight.RequestRestart();
            yield return HostGuestRig.WaitUntil(() => View(guest).IsFadingOut, "the screen to fade");
            thread.Press();
            yield return Steps(3);

            Assert.IsFalse(tether.IsAttached);
        }

        /// <param name="owner">The spirit as its own player's PC has it, which is where the Tether is used.</param>
        private IEnumerator TheTetherIsNoUseToAGhost(LanternVitals owner, LanternVitals onHost, LanternVitals onGuest,
            ScriptedInput input, LanternVitals friendOnHost)
        {
            hook = new GameObject("Hook");
            hook.transform.position = HookPlace;
            hook.AddComponent<TetherTarget>().Number = 500;
            var thread = new ScriptedTether { Steer = Vector2.up };
            var tether = owner.GetComponent<LanternTether>();
            tether.InputSource = thread;
            LanternTether[] screens = { onGuest.GetComponent<LanternTether>(), onHost.GetComponent<LanternTether>() };

            Place(owner, Hanging);
            yield return Steps(2);
            thread.Press();
            yield return HostGuestRig.WaitUntil(
                () => tether.IsAttached && screens[0].Shown != null && screens[1].Shown != null,
                "both screens to show the Tether");

            // The button is still held when the player falls.
            Fell(onHost);
            yield return BothScreensShowAGhost(onGuest, onHost);
            yield return HostGuestRig.WaitUntil(
                () => !tether.IsAttached && screens[0].Shown == null && screens[1].Shown == null
                    && !screens[0].Line.enabled && !screens[1].Line.enabled,
                "both screens to drop the Tether");

            // Free of the rope: it floats on past the hook, further than the Tether was long.
            input.Vertical = 1f;
            yield return HostGuestRig.WaitUntil(() => owner.transform.position.y > Hanging.y + 1.5f, "the Ghost to float");
            input.Vertical = 0f;
            thread.LetGo();
            yield return Steps(1);
            thread.Press();
            yield return Steps(5);
            Assert.IsFalse(tether.IsAttached, "A Ghost cannot attach.");
            Assert.IsNull(tether.Aimed, "No hook is offered to a Ghost.");

            // A press made while the screens fade must not catch the hook when control comes back.
            thread.LetGo();
            // In reach of where this player will be put, so that only the fade and the fall stand in the way.
            hook.transform.position = new Vector2(Ghost(onHost).StartPlace.x, HookPlace.y);
            Fell(friendOnHost);
            yield return HostGuestRig.WaitUntil(() => View(owner).IsFadingOut, "the screen to fade");
            thread.Press();
            yield return EveryoneIsBack();
            yield return Steps(10);
            Assert.IsFalse(tether.IsAttached);

            // Up again, the same button works.
            thread.LetGo();
            yield return Steps(1);
            thread.Press();
            yield return HostGuestRig.WaitUntil(() => tether.IsAttached, "a living player to attach");
        }

        [Test]
        public void TheNumbersAreTheOnesInTheDesign()
        {
            UseTheRealNumbers();
            FallSettings numbers = FallSettings.Current;

            Assert.AreEqual(6f, numbers.shoveCooldownSeconds);
            Assert.AreEqual(2.5f, numbers.reviveSeconds);
            Assert.AreEqual(2, numbers.reviveHealth);
            Assert.AreEqual(2f, numbers.safeSecondsAfterRevive);
            Assert.Less(numbers.fadeOutSeconds + numbers.blackSeconds + numbers.fadeInSeconds, 3f);
        }

        private IEnumerator Float(Vector2 way, float seconds)
        {
            guestInput.Move = way.x;
            guestInput.Vertical = way.y;
            yield return new WaitForSeconds(seconds);
            guestInput.Move = guestInput.Vertical = 0f;
            yield return new WaitForSeconds(0.2f);
        }

        /// <summary>The simplest thing a Ghost can shove: a point that is knocked away, as a ring or a Snare will be.</summary>
        private sealed class Pebble
        {
            public Vector2 Position;
            public int Shoves;

            public Pebble(FightDirector fight, Vector2 position)
            {
                Position = position;
                // The fight goes with the Host's network at the end of the test, so there is nothing to undo.
                fight.Shoved += (from, radius) =>
                {
                    if (Vector2.Distance(from, Position) > radius)
                        return;

                    Shoves++;
                    Position += (Position - from).normalized * 2f;
                };
            }
        }
    }
}
