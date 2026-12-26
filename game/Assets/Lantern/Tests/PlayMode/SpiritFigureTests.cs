using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>The drawn figures: the same moves on both screens, from what each PC knows by itself.</summary>
    public sealed class SpiritFigureTests : CombatTestBase
    {
        private TrainingDummy dummyOnGuest;
        private readonly List<GameObject> rocks = new List<GameObject>();

        [TearDown]
        public void RemoveRocks()
        {
            foreach (GameObject rock in rocks)
                Object.Destroy(rock);
            rocks.Clear();
        }

        [UnityTest]
        public IEnumerator EveryLanternSpiritIsDrawnOnBothScreens()
        {
            yield return Connect();
            yield return new WaitForSeconds(0.4f);

            foreach (LanternVitals spirit in new[] { guest, guestOnHost, host, hostOnGuest })
            {
                SpiritFigure figure = Figure(spirit);
                Assert.IsTrue(figure.IsShown);
                bool isHosts = spirit == host || spirit == hostOnGuest;
                Assert.AreEqual(SpiritIdentity.FaceOf(isHosts), figure.Face, "The same on both screens.");
                Assert.AreEqual(SpiritMove.Idle, figure.Move);
                Assert.AreEqual(0f, spirit.GetComponent<SpriteRenderer>().color.a, "The plain shape does not show under it.");
                SpriteRenderer[] parts = Parts(spirit);
                Assert.Greater(parts.Length, 20);
                Assert.IsTrue(parts.All(part => part.sprite != null));

                float feet = spirit.transform.position.y - 0.4f;
                Assert.AreEqual(feet, parts.Where(part => part.sprite.name == "foot").Min(part => part.bounds.min.y), 0.12f,
                    "It stands on the floor.");
                float Top(IEnumerable<SpriteRenderer> drawn) => drawn.Max(part => part.bounds.max.y) - feet;
                Assert.That(Top(parts.Where(part => part.sprite.name != "glow" && !IsFire(part))), Is.InRange(0.85f, 1.45f),
                    "How tall the player is.");
                // The sparks that tear off the tips fly a little higher than the tongues.
                Assert.That(Top(parts.Where(IsFire)), Is.InRange(1.4f, 2.5f), "How high the fire burns over them.");
                // Behind everything that warns or hurts, and every player's mask and weapon.
                int fire = SortingOrder(parts.First(IsFire)), own = SortingOrder(parts.First(part => part.sprite.name == "mask"));
                Assert.Less(fire, -12, "Behind the hooks and their chains.");
                Assert.Greater(fire, -30, "In front of the back walls.");
                Assert.AreEqual(spirit.GetComponent<SpriteRenderer>().sortingOrder, own, "The body where the plain shape is.");
            }
        }

        [UnityTest]
        public IEnumerator TheToolTurnsOverAboveTheShoulderAndGoesAwayAfterWork()
        {
            yield return Connect();
            yield return new WaitForSeconds(0.4f);
            foreach (LanternVitals spirit in new[] { guest, guestOnHost })
            {
                SpiritFigure figure = Figure(spirit);
                Vector2 here = spirit.transform.position;
                figure.UseHand(here + new Vector2(-1f, 3f), "hand-bell-pick", 0.66, 1);
                yield return null;
                Assert.AreEqual(-1f, figure.Facing);
                var pick = Parts(spirit).Single(part => part.sprite.name == "hand-bell-pick");
                Assert.Less(pick.transform.localScale.y, 0f);
                figure.UseHand(here + Vector2.right * 3f, "hand-axe", 0.33, 0.5);
                yield return null;
                Assert.AreEqual(1f, figure.Facing);
                var axe = Parts(spirit).Single(part => part.sprite.name == "hand-axe");
                Assert.Greater(axe.transform.localScale.y, 0f);
                yield return new WaitForSeconds(0.12f);
                Assert.IsFalse(Parts(spirit).Any(part => part.sprite.name == "hand-axe"));
            }
        }

        [UnityTest]
        public IEnumerator UnderALowRoofItCrouchesAndWaitsAndItsThreadBeginsOutsideTheRock()
        {
            yield return Connect();
            yield return new WaitForSeconds(0.4f);
            SpiritFigure figure = Figure(guest);
            Assert.AreEqual(1f, figure.Facing);
            Vector2 middle = guest.transform.position;
            float feet = middle.y - 0.4f, ahead = middle.x + 0.45f;

            // A wall it stands against is no roof.
            GameObject wall = Rock(ahead, feet, ahead + 1f, feet + 3f);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(SpiritMove.Idle, figure.Move, "The wall that it stands against is over nothing.");
            wall.SetActive(false);

            GameObject roof = Rock(middle.x - 15f, feet + 1.3f, middle.x + 15f, feet + 2.3f);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(SpiritMove.Idle, figure.Move, "1.3 Blocks of room is enough to stand in.");
            roof.transform.position += Vector3.down * 0.2f;
            Physics2D.SyncTransforms();
            yield return HostGuestRig.WaitUntil(
                () => Figure(guest).Move == SpiritMove.Gap && Figure(guestOnHost).Move == SpiritMove.Gap,
                "both screens to show it crouch under 1.1 Blocks of room");

            // Standing still, its legs do not scurry.
            yield return new WaitForSeconds(0.2f);
            Vector3[] legs = Legs(guest);
            yield return new WaitForSeconds(0.1f);
            CollectionAssert.AreEqual(legs, Legs(guest), "It waits.");

            // With rock where the free hand reaches to, the thread begins at the edge of the box that can be hit.
            Assert.Greater(figure.Hand.x, ahead, "Crouching, the hand reaches out ahead.");
            wall.transform.position += Vector3.down * 2f;
            wall.SetActive(true);
            Physics2D.SyncTransforms();
            Vector2 from = (Vector2)figure.Hand - middle;
            Assert.AreEqual(0.4f, Mathf.Max(Mathf.Abs(from.x), Mathf.Abs(from.y)), 0.02f);
            wall.SetActive(false);

            guestInput.Move = 1f;
            yield return new WaitForSeconds(0.2f);
            legs = Legs(guest);
            yield return new WaitForSeconds(0.1f);
            Assert.AreEqual(SpiritMove.Gap, figure.Move);
            CollectionAssert.AreNotEqual(legs, Legs(guest), "On its way it scurries.");
        }

        [UnityTest]
        public IEnumerator AnotherLookShownLaterReplacesEveryPicture()
        {
            yield return Connect();
            yield return new WaitForSeconds(0.4f);
            SpiritFigure figure = Figure(guest);
            float crown = figure.Crown;
            var look = new Face(MaskShape.Tallow, FlameShape.Wick, FlameColour.Blue);

            Assert.IsTrue(figure.Show(look));
            yield return null;
            yield return null;

            Assert.AreEqual(look, figure.Face);
            SpiritPictures pictures = SpiritPictures.For(look);
            SpriteRenderer[] parts = Parts(guest);
            Assert.Greater(parts.Length, 20);
            foreach (SpriteRenderer part in parts)
                Assert.AreSame(pictures[part.sprite.name], part.sprite, part.sprite.name);
            Assert.AreSame(pictures["slash"], Slash(guest).sprite);
            Assert.Less(figure.Crown, crown - 0.2f, "A shorter mask and fire than Reed's, so the marker comes down.");
            Assert.AreEqual(SpiritRig.Most,
                guest.GetComponentsInChildren<SpriteRenderer>(true).Count(part => part.name == "Part"),
                "It was not built a second time.");
        }

        [UnityTest]
        public IEnumerator RunningJumpingAndFallingLookTheSameToAFriend()
        {
            yield return Connect(badConnection: true);
            yield return new WaitForSeconds(0.4f);

            guestInput.Move = -1f;
            yield return BothShow(SpiritMove.Run, -1f);
            guestInput.Move = 1f;
            yield return BothShow(SpiritMove.Run, 1f);

            guestInput.Move = 0f;
            yield return BothShow(SpiritMove.Idle, 1f);
            guestInput.PressJump();
            yield return BothShow(SpiritMove.Jump, 1f);
            yield return BothShow(SpiritMove.Fall, 1f);
            yield return BothShow(SpiritMove.Idle, 1f);
        }

        [UnityTest]
        public IEnumerator AFriendsRunIsSteadyAndTheirDashIsSeen()
        {
            yield return Connect(badConnection: true);
            guestInput.Move = 1f;
            yield return BothShow(SpiritMove.Run, 1f);
            yield return new WaitForSeconds(0.3f);

            // Their moves arrive unevenly, but it must not look like stopping, falling or dashing.
            for (float until = Time.time + 2f; Time.time < until;)
            {
                Assert.AreEqual(SpiritMove.Run, Figure(guestOnHost).Move);
                Assert.AreEqual(1f, Figure(guestOnHost).Facing);
                yield return null;
            }

            guestInput.PressDash();
            yield return BothShow(SpiritMove.Dash, 1f);
            yield return BothShow(SpiritMove.Run, 1f);
        }

        [UnityTest]
        public IEnumerator ASwingShowsTheBladeOnBothScreens()
        {
            yield return Connect(badConnection: true);
            yield return OldPlacesArrive();

            // The blade shows as soon as the swing is known, and the figure turns later in the same frame:
            // so one frame after the blade is seen, it must have turned.
            Assert.IsTrue(guest.GetComponent<LanternBlade>().Swing(SwingDirection.Left));
            yield return HostGuestRig.WaitUntil(() => Slash(guest).enabled, "the owner to see the swing");
            yield return null;
            Assert.AreEqual(-1f, Figure(guest).Facing, "It turns to where it swings.");
            Bounds blade = Slash(guest).bounds;
            Assert.AreEqual(guest.transform.position.x - CombatSettings.Current.bladeReach, blade.min.x, 0.15f, "As far as the blade reaches.");
            Assert.AreEqual(guest.transform.position.x, blade.max.x, 0.1f);

            yield return HostGuestRig.WaitUntil(() => Slash(guestOnHost).enabled, "the friend to see the swing");
            yield return null;
            Assert.AreEqual(-1f, Figure(guestOnHost).Facing, "It turns on the friend's screen too.");
            yield return HostGuestRig.WaitUntil(
                () => !Slash(guest).enabled && !Slash(guestOnHost).enabled, "the swing to fade");
        }

        [UnityTest]
        public IEnumerator ADashRightAfterASwingFacesTheWayItDashes()
        {
            yield return Connect(badConnection: true);
            yield return OldPlacesArrive();
            guestInput.Move = 1f;
            yield return BothShow(SpiritMove.Run, 1f);

            Assert.IsTrue(guest.GetComponent<LanternBlade>().Swing(SwingDirection.Left));
            yield return HostGuestRig.WaitUntil(() => Figure(guest).Facing == -1f, "it to turn to where it swings");
            guestInput.PressDash();

            // The dash is over long before the figure has finished the swing.
            bool own = false, friend = false;
            yield return HostGuestRig.WaitUntil(
                () =>
                {
                    foreach (LanternVitals seen in new[] { guest, guestOnHost })
                        if (Figure(seen).Move == SpiritMove.Dash)
                            Assert.AreEqual(1f, Figure(seen).Facing,
                                $"It never dashes backwards. {(seen == guest ? "Owner" : "Friend")} at {seen.transform.position.x}, a frame of {Time.deltaTime} s.");
                    if (Slash(guest).enabled)
                        Assert.Less(Slash(guest).bounds.center.x, Figure(guest).transform.position.x, "The blade stays where it hit.");
                    own |= Figure(guest).Move == SpiritMove.Dash;
                    friend |= Figure(guestOnHost).Move == SpiritMove.Dash;
                    return own && friend;
                },
                "both screens to show the dash");
        }

        [UnityTest]
        public IEnumerator AHitHoldsTheWholeFigureStillWhileTheLanternSpiritMovesOn()
        {
            yield return Connect();
            yield return SpawnDummy(BesideGuest, (_, onGuest) => dummyOnGuest = onGuest);
            Vector3 stood = Parts(guest)[0].transform.parent.position;

            Assert.IsTrue(guest.GetComponent<LanternBlade>().Swing(SwingDirection.Right));
            Assert.IsNotNull(dummyOnGuest);
            yield return null;
            Place(guest, GuestStart + new Vector2(-2f, 0f));
            yield return null;
            Assert.IsTrue(guest.GetComponent<HitFeedback>().IsPaused);
            Assert.Less(Vector2.Distance(stood, Parts(guest)[0].transform.parent.position), 0.05f);
            Assert.IsTrue(Slash(guest).enabled, "The blade is seen in the held picture.");

            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(guest.transform.position.x, Parts(guest)[0].transform.parent.position.x, 0.05f);
        }

        [UnityTest]
        public IEnumerator AHitThatCountsMakesSparksWhereItLandedOnTheAttackersScreenOnly()
        {
            yield return Connect(badConnection: true);
            yield return SpawnDummy(BesideGuest, (_, onGuest) => dummyOnGuest = onGuest);
            yield return SparksSettle();

            Assert.IsTrue(guest.GetComponent<LanternBlade>().Swing(SwingDirection.Right));
            Assert.Greater(SparksOf(guest).Shown, 3, "At once, before the Host has counted it.");
            SpriteRenderer burst = Object.FindObjectsByType<SpriteRenderer>()
                .Single(piece => piece.enabled && piece.name == "Spark" && piece.sprite.name == "hit-burst");
            Vector2 landed = dummyOnGuest.GetComponent<Collider2D>().ClosestPoint(guest.transform.position);
            Assert.Less(Vector2.Distance(landed, burst.transform.position), 0.1f);

            // Longer than the swing takes to reach the friend's screen.
            for (float until = Time.time + 0.5f; Time.time < until;)
            {
                Assert.AreEqual(0, SparksOf(guestOnHost).Shown);
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator ALandingAndADashRaiseDustOnBothScreensAndRunningDoesNot()
        {
            yield return Connect(badConnection: true);
            guestInput.Move = 1f;
            yield return BothShow(SpiritMove.Run, 1f);
            yield return SparksSettle();
            for (float until = Time.time + 0.5f; Time.time < until;)
            {
                Assert.AreEqual(0, SparksOf(guest).Shown + SparksOf(guestOnHost).Shown, "Running raises none.");
                yield return null;
            }

            guestInput.Move = 0f;
            yield return BothShow(SpiritMove.Idle, 1f);
            guestInput.PressJump();
            yield return HostGuestRig.WaitUntil(() => !Movement(guest).IsGrounded, "the jump");
            yield return BothMake("puff");
            Assert.IsTrue(Movement(guest).IsGrounded, "It came with the landing.");

            yield return SparksSettle();
            guestInput.PressDash();
            yield return BothMake("puff", "sliver");
        }

        [UnityTest]
        public IEnumerator AnInstantMoveOutOfAFallRaisesNoDust()
        {
            yield return Connect();
            Movement(guest).Teleport(GuestStart + new Vector2(0f, 30f));
            yield return HostGuestRig.WaitUntil(() => Movement(guest).Velocity.y < -10f, "a fast fall");
            yield return SparksSettle();
            Movement(guest).Teleport(GuestStart);
            for (float until = Time.time + 0.3f; Time.time < until;)
            {
                Assert.IsFalse(SparksOf(guest).Shows("puff"));
                yield return null;
            }
            Assert.IsTrue(Movement(guest).IsGrounded);
        }

        [Test]
        public void AFallingCoatNeverLiftsPastTheBody([Values(-9f, 0f, 9f)] float ahead)
        {
            // How far each strip may swing out in a fast fall, from the back to the front.
            float[] most = { 60f, 45f, 24f, 45f, 60f };
            SpiritPictures pictures = SpiritPictures.For(SpiritIdentity.FaceOf(true));
            var puppet = new SpiritPuppet(SpiritPictures.Motion, pictures.Rig, pictures.Mask, 0);
            puppet.Play(SpiritMove.Jump);
            for (int frame = 0; frame < 20; frame++)
                puppet.Update(1f / 60f, ahead, 15f);

            puppet.Play(SpiritMove.Fall);
            for (int frame = 0; frame < 120; frame++)
            {
                puppet.Update(1f / 60f, ahead, -20f);
                for (int strip = 0; strip < most.Length; strip++)
                    Assert.LessOrEqual(Mathf.Abs(puppet.Pose.strips[strip]), most[strip] * pictures.Rig.Body.stripSpread + 0.01f,
                        $"Strip {strip} in frame {frame}.");
            }
        }

        [UnityTest]
        public IEnumerator AFallenLanternSpiritTurnsIntoAGhostAndBackOnBothScreens()
        {
            yield return Connect(badConnection: true);

            Assert.IsTrue(guestOnHost.Hurt(99));
            yield return HostGuestRig.WaitUntil(
                () => Figure(guest).IsGhost && Figure(guestOnHost).IsGhost, "the Ghost on both screens");
            Assert.IsTrue(Figure(guest).IsShown && Figure(guestOnHost).IsShown);
            Assert.IsFalse(Figure(host).IsGhost || Figure(hostOnGuest).IsGhost);
            foreach (LanternVitals seen in new[] { guest, guestOnHost })
                Assert.Less(Vector2.Distance(Figure(seen).Heart, seen.transform.position), 0.8f, "The ember, for a thread.");

            // The sizes of SpiritRig.ArrangeGhost: it breathes, but at rest it is never over 1.08.
            Assert.LessOrEqual(Ember(guestOnHost).x, 1.09f);
            Assert.LessOrEqual(Ember(guest).x, 1.09f);
            Place(host, GuestStart + Vector2.left);
            yield return HostGuestRig.WaitUntil(
                () => Ember(guestOnHost).x > 1.3f && Ember(guest).x > 1.3f, "the ember to grow on both screens");

            yield return HostGuestRig.WaitUntil(
                () => !Figure(guest).IsGhost && !Figure(guestOnHost).IsGhost, "the living figure on both screens");
            yield return null;
            Assert.IsTrue(Figure(guest).IsShown && Figure(guestOnHost).IsShown);
            Assert.Greater(Parts(guest).Length, 20);
            Assert.Greater(Parts(guestOnHost).Length, 20);
        }

        [UnityTest]
        public IEnumerator AFriendSeesAHealAndSeesItStopWhenAHitCancelsIt()
        {
            yield return Connect(badConnection: true);

            foreach ((LanternVitals own, LanternVitals onHost, LanternVitals friends) in
                new[] { (guest, guestOnHost, guestOnHost), (host, host, hostOnGuest) })
            {
                Assert.IsTrue(onHost.Hurt(1));
                onHost.AddLight(CombatSettings.Current.healCost);
                yield return HostGuestRig.WaitUntil(
                    () => own.Health == 4 && own.Light == CombatSettings.Current.healCost, "the hit and the Light to arrive");
                yield return new WaitForSeconds(1f);
                Assert.AreEqual(SpiritMove.Idle, Figure(friends).Move);

                Assert.IsTrue(own.SetHealing(true));
                yield return HostGuestRig.WaitUntil(
                    () => Figure(own).Move == SpiritMove.Heal && Figure(friends).Move == SpiritMove.Heal,
                    "both screens to show the heal", CombatSettings.Current.healSeconds);

                Assert.IsTrue(onHost.Hurt(1));
                yield return HostGuestRig.WaitUntil(
                    () => Figure(own).Move == SpiritMove.Idle && Figure(friends).Move == SpiritMove.Idle,
                    "both screens to show the heal stop");
                Assert.IsFalse(own.ShowsHealing || friends.ShowsHealing);
                Assert.AreEqual(3, onHost.Health, "It was cancelled, not finished.");
            }
        }

        /// <summary>
        /// Connect puts the friend's copy in its place by hand, while older places are still on their way. Until those
        /// have arrived, the copy jumps back and forth, and that looks like dashes.
        /// </summary>
        private static IEnumerator OldPlacesArrive()
        {
            yield return new WaitForSeconds(0.4f);
        }

        /// <summary>Waits until each screen has shown this move and side, not always in the same moment.</summary>
        private IEnumerator BothShow(SpiritMove move, float facing)
        {
            bool own = false, friend = false;
            yield return HostGuestRig.WaitUntil(
                () =>
                {
                    own |= Figure(guest).Move == move && Figure(guest).Facing == facing;
                    friend |= Figure(guestOnHost).Move == move && Figure(guestOnHost).Facing == facing;
                    return own && friend;
                },
                $"both screens to show {move}", 5f);
        }

        /// <summary>Waits until each screen has shown each of these pictures, not always in the same moment.</summary>
        private IEnumerator BothMake(params string[] pictures)
        {
            var missing = new HashSet<(LanternVitals, string)>(
                pictures.SelectMany(picture => new[] { (guest, picture), (guestOnHost, picture) }));
            yield return HostGuestRig.WaitUntil(
                () =>
                {
                    missing.RemoveWhere(one => SparksOf(one.Item1).Shows(one.Item2));
                    return missing.Count == 0;
                },
                $"both screens to show {string.Join(" and ", pictures)}", 3f);
        }

        /// <summary>Waits until both screens have shown none for a moment, so that no late message still brings one.</summary>
        private IEnumerator SparksSettle()
        {
            float quietSince = Time.time;
            yield return HostGuestRig.WaitUntil(
                () =>
                {
                    if (SparksOf(guest).Shown + SparksOf(guestOnHost).Shown > 0)
                        quietSince = Time.time;
                    return Time.time - quietSince > 0.3f;
                },
                "the sparks and dust to settle");
        }

        private static Sparks SparksOf(LanternVitals spirit) => Sparks.Of(spirit.gameObject);

        private static SpiritFigure Figure(LanternVitals spirit) => spirit.GetComponent<SpiritFigure>();

        private static SpriteRenderer[] Parts(LanternVitals spirit) => spirit.GetComponentsInChildren<SpriteRenderer>()
            .Where(part => part.enabled && part.name == "Part")
            .ToArray();

        private static bool IsFire(SpriteRenderer part) => part.sprite.name == "core" || part.sprite.name == "spark" ||
            part.sprite.name.StartsWith("fire") || part.sprite.name.StartsWith("line");

        /// <summary>A box of solid rock between these edges.</summary>
        private GameObject Rock(float left, float bottom, float right, float top)
        {
            var rock = new GameObject("Rock") { layer = LayerMask.NameToLayer("Ground") };
            rock.transform.position = new Vector2((left + right) / 2f, (bottom + top) / 2f);
            rock.AddComponent<BoxCollider2D>().size = new Vector2(right - left, top - bottom);
            Physics2D.SyncTransforms();
            rocks.Add(rock);
            return rock;
        }

        /// <summary>Where the parts of the legs lie in the figure.</summary>
        private static Vector3[] Legs(LanternVitals spirit) => Parts(spirit)
            .Where(part => part.sprite.name == "thigh" || part.sprite.name == "shin" || part.sprite.name == "foot")
            .SelectMany(part => new[] { part.transform.localPosition, part.transform.localEulerAngles })
            .ToArray();

        private static int SortingOrder(SpriteRenderer part) => part.GetComponentInParent<SortingGroup>().sortingOrder;

        /// <summary>How big the ember of a Ghost is drawn.</summary>
        private static Vector3 Ember(LanternVitals spirit) =>
            Parts(spirit).Single(part => part.sprite.name == "ember").transform.localScale;

        private static SpriteRenderer Slash(LanternVitals spirit) => spirit.GetComponentsInChildren<SpriteRenderer>(true)
            .Single(part => part.name == "Slash");
    }
}
