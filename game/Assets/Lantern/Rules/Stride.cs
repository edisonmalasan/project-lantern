using System;

namespace Lantern.Rules
{
    /// <summary>The step behind the third swing.</summary>
    public static class Stride
    {
        public const float Length = 0f, Seconds = 0f, BeforeAnEdge = 0f;

        /// <summary>Where the middle of the body is across after the step.</summary>
        public static float End(World world, Body body, bool right, bool grounded) => throw new NotImplementedException();
    }
}
