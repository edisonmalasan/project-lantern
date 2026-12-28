namespace Lantern.Rules
{
    /// <summary>What a Mob needs to know of one player to look for them.</summary>
    public readonly struct SeenPlayer
    {
        /// <summary>Any number that tells players apart.</summary>
        public readonly int Id;
        public readonly Body Body;
        public readonly int Light, MostLight;
        public readonly bool IsHealing, FacesRight;
        /// <summary>A fallen player is no target, and their Light does not count.</summary>
        public readonly bool HasFallen, Fused;

        public SeenPlayer(int id, Body body, int light, int mostLight, bool isHealing, bool facesRight, bool hasFallen, bool fused = false)
        {
            Id = id;
            Body = body;
            Light = light;
            MostLight = mostLight;
            IsHealing = isHealing;
            FacesRight = facesRight;
            HasFallen = hasFallen;
            Fused = fused;
        }
    }

    internal static class MobSight
    {
        /// <summary>Whether nothing solid lies between. A Platform hides nothing.</summary>
        public static bool IsClear(World world, float fromX, float fromY, float toX, float toY) =>
            CellCast.First(world, fromX, fromY, toX, toY, 0, platformsStop: false) == null;

        /// <summary>Whether the middle of a body is so near, along a free line.</summary>
        public static bool Sees(World world, float fromX, float fromY, Body body, float far) =>
            (body.X - fromX) * (body.X - fromX) + (body.Y - fromY) * (body.Y - fromY) <= far * far
            && IsClear(world, fromX, fromY, body.X, body.Y);
    }
}
