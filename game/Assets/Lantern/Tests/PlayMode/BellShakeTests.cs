using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>The camera shakes for the three heaviest moments of the fight, and only for them.</summary>
    public sealed class BellShakeTests : BellTestBase
    {
        private FollowCamera follow;
        private float most;
        private bool wasOn;

        [SetUp]
        public void TurnShakeOn()
        {
            wasOn = GameOptions.CameraShake;
            GameOptions.CameraShake = true;
        }

        [TearDown]
        public void PutItBack()
        {
            GameOptions.CameraShake = wasOn;
            if (follow != null)
                Object.Destroy(follow.gameObject);
        }

        [UnityTest]
        public IEnumerator OnlyASlamLandingTheClapperBreakingAndTheFinalBlowShake([Values] bool onHost)
        {
            settings.slamDamage = settings.sweepDamage = settings.tollDamage = 0;
            settings.restSeconds = 100f;
            yield return EnterArena(badConnection: true);
            var view = new GameObject("View", typeof(Camera)).GetComponent<Camera>();
            view.orthographic = true;
            follow = view.gameObject.AddComponent<FollowCamera>();
            follow.Network = onHost ? rig.Host : rig.Guest;
            BellBoss seen = onHost ? bell : bellOnGuest;
            yield return StartFight();
            yield return Watch(0.3f);
            Assert.AreEqual(0f, most, "the start of the fight");

            foreach (BellMove move in new[] { BellMove.Sweep, BellMove.Toll })
            {
                yield return Attack(move, guestOnHost);
                yield return PlayOut((_, _) => most = Mathf.Max(most, follow.ShakeNow));
                Assert.AreEqual(0f, most, $"{move}");
            }

            yield return Attack(BellMove.Slam, guestOnHost);
            while (seen.Pattern is SlamPattern falling && seen.PatternTime < falling.Lands - 0.05f)
            {
                Assert.AreEqual(0f, follow.ShakeNow, "before it lands");
                yield return null;
            }
            yield return Watch(0.3f);
            Assert.Greater(most, 0.1f, "the landing");
            yield return PlayOut();
            Assert.AreEqual(0f, follow.ShakeNow, "over");

            bell.Clapper.TakeHit(99, null);
            yield return Watch(0.8f);
            Assert.Greater(most, 0.1f, "the Clapper breaking");
            yield return HostGuestRig.WaitUntil(
                () => bell.Phase == BellPhase.Fighting && seen.Phase == BellPhase.Fighting, "the fight to go on");
            yield return Watch(0.3f);
            Assert.AreEqual(0f, most, "the fight going on");

            bell.GetComponent<Damageable>().TakeHit(999, null);
            yield return Watch(0.8f);
            Assert.Greater(most, 0.1f, "the final blow");
        }

        [UnityTest]
        public IEnumerator SomebodyWhoJoinsAfterASlamHasLandedSeesNoLateShake()
        {
            settings.slamDamage = 0;
            settings.restSeconds = 100f;
            settings.slamStuckSeconds = 30f;
            yield return EnterArena();
            yield return GuestLeaves();
            var view = new GameObject("View", typeof(Camera)).GetComponent<Camera>();
            view.orthographic = true;
            follow = view.gameObject.AddComponent<FollowCamera>();
            follow.Network = rig.Guest;
            bell.StartFight();
            yield return HostGuestRig.WaitUntil(() => bell.Phase == BellPhase.Fighting, "the fight to start");
            Assert.Greater(bell.ForceAttack(BellMove.Slam, host), 0);
            float lands = ((SlamPattern)bell.Pattern).Lands;
            yield return HostGuestRig.WaitUntil(() => bell.PatternTime >= lands + 0.6f, "the landing to be over");

            rig.Guest.ClientManager.StartConnection("127.0.0.1", rig.Guest.TransportManager.Transport.GetPort());
            most = 0f;
            yield return HostGuestRig.WaitUntil(
                () =>
                {
                    most = Mathf.Max(most, follow.ShakeNow);
                    return follow.Target != null
                        && rig.Guest.ClientManager.Objects.Spawned.TryGetValue(bell.ObjectId, out var seen)
                        && seen.GetComponent<BellBoss>().Pattern is SlamPattern;
                },
                "the newcomer to see the Bell in the floor");
            Assert.AreEqual(0f, most, "while coming in");
            yield return Watch(1f);
            Assert.AreEqual(0f, most, "for a landing long past");

            // Their camera does shake for what happens now.
            bell.Clapper.TakeHit(99, null);
            yield return Watch(0.8f);
            Assert.Greater(most, 0.1f, "the Clapper breaking");
        }

        /// <summary>Looks at every frame for this long and keeps the strongest shake in most.</summary>
        private IEnumerator Watch(float seconds)
        {
            most = 0f;
            float until = Time.time + seconds;
            while (Time.time < until)
            {
                yield return null;
                most = Mathf.Max(most, follow.ShakeNow);
            }
        }
    }
}
