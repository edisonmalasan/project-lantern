using System;
using System.Collections;
using System.Linq;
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

        [Test]
        public void EveryFileIsThereAndTheLayersAreEquallyLong()
        {
            foreach (GameEffect effect in Enum.GetValues(typeof(GameEffect)))
            {
                foreach (AudioClip clip in GameSound.Clips(effect))
                    Assert.IsNotNull(clip, $"A file of {effect} is missing.");
            }

            onHost = GameSound.InGame(new GameObject("Sound"), rig.Host);
            Assert.AreEqual(4, onHost.Music.Count);
            foreach (AudioSource layer in onHost.Music)
            {
                Assert.IsNotNull(layer.clip, "A file of the fight's music is missing.");
                Assert.AreEqual(onHost.Music[0].clip.samples, layer.clip.samples, layer.clip.name);
                Assert.AreEqual(onHost.Music[0].clip.frequency, layer.clip.frequency, layer.clip.name);
                Assert.IsTrue(layer.loop);
            }
        }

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

        [UnityTest]
        public IEnumerator AnAttackCutShortNeverLands()
        {
            yield return Listen();
            yield return StartFight();
            settings.slamWarningSeconds = 2f;
            yield return Attack(BellMove.Slam, guestOnHost);
            yield return HostGuestRig.WaitUntil(
                () => Both.All(sound => sound.Played(GameEffect.SlamWarning) == 1), "the warning");

            bell.Clapper.TakeHit(bell.Clapper.Health, null);
            yield return new WaitForSeconds(2.5f);

            Heard(GameEffect.SlamLands, 0);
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
