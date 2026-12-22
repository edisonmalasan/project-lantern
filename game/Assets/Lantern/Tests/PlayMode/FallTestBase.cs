using System.Collections;
using System.Linq;
using FishNet.Managing;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Lantern.Tests
{
    /// <summary>
    /// The connected Host and Guest of CombatTestBase, with shorter waits for falling, and what the tests of
    /// Ghosts and restarts share. The Guest's and the Host's spirit are each seen from both sides.
    /// </summary>
    public abstract class FallTestBase : CombatTestBase
    {
        private FallSettings real;

        /// <summary>A copy the test may change freely. The file is left alone.</summary>
        protected FallSettings settings;

        [SetUp]
        public void ShortenTheWaits()
        {
            real = FallSettings.Current;
            settings = Object.Instantiate(real);
            settings.reviveSeconds = 0.8f;
            settings.tetheredReviveSeconds = 0.5f;
            settings.shoveCooldownSeconds = 1.2f;
            settings.fadeOutSeconds = 0.5f;
            settings.fadeInSeconds = 0.2f;
            FallSettings.Current = settings;
        }

        [TearDown]
        public void PutTheRealNumbersBack()
        {
            FallSettings.Current = real;
            Object.Destroy(settings);
        }

        /// <summary>Use the numbers the game ships with.</summary>
        protected void UseTheRealNumbers() => FallSettings.Current = real;

        /// <summary>The Host's rules.</summary>
        protected FightDirector Fight => FightDirector.For(rig.Host);

        protected static LanternGhost Ghost(LanternVitals spirit) => spirit.GetComponent<LanternGhost>();

        protected static GhostView View(LanternVitals spirit) => spirit.GetComponent<GhostView>();

        /// <summary>The Host takes all of a player's health. Pass the Host's copy.</summary>
        protected static void Fell(LanternVitals onHost) => Assert.IsTrue(onHost.Hurt(99), "It should fall.");

        /// <summary>Fells the Guest and waits until both screens show the Ghost.</summary>
        protected IEnumerator GuestBecomesAGhost()
        {
            Fell(guestOnHost);
            yield return BothScreensShowAGhost(guest, guestOnHost);
        }

        /// <summary>Fells the Host and waits until both screens show the Ghost.</summary>
        protected IEnumerator HostBecomesAGhost()
        {
            Fell(host);
            yield return BothScreensShowAGhost(hostOnGuest, host);
        }

        protected IEnumerator BothScreensShowAGhost(LanternVitals onGuest, LanternVitals onHost)
        {
            yield return HostGuestRig.WaitUntil(
                () => Ghost(onGuest).IsGhost && Ghost(onHost).IsGhost
                    && View(onGuest).ShowsGhost && View(onHost).ShowsGhost,
                "both screens to show the Ghost");
        }

        /// <summary>Waits until both players are up again with full health, on every screen, and nothing is black.</summary>
        protected IEnumerator EveryoneIsBack()
        {
            yield return HostGuestRig.WaitUntil(
                () => !Fight.IsRestarting && Everyone.All(spirit => spirit.Health == CombatSettings.Current.maxHealth
                    && !Ghost(spirit).IsGhost && View(spirit).Black <= 0f),
                "everyone to be back");
        }

        /// <summary>Both spirits as both sides see them.</summary>
        protected LanternVitals[] Everyone => new[] { guest, guestOnHost, host, hostOnGuest };

        /// <summary>The spirit is where the Host says it starts again.</summary>
        protected static bool AtStart(LanternVitals spirit, LanternVitals onHost) =>
            Mathf.Abs(spirit.transform.position.x - Ghost(onHost).StartPlace.x) < 0.2f;

        protected static TrainingDummy Dummy(NetworkManager side) =>
            System.Array.Find(Object.FindObjectsByType<TrainingDummy>(), found => found.NetworkManager == side);

        protected static ushort Port(NetworkManager network) => network.TransportManager.Transport.GetPort();
    }
}
