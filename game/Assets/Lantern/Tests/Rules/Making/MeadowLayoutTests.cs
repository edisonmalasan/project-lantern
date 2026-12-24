using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Slice 1 of docs/sandbox/ticket-meadow.md: the pieces and stretches of the Long Meadow.</summary>
    public sealed class MeadowLayoutTests
    {
        private static readonly MeadowKind[] Pieces =
            { MeadowKind.Pond, MeadowKind.StallPlot, MeadowKind.CrookedHouse, MeadowKind.MillHill, MeadowKind.DarkWood };

        private static MeadowLayout[] drawn;

        // Seeds 1 to 10,000, drawn once for all the tests that look at every seed.
        private static MeadowLayout[] Drawn =>
            drawn ?? (drawn = Enumerable.Range(1, 10000).Select(seed => MeadowLayout.Draw((ulong)seed)).ToArray());

        private static void ForEverySeed(Action<IReadOnlyList<MeadowPart>, string> check)
        {
            for (int i = 0; i < Drawn.Length; i++)
                check(Drawn[i].Parts, $"seed {i + 1}");
        }

        private static MeadowPart One(IReadOnlyList<MeadowPart> parts, MeadowKind kind) => parts.Single(part => part.Kind == kind);

        // 0 west of the near way down, 1 between the start and the Belfry, 2 east of the Belfry's way down; -1 none.
        private static int AreaOf(MeadowPart part) =>
            part.X >= 208 && part.Right <= 343 ? 0
            : part.X >= 420 && part.Right <= 485 ? 1
            : part.X >= 532 && part.Right <= 591 ? 2
            : -1;

        private static int Sharing(IReadOnlyList<MeadowPart> parts) =>
            Pieces.Aggregate(0, (code, piece) => code * 3 + AreaOf(One(parts, piece)));

        private static string Layout(IReadOnlyList<MeadowPart> parts) => string.Join(" ",
            parts.Where(part => Pieces.Contains(part.Kind)).Select(part => $"{AreaOf(part)}{part.Kind}"));

        [Test]
        public void TheWidthsAndTheFixedColumnsAreTheSheets()
        {
            string sheet = Sheets.Read("docs/sandbox/ticket-meadow.md");
            var names = new[] { "Pond green", "Stall plot", "Crooked house", "Mill hill", "Dark wood" };
            List<string[]> rows = Sheets.Table(sheet, "| Piece | Wide |").ToList();
            for (int i = 0; i < Pieces.Length; i++)
            {
                string[] row = rows.Single(cells => cells[0].StartsWith(names[i], StringComparison.Ordinal));
                int wide = int.Parse(row[1].Split(' ')[0]);
                Assert.AreEqual(wide, One(Drawn[0].Parts, Pieces[i]).Width, names[i]);
            }
            foreach (string columns in new[] { "| 344–359 |", "| 360–385 |", "| 380–419 |", "| 486–525 |", "| 526–531 |" })
                StringAssert.Contains(columns, sheet);
        }

        [Test]
        public void ItCoversTheMeadowFromEndToEndAndNothingOverlaps()
        {
            ForEverySeed((parts, seed) =>
            {
                int next = 208;
                foreach (MeadowPart part in parts)
                {
                    Assert.AreEqual(next, part.X, seed);
                    Assert.Greater(part.Width, 0, seed);
                    next = part.Right + 1;
                }
                Assert.AreEqual(592, next, seed);
            });
        }

        [Test]
        public void TheFixedPlacesStandWhereTheTableSays()
        {
            ForEverySeed((parts, seed) =>
            {
                MeadowPart start = One(parts, MeadowKind.Start), belfry = One(parts, MeadowKind.Belfry);
                Assert.AreEqual((380, 40), (start.X, start.Width), seed);
                Assert.AreEqual((486, 40), (belfry.X, belfry.Width), seed);
                MeadowPart near = parts.Single(part => part.Kind == MeadowKind.WayDown && part.X == 360);
                Assert.AreEqual(20, near.Width, seed);
                MeadowPart far = parts.Single(part => part.Kind == MeadowKind.WayDown && part.X == 526);
                Assert.AreEqual((6, (int?)527), (far.Width, far.ShaftX), seed);
                MeadowPart between = parts.Single(part => part.X == 344);
                Assert.AreEqual((MeadowKind.Stretch, 16), (between.Kind, between.Width), seed);
            });
        }

        [Test]
        public void TheNearShaftIs15To40FromTheStartAndAnywhereThere()
        {
            var seen = new HashSet<int>();
            ForEverySeed((parts, seed) =>
            {
                MeadowPart near = parts.Single(part => part.Kind == MeadowKind.WayDown && part.X == 360);
                int shaft = near.ShaftX.Value;
                Assert.GreaterOrEqual(shaft, 360, seed);
                Assert.LessOrEqual(shaft + 3, near.Right, seed);
                seen.Add(shaft);
            });
            CollectionAssert.AreEquivalent(Enumerable.Range(360, 17), seen);
        }

        [Test]
        public void EachPieceIsThereOnceWhereItMayStand()
        {
            ForEverySeed((parts, seed) =>
            {
                foreach (MeadowKind piece in Pieces)
                    Assert.GreaterOrEqual(AreaOf(One(parts, piece)), 0, $"{seed}: {piece}");
                Assert.AreNotEqual(1, AreaOf(One(parts, MeadowKind.Pond)), seed);
                Assert.AreNotEqual(1, AreaOf(One(parts, MeadowKind.DarkWood)), seed);
                MeadowPart pond = One(parts, MeadowKind.Pond), stall = One(parts, MeadowKind.StallPlot);
                if (AreaOf(pond) == 0)
                    Assert.LessOrEqual(pond.X, 261, seed);
                // Between the start and the Belfry the plot is only the last, beside the Belfry.
                if (AreaOf(stall) == 1)
                    Assert.AreEqual(485, stall.Right, seed);
            });
        }

        [Test]
        public void ThePondEnds80FromTheStartAndTheStallPlotIs40()
        {
            ForEverySeed((parts, seed) =>
            {
                MeadowPart pond = One(parts, MeadowKind.Pond), stall = One(parts, MeadowKind.StallPlot);
                Assert.GreaterOrEqual(Math.Max(400 - pond.Right, pond.X - 400), 80, seed);
                // The plot is the middle 30 of its piece.
                Assert.GreaterOrEqual(Math.Max(400 - (stall.Right - 2), stall.X + 2 - 400), 40, seed);
            });
        }

        [Test]
        public void TheWestWayDownHasItsShaftIn258To303AndNoPieceHasAShaft()
        {
            var seen = new HashSet<int>();
            ForEverySeed((parts, seed) =>
            {
                MeadowPart way = parts.Single(part => part.Kind == MeadowKind.WayDown && AreaOf(part) == 0);
                Assert.AreEqual((8, (int?)(way.X + 2)), (way.Width, way.ShaftX), seed);
                Assert.GreaterOrEqual(way.ShaftX.Value, 258, seed);
                Assert.LessOrEqual(way.ShaftX.Value + 3, 303, seed);
                seen.Add(way.ShaftX.Value);
                Assert.AreEqual(3, parts.Count(part => part.ShaftX != null), seed);
                Assert.IsTrue(parts.All(part => part.ShaftX == null || part.Kind == MeadowKind.WayDown), seed);
            });
            Assert.AreEqual(258, seen.Min());
            Assert.AreEqual(300, seen.Max());
        }

        [Test]
        public void AStretchIs12OrMoreAndLessIsLevelGrass()
        {
            int grass = 0;
            ForEverySeed((parts, seed) =>
            {
                foreach (MeadowPart part in parts)
                {
                    if (part.Kind == MeadowKind.Stretch)
                    {
                        Assert.GreaterOrEqual(part.Width, 12, seed);
                        Assert.AreNotEqual(MeadowForm.None, part.Form, seed);
                    }
                    else
                        Assert.AreEqual(MeadowForm.None, part.Form, seed);
                    if (part.Kind == MeadowKind.Grass)
                    {
                        Assert.Less(part.Width, 12, seed);
                        grass++;
                    }
                }
            });
            Assert.Greater(grass, 0);
        }

        [Test]
        public void ThereAreThreeCottagesAndAnOakGrove()
        {
            ForEverySeed((parts, seed) =>
            {
                Assert.AreEqual(3, parts.Count(part => part.Form == MeadowForm.CottageGarden), seed);
                Assert.GreaterOrEqual(parts.Count(part => part.Form == MeadowForm.OakGrove), 1, seed);
                foreach (MeadowPart grove in parts.Where(part => part.Form == MeadowForm.OakGrove))
                    Assert.GreaterOrEqual(grove.Width, 20, seed);
            });
        }

        [Test]
        public void NoFormStandsTwiceSideBySide()
        {
            ForEverySeed((parts, seed) =>
            {
                MeadowForm last = MeadowForm.None;
                foreach (MeadowPart part in parts)
                    if (part.Kind == MeadowKind.Stretch)
                    {
                        Assert.AreNotEqual(last, part.Form, $"{seed}, column {part.X}");
                        last = part.Form;
                    }
                    else if (part.Kind != MeadowKind.Grass)
                        last = MeadowForm.None;
            });
        }

        [Test]
        public void EveryFormIsDrawnAndAPieceStandsEitherWayRound()
        {
            var parts = Drawn.Take(500).SelectMany(layout => layout.Parts).ToList();

            CollectionAssert.AreEquivalent(Enum.GetValues(typeof(MeadowForm)).Cast<MeadowForm>(),
                parts.Select(part => part.Form).Distinct());
            foreach (MeadowKind piece in Pieces)
                Assert.AreEqual(2, parts.Where(part => part.Kind == piece).Select(part => part.Flipped).Distinct().Count(), $"{piece}");
        }

        [Test]
        public void TheSameSeedGivesTheSameListAndAnotherAttemptAnother()
        {
            string Text(MeadowLayout layout) => string.Join("; ", layout.Parts);

            for (ulong seed = 1; seed <= 50; seed++)
                Assert.AreEqual(Text(MeadowLayout.Draw(seed)), Text(MeadowLayout.Draw(seed)));
            Assert.AreEqual(50, Drawn.Take(50).Select(Text).Distinct().Count());
            Assert.AreNotEqual(Text(MeadowLayout.Draw(7)), Text(MeadowLayout.Draw(7, 1)));
        }

        [Test]
        public void TheSharingIsDrawnFirstSoAll35ComeSoon()
        {
            var sharings = Drawn.Take(1000).Select(layout => Sharing(layout.Parts)).ToList();

            Assert.AreEqual(35, sharings.Distinct().Count());
            // Each about as often as the others: 1,000 over 35.
            Assert.GreaterOrEqual(sharings.GroupBy(code => code).Min(group => group.Count()), 12);
            // The pond is east of the start in 7 of the 35.
            Assert.AreEqual(7, Drawn.Where(layout => AreaOf(One(layout.Parts, MeadowKind.Pond)) == 2)
                .Select(layout => Sharing(layout.Parts)).Distinct().Count());
        }

        [Test]
        public void All148LayoutsAppear()
        {
            Assert.AreEqual(148, Drawn.Select(layout => Layout(layout.Parts)).Distinct().Count());
        }

        [Test]
        public void MirroredItIsTheSameMeadowTheOtherWayRound()
        {
            foreach (MeadowLayout layout in Drawn.Take(100))
            {
                MeadowLayout mirrored = layout.Mirrored();

                Assert.AreEqual(layout.Parts.Count, mirrored.Parts.Count);
                for (int i = 0; i < layout.Parts.Count; i++)
                {
                    MeadowPart part = layout.Parts[i], other = mirrored.Parts[layout.Parts.Count - 1 - i];
                    // A place at x, w wide, then stands at 800 - x - w; so does a shaft, 4 wide.
                    Assert.AreEqual((part.Kind, part.Form, 800 - part.X - part.Width, part.Width, !part.Flipped),
                        (other.Kind, other.Form, other.X, other.Width, other.Flipped));
                    Assert.AreEqual(800 - part.ShaftX - 4, other.ShaftX);
                }
                Assert.AreEqual(string.Join("; ", layout.Parts), string.Join("; ", mirrored.Mirrored().Parts));
            }
        }
    }
}
