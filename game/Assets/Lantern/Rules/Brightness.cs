using System;

namespace Lantern.Rules
{
    /// <summary>
    /// How bright a pixel of the lit picture is shown (docs/sandbox/look.md, "How bright a picture is shown", which is
    /// the only place that says it): the file's colour times this, as amounts of light, cut off at 1. LightPicture gives
    /// day and lamp; a shader does the same as this, and this is what it is held to.
    /// </summary>
    public static class Brightness
    {
        /// <summary>Full, for ground, what a player built of Blocks, things and Mobs, and for back walls.</summary>
        public const float ForBlocks = 1.25f, ForBackWalls = 0.9f;

        private static readonly (float R, float G, float B)
            bright = (0.79f, 0.86f, 0.92f), dim = (0.30f, 0.37f, 0.46f), lampLight = (1.21f, 0.97f, 0.73f),
            none = (0.066f, 0.116f, 0.143f), noneForBrown = (0.096f, 0.102f, 0.102f);

        // The shader takes the same linear colours as Of.
        public static (float R, float G, float B) Bright => bright;
        public static (float R, float G, float B) Lamp => lampLight;
        public static (float R, float G, float B) Unlit => none;
        public static (float R, float G, float B) UnlitBrown => noneForBrown;

        /// <summary>
        /// day and lamp: how strong each is at the place, 0 to 1. isBrown: silt, brass, timber, platforms, the boards of
        /// a house, furniture, plants, Mobs and Items on the ground. dimness is WorldClock.Dimness.
        /// </summary>
        public static (float Red, float Green, float Blue) Of(float day, float lamp, float full, bool isBrown, float dimness)
        {
            (float R, float G, float B) dark = isBrown ? noneForBrown : none;
            float From(float without, float colour, float strength) => without + (full * colour - without) * strength * strength;
            float Sky(float inBright, float inDim) => inBright + (inDim - inBright) * dimness;

            float dayRed = From(dark.R, Sky(bright.R, dim.R), day), lampRed = From(dark.R, lampLight.R, lamp);
            float dayGreen = From(dark.G, Sky(bright.G, dim.G), day), lampGreen = From(dark.G, lampLight.G, lamp);
            float dayBlue = From(dark.B, Sky(bright.B, dim.B), day), lampBlue = From(dark.B, lampLight.B, lamp);
            // The stronger light wins, softly, weighed by the green of the two.
            float ofDay = (float)Math.Pow(dayGreen, 4), ofLamp = (float)Math.Pow(lampGreen, 4);
            float share = ofLamp / (ofDay + ofLamp);
            return (dayRed + (lampRed - dayRed) * share, dayGreen + (lampGreen - dayGreen) * share,
                dayBlue + (lampBlue - dayBlue) * share);
        }
    }
}
