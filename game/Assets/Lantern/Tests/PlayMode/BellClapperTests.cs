using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    public sealed class BellClapperTests : BellTestBase
    {
        [UnityTest]
        public IEnumerator BreakingTheClapperPausesTheFightAndChangesItOnBothSides()
        {
            settings.tollDamage = 0;
            yield return EnterArena(badConnection: true);
            yield return StartFight();
            yield return Attack(BellMove.Toll, guestOnHost);
            SpriteRenderer lip = Part(bellOnGuest, "Bell/Lip"), piece = Part(bellOnGuest, "Bell/LeftLip");
            Color before = Part(bellOnGuest, "Bell/Body").color;
            Assert.IsTrue(lip.enabled);

            HurryUp();
            var after = new List<BellPattern>();
            bellOnGuest.AttackEnded += after.Add;
            float brokenAt = Time.time;
            bell.Clapper.TakeHit(bell.Clapper.Health, null);

            yield return HostGuestRig.WaitUntil(
                () => bellOnGuest.IsClapperBroken && bellOnGuest.Phase == BellPhase.Breaking
                    && bellOnGuest.Pattern == null, "the Guest to see it break");
            Assert.AreEqual(BellPhase.Breaking, bell.Phase);
            Assert.IsNull(bell.Pattern, "The Toll stops.");
            yield return null;
            Assert.IsFalse(Part(bellOnGuest, "Bell/Clapper").enabled);
            Assert.IsFalse(lip.enabled);
            Assert.IsTrue(piece.enabled, "A broken lip: a different shape.");

            yield return HostGuestRig.WaitUntil(() => bell.Pattern != null, "the fight to go on");
            Assert.GreaterOrEqual(Time.time - brokenAt, 0.95f, "A second's pause.");
            Assert.AreNotEqual(before, Part(bellOnGuest, "Bell/Body").color);

            after.Clear();
            yield return HostGuestRig.WaitUntil(() => after.Count >= 8, "eight attacks", 20f);
            bool swept = false;
            foreach (BellPattern attack in after)
            {
                Assert.AreNotEqual(BellMove.Toll, attack.Order.Move, "No more Toll.");
                if (attack.Order.Move != BellMove.Sweep)
                    continue;
                swept = true;
                Assert.AreEqual(1.2f, attack.Order.Speed, 0.001f, "A faster Sweep.");
            }
            Assert.IsTrue(swept);
        }

        [UnityTest]
        public IEnumerator AfterTheClapperTheBossIsOnlyHurtWhileTheWeakPointIsOpen()
        {
            yield return EnterArena(badConnection: true);
            yield return StartFight();
            yield return BreakClapper();
            Assert.IsFalse(bell.TryGetComponent(out Damageable body) && body.CanBeHurt, "Armoured.");

            yield return Attack(BellMove.Slam, host);
            Assert.IsFalse(bellOnGuest.IsWeakPointOpen, "Not during the warning.");

            yield return HostGuestRig.WaitUntil(
                () => bell.IsWeakPointOpen && bellOnGuest.IsWeakPointOpen, "the weak point to open");
            Assert.IsTrue(bellOnGuest.IsWeakPointExposed);
            int health = bell.Health;
            Assert.IsTrue(body.TakeHit(1, guestOnHost.GetComponent<LanternBlade>()));
            Assert.AreEqual(health - 1, bell.Health, "No bonus when it opens by itself.");
            float openedAt = Time.time;

            yield return HostGuestRig.WaitUntil(() => !bell.IsWeakPointOpen, "it to shut again");
            Assert.AreEqual(1f, Time.time - openedAt, 0.2f);
            yield return new WaitForSeconds(settings.hostGraceSeconds + 0.05f);
            Assert.IsFalse(body.TakeHit(1, guestOnHost.GetComponent<LanternBlade>()));
            yield return HostGuestRig.WaitUntil(
                () => bellOnGuest.Health == health - 1 && !bellOnGuest.IsWeakPointOpen, "the Guest to agree");
        }

        [UnityTest]
        public IEnumerator AHeldWeakPointDoublesEveryoneElsesHitsAndKeepsTheBellDown()
        {
            settings.weakPointOpensByItselfForTwo = false;
            yield return EnterArena(badConnection: true);
            yield return StartFight();
            var holder = host;
            Assert.IsFalse(bell.HoldWeakPointOpen(2f, holder), "Nothing to hold while the Clapper is on.");
            yield return BreakClapper();
            var body = bell.GetComponent<Damageable>();
            var puller = holder.GetComponent<LanternBlade>();
            var friend = guestOnHost.GetComponent<LanternBlade>();

            yield return Attack(BellMove.Slam, holder);
            var slam = (SlamPattern)bell.Pattern;
            yield return HostGuestRig.WaitUntil(() => bell.PatternTime >= slam.Lands + 0.3f, "the bell to be stuck");
            Assert.IsFalse(bell.IsWeakPointOpen, "With two players it can be set not to open by itself.");
            Assert.IsTrue(bell.IsWeakPointExposed, "But it can be got hold of.");

            Assert.IsTrue(bell.HoldWeakPointOpen(2f, holder));
            float heldAt = Time.time;
            int health = bell.Health;
            body.TakeHit(1, friend);
            Assert.AreEqual(health - 2, bell.Health);
            body.TakeHit(1, puller);
            Assert.AreEqual(health - 3, bell.Health, "The one holding it gets no bonus.");

            yield return new WaitForSeconds(1.5f);
            Assert.IsTrue(bellOnGuest.IsWeakPointOpen);
            Assert.IsTrue(((SlamPattern)bell.Pattern).IsStuck(bell.PatternTime), "Still down on the Host.");
            Assert.IsTrue(((SlamPattern)bellOnGuest.Pattern).IsStuck(bellOnGuest.PatternTime), "And the Guest.");

            yield return HostGuestRig.WaitUntil(() => !bell.IsWeakPointOpen, "the hold to end");
            Assert.AreEqual(2f, Time.time - heldAt, 0.2f);
            yield return new WaitForSeconds(settings.hostGraceSeconds + 0.05f);
            Assert.IsFalse(body.TakeHit(1, friend));
        }

        [UnityTest]
        public IEnumerator LettingGoEndsTheHoldEarly()
        {
            settings.weakPointOpensByItselfForTwo = false;
            yield return EnterArena(badConnection: true);
            yield return StartFight();
            yield return BreakClapper();
            yield return Attack(BellMove.Slam, host);
            var slam = (SlamPattern)bell.Pattern;
            yield return HostGuestRig.WaitUntil(() => bell.PatternTime >= slam.Lands + 0.2f, "the bell to be stuck");
            bell.HoldWeakPointOpen(5f, host);
            yield return HostGuestRig.WaitUntil(() => bellOnGuest.IsWeakPointOpen, "the Guest to see it open");

            bell.LetGoOfWeakPoint();

            Assert.IsFalse(bell.IsWeakPointOpen);
            yield return HostGuestRig.WaitUntil(() => !bellOnGuest.IsWeakPointOpen, "the Guest to see it shut");
            yield return HostGuestRig.WaitUntil(
                () => bell.Pattern == null && bellOnGuest.Pattern == null, "the bell to get up as usual", 4f);
        }

        [UnityTest]
        public IEnumerator TheArmourAfterTheClapperCanBeSwitchedOff()
        {
            settings.shellArmouredAfterClapper = false;
            yield return EnterArena();
            yield return StartFight();
            yield return BreakClapper();

            Assert.IsTrue(bell.GetComponent<Damageable>().CanBeHurt);
        }

        private IEnumerator BreakClapper()
        {
            bell.Clapper.TakeHit(bell.Clapper.Health, null);
            yield return HostGuestRig.WaitUntil(
                () => bell.Phase == BellPhase.Breaking, "the pause to begin");
            yield return HostGuestRig.WaitUntil(
                () => bell.Phase == BellPhase.Fighting && bellOnGuest.Phase == BellPhase.Fighting
                    && bellOnGuest.IsClapperBroken, "the fight to go on");
        }
    }
}
