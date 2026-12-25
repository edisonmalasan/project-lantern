using System;

namespace Lantern.Rules
{
    /// <summary>What a hammer takes down, and how fast: docs/sandbox/ticket-back-walls.md, 4.</summary>
    public static class WallDigging
    {
        /// <summary>One swing takes a column of this height.</summary>
        public const int MostInASwing = 2;

        /// <summary>
        /// How long one swing takes, or null without a hammer: 3 swings a second, and with a better hammer twice as many.
        /// Nothing makes it faster.
        /// </summary>
        public static float? SecondsFor(int hammer) => hammer < 1 ? (float?)null : hammer < 2 ? 1f / 3f : 1f / 6f;

        /// <summary>
        /// Whether this player may take down the back wall there with a hammer of this power. isProtected names Spots whose
        /// back must stay as it is: WorldObjects.NeedsWall.
        /// </summary>
        public static Refusal MayBreak(World world, Spot spot, int hammer, Body player, Predicate<Spot> isProtected = null) =>
            !player.Reaches(spot) ? Refusal.TooFar
            : !WallPlacing.IsInside(world, spot) || isProtected != null && isProtected(spot) ? Refusal.Protected
            : world[spot].Kind != BlockKind.None ? Refusal.Taken
            : world[spot].Wall == WallKind.None ? Refusal.NothingThere
            : SecondsFor(hammer) == null ? Refusal.PickTooWeak
            : Refusal.None;
    }
}
