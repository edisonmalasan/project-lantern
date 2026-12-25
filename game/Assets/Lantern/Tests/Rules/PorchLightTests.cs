using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>The Porch Light without messages (#78): docs/sandbox/weapons-by-step.md, "Porch Light, exactly".</summary>
    public sealed class PorchLightTests
    {
        private const int Anna = 1, Ben = 2, Near = 7, Far = 8;

        private readonly List<(int Enemy, Body Body)> enemies = new List<(int, Body)>();
        private readonly List<(MothTarget Target, double At)> arrived = new List<(MothTarget, double)>();
        private World world;
        private WeaponHost host;
        private Bag bag;
        private int uses;
        private double now;

        [SetUp]
        public void InAHall()
        {
            world = Hall(60, 24);
            var objects = new WorldObjects(world);
            host = new WeaponHost(objects.Lamps, objects.Boxes);
            bag = new Bag();
            bag.Put(1, new Stack(ItemKind.PorchLight, 1));
            bag.Put(2, new Stack(ItemKind.PocketCandle, 1));
            enemies.Clear();
            arrived.Clear();
            uses = 0;
            now = 100;
        }

        private static Body Small(float x, float y = 5.5f) => new Body(x, y, 0.8f, 0.8f);

        private static HungLamp Lamp(float x = 10.5f, float y = 5.5f, double since = 100) => new HungLamp(Anna, x, y, since);

        // ---- Its numbers are the sheet's

        private static float[] Says(string pattern)
        {
            string sheet = Sheets.Read("docs/sandbox/weapons-by-step.md");
            string own = sheet.Substring(sheet.IndexOf("#### Porch Light, exactly", StringComparison.Ordinal));
            own = own.Substring(0, own.IndexOf("**Tests:**", StringComparison.Ordinal)).Replace("*", "");
            Match match = Regex.Match(own, pattern);
            Assert.IsTrue(match.Success, $"The sheet no longer says: {pattern}");
            return match.Groups.Cast<Group>().Skip(1)
                .Select(group => float.Parse(group.Value, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        }

        [Test]
        public void ItsTapIsTheSheets()
        {
            string[] row = Sheets.Read("docs/sandbox/weapons-by-step.md").Split('\n').Single(line => line.StartsWith("| 23 | **Porch Light** | Spark 2"))
                .Split('|').Select(cell => cell.Trim()).ToArray();
            float Cell(int at) => float.Parse(row[at], System.Globalization.CultureInfo.InvariantCulture);
            Weapon weapon = Weapon.PorchLight;
            Assert.AreEqual((ItemKind.PorchLight, HandStyle.Hang, 1), (weapon.Kind, weapon.Style, weapon.Strengths));
            Assert.AreEqual((Cell(4), 0f, Cell(6)), ((float)weapon.Start, (float)weapon.Hit, (float)weapon.Rest));
            Assert.AreEqual((Cell(8), Cell(10)), ((float)weapon.Of(1).Damage, weapon.Of(1).Reach));
            CollectionAssert.AreEqual(Says("One moth, ([0-9]+) a second, ([0-9]+) Blocks far"), new[] { weapon.Of(1).Speed, weapon.Of(1).Reach });
            Assert.AreEqual(8f / 11f, weapon.Of(1).Life, 1e-6f);
            Assert.AreEqual(0f, weapon.Of(1).Falls, "straight");
        }

        [Test]
        public void ItsLampAndItsMothsAreTheSheets()
        {
            CollectionAssert.AreEqual(Says("Still held ([0-9.]+) s after that moth"), new[] { (float)Hand.StickHold });
            CollectionAssert.AreEqual(Says("A moth a second, ([0-9]+) at most"), new[] { (float)PorchLight.MostMoths });
            Assert.AreEqual(1, PorchLight.GathersEvery);
            CollectionAssert.AreEqual(Says("([0-9]+) Blocks, for the picture only"), new[] { (float)PorchLight.Shines });
            CollectionAssert.AreEqual(Says("from up to ([0-9]+) Blocks away"), new[] { PorchLight.Within });
            CollectionAssert.AreEqual(Says("in the last ([0-9]+) s, if it lives and is within ([0-9]+) Blocks of the lamp"),
                new[] { (float)PorchLight.HitLasts, PorchLight.HitNear });
            CollectionAssert.AreEqual(Says("nearest to the lamp within ([0-9]+), in clear view"), new[] { PorchLight.EnemyNear });
            CollectionAssert.AreEqual(Says(@"\| ([0-9]+) a second, ([0-9.]+) s apart"), new[] { PorchLight.RushSpeed, (float)PorchLight.RushApart });
            CollectionAssert.AreEqual(Says("for ([0-9]+) s at most"), new[] { (float)PorchLight.RushLasts });
            CollectionAssert.AreEqual(Says("([0-9]+) damage each, and"), new[] { (float)PorchLight.RushDamage });
            CollectionAssert.AreEqual(Says("if they are within ([0-9]+) Blocks of the lamp, and circle them for ([0-9]+) s"),
                new[] { PorchLight.FriendNear, (float)PorchLight.CirclesFor });
            CollectionAssert.AreEqual(Says("([0-9]+) in all, and never more than moths came"), new[] { (float)PorchLight.MostStopped });
        }

        // ---- In the hand

        private static HandEventKind[] Heard(IEnumerable<HandEvent> all) => all.Select(one => one.Kind).ToArray();

        [TestCase(0.39, false)]
        [TestCase(0.41, true)]
        public void HeldLongEnoughAfterItsMothTheLampIsSaidOnce(double held, bool hangs)
        {
            var hand = new Hand(Weapon.PorchLight);
            var heard = hand.Press(100).Concat(hand.Release(100.04 + held)).Concat(hand.Advance(105)).ToArray();
            Assert.AreEqual(1, heard.Count(one => one.Kind == HandEventKind.Blow), "one moth");
            HandEvent[] orders = heard.Where(one => one.Kind == HandEventKind.Order).ToArray();
            Assert.AreEqual(hangs ? 1 : 0, orders.Length);
            if (hangs)
                Assert.AreEqual((1, 100.44), (orders[0].Use, Math.Round(orders[0].At, 6)));
        }

        [Test]
        public void AFingerThatLeftBeforeTheMothDidHangsNothing()
        {
            var hand = new Hand(Weapon.PorchLight);
            HandEventKind[] heard = Heard(hand.Press(100).Concat(hand.Release(100.02)).Concat(hand.Advance(105)));
            CollectionAssert.AreEqual(new[] { HandEventKind.Started, HandEventKind.Blow, HandEventKind.Over, HandEventKind.Ready }, heard);
        }

        [Test]
        public void HoldingOnSendsNoSecondMothAndSaysNothingMore()
        {
            var hand = new Hand(Weapon.PorchLight);
            CollectionAssert.AreEqual(new[] { HandEventKind.Started, HandEventKind.Blow, HandEventKind.Over, HandEventKind.Ready, HandEventKind.Order },
                Heard(hand.Press(100).Concat(hand.Advance(110))));
        }

        [Test]
        public void EveryTapSendsOneAndANewHoldSaysItAgain()
        {
            var hand = new Hand(Weapon.PorchLight);
            var heard = new List<HandEvent>();
            for (int i = 0; i < 3; i++)
            {
                heard.AddRange(hand.Press(100 + i));
                heard.AddRange(hand.Release(100.1 + i));
            }
            Assert.AreEqual(3, heard.Count(one => one.Kind == HandEventKind.Blow));
            CollectionAssert.DoesNotContain(Heard(heard), HandEventKind.Order);
            HandEvent order = hand.Press(103).Concat(hand.Advance(104)).Single(one => one.Kind == HandEventKind.Order);
            Assert.AreEqual(4, order.Use);
        }

        [Test]
        public void AKnockbackBeforeItStopsTheHold()
        {
            var hand = new Hand(Weapon.PorchLight);
            CollectionAssert.DoesNotContain(Heard(hand.Press(100).Concat(hand.Knockback(100.2)).Concat(hand.Advance(105))), HandEventKind.Order);
        }

        // ---- What it gathers

        [TestCase(-1, 0)]
        [TestCase(0.99, 0)]
        [TestCase(1, 1)]
        [TestCase(3.5, 3)]
        [TestCase(8, 8)]
        [TestCase(60, 8)]
        public void ItGathersAMothASecondAndEightAtMost(double hangs, int moths) => Assert.AreEqual(moths, Lamp().MothsAt(100 + hangs));

        [Test]
        public void ItShinesFromItsSpotSixFar()
        {
            HungLamp lamp = Lamp();
            Assert.AreEqual(new Spot(10, 5), lamp.Light.At);
            Assert.AreEqual(LightSource.Round(new Spot(10, 5), 6), lamp.Light);
        }

        // ---- The next light

        private MothTarget? Next((int, Body)? friend = null, int? hitLast = null) => PorchLight.NextLight(world, Lamp(), friend, hitLast, enemies);

        [Test]
        public void FirstAFriendThenTheOneHitLastThenTheNearest()
        {
            enemies.Add((Near, Small(12.5f)));
            enemies.Add((Far, Small(20.5f)));
            Assert.AreEqual(MothTarget.Friend(Ben), Next((Ben, Small(24.5f)), Far));
            Assert.AreEqual(MothTarget.Enemy(Far), Next(hitLast: Far));
            Assert.AreEqual(MothTarget.Enemy(Near), Next());
        }

        [TestCase(26.4f, true)]
        [TestCase(26.6f, false)]
        public void AFriendMustBeWithinSixteenOfTheLamp(float x, bool counts) =>
            Assert.AreEqual(counts ? MothTarget.Friend(Ben) : (MothTarget?)null, Next((Ben, Small(x))));

        [Test]
        public void IfTheOneHitLastIsSeventeenAwayAnotherSevenAwayIsTaken()
        {
            enemies.Add((Far, Small(27.5f + 0.4f)));
            enemies.Add((Near, Small(17.5f)));
            Assert.AreEqual(MothTarget.Enemy(Near), Next(hitLast: Far));
        }

        [Test]
        public void TheOneHitLastCountsAlsoBehindAWallAndNotOnceItIsGone()
        {
            enemies.Add((Far, Small(14.5f)));
            for (int y = 0; y < 24; y++)
                world[new Spot(12, y)] = new Block(BlockKind.Stone);
            Assert.AreEqual(MothTarget.Enemy(Far), Next(hitLast: Far));
            Assert.IsNull(Next(), "not in clear view");
            enemies.Clear();
            Assert.IsNull(Next(hitLast: Far));
        }

        [TestCase(18.8f, true)]
        [TestCase(19.1f, false)]
        public void AnyOtherMustBeWithinEightOfTheLamp(float x, bool counts)
        {
            // From the lamp to its near side.
            enemies.Add((Near, Small(x)));
            Assert.AreEqual(counts, Next() != null);
        }

        [Test]
        public void TheNearestOfSeveralIsTaken([Values] bool first)
        {
            enemies.Add((first ? Near : Far, Small(first ? 7.5f : 15.5f)));
            enemies.Add((first ? Far : Near, Small(first ? 15.5f : 7.5f)));
            Assert.AreEqual(MothTarget.Enemy(Near), Next());
        }

        // ---- The rush

        private MothRush Rush(int moths, MothTarget target, HungLamp? from = null) => new MothRush(from ?? Lamp(), moths, target, now, 40);

        // Until it is over, in steps so long.
        private void Fly(MothRush rush, Func<int, Body?> friend = null, Action arrives = null, double step = 0.05)
        {
            for (double end = now + 6; !rush.IsOver && now < end;)
            {
                now += step;
                rush.Step(world, () => enemies.ToArray(), friend ?? (player => null), (target, x, y) =>
                {
                    arrived.Add((target, now));
                    arrives?.Invoke();
                }, now);
                foreach (FlyingMoth moth in rush.Flying)
                {
                    Block at = world[new Spot((int)Math.Floor(moth.X), (int)Math.Floor(moth.Y))];
                    Assert.IsTrue(at.Kind == BlockKind.None || at.Shape == BlockShape.Platform, $"moth {moth.Id} is in a Block");
                }
            }
            Assert.IsTrue(rush.IsOver);
        }

        [Test]
        public void TheyArriveOneAfterTheOther()
        {
            enemies.Add((Near, Small(17.9f)));
            Fly(Rush(8, MothTarget.Enemy(Near)), step: 0.01);
            Assert.AreEqual(8, arrived.Count);
            // 7 Blocks at 14 a second.
            Assert.AreEqual(100.5, arrived[0].At, 0.02);
            for (int i = 1; i < 8; i++)
                Assert.AreEqual(0.08, arrived[i].At - arrived[i - 1].At, 0.011);
        }

        [Test]
        public void TheirSpeedIsTheSameHoweverLongAStepIs([Values(0.01, 0.05, 0.25)] double step)
        {
            enemies.Add((Near, Small(24.9f)));
            MothRush rush = Rush(1, MothTarget.Enemy(Near));
            for (int i = 1; i <= Math.Round(0.5 / step); i++)
                rush.Step(world, () => enemies, player => null, (target, x, y) => Assert.Fail("not yet"), 100 + i * step);
            FlyingMoth moth = rush.Flying.Single();
            Assert.AreEqual(17.5f, moth.X, 0.01f);
            Assert.AreEqual((40, 5.5f), (moth.Id, moth.Y));
        }

        [Test]
        public void OnlyThoseThatHaveLeftAreShown()
        {
            enemies.Add((Near, Small(24.9f)));
            MothRush rush = Rush(8, MothTarget.Enemy(Near));
            rush.Step(world, () => enemies, player => null, (target, x, y) => { }, 100.2);
            CollectionAssert.AreEqual(new[] { 40, 41, 42 }, rush.Flying.Select(moth => moth.Id));
        }

        [Test]
        public void TheyFlyAfterOneThatRuns()
        {
            enemies.Add((Near, Small(14.5f)));
            MothRush rush = Rush(3, MothTarget.Enemy(Near));
            for (float x = 14.5f; !rush.IsOver && now < 104; x += 0.2f)
            {
                now += 0.05;
                enemies[0] = (Near, Small(x));
                rush.Step(world, () => enemies, player => null, (target, atX, atY) => arrived.Add((target, now)), now);
            }
            Assert.AreEqual(3, arrived.Count);
        }

        [TestCase(47f, 0.05, true)]
        [TestCase(49f, 0.05, false)]
        [TestCase(47f, 4, true)]
        [TestCase(49f, 4, false)]
        public void WhatIsFurtherThanThreeSecondsAwayTheyDoNotReach(float x, double step, bool reach)
        {
            // From 5.5 at 14 a second: 42 Blocks. They touch it half a Block before its middle.
            enemies.Add((Near, Small(x)));
            Fly(Rush(1, MothTarget.Enemy(Near), Lamp(5.5f)), step: step);
            Assert.AreEqual(reach ? 1 : 0, arrived.Count);
        }

        [Test]
        public void WhereNothingIsInTheWayTheyFlyStraight()
        {
            enemies.Add((Near, Small(20.5f, 15.5f)));
            Fly(Rush(1, MothTarget.Enemy(Near)), step: 0.01);
            // 13.5 Blocks aslant. By columns and rows it would be 19.
            Assert.That(arrived.Single().At, Is.InRange(100.94, 101.0));
        }

        [Test]
        public void TheyFindTheWayRoundAWall()
        {
            for (int y = 0; y < 9; y++)
                world[new Spot(13, y)] = new Block(BlockKind.Stone);
            enemies.Add((Far, Small(16.5f, 1.5f)));
            Fly(Rush(8, MothTarget.Enemy(Far), Lamp(y: 1.5f)));
            Assert.AreEqual(8, arrived.Count);
            Assert.That(arrived[0].At, Is.InRange(101.0, 101.8), "over the top, 8 up and 8 down");
        }

        [Test]
        public void ShutInTheyAreLostAfterThreeSeconds()
        {
            foreach ((int x, int y) in new[] { (9, 4), (10, 4), (11, 4), (9, 5), (11, 5), (9, 6), (10, 6), (11, 6) })
                world[new Spot(x, y)] = new Block(BlockKind.Stone);
            enemies.Add((Near, Small(14.5f)));
            Fly(Rush(1, MothTarget.Enemy(Near)));
            CollectionAssert.IsEmpty(arrived);
            Assert.AreEqual(103, now, 0.051);
        }

        [Test]
        public void TheWayToOneShutInCostsTheHostLittle()
        {
            foreach ((int x, int y) in new[] { (14, 4), (15, 4), (16, 4), (14, 5), (16, 5), (14, 6), (15, 6), (16, 6) })
                world[new Spot(x, y)] = new Block(BlockKind.Stone);
            enemies.Add((Near, Small(15.5f)));
            MothRush rush = Rush(8, MothTarget.Enemy(Near));
            Fly(rush, step: 1.0 / 60);
            CollectionAssert.IsEmpty(arrived);
            // One look at all the open air is 1,400 Spots: here about four of them a second, for all moths together.
            Assert.That(rush.Looked, Is.InRange(1, 40_000));
        }

        [Test]
        public void TheWayRoundAWallIsLookedForOnceForAllOfThem()
        {
            for (int y = 0; y < 9; y++)
                world[new Spot(13, y)] = new Block(BlockKind.Stone);
            enemies.Add((Far, Small(16.5f, 1.5f)));
            MothRush one = Rush(1, MothTarget.Enemy(Far), Lamp(y: 1.5f)), eight = Rush(8, MothTarget.Enemy(Far), Lamp(y: 1.5f));
            Fly(one, step: 1.0 / 60);
            now = 100;
            Fly(eight, step: 1.0 / 60);
            Assert.AreEqual(9, arrived.Count);
            Assert.Less(eight.Looked, 4 * one.Looked);
        }

        [TestCase(16.5f)]
        [TestCase(16.7f)]
        public void TheSearchEndsAtTheTargetWhereverItStandsInItsSpot(float x)
        {
            for (int y = 0; y < 2; y++)
                world[new Spot(13, y)] = new Block(BlockKind.Stone);
            enemies.Add((Far, Small(x, 1.5f)));
            MothRush rush = Rush(1, MothTarget.Enemy(Far), Lamp(y: 1.5f));
            Fly(rush);
            Assert.AreEqual(1, arrived.Count);
            Assert.That(rush.Looked, Is.InRange(1, 2500), "a few steps from which it does not see the target, and never all the air");
        }

        [Test]
        public void AHoleThatIsDugLetsThemIn()
        {
            foreach ((int x, int y) in new[] { (14, 4), (15, 4), (16, 4), (14, 5), (16, 5), (14, 6), (15, 6), (16, 6) })
                world[new Spot(x, y)] = new Block(BlockKind.Stone);
            enemies.Add((Near, Small(15.5f)));
            MothRush rush = Rush(1, MothTarget.Enemy(Near));
            // The side away from the lamp.
            for (; !rush.IsOver && now < 104; now += 0.05)
            {
                if (now > 102)
                    world[new Spot(16, 5)] = default;
                rush.Step(world, () => enemies, player => null, (target, x, y) => arrived.Add((target, now)), now);
            }
            Assert.AreEqual(1, arrived.Count);
            Assert.That(arrived[0].At, Is.InRange(102.1, 102.8));
        }

        [Test]
        public void OneThatWaitsSetsOutAtOnceWhenItsTargetIsElsewhere([Range(1.0, 1.25, 0.05)] double after)
        {
            foreach ((int x, int y) in new[] { (14, 4), (15, 4), (16, 4), (14, 5), (16, 5), (14, 6), (15, 6), (16, 6) })
                world[new Spot(x, y)] = new Block(BlockKind.Stone);
            for (int x = 9; x < 16; x++)
                world[new Spot(x, 10)] = new Block(BlockKind.Stone);
            enemies.Add((Near, Small(15.5f)));
            MothRush rush = Rush(1, MothTarget.Enemy(Near));
            void FlyFor(double seconds)
            {
                for (double end = now + seconds; now < end - 0.005;)
                    rush.Step(world, () => enemies, player => null, (target, x, y) => { }, now += 0.01);
            }
            FlyFor(after);
            FlyingMoth waits = rush.Flying.Single();
            Assert.AreEqual((13.5f, 5.5f), (waits.X, waits.Y));
            enemies[0] = (Near, Small(12.5f, 12.5f));
            FlyFor(0.05);
            FlyingMoth flies = rush.Flying.Single();
            Assert.AreNotEqual((waits.X, waits.Y), (flies.X, flies.Y));
        }

        [Test]
        public void TheyPassThroughPlatforms()
        {
            for (int x = 0; x < 60; x++)
                world[new Spot(x, 7)] = new Block(BlockKind.Timber, BlockShape.Platform);
            enemies.Add((Near, Small(10.5f, 11.5f)));
            Fly(Rush(2, MothTarget.Enemy(Near)));
            Assert.AreEqual(2, arrived.Count);
            Assert.Less(arrived[0].At, 100.6);
        }

        [Test]
        public void TheirWayRoundABlockLeadsThroughPlatformsToo()
        {
            for (int x = 0; x < 60; x++)
                world[new Spot(x, 7)] = new Block(BlockKind.Timber, BlockShape.Platform);
            world[new Spot(10, 9)] = new Block(BlockKind.Stone);
            enemies.Add((Near, Small(10.5f, 11.5f)));
            Fly(Rush(2, MothTarget.Enemy(Near)));
            Assert.AreEqual(2, arrived.Count);
            Assert.Less(arrived[0].At, 101);
        }

        [Test]
        public void ALampInABlockLetsThemOut()
        {
            world[new Spot(10, 5)] = new Block(BlockKind.Stone);
            enemies.Add((Near, Small(14.5f)));
            MothRush rush = Rush(1, MothTarget.Enemy(Near));
            for (; !rush.IsOver && now < 104; now += 0.05)
                rush.Step(world, () => enemies, player => null, (target, x, y) => arrived.Add((target, now)), now);
            Assert.AreEqual(1, arrived.Count);
        }

        [TestCase(0.01)]
        [TestCase(0.25)]
        public void WhenTheTargetFallsAtTheThirdTheOtherFiveGoOnToTheNext(double step)
        {
            enemies.Add((Near, Small(14.5f)));
            enemies.Add((Far, Small(17.5f)));
            Fly(Rush(8, MothTarget.Enemy(Near)), step: step, arrives: () =>
            {
                if (arrived.Count == 3)
                    enemies.RemoveAt(0);
            });
            CollectionAssert.AreEqual(Enumerable.Repeat(MothTarget.Enemy(Near), 3).Concat(Enumerable.Repeat(MothTarget.Enemy(Far), 5)),
                arrived.Select(one => one.Target));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void WithNoOtherInClearViewWithinEightTheRestAreLost(bool behindAWall)
        {
            enemies.Add((Near, Small(12.5f)));
            enemies.Add((Far, Small(behindAWall ? 16.5f : 23.5f)));
            if (behindAWall)
                for (int y = 0; y < 24; y++)
                    world[new Spot(14, y)] = new Block(BlockKind.Stone);
            Fly(Rush(8, MothTarget.Enemy(Near)), arrives: () => enemies.RemoveAll(one => one.Enemy == Near));
            Assert.AreEqual(1, arrived.Count);
            Assert.Less(now, 100.5, "at once");
        }

        [Test]
        public void ToAFriendTheyFlyInTheSameWayAndWithoutThemToAnEnemy([Values] bool falls)
        {
            enemies.Add((Near, Small(10.5f, 9.5f)));
            Fly(Rush(4, MothTarget.Friend(Ben)), player => player == Ben && !(falls && now > 100.2) ? Small(17.5f) : (Body?)null);
            CollectionAssert.AreEqual(Enumerable.Repeat(falls ? MothTarget.Enemy(Near) : MothTarget.Friend(Ben), 4), arrived.Select(one => one.Target));
        }

        // ---- What the Host answers

        private static Body Seen(float x = 10.5f) => new Body(x, 1.4f, 0.8f, 0.8f);

        private int Tap(ItemKind weapon = ItemKind.PorchLight, int strength = 1)
        {
            now += 1;
            Assert.AreEqual(HitRefusal.None, host.Use(new Blow(Anna, ++uses, weapon, weapon, 10.5f, 1.4f, 1, 0, now, strength), bag, Seen(), now, out _));
            return uses;
        }

        private HitRefusal Hold(int use, MothTarget? next = null, float x = 10.5f) => host.HoldPorchLight(Anna, use, x, 1.4f, lamp => next, now);

        [Test]
        public void AMothOfATapHitsOneWithElevenAndGivesALight()
        {
            int use = Tap();
            now += 0.3;
            HitAnswer first = host.Hit(Anna, use, Near, Seen(13.5f), now);
            Assert.AreEqual((HitRefusal.None, 11, 1), (first.Refusal, first.Damage, first.Light));
            Assert.AreEqual(HitRefusal.AlreadyHit, host.Hit(Anna, use, Far, Seen(13.5f), now).Refusal);
        }

        [Test]
        public void TheFirstHoldHangsItAndTheNextClicksItOff()
        {
            Assert.AreEqual(HitRefusal.None, Hold(Tap()));
            Assert.AreEqual(new HungLamp(Anna, 10.5f, 1.4f, now), host.HungLamps.Of(Anna));
            int first = Tap();
            now += 2.5;
            Assert.AreEqual(HitRefusal.None, Hold(first, MothTarget.Enemy(Near), 12.5f));
            Assert.IsNull(host.HungLamps.Of(Anna));
            MothRush rush = host.Rushes.Single();
            Assert.AreEqual((Anna, 1), (rush.Owner, rush.Number));
            enemies.Add((Near, Seen(14.5f)));
            Fly(rush);
            Assert.AreEqual(3, arrived.Count, "3.5 s: three moths");

            Assert.AreEqual(HitRefusal.None, Hold(Tap(), MothTarget.Enemy(Near)));
            Assert.AreEqual(now, host.HungLamps.Of(Anna).Value.Since, "the hold after that hangs a new one");
            Assert.AreEqual(1, host.Rushes.Count);
        }

        [Test]
        public void WithNobodyThereItComesToItsPlayerAndKeepsItsMoths()
        {
            Hold(Tap());
            double since = now;
            now += 4;
            int use = Tap();
            Assert.AreEqual(HitRefusal.None, Hold(use, null, 13.5f));
            Assert.AreEqual(new HungLamp(Anna, 13.5f, 1.4f, since), host.HungLamps.All.Single());
            CollectionAssert.IsEmpty(host.Rushes);
        }

        [Test]
        public void ClickedOffWithoutAMothItIsJustGone()
        {
            now += 5;
            int first = Tap();
            Assert.AreEqual(HitRefusal.None, host.Use(new Blow(Anna, ++uses, ItemKind.PorchLight, ItemKind.PorchLight, 10.5f, 1.4f, 1, 0, now + 0.05), bag, Seen(), now, out _));
            Hold(first);
            Assert.AreEqual(HitRefusal.None, Hold(uses, MothTarget.Enemy(Near)));
            CollectionAssert.IsEmpty(host.HungLamps.All);
            CollectionAssert.IsEmpty(host.Rushes);
        }

        [Test]
        public void MothsOfTwoRushesHaveNumbersOfTheirOwn()
        {
            for (int i = 0; i < 2; i++)
            {
                Hold(Tap());
                now += 1.5;
                Hold(Tap(), MothTarget.Enemy(Near));
            }
            CollectionAssert.AreEqual(new[] { 1, 3 }, host.Rushes.Select(rush => rush.Number));
        }

        [Test]
        public void OnlyAUseOfItThatCountedHoldsAndEachOnce()
        {
            Assert.AreEqual(HitRefusal.UnknownUse, Hold(1), "no such use");
            int candle = Tap(ItemKind.PocketCandle);
            Assert.AreEqual(HitRefusal.UnknownUse, Hold(candle));
            int use = Tap();
            Assert.AreEqual(HitRefusal.None, Hold(use));
            Assert.AreEqual(HitRefusal.UnknownUse, Hold(use, MothTarget.Enemy(Near)), "twice");
            Assert.IsNotNull(host.HungLamps.Of(Anna));

            int stopped = Tap();
            host.Stopped(Anna, stopped);
            Assert.AreEqual(HitRefusal.UnknownUse, Hold(stopped));
            int old = Tap();
            now += 5;
            Assert.AreEqual(HitRefusal.UnknownUse, Hold(old));

            bag.Put(1, default);
            host.Use(new Blow(Anna, ++uses, ItemKind.PorchLight, ItemKind.PorchLight, 10.5f, 1.4f, 1, 0, now), bag, Seen(), now, out _);
            Assert.AreEqual(HitRefusal.NotCarried, Hold(uses));
        }

        [TestCase(ItemKind.StrayHand, ItemKind.PorchLight)]
        [TestCase(ItemKind.PorchLight, ItemKind.StrayHand)]
        public void AMothFromAnotherWeaponHangsNoLamp(ItemKind held, ItemKind weapon)
        {
            bag.Put(3, new Stack(new Thing(held, 0, Tuning.None, 0, weapon), 1));
            Assert.AreEqual(HitRefusal.None, host.Use(new Blow(Anna, ++uses, held, weapon, 10.5f, 1.4f, 1, 0, now), bag, Seen(), now, out _));
            Assert.AreEqual(HitRefusal.UnknownUse, Hold(uses));
            Assert.IsNull(host.HungLamps.Of(Anna));
        }

        [Test]
        public void ARushDoesFiveEachAndGivesOneLight()
        {
            MothRush rush = Rush(8, MothTarget.Enemy(Near));
            HitAnswer[] answers = Enumerable.Range(0, 3).Select(i => host.MothHit(rush, i == 2 ? Far : Near, now)).ToArray();
            CollectionAssert.AreEqual(new[] { (5, 1), (5, 0), (5, 0) }, answers.Select(answer => (answer.Damage, answer.Light)));
        }

        [Test]
        public void ItGoesOutWithoutItsPlayerNearStandingAndCarryingIt()
        {
            Hold(Tap());
            Assert.IsFalse(host.CheckHungLamp(Ben, bag, Seen(), true), "Ben has none");
            Assert.IsFalse(host.CheckHungLamp(Anna, bag, Seen(42.4f), true));
            Assert.IsNotNull(host.HungLamps.Of(Anna));
            foreach (int why in Enumerable.Range(0, 4))
            {
                Hold(Tap());
                Assert.IsNotNull(host.HungLamps.Of(Anna));
                Assert.IsTrue(host.CheckHungLamp(Anna, why == 0 ? new Bag() : bag, why == 1 ? Seen(42.6f) : why == 2 ? (Body?)null : Seen(), why != 3), $"{why}");
                Assert.IsNull(host.HungLamps.Of(Anna));
            }
        }

        [Test]
        public void WhoeverLeavesTakesLampRushAndSwarmWithThem()
        {
            Hold(Tap());
            now += 2;
            Hold(Tap(), MothTarget.Enemy(Near));
            Hold(Tap());
            host.Swarms.Arrives(Anna, 1, now);
            host.Swarms.Arrives(Ben, 2, now);
            host.Forget(Anna);
            CollectionAssert.IsEmpty(host.HungLamps.All);
            CollectionAssert.IsEmpty(host.Rushes);
            Assert.AreEqual(Ben, host.Swarms.At(now).Single().Friend);
        }

        // ---- Round a friend

        private void Come(int moths, int rush = 1)
        {
            for (int i = 0; i < moths; i++)
                host.Swarms.Arrives(Ben, rush, now + i * 0.08);
        }

        [TestCase(1, 1)]
        [TestCase(2, 2)]
        [TestCase(3, 3)]
        [TestCase(8, 3)]
        public void TheyStopThreeAndNoMoreThanCame(int moths, int stops)
        {
            Come(moths);
            now += 1;
            Assert.AreEqual(new MothSwarm(Ben, moths, stops, 110), host.Swarms.At(now).Single());
            for (int i = 1; i <= stops; i++)
            {
                Assert.IsTrue(host.Swarms.Stop(Ben, now));
                if (i < stops)
                    Assert.AreEqual(new MothSwarm(Ben, moths - i, stops - i, 110), host.Swarms.At(now).Single(), "each takes one with it");
            }
            CollectionAssert.IsEmpty(host.Swarms.At(now), "they fly off");
            Assert.IsFalse(host.Swarms.Stop(Ben, now));
            Assert.IsFalse(host.Swarms.Stop(Anna, now));
        }

        [Test]
        public void TheyStayTenSecondsAndNewsOfWhatTheyStoppedMayBeALittleLate()
        {
            Come(3);
            Assert.AreEqual(1, host.Swarms.At(109.9).Count());
            Assert.AreEqual(0, host.Swarms.At(110).Count());
            Assert.IsTrue(host.Swarms.Stop(Ben, 110.9));
            Assert.IsFalse(host.Swarms.Stop(Ben, 111.1));
        }

        [Test]
        public void ANewSwarmTakesThePlaceOfTheOldOne()
        {
            Come(3);
            host.Swarms.Stop(Ben, now);
            now += 4;
            Come(2, rush: 9);
            Assert.AreEqual(new MothSwarm(Ben, 2, 2, 114), host.Swarms.At(now).Single());
            // A late one of the old.
            Come(1);
            Assert.AreEqual(new MothSwarm(Ben, 2, 2, 114), host.Swarms.At(now).Single());
        }

        [Test]
        public void WhatTheyStopOfAFanIsGoneAndTheNextOneStillHurts()
        {
            // The whole fan leaves inside of them.
            var body = new Body(10.5f, 5.5f, 0.8f, 0.8f);
            var fan = new MothFan(10.5f, 5.5f, 14.5f, 5.5f);
            CollectionAssert.AreEqual(new int?[] { 0, 1, 2 }, Enumerable.Range(0, 3).Select(i => fan.Stops(Ben, body)));
            Assert.IsTrue(fan.Hurts(Ben, body), "the fourth");
            CollectionAssert.AreEqual(new[] { false, false, false, false, true }, Enumerable.Range(0, 5).Select(fan.IsFlying));
            Assert.IsNull(fan.Stops(Ben, body), "the fifth passes through them");
            Assert.IsNull(fan.Stops(Anna, Small(20)), "it is not there");
            foreach (int none in new[] { -1, 5 })
                fan.TakeOut(none);
            Assert.IsTrue(fan.IsFlying(4));
            fan.TakeOut(4);
            Assert.IsTrue(fan.IsOver);
        }

        [Test]
        public void TheRestOfARushThatHasStoppedThreeBeginsNoSecondSwarm()
        {
            Come(3);
            for (int i = 0; i < 3; i++)
                host.Swarms.Stop(Ben, now);
            Come(5);
            CollectionAssert.IsEmpty(host.Swarms.At(now));
        }
    }
}
