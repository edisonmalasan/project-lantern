using System;
using System.Collections.Generic;
using System.IO;
using Lantern.Rules;
using UnityEngine;
using Deed = Lantern.Rules.WorldHand.Deed;

namespace Lantern
{
    // Effects only. The room's GameSound component and its music never start here.
    public sealed class WorldSound : MonoBehaviour
    {
        private WorldSession session;
        private WorldGuest me;
        private WorldControls controls;
        private LanternSpirit owner;
        private LanternTether thread;
        private IReadOnlyDictionary<int, LanternSpirit> players;
        private WorldEffects effects;
        private WorldCueSounds cues;
        private readonly Dictionary<int, Listener> listening = new();
        private readonly List<int> gone = new();
        private readonly HashSet<Spot> lamps = new();
        private readonly List<Voice> voices = new();
        private readonly System.Random random = new();
        private int held, chimes;
        private bool? room;

        public void Bind(WorldSession session, LanternSpirit owner, IReadOnlyDictionary<int, LanternSpirit> players)
        {
            Release();
            this.session = session;
            this.owner = owner;
            this.players = players;
            me = session.Me;
            effects = WorldEffects.Load();
            controls = owner.GetComponent<WorldControls>();
            thread = owner.GetComponent<LanternTether>();
            held = controls.Hand.Held;
            chimes = thread.SoundsPlayed;
            foreach (WorldObject item in me.Objects.All)
                if (item.Kind == ObjectKind.Lamp)
                    lamps.Add(item.Spot);
            controls.Refused += Refused;
            controls.PickedUp += PickedUp;
            thread.WorldThreadStepped += ThreadStepped;
            cues = new WorldCueSounds(me, PlayCue);
        }

        private void OnDestroy() => Release();

        private void Release()
        {
            cues?.Dispose();
            cues = null;
            if (controls != null)
            {
                controls.Refused -= Refused;
                controls.PickedUp -= PickedUp;
            }
            if (thread != null)
                thread.WorldThreadStepped -= ThreadStepped;
            foreach (Voice voice in voices)
                if (voice.Source != null)
                {
                    voice.Source.Stop();
                    Destroy(voice.Source);
                }
            voices.Clear();
            listening.Clear();
            lamps.Clear();
            room = null;
            me = null;
            effects = null;
        }

        private void LateUpdate()
        {
            if (me == null)
                return;
            if (session.State != WorldSessionState.Playing || session.Me != me || !me.IsIn
                || owner == null || controls == null || controls.Hand == null || thread == null)
            {
                Release();
                return;
            }

            if (held != controls.Hand.Held)
                Local("bar-choose");
            held = controls.Hand.Held;
            if (chimes != thread.SoundsPlayed)
                Local("tether-friend");
            chimes = thread.SoundsPlayed;
            bool? answer = me.DoorSays?.IsRoom;
            if (answer.HasValue && room != answer)
                Local(answer.Value ? "room-counts" : "room-draught");
            room = answer;

            gone.Clear();
            foreach (var pair in listening)
                if (!players.TryGetValue(pair.Key, out LanternSpirit spirit) || spirit == null || pair.Value.Spirit != spirit)
                    gone.Add(pair.Key);
            foreach (int id in gone)
                listening.Remove(id);

            foreach (var pair in players)
            {
                if (pair.Value == null)
                    continue;
                if (!listening.TryGetValue(pair.Key, out Listener listener))
                {
                    listener = new Listener(this, pair.Key, pair.Value);
                    listening.Add(pair.Key, listener);
                }
                listener.Step();
            }
            foreach (Voice voice in voices)
                voice.Update(AudioSettings.dspTime);
        }

        private void Refused(Refusal why) => Local(controls.Hand.Held == Bag.ToolPlace &&
            (why == Refusal.PickTooWeak || why == Refusal.Protected) ? "dig-refused" : "refused");

        private void PickedUp(ItemKind kind, int count) => Local("pickup");

        internal static string ThreadCue(ThreadEvent action, ThreadRefusal why) => action switch
        {
            ThreadEvent.TookHold => "tether-hold",
            ThreadEvent.LetGo or ThreadEvent.Lost or ThreadEvent.Jumped or ThreadEvent.Dashed
                or ThreadEvent.Stopped or ThreadEvent.Tapped => "tether-let-go",
            ThreadEvent.Refused when why is ThreadRefusal.DoesNotHold or ThreadRefusal.Loose
                or ThreadRefusal.TooFar or ThreadRefusal.Covered => "tether-refused",
            _ => null
        };

        private void ThreadStepped(ThreadStep step, ThreadRefusal why)
        {
            Local(ThreadCue(step.Event, why));
            if (step.Event == ThreadEvent.Jumped && step.Swung && !owner.Movement.IsGrounded)
                Local("jump");
        }

        private string Push(HandPicture hand, bool friend)
        {
            if (!(hand.Push is Spot at) || hand.Action == Deed.Pick)
                return null;
            ObjectKind? kind = me.Objects[at]?.Kind;
            if (hand.Action == Deed.TakeBack)
                return lamps.Remove(at) || kind == ObjectKind.Lamp ? "lamp-off" : "place-timber";

            // A Guest sees the push before the object arrives. The stack stays until the reply.
            ItemKind item = friend ? ItemKind.None : session.Character.Bag[controls.Hand.Held].Kind;
            if (!kind.HasValue && item != ItemKind.None)
            {
                kind = ObjectType.Of(item)?.Kind;
                if (Item.Of(item).Wall != WallKind.None)
                    return effects.Placed(me.World[at].Dug(), null);
            }
            if (kind == ObjectKind.Lamp)
                lamps.Add(at);
            return effects.Placed(me.World[at], kind);
        }

        // Follow the picture for a friend's jump, dash and run. Only the owner's movement runs here.
        private sealed class Listener
        {
            internal readonly LanternSpirit Spirit;
            private readonly WorldSound sound;
            private readonly WorldBlows blows;
            private readonly int player;
            private readonly bool friend;
            private SpiritFigure figure;
            private bool first = true, grounded, tied, dashing;
            private float inAir, running;

            internal Listener(WorldSound sound, int player, LanternSpirit spirit)
            {
                this.sound = sound;
                this.player = player;
                Spirit = spirit;
                friend = player != sound.me.Player;
                blows = new WorldBlows(sound.effects.blow.seconds);
            }

            internal void Step()
            {
                WorldGuest me = sound.me;
                HandPicture hand = friend ? me.HandOf(player) : sound.controls.Hand.Picture;
                Play(blows.Step(hand, me, sound.effects, friend, AudioSettings.dspTime));
                Play(sound.Push(hand, friend));

                bool holds = me.Threads.TryGetValue(player, out ThreadEnd end) && !end.IsNothing;
                if (friend && !first && holds != tied)
                    Play(holds ? "tether-hold" : "tether-let-go");
                tied = holds;
                if (figure == null)
                    figure = Spirit.GetComponent<SpiritFigure>();
                SpiritMove move = figure != null && figure.IsShown ? figure.Move : SpiritMove.Idle;
                LanternMovement movement = Spirit.Movement;
                Body body = movement.WorldBody;
                bool stands = friend ? sound.owner.Movement.Grid?.StandsOn(body, 0.06f, false) == true
                    : movement.IsGrounded;
                bool dash = friend ? move == SpiritMove.Dash : movement.IsDashing;
                bool rises = friend ? move == SpiritMove.Jump : movement.Velocity.y > 0 && me.Held.IsNothing;
                if (!first && !stands && grounded && rises && !dash)
                    Play("jump");
                if (!first && dash && !dashing)
                    Play("dash");
                if (stands && !grounded && inAir >= 0.2f)
                    Play("land");
                inAir = stands ? 0 : inAir + Time.deltaTime;
                running = stands && move == SpiritMove.Run ? running + Time.deltaTime : 0;
                const float everyThirdFoot = 0.44f * 3 / 2;
                if (running >= everyThirdFoot)
                {
                    running %= everyThirdFoot;
                    var below = new Spot(Mathf.FloorToInt(body.X), Mathf.FloorToInt(body.Y - body.Height / 2 - 0.06f));
                    string group = sound.effects.Material(me.World[below].Kind);
                    if (group != null)
                        Play(group is "soil" or "loose" ? "step-soft" : "step-hard");
                }
                first = false;
                grounded = stands;
                dashing = dash;
            }

            private void Play(string name)
            {
                if (name != null)
                    sound.Play(name, player, Spirit.Movement.WorldBody);
            }
        }

        private void Local(string name)
        {
            if (name != null && me != null && owner != null)
                Play(name, me.Player, owner.Movement.WorldBody);
        }

        private void Play(string name, int player, Body there)
        {
            Body here = owner.Movement.WorldBody;
            Play(name, player, effects.Mix(name, player != me.Player, there.X - here.X, there.Y - here.Y));
        }

        private void PlayCue(string name, Spot? at)
        {
            if (!isActiveAndEnabled || owner == null)
                return;
            if (at is Spot spot)
            {
                // All falling ground shares the sheet's repeat limit for each sound.
                Play(name, -1, effects.MixAt(name, spot, owner.Movement.WorldBody));
            }
            else
                Local(name);
        }

        private void Play(string name, int player, (float volume, float pan) mix)
        {
            if (mix.volume <= 0)
                return;
            double now = AudioSettings.dspTime;
            AudioClip clip = effects.Take(name, player, now);
            if (clip == null)
                return;
            WorldEffects.Sound sound = effects[name];
            float pitch = Mathf.Lerp(sound.pitch[0], sound.pitch[1], (float)random.NextDouble());
            Voice voice = Choose(sound);
            voice.Start(name, clip, mix.volume, mix.pan, pitch, now);
        }

        private Voice Choose(WorldEffects.Sound sound)
        {
            Voice oldest = null, same = null, free = null;
            int count = 0;
            foreach (Voice voice in voices)
            {
                if (!voice.Busy)
                {
                    free = voice;
                    continue;
                }
                if (oldest == null || oldest.Started > voice.Started)
                    oldest = voice;
                if (voice.Name != sound.name)
                    continue;
                count++;
                if (same == null || same.Started > voice.Started)
                    same = voice;
            }
            if (count >= sound.atOnce)
                return same;
            if (free != null)
                return free;
            if (voices.Count >= effects.mostAtOnce)
                return oldest;
            var added = new Voice(GameSound.SpeakerOn(gameObject));
            voices.Add(added);
            return added;
        }

        // Never add a 25th source. A replacement waits for its predecessor to fade.
        private sealed class Voice
        {
            internal readonly AudioSource Source;
            internal string Name;
            internal double Started;
            internal bool Busy => next != null || Source.isPlaying;
            private AudioClip next;
            private float volume, pan, pitch, playingVolume;
            private const double Fade = 0.01;

            internal Voice(AudioSource source) => Source = source;

            internal void Start(string name, AudioClip clip, float volume, float pan, float pitch, double now)
            {
                Name = name;
                Started = now;
                next = clip;
                this.volume = volume;
                this.pan = pan;
                this.pitch = pitch;
                Update(now);
            }

            internal void Update(double now)
            {
                if (next != null)
                {
                    if (Source.isPlaying && now - Started < Fade)
                    {
                        Source.volume = GameOptions.EffectsVolume * playingVolume * (1 - (float)((now - Started) / Fade));
                        return;
                    }
                    Source.Stop();
                    Source.clip = next;
                    Source.panStereo = pan;
                    Source.pitch = pitch;
                    playingVolume = volume;
                    Source.volume = GameOptions.EffectsVolume * volume;
                    Source.Play();
                    next = null;
                }
                else if (Source.isPlaying)
                    Source.volume = GameOptions.EffectsVolume * playingVolume;
            }
        }
    }

    // Only the player whose waking place changed hears the lamp. Loose ground has a place on both PCs.
    internal sealed class WorldCueSounds : IDisposable
    {
        private readonly WorldGuest me;
        private readonly Action<string, Spot?> play;

        internal WorldCueSounds(WorldGuest me, Action<string, Spot?> play)
        {
            this.me = me;
            this.play = play;
            me.LampTouched += Touched;
            me.LooseTrickle += Trickle;
            me.LooseLands += Landed;
        }

        private void Touched(int player, Spot at)
        {
            if (player == me.Player)
                play("lamp-touched", null);
        }

        private void Trickle(Spot at) => play("loose-trickle", at);
        private void Landed(Spot at) => play("loose-lands", at);

        public void Dispose()
        {
            me.LampTouched -= Touched;
            me.LooseTrickle -= Trickle;
            me.LooseLands -= Landed;
        }
    }

    // Read the composer's list once per session. Each PC takes turns through its own clips.
    [Serializable]
    internal sealed class WorldEffects
    {
#pragma warning disable CS0649 // JsonUtility fills these fields.
        [Serializable] internal sealed class FileEntry { public string file; }
        [Serializable] internal sealed class Sound
        {
            public string name;
            public bool friend;
            public float[] pitch;
            public int atOnce;
            public double notAgainWithin;
            public FileEntry[] files;
            [NonSerialized] public AudioClip[] Clips;
            [NonSerialized] public int Next;
        }
        [Serializable] internal sealed class Groups { public string[] stone, ore, timber, soil, loose; }
        [Serializable] internal sealed class Friends { public float volume, fullAcross, fullUp, fadesOverBlocks, sideShare; }
        [Serializable] internal sealed class Blow { public double seconds; }

        public Sound[] sounds;
        public Groups blocks;
        public Friends friends;
        public Blow blow;
        public int mostAtOnce;
#pragma warning restore CS0649

        private const string Folder = "Audio/World/";
        private Dictionary<string, Sound> byName;
        private Dictionary<BlockKind, string> materials;
        private Dictionary<(string, int), double> last;
        private Queue<double> pickups;

        internal static WorldEffects Load()
        {
            var effects = JsonUtility.FromJson<WorldEffects>(Resources.Load<TextAsset>(Folder + "first-world").text);
            effects.byName = new();
            effects.materials = new();
            effects.last = new();
            effects.pickups = new();
            foreach (Sound sound in effects.sounds)
            {
                effects.byName.Add(sound.name, sound);
                sound.Clips = Array.ConvertAll(sound.files, entry =>
                    Resources.Load<AudioClip>(Folder + Path.GetFileNameWithoutExtension(entry.file)));
            }
            Groups groups = effects.blocks;
            effects.Map("stone", groups.stone);
            effects.Map("ore", groups.ore);
            effects.Map("timber", groups.timber);
            effects.Map("soil", groups.soil);
            effects.Map("loose", groups.loose);
            return effects;
        }

        private void Map(string group, string[] names)
        {
            foreach (string name in names)
                materials.Add((BlockKind)Enum.Parse(typeof(BlockKind), name), group);
        }

        internal string Material(BlockKind kind) => materials.TryGetValue(kind, out string group) ? group : null;
        internal Sound this[string name] => byName[name];

        internal string Placed(Block block, ObjectKind? kind)
        {
            if (kind.HasValue)
                return kind == ObjectKind.Lamp ? "lamp-on" : "place-timber";
            string material = Material(block.Kind);
            if (material == null && block.Wall != WallKind.None)
                material = block.Wall == WallKind.BuiltTimber ? "timber" : "stone";
            return "place-" + (material ?? "timber");
        }

        internal (float volume, float pan) MixAt(string name, Spot spot, Body listener) =>
            Mix(name, true, spot.X + 0.5f - listener.X, spot.Y + 0.5f - listener.Y);

        internal (float volume, float pan) Mix(string name, bool friend, float x, float y)
        {
            if (!friend)
                return (1, 0);
            if (!byName[name].friend)
                return default;
            float far = Mathf.Max(Mathf.Abs(x), Mathf.Abs(y) * friends.fullAcross / friends.fullUp);
            float fade = Mathf.Clamp01((friends.fullAcross + friends.fadesOverBlocks - far) / friends.fadesOverBlocks);
            return (friends.volume * fade, friends.sideShare * Mathf.Clamp(x / friends.fullAcross, -1, 1));
        }

        internal AudioClip Take(string name, int player, double now)
        {
            Sound sound = byName[name];
            if (last.TryGetValue((name, player), out double before) && now - before < sound.notAgainWithin)
                return null;
            if (name == "pickup")
            {
                while (pickups.Count > 0 && now - pickups.Peek() >= 1)
                    pickups.Dequeue();
                if (pickups.Count >= 4)
                    return null;
                pickups.Enqueue(now);
            }
            last[(name, player)] = now;
            AudioClip clip = sound.Clips[sound.Next];
            sound.Next = (sound.Next + 1) % sound.Clips.Length;
            return clip;
        }
    }

    // One counter per player, shared across materials and the two cells of a swing.
    internal sealed class WorldBlows
    {
        private readonly double seconds;
        private Spot? target;
        private string group;
        private bool cutting;
        private int blow;
        private double last = double.NegativeInfinity;
        private double due;

        internal WorldBlows(double seconds) => this.seconds = seconds;

        internal string Swing(Spot spot, string material, bool cut, double duration, double progress, double now)
        {
            if (spot != target || cutting != cut)
            {
                target = spot;
                cutting = cut;
                group = cut ? "timber" : material;
                blow = -1;
            }
            if (progress >= 1)
                return Finish(now);
            int next = (int)Math.Floor(progress * Math.Max(1, Math.Round(duration / seconds)));
            if (progress <= 0 || next <= blow)
                return null;
            blow = next;
            if (group == null || now - last < 0.1)
                return null;
            last = now;
            return "dig-" + group + "-hit";
        }

        private string Finish(double now)
        {
            target = null;
            last = now;
            return cutting ? "tree-falls" : group == null ? null : "dig-" + group + "-break";
        }

        // A friend's last picture can expire between frames. Only the disappearance of the
        // actual target confirms the break. Releasing the button leaves the target intact.
        internal string Step(HandPicture hand, WorldGuest me, WorldEffects effects, bool friend, double now)
        {
            string ended = null;
            Spot? before = target;
            if (friend && target is Spot old && (cutting ? me.Objects[old] == null : me.World[old].Kind == BlockKind.None))
                ended = Finish(now);
            if (hand.Duration <= 0 || !(hand.Target is Spot spot))
            {
                // The block update may arrive a little after the end of the friend's animation.
                if (!friend || now > due + seconds || now < due - Time.deltaTime)
                    target = null;
                return ended;
            }
            if (ended != null && hand.Target == before)
                return ended;
            due = now + hand.Duration * (1 - hand.Progress);
            string hit = Swing(spot, effects.Material(me.World[spot].Kind), hand.Action == Deed.Cut,
                hand.Duration, hand.Progress, now);
            return ended ?? hit;
        }
    }
}
