using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Who is in the way of loose ground that falls (#75, "In the way" in ticket-lands-maker.md). A player is 0.8 wide and
    // high here, a Trundler 1.6 wide and 1.2 high.
    public sealed partial class WorldMessagesTests
    {
        // Rubble over this column, with its stone gone.
        private void Drops(int x, int from, int many)
        {
            PileOnStone(x, from, many);
            Undercut(x, from - 1);
        }

        private void Walls(int left, int right, int from, int to)
        {
            for (int y = from; y <= to; y++)
                truth[new Spot(left, y)] = truth[new Spot(right, y)] = new Block(BlockKind.Stone);
        }

        private List<int> Lifted()
        {
            var lifted = new List<int>();
            host.MobLifted += lifted.Add;
            return lifted;
        }

        private static (float, float) WhereIs(MobState mob) => (mob.X, (float)Math.Round(mob.Y, 3));

        // ---- Players

        [TestCase(162.5f, 161.5f, 10)]
        [TestCase(162.7f, 163.5f, 10)]
        [TestCase(161.5f, 161.5f, 0)]
        [TestCase(163.41f, 163.41f, 0)]
        public void APlayerIsPushedToTheNearestSideAndHurtOnce(float x, float to, int hurt)
        {
            Pc reed = Joined(1, x), friend = Joined(2, 158.5f), wick = JoinedHere(3, x, With());
            var moves = MovesOn(friend);
            var hurts = HurtsOf(reed);
            Drops(162, Ground + 10, 3);
            Play(4);
            Assert.AreEqual(Rows(Ground, 3), RubbleIn(truth, 162));
            AssertAt(to, reed.Body);
            AssertAt(to, wick.Body);
            Assert.AreEqual((100 - hurt, 100 - hurt, 100), (Life(1).Health, Life(3).Health, Life(2).Health));
            CollectionAssert.AreEqual(hurt == 0 ? new (HurtOf, int)[0] : new[] { (HurtOf.Host, hurt) }, hurts);
            CollectionAssert.AreEquivalent(hurt == 0 ? new (int, MovedWhy)[0] : new[] { (1, MovedWhy.Pushed), (3, MovedWhy.Pushed) }, moves);
        }

        [Test]
        public void APlayerIsHitWhenItReachesThemAndNotWhenItLies()
        {
            Pc wick = JoinedHere(1, 162.5f, With());
            Drops(162, Ground + 40, 1);
            host.See(1, new Body(162.5f, Ground + 35.4f, 0.8f, 0.8f));
            Play(0.9);
            Assert.AreEqual((100, 162.5f), (Life(1).Health, host.LifeOf(1) == null ? 0 : wick.Body.X));
            Play(0.3);
            Assert.AreEqual((90, 161.5f), (Life(1).Health, wick.Body.X));
            Assert.AreEqual(1, wick.Guest.LooseFalls.Count, "it goes on falling");
        }

        [TestCase(5, 1)]
        [TestCase(1, 1)]
        [TestCase(11, 1)]
        [TestCase(12, 2)]
        public void ItNeverTakesTheirLastHealth(int has, int left)
        {
            Pc wick = JoinedHere(1, 162.5f, With());
            host.Hurt(1, 100 - has, HurtFrom.NoArmourHelps);
            Play(1.2);
            Drops(162, Ground + 3, 2);
            Play(3);
            Assert.AreEqual((LifeState.Stands, left), (Life(1).State, Life(1).Health));
            AssertAt(161.5f, wick.Body);
        }

        [Test]
        public void ArmourHelpsAgainstIt()
        {
            JoinedHere(1, 162.5f, Dressed());
            Drops(162, Ground + 3, 2);
            Play(3);
            int takes = Armour.Leaves(10, 10, 100, false);
            Assert.Less(takes, 10);
            Assert.AreEqual(100 - takes, Life(1).Health);
        }

        [Test]
        public void EachPieceHurtsThemOnceHoweverOftenItReachesThem()
        {
            Pc wick = JoinedHere(1, 162.5f, With());
            Drops(162, Ground + 80, 1);
            host.See(1, new Body(162.5f, Ground + 70.4f, 0.8f, 0.8f));
            Play(2);
            Assert.AreEqual((90, 161.5f), (Life(1).Health, wick.Body.X));
            // They come back under it, long after nothing hurt them for a moment.
            host.See(1, new Body(162.5f, Ground + 10.4f, 0.8f, 0.8f));
            wick.Body = new Body(162.5f, Ground + 10.4f, 0.8f, 0.8f);
            Play(5);
            Assert.AreEqual((90, 161.5f), (Life(1).Health, wick.Body.X), "it pushes them again");
            Drops(161, Ground + 14, 1);
            Play(3);
            Assert.AreEqual(80, Life(1).Health, "and another piece hurts again");
        }

        [Test]
        public void InAShaftTheyComeOutOnTopAndNeverThroughItsWall()
        {
            Walls(161, 163, Ground, Ground + 50);
            Pc wick = JoinedHere(1, 162.5f, With());
            Drops(162, Ground + 5, 20);
            Play(5);
            Assert.AreEqual(Rows(Ground, 20), RubbleIn(truth, 162));
            Assert.AreEqual((162.5f, Ground + 20.4f), (wick.Body.X, (float)Math.Round(wick.Body.Y, 3)));
        }

        [Test]
        public void WhoFallsWithItIsOnTopOfItAndNotHurt()
        {
            Pc wick = JoinedHere(1, 158.5f, With());
            Drops(162, Ground + 5, 2);
            while (wick.Guest.LooseFalls.Count == 0 || wick.Guest.FootOf(wick.Guest.LooseFalls.Keys.Single(), now) > Ground + 0.9f)
                PlayATick();
            // They have sunk into its upper Block.
            host.See(1, new Body(162.5f, Ground + 1.7f, 0.8f, 0.8f));
            Play(1);
            Assert.AreEqual(Rows(Ground, 2), RubbleIn(truth, 162));
            Assert.AreEqual((100, 162.5f, Ground + 2.4f), (Life(1).Health, wick.Body.X, (float)Math.Round(wick.Body.Y, 3)));
        }

        [Test]
        public void AGhostIsNotInTheWay()
        {
            Pc reed = Joined(1, 158.5f), wick = JoinedHere(2, 162.5f, With());
            var moves = MovesOn(reed);
            host.Hurt(2, 100, HurtFrom.NoArmourHelps);
            Assert.AreEqual(LifeState.Ghost, Life(2).State);
            Drops(162, Ground + 3, 2);
            Play(2);
            Assert.AreEqual(Rows(Ground, 2), RubbleIn(truth, 162));
            Assert.IsEmpty(moves);
            Assert.AreEqual(162.5f, wick.Body.X);
        }

        [Test]
        public void WhoeverIsInsideGreatUncleGulpIsNotThere()
        {
            Pc wick = JoinedHere(1, 162.5f, With());
            host.SetBoss(new BossState(Uncle.Number, Green.Place, BossPhase.Fighting, now, 1, Uncle.Health, 0));
            Assert.IsTrue(host.Snare(Uncle.Number, 1));
            Drops(162, Ground + 3, 2);
            Play(1.5);
            Assert.AreEqual((100, 162.5f, Rows(Ground, 2)), (Life(1).Health, wick.Body.X, RubbleIn(truth, 162)));
            Assert.IsNotNull(host.SnareOf(Uncle.Number));
        }

        [Test]
        public void ASavePushesAPlayerOutOfWhatItLands()
        {
            Pc reed = Joined(1, 162.5f);
            Drops(162, Ground + 30, 2);
            Play(0.7);
            AssertAt(162.5f, reed.Body);
            host.LooseGroundLandsNow();
            Play(1);
            AssertAt(161.5f, reed.Body);
            Assert.AreEqual((90, Rows(Ground, 2)), (Life(1).Health, RubbleIn(truth, 162)));
            AssertTheSame(reed);
        }

        // ---- Mobs

        [Test]
        public void TwoMobsUnderOnePieceAreOnTopOfItUnhurtWhereTheyWereAcross([Values] bool save)
        {
            Pc reed = Joined(1), wick = JoinedHere(2, 158.5f, With());
            int one = Dummy(162.6f, 30), other = Dummy(163, 7), beside = Dummy(164.9f, 30);
            List<int> lifted = Lifted();
            Drops(162, Ground + 10, 3);
            Play(0.7);
            Assert.AreEqual((162.6f, Ground + 0.6f), WhereIs(Mobs[one]), "it has not come down");
            if (save)
                host.LooseGroundLandsNow();
            Play(3);
            Assert.AreEqual(Rows(Ground, 3), RubbleIn(truth, 162));
            Assert.AreEqual(((162.6f, Ground + 3.6f), (163f, Ground + 3.6f), (164.9f, Ground + 0.6f)),
                (WhereIs(Mobs[one]), WhereIs(Mobs[other]), WhereIs(Mobs[beside])));
            Assert.AreEqual((30, 7), (Mobs[one].Health, Mobs[other].Health));
            CollectionAssert.AreEqual(new[] { one, other }, lifted);
            AssertTheSameMobs(reed);
            AssertTheSameMobs(wick);
            Assert.IsEmpty(loose.Ids);
        }

        [TestCase(162.5f, 161f)]
        [TestCase(162.8f, 164f)]
        [TestCase(162.2f, 161f)]
        public void UnderALowRoofItGoesToTheNearestSideWhereItFitsTheLeftOneOfTwo(float x, float to)
        {
            for (int column = 155; column < 170; column++)
                truth[new Spot(column, Ground + 2)] = column == 162 ? default : new Block(BlockKind.Stone);
            int mob = Dummy(x, 30);
            Drops(162, Ground + 6, 2);
            Play(3);
            Assert.AreEqual(Rows(Ground, 2), RubbleIn(truth, 162));
            Assert.AreEqual((to, Ground + 0.6f), WhereIs(Mobs[mob]));
            Assert.AreEqual(30, Mobs[mob].Health);
        }

        // Only column 162 has a way up, and that is too narrow. Behind the walls there is room enough.
        private (int One, int Other) TwoInAPocket()
        {
            Walls(161, 164, Ground, Ground + 1);
            for (int y = Ground + 2; y < Ground + 12; y++)
                truth[new Spot(161, y)] = truth[new Spot(163, y)] = truth[new Spot(164, y)] = new Block(BlockKind.Stone);
            return (Dummy(162.9f, 30), Dummy(163.1f, 7));
        }

        [Test]
        public void InASealedPocketTheBlocksAreThingsAndNobodyIsBuried([Values] bool save)
        {
            (int one, int other) = TwoInAPocket();
            Pc reed = Joined(1, 158.5f);
            List<int> lifted = Lifted();
            Drops(162, Ground + 5, 3);
            Play(0.6);
            if (save)
                host.LooseGroundLandsNow();
            Play(3);
            Assert.AreEqual("", RubbleIn(truth, 162));
            Assert.AreEqual((ItemKind.Rubble, 3), (loose[loose.Ids.First()].Kind, loose.Ids.Sum(id => loose[id].Count)));
            Assert.IsTrue(loose.Ids.All(id => loose.At(id) == new Spot(162, Ground)));
            Assert.AreEqual(((162.9f, Ground + 0.6f), (163.1f, Ground + 0.6f)), (WhereIs(Mobs[one]), WhereIs(Mobs[other])));
            Assert.AreEqual((30, 7), (Mobs[one].Health, Mobs[other].Health));
            Assert.IsEmpty(lifted);
            Assert.IsEmpty(reed.Guest.LooseFalls);
            AssertTheSame(reed);
        }

        [Test]
        public void WhatLandsUnderAMobInAPocketStaysThere()
        {
            TwoInAPocket();
            truth[new Spot(162, Ground - 1)] = truth[new Spot(162, Ground - 1)].Dug();
            Drops(162, Ground + 5, 3);
            Play(3);
            Assert.AreEqual($"{Ground - 1}", RubbleIn(truth, 162));
            Assert.AreEqual(2, loose.Ids.Sum(id => loose[id].Count));
        }

        // What it was at goes on from where it is, but no leap does.
        [TestCase(MobAct.Goes, MobAct.Goes)]
        [TestCase(MobAct.Warns, MobAct.Warns)]
        [TestCase(MobAct.Hops, MobAct.Rests)]
        [TestCase(MobAct.Strikes, MobAct.Rests)]
        [TestCase(MobAct.Slides, MobAct.Rests)]
        [TestCase(MobAct.Drops, MobAct.Rests)]
        [TestCase(MobAct.Hidden, MobAct.Hidden)]
        public void ALeapIsOverWhenItIsLifted(MobAct before, MobAct after)
        {
            Pc wick = JoinedHere(1, 158.5f, With());
            int mob = Dummy(162.6f);
            Mobs.Set(mob, Mobs[mob].Doing(before, now, 170, Ground));
            double began = now;
            Drops(162, Ground + 3, 2);
            Play(3);
            Assert.AreEqual((after, (162.6f, Ground + 2.6f)), (Mobs[mob].Act, WhereIs(Mobs[mob])));
            Assert.AreEqual(before != after, Mobs[mob].Since > began);
            AssertTheSameMobs(wick);
        }

        [Test]
        public void AWoundPotIsNoLongerOnItsHop()
        {
            int pot = Mobs.Add(new MobState(MobKind.LooseEnd, 162.5f, Ground + 0.5f, true).Doing(MobAct.WoundPot, now, 170, Ground));
            Drops(162, Ground + 3, 2);
            Play(3);
            Assert.AreEqual((MobAct.WoundPot, 0f), (Mobs[pot].Act, Mobs[pot].AimX));
            Assert.AreEqual(Ground + 2, Mobs[pot].Y - Mobs[pot].Line.Height / 2, 1e-3);
        }

        [Test]
        public void AThingOfTheLandscapeAndWhoeverHidesInAPipeStay()
        {
            int thing = Dummy(162.6f), hidden = Mobs.Add(new MobState(MobKind.Downpipe, 162.5f, Ground + 0.5f, true).Doing(MobAct.Hidden, now));
            Mobs.Set(thing, Mobs[thing].Doing(MobAct.Thing, now));
            List<int> lifted = Lifted();
            Drops(162, Ground + 3, 2);
            Play(3);
            Assert.AreEqual(Rows(Ground, 2), RubbleIn(truth, 162));
            Assert.IsEmpty(lifted);
            Assert.AreEqual(((162.6f, Ground + 0.6f), (162.5f, Ground + 0.5f)), (WhereIs(Mobs[thing]), WhereIs(Mobs[hidden])));
        }

        [Test]
        public void WhoeverLooksOutOfItsPipeCannotLeaveItSoTheBlocksAreThings()
        {
            int pipe = Mobs.Add(new MobState(MobKind.Downpipe, 162.5f, Ground + 0.5f, true).Doing(MobAct.Warns, now, 160, Ground));
            Drops(162, Ground + 3, 2);
            Play(3);
            Assert.AreEqual("", RubbleIn(truth, 162));
            Assert.AreEqual((162.5f, Ground + 0.5f), WhereIs(Mobs[pipe]));
            Assert.AreEqual(2, loose.Ids.Sum(id => loose[id].Count));
        }

        [Test]
        public void WhatIsTakenAlongIsLetGoAndLifted()
        {
            Taking(159);
            int mob = Dummy(162.6f);
            Drops(162, Ground + 3, 2);
            Assert.IsTrue(host.TakeAlong(mob, Ball, now + 9));
            Play(3);
            Assert.IsNull(host.TakerOf(mob));
            CollectionAssert.AreEqual(new[] { mob }, fell.Select(one => one.Mob));
            Assert.AreEqual((162.6f, Ground + 2.6f), WhereIs(Mobs[mob]));
        }

        [Test]
        public void WhoeverHangsOnAWallLetsGoOfIt()
        {
            Wall(164);
            Pc reed = Shooter();
            int mob = Dummy(163.2f);
            Fight(0.5);
            Shoot(reed, mob);
            Assert.AreEqual(MobAct.OnWall, Mobs[mob].Act);
            Drops(162, Ground + 3, 2);
            Fight(1.5);
            Assert.AreEqual((MobAct.Rests, (163.2f, Ground + 2.6f)), (Mobs[mob].Act, WhereIs(Mobs[mob])));
            Assert.AreEqual(1, fell.Count);
        }

        [Test]
        public void AJarIsLiftedWithWhoeverSitsInIt()
        {
            Pc reed = Glazier();
            int mob = Dummy(163);
            Fight(0.5);
            ThrowsAt(reed, mob);
            Assert.AreEqual(MobAct.InJar, Mobs[mob].Act);
            Drops(162, Ground + 3, 2);
            Fight(2);
            Assert.AreEqual((MobAct.InJar, (163f, Ground + 2.6f)), (Mobs[mob].Act, WhereIs(Mobs[mob])));
        }

        [Test]
        public void ASandGulpThatIsOnlyAFlagComesUpOnTop()
        {
            Floor(130, 190);
            Pc reed = Striker();
            int gulp = SandGulpAt();
            Fight(0.5);
            Drops(165, Ground + 2, 2);
            Fight(0.6);
            HitWith(reed, gulp);
            Assert.AreEqual(MobAct.Flag, Mobs[gulp].Act);
            Fight(0.45);
            Assert.AreEqual((MobAct.BuildsUp, (float)Ground + 2.5f), (Mobs[gulp].Act, (float)Math.Round(Mobs[gulp].Y, 3)));
            CollectionAssert.AreEqual(new[] { "apart", "builds" }, SandDid);
            Fight(1);
            CollectionAssert.AreEqual(new[] { "apart", "builds", "whole" }, SandDid);
            Assert.AreEqual(Rows(Ground, 2), RubbleIn(truth, 165));
        }

        [Test]
        public void SomebodyWhoIsAwayWhenTheNextIsLiftedIsNoTrouble()
        {
            int first = Dummy(162.6f), second = Dummy(163);
            host.MobLifted += mob =>
            {
                if (mob == first)
                    host.MobTakenAway(second);
            };
            Drops(162, Ground + 3, 2);
            Assert.DoesNotThrow(() => Play(3));
            CollectionAssert.AreEqual(new[] { first }, Mobs.Ids);
        }
    }
}
