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
            int looked = 0;
            while (bellOnGuest.Pattern != null)
            {
                float time = bellOnGuest.PatternTime;
                bool hurts = bellOnGuest.Pattern is SlamPattern slam
                    ? time > slam.Warning && time < slam.Lands
                    : ((SweepPattern)bellOnGuest.Pattern).IsSwinging(time);
                // What is drawn now was drawn at the end of the frame before.
                yield return null;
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
            yield return null;
            Assert.IsFalse(strike.enabled, "and not once it is over.");
        }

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
