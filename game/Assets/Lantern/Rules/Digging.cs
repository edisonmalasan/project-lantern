using System;

namespace Lantern.Rules
{
    /// <summary>What a Block is to a pick and to the Tether.</summary>
    public enum Ground
    {
        /// <summary>Nothing there.</summary>
        Air,
        /// <summary>Easy to dig, but no thread holds on it.</summary>
        Loose,
        Firm,
        /// <summary>Firm, and only a pick of stage 3 digs it.</summary>
        Hard,
        /// <summary>Firm, and nobody ever digs it.</summary>
        Shell
    }

    /// <summary>What a pick can dig, and how long it takes.</summary>
    public static class Digging
    {
        public static Ground GroundOf(BlockKind kind) => kind switch
        {
            BlockKind.None => Ground.Air,
            BlockKind.Frame => Ground.Shell,
            BlockKind.Stone => Ground.Firm,
            BlockKind.Rubble => Ground.Loose,
            BlockKind.Silt => Ground.Loose,
            BlockKind.Timber => Ground.Firm,
            BlockKind.BrassOre => Ground.Firm,
            BlockKind.HardStone => Ground.Hard,
            BlockKind.ColdIronOre => Ground.Hard,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "This Block has no place in the table.")
        };

        /// <summary>
        /// How long a pick of this stage works on one Block, or null if it never gets through. One swing cuts a whole
        /// column, so a tunnel grows by one Block in this time.
        /// </summary>
        public static float? SecondsFor(BlockKind kind, int pick)
        {
            float speed = BlocksASecond(GroundOf(kind), pick);
            return speed > 0f ? 1f / speed : (float?)null;
        }

        /// <summary>Whether this player may dig there. isProtected names Spots that must stay, such as those under a chest.</summary>
        public static Refusal MayDig(World world, Spot spot, int pick, Body player, Predicate<Spot> isProtected = null) =>
            !player.Reaches(spot) ? Refusal.TooFar
            : world[spot].Kind == BlockKind.Frame || isProtected != null && isProtected(spot) ? Refusal.Protected
            : world[spot].Kind == BlockKind.None ? Refusal.NothingThere
            : SecondsFor(world[spot].Kind, pick) == null ? Refusal.PickTooWeak
            : Refusal.None;

        // docs/sandbox/weapons-and-rarity.md, section 5. The speeds in hard ground are our own guess.
        private static float BlocksASecond(Ground ground, int pick) => ground switch
        {
            Ground.Loose => pick >= 7 ? 6f : pick >= 5 ? 5f : pick >= 3 ? 4f : pick >= 1 ? 3f : 0f,
            Ground.Firm => pick >= 7 ? 4f : pick >= 5 ? 3f : pick >= 3 ? 2f : pick >= 1 ? 1.5f : 0f,
            Ground.Hard => pick >= 7 ? 3f : pick >= 5 ? 2f : pick >= 3 ? 1.5f : 0f,
            _ => 0f
        };
    }
}
