using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Nobody Home's stove (#93): docs/sandbox/ticket-nobody-home.md, section 2.
    public sealed partial class WorldMessagesTests
    {
        private const float ByTheStove = 4.5f;

        private IReadOnlyList<BossPart> Parts => host.PartsOf(NobodyHome.Number);

        private BossPart Door => Parts.Single(part => part.Kind == (byte)NobodyPart.Door);

        private bool IsStoveOpen() => Parts.Any(part => part.Kind == (byte)NobodyPart.Door);

        private HitTarget Stove => HitTarget.BossPart(NobodyHome.Number, Door.Number);

        private ThreadEnd OnTheStove => ThreadEnd.OnBossPart(NobodyHome.Number, Door.Number);

        // Somebody with a blade stands by the stove of a house that has shut.
        private Pc ByHisStove(int player = 1, params ItemKind[] weapons)
        {
            OpenTheCrookedHouse();
            host.Rolls = new Rolls(n => 0);
            Pc pc = Comes(player, 9, Armed(weapons));
            Stand(pc, ByTheStove);
            Play(0.2);
            Assert.IsTrue(IsFighting);
            return pc;
        }

        private void WaitFor(Func<bool> done, double atMost = 8)
        {
            for (double end = now + atMost; !done();)
            {
                Assert.Less(now, end, "it never came");
                Fight(Tick);
            }
        }

        private double WhenTrue(Func<bool> done)
        {
            WaitFor(done);
            return now;
        }

        private void WaitForTheOpenStove() => WaitFor(IsStoveOpen);

        // After a Gust it stands open for less long. Not one that was open already.
        private void WaitForTheOpenStoveAfterASlam(Pc pc)
        {
            WaitFor(() => !IsStoveOpen());
            WaitFor(() => IsStoveOpen() && pc.Guest.Attacks[NobodyHome.Number].Move == (int)NobodyMove.Slam, 20);
        }

        [Test]
        public void HisHealthIsForHowManyFightHim([Values(1, 2, 3, 4)] int players)
        {
            OpenTheCrookedHouse(isDim: false);
            Assert.AreEqual((700, 1), (Home.Health, Home.Players));
            for (int player = 1; player <= players; player++)
                Comes(player, 8 + player);
            TheDimBegins();
            Play(0.2);

            Assert.AreEqual((BossPhase.Fighting, players, new[] { 700, 933, 1400, 1866 }[players - 1]),
                (Home.Phase, Home.Players, Home.Health));
        }

        [Test]
        public void WhoeverJoinsAtHalfFindsHalfOfTheLargerHealth()
        {
            OpenTheCrookedHouse();
            Comes(1, 9);
            host.SetBoss(Home.With(350, 0));

            Pc wick = Comes(2, 12);
            Play(1);

            Assert.AreEqual((2, 467), (Home.Players, Home.Health));
            Assert.AreEqual(467, wick.Guest.Bosses[NobodyHome.Number].Health);
        }

        [Test]
        public void AShutStoveTakesNoDamageAndGivesNoLight()
        {
            Pc reed = ByHisStove();
            var answers = AnswersOf(reed);
            int won = 0;
            host.LightWon += (player, much) => won += much;
            Assert.IsFalse(IsStoveOpen());

            Blow blow = Swing(reed);
            Hit(reed, blow, HitTarget.BossPart(NobodyHome.Number, 1));
            Hit(reed, blow, HitTarget.Boss(NobodyHome.Number));
            Fight(0.5);

            CollectionAssert.AreEqual(new[] { HitRefusal.NothingThere, HitRefusal.NothingThere }, Whys(answers));
            Assert.AreEqual((700, 0), (Home.Health, won));
        }

        [Test]
        public void TheOpenStoveTakesABlowAndGivesLight()
        {
            Pc reed = ByHisStove();
            var answers = AnswersOf(reed);
            int won = 0;
            host.LightWon += (player, much) => won += much;
            WaitForTheOpenStove();
            Assert.IsTrue(IsStoveOpen());

            Hit(reed, Swing(reed), Stove);
            Fight(0.5);

            CollectionAssert.AreEqual(new[] { HitRefusal.None }, Whys(answers));
            Assert.AreEqual((690, 1), (Home.Health, won));
            Assert.AreEqual(690, reed.Guest.Bosses[NobodyHome.Number].Health);
        }

        [Test]
        public void HeAttacksAfterOneAndAHalfSecondsThenOpensAndRests()
        {
            Pc reed = ByHisStove();
            double shut = Home.Since;
            WaitFor(() => reed.Guest.Attacks.ContainsKey(NobodyHome.Number));
            BossAttack first = reed.Guest.Attacks[NobodyHome.Number];
            Assert.AreEqual((int)NobodyMove.Slam, first.Move);
            Assert.AreEqual(Boss.FirstAttack, first.Begins - shut, 0.05);
            Assert.IsNotNull(NobodyOrders.Strike(first, new NobodyHouse(reed.Guest.Bosses[NobodyHome.Number].Place)));

            double opened = WhenTrue(IsStoveOpen);
            Assert.AreEqual(1.15, opened - first.Begins, 0.05, "when the attack is over");
            byte number = Door.Number;
            double closed = WhenTrue(() => !IsStoveOpen());
            Assert.AreEqual(1.2, closed - opened, 0.05);
            WaitFor(() => reed.Guest.Attacks[NobodyHome.Number].Number != first.Number);
            Assert.AreEqual(Boss.Rest, reed.Guest.Attacks[NobodyHome.Number].Begins - closed, 0.05);

            WaitForTheOpenStove();
            Assert.AreNotEqual(number, Door.Number, "a number of its own for each opening");
        }

        [Test]
        public void BelowHalfHeRestsForLess()
        {
            Pc reed = ByHisStove();
            host.SetBoss(Home.With(349, 0));
            WaitForTheOpenStove();
            int before = reed.Guest.Attacks[NobodyHome.Number].Number;
            double closed = WhenTrue(() => !IsStoveOpen());

            WaitFor(() => reed.Guest.Attacks[NobodyHome.Number].Number != before);

            Assert.AreEqual(Boss.RestBelowHalf, reed.Guest.Attacks[NobodyHome.Number].Begins - closed, 0.05);
        }

        [Test]
        public void AThreadHoldsTheStoveOpenTwoSecondsMoreOnce([Values(1, 2)] int holders)
        {
            Pc reed = ByHisStove();
            var all = new List<Pc> { reed };
            if (holders == 2)
            {
                all.Add(Comes(2, ByTheStove + 2));
                Play(0.2);
            }
            // Not one that was open already while the friend came in.
            WaitForTheOpenStoveAfterASlam(reed);
            double opened = now;
            foreach (Pc pc in all)
                Assert.AreEqual(Refusal.None, pc.Guest.Hold(OnTheStove, pc.Body));
            Fight(0.3);
            Assert.AreEqual(holders, host.HoldersOf(OnTheStove).Count);
            ThreadEnd held = OnTheStove;

            double closed = WhenTrue(() => !IsStoveOpen());

            Assert.AreEqual(1.2 + 2, closed - opened, 0.05);
            Assert.IsEmpty(host.HoldersOf(held), "all let go when it shuts");
            Fight(0.3);
            foreach (Pc pc in all)
                Assert.IsFalse(pc.Guest.Threads.ContainsKey(pc.Player));
        }

        [Test]
        public void TheStoveShutsWhenTheLastLetsGoInTheExtraTime()
        {
            Pc reed = ByHisStove();
            WaitForTheOpenStove();
            double opened = now;
            reed.Guest.Hold(OnTheStove, reed.Body);
            Fight(1.7);
            Assert.IsTrue(IsStoveOpen());

            reed.Guest.LetGo(reed.Body);
            double closed = WhenTrue(() => !IsStoveOpen());

            Assert.AreEqual(1.7, closed - opened, 0.2);
        }

        [Test]
        public void LettingGoBeforeTheTimeRunsOutAddsNothing()
        {
            Pc reed = ByHisStove();
            WaitForTheOpenStove();
            double opened = now;
            reed.Guest.Hold(OnTheStove, reed.Body);
            Fight(0.5);
            reed.Guest.LetGo(reed.Body);

            Assert.AreEqual(1.2, WhenTrue(() => !IsStoveOpen()) - opened, 0.05);
        }

        [Test]
        public void AFriendWhoJoinsWhileItIsOpenSeesTheStove()
        {
            ByHisStove();
            WaitForTheOpenStove();
            harbour.Clock.Passes(0);
            Pc wick = Connect(2, house.Whole.X - 6);
            Stand(wick, -6);
            wick.Guest.Join();
            WaitFor(() => wick.Guest.IsIn && wick.Guest.PartsOf(NobodyHome.Number).Any(part => part.Kind == (byte)NobodyPart.Door), 40);

            Assert.AreEqual(Door.Number, wick.Guest.PartsOf(NobodyHome.Number).Single(part => part.Kind == (byte)NobodyPart.Door).Number);
        }

        [Test]
        public void TheSlamTakes40OnceFromWhoeverItsPcSaysWasHit()
        {
            Pc reed = ByHisStove();
            WaitFor(() => reed.Guest.Attacks.ContainsKey(NobodyHome.Number));
            BossAttack slam = reed.Guest.Attacks[NobodyHome.Number];
            Fight(1.1);
            int before = Life(1).Health;

            reed.Guest.BeHit(HurtBy.Boss(NobodyHome.Number, slam.Number), now, reed.Body);
            reed.Guest.BeHit(HurtBy.Boss(NobodyHome.Number, slam.Number), now, reed.Body);
            Fight(0.3);

            Assert.AreEqual(before - 40, Life(1).Health);
        }

        [Test]
        public void OnlyPart0OfTheSlamHurtsSoThatItHitsOnce()
        {
            Pc reed = ByHisStove();
            WaitFor(() => reed.Guest.Attacks.ContainsKey(NobodyHome.Number));
            BossAttack slam = reed.Guest.Attacks[NobodyHome.Number];
            Fight(1.1);
            int before = Life(1).Health;

            reed.Guest.BeHit(HurtBy.Boss(NobodyHome.Number, slam.Number, 1), now, reed.Body);
            Fight(0.3);
            Assert.AreEqual(before, Life(1).Health, "a part alone");

            reed.Guest.BeHit(HurtBy.Boss(NobodyHome.Number, slam.Number), now, reed.Body);
            reed.Guest.BeHit(HurtBy.Boss(NobodyHome.Number, slam.Number, 1), now, reed.Body);
            reed.Guest.BeHit(HurtBy.Boss(NobodyHome.Number, slam.Number, 2), now, reed.Body);
            Fight(0.3);
            Assert.AreEqual(before - 40, Life(1).Health, "nor a part after the true hit");
        }

        [Test]
        public void TheGroundUnderAChestDoesNotBreak()
        {
            Pc reed = ByHisStove();
            foreach (int column in new[] { 8, 11, 12 })
                truth[At(column, 0)] = truth[At(column, 0)].Placed(BlockKind.Timber, BlockShape.Platform);
            var chest = new WorldObject(ItemKind.Chest, At(11, 1));
            objects.Put(chest);
            chest.Chest.Put(0, new Stack(ItemKind.Brick, 7));

            WaitFor(() => reed.Guest.Attacks.ContainsKey(NobodyHome.Number));
            WaitForTheOpenStove();
            Fight(0.3);

            Assert.AreEqual(BlockKind.None, truth[At(8, 0)].Kind, "the free Platform breaks");
            Assert.AreEqual((BlockShape.Platform, BlockShape.Platform), (truth[At(11, 0)].Shape, truth[At(12, 0)].Shape));
            Assert.AreNotEqual(BlockKind.None, truth[At(11, 0)].Kind);
            Assert.AreNotEqual(BlockKind.None, truth[At(12, 0)].Kind);
            Assert.AreSame(chest, objects[At(11, 1)]);
            Assert.AreEqual(new Stack(ItemKind.Brick, 7), chest.Chest[0]);
        }

        [Test]
        public void TwoHoldersAndOneLetsGoInTheExtraTimeItStaysOpenForTheOther()
        {
            Pc reed = ByHisStove();
            Pc wick = Comes(2, ByTheStove + 2);
            WaitForTheOpenStoveAfterASlam(reed);
            double opened = now;
            reed.Guest.Hold(OnTheStove, reed.Body);
            wick.Guest.Hold(OnTheStove, wick.Body);
            Fight(1.7);

            reed.Guest.LetGo(reed.Body);
            Fight(0.5);
            Assert.IsTrue(IsStoveOpen());

            Assert.AreEqual(1.2 + 2, WhenTrue(() => !IsStoveOpen()) - opened, 0.05);
        }

        [Test]
        public void TheOnlyHolderFallsOrLeavesInTheExtraTimeAndItShutsAtOnce([Values] bool leaves)
        {
            Pc reed = ByHisStove();
            Pc wick = Comes(2, ByTheStove + 2);
            WaitForTheOpenStoveAfterASlam(reed);
            double opened = now;
            wick.Guest.Hold(OnTheStove, wick.Body);
            Fight(1.7);
            Assert.IsTrue(IsStoveOpen());

            if (leaves)
                Leave(wick);
            else
                host.Hurt(2, 1000, HurtFrom.Boss);

            Assert.AreEqual(1.7, WhenTrue(() => !IsStoveOpen()) - opened, 0.1);
        }

        [Test]
        public void WhatBurnsSitsOrSticksOnTheStoveIsGoneWhenItShuts()
        {
            Pc reed = ByHisStove(1, ItemKind.PocketCandle, ItemKind.UnderGlass, ItemKind.Icicle);
            WaitForTheOpenStove();
            HitTarget stove = Stove;
            reed.Guest.Hold(OnTheStove, reed.Body);
            Hit(reed, Swing(reed, ItemKind.UnderGlass), stove);
            Fight(0.4);
            SetsAlight(reed, stove);
            Fight(0.4);
            // The splinter last: the next blow would take it out again.
            for (int stab = 0; stab < 4; stab++)
            {
                Hit(reed, Swing(reed, ItemKind.Icicle), stove);
                Fight(0.3);
            }
            Assert.AreEqual((1, stove, 1), (host.Weapons.Marks.SplintersIn(stove).Count, host.Jars.Single().On, reed.Guest.BossFires.Count),
                "all three are on it");

            WaitFor(() => !IsStoveOpen());
            int health = Home.Health;
            Fight(0.3);

            Assert.IsEmpty(host.Weapons.Marks.SplintersIn(stove));
            Assert.IsEmpty(reed.Guest.Marks.SplintersIn(stove));
            Assert.IsEmpty(host.Jars);
            Assert.IsEmpty(reed.Guest.Jars);
            Assert.IsEmpty(reed.Guest.BossFires);
            Fight(6);
            Assert.AreEqual(health, Home.Health);
        }

        [Test]
        public void APlacedPlatformBreaksAndFallsAsAThing()
        {
            OpenTheCrookedHouse();
            host.Rolls = new Rolls(n => 0);
            Pc reed = Comes(1, 9, With(new Stack(ItemKind.Platform, 9), new Stack(ItemKind.Table, 1)));
            var low = At(11, 0);
            var high = At(8, 1);
            reed.Guest.Place(10, low, BlockShape.Platform, reed.Body, Nobody);
            reed.Guest.Place(10, high, BlockShape.Platform, reed.Body, Nobody);
            reed.Guest.PutObject(11, At(13, 0), reed.Body, Nobody);
            Play(0.5);
            Block placed = truth[low];
            Assert.IsTrue(placed.IsPlaced);
            Assert.IsNotNull(objects[At(13, 0)]);

            WaitFor(() => reed.Guest.Attacks.ContainsKey(NobodyHome.Number));
            WaitForTheOpenStove();
            Fight(0.3);

            Assert.AreEqual(BlockKind.None, truth[low].Kind);
            Assert.AreEqual(BlockKind.None, reed.Guest.World[low].Kind);
            Assert.AreEqual(1, Lies(Item.Dug(placed).Kind));
            Assert.AreEqual(BlockShape.Platform, truth[high].Shape, "above the Slam");
            Assert.IsNotNull(objects[At(13, 0)], "furniture never breaks");
        }

        [Test]
        public void HeAttacksNobodyOutside()
        {
            Pc reed = ByHisStove();
            Stand(reed, -6);
            Play(2.5);

            Assert.IsTrue(IsFighting);
            Assert.IsFalse(reed.Guest.Attacks.ContainsKey(NobodyHome.Number));
        }

        [Test]
        public void HeIsWholeAgainWhenTheyHaveLeft()
        {
            Pc reed = ByHisStove();
            host.SetBoss(Home.With(100, 0));

            Stand(reed, -6);
            Play(4);

            Assert.AreEqual((BossPhase.Waiting, 1, 700), (Home.Phase, Home.Players, Home.Health));
        }

        [Test]
        public void AFightThatWasInterruptedOpensWithFullHealthAndAShutStove()
        {
            ByHisStove();
            WaitForTheOpenStove();
            host.SetBoss(Home.With(100, 0));

            Use(Reopened(harbour));

            Assert.AreEqual((BossPhase.Waiting, 700), (Home.Phase, Home.Health));
            Assert.IsEmpty(Parts);
        }

        [Test]
        public void TheNextFightStartsAfreshAfterALoss()
        {
            Pc reed = ByHisStove();
            WaitForTheOpenStove();
            host.Hurt(1, 1000, HurtFrom.Boss);
            Play(0.2);
            Assert.AreEqual(BossPhase.Lost, Home.Phase);
            Assert.IsEmpty(Parts);
            Play(5);

            Stand(reed, ByTheStove);
            Play(0.2);

            Assert.AreEqual((BossPhase.Fighting, 700), (Home.Phase, Home.Health));
            Assert.IsFalse(IsStoveOpen());
        }

        [Test]
        public void TheStoveBurnsAndThatTakesHisHealthToo()
        {
            Pc reed = ByHisStove(1, ItemKind.PocketCandle);
            WaitForTheOpenStove();
            reed.Guest.Hold(OnTheStove, reed.Body);
            int burnt = 0;
            host.BossBurnt += (target, by, damage) => burnt += damage;
            SetsAlight(reed, Stove);
            Fight(0.3);
            int struck = Home.Health;
            Assert.Less(struck, 700);
            int before = burnt;

            Fight(1.5);

            Assert.Greater(burnt, before);
            Assert.AreEqual(struck - (burnt - before), Home.Health);
        }

        [Test]
        public void WhenHisHealthIsGoneHeIsBeatenAndTheShuttersOpen()
        {
            Pc reed = ByHisStove();
            // To build in the left doorway with afterwards, from outside.
            truth[At(0, 2)] = new Block(BlockKind.None);
            truth[At(-1, 2)] = new Block(BlockKind.Stone);
            Pc builder = JoinedHere(9, house.Whole.X - 2, With(new Stack(ItemKind.Brick, 9)));
            Stand(builder, -1.5f);
            WaitFor(() => !IsStoveOpen());
            WaitForTheOpenStove();
            reed.Guest.Hold(OnTheStove, reed.Body);
            host.SetBoss(Home.With(10, 0));

            Hit(reed, Swing(reed), Stove);
            Fight(0.5);

            Assert.AreEqual((BossPhase.Beaten, 0), (Home.Phase, Home.Health));
            Assert.IsEmpty(Parts);
            Assert.IsEmpty(reed.Guest.Threads);
            Assert.AreEqual(BossPhase.Beaten, reed.Guest.Bosses[NobodyHome.Number].Phase);
            AssertShut(0, false);
            AssertShut(1, false);
            Assert.IsEmpty(loose.Ids, "nothing is given yet");
            Assert.IsTrue(harbour.Bosses.IsStillToLeave(NobodyHome.Number), "what the win leaves comes with slice 7");
            Assert.IsFalse(host.KeepsMobsOut(InHouse(12)), "the fight is over");
            Play(1);
            builder.Guest.Place(10, At(0, 2), BlockShape.Full, builder.Body, Nobody);
            Play(1);
            Assert.AreEqual(BlockKind.Brick, truth[At(0, 2)].Kind, "and the doorway is theirs again");

            Use(Reopened(harbour));
            TheDimBegins();
            Comes(1, 9);
            Play(1);
            Assert.AreEqual(BossPhase.Beaten, Home.Phase);
            // The other one: the Brick stands in this one now.
            AssertShut(1, false);
        }
    }
}
