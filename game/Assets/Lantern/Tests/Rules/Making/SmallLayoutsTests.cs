using System;
using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class SmallLayoutsTests
    {
        [Test]
        public void TheSamePiecesMeetAtTheirNewColumnsOnEitherSide()
        {
            for (ulong seed = 1; seed <= 200; seed++)
            {
                int attempt = 0;
                SmallPlan upright = null;
                while (attempt < 20 && (upright = SmallPlan.Draw(seed, attempt, false, out _)) == null)
                    attempt++;
                Assert.NotNull(upright, $"seed {seed}");
                MeadowLayout original = MeadowLayout.Draw(seed, attempt);
                var sides = SideLayout.Draw(seed, attempt);
                foreach (bool turned in new[] { false, true })
                {
                    string which = $"seed {seed} attempt {attempt} turned {turned}";
                    SmallPlan plan = turned ? SmallPlan.Draw(seed, attempt, true, out _) : upright;
                    Assert.NotNull(plan, which);
                    SmallLayouts layouts = SmallLayouts.Of(seed, attempt, plan);
                    WorldRecipe recipe = WorldRecipe.SmallFor(plan);
                    CheckMeadow(original, layouts.Meadow, turned, which);
                    Assert.AreEqual(2, layouts.Sides.Count, which);
                    Assert.False(layouts.Sides[0].IsEast, which);
                    Assert.True(layouts.Sides[1].IsEast, which);
                    foreach (SideLayout side in layouts.Sides)
                        CheckSide(sides.Single(old => old.Land == side.Land), side, recipe, turned, which);

                    var shafts = layouts.Sides.SelectMany(side => side.Shafts)
                        .Concat(layouts.Meadow.Parts.Where(part => part.ShaftX.HasValue).Select(part => part.ShaftX.Value));
                    var mouths = plan.Places.Where(place => place.Kind == SmallKind.Road && place.Bounds.Top == 420
                        && place.Name.Contains("_shaft_")).Select(place => place.Bounds.X);
                    CollectionAssert.AreEqual(mouths.OrderBy(x => x), shafts.OrderBy(x => x), which);
                    Assert.AreEqual(7, shafts.Count(), which);
                    CheckRecipe(recipe, layouts.Meadow, plan, which);
                }
            }
        }

        private static void CheckMeadow(MeadowLayout original, MeadowLayout moved, bool turned, string which)
        {
            int x = 693;
            var parts = turned ? moved.Parts.Reverse() : moved.Parts;
            var expected = original.Parts.Select(part =>
            {
                int width = part.Kind == MeadowKind.DarkWood ? 50 : part.Width;
                int? shaft = x + (part.ShaftX - part.X);
                var piece = new MeadowPart(part.Kind, turned ? 2000 - x - width : x, width, part.Form,
                    turned ? 1996 - shaft : shaft, part.Flipped != turned);
                x += width;
                return piece;
            }).ToArray();
            Assert.AreEqual(1097, x, which);
            CollectionAssert.AreEqual(expected, parts, which);
        }

        private static void CheckSide(SideLayout original, SideLayout moved, WorldRecipe recipe, bool turned, string which)
        {
            bool snow = original.Land == SideLand.Whitewood;
            Assert.AreEqual(snow == turned, moved.IsEast, which);
            int first = snow ? 496 : 1108;
            int last = snow ? 681 : 1293;
            int west = turned ? 1999 - last : first, east = turned ? 1999 - first : last;
            bool flip = moved.IsEast != original.IsEast;
            var pieces = flip ? original.Parts.Reverse() : original.Parts;
            int x = west;
            var expected = pieces.Select(part =>
            {
                var piece = new SidePart(part.Kind, x, part.Width, part.Form, part.Flipped != flip);
                x += part.Width;
                return piece;
            }).ToArray();
            Assert.AreEqual(east + 1, x, which);
            CollectionAssert.AreEqual(expected, moved.Parts, which);
            var columns = Enumerable.Range(west, east - west + 1);
            CollectionAssert.AreEqual(moved.IsEast ? columns.Reverse() : columns, recipe.PlantingColumns(moved), which);
            LandArea land = recipe.Areas.Single(area => area.Columns.Contains(west) && area.Columns.Contains(east));
            Assert.AreEqual(snow ? 220 : 240, land.Columns.Most - land.Columns.Least + 1, which);
            Assert.AreEqual(293, land.Down, which);
        }

        private static void CheckRecipe(WorldRecipe recipe, MeadowLayout meadow, SmallPlan plan, string which)
        {
            MeadowPart start = meadow.Parts.Single(part => part.Kind == MeadowKind.Start);
            Assert.AreEqual((2000, 600, 420), (recipe.Width, recipe.Height, recipe.FlatRow), which);
            Assert.AreEqual(plan.Start.X, recipe.StartColumn, which);
            Assert.AreEqual(new Amount(start.X, start.Right), recipe.StartFlat, which);
            Assert.AreEqual(plan.Crumb, recipe.Crumb, which);
            Assert.AreEqual(plan.CrumbPocket, recipe.CrumbPocket, which);
            Assert.AreEqual(plan.Mirrored ? SmallPlaces.Mirrored(SmallPlaces.City) : SmallPlaces.City, recipe.SunkCity, which);
            var middle = recipe.Areas.Single(area => area.Ground == BlockKind.MeadowSoil);
            Assert.AreEqual((recipe.SunkCity.X, recipe.SunkCity.Right, 407), (middle.Columns.Least, middle.Columns.Most, middle.Down), which);
            Assert.AreEqual(new Amount(411, 413), recipe.BurrowRows, which);
            Assert.LessOrEqual(recipe.BurrowRows.Most + recipe.DenHeight + 1, recipe.FlatRow, which);
            Assert.AreEqual(412, recipe.HighestBurrowFeet(416, recipe.TunnelHeight), which);
            Assert.AreEqual(413, recipe.HighestBurrowFeet(417, recipe.TunnelHeight), which);
            Assert.Less(recipe.HighestBurrowFeet(416, recipe.DenHeight), recipe.BurrowRows.Least, which);
            var bands = SmallPlaces.Bands.Where(band => band.Name != "Edge");
            var expected = plan.Mirrored ? bands.Reverse().Select(band => new Amount(1999 - band.To, 1999 - band.From))
                : bands.Select(band => new Amount(band.From, band.To));
            CollectionAssert.AreEqual(expected, recipe.Areas.Select(area => area.Columns), which);
        }

        [TestCase(30, 10)]
        [TestCase(50, 20)]
        public void TheDeadTreeStandsInTheMiddleAndTheSixTreesKeepTheirOrder(int width, int middle)
        {
            const BindingFlags inside = BindingFlags.NonPublic | BindingFlags.Instance;
            var recipe = new WorldRecipe { Width = 70, Height = 40, FlatRow = 10 };
            var maker = (WorldMaker)Activator.CreateInstance(typeof(WorldMaker), inside, null, new object[] { 1UL, 0, recipe }, null);
            var part = new MeadowPart(MeadowKind.DarkWood, 5, width);
            typeof(WorldMaker).GetMethod("PlantDarkWood", inside).Invoke(maker, new object[] { new Chance(1, 0, 43), part });
            var plan = (WorldPlan)typeof(WorldMaker).GetField("plan", inside).GetValue(maker);
            CollectionAssert.AreEqual(new[] { 5 + middle, 5 + middle + 9 },
                plan.Finds.Where(find => find.Kind == FindKind.Hook).Select(find => find.Spot.X));
            var trees = plan.Finds.Where(find => find.Kind == FindKind.Tree).Select(find => find.Spot.X - 5).ToArray();
            // Seed 1, step 43 in the original 30 columns, relative to the drawing's left edge.
            CollectionAssert.AreEqual(new[] { -9, -6, -4, 13, 16, 18 }, trees.Select(x => x - middle));
        }
    }
}
