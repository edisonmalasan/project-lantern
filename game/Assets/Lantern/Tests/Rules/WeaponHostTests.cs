using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The Host's answer to a use and to a hit: docs/sandbox/first-weapons.md, section 2, "Who decides what".</summary>
    public sealed class WeaponHostTests
    {
        private const int Anna = 1, Ben = 2, Dummy = 7, Other = 8;
        private const ItemKind Hand = ItemKind.StrayHand, Bow = ItemKind.Springbow, Candle = ItemKind.PocketCandle;

        private WeaponHost host;
        private Bag bag;
        private int uses;
        private double now;

        [SetUp]
        public void AnnaWithAllThree()
        {
            host = new WeaponHost();
            bag = new Bag();
            bag.Put(1, new Stack(Hand, 1));
            bag.Put(2, new Stack(Bow, 1));
            bag.Put(3, new Stack(Candle, 1));
            uses = 0;
            now = 100;
        }

        private static Body At(float x, float y = 10f) => new Body(x, y, 0.8f, 1.8f);

        // A thing whose near side is this far to the right of x = 0 and level with it.
        private static Body Target(float near, float y = 10f) => new Body(near + 0.5f, y, 1f, 1f);

        private HitRefusal Use(ItemKind weapon, int strength = 1, ItemKind held = ItemKind.None, float x = 0f, float dirX = 1f,
            float dirY = 0f, Bag carried = null) =>
            host.Use(new Blow(Anna, ++uses, held == ItemKind.None ? weapon : held, weapon, x, 10f, dirX, dirY, now, strength),
                carried ?? bag, At(0), now, out _);

        private int Strength(ItemKind weapon, int strength)
        {
            host.Use(new Blow(Anna, ++uses, weapon, weapon, 0, 10, 1, 0, now, strength), bag, At(0), now, out Blow accepted);
            return accepted.Strength;
        }

        private HitAnswer Hit(float near, int enemy = Dummy, float y = 10f) => host.Hit(Anna, uses, enemy, Target(near, y), now);

        private static void Is(HitRefusal expected, HitAnswer answer)
        {
            Assert.AreEqual(expected, answer.Refusal);
            if (expected != HitRefusal.None)
                Assert.AreEqual((0, 0), (answer.Damage, answer.Light));
        }

        // The first flame, then the second after the hold.
        private void SecondFlame()
        {
            Use(Candle);
            now += 0.5;
            Use(Candle, 2);
        }

        private static World Wall(int x)
        {
            var world = new World(40, 40);
            world[new Spot(x, 10)] = new Block(BlockKind.Stone);
            return world;
        }

        private HitRefusal Stick(World world, int x, int use = 0) =>
            host.Stick(Anna, use == 0 ? uses : use, world, new Spot(x, 10), CellSide.Left, now);

        [Test]
        public void TheSecondFlameSticksOnce()
        {
            SecondFlame();
            now += 0.3;

            Assert.AreEqual(HitRefusal.None, Stick(Wall(3), 3));
            Assert.AreEqual(Anna, host.Flames.All.Single().Player);
            Assert.AreEqual(HitRefusal.AlreadyHit, Stick(Wall(4), 4));
            Is(HitRefusal.AlreadyHit, Hit(1f));
        }

        [Test]
        public void AFlameThatHitSticksNowhere()
        {
            SecondFlame();
            now += 0.3;
            Is(HitRefusal.None, Hit(3f));

            Assert.AreEqual(HitRefusal.AlreadyHit, Stick(Wall(3), 3));
            CollectionAssert.IsEmpty(host.Flames.All);
        }

        [Test]
        public void OnlyTheSecondFlameOfACandleSticks()
        {
            Use(Candle);
            Assert.AreEqual(HitRefusal.UnknownUse, Stick(Wall(3), 3));
            now += 1;
            Use(Bow, 2);
            Assert.AreEqual(HitRefusal.UnknownUse, Stick(Wall(3), 3));
            Assert.AreEqual(HitRefusal.UnknownUse, Stick(Wall(3), 3, use: 99));
            CollectionAssert.IsEmpty(host.Flames.All);
        }

        [Test]
        public void AFlameSticksOnlyWhereItCanHaveFlownAndWhereThereIsABlock()
        {
            SecondFlame();
            now += 1;

            // It flies 7 Blocks to the right; 2.5 more are allowed.
            Assert.AreEqual(HitRefusal.TooFar, Stick(Wall(11), 11));
            Assert.AreEqual(HitRefusal.NothingThere, Stick(Wall(3), 4));
            Assert.AreEqual(HitRefusal.None, Stick(Wall(9), 9));
        }

        [Test]
        public void ARefusedUseSticksNothing()
        {
            Use(Candle);
            now += 0.5;
            Use(Candle, 2, x: 30f);

            Assert.AreEqual(HitRefusal.TooFar, Stick(Wall(31), 31));
            CollectionAssert.IsEmpty(host.Flames.All);
        }

        [Test]
        public void OneUseHitsManyOnceEachAndGivesOneLight()
        {
            Assert.AreEqual(HitRefusal.None, Use(Hand));

            HitAnswer first = Hit(1f), second = Hit(1f, Other), again = Hit(1f);

            Assert.AreEqual((HitRefusal.None, 10, 1), (first.Refusal, first.Damage, first.Light));
            Assert.AreEqual((HitRefusal.None, 10, 0), (second.Refusal, second.Damage, second.Light));
            // A boss and its Boss Part are one enemy to the caller, so the part is refused like this too.
            Is(HitRefusal.AlreadyHit, again);
        }

        [Test]
        public void AUseThatNobodyKnowsHitsNothing()
        {
            Is(HitRefusal.UnknownUse, host.Hit(Anna, 1, Dummy, Target(1), now));
            Use(Hand);
            Is(HitRefusal.UnknownUse, host.Hit(Anna, uses + 1, Dummy, Target(1), now));
            Is(HitRefusal.UnknownUse, host.Hit(Ben, uses, Dummy, Target(1), now));

            now += 5.1;
            Is(HitRefusal.UnknownUse, Hit(1f));
        }

        [Test]
        public void AUseNumberCountsOnce()
        {
            Use(Hand);
            uses--;

            Assert.AreEqual(HitRefusal.UnknownUse, Use(Hand));

            Is(HitRefusal.None, Hit(1f));
        }

        [Test]
        public void ABrokenOffUseHitsNothing()
        {
            Use(Hand);

            host.Stopped(Anna, uses);

            Is(HitRefusal.UnknownUse, Hit(1f));
        }

        [Test]
        public void AWeaponNotCarriedIsRefusedAndSoAreItsHits()
        {
            var empty = new Bag();

            Assert.AreEqual(HitRefusal.NotCarried, Use(Hand, carried: empty));

            Is(HitRefusal.NotCarried, Hit(1f));
        }

        [Test]
        public void AnotherWeaponsBlowNeedsItAsAPartOfTheOneInTheHand()
        {
            var joined = new Bag();
            joined.Put(1, new Stack(new Thing(Bow, 0, Tuning.None, 0, Hand), 1));

            Assert.AreEqual(HitRefusal.NotCarried, Use(Hand, held: Bow), "The plain Springbow has no parts.");
            Assert.AreEqual(HitRefusal.NotCarried, Use(Candle, held: Bow, carried: joined));

            // No hand behind it, twice at the same moment, the third asked for outright: both hit.
            Assert.AreEqual(HitRefusal.None, Use(Hand, 3, Bow, carried: joined));
            Is(HitRefusal.None, Hit(5f));
            Assert.AreEqual(HitRefusal.None, Use(Hand, 3, Bow, carried: joined));
            HitAnswer second = Hit(5f);
            Assert.AreEqual((HitRefusal.None, 10, 1), (second.Refusal, second.Damage, second.Light));
        }

        // What shoots, with no hand behind it: every weapon's blow can be started like this.
        [TestCase(Bow, Candle, 12)]
        [TestCase(Candle, Hand, 8)]
        [TestCase(ItemKind.PorchLight, Hand, 11)]
        [TestCase(ItemKind.StayThere, Hand, 12)]
        public void TwoShotsAtTheSameMomentFromAnotherThingBothHit(ItemKind weapon, ItemKind held, int damage)
        {
            var joined = new Bag();
            joined.Put(1, new Stack(new Thing(held, 0, Tuning.None, 0, weapon), 1));
            int strength = Weapon.Find(weapon).Strengths;
            var air = new ShotsInTheAir();

            for (int shot = 0; shot < 2; shot++)
            {
                Assert.AreEqual(HitRefusal.None,
                    host.Use(new Blow(Anna, ++uses, held, weapon, 0, 10, 1, 0, now, strength), joined, At(0), now, out Blow accepted));
                air.Add(new Shot(accepted));
                HitAnswer answer = Hit(1f);
                Assert.AreEqual((HitRefusal.None, damage, 1), (answer.Refusal, answer.Damage, answer.Light));
            }
            Assert.AreEqual(2, air.Flying.Count);
        }

        [Test]
        public void TooManyUsesInTwoSecondsAreRefused()
        {
            // 7 fit into 2 seconds, and 2 more are allowed for late messages that arrive together.
            for (int i = 0; i < 9; i++)
                Assert.AreEqual(HitRefusal.None, Use(Hand), $"Use {i + 1}");

            Assert.AreEqual(HitRefusal.TooOften, Use(Hand));
            Is(HitRefusal.TooOften, Hit(1f));

            now += 2.01;
            Assert.AreEqual(HitRefusal.None, Use(Hand));
        }

        [TestCase(Bow, 8)]
        [TestCase(Candle, 8)]
        public void EachWeaponHasItsOwnPace(ItemKind weapon, int most)
        {
            for (int i = 0; i < most; i++)
                Assert.AreEqual(HitRefusal.None, Use(weapon), $"Use {i + 1}");

            Assert.AreEqual(HitRefusal.TooOften, Use(weapon));
            Assert.AreEqual(HitRefusal.None, Use(Hand), "Another weapon counts its own.");
        }

        [Test]
        public void ASwingReachesItsLengthAnd2AndAHalfBlocks()
        {
            Use(Hand);

            Is(HitRefusal.None, Hit(4.09f));
            Is(HitRefusal.TooFar, Hit(4.11f, Other));
            Is(HitRefusal.TooFar, Hit(1f, Other, y: 16f));
            Is(HitRefusal.TooFar, host.Hit(Anna, uses, Other, new Body(float.NaN, 10, 1, 1), now));
        }

        [Test]
        public void AUseFromWhereNobodySeesThePlayerIsRefused()
        {
            Assert.AreEqual(HitRefusal.None, Use(Hand, x: 3.9f));

            Assert.AreEqual(HitRefusal.TooFar, Use(Hand, x: 4.1f));

            Is(HitRefusal.TooFar, Hit(4.5f));
        }

        [TestCase(0f, 0f)]
        [TestCase(float.NaN, 0f)]
        [TestCase(0f, float.NaN)]
        [TestCase(float.NegativeInfinity, 0f)]
        [TestCase(1f, float.PositiveInfinity)]
        public void AUseThatGoesNoWayIsRefused(float dirX, float dirY)
        {
            Assert.AreEqual(HitRefusal.UnknownUse, Use(Candle, dirX: dirX, dirY: dirY));
            Is(HitRefusal.UnknownUse, Hit(1f));
            Assert.AreEqual(HitRefusal.UnknownUse, Stick(Wall(3), 3));
        }

        // Tiny and huge ways are ways, but their squares are 0 or endless in a float.
        [TestCase(1e-25f)]
        [TestCase(float.Epsilon)]
        [TestCase(1e25f)]
        [TestCase(float.MaxValue)]
        public void AStrangeWayIsPassedOnWithLength1(float across)
        {
            Blow Passed(ItemKind weapon, int strength)
            {
                Assert.AreEqual(HitRefusal.None, host.Use(
                    new Blow(Anna, ++uses, weapon, weapon, 0, 10, across, 0, now, strength), bag, At(0), now, out Blow accepted));
                Assert.AreEqual((1f, 0f), (accepted.DirX, accepted.DirY));
                // As another PC does with it.
                Assert.DoesNotThrow(() => new Shot(accepted));
                return accepted;
            }

            Passed(Bow, 3);
            now += 0.3;
            Is(HitRefusal.None, Hit(3f));
            now += 1;
            Passed(Candle, 1);
            now += 0.5;
            Passed(Candle, 2);
            now += 0.3;
            Assert.AreEqual(HitRefusal.None, Stick(Wall(3), 3));
        }

        [Test]
        public void TheWayKeepsItsDirection()
        {
            host.Use(new Blow(Anna, ++uses, Bow, Bow, 0, 10, 3e38f, -3e38f, now), bag, At(0), now, out Blow accepted);

            Assert.AreEqual(Math.Sqrt(0.5), accepted.DirX, 1e-6);
            Assert.AreEqual(-Math.Sqrt(0.5), accepted.DirY, 1e-6);
        }

        [Test]
        public void UsesDatedBackGiveAtMostTwoStrongShotsAtOnce()
        {
            int strong = 0;
            for (int i = 0; i < 8; i++)
            {
                HitRefusal refusal = host.Use(new Blow(Anna, ++uses, Bow, Bow, 0, 10, 1, 0, now - 5 + i * 0.7, 3), bag, At(0),
                    now, out Blow accepted);
                if (refusal == HitRefusal.None && accepted.Strength == 3)
                    strong++;
            }

            Assert.AreEqual(2, strong);
        }

        [Test]
        public void AnHonestUseAndItsHitThatCome09SecondsLateCountInFull()
        {
            host.Use(new Blow(Anna, ++uses, Bow, Bow, 0, 10, 1, 0, now - 0.9, 3), bag, At(0), now, out Blow accepted);
            Assert.AreEqual((now - 0.9, 3), (accepted.Time, accepted.Strength));

            // Far along its way: a shot that had flown for less than it has could not be there.
            HitAnswer answer = Hit(20f, y: 8.5f);

            Assert.AreEqual((HitRefusal.None, 12, 1), (answer.Refusal, answer.Damage, answer.Light));
        }

        [Test]
        public void NoUseIsOlderThanASecond()
        {
            host.Use(new Blow(Anna, ++uses, Bow, Bow, 0, 10, 1, 0, now - 3), bag, At(0), now, out Blow accepted);

            Assert.AreEqual(now - 1, accepted.Time, 1e-9);
        }

        [Test]
        public void ASmallerBlowReachesLessAndNoneReachesMore()
        {
            void Sized(float size) =>
                host.Use(new Blow(Anna, ++uses, Hand, Hand, 0, 10, 1, 0, now, 1, size), bag, At(0), now, out _);

            Sized(0.5f);
            Is(HitRefusal.None, Hit(3.29f));
            Is(HitRefusal.TooFar, Hit(3.31f, Other));

            now += 1;
            Sized(5f);
            Is(HitRefusal.TooFar, Hit(4.11f));
        }

        [Test]
        public void ATimeFarAheadIsBroughtBack()
        {
            host.Use(new Blow(Anna, ++uses, Hand, Hand, 0, 10, 1, 0, now + 10), bag, At(0), now, out Blow accepted);

            Assert.AreEqual(now + 0.1, accepted.Time, 1e-9);
        }

        // Two swings on the beat, after which the third can be.
        private void TwoOnTheBeat(double gap = 0.33)
        {
            Use(Hand, 1);
            now += gap;
            Use(Hand, 2);
            now += gap;
        }

        [Test]
        public void TheThirdReachesFurtherWhereItCanBeOne()
        {
            TwoOnTheBeat();
            Assert.AreEqual(3, Strength(Hand, 3));
            Is(HitRefusal.None, Hit(5.05f));

            now += 1;
            TwoOnTheBeat(0.45);
            Assert.AreEqual(3, Strength(Hand, 3));
        }

        [Test]
        public void AThirdThatCannotBeIsAPlainSwing()
        {
            Assert.AreEqual(1, Strength(Hand, 3), "Out of nowhere.");
            Is(HitRefusal.TooFar, Hit(5.05f));

            now += 1;
            TwoOnTheBeat(0.6);
            Assert.AreEqual(1, Strength(Hand, 3), "Too slow for the beat.");

            now += 1;
            TwoOnTheBeat();
            Strength(Hand, 3);
            now += 0.33;
            Assert.AreEqual(1, Strength(Hand, 3), "Right after a third.");

            Assert.AreEqual(1, Strength(Hand, -4));
        }

        [Test]
        public void ABowIsNeverTighterThanTheTimeSinceItsLastShotAllows()
        {
            Assert.AreEqual(3, Strength(Bow, 3), "Nothing is known before the first.");

            now += 0.22 + 0.15;
            Assert.AreEqual(1, Strength(Bow, 3));
            now += 0.22 + 0.30;
            Assert.AreEqual(2, Strength(Bow, 3));
            now += 0.22 + 0.45;
            Assert.AreEqual(3, Strength(Bow, 9));
            now += 0.05;
            Assert.AreEqual(1, Strength(Bow, 3), "Even this soon it is a shot, and the weakest.");
        }

        [Test]
        public void ASecondFlameComesOnlyAfterAFirstAndItsHold()
        {
            Assert.AreEqual(1, Strength(Candle, 2), "Without a first flame.");
            now += 0.3;
            Assert.AreEqual(1, Strength(Candle, 2), "Too soon.");
            now += 0.4;
            Assert.AreEqual(2, Strength(Candle, 2));
            now += 0.4;
            Assert.AreEqual(1, Strength(Candle, 2), "Right after a second one.");
        }

        [Test]
        public void TheDamageIsTheHostsAndGoesByTheClick()
        {
            foreach ((int click, int damage) in new[] { (1, 4), (2, 8), (3, 12) })
            {
                now += 2;
                Use(Bow, click);
                Assert.AreEqual(damage, Hit(1f).Damage);
            }
            Use(Candle);
            Assert.AreEqual(8, Hit(1f).Damage);
        }

        [Test]
        public void AShotIsMeasuredFromItsLineOfFlight()
        {
            Use(Bow, 3);
            now += 0.9;

            // 20 Blocks along, where it has fallen about 1.5.
            Is(HitRefusal.None, Hit(20f, y: 8.5f));

            Use(Bow, 3);
            now += 0.9;
            Is(HitRefusal.TooFar, Hit(20f, y: 12f));
            Is(HitRefusal.TooFar, Hit(28f, y: 8f));
        }

        [Test]
        public void AShotCannotHitWhereItHasNotBeenYet()
        {
            Use(Bow, 3);
            now += 0.1;

            Is(HitRefusal.TooFar, Hit(20f, y: 8.5f));
            Is(HitRefusal.None, Hit(4f));
        }

        [Test]
        public void AShotHitsOneTarget()
        {
            Use(Candle);
            Is(HitRefusal.None, Hit(1f));

            Is(HitRefusal.AlreadyHit, Hit(1f, Other));
        }

        [Test]
        public void WhoLeftIsForgotten()
        {
            Use(Hand);

            host.Forget(Anna);

            Is(HitRefusal.UnknownUse, Hit(1f));
            uses = 0;
            Assert.AreEqual(HitRefusal.None, Use(Hand), "They may count from the start again.");
        }

        private sealed class Sent
        {
            public double At;
            public Action Arrives;
        }

        /// <summary>
        /// A Guest swings on the beat for a minute while moving at 22 a second, past things that stand still. Messages
        /// take 75 ms, one in fifty is lost and comes 45 ms later, and they stay in order. The Host draws the Guest
        /// 0.1 s behind what it last heard.
        /// </summary>
        [Test]
        public void HonestHitsAt22ASecondOverABadConnectionAreAllAccepted()
        {
            const double Way = 0.075, Smoothing = 0.1, Speed = 22;
            var random = new Random(31);
            var hand = new Hand(Weapon.StrayHand);
            var wire = new List<Sent>();
            double lastArrival = 0, ready = 0, began = now;
            int accepted = 0, hits = 0, thirds = 0, enemy = 0;
            var refused = new List<string>();

            float Where(double at) => (float)(Speed * (at - began));
            void Send(double at, Action arrives)
            {
                lastArrival = Math.Max(lastArrival, at + Way + (random.Next(50) == 0 ? 0.045 : 0));
                wire.Add(new Sent { At = lastArrival, Arrives = arrives });
            }

            for (double time = began; time < began + 60; time += 0.02)
            {
                IEnumerable<HandEvent> events = hand.Advance(time);
                // A press a little before the rest is over, so that every third swing is the third.
                if (time >= ready)
                {
                    events = events.Concat(hand.Press(time)).Concat(hand.Release(time)).ToArray();
                    ready = double.PositiveInfinity;
                }
                foreach (HandEvent one in events.ToArray())
                {
                    if (one.Kind == HandEventKind.Started)
                        ready = one.At + 0.33 - 0.05;
                    if (one.Kind != HandEventKind.Blow)
                        continue;
                    var blow = new Blow(Anna, one.Use, Hand, Hand, Where(one.At), 10, 1, 0, one.At, one.Strength);
                    thirds += one.Strength == 3 ? 1 : 0;
                    Send(one.At, () =>
                    {
                        HitRefusal refusal = host.Use(blow, bag, At(Where(now - Way - Smoothing)), now, out _);
                        if (refusal != HitRefusal.None)
                            refused.Add($"use {blow.Use}: {refusal}");
                        else
                            accepted++;
                    });

                    // It meets something at any moment of its 0.1 s, at the very end of its length.
                    double late = random.NextDouble() * 0.1;
                    float reach = Weapon.StrayHand.Of(one.Strength).Reach;
                    Body target = Target(Where(one.At + late) + reach);
                    int use = one.Use, which = ++enemy;
                    Send(one.At + late, () =>
                    {
                        HitAnswer answer = host.Hit(Anna, use, which, target, now);
                        if (answer.Refusal != HitRefusal.None)
                            refused.Add($"hit of use {use}: {answer.Refusal}");
                        else
                            hits++;
                    });
                }
                while (wire.Count > 0 && wire[0].At <= time)
                {
                    now = wire[0].At;
                    wire[0].Arrives();
                    wire.RemoveAt(0);
                }
            }

            Assert.IsEmpty(refused);
            Assert.Greater(accepted, 150);
            Assert.GreaterOrEqual(hits, accepted - 1);
            Assert.Greater(thirds, 40);
        }
    }
}
