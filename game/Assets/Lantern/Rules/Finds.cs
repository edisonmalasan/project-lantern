using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>The columns of the pot table.</summary>
    public enum PotColumn { Roofline, UnderStreets, Deep, HighAndLow }

    /// <summary>What a row of the pot or chest table stands for.</summary>
    public enum FindThing
    {
        Item,
        Light,
        SpecialShots,
        Coins,
        Metal,
        FirstWorldMetal,
        Material,
        RestPotion,
        OtherPotion,
        SomethingSpecial,
        Look,
        BentFarthing
    }

    /// <summary>Where a pot or a chest stands, as far as it matters for what is in it.</summary>
    public sealed class FindPlace
    {
        public readonly string Name;
        public readonly int Stage;
        public readonly PotColumn Column;

        /// <summary>The first material of each Mob that lives here, of those the game has.</summary>
        public readonly IReadOnlyList<ItemKind> Materials;

        /// <summary>The special things that a chest here may hold.</summary>
        public readonly IReadOnlyList<ItemKind> Specials;

        public FindPlace(string name, int stage, PotColumn column, ItemKind[] materials = null, ItemKind[] specials = null)
        {
            Name = name;
            Stage = stage;
            Column = column;
            Materials = materials ?? new ItemKind[0];
            Specials = specials ?? new ItemKind[0];
        }
    }

    public sealed class PotRow
    {
        public FindThing What;
        /// <summary>None unless What is Item.</summary>
        public ItemKind Item;
        public int Least, Most, Step;
        /// <summary>By PotColumn.</summary>
        public int[] Weights;
    }

    public sealed class ChestRow
    {
        public int Slot;
        public FindThing What;
        /// <summary>None unless What is Item.</summary>
        public ItemKind Item;
        /// <summary>For coins: in M.</summary>
        public int Least, Most, Step;
        /// <summary>Of the one row that comes, in the slot where only one does. Otherwise 0.</summary>
        public int Weight;
        /// <summary>In every other slot.</summary>
        public Odds Odds;
    }

    /// <summary>What pots, chests and other finds give: docs/sandbox/finds.md. Only the Host asks.</summary>
    public static class Finds
    {
        /// <summary>The furthest step whose finds are all Items of the game.</summary>
        public const int LastStep = 2;

        public static readonly IReadOnlyList<FindPlace> Places = new FindPlace[0];
        public static FindPlace Roofline => Places[0];
        public static FindPlace UnderStreets => Places[1];

        /// <summary>The coins of one Mob, by stage. The first is stage 1.</summary>
        public static readonly IReadOnlyList<int> M = new int[0];

        public static readonly IReadOnlyList<int> PotCoinsLeast = new int[0], PotCoinsMost = new int[0];
        public static readonly IReadOnlyList<PotRow> PotRows = new PotRow[0];
        public static readonly IReadOnlyList<ChestRow> ChestRows = new ChestRow[0];

        /// <summary>How often something special is of each Rarity.</summary>
        public static readonly IReadOnlyList<(Rarity Rarity, int Weight)> SpecialRarities = new (Rarity, int)[0];

        /// <summary>The special shots the game has.</summary>
        public static readonly IReadOnlyList<ItemKind> SpecialShots = new ItemKind[0];

        public static readonly Stack ScrapHeap = default, OldBed = default, StreetLamp = default;

        public const int StartHealth = 0, FlameHealth = 0, MostFlames = 0;

        /// <summary>How far from a broken pot, in Blocks, a friend still gets something of their own.</summary>
        public const float PotReach = 0;

        public static bool SharesAPot(Spot pot, Body friend) => throw new NotImplementedException();

        public static Loot Pot(FindPlace place, int step, bool lightIsFull, Rolls rolls, int luck) => throw new NotImplementedException();

        public static Loot Chest(FindPlace place, int step, bool firstWorld, Func<ItemKind, bool> owns, BadLuck badLuck,
            Rolls rolls, int luck) => throw new NotImplementedException();

        public static Loot FixedChest(ItemKind fixedThing, FindPlace place, int step, bool firstWorld, Func<ItemKind, bool> owns,
            Rolls rolls, int luck) => throw new NotImplementedException();

        public static bool TryPickSpecial<T>(IReadOnlyList<T> list, Func<T, Rarity> rarityOf, Func<T, bool> owns, Rolls rolls,
            out T picked) => throw new NotImplementedException();
    }
}
