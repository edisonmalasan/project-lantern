using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>Nine Breaths, held to docs/sandbox/first-lands-mobs.md (#85).</summary>
    public sealed class NineBreathsTests
    {
        private static Mob Its => Mob.Of(MobKind.NineBreaths);
        private static readonly SeenPlayer[] Nobody = { };
        private static readonly Warm[] NoLamps = { };

        // Loose ground three deep on stone, so its top is at 4. It is in the uppermost row with its middle at (23, 3.5).
        private const int Top = 4;
        private static readonly Spot There = new Spot(20, Top - 1);

        private static World Field()
        {
            World world = Hall(60);
            for (int x = 2; x < 58; x++)
                for (int y = 1; y < Top; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Silt);
            return world;
        }

        private static SeenPlayer Someone(float x, float y = Top + 0.4f, int id = 1, bool healing = false, bool fallen = false) =>
            new SeenPlayer(id, new Body(x, y, 0.8f, 0.8f), 0, 9, healing, true, fallen);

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
            string[] row = Sheets.Table(Sheet, "## The numbers").Single(line => line[1] == "Nine Breaths");
            var burst = (BurstShape)Its.Attack;

            Assert.AreEqual(row[0], $"{(int)MobKind.NineBreaths}");
            Assert.AreEqual(("Nine Breaths", 2, MobMoves.Digs, 6), (Its.Name, Its.Stage, Its.Moves, Its.Coins));
            Assert.AreEqual(row[4], $"{Its.Health} ({Its.Hits})");
            Assert.AreEqual(row[5], $"heavy {Its.HeavyHit}");
            Assert.AreEqual(row[6], $"{Its.Width} × {Its.Height}");
            Assert.AreEqual(row[7], $"{Its.Speed}, in snow");
            Assert.AreEqual(row[8], FormattableString.Invariant($"{Its.Warning}"));
            Assert.AreEqual(row[9], FormattableString.Invariant($"{Its.Rest}, on top"));
            Assert.AreEqual(row[10], $"warmth, {Its.Sight}");
            Assert.AreEqual(row[11], $"Bursts {burst.Far} high, {burst.Wide} wide");
        }

        [Test]
        public void WhatItsEntrySays()
        {
            var burst = (BurstShape)Its.Attack;
            CollectionAssert.AreEqual(Said(@"It feels warmth, not sound\*\* \| Within (\d+)"), new[] { Its.Sight });
            CollectionAssert.AreEqual(Said(@"at most (\d+) across from its own and (\d+) above the ground"), new[] { burst.Wide / 2f, burst.Far });
            CollectionAssert.AreEqual(Said(@"The middle (\d+) of its (\d+), (\d+) high, for ([\d.]+) s, heavy"), new[] { burst.Wide, Its.Width, burst.Far, burst.LastsFor });
            CollectionAssert.AreEqual(Said(@"rounded up: (\d+) unhurt, (\d+) at the end"), new float[] { NineBreaths.BreathsAt(Its.Health), NineBreaths.BreathsAt(1) });
            CollectionAssert.AreEqual(Said(@"at most (\d+) s after each dive"), new[] { (float)NineBreaths.UnderFor });
            StringAssert.Contains("**At most one near a player:** Nine Breaths", Sheet);
            Assert.AreEqual(1, Its.MostNearOne);
        }

        [Test]
        public void WhatItDrops()
        {
            var lines = MobDrops.LinesOf(MobKind.NineBreaths);
            float[] said = Said(@"\| (\d) to (\d) white hide\. 1 in 3: a claw\. Special: \*Hold Your Breath,\* 1 in (\d+)");
            CollectionAssert.AreEqual(new[] { ItemKind.None, ItemKind.WhiteHide, ItemKind.Claw, ItemKind.HoldYourBreath }, lines.Select(line => line.Item));
            Assert.AreEqual((said[0], said[1]), ((float)lines[1].Least, (float)lines[1].Most));
            Assert.AreEqual(said[2], lines[3].Odds.B);
        }

        // ---- What it feels

        private static float? FeltAt(IEnumerable<SeenPlayer> players, params Warm[] lamps) =>
            new NineBreaths().Nearest(Its.BodyAt(There), players, lamps)?.X;

        private static Warm Lamp(float x, float y = 3.5f) => Warm.Lamp(x, y);

        [TestCase(33, 33)]
        [TestCase(36, 17)]
        [TestCase(35, 17, Description = "Equally near.")]
        public void ALampCountsAsHalfAsFar(float lamp, float felt) =>
            Assert.AreEqual(felt, FeltAt(new[] { Someone(17, 3.5f) }, Lamp(lamp)));

        [Test]
        public void SoDoesWhoeverHeals()
        {
            Assert.AreEqual(33, FeltAt(new[] { Someone(17, 3.5f), Someone(33, 3.5f, id: 2, healing: true) }));
            Assert.AreEqual(17, FeltAt(new[] { Someone(17, 3.5f), Someone(33, 3.5f, id: 2) }));
        }

        [Test]
        public void ItFeelsSixteenFarAsItReallyIs()
        {
            Assert.AreEqual(39, FeltAt(Nobody, Lamp(39)));
            Assert.IsNull(FeltAt(Nobody, Lamp(39.1f)));
            Assert.AreEqual(7, FeltAt(new[] { Someone(7, 3.5f) }));
            Assert.IsNull(FeltAt(new[] { Someone(6.9f, 3.5f) }));
            Assert.IsNull(FeltAt(Nobody, Lamp(23, 19.6f)));
        }

        [Test]
        public void WhoeverHasFallenIsCold() => Assert.IsNull(FeltAt(new[] { Someone(20, fallen: true) }));

        [Test]
        public void ItGoesToWhatIsWarmThroughStoneAndStaysWithoutAny()
        {
            World world = Field();
            for (int y = Top; y < 16; y++)
                world[new Spot(30, y)] = new Block(BlockKind.Stone);
            var it = new NineBreaths();
            Assert.AreEqual(new Spot(21, 3), it.Swim(world, There, Nobody, new[] { Lamp(35) }));
            Assert.AreEqual(new Spot(19, 3), it.Swim(world, There, new[] { Someone(12) }, NoLamps));
            Assert.AreEqual(There, it.Swim(world, There, Nobody, NoLamps));
        }

        // ---- Its ground

        [Test]
        public void ItNeedsSixOfLooseGroundThatNobodyBuilt()
        {
            World world = Field();
            Assert.IsTrue(SiltDiver.IsIn(world, Its, There));
            world[new Spot(25, 3)] = default(Block).Placed(BlockKind.Silt, BlockShape.Full);
            Assert.IsFalse(SiltDiver.IsIn(world, Its, There));
            Assert.AreEqual(There.X - 1, new NineBreaths().Swim(world, new Spot(19, 3), Nobody, new[] { Lamp(33) }).X, "No further.");
        }

        private static bool Starts(World world, Spot at, Warm lamp) => new NineBreaths().Start(world, at, Its.Health, Nobody, new[] { lamp });

        [TestCase(20)]
        [TestCase(25)]
        public void ItNeedsRoomOverAllOfIt(int over)
        {
            World world = Field();
            Assert.IsTrue(Starts(world, There, Lamp(23, 4.5f)));
            world[new Spot(over, Top)] = default(Block).Placed(BlockKind.Timber, BlockShape.Full);
            Assert.IsFalse(Starts(world, There, Lamp(23, 4.5f)), "Planks.");
            world[new Spot(over, Top)] = default(Block).Placed(BlockKind.Timber, BlockShape.Platform);
            Assert.IsFalse(Starts(world, There, Lamp(23, 4.5f)), "A Platform that somebody placed.");
            Assert.IsFalse(Starts(world, new Spot(20, 2), Lamp(23, 4.5f)), "Loose ground over it.");
        }

        // ---- When it bursts

        [TestCase(25, 4.5f, true)]
        [TestCase(21, 4.5f, true)]
        [TestCase(25.1f, 4.5f, false)]
        [TestCase(20.9f, 4.5f, false)]
        [TestCase(23, 7, true)]
        [TestCase(23, 7.1f, false)]
        public void ItBurstsUnderWhatIsNearEnough(float x, float y, bool bursts)
        {
            World world = Field();
            Assert.AreEqual(bursts, Starts(world, There, Lamp(x, y)));
            Assert.AreEqual(bursts, new NineBreaths().Start(world, There, Its.Health, new[] { Someone(x, y) }, NoLamps));
        }

        [Test]
        public void TheLineToItMustBeFree()
        {
            World world = Field();
            for (int x = 15; x < 32; x++)
                world[new Spot(x, 5)] = new Block(BlockKind.Stone);
            Assert.IsFalse(Starts(world, There, Lamp(23, 6.5f)));
            Assert.IsTrue(Starts(world, There, Lamp(23, 4.5f)));
        }

        [Test]
        public void ItWarnsBurstsAndLiesThere()
        {
            World world = Field();
            var it = new NineBreaths();
            Warm[] lamps = { Lamp(23, 4.5f) };
            Assert.IsTrue(it.Start(world, There, Its.Health, Nobody, lamps));
            Assert.IsFalse(it.Start(world, There, Its.Health, Nobody, lamps), "It does already.");
            Assert.IsFalse(it.Passes(0.85, isUnder: true));
            Assert.AreEqual(AttackPhase.Warning, it.Phase);
            Assert.IsTrue(it.Passes(0.1, isUnder: true));
            Assert.AreEqual(AttackPhase.Danger, it.Phase);
            Assert.IsFalse(it.Passes(0.3, isUnder: false));
            Assert.AreEqual(AttackPhase.Rest, it.Phase);
            it.Passes(2.4, isUnder: false);
            Assert.AreEqual(AttackPhase.Rest, it.Phase);
            it.Passes(0.1, isUnder: false);
            Assert.AreEqual(AttackPhase.Ready, it.Phase);
            it.Start(world, There, Its.Health, Nobody, lamps);
            it.Stop();
            Assert.AreEqual(AttackPhase.Ready, it.Phase, "Dragged out.");
        }

        [Test]
        public void TheMiddleFourBurstThreeHigh()
        {
            Burst burst = Burst.Of(Field(), Its, There);
            var covered = from x in Enumerable.Range(15, 20) from y in Enumerable.Range(0, 12) let spot = new Spot(x, y) where burst.Covers(spot) select spot;
            CollectionAssert.AreEquivalent(from x in Enumerable.Range(21, 4) from y in Enumerable.Range(Top, 3) select new Spot(x, y), covered);
            Assert.IsTrue(burst.Covers(new Body(20.7f, 4.4f, 0.8f, 0.8f)));
            Assert.IsFalse(burst.Covers(new Body(20.5f, 4.4f, 0.8f, 0.8f)), "Beside it.");

            Burst divers = Burst.Of(Field(), Mob.Of(MobKind.SiltDiver), There);
            Assert.AreEqual((false, true, true, false), (divers.Covers(new Spot(19, 4)), divers.Covers(new Spot(20, 4)), divers.Covers(new Spot(21, 4)), divers.Covers(new Spot(22, 4))));
        }

        // The best answer in the sheet: the lamp between it and you, three steps back.
        [Test]
        public void ItBurstsAtTheLampAndNotAtWhoeverStandsBehindIt()
        {
            World world = Field();
            var it = new NineBreaths();
            var lamp = new Spot(32, Top);
            Warm[] lamps = { Lamp(32.5f, 4.5f) };
            SeenPlayer[] players = { Someone(35.5f) };
            Spot at = There;
            for (int step = 0; step < 30 && !it.Start(world, at, Its.Health, players, lamps); step++)
                at = it.Swim(world, at, players, lamps);
            Assert.AreEqual(AttackPhase.Warning, it.Phase);
            Burst burst = Burst.Of(world, Its, at);
            Assert.AreEqual((true, false), (burst.Covers(lamp), burst.Covers(players[0].Body)));
        }

        [Test]
        public void ALampOfTheWorldThatItHasBurstAtIsNoLongerWarm()
        {
            var its = new Spot(24, Top);
            Warm[] lamps = { Warm.Lamp(24.5f, 4.5f, its), Lamp(30) };
            var it = new NineBreaths();
            Assert.AreEqual(24.5f, it.Nearest(Its.BodyAt(There), Nobody, lamps)?.X);
            it.LeavesAlone(new[] { its });
            Assert.AreEqual(30, it.Nearest(Its.BodyAt(There), Nobody, lamps)?.X);
            Assert.AreEqual(24.5f, new NineBreaths().Nearest(Its.BodyAt(There), Nobody, lamps)?.X, "Another one feels it.");
        }

        // ---- Hurt

        [TestCase(80, 9)]
        [TestCase(72, 9)]
        [TestCase(71, 8)]
        [TestCase(40, 5)]
        [TestCase(8, 1)]
        [TestCase(1, 1)]
        [TestCase(0, 0)]
        public void OneBreathLessForEachNinth(int health, int breaths) => Assert.AreEqual(breaths, NineBreaths.BreathsAt(health));

        [Test]
        public void BelowHalfItMustComeUpAfterSixSeconds()
        {
            World world = Field();
            var it = new NineBreaths();
            bool Starts(int health, Spot at) => it.Start(world, at, health, Nobody, NoLamps);
            it.Passes(5.9, isUnder: true);
            Assert.IsFalse(Starts(39, There));
            it.Passes(0.2, isUnder: true);
            Assert.IsFalse(Starts(40, There), "Half is not below half.");
            Assert.IsFalse(Starts(39, new Spot(20, 2)), "There is no room.");
            it.Passes(1, isUnder: true);
            Assert.IsTrue(Starts(39, There), "At the first place that has some.");

            // Warning, burst and rest.
            it.Passes(0.9, isUnder: true);
            it.Passes(0.3, isUnder: false);
            it.Passes(2.5, isUnder: false);
            Assert.AreEqual(AttackPhase.Ready, it.Phase);
            it.Passes(5.9, isUnder: true);
            Assert.IsFalse(Starts(39, There), "From each dive on.");
            it.Passes(0.1, isUnder: false);
            it.Passes(5.9, isUnder: true);
            Assert.IsFalse(Starts(39, There), "It was dragged out in between.");
            it.Passes(0.2, isUnder: true);
            Assert.IsTrue(Starts(39, There));
        }

        [TestCase(MobAct.Rests, 5.1f, 20)]
        [TestCase(MobAct.Goes, 5.1f, 20)]
        [TestCase(MobAct.Rests, 5f, 10)]
        [TestCase(MobAct.Rests, null, 10)]
        [TestCase(MobAct.Strikes, 5.1f, 10)]
        public void ABlowFromAboveCountsDoubleWhileItLiesThere(MobAct act, float? fromY, int damage)
        {
            // On the ground: from 4 to 5.
            MobState there = new MobState(MobKind.NineBreaths, 23, 4.5f, true).Doing(act, 1);
            Assert.AreEqual(damage, there.DamageFrom(10, 22, fromY));
            Assert.AreEqual(damage, there.DamageFrom(10, 24, fromY));
            Assert.AreEqual(10, new MobState(MobKind.SiltDiver, 23, 4.5f, true).Doing(act, 1).DamageFrom(10, 22, fromY));
        }
    }
}
