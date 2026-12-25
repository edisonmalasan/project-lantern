using System;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>The Chimney Mole, held to docs/sandbox/meadow-mobs.md (#70).</summary>
    public sealed class ChimneyMoleTests
    {
        private static Mob Mole => Mob.Of(MobKind.ChimneyMole);
        private static Mob Diver => Mob.Of(MobKind.SiltDiver);

        private static string Sheet => Sheets.Read("docs/sandbox/meadow-mobs.md");

        // ---- The sheet

        [Test]
        public void ItsLineInTheTable()
        {
            string[] row = Sheets.Table(Sheet, "## The numbers").Single(line => line[0] == "Chimney Mole");
            var burst = (BurstShape)Mole.Attack;

            Assert.AreEqual(int.Parse(Regex.Match(Sheet, @"Chimney Mole (\d+),").Groups[1].Value), (int)MobKind.ChimneyMole);
            Assert.AreEqual(("Chimney Mole", 1), (Mole.Name, Mole.Stage));
            Assert.AreEqual($"{Mole.Health} ({Mole.Hits})", row[3]);
            Assert.AreEqual($"{Mole.HeavyHit}, heavy", row[4]);
            Assert.AreEqual(20, Mole.Hit, "A hit of stage 1; it has no other attack.");
            Assert.AreEqual(FormattableString.Invariant($"{Mole.Width} × {Mole.Height}"), row[5]);
            Assert.AreEqual(FormattableString.Invariant($"{Mole.Speed}, in soil"), row[6]);
            Assert.AreEqual(FormattableString.Invariant($"{Mole.Warning}"), row[7]);
            Assert.AreEqual(FormattableString.Invariant($"{Mole.Rest}"), row[8]);
            Assert.AreEqual(FormattableString.Invariant($"{Mole.Sight}, hears digging {SiltDiver.DiggingHeard}"), row[9]);
            Assert.AreEqual(FormattableString.Invariant($"Bursts {burst.Far} up, {burst.Wide} wide"), row[10]);
            StringAssert.Contains(FormattableString.Invariant($"for {burst.LastsFor} s. It is a heavy hit"), Sheet);
            Assert.AreEqual(MobMoves.Digs, Mole.Moves);
            Assert.IsTrue(Mole.HoldsThread);
            Assert.IsFalse(Mole.IsOfTheDark);
        }

        [Test]
        public void WhatItDrops()
        {
            Assert.AreEqual((ItemKind.Velvet, ItemKind.BrassOre, ItemKind.DirtyFingernails), (Mole.Material, Mole.Second, Mole.Special));
            Assert.AreEqual(4, Mole.Coins);
            Assert.AreEqual(Odds.OfSpecial(Rarity.Ticking), MobDrops.LinesOf(MobKind.ChimneyMole).Last().Odds, "1 in 10");
        }

        // ---- The ground it digs in

        // Silt from column 2 to 9, two deep, on stone.
        private static World Field() => Draw(
            "................",
            "................",
            "................",
            "................",
            "................",
            "..ssssssss......",
            "..ssssssss......",
            "################");

        private static void Place(World world, int x, int y, BlockKind kind, BlockShape shape = BlockShape.Full) =>
            world[new Spot(x, y)] = default(Block).Placed(kind, shape);

        [Test]
        public void ItDigsInLooseGroundThatNobodyBuilt()
        {
            World world = Field();
            Assert.IsTrue(SiltDiver.IsIn(world, Mole, new Spot(2, 1)));
            Assert.IsFalse(SiltDiver.IsIn(world, Mole, new Spot(2, 0)), "Stone is firm.");
            Assert.IsFalse(SiltDiver.IsIn(world, Mole, new Spot(9, 1)), "Its right half would be in the air.");

            Place(world, 4, 1, BlockKind.Silt);
            Assert.IsFalse(SiltDiver.IsIn(world, Mole, new Spot(4, 1)), "Somebody built that.");
            Assert.IsFalse(SiltDiver.IsIn(world, Mole, new Spot(3, 1)));
            Assert.IsTrue(SiltDiver.IsIn(world, Diver, new Spot(4, 1)), "The Silt Diver does not mind.");
        }

        [Test]
        public void ItDigsMeadowSoilToo()
        {
            StringAssert.Contains("Soil, and all loose ground", Sheet);
            World world = Hall(20, 8);
            foreach (int x in new[] { 4, 5 })
                world[new Spot(x, 1)] = world[new Spot(x, 2)] = new Block(BlockKind.MeadowSoil);
            Assert.IsTrue(SiltDiver.IsIn(world, Mole, new Spot(4, 1)));
            Assert.IsFalse(SiltDiver.IsIn(world, Diver, new Spot(4, 1)), "Firm ground to that one.");
            Assert.IsTrue(SiltDiver.Sees(world, Mole, new Spot(4, 1), On(8, 3), inTheDark: false), "From over its soil.");

            Place(world, 4, 1, BlockKind.MeadowSoil);
            Assert.IsFalse(SiltDiver.IsIn(world, Mole, new Spot(4, 1)), "Somebody built that.");
        }

        [Test]
        public void ItDoesNotLookThroughAFloorThatSomebodyBuilt()
        {
            World world = Field();
            Place(world, 2, 3, BlockKind.Silt);
            Place(world, 3, 3, BlockKind.Silt);

            Assert.IsFalse(SiltDiver.Sees(world, Mole, new Spot(2, 1), On(8, 3), inTheDark: false));
            Assert.IsTrue(SiltDiver.Sees(world, Diver, new Spot(2, 1), On(8, 3), inTheDark: false), "That one does not mind.");
        }

        [Test]
        public void ItComesToTheSoundOfDiggingAsTheSiltDiverDoes()
        {
            World world = Field();
            var ear = new DigHearing();
            ear.Dug(new Spot(8, 1), Mole.BodyAt(new Spot(2, 1)));

            Assert.AreEqual(new Spot(3, 1), SiltDiver.Swim(world, Mole, new Spot(2, 1), ear, new SeenPlayer[0], inTheDark: false));
        }

        [Test]
        public void ItSeesSixBlocksFromOverTheGround()
        {
            World world = Field();
            // Its eye is over its bed, at (2.5, 3.5) or (3.5, 3.5).
            Assert.IsTrue(SiltDiver.Sees(world, Mole, new Spot(2, 1), On(8, 3), inTheDark: false));
            Assert.IsFalse(SiltDiver.Sees(world, Mole, new Spot(2, 1), On(10, 3), inTheDark: false));
            Assert.IsTrue(SiltDiver.Sees(world, Diver, new Spot(2, 1), On(10, 3), inTheDark: false), "That one sees 8.");
            Assert.AreEqual(new Spot(3, 1), SiltDiver.Swim(world, Mole, new Spot(2, 1), new DigHearing(), new[] { On(8, 3) }, inTheDark: false));
        }

        // ---- Its chimney

        private static Spot? Chimney(World world, int x, int y) => SiltDiver.Chimney(world, Mole, new Spot(x, y));

        [Test]
        public void ItsChimneyShowsWhereLessThanTwoBlocksLieAboveIt()
        {
            StringAssert.Contains("where it is less than 2 below the surface", Sheet);
            World world = Field();
            Assert.AreEqual(new Spot(4, 3), Chimney(world, 4, 2), "At the top.");
            Assert.AreEqual(new Spot(4, 3), Chimney(world, 4, 1), "One Block above.");

            world[new Spot(4, 3)] = world[new Spot(5, 3)] = new Block(BlockKind.Silt);
            Assert.IsNull(Chimney(world, 4, 1), "Two above.");
            Assert.AreEqual(new Spot(4, 4), Chimney(world, 4, 2), "One above.");
        }

        [Test]
        public void ItStandsWhereLessLiesAbove()
        {
            World world = Field();
            world[new Spot(4, 3)] = new Block(BlockKind.Silt);
            Assert.AreEqual(new Spot(5, 3), Chimney(world, 4, 2));
            Assert.AreEqual(new Spot(3, 3), Chimney(world, 3, 2), "Its left half is the free one.");
        }

        [TestCase(BlockKind.Stone, false)]
        [TestCase(BlockKind.Silt, true)]
        public void ItComesThroughNeitherStoneNorAnythingBuilt(BlockKind kind, bool placed)
        {
            World world = Field();
            foreach (int x in new[] { 4, 5 })
                world[new Spot(x, 3)] = placed ? default(Block).Placed(kind) : new Block(kind);

            Assert.IsNull(Chimney(world, 4, 2));
        }

        [Test]
        public void ItDoesNotComeThroughABuiltPlatform()
        {
            World world = Field();
            Place(world, 4, 3, BlockKind.Timber, BlockShape.Platform);
            Assert.AreEqual(new Spot(5, 3), Chimney(world, 4, 2));
            Place(world, 5, 3, BlockKind.Timber, BlockShape.Platform);
            Assert.IsNull(Chimney(world, 4, 2));
        }

        [Test]
        public void OnlyTheMoleHasOneAndOnlyInTheGround()
        {
            World world = Field();
            Assert.IsNull(SiltDiver.Chimney(world, Diver, new Spot(4, 2)));
            Assert.IsNull(Chimney(world, 4, 3), "It sits on top.");
            Assert.IsNull(Chimney(world, 9, 2), "Half out of the ground.");
        }

        [Test]
        public void AGuestFindsItInTheSameSpot()
        {
            // All it takes is the Blocks and the Mob's place, which every PC has.
            World theirs = Field(), mine = Field();
            Assert.AreEqual(Chimney(theirs, 4, 2), Chimney(mine, 4, 2));
        }

        // ---- The thread on its chimney

        [Test]
        public void HeldByItsChimneyItCannotDive()
        {
            World world = Draw(
                "..........",
                "..........",
                "ssssss....",
                "ssssssssss",
                "ssssssssss",
                "##########");

            // Under the hill to the left two Blocks lie above the lowest row.
            Spot from = new Spot(7, 1);
            Assert.AreNotEqual(from, SiltDiver.SwimTowards(world, Mole, from, 1, 1.5f), "Free, it goes on under the hill.");
            for (int step = 0; step < 20; step++)
            {
                from = SiltDiver.SwimTowards(world, Mole, from, 1, 1.5f, held: true);
                Assert.IsNotNull(SiltDiver.Chimney(world, Mole, from), $"Its chimney is gone at {from}.");
            }
            Assert.AreEqual(2, from.Y, "Sideways it can, and up.");
        }

        [Test]
        public void HeldItStillGoesAfterWhatItSeesAndHears()
        {
            World world = Field();
            var ear = new DigHearing();
            ear.Dug(new Spot(8, 1), Mole.BodyAt(new Spot(2, 2)));
            Spot next = SiltDiver.Swim(world, Mole, new Spot(2, 2), ear, new SeenPlayer[0], inTheDark: false, held: true);

            Assert.AreEqual(new Spot(3, 2), next);
        }

        [Test]
        public void ATapDragsItOutOnceForEachBurst()
        {
            var drag = new DragOut(Mole);
            Assert.IsFalse(drag.IsLying);
            Assert.IsTrue(drag.Tapped());
            drag.Passes(DragOut.LiesFor - 0.1);
            Assert.IsTrue(drag.IsLying);
            Assert.IsFalse(drag.Tapped(), "It does not begin again.");
            drag.Passes(0.2);
            Assert.IsFalse(drag.IsLying);
            Assert.IsFalse(drag.Tapped(), "Not before its next burst.");

            drag.Burst();
            Assert.IsTrue(drag.Tapped());
            Assert.IsTrue(drag.IsLying);
            StringAssert.Contains($"**lies there for {DragOut.LiesFor} s**", Sheets.Read("docs/sandbox/mob-numbers.md"));
        }

        [Test]
        public void WhatATapDragsOutAfterABurstIsNotKeptUpBesides()
        {
            var drag = new DragOut(Mole);
            drag.Burst();
            Assert.IsTrue(drag.Tapped());
            Assert.IsFalse(drag.KeptUp(0.1, isHeld: true), "It lies instead.");

            drag.Burst();
            Assert.IsTrue(drag.KeptUp(0.1, isHeld: true));
        }

        [Test]
        public void DraggedOutItComesStraightUpToTheFirstRoomOverItsBed()
        {
            World world = Field();
            Assert.AreEqual(new Spot(4, 3), SiltDiver.ComesUpAt(world, Mole, new Spot(4, 1)));
            world[new Spot(5, 3)] = new Block(BlockKind.Silt);
            Assert.AreEqual(new Spot(4, 4), SiltDiver.ComesUpAt(world, Mole, new Spot(4, 2)), "Both its halves must be free.");
        }

        [Test]
        public void AfterABurstTheThreadKeepsItUpForThreeSecondsAtMost()
        {
            StringAssert.Contains(FormattableString.Invariant($"it cannot dive while you hold it, for {Mole.KeptUpFor} s at most"), Sheet);
            Assert.AreEqual(0, Diver.KeptUpFor);
            var drag = new DragOut(Mole);
            Assert.IsFalse(drag.KeptUp(1, isHeld: true), "Before its first burst.");

            drag.Burst();
            Assert.IsFalse(drag.KeptUp(1, isHeld: false), "Nobody holds it.");
            Assert.IsTrue(drag.KeptUp(1, isHeld: true));
            Assert.IsTrue(drag.KeptUp(1.9, isHeld: true));
            Assert.IsFalse(drag.KeptUp(0.2, isHeld: true), "Three seconds are up.");
            Assert.IsFalse(drag.KeptUp(1, isHeld: true));

            drag.Burst();
            Assert.IsTrue(drag.KeptUp(1, isHeld: true), "Anew after the next one.");
            var divers = new DragOut(Diver);
            divers.Burst();
            Assert.IsFalse(divers.KeptUp(0.1, isHeld: true), "Holding alone does not keep that one up.");
        }

        // ---- Its burst

        private static bool BurstsAt(World world, Mob digger) => SiltDiver.BurstsAt(world, digger, new Spot(4, 2), On(4, 3));

        [Test]
        public void ItBurstsUpUnderAPlayer()
        {
            World world = Field();
            Assert.IsTrue(BurstsAt(world, Mole));
            Assert.IsFalse(SiltDiver.BurstsAt(world, Mole, new Spot(4, 2), On(4, 7)), "3 up.");
            Assert.IsTrue(SiltDiver.BurstsAt(world, Diver, new Spot(4, 2), On(4, 6)), "That one goes 4 up.");
        }

        [TestCase(BlockShape.Platform)]
        [TestCase(BlockShape.Full)]
        public void ItNeverComesUpThroughAFloorThatSomebodyBuilt(BlockShape shape)
        {
            World world = Field();
            Place(world, 4, 3, BlockKind.Timber, shape);

            Assert.IsFalse(BurstsAt(world, Mole));
        }

        [Test]
        public void ItsBurstStopsAtWhatIsBuilt()
        {
            World world = Field();
            Place(world, 4, 4, BlockKind.Timber, BlockShape.Platform);
            var burst = new Burst(world, new Spot(4, 2), (BurstShape)Mole.Attack);

            Assert.IsTrue(burst.Covers(new Body(4.5f, 4, 0.5f, 0.5f)), "Under it.");
            Assert.IsFalse(burst.Covers(new Body(4.5f, 5.5f, 0.5f, 0.5f)), "Over the floor.");
            Assert.IsTrue(burst.Covers(new Body(5.5f, 5.5f, 0.5f, 0.5f)), "Beside it.");
            var divers = new Burst(world, new Spot(4, 2), (BurstShape)Diver.Attack);
            Assert.IsTrue(divers.Covers(new Body(4.5f, 5.5f, 0.5f, 0.5f)), "A Platform does not stop the Silt Diver's.");
        }

        // ---- In your light

        [Test]
        public void InYourLightItSitsASecondLonger()
        {
            StringAssert.Contains(FormattableString.Invariant($"blinded, {Mole.Dazzled} s longer than the usual {Mole.Rest}"), Sheet);
            MobAttack attack = MobAttack.Of(Mole);
            attack.Start();
            attack.Passes(Mole.Warning + Mole.Attack.LastsFor + 0.1);
            Assert.AreEqual(AttackPhase.Rest, attack.Phase);
            attack.Dazzle(Mole.Dazzled);
            attack.Dazzle(Mole.Dazzled);

            attack.Passes(Mole.Rest + Mole.Dazzled - 0.2);
            Assert.AreEqual(AttackPhase.Rest, attack.Phase);
            attack.Passes(0.2);
            Assert.AreEqual(AttackPhase.Ready, attack.Phase, "Once, however often it is lit.");

            attack.Start();
            attack.Passes(Mole.Warning + Mole.Attack.LastsFor + Mole.Rest + 0.1);
            Assert.AreEqual(AttackPhase.Ready, attack.Phase, "The next time it is as before.");

            attack.Start();
            attack.Passes(Mole.Warning + Mole.Attack.LastsFor + 0.1);
            attack.Dazzle(Mole.Dazzled);
            attack.Passes(Mole.Rest + 0.1);
            Assert.AreEqual(AttackPhase.Rest, attack.Phase, "And lit once more it sits longer once more.");
        }

        [Test]
        public void LitOnlyBeforeItsBurstItRestsAsUsual()
        {
            MobAttack attack = MobAttack.Of(Mole);
            attack.Start();
            attack.Dazzle(1);
            attack.Passes(Mole.Warning + Mole.Attack.LastsFor + Mole.Rest + 0.1);
            Assert.AreEqual(AttackPhase.Ready, attack.Phase);
        }

        [Test]
        public void LitWhileItBurstsCountsTooAndNotBefore()
        {
            MobAttack attack = MobAttack.Of(Mole);
            attack.Dazzle(1);
            attack.Start();
            attack.Dazzle(1);
            attack.Passes(Mole.Warning + 0.1);
            attack.Dazzle(1);
            attack.Passes(Mole.Attack.LastsFor + Mole.Rest + 0.5);
            Assert.AreEqual(AttackPhase.Rest, attack.Phase, "Lit in the burst.");
            attack.Passes(1);
            Assert.AreEqual(AttackPhase.Ready, attack.Phase);
        }

        // ---- Where and when it comes

        // The Spot is off the player's screen and near enough that somebody meets what comes there.
        private static bool MayAppear(World world, Mob digger) => MobSpawning.MayAppear(world, digger, new Spot(39, 1),
            new[] { new PlayerThere(new Body(20, 2, 1, 2), MobPlace.DimOrUnderground) }, new Body[0], new Spot[0]);

        [Test]
        public void ItComesOnlyIntoGroundItCanDigIn()
        {
            World world = Hall(60, 10);
            foreach (int x in new[] { 39, 40 })
                world[new Spot(x, 1)] = default(Block).Placed(BlockKind.Silt);
            Assert.IsFalse(MayAppear(world, Mole));
            Assert.IsTrue(MayAppear(world, Diver));
            foreach (int x in new[] { 39, 40 })
                world[new Spot(x, 1)] = new Block(BlockKind.Silt);
            Assert.IsTrue(MayAppear(world, Mole));
        }

        // The rare one is not drawn, then the first or the second of the list below the Meadow.
        private static MobKind Below(double clock, int share)
        {
            var draws = new[] { 9999, share };
            int next = 0;
            return MobLists.Real.Draw(new LandHere(LandKind.LongMeadow, Sickness.None), MobTime.Below, Weather.None, 0,
                new MobKind[0], new Rolls(below => draws[next++]), clock);
        }

        [Test]
        public void NoneBeforeTheFirstDim()
        {
            StringAssert.Contains("Not before the World's first Dim** (clock under 900 s)", Sheet);
            Assert.AreEqual(900, Mole.NotBefore);
            Assert.AreEqual(Mole.NotBefore, new WorldClock().Time + WorldClock.BrightLasts);

            Assert.AreEqual(MobKind.None, Below(899, 0), "The try fails; nothing else comes instead.");
            Assert.AreEqual(MobKind.ChimneyMole, Below(900, 0));
            Assert.AreEqual(MobKind.Gulp, Below(0, 60), "Others come.");
        }
    }
}
