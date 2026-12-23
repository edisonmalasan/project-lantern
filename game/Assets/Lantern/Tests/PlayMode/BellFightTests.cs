using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    public sealed class BellFightTests : BellTestBase
    {
        [UnityTest]
        public IEnumerator TwoPlayersFaceMoreHealthThanOne()
        {
            yield return EnterArena();
            yield return StartFight();
            Assert.AreEqual(80, bellOnGuest.Health);
            Assert.AreEqual(20, bellOnGuest.Clapper.Health);

            yield return GuestLeaves();
            bell.StartFight();

            Assert.AreEqual(60, bell.Health);
            Assert.AreEqual(15, bell.Clapper.Health);
        }

        [UnityTest]
        public IEnumerator BothSidesAgreeFromTheFirstHitToDefeatOnASlowConnection()
        {
            settings.pairClapperHealth = 3;
            settings.pairHealth = 8;
            settings.slamDamage = 0;
            settings.slamStuckSeconds = 20f;
            settings.weakPointOpensSeconds = 20f;
            settings.weakPointOpensByItselfForTwo = true;
            yield return EnterArena(badConnection: true);
            int defeatsOnHost = 0, defeatsOnGuest = 0;
            bell.Defeated += () => defeatsOnHost++;
            bellOnGuest.Defeated += () => defeatsOnGuest++;
            yield return StartFight();

            // Real swings by the Guest at a bell stuck beside them.
            yield return Attack(BellMove.Slam, guestOnHost);
            // Also a Slam without damage throws them into the air, and a swing from there passes over the Clapper.
            var slam = (SlamPattern)bellOnGuest.Pattern;
            yield return HostGuestRig.WaitUntil(
                () => bellOnGuest.PatternTime >= slam.Lands + 0.15f && slam.IsStuck(bellOnGuest.PatternTime)
                    && Movement(guest).IsGrounded,
                "the Bell to be stuck and the Guest to be back on the floor");
            // Near enough to reach the Clapper, and long enough for the Host to see them there.
            yield return HoldAt(guest, new Vector2(slam.Order.ToX + 1.6f, 0f), 0.5f);
            yield return SwingUntil(() => bellOnGuest.IsClapperBroken, "the Clapper to break");
            yield return HostGuestRig.WaitUntil(
                () => bell.Phase == BellPhase.Fighting && bellOnGuest.Phase == BellPhase.Fighting, "the pause to end");
            yield return new WaitForSeconds(0.5f);
            Agree();
            Assert.AreEqual(0, bellOnGuest.Clapper.Health);
            Assert.AreEqual(8, bellOnGuest.Health, "The swings that broke the Clapper did not hurt the Bell.");

            yield return Attack(BellMove.Slam, guestOnHost);
            yield return HostGuestRig.WaitUntil(() => bellOnGuest.IsWeakPointOpen, "the weak point to open");
            Agree();
            yield return SwingUntil(() => bellOnGuest.Phase == BellPhase.Defeated, "the boss to be beaten");
            yield return new WaitForSeconds(0.5f);

            Agree();
            Assert.AreEqual(0, bellOnGuest.Health);
            Assert.AreEqual(1, defeatsOnHost);
            Assert.AreEqual(1, defeatsOnGuest);
            Assert.IsNull(bell.Pattern);
            Assert.IsNull(bellOnGuest.Pattern);
            yield return new WaitForSeconds(1.5f);
            Assert.IsNull(bell.Pattern, "A beaten boss attacks no more.");
        }

        [UnityTest]
        public IEnumerator ResettingInTheMiddleOfAnyAttackLeavesNothingBehind()
        {
            yield return EnterArena(badConnection: true);
            int endedOnHost = 0, endedOnGuest = 0;
            bell.AttackEnded += _ => endedOnHost++;
            bellOnGuest.AttackEnded += _ => endedOnGuest++;
            var home = bell.BellCentre;

            foreach (BellMove move in new[] { BellMove.Slam, BellMove.Sweep, BellMove.Toll })
            {
                yield return StartFight();
                bell.GetComponent<Damageable>().TakeHit(5, null);
                bell.Clapper.TakeHit(5, null);
                endedOnHost = endedOnGuest = 0;
                yield return Attack(move, guestOnHost);
                int number = bell.Pattern.Order.Number;
                // Just before the first thing that hurts.
                yield return HostGuestRig.WaitUntil(
                    () => bellOnGuest.PatternTime > bellOnGuest.Pattern.Warning - 0.1f, "the end of the warning");

                bell.ResetFight();
                yield return HostGuestRig.WaitUntil(
                    () => bellOnGuest.Phase == BellPhase.Waiting && bellOnGuest.Pattern == null
                        && bellOnGuest.Health == 80, $"{move}: the Guest to see the reset");
                yield return new WaitForSeconds(2f);

                Assert.AreEqual(1, endedOnHost, $"{move}: cleaned up once on the Host.");
                Assert.AreEqual(1, endedOnGuest, $"{move}: cleaned up once on the Guest.");
                foreach (BellBoss side in new[] { bell, bellOnGuest })
                {
                    Assert.IsNull(side.Pattern);
                    Assert.AreEqual(BellPhase.Waiting, side.Phase);
                    Assert.AreEqual(80, side.Health);
                    Assert.AreEqual(20, side.Clapper.Health);
                    Assert.IsFalse(side.IsClapperBroken);
                    Assert.IsFalse(side.IsWeakPointOpen);
                    Assert.AreEqual(0, side.GetComponent<BellLook>().AttackShapes);
                    Assert.AreEqual(0f, Vector2.Distance(home, side.BellCentre), 0.01f, $"{move}: back home.");
                }
                // A report of the attack that was thrown away counts for nothing.
                guest.ReportBeingHit(bellOnGuest, number);
                yield return new WaitForSeconds(0.4f);
                Assert.AreEqual(5, guestOnHost.Health);
                Assert.AreEqual(5, host.Health);
            }
        }

        [UnityTest]
        public IEnumerator ResettingAfterTheClapperBrokeOrTheBossWasBeatenBringsItAllBack()
        {
            settings.pairHealth = 4;
            yield return EnterArena(badConnection: true);
            yield return StartFight();
            bell.Clapper.TakeHit(99, null);
            yield return HostGuestRig.WaitUntil(() => bellOnGuest.Phase == BellPhase.Breaking, "the pause");
            bell.ResetFight();
            yield return new WaitForSeconds(1.5f);
            Assert.AreEqual(BellPhase.Waiting, bell.Phase, "The pause does not come back to life.");
            Assert.IsFalse(bellOnGuest.IsClapperBroken);

            // The Clapper and the boss breaking at the same moment.
            yield return StartFight();
            bell.GetComponent<Damageable>().TakeHit(99, null);
            bell.Clapper.TakeHit(99, null);
            yield return HostGuestRig.WaitUntil(() => bellOnGuest.Phase == BellPhase.Defeated, "defeat");
            yield return new WaitForSeconds(1.5f);
            Assert.AreEqual(BellPhase.Defeated, bell.Phase, "Beaten stays beaten.");

            yield return StartFight();
            yield return HostGuestRig.WaitUntil(
                () => bellOnGuest.Health == 4 && !bellOnGuest.IsClapperBroken, "a fresh boss");
            yield return Attack(BellMove.Slam, guestOnHost);
        }

        [UnityTest]
        public IEnumerator AGuestCanLeaveInTheMiddleOfTheFight()
        {
            HurryUp();
            yield return EnterArena(badConnection: true);
            yield return StartFight();
            bell.GetComponent<Damageable>().TakeHit(7, null);
            int ended = 0;
            bell.AttackEnded += _ => ended++;

            yield return GuestLeaves();
            ended = 0;
            yield return HostGuestRig.WaitUntil(() => ended >= 4, "the fight to go on", 20f);

            Assert.AreEqual(BellPhase.Fighting, bell.Phase);
            Assert.AreEqual(73, bell.Health, "It keeps its health.");
            Assert.AreEqual(20, bell.Clapper.Health);
        }

        [UnityTest]
        public IEnumerator AGuestCanJoinInTheMiddleOfTheFight()
        {
            settings.tollWarningSeconds = 3f;
            yield return EnterArena();
            yield return GuestLeaves();
            bell.StartFight();
            yield return HostGuestRig.WaitUntil(() => bell.Phase == BellPhase.Fighting, "the fight to start");
            bell.GetComponent<Damageable>().TakeHit(7, null);
            bell.ForceAttack(BellMove.Toll, host, new[] { 90f, 90f, 90f });

            rig.Guest.ClientManager.StartConnection("127.0.0.1",
                rig.Guest.TransportManager.Transport.GetPort());
            yield return HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(rig.Guest).Length == 2
                    && rig.Guest.ClientManager.Objects.Spawned.ContainsKey(bell.ObjectId), "the Guest to join again");
            BellBoss copy = On(rig.Guest, bell);
            yield return HostGuestRig.WaitUntil(
                () => copy.Health == 53 && copy.Phase == BellPhase.Fighting && copy.Clapper.Health == 15,
                "the newcomer to see the fight as it is");
            yield return HostGuestRig.WaitUntil(() => copy.Pattern is TollPattern, "them to see the Toll already under way");

            yield return HostGuestRig.WaitUntil(() => bell.Pattern == null, "the Toll to end");
            var newcomer = System.Array.Find(HostGuestRig.SpiritsSeenBy(rig.Guest), spirit => spirit.IsOwner)
                .GetComponent<LanternVitals>();
            yield return HostGuestRig.WaitUntil(() => newcomer.Health == 5, "the newcomer's health");
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(5, newcomer.Health, "An attack they got no warning of cannot hurt them.");
            bell.ForceAttack(BellMove.Sweep, On(rig.Host, newcomer));
            yield return HostGuestRig.WaitUntil(() => newcomer.Health == 4, "them to be part of the fight");
            Assert.AreEqual(53, copy.Health);
        }

        [UnityTest]
        public IEnumerator AGuestWhoJoinsDuringASlamSeesTheBellStuckAndCanHitIt()
        {
            settings.slamStuckSeconds = 1.2f;
            settings.restSeconds = 100f;
            yield return EnterArena();
            yield return GuestLeaves();
            bell.StartFight();
            yield return HostGuestRig.WaitUntil(() => bell.Phase == BellPhase.Fighting, "the fight to start");
            bell.Clapper.TakeHit(99, null);
            yield return HostGuestRig.WaitUntil(() => bell.Phase == BellPhase.Breaking, "the Clapper's pause");
            yield return HostGuestRig.WaitUntil(() => bell.Phase == BellPhase.Fighting, "the second phase");
            Assert.Greater(bell.ForceAttack(BellMove.Slam, host), 0);
            var slam = (SlamPattern)bell.Pattern;
            yield return HostGuestRig.WaitUntil(() => bell.PatternTime >= slam.Lands + 0.3f, "the bell to be stuck");
            // Held for longer than a Slam stays down by itself.
            Assert.IsTrue(bell.HoldWeakPointOpen(8f, host));

            rig.Guest.ClientManager.StartConnection("127.0.0.1",
                rig.Guest.TransportManager.Transport.GetPort());
            yield return HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(rig.Guest).Length == 2
                    && rig.Guest.ClientManager.Objects.Spawned.ContainsKey(bell.ObjectId), "the Guest to join again");
            BellBoss copy = On(rig.Guest, bell);
            var newcomer = System.Array.Find(HostGuestRig.SpiritsSeenBy(rig.Guest), spirit => spirit.IsOwner)
                .GetComponent<LanternVitals>();
            var input = new ScriptedInput();
            Movement(newcomer).InputSource = input;
            // Beside the bell, on its right.
            Place(newcomer, new Vector2(bell.BellCentre.x + 2.2f, 0f));
            yield return new WaitForSeconds(2f);

            Assert.IsTrue(copy.Pattern is SlamPattern seen && seen.IsStuck(copy.PatternTime), "Stuck on both screens.");
            Assert.IsTrue(copy.IsWeakPointOpen);
            Assert.AreEqual(bell.BellCentre.y, copy.BellCentre.y, 0.1f, "The bell is drawn where it is.");
            int health = bell.Health;
            SwingTowards(input, -1f);
            yield return HostGuestRig.WaitUntil(() => bell.Health < health, "their hit to count", 3f);
        }

        [UnityTest]
        public IEnumerator ADashPressedOnTheVeryStepASweepArrivesGetsThrough()
        {
            settings.restSeconds = 100f;
            yield return EnterArena();
            yield return StartFight();
            Place(guest, new Vector2(3f, 0f));
            yield return new WaitForSeconds(0.3f);
            yield return Attack(BellMove.Sweep, guestOnHost);
            bool pressed = false;
            bellOnGuest.gameObject.AddComponent<BeforeTheBoss>().Step = () =>
            {
                if (pressed || bellOnGuest.Pattern == null || bellOnGuest.PatternTime < 0f)
                    return;

                Bounds body = guest.Body;
                body.center -= bellOnGuest.transform.position;
                if (!bellOnGuest.Pattern.Touches(bellOnGuest.PatternTime, body, false))
                    return;

                pressed = true;
                DashTowards(guestInput, -bellOnGuest.BellCentre.x);
            };
            yield return PlayOut();

            Assert.IsTrue(pressed, "The Sweep reached them.");
            Assert.AreEqual(5, guestOnHost.Health);
        }

        [UnityTest]
        public IEnumerator TheAttackStopsCountingAtTheBlowThatBeatsTheBoss() => BlowAsTheAttackLands(clapper: false);

        [UnityTest]
        public IEnumerator TheAttackStopsCountingAtTheBlowThatBreaksTheClapper() => BlowAsTheAttackLands(clapper: true);

        /// <summary>
        /// Lands the blow in the very physics step in which a Slam reaches the Host's player, before the Host
        /// has changed its state, and has the Guest report the same attack.
        /// </summary>
        private IEnumerator BlowAsTheAttackLands(bool clapper)
        {
            yield return EnterArena(badConnection: true);
            yield return StartFight();
            bool knockedBack = false;
            host.KnockedBack += _ => knockedBack = true;
            Damageable struck = clapper ? bell.Clapper : bell.GetComponent<BellHealth>();

            int number = bell.ForceAttack(BellMove.Slam, host);
            bell.gameObject.AddComponent<BeforeTheBoss>().Step = () =>
            {
                if (struck.Health == 0 || bell.Pattern == null || bell.PatternTime < 0f)
                    return;

                Bounds body = host.Body;
                body.center -= bell.transform.position;
                if (!bell.Pattern.Touches(bell.PatternTime, body, false))
                    return;

                struck.TakeHit(999, null);
                guest.ReportBeingHit(bellOnGuest, number);
            };
            yield return HostGuestRig.WaitUntil(() => struck.Health == 0, "the Slam to reach the Host");
            yield return new WaitForSeconds(0.6f);

            Assert.IsFalse(knockedBack, "The Host's player was knocked back.");
            Assert.AreEqual(5, host.Health);
            Assert.AreEqual(5, guestOnHost.Health);
        }

        [DefaultExecutionOrder(-100)]
        private sealed class BeforeTheBoss : MonoBehaviour
        {
            public System.Action Step;

            private void FixedUpdate() => Step?.Invoke();
        }

        private IEnumerator SwingUntil(System.Func<bool> done, string what)
        {
            float deadline = Time.time + 10f;
            while (!done())
            {
                Assert.Less(Time.time, deadline, $"Waited too long for {what}.");
                SwingTowards(guestInput, bellOnGuest.BellCentre.x - guest.transform.position.x);
                yield return new WaitForSeconds(0.4f);
            }
            guestInput.Move = 0f;
        }

        private void Agree()
        {
            Assert.AreEqual(bell.Health, bellOnGuest.Health, "Health");
            Assert.AreEqual(bell.Clapper.Health, bellOnGuest.Clapper.Health, "Clapper health");
            Assert.AreEqual(bell.IsClapperBroken, bellOnGuest.IsClapperBroken, "Clapper");
            Assert.AreEqual(bell.IsWeakPointOpen, bellOnGuest.IsWeakPointOpen, "Weak point");
            Assert.AreEqual(bell.Phase, bellOnGuest.Phase, "Phase");
        }
    }
}
