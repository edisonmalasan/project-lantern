using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>How a fight begins, begins again after everyone falls, and is over, on a slow connection.</summary>
    public sealed class BellArenaTests : BellTestBase
    {
        private float usualSwing;

        [UnityTest]
        public IEnumerator EveryHookIsDrawnBehindTheLivingBellOnBothScreens()
        {
            yield return EnterArena();
            TetherTarget[] hooks = arena.GetComponentsInChildren<TetherTarget>();
            Assert.AreEqual(3, hooks.Length);
            foreach (BellBoss seen in new[] { bell, bellOnGuest })
            {
                // With everything the Bell adds to itself when it wakes, such as its halo.
                SpriteRenderer[] parts = seen.GetComponentsInChildren<SpriteRenderer>(true);
                Assert.IsTrue(parts.Any(part => part.name == "Halo"), "The Bell has made its own parts.");
                int lowest = parts.Min(part => part.sortingOrder);
                foreach (SpriteRenderer shape in hooks.SelectMany(hook => hook.GetComponentsInChildren<SpriteRenderer>()))
                    Assert.Less(shape.sortingOrder, lowest - 2, shape.transform.parent.name);
            }
        }

        [UnityTest]
        public IEnumerator EveryHookIsDrawnUpright()
        {
            yield return EnterArena();
            SpriteRenderer[] drawn = arena.GetComponentsInChildren<SpriteRenderer>()
                .Where(shape => shape.name == "Hook picture").ToArray();
            Assert.AreEqual(3, drawn.Length);
            foreach (SpriteRenderer hook in drawn)
                Assert.Less(Quaternion.Angle(hook.transform.rotation, Quaternion.identity), 1f, hook.transform.parent.name);
        }

        [UnityTest]
        public IEnumerator JumpingUpAndHittingTheClapperStartsTheFightOnBothScreens([Values] bool hostHits)
        {
            yield return EnterArena(badConnection: true);
            var look = bellOnGuest.GetComponent<BellLook>();
            Assert.AreEqual(BellPhase.Waiting, bellOnGuest.Phase);
            Assert.AreEqual(UiText.HitTheClapper, look.Hint);
            Assert.Less(look.HealthShare, 0f, "No health bar before the fight.");
            Assert.IsFalse(bell.GetComponent<Damageable>().CanBeHurt, "Only the Clapper can be hit.");
            LanternVitals hitter = hostHits ? host : guest;
            ScriptedInput input = hostHits ? hostInput : guestInput;
            Place(hitter, Vector2.zero);
            yield return HostGuestRig.WaitUntil(() => Movement(hitter).IsGrounded, "the hitter to stand");
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(BellPhase.Waiting, bell.Phase);

            input.Vertical = 1f;
            input.PressJump();
            // Near the top of the jump, however fast this PC draws.
            yield return HostGuestRig.WaitUntil(() => hitter.transform.position.y > 3f, "the jump");
            input.PressAttack();
            yield return HostGuestRig.WaitUntil(() => bell.Phase == BellPhase.Fighting, "the swing to start the fight");

            yield return HostGuestRig.WaitUntil(
                () => bell.Phase == BellPhase.Fighting && bellOnGuest.Phase == BellPhase.Fighting
                    && bellOnGuest.Health == 80 && bellOnGuest.Clapper.Health == 20,
                "the fight to start, with the Clapper whole again");
            input.JumpHeld = false;
            input.Vertical = 0f;
            Assert.AreEqual(80, bell.Health);
            Assert.AreEqual(20, bell.Clapper.Health);
            Assert.AreEqual("", look.Hint);
            Assert.AreEqual(1f, look.HealthShare);
        }

        [UnityTest]
        public IEnumerator WhenABeatenBellHangsAgainEveryoneIsFreshWhereTheyAre([Values] bool hostFell)
        {
            settings.defeatResetSeconds = 1.5f;
            settings.restSeconds = 100f;
            yield return EnterArena(badConnection: true);
            yield return StartFight();
            LanternVitals fallen = hostFell ? host : guest, fallenOnHost = hostFell ? host : guestOnHost;
            LanternVitals otherOnHost = hostFell ? guestOnHost : host;
            Place(fallen, new Vector2(7f, 0f));
            yield return new WaitForSeconds(0.5f);
            otherOnHost.AddLight(5);
            fallenOnHost.AddLight(3);
            Assert.IsTrue(otherOnHost.Hurt(2));
            Assert.IsTrue(fallenOnHost.Hurt(99));
            yield return HostGuestRig.WaitUntil(
                () => fallen.GetComponent<LanternGhost>().IsGhost, "the fallen player to be a Ghost");
            float where = fallen.transform.position.x;

            bell.GetComponent<Damageable>().TakeHit(999, null);
            yield return HostGuestRig.WaitUntil(() => bellOnGuest.Phase == BellPhase.Defeated, "the win");
            Assert.AreEqual(3, otherOnHost.Health, "Nothing changes until the Bell hangs again.");
            yield return HostGuestRig.WaitUntil(() => bellOnGuest.Phase == BellPhase.Waiting, "the Bell to hang again");

            var everyone = new[] { host, guest, guestOnHost, hostOnGuest };
            yield return HostGuestRig.WaitUntil(
                () => everyone.All(player => player.Health == 5 && player.Light == 0
                    && !player.GetComponent<LanternGhost>().IsGhost),
                "everyone to be fresh on both screens");
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(where, fallen.transform.position.x, 0.3f, "The Ghost stood up where it was.");
            Assert.AreEqual(0f, fallen.GetComponent<GhostView>().Black, "No fade.");
        }

        [UnityTest]
        public IEnumerator TheSwingThatStartsTheFightDoesNotHurtTheBell([Values] bool hostHits, [Values] bool rising)
        {
            // Long enough to be still out when the swinger's screen learns that the fight has started.
            usualSwing = CombatSettings.Current.swingActiveSeconds;
            CombatSettings.Current.swingActiveSeconds = 0.6f;
            yield return EnterArena();
            LanternVitals hitter = hostHits ? host : guest;
            // Held in the air where one upward swing reaches the Clapper and the Bell above it.
            var there = new Vector2(0f, 3.4f);
            // The Host believes a Guest's hit only once it has seen the Guest there.
            yield return HoldAt(hitter, there, 0.5f);
            if (rising)
            {
                // Low enough to reach only the Clapper, until the fight is on and the Bell can be hurt.
                yield return HoldAt(hitter, new Vector2(0f, 2.6f), 0.2f);
                Assert.IsTrue(hitter.GetComponent<LanternBlade>().Swing(SwingDirection.Up));
                float swungAt = Time.time;
                var seen = (hostHits ? bell : bellOnGuest).GetComponent<Damageable>();
                while (!seen.CanBeHurt)
                {
                    Assert.Less(Time.time - swungAt, 0.4f, "The fight did not start while the swing was still out.");
                    yield return HoldAt(hitter, new Vector2(0f, 2.6f), 0.02f);
                }
                Assert.AreEqual(0, Clinks(hitter), "The swing reached the Bell too early for this test.");
            }
            else
            {
                Assert.IsTrue(hitter.GetComponent<LanternBlade>().Swing(SwingDirection.Up));
            }
            yield return HoldAt(hitter, there, 1f);

            Assert.AreEqual(BellPhase.Fighting, bell.Phase);
            Assert.AreEqual(80, bell.Health, "The same swing hurt the Bell.");
            Assert.AreEqual(0, Clinks(hitter), "A swing that hit does not also clink.");
            foreach (BellBoss screen in new[] { bell, bellOnGuest })
                Assert.AreEqual(0, screen.TryGetComponent(out HitFlash flash) ? flash.Shown : 0, "Nor does the Bell flash.");
        }

        [UnityTest]
        public IEnumerator ASwingAtTheWaitingBellClinksAndEarnsNothing([Values] bool hostSwings)
        {
            yield return EnterArena();
            LanternVitals hitter = hostSwings ? host : guest;
            LanternVitals onHost = hostSwings ? host : guestOnHost;
            // In the air beside the Bell, where a sideways swing reaches it and not the Clapper under it.
            var there = new Vector2(-2f, 6f);
            yield return HoldAt(hitter, there, 0.5f);
            Assert.IsTrue(hitter.GetComponent<LanternBlade>().Swing(SwingDirection.Right));
            yield return HoldAt(hitter, there, 0.5f);

            Assert.AreEqual(1, Clinks(hitter), "One clink for one swing.");
            var felt = hitter.GetComponent<HitFeedback>();
            Assert.AreEqual(0, felt.SoundsPlayed, "No sound of a hit.");
            Assert.IsFalse(felt.IsPaused);
            Assert.AreEqual(0, onHost.Light, "No Light.");
            Assert.AreEqual(BellPhase.Waiting, bell.Phase);
        }

        [UnityTest]
        public IEnumerator OneSwingHurtsTheClapperOrTheBellAndTheHostCountsOnlyOne([Values] bool hostHits)
        {
            yield return EnterArena(badConnection: true);
            yield return StartFight();
            LanternVitals hitter = hostHits ? host : guest;
            LanternVitals onHost = hostHits ? host : guestOnHost;
            BellBoss seen = hostHits ? bell : bellOnGuest;
            var blade = hitter.GetComponent<LanternBlade>();

            // Under the middle, where an upward swing reaches both at the same moment.
            var middle = new Vector2(0f, 3.4f);
            yield return HoldAt(hitter, middle, 0.5f);
            Assert.IsTrue(blade.Swing(SwingDirection.Up));
            yield return HoldAt(hitter, middle, 0.6f);
            Assert.AreEqual(19, bell.Clapper.Health, "The Clapper is the one hurt.");
            Assert.AreEqual(80, bell.Health);
            Assert.AreEqual(1, onHost.Light, "One Light for one swing.");
            Assert.AreEqual(1, hitter.GetComponent<HitFeedback>().SoundsPlayed);
            foreach (BellBoss screen in new[] { bell, bellOnGuest })
                Assert.AreEqual(0, screen.TryGetComponent(out HitFlash flash) ? flash.Shown : 0, "The Bell flashed.");

            // Even if a PC reports the other as well.
            blade.ReportHit(blade.SwingNumber, seen.GetComponent<Damageable>());
            yield return HoldAt(hitter, middle, 0.4f);
            Assert.AreEqual(80, bell.Health);
            Assert.AreEqual(1, onHost.Light);

            // Under the edge, where it reaches only the Bell.
            var edge = new Vector2(1.5f, 3.4f);
            yield return HoldAt(hitter, edge, 0.5f);
            Assert.IsTrue(blade.Swing(SwingDirection.Up));
            yield return HoldAt(hitter, edge, 0.6f);
            blade.ReportHit(blade.SwingNumber, seen.Clapper);
            yield return HoldAt(hitter, edge, 0.4f);
            Assert.AreEqual(79, bell.Health);
            Assert.AreEqual(19, bell.Clapper.Health);
            Assert.AreEqual(2, onHost.Light);
        }

        [UnityTest]
        public IEnumerator TheSwingThatBreaksTheClapperDoesNotHurtTheBell([Values] bool hostHits)
        {
            // Still out when the pause is over and the Bell can be hurt again.
            usualSwing = CombatSettings.Current.swingActiveSeconds;
            CombatSettings.Current.swingActiveSeconds = 1f;
            settings.clapperBreakSeconds = 0.1f;
            settings.restSeconds = 100f;
            yield return EnterArena();
            yield return StartFight();
            bell.Clapper.ResetHealth(1);
            yield return HostGuestRig.WaitUntil(() => bellOnGuest.Clapper.Health == 1, "the Guest to know");
            LanternVitals hitter = hostHits ? host : guest;
            var there = new Vector2(0f, 3.4f);
            yield return HoldAt(hitter, there, 0.5f);

            Assert.IsTrue(hitter.GetComponent<LanternBlade>().Swing(SwingDirection.Up));
            yield return HoldAt(hitter, there, 1.3f);

            Assert.IsTrue(bell.IsClapperBroken);
            Assert.AreEqual(BellPhase.Fighting, bell.Phase);
            Assert.AreEqual(80, bell.Health);
            Assert.AreEqual(1, (hostHits ? host : guestOnHost).Light);
        }

        [UnityTest]
        public IEnumerator ASwingAtTheFootOfTheBellDoesNotClinkOnTheUnseenSnare()
        {
            settings.restSeconds = 100f;
            yield return EnterArena();
            yield return StartFight();
            // As a Snare that ended without being cut leaves it.
            bell.Snare.ResetHealth(3);
            yield return HostGuestRig.WaitUntil(() => bellOnGuest.Snare.Health == 3, "the Guest to know");
            Place(guest, new Vector2(-1f, 0f));
            yield return Steps(10);

            Assert.IsTrue(guest.GetComponent<LanternBlade>().Swing(SwingDirection.Right));
            yield return new WaitForSeconds(0.3f);

            Assert.AreEqual(0, Clinks(guest));
        }

        [UnityTest]
        public IEnumerator AHitOnTheBellHoldsOnlyTheBellStill()
        {
            settings.tollDamage = 0;
            settings.restSeconds = 100f;
            yield return EnterArena();
            yield return StartFight();
            yield return Attack(BellMove.Toll, guestOnHost);
            yield return HostGuestRig.WaitUntil(
                () => bellOnGuest.PatternTime >= settings.tollWarningSeconds + 0.7f, "the rings to be out");
            yield return null;
            if (!guest.TryGetComponent(out HitFeedback felt))
                felt = guest.gameObject.AddComponent<HitFeedback>();

            felt.Hit(bellOnGuest.gameObject);

            SpriteRenderer[] rings = bellOnGuest.GetComponentsInChildren<SpriteRenderer>()
                .Where(shape => shape.enabled && shape.name == "Ring").ToArray();
            Assert.Greater(rings.Length, 50);
            Assert.IsTrue(rings.All(shape => !shape.forceRenderingOff), "The rings go on being drawn as they move.");
            Assert.IsTrue(Part(bellOnGuest, "Body").forceRenderingOff, "The bell holds still.");
            Assert.Less(Object.FindObjectsByType<SpriteRenderer>().Count(shape => shape.name == "Held picture"), 25);
        }

        [UnityTest]
        public IEnumerator AHitJoltsThePictureOfTheBellAndNotWhatCanBeHit()
        {
            settings.restSeconds = 100f;
            yield return EnterArena();
            yield return StartFight();
            Transform look = bellOnGuest.transform.Find("Bell/Look");
            var box = bellOnGuest.transform.Find("Bell/Hitbox").GetComponent<Collider2D>();
            Bounds before = box.bounds;

            HitFlash.Show(bellOnGuest.gameObject);
            float most = 0f;
            for (float until = Time.time + 0.3f; Time.time < until;)
            {
                yield return null;
                most = Mathf.Max(most, Mathf.Abs(Mathf.DeltaAngle(0f, look.eulerAngles.z)));
                Assert.Less(Vector2.Distance(before.center, box.bounds.center), 0.001f, "What can be hit stays where it is.");
            }
            // Hanging still it sways by less than a degree.
            Assert.Greater(most, 1.2f, "The picture jolts.");
        }

        private static int Clinks(LanternVitals spirit) =>
            spirit.TryGetComponent(out HitFeedback felt) ? felt.ClinksPlayed : 0;

        [TearDown]
        public void PutTheSwingBack()
        {
            if (usualSwing > 0f)
                CombatSettings.Current.swingActiveSeconds = usualSwing;
            usualSwing = 0f;
        }

        [UnityTest]
        public IEnumerator WhenEveryoneFallsAFreshFightBeginsWithinThreeSeconds()
        {
            // No attacks of the Bell's own, so that nothing has hurt them just before they fall.
            settings.restSeconds = 100f;
            yield return EnterArena(badConnection: true);
            yield return StartFight();
            bell.GetComponent<Damageable>().TakeHit(30, null);
            yield return BreakClapper();
            Place(guest, new Vector2(9f, 0f));
            Place(host, new Vector2(-9f, 0f));
            yield return new WaitForSeconds(0.3f);

            float fellAt = Time.time;
            Assert.IsTrue(guestOnHost.Hurt(99));
            Assert.IsTrue(host.Hurt(99));

            yield return HostGuestRig.WaitUntil(
                () => bellOnGuest.Phase == BellPhase.Fighting && !bellOnGuest.IsClapperBroken
                    && bellOnGuest.Health == 80 && bellOnGuest.Clapper.Health == 20
                    && guest.Health == 5 && hostOnGuest.Health == 5
                    && Mathf.Abs(guest.transform.position.x) < 3f && Mathf.Abs(host.transform.position.x) < 3f,
                "both up at the start, and a fresh fight");
            Assert.Less(Time.time - fellAt, 3f);
            Assert.AreEqual(80, bell.Health);
            Assert.AreEqual(BellPhase.Fighting, bell.Phase);
        }

        [UnityTest]
        public IEnumerator ABeatenBellHangsAgainAfterAWhileAndCanBeFoughtAgain()
        {
            Assert.AreEqual(8f, Resources.Load<BellSettings>("BellSettings").defeatResetSeconds);
            settings.defeatResetSeconds = 1.5f;
            yield return EnterArena(badConnection: true);
            yield return StartFight();

            bell.GetComponent<Damageable>().TakeHit(999, null);
            yield return HostGuestRig.WaitUntil(() => bell.Phase == BellPhase.Defeated, "defeat");
            float beatenAt = Time.time;
            yield return HostGuestRig.WaitUntil(() => bellOnGuest.Phase == BellPhase.Defeated, "the Guest to see it");
            yield return null;
            foreach (BellBoss screen in new[] { bell, bellOnGuest })
            {
                var look = screen.GetComponent<BellLook>();
                Assert.AreEqual(UiText.BellSilenced, look.Hint, "The win is announced on both screens.");
                Assert.Less(look.HealthShare, 0f, "No empty health bar.");
            }

            yield return HostGuestRig.WaitUntil(
                () => bellOnGuest.Phase == BellPhase.Waiting && bellOnGuest.Health == 80
                    && bellOnGuest.Clapper.Health == 20 && !bellOnGuest.IsClapperBroken, "the Bell to hang again");
            Assert.AreEqual(1.5f, Time.time - beatenAt, 0.5f);

            Assert.IsTrue(bell.Clapper.TakeHit(1, guestOnHost.GetComponent<LanternBlade>()));
            yield return HostGuestRig.WaitUntil(
                () => bellOnGuest.Phase == BellPhase.Fighting && bellOnGuest.Clapper.Health == 20, "another fight");
        }
    }
}
