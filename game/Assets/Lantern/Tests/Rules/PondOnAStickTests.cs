using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Pond on a Stick, a gift of Great-Uncle Gulp's: docs/sandbox/uncle-weapons.md, section 3.</summary>
    public sealed class PondOnAStickTests
    {
        private const ItemKind Stick = ItemKind.PondOnAStick;
        private const double Struck = 100;
        // Everybody swings from here.
        private const float X = 30.5f, Y = 30.4f;

        private World world;
        private WorldObjects objects;

        [SetUp]
        public void OpenAir()
        {
            world = new World(60, 60);
            objects = new WorldObjects(world);
        }

        private static Blow Blow(int use = 1, double time = Struck, float dirX = 1, float dirY = 0, int strength = 1, ItemKind held = Stick, float x = X) =>
            new Blow(1, use, held, Stick, x, Y, dirX, dirY, time, strength);

        private static string Section()
        {
            string sheet = Sheets.Read("docs/sandbox/uncle-weapons.md");
            int from = sheet.IndexOf("## 3. Pond on a Stick", StringComparison.Ordinal);
            return sheet.Substring(from, sheet.IndexOf("## 4. Little Uncle", StringComparison.Ordinal) - from);
        }

        private static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        [Test]
        public void ItsNumbersAreTheSheets()
        {
            string[] row = Sheets.Read("docs/sandbox/weapons-by-step.md").Split('\n').Single(line => line.Contains("| **Pond on a Stick** |"))
                .Trim().Trim('|').Split('|').Select(cell => cell.Trim()).ToArray();
            float Says(string pattern)
            {
                Match said = Regex.Match(Section(), pattern);
                Assert.IsTrue(said.Success, pattern);
                return Number(said.Groups[1].Value);
            }
            Weapon weapon = Weapon.PondOnAStick;

            Assert.AreEqual((Stick, HandStyle.Chop, 7, 1), (weapon.Kind, weapon.Style, weapon.Strengths, weapon.Pieces));
            Assert.AreEqual((Number(row[3]), Number(row[4]), Number(row[5])), ((float)weapon.Start, (float)weapon.Hit, (float)weapon.Rest));
            Assert.AreEqual(Says(@"\| ([0-9]+) s\. Hitting such a thing again"), (float)PondShape.Lasts);
            foreach (PondHead head in Enum.GetValues(typeof(PondHead)))
            {
                Power power = weapon.Of(PondShape.StrengthOf(head));
                float damage = head == PondHead.Heavy ? Says(@"\*\*([0-9]+) damage\*\*") : Number(row[7]);
                float reach = head == PondHead.Plank ? Says(@"it reaches \*\*([0-9.]+)\*\*") : Number(row[9]);
                Assert.AreEqual((damage, reach), ((float)power.Damage, power.Reach), $"{head}");
            }
        }

        [Test]
        public void TheNumbersOfTheHeadsAreSentAndStayAsTheyAre() =>
            Assert.AreEqual("Pond=0 Heavy=1 Plank=2 Springy=3 Round=4 Sticky=5 Shining=6",
                string.Join(" ", Enum.GetValues(typeof(PondHead)).Cast<PondHead>().Select(head => $"{head}={(int)head}")));

        // What the table of the sheet calls a thing.
        private static readonly Dictionary<string, object[]> Things = new Dictionary<string, object[]>
        {
            ["stone"] = new object[] { BlockKind.Stone },
            ["hard stone"] = new object[] { BlockKind.HardStone },
            ["rubble"] = new object[] { BlockKind.Rubble },
            ["ore"] = new object[] { BlockKind.BrassOre, BlockKind.ColdIronOre },
            ["brick"] = new object[] { BlockKind.Brick },
            ["the frame of the world"] = new object[] { BlockKind.Frame },
            ["forge"] = new object[] { ObjectKind.Forge2, ObjectKind.Forge3 },
            ["dinner bell"] = new object[] { ObjectKind.DinnerBell },
            ["timber"] = new object[] { BlockKind.Timber },
            ["house timber"] = new object[] { BlockKind.HouseTimber },
            ["platform"] = new object[] { BlockKind.Timber },
            ["door"] = new object[] { ObjectKind.Door },
            ["table"] = new object[] { ObjectKind.Table },
            ["chair"] = new object[] { ObjectKind.Chair },
            ["chest"] = new object[] { ObjectKind.Chest },
            ["workbench"] = new object[] { ObjectKind.Workbench, ObjectKind.BrewingShelf },
            ["bed"] = new object[] { ObjectKind.Bed },
            ["old bed"] = new object[] { ObjectKind.OldBed },
            ["a tree"] = new object[] { ObjectKind.Tree, ObjectKind.AppleTree, ObjectKind.Fir, ObjectKind.Palm },
            ["silt"] = new object[] { BlockKind.Silt },
            ["later wax and jelly"] = new object[0],
            ["lamp"] = new object[] { ObjectKind.Lamp, ObjectKind.PearlLamp, ObjectKind.StreetLamp, ObjectKind.MemoryLamp, ObjectKind.TurnipLamp, ObjectKind.ConeLamp, ObjectKind.ShadeLamp },
            ["lamp post"] = new object[] { ObjectKind.LampPost },
            ["lantern"] = new object[] { ObjectKind.PaperLantern },
            ["glowbud"] = new object[] { ObjectKind.Glowbud },
            ["lampcap"] = new object[] { ObjectKind.Lampcap }
        };

        [Test]
        public void EveryBlockAndObjectMakesTheHeadOfTheSheet()
        {
            var heads = new Dictionary<object, PondHead>();
            List<string[]> rows = Sheets.Table(Section(), "| The thing |");
            Assert.AreEqual(7, rows.Count);
            for (int row = 0; row < rows.Count; row++)
            {
                Assert.AreEqual(((PondHead)row).ToString(), rows[row][1]);
                if (row > 0)
                    foreach (string word in rows[row][0].Split(':').Last().Split(','))
                        foreach (object thing in Things[word.Trim().ToLowerInvariant()])
                            heads[thing] = (PondHead)row;
            }

            Assert.AreEqual(Things.Values.SelectMany(all => all).Distinct().Count(), heads.Count);
            foreach (BlockKind kind in Enum.GetValues(typeof(BlockKind)))
                Assert.AreEqual(heads.TryGetValue(kind, out PondHead head) ? head : PondHead.Pond, BlockType.Of(kind).Head, $"{kind}");
            foreach (ObjectKind kind in Enum.GetValues(typeof(ObjectKind)))
                if (kind != ObjectKind.None)
                    Assert.AreEqual(heads.TryGetValue(kind, out PondHead head) ? head : PondHead.Pond, ObjectType.Of(kind).Head, $"{kind}");
        }

        [Test]
        public void HeldItSwingsOnceASecondWithoutABeat()
        {
            var hand = new Hand(Weapon.PondOnAStick);
            HandEvent[] blows = hand.Press(100).Concat(hand.Advance(103)).Where(one => one.Kind == HandEventKind.Blow).ToArray();

            Assert.AreEqual(3, blows.Length);
            for (int i = 0; i < 3; i++)
                Assert.AreEqual((100.3 + i, 1), (Math.Round(blows[i].At, 6), blows[i].Strength));
        }

        // ---- What it keeps

        [Test]
        public void AShapeLasts10SecondsFromTheSwingThatTookIt()
        {
            var shape = new PondShape();
            Assert.AreEqual((PondHead.Pond, 1), (shape.At(Struck), shape.StrengthAt(Struck)));

            shape.Take(PondHead.Heavy, Struck);
            Assert.AreEqual((2, 2, 1), (shape.StrengthAt(Struck + 1), shape.StrengthAt(Struck + 9.9), shape.StrengthAt(Struck + 10.1)));
            shape.Take(PondHead.Heavy, Struck + 5);
            Assert.AreEqual(PondHead.Heavy, shape.At(Struck + 14.9), "again");
            shape.Take(PondHead.Plank, Struck + 6);
            Assert.AreEqual(PondHead.Plank, shape.At(Struck + 7), "another");
            shape.Lose();
            Assert.AreEqual(PondHead.Pond, shape.At(Struck + 7));
        }

        // ---- What it hits first

        private void Put(int x, int y, BlockKind kind = BlockKind.Stone, BlockShape shape = BlockShape.Full) => world[new Spot(x, y)] = new Block(kind, shape);

        // Four ways, each to the last cell that it reaches and to the one behind.
        [TestCase(1, 0, 32, 30, true)]
        [TestCase(1, 0, 33, 30, false)]
        [TestCase(-1, 0, 28, 30, true)]
        [TestCase(-1, 0, 27, 30, false)]
        [TestCase(0, 1, 30, 32, true)]
        [TestCase(0, 1, 30, 33, false)]
        [TestCase(0, -1, 30, 28, true)]
        [TestCase(0, -1, 30, 27, false)]
        [TestCase(1, 0, 32, 31, false)]
        [TestCase(1, 0, 30, 30, true)]
        [TestCase(0, 1, 31, 31, false)]
        public void ItReachesStraightFromTheMiddle(int dirX, int dirY, int x, int y, bool finds)
        {
            Put(x, y);

            Assert.AreEqual(finds ? new Spot(x, y) : (Spot?)null, PondShape.FirstThing(world, objects, Blow(dirX: dirX, dirY: dirY)));
        }

        [TestCase(PondHead.Plank, 33, true)]
        [TestCase(PondHead.Plank, 34, false)]
        [TestCase(PondHead.Heavy, 33, false)]
        public void WithAPlankItAlsoReachesFurtherForThings(PondHead head, int x, bool finds)
        {
            Put(x, 30);

            Assert.AreEqual(finds, PondShape.FirstThing(world, objects, Blow(strength: PondShape.StrengthOf(head))) != null);
        }

        [Test]
        public void ASwingToTheSideNeverTakesTheFloor()
        {
            for (int x = 0; x < 60; x++)
                Put(x, 29, BlockKind.Silt);
            Put(32, 30);

            Assert.AreEqual(new Spot(32, 30), PondShape.FirstThing(world, objects, Blow()));
            Assert.IsNull(PondShape.FirstThing(world, objects, Blow(dirX: -1)));
            Assert.AreEqual(new Spot(30, 29), PondShape.FirstThing(world, objects, Blow(dirX: 0, dirY: -1)));
        }

        // What the Host makes of the cell, for a swing that is told next.
        private PondHead Takes(Spot spot, double time = Struck)
        {
            (WeaponHost host, Bag bag) = Armed();
            host.Use(Blow(time: time), bag, Player, time, out _);
            Assert.AreEqual(HitRefusal.None, host.TakeShape(1, 1, world, objects, spot, time));
            Assert.AreEqual(HitRefusal.None, host.Use(Blow(2, time + 1), bag, Player, time + 1, out Blow next));
            return (PondHead)(next.Strength - 1);
        }

        [Test]
        public void TheNearestThingCountsAndAnObjectGoesBeforeThePlatformItStandsIn()
        {
            Put(31, 30, BlockKind.Timber, BlockShape.Platform);
            Put(32, 30);
            Spot at = PondShape.FirstThing(world, objects, Blow()).Value;
            Assert.AreEqual((new Spot(31, 30), PondHead.Plank), (at, Takes(at)));

            objects.Put(new WorldObject(ItemKind.PaperLantern, at));
            Assert.AreEqual((at, PondHead.Shining), (PondShape.FirstThing(world, objects, Blow()).Value, Takes(at)));
        }

        [Test]
        public void AnObjectWithoutAMarkMakesAPondAndHidesWhatIsBehindIt()
        {
            objects.Put(new WorldObject(ObjectKind.Pot, new Spot(31, 30)));
            Put(32, 30);
            Spot at = PondShape.FirstThing(world, objects, Blow()).Value;

            Assert.AreEqual((new Spot(31, 30), PondHead.Pond), (at, Takes(at)));
        }

        // 8 wide and 5 high, and almost all of it is only kept free.
        [Test]
        public void TheEmptyPlotHidesNothing()
        {
            objects.Put(new WorldObject(ObjectKind.EmptyPlot, new Spot(29, 30)));
            Assert.IsNull(PondShape.FirstThing(world, objects, Blow()));
            var ground = new Spot(30, 29);
            Put(30, 29);
            Assert.AreEqual((ground, PondHead.Heavy), (PondShape.FirstThing(world, objects, Blow(dirX: 0, dirY: -1)).Value, Takes(ground)));
        }

        [Test]
        public void NobodyFindsWhatNobodySees()
        {
            objects.Put(new WorldObject(ObjectKind.Start, new Spot(31, 30)));
            Assert.IsNull(PondShape.FirstThing(world, objects, Blow()));

            var inside = new Spot(32, 30);
            objects.Put(new WorldObject(ObjectKind.StreetLamp, inside));
            Assert.AreEqual((inside, PondHead.Shining), (PondShape.FirstThing(world, objects, Blow()).Value, Takes(inside)));
            Put(32, 30);
            Assert.AreEqual((inside, PondHead.Heavy), (PondShape.FirstThing(world, objects, Blow()).Value, Takes(inside)), "a lamp in the stone");
        }

        // ---- What the Host says

        private static readonly Body Player = new Body(X, Y, 0.8f, 0.8f);
        private static readonly Spot Rock = new Spot(31, 30);

        private static (WeaponHost Host, Bag Bag) Armed(ItemKind held = Stick)
        {
            var bag = new Bag();
            bag.Put(1, held == Stick ? new Stack(Stick, 1) : new Stack(new Thing(held, 0, Tuning.None, 0, Stick), 1));
            bag.Put(2, new Stack(ItemKind.StrayHand, 1));
            return (new WeaponHost(), bag);
        }

        private static HitAnswer Hit(WeaponHost host, int use, double time, int mob = 1, float near = 1.5f) =>
            host.Hit(1, use, mob, new Body(X + near + 0.5f, Y, 1, 1), time);

        [TestCase(9.9, 45)]
        [TestCase(10.1, 36)]
        public void StoneAndThenAMob(double after, int damage)
        {
            Put(Rock.X, Rock.Y);
            (WeaponHost host, Bag bag) = Armed();
            host.Use(Blow(), bag, Player, Struck, out _);
            Assert.AreEqual(HitRefusal.None, host.TakeShape(1, 1, world, objects, Rock, Struck + 0.5));
            // It is dug meanwhile: the head stays as it is.
            Put(Rock.X, Rock.Y, BlockKind.None);

            host.Use(Blow(2, Struck + after), bag, Player, Struck + after, out _);
            Assert.AreEqual((HitRefusal.None, damage), (Hit(host, 2, Struck + after).Refusal, Hit(host, 2, Struck + after, 2).Damage));
        }

        [Test]
        public void TheSwingThatTakesAShapeHasItNotYet()
        {
            Put(Rock.X, Rock.Y);
            (WeaponHost host, Bag bag) = Armed();
            host.Use(Blow(), bag, Player, Struck, out _);
            host.TakeShape(1, 1, world, objects, Rock, Struck);

            Assert.AreEqual(36, Hit(host, 1, Struck).Damage);
        }

        [Test]
        public void AMobInTheSameSwingAndItTakesNoShapeButKeepsTheOneItHas()
        {
            Put(Rock.X, Rock.Y);
            (WeaponHost host, Bag bag) = Armed();
            host.Use(Blow(), bag, Player, Struck, out _);
            Hit(host, 1, Struck);
            Assert.AreEqual(HitRefusal.AlreadyHit, host.TakeShape(1, 1, world, objects, Rock, Struck));

            host.Use(Blow(2, Struck + 1), bag, Player, Struck + 1, out Blow plain);
            Assert.AreEqual(1, plain.Strength);
            host.TakeShape(1, 2, world, objects, Rock, Struck + 1);
            for (int use = 3; use <= 11; use++)
            {
                host.Use(Blow(use, Struck + use - 1), bag, Player, Struck + use - 1, out _);
                Assert.AreEqual(45, Hit(host, use, Struck + use - 1).Damage, $"swing {use}");
            }
        }

        [Test]
        public void WhereTheHostHasNothingItIsAPondAndNoWordOfThePlayersPcChangesThat()
        {
            Put(Rock.X, Rock.Y);
            (WeaponHost host, Bag bag) = Armed();
            host.Use(Blow(), bag, Player, Struck, out _);
            host.TakeShape(1, 1, world, objects, Rock, Struck);
            host.Use(Blow(2, Struck + 1), bag, Player, Struck + 1, out _);
            Assert.AreEqual(HitRefusal.None, host.TakeShape(1, 2, world, objects, new Spot(31, 31), Struck + 1));

            host.Use(Blow(3, Struck + 2, strength: 2), bag, Player, Struck + 2, out Blow accepted);
            Assert.AreEqual((1, 36), (accepted.Strength, Hit(host, 3, Struck + 2).Damage));
        }

        // The cell's nearer side is 2.2 and 2.5 Blocks away, or not quite.
        [TestCase(30.35f, HitRefusal.None)]
        [TestCase(30.25f, HitRefusal.TooFar)]
        public void AThingFarOffIsNotTaken(float x, HitRefusal expected)
        {
            Put(35, 30);
            (WeaponHost host, Bag bag) = Armed();
            host.Use(Blow(x: x), bag, Player, Struck, out _);

            Assert.AreEqual(expected, host.TakeShape(1, 1, world, objects, new Spot(35, 30), Struck));
        }

        [Test]
        public void OnlyASwingOfThisWeaponThatCountedTakesAShape()
        {
            Put(Rock.X, Rock.Y);
            (WeaponHost host, Bag bag) = Armed();
            HitRefusal Take(int use, double now) => host.TakeShape(1, use, world, objects, Rock, now);
            Assert.AreEqual(HitRefusal.UnknownUse, Take(1, Struck), "nobody has swung");
            host.Use(Blow(), bag, Player, Struck, out _);
            Assert.AreEqual(HitRefusal.UnknownUse, Take(2, Struck));
            Assert.AreEqual(HitRefusal.UnknownUse, Take(1, Struck + 5), "long ago");
            Assert.AreEqual(HitRefusal.TooFar, host.Use(Blow(2, Struck + 1), bag, new Body(X, Y + 9, 0.8f, 0.8f), Struck + 1, out _));
            Assert.AreEqual(HitRefusal.TooFar, Take(2, Struck + 1), "it did not count itself");
            host.Use(new Blow(1, 3, ItemKind.StrayHand, ItemKind.StrayHand, X, Y, 1, 0, Struck + 1.5), bag, Player, Struck + 1.5, out _);
            Assert.AreEqual(HitRefusal.UnknownUse, Take(3, Struck + 1.5), "another weapon");
            host.Use(Blow(4, Struck + 3), bag, Player, Struck + 3, out _);
            host.Stopped(1, 4);
            Assert.AreEqual(HitRefusal.UnknownUse, Take(4, Struck + 3), "broken off");

            host.Use(Blow(5, Struck + 5), bag, Player, Struck + 5, out Blow last);
            Assert.AreEqual(1, last.Strength, "it is a plain pond still");
        }

        [Test]
        public void AfterALostFightItIsAPlainPond()
        {
            Put(Rock.X, Rock.Y);
            (WeaponHost host, Bag bag) = Armed();
            host.Use(Blow(), bag, Player, Struck, out _);
            host.TakeShape(1, 1, world, objects, Rock, Struck);
            host.StartAgain(1);

            host.Use(Blow(2, Struck + 2), bag, Player, Struck + 2, out Blow next);
            Assert.AreEqual(1, next.Strength);
        }

        [Test]
        public void TwoBlowsAtTheSameMomentFromAnotherThingBothHitAsIfOfStone()
        {
            (WeaponHost host, Bag bag) = Armed(ItemKind.StrayHand);

            for (int use = 1; use <= 2; use++)
            {
                Assert.AreEqual(HitRefusal.None, host.Use(Blow(use, held: ItemKind.StrayHand, strength: PondShape.StrengthOf(PondHead.Heavy)),
                    bag, Player, Struck, out _));
                HitAnswer answer = Hit(host, use, Struck);
                Assert.AreEqual((HitRefusal.None, 45, 1), (answer.Refusal, answer.Damage, answer.Light));
            }
        }
    }

    // What the others hear of it, and Stuck.
    public sealed partial class WorldMessagesTests
    {
        private readonly List<(int Boss, byte Part, double Until)> bossSticks = new List<(int, byte, double)>();

        // The Host's own player, whose head is silt from now on. Two Mobs can stand right of them.
        private Pc Sticky()
        {
            bossSticks.Clear();
            host.BossSticks += (boss, part, until) => bossSticks.Add((boss, part, until));
            Pc pc = JoinedHere(1, 161, Armed(ItemKind.PondOnAStick));
            truth[new Spot(159, Ground)] = new Block(BlockKind.Silt);
            Takes(pc, SwingPond(pc, 1, -1), new Spot(159, Ground));
            Fight(1.1);
            return pc;
        }

        private Blow SwingPond(Pc pc, int strength, float dirX = 1) => Swing(pc, ItemKind.PondOnAStick, strength, dirX);

        private static void Takes(Pc pc, Blow blow, Spot spot) => pc.Guest.TakeShape(blow.Use, spot, pc.Body);

        // Swings and hits all of these at once.
        private void StickTo(Pc pc, params HitTarget[] targets)
        {
            Blow blow = SwingPond(pc, PondShape.StrengthOf(PondHead.Sticky));
            foreach (HitTarget target in targets)
                Hit(pc, blow, target);
            pc.Guest.SendHits(now, pc.Body);
        }

        [Test]
        public void AGuestTakesAShapeAndEverybodySeesItWithTheNextSwing()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PondOnAStick)), friend = Joined(2, 158.5f), wick = JoinedHere(3, 157.5f, With());
            int mob = Dummy(163);
            truth[new Spot(161, Ground)] = new Block(BlockKind.Stone);
            var seen = new List<int>();
            friend.Guest.WeaponUsed += blow => seen.Add(blow.Strength);
            wick.Guest.WeaponUsed += blow => seen.Add(blow.Strength);
            var refused = RefusedOf(reed);
            Fight(1);

            Takes(reed, SwingPond(reed, 1), new Spot(161, Ground));
            Fight(1.2);
            Hit(reed, SwingPond(reed, 2), HitTarget.Mob(mob));
            Fight(1);

            CollectionAssert.AreEqual(new[] { 1, 1, 2, 2 }, seen);
            Assert.AreEqual(60_000 - 45, Mobs[mob].Health);
            Assert.IsEmpty(refused);
            Assert.AreEqual(BlockKind.Stone, truth[new Spot(161, Ground)].Kind, "it digs nothing");
            Assert.AreEqual(0.0, Mobs[mob].StuckUntil, "a stone does not stick");
        }

        [Test]
        public void ARefusedShapeIsToldToItsPlayer()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PondOnAStick));
            var refused = RefusedOf(reed);
            Blow blow = SwingPond(reed, 1);
            Takes(reed, blow, new Spot(170, Ground - 1));
            Fight(1);

            CollectionAssert.AreEqual(new[] { (WeaponAsk.Shape, blow.Use, HitRefusal.TooFar) }, refused);
        }

        [Test]
        public void TooManyShapesAreRefused()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PondOnAStick));
            var refused = RefusedOf(reed);
            Blow blow = SwingPond(reed, 1);
            for (int i = 0; i < 100; i++)
                Takes(reed, blow, new Spot(160, Ground - 1));
            Fight(1);

            Assert.IsNotEmpty(refused);
            Assert.That(refused, Is.All.EqualTo((WeaponAsk.Shape, blow.Use, HitRefusal.TooOften)));
        }

        [Test]
        public void WhomAStickyHeadHitsIsStuckFor3SecondsAndEverybodySeesIt()
        {
            Pc wick = Sticky(), friend = Joined(2, 158.5f);
            // A large one too.
            int mob = Dummy(162.5f), ram = Ram(163, true);
            Fight(0.5);
            double from = now;

            StickTo(wick, HitTarget.Mob(mob), HitTarget.Mob(ram));

            foreach (int id in new[] { mob, ram })
            {
                Assert.AreEqual(from + 3, Mobs[id].StuckUntil);
                Assert.IsTrue(Mobs[id].IsStuck(from + 2.99));
                Assert.IsFalse(Mobs[id].IsStuck(from + 3));
            }
            Assert.AreEqual(60_000 - 36, Mobs[mob].Health);
            // Whoever moves it does not know yet, and it can attack.
            Mobs.Set(mob, new MobState(MobKind.Trundler, 162.5f, Ground + 0.6f, false).With(50_000).Doing(MobAct.Warns, now, 160, Ground));
            Fight(0.5);
            Assert.AreEqual((MobAct.Warns, from + 3), (Mobs[mob].Act, Mobs[mob].StuckUntil));
            AssertTheSameMobs(friend);
            AssertTheSameMobs(wick);
        }

        [Test]
        public void TheSameMobIsStuckOnceIn6Seconds()
        {
            Pc wick = Sticky();
            int mob = Dummy(162.5f);
            double from = now;
            StickTo(wick, HitTarget.Mob(mob));
            while (now < from + 5.5)
            {
                Fight(1.1);
                if (now < from + 6)
                    StickTo(wick, HitTarget.Mob(mob));
                Assert.AreEqual(from + 3, Mobs[mob].StuckUntil, $"{now - from} s later");
            }
            Fight(1.1);
            Assert.Greater(now, from + 6);
            StickTo(wick, HitTarget.Mob(mob));
            Assert.AreEqual(now + 3, Mobs[mob].StuckUntil);
        }

        [Test]
        public void AThreadsPullFreesItAndNothingStopsItForAWhile()
        {
            Pc wick = Sticky(), friend = Joined(2, 158.5f);
            int mob = Dummy(163.5f), other = Dummy(163);
            StickTo(wick, HitTarget.Mob(mob), HitTarget.Mob(other));
            double held = Mobs[other].StuckUntil;
            Fight(0.5);
            Assert.AreEqual(Refusal.None, wick.Guest.Pull(ThreadEnd.OnMob(mob), wick.Body));
            double freed = now;
            Assert.AreEqual((0.0, held), (Mobs[mob].StuckUntil, Mobs[other].StuckUntil));
            Fight(0.5);
            Assert.AreEqual((0.0, held), (friend.Guest.Mobs[mob].StuckUntil, friend.Guest.Mobs[other].StuckUntil));
            Fight(1.7);
            StickTo(wick, HitTarget.Mob(mob));
            Assert.IsFalse(Mobs[mob].IsStuck(now));
            Assert.IsTrue(host.MobStops.MayStop(mob, freed + 3), "3 s after the pull, not after what was planned");
        }

        [Test]
        public void ThePullOfOneThatIsNotStuckChangesNothing()
        {
            Pc wick = Sticky();
            int mob = Dummy(163.5f);
            Fight(0.1);
            wick.Guest.Pull(ThreadEnd.OnMob(mob), wick.Body);
            Assert.IsTrue(host.MobStops.MayStop(mob, now));
        }

        [Test]
        public void ItHoldsABossHalfAsLongAndABossWithItsPartOnce()
        {
            Pc wick = Sticky();
            host.BossStruck = (target, player, damage) => damage;
            host.SetBoss(new BossState(7, new Area(150, Ground, 30, 9), BossPhase.Fighting, now, 1, 500, 0));
            host.SeeBoss(7, new Body(163, Ground + 1, 2, 2), new Body(162.5f, Ground + 3, 1, 1));
            Fight(0.1);
            StickTo(wick, HitTarget.BossPart(7), HitTarget.Boss(7));
            Assert.AreEqual((7, (byte)0, now + 1.5), bossSticks.Single());
            Fight(1.1);
            StickTo(wick, HitTarget.Boss(7));
            Assert.AreEqual(1, bossSticks.Count);
        }

        [Test]
        public void OfABossWithSeveralBodiesItHoldsTheOneItHitsAndForABulgeTheBodyItIsIn()
        {
            Pc wick = Sticky();
            HeFights();
            // 4 bulges out of the second little one, 5 out of himself.
            SetParts(Part(1), Part(2), Part(4, 0, kind: 2), Part(5, 0, kind: 2));
            foreach ((int number, byte? of) in new (int, byte?)[] { (1, null), (2, null), (4, 2), (5, 0) })
                host.SeeBossPart(Uncle.Number, number, LittleAt(162.5f), of);
            host.BossStruck = (target, player, damage) =>
            {
                // The blow bursts it.
                if (target.Part == 4)
                    SetParts(Part(1), Part(2), Part(5, 0, kind: 2));
                return damage;
            };
            Fight(0.1);

            double first = now + 1.5;
            StickTo(wick, OnPart(4), OnPart(1));
            Fight(1.1);
            double second = now + 1.5;
            StickTo(wick, OnPart(2), OnPart(1), OnPart(5));

            CollectionAssert.AreEqual(new[] { (Uncle.Number, (byte)2, first), (Uncle.Number, (byte)1, first), (Uncle.Number, (byte)0, second) }, bossSticks);
        }

        [Test]
        public void ItDoesNotHoldABossThatItBeatsAndTheNextFightBeginsAnew()
        {
            Pc wick = Sticky();
            bool beats = false;
            host.BossStruck = (target, player, damage) =>
            {
                if (beats)
                    host.SetBoss(host.BossNow(7).Value.In(BossPhase.Beaten, now));
                return damage;
            };
            FightsAnew();
            StickTo(wick, HitTarget.Boss(7));
            Assert.AreEqual(1, bossSticks.Count);

            // Held only a second ago, but that was another fight.
            host.SetBoss(host.BossNow(7).Value.In(BossPhase.Lost, now));
            FightsAnew();
            beats = true;
            StickTo(wick, HitTarget.Boss(7));
            Assert.AreEqual((1, BossPhase.Beaten), (bossSticks.Count, host.BossNow(7).Value.Phase));

            beats = false;
            FightsAnew();
            StickTo(wick, HitTarget.Boss(7));
            Assert.AreEqual((2, (7, (byte)0, now + 1.5)), (bossSticks.Count, bossSticks.Last()));

            void FightsAnew()
            {
                host.SetBoss(new BossState(7, new Area(150, Ground, 30, 9), BossPhase.Fighting, now, 1, 500, 0));
                host.SeeBoss(7, new Body(163, Ground + 1, 2, 2), null);
                Fight(1.1);
            }
        }

        [Test]
        public void ItDoesNotHoldABodyOfABossThatItBeatsAndOneThatComesAgainIsNew()
        {
            Pc wick = Sticky();
            HeFights();
            bool beats = false;
            host.BossStruck = (target, player, damage) =>
            {
                if (beats)
                    SetParts(Part(2));
                return damage;
            };
            ComesAnew();
            StickTo(wick, OnPart(1));
            Assert.AreEqual((Uncle.Number, (byte)1, now + 1.5), bossSticks.Single());

            SetParts(Part(2));
            ComesAnew();
            beats = true;
            StickTo(wick, OnPart(1));
            Assert.AreEqual((1, 1), (bossSticks.Count, host.PartsOf(Uncle.Number).Count));

            beats = false;
            ComesAnew();
            StickTo(wick, OnPart(1));
            Assert.AreEqual((2, (Uncle.Number, (byte)1, now + 1.5)), (bossSticks.Count, bossSticks.Last()));

            void ComesAnew()
            {
                SetParts(Part(1), Part(2));
                host.SeeBossPart(Uncle.Number, 1, LittleAt(162.5f));
                Fight(1.1);
            }
        }

        // ---- Whoever is Stuck burns twice as well

        [Test]
        public void AMobThatIsStuckBurnsTwiceAsWellAndIsStillStuck()
        {
            Pc wick = Sticky(), reed = Joined(2, 160.5f, Armed(ItemKind.PocketCandle));
            int mob = Dummy(162.5f);
            var burnt = Burnt();
            StickTo(wick, HitTarget.Mob(mob));
            double held = Mobs[mob].StuckUntil;
            SetsAlight(reed, HitTarget.Mob(mob));
            Fight(0.4);
            foreach (Pc pc in new[] { wick, reed })
                Assert.AreEqual((held, true, 2), (pc.Guest.Mobs[mob].StuckUntil, SeesItBurn(pc, mob, now), pc.Guest.Mobs[mob].Lasting.BurnsBy));
            Fight(4.5);
            Assert.AreEqual(12, burnt.Sum(one => one.Damage));
            SetsAlight(reed, HitTarget.Mob(mob));
            Fight(5);
            Assert.AreEqual(12 + 6, burnt.Sum(one => one.Damage), "it was Stuck no longer");
        }

        [Test]
        public void FireAndWaxDoNotEndEachOther()
        {
            Pc wick = Sticky(), reed = Joined(2, 160.5f, Armed(ItemKind.PocketCandle));
            int mob = Dummy(162.5f);
            SetsAlight(reed, HitTarget.Mob(mob));
            Fight(0.4);
            Lasting fire = Mobs[mob].Lasting;
            StickTo(wick, HitTarget.Mob(mob));
            double held = Mobs[mob].StuckUntil;
            Assert.AreEqual((now + 3, fire.BurnsUntil, 2), (held, Mobs[mob].Lasting.BurnsUntil, Mobs[mob].Lasting.BurnsBy));
            host.PutOut(HitTarget.Mob(mob));
            Assert.AreEqual((held, false), (Mobs[mob].StuckUntil, Mobs[mob].Lasting.Burns(now)));
        }

        [Test]
        public void ABossThatIsStuckBurnsTwiceAsWellAndNotInTheNextFight([Values] bool isTheNextFight)
        {
            Pc wick = Sticky(), reed = Joined(2, 160.5f, Armed(ItemKind.PocketCandle));
            var burnt = new List<int>();
            host.BossStruck = (target, player, damage) => damage;
            host.BossBurnt += (target, by, damage) => burnt.Add(damage);
            Fights();
            StickTo(wick, HitTarget.Boss(7));
            if (isTheNextFight)
            {
                host.SetBoss(host.BossNow(7).Value.In(BossPhase.Lost, now));
                Fights();
            }
            SetsAlight(reed, HitTarget.Boss(7));
            Fight(3);
            Assert.AreEqual(isTheNextFight ? 3 : 6, burnt.Sum());
            SetsAlight(reed, HitTarget.Boss(7));
            Fight(3);
            Assert.AreEqual(isTheNextFight ? 6 : 9, burnt.Sum(), "it was Stuck no longer");

            void Fights()
            {
                host.SetBoss(new BossState(7, new Area(150, Ground, 30, 9), BossPhase.Fighting, now, 1, 500, 0));
                host.SeeBoss(7, new Body(162.5f, Ground + 1, 2, 2), null);
                Fight(0.1);
            }
        }

        [Test]
        public void OnlyTheBodyOfABossThatIsStuckBurnsTwiceAsWell([Values(1, 2)] int lit)
        {
            Pc wick = Sticky(), reed = Joined(2, 160.5f, Armed(ItemKind.PocketCandle));
            HeFights();
            SetParts(Part(1), Part(2));
            foreach (int number in new[] { 1, 2 })
                host.SeeBossPart(Uncle.Number, number, LittleAt(162.5f));
            host.BossStruck = (target, player, damage) => damage;
            var burnt = new List<int>();
            host.BossBurnt += (target, by, damage) => burnt.Add(damage);
            Fight(0.1);
            StickTo(wick, OnPart(1));
            SetsAlight(reed, OnPart((byte)lit));
            Fight(3);
            Assert.AreEqual(lit == 1 ? 6 : 3, burnt.Sum());
        }

        [Test]
        public void ItDoesNotHoldWhatIsInAPipeNorWhatHangsNorWhatItBeats()
        {
            Pc wick = Sticky();
            int pipe = Mobs.Add(new MobState(MobKind.Downpipe, 162.5f, Ground + 0.6f, true).With(60_000)), weak = Dummy(162.5f, 20), hangs = Dummy(163);
            host.MobStops.Stops(hangs, now + 1);
            Fight(0.1);
            StickTo(wick, HitTarget.Mob(pipe), HitTarget.Mob(weak), HitTarget.Mob(hangs));

            Assert.AreEqual((60_000 - 36, 0.0), (Mobs[pipe].Health, Mobs[pipe].StuckUntil));
            Assert.IsFalse(Mobs.Has(weak));
            Assert.AreEqual((60_000 - 36, 0.0), (Mobs[hangs].Health, Mobs[hangs].StuckUntil));
        }
    }
}
