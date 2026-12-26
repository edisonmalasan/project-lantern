using System;

namespace Lantern
{
    /// <summary>
    /// The moves of a Lantern Spirit's picture. All but the last have the names in mask-motion.json; Gap is under
    /// "gaps" there, one for each mask.
    /// </summary>
    public enum SpiritMove
    {
        Idle, Run, Turn, Jump, Fall, Land, Dash, Attack, Upswing, Downhit, Swing, Throw, Heal, Hurt,
        DigUp, DigLevel, DigDown, PlaceUp, PlaceLevel, PlaceDown, Gap,
    }

    /// <summary>
    /// How a Lantern Spirit is standing at one moment. Angles are degrees: 0 is down, 90 is ahead. The public fields
    /// that are saved are what a key of a move sets; the rest follows by itself.
    /// </summary>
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
        /// <summary>Of the back hand, then the front hand: which drawing, and whether it is turned by itself.</summary>
        public int[] hands = new int[2];
        public bool[] turned = new bool[2];
        public float[] turn = new float[2];
        public int eyes;
        /// <summary>How high the move wants the fire. Only a heal asks for anything but 1.</summary>
        public float fire;

        /// <summary>What one tongue of the fire is doing.</summary>
        public struct Fire
        {
            /// <summary>The wind in it: how much, from 0 to 1, and where to, in degrees.</summary>
            public float much, angle;
            /// <summary>Which of its drawings shows, and what it does by itself.</summary>
            public int stir;
            public float turn, @long;
        }

        /// <summary>A bit that has torn off a tip, in the head's own places.</summary>
        public struct Spark
        {
            public float x, y, size, turn;
        }

        [NonSerialized] public readonly float[] strips = new float[5];
        /// <summary>How high the fire burns, from 0.45 to 1 and more in a heal.</summary>
        [NonSerialized] public float h;
        [NonSerialized] public readonly Fire[] burning = new Fire[SpiritRig.MostTongues];
        [NonSerialized] public readonly Spark[] sparks = new Spark[SpiritRig.MostSparks];
        [NonSerialized] public int sparkCount;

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
            fire = Mix(a.fire, b.fire, share);
            // Hands and eyes change at once, half way.
            SpiritPose nearer = share < 0.5f ? a : b;
            for (int i = 0; i < hands.Length; i++)
            {
                hands[i] = nearer.hands[i];
                turned[i] = nearer.turned[i];
                turn[i] = nearer.turn[i];
            }
            eyes = nearer.eyes;
        }

        public void CopyFrom(SpiritPose other)
        {
            Blend(other, other, 0f);
            Array.Copy(other.strips, strips, strips.Length);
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

    /// <summary>How loosely the coat follows.</summary>
    [Serializable]
    public sealed class SpiritFeel
    {
        public float wind, loose, fan, blendSeconds;
        public float[] beats;
    }

    /// <summary>Every number of how the fire moves. What each means: FIRE_FEEL in art/mask-motion.js.</summary>
    [Serializable]
    public sealed class SpiritBurn
    {
        public float calm, rise, risen, falls;
        public float[] beats, loose;
        public float down, up, hit, hitFor, health, stirs;
        public float[] apart;
        public float sway;
        public float[] swayBeats;
        public float breath;
        public int sparks;
        public float sparkEvery, sparkFor, sparkUp, sparkWind, blinkEvery, blinkFor;
    }

    /// <summary>The move in a gap 1 Block high, which differs from mask to mask because their legs do.</summary>
    [Serializable]
    public sealed class SpiritGap
    {
        public string mask;
        public SpiritClip move;
    }

    /// <summary>mask-motion.json, made by docs/design-system/tools/build-parts.mjs.</summary>
    [Serializable]
    public sealed class SpiritMotion
    {
        /// <summary>How the coat's strips lie in a gap.</summary>
        public float[] gapStrips;
        public SpiritClip[] moves;
        public SpiritGap[] gaps;
        public SpiritFeel feel;
        public SpiritBurn fire;

        public static SpiritMove HandMove(float across, float up, bool digging)
        {
            float level = Math.Abs(across);
            if (up > level)
                return digging ? SpiritMove.DigUp : SpiritMove.PlaceUp;
            if (up < -level)
                return digging ? SpiritMove.DigDown : SpiritMove.PlaceDown;
            return digging ? SpiritMove.DigLevel : SpiritMove.PlaceLevel;
        }

        // dig-motion.js. The actual work sets the phase. A quick blow has a shorter backswing.
        public void SampleHand(SpiritMove move, double seconds, double progress, SpiritPose into)
        {
            SpiritClip clip = moves[(int)move];
            if (seconds <= 0)
            {
                clip.Sample((float)progress * clip.seconds, into);
                return;
            }
            double blows = Math.Max(1, Math.Floor(seconds / 0.33 + 0.5));
            double phase = Math.Clamp(progress, 0, 1) * blows;
            clip.Sample(phase >= blows ? 1f : (float)(phase % 1), into);
            float reach = (float)Math.Min(1, seconds / blows / 0.2);
            if (reach < 1f)
                into.Blend(clip.keys[0], into, reach);
        }

        /// <summary>The move of this mask. The mask matters only in a gap.</summary>
        public SpiritClip Clip(SpiritMove move, string mask)
        {
            if (move != SpiritMove.Gap)
                return moves[(int)move];
            foreach (SpiritGap gap in gaps)
                if (gap.mask == mask)
                    return gap.move;
            throw new ArgumentException("No move in a gap for the mask " + mask);
        }
    }

    /// <summary>
    /// Moves one Lantern Spirit's picture. Limbs follow the keys of a move. The coat and the tongues of the fire are
    /// springs that react to speed. It is only for show and never touches movement.
    /// It gives the same numbers as MaskPuppet in docs/design-system/art/mask-motion.js.
    /// </summary>
    public sealed class SpiritPuppet
    {
        private const float LongestStep = 0.008f, FadeOutSeconds = 0.08f, StripsApart = 25f;
        private const float CrawlSeconds = 0.09f;
        private const int Heal = 4, Soft = 2;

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

        private struct Bit
        {
            public float X, Y, Across, Down, Turn, Age;
        }

        // Wind from below never lifts the coat past the body: it opens like a bell instead. How far each strip may swing
        // out during a fast fall, in degrees, so that the body stays covered.
        private const float LeastDrop = 0.35f, FastFall = 6f;
        private static readonly float[] Opens = { 60f, 45f, 24f, 45f, 60f };

        // The strips from the middle outwards, and the inner neighbour of each.
        private static readonly int[] Outwards = { 2, 1, 0, 3, 4 }, Inner = { 1, 2, 2, 2, 3 };

        private readonly SpiritMotion motion;
        private readonly SpiritRig rig;
        private readonly string mask;
        private readonly int seed;
        private readonly SpiritPose sampled = new(), from = new(), mixed = new(), top = new(), both = new();
        private readonly Spring[] cloth = new Spring[5];
        private readonly Spring[] windAcross = new Spring[SpiritRig.MostTongues];
        private readonly Spring[] windDown = new Spring[SpiritRig.MostTongues];
        private readonly SpiritPose.Fire[] flow = new SpiritPose.Fire[SpiritRig.MostTongues];
        private readonly SpiritPose.Fire[] tried = new SpiritPose.Fire[SpiritRig.MostTongues];
        private readonly Bit[] bits = new Bit[SpiritRig.MostSparks];
        private int bitCount, tipOf = -1;
        private bool blending;
        private float time, since, clock, overTime, burn, high = 1f, low, struck = 9f, crawl, nextSpark;
        private SpiritMove? over;
        private readonly SpiritPose stroke = new(), previousStroke = new();
        private SpiritMove? hand;
        private bool working;
        private float strokeAge, fading;
        public string Tool { get; private set; }
        public bool TurnsToolOver => hand == SpiritMove.DigUp;
        public bool Pushing => hand is SpiritMove.PlaceUp or SpiritMove.PlaceLevel or SpiritMove.PlaceDown;

        /// <summary>mask is the sheets' name of the mask. The seed keeps two players from burning alike.</summary>
        public SpiritPuppet(SpiritMotion motion, SpiritRig rig, string mask, int seed)
        {
            this.motion = motion;
            this.rig = rig;
            this.mask = mask;
            this.seed = seed;
            burn = seed;
            float[] still = { -20f, -11f, -2f, 8f, 17f };
            for (int i = 0; i < cloth.Length; i++)
                cloth[i].At = still[i];
        }

        public SpiritPose Pose { get; } = new();
        public SpiritMove Move { get; private set; } = SpiritMove.Idle;

        /// <summary>Flames of health, from 0 to 5. The fire burns lower as they go.</summary>
        public float Flames { get; set; } = 5f;

        /// <summary>Holds the move where it is, for somebody who waits in a gap. The coat and the fire go on.</summary>
        public bool Waits { get; set; }

        /// <summary>Whether a move that does not repeat has come to its end.</summary>
        public bool IsDone
        {
            get
            {
                SpiritClip clip = motion.Clip(Move, mask);
                return !clip.loop && time >= clip.seconds;
            }
        }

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

        /// <summary>Call for each picture of a dig or cut, and once for each accepted push.</summary>
        public void UseHand(SpiritMove move, string tool, double duration, double progress)
        {
            if (move != hand || duration <= 0 || fading > 0f)
            {
                previousStroke.CopyFrom(Pose);
                strokeAge = 0f;
            }
            hand = move;
            Tool = tool;
            working = true;
            fading = 0f;
            if (duration > 0)
                motion.SampleHand(move, duration, progress, stroke);
        }

        /// <summary>Being hit: the fire ducks for a moment.</summary>
        public void Hit()
        {
            struck = 0f;
            Play(SpiritMove.Hurt, restart: true);
        }

        /// <summary>Call when it turns round: the coat and the fire stay where they were, then swing after it.</summary>
        public void Turn()
        {
            Array.Reverse(cloth);
            for (int i = 0; i < cloth.Length; i++)
                cloth[i].Mirror();
            for (int i = 0; i < windAcross.Length; i++)
                windAcross[i].Mirror();
            for (int i = 0; i < bitCount; i++)
            {
                bits[i].X = -bits[i].X;
                bits[i].Across = -bits[i].Across;
            }
        }

        /// <summary>
        /// ahead is the speed towards where it faces, up the speed upwards, in units a second. roof is how high above
        /// the feet solid rock begins, in the units of the drawing, or 0 for open air.
        /// </summary>
        public void Update(float seconds, float ahead, float up, float roof = 0f, bool tethered = false)
        {
            if (!Waits)
                time += seconds;
            since += seconds;
            clock += seconds;
            SpiritFeel feel = motion.feel;

            motion.Clip(Move, mask).Sample(time, sampled);
            if (blending && since < feel.blendSeconds)
                mixed.Blend(from, sampled, Ease(since / feel.blendSeconds));
            else
                mixed.CopyFrom(sampled);
            if (over.HasValue)
                PutOnTop(seconds);
            if (hand.HasValue)
                MoveHand(seconds, tethered);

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

            Pose.CopyFrom(mixed);
            float flicker = 1f + 0.045f * MathF.Sin(clock * 17f) + 0.03f * MathF.Sin(clock * 29.3f);
            Pose.fire = mixed.fire * flicker * (1f - Math.Clamp(up * 0.012f, -0.22f, 0.22f));

            for (int i = 0; i < cloth.Length; i++)
                Pose.strips[i] = cloth[i].At;
            KeepTogether(Pose.strips);
            crawl = Math.Clamp(crawl + (Move == SpiritMove.Gap ? seconds : -seconds) / CrawlSeconds, 0f, 1f);
            for (int i = 0; i < cloth.Length; i++)
                Pose.strips[i] = SpiritPose.Mix(Pose.strips[i] * rig.Body.stripSpread, motion.gapStrips[i], crawl);

            burn += seconds;
            struck += seconds;
            Blow(seconds, ahead, up);
            Duck(seconds, roof);
            Shed(seconds);

            SpiritBurn fire = motion.fire;
            if (Pose.eyes == 0 && (burn + 1.3f * seed) % fire.blinkEvery < fire.blinkFor)
                Pose.eyes = Soft;
        }

        /// <summary>The wind of each tongue, and what it does by itself.</summary>
        private void Blow(float seconds, float ahead, float up)
        {
            SpiritBurn fire = motion.fire;
            for (int i = 0; i < rig.Tongues; i++)
            {
                windAcross[i].Follow(-ahead - fire.risen * Math.Max(0f, up), fire.beats[i], fire.loose[i], seconds);
                windDown[i].Follow(fire.falls * Math.Min(0f, up), fire.beats[i], fire.loose[i], seconds);
                float x = windAcross[i].At, y = windDown[i].At, much = MathF.Sqrt(x * x + y * y);
                flow[i].much = much / (much + fire.calm);
                flow[i].angle = MathF.Atan2(y - fire.rise, x) * 180f / MathF.PI;
                flow[i].stir = (int)MathF.Floor(burn * fire.stirs + fire.apart[i]) % SpiritRig.Stirs;
                flow[i].turn = fire.sway * MathF.Sin(burn * 2f * MathF.PI * fire.swayBeats[i] + i * 1.7f);
                flow[i].@long = 1f + fire.breath * MathF.Sin(burn * 13.1f + i * 2.1f)
                    + fire.breath * 0.6f * MathF.Sin(burn * 22.7f + i);
            }
        }

        /// <summary>Its height: health, a hit, a roof over it, and in a heal it draws in and then flares.</summary>
        private void Duck(float seconds, float roof)
        {
            SpiritBurn fire = motion.fire;
            float height = 0.45f + 0.55f * (Math.Clamp(Flames, 1f, 5f) - 1f) / Heal;
            high += (height - high) * Math.Min(1f, seconds / fire.health * 2.5f);
            float h = high * (Move == SpiritMove.Heal ? 1f + (Pose.fire - 1f) * 0.35f : 1f);

            float hipY = rig.Body.hip + Pose.lift - Pose.crouch, lean = Pose.lean * MathF.PI / 180f;
            float cx = MathF.Sin(lean) * rig.Body.body, cy = -hipY - MathF.Cos(lean) * rig.Body.body;

            double need = struck < fire.hitFor ? fire.hit * (1f - struck / fire.hitFor) : 0f;
            if (roof > 0f)
                for (; need < 1d; need += 0.1d)
                    if (rig.TopOf(Ducked(h, (float)need, tried), tried, Pose.head, cx, cy) + 3f <= roof)
                        break;
            float wanted = (float)Math.Min(1d, need);
            low = wanted > low ? Math.Min(wanted, low + seconds / fire.down) : Math.Max(wanted, low - seconds / fire.up);
            Pose.h = Ducked(h, low, Pose.burning);
        }

        // How far the fire has ducked, e from 0 to 1: writes its wind then into, and returns its height then.
        private float Ducked(float h, float e, SpiritPose.Fire[] into)
        {
            for (int i = 0; i < rig.Tongues; i++)
            {
                SpiritPose.Fire fire = flow[i];
                float to = ((fire.angle - 90f) % 360f + 360f) % 360f + 90f;
                fire.much += e * Math.Max(0f, 0.8f - fire.much);
                fire.angle = to + (186f - to) * e;
                into[i] = fire;
            }
            return h - e * Math.Max(0f, h - 0.45f);
        }

        /// <summary>Bits that tear off the tips. None at the last flames, and none while the fire is ducked.</summary>
        private void Shed(float seconds)
        {
            SpiritBurn fire = motion.fire;
            int left = 0;
            for (int i = 0; i < bitCount; i++)
            {
                Bit bit = bits[i];
                bit.Age += seconds;
                bit.X += bit.Across * seconds;
                bit.Y += bit.Down * seconds;
                if (bit.Age < fire.sparkFor)
                    bits[left++] = bit;
            }
            bitCount = left;

            nextSpark -= seconds;
            if (nextSpark <= 0f && Pose.h >= 0.6f && low <= 0.3f && bitCount < Math.Min(fire.sparks, bits.Length))
            {
                nextSpark = fire.sparkEvery;
                tipOf = (tipOf + 1) % Math.Min(3, rig.Tongues);
                SpiritRig.Tongue tongue = rig[tipOf];
                SpiritPose.Fire of = Pose.burning[tipOf];
                SpiritRig.Lie lie = SpiritRig.Leaning(tongue, Pose.h, of.much, of.angle - Pose.head, of.turn, of.@long);
                (float x, float y) = SpiritRig.Placed(lie, tongue, tongue.tip[0], tongue.tip[1]);
                bits[bitCount++] = new Bit
                {
                    X = x, Y = y, Turn = tongue.turn + lie.Turn + 90f,
                    Across = windAcross[tipOf].At * fire.sparkWind,
                    Down = windDown[tipOf].At * fire.sparkWind - fire.sparkUp,
                };
            }

            Pose.sparkCount = bitCount;
            for (int i = 0; i < bitCount; i++)
            {
                float old = bits[i].Age / fire.sparkFor;
                Pose.sparks[i] = new SpiritPose.Spark
                    { x = bits[i].X, y = bits[i].Y, size = 4.6f * (1f - old * old), turn = bits[i].Turn };
            }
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

        private void MoveHand(float seconds, bool tethered)
        {
            SpiritMove move = hand.Value;
            bool placing = Pushing;
            float share;
            if (placing)
            {
                float length = motion.Clip(move, mask).seconds;
                motion.SampleHand(move, 0, strokeAge / length, stroke);
                share = Math.Clamp((length - strokeAge) / FadeOutSeconds, 0f, 1f);
            }
            else
            {
                if (!working)
                    fading += seconds;
                share = 1f - Math.Min(1f, fading / FadeOutSeconds);
            }
            working = false;
            strokeAge += seconds;
            if (share <= 0f || Move == SpiritMove.Hurt)
            {
                hand = null;
                Tool = null;
                return;
            }
            // The back arm still holds the thread, or braces the player in a gap.
            bool oneArm = tethered || Move == SpiritMove.Gap || Move == SpiritMove.Swing;
            if (!placing && strokeAge < motion.feel.blendSeconds)
                top.Blend(previousStroke, stroke, Ease(strokeAge / motion.feel.blendSeconds));
            else
                top.CopyFrom(stroke);
            both.Blend(mixed, top, share);
            if (!oneArm)
            {
                mixed.lean = both.lean;
                mixed.head = both.head;
                if (Move == SpiritMove.Idle)
                    Array.Copy(both.legs, mixed.legs, mixed.legs.Length);
            }
            for (int i = oneArm ? 1 : 0; i < 2; i++)
            {
                mixed.arms[i * 2] = both.arms[i * 2];
                mixed.arms[i * 2 + 1] = both.arms[i * 2 + 1];
                mixed.hands[i] = both.hands[i];
                mixed.turned[i] = both.turned[i];
                mixed.turn[i] = both.turn[i];
            }
            mixed.armed = !placing && share >= 0.5f;
            mixed.weapon = top.armed ? top.weapon : stroke.weapon;
        }

        private void PutOnTop(float seconds)
        {
            SpiritClip clip = motion.Clip(over.Value, mask);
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
