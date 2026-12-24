namespace Lantern.Rules
{
    public readonly struct ScreenArea
    {
        public readonly float X, Y, Width, Height;

        public ScreenArea(float x, float y, float width, float height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public float Right => X + Width;
        public float Bottom => Y + Height;
    }

    public readonly struct Picture
    {
        public const float BlocksUp = 14f;
        public readonly float X, Y, Width, Height, PixelsAcross, PixelsUp;

        public Picture(float x, float y, float width = BlocksUp * 1920f / 1080f, float height = BlocksUp,
            float pixelsAcross = 1920, float pixelsUp = 1080)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
            PixelsAcross = pixelsAcross;
            PixelsUp = pixelsUp;
        }

        public float PixelX(float x) => throw new System.NotImplementedException();
        public float PixelY(float y) => throw new System.NotImplementedException();
    }
}
