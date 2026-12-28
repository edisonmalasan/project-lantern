using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class RecipeTests
    {
        // The one named exception to "a line of the sheet names what it makes": this one makes two things.
        private const string SnipperLine = "Snipper axe and hammer";

        // What the game has already of step 2.
        private static readonly string[] StepTwo = { "Lamplighter brow plate", "Lamplighter coat", "Lamplighter boots",
            "Stone back wall", "Timber back wall", "Brick back wall", "Glass back wall", "Conker", "Cold Nose", "Long Sting",
            "Turnip lamp", "Hard Head", "Cone lamp", "Shade lamp", "Thumb Skates", "Parasol Hat", "Brewing Shelf", "Rest potion" };

        // The sheet gives one recipe for every piece of House furniture.
        private static readonly string[] House = { "House door", "House table", "House chair", "House bed", "House chest", "House lamp" };

        // And of step 3.
        private static readonly string[] StepThree = { "Forge 3", "Cold iron" };

        [Test]
        public void TheRecipesOfTheGameAndOfTheSheetAreTheSame()
        {
            var sheet = new List<string>();
            foreach (Dictionary<string, object> recipe in ((List<object>)Sheet()["recipes"]).Cast<Dictionary<string, object>>())
                if ((string)recipe["make"] == "House furniture")
                {
                    foreach (string piece in House)
                        sheet.Add(Line(piece, Number(recipe["count"]), (string)recipe["at"], Number(recipe["stage"]),
                            ((Dictionary<string, object>)recipe["needs"]).Select(need => (need.Key, Number(need.Value)))));
                }
                else if (recipe.TryGetValue("first_world", out object first) && (bool)first || StepTwo.Contains((string)recipe["make"])
                    || StepThree.Contains((string)recipe["make"]))
                    sheet.Add(Line((string)recipe["make"], Number(recipe["count"]), (string)recipe["at"], Number(recipe["stage"]),
                        ((Dictionary<string, object>)recipe["needs"]).Select(need => (need.Key, Number(need.Value)))));

            var game = Recipe.All.Select(recipe => Line(NameOf(recipe), recipe.UpgradesTo > 0 ? 1 : recipe.Makes[0].Count,
                recipe.Station == ItemKind.None ? "By hand" : Item.Of(recipe.Station).Name, recipe.Stage,
                recipe.Needs.Select(need => (Item.Of(need.Kind).Name, need.Count)))).ToList();

            CollectionAssert.AreEquivalent(sheet, game);
        }

        private static string Line(string make, int count, string at, int stage, IEnumerable<(string Name, int Count)> needs) =>
            $"{make} x{count} at {at}, stage {stage}, from "
            + string.Join(", ", needs.Select(need => $"{need.Count} {need.Name}").OrderBy(need => need, StringComparer.Ordinal));

        private static string NameOf(Recipe recipe)
        {
            if (recipe.UpgradesTo > 0)
            {
                Assert.IsEmpty(recipe.Makes, "An upgrade makes nothing new.");
                return $"A weapon upgraded to stage {recipe.UpgradesTo}";
            }
            if (recipe.Makes[0].Kind == ItemKind.SnipperAxe)
            {
                Assert.AreEqual("1 x SnipperAxe, 1 x SnipperHammer", string.Join(", ", recipe.Makes));
                return SnipperLine;
            }
            Assert.AreEqual(1, recipe.Makes.Count, "A recipe makes one kind of thing.");
            return Item.Of(recipe.Makes[0].Kind).Name;
        }

        [Test]
        public void TheFirstHammerHasNoRecipe()
        {
            Assert.IsFalse(Recipe.All.Any(recipe => recipe.Makes.Any(made => made.Kind == ItemKind.Hammer)));
        }

        [Test]
        public void EveryMaterialOfTheFirstWorldIsAnItemOfItsStage()
        {
            foreach (KeyValuePair<string, object> material in (Dictionary<string, object>)Sheet()["materials"])
            {
                var facts = (Dictionary<string, object>)material.Value;
                if (!facts.ContainsKey("first_world"))
                    continue;
                Item item = Items().SingleOrDefault(one => one.Name == material.Key);
                Assert.IsNotNull(item, material.Key);
                Assert.AreEqual(Number(facts["stage"]), item.Stage, material.Key);
                Assert.IsFalse(item.PlacesObject, material.Key);
            }
        }

        [Test]
        public void WhatARecipeMakesHasItsStage()
        {
            // The only exception: Crumb sells the Rest potion from the beginning, and brewing it comes later.
            Recipe rest = Recipe.All.Single(recipe => recipe.Station == ItemKind.BrewingShelf && recipe.Makes.Any(made => made.Kind == ItemKind.RestPotion));
            Assert.AreEqual((2, 1), (rest.Stage, Item.Of(ItemKind.RestPotion).Stage));
            foreach (Recipe recipe in Recipe.All.Where(recipe => recipe != rest))
                foreach (ItemCount made in recipe.Makes)
                    Assert.AreEqual(recipe.Stage, Item.Of(made.Kind).Stage, made.Kind.ToString());
        }

        [Test]
        public void TheNumbersOfTheRecipesNeverChange()
        {
            Assert.AreEqual(
                "Workbench Lamp Platform StrayHand Springbow CandleWax PocketCandle WalkingKettle NineSkips Chest Door Table "
                + "Chair Bed PracticeDummy Forge2 BrassBar Glass Brick Hook LampPost PaperLantern PearlLamp SnipperAxe "
                + "RopeShot Upgrade2 BellPick Popper DinnerBell LamplighterCage LamplighterCoat LamplighterBoots "
                + "StoneWall TimberWall BrickWall GlassWall Forge3 ColdIronBar Conker HouseDoor HouseTable HouseChair HouseBed HouseChest HouseLamp "
                + "ColdNose LongSting TurnipLamp HardHead ConeLamp ShadeLamp ThumbSkates ParasolHat BrewingShelf RestPotion",
                string.Join(" ", Recipe.All.Select(recipe => recipe.UpgradesTo > 0 ? $"Upgrade{recipe.UpgradesTo}" : recipe.Makes[0].Kind.ToString())));
            for (int number = 0; number < Recipe.All.Count; number++)
                Assert.AreEqual(number, Recipe.All[number].Number);
        }

        [Test]
        public void EveryStationCanBeMadeItself()
        {
            foreach (Recipe recipe in Recipe.All.Where(recipe => recipe.Station != ItemKind.None))
                Assert.IsTrue(Recipe.All.Any(other => other.Makes.Any(made => made.Kind == recipe.Station)), recipe.Station.ToString());
        }

        [Test]
        public void WhatStandsInTheWorldAsAThingOfItsOwnIsSaidByTheItem()
        {
            CollectionAssert.AreEquivalent(
                new[] { "Lamp", "Workbench", "Chest", "Door", "Table", "Chair", "Bed", "Practice dummy", "Forge 2", "Hook",
                    "Lamp post", "Paper lantern", "Pearl lamp", "Popper", "Dinner bell", "Boat", "Apple tree", "Forge 3", "Turnip lamp", "Cone lamp", "Shade lamp", "Brewing Shelf" }.Concat(House),
                Items().Where(item => item.PlacesObject).Select(item => item.Name));
            foreach (Item item in Items())
            {
                Assert.IsFalse(item.PlacesObject && item.Block != BlockKind.None, $"{item.Name} places one or the other.");
                if (item.Group == ItemGroup.Block)
                    Assert.IsTrue(item.PlacesObject || item.Block != BlockKind.None || item.Wall != WallKind.None, $"{item.Name} is something you place.");
            }
        }

        [Test]
        public void TheBagSortsTheNewThingsOntoTheirPages()
        {
            CollectionAssert.AreEquivalent(
                new[] { "Stray Hand", "Springbow", "Pocket Candle", "Walking Kettle", "Nine Skips", "Street Lamp", "Low Note", "Grumpy Box", "Porch Light", "Button Mice", "Doorknocker",
                    "Pond on a Stick", "Stay There", "Ten Drops", "Little Uncle", "Sleepy Bells", "Snow Roller", "Icicle", "Thigh Bone", "Bell Pull", "Under Glass", "Camel Spit", "The Other Boot", "Returned Post", "Conker", "Cold Nose", "Long Sting" },
                Items().Where(item => item.Group == ItemGroup.Weapon).Select(item => item.Name));
            CollectionAssert.AreEquivalent(
                new[] { "Snipper axe", "Snipper hammer", "Rope shot", "Bell pick", "Popper", "Scrap pick", "Axe", "Felt Soles", "Second Knot", "Spare Fuse", "Lamplighter brow plate", "Lamplighter coat", "Lamplighter boots", "Bouncing Boots", "Hard Head", "Turnip Grin", "Dirty Fingernails", "Soft Landing", "Round Eyes", "One More Coat", "Hold Your Breath", "Reel", "Bucket and Spade", "Shopping List", "Thumb Skates", "Hammer", "Parasol Hat", "Wooden Head", "Bun", "Cold bun", "Pot of paint", "Paintbrush", "Paint roller", "Scraper", "Latchkey" },
                Items().Where(item => item.Group == ItemGroup.Other).Select(item => item.Name));
            foreach (string material in ((Dictionary<string, object>)Sheet()["materials"]).Keys)
                foreach (Item item in Items().Where(item => item.Name == material && item.Block == BlockKind.None))
                    Assert.AreEqual(ItemGroup.Material, item.Group, material);
            Assert.AreEqual(ItemGroup.Material, Item.Of(ItemKind.BrassBar).Group);
        }

        [Test]
        public void BlocksMaterialsAndShotsGo999ToAPlaceBunsAndPaintToolsOneAndAllElse99()
        {
            // Platform, brick and glass are Blocks without a BlockKind yet. A lamp has always lain with the Blocks.
            // A special shot is used up by the hundred.
            var alsoMany = new[] { "Platform", "Brick", "Glass", "Lamp", "Turnip lamp", "Cone lamp", "Shade lamp", "Rope shot" };
            foreach (Item item in Items())
            {
                bool many = item.Group == ItemGroup.Material || item.Block != BlockKind.None || item.Wall != WallKind.None || alsoMany.Contains(item.Name);
                bool single = item.Kind is ItemKind.Bun or ItemKind.ColdBun or ItemKind.Brush or ItemKind.PaintRoller or ItemKind.Scraper;
                Assert.AreEqual(single ? 1 : many ? 999 : 99, item.Largest, item.Name);
            }
        }

        private static IEnumerable<Item> Items() =>
            Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Skip(1).Select(Item.Of);

        private static int Number(object number) => (int)(double)number;

        /// <summary>
        /// tools/recipes.json, found upwards from this very file, so that it is the same under tools/rules.py and in
        /// Unity. Where the tests run without the sources, as in a built player, these tests are skipped. In the
        /// repository without the file they fail.
        /// </summary>
        private static Dictionary<string, object> Sheet([CallerFilePath] string here = "")
        {
            for (var folder = new FileInfo(Path.GetFullPath(here)).Directory; folder != null; folder = folder.Parent)
            {
                string file = Path.Combine(folder.FullName, "tools", "recipes.json");
                if (File.Exists(file))
                {
                    int at = 0;
                    return (Dictionary<string, object>)Json(File.ReadAllText(file), ref at);
                }
                if (Directory.Exists(Path.Combine(folder.FullName, "game", "Assets")))
                    Assert.Fail($"{file} is missing.");
            }
            Assert.Ignore("The sources are not here, so there is no tools/recipes.json to compare with.");
            return null;
        }

        // Just enough JSON for that one file. Unity's tests have no reader for it without another package.
        private static object Json(string text, ref int at)
        {
            char first = Next(text, ref at);
            if (first == '{')
            {
                var map = new Dictionary<string, object>();
                while (Next(text, ref at) != '}')
                {
                    at--;
                    var key = (string)Json(text, ref at);
                    Assert.AreEqual(':', Next(text, ref at));
                    map.Add(key, Json(text, ref at));
                    if (Next(text, ref at) != ',')
                        at--;
                }
                return map;
            }
            if (first == '[')
            {
                var list = new List<object>();
                while (Next(text, ref at) != ']')
                {
                    at--;
                    list.Add(Json(text, ref at));
                    if (Next(text, ref at) != ',')
                        at--;
                }
                return list;
            }
            if (first == '"')
            {
                var word = new StringBuilder();
                for (; text[at] != '"'; at++)
                {
                    Assert.AreNotEqual('\\', text[at], "This reader knows no escapes.");
                    word.Append(text[at]);
                }
                at++;
                return word.ToString();
            }
            int start = at - 1;
            while (at < text.Length && !",]}".Contains(text[at]) && !char.IsWhiteSpace(text[at]))
                at++;
            string plain = text.Substring(start, at - start);
            if (plain == "true" || plain == "false")
                return plain == "true";
            return double.Parse(plain, CultureInfo.InvariantCulture);
        }

        private static char Next(string text, ref int at)
        {
            while (char.IsWhiteSpace(text[at]))
                at++;
            return text[at++];
        }
    }
}
