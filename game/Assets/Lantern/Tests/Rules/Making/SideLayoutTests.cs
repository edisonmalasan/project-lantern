using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Slice 1 of docs/sandbox/ticket-lands-places.md: the pieces of the Whitewood and the Singing Dunes.</summary>
    public sealed class SideLayoutTests
    {
        private const int Seeds = 10000;

        // The names in the sheet, whose tables give the widths.
        private static readonly Dictionary<SideKind, string> Names = new Dictionary<SideKind, string>
        {
            { SideKind.WhiteStair, "White Stair" }, { SideKind.FrozenFall, "Frozen fall and Ringing field" },
            { SideKind.FrozenLake, "Frozen lake" }, { SideKind.FirWood, "Old fir wood" },
            { SideKind.NeverbackRun, "Neverback's run" }, { SideKind.SandglassGround, "Old Sandglass's ground, with the oasis" },
            { SideKind.LeaningTower, "Leaning Tower" }, { SideKind.Ribs, "Ribs" }
        };

        private static readonly SideKind[] Whitewood = { SideKind.WhiteStair, SideKind.FrozenFall, SideKind.FrozenLake, SideKind.FirWood };
        private static readonly SideKind[] Dunes =
            { SideKind.NeverbackRun, SideKind.SandglassGround, SideKind.LeaningTower, SideKind.Ribs, SideKind.StoneShelf };

        private static SideLayout[][] drawn;

        // West and east of seeds 1 to 10,000, drawn once for all the tests.
        private static SideLayout[][] Drawn =>
            drawn ?? (drawn = Enumerable.Range(1, Seeds).Select(seed => SideLayout.Draw((ulong)seed).ToArray()).ToArray());

        private static void ForEveryLand(Action<SideLayout, string> check)
        {
            for (int i = 0; i < Seeds; i++)
                foreach (SideLayout side in Drawn[i])
                    check(side, $"seed {i + 1}, {side.Land}");
        }

        private static IEnumerable<SideLayout> All(SideLand land) => Drawn.Select(sides => sides.Single(side => side.Land == land));

        // From the World's edge to the Meadow, with the columns as on the west side.
        private static SidePart[] FromTheEdge(SideLayout side) =>
            side.IsEast ? side.Parts.Reverse().Select(part => new SidePart(part.Kind, 800 - part.X - part.Width, part.Width)).ToArray() : side.Parts.ToArray();

        private static int[] ShaftsFromTheEdge(SideLayout side) =>
            side.Shafts.Select(shaft => side.IsEast ? 800 - shaft - 4 : shaft).OrderBy(shaft => shaft).ToArray();

        [Test]
        public void EachLandCoversItsColumnsAndHasEachPieceOnce()
        {
            ForEveryLand((side, of) =>
            {
                int next = side.IsEast ? 600 : 14;
                foreach (SidePart part in side.Parts)
                {
                    Assert.AreEqual(next, part.X, of);
                    next = part.Right + 1;
                }
                Assert.AreEqual(side.IsEast ? 786 : 200, next, of);
                CollectionAssert.AreEquivalent(side.Land == SideLand.Whitewood ? Whitewood.Append(SideKind.Stretch) : Dunes,
                    side.Parts.Select(part => part.Kind), of);
            });
        }

        [Test]
        public void TheWidthsAreTheSheets()
        {
            string sheet = Sheets.Read("docs/sandbox/ticket-lands-places.md");
            foreach (SidePart part in Drawn[0].SelectMany(side => side.Parts))
                if (Names.TryGetValue(part.Kind, out string name))
                    Assert.IsTrue(sheet.Split('\n').Any(line => line.StartsWith($"| **{name}**", StringComparison.Ordinal) && line.Split('|')[2].Trim() == part.Width.ToString()),
                        $"{name}, {part.Width} wide");
                else
                    StringAssert.Contains(part.Kind == SideKind.Stretch ? $"The other {part.Width} columns are **a drawn stretch**"
                        : $"The other {part.Width} columns are **a stone shelf,**", sheet);
        }

        [Test]
        public void OneLandIsWestAndTheOtherEastAndTheSeedSaysWhich()
        {
            foreach (SideLayout[] sides in Drawn)
            {
                Assert.IsFalse(sides[0].IsEast);
                Assert.IsTrue(sides[1].IsEast);
                CollectionAssert.AreEquivalent(new[] { SideLand.Whitewood, SideLand.SingingDunes }, sides.Select(side => side.Land));
            }
            Assert.That(Drawn.Count(sides => sides[0].Land == SideLand.Whitewood), Is.InRange(Seeds * 45 / 100, Seeds * 55 / 100));
        }

        // Every one of so many orders comes, and none is rare.
        private static void AssertEven(int many, IEnumerable<string> things)
        {
            Dictionary<string, int> counts = things.GroupBy(thing => thing).ToDictionary(group => group.Key, group => group.Count());
            Assert.AreEqual(many, counts.Count, string.Join("; ", counts.Keys));
            foreach (KeyValuePair<string, int> one in counts)
                Assert.That(one.Value, Is.InRange(Seeds / many * 6 / 10, Seeds / many * 14 / 10), one.Key);
        }

        [Test]
        public void TheWhitewoodHasAll24OrdersAndItsStretchAnywhere()
        {
            AssertEven(24, All(SideLand.Whitewood).Select(side => string.Join(" ",
                FromTheEdge(side).Where(part => part.Kind != SideKind.Stretch).Select(part => part.Kind))));
            AssertEven(5, All(SideLand.Whitewood).Select(side => Array.FindIndex(FromTheEdge(side), part => part.Kind == SideKind.Stretch).ToString()));
            AssertEven(5, All(SideLand.Whitewood).Select(side => side.Parts.Single(part => part.Kind == SideKind.Stretch).Form.ToString()));
        }

        [Test]
        public void TheDunesHaveAll42OrdersAndTheRunIsInTheOuterHalf()
        {
            AssertEven(42, All(SideLand.SingingDunes).Select(side => string.Join(" ", FromTheEdge(side).Select(part => part.Kind))));
            foreach (SideLayout side in All(SideLand.SingingDunes))
            {
                SideKind[] kinds = FromTheEdge(side).Select(part => part.Kind).ToArray();
                int run = Array.IndexOf(kinds, SideKind.NeverbackRun);
                Assert.LessOrEqual(run, 1);
                Assert.Greater(Array.IndexOf(kinds, SideKind.SandglassGround), run, "Old Sandglass is nearer to the Meadow.");
            }
        }

        [Test]
        public void OnlyAStretchHasAForm() =>
            ForEveryLand((side, of) => Assert.IsTrue(side.Parts.All(part => part.Form != SideForm.None == (part.Kind == SideKind.Stretch)), of));

        [Test]
        public void EveryPieceComesBothWaysRoundOnBothSides()
        {
            var seen = new HashSet<(SideKind, bool, bool)>();
            ForEveryLand((side, of) => seen.UnionWith(side.Parts.Select(part => (part.Kind, part.Flipped, side.IsEast))));
            Assert.AreEqual((Whitewood.Length + 1 + Dunes.Length) * 4, seen.Count);
        }

        [Test]
        public void TwoWaysDownAreAtJointsAndFarFromEachOther()
        {
            ForEveryLand((side, of) =>
            {
                SidePart[] parts = FromTheEdge(side);
                int[] shafts = ShaftsFromTheEdge(side);
                Assert.AreEqual(2, shafts.Length, of);
                Assert.GreaterOrEqual(shafts[1] - shafts[0], 60, of);
                foreach (int shaft in shafts)
                {
                    int[] columns = Enumerable.Range(shaft, 4).ToArray();
                    // All four over one slot of chambers.
                    Assert.AreEqual(1, columns.Select(x => (x - 16) / 48).Distinct().Count(), $"{of}: {shaft}");
                    int joint = Enumerable.Range(1, 4).Single(i => shaft <= parts[i].X && shaft + 4 >= parts[i].X);
                    SidePart before = parts[joint - 1], after = parts[joint];
                    // Two columns of each, and none of Neverback's run.
                    int wanted = before.Kind == SideKind.NeverbackRun ? after.X : after.Kind == SideKind.NeverbackRun ? after.X - 4 : after.X - 2;
                    Assert.AreEqual(wanted, shaft, $"{of}: at {before} and {after}");
                }
            });
        }

        [Test]
        public void TheWaysDownAreNotAlwaysAtTheSameJoints()
        {
            foreach (SideLand land in new[] { SideLand.Whitewood, SideLand.SingingDunes })
                Assert.Greater(All(land).Select(side => string.Join(" ", ShaftsFromTheEdge(side).Select(shaft =>
                    Array.FindIndex(FromTheEdge(side), part => shaft < part.X || shaft == part.X)))).Distinct().Count(), 2, land.ToString());
        }

        [Test]
        public void WithTheSamePiecesInTheSameOrderTheWaysDownStillDiffer()
        {
            foreach (SideLand land in new[] { SideLand.Whitewood, SideLand.SingingDunes })
                Assert.IsTrue(All(land).GroupBy(side => string.Join(" ", FromTheEdge(side).Select(part => part.Kind)))
                    .Any(same => same.Select(side => string.Join(" ", ShaftsFromTheEdge(side))).Distinct().Count() > 1), land.ToString());
        }

        [Test]
        public void TheSameSeedGivesTheSameLandsAndAnotherAttemptOthers()
        {
            string Text(IEnumerable<SideLayout> sides) => string.Join("; ", sides.Select(side => side.ToString()));
            for (ulong seed = 1; seed <= 20; seed++)
                Assert.AreEqual(Text(SideLayout.Draw(seed)), Text(SideLayout.Draw(seed)));
            Assert.Greater(Enumerable.Range(1, 20).Count(seed => Text(SideLayout.Draw((ulong)seed)) != Text(SideLayout.Draw((ulong)seed, 1))), 15);
        }
    }
}
