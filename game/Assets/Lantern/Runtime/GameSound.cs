using System;
using System.Collections.Generic;
using FishNet.Managing;
using FishNet.Object;
using UnityEngine;

namespace Lantern
{
    /// <summary>Every sound effect the game plays. The files are in Resources/Audio/Effects.</summary>
    public enum GameEffect
    {
        BladeHit,
        BladeClink,
        SlamWarning,
        SlamLands,
        SweepWarning,
        TollWarning,
        TollRing,
        SnareWarning,
        HourStrike,
        Hurt,
        TetherFriend,
        Revived
    }

    /// <summary>
    /// All the music and sound of one screen. It only watches what this PC already knows and sends nothing.
    /// One sits in each scene, so a game plays everything once. Tests that run a Host and a Guest in one process
    /// give each its own, told which side to watch.
    ///
    /// The files are made by tools/compose_audio.py, which also sets how loud they are against each other;
    /// docs/sound-direction.md says what they mean.
    /// </summary>
    public sealed class GameSound : MonoBehaviour
    {
        // The four layers of the fight's music, in the order of its files. They always run together, and only
        // their loudness changes.
        internal const int Hanging = 0, Fighting = 1, Broken = 2, Friend = 3;

        private static readonly string[] FightMusic =
            { "bell-1-hanging", "bell-2-fighting", "bell-3-clapper-broken", "bell-4-friend" };
        private static readonly string[] StartMusic = { "theme-1-alone" };

        // In the order of GameEffect. Several files for one effect take turns.
        private static readonly string[][] EffectFiles =
        {
            new[] { "blade-hit-1", "blade-hit-2", "blade-hit-3" },
            new[] { "blade-clink" },
            new[] { "bell-slam-warning" },
            new[] { "bell-slam-lands" },
            new[] { "bell-sweep-warning" },
            new[] { "bell-toll-warning" },
            new[] { "bell-toll-ring" },
            new[] { "bell-snare-warning" },
            new[] { "moment-hour-strike" },
            new[] { "hurt" },
            new[] { "tether-friend" },
            new[] { "ghost-revived" }
        };

        // Time to get the files ready before all layers start on the same sample.
        private const double StartDelay = 0.3;
        // Never quite nothing: Unity may set a silent source aside, and it could come back out of step.
        private const float Inaudible = 0.001f;
        private const float DuckedByWarning = 0.7f, DuckedByBreak = 0.15f, DuckedByLoss = 0.35f;
        // How much of the Bell goes in a second once everyone is down.
        private const float BellFadeSpeed = 2f;
        private const float FriendsHurtVolume = 0.5f;
        // How far a warning leans to the side the Bell is on. 1 would be one ear only.
        private const float SideShare = 0.5f;

        private readonly List<Player> players = new();
        private readonly int[] played = new int[EffectFiles.Length];
        private AudioClip[][] effects;
        private AudioSource[] music;
        private float[] layers;
        private float duck = 1f, bellShare = 1f;
        private bool musicWasOff;
        // The warning is apart from the rest, because it stops when its attack is cut short.
        private AudioSource near, bell, warning;

        // Which side a test told it to watch. Kept apart from side, which reads as none once that side is destroyed.
        private bool watchesGame, watchesOneSide;
        private NetworkManager side;

        private BellBoss boss;
        private BellPhase phase;
        private BellPattern pattern;
        private bool warned;
        private int strikesHeard;

        /// <summary>The start screen: its music, and nothing to watch.</summary>
        public static void OnStartScreen(GameObject on) => on.AddComponent<GameSound>().Begin(StartMusic);

        /// <summary>A game: the fight's music and every effect. Leave the side out for the game being played.</summary>
        public static GameSound InGame(GameObject on, NetworkManager side = null)
        {
            var sound = on.AddComponent<GameSound>();
            sound.side = side;
            sound.watchesOneSide = side != null;
            sound.watchesGame = true;
            sound.Begin(FightMusic);
            return sound;
        }

        /// <summary>For tests: how often this effect has been played.</summary>
        internal int Played(GameEffect effect) => played[(int)effect];

        /// <summary>For tests: a warning is being played. Also right on a PC with no sound device.</summary>
        internal bool IsWarning { get; private set; }

        /// <summary>For tests: where the Bell's strikes come from.</summary>
        internal AudioSource Bell => bell;

        internal IReadOnlyList<AudioSource> Music => music;

        /// <summary>How present a layer of the music is, from 0 to 1, before the player's own choice of volume.</summary>
        internal float Layer(int layer) => layers[layer];

        internal static AudioClip[] FightClips() => Array.ConvertAll(FightMusic, LoadMusic);

        internal static AudioClip[] StartClips() => Array.ConvertAll(StartMusic, LoadMusic);

        private static AudioClip LoadMusic(string file) => Resources.Load<AudioClip>("Audio/Music/" + file);

        internal static AudioClip[] Clips(GameEffect effect) =>
            Array.ConvertAll(EffectFiles[(int)effect], file => Resources.Load<AudioClip>("Audio/Effects/" + file));

        private void Begin(string[] files)
        {
            if (watchesGame)
            {
                effects = new AudioClip[EffectFiles.Length][];
                for (int i = 0; i < effects.Length; i++)
                    effects[i] = Clips((GameEffect)i);
                near = Speaker();
                bell = Speaker();
                warning = Speaker();
            }

            layers = new float[files.Length];
            music = new AudioSource[files.Length];
            for (int i = 0; i < files.Length; i++)
            {
                music[i] = Speaker();
                music[i].clip = LoadMusic(files[i]);
                music[i].loop = true;
                // The last to be dropped when many sounds play at once.
                music[i].priority = 0;
                music[i].volume = 0f;
            }
            StartTogether();
        }

        private AudioSource Speaker()
        {
            var speaker = gameObject.AddComponent<AudioSource>();
            speaker.playOnAwake = false;
            speaker.spatialBlend = 0f;
            return speaker;
        }

        private void StartTogether()
        {
            double at = AudioSettings.dspTime + StartDelay;
            foreach (AudioSource layer in music)
            {
                layer.Stop();
                layer.PlayScheduled(at);
            }
        }

        private void OnDestroy()
        {
            foreach (Player player in players)
                player.LetGo();
        }

        // After everything has moved and changed for this frame.
        private void LateUpdate()
        {
            if (watchesGame)
            {
                near.volume = warning.volume = GameOptions.EffectsVolume;
                FindPlayersAndBoss();
                foreach (Player player in players)
                    player.Listen();
                ListenToBoss();
            }
            PlayMusic();
        }

        // ---- What to listen to ----

        private void FindPlayersAndBoss()
        {
            for (int i = players.Count - 1; i >= 0; i--)
            {
                if (players[i].IsHere)
                    continue;

                players[i].LetGo();
                players.RemoveAt(i);
            }

            BellBoss found = null;
            NetworkManager network = watchesOneSide ? side : GameSession.Current.Network;
            if (network != null)
            {
                foreach (NetworkObject thing in network.ClientManager.Objects.Spawned.Values)
                {
                    if (thing == null)
                        continue;
                    if (thing.TryGetComponent(out LanternVitals vitals))
                    {
                        if (!IsKnown(vitals))
                            players.Add(new Player(this, vitals));
                    }
                    else if (thing.TryGetComponent(out BellBoss itsBoss))
                        found = itsBoss;
                }
            }

            // Not ==: a boss that was removed reads the same as none.
            if (ReferenceEquals(found, boss))
                return;

            // Whatever it was already doing when it came into view is not news.
            boss = found;
            phase = boss != null ? boss.Phase : BellPhase.Waiting;
        }

        private bool IsKnown(LanternVitals vitals)
        {
            foreach (Player player in players)
            {
                if (player.Vitals == vitals)
                    return true;
            }
            return false;
        }

        // ---- The Bell ----

        private void ListenToBoss()
        {
            BellPhase now = boss != null ? boss.Phase : BellPhase.Waiting;
            if (now != phase)
            {
                phase = now;
                if (now == BellPhase.Defeated)
                {
                    // Nothing else of the Bell's sounds with it. The blow that did it is left to ring.
                    bell.Stop();
                    bell.panStereo = 0f;
                    Play(bell, GameEffect.HourStrike);
                }
            }

            BellPattern attack = boss != null ? boss.Pattern : null;
            float time = attack != null ? boss.PatternTime : 0f;
            if (attack != pattern)
            {
                pattern = attack;
                StopWarning();
                warned = false;
                strikesHeard = attack != null ? StrikesBy(attack, time) : 0;
            }
            // A Guest can hear that the Bell is beaten before it hears that the attack is off. And while the
            // screens fade after everyone fell, an attack that goes on is no danger to anybody.
            bool lost = EveryoneIsDown && phase != BellPhase.Defeated;
            FadeBell(lost);
            if (lost || phase == BellPhase.Defeated)
            {
                StopWarning();
                // Not to be heard later either, should somebody stand up while it is still going.
                warned = true;
            }
            if (attack == null || time < 0f || phase == BellPhase.Defeated)
                return;

            if (time >= attack.Warning)
                IsWarning = false;
            bell.panStereo = warning.panStereo = Side();
            if (!warned)
            {
                warned = true;
                if (time < attack.Warning)
                    Warn(attack, time);
            }

            int strikes = StrikesBy(attack, time);
            // The Slam that fells the last player may land a moment after they fell, so it may sound in the fade.
            if (strikes > strikesHeard && bellShare > 0f)
                Play(bell, attack is SlamPattern ? GameEffect.SlamLands : GameEffect.TollRing);
            strikesHeard = strikes;
        }

        /// <summary>How often an attack has struck by then: a Slam once, as it lands, and a Toll once for each ring.</summary>
        private static int StrikesBy(BellPattern attack, float time) => attack switch
        {
            SlamPattern slam => time >= slam.Lands ? 1 : 0,
            TollPattern toll => time < toll.Warning ? 0
                : Mathf.Min(toll.Count, 1 + Mathf.FloorToInt(
                    (time - toll.Warning) / Mathf.Max(0.01f, BellSettings.Current.ringSpacingSeconds))),
            _ => 0
        };

        /// <summary>Plays a warning so that it ends exactly when the danger begins, whatever length BellSettings gives it.</summary>
        private void Warn(BellPattern attack, float time)
        {
            GameEffect effect = attack.Order.Move switch
            {
                BellMove.Slam => GameEffect.SlamWarning,
                BellMove.Sweep => GameEffect.SweepWarning,
                BellMove.Toll => GameEffect.TollWarning,
                _ => GameEffect.SnareWarning
            };
            played[(int)effect]++;
            AudioClip clip = Take(effect);
            if (clip == null)
                return;

            IsWarning = true;
            warning.clip = clip;
            warning.pitch = clip.length / attack.Warning;
            warning.time = Mathf.Clamp(time * warning.pitch, 0f, clip.length * 0.99f);
            warning.Play();
        }

        /// <summary>The strike that felled the last player fades with the screen. Then the Bell is at full strength again.</summary>
        private void FadeBell(bool lost)
        {
            float before = bellShare;
            bellShare = lost ? Mathf.MoveTowards(bellShare, 0f, BellFadeSpeed * Time.unscaledDeltaTime) : 1f;
            if (before > 0f && bellShare <= 0f || before < 1f && !lost && phase != BellPhase.Defeated)
                bell.Stop();
            bell.volume = GameOptions.EffectsVolume * bellShare;
        }

        private void StopWarning()
        {
            IsWarning = false;
            warning.Stop();
        }

        private float Side()
        {
            Camera view = Camera.main;
            if (view == null)
                return 0f;

            float half = view.orthographicSize * view.aspect;
            return Mathf.Clamp((boss.BellCentre.x - view.transform.position.x) / half, -1f, 1f) * SideShare;
        }

        // ---- Effects ----

        private void Play(AudioSource speaker, GameEffect effect, float volume = 1f)
        {
            AudioClip clip = Take(effect);
            played[(int)effect]++;
            if (clip != null)
                speaker.PlayOneShot(clip, volume);
        }

        private AudioClip Take(GameEffect effect)
        {
            AudioClip[] takes = effects[(int)effect];
            return takes[played[(int)effect] % takes.Length];
        }

        // ---- Music ----

        private void PlayMusic()
        {
            float volume = GameOptions.MusicVolume;
            // Turned up from nothing: begin again, in step.
            if (musicWasOff && volume > 0f)
                StartTogether();
            musicWasOff = volume <= 0f;

            float wanted = 1f;
            if (watchesGame)
            {
                wanted = phase == BellPhase.Breaking ? DuckedByBreak
                    : EveryoneIsDown ? DuckedByLoss
                    : IsWarning ? DuckedByWarning
                    : 1f;
            }
            duck = Mathf.MoveTowards(duck, wanted, (phase == BellPhase.Breaking ? 12f : 3f) * Time.unscaledDeltaTime);

            for (int i = 0; i < music.Length; i++)
            {
                float target = IsHeard(i) ? 1f : 0f;
                layers[i] = Mathf.MoveTowards(layers[i], target, FadeSpeed(i, target) * Time.unscaledDeltaTime);
                music[i].volume = Mathf.Max(layers[i] * duck, Inaudible) * volume;
            }
        }

        private bool IsHeard(int layer)
        {
            bool inFight = phase == BellPhase.Fighting || phase == BellPhase.Breaking;
            return layer switch
            {
                // Silence around the hour.
                Hanging => phase != BellPhase.Defeated,
                Fighting => inFight,
                Broken => phase == BellPhase.Fighting && boss.IsClapperBroken,
                // The second thread: a friend is standing too.
                _ => inFight && Standing() >= 2
            };
        }

        /// <summary>How much of a layer comes or goes in a second.</summary>
        private float FadeSpeed(int layer, float target)
        {
            if (phase == BellPhase.Defeated)
                return 20f;
            if (layer == Hanging)
                return 0.5f;
            // The first hit is answered at once. A friend who comes or falls is noticed, not switched.
            return layer != Friend && target > 0f ? 10f : 1.5f;
        }

        private bool EveryoneIsDown => players.Count > 0 && Standing() == 0;

        private int Standing()
        {
            int standing = 0;
            foreach (Player player in players)
                standing += player.Vitals.IsFallen ? 0 : 1;
            return standing;
        }

        /// <summary>One Lantern Spirit on this screen, and what has already been heard of it.</summary>
        private sealed class Player
        {
            private readonly GameSound sound;
            private readonly LanternBlade blade;
            private readonly LanternTether tether;
            private readonly LanternGhost ghost;
            private int health, flashes, chimes, clinks;
            private bool wasGhost;

            public LanternVitals Vitals { get; }

            public bool IsHere => Vitals != null && Vitals.IsSpawned;

            public Player(GameSound sound, LanternVitals vitals)
            {
                this.sound = sound;
                Vitals = vitals;
                blade = vitals.GetComponent<LanternBlade>();
                tether = vitals.GetComponent<LanternTether>();
                ghost = vitals.GetComponent<LanternGhost>();
                health = vitals.Health;
                flashes = Flashes;
                chimes = tether.SoundsPlayed;
                clinks = Clinks;
                wasGhost = ghost.IsGhost;
                blade.Landed += OnLanded;
            }

            private int Clinks => blade.TryGetComponent(out HitFeedback felt) ? felt.ClinksPlayed : 0;

            private int Flashes => Vitals.TryGetComponent(out HitFlash flash) ? flash.Shown : 0;

            public void LetGo() => blade.Landed -= OnLanded;

            public void Listen()
            {
                // Your own screen flashes once for each hit, at once, before the Host has counted it. Of a friend
                // this screen hears only from the Host, and their health says whether they fell.
                if (Vitals.IsOwner ? Flashes > flashes : Vitals.Health < health)
                    PlayHurt();
                health = Vitals.Health;
                flashes = Flashes;

                // A fight that starts again also ends every Ghost, but with full health.
                if (wasGhost && !ghost.IsGhost && !Vitals.IsFallen && health < CombatSettings.Current.maxHealth)
                    sound.Play(sound.near, GameEffect.Revived);
                wasGhost = ghost.IsGhost;

                if (tether.SoundsPlayed > chimes)
                    sound.Play(sound.near, GameEffect.TetherFriend);
                chimes = tether.SoundsPlayed;

                if (Clinks > clinks)
                    sound.Play(sound.near, GameEffect.BladeClink);
                clinks = Clinks;
            }

            private void OnLanded(Damageable target) => sound.Play(sound.near, GameEffect.BladeHit);

            // A friend's fall matters as much as your own; their smaller hits are quieter.
            private void PlayHurt() => sound.Play(sound.near, GameEffect.Hurt,
                Vitals.IsOwner || Vitals.IsFallen ? 1f : FriendsHurtVolume);
        }
    }
}
