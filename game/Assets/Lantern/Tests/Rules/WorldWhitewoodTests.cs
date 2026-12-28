using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What everybody hears of the creatures of the Whitewood (#85).
    public sealed partial class WorldMessagesTests
    {
        // On its feet, with so much health left.
        private int Coats(float x, int health, MobAct act)
        {
            int id = Mobs.Add(new MobState(MobKind.SevenCoats, x, Ground + 0.95f, false).With(health));
            Mobs.Set(id, Mobs[id].Doing(act, now, 150, Ground));
            return id;
        }

        [TestCase(80, 0.95f, MobAct.Strikes, MobAct.Strikes)]
        [TestCase(50, 0.7f, MobAct.Strikes, MobAct.Strikes)]
        [TestCase(20, 0.35f, MobAct.Goes, MobAct.Strikes)]
        [TestCase(20, 0.35f, MobAct.Goes, MobAct.Rests)]
        [TestCase(50, 0.7f, MobAct.Rests, MobAct.Rests)]
        public void ABlowMakesItLowerAndTheLastCoatEndsWhatItWasAt(int health, float up, MobAct after, MobAct before)
        {
            Pc reed = Joined(1, character: Armed()), wick = JoinedHere(2, 158.5f, With());
            int coats = Coats(162.5f, health, before);
            Fight(1);
            double struck = now;
            Hit(reed, Swing(reed), HitTarget.Mob(coats));
            Fight(0.5);

            Assert.AreEqual((health - 10, after), (Mobs[coats].Health, Mobs[coats].Act));
            Assert.AreEqual(Ground + up, Mobs[coats].Y, 0.001f);
            if (after != before)
                Assert.That(Mobs[coats].Since, Is.InRange(struck, now), "It stands up at once.");
            foreach (Pc pc in new[] { reed, wick })
                AssertTheSameMobs(pc);
        }

        // A big flame takes 40, and then the fire 1 after 1 s, one after 1.5 s and one after 2 s.
        [TestCase(MobAct.Strikes)]
        [TestCase(MobAct.Rests)]
        public void FireThatTakesTheLastCoatEndsWhatItWasAtToo(MobAct act)
        {
            Pc reed = Joined(1, character: Armed(ItemKind.PocketCandle));
            int coats = Coats(162.5f, 52, MobAct.Goes);
            Fight(0.3);
            SetsAlight(reed, HitTarget.Mob(coats));
            Fight(0.3);
            Assert.AreEqual(12, Mobs[coats].Health);
            Mobs.Set(coats, Mobs[coats].Doing(act, now, 150, Ground));
            HurtBy by = HurtBy.Mob(coats, Mobs[coats]);
            Fight(1.4);

            Assert.AreEqual((10, MobAct.Goes), (Mobs[coats].Health, Mobs[coats].Act));
            Assert.AreEqual(Ground + 0.35f, Mobs[coats].Y, 0.001f);
            AssertTheSameMobs(reed);
            reed.Guest.BeHit(by, now, reed.Body);
            Fight(0.3);
            Assert.AreEqual(act == MobAct.Strikes ? 100 - 26 : 100, Life(1).Health, "What the lance did before still counts as the lance's.");
        }

        // The shot takes 12: before it is a drift that nothing moves, and after it the general, 0.7 wide.
        [Test]
        public void AJellyHoldsTheGeneralOnAWall()
        {
            Wall(164);
            Pc reed = Shooter();
            int coats = Coats(163.5f, 20, MobAct.Goes);
            Fight(0.5);
            Shoot(reed, coats);
            Assert.AreEqual((8, MobAct.OnWall), (Mobs[coats].Health, Mobs[coats].Act));
            Assert.AreEqual(coats, hung.Single().Mob);
        }

        [Test]
        public void AJellyPushesTheGeneralAsFarAsItHasRoom()
        {
            Wall(165);
            Pc reed = Shooter();
            int coats = Coats(163.5f, 20, MobAct.Goes);
            Fight(0.5);
            Shoot(reed, coats);
            Assert.AreEqual((8, MobAct.Goes), (Mobs[coats].Health, Mobs[coats].Act));
            Assert.AreEqual(coats, pushes.Single().Mob);
            Assert.AreEqual(165 - 0.35f, pushes.Single().Push.ToX, 0.03f);
        }

        // 5 off: the side of the drift is near enough, and the rider in its middle is not.
        [TestCase(MobAct.Goes, HitRefusal.None)]
        [TestCase(MobAct.Rests, HitRefusal.TooFar)]
        public void TheHeapCannotBeHitWhileItLiesThere(MobAct act, HitRefusal expected)
        {
            Pc reed = Joined(1, character: Armed());
            int coats = Coats(165.5f, 80, act);
            Fight(1);
            var answers = AnswersOf(reed);
            Hit(reed, Swing(reed), HitTarget.Mob(coats));
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { expected }, Whys(answers));
        }

        [TestCase(80, 26)]
        [TestCase(10, 13)]
        public void TheGeneralHitsLessHardThanTheLance(int health, int damage)
        {
            Pc reed = Joined(1);
            int coats = Coats(162.5f, health, MobAct.Goes);
            Play(1);
            HurtBy by = Strike(reed, coats);
            reed.Guest.BeHit(by, now, reed.Body);
            Play(0.3);
            Assert.AreEqual(100 - damage, Life(1).Health);
        }

        // ---- Still Coming

        // To the right of everybody, and looks at them.
        private int StillComing(float x = 168.5f) => Mobs.Add(new MobState(MobKind.StillComing, x, Ground + 0.95f, false));

        private int ThrowsABall(int mob, BallSize size, Body at)
        {
            (float x, float y) = RollingBalls.Aim(size, at);
            return host.ThrowBall(mob, size, x, y);
        }

        private void AssertTheSameBalls(int expected)
        {
            Assert.AreEqual(expected, host.Balls.Count());
            foreach (Pc pc in pcs)
                CollectionAssert.AreEqual(host.Balls, pc.Guest.Balls.OrderBy(one => one.Key).Select(one => one.Value), $"player {pc.Player}");
        }

        [TestCase(BallSize.Small, 13)]
        [TestCase(BallSize.Middle, 26)]
        [TestCase(BallSize.Large, 52)]
        public void AThrownBallHurtsEachOnce(BallSize size, int damage)
        {
            Pc reed = Joined(1), wick = JoinedHere(2, 162.5f, With());
            int ball = ThrowsABall(StillComing(), size, reed.Body);
            Play(0.3);
            AssertTheSameBalls(1);
            Assert.AreEqual((167.5f, Ground + 0.95f), (reed.Guest.Balls[ball].FromX, reed.Guest.Balls[ball].FromY));
            foreach (Pc pc in new[] { reed, wick })
                pc.Guest.BeHit(HurtBy.Ball(ball), now, pc.Body);
            Play(1.5);
            Assert.AreEqual((100 - damage, 100 - damage), (Life(1).Health, Life(2).Health));
            reed.Guest.BeHit(HurtBy.Ball(ball), now, reed.Body);
            reed.Guest.BeHit(HurtBy.Ball(ball + 1), now, reed.Body);
            Play(0.3);
            Assert.AreEqual(100 - damage, Life(1).Health);
        }

        // Its flight is over in the moment in which it begins.
        [Test]
        public void ABallHurtsWhoeverStandsRightInFrontOfIt()
        {
            Pc reed = Joined(1);
            int mob = StillComing(reed.Body.X + 1);
            (float x, float y) = RollingBalls.Front(Mobs[mob].Room, false);
            int ball = host.ThrowBall(mob, BallSize.Middle, x, y);
            Assert.AreEqual(now, host.Balls.Single().Falls, 0.001);
            Play(0.1);
            reed.Guest.BeHit(HurtBy.Ball(ball), now, reed.Body);
            Play(0.3);
            Assert.AreEqual(74, Life(1).Health);
        }

        [Test]
        public void ABallHasNoPartsThatHurtOnceMore()
        {
            Pc reed = Joined(1);
            int mob = StillComing(), next = ThrowsABall(mob, BallSize.Small, reed.Body) + 1;
            // There is no such ball yet: only to have such a message.
            reed.Guest.BeHit(HurtBy.Ball(next), now, reed.Body);
            Play(0.3);
            byte[] sent = reed.ToHost.Sent.Last(message => message[0] == 32);
            Assert.AreEqual(next, ThrowsABall(mob, BallSize.Small, reed.Body));
            Play(0.3);
            int LifeAfter(byte part, int number)
            {
                byte[] forged = (byte[])sent.Clone();
                BitConverter.GetBytes(number).CopyTo(forged, 3);
                // Its last bytes: the part, and when it struck.
                forged[forged.Length - 9] = part;
                BitConverter.GetBytes(now).CopyTo(forged, forged.Length - 8);
                host.Hear(1, forged);
                Play(0.2);
                return Life(1).Health;
            }
            Assert.AreEqual(100, LifeAfter(1, 1000));
            Assert.AreEqual(87, LifeAfter(0, 1001), "the ball itself does");
        }

        [Test]
        public void ADamagedMessageAboutBallsChangesNothing()
        {
            Pc reed = Joined(1);
            int mob = StillComing();
            host.MobRolls(mob, BallSize.Middle);
            int number = ThrowsABall(mob, BallSize.Small, reed.Body);
            Play(0.3);
            byte[] size = reed.ToGuest.Sent.Last(message => message[0] == 126), ball = reed.ToGuest.Sent.Last(message => message[0] == 127);
            SnowBall there = reed.Guest.Balls[number];
            Assert.AreEqual((6, 35), (size.Length, ball.Length));
            foreach (byte[] message in new[] { size, ball })
                for (int length = 1; length <= message.Length + 1; length++)
                    if (length != message.Length)
                        reed.Guest.Hear(message.Concat(new byte[1]).Take(length).ToArray());
            // Too large; no yes or no, no ball, too large, and no numbers or time.
            byte[] none = BitConverter.GetBytes(float.NaN);
            foreach ((byte[] of, int at, byte[] wrong) in new[]
            {
                (size, 5, new byte[] { 4 }), (ball, 5, new byte[] { 2 }), (ball, 6, new byte[] { 0 }), (ball, 6, new byte[] { 4 }),
                (ball, 7, none), (ball, 11, none), (ball, 15, none), (ball, 19, none), (ball, 23, none),
                (ball, 27, BitConverter.GetBytes(double.NaN))
            })
            {
                var message = (byte[])of.Clone();
                Array.Copy(wrong, 0, message, at, wrong.Length);
                reed.Guest.Hear(message);
            }
            Assert.AreEqual(BallSize.Middle, reed.Guest.Rolled[mob]);
            Assert.AreEqual(there, reed.Guest.Balls.Single().Value);
        }

        [Test]
        public void ABallThatLiesThereHurtsNobody()
        {
            Pc reed = Joined(1);
            int ball = ThrowsABall(StillComing(), BallSize.Middle, reed.Body);
            Play(5);
            reed.Guest.BeHit(HurtBy.Ball(ball), now, reed.Body);
            Play(0.3);
            Assert.AreEqual(100, Life(1).Health);
        }

        [Test]
        public void ItLiesForAllAlsoForWhoeverComesLaterAndIsGoneForAll()
        {
            Pc reed = Joined(1);
            int mob = StillComing();
            ThrowsABall(mob, BallSize.Middle, reed.Body);
            Play(1);
            JoinedHere(2, 162.5f, With());
            Joined(3, 164.5f);
            AssertTheSameBalls(1);
            // It is beaten, and its ball lies out its time.
            host.MobTakenAway(mob);
            Play(1);
            AssertTheSameBalls(1);
            Play(6);
            AssertTheSameBalls(0);
        }

        [Test]
        public void AThirdBallTakesTheOldestOfTheSameMobAway()
        {
            Pc reed = Joined(1);
            JoinedHere(2, 162.5f, With());
            int mob = StillComing(), other = StillComing(172);
            int others = ThrowsABall(other, BallSize.Small, reed.Body);
            var its = Enumerable.Range(0, 3).Select(i => ThrowsABall(mob, BallSize.Small, reed.Body)).ToArray();
            Play(0.3);
            AssertTheSameBalls(3);
            CollectionAssert.AreEquivalent(new[] { others, its[1], its[2] }, reed.Guest.Balls.Keys);
        }

        [Test]
        public void WhatIsDugAndBuiltChangesItForAll()
        {
            Pc reed = Joined(1);
            JoinedHere(2, 158.5f, With());
            int ball = ThrowsABall(StillComing(), BallSize.Small, reed.Body);
            Play(0.2);
            for (int y = Ground; y < Ground + 3; y++)
                truth[new Spot(163, y)] = new Block(BlockKind.Stone);
            Play(0.3);
            AssertTheSameBalls(1);
            Assert.AreEqual(164.3f, reed.Guest.Balls[ball].ToX, 0.01f, "It ends at the new wall.");
            Play(1);
            truth[new Spot(164, Ground - 1)] = default;
            Play(0.3);
            AssertTheSameBalls(0);
        }

        [Test]
        public void EverybodyNearSeesHowLargeItsBallsAre()
        {
            Pc reed = Joined(1), wick = JoinedHere(2, 162.5f, With());
            int mob = StillComing();
            Play(0.3);
            Assert.IsFalse(reed.Guest.Rolled.ContainsKey(mob));
            foreach (BallSize size in new[] { BallSize.Small, BallSize.Large, BallSize.None, BallSize.Middle })
            {
                host.MobRolls(mob, size);
                Play(0.3);
                Assert.AreEqual((size, size), (reed.Guest.Rolled[mob], wick.Guest.Rolled[mob]));
            }
            int sent = reed.ToGuest.Sent.Count(message => message[0] == 126);
            host.MobRolls(mob, BallSize.Middle);
            Play(0.3);
            Assert.AreEqual(sent, reed.ToGuest.Sent.Count(message => message[0] == 126), "Nothing new.");
            Pc late = Joined(3, 164.5f);
            Assert.AreEqual(BallSize.Middle, late.Guest.Rolled[mob]);

            host.MobTakenAway(mob);
            Play(0.3);
            foreach (Pc pc in pcs)
                Assert.IsEmpty(pc.Guest.Rolled);
            Assert.Throws<ArgumentException>(() => host.MobRolls(mob, BallSize.Small));
        }

        [Test]
        public void ItCannotThrowWhatItHasNot() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => host.ThrowBall(StillComing(), BallSize.None, 160, Ground));

        [TestCase(false, 20)]
        [TestCase(true, 10)]
        public void ABlowOnItsHollowFrontCountsDouble(bool facesAway, int damage)
        {
            Pc reed = Joined(1, character: Armed());
            int mob = StillComing(162.5f);
            Mobs.Set(mob, Mobs[mob].At(162.5f, Mobs[mob].Y, facesAway).Doing(MobAct.Rests, now));
            Fight(0.5);
            Hit(reed, Swing(reed), HitTarget.Mob(mob));
            Fight(0.5);
            Assert.AreEqual(80 - damage, Mobs[mob].Health);
        }

        // ---- Nine Breaths

        // On top, with its middle in the middle of six Spots.
        private int NineBreathsAt(float x, float y, MobAct act, int health = 80)
        {
            int id = Mobs.Add(new MobState(MobKind.NineBreaths, x, y, false).With(health));
            Mobs.Set(id, Mobs[id].Doing(act, now));
            return id;
        }

        // Low enough that whoever swings is over it.
        [TestCase(0.5f, MobAct.Rests, 10)]
        [TestCase(-0.3f, MobAct.Rests, 20)]
        [TestCase(-0.3f, MobAct.Strikes, 10)]
        public void ABlowFromOverNineBreathsCountsDouble(float up, MobAct act, int damage)
        {
            Pc reed = Joined(1, character: Armed());
            int mob = NineBreathsAt(163, Ground + up, act);
            Fight(0.5);
            Hit(reed, Swing(reed), HitTarget.Mob(mob));
            Fight(0.5);
            Assert.AreEqual(80 - damage, Mobs[mob].Health);
        }

        // A tap sends it by hand from the middle of its player. Those that find their target by themselves never count double.
        [TestCase(0.5f, false, 11)]
        [TestCase(-0.15f, false, 22)]
        [TestCase(0.5f, true, 20)]
        public void AMothOfThePorchLightIsAShotOnlyIfItWasSentByHand(float up, bool rush, int damage)
        {
            Pc reed = Keeper();
            int mob = NineBreathsAt(165, Ground + up, MobAct.Rests, health: 60_000);
            Fight(0.5);
            if (rush)
            {
                // The lamp hangs over it.
                reed.Body = new Body(reed.Body.X, Ground + 2.4f, 0.8f, 0.8f);
                host.See(reed.Player, reed.Body);
                HangsAndClicks(reed, 4);
                Fight(2);
            }
            else
            {
                HitsWithAMoth(reed, HitTarget.Mob(mob));
                Fight(0.5);
            }
            Assert.AreEqual(60_000 - damage, Mobs[mob].Health);
        }

        [Test]
        public void ABellFallsOnItFromAbove()
        {
            Pc reed = Ringer();
            CallBells(reed);
            int mob = NineBreathsAt(163, Ground + 0.5f, MobAct.Rests, health: 60_000);
            var struck = new List<int>();
            host.MobStruck += (which, player, damage) => struck.Add(damage);
            Fight(4);
            Assert.IsNotEmpty(struck);
            CollectionAssert.AreEqual(Enumerable.Repeat(2 * SleepyBells.Damage, struck.Count), struck);
        }

        // Four wide from 162 on, three high.
        private Burst BurstHere() => Burst.Of(truth, Mob.Of(MobKind.NineBreaths), new Spot(161, Ground - 1));

        [Test]
        public void ItsBurstThrowsDownWhatSomebodyPutThereAndLeavesTheWorldsLamps()
        {
            Pc reed = Joined(1), wick = JoinedHere(2, 158.5f, With());
            WorldObject put = new WorldObject(new Thing(ItemKind.Lamp), new Spot(162, Ground)), beside = new WorldObject(new Thing(ItemKind.Lamp), new Spot(161, Ground)),
                its = new WorldObject(ObjectKind.Lamp, new Spot(165, Ground)), mushroom = new WorldObject(ObjectKind.Lampcap, new Spot(164, Ground));
            foreach (WorldObject it in new[] { put, beside, its, mushroom })
                objects.Put(it);
            host.ObjectsChanged(Chunk.Of(put.Spot));
            Play(0.3);
            CollectionAssert.AreEquivalent(new[] { (162.5f, false), (161.5f, false), (165.5f, true) }, host.WarmLamps.Select(lamp => (lamp.X, lamp.OfTheWorld.HasValue)));
            Assert.AreEqual(Ground + 0.5f, host.WarmLamps.First().Y);

            CollectionAssert.AreEqual(new[] { its.Spot }, host.BurstsAtLamps(BurstHere()));
            Play(0.3);
            Assert.AreEqual((ItemKind.Lamp, put.Spot), (loose[loose.Ids.Single()].Kind, loose.At(loose.Ids.Single())));
            foreach (Pc pc in new[] { reed, wick })
            {
                AssertTheSame(pc);
                CollectionAssert.AreEqual(new[] { false, true, true, true }, new[] { put, beside, its, mushroom }.Select(it => pc.Guest.Objects[it.Spot] != null));
            }
        }

        [TestCase(true)]
        [TestCase(false)]
        public void APlantedAndAHungLampGoBackToTheirPlayer(bool isInTheBurst)
        {
            float x = isInTheBurst ? 163.5f : 167.5f;
            Pc reed = Keeper(x: x), friend = Joined(2, 158.5f, Armed(ItemKind.StreetLamp));
            Assert.IsTrue(host.Weapons.Lamps.Stand(truth, 2, new Spot((int)x + 1, Ground), objects));
            HoldsLamp(reed);
            Fight(0.5);
            CollectionAssert.AreEquivalent(new[] { (x + 1, Ground + StreetLamp.Spots / 2f), (x, Ground + 0.4f) }, host.WarmLamps.Select(lamp => (lamp.X, lamp.Y)));

            Assert.IsEmpty(host.BurstsAtLamps(BurstHere()));
            Fight(0.3);
            int left = isInTheBurst ? 0 : 1;
            Assert.AreEqual((left, left), (host.Weapons.Lamps.All.Count, host.Weapons.HungLamps.All.Count));
            foreach (Pc pc in new[] { reed, friend })
                Assert.AreEqual((left, left), (pc.Guest.Objects.Lamps.All.Count, pc.Guest.HungLamps.Count));
            Assert.IsEmpty(loose.Ids);
        }

        // ---- The Summer Beetle

        private int BeetleAt(float x) => Mobs.Add(new MobState(MobKind.SummerBeetle, x, Ground + 0.4f, true));

        [Test]
        public void ItsCaseGivesAGemToEverybodyWhoStandsWithinTen()
        {
            Pc reed = Joined(1), far = Joined(2, 181.5f), wick = JoinedHere(3, 162.5f, With()), fallen = Joined(4, 163.5f);
            int beetle = BeetleAt(170);
            Play(1);
            host.Hurt(4, 1000, HurtFrom.Boss);
            var gone = new List<(int, MobEnd)>();
            reed.Guest.MobGone += (mob, last, how) => gone.Add((mob, how));
            host.CaseOpens(beetle);
            Play(1);

            Assert.IsFalse(Mobs.Has(beetle));
            CollectionAssert.AreEqual(new[] { (beetle, MobEnd.Beaten) }, gone);
            CollectionAssert.AreEqual(new[] { 1, 0, 1, 0 }, new[] { reed, far, wick, fallen }.Select(pc => pc.Character.Bag.CountOf(ItemKind.SummerGem)));
            foreach (Pc pc in pcs)
            {
                Assert.AreEqual(0, pc.Character.Coins);
                AssertTheSameCharacter(pc);
            }
            Assert.IsEmpty(loose.Ids);
        }

        [Test]
        public void ClearIceMeltsForEverybodyAndWhatStoodOnItFalls()
        {
            Spot ice = new Spot(162, Ground - 1), stone = new Spot(163, Ground - 1), on = new Spot(162, Ground);
            truth[ice] = new Block(BlockKind.ClearIce, wall: WallKind.Stone);
            objects.Put(new WorldObject(new Thing(ItemKind.Chair), on));
            Pc reed = Joined(1), wick = JoinedHere(2, 158.5f, With());
            host.Melt(new[] { ice, stone });
            Play(0.5);

            Assert.AreEqual((new Block(BlockKind.None, wall: WallKind.Stone), true), (truth[ice], truth[stone].Kind != BlockKind.None));
            foreach (Pc pc in new[] { reed, wick })
            {
                Assert.AreEqual(truth[ice], pc.Guest.World[ice]);
                Assert.IsNull(pc.Guest.Objects[on]);
                Assert.AreEqual(new Stack(ItemKind.Chair, 1), pc.Guest.Loose.Values.Single().Stack);
                AssertTheSame(pc);
            }
        }

        [Test]
        public void AnyHitPutsItsSummerOutAndLeavesThreeGlass()
        {
            Pc reed = Joined(1, character: Armed()), wick = JoinedHere(2, 158.5f, With());
            int beetle = BeetleAt(162.5f);
            Fight(1);
            var answers = AnswersOf(reed);
            Hit(reed, Swing(reed), HitTarget.Mob(beetle));
            Fight(0.5);

            Assert.IsFalse(Mobs.Has(beetle));
            Assert.AreEqual((HitRefusal.None, 20), (answers.Single().Answer.Refusal, answers.Single().Answer.Damage), "all that it has");
            foreach (Pc pc in new[] { reed, wick })
            {
                LooseThing glass = pc.Guest.Loose.Values.Single();
                Assert.AreEqual((new Stack(ItemKind.Glass, 3), new Spot(162, Ground)), (glass.Stack, glass.Spot));
                Assert.AreEqual((0, 0), (pc.Character.Coins, pc.Character.Bag.CountOf(ItemKind.SummerGem)));
            }
        }

        [Test]
        public void WhatFightsByItselfLeavesItAlone([Values(ItemKind.WalkingKettle, ItemKind.GrumpyBox, ItemKind.PorchLight)] ItemKind weapon, [Values] bool isABeetle)
        {
            Pc reed = weapon == ItemKind.PorchLight ? Keeper() : Joined(1, character: Armed(weapon));
            int mob = isABeetle ? BeetleAt(163.7f) : Dummy(163.7f);
            Fight(0.5);
            if (weapon == ItemKind.WalkingKettle)
                CallKettle(reed);
            else if (weapon == ItemKind.GrumpyBox)
                PutBox(reed, new Spot(162, Ground));
            else
                HangsAndClicks(reed, 2);
            Fight(6);
            Assert.IsTrue(Mobs.Has(mob));
            Assert.AreEqual(isABeetle, Mobs[mob].Health == (isABeetle ? 20 : 60_000), "the others are hurt");
            Assert.IsEmpty(loose.Ids);
        }

        [Test]
        public void NoThreadTakesIt()
        {
            Pc reed = Joined(1);
            int beetle = BeetleAt(162.5f);
            Play(0.5);
            HoldsNot(reed, ThreadEnd.OnMob(beetle), Refusal.HoldsNoThread);
        }

        // ---- The Frost Gulp

        private int FrostGulp(float x = 168) => Mobs.Add(new MobState(MobKind.FrostGulp, x, Ground + 0.5f, false));

        // From here so long to the right. Its front, and so the ice, begins 0.6 further.
        private Slide Slides(float x, double seconds = 1, int feet = Ground)
        {
            var slide = new Slide(new Body(x, feet + 0.5f, 1.2f, 1), right: true);
            slide.Passes(truth, seconds);
            return slide;
        }

        private void AssertTheSameIce(params float[] lefts)
        {
            CollectionAssert.AreEqual(lefts, host.Ice.Select(strip => (float)Math.Round(strip.Left, 2)));
            foreach (Pc pc in pcs)
                CollectionAssert.AreEquivalent(host.Ice, pc.Guest.Ice, $"player {pc.Player}");
        }

        private bool IsOnIce(Pc pc, float x, int feet = Ground)
        {
            var there = new Body(x, feet + 0.4f, 0.8f, 0.8f);
            bool slips = Slippery.IsUnder(truth, host.Ice, there);
            Assert.AreEqual(slips, Slippery.IsUnder(pc.Guest.World, pc.Guest.Ice, there));
            Assert.IsFalse(Slippery.IsUnder(truth, host.Ice, there, hasThumbSkates: true));
            return slips;
        }

        [Test]
        public void AMobSlidesOnAGulpsStripOnBothPcs()
        {
            Pc reed = Joined(1);
            host.LeavesIce(FrostGulp(), Slides(161.4f));
            Play(0.3);
            var body = new Body(162.5f, Ground + 0.5f, 1, 1);
            Assert.AreEqual(163.5f, Ice.MobStopsAt(truth, body, true, host.Ice));
            Assert.AreEqual(163.5f, Ice.MobStopsAt(reed.Guest.World, body, true, reed.Guest.Ice));
        }

        [Test]
        public void ItsIceIsThereForAllAndForWhoeverComesLaterAndLastsTwentySeconds()
        {
            Pc reed = Joined(1);
            JoinedHere(2, 158.5f, With());
            int gulp = FrostGulp();
            host.LeavesIce(gulp, Slides(161.4f));
            double laid = now;
            Play(0.3);
            AssertTheSameIce(162);
            CollectionAssert.AreEqual(new[] { false, true, true, true, true, false }, Enumerable.Range(161, 6).Select(x => IsOnIce(reed, x + 0.5f)));
            Assert.AreEqual((false, true), (IsOnIce(reed, 161.9f), IsOnIce(reed, 162.1f)));
            Joined(3, 163.5f);
            AssertTheSameIce(162);
            // Beaten, it leaves it there. A lamp beside it changes nothing.
            host.MobTakenAway(gulp);
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(167, Ground)));
            Play(laid + 19.8 - now);
            AssertTheSameIce(162);
            Play(0.6);
            AssertTheSameIce();
        }

        [TestCase(162.4f, true)]
        [TestCase(160.4f, false)]
        public void WhereItDidNotSlideThereIsNoIce(float x, bool isStopped)
        {
            Joined(1);
            truth[new Spot(163, Ground)] = new Block(BlockKind.Stone);
            host.LeavesIce(FrostGulp(), Slides(x));
            Play(0.3);
            if (isStopped)
                AssertTheSameIce();
            else
            {
                AssertTheSameIce(161);
                Assert.AreEqual(163, host.Ice.Single().Right, 0.01f);
            }
        }

        [Test]
        public void ItBeginsWhereItSlidAndNotWhereABlockDoes()
        {
            Pc reed = Joined(1);
            host.LeavesIce(FrostGulp(), Slides(161));
            Play(0.3);
            CollectionAssert.AreEqual(new[] { false, true, true, false }, new[] { 161.4f, 161.8f, 165.4f, 165.8f }.Select(x => IsOnIce(reed, x)));
        }

        [Test]
        public void StoppedInTheMiddleItLeavesWhatItSlid()
        {
            Joined(1);
            host.LeavesIce(FrostGulp(), Slides(161.4f, 0.5));
            Play(0.3);
            AssertTheSameIce(162);
            Assert.AreEqual(165, host.Ice.Single().Right, 0.01f);
        }

        // Its front is in the middle of a column whose ground is sound: only that it did not get away says that there is none.
        [Test]
        public void StoppedAsItComesDownItLeavesNone()
        {
            Pc reed = Joined(1);
            host.LeavesIce(FrostGulp(), Slides(161.9f, 0));
            Play(0.3);
            Assert.AreEqual((0, 0), (host.Ice.Count(), reed.Guest.Ice.Count));
        }

        [Test]
        public void AFourthStripReplacesTheFirstOfTheSameGulp()
        {
            Joined(1);
            JoinedHere(2, 162.5f, With());
            int gulp = FrostGulp(), other = FrostGulp(172);
            host.LeavesIce(other, Slides(150.4f));
            for (int i = 0; i < 3; i++)
                host.LeavesIce(gulp, Slides(155.4f + i));
            Play(0.3);
            AssertTheSameIce(151, 156, 157, 158);
            host.LeavesIce(gulp, Slides(158.4f));
            Play(0.3);
            AssertTheSameIce(151, 157, 158, 159);
        }

        // On a Platform, and on the ground: what is dug out or built on has lost its ice for good.
        [TestCase(true, true)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(false, false)]
        public void OnlyTheSpotThatIsDugOutOrBuiltOnLosesIt(bool onPlatform, bool isDug)
        {
            int feet = onPlatform ? Ground + 4 : Ground;
            if (onPlatform)
                for (int x = 158; x < 172; x++)
                    truth[new Spot(x, feet - 1)] = new Block(BlockKind.Timber, BlockShape.Platform);
            Pc reed = Joined(1);
            host.LeavesIce(FrostGulp(), Slides(161.4f, feet: feet));
            Play(0.3);
            bool[] Ices() => Enumerable.Range(162, 4).Select(x => IsOnIce(reed, x + 0.5f, feet)).ToArray();
            CollectionAssert.AreEqual(new[] { true, true, true, true }, Ices());
            Assert.IsFalse(onPlatform && IsOnIce(reed, 162.5f), "The ground under it has none.");

            var spot = new Spot(163, isDug ? feet - 1 : feet);
            Block before = truth[spot];
            truth[spot] = isDug ? default : new Block(BlockKind.Timber);
            Play(0.3);
            AssertTheSameIce(162);
            truth[spot] = before;
            Play(0.3);
            AssertTheSameIce(162);
            CollectionAssert.AreEqual(new[] { true, false, true, true }, Ices());

            // The Spot that has lost its ice is free, and holds no strip there.
            foreach (int x in new[] { 162, 164, 165 })
                truth[new Spot(x, feet)] = new Block(BlockKind.Timber);
            Play(0.3);
            AssertTheSameIce();
        }

        [Test]
        public void ItsLeapAndItsSlideAreOneHit()
        {
            Pc reed = Joined(1);
            int gulp = FrostGulp(163);
            void Hits(MobAct act, int left)
            {
                Mobs.Set(gulp, Mobs[gulp].Doing(act, now, 160, Ground));
                Play(0.3);
                foreach (double later in new[] { 0.2, 0.7 })
                {
                    reed.Guest.BeHit(HurtBy.Mob(gulp, reed.Guest.Mobs[gulp]), now, reed.Body);
                    Play(later);
                }
                Assert.AreEqual(left, Life(1).Health, act.ToString());
            }
            Hits(MobAct.Warns, 100);
            Hits(MobAct.Slides, 74);
            Play(2);
            Hits(MobAct.Slides, 48);
        }

        [Test]
        public void ADamagedMessageAboutIceChangesNothing()
        {
            Pc reed = Joined(1);
            host.LeavesIce(FrostGulp(), Slides(161.4f));
            Play(0.3);
            byte[] sent = reed.ToGuest.Sent.Last(message => message[0] == 128);
            IceStrip there = reed.Guest.Ice.Single();
            Assert.AreEqual(37, sent.Length);
            for (int length = 1; length <= sent.Length + 1; length++)
                if (length != sent.Length)
                    reed.Guest.Hear(sent.Concat(new byte[1]).Take(length).ToArray());
            // No yes or no, no numbers, the wrong way round, too long, and no time.
            foreach ((int at, byte[] wrong) in new[]
            {
                (5, new byte[] { 2 }), (8, BitConverter.GetBytes(float.NaN)), (12, BitConverter.GetBytes(float.NaN)),
                (12, BitConverter.GetBytes(161f)), (12, BitConverter.GetBytes(166.1f)),
                (16, BitConverter.GetBytes(double.NaN)), (29, BitConverter.GetBytes(double.NaN)),
                (29, BitConverter.GetBytes(0d)), (29, BitConverter.GetBytes(-1d))
            })
            {
                var message = (byte[])sent.Clone();
                Array.Copy(wrong, 0, message, at, wrong.Length);
                reed.Guest.Hear(message);
                Assert.AreEqual(there, reed.Guest.Ice.Single(), $"damage at byte {at}");
            }
            Assert.AreEqual(there, reed.Guest.Ice.Single());
        }

        // ---- The Umbrella Bat

        private int UmbrellaBat(MobAct act)
        {
            int bat = Mobs.Add(new MobState(MobKind.UmbrellaBat, 163.5f, Ground + 0.6f, true));
            Mobs.Set(bat, Mobs[bat].Doing(act, now));
            return bat;
        }

        [Test]
        public void ItIsAHookForAllWhileItSticksAndNoTapPullsIt()
        {
            Pc reed = Joined(1), wick = JoinedHere(2, 162.5f, With());
            int bat = UmbrellaBat(MobAct.Rests);
            Play(0.3);
            int pulled = 0;
            host.Pulled += (end, by) => pulled++;
            reed.Guest.Pull(ThreadEnd.OnMob(bat), reed.Body);
            Play(0.3);
            Assert.AreEqual((Refusal.HoldsNoThread, 0), (LastAnswer(reed), pulled));
            foreach (Pc pc in new[] { reed, wick })
                Holds(pc, ThreadEnd.OnMob(bat));
            Play(3);
            Assert.AreEqual(ThreadEnd.OnMob(bat), host.ThreadOf(1));

            Mobs.Set(bat, Mobs[bat].Doing(MobAct.Flies, now));
            Play(0.3);
            foreach (Pc pc in new[] { reed, wick })
            {
                Assert.IsTrue(host.ThreadOf(pc.Player).IsNothing);
                AssertTheSameThreads(pc);
                AssertTheSameMobs(pc);
            }
        }

        [TestCase(MobAct.Goes)]
        [TestCase(MobAct.Warns)]
        [TestCase(MobAct.Strikes)]
        [TestCase(MobAct.Drops)]
        [TestCase(MobAct.Flies)]
        public void ElseNoThreadTakesIt(MobAct act)
        {
            Pc reed = Joined(1);
            int bat = UmbrellaBat(act);
            Play(0.3);
            HoldsNot(reed, ThreadEnd.OnMob(bat), Refusal.HoldsNoThread);
        }

        [Test]
        public void StayThereLeavesAFriendOnItsHookUntilItIsBeaten()
        {
            Wall(164);
            Pc wick = Shooter(), reed = Joined(2, 160.5f);
            int bat = UmbrellaBat(MobAct.Rests);
            Play(0.3);
            Holds(reed, ThreadEnd.OnMob(bat));
            MobState before = Mobs[bat];
            Shoot(wick, bat);
            Play(0.7);
            Assert.AreEqual((8, MobAct.Rests, before.Since, before.X), (Mobs[bat].Health, Mobs[bat].Act, Mobs[bat].Since, Mobs[bat].X));
            Assert.AreEqual((0, 0), (pushes.Count, hung.Count));
            Assert.AreEqual(ThreadEnd.OnMob(bat), host.ThreadOf(2));
            Shoot(wick, bat);
            Play(0.3);
            Assert.IsFalse(Mobs.Has(bat));
            Assert.IsTrue(host.ThreadOf(2).IsNothing);
        }

        // At a wall, and with no wall to hold it.
        [Test]
        public void StayThereNeitherPushesNorPinsItWhateverItDoes([Values(true, false)] bool atAWall,
            [Values(MobAct.Goes, MobAct.Drops, MobAct.Rests, MobAct.Flies)] MobAct act)
        {
            if (atAWall)
                Wall(164);
            Pc wick = Shooter();
            int bat = UmbrellaBat(act);
            Play(0.3);
            Shoot(wick, bat);
            Play(0.7);
            Assert.AreEqual((8, act), (Mobs[bat].Health, Mobs[bat].Act));
            Assert.AreEqual((0, 0), (pushes.Count, hung.Count));
        }

        [TestCase(MobAct.Goes, false)]
        [TestCase(MobAct.Warns, false)]
        [TestCase(MobAct.Strikes, false)]
        [TestCase(MobAct.Drops, false)]
        [TestCase(MobAct.Rests, false)]
        [TestCase(MobAct.Flies, true)]
        public void AStickyHeadHoldsItOnlyInItsFlight(MobAct act, bool holds)
        {
            Pc wick = Sticky();
            int bat = UmbrellaBat(act);
            // A real one has 20, and is beaten.
            Mobs.Set(bat, Mobs[bat].With(500));
            Play(0.3);
            double from = now;
            StickTo(wick, HitTarget.Mob(bat));
            Assert.AreEqual((500 - 36, holds, holds), (Mobs[bat].Health, Mobs[bat].IsStuck(from + 2.99), Mobs[bat].IsStuck(from + 0.01)));
            Assert.IsFalse(Mobs[bat].IsStuck(from + 3.01));
        }

        [TestCase(MobAct.Strikes, 74)]
        [TestCase(MobAct.Drops, 100)]
        [TestCase(MobAct.Flies, 100)]
        public void OnlyTheFallThatItWarnedOfHurts(MobAct act, int left)
        {
            Pc reed = Joined(1);
            int bat = UmbrellaBat(act);
            Play(0.3);
            for (int i = 0; i < 2; i++)
            {
                reed.Guest.BeHit(HurtBy.Mob(bat, reed.Guest.Mobs[bat]), now, reed.Body);
                Play(0.5);
            }
            Assert.AreEqual(left, Life(1).Health);
        }
    }
}
