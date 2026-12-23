using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Lantern.Tests
{
    /// <summary>What is drawn over the fight: the displays of health and Light, and the boss bar.</summary>
    public sealed class HudTests : BellTestBase
    {
        [TearDown]
        public void Unpause() => Pause(false);

        [UnityTest]
        public IEnumerator YourOwnDisplayIsFirstAndLargestAndNamesAndColoursAreTheSameOnBothScreens()
        {
            yield return Connect();
            Hud(host).Refresh();
            Hud(guest).Refresh();
            PlayerDisplay[] onHost = Hud(host).Displays.ToArray(), onGuest = Hud(guest).Displays.ToArray();

            CollectionAssert.AreEqual(new[] { "Wick (you)", "Reed" }, onHost.Select(display => display.Name));
            CollectionAssert.AreEqual(new[] { "Reed (you)", "Wick" }, onGuest.Select(display => display.Name));
            foreach (PlayerDisplay[] screen in new[] { onHost, onGuest })
                Assert.Greater(screen[0].Size, screen[1].Size, "Your own is the largest.");
            Assert.AreEqual(onHost[0].Colour, onGuest[1].Colour, "Wick is one colour everywhere.");
            Assert.AreEqual(onHost[1].Colour, onGuest[0].Colour, "Reed is one colour everywhere.");
            Assert.AreNotEqual(onHost[0].Colour, onHost[1].Colour);
        }

        [UnityTest]
        public IEnumerator AFallenPlayersLampIsDarkOnBothScreens()
        {
            yield return Connect();
            Assert.IsTrue(guestOnHost.Hurt(99));
            yield return HostGuestRig.WaitUntil(() => guest.IsFallen, "the Guest to fall");
            Hud(host).Refresh();
            Hud(guest).Refresh();

            CollectionAssert.AreEqual(new[] { false, true }, Hud(host).Displays.Select(display => display.IsDark));
            CollectionAssert.AreEqual(new[] { true, false }, Hud(guest).Displays.Select(display => display.IsDark));
        }

        [UnityTest]
        public IEnumerator TheBossBarLastsAsLongAsTheFight()
        {
            yield return EnterArena();
            BossBar bar = Hud(guest).BossBar;
            Hud(guest).Refresh();
            Assert.Less(bar.Share, 0f, "No bar before the fight.");
            Assert.AreEqual(UiText.HitTheClapper, bar.Hint);

            yield return StartFight();
            Hud(guest).Refresh();
            Assert.AreEqual(1f, bar.Share);
            Assert.AreEqual("", bar.Hint);

            bell.GetComponent<Damageable>().TakeHit(20, null);
            yield return HostGuestRig.WaitUntil(() => bellOnGuest.Health == 60, "the Guest to see the hit");
            Hud(guest).Refresh();
            Assert.AreEqual(0.75f, bar.Share, 0.001f);

            bell.GetComponent<Damageable>().TakeHit(999, null);
            yield return HostGuestRig.WaitUntil(() => bellOnGuest.Phase == BellPhase.Defeated, "the win");
            Hud(guest).Refresh();
            Assert.Less(bar.Share, 0f, "No bar after the fight.");
            Assert.AreEqual(UiText.BellSilenced, bar.Hint);
        }

        [UnityTest]
        public IEnumerator NothingIsDrawnWhilePausedOrAfterLeaving()
        {
            yield return Connect();
            CombatHud hud = Hud(guest);
            hud.Refresh();
            Assert.IsTrue(hud.IsDrawn);

            Pause(true);
            hud.Refresh();
            Assert.IsFalse(hud.IsDrawn);
            Pause(false);
            hud.Refresh();
            Assert.IsTrue(hud.IsDrawn);

            rig.Guest.ClientManager.StopConnection();
            yield return HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(rig.Host).Length == 1, "the Guest to be gone");
            yield return null;
            Assert.IsTrue(hud == null || !hud.IsDrawn, "It goes with the player.");
            Hud(host).Refresh();
            Assert.AreEqual(1, Hud(host).Displays.Count(), "The friend's display goes too.");
        }

        [UnityTest]
        public IEnumerator AFrameInWhichNothingChangesMakesNoGarbage()
        {
            yield return EnterArena();
            yield return StartFight();
            CombatHud hud = Hud(guest);
            // Searches for the players now, and so not again in this frame.
            hud.SearchAgain();
            hud.Refresh();

            Assert.That(() => hud.Refresh(), Is.Not.AllocatingGCMemory());
        }

        private static CombatHud Hud(LanternVitals own) => own.GetComponent<CombatHud>();

        /// <summary>As if the pause menu were open. MenuTests opens the real one.</summary>
        private static void Pause(bool covering) => typeof(PauseMenu)
            .GetProperty(nameof(PauseMenu.IsCovering), BindingFlags.Static | BindingFlags.Public)
            .GetSetMethod(true).Invoke(null, new object[] { covering });
    }
}
