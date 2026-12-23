using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Lantern.Tests
{
    /// <summary>
    /// What is played, and how often. The Host and the Guest each get their own GameSound, as they would on two
    /// PCs. Nothing here needs a sound device: the tests count what is asked for, and look at the volumes.
    /// </summary>
    public sealed class GameSoundTests : BellTestBase
    {
        private GameSound onHost, onGuest;

        private GameSound[] Both => new[] { onHost, onGuest };

        [SetUp]
        public void UseTestOptions()
        {
            GameOptions.ReadAgain("Test ");
            GameOptions.Erase();
        }

        [TearDown]
        public void RemoveSounds()
        {
            foreach (GameSound sound in Both)
            {
                if (sound != null)
                    Object.Destroy(sound.gameObject);
            }
            GameOptions.Erase();
            GameOptions.ReadAgain("");
        }

        private IEnumerator Listen()
        {
            // One attack at a time, and only when a test asks.
            settings.restSeconds = 1000f;
            settings.slamDamage = settings.sweepDamage = settings.tollDamage = settings.snareDamage = 0;
            yield return EnterArena(badConnection: true);
            onHost = GameSound.InGame(new GameObject("Sound on Host"), rig.Host);
            onGuest = GameSound.InGame(new GameObject("Sound on Guest"), rig.Guest);
            yield return null;
        }

        private void Heard(GameEffect effect, int times, string why = "")
        {
            Assert.AreEqual(times, onHost.Played(effect), $"{effect} on the Host. {why}");
            Assert.AreEqual(times, onGuest.Played(effect), $"{effect} on the Guest. {why}");
        }

        private IEnumerator WaitForLayers(string what, params int[] heard) => HostGuestRig.WaitUntil(
            () => Both.All(sound => Enumerable.Range(0, 4).All(
                layer => Mathf.Approximately(sound.Layer(layer), heard.Contains(layer) ? 1f : 0f))), what);

        [UnityTest]
        public IEnumerator EachAttackIsHeardOnceOnBothScreens()
        {
            yield return Listen();
            yield return StartFight();

            yield return Attack(BellMove.Slam, guestOnHost);
            yield return PlayOut();
            Heard(GameEffect.SlamWarning, 1);
            Heard(GameEffect.SlamLands, 1);

            yield return Attack(BellMove.Sweep, guestOnHost);
            yield return PlayOut();
            Heard(GameEffect.SweepWarning, 1);

            yield return Attack(BellMove.Toll, guestOnHost);
            yield return PlayOut();
            Heard(GameEffect.TollWarning, 1);
            Heard(GameEffect.TollRing, settings.ringCount);

            settings.snareHoldSeconds = 0.3f;
            yield return Attack(BellMove.Snare, guestOnHost);
            yield return PlayOut();
            Heard(GameEffect.SnareWarning, 1);

            Heard(GameEffect.SlamWarning, 1, "Still only the first.");
            Heard(GameEffect.SlamLands, 1);
        }

        // Written, not run.
        [UnityTest]
        public IEnumerator AClinkIsHeardOnceByWhoeverSwung([Values] bool hostSwings)
        {
            yield return Listen();
            LanternVitals swinger = hostSwings ? host : guest;
            GameSound own = hostSwings ? onHost : onGuest, friends = hostSwings ? onGuest : onHost;
            // In the air beside the waiting Bell, where a sideways swing reaches it and not the Clapper under it.
            var there = new Vector2(-2f, 6f);
            yield return HoldAt(swinger, there, 0.5f);
            Heard(GameEffect.BladeClink, 0, "Before the swing.");

            for (int swing = 1; swing <= 2; swing++)
            {
                Assert.IsTrue(swinger.GetComponent<LanternBlade>().Swing(SwingDirection.Right));
                Assert.Greater(Sparks.Of(swinger.gameObject).Shown, 3, "Whoever swung sees grey sparks.");
                yield return HoldAt(swinger, there, 0.6f);
                Assert.AreEqual(swing, own.Played(GameEffect.BladeClink), "One clink for each swing.");
            }

            Assert.AreEqual(0, friends.Played(GameEffect.BladeClink), "The friend's screen plays none.");
            Heard(GameEffect.BladeHit, 0, "It hurt nothing.");
        }

        [UnityTest]
        public IEnumerator AnAttackCutShortNeverLands()
        {
            yield return Listen();
            yield return StartFight();
            settings.slamWarningSeconds = 2f;
            yield return Attack(BellMove.Slam, guestOnHost);
            yield return HostGuestRig.WaitUntil(
                () => Both.All(sound => sound.Played(GameEffect.SlamWarning) == 1), "the warning");

            Assert.IsTrue(Both.All(sound => sound.IsWarning));

            bell.Clapper.TakeHit(bell.Clapper.Health, null);
            yield return HostGuestRig.WaitUntil(() => bell.Pattern == null && bellOnGuest.Pattern == null, "the end of it");
            yield return null;
            yield return null;
            Assert.IsTrue(Both.All(sound => !sound.IsWarning), "The warning stops with its attack.");
            yield return new WaitForSeconds(2.5f);

            Heard(GameEffect.SlamWarning, 1);
            Heard(GameEffect.SlamLands, 0);
        }

        // Written, not run.
        [UnityTest]
        public IEnumerator AnAttackStillGoingOnAGuestIsNotHeardOnceTheBellIsBeaten()
        {
            yield return Listen();
            // Far to the left, so that whatever comes from the Bell would lean to the right.
            var view = new GameObject("View") { tag = "MainCamera" }.AddComponent<Camera>();
            view.orthographic = true;
            view.transform.position = new Vector3(-10f, 0f, -10f);
            try
            {
                yield return StartFight();
                bell.GetComponent<Damageable>().TakeHit(999, null);
                yield return HostGuestRig.WaitUntil(() => bellOnGuest.Phase == BellPhase.Defeated, "the win");

                // As if the message that ends the attack came later than the news of the win.
                var order = new BellOrder { Number = 999, Move = BellMove.Slam, TargetId = -1, Speed = 1f };
                SetOnGuest("pattern", BellPattern.For(order, settings));
                SetOnGuest("patternStartsAt", Time.time - 0.1f);
                yield return null;
                Assert.IsNotNull(bellOnGuest.Pattern, "The attack is still there.");
                yield return new WaitForSeconds(1f);

                Assert.AreEqual(1, onGuest.Played(GameEffect.HourStrike));
                Assert.AreEqual(0f, onGuest.Bell.panStereo, "In the middle.");
                Assert.IsFalse(onGuest.IsWarning);
                Assert.AreEqual(0, onGuest.Played(GameEffect.SlamWarning));
                Assert.AreEqual(0, onGuest.Played(GameEffect.SlamLands));
            }
            finally
            {
                Object.Destroy(view.gameObject);
            }
        }

        private void SetOnGuest(string field, object value) => typeof(BellBoss)
            .GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(bellOnGuest, value);

        // Written, not run.
        [UnityTest]
        public IEnumerator TheBellFallsQuietWhenNobodyStands()
        {
            FallSettings real = FallSettings.Current;
            FallSettings slow = Object.Instantiate(real);
            // The Slam lands while the screens are still fading.
            slow.fadeOutSeconds = 3f;
            FallSettings.Current = slow;
            try
            {
                yield return Listen();
                yield return StartFight();
                settings.slamWarningSeconds = 1.5f;
                yield return Attack(BellMove.Slam, guestOnHost);
                yield return HostGuestRig.WaitUntil(() => Both.All(sound => sound.IsWarning), "the warning");

                Assert.IsTrue(guestOnHost.Hurt(99));
                Assert.IsTrue(host.Hurt(99));
                yield return HostGuestRig.WaitUntil(() => guest.IsFallen && hostOnGuest.IsFallen, "the Guest to know");
                yield return null;
                yield return null;
                Assert.IsTrue(Both.All(sound => !sound.IsWarning), "The warning stops at once.");

                yield return HostGuestRig.WaitUntil(
                    () => bellOnGuest.Pattern is SlamPattern slam && bellOnGuest.PatternTime > slam.Lands + 0.2f,
                    "the Slam to land unheard");
                Heard(GameEffect.SlamWarning, 1);
                Heard(GameEffect.SlamLands, 0);
                Assert.IsTrue(Both.All(sound => sound.Bell.volume == 0f), "And what was ringing has faded.");

                yield return HostGuestRig.WaitUntil(() => host.Health == 5 && guest.Health == 5
                    && hostOnGuest.Health == 5 && bellOnGuest.Pattern == null, "a new fight");
                yield return null;
                yield return null;
                Assert.IsTrue(Both.All(sound => sound.Bell.volume > 0f), "The Bell can be heard again.");
            }
            finally
            {
                FallSettings.Current = real;
                Object.Destroy(slow);
            }
        }

        [UnityTest]
        public IEnumerator TheMusicFollowsTheFightAndFallsSilentAroundTheHour()
        {
            settings.defeatResetSeconds = 2f;
            yield return Listen();
            yield return WaitForLayers("only the hanging Bell", GameSound.Hanging);

            yield return StartFight();
            yield return WaitForLayers("the fight, and the friend", GameSound.Hanging, GameSound.Fighting, GameSound.Friend);

            bell.Clapper.TakeHit(bell.Clapper.Health, null);
            yield return WaitForLayers("every layer once the Clapper is off",
                GameSound.Hanging, GameSound.Fighting, GameSound.Friend, GameSound.Broken);

            Assert.IsTrue(guestOnHost.Hurt(99));
            yield return WaitForLayers("the friend's part to stop",
                GameSound.Hanging, GameSound.Fighting, GameSound.Broken);

            Heard(GameEffect.HourStrike, 0);
            bell.GetComponent<Damageable>().TakeHit(999, null);
            yield return WaitForLayers("silence");
            Heard(GameEffect.HourStrike, 1);

            yield return HostGuestRig.WaitUntil(() => bellOnGuest.Phase == BellPhase.Waiting, "the Bell to hang again");
            yield return WaitForLayers("only the hanging Bell again", GameSound.Hanging);
            Heard(GameEffect.HourStrike, 1);
        }

        [UnityTest]
        public IEnumerator NothingIsHeardTwiceAfterTheFightStartsAgain()
        {
            yield return Listen();
            yield return StartFight();
            yield return Attack(BellMove.Slam, guestOnHost);
            yield return PlayOut();
            // Whoever stood in the way was knocked back, and heard it.
            int hurtOnHost = onHost.Played(GameEffect.Hurt), hurtOnGuest = onGuest.Played(GameEffect.Hurt);

            guestOnHost.Hurt(99);
            host.Hurt(99);
            yield return HostGuestRig.WaitUntil(
                () => host.Health == 5 && guest.Health == 5 && hostOnGuest.Health == 5
                    && bell.Phase == BellPhase.Fighting && bellOnGuest.Phase == BellPhase.Fighting, "a new fight");
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(hurtOnHost + 2, onHost.Played(GameEffect.Hurt), "One for each player who fell.");
            Assert.AreEqual(hurtOnGuest + 2, onGuest.Played(GameEffect.Hurt), "One for each player who fell.");
            Heard(GameEffect.Revived, 0, "Starting again is not a revive.");
            Heard(GameEffect.HourStrike, 0);
            Heard(GameEffect.SlamWarning, 1);

            yield return Attack(BellMove.Slam, guestOnHost);
            yield return PlayOut();
            Heard(GameEffect.SlamWarning, 2);
            Heard(GameEffect.SlamLands, 2);
        }

        [UnityTest]
        public IEnumerator BothVolumesObeyTheSettingsAtOnce()
        {
            yield return Listen();
            yield return WaitForLayers("the first layer", GameSound.Hanging);
            AudioSource music = onHost.Music[GameSound.Hanging];
            AudioSource[] others = onHost.GetComponents<AudioSource>().Except(onHost.Music).ToArray();
            Assert.IsNotEmpty(others);

            GameOptions.MusicLevel = GameOptions.EffectsLevel = 10;
            yield return null;
            yield return null;
            Assert.AreEqual(1f, music.volume, 0.01f);
            Assert.IsTrue(others.All(source => source.volume == 1f));

            GameOptions.MusicLevel = 0;
            yield return null;
            yield return null;
            Assert.IsTrue(onHost.Music.All(layer => layer.volume == 0f), "Music off.");
            Assert.IsTrue(others.All(source => source.volume == 1f), "Effects untouched.");

            GameOptions.MusicLevel = 5;
            GameOptions.EffectsLevel = 0;
            yield return null;
            yield return null;
            Assert.AreEqual(0.25f, music.volume, 0.01f);
            Assert.IsTrue(others.All(source => source.volume == 0f), "Effects off.");
        }

        [UnityTest]
        public IEnumerator TheLayersPlayInStep()
        {
            yield return Listen();
            double before = AudioSettings.dspTime;
            yield return new WaitForSeconds(2f);
            if (AudioSettings.dspTime <= before || onHost.Music.Any(layer => !layer.isPlaying))
                Assert.Ignore("This PC plays no sound now, so there is nothing to compare.");

            // Off and on again starts them anew, and that must be in step too.
            for (int round = 0; round < 2; round++)
            {
                int first = onHost.Music[0].timeSamples;
                Assert.Greater(first, 0);
                foreach (AudioSource layer in onHost.Music)
                    Assert.AreEqual(first, layer.timeSamples, 2048, layer.clip.name);

                GameOptions.MusicLevel = 0;
                yield return new WaitForSeconds(0.2f);
                GameOptions.MusicLevel = 8;
                yield return new WaitForSeconds(1.5f);
            }
        }
    }

    /// <summary>The files themselves. No network and no game are needed.</summary>
    public sealed class SoundFileTests
    {
        [Test]
        public void EveryEffectIsThere()
        {
            foreach (GameEffect effect in Enum.GetValues(typeof(GameEffect)))
            {
                foreach (AudioClip clip in GameSound.Clips(effect))
                    Assert.IsNotNull(clip, $"A file of {effect} is missing.");
            }
        }

        [Test]
        public void EveryPieceOfMusicIsThereAndTheFightsLayersAreEquallyLong()
        {
            AudioClip[] start = GameSound.StartClips(), fight = GameSound.FightClips();
            Assert.AreEqual(1, start.Length);
            Assert.IsNotNull(start[0], "The start screen's music is missing.");
            Assert.AreEqual(4, fight.Length);
            foreach (AudioClip layer in fight)
            {
                Assert.IsNotNull(layer, "A file of the fight's music is missing.");
                Assert.AreEqual(fight[0].samples, layer.samples, layer.name);
                Assert.AreEqual(fight[0].frequency, layer.frequency, layer.name);
            }
        }
    }

    /// <summary>The sounds of the players themselves.</summary>
    public sealed class PlayerSoundTests : FallTestBase
    {
        private GameSound onHost, onGuest;

        [TearDown]
        public void RemoveSounds()
        {
            foreach (GameSound sound in new[] { onHost, onGuest })
            {
                if (sound != null)
                    Object.Destroy(sound.gameObject);
            }
        }

        private IEnumerator Listen()
        {
            yield return Connect(badConnection: true);
            onHost = GameSound.InGame(new GameObject("Sound on Host"), rig.Host);
            onGuest = GameSound.InGame(new GameObject("Sound on Guest"), rig.Guest);
            yield return null;
        }

        [UnityTest]
        public IEnumerator AHitIsHeardAtOnceByWhoeverTookItAndOnceOnBothScreens()
        {
            yield return Listen();
            yield return SpawnDummy(FarAway, (_, _) => { });
            TrainingDummy dummy = Dummy(rig.Host), seen = Dummy(rig.Guest);
            int attack = dummy.StartAttack();
            yield return HostGuestRig.WaitUntil(() => seen.IsWarning, "the attack to reach the Guest");

            Assert.IsTrue(guest.Touched(seen, attack, FarAway));
            yield return null;
            Assert.AreEqual(1, onGuest.Played(GameEffect.Hurt), "Before the Host has answered.");
            Assert.AreEqual(5, guest.Health);

            yield return HostGuestRig.WaitUntil(() => guest.Health == 4 && guestOnHost.Health == 4, "the Host's answer");
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(1, onGuest.Played(GameEffect.Hurt));
            Assert.AreEqual(1, onHost.Played(GameEffect.Hurt));

            // The Host's own decisions, such as the Snare, touch nobody first.
            yield return new WaitForSeconds(1f);
            Assert.IsTrue(guestOnHost.Hurt(1));
            yield return HostGuestRig.WaitUntil(() => guest.Health == 3, "the second hit");
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(2, onGuest.Played(GameEffect.Hurt));
            Assert.AreEqual(2, onHost.Played(GameEffect.Hurt));
        }

        // Written, not run.
        [UnityTest]
        public IEnumerator ARealHitRightAfterATouchTheHostRefusedIsHeardToo()
        {
            yield return Listen();
            yield return SpawnDummy(FarAway, (_, _) => { });
            TrainingDummy seen = Dummy(rig.Guest);

            // The Host knows of no such attack, so it takes no health for it.
            Assert.IsTrue(guest.Touched(seen, 999, FarAway));
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(1, onGuest.Played(GameEffect.Hurt), "They were knocked back, so they hear it.");
            Assert.AreEqual(0, onHost.Played(GameEffect.Hurt));
            Assert.AreEqual(5, guestOnHost.Health, "Refused.");

            Assert.IsTrue(guestOnHost.Hurt(1));
            yield return HostGuestRig.WaitUntil(() => guest.Health == 4, "the real hit");
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(2, onGuest.Played(GameEffect.Hurt));
            Assert.AreEqual(1, onHost.Played(GameEffect.Hurt));
        }

        [UnityTest]
        public IEnumerator ABladeHitIsHeardOnceByTheAttackerAlone()
        {
            yield return Listen();
            yield return SpawnDummy(BesideGuest, (_, _) => { });

            guestInput.PressAttack();
            yield return HostGuestRig.WaitUntil(() => Dummy(rig.Host).GetComponent<Damageable>().Health == 9, "the hit");
            yield return new WaitForSeconds(0.3f);

            Assert.AreEqual(1, onGuest.Played(GameEffect.BladeHit));
            Assert.AreEqual(0, onHost.Played(GameEffect.BladeHit));
        }

        [UnityTest]
        public IEnumerator ARevivedFriendIsHeardOnceOnBothScreens()
        {
            yield return Listen();
            yield return HostBecomesAGhost();
            Place(guest, HostStart + new Vector2(1.1f, 0f));
            yield return HostGuestRig.WaitUntil(
                () => host.Health == 2 && hostOnGuest.Health == 2 && !Ghost(host).IsGhost && !Ghost(hostOnGuest).IsGhost,
                "the revive");
            yield return new WaitForSeconds(0.3f);

            Assert.AreEqual(1, onHost.Played(GameEffect.Revived));
            Assert.AreEqual(1, onGuest.Played(GameEffect.Revived));
        }
    }

    /// <summary>The chime of a friend's thread.</summary>
    public sealed class TetherSoundTests : FriendTetherRig
    {
        [UnityTest]
        public IEnumerator OnlyTheFriendHearsTheThreadTakeHoldAndOnce([Values(false, true)] bool hostHolds)
        {
            yield return Play(hostHolds);
            GameSound withHolder = GameSound.InGame(new GameObject("Sound"), hostHolds ? rig.Host : rig.Guest);
            GameSound withFriend = GameSound.InGame(new GameObject("Sound"), hostHolds ? rig.Guest : rig.Host);
            yield return null;

            yield return Hold();
            yield return Until(() => friendTether.IsHeld, "the friend to see it", 30);
            yield return new WaitForSeconds(0.5f);
            int friendHeard = withFriend.Played(GameEffect.TetherFriend);
            int holderHeard = withHolder.Played(GameEffect.TetherFriend);
            Object.Destroy(withHolder.gameObject);
            Object.Destroy(withFriend.gameObject);

            Assert.AreEqual(1, friendHeard);
            Assert.AreEqual(0, holderHeard);
        }
    }
}
