using System.Collections;
using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using UnityEngine.UI;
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
        public IEnumerator OnlyAPlayersPanelIsNearlySolidBehind()
        {
            yield return Connect();
            Hud(host).Refresh();

            // 224 of 255 is behind the two displays and nothing else: what else has a backing stays see-through.
            Image[] solid = Hud(host).Layer.GetComponentsInChildren<Image>(true)
                .Where(image => ((Color32)image.color).a == 224).ToArray();
            CollectionAssert.AreEquivalent(new[] { "Own display", "Friend's display" },
                solid.Select(image => image.transform.parent.name));
            Assert.IsTrue(solid.All(image => image.name == "Backing"));
        }

        [UnityTest]
        public IEnumerator ThePanelHasTheBadgeAndFlamesOfTallowAndGlimToo()
        {
            yield return Connect();
            Hud(host).Refresh();
            PlayerDisplay own = Hud(host).Displays.First();
            Transform panel = Hud(host).Layer.transform.Find("Own display");

            void Shows(string lamp, string flame)
            {
                Hud(host).Refresh();
                Sprite badge = HudPictures.Find(lamp), fire = HudPictures.Find(flame);
                Assert.IsNotNull(badge, lamp);
                Assert.IsNotNull(fire, flame);
                Assert.AreSame(badge, panel.Find("Lamp").GetComponent<Image>().sprite, lamp);
                Image[] flames = panel.GetComponentsInChildren<Image>(true).Where(image => image.name == "Flame").ToArray();
                Assert.AreEqual(CombatSettings.Current.maxHealth, flames.Length);
                Assert.IsTrue(flames.All(image => image.sprite == fire), flame);
            }

            var tallow = new Face(MaskShape.Tallow, FlameShape.Tallow, FlameColour.CandleWhite);
            var glim = new Face(MaskShape.Glim, FlameShape.Glim, FlameColour.Blue);
            own.Face = tallow;
            Shows("lamp-tallow", "flame-tallow");
            own.Face = glim;
            Shows("lamp-glim", "flame-glim");

            Assert.IsTrue(host.Hurt(99));
            yield return HostGuestRig.WaitUntil(() => host.IsFallen, "the Host's player to fall");
            Shows("lamp-out-glim", "flame-out-glim");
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

        // Written, not run.
        [UnityTest]
        public IEnumerator BeadsStandInGroupsThatEachPayForAHealAndStayInsideTheDisplay()
        {
            yield return Connect();
            Hud(host).Refresh();
            int cost = CombatSettings.Current.healCost;
            Assert.Greater(cost, 1, "Otherwise there are no groups to see.");

            foreach (string name in new[] { "Own display", "Friend's display" })
            {
                var display = (RectTransform)Hud(host).Layer.transform.Find(name);
                RectTransform[] beads = display.Cast<RectTransform>().Where(part => part.name == "Bead").ToArray();
                Assert.AreEqual(CombatSettings.Current.maxLight, beads.Length, name);

                float Left(int bead) => beads[bead].anchoredPosition.x - beads[bead].sizeDelta.x / 2f;
                float Right(int bead) => beads[bead].anchoredPosition.x + beads[bead].sizeDelta.x / 2f;
                float Step(int bead) => beads[bead].anchoredPosition.x - beads[bead - 1].anchoredPosition.x;

                for (int i = 1; i < beads.Length; i++)
                {
                    Assert.Greater(Left(i), Right(i - 1), $"{name}: bead {i} does not touch the one before.");
                    if (i % cost == 0)
                        Assert.Greater(Step(i), Step(1) + 1f, $"{name}: a new group begins at bead {i}.");
                    else
                        Assert.AreEqual(Step(1), Step(i), 0.01f, $"{name}: bead {i} belongs to the group before it.");
                }
                Assert.GreaterOrEqual(Left(0), 0f, name);
                Assert.LessOrEqual(Right(beads.Length - 1), display.sizeDelta.x, name);
            }
        }

        // Written, not run. It works out the places itself, so it needs no window of that size.
        [UnityTest]
        public IEnumerator TheBossBarAndTheDisplaysFitBesideEachOtherInAWindowOfAnyShape()
        {
            yield return Connect();
            Hud(host).Refresh();
            var scaler = Hud(host).Layer.GetComponent<CanvasScaler>();

            foreach (Vector2 window in new[]
                     {
                         new Vector2(1024f, 768f), new Vector2(1280f, 1024f), new Vector2(1280f, 800f),
                         new Vector2(1280f, 720f), new Vector2(2560f, 1080f)
                     })
            {
                float scale = ScaleOf(scaler, window);
                var screen = new Rect(Vector2.zero, window / scale);
                Rect bar = Area(scaler, "Boss bar", screen), hint = Area(scaler, "Hint", screen),
                    own = Area(scaler, "Own display", screen), friend = Area(scaler, "Friend's display", screen);

                foreach (Rect part in new[] { bar, hint, own, friend })
                    Assert.IsTrue(part.xMin >= 0f && part.yMin >= 0f && part.xMax <= screen.width
                        && part.yMax <= screen.height, $"{part} is on the screen at {window}.");
                Assert.IsFalse(own.Overlaps(friend), $"The displays at {window}.");
                foreach (Rect top in new[] { bar, hint })
                    Assert.IsFalse(top.Overlaps(own) || top.Overlaps(friend), $"{top} at {window}.");

                float barEnds = (screen.height - bar.yMin) * scale;
                Assert.GreaterOrEqual(LossLine.PlaceIn(window.x, window.y, lines: 2).yMin, barEnds,
                    $"The words after a loss are under the bar at {window}.");
            }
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

        /// <summary>How much the layer is enlarged in a window of this size, as CanvasScaler works it out.</summary>
        private static float ScaleOf(CanvasScaler scaler, Vector2 window)
        {
            Vector2 share = window / scaler.referenceResolution;
            return scaler.screenMatchMode switch
            {
                CanvasScaler.ScreenMatchMode.Expand => Mathf.Min(share.x, share.y),
                CanvasScaler.ScreenMatchMode.Shrink => Mathf.Max(share.x, share.y),
                _ => Mathf.Pow(2f, Mathf.Lerp(Mathf.Log(share.x, 2f), Mathf.Log(share.y, 2f), scaler.matchWidthOrHeight))
            };
        }

        /// <summary>Everything of this part of the layer, on a screen of that many units.</summary>
        private static Rect Area(CanvasScaler layer, string name, Rect screen)
        {
            Transform part = layer.transform.Find(name);
            Assert.IsNotNull(part, name);
            return Area((RectTransform)part, screen, 1f);
        }

        private static Rect Area(RectTransform part, Rect parent, float scale)
        {
            Assert.AreEqual(part.anchorMin, part.anchorMax, $"{part.name} does not stretch.");
            Vector2 at = parent.min + parent.size * part.anchorMin + part.anchoredPosition * scale;
            scale *= part.localScale.x;
            Vector2 size = part.sizeDelta * scale;
            var own = new Rect(at - size * part.pivot, size);
            Rect all = own;
            foreach (RectTransform child in part)
            {
                Rect inside = Area(child, own, scale);
                all = Rect.MinMaxRect(Mathf.Min(all.xMin, inside.xMin), Mathf.Min(all.yMin, inside.yMin),
                    Mathf.Max(all.xMax, inside.xMax), Mathf.Max(all.yMax, inside.yMax));
            }
            return all;
        }

        private static CombatHud Hud(LanternVitals own) => own.GetComponent<CombatHud>();

        /// <summary>As if the pause menu were open. MenuTests opens the real one.</summary>
        internal static void Pause(bool covering) => typeof(PauseMenu)
            .GetProperty(nameof(PauseMenu.IsCovering), BindingFlags.Static | BindingFlags.Public)
            .GetSetMethod(true).Invoke(null, new object[] { covering });
    }
}
