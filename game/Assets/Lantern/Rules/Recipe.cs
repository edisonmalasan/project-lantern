using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>So many of one kind.</summary>
    public readonly struct ItemCount
    {
        public readonly ItemKind Kind;
        public readonly int Count;

        public ItemCount(ItemKind kind, int count)
        {
            Kind = kind;
            Count = count;
        }

        public override string ToString() => $"{Count} x {Kind}";
    }

    /// <summary>
    /// One thing that can be made, and what it takes. These are the recipes of the first World and the first of
    /// steps 2 and 3; a test holds them to tools/recipes.json, so change both together.
    /// </summary>
    public sealed class Recipe
    {
        /// <summary>Its place in All, by which it is asked for. Sent, so never change one: add new ones at the end.</summary>
        public int Number { get; private set; }

        /// <summary>
        /// The station that must be near, or None if it is made by hand. A later Forge does all that an earlier one
        /// does, which its line in ObjectType says with GrownFrom. A Forge never replaces another kind of station.
        /// </summary>
        public readonly ItemKind Station;

        /// <summary>The stage from which it can be made.</summary>
        public readonly int Stage;

        /// <summary>For making a weapon stronger: the stage it has after. Then Makes is empty. Otherwise 0.</summary>
        public readonly int UpgradesTo;

        public readonly IReadOnlyList<ItemCount> Needs, Makes;

        private Recipe(ItemKind station, int stage, int upgradesTo, ItemCount[] makes, ItemCount[] needs)
        {
            Station = station;
            Stage = stage;
            UpgradesTo = upgradesTo;
            Makes = Array.AsReadOnly(makes);
            Needs = Array.AsReadOnly(needs);
        }

        /// <summary>
        /// What it makes is a station that the one it is made at grows into, where it stands: a Forge 2 into a Forge 3.
        /// Nothing goes into the bag. The Host replaces the object.
        /// </summary>
        public bool GrowsItsStation => Makes.Count == 1 && ObjectType.Of(Makes[0].Kind) is ObjectType made
            && made.GrownFrom != ObjectKind.None && ObjectType.Of(made.GrownFrom).Item == Station;

        /// <summary>
        /// Brewed on a Brewing Shelf: it takes time, and what it makes waits on the Shelf. Ordinary crafting never does
        /// it, and it is not on that page.
        /// </summary>
        public bool IsBatch => Station == ItemKind.BrewingShelf;

        private const ItemKind Hand = ItemKind.None, Bench = ItemKind.Workbench, Forge = ItemKind.Forge2,
            GreatForge = ItemKind.Forge3;

        public static readonly IReadOnlyList<Recipe> All = Numbered(
            Make(Hand, 1, ItemKind.Workbench, 1, (ItemKind.Timber, 10)),
            Make(Hand, 1, ItemKind.Lamp, 2, (ItemKind.Scrap, 2), (ItemKind.LampOil, 1)),
            Make(Hand, 1, ItemKind.Platform, 4, (ItemKind.Timber, 1)),
            Make(Bench, 1, ItemKind.StrayHand, 1, (ItemKind.Scrap, 8)),
            Make(Bench, 1, ItemKind.Springbow, 1, (ItemKind.Scrap, 10), (ItemKind.BedSpring, 2), (ItemKind.Timber, 4)),
            Make(Bench, 1, ItemKind.CandleWax, 1, (ItemKind.Lampcap, 3)),
            Make(Bench, 1, ItemKind.PocketCandle, 1, (ItemKind.CandleWax, 3), (ItemKind.Lampcap, 4), (ItemKind.Scrap, 2)),
            Make(Bench, 1, ItemKind.WalkingKettle, 1, (ItemKind.Scrap, 14), (ItemKind.BedSpring, 1), (ItemKind.LampOil, 2)),
            Make(Bench, 1, ItemKind.NineSkips, 1, (ItemKind.FlatStone, 9)),
            Make(Bench, 1, ItemKind.Chest, 1, (ItemKind.Timber, 8), (ItemKind.Scrap, 2)),
            Make(Bench, 1, ItemKind.Door, 1, (ItemKind.Timber, 6)),
            Make(Bench, 1, ItemKind.Table, 1, (ItemKind.Timber, 8)),
            Make(Bench, 1, ItemKind.Chair, 1, (ItemKind.Timber, 4)),
            Make(Bench, 2, ItemKind.Bed, 1, (ItemKind.Timber, 10), (ItemKind.Felt, 2), (ItemKind.Button, 6)),
            Make(Bench, 1, ItemKind.PracticeDummy, 1, (ItemKind.Timber, 6), (ItemKind.Felt, 2)),
            Make(Bench, 1, ItemKind.Forge2, 1, (ItemKind.Stone, 20), (ItemKind.Scrap, 8), (ItemKind.LampOil, 3)),
            Make(Forge, 2, ItemKind.BrassBar, 1, (ItemKind.BrassOre, 2)),
            Make(Forge, 1, ItemKind.Glass, 1, (ItemKind.Silt, 2)),
            Make(Forge, 1, ItemKind.Brick, 2, (ItemKind.Rubble, 2)),
            Make(Bench, 2, ItemKind.Hook, 2, (ItemKind.BrassBar, 1)),
            Make(Bench, 2, ItemKind.LampPost, 1, (ItemKind.LeadPipe, 2), (ItemKind.LampOil, 1), (ItemKind.BrassBar, 1)),
            Make(Bench, 2, ItemKind.PaperLantern, 2, (ItemKind.PaperWing, 2), (ItemKind.LampOil, 1)),
            Make(Bench, 2, ItemKind.PearlLamp, 1, (ItemKind.SiltPearl, 4), (ItemKind.Glass, 2), (ItemKind.BrassBar, 1)),
            // The only one that makes two things. Whoever made the axe before the hammer was there has got it: SaveFile.
            new Recipe(Forge, 2, 0, Counts((ItemKind.SnipperAxe, 1), (ItemKind.SnipperHammer, 1)),
                Counts((ItemKind.SnipperIron, 6), (ItemKind.BrassBar, 4))),
            Make(Bench, 2, ItemKind.RopeShot, 10, (ItemKind.ThreadWax, 1), (ItemKind.Scrap, 2)),
            new Recipe(Forge, 2, 2, new ItemCount[0], Counts((ItemKind.BrassBar, 8))),
            Make(Forge, 3, ItemKind.BellPick, 1, (ItemKind.BellBronze, 12), (ItemKind.BrassBar, 4)),
            Make(Bench, 2, ItemKind.Popper, 3, (ItemKind.LeadPipe, 1), (ItemKind.LampOil, 1)),
            Make(Bench, 2, ItemKind.DinnerBell, 1, (ItemKind.BrassBar, 6), (ItemKind.SnipperIron, 4)),
            // Step 2.
            Make(Forge, 2, ItemKind.LamplighterCage, 1, (ItemKind.BrassBar, 10), (ItemKind.SiltPearl, 20)),
            Make(Forge, 2, ItemKind.LamplighterCoat, 1, (ItemKind.BrassBar, 10), (ItemKind.PaperWing, 10)),
            Make(Forge, 2, ItemKind.LamplighterBoots, 1, (ItemKind.BrassBar, 10), (ItemKind.SnipperIron, 10)),
            Make(Hand, 1, ItemKind.StoneWall, WallType.FromOneBlock, (ItemKind.Stone, 1)),
            Make(Hand, 1, ItemKind.TimberWall, WallType.FromOneBlock, (ItemKind.Timber, 1)),
            Make(Hand, 1, ItemKind.BrickWall, WallType.FromOneBlock, (ItemKind.Brick, 1)),
            Make(Hand, 1, ItemKind.GlassWall, WallType.FromOneBlock, (ItemKind.Glass, 1)),
            // Step 3. This one puts nothing into the bag: the Forge 2 it is made at grows into it.
            Make(Forge, 3, ItemKind.Forge3, 1, (ItemKind.BellBronze, 10), (ItemKind.BrassBar, 10)),
            Make(GreatForge, 3, ItemKind.ColdIronBar, 1, (ItemKind.ColdIronOre, 2)),
            Make(Bench, 2, ItemKind.Conker, 1, (ItemKind.Chestnut, 1), (ItemKind.BrassBar, 6), (ItemKind.ThreadWax, 1)),
            House(ItemKind.HouseDoor), House(ItemKind.HouseTable), House(ItemKind.HouseChair),
            House(ItemKind.HouseBed), House(ItemKind.HouseChest), House(ItemKind.HouseLamp),
            Make(Bench, 2, ItemKind.ColdNose, 1, (ItemKind.WhiteHide, 10), (ItemKind.Claw, 2)),
            Make(Bench, 2, ItemKind.LongSting, 1, (ItemKind.Bone, 8), (ItemKind.StripedSkin, 4)),
            Make(Bench, 1, ItemKind.TurnipLamp, 1, (ItemKind.TurnipLantern, 1), (ItemKind.Timber, 2), (ItemKind.LampOil, 1)),
            Make(Bench, 1, ItemKind.HardHead, 1, (ItemKind.RootHorn, 1), (ItemKind.MossWool, 4), (ItemKind.PatchCloth, 2)),
            Make(Bench, 2, ItemKind.ConeLamp, 1, (ItemKind.FirCone, 2), (ItemKind.Ice, 3), (ItemKind.LampOil, 1)),
            Make(Bench, 2, ItemKind.ShadeLamp, 1, (ItemKind.LongBone, 1), (ItemKind.Sacking, 2), (ItemKind.Bandage, 2), (ItemKind.LampOil, 1)),
            Make(Bench, 2, ItemKind.ThumbSkates, 1, (ItemKind.Ice, 6), (ItemKind.Fur, 4), (ItemKind.SummerGem, 1)),
            Make(Bench, 2, ItemKind.ParasolHat, 1, (ItemKind.StripedSkin, 4), (ItemKind.Sacking, 2), (ItemKind.Bandage, 2)),
            Make(Bench, 2, ItemKind.BrewingShelf, 1, (ItemKind.Glass, 6), (ItemKind.LeadPipe, 4), (ItemKind.BrassBar, 2)),
            Make(ItemKind.BrewingShelf, 2, ItemKind.RestPotion, 2, (ItemKind.Glass, 2), (ItemKind.Lampcap, 2), (ItemKind.Glowbud, 1)));

        private static Recipe House(ItemKind piece) =>
            Make(Bench, 2, piece, 1, (ItemKind.HouseNail, 1), (ItemKind.Timber, 6));

        private static Recipe Make(ItemKind station, int stage, ItemKind made, int count, params (ItemKind, int)[] needs) =>
            new Recipe(station, stage, 0, new[] { new ItemCount(made, count) }, Counts(needs));

        private static ItemCount[] Counts(params (ItemKind Kind, int Count)[] counts) =>
            Array.ConvertAll(counts, one => new ItemCount(one.Kind, one.Count));

        private static IReadOnlyList<Recipe> Numbered(params Recipe[] recipes)
        {
            for (int number = 0; number < recipes.Length; number++)
                recipes[number].Number = number;
            return Array.AsReadOnly(recipes);
        }
    }
}
