using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    public sealed class BellAttackTests : BellTestBase
    {
        private static readonly float[] NoGapBelow = { 90f, 90f, 90f };
        private static readonly float[] GapsBelow = { -90f, -90f, -90f };

        [UnityTest]
        public IEnumerator ASlamCrushesItsTargetAndItsWaveCatchesTheOtherEachOnce()
        {
            yield return EnterArena(badConnection: true);
            yield return StartFight();

            yield return Attack(BellMove.Slam, guestOnHost);
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(5, guest.Health, "Nothing hurts during the warning.");
            yield return PlayOut();

            Assert.AreEqual(4, guestOnHost.Health, "Under the bell, and the wave started there too.");
            Assert.AreEqual(4, guest.Health);
            Assert.AreEqual(4, hostOnGuest.Health, "The Host stood still in the wave's way.");
            Assert.AreEqual(4, host.Health);
        }

        [UnityTest]
        public IEnumerator ASlamIsAvoidedByMovingAwayAndASmallJumpOverTheWave()
        {
            yield return EnterArena(badConnection: true);
            yield return StartFight();
            bool jumped = false;

            yield return Attack(BellMove.Slam, guestOnHost);
            yield return PlayOut((pattern, time) =>
            {
                var slam = (SlamPattern)pattern;
                guestInput.Move = InRoom(guest).x > 0.5f && time < slam.Lands ? -1f : 0f;
                // A tap: let go again at once.
                guestInput.JumpHeld = false;
                foreach (Bounds wave in slam.Waves(time))
                {
                    float gap = wave.min.x - (InRoom(guest).x + 0.4f);
                    if (!jumped && gap > -0.1f && gap < 0.65f)
                    {
                        jumped = true;
                        guestInput.PressJump();
                    }
                }
            });

            Assert.IsTrue(jumped, "The wave should have come.");
            Assert.AreEqual(5, guestOnHost.Health);
        }

        [UnityTest]
        public IEnumerator ASweepHurtsSomeoneStandingStillOnce()
        {
            yield return EnterArena(badConnection: true);
            yield return StartFight();

            yield return Attack(BellMove.Sweep, guestOnHost);
            yield return PlayOut();

            Assert.AreEqual(4, guestOnHost.Health);
            Assert.AreEqual(4, hostOnGuest.Health);
        }

        [UnityTest]
        public IEnumerator ASweepIsDashedThrough()
        {
            yield return EnterArena(badConnection: true);
            yield return StartFight();
            bool dashed = false;

            yield return Attack(BellMove.Sweep, guestOnHost);
            yield return PlayOut((pattern, time) =>
            {
                var sweep = (SweepPattern)pattern;
                guestInput.Move = 0f;
                // Dash into it when it is about to arrive.
                float gap = (InRoom(guest).x - sweep.Rim(time).x) * sweep.Direction - 1.45f;
                if (!dashed && sweep.IsSwinging(time) && gap < 1f)
                {
                    dashed = true;
                    DashTowards(guestInput, -sweep.Direction);
                }
            });

            Assert.IsTrue(dashed);
            Assert.AreEqual(5, guestOnHost.Health);
        }

        [UnityTest]
        public IEnumerator ASweepCanAlsoBeJumped()
        {
            yield return EnterArena();
            yield return StartFight();
            bool jumped = false;

            yield return Attack(BellMove.Sweep, guestOnHost);
            yield return PlayOut((pattern, time) =>
            {
                var sweep = (SweepPattern)pattern;
                float gap = (InRoom(guest).x - sweep.Rim(time).x) * sweep.Direction - 1.45f;
                // A full jump takes a quarter of a second to get high enough.
                if (!jumped && sweep.IsSwinging(time) && gap < 6f)
                {
                    jumped = true;
                    guestInput.PressJump();
                }
            });

            Assert.IsTrue(jumped);
            Assert.AreEqual(5, guestOnHost.Health);
        }

        [UnityTest]
        public IEnumerator ATollsThreeRingsHurtSomeoneStandingStillOnce()
        {
            yield return EnterArena(badConnection: true);
            yield return StartFight();

            yield return Attack(BellMove.Toll, guestOnHost, NoGapBelow);
            yield return PlayOut();

            // The third ring passes after the protected time of the first hit is over.
            Assert.AreEqual(4, guestOnHost.Health);
            Assert.AreEqual(4, hostOnGuest.Health);
        }

        [UnityTest]
        public IEnumerator ATollIsAvoidedByWalkingIntoTheGap()
        {
            yield return EnterArena(badConnection: true);
            yield return StartFight();

            yield return Attack(BellMove.Toll, guestOnHost, GapsBelow);
            yield return PlayOut((_, _) => guestInput.Move = InRoom(guest).x > 1f ? -1f : 0f);

            Assert.AreEqual(5, guestOnHost.Health);
            Assert.AreEqual(4, hostOnGuest.Health, "The Host stayed outside the gap.");
        }

        [UnityTest]
        public IEnumerator ATollsRingsAreDashedThroughFromTheSide() => DashThroughEveryRing(GuestStart.x);

        /// <summary>From straight underneath every dash goes the same way as the ring.</summary>
        [UnityTest]
        public IEnumerator ATollsRingsAreDashedThroughFromRightUnderneath() => DashThroughEveryRing(0f);

        private IEnumerator DashThroughEveryRing(float from)
        {
            yield return EnterArena(badConnection: true);
            Place(guest, new Vector2(from, 0f));
            yield return new WaitForSeconds(0.5f);
            yield return StartFight();
            int dashes = 0;

            yield return Attack(BellMove.Toll, guestOnHost, NoGapBelow);
            yield return PlayOut((pattern, time) =>
            {
                var toll = (TollPattern)pattern;
                guestInput.Move = 0f;
                if (dashes >= toll.Count)
                    return;

                Vector2 at = InRoom(guest);
                float radius = toll.Radius(dashes, time);
                // Just before the ring arrives.
                if (radius >= 0f && Vector2.Distance(at, toll.Centre) - radius < 1.2f)
                {
                    dashes++;
                    DashTowards(guestInput, -at.x);
                }
            });

            Assert.AreEqual(3, dashes);
            Assert.AreEqual(5, guestOnHost.Health);
        }

        [UnityTest]
        public IEnumerator EveryWarningChangesTheBellsShapeAndColour()
        {
            settings.slamDamage = settings.sweepDamage = settings.tollDamage = 0;
            yield return EnterArena();
            yield return StartFight();
            SpriteRenderer body = Part(bellOnGuest, "Body");
            Color resting = body.color;

            var colours = new System.Collections.Generic.List<Color> { resting };
            foreach (BellMove move in new[] { BellMove.Slam, BellMove.Sweep, BellMove.Toll })
            {
                string shape = move switch { BellMove.Slam => "Tooth", BellMove.Sweep => "Fin", _ => "Core" };
                Assert.IsFalse(Part(bellOnGuest, shape).enabled, $"{move}: the shape is not there before.");

                yield return Attack(move, guestOnHost);
                yield return HostGuestRig.WaitUntil(
                    () => bellOnGuest.PatternTime > bellOnGuest.Pattern.Warning / 2f, "the middle of the warning");
                yield return null;

                Assert.IsTrue(Part(bellOnGuest, shape).enabled, $"{move}: a new shape.");
                colours.Add(body.color);
                yield return PlayOut();
            }

            Assert.AreEqual(4, colours.Distinct().Count(), "Each warning has a colour of its own.");
        }

        [UnityTest]
        public IEnumerator WhileTheBellHurtsItIsDrawnAsLargeAsWhatHurts([Values(BellMove.Slam, BellMove.Sweep)] BellMove move)
        {
            settings.slamDamage = settings.sweepDamage = 0;
            settings.slamDropSeconds = 0.5f;
            yield return EnterArena();
            yield return StartFight();
            SpriteRenderer strike = Part(bellOnGuest, "Strike");

            yield return Attack(move, guestOnHost);
            int looked = 0, lookedAfter = 0;
            while (bellOnGuest.Pattern != null)
            {
                float time = bellOnGuest.PatternTime;
                bool hurts = bellOnGuest.Pattern is SlamPattern slam
                    ? time > slam.Warning && time < slam.Lands
                    : ((SweepPattern)bellOnGuest.Pattern).IsSwinging(time);
                // What is drawn now was drawn at the end of the frame before.
                yield return null;
                if (bellOnGuest.Pattern is SlamPattern landed && time > landed.Lands + 0.3f)
                {
                    lookedAfter++;
                    Assert.IsFalse(strike.enabled, "A bell stuck in the floor is safe to stand by, and looks it.");
                }
                if (!hurts || bellOnGuest.Pattern == null)
                    continue;

                looked++;
                Assert.IsTrue(strike.enabled && strike.color.a > 0.99f, "It is drawn, and strongly.");
                Vector2 half = settings.bellSize / 2f - Vector2.one * 0.15f, centre = bellOnGuest.BellCentre;
                Bounds drawn = strike.bounds;
                Assert.LessOrEqual(drawn.min.x, centre.x - half.x);
                Assert.LessOrEqual(drawn.min.y, centre.y - half.y);
                Assert.GreaterOrEqual(drawn.max.x, centre.x + half.x);
                Assert.GreaterOrEqual(drawn.max.y, centre.y + half.y);
            }

            Assert.Greater(looked, 0);
            if (move == BellMove.Slam)
                Assert.Greater(lookedAfter, 0);
            yield return null;
            Assert.IsFalse(strike.enabled, "and not once it is over.");
        }

        // Written, not run.
        [UnityTest]
        public IEnumerator ASlamsWavesAreDrawnAsLargeAsWhatHurts()
        {
            settings.slamDamage = 0;
            // Not the size of the picture, so that a wave of a fixed size is found out.
            settings.waveSize = new Vector2(0.9f, 0.8f);
            yield return EnterArena();
            yield return StartFight();
            yield return Attack(BellMove.Slam, guestOnHost);

            int looked = 0;
            while (bellOnGuest.Pattern is SlamPattern slam)
            {
                Bounds[] hurting = slam.Waves(bellOnGuest.PatternTime).ToArray();
                // What is drawn now was drawn at the end of the frame before.
                yield return null;
                if (bellOnGuest.Pattern == null)
                    break;

                SpriteRenderer[] drawn = Showing("Wave");
                Assert.AreEqual(hurting.Length, drawn.Length, "One picture for each wave, and none without one.");
                foreach (Bounds wave in hurting)
                {
                    looked++;
                    Vector2 foot = bellOnGuest.transform.position + new Vector3(wave.center.x, wave.min.y);
                    SpriteRenderer picture = drawn.OrderBy(
                        shape => Vector2.Distance(shape.transform.position, foot)).First();
                    Assert.Less(Vector2.Distance(picture.transform.position, foot), 0.01f, "It is where it hurts.");
                    // The flame in the picture covers a box of 0.6 by 0.5. The picture itself has a clear margin.
                    Vector3 scale = picture.transform.lossyScale;
                    Assert.GreaterOrEqual(Mathf.Abs(scale.x) * 0.6f, wave.size.x - 0.001f);
                    Assert.GreaterOrEqual(scale.y * 0.5f, wave.size.y - 0.001f);
                    Assert.Greater(picture.color.a, 0.99f);
                }
            }

            Assert.Greater(looked, 0);
        }

        // Written, not run.
        [UnityTest]
        public IEnumerator ATollsRingsAreDrawnWhereverTheyHurt()
        {
            settings.tollDamage = 0;
            // Not the thickness of the picture, so that a ring of a fixed thickness is found out.
            settings.ringThickness = 0.7f;
            yield return EnterArena();
            yield return StartFight();
            // Gaps under the Bell and to both sides, so that solid parts of a ring reach the floor and both walls.
            yield return Attack(BellMove.Toll, guestOnHost, new[] { -90f, -30f, -150f });

            int looked = 0;
            while (bellOnGuest.Pattern is TollPattern toll)
            {
                float time = bellOnGuest.PatternTime;
                // What is drawn now was drawn at the end of the frame before.
                yield return null;
                if (bellOnGuest.Pattern == null)
                    break;

                SpriteRenderer[] pieces = Showing("Ring");
                Assert.IsTrue(pieces.All(piece => piece.color.a > 0.99f));
                for (int ring = 0; ring < toll.Count; ring++)
                {
                    float radius = toll.Radius(ring, time);
                    // While it is still inside the bell nobody can see it.
                    if (radius < 2f)
                        continue;

                    for (float degrees = 0f; degrees < 360f; degrees += 1.5f)
                    {
                        Vector2 way = Quaternion.Euler(0f, 0f, degrees) * Vector2.right, at = toll.Centre + way * radius;
                        // Its inner or outer side may still be in the room when its middle is not.
                        Vector2 half = way * (settings.ringThickness / 2f);
                        bool inRoom = new[] { at - half, at, at + half }.Any(
                            place => place.y >= 0f && Mathf.Abs(place.x) <= settings.arenaHalfWidth);
                        if (toll.InGap(ring, degrees) || !inRoom)
                            continue;

                        looked++;
                        Assert.IsTrue(pieces.Any(piece => Covers(piece, at, way)),
                            $"Ring {ring} hurts at {at} in the room, {radius:0.0} from the Bell, and is not drawn there.");
                    }
                }
            }

            Assert.Greater(looked, 0);
        }

        /// <summary>Whether a piece of a ring is drawn at this place in the room, from the ring's inner side to its outer side.</summary>
        private bool Covers(SpriteRenderer piece, Vector2 at, Vector2 outwards)
        {
            // The band in the picture is 0.5 thick, and a piece of it 0.32 long. The pieces are straight and the ring
            // is round, so a hair's breadth may be missing.
            const float HalfThick = 0.25f, HalfLong = 0.16f, Hair = 0.02f;
            foreach (float side in new[] { -0.5f, 0f, 0.5f })
            {
                Vector2 place = at + outwards * (side * settings.ringThickness);
                Vector2 inPicture = piece.transform.InverseTransformPoint(bellOnGuest.transform.position + (Vector3)place);
                if (Mathf.Abs(inPicture.x) > HalfThick + Hair || Mathf.Abs(inPicture.y) > HalfLong + Hair)
                    return false;
            }
            return true;
        }

        private SpriteRenderer[] Showing(string name) => bellOnGuest.GetComponentsInChildren<SpriteRenderer>()
            .Where(shape => shape.enabled && shape.name == name).ToArray();

        [UnityTest]
        public IEnumerator TheFloorASlamWillSweepIsShownAtFullHeightFromTheFirstMoment()
        {
            settings.slamDamage = 0;
            yield return EnterArena();
            yield return StartFight();
            yield return Attack(BellMove.Slam, guestOnHost);
            yield return HostGuestRig.WaitUntil(() => bellOnGuest.PatternTime > 0f, "the warning to begin");
            yield return null;

            SpriteRenderer[] teeth = bellOnGuest.GetComponentsInChildren<SpriteRenderer>()
                .Where(shape => shape.enabled && shape.name == "Path").ToArray();
            Assert.Less(bellOnGuest.PatternTime, settings.slamWarningSeconds / 2f, "It is still early.");
            Assert.Greater(teeth.Length * 0.5f, 2f * settings.arenaHalfWidth - 1f, "It crosses the whole room.");
            foreach (SpriteRenderer tooth in teeth)
            {
                Assert.GreaterOrEqual(tooth.bounds.max.y, bellOnGuest.transform.position.y + settings.waveSize.y);
                Assert.Greater(tooth.color.a, 0.5f);
            }
        }

        [UnityTest]
        public IEnumerator BothSidesStartAnAttackTogetherOnASlowConnection()
        {
            yield return EnterArena(badConnection: true);
            yield return StartFight();
            // FishNet measures the connection once a second.
            yield return new WaitForSeconds(1.5f);

            yield return Attack(BellMove.Slam, guestOnHost);
            Assert.LessOrEqual(bellOnGuest.PatternTime, 0.05f, "The Guest has missed none of the warning.");
            float onHost = Time.time - bell.PatternTime;
            float onGuest = Time.time - bellOnGuest.PatternTime;

            Assert.AreEqual(onHost, onGuest, 0.1f);
        }

        [UnityTest]
        public IEnumerator AnAnnouncementThatArrivesLateStillGivesTheWholeWarning()
        {
            settings.announceSeconds = 0f;
            yield return EnterArena(badConnection: true);
            yield return StartFight();

            yield return Attack(BellMove.Slam, guestOnHost);

            Assert.LessOrEqual(bellOnGuest.PatternTime, 0.05f);
            Assert.GreaterOrEqual(bellOnGuest.PatternTime, -0.001f);
            Assert.Greater(bell.PatternTime, 0.05f, "The Host's own is already under way.");
        }
    }
}
