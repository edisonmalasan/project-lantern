using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Slice 1 of docs/sandbox/ticket-small-world.md: the reserved places of the Small World are the sheet's.</summary>
    public sealed class SmallPlacesTests
    {
        private static readonly Dictionary<string, SmallKind> Kinds = new Dictionary<string, SmallKind>
        {
            { "road", SmallKind.Road }, { "footprint", SmallKind.Footprint }, { "later_hall", SmallKind.LaterHall },
            { "basin", SmallKind.Basin }, { "approach", SmallKind.Approach }, { "nook", SmallKind.Nook }, { "wick", SmallKind.Wick }
        };

        private static readonly Dictionary<string, SmallSide> Sides = new Dictionary<string, SmallSide>
        {
            { "none", SmallSide.None }, { "west", SmallSide.West }, { "east", SmallSide.East }, { "both", SmallSide.Both },
            { "top", SmallSide.Top }, { "bottom", SmallSide.Bottom }, { "surface", SmallSide.Surface }, { "sky", SmallSide.Sky }
        };

        private static SmallPlace Of(string name) => SmallPlaces.All.Single(place => place.Name == name);

        // The tables of the sheet, [world] first. It knows only what the sheet uses, and fails on any other line.
        private static List<Dictionary<string, string>> ReadSheet()
        {
            var tables = new List<Dictionary<string, string>>();
            bool isInList = false;
            foreach (string whole in Sheets.Read("docs/sandbox/maker/places.toml").Split('\n'))
            {
                string line = whole.Trim();
                if (isInList)
                {
                    Assert.IsTrue(line == "]" || line.StartsWith("\""), $"In a list: {line}");
                    isInList = line != "]";
                    continue;
                }
                if (line == "" || line.StartsWith("#"))
                    continue;
                if (line == "[world]" || line == "[[place]]")
                {
                    Assert.AreEqual(tables.Count == 0, line == "[world]", "[world] is first and there once.");
                    tables.Add(new Dictionary<string, string>());
                    continue;
                }
                string[] sides = line.Split(new[] { " = " }, 2, System.StringSplitOptions.None);
                Assert.IsTrue(sides.Length == 2 && tables.Count > 0, $"Not a line of the sheet: {line}");
                string value = sides[1];
                isInList = value == "[";
                bool isText = value.Length > 1 && value.StartsWith("\"") && value.EndsWith("\"");
                bool isList = isInList || value.StartsWith("[") && value.EndsWith("]");
                Assert.IsTrue(isText || isList || value == "true" || int.TryParse(value, out _), $"Not a value: {line}");
                tables.Last().Add(sides[0], isText ? value.Substring(1, value.Length - 2) : value);
            }
            return tables;
        }

        private static int Number(Dictionary<string, string> table, string key) => int.Parse(table[key], CultureInfo.InvariantCulture);

        private static Area AreaOf(Dictionary<string, string> table) =>
            new Area(Number(table, "x"), Number(table, "y"), Number(table, "width"), Number(table, "height"));

        [Test]
        public void EveryLineOfTheTableIsTheSheets()
        {
            List<Dictionary<string, string>> sheet = ReadSheet();
            Dictionary<string, string> world = sheet[0];
            Assert.AreEqual((SmallPlaces.Width, SmallPlaces.Height, SmallPlaces.Edge, SmallPlaces.FlatRow),
                (Number(world, "width"), Number(world, "height"), Number(world, "edge"), Number(world, "surface_y")));

            string[] written = sheet.Skip(1).Select(place => new SmallPlace(Kinds[place["kind"]], place["name"], AreaOf(place), Sides[place["approach_side"]],
                place.TryGetValue("for_place", out string of) || place.TryGetValue("within", out of) ? of : null).ToString()).ToArray();
            Assert.AreEqual(151, written.Length);
            CollectionAssert.AreEqual(written, SmallPlaces.All.Select(place => place.ToString()));
        }

        [Test]
        public void TheBandsCoverTheWorldInTheWidthsOfTheSheet()
        {
            int next = 0;
            foreach (SmallBand band in SmallPlaces.Bands)
            {
                Assert.AreEqual(next, band.From, band.ToString());
                next = band.To + 1;
            }
            Assert.AreEqual(2000, next);

            // The last row is the sum.
            List<string[]> rows = Sheets.Table(Sheets.Read("docs/sandbox/lands-fit.md"), "### Width of a Small World");
            CollectionAssert.AreEqual(rows.Take(rows.Count - 1).Select(row => int.Parse(row[2])),
                SmallPlaces.Bands.Select(band => band.To - band.From + 1));

            SmallBand Band(string name) => SmallPlaces.Bands.Single(band => band.Name == name);
            Assert.AreEqual((SmallPlaces.City.X, SmallPlaces.City.Right), (Band("Long Meadow").From, Band("Long Meadow").To),
                "The City lies under the whole Meadow.");
            Assert.AreEqual("(682, 270) to (1107, 410)", SmallPlaces.City.ToString());
        }

        [Test]
        public void EveryBasinHoldsItsFill()
        {
            CollectionAssert.AreEqual(SmallPlaces.All.Where(place => place.Kind == SmallKind.Basin).Select(place => place.Name).Append("cistern_tank"),
                SmallPlaces.Basins.Select(basin => basin.Name));
            foreach (SmallBasin basin in SmallPlaces.Basins)
            {
                Area outline = Of(basin.Name).Bounds;
                foreach (Area fill in basin.Fills)
                {
                    Assert.IsTrue(fill.X >= outline.X + 2 && fill.Right <= outline.Right - 2 && fill.Y == outline.Y + 2, $"{basin} in {outline}");
                    foreach (SmallPlace way in SmallPlaces.All.Where(place => place.Kind == SmallKind.Approach && place.For == basin.Name))
                        Assert.Greater(way.Bounds.Y, fill.Top, $"{way} would let it out");
                }
                // The outermost columns are full: nothing of a basin is forgotten.
                Assert.AreEqual((outline.X + 2, outline.Right - 2), (basin.Fills.First().X, basin.Fills.Last().Right), basin.ToString());
            }

            // The rows and the divider of places-step-3.md.
            string[] says = SmallPlaces.Basins.Select(basin => $"{basin.Kind} to {string.Join(" and ", basin.Fills.Select(fill => fill.Top))}").ToArray();
            CollectionAssert.AreEqual(new[] { "Molten to 30", "Molten to 30", "Molten to 30", "Molten to 30", "Water to 183 and 183", "Water to 207" }, says);
            Area[] lake = SmallPlaces.Basins.Single(basin => basin.Name == "lampcap_lake").Fills.ToArray();
            Assert.AreEqual((1569, 1573), (lake[0].Right, lake[1].X));
        }

        [Test]
        public void EachNookHasTheColumnsOfItsSheet()
        {
            string sheet = Sheets.Read("docs/sandbox/places-two.md");
            // Flames 13 and 14 are of later steps. A row for several has the columns of each.
            IEnumerable<string> Columns(string from, int rows) =>
                Sheets.Table(sheet, from).Take(rows).SelectMany(row => row[2].Split(',')).Select(columns => columns.Trim());
            string[] written = Columns("**Spare flames: 12", 4).Concat(Columns("### The rare finds", 5)).ToArray();

            CollectionAssert.AreEqual(SmallPlaces.All.Where(place => place.Kind == SmallKind.Nook).Select(place => place.Name),
                SmallPlaces.Windows.Select(window => window.Name));
            Assert.AreEqual(23, written.Length);
            for (int i = 0; i < written.Length; i++)
            {
                NookWindow window = SmallPlaces.Windows[i];
                SmallPlace target = Of(window.Name);
                Assert.AreEqual((4, 3), (target.Bounds.Width, target.Bounds.Height));
                Assert.IsTrue(window.Feet.Contains(new Spot(target.Bounds.X, target.Bounds.Y)), window.ToString());

                string rows = $"{window.Feet.Y} to {window.Feet.Top}";
                if (window.Name == "rare_1" || window.Name == "rare_2")
                {
                    Assert.AreEqual("1 x 1", $"{window.Feet.Width} x {window.Feet.Height}", window.Name);
                    continue;
                }
                Assert.AreEqual(written[i], $"{window.Feet.X}–{window.Feet.Right + 3}", window.Name);
                // A road's floor is its lowest row.
                Assert.AreEqual(i < 2 ? "395 to 415" : target.Bounds.Y == 351 ? "351 to 351" : "141 to 141", rows, window.Name);
            }
            Assert.AreEqual((350, 140), (Of("road_street").Bounds.Y, Of("road_lower_caverns").Bounds.Y));
        }

        [Test]
        public void TheWorldCanBeTurnedRound()
        {
            var hall = new SmallPlace(SmallKind.Footprint, "ice_hall", new Area(520, 385, 40, 14), SmallSide.West);
            Assert.AreEqual(new SmallPlace(SmallKind.Footprint, "ice_hall", new Area(1440, 385, 40, 14), SmallSide.East).ToString(),
                hall.Mirrored().ToString());
            Assert.AreEqual(SmallSide.West, SmallPlaces.Mirrored(SmallSide.East));
            foreach (SmallSide side in new[] { SmallSide.None, SmallSide.Both, SmallSide.Top, SmallSide.Bottom, SmallSide.Surface, SmallSide.Sky })
                Assert.AreEqual(side, SmallPlaces.Mirrored(side));
            Assert.AreEqual(new Spot(1999, 7), SmallPlaces.Mirrored(new Spot(0, 7)));

            SmallBasin lake = SmallPlaces.Basins.Single(basin => basin.Name == "lampcap_lake").Mirrored();
            Assert.AreEqual("lampcap_lake Water (418, 168) to (426, 183), (430, 168) to (477, 183)", lake.ToString(),
                "The little pool is to the west now.");

            CollectionAssert.AreEqual(SmallPlaces.All.Select(place => place.ToString()),
                SmallPlaces.All.Select(place => place.Mirrored().Mirrored().ToString()));
            CollectionAssert.AreEqual(SmallPlaces.Basins.Select(basin => basin.ToString()),
                SmallPlaces.Basins.Select(basin => basin.Mirrored().Mirrored().ToString()));
        }
    }
}
