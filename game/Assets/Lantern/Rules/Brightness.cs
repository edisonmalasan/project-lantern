namespace Lantern.Rules
{
    public static class Brightness
    {
        public const float Ground = 0, BackWall = 0;

        public static (float Red, float Green, float Blue) Of(float day, float lamp, float full, bool isBrown, float dimness) => default;
    }
}
