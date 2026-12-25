using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Little Uncle as a hill, a guard and a bridge: docs/sandbox/uncle-weapons.md, section 4.</summary>
    public sealed class LittleUncleTests
    {
        // The highest Blocks of the ground are in this row, and he is poured into this column.
        private const int Grass = 25, Left = 20;
        private const int Anna = 1, Near = 7, Far = 8;
        private const double Began = 100, Step = 0.02;

        private World world;
        private LittleUncles uncles;
        private Body anna;
        private bool hasFallen;
        private int steps;

        [SetUp]
        public void OnAMeadow()
        {
            world = new World(100, 60);
            for (int y = 0; y <= Grass; y++)
                for (int x = 0; x < 100; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
            uncles = new LittleUncles();
            anna = At(17.5f);
            hasFallen = false;
            steps = 0;
        }

        private double Now => Began + steps * Step;
        private LittleUncle Uncle => uncles.Of(Anna);

        private static Body At(float x, float up = 0.5f) => new Body(x, Grass + 1 + up, 0.8f, 0.8f);

        private void Dig(int x, int y, int wide, int high, BlockKind kind = BlockKind.None)
        {
            for (int i = 0; i < wide; i++)
                for (int j = 0; j < high; j++)
                    world[new Spot(x + i, y + j)] = new Block(kind);
        }

        private void Pour(int y = Grass + 1) => Assert.IsTrue(uncles.Pour(Anna, world, new Spot(Left, y), Now));

        // A guard: a shaft 1 wide and 3 deep.
        private void PourGuard()
        {
            Dig(Left, Grass - 2, 1, 3);
            Pour(Grass - 2);
            Assert.AreEqual(LittleShape.Guard, Uncle.Shape);
        }

        // Goes on for so long. Gives whom he hit, and when, in hundredths of a second since the beginning.
        private List<(int, int)> For(double seconds, params (int, Body)[] mobs) => For(seconds, () => mobs);

        private List<(int, int)> For(double seconds, Func<(int, Body)[]> mobs)
        {
            var hits = new List<(int, int)>();
            for (int i = (int)Math.Round(seconds / Step); i > 0 && Uncle != null; i--)
            {
                steps++;
                if (uncles.Step(Uncle, world, anna, hasFallen, mobs(), Now) is int mob)
                    hits.Add((mob, steps * 2));
            }
            return hits;
        }

        [Test]
        public void HisNumbersAreTheSheets()
        {
            string sheet = Sheets.Read("docs/sandbox/uncle-weapons.md");
            string own = sheet.Substring(sheet.IndexOf("## 4. Little Uncle", StringComparison.Ordinal));
            double[] Says(string pattern)
            {
                Match said = Regex.Match(own, pattern);
                Assert.IsTrue(said.Success, pattern);
                return said.Groups.Cast<Group>().Skip(1).Select(one => double.Parse(one.Value, CultureInfo.InvariantCulture)).ToArray();
            }

            CollectionAssert.AreEqual(new[] { LittleUncle.SinksFor }, Says("is there after ([0-9.]+) s"));
            CollectionAssert.AreEqual(new[] { Math.Round(LittleUncle.HillWide, 3), LittleUncle.HillHigh }, Says("Little hill\\*\\* \\| ([0-9.]+) × ([0-9]+)\\."));
            CollectionAssert.AreEqual(new[] { Math.Round(LittleUncle.Reach, 3), LittleUncle.Start, LittleUncle.Hit, LittleUncle.Rest, LittleUncle.Damage },
                Says("nearest Mob within ([0-9]+\\.[0-9]+): start ([0-9.]+), hit ([0-9.]+), rest ([0-9.]+), ([0-9]+) damage"));
            CollectionAssert.AreEqual(new[] { LittleUncle.SeenFrom, LittleUncle.PlayerNear, LittleUncle.HitLately },
                Says("Mobs within ([0-9]+) Blocks who see him go for him,\\*\\* unless a player is within ([0-9]+) Blocks of them or has hit them in the last ([0-9]+) s"));
            CollectionAssert.AreEqual(new[] { (double)LittleUncle.GuardHealth }, Says("\\*\\*([0-9]+) health;"));
            CollectionAssert.AreEqual(new[] { LittleUncles.BackAfter }, Says("can be poured again after ([0-9]+) s"));
            CollectionAssert.AreEqual(new[] { (double)LittleUncle.Leash }, Says("up to ([0-9]+) Blocks\\. While you are fallen"));
            StringAssert.Contains("One second at least between two pourings", own);
            Assert.AreEqual(1, LittleUncles.PourEvery);
        }

        // ---- He flops

        [Test]
        public void TheHillComesUpAndHitsOnceInEveryFlop()
        {
            Pour();
            Assert.AreEqual((LittleShape.Hill, LittleMood.Sinks, Began), (Uncle.Shape, Uncle.Mood, Uncle.Since));
            Assert.AreEqual(new Body(Left + 0.5f, Grass + 1.5f, 1.2f, 1f), Uncle.Body);

            // 0.5 until he is there, 0.3 to start, and a flop takes a second.
            CollectionAssert.AreEqual(new[] { (Near, 80), (Near, 180), (Near, 280) }, For(3, (Near, At(22))));
            For(1);
            Assert.AreEqual((LittleMood.Stands, 0.0), (Uncle.Mood, Uncle.Since));
        }

        [Test]
        public void HeSaysSinceWhenHeFlopsAndWhichWayHeFaces()
        {
            Pour();
            For(0.7, (Near, At(19)));
            Assert.AreEqual((LittleMood.Flops, true), (Uncle.Mood, Uncle.FacesLeft));
            Assert.AreEqual(Began + 0.5, Uncle.Since, 1e-6);
            For(1);
            For(0.1, (Near, At(22)));
            Assert.IsFalse(Uncle.FacesLeft);
        }

        [TestCase(22.45f, true)]
        [TestCase(22.55f, false)]
        [TestCase(18.55f, true)]
        [TestCase(18.45f, false)]
        public void HeReachesAsFarAsTheSheetSays(float x, bool hits)
        {
            Pour();
            Assert.AreEqual(hits ? 1 : 0, For(1, (Near, At(x))).Count);
        }

        [Test]
        public void HeHitsNobodyThroughAWall()
        {
            Dig(Left + 1, Grass + 1, 1, 3, BlockKind.Stone);
            Pour();
            CollectionAssert.IsEmpty(For(1, (Near, At(22.4f))));
        }

        [TestCase(0.40, 1)]
        [TestCase(0.60, 0)]
        public void WhoComesBackWhileTheHitLastsIsHitAndNotLater(double backAfter, int hits)
        {
            Pour();
            For(0.5, (Near, At(22)));
            double from = Now;
            Assert.AreEqual(LittleMood.Flops, Uncle.Mood);
            Assert.AreEqual(hits, For(0.9, () => new[] { (Near, Now - from < backAfter ? At(30) : At(22)) }).Count);
        }

        [Test]
        public void HeFlopsAtTheNearestAndHitsNobodyElse()
        {
            Pour();
            CollectionAssert.AreEqual(new[] { (Near, 80) }, For(1.4, (Far, At(22.4f)), (Near, At(21.8f))));
        }

        [Test]
        public void WhoComesNearWhenTheOneHeFlopsAtHasGoneIsNotHit()
        {
            Pour();
            CollectionAssert.IsEmpty(For(1.4, () => new[] { (Far, At(22.4f)), (Near, Now < Began + 0.7 ? At(21.8f) : At(30)) }));
        }

        // ---- The guard

        [Test]
        public void TheGuardStandsOnTheMouthAndFlopsToo()
        {
            Dig(Left, Grass - 2, 2, 3);
            Pour(Grass - 2);
            Assert.AreEqual(LittleShape.Guard, Uncle.Shape);
            Assert.AreEqual(new Body(Left + 1, Grass + 2.5f, 1, 3), Uncle.Body);
            CollectionAssert.AreEqual(new[] { (Near, 80) }, For(1, (Near, At(22.8f))));
        }

        [Test]
        public void WithoutRoomForTheGuardHeIsAHillInTheHole()
        {
            Dig(Left, Grass - 2, 1, 3);
            Dig(Left, Grass + 3, 1, 1, BlockKind.Stone);
            Pour(Grass - 2);
            Assert.AreEqual((LittleShape.Hill, Grass - 1.5f), (Uncle.Shape, Uncle.Body.Y));
        }

        [Test]
        public void AHoleForABallGivesAHillSoFar()
        {
            Dig(Left, Grass - 1, 2, 2);
            Pour(Grass - 1);
            Assert.AreEqual((LittleShape.Ball, LittleShape.Hill), (Uncle.Hole.Shape, Uncle.Shape));
        }

        // ---- The bridge

        // Its hole is this wide and 2 deep, and begins in the column where he is poured.
        private void PourBridge(int wide = 4)
        {
            Dig(Left, Grass - 1, wide, 2);
            Pour(Grass - 1);
            Assert.AreEqual(LittleShape.Bridge, Uncle.Shape);
        }

        [Test]
        public void TheBridgeLiesInTheMouthLevelWithItsEdgesAndCarriesFeetOnceHeIsThere()
        {
            PourBridge();
            Assert.AreEqual(new Body(Left + 2, Grass + 0.5f, 4, 1), Uncle.Body);
            Assert.AreEqual(Uncle.Body, LittleState.Of(Uncle).Body);
            Assert.IsFalse(LittleState.Of(Uncle).CarriesFeet, "he is still coming up");
            For(0.5);
            Assert.IsTrue(LittleState.Of(Uncle).CarriesFeet);
            hasFallen = true;
            For(1);
            Assert.IsTrue(LittleState.Of(Uncle).CarriesFeet, "a bridge stays a bridge");
        }

        [Test]
        public void NeitherAHillNorAGuardCarriesFeet()
        {
            Pour();
            For(1);
            Assert.IsFalse(LittleState.Of(Uncle).CarriesFeet);
            uncles.Clear();
            PourGuard();
            For(1);
            Assert.IsFalse(LittleState.Of(Uncle).CarriesFeet);
        }

        [Test]
        public void TheBridgeHitsNobodyDrawsNobodyAndCannotBeHurt()
        {
            PourBridge();
            CollectionAssert.IsEmpty(For(2, (Near, At(22))));
            Assert.AreEqual(LittleMood.Stands, Uncle.Mood);
            Assert.IsFalse(Draws(At(25)));
            Assert.IsFalse(uncles.Hurt(Anna, 500, Now));
        }

        [Test]
        public void OnlyTheSpotsOfTheMouthAreBridged()
        {
            PourBridge();
            var bridged = new List<Spot>();
            for (int x = Left - 2; x < Left + 7; x++)
                for (int y = Grass - 2; y < Grass + 3; y++)
                    if (Uncle.Bridges(new Spot(x, y)))
                        bridged.Add(new Spot(x, y));
            CollectionAssert.AreEqual(Enumerable.Range(Left, 4).Select(x => new Spot(x, Grass)), bridged);
            uncles.Clear();
            Dig(Left, Grass - 1, 4, 2, BlockKind.Stone);
            Pour();
            Assert.IsFalse(Uncle.Bridges(new Spot(Left, Grass + 1)), "a hill");
        }

        [Test]
        public void WhoDigsTheEdgeOfAWideBridgeLetsItDown()
        {
            PourBridge(6);
            For(0.5);
            Dig(Left + 6, Grass, 1, 1);
            For(Step);
            // The lower row still holds him.
            Assert.AreEqual((LittleShape.Bridge, LittleMood.Sinks, Grass - 0.5f), (Uncle.Shape, Uncle.Mood, Uncle.Body.Y));
            Dig(Left + 6, Grass - 1, 1, 1);
            For(Step);
            Assert.AreEqual((LittleShape.Hill, false), (Uncle.Shape, LittleState.Of(Uncle).CarriesFeet));
        }

        [Test]
        public void ABridgeThatGetsWiderGoesOnCarrying()
        {
            PourBridge(3);
            For(0.5);
            Dig(Left + 3, Grass, 1, 1);
            For(Step);
            Assert.AreEqual((4, true), (LittleState.Of(Uncle).Wide, LittleState.Of(Uncle).CarriesFeet));
        }

        [Test]
        public void FourHitsOf26AndTheGuardIsGoneForFiveSeconds()
        {
            PourGuard();
            Assert.IsFalse(uncles.Hurt(Anna, 26, Now), "he is still coming up");
            For(0.5);
            for (int left = 64; left > 0; left -= 26)
            {
                Assert.IsTrue(uncles.Hurt(Anna, 26, Now));
                Assert.AreEqual(left, Uncle.Health);
            }
            Assert.IsTrue(uncles.Hurt(Anna, 26, Now));
            Assert.IsNull(Uncle);
            Assert.IsFalse(uncles.Hurt(Anna, 26, Now));

            var shaft = new Spot(Left, Grass - 2);
            Assert.IsFalse(uncles.Pour(Anna, world, shaft, Now + 4.9));
            Assert.IsTrue(uncles.Pour(2, world, shaft, Now), "another player's does not wait");
            Assert.IsTrue(uncles.Pour(Anna, world, shaft, Now + 5));
            Assert.AreEqual(LittleUncle.GuardHealth, Uncle.Health);
        }

        [Test]
        public void NothingHurtsAHillAndNothingHealsTheGuard()
        {
            Pour();
            For(1);
            Assert.IsFalse(uncles.Hurt(Anna, 500, Now));
            Assert.IsNotNull(Uncle);

            PourGuard();
            For(0.5);
            uncles.Hurt(Anna, -10, Now);
            Assert.AreEqual(90, Uncle.Health);
        }

        [Test]
        public void HeIsPouredOnceASecondAndThereIsOneForEachPlayer()
        {
            Pour();
            var other = new Spot(Left + 5, Grass + 1);
            Assert.IsFalse(uncles.Pour(Anna, world, other, Now + 0.98));
            Assert.AreEqual(Left, Uncle.Hole.From.X, "he stays where he was");
            Assert.IsTrue(uncles.Pour(Anna, world, other, Now + 1));
            Assert.AreEqual((1, Left + 5), (uncles.All.Count, Uncle.Hole.From.X));
        }

        // ---- The hole changes

        [Test]
        public void AFilledHoleMakesAHillOfTheGuardAndHisWoundsStay()
        {
            PourGuard();
            For(0.5);
            uncles.Hurt(Anna, 26, Now);
            Dig(Left, Grass - 2, 1, 1, BlockKind.Stone);
            For(Step);
            Assert.AreEqual((LittleShape.Hill, LittleMood.Sinks, Now), (Uncle.Shape, Uncle.Mood, Uncle.Since));
            For(0.5);
            Assert.AreEqual(LittleMood.Stands, Uncle.Mood);
            Dig(Left, Grass - 2, 1, 1);
            For(Step);
            Assert.AreEqual((LittleShape.Guard, LittleMood.Sinks, Now), (Uncle.Shape, Uncle.Mood, Uncle.Since), "higher up, but another");
            For(0.6);
            Assert.AreEqual((LittleShape.Guard, LittleMood.Stands, 64), (Uncle.Shape, Uncle.Mood, Uncle.Health));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void AGuardWhoStaysAGuardIsNotDisturbed(int deeper)
        {
            Dig(Left, Grass - 3, 1, 4);
            Pour(Grass - 3);
            For(0.5);
            uncles.Hurt(Anna, 26, Now);
            Dig(Left, deeper > 0 ? Grass - 4 : Grass - 3, 1, 1, deeper > 0 ? BlockKind.None : BlockKind.Stone);
            For(Step);
            Assert.AreEqual((LittleShape.Guard, LittleMood.Stands, 64), (Uncle.Shape, Uncle.Mood, Uncle.Health));
            Assert.AreEqual(4 + deeper, Uncle.Hole.Deep);
        }

        [Test]
        public void WithNothingUnderHimHeFlowsDownAndComesUpThere()
        {
            Pour();
            For(0.6, (Near, At(22)));
            Assert.AreEqual(LittleMood.Flops, Uncle.Mood);
            Dig(Left, Grass, 1, 1);
            For(Step, (Near, At(22)));
            Assert.AreEqual((LittleMood.Sinks, Now, Grass + 0.5f), (Uncle.Mood, Uncle.Since, Uncle.Body.Y));
            CollectionAssert.IsEmpty(For(0.7, (Near, At(20.5f))), "the flop is over, and he begins anew");
        }

        [TestCase(1, true)]
        [TestCase(20, false)]
        public void UnderABlockHeComesOutAboveOrGoesBack(int high, bool stays)
        {
            Pour();
            For(0.5);
            Dig(Left, Grass + 1, 1, high, BlockKind.Stone);
            For(Step);
            Assert.AreEqual(stays, Uncle != null);
            if (stays)
                Assert.AreEqual(Grass + 2, Uncle.Hole.From.Y);
        }

        // ---- His player

        [TestCase(59.5f, true)]
        [TestCase(60.5f, false)]
        public void HeStaysUpTo60BlocksFromHisPlayer(float away, bool stays)
        {
            Pour();
            anna = At(Left + 0.5f + away);
            For(1);
            Assert.AreEqual(stays, Uncle != null);
        }

        [Test]
        public void WhileHisPlayerIsFallenHeStandsStill()
        {
            Pour();
            For(0.7, (Near, At(22)));
            hasFallen = true;
            CollectionAssert.IsEmpty(For(2, (Near, At(22))));
            Assert.AreEqual(LittleMood.Waits, Uncle.Mood);
            Assert.AreEqual(Began + 0.72, Uncle.Since, 1e-6);
            hasFallen = false;
            Assert.AreEqual(1, For(0.4, (Near, At(22))).Count, "he starts a new flop");
        }

        [Test]
        public void WhenHisPlayerIsSoonUpAgainTheOldFlopIsOver()
        {
            Pour();
            For(0.6, (Near, At(22)));
            Assert.AreEqual(LittleMood.Flops, Uncle.Mood);
            hasFallen = true;
            For(0.1, (Near, At(22)));
            hasFallen = false;
            // The old one would hit at 0.80. The new one begins at 0.72.
            CollectionAssert.AreEqual(new[] { (Near, 102) }, For(0.5, (Near, At(22))));
        }

        // ---- Whom the guard draws

        private bool Draws(Body mob, params (Body, double)[] players) => Uncle.Draws(world, mob, players, Now);

        [Test]
        public void AMobGoesForTheGuardWhomItSeesFromEightBlocks()
        {
            PourGuard();
            Assert.IsFalse(Draws(At(25)), "he is still coming up");
            For(0.5);
            Assert.IsTrue(Draws(At(28.2f)));
            Assert.IsFalse(Draws(At(28.6f)));
            Dig(23, Grass + 1, 1, 6, BlockKind.Stone);
            Assert.IsFalse(Draws(At(25)), "a wall");
        }

        [Test]
        public void AMobWithAPlayerCloseToItOrThatWasJustHitDoesNot()
        {
            PourGuard();
            For(0.5);
            Body mob = At(25);
            Assert.IsTrue(Draws(mob, (At(28.1f), double.NegativeInfinity), (At(35), Now - 3)));
            Assert.IsFalse(Draws(mob, (At(35), double.NegativeInfinity), (At(27.9f), double.NegativeInfinity)));
            Assert.IsFalse(Draws(mob, (At(35), Now - 2.9)));
        }

        [Test]
        public void NobodyGoesForAHill()
        {
            Pour();
            For(0.5);
            Assert.IsFalse(Draws(At(23)));
        }

        [TestCase(20.5f, 26.5f, true)]
        [TestCase(21.05f, 26.95f, true)]
        [TestCase(21.5f, 26.5f, false)]
        [TestCase(20.5f, 27.1f, false)]
        public void HeIsPointedAtWhereHisBodyIs(float x, float y, bool isAt)
        {
            Pour();
            Assert.AreEqual(isAt, LittleUncle.IsAt(Uncle.Body, x, y));
        }
    }
}
