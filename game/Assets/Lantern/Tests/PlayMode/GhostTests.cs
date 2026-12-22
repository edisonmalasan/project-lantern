using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Lantern.Tests
{
    /// <summary>What a fallen player with a friend still standing is, can do and cannot do.</summary>
    public sealed class GhostTests : FallTestBase
    {
        private GameObject room;

        [TearDown]
        public void RemoveTheRoom() => Object.Destroy(room);

        [UnityTest]
        public IEnumerator AGuestWhoFallsBecomesAGhostThatLooksDifferentOnBothScreens()
        {
            yield return Connect(badConnection: true);
            Assert.IsTrue(guest.GetComponent<SpriteRenderer>().enabled);

            yield return GuestBecomesAGhost();

            foreach (LanternVitals seen in new[] { guest, guestOnHost })
            {
                Assert.IsFalse(seen.GetComponent<SpriteRenderer>().enabled, "The living shape is gone.");
                Transform shape = seen.transform.Find("GhostShape");
                Assert.IsTrue(shape.gameObject.activeSelf);
                Assert.Greater(shape.childCount, 1, "Several plain shapes, not only another colour.");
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
            Physics2D.SyncTransforms();
            // A spot with no ledge above it.
            Place(guest, Vector2.zero);
            yield return HostGuestRig.WaitUntil(() => Movement(guest).IsGrounded, "the Guest to stand");
            yield return GuestBecomesAGhost();

            // The walls' inner faces are at -15 and 24, and their tops at 9. A Lantern Spirit is 0.8 across.
            yield return Float(Vector2.up, 1f);
            Assert.AreEqual(8.6f, guest.transform.position.y, 0.1f, "No higher than the walls.");
            yield return Float(Vector2.left, 1.5f);
            Assert.AreEqual(-14.6f, guest.transform.position.x, 0.1f, "The left wall.");
            yield return Float(Vector2.right, 2f);
            Assert.AreEqual(23.6f, guest.transform.position.x, 0.1f, "The right wall.");
            yield return Float(Vector2.down, 1f);
            Assert.GreaterOrEqual(guest.transform.position.y, -5f, "The floor.");
            yield return Float(new Vector2(1f, 1f), 1f);
            Assert.LessOrEqual(guest.transform.position.x, 23.65f);
            Assert.LessOrEqual(guest.transform.position.y, 8.65f);
        }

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
