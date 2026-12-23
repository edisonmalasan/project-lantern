using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>
    /// Which of the Bell and its Clapper a real swing hurts, from the places players stand and jump, on a slow
    /// connection. One swing hurts only one of them and gives one Light.
    /// </summary>
    public sealed class BellSwingTests : BellTestBase
    {
        private const float SlamX = -5f;

        private readonly List<Damageable> landed = new();
        private float usualSwing;
        /// <summary>The one who swings: on their own screen, and the Host's copy.</summary>
        private LanternVitals hitter, hitterOnHost;
        /// <summary>The other player: on their own screen, and the Host's copy.</summary>
        private LanternVitals friend, friendOnHost;
        /// <summary>The boss on the screen of the one who swings.</summary>
        private BellBoss seen;
        private LanternBlade blade;

        [UnityTest]
        public IEnumerator ASwingThatMeetsTheOtherOneLaterHurtsOnlyTheFirst([Values] bool hostHits, [Values] bool bellFirst)
        {
            // Long enough to carry from the one to the other.
            usualSwing = CombatSettings.Current.swingActiveSeconds;
            CombatSettings.Current.swingActiveSeconds = 1f;
            yield return Begin(hostHits);
            // Under the edge an upward swing reaches only the Bell, and low under the middle only the Clapper.
            Vector2 start = bellFirst ? new Vector2(1.5f, 3.4f) : new Vector2(0f, 2.6f);
            var reachesBoth = new Vector2(0f, 3.4f);
            yield return HoldAt(hitter, start, 0.5f);

            Assert.IsTrue(blade.Swing(SwingDirection.Up));
            yield return HoldAt(hitter, start, 0.1f);
            Damageable first = bellFirst ? seen.GetComponent<Damageable>() : seen.Clapper;
            CollectionAssert.AreEqual(new[] { first }, landed, "It starts where it reaches only one.");
            yield return HoldAt(hitter, reachesBoth, 1.4f);

            CollectionAssert.AreEqual(new[] { first }, landed, "The blade itself leaves the other alone.");
            Assert.AreEqual(1, hitter.GetComponent<HitFeedback>().SoundsPlayed);
            AssertHurt(bellHits: bellFirst ? 1 : 0, clapperHits: bellFirst ? 0 : 1, light: 1);

            // The Clapper was in reach there: a new swing hurts it.
            Assert.IsTrue(blade.Swing(SwingDirection.Up));
            yield return HoldAt(hitter, reachesBoth, 0.5f);
            Assert.AreEqual(seen.Clapper, landed[landed.Count - 1]);
            AssertHurt(bellHits: bellFirst ? 1 : 0, clapperHits: bellFirst ? 1 : 2, light: 2);
        }

        [UnityTest]
        public IEnumerator AForwardSwingAtAStuckBellFromTheBladesTipOrOffTheFloorHurtsOnlyTheBell([Values] bool hostHits)
        {
            yield return Begin(hostHits);
            yield return StickInTheFloor();

            yield return SwingLeftFrom(new Vector2(SlamX + 2.4f, 0f));
            CollectionAssert.AreEqual(new[] { seen.GetComponent<Damageable>() }, landed, "From the tip.");
            AssertHurt(bellHits: 1, clapperHits: 0, light: 1);

            // Close enough to reach the Clapper from the floor, but as high as a small hop.
            yield return SwingLeftFrom(new Vector2(SlamX + 1.6f, 0.7f));
            Assert.AreEqual(2, landed.Count);
            AssertHurt(bellHits: 2, clapperHits: 0, light: 2);

            yield return SwingLeftFrom(new Vector2(SlamX + 1.6f, 0f));
            Assert.AreEqual(3, landed.Count);
            AssertHurt(bellHits: 2, clapperHits: 1, light: 3);
            Assert.IsTrue(((SlamPattern)bell.Pattern).IsStuck(bell.PatternTime), "The Bell got up too early for this test.");
        }

        [UnityTest]
        public IEnumerator ADownHitFromOnTopOfAStuckBellHurtsOnlyTheBellAndBounces([Values] bool hostHits)
        {
            yield return Begin(hostHits);
            yield return StickInTheFloor();
            var bounces = new List<float>();
            blade.Bounced += bounces.Add;
            var onTop = new Vector2(SlamX, 4.4f);
            yield return HoldAt(hitter, onTop, 0.5f);

            Assert.IsTrue(blade.Swing(SwingDirection.Down));
            yield return Steps(8);

            Assert.Greater(hitter.transform.position.y, onTop.y + 0.5f, "It threw the player up.");
            yield return new WaitForSeconds(0.3f);
            CollectionAssert.AreEqual(new[] { CombatSettings.Current.downHitBounceSpeed }, bounces);
            CollectionAssert.AreEqual(new[] { seen.GetComponent<Damageable>() }, landed);
            AssertHurt(bellHits: 1, clapperHits: 0, light: 1);
        }

        [UnityTest]
        public IEnumerator ADoubledHitOnTheOpenWeakPointGivesOneLight([Values] bool hostHits)
        {
            yield return Begin(hostHits);
            bell.Clapper.TakeHit(99, null);
            yield return HostGuestRig.WaitUntil(
                () => bellOnGuest.IsClapperBroken && bellOnGuest.Phase == BellPhase.Fighting, "the second phase");
            yield return StickInTheFloor();
            Assert.IsTrue(bell.HoldWeakPointOpen(4f, friendOnHost));

            yield return SwingLeftFrom(new Vector2(SlamX + 1.6f, 0f));

            Assert.IsTrue(bell.IsWeakPointOpen, "It shut too early for this test.");
            Assert.AreEqual(1, landed.Count);
            Assert.AreEqual(78, bell.Health, "The hit counts double.");
            Assert.AreEqual(1, hitterOnHost.Light, "One Light all the same.");
        }

        private IEnumerator Begin(bool hostHits)
        {
            // Only the attacks a test asks for, without waves, and nothing that hurts.
            settings.restSeconds = 100f;
            settings.waveSize = new Vector2(0f, -1f);
            settings.slamDamage = 0;
            settings.slamStuckSeconds = 8f;
            yield return EnterArena(badConnection: true);
            yield return StartFight();

            hitter = hostHits ? host : guest;
            hitterOnHost = hostHits ? host : guestOnHost;
            friend = hostHits ? guest : host;
            friendOnHost = hostHits ? guestOnHost : host;
            seen = hostHits ? bell : bellOnGuest;
            blade = hitter.GetComponent<LanternBlade>();
            landed.Clear();
            blade.Landed += landed.Add;
        }

        /// <summary>A Slam at SlamX, stuck in the floor on both screens, with both players out of its way.</summary>
        private IEnumerator StickInTheFloor()
        {
            Place(hitter, new Vector2(3f, 0f));
            // Long enough for their older places, still on the way to the Host, to have arrived.
            yield return HoldAt(friend, new Vector2(SlamX, 0f), 0.5f);
            yield return HostGuestRig.WaitUntil(
                () => Mathf.Abs(friendOnHost.transform.position.x - SlamX) < 0.1f, "the Host to see the friend there");
            yield return Attack(BellMove.Slam, friendOnHost);
            Place(friend, new Vector2(9f, 0f));
            var slam = (SlamPattern)bell.Pattern;
            Assert.AreEqual(SlamX, slam.Order.ToX, 0.15f);
            yield return HostGuestRig.WaitUntil(
                () => bellOnGuest.PatternTime >= slam.Lands + 0.15f && bell.PatternTime >= slam.Lands + 0.15f,
                "the Bell to be stuck");
        }

        /// <summary>One swing to the left from there, and time for the Host to hear of it.</summary>
        private IEnumerator SwingLeftFrom(Vector2 there)
        {
            // The Host believes a Guest's hit only once it has seen the Guest there.
            yield return HoldAt(hitter, there, 0.5f);
            Assert.IsTrue(blade.Swing(SwingDirection.Left));
            yield return HoldAt(hitter, there, 0.5f);
        }

        private void AssertHurt(int bellHits, int clapperHits, int light)
        {
            Assert.AreEqual(80 - bellHits, bell.Health, "The Bell.");
            Assert.AreEqual(20 - clapperHits, bell.Clapper.Health, "The Clapper.");
            Assert.AreEqual(light, hitterOnHost.Light, "One Light for one swing.");
        }

        [TearDown]
        public void PutTheSwingBack()
        {
            if (usualSwing > 0f)
                CombatSettings.Current.swingActiveSeconds = usualSwing;
            usualSwing = 0f;
        }
    }
}
