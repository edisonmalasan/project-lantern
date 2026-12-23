using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>What every PC is told when everyone has fallen: how close it was, and one thing the team did.</summary>
    public sealed class BellLossTests : BellTestBase
    {
        private readonly List<FightLoss> onHost = new(), onGuest = new();

        [UnityTest]
        public IEnumerator BothAreToldHowCloseItWasAndWhoFreedWhomAndTheNextAttemptStartsAtNothing()
        {
            settings.snareWarningSeconds = 0.1f;
            yield return Fight();
            // Freeing a friend comes before these.
            Tally.AddLight(3);
            Tally.AddRevive();
            yield return Free(guestOnHost, by: host);
            yield return Free(host, by: guestOnHost);
            yield return Free(guestOnHost, by: host);
            bell.GetComponent<Damageable>().TakeHit(71, null);

            yield return EveryoneFalls(losses: 1);

            foreach ((FightLoss loss, LanternVitals helper, LanternVitals helped) in new[]
                     { (onHost[0], host, guestOnHost), (onGuest[0], hostOnGuest, guest) })
            {
                Assert.AreEqual(9, loss.HitsLeft);
                Assert.AreEqual(9f / 80f, loss.HealthShareLeft, 0.001f);
                Assert.AreEqual(TeamDeed.SnareFreed, loss.Deed);
                Assert.AreEqual(2, loss.Count, "The one who did it most often.");
                Assert.AreSame(helper.NetworkObject, loss.Helper);
                Assert.AreSame(helped.NetworkObject, loss.Helped);
            }

            yield return HostGuestRig.WaitUntil(
                () => bell.Health == 80 && host.Health == 5 && guestOnHost.Health == 5
                    && !FightDirector.For(rig.Host).IsRestarting, "the fight to start again", 5f);
            yield return new WaitForSeconds(0.5f);
            yield return EveryoneFalls(losses: 2);

            foreach (FightLoss loss in new[] { onHost[1], onGuest[1] })
            {
                Assert.AreEqual(80, loss.HitsLeft);
                Assert.AreEqual(1f, loss.HealthShareLeft);
                Assert.AreEqual(TeamDeed.None, loss.Deed);
                Assert.AreEqual(0, loss.Count);
                Assert.IsNull(loss.Helper);
            }
        }

        [UnityTest]
        public IEnumerator WithNobodyFreedARevivalIsToldBeforeLight()
        {
            yield return Fight();
            Tally.AddLight(3);
            Assert.IsTrue(guestOnHost.Hurt(99));
            yield return HostGuestRig.WaitUntil(() => guest.GetComponent<LanternGhost>().IsGhost, "the Ghost");
            Place(host, (Vector2)guest.transform.position + Vector2.left);
            yield return HostGuestRig.WaitUntil(() => !guestOnHost.IsFallen, "the revival", 6f);
            Assert.IsEmpty(onHost, "Nothing is lost while a friend stands.");
            // Safe from harm for a while after getting up.
            yield return new WaitForSeconds(FallSettings.Current.safeSecondsAfterRevive + 0.1f);

            yield return EveryoneFalls(losses: 1);

            foreach (FightLoss loss in new[] { onHost[0], onGuest[0] })
                Assert.AreEqual((TeamDeed.Revived, 1), (loss.Deed, loss.Count));
        }

        [UnityTest]
        public IEnumerator BeatingTheBossWithTheLastBreathIsNoLoss()
        {
            yield return Fight();
            bell.GetComponent<Damageable>().TakeHit(999, null);
            Assert.IsTrue(host.Hurt(99));
            Assert.IsTrue(guestOnHost.Hurt(99));

            yield return new WaitForSeconds(1.5f);

            Assert.IsEmpty(onHost);
            Assert.IsEmpty(onGuest);
        }

        [UnityTest]
        public IEnumerator ALonePlayerIsToldOutOfTheHealthOfAFightForOne()
        {
            yield return Fight();
            yield return GuestLeaves();
            bell.StartFight();
            yield return HostGuestRig.WaitUntil(
                () => bell.Phase == BellPhase.Fighting && bell.Health == 60, "a fight for one");
            bell.GetComponent<Damageable>().TakeHit(10, null);

            Assert.IsTrue(host.Hurt(99));

            yield return OnlyTheHostIsTold(hitsLeft: 50, share: 50f / 60f, TeamDeed.None, count: 0);
        }

        [UnityTest]
        public IEnumerator FallingDuringTheClappersPauseIsALossLikeAnyOther()
        {
            settings.clapperBreakSeconds = 5f;
            yield return Fight();
            bell.GetComponent<Damageable>().TakeHit(30, null);
            bell.Clapper.TakeHit(99, null);
            yield return HostGuestRig.WaitUntil(
                () => bell.Phase == BellPhase.Breaking && bellOnGuest.Phase == BellPhase.Breaking, "the pause");

            yield return EveryoneFalls(losses: 1);

            foreach (FightLoss loss in new[] { onHost[0], onGuest[0] })
            {
                Assert.AreEqual(50, loss.HitsLeft);
                Assert.AreEqual(50f / 80f, loss.HealthShareLeft, 0.001f);
                Assert.AreEqual(TeamDeed.None, loss.Deed);
            }
            yield return HostGuestRig.WaitUntil(
                () => bell.Phase == BellPhase.Fighting && bell.Health == 80 && !bell.IsClapperBroken
                    && host.Health == 5 && guestOnHost.Health == 5, "a fresh fight", 5f);
        }

        [UnityTest]
        public IEnumerator WhenTheLastOneStandingLeavesItIsALossThatDoesNotNameThem()
        {
            settings.snareWarningSeconds = 0.1f;
            yield return Fight();
            yield return Free(host, by: guestOnHost);
            Tally.AddRevive();
            bell.GetComponent<Damageable>().TakeHit(30, null);
            Assert.IsTrue(host.Hurt(99));
            yield return HostGuestRig.WaitUntil(() => host.GetComponent<LanternGhost>().IsGhost, "the Host's Ghost");
            Assert.IsEmpty(onHost, "Nothing is lost while the Guest stands.");

            yield return GuestLeaves();

            // Still out of the health the fight began with. The next one is for one player.
            yield return OnlyTheHostIsTold(hitsLeft: 50, share: 50f / 80f, TeamDeed.Revived, count: 1);
            yield return HostGuestRig.WaitUntil(
                () => bell.Phase == BellPhase.Fighting && bell.Health == 60 && host.Health == 5, "a fresh fight for one", 5f);
        }

        private IEnumerator OnlyTheHostIsTold(int hitsLeft, float share, TeamDeed deed, int count)
        {
            yield return HostGuestRig.WaitUntil(() => onHost.Count > 0, "the Host to be told");
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(1, onHost.Count, "Told once.");
            Assert.IsEmpty(onGuest, "Somebody who has left is told nothing.");
            Assert.AreEqual(hitsLeft, onHost[0].HitsLeft);
            Assert.AreEqual(share, onHost[0].HealthShareLeft, 0.001f);
            Assert.AreEqual((deed, count), (onHost[0].Deed, onHost[0].Count));
            Assert.IsNull(onHost[0].Helper);
            Assert.IsNull(onHost[0].Helped);
        }

        private TeamTally Tally => FightDirector.For(rig.Host).Tally;

        private IEnumerator Fight()
        {
            settings.restSeconds = 100f;
            onHost.Clear();
            onGuest.Clear();
            yield return EnterArena(badConnection: true);
            bell.Lost += onHost.Add;
            bellOnGuest.Lost += onGuest.Add;
            yield return StartFight();
        }

        /// <summary>The Snare catches one and the other cuts it. Pass the Host's copies.</summary>
        private IEnumerator Free(LanternVitals caught, LanternVitals by)
        {
            Assert.Greater(bell.ForceAttack(BellMove.Snare, caught), 0);
            yield return HostGuestRig.WaitUntil(() => bell.Snared != null, "the Snare to catch");
            Assert.IsTrue(bell.Snare.TakeHit(settings.snareHits, by.GetComponent<LanternBlade>()));
            yield return HostGuestRig.WaitUntil(
                () => bell.Snared == null && bellOnGuest.Snared == null, "the Snare to end");
        }

        /// <summary>Waits until both PCs have been told, and a little longer for a message too many.</summary>
        private IEnumerator EveryoneFalls(int losses)
        {
            Assert.IsTrue(host.Hurt(99));
            Assert.IsTrue(guestOnHost.Hurt(99));
            yield return HostGuestRig.WaitUntil(
                () => onHost.Count >= losses && onGuest.Count >= losses, "both to be told");
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(losses, onHost.Count, "Told once.");
            Assert.AreEqual(losses, onGuest.Count, "Told once.");
        }
    }
}
