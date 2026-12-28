using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>One thing that somebody sells, one at a time.</summary>
    public sealed class Offer
    {
        public readonly ResidentKind Seller;
        public readonly Thing Thing;
        public readonly int Coins;

        /// <summary>For each character, World and day. 0 if there is no limit.</summary>
        public readonly int PerDay;

        internal Offer(ResidentKind seller, Thing thing, int coins, int perDay = 0)
        {
            Seller = seller;
            Thing = thing;
            Coins = coins;
            PerDay = perDay;
        }
    }

    /// <summary>Why Crumb does not take something. Of several, the first in this order is given.</summary>
    public enum NoSale
    {
        None,
        Favourite,
        /// <summary>A thing of a Quest, warm or cold.</summary>
        Quest,
        Boss,
        Ground,
        /// <summary>Less than one coin, or a thing that everybody gets back for nothing.</summary>
        TooLittle,
        /// <summary>A Claim ticket: only the stall of the Night takes it (refuse.sell_ticket).</summary>
        Ticket
    }

    /// <summary>What Crumb pays for one. Either coins above 0, or none and the reason.</summary>
    public readonly struct Paid
    {
        public readonly int Coins;
        public readonly NoSale Why;

        internal Paid(int coins, NoSale why = NoSale.None)
        {
            Coins = coins;
            Why = why;
        }
    }

    /// <summary>
    /// What is sold and for how much, what Crumb pays, and what Crumb swaps: docs/sandbox/ticket-shop.md. The Host and
    /// every player's PC read the same.
    /// </summary>
    public static class Prices
    {
        // 12 plain colours (1..12) with Chalk (25), Ash (26) and Soot (27).
        private static readonly byte[] StepTwoPaintColours = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 25, 26, 27 };

        public static readonly IReadOnlyList<Offer> Sold = Array.AsReadOnly(new[]
        {
            new Offer(ResidentKind.Crumb, ItemKind.LampOil, 4),
            new Offer(ResidentKind.Crumb, ItemKind.RestPotion, 30, perDay: 5),
            new Offer(ResidentKind.Peg, ItemKind.Door, 12),
            new Offer(ResidentKind.Peg, ItemKind.Table, 40),
            new Offer(ResidentKind.Peg, ItemKind.Chair, 40),
            new Offer(ResidentKind.Peg, ItemKind.Chest, 40),
            new Offer(ResidentKind.Peg, ItemKind.Bed, 60)
        }.Concat(StepTwoPaintColours.Select(colour =>
            new Offer(ResidentKind.Peg, new Thing(ItemKind.PaintPot, colour: colour), 12))).ToArray());

        // Half of what the one step that makes a weapon stronger takes: 8 brass bars.
        private const int Stronger = 8;

        // Every Item has one line. What has a recipe brings half of what Crumb would pay for all that went into it,
        // rounded down, but candle wax and brass bars, which are materials; and never more than a fifth of its price,
        // rounded up, if somebody sells it: so the bed brings 12 and not 16.
        private static readonly Dictionary<ItemKind, Paid> pays = Table(
            (108, new[] { ItemKind.ReturnedPost, ItemKind.OtherBoot }),
            (72, new[] { ItemKind.StreetLamp, ItemKind.LowNote, ItemKind.GrumpyBox, ItemKind.PorchLight, ItemKind.ButtonMice,
                ItemKind.SnowRoller, ItemKind.Icicle, ItemKind.ThighBone, ItemKind.CamelSpit }),
            (40, new[] { ItemKind.LamplighterCage }),
            (25, new[] { ItemKind.LamplighterCoat, ItemKind.LamplighterBoots }),
            (18, new[] { ItemKind.SecondKnot, ItemKind.SpareFuse, ItemKind.OneMoreCoat, ItemKind.HoldYourBreath,
                ItemKind.BucketAndSpade, ItemKind.ShoppingList, ItemKind.WoodenHead, ItemKind.ColdNose, ItemKind.LongSting }),
            (17, new[] { ItemKind.WalkingKettle }),
            (14, new[] { ItemKind.Springbow }),
            (15, new[] { ItemKind.Forge3 }),
            (13, new[] { ItemKind.SnipperAxe }),
            (12, new[] { ItemKind.FeltSoles, ItemKind.BouncingBoots, ItemKind.TurnipGrin,
                ItemKind.DirtyFingernails, ItemKind.RoundEyes, ItemKind.Bed, ItemKind.DinnerBell, ItemKind.ParasolHat }),
            (11, new[] { ItemKind.Forge2 }),
            (9, new[] { ItemKind.PocketCandle, ItemKind.NineSkips }),
            (8, new[] { ItemKind.StrayHand, ItemKind.Conker, ItemKind.ShadeLamp }),
            (8, new[] { ItemKind.BrewingShelf }),
            (7, new[] { ItemKind.PearlLamp, ItemKind.HardHead, ItemKind.ThumbSkates }),
            (6, new[] { ItemKind.Chest, ItemKind.RestPotion }),
            (5, new[] { ItemKind.Workbench, ItemKind.PracticeDummy, ItemKind.LampPost, ItemKind.Stamp,
                ItemKind.MapLetter }),
            (4, new[] { ItemKind.Table, ItemKind.BellPick }),
            (3, new[] { ItemKind.SnipperIron, ItemKind.LeadPipe, ItemKind.SiltPearl, ItemKind.PaperWing, ItemKind.Button,
                ItemKind.ThreadWax, ItemKind.Fur, ItemKind.WhiteHide, ItemKind.Claw, ItemKind.SummerGem, ItemKind.Bandage,
                ItemKind.ColdIronOre, ItemKind.FrostMint, ItemKind.Saltwort, ItemKind.Door, ItemKind.Bone, ItemKind.LongBone,
                ItemKind.StripedSkin, ItemKind.Sacking, ItemKind.PaintPot,
                ItemKind.ColdIronBar }),
            (3, new[] { ItemKind.HouseDoor, ItemKind.HouseTable, ItemKind.HouseChair,
                ItemKind.HouseBed, ItemKind.HouseChest, ItemKind.HouseLamp, ItemKind.TurnipLamp, ItemKind.ConeLamp }),
            (2, new[] { ItemKind.FlatStone, ItemKind.CandleWax, ItemKind.BedSpring, ItemKind.LampOil, ItemKind.Scrap,
                ItemKind.Felt, ItemKind.Jelly, ItemKind.FlowerSeed, ItemKind.Honey, ItemKind.MossWool, ItemKind.RootHorn,
                ItemKind.PatchCloth, ItemKind.TurnipLantern, ItemKind.Velvet, ItemKind.Acorn, ItemKind.DandelionDown,
                ItemKind.Lampcap, ItemKind.Glowbud, ItemKind.BrassOre, ItemKind.BrassBar, ItemKind.FirCone, ItemKind.Cactus,
                ItemKind.Chair, ItemKind.PaperLantern, ItemKind.Chestnut }),
            (1, new[] { ItemKind.Timber, ItemKind.Lamp }));

        private static Dictionary<ItemKind, Paid> Table(params (int Coins, ItemKind[] Items)[] lines)
        {
            var table = new Dictionary<ItemKind, Paid>();
            foreach (var (coins, items) in lines)
                foreach (ItemKind kind in items)
                    table.Add(kind, new Paid(coins));
            Refuse(NoSale.Quest, ItemKind.Bun, ItemKind.ColdBun);
            Refuse(NoSale.Boss, ItemKind.BellBronze, ItemKind.Doorknocker, ItemKind.SleepyBells, ItemKind.PondOnAStick,
                ItemKind.StayThere, ItemKind.TenDrops, ItemKind.LittleUncle, ItemKind.SoftLanding, ItemKind.Boat,
                ItemKind.AppleTree, ItemKind.Reel, ItemKind.BellPull, ItemKind.UnderGlass);
            Refuse(NoSale.Boss, ItemKind.HouseNail, ItemKind.Latchkey);
            Refuse(NoSale.Ground, ItemKind.Stone, ItemKind.Rubble, ItemKind.Silt, ItemKind.HardStone, ItemKind.MeadowSoil,
                ItemKind.Snow, ItemKind.FrozenSoil, ItemKind.Ice, ItemKind.Sand, ItemKind.Sandstone, ItemKind.CutSandstone);
            // Every hammer, for whoever has none is given one.
            Refuse(NoSale.TooLittle, ItemKind.ScrapPick, ItemKind.Axe, ItemKind.Hammer, ItemKind.SnipperHammer,
                ItemKind.Platform, ItemKind.Glass, ItemKind.Brick, ItemKind.Hook, ItemKind.RopeShot, ItemKind.Popper,
                ItemKind.StoneWall, ItemKind.TimberWall, ItemKind.BrickWall, ItemKind.GlassWall,
                ItemKind.Brush, ItemKind.PaintRoller, ItemKind.Scraper);
            Refuse(NoSale.Ticket, ItemKind.ClaimTicket);
            return table;

            void Refuse(NoSale why, params ItemKind[] items)
            {
                foreach (ItemKind kind in items)
                    table.Add(kind, new Paid(0, why));
            }
        }

        /// <summary>What this seller asks for exactly this thing. Null if they do not sell it.</summary>
        public static Offer Asks(ResidentKind seller, Thing thing)
        {
            foreach (Offer offer in Sold)
                if (offer.Seller == seller && offer.Thing == thing)
                    return offer;
            return null;
        }

        /// <summary>What Crumb pays for one of these. favourite says whether the place where it lies is marked.</summary>
        public static Paid Pays(Thing thing, bool favourite = false)
        {
            if (favourite)
                return new Paid(0, NoSale.Favourite);
            Paid paid = pays[thing.Kind];
            if (paid.Why != NoSale.None)
                return paid;
            Item item = Item.Of(thing.Kind);
            return item.Group == ItemGroup.Weapon && thing.Stage > item.Stage ? new Paid(paid.Coins + Stronger) : paid;
        }

        /// <summary>
        /// Whether Crumb gives one of get for three of give. Whether there are three, whether the player has ever held
        /// what they want, and whether there is room is not asked here.
        /// </summary>
        public static bool MaySwap(Thing give, Thing get, bool favourite = false) =>
            !favourite && IsSwapped(give.Kind) && IsSwapped(get.Kind) && give.Kind != get.Kind && get.Stage <= give.Stage;

        private static bool IsSwapped(ItemKind kind) =>
            Item.Of(kind).Group == ItemGroup.Material && pays[kind].Why == NoSale.None;
    }
}
