using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class ItemTests
    {
        [Test]
        public void TheNumbersInSavedBagsNeverChange()
        {
            Assert.AreEqual(
                new[] { "None=0", "Stone=1", "Rubble=2", "Silt=3", "Timber=4", "BrassOre=5", "Lamp=6", "StrayHand=7",
                    "HardStone=8", "ColdIronOre=9", "FlatStone=10", "CandleWax=11", "BedSpring=12", "LampOil=13", "Lampcap=14", "Scrap=15", "SnipperIron=16", "LeadPipe=17", "SiltPearl=18", "PaperWing=19", "Button=20", "Felt=21", "ThreadWax=22", "BellBronze=23", "Workbench=24", "Platform=25", "Springbow=26", "PocketCandle=27", "WalkingKettle=28", "NineSkips=29", "Chest=30", "Door=31", "Table=32", "Chair=33", "Bed=34", "PracticeDummy=35", "Forge2=36", "BrassBar=37", "Glass=38", "Brick=39", "Hook=40", "LampPost=41", "PaperLantern=42", "PearlLamp=43", "SnipperAxe=44", "SnipperHammer=45", "RopeShot=46", "BellPick=47", "Popper=48", "DinnerBell=49", "ScrapPick=50", "Axe=51", "StreetLamp=52", "LowNote=53", "GrumpyBox=54", "FeltSoles=55", "SecondKnot=56", "SpareFuse=57", "PorchLight=58", "ButtonMice=59", "LamplighterCage=60", "Doorknocker=61",
                    "Jelly=62", "FlowerSeed=63", "Honey=64", "BouncingBoots=65", "Glowbud=66", "MeadowSoil=67",
                    "MossWool=68", "RootHorn=69", "HardHead=70", "PatchCloth=71", "TurnipLantern=72", "TurnipGrin=73", "Velvet=74", "DirtyFingernails=75", "Acorn=76",
                    "SoftLanding=77", "PondOnAStick=78", "StayThere=79", "TenDrops=80", "LittleUncle=81", "Boat=82", "AppleTree=83",
                    "LamplighterCoat=84", "LamplighterBoots=85", "RestPotion=86", "SleepyBells=87", "Reel=88", "Hammer=89",
                    "Snow=90", "FrozenSoil=91", "Ice=92", "Sand=93", "Sandstone=94", "CutSandstone=95",
                    "FirCone=96", "Cactus=97", "FrostMint=98", "Saltwort=99", "DandelionDown=100", "RoundEyes=101",
                    "Fur=110", "OneMoreCoat=111", "SnowRoller=112", "WhiteHide=113", "Claw=114", "HoldYourBreath=115", "SummerGem=116", "ThumbSkates=117", "Icicle=118", "BucketAndSpade=120", "Bandage=121", "ShoppingList=122", "StoneWall=123", "TimberWall=124", "BrickWall=125", "GlassWall=126", "Bone=127", "ThighBone=128", "StripedSkin=129", "LongBone=130", "ParasolHat=131",
                    "BellPull=132", "UnderGlass=133", "Sacking=134", "WoodenHead=135", "CamelSpit=136",
                    "Bun=137", "ColdBun=138", "PaintPot=139", "Brush=140", "PaintRoller=141", "Scraper=142",
                    "Stamp=143", "MapLetter=144", "ReturnedPost=145", "OtherBoot=146",
                    "Forge3=147", "ColdIronBar=148", "Chestnut=149", "Conker=150", "ColdNose=151", "LongSting=152", "ClaimTicket=153",
                    "HouseNail=154", "Latchkey=155", "HouseDoor=156", "HouseTable=157", "HouseChair=158",
                    "HouseBed=159", "HouseChest=160", "HouseLamp=161", "TurnipLamp=162", "ConeLamp=163", "ShadeLamp=164", "BrewingShelf=167" },
                Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Select(kind => $"{kind}={(int)kind}").ToArray());
        }

        [Test]
        public void EveryKindIsInTheTableAtItsOwnPlace()
        {
            foreach (ItemKind kind in Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Skip(1))
                Assert.AreEqual(kind, Item.Of(kind).Kind);
            Assert.Throws<ArgumentOutOfRangeException>(() => Item.Of(ItemKind.None));
            Assert.Throws<ArgumentOutOfRangeException>(() => Item.Of((ItemKind)60000));
            // A number between two kinds that no kind has is as unknown as one past the end.
            ItemKind[] kinds = Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().ToArray();
            for (var between = (ItemKind)1; between < kinds.Max(); between++)
                if (!kinds.Contains(between))
                    Assert.Throws<ArgumentOutOfRangeException>(() => Item.Of(between));
        }

        [Test]
        public void EveryBlockThatCanBeDugGivesOneOfTheItemThatPlacesIt()
        {
            foreach (BlockKind kind in Enum.GetValues(typeof(BlockKind)))
            {
                if (kind == BlockKind.None || kind == BlockKind.Frame || kind == BlockKind.HouseTimber
                    || kind == BlockKind.PackedSand || kind == BlockKind.ClearIce)
                    continue;
                Stack given = Item.Dug(new Block(kind));
                Assert.AreEqual(1, given.Count, kind.ToString());
                Assert.AreEqual(kind, Item.Of(given.Kind).Block);
            }
        }

        [Test]
        public void PackedSandGivesSand()
        {
            Assert.AreEqual(new Stack(ItemKind.Sand, 1), Item.Dug(new Block(BlockKind.PackedSand)));
        }

        [Test]
        public void TheWallOfAHouseGivesTimber()
        {
            Assert.AreEqual(new Stack(ItemKind.Timber, 1), Item.Dug(new Block(BlockKind.HouseTimber)));
            Assert.AreEqual(new Stack(ItemKind.Timber, 1), Item.Dug(new Block(BlockKind.HouseTimber).Turned(Sickness.Crumble)));
        }

        [Test]
        public void ShapeAndMarksDoNotChangeWhatABlockGives()
        {
            Block sick = default(Block).Placed(BlockKind.Silt, BlockShape.RisesLeft).Turned(Sickness.Hush).Switched(true);

            Assert.AreEqual(new Stack(ItemKind.Silt, 1), Item.Dug(sick));
        }

        [Test]
        public void APlatformGivesAPlatformAndNotItsTimber()
        {
            Block platform = default(Block).Placed(BlockKind.Timber, BlockShape.Platform);
            Assert.AreEqual(new Stack(ItemKind.Platform, 1), Item.Dug(platform.Turned(Sickness.Hush)));
            Assert.AreEqual(new Stack(ItemKind.Timber, 1), Item.Dug(default(Block).Placed(BlockKind.Timber, BlockShape.Half)));
            Assert.AreEqual((BlockKind.Timber, BlockShape.Platform), (Item.Of(ItemKind.Platform).Block, Item.Of(ItemKind.Platform).Shape));
            Assert.AreEqual(BlockShape.Full, Item.Of(ItemKind.Timber).Shape);
        }

        [Test]
        public void ToolsAndHowGoodTheyAre()
        {
            Assert.AreEqual(
                "SnipperAxe Axe 2, SnipperHammer Hammer 2, BellPick Pick 3, ScrapPick Pick 1, Axe Axe 1, Hammer Hammer 1",
                string.Join(", ", Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Skip(1).Select(Item.Of).Where(item => item.Tool != Tool.None || item.Power != 0)
                    .Select(item => $"{item.Kind} {item.Tool} {item.Power}")));
        }

        [Test]
        public void AirAndFrameGiveNothing()
        {
            Assert.IsTrue(Item.Dug(new Block(BlockKind.None, wall: WallKind.Stone)).IsNothing);
            Assert.IsTrue(Item.Dug(new Block(BlockKind.Frame)).IsNothing);
        }
    }
}
