namespace Lantern.Rules
{
    /// <summary>A rectangle on the screen, in pixels of the picture's surface: x to the right, y down from the top.</summary>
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

    /// <summary>
    /// What one player sees: where its middle is in the World, how many Blocks it shows and how many pixels its
    /// surface has. The standard one is 14 Blocks high on 1920 x 1080; a squarer window shows fewer Blocks across on a
    /// higher surface, so the caller says what it has.
    /// </summary>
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

        public float PixelX(float x) => PixelsAcross / 2 + (x - X) * (PixelsAcross / Width);

        /// <summary>From the top, though the World counts from the bottom.</summary>
        public float PixelY(float y) => PixelsUp / 2 - (y - Y) * (PixelsUp / Height);

        public bool Shows(float x, float y) => System.Math.Abs(x - X) <= Width / 2 && System.Math.Abs(y - Y) <= Height / 2;

        /// <summary>Whether any part of the body is in it.</summary>
        public bool Shows(Body body) =>
            System.Math.Abs(body.X - X) < (Width + body.Width) / 2 && System.Math.Abs(body.Y - Y) < (Height + body.Height) / 2;
    }
}
