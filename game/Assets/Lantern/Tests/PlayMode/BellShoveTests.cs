using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>A Guest's Ghost shoving the Bell's rings and waves away, on a slow connection.</summary>
    public sealed class BellShoveTests : BellTestBase
    {
        private static readonly float[] NoGapBelow = { 90f, 90f };

        [UnityTest]
        public IEnumerator AGhostsShoveTakesAwayTheRingBesideItOnBothScreensAndNoOther()
        {
            // Two slow rings far apart, so that only the first is anywhere near the Ghost.
            settings.ringCount = 2;
            settings.ringSpeed = 4f;
            settings.ringSpacingSeconds = 2f;
            yield return GhostAt(new Vector2(0f, 1.5f));
            // The standing Host is on the floor, further out than the Ghost.
            Place(host, new Vector2(-6f, 0f));
            yield return Attack(BellMove.Toll, host, NoGapBelow);
            var here = (TollPattern)bell.Pattern;
            var there = (TollPattern)bellOnGuest.Pattern;
            // The bell's middle is about 6 above the Ghost's feet: the first ring comes to it.
            yield return HostGuestRig.WaitUntil(
                () => there.Radius(0, bellOnGuest.PatternTime) >= 3.5f, "the first ring to come near the Ghost");

            guestInput.PressAttack();

            yield return HostGuestRig.WaitUntil(
                () => there.Radius(0, bellOnGuest.PatternTime) < 0f && here.Radius(0, bell.PatternTime) < 0f,
                "the ring to vanish on both screens", 1f);
            // By now the first ring would have passed the Host, and the second is on its way.
            yield return HostGuestRig.WaitUntil(
                () => bellOnGuest.PatternTime >= there.Warning + 2.5f, "the second ring");
            Assert.AreEqual(5, host.Health, "The shoved ring never reached them.");
            Assert.AreEqual(5, hostOnGuest.Health);
            Assert.Greater(there.Radius(1, bellOnGuest.PatternTime), 0f, "The far ring stays.");
            Assert.Greater(here.Radius(1, bell.PatternTime), 0f);
            yield return PlayOut();
            Assert.AreEqual(4, host.Health, "And it still hurts.");
        }

        [UnityTest]
        public IEnumerator AGhostsShoveTakesAwayTheWaveBesideItAndLeavesTheOther()
        {
            settings.waveSpeed = 4f;
            yield return GhostAt(new Vector2(-4f, 0f));
            // The Slam lands where the Host is now; then they stand in the left wave's way, beyond the Ghost.
            Place(host, Vector2.zero);
            yield return new WaitForSeconds(0.3f);
            yield return Attack(BellMove.Slam, host);
            Place(host, new Vector2(-8f, 0f));
            var here = (SlamPattern)bell.Pattern;
            var there = (SlamPattern)bellOnGuest.Pattern;
            yield return HostGuestRig.WaitUntil(
                () => bellOnGuest.PatternTime >= there.Lands + 0.3f, "the waves to set off");
            Assert.AreEqual(2, there.Waves(bellOnGuest.PatternTime).Count());

            guestInput.PressAttack();

            yield return HostGuestRig.WaitUntil(
                () => there.Waves(bellOnGuest.PatternTime).Count() == 1 && here.Waves(bell.PatternTime).Count() == 1,
                "one wave to vanish on both screens", 1f);
            Assert.Greater(there.Waves(bellOnGuest.PatternTime).Single().center.x, 0f, "The far one stays.");
            yield return PlayOut();
            Assert.AreEqual(5, host.Health);
            Assert.AreEqual(5, hostOnGuest.Health);
        }

        /// <summary>A fight with the Guest a Ghost, floating at this place.</summary>
        private IEnumerator GhostAt(Vector2 place)
        {
            settings.restSeconds = 100f;
            yield return EnterArena(badConnection: true);
            yield return StartFight();
            Assert.IsTrue(guestOnHost.Hurt(99));
            yield return HostGuestRig.WaitUntil(
                () => guest.GetComponent<LanternGhost>().IsGhost, "the Guest to be a Ghost");
            Place(guest, place);
            yield return HostGuestRig.WaitUntil(
                () => Vector2.Distance(guestOnHost.transform.position, place) < 0.2f, "the Host to see it there");
        }
    }
}
