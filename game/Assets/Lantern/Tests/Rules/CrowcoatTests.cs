using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>The Crowcoat, held to docs/sandbox/meadow-mobs.md (#70).</summary>
    public sealed class CrowcoatTests
    {
        private static Mob Coat => Mob.Of(MobKind.Crowcoat);

        private static string Sheet => Sheets.Read("docs/sandbox/meadow-mobs.md");

        // ---- The sheet

        [Test]
        public void ItsLineInTheTable()
        {
            string[] row = Sheets.Table(Sheet, "## The numbers").Single(line => line[0] == "Crowcoat");
            var swing = (SwingShape)Coat.Attack;

            Assert.AreEqual(int.Parse(Regex.Match(Sheet, @"Crowcoat (\d+),").Groups[1].Value), (int)MobKind.Crowcoat);
            Assert.AreEqual(("Crowcoat", 1), (Coat.Name, Coat.Stage));
            Assert.AreEqual($"{Coat.Health} ({Coat.Hits})", row[3]);
            Assert.AreEqual($"{Coat.Hit}", row[4]);
            Assert.AreEqual(FormattableString.Invariant($"{Coat.Width} × {Coat.Height}"), row[5]);
            Assert.AreEqual(FormattableString.Invariant($"{Coat.Speed}, only unlit"), row[6]);
            Assert.AreEqual(FormattableString.Invariant($"{Coat.Warning}"), row[7]);
            Assert.AreEqual(FormattableString.Invariant($"{Coat.Rest}"), row[8]);
            Assert.AreEqual(FormattableString.Invariant($"{Coat.Sight}"), row[9]);
            Assert.AreEqual(FormattableString.Invariant($"Swings its hayfork {swing.Far} far"), row[10]);
            Assert.AreEqual(MobMoves.Walks, Coat.Moves);
            Assert.IsTrue(Coat.IsOfTheDark, "It comes when it is really dark, as the others of the dark.");
            Assert.IsTrue(Coat.HoldsThread);
        }

        [Test]
        public void ItComesOnlyWhenItIsReallyDark()
        {
            Assert.IsFalse(Coat.MayComeIn(MobPlace.DimOrUnderground, 0.49f));
            Assert.IsTrue(Coat.MayComeIn(MobPlace.DimOrUnderground, 0.5f));
            Assert.IsFalse(Coat.MayComeIn(MobPlace.LitSurface));
        }

        [Test]
        public void WhatItDrops()
        {
            Assert.AreEqual((ItemKind.PatchCloth, ItemKind.TurnipLantern, ItemKind.TurnipGrin), (Coat.Material, Coat.Second, Coat.Special));
            Assert.AreEqual(4, Coat.Coins);
            Assert.AreEqual(Odds.OfSpecial(Rarity.Chiming), MobDrops.LinesOf(MobKind.Crowcoat).Last().Odds, "1 in 25");
        }

        // ---- By day, and climbing down

        private static void Passes(CoatMind mind, MobAttack attack, bool isDay = false, bool isNear = true, bool isLit = false,
            bool goesFor = true) => mind.Passes(isDay, isNear, isLit, goesFor, attack);

        [Test]
        public void ByDayItIsACoatOnItsPole()
        {
            var mind = new CoatMind(hangs: true);
            MobAttack attack = MobAttack.Of(Coat);
            Passes(mind, attack, isDay: true);

            Assert.AreEqual((true, false, false, false), (mind.Hangs, mind.IsStiff, mind.MayAct(attack), mind.LeavesWhenUnseen));
        }

        [TestCase(true, false, false)]
        [TestCase(false, false, true)]
        [TestCase(true, true, true)]
        [TestCase(false, true, true)]
        public void AtNightItClimbsDownWhenSomebodyIsNearAndNobodyLightsIt(bool isNear, bool isLit, bool stays)
        {
            var mind = new CoatMind(hangs: true);
            Passes(mind, MobAttack.Of(Coat), isNear: isNear, isLit: isLit);

            Assert.AreEqual(stays, mind.Hangs);
        }

        [Test]
        public void OnceDownItStaysDownWhenNobodyIsNear()
        {
            var mind = new CoatMind(hangs: true);
            MobAttack attack = MobAttack.Of(Coat);
            Passes(mind, attack);
            Passes(mind, attack, isNear: false, isLit: true);

            Assert.IsFalse(mind.Hangs);
        }

        [Test]
        public void OneThatWalkedInIsAMobAtOnce()
        {
            var mind = new CoatMind(hangs: false);
            MobAttack attack = MobAttack.Of(Coat);
            Passes(mind, attack, isNear: false);

            Assert.AreEqual((false, false, true), (mind.Hangs, mind.IsStiff, mind.MayAct(attack)));
        }

        [Test]
        public void AtDawnItIsACoatAgainAndGoesOnceNobodySeesIt()
        {
            var mind = new CoatMind(hangs: false);
            MobAttack attack = MobAttack.Of(Coat);
            attack.Start();
            Passes(mind, attack, isDay: true);

            Assert.AreEqual((true, false, true), (mind.Hangs, mind.MayAct(attack), mind.LeavesWhenUnseen));
            Assert.AreEqual(AttackPhase.Ready, attack.Phase, "The arm goes down.");
        }

        // ---- Your light

        [Test]
        public void ItMovesOnlyWhileNobodyLightsIt()
        {
            var mind = new CoatMind(hangs: false);
            MobAttack attack = MobAttack.Of(Coat);
            Passes(mind, attack, isLit: true);
            Assert.AreEqual((false, true, false), (mind.Hangs, mind.IsStiff, mind.MayAct(attack)));

            Passes(mind, attack);
            Assert.AreEqual((false, true), (mind.IsStiff, mind.MayAct(attack)));
        }

        [Test]
        public void LitInItsWarningTheAttackIsOff()
        {
            var mind = new CoatMind(hangs: false);
            MobAttack attack = MobAttack.Of(Coat);
            attack.Start();
            attack.Passes(0.5);
            Passes(mind, attack, isLit: true);

            Assert.AreEqual(AttackPhase.Ready, attack.Phase);
            Assert.IsFalse(attack.Passes(1), "No strike.");
        }

        [Test]
        public void LitAfterItsSwingItGoesOnResting()
        {
            var mind = new CoatMind(hangs: false);
            MobAttack attack = MobAttack.Of(Coat);
            attack.Start();
            attack.Passes(Coat.Warning + 0.5);
            Passes(mind, attack, isLit: true);

            Assert.AreEqual(AttackPhase.Rest, attack.Phase);
        }

        [Test]
        public void LitIsTheSameAsForTheButtonThief()
        {
            World world = Hall();
            Body coat = Coat.BodyAt(new Spot(12, 1));
            Assert.IsTrue(ButtonThief.IsLit(world, coat, new[] { On(10, 1, light: 100) }));
            Assert.IsFalse(ButtonThief.IsLit(world, coat, new[] { On(10, 1, light: 100, facesRight: false) }));
        }

        // ---- Its hayfork

        [Test]
        public void TheSwingReachesTwoInFrontAsHighAsItself()
        {
            Body coat = Coat.BodyAt(new Spot(10, 1));
            bool Reaches(float x, float y, bool right = true) =>
                new Swing((SwingShape)Coat.Attack, coat, new Body(coat.X + (right ? 3 : -3), 2, 1, 2)).Covers(new Body(x, y, 1, 2));
            float front = coat.X + coat.Width / 2, back = coat.X - coat.Width / 2;

            Assert.IsTrue(Reaches(front + 2.4f, 2));
            Assert.IsFalse(Reaches(front + 2.6f, 2), "Too far.");
            Assert.IsFalse(Reaches(back - 1, 2), "Behind it.");
            Assert.IsTrue(Reaches(back - 1, 2, right: false));
            Assert.IsFalse(Reaches(front + 1, coat.Y + coat.Height / 2 + 1.1f), "Over it.");
            Assert.IsTrue(Reaches(front + 1, coat.Y + coat.Height / 2 + 0.9f));
        }

        [Test]
        public void OneSwingHurtsEachPlayerOnceAndNotAfterItIsOver()
        {
            Body coat = Coat.BodyAt(new Spot(10, 1));
            var player = new Body(coat.X + 1.5f, 2, 1, 2);
            var swing = new Swing((SwingShape)Coat.Attack, coat, player);

            Assert.IsTrue(swing.TryHit(1, player));
            Assert.IsFalse(swing.TryHit(1, player));
            Assert.IsTrue(swing.TryHit(2, player));
            swing.Passes(Coat.Attack.LastsFor);
            Assert.AreEqual((true, false), (swing.IsOver, swing.TryHit(3, player)));
            Assert.AreEqual(0.2f, Coat.Attack.LastsFor, 0.001f);
        }

        [Test]
        public void TheSideIsWhereTheirPlayerStoodWhenItWasMade()
        {
            StringAssert.Contains("To the side where its player was when the warning began", Sheet);
            Body coat = Coat.BodyAt(new Spot(10, 1));
            Assert.IsTrue(new Swing((SwingShape)Coat.Attack, coat, new Body(14, 2, 1, 2)).IsToRight);
            Assert.IsFalse(new Swing((SwingShape)Coat.Attack, coat, new Body(8, 2, 1, 2)).IsToRight);
        }

        // ---- At most two

        private static PlayerThere Player(float x, float y) => new PlayerThere(new Body(x, y, 1, 2), MobPlace.DimOrUnderground);

        private static bool MayAppear(int x, PlayerThere[] players, params int[] coats)
        {
            World world = Hall(200, 30);
            Body[] others = coats.Select(at => Coat.BodyAt(new Spot(at, 1))).ToArray();
            return MobSpawning.MayAppear(world, Coat, new Spot(x, 1), players, others, new Spot[0], alike: others);
        }

        [Test]
        public void NoThirdOneAppearsNearAPlayer()
        {
            StringAssert.Contains("At most two near one player", Sheet);
            Assert.AreEqual(2, Coat.MostNearOne);
            var one = new[] { Player(100, 2) };

            Assert.IsTrue(MayAppear(120, one, 90), "The second.");
            Assert.IsFalse(MayAppear(120, one, 90, 110), "A third.");
            Assert.IsTrue(MayAppear(120, one, 40, 50), "Those are far from them.");
        }

        [Test]
        public void TheCountIsForEveryPlayerItWouldBeNear()
        {
            var two = new[] { Player(100, 2), Player(140, 2) };

            Assert.IsFalse(MayAppear(120, two, 75, 80), "The one on the left has two.");
            Assert.IsTrue(MayAppear(120, two, 75, 165), "Each has one.");
        }

        [Test]
        public void WhoForgetsToNameTheOthersIsTold()
        {
            World world = Hall(200, 30);
            Assert.Throws<ArgumentNullException>(() =>
                MobSpawning.MayAppear(world, Coat, new Spot(120, 1), new[] { Player(100, 2) }, new Body[0], new Spot[0]));
        }

        [Test]
        public void OnlyTheTwoNearestGoForAPlayer()
        {
            var player = new Body(20, 2, 1, 2);
            var coats = new Dictionary<int, Body>
            {
                [1] = Coat.BodyAt(new Spot(30, 1)),
                [2] = Coat.BodyAt(new Spot(23, 1)),
                [3] = Coat.BodyAt(new Spot(14, 1)),
            };
            int[] Go() => coats.Keys.Where(id => CoatMind.GoesFor(id, player, coats)).OrderBy(id => id).ToArray();

            CollectionAssert.AreEqual(new[] { 2, 3 }, Go());
            coats.Remove(3);
            CollectionAssert.AreEqual(new[] { 1, 2 }, Go());
        }

        [Test]
        public void AThirdStandsStillAndDoesNotStrike()
        {
            var mind = new CoatMind(hangs: false);
            MobAttack attack = MobAttack.Of(Coat);
            Passes(mind, attack, goesFor: false);
            Assert.IsFalse(mind.MayAct(attack));

            Passes(mind, attack);
            Assert.IsTrue(mind.MayAct(attack));
        }

        [TestCase(0.3)]
        [TestCase(0.9)]
        public void OneThatBecomesAThirdEndsItsSwingFirst(double into)
        {
            var mind = new CoatMind(hangs: false);
            MobAttack attack = MobAttack.Of(Coat);
            attack.Start();
            attack.Passes(into);
            AttackPhase before = attack.Phase;
            Passes(mind, attack, goesFor: false);

            Assert.AreEqual(before, attack.Phase);
            Assert.IsTrue(mind.MayAct(attack));
            attack.Passes(Coat.Warning + Coat.Attack.LastsFor + Coat.Rest);
            Assert.IsFalse(mind.MayAct(attack), "Now it stands.");
        }

        [Test]
        public void OfTwoJustAsFarTheOneWithTheLowerNumberGoes()
        {
            var player = new Body(20.5f, 2, 1, 2);
            var coats = new Dictionary<int, Body>
            {
                [3] = Coat.BodyAt(new Spot(25, 1)),
                [2] = Coat.BodyAt(new Spot(15, 1)),
                [1] = Coat.BodyAt(new Spot(20, 1)),
            };

            CollectionAssert.AreEqual(new[] { 1, 2 }, coats.Keys.Where(id => CoatMind.GoesFor(id, player, coats)).OrderBy(id => id));
        }
    }
}
