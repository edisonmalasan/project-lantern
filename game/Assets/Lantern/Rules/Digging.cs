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
        /// <summary>Firm, and nobody ever digs it.</summary>
        Shell
    }

    /// <summary>What a pick can dig, and how long it takes.</summary>
    public static class Digging
    {
        // docs/sandbox/gear-and-growing.md, section 2: Blocks a second for a pick of power 1 to 10.
        private static readonly float[] LooseSpeeds = { 3f, 3.5f, 4f, 4.5f, 5f, 5.5f, 6f, 6.5f, 7f, 8f };
        private static readonly float[] FirmSpeeds = { 1.5f, 1.75f, 2f, 2.5f, 3f, 3.5f, 4f, 4.5f, 5f, 6f };
        // Running is 9, and digging must never overtake it.
        private const float FastestDigging = 8.5f;
        // From this hardness on, a Block is slower to dig until the pick is stronger than the Block.
        private const int Hard = 3;

        public static Ground GroundOf(BlockKind kind) => kind switch
        {
            BlockKind.None => Ground.Air,
            BlockKind.Frame => Ground.Shell,
            BlockKind.Stone => Ground.Firm,
            BlockKind.Rubble => Ground.Loose,
            BlockKind.Silt => Ground.Loose,
            BlockKind.Timber => Ground.Firm,
            BlockKind.BrassOre => Ground.Firm,
            BlockKind.HardStone => Ground.Firm,
            BlockKind.ColdIronOre => Ground.Firm,
            BlockKind.HouseTimber => Ground.Firm,
            BlockKind.Brick => Ground.Firm,
            BlockKind.Glass => Ground.Firm,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "This Block has no place in the table.")
        };

        /// <summary>The power a pick needs for a natural Block of this kind, or null if no pick opens it.</summary>
        public static int? HardnessOf(BlockKind kind) => kind switch
        {
            BlockKind.None => null,
            BlockKind.Frame => null,
            BlockKind.Stone => 1,
            BlockKind.Rubble => 1,
            BlockKind.Silt => 1,
            BlockKind.Timber => 1,
            BlockKind.BrassOre => 1,
            BlockKind.HardStone => 3,
            BlockKind.ColdIronOre => 3,
            BlockKind.HouseTimber => 1,
            BlockKind.Brick => 1,
            BlockKind.Glass => 1,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "This Block has no hardness.")
        };

        /// <summary>
        /// How long a pick of this power works on one Block, or null if it never gets through. One swing cuts a whole
        /// column, so a tunnel grows by one Block in this time. faster is the sum of everything that makes digging
        /// faster, in percent; less than nothing counts as nothing.
        /// </summary>
        public static float? SecondsFor(Block block, int pick, int faster = 0)
        {
            if (!Opens(block, pick))
                return null;
            float[] speeds = GroundOf(block.Kind) == Ground.Loose ? LooseSpeeds : FirmSpeeds;
            float speed = speeds[Math.Min(pick, speeds.Length) - 1] * (100f + Math.Max(faster, 0)) / 100f;
            if (HardnessOf(block.Kind) is int hardness && hardness >= Hard && pick <= hardness)
                speed *= 2f / 3f;
            return 1f / Math.Min(speed, FastestDigging);
        }

        // What a player placed opens to any pick, so nobody is ever walled in and a mistake can be put right.
        private static bool Opens(Block block, int pick) =>
            HardnessOf(block.Kind) is int hardness && pick >= (block.IsPlaced ? 1 : hardness);

        /// <summary>
        /// Whether this player may dig there with a pick of this power. isProtected names Spots that must stay, such
        /// as those under a chest.
        /// </summary>
        public static Refusal MayDig(World world, Spot spot, int pick, Body player, Predicate<Spot> isProtected = null) =>
            !player.Reaches(spot) ? Refusal.TooFar
            : world[spot].Kind == BlockKind.Frame || isProtected != null && isProtected(spot) ? Refusal.Protected
            : world[spot].Kind == BlockKind.None ? Refusal.NothingThere
            : !Opens(world[spot], pick) ? Refusal.PickTooWeak
            : Refusal.None;
    }
}
