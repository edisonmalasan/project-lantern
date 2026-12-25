using System;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>Seven Coats, held to docs/sandbox/first-lands-mobs.md (#85).</summary>
    public sealed class SevenCoatsTests
    {
        private static Mob Drift => Mob.Of(MobKind.SevenCoats);
        private static Mob Lower => Drift.At(40);
        private static Mob General => Drift.At(10);

        private static string Sheet => Sheets.Read("docs/sandbox/first-lands-mobs.md");

        private static float[] Said(string pattern)
        {
            Match match = Regex.Match(Sheet, pattern);
            Assert.IsTrue(match.Success, $"The sheet no longer says: {pattern}");
            return match.Groups.Cast<Group>().Skip(1)
                .Select(group => float.Parse(group.Value, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        }

        // ---- The sheet

        [Test]
        public void ItsLineInTheTable()
        {
            string[] row = Sheets.Table(Sheet, "## The numbers").Single(line => line[1] == "Seven Coats");
            var rush = (RushShape)Drift.Attack;

            Assert.AreEqual(row[0], $"{(int)MobKind.SevenCoats}");
            Assert.AreEqual(("Seven Coats", 2, MobMoves.Walks), (Drift.Name, Drift.Stage, Drift.Moves));
            Assert.AreEqual(row[4], $"{Drift.Health} ({Drift.Hits})");
            Assert.AreEqual(row[5], $"{Drift.Hit}");
            Assert.AreEqual(row[6], FormattableString.Invariant($"{Drift.Width} × {Drift.Height}"));
            Assert.AreEqual(row[7], FormattableString.Invariant($"{Drift.Speed}"));
            Assert.AreEqual(row[8], FormattableString.Invariant($"{Drift.Warning}"));
            Assert.AreEqual(row[9], FormattableString.Invariant($"{Drift.Rest}, fallen apart"));
            Assert.AreEqual(row[10], FormattableString.Invariant($"{Drift.Sight}"));
            Assert.AreEqual(row[11], FormattableString.Invariant($"Rushes {rush.Far} at {rush.Speed}"));
            Assert.IsFalse(Drift.IsOfTheDark);
        }

        [Test]
        public void WhatItsEntrySaysOfTheDrift()
        {
            var lance = (RushShape)Drift.Attack;
            CollectionAssert.AreEqual(Said(@"goes away when you are nearer than (\d+), comes when you are further than (\d+)"),
                new[] { Drift.KeepsFrom, Drift.KeepsTo });
            CollectionAssert.AreEqual(Said(@"the lance, ([\d.]+) before it and ([\d.]+) high"), new[] { lance.Ahead, lance.High });
            CollectionAssert.AreEqual(Said(@"sits in it and can: ([\d.]+) × ([\d.]+)"), new[] { Drift.RestsWide, Drift.RestsHigh });
            CollectionAssert.AreEqual(Said(@"Against a wall ([\d.]+) s"), new[] { Drift.RestAfterWall });
            CollectionAssert.AreEqual(Said(@"at (\d+) health, it is ([\d.]+) high, no longer ([\d.]+)"),
                new[] { 40, Drift.At(40).Height, Drift.At(41).Height });
            CollectionAssert.AreEqual(Said(@"stays in the snow for (\d+) s"), new[] { (float)SevenCoats.CoatsLieFor });
        }

        [Test]
        public void TheLowerDriftIsTheSameInAllElse()
        {
            Assert.AreSame(Drift.Attack, Lower.Attack, "The rush goes on.");
            Assert.AreEqual((Drift.Width, Drift.Speed, Drift.Hit, Drift.Warning, Drift.Rest, Drift.RestAfterWall),
                (Lower.Width, Lower.Speed, Lower.Hit, Lower.Warning, Lower.Rest, Lower.RestAfterWall));
            Assert.AreEqual((Drift.KeepsFrom, Drift.KeepsTo, Drift.RestsWide, Drift.RestsHigh),
                (Lower.KeepsFrom, Lower.KeepsTo, Lower.RestsWide, Lower.RestsHigh));
            Assert.AreSame(Lower, Drift.At(11));
            Assert.AreSame(Drift, Drift.At(80));
        }

        [Test]
        public void TheGeneralOnFoot()
        {
            float[] said = Said(@"from (\d+) health on: ([\d.]+) × ([\d.]+), speed (\d+), pokes ([\d.]+) far for (\d+), warning ([\d.]+), hits for ([\d.]+), rest ([\d.]+)\.");
            Assert.AreSame(General, Drift.At(1));
            Assert.AreNotSame(General, Drift.At((int)said[0] + 1));
            CollectionAssert.AreEqual(said, new[]
            {
                10, General.Width, General.Height, General.Speed, General.Attack.Far, General.Hit, General.Warning,
                General.Attack.LastsFor, General.Rest
            });
            Assert.IsInstanceOf<SwingShape>(General.Attack);
            Assert.AreEqual(General.Rest, General.RestAfterWall);
            Assert.AreEqual((0f, 0f, 0f), (General.KeepsFrom, General.KeepsTo, General.RestsWide));
            foreach (Mob line in new[] { Lower, General })
                Assert.AreEqual((Drift.Kind, Drift.Name, Drift.Health, Drift.Sight, Drift.Coins),
                    (line.Kind, line.Name, line.Health, line.Sight, line.Coins));
        }

        [Test]
        public void TheOthersAreTheSameToTheEnd()
        {
            foreach (MobKind kind in Enum.GetValues(typeof(MobKind)).Cast<MobKind>().Skip(1).Where(kind => kind != MobKind.SevenCoats && kind != MobKind.LooseEnd))
                Assert.AreSame(Mob.Of(kind), Mob.Of(kind).At(1), kind.ToString());
        }

        [TestCase(80, 7)]
        [TestCase(71, 7)]
        [TestCase(70, 6)]
        [TestCase(41, 4)]
        [TestCase(40, 3)]
        [TestCase(11, 1)]
        [TestCase(10, 0)]
        [TestCase(0, 0)]
        public void ACoatForEachEighthOfItsHealth(int health, int coats) => Assert.AreEqual(coats, SevenCoats.CoatsOn(health));

        [Test]
        public void WhatItDrops()
        {
            var lines = MobDrops.LinesOf(MobKind.SevenCoats);
            float[] fur = Said(@"\| (\d) to (\d) fur\. 1 in 3: a button\. Special: \*One More Coat\*[^|]*, 1 in (\d+)");
            CollectionAssert.AreEqual(new[] { ItemKind.None, ItemKind.Fur, ItemKind.Button, ItemKind.OneMoreCoat }, lines.Select(line => line.Item));
            Assert.AreEqual((fur[0], fur[1]), ((float)lines[1].Least, (float)lines[1].Most));
            Assert.AreEqual(fur[2], lines[3].Odds.B);
        }

        // ---- It keeps its distance

        // The drift stands with its middle so far from a player whose middle is 30.5.
        private static MobWay Keeps(Mob mob, int away, params Body[] others)
        {
            Body player = On(30, 1).Body;
            return MobWalking.Keep(Hall(80), mob, Beside(away), player, new[] { player }.Concat(others).ToArray());
        }

        private static Spot Beside(int away) => new Spot(29 + away, 1);

        [TestCase(7, 1)]
        [TestCase(8, 0)]
        [TestCase(11, 0)]
        [TestCase(13, -1)]
        [TestCase(-7, -1)]
        [TestCase(-8, 0)]
        [TestCase(-13, 1)]
        public void ItGoesAwayComesOrStands(int away, int goes)
        {
            MobWay way = Keeps(Drift, away);
            Assert.AreEqual(goes, Math.Sign(way.Next.X - Beside(away).X));
            Assert.IsTrue(way.Reaches);
        }

        [Test]
        public void SomebodyElseWhoIsTooNearDrivesItAwayToo() =>
            Assert.Less(Keeps(Drift, 9, On(44, 1).Body).Next.X, Beside(9).X);

        [Test]
        public void CorneredItStays()
        {
            Body player = On(14, 1).Body;
            MobWay way = MobWalking.Keep(Hall(20), Drift, new Spot(17, 1), player, new[] { player });
            Assert.AreEqual((false, new Spot(17, 1)), (way.Reaches, way.Next));
        }

        [Test]
        public void InTheAirItFallsFirst()
        {
            Body player = On(30, 1).Body;
            Assert.AreEqual(Beside(9), MobWalking.Keep(Hall(80), Drift, new Spot(38, 4), player, new[] { player }).Next);
        }

        [Test]
        public void TheGeneralComesStraightAtYou() =>
            Assert.AreEqual(new Spot(33, 1), MobWalking.Keep(Hall(80), General, new Spot(34, 1), On(30, 1).Body, new[] { On(30, 1).Body }).Next);

        // ---- The lance

        // It runs from the middle 20 with its feet on the floor, so its nose is at 21.5 and the lance ends at 23.
        private static Rush Runs(bool right = true) => new Rush(Drift, new Body(20, 1 + Drift.Height / 2, Drift.Width, Drift.Height), right);

        // Somebody whose middle is so far before the middle of the drift, with their feet so high over the floor.
        private static Body Someone(float ahead, bool right = true, float feet = 0, float high = 2) =>
            new Body(right ? 20 + ahead : 20 - ahead, 1 + feet + high / 2, 1, high);

        [Test]
        public void OnlyTheLanceHurts([Values] bool right)
        {
            World world = Hall(40);
            // A roof just over it is in nobody's way.
            for (int x = 0; x < 40; x++)
                world[new Spot(x, 3)] = new Block(BlockKind.Stone);
            Rush rush = Runs(right);
            Assert.AreEqual(RushEnd.None, rush.Passes(world, 0.25));

            // 3 further: the nose is 4.5 before where it began, and the lance ends at 6.
            Assert.IsTrue(rush.TryHit(1, Someone(6.4f, right)));
            Assert.IsFalse(rush.TryHit(1, Someone(6.4f, right)), "Once.");
            Assert.IsFalse(rush.TryHit(2, Someone(6.6f, right)));
            Assert.IsTrue(rush.TryHit(3, Someone(1.1f, right)), "Where the lance began.");
            Assert.IsFalse(rush.TryHit(2, Someone(0.9f, right)), "The drift itself never hurts.");
            Assert.IsTrue(rush.Meets(Someone(0.9f, right)));
        }

        [Test]
        public void YouCanJumpOverIt()
        {
            Rush rush = Runs();
            rush.Passes(Hall(40), 0.25);
            Assert.IsFalse(rush.TryHit(1, Someone(5, feet: 1.5f)));
            Assert.IsFalse(rush.TryHit(1, Someone(5, high: 0.4f)), "Or lie under it.");
            Assert.IsTrue(rush.TryHit(1, Someone(5, high: 0.5f)));
            Assert.IsTrue(rush.TryHit(2, Someone(5, feet: 1.4f)));
        }

        [Test]
        public void NobodyBehindAWallIsHurt([Values] bool right)
        {
            World world = Hall(40);
            // The near side of the wall is 5 before the middle.
            for (int y = 1; y < 6; y++)
                world[new Spot(right ? 25 : 14, y)] = new Block(BlockKind.Stone);
            Rush rush = Runs(right);
            for (int step = 0; step < 100 && !rush.IsOver; step++)
            {
                rush.Passes(world, 0.02);
                Assert.IsFalse(rush.TryHit(1, Someone(6.5f, right)));
            }
            Assert.AreEqual(RushEnd.Wall, rush.End);
            Assert.AreEqual(Drift.RestAfterWall, Drift.RestAfter(rush.End));
            Assert.AreEqual(3.5f, Math.Abs(rush.Body.X - 20), 0.01f);
        }

        [Test]
        public void WithoutFourCoatsItRunsOnLower()
        {
            World world = Hall(40);
            Rush rush = Runs();
            rush.Passes(world, 0.25);
            rush.Becomes(Lower);
            Assert.AreEqual((23f, 1.7f, 1.4f), (rush.Body.X, rush.Body.Y, rush.Body.Height));
            Assert.AreEqual(RushEnd.None, rush.Passes(world, 0.25));
            Assert.IsFalse(rush.TryHit(1, Someone(8, feet: 1.3f)), "The lance is lower too.");
            Assert.IsTrue(rush.TryHit(1, Someone(8, feet: 1.1f)));
        }

        // ---- What of it can be hit

        private static MobState There(int health) => new MobState(MobKind.SevenCoats, 20, 1 + Drift.Height / 2, true).With(health);

        private static void IsBox(float wide, float high, Body body)
        {
            Assert.AreEqual((20f, wide, high), (body.X, body.Width, body.Height));
            Assert.AreEqual(1, body.Y - body.Height / 2, 0.001f, "On the ground.");
        }

        [TestCase(80, 3f, 1.9f)]
        [TestCase(41, 3f, 1.9f)]
        [TestCase(40, 3f, 1.4f)]
        [TestCase(10, 0.7f, 0.7f)]
        public void ItsFeetStayWhereTheyAreWhenItGetsLower(int health, float wide, float high)
        {
            MobState it = There(health);
            IsBox(wide, high, it.Room);
            IsBox(wide, high, it.Struck);
            Assert.AreSame(Drift.At(health), it.Line);
        }

        [TestCase(80, 1.2f)]
        [TestCase(40, 1.2f)]
        [TestCase(10, 0.7f)]
        public void WhileItRestsOnlyTheRiderCanBeHit(int health, float wide) =>
            IsBox(wide, wide, There(health).Doing(MobAct.Rests, 5).Struck);

        [Test]
        public void AnotherMobIsAllThereWhileItRests()
        {
            MobState ram = new MobState(MobKind.HillRam, 20, 2, true).Doing(MobAct.Rests, 5);
            Assert.AreEqual((2.4f, 2f), (ram.Struck.Width, ram.Struck.Height));
        }
    }
}
