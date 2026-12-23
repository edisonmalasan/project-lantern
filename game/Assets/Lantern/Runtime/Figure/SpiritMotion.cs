using System;

namespace Lantern
{
    /// <summary>The moves of a Lantern Spirit's picture. The names are those in motion.json.</summary>
    public enum SpiritMove { Idle, Run, Turn, Jump, Fall, Land, Dash, Attack, Upswing, Downhit, Swing, Throw, Heal, Hurt }

    /// <summary>How a Lantern Spirit is standing at one moment. Angles are degrees: 0 is down, 90 is ahead.</summary>
    [Serializable]
    public sealed class SpiritPose
    {
        public float time;
        public float lean, head, lift, crouch;
        /// <summary>Upper, lower and toe of the back leg, then of the front leg.</summary>
        public float[] legs = new float[6];
        /// <summary>Upper and lower of the back arm, then of the front arm.</summary>
        public float[] arms = new float[4];
        public bool armed;
        public float weapon;
        public float flameHeight, flameTilt;
        public int eyes;
        // These follow by themselves; no key sets them.
        [NonSerialized] public readonly float[] strips = new float[5];
        [NonSerialized] public float ring;

        public void Blend(SpiritPose a, SpiritPose b, float share)
        {
            lean = Turn(a.lean, b.lean, share);
            head = Turn(a.head, b.head, share);
            lift = Mix(a.lift, b.lift, share);
            crouch = Mix(a.crouch, b.crouch, share);
            for (int i = 0; i < legs.Length; i++)
                legs[i] = Turn(a.legs[i], b.legs[i], share);
            for (int i = 0; i < arms.Length; i++)
                arms[i] = Turn(a.arms[i], b.arms[i], share);
            armed = a.armed && b.armed;
            weapon = armed ? Turn(a.weapon, b.weapon, share) : 0f;
            flameHeight = Mix(a.flameHeight, b.flameHeight, share);
            flameTilt = Mix(a.flameTilt, b.flameTilt, share);
            eyes = share < 0.5f ? a.eyes : b.eyes;
        }

        public void CopyFrom(SpiritPose other)
        {
            Blend(other, other, 0f);
            Array.Copy(other.strips, strips, strips.Length);
            ring = other.ring;
        }

        internal static float Mix(float a, float b, float share) => a + (b - a) * share;

        /// <summary>The same angle as b, written so that it is the shortest way from a.</summary>
        internal static float Nearest(float a, float b) => a + ((b - a + 540f) % 360f + 360f) % 360f - 180f;

        private static float Turn(float a, float b, float share) => Mix(a, Nearest(a, b), share);
    }

    [Serializable]
    public sealed class SpiritClip
    {
        public string name;
        public bool loop, steady;
        public float seconds;
        public SpiritPose[] keys;

        public void Sample(float time, SpiritPose into)
        {
            time = loop ? (time % seconds + seconds) % seconds : Math.Clamp(time, 0f, seconds);
            int i = 0;
            while (i < keys.Length - 2 && time >= keys[i + 1].time)
                i++;
            float span = keys[i + 1].time - keys[i].time;
            float share = span > 0f ? Math.Clamp((time - keys[i].time) / span, 0f, 1f) : 1f;
            into.Blend(keys[i], keys[i + 1], steady ? share : SpiritPuppet.Ease(share));
        }
    }

    /// <summary>How loosely the cloak, the lamp and the flame follow.</summary>
    [Serializable]
    public sealed class SpiritFeel
    {
        public float wind, loose, fan, lampBeats, lampLoose, flameBeats, flameLoose, blendSeconds;
        public float[] beats;
    }

    /// <summary>motion.json, made by docs/design-system/tools/build-parts.mjs.</summary>
    [Serializable]
    public sealed class SpiritMotion
    {
        public SpiritClip[] moves;
        public SpiritFeel feel;

        public SpiritClip this[SpiritMove move] => moves[(int)move];
    }

    /// <summary>
    /// Moves one Lantern Spirit's picture. Limbs follow the keys of a move. The cloak, the lamp and the flame are
    /// springs that react to speed. It is only for show and never touches movement.
    /// It gives the same numbers as Puppet in docs/design-system/art/lantern-motion.js.
    /// </summary>
    public sealed class SpiritPuppet
    {
        private const float LongestStep = 0.008f, FadeOutSeconds = 0.08f, StripsApart = 25f;

        private struct Spring
        {
            public float At, Speed;

            public void Mirror()
            {
                At = -At;
                Speed = -Speed;
            }

            public void Follow(float target, float beats, float loose, float seconds)
            {
                float w = 2f * MathF.PI * beats;
                int steps = Math.Max(1, (int)MathF.Ceiling(seconds / LongestStep));
                float step = seconds / steps;
                for (int i = 0; i < steps; i++)
                {
                    Speed += (w * w * (target - At) - 2f * loose * w * Speed) * step;
                    At += Speed * step;
                }
            }
        }

        // Wind from below never lifts the coat past the body: it opens like a bell instead. How far each strip may swing
        // out during a fast fall, in degrees, so that the body stays covered.
        private const float LeastDrop = 0.35f, FastFall = 6f;
        private static readonly float[] Opens = { 60f, 45f, 24f, 45f, 60f };

        // The strips from the middle outwards, and the inner neighbour of each.
        private static readonly int[] Outwards = { 2, 1, 0, 3, 4 }, Inner = { 1, 2, 2, 2, 3 };

        private readonly SpiritMotion motion;
        private readonly SpiritPose sampled = new(), from = new(), mixed = new(), top = new(), both = new();
        private readonly Spring[] cloth = new Spring[5];
        private Spring lamp, flame;
        private bool blending;
        private float time, since, clock, overTime;
        private SpiritMove? over;

        public SpiritPuppet(SpiritMotion motion)
        {
            this.motion = motion;
            float[] still = { -20f, -11f, -2f, 8f, 17f };
            for (int i = 0; i < cloth.Length; i++)
                cloth[i].At = still[i];
        }

        public SpiritPose Pose { get; } = new();
        public SpiritMove Move { get; private set; } = SpiritMove.Idle;

        /// <summary>Share of full health, from 0 to 1. The flame burns lower as it falls.</summary>
        public float Health { get; set; } = 1f;

        /// <summary>Whether a move that does not repeat has come to its end.</summary>
        public bool IsDone => !motion[Move].loop && time >= motion[Move].seconds;

        public void Play(SpiritMove move, bool restart = false)
        {
            if (move == Move && !restart)
                return;

            from.CopyFrom(Pose);
            blending = clock > 0f;
            since = 0f;
            Move = move;
            time = 0f;
        }

        /// <summary>Plays a swing or a throw with the body and arms only, while the legs go on with what they were doing.</summary>
        public void Act(SpiritMove move)
        {
            over = move;
            overTime = 0f;
        }

        /// <summary>Call when it turns round: the cloak, the lamp and the flame stay where they were, then swing after it.</summary>
        public void Turn()
        {
            Array.Reverse(cloth);
            for (int i = 0; i < cloth.Length; i++)
                cloth[i].Mirror();
            lamp.Mirror();
            flame.Mirror();
        }

        /// <summary>ahead is the speed towards where it faces, up the speed upwards, in units a second.</summary>
        public void Update(float seconds, float ahead, float up)
        {
            time += seconds;
            since += seconds;
            clock += seconds;
            SpiritFeel feel = motion.feel;

            motion[Move].Sample(time, sampled);
            if (blending && since < feel.blendSeconds)
                mixed.Blend(from, sampled, Ease(since / feel.blendSeconds));
            else
                mixed.CopyFrom(sampled);
            if (over.HasValue)
                PutOnTop(seconds);

            float breeze = MathF.Sin(clock * 1.7f) * 0.05f;
            float drop = Math.Max(LeastDrop, 1f + up * feel.wind);
            float falls = Move == SpiritMove.Fall ? Math.Clamp(-up / FastFall, 0f, 1f) : 0f;
            foreach (int i in Outwards)
            {
                // It spreads as it falls.
                float side = -ahead * feel.wind + (i - 2) * (feel.fan + 0.62f * Math.Max(0f, 1f - drop)) - 0.03f + breeze;
                // All swing round the same side of the body, so that no strip ever flips over.
                float most = 120f + (Opens[i] - 120f) * falls;
                float target = SpiritPose.Nearest(cloth[Inner[i]].At, MathF.Atan2(side, drop) * 180f / MathF.PI);
                cloth[i].Follow(Math.Clamp(target, -most, most), feel.beats[i], feel.loose, seconds);
                if (falls > 0f)
                    cloth[i].At = Math.Clamp(cloth[i].At, -most, most);
            }
            lamp.Follow(-ahead * 3.2f, feel.lampBeats, feel.lampLoose, seconds);
            flame.Follow(-ahead * 1.25f, feel.flameBeats, feel.flameLoose, seconds);

            Pose.CopyFrom(mixed);
            for (int i = 0; i < cloth.Length; i++)
                Pose.strips[i] = cloth[i].At;
            KeepTogether(Pose.strips);
            float flicker = 1f + 0.045f * MathF.Sin(clock * 17f) + 0.03f * MathF.Sin(clock * 29.3f);
            Pose.flameHeight = mixed.flameHeight * (0.62f + 0.38f * Health) * flicker * (1f - Math.Clamp(up * 0.012f, -0.22f, 0.22f));
            Pose.flameTilt = Math.Clamp(flame.At, -22f, 22f);
            Pose.ring = Math.Clamp(-lamp.At, -70f, 70f) - mixed.lean * 0.4f;
        }

        /// <summary>The coat stays one coat: working outwards from the middle strip, each lies near its inner neighbour.</summary>
        private static void KeepTogether(float[] strips)
        {
            foreach (int i in Outwards)
            {
                float inner = strips[Inner[i]];
                strips[i] = inner + Math.Clamp(strips[i] - inner, -StripsApart, StripsApart);
            }
        }

        private void PutOnTop(float seconds)
        {
            SpiritClip clip = motion[over.Value];
            float left = clip.seconds - overTime;
            clip.Sample(overTime, top);
            both.Blend(mixed, top, Math.Clamp(left / FadeOutSeconds, 0f, 1f));
            if (Move != SpiritMove.Idle)
                Array.Copy(mixed.legs, both.legs, both.legs.Length);
            both.lift = mixed.lift;
            both.crouch = mixed.crouch;
            mixed.CopyFrom(both);
            overTime += seconds;
            if (left <= 0f)
                over = null;
        }

        internal static float Ease(float share) => share * share * (3f - 2f * share);
    }
}
