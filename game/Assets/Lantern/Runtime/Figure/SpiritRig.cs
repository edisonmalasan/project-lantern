using System;

namespace Lantern
{
    /// <summary>
    /// The parts of one Lantern Spirit: where each lies in its picture and how they join. Read from wick.json and the
    /// others, made by docs/design-system/tools/build-parts.mjs.
    /// </summary>
    [Serializable]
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
            public float hip, body, arm, thigh, shin, stripWidth, stripGap, stripSpread, cowl;
            public float lampSwing, looseSwing, flameSize, flameHeight, flameMost;
            public float[] stripLength, heart, lampAt, looseAt, flameAt;
        }

        /// <summary>Where one part goes. Units are 100 to a unit in Unity, up is negative, turns are clockwise.</summary>
        public struct Place
        {
            public string Part;
            public float X, Y, Turn, ScaleX, ScaleY, Alpha;
        }

        /// <summary>The most parts a pose can need.</summary>
        public const int Most = 26;

        // How high a Ghost's lamp floats above where its feet were.
        private const float GhostHeight = 66f;

        private static readonly string[] Strips = { "strip0", "strip1", "strip2", "strip3", "strip4" };
        private static readonly string[] Smoke = { "smoke0", "smoke1", "smoke2" };
        private static readonly string[] Eyes = { "eyes-open", "eyes-fierce", "eyes-soft", "eyes-hurt", "eyes-wide" };

        public string name;
        public int pixelsPerUnit, width, height;
        public Joints rig;
        public Part[] parts;

        /// <summary>
        /// Writes where every part goes, from back to front, and returns how many there are.
        /// It gives the same numbers as place in docs/design-system/art/lantern-rig.js.
        /// </summary>
        public int Arrange(SpiritPose pose, Place[] places)
        {
            int count = 0;
            float hipY = -(rig.hip + pose.lift - pose.crouch);
            (float x, float y) collar = At(0f, hipY, 180f - pose.lean, rig.body);
            (float x, float y) shoulder = At(0f, hipY, 180f - pose.lean, rig.body - 7f);

            void Put(string part, float x, float y, float turn, float scaleX = 1f, float scaleY = 1f, float alpha = 1f) =>
                places[count++] = new Place { Part = part, X = x, Y = y, Turn = turn, ScaleX = scaleX, ScaleY = scaleY, Alpha = alpha };

            void Strip(int i) => Put(Strips[i], collar.x + (i - 2) * rig.stripGap, collar.y + 4f, -pose.strips[i] * rig.stripSpread);

            (float x, float y) Limb(string upper, string lower, float x, float y, float first, float second, float upperLength, float lowerLength)
            {
                (float x, float y) joint = At(x, y, first, upperLength);
                Put(upper, x, y, -first);
                Put(lower, joint.x, joint.y, -second);
                return At(joint.x, joint.y, second, lowerLength);
            }

            (float x, float y) heart = Within(collar, pose.head, rig.heart[0], rig.heart[1]);
            float glow = 0.8f + pose.flameHeight * 0.2f;
            Put("glow", heart.x, heart.y, 0f, glow, glow, 0.34f);
            Limb("upperarm", "forearm", shoulder.x - 4f, shoulder.y, pose.arms[0], pose.arms[1], rig.arm, rig.arm);
            Strip(0);
            Strip(4);
            for (int i = 0; i < 2; i++)
            {
                (float x, float y) foot = Limb("thigh", "shin", i == 0 ? -3f : 4f, hipY, pose.legs[i * 3], pose.legs[i * 3 + 1], rig.thigh, rig.shin);
                Put("foot", foot.x, foot.y, pose.legs[i * 3 + 2]);
            }
            Put("torso", 0f, hipY, pose.lean);
            Strip(1);
            Strip(3);
            Strip(2);

            // The weapon is behind the arm that holds it.
            int slot = count;
            if (pose.armed)
                count++;
            (float x, float y) hand = Limb("upperarm", "forearm", shoulder.x + 5f, shoulder.y, pose.arms[2], pose.arms[3], rig.arm, rig.arm);
            if (pose.armed)
                places[slot] = new Place { Part = "weapon", X = hand.x, Y = hand.y, Turn = 90f - pose.weapon, ScaleX = 1f, ScaleY = 1f, Alpha = 1f };

            Put("cowl", collar.x, collar.y, pose.lean * 0.92f);
            if (rig.lampSwing != 0f)
                Put("hood", collar.x, collar.y, pose.head);
            (float x, float y) lamp = Within(collar, pose.head, rig.lampAt[0], rig.lampAt[1]);
            float turn = pose.head + pose.ring * rig.lampSwing;
            Put("glass", lamp.x, lamp.y, turn);

            // The flame is one picture. Its height stretches it and its lean turns it; the eyes are never stretched.
            (float x, float y) root = Within(lamp, turn, rig.flameAt[0], rig.flameAt[1]);
            float tall = Math.Min(pose.flameHeight, rig.flameMost) * rig.flameHeight;
            Put("flame", root.x, root.y, turn + MathF.Atan2(pose.flameTilt, 32f) * 180f / MathF.PI, 1f, tall);
            (float x, float y) eyes = Within(root, turn, 2.6f * rig.flameSize, -11.5f * rig.flameSize);
            Put(Eyes[pose.eyes], eyes.x, eyes.y, turn);
            Put("front", lamp.x, lamp.y, turn);
            if (rig.looseSwing != 0f)
            {
                (float x, float y) loose = Within(collar, pose.head, rig.looseAt[0], rig.looseAt[1]);
                Put("loose", loose.x, loose.y, pose.head + pose.ring * rig.looseSwing);
            }
            return count;
        }

        /// <summary>
        /// The same for a Ghost: its lamp without the flame, an ember that grows as a friend revives it (0 to 1), and
        /// smoke where the body was. The ember is last. It gives the same numbers as placeGhost in lantern-rig.js.
        /// </summary>
        public int ArrangeGhost(SpiritPose pose, float revive, float clock, Place[] places)
        {
            int count = 0;
            (float x, float y) collar = (0f, -GhostHeight);

            void Put(string part, float x, float y, float turn, float scaleX = 1f, float scaleY = 1f, float alpha = 1f) =>
                places[count++] = new Place { Part = part, X = x, Y = y, Turn = turn, ScaleX = scaleX, ScaleY = scaleY, Alpha = alpha };

            void Tongue(int i) => Put(Smoke[i], (i - 1) * 7f, collar.y, -pose.strips[i + 1]);

            // Bright enough to be found at a glance, also in front of a dark pillar: a friend has to reach it.
            Put("haze", 0f, collar.y - 8f, 0f, 0.75f);
            Tongue(0);
            Tongue(2);
            Tongue(1);
            if (rig.lampSwing != 0f)
                Put("ghost-hood", 0f, collar.y, pose.head);
            (float x, float y) lamp = Within(collar, pose.head, rig.lampAt[0], rig.lampAt[1]);
            Put("ghost-lamp", lamp.x, lamp.y, pose.head + pose.ring * rig.lampSwing);
            if (rig.looseSwing != 0f)
            {
                (float x, float y) loose = Within(collar, pose.head, rig.looseAt[0], rig.looseAt[1]);
                Put("loose", loose.x, loose.y, pose.head + pose.ring * rig.looseSwing, alpha: 0.82f);
            }
            Put("rim", 0f, collar.y, pose.head);

            (float x, float y) ember = Within(collar, pose.head, rig.heart[0], rig.heart[1] + 12f);
            float size = (0.92f + 0.08f * MathF.Sin(clock * 2.6f)) * (2f + 0.8f * revive);
            Put("wisp", ember.x, ember.y, pose.head, MathF.Sin(clock * 1.3f));
            Put("ember", ember.x, ember.y, pose.head, size, size);
            return count;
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
