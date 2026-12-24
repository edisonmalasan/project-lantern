using System;

namespace Lantern.Rules
{
    /// <summary>
    /// How close a thing is to striking midnight: docs/sandbox/weapons-and-rarity.md, section 3. It never means bigger
    /// numbers.
    /// </summary>
    public enum Rarity
    {
        Quiet = 1,
        Ticking = 2,
        Chiming = 3,
        Striking = 4,
        Midnight = 5,
        PastMidnight = 6
    }

    /// <summary>The frame round a thing in the bag. A player who sees no colours reads all six.</summary>
    public enum RarityFrame
    {
        PlainRound,
        TwoNotches,
        ThreeNotches,
        ToothedGear,
        TwelvePoints,
        BlackDisc
    }

    /// <summary>
    /// What tells a Rarity from the others without colour: its frame, its number and its name. Colours are for the
    /// screen to choose.
    /// </summary>
    public sealed class RarityMark
    {
        public readonly Rarity Rarity;
        public readonly string Name;
        public readonly RarityFrame Frame;

        /// <summary>"Rarity 2 of 6".</summary>
        public int Number => (int)Rarity;

        private RarityMark(Rarity rarity, string name, RarityFrame frame)
        {
            Rarity = rarity;
            Name = name;
            Frame = frame;
        }

        // In the order of the numbers.
        private static readonly RarityMark[] all =
        {
            new RarityMark(Rarity.Quiet, "Quiet", RarityFrame.PlainRound),
            new RarityMark(Rarity.Ticking, "Ticking", RarityFrame.TwoNotches),
            new RarityMark(Rarity.Chiming, "Chiming", RarityFrame.ThreeNotches),
            new RarityMark(Rarity.Striking, "Striking", RarityFrame.ToothedGear),
            new RarityMark(Rarity.Midnight, "Midnight", RarityFrame.TwelvePoints),
            new RarityMark(Rarity.PastMidnight, "Past Midnight", RarityFrame.BlackDisc)
        };

        public static RarityMark Of(Rarity rarity) => rarity >= Rarity.Quiet && rarity <= Rarity.PastMidnight
            ? all[(int)rarity - 1]
            : throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "There is no such Rarity.");
    }
}
