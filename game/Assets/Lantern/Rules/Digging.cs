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

        /// <summary>Added digging speed in percent from wearing Dirty Fingernails on loose ground and soil.</summary>
        public const int FingernailsFaster = 25;

        public static Ground GroundOf(BlockKind kind) => BlockType.Of(kind).Ground;

        /// <summary>The power a pick needs for a natural Block of this kind, or null if no pick opens it.</summary>
        public static int? HardnessOf(BlockKind kind) => BlockType.Of(kind).Hardness;

        /// <summary>Whether Dirty Fingernails speeds up digging this kind of Block, natural or placed.</summary>
        public static bool CountsForFingernails(BlockKind kind) =>
            kind is BlockKind.Rubble or BlockKind.Silt or BlockKind.Snow or BlockKind.Sand or BlockKind.PackedSand
                or BlockKind.MeadowSoil or BlockKind.FrozenSoil;

        /// <summary>Total percentage faster for this bag and Block, adding Dirty Fingernails once when eligible.</summary>
        public static int Faster(Bag bag, BlockKind kind, int extraFaster = 0)
        {
            int bonus = CountsForFingernails(kind) && bag != null && bag.IsWearing(ItemKind.DirtyFingernails) ? FingernailsFaster : 0;
            return Math.Min(100 - bonus, Math.Max(0, extraFaster)) + bonus;
        }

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
            : GroundOf(world[spot].Kind) == Ground.Shell || isProtected != null && isProtected(spot) ? Refusal.Protected
            : world[spot].Kind == BlockKind.None ? Refusal.NothingThere
            : !Opens(world[spot], pick) ? Refusal.PickTooWeak
            : Refusal.None;
    }
}
