using System;
using System.Collections.Generic;
using System.Linq;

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
        public readonly FindThing What;
        /// <summary>None unless What is Item.</summary>
        public readonly ItemKind Item;
        public readonly int Least, Most, Step;
        /// <summary>By PotColumn.</summary>
        public readonly IReadOnlyList<int> Weights;

        internal PotRow(FindThing what, ItemKind item, int least, int most, int step, params int[] weights)
        {
            What = what;
            Item = item;
            Least = least;
            Most = most;
            Step = step;
            Weights = weights;
        }
    }

    public sealed class ChestRow
    {
        public readonly int Slot;
        public readonly FindThing What;
        /// <summary>None unless What is Item.</summary>
        public readonly ItemKind Item;
        /// <summary>For coins: in M.</summary>
        public readonly int Least, Most, Step;
        /// <summary>Of the one row that comes, in the slot where only one does. Otherwise 0.</summary>
        public readonly int Weight;
        /// <summary>In every other slot.</summary>
        public readonly Odds Odds;

        internal ChestRow(int slot, FindThing what, ItemKind item, int least, int most, int step, int weight = 0, Odds odds = default)
        {
            Slot = slot;
            What = what;
            Item = item;
            Least = least;
            Most = most;
            Step = step;
            Weight = weight;
            Odds = odds;
        }
    }

    /// <summary>
    /// What pots, chests and other finds give: docs/sandbox/finds.md. Every roll is for one character, with their Luck,
    /// and only the Host asks. The rows of later steps are here as numbers; rolling them waits for their Items.
    /// </summary>
    public static class Finds
    {
        /// <summary>The furthest step whose finds are all Items of the game.</summary>
        public const int LastStep = 2;

        public static readonly IReadOnlyList<FindPlace> Places = new[]
        {
            new FindPlace("Roofline: Lamp Streets, Lampcap Green", 1, PotColumn.Roofline,
                new[] { ItemKind.Scrap, ItemKind.SnipperIron, ItemKind.LeadPipe, ItemKind.PaperWing, ItemKind.Button },
                new[] { ItemKind.NineSkips }),
            new FindPlace("Under-streets: Sunk Streets", 2, PotColumn.UnderStreets,
                new[] { ItemKind.SiltPearl, ItemKind.LeadPipe, ItemKind.PaperWing, ItemKind.Button },
                new[] { ItemKind.NineSkips }),
            new FindPlace("Deep Halls: plain, Wheelhouse", 3, PotColumn.Deep),
            new FindPlace("Frost Yard, Salt Flats, Salt Galleries, Wave's Foot", 3, PotColumn.Deep),
            new FindPlace("Cisterns, Wild Glasshouse", 4, PotColumn.Deep),
            new FindPlace("Bottom of the Deep Halls, Locked Library", 5, PotColumn.Deep),
            new FindPlace("High Spray: Windy Roofs, Drifting Roofs", 5, PotColumn.HighAndLow),
            new FindPlace("Heartworks, Low Fires, Foundry", 7, PotColumn.HighAndLow),
            new FindPlace("Star Machine", 8, PotColumn.HighAndLow)
        };
        public static FindPlace Roofline => Places[0];
        public static FindPlace UnderStreets => Places[1];

        /// <summary>The places of the lands, step 2. A material or a special thing stands here once its Mob is in the game.</summary>
        public static readonly IReadOnlyList<(LandKind Land, FindPlace Place)> Lands = new[]
        {
            (LandKind.LongMeadow, new FindPlace("Long Meadow", 1, PotColumn.Roofline,
                new[] { ItemKind.Jelly, ItemKind.MossWool, ItemKind.PatchCloth, ItemKind.DandelionDown, ItemKind.Velvet },
                new[] { ItemKind.BouncingBoots, ItemKind.HardHead, ItemKind.RoundEyes, ItemKind.DirtyFingernails, ItemKind.TurnipGrin })),
            (LandKind.Caverns, new FindPlace("Caverns, in the World of step 2", 2, PotColumn.UnderStreets, new[] { ItemKind.Jelly })),
            (LandKind.Whitewood, new FindPlace("Whitewood", 2, PotColumn.UnderStreets, new[] { ItemKind.Jelly, ItemKind.Fur, ItemKind.WhiteHide, ItemKind.Ice },
                new[] { ItemKind.ThumbSkates, ItemKind.OneMoreCoat, ItemKind.SnowRoller, ItemKind.HoldYourBreath, ItemKind.Icicle })),
            (LandKind.SingingDunes, new FindPlace("Singing Dunes", 2, PotColumn.UnderStreets, new[] { ItemKind.Jelly, ItemKind.StripedSkin, ItemKind.Bone, ItemKind.Sacking, ItemKind.Bandage },
                new[] { ItemKind.BucketAndSpade, ItemKind.ParasolHat, ItemKind.ShoppingList, ItemKind.ThighBone, ItemKind.WoodenHead, ItemKind.CamelSpit }))
        };

        /// <summary>Which place a pot or a chest at this Spot has now. An evil on top of its land changes nothing.</summary>
        public static FindPlace PlaceAt(World world, WorldObjects objects, Spot spot)
        {
            LandKind land = LandTable.Real.At(world, objects, spot).Land;
            // A land without a row counts as the Under-streets.
            return land == LandKind.SunkCity && LandTable.IsSurface(world, spot)
                ? Roofline
                : Lands.Where(one => one.Land == land).Select(one => one.Place).DefaultIfEmpty(UnderStreets).First();
        }

        /// <summary>The coins of one Mob, by stage. The first is stage 1.</summary>
        public static readonly IReadOnlyList<int> M = new[] { 4, 6, 9, 13, 19, 28, 40, 58 };

        public static readonly IReadOnlyList<int> PotCoinsLeast = new[] { 1, 1, 2, 3, 4, 6, 8, 12 },
            PotCoinsMost = new[] { 2, 3, 4, 6, 9, 14, 20, 29 };

        private const int CoinsStep = 2;

        public static readonly IReadOnlyList<PotRow> PotRows = new[]
        {
            new PotRow(FindThing.Item, ItemKind.LampOil, 1, 2, 1, 30, 30, 20, 20),
            new PotRow(FindThing.Item, ItemKind.CandleWax, 1, 2, 1, 15, 15, 10, 10),
            new PotRow(FindThing.Item, ItemKind.Scrap, 1, 3, 1, 25, 16, 0, 0),
            new PotRow(FindThing.Item, ItemKind.Lamp, 1, 1, 1, 10, 10, 15, 15),
            new PotRow(FindThing.SpecialShots, ItemKind.None, 2, 4, 1, 5, 9, 25, 25),
            new PotRow(FindThing.Light, ItemKind.None, 2, 3, 1, 15, 20, 20, 20),
            new PotRow(FindThing.Item, ItemKind.Popper, 1, 1, 1, 0, 0, 10, 10)
        };

        public static readonly IReadOnlyList<ChestRow> ChestRows = new[]
        {
            new ChestRow(1, FindThing.Coins, ItemKind.None, 3, 5, 2, odds: Odds.Always),
            new ChestRow(2, FindThing.Metal, ItemKind.None, 2, 3, 2, odds: Odds.Always),
            new ChestRow(2, FindThing.FirstWorldMetal, ItemKind.None, 1, 2, 1, odds: Odds.Always),
            new ChestRow(3, FindThing.Material, ItemKind.None, 3, 5, 1, odds: Odds.Always),
            new ChestRow(4, FindThing.SpecialShots, ItemKind.None, 10, 15, 1, 13),
            new ChestRow(4, FindThing.Item, ItemKind.Popper, 2, 4, 1, 22),
            new ChestRow(4, FindThing.Item, ItemKind.Lamp, 3, 5, 1, 23),
            new ChestRow(4, FindThing.Item, ItemKind.Hook, 2, 4, 1, 22),
            new ChestRow(4, FindThing.Item, ItemKind.PaperLantern, 2, 3, 1, 20),
            new ChestRow(4, FindThing.RestPotion, ItemKind.None, 1, 1, 3, 20),
            new ChestRow(4, FindThing.OtherPotion, ItemKind.None, 1, 1, 3, 15),
            new ChestRow(5, FindThing.SomethingSpecial, ItemKind.None, 1, 1, 1, odds: new Odds(1, 3, 5)),
            new ChestRow(6, FindThing.Look, ItemKind.None, 1, 1, 5, odds: new Odds(1, 4, 4)),
            new ChestRow(7, FindThing.BentFarthing, ItemKind.None, 1, 1, 5, odds: new Odds(1, 40, 80))
        };

        // Instead of something special when nothing is left: brass bars, the only metal so far.
        private const int BarsInstead = 6, BarsInsteadInTheFirstWorld = 2;

        /// <summary>How often something special is of each Rarity.</summary>
        public static readonly IReadOnlyList<(Rarity Rarity, int Weight)> SpecialRarities =
            new[] { (Rarity.Ticking, 7), (Rarity.Chiming, 3) };

        /// <summary>The special shots the game has.</summary>
        public static readonly IReadOnlyList<ItemKind> SpecialShots = new[] { ItemKind.RopeShot };

        /// <summary>What each character takes from one of these, once (WorldFinds.TakeOnce). No Luck, no roll.</summary>
        public static readonly Stack ScrapHeap = new Stack(ItemKind.Scrap, 4), OldBed = new Stack(ItemKind.BedSpring, 1),
            FlatStone = new Stack(ItemKind.FlatStone, 1),
            StreetLamp = new Stack(ItemKind.StreetLamp, 1);

        /// <summary>Full health, what one spare flame adds, and how many a character can use (CharacterFinds).</summary>
        public const int StartHealth = 100, FlameHealth = 20, MostFlames = 10;

        /// <summary>How far from a broken pot, in Blocks, a friend still gets something of their own.</summary>
        public const float PotReach = 20;

        /// <summary>The one who breaks a pot always gets something. A friend does from this near.</summary>
        public static bool SharesAPot(Spot pot, Body friend) => friend.IsWithin(PotReach, pot.X + 0.5f, pot.Y + 0.5f);

        /// <summary>A broken pot, for one character.</summary>
        public static Loot Pot(FindPlace place, int step, bool lightIsFull, Rolls rolls, int luck)
        {
            Check(place, step, rolls);
            var loot = new Loot();
            if (step >= CoinsStep)
                loot.Coins = rolls.HowMany(PotCoinsLeast[place.Stage - 1], PotCoinsMost[place.Stage - 1], luck);

            int column = (int)place.Column;
            PotRow[] rows = PotRows.Where(one => one.Step <= step).ToArray();
            PotRow row = rows[rolls.OneOf(rows.Select(one => one.Weights[column]).ToArray())];
            if (row.What == FindThing.Light && lightIsFull)
            {
                loot.Things.Add(new Stack(ItemKind.LampOil, rolls.HowMany(1, 2, luck)));
                return loot;
            }
            int many = rolls.HowMany(row.Least, row.Most, luck);
            if (row.What == FindThing.Light)
                loot.Light = many;
            else
                loot.Things.Add(new Stack(row.What == FindThing.SpecialShots ? Shot(place, rolls) : row.Item, many));
            return loot;
        }

        /// <summary>
        /// An ordinary found chest, when a character first opens it (WorldFinds.Open). owns says whether they have a
        /// thing already, wherever it lies.
        /// </summary>
        public static Loot Chest(FindPlace place, int step, bool firstWorld, Func<ItemKind, bool> owns, BadLuck badLuck,
            Rolls rolls, int luck)
        {
            Check(place, step, rolls);
            if (owns == null)
                throw new ArgumentNullException(nameof(owns));
            if (badLuck == null)
                throw new ArgumentNullException(nameof(badLuck));

            var loot = new Loot();
            SlotsOneToFour(loot, place, step, firstWorld, rolls, luck);
            Odds odds = ChestRows.Single(row => row.What == FindThing.SomethingSpecial).Odds;
            if (!badLuck.Happens(odds, Counter.ChestSpecial, rolls, luck))
                return loot;
            if (TryPickSpecial(place.Specials, kind => Item.Of(kind).Rarity, owns, rolls, out ItemKind special))
            {
                loot.Things.Add(new Stack(special, 1));
                badLuck.Forget(Counter.Mob(special));
            }
            else
                loot.Things.Add(new Stack(ItemKind.BrassBar, firstWorld ? BarsInsteadInTheFirstWorld : BarsInstead));
            return loot;
        }

        /// <summary>
        /// A found chest with a fixed thing: that, and one roll of slot 4. Who has the thing already gets slots 1 to 4.
        /// It does not count towards something special.
        /// </summary>
        public static Loot FixedChest(ItemKind fixedThing, FindPlace place, int step, bool firstWorld, Func<ItemKind, bool> owns,
            Rolls rolls, int luck)
        {
            Check(place, step, rolls);
            if (owns == null)
                throw new ArgumentNullException(nameof(owns));

            var loot = new Loot();
            if (owns(fixedThing))
                SlotsOneToFour(loot, place, step, firstWorld, rolls, luck);
            else
            {
                loot.Things.Add(new Stack(fixedThing, 1));
                SlotFour(loot, place, step, rolls, luck);
            }
            return loot;
        }

        /// <summary>
        /// Draws a Rarity, without Luck, and then one of that Rarity that the player does not have, or else of the other
        /// Rarity. False if there is none left.
        /// </summary>
        public static bool TryPickSpecial<T>(IReadOnlyList<T> list, Func<T, Rarity> rarityOf, Func<T, bool> owns, Rolls rolls,
            out T picked)
        {
            int drawn = rolls.OneOf(SpecialRarities.Select(one => one.Weight).ToArray());
            for (int other = 0; other < SpecialRarities.Count; other++)
            {
                Rarity rarity = SpecialRarities[(drawn + other) % SpecialRarities.Count].Rarity;
                T[] left = list.Where(one => rarityOf(one) == rarity && !owns(one)).ToArray();
                if (left.Length == 0)
                    continue;
                picked = left[rolls.HowMany(0, left.Length - 1, 0)];
                return true;
            }
            picked = default;
            return false;
        }

        private static void Check(FindPlace place, int step, Rolls rolls)
        {
            if (place == null)
                throw new ArgumentNullException(nameof(place));
            if (step < 1 || step > LastStep)
                throw new ArgumentOutOfRangeException(nameof(step), step, $"The Items of the finds exist for steps 1 to {LastStep}.");
            if (rolls == null)
                throw new ArgumentNullException(nameof(rolls));
        }

        private static void SlotsOneToFour(Loot loot, FindPlace place, int step, bool firstWorld, Rolls rolls, int luck)
        {
            if (place.Materials.Count == 0)
                throw new ArgumentException($"The Mobs of {place.Name} are not built, so its chests hold nothing yet.", nameof(place));

            ChestRow coins = ChestRows.Single(row => row.What == FindThing.Coins);
            if (coins.Step <= step)
                loot.Coins = rolls.HowMany(coins.Least * M[place.Stage - 1], coins.Most * M[place.Stage - 1], luck);

            // Brass bars: the stage 1 and 2 metal, and no other forge stands yet.
            ChestRow metal = ChestRows.Single(row => row.What == (firstWorld ? FindThing.FirstWorldMetal : FindThing.Metal));
            if (metal.Step <= step)
                loot.Things.Add(new Stack(ItemKind.BrassBar, rolls.HowMany(metal.Least, metal.Most, luck)));

            ChestRow material = ChestRows.Single(row => row.What == FindThing.Material);
            ItemKind kind = place.Materials[rolls.HowMany(0, place.Materials.Count - 1, 0)];
            loot.Things.Add(new Stack(kind, rolls.HowMany(material.Least, material.Most, luck)));

            SlotFour(loot, place, step, rolls, luck);
        }

        private static void SlotFour(Loot loot, FindPlace place, int step, Rolls rolls, int luck)
        {
            ChestRow[] rows = ChestRows.Where(one => one.Slot == 4 && one.Step <= step).ToArray();
            ChestRow row = rows[rolls.OneOf(rows.Select(one => one.Weight).ToArray())];
            ItemKind kind = row.What == FindThing.SpecialShots ? Shot(place, rolls) : row.Item;
            loot.Things.Add(new Stack(kind, rolls.HowMany(row.Least, row.Most, luck)));
        }

        // Each with an equal chance, of those from the place's stage or lower, at least 2.
        private static ItemKind Shot(FindPlace place, Rolls rolls)
        {
            ItemKind[] shots = SpecialShots.Where(kind => Item.Of(kind).Stage <= Math.Max(place.Stage, 2)).ToArray();
            return shots[rolls.HowMany(0, shots.Length - 1, 0)];
        }
    }
}
