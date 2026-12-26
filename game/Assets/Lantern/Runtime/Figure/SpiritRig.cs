using System;

namespace Lantern
{
    /// <summary>
    /// How one player's parts join: the coat, legs and arms are the mask's, the fire behind it is the flame's. The
    /// numbers come from the sheets in Resources/Figures, made by docs/design-system/tools/build-parts.mjs. It gives
    /// the same numbers as place and placeGhost in docs/design-system/art/mask-rig.js.
    ///
    /// Places are in the units of the drawing: 100 to a unit in Unity before the root's scale, from the feet, up is
    /// negative, turns are clockwise.
    /// </summary>
    public sealed class SpiritRig
    {
        [Serializable]
        public sealed class Part
        {
            public string name;
            /// <summary>In pixels, from the picture's top left corner.</summary>
            public int x, y, width, height;
            /// <summary>Where it turns, in pixels from its own top left corner.</summary>
            public float hingeX, hingeY;
        }

        [Serializable]
        public sealed class Joints
        {
            public float hip, body, arm, thigh, shin, stripWidth, stripGap, stripSpread, chest, ghostHeight;
            public float[] stripLength, ember;
        }

        [Serializable]
        public sealed class Outline
        {
            /// <summary>The corners, as x, y, x, y, in the head's own places.</summary>
            public float[] points;
        }

        /// <summary>One tongue of a fire: a drawing that is only turned and stretched round its root.</summary>
        [Serializable]
        public sealed class Tongue
        {
            public float fromX, fromY, turn, @long, spread, beats, loose;
            public float[] tip;
            /// <summary>One for each of the drawings that take turns.</summary>
            public Outline[] outlines;
        }

        /// <summary>What a .json beside a sheet holds. A body or face sheet has rig, a fire sheet has tongues.</summary>
        [Serializable]
        public sealed class Sheet
        {
            public string name;
            public int pixelsPerUnit, width, height;
            public Joints rig;
            public Tongue[] tongues;
            public Part[] parts;
        }

        /// <summary>Where one part goes.</summary>
        public struct Place
        {
            public string Part;
            public float X, Y, Turn, ScaleX, ScaleY, Alpha;
            /// <summary>Part of the fire: drawn behind everything that matters, also behind other players.</summary>
            public bool Flame;
        }

        /// <summary>The most parts a pose can need, and how many of them can be fire.</summary>
        public const int Most = 38, MostFlame = 13;
        public const int MostTongues = 4, MostSparks = 3, Stirs = 3;

        // How strong the soft light round the head is, and a spark's size in its drawing.
        private const float Shine = 0.3f, SparkSize = 4.4f;
        // How much of a tongue is hidden behind the mask, and how far the wind can turn one.
        private const float Behind = 23f, WindTurns = 0.8f;
        private const float BoxHalf = 50f, BoxHigh = 100f, ThreadSteps = 4f;
        private const int Grip = 2;

        private static readonly string[] Strips = { "strip0", "strip1", "strip2", "strip3", "strip4" };
        private static readonly string[] Eyes = { "eyes-open", "eyes-fierce", "eyes-soft", "eyes-hurt", "eyes-wide" };
        private static readonly string[] Hands = { "hand-open", "hand-pinch", "hand-grip" };
        private static readonly string[] SmokeLines = { "smoke-line0", "smoke-line1", "smoke-line2" };
        private static readonly string[] Smoke = { "smoke0", "smoke1", "smoke2" };
        private static readonly string[,] Lines = Named("line"), Fills = Named("fire");

        private readonly Joints joints;
        private readonly Tongue[] tongues;

        public SpiritRig(Joints joints, Tongue[] tongues)
        {
            this.joints = joints;
            this.tongues = tongues;
        }

        public Joints Body => joints;
        public int Tongues => Math.Min(tongues.Length, MostTongues);
        public Tongue this[int tongue] => tongues[tongue];

        private struct Arm
        {
            public (float x, float y) From, Elbow, End;
        }

        /// <summary>Writes where every part goes, from back to front, and returns how many there are.</summary>
        public int Arrange(SpiritPose pose, Place[] places)
        {
            var put = new Putter(places);
            (float hipY, (float x, float y) collar, _, Arm back, Arm front) = Join(pose);

            (float x, float y) glow = Within(collar, pose.head, -4f, -34f);
            put.Flame("glow", glow.x, glow.y, 0f, 1f, 1f, Shine);
            Burn(ref put, pose, pose.h, collar, pose.head, sparks: true);

            Strip(ref put, pose, collar, 0);
            Strip(ref put, pose, collar, 4);
            for (int i = 0; i < 2; i++)
            {
                float x = i == 0 ? -3f : 4f;
                (float x, float y) knee = At(x, hipY, pose.legs[i * 3], joints.thigh);
                (float x, float y) foot = At(knee.x, knee.y, pose.legs[i * 3 + 1], joints.shin);
                put.Body("thigh", x, hipY, -pose.legs[i * 3]);
                put.Body("shin", knee.x, knee.y, -pose.legs[i * 3 + 1]);
                put.Body("foot", foot.x, foot.y, pose.legs[i * 3 + 2]);
            }
            put.Body("torso", 0f, hipY, pose.lean);
            Strip(ref put, pose, collar, 1);
            Strip(ref put, pose, collar, 3);
            Strip(ref put, pose, collar, 2);

            Hand(ref put, pose, back, 0);
            if (pose.armed)
                put.Body("weapon", front.End.x, front.End.y, 90f - pose.weapon);
            Hand(ref put, pose, front, 1);
            put.Body("cowl", collar.x, collar.y, pose.lean * 0.92f);
            put.Body("neck", collar.x, collar.y, pose.head);
            put.Body("mask", collar.x, collar.y, pose.head);
            put.Body(Eyes[pose.eyes], collar.x, collar.y, pose.head);
            return put.Count;
        }

        /// <summary>
        /// The same for a Ghost: its mask with the fire out, an ember behind it, and smoke where the body and the fire
        /// were. revive runs from 0 to 1: the fire burns up from the mask outwards and the eyes light last.
        /// </summary>
        public int ArrangeGhost(SpiritPose pose, float revive, float clock, Place[] places)
        {
            var put = new Putter(places);
            (float x, float y) collar = (0f, -joints.ghostHeight);
            float turn = pose.head;

            put.Body("haze", 0f, collar.y - 20f, 0f, 1f, 1f, 0.2f * (1f - revive));
            // The three in the middle of the coat blow the smoke.
            for (int kind = 0; kind < 2; kind++)
                foreach (int i in SmokeOrder)
                    put.Body(kind == 0 ? SmokeLines[i] : Smoke[i], (i - 1) * 7f, collar.y - 4f, -pose.strips[i + 1],
                        1f, 1f, 1f - 0.35f * revive);
            if (revive < 1f)
            {
                put.Body("steam-line", collar.x, collar.y, turn, 1f, 1f, 1f - revive);
                put.Body("steam", collar.x, collar.y, turn, 1f, 1f, 1f - revive);
            }
            if (revive > 0f)
                Burn(ref put, pose, revive, collar, turn, sparks: false);

            (float x, float y) ember = Within(collar, turn, joints.ember[0], joints.ember[1]);
            float size = EmberSize(revive, clock);
            put.Body("glow", ember.x, ember.y, 0f, 0.28f * size, 0.28f * size, 0.55f);
            put.Body("ember", ember.x, ember.y, turn, size, size);
            if (revive < 1f)
            {
                put.Body("ghost-mask", collar.x, collar.y, turn);
                put.Body("ghost-eyes", collar.x, collar.y, turn, 1f, 1f, 0.45f + 0.55f * revive);
            }
            else
            {
                put.Body("mask", collar.x, collar.y, turn);
                put.Body("eyes-open", collar.x, collar.y, turn);
            }
            return put.Count;
        }

        private static readonly int[] SmokeOrder = { 0, 2, 1 };

        private static float EmberSize(float revive, float clock) =>
            (1f + 1.4f * revive) * (1f + 0.08f * MathF.Sin(clock * 6.28f));

        /// <summary>The middle of the hand that holds no weapon: where this player's own thread begins.</summary>
        public (float x, float y) HandAt(SpiritPose pose) => Join(pose).back.End;

        public (float x, float y) FrontShoulderAt(SpiritPose pose) => Join(pose).front.From;

        /// <summary>The chest: where a friend's thread takes hold.</summary>
        public (float x, float y) HeartAt(SpiritPose pose) => Join(pose).chest;

        /// <summary>A Ghost's ember: both its own thread and a friend's join there.</summary>
        public (float x, float y) EmberAt(SpiritPose pose) =>
            Within((0f, -joints.ghostHeight), pose.head, joints.ember[0], joints.ember[1]);

        /// <summary>
        /// Where the drawn thread starts: at the hand, unless the hand is in something solid, or something solid lies
        /// between the middle of the box that can be hit and the hand. Then where that line leaves the box.
        /// </summary>
        public static (float x, float y) ThreadFrom((float x, float y) hand, Func<float, float, bool> solid)
        {
            const float Middle = -BoxHigh / 2f;
            float dx = hand.x, dy = hand.y - Middle, far = MathF.Sqrt(dx * dx + dy * dy);
            // The hand itself first: steps along the line can miss its tip.
            bool cut = solid(hand.x, hand.y);
            for (float s = 0f; s <= far && !cut; s += ThreadSteps)
                cut = solid(dx * s / far, Middle + dy * s / far);
            if (!cut && far > 0f)
                return hand;

            float share = Math.Min(1f, Math.Min(BoxHalf / Math.Abs(dx != 0f ? dx : 1e-9f),
                BoxHigh / 2f / Math.Abs(dy != 0f ? dy : 1e-9f)));
            return (dx * share, Middle + dy * share);
        }

        /// <summary>
        /// How high above the feet the fire reaches, with the collar at (cx, cy) and the head turned by head. The wind
        /// of each tongue is given as much and angle, turned as the head sees it.
        /// </summary>
        public float TopOf(float h, SpiritPose.Fire[] fire, float head, float cx, float cy)
        {
            float angle = head * MathF.PI / 180f, s = MathF.Sin(angle), c = MathF.Cos(angle), top = -1e9f;
            for (int i = 0; i < Tongues; i++)
            {
                Lie lie = Leaning(tongues[i], h, fire[i].much, fire[i].angle - head, fire[i].turn, fire[i].@long);
                float[] points = tongues[i].outlines[fire[i].stir].points;
                for (int p = 0; p < points.Length; p += 2)
                {
                    (float x, float y) at = Placed(lie, tongues[i], points[p], points[p + 1]);
                    top = Math.Max(top, -(cy + at.x * s + at.y * c));
                }
            }
            return top;
        }

        /// <summary>How high the fire reaches in this pose at full health in calm air.</summary>
        public float FullHeight(SpiritPose pose)
        {
            var calm = new SpiritPose.Fire[MostTongues];
            for (int i = 0; i < calm.Length; i++)
                calm[i].@long = 1f;
            (float x, float y) collar = Join(pose).collar;
            return TopOf(1f, calm, pose.head, collar.x, collar.y);
        }

        /// <summary>How a tongue lies: where its drawing points, and how long and wide it is stretched.</summary>
        public struct Lie
        {
            public float Turn, Long, Wide;
        }

        /// <summary>
        /// h runs from 1 at full health to 0.45. What stands out behind the mask shortens by that much. The wind turns
        /// it: much from 0 to 1, angle where to, 180 straight back and -90 up.
        /// </summary>
        public static Lie Leaning(Tongue tongue, float h, float much, float angle, float turn, float stretch)
        {
            if (much != 0f)
                turn += (Round(angle + tongue.spread) - Round(tongue.turn)) * much * WindTurns;
            float length = (Behind + (tongue.@long - Behind) * h) / tongue.@long * stretch;
            return new Lie { Turn = turn, Long = length, Wide = 0.5f + 0.5f * Math.Min(1f, length) };
        }

        // The same angle written from -90, straight up, so that fire never turns round under the chin.
        private static float Round(float degrees) => ((degrees - 90f) % 360f + 360f) % 360f;

        /// <summary>Where a point of a tongue's drawing comes to lie, in the head's own places.</summary>
        public static (float x, float y) Placed(Lie lie, Tongue tongue, float x, float y)
        {
            float back = -tongue.turn * MathF.PI / 180f, c = MathF.Cos(back), s = MathF.Sin(back);
            float u = x - tongue.fromX, v = y - tongue.fromY;
            return Within((tongue.fromX, tongue.fromY), tongue.turn + lie.Turn,
                (u * c - v * s) * lie.Long, (u * s + v * c) * lie.Wide);
        }

        private void Burn(ref Putter put, SpiritPose pose, float h, (float x, float y) collar, float turn, bool sparks)
        {
            if (sparks)
                for (int i = 0; i < pose.sparkCount; i++)
                {
                    SpiritPose.Spark spark = pose.sparks[i];
                    (float x, float y) at = Within(collar, turn, spark.x, spark.y);
                    put.Flame("spark", at.x, at.y, turn + spark.turn, spark.size / SparkSize, spark.size / SparkSize);
                }

            // All dark outlines first, so that the tongues become one fire.
            int many = Tongues;
            for (int i = 0; i < many; i++)
                Flame(ref put, Lines, i, pose, h, collar, turn);
            for (int i = many - 1; i >= 0; i--)
                Flame(ref put, Fills, i, pose, h, collar, turn);

            float size = h < 1f ? 0.72f + 0.28f * h : 1f;
            (float x, float y) core = Within(collar, turn, 1f - size, -24f + 24f * size);
            put.Flame("core", core.x, core.y, turn, size, size);
        }

        private void Flame(ref Putter put, string[,] names, int i, SpiritPose pose, float h, (float x, float y) collar,
            float turn)
        {
            SpiritPose.Fire fire = pose.burning[i];
            Tongue tongue = tongues[i];
            Lie lie = Leaning(tongue, h, fire.much, fire.angle - turn, fire.turn, fire.@long);
            (float x, float y) at = Within(collar, turn, tongue.fromX, tongue.fromY);
            put.Flame(names[i, fire.stir], at.x, at.y, turn + tongue.turn + lie.Turn, lie.Long, lie.Wide);
        }

        private void Strip(ref Putter put, SpiritPose pose, (float x, float y) collar, int i) =>
            put.Body(Strips[i], collar.x + (i - 2) * joints.stripGap, collar.y + 4f, -pose.strips[i]);

        private static void Hand(ref Putter put, SpiritPose pose, Arm arm, int i)
        {
            float upper = pose.arms[i * 2], lower = pose.arms[i * 2 + 1];
            int kind = pose.hands[i];
            float turn = pose.turned[i] ? pose.turn[i]
                : kind == Grip && i == 1 && pose.armed ? 90f - pose.weapon
                : 90f - lower;
            put.Body("upperarm", arm.From.x, arm.From.y, -upper);
            put.Body("forearm", arm.Elbow.x, arm.Elbow.y, -lower);
            put.Body("glow", arm.End.x, arm.End.y, 0f, 19f / 92f, 19f / 92f, 0.75f * Shine / 0.3f);
            put.Body(Hands[kind], arm.End.x, arm.End.y, turn);
        }

        private (float hipY, (float x, float y) collar, (float x, float y) chest, Arm back, Arm front) Join(
            SpiritPose pose)
        {
            float hipY = -(joints.hip + pose.lift - pose.crouch), up = 180f - pose.lean;
            (float x, float y) collar = At(0f, hipY, up, joints.body);
            (float x, float y) chest = At(0f, hipY, up, joints.chest);
            (float x, float y) shoulder = At(0f, hipY, up, joints.body - 7f);

            Arm Reach(int i)
            {
                (float x, float y) from = (shoulder.x + (i == 0 ? -4f : 5f), shoulder.y);
                (float x, float y) elbow = At(from.x, from.y, pose.arms[i * 2], joints.arm);
                return new Arm { From = from, Elbow = elbow, End = At(elbow.x, elbow.y, pose.arms[i * 2 + 1], joints.arm) };
            }

            return (hipY, collar, chest, Reach(0), Reach(1));
        }

        private struct Putter
        {
            private readonly Place[] places;
            public int Count;

            public Putter(Place[] places)
            {
                this.places = places;
                Count = 0;
            }

            public void Body(string part, float x, float y, float turn, float scaleX = 1f, float scaleY = 1f,
                float alpha = 1f) =>
                places[Count++] = new Place
                    { Part = part, X = x, Y = y, Turn = turn, ScaleX = scaleX, ScaleY = scaleY, Alpha = alpha };

            public void Flame(string part, float x, float y, float turn, float scaleX = 1f, float scaleY = 1f,
                float alpha = 1f)
            {
                Body(part, x, y, turn, scaleX, scaleY, alpha);
                places[Count - 1].Flame = true;
            }
        }

        private static string[,] Named(string kind)
        {
            var names = new string[MostTongues, Stirs];
            for (int i = 0; i < MostTongues; i++)
                for (int stir = 0; stir < Stirs; stir++)
                    names[i, stir] = kind + i + "-" + stir;
            return names;
        }

        private static (float x, float y) At(float x, float y, float degrees, float length)
        {
            float turn = degrees * MathF.PI / 180f;
            return (x + MathF.Sin(turn) * length, y + MathF.Cos(turn) * length);
        }

        private static (float x, float y) Within((float x, float y) origin, float degrees, float x, float y)
        {
            float turn = degrees * MathF.PI / 180f, c = MathF.Cos(turn), s = MathF.Sin(turn);
            return (origin.x + x * c - y * s, origin.y + x * s + y * c);
        }
    }
}
