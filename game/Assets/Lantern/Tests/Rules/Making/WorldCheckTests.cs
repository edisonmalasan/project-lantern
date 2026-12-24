using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The drawn Worlds of docs/sandbox/first-world-maker.md, section 5, and what one change breaks.</summary>
    public sealed class WorldCheckTests
    {
        private static readonly string[] Good =
        {
            "E......................................E",
            "E......................................E",
            "E......................................E",
            "E......................................E",
            "E....................========..........E",
            "E....................=......=..........E",
            "E..........o.........=......=..........E",
            "E..T.................=......=..........E",
            "E..T.............................T.....E",
            "E..T.H...S...L..g................T..p..E",
            "E###########---########################E",
            "E###########..vvvv#####################E",
            "E###########...########################E",
            "E###........---...............####rr###E",
            "E#W#..........................ssss#####E",
            "E###.p..m........c............ssss#####E",
            "E##################hhhhhh#####ssss#####E",
            "EEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEE",
        };

        private static WorldRecipe SmallRecipe => new WorldRecipe
        {
            Width = 40, Height = 18, Edge = 1, IsFull = false, StartColumn = 9, BrassNear = 4, BrassNearColumns = 12,
            Finds = new Dictionary<FindKind, Amount>
            {
                { FindKind.Tree, new Amount(2, 2) }, { FindKind.ScrapHeap, new Amount(1, 1) }, { FindKind.Glowbud, new Amount(1, 1) },
                { FindKind.Pot, new Amount(2, 2) }, { FindKind.Lampcap, new Amount(1, 1) }, { FindKind.Chest, new Amount(1, 1) },
                { FindKind.StreetLamp, new Amount(1, 1) },
            }
        };

        /// <summary>The numbers of the checks that fail, such as "C04 C05".</summary>
        private static string FailuresOf(string[] rows)
        {
            var drawn = new DrawnWorld(rows);
            drawn.Plan.BelfryFloor = new Spot(24, 8);
            drawn.Plan.Belfry = new Area(21, 8, 8, 6);
            return string.Join(" ", WorldCheck.Failures(drawn.World, drawn.Plan, SmallRecipe).Select(line => line.Substring(0, 3)));
        }

        /// <summary>The good World with other letters from this column on in this row, 0 at the bottom.</summary>
        private static string[] With(int x, int y, string letters, string[] rows = null)
        {
            rows = (string[])(rows ?? Good).Clone();
            string row = rows[17 - y];
            rows[17 - y] = row.Substring(0, x) + letters + row.Substring(x + letters.Length);
            return rows;
        }

        [Test]
        public void TheGoodWorldPassesEveryCheck() => Assert.AreEqual("", FailuresOf(Good));

        [Test]
        public void ABelfryWithStoneDoorsFails()
        {
            string[] rows = With(21, 9, "#......#", With(21, 8, "#......#"));

            Assert.AreEqual("C04 C05", FailuresOf(rows));
        }

        [Test]
        public void AChestSealedInHardStoneFails()
        {
            string[] rows = With(16, 4, "hhh", With(16, 3, "h.h", With(16, 2, "hch")));

            Assert.AreEqual("C05", FailuresOf(rows));
        }

        [Test]
        public void EachCheckFindsItsFault()
        {
            Assert.AreEqual("C01", FailuresOf(With(0, 12, ".")), "a hole in the edge");
            Assert.AreEqual("C01", FailuresOf(With(30, 6, "=")), "a frame in the ground");
            Assert.AreEqual("C02", FailuresOf(With(11, 8, "L..")), "the lamp only two columns away");
            Assert.AreEqual("C03", FailuresOf(With(5, 8, ".")), "no Scrap heap");
            Assert.AreEqual("C03", FailuresOf(With(6, 8, "H")), "two Scrap heaps");
            Assert.AreEqual("C07", FailuresOf(With(14, 6, "#")), "one brass less");
            Assert.AreEqual("C08", FailuresOf(With(34, 3, ".")), "a hole under the rubble");
        }

        [Test]
        public void AStreetLampBehindHardStoneFails()
        {
            // Hard all around it, but for the side of the edge.
            string[] rows = With(1, 5, "hhhh", With(1, 4, "hhhh", With(1, 3, "hWhh", With(1, 2, "hhhh", With(1, 1, "hhhh")))));

            Assert.AreEqual("C06", FailuresOf(rows));
        }

        [Test]
        public void APitNobodyCanDigOutOfFails()
        {
            string[] rows = With(35, 4, "h#h", With(35, 3, "h#h", With(35, 2, "h#h", With(35, 1, "hhh"))));

            Assert.AreEqual("C09", FailuresOf(rows));
        }
    }
}
