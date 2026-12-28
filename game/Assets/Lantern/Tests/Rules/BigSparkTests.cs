using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The Big Spark (#79): docs/sandbox/first-weapons.md, "The Big Spark, exactly".</summary>
    public sealed class BigSparkTests
    {
        private const int Anna = 1, Near = 7, Far = 8;
        private const double Began = 10;

        private readonly List<HandEvent> heard = new List<HandEvent>();
        private Hand hand;
        private int light;

        [SetUp]
        public void ACandleAndLightForOne()
        {
            heard.Clear();
            light = 3;
            Take(Weapon.PocketCandle);
        }

        private void Take(Weapon weapon) => hand = new Hand(weapon, canPay: () => light >= BigSpark.Price());

        private void Press(double at, bool withHeal = true) => heard.AddRange(hand.Press(Began + at, withHeal));
        private void Release(double at) => heard.AddRange(hand.Release(Began + at));
        private void Advance(double at) => heard.AddRange(hand.Advance(Began + at));

        private string Said() => string.Join(", ", heard.Select(one =>
            $"{one.Kind}{(one.IsBig ? "!" : "")} {one.Use} {(one.At - Began).ToString("0.00", CultureInfo.InvariantCulture)}"));

        // ---- Its numbers are the sheet's

        private static string Exactly()
        {
            string sheet = Sheets.Read("docs/sandbox/first-weapons.md");
            string own = sheet.Substring(sheet.IndexOf("### The Big Spark, exactly", StringComparison.Ordinal));
            return own.Substring(0, own.IndexOf("**Tests:**", StringComparison.Ordinal)).Replace("*", "");
        }

        private static float[] Says(string pattern)
        {
            Match match = Regex.Match(Exactly(), pattern);
            Assert.IsTrue(match.Success, $"The sheet no longer says: {pattern}");
            return match.Groups.Cast<Group>().Skip(1).Select(group => float.Parse(group.Value, CultureInfo.InvariantCulture)).ToArray();
        }

        [Test]
        public void TheNumbersAreTheSheets()
        {
            CollectionAssert.AreEqual(Says("The price \\| ([0-9]+) Light.*never below ([0-9]+)"), new float[] { BigSpark.Costs, BigSpark.Least });
            BigSpark candle = Weapon.PocketCandle.Big, note = Weapon.LowNote.Big, porch = Weapon.PorchLight.Big;
            CollectionAssert.AreEqual(Says("Pocket Candle \\| ([0-9.]+) \\| flies \\| ([0-9.]+) \\| One flame, ([0-9]+) a second, ([0-9]+) Blocks"),
                new[] { (float)candle.Start, (float)candle.Rest, candle.Power.Speed, candle.Power.Reach });
            CollectionAssert.AreEqual(Says("a box ([0-9.]+) wide and ([0-9.]+) high"), new[] { BigSpark.FlameWide, BigSpark.FlameHigh });
            CollectionAssert.AreEqual(Says("Platforms\\. ([0-9]+) damage"), new float[] { candle.Power.Damage });
            CollectionAssert.AreEqual(Says("Low Note \\| ([0-9.]+) \\| ([0-9.]+) \\| ([0-9.]+) \\|"),
                new[] { (float)note.Start, (float)note.Hit, (float)note.Rest });
            CollectionAssert.AreEqual(Says("([0-9]+) where a plain one does 26, ([0-9]+) where it does 13, and as long, ([0-9]+) and ([0-9]+)"),
                new[] { note.Power.Damage, LowNote.BigInAir, note.Power.Reach, LowNote.Air });
            CollectionAssert.AreEqual(Says("Porch Light \\| ([0-9.]+) \\| fly \\| ([0-9.]+) \\|"), new[] { (float)porch.Start, (float)porch.Rest });
            CollectionAssert.AreEqual(Says("from your hand, ([0-9]+) damage each, ([0-9.]+) s apart"), new[] { porch.Power.Damage, (float)PorchLight.RushApart });
            CollectionAssert.AreEqual(Says("where you aimed, ([0-9]+) Blocks"), new[] { porch.Power.Reach });
            Assert.AreEqual((0.0, 0.0, PorchLight.RushSpeed), (candle.Hit, porch.Hit, porch.Power.Speed));
            foreach (BigSpark flies in new[] { candle, porch })
                Assert.AreEqual((flies.Power.Reach / flies.Power.Speed, 0f), (flies.Power.Life, flies.Power.Falls));
        }

        [Test]
        public void OnlyTheSparkWeaponsHaveOne() => CollectionAssert.AreEquivalent(
            new[] { ItemKind.PocketCandle, ItemKind.LowNote, ItemKind.PorchLight, ItemKind.BellPull, ItemKind.CamelSpit, ItemKind.TenDrops },
            Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Where(kind => Weapon.Find(kind)?.Big != null));

        [TestCase(0, 3)]
        [TestCase(1, 2)]
        [TestCase(5, 2)]
        public void ItNeverCostsLessThanTwo(int less, int costs) => Assert.AreEqual(costs, BigSpark.Price(less));

        // ---- In the hand

        [Test]
        public void BigDropsRememberHealOnlyAtThePressAndNeverRepeat()
        {
            Power drop = Weapon.TenDrops.Big.Power;
            Assert.AreEqual((11, 8f, 14f, 0.9f), (drop.Damage, drop.Reach, drop.Speed, drop.Life));
            Take(Weapon.TenDrops);
            Press(0, false);
            Release(0.1);
            Press(1.52);
            Advance(5);
            Assert.AreEqual("Started 1 0.00, Blow 1 0.20, Over 1 0.20, EndsHeal! 0 1.52, Ready 1 1.66, "
                + "Started! 2 1.66, Blow! 2 1.96, Over! 2 1.96, Ready! 2 3.42", Said());
        }

        [Test]
        public void BigDropsCanPuffOrBreakBeforeRelease()
        {
            Take(Weapon.TenDrops);
            light = 2;
            Press(0);
            Assert.AreEqual("Puff! 0 0.00", Said());
            light = 3;
            Press(0.1);
            heard.AddRange(hand.Knockback(Began + 0.39));
            Advance(1);
            Assert.IsFalse(heard.Any(one => one.Kind == HandEventKind.Blow));
            Assert.IsTrue(heard.Any(one => one.Kind == HandEventKind.BrokenOff));
        }

        [Test]
        public void ItLeavesAfterItsStartAndHoldingOnDoesNothing()
        {
            Press(0);
            Assert.AreEqual("EndsHeal! 0 0.00, Started! 1 0.00", Said());
            Advance(0.29);
            Assert.AreEqual(2, heard.Count);
            Advance(5);
            Assert.AreEqual("EndsHeal! 0 0.00, Started! 1 0.00, Blow! 1 0.30, Over! 1 0.30, Ready! 1 0.90", Said());
        }

        [Test]
        public void TheOtherTwoLastAsLongAsTheirSheetSays()
        {
            Take(Weapon.LowNote);
            Press(0);
            Advance(5);
            Assert.AreEqual("EndsHeal! 0 0.00, Started! 1 0.00, Blow! 1 0.30, Over! 1 0.50, Ready! 1 1.10", Said());
            heard.Clear();
            Take(Weapon.PorchLight);
            Press(0);
            Advance(5);
            Assert.AreEqual("EndsHeal! 0 0.00, Started! 1 0.00, Blow! 1 0.30, Over! 1 0.30, Ready! 1 1.00", Said(), "and no lamp is hung");
        }

        [Test]
        public void WithTooLittleLightThereIsAPuffAndNoRest()
        {
            light = 2;
            Press(0);
            Release(0.05);
            Assert.AreEqual("Puff! 0 0.00", Said(), "a heal goes on");
            Press(0.1, withHeal: false);
            Assert.AreEqual("Puff! 0 0.00, Started 1 0.10", Said());
        }

        [Test]
        public void IfTheLightGoesBeforeItLeavesThereIsAPuffAndAShortRest()
        {
            Press(0);
            Advance(0.2);
            light = 2;
            Advance(5);
            Assert.AreEqual("EndsHeal! 0 0.00, Started! 1 0.00, Puff! 1 0.30, Ready! 1 0.50", Said());
        }

        [Test]
        public void ADashOrAKnockbackBeforeItLeavesBreaksItOff([Values] bool dashes)
        {
            Press(0);
            heard.AddRange(dashes ? hand.Dash(Began + 0.29) : hand.Knockback(Began + 0.29));
            Advance(5);
            Assert.AreEqual("EndsHeal! 0 0.00, Started! 1 0.00, BrokenOff! 1 0.29, Ready! 1 0.49", Said());
        }

        [Test]
        public void EachPressThrowsOneAlsoWhileHealIsStillHeld()
        {
            light = 9;
            Press(0);
            Release(0.1);
            Press(1);
            Release(1.1);
            Advance(5);
            Assert.AreEqual(2, heard.Count(one => one.Kind == HandEventKind.Blow && one.IsBig));
            Assert.AreEqual(2, heard.Count(one => one.Kind == HandEventKind.EndsHeal));
        }

        [Test]
        public void APressAtTheEndOfARestIsRememberedAsWhatItWas()
        {
            // A plain flame rests until 0.36.
            Press(0, withHeal: false);
            Release(0.01);
            Press(0.25);
            Assert.AreEqual((HandEventKind.EndsHeal, 0.25), (heard.Last().Kind, Math.Round(heard.Last().At - Began, 6)), "at the press");
            Release(0.26);
            heard.Clear();
            Advance(5);
            Assert.AreEqual("Ready 1 0.36, Started! 2 0.36, Blow! 2 0.66, Over! 2 0.66, Ready! 2 1.26", Said());
        }

        [Test]
        public void ThePressAfterItIsPlainAgain()
        {
            Press(0);
            Release(0.01);
            Press(0.8, withHeal: false);
            Release(0.81);
            heard.Clear();
            Advance(5);
            Assert.AreEqual("Ready! 1 0.90, Started 2 0.90, Blow 2 0.94, Over 2 0.94, Ready 2 1.26", Said());
        }

        [Test]
        public void APressTooEarlyInARestDoesNothingAtAll([Values(2, 3)] int has)
        {
            light = has;
            Press(0, withHeal: false);
            Release(0.01);
            heard.Clear();
            Press(0.2);
            Release(0.21);
            Advance(5);
            Assert.AreEqual("Blow 1 0.04, Over 1 0.04, Ready 1 0.36", Said());
        }

        [Test]
        public void AWeaponThatIsNoSparkStrikesAsEver()
        {
            Take(Weapon.StrayHand);
            Press(0);
            Assert.AreEqual("Started 1 0.00, Blow 1 0.00", Said());
        }

        [Test]
        public void NoWeaponDoesItsTrickOrRepeatsAfterOne([Values(ItemKind.StrayHand, ItemKind.StreetLamp, ItemKind.WalkingKettle, ItemKind.NineSkips)] ItemKind kind,
            [Values] LampAt lamp)
        {
            // There are none of these kinds yet. The rule is for every one that comes.
            Take(Weapon.Find(kind).With(new BigSpark(0.30, 0.10, 0.60, new Power(1, 1f))));
            hand.Lamp = lamp;
            Press(0);
            Advance(5);
            Assert.AreEqual("EndsHeal! 0 0.00, Started! 1 0.00, Blow! 1 0.30, Over! 1 0.40, Ready! 1 1.00", Said());
            Assert.IsTrue(heard.All(one => one.Strength == 1));
        }

        [Test]
        public void AfterItNoHealBeginsUntilHealIsPressedAgain()
        {
            var key = new HealKey();
            Assert.IsFalse(key.MayHeal);
            key.Read(true);
            Assert.IsTrue(key.MayHeal);
            key.Spend();
            key.Read(true);
            Assert.AreEqual((true, false), (key.IsHeld, key.MayHeal), "it can still throw another");
            key.Read(false);
            Assert.AreEqual((false, false), (key.IsHeld, key.MayHeal));
            key.Read(true);
            Assert.IsTrue(key.MayHeal);
            key.Read(false);
            key.Spend();
            key.Read(true);
            Assert.IsTrue(key.MayHeal, "nothing was held");
        }

        // ---- Their Light

        [Test]
        public void ItsLightIsTakenAndAHealUnderWayCostsNothing()
        {
            var life = new Vitals(100);
            life.Hurt(50, 0);
            life.AddLight(2);
            Assert.IsTrue(life.StartHeal(5));
            Assert.IsTrue(life.Throw(3));
            Assert.IsFalse(life.IsHealing);
            life.Tend(20);
            Assert.AreEqual((50, 2), (life.Health, life.Light));
            life.AddLight(1);
            Assert.IsTrue(life.StartHeal(20));
            Assert.IsFalse(life.Throw(4), "too little");
            Assert.AreEqual((true, 3), (life.IsHealing, life.Light));
            life.Hurt(100, 30);
            life.Falls(true, 30);
            life.AddLight(3);
            Assert.IsFalse(life.Throw(1), "no Ghost");
            Assert.AreEqual(3, life.Light);
            Assert.Throws<ArgumentOutOfRangeException>(() => life.Throw(-1));
        }

        // ---- The big flame

        private static Blow Big(ItemKind weapon, float x = 10.5f, float y = 5.5f, float dirX = 1, float dirY = 0, int use = 1, double time = 100,
            int strength = 1) => new Blow(Anna, use, weapon, weapon, x, y, dirX, dirY, time, strength, isBig: true);

        // Ground up to 5, and air over it.
        private static World Flat()
        {
            var world = new World(60, 24);
            for (int x = 0; x < 60; x++)
                for (int y = 0; y < 5; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
            return world;
        }

        [Test]
        public void ItFitsThroughATunnelAndAPlatformAndStopsAtAWall()
        {
            World world = Flat();
            for (int x = 14; x < 18; x++)
                world[new Spot(x, 6)] = new Block(BlockKind.Stone);
            world[new Spot(19, 5)] = new Block(BlockKind.Stone, BlockShape.Platform);
            var free = new Shot(Big(ItemKind.PocketCandle));
            Assert.AreEqual(40, free.Power.Damage);
            free.FlyTo(world, 5);
            Assert.IsNull(free.Stuck);
            Assert.AreEqual(22.5f, free.X, 0.01f, "12 Blocks");
            world[new Spot(20, 5)] = new Block(BlockKind.Stone);
            var stopped = new Shot(Big(ItemKind.PocketCandle));
            stopped.FlyTo(world, 5);
            Assert.AreEqual(new Spot(20, 5), stopped.Stuck.Value.Spot);
        }

        [TestCase(0.75f, 0f, true)]
        [TestCase(0.85f, 0f, false)]
        [TestCase(-0.75f, 0f, true)]
        [TestCase(-0.85f, 0f, false)]
        [TestCase(0f, 1.05f, true)]
        [TestCase(0f, 1.15f, false)]
        [TestCase(0f, -1.05f, true)]
        [TestCase(0f, -1.15f, false)]
        public void ItHitsWhateverIsInItsBox(float across, float up, bool hits)
        {
            // It is 0.8 by 1.4, and so far away is the middle of something 0.8 by 0.8.
            var shot = new Shot(Big(ItemKind.PocketCandle));
            Assert.AreEqual(hits, shot.Strikes(new Body(10.5f + across, 5.5f + up, 0.8f, 0.8f)));
            Assert.IsTrue(shot.GoesThrough);
        }

        [TestCase(0.6f, true)]
        [TestCase(0.7f, false)]
        public void ASmallOneStaysSmall(float across, bool hits)
        {
            var shot = new Shot(new Blow(Anna, 1, ItemKind.PocketCandle, ItemKind.PocketCandle, 10.5f, 5.5f, 1, 0, 100));
            Assert.AreEqual(hits, shot.Strikes(new Body(10.5f + across, 5.5f, 0.8f, 0.8f)));
            Assert.IsFalse(shot.GoesThrough);
        }

        [Test]
        public void WhatHasNoShotForItSaysSo()
        {
            Assert.Throws<ArgumentException>(() => new Shot(Big(ItemKind.PorchLight)));
            Assert.Throws<ArgumentException>(() => new Shot(Big(ItemKind.Springbow)));
        }

        // ---- The four lines of the Low Note

        private static NoteLine[] Lines(World world, float x, float y) =>
            LowNote.Ways(Big(ItemKind.LowNote, x, y)).Select(way => LowNote.Strike(world, way)).ToArray();

        [Test]
        public void ANoteRunsToAllFourSidesEachByItsOwnStrength()
        {
            World world = Flat();
            NoteLine[] standing = Lines(world, 20.5f, 5.4f);
            CollectionAssert.AreEqual(new[] { 60, 60, 30, 60 }, standing.Select(line => line.Damage));
            CollectionAssert.AreEqual(new[] { true, true, false, false }, standing.Select(line => line.InFloor));
            Assert.AreEqual((25.9f, 15.1f), ((float)Math.Round(standing[0].Path.Last().X, 2), (float)Math.Round(standing[1].Path.Last().X, 2)));
            Assert.AreEqual(5.8f + LowNote.Air, standing[2].Path.Last().Y, 0.01f);
            NoteLine[] flying = Lines(world, 20.5f, 12f);
            CollectionAssert.AreEqual(new[] { 30, 30, 30, 30 }, flying.Select(line => line.Damage));
            Assert.AreEqual((23.9f, 17.1f, 15.4f, 8.6f), ((float)Math.Round(flying[0].Path.Last().X, 2), (float)Math.Round(flying[1].Path.Last().X, 2),
                (float)Math.Round(flying[2].Path.Last().Y, 2), (float)Math.Round(flying[3].Path.Last().Y, 2)));
        }

        [Test]
        public void AllFourListen()
        {
            World world = Flat();
            world[new Spot(20, 2)] = default;
            Blow[] ways = LowNote.Ways(Big(ItemKind.LowNote, 20.5f, 5.4f));
            CollectionAssert.AreEqual(new[] { 0, 0, 0, 1 }, ways.Select(way => LowNote.Listen(world, way).Count));
        }

        [Test]
        public void WhatIsOnTwoLinesIsHitByTheStronger()
        {
            World world = Flat();
            // Close by a wall on the left, high over the ground: only that line is strong.
            for (int y = 5; y < 20; y++)
                world[new Spot(18, y)] = new Block(BlockKind.Stone);
            NoteLine[] lines = Lines(world, 20.4f, 12f);
            CollectionAssert.AreEqual(new[] { 30, 60, 30, 30 }, lines.Select(line => line.Damage));
            // As large as to be on all of them.
            Assert.AreEqual(1, LowNote.Hardest(lines, new Body(20.4f, 12f, 3f, 3f)));
            Assert.AreEqual(0, LowNote.Hardest(lines, new Body(22.5f, 12f, 0.8f, 0.8f)));
            Assert.AreEqual(2, LowNote.Hardest(lines, new Body(20.4f, 14f, 0.8f, 0.8f)));
            Assert.IsNull(LowNote.Hardest(lines, new Body(30f, 12f, 0.8f, 0.8f)));
        }

        // ---- Eight moths

        private readonly List<(int Enemy, Body Body)> enemies = new List<(int, Body)>();
        private readonly List<(MothTarget Target, double At)> arrived = new List<(MothTarget, double)>();

        private static Body Small(float x, float y = 5.5f) => new Body(x, y, 0.8f, 0.8f);

        private float Fly(MothRush rush, World world, double step, Action arrives = null)
        {
            arrived.Clear();
            float furthest = 0;
            for (double now = 100 + step; !rush.IsOver && now < 105; now += step)
            {
                rush.Step(world, () => enemies.ToArray(), player => null, (target, x, y) =>
                {
                    arrived.Add((target, now));
                    arrives?.Invoke();
                }, now);
                foreach (FlyingMoth moth in rush.Flying)
                    furthest = Math.Max(furthest, moth.X);
            }
            Assert.IsTrue(rush.IsOver);
            return furthest;
        }

        [Test]
        public void EightMothsSeekTheirTargetAsThoseOfTheLampDo()
        {
            enemies.Clear();
            enemies.Add((Near, Small(17.9f)));
            var rush = new MothRush(Big(ItemKind.PorchLight, dirX: -1), MothTarget.Enemy(Near), 100, 40);
            Assert.AreEqual((Anna, 40, 7, true), (rush.Owner, rush.Number, rush.Damage, rush.IsBig));
            Fly(rush, Flat(), 0.01);
            Assert.AreEqual(8, arrived.Count(one => one.Target.Equals(MothTarget.Enemy(Near))));
            Assert.AreEqual(7 * 0.08, arrived[7].At - arrived[0].At, 0.011);
            Assert.AreEqual((5, false), (new MothRush(new HungLamp(Anna, 1, 1, 0), 1, MothTarget.Enemy(Near), 100).Damage,
                new MothRush(new HungLamp(Anna, 1, 1, 0), 1, MothTarget.Enemy(Near), 100).IsBig));
        }

        [Test]
        public void WithNobodyToSeekTheyFlyEightBlocksStraightOn([Values(0.01, 0.05, 0.25)] double step)
        {
            enemies.Clear();
            // Off their way, however near.
            enemies.Add((Far, Small(12.5f, 7f)));
            Assert.AreEqual(18.5f, Fly(new MothRush(Big(ItemKind.PorchLight), null, 100), Flat(), step), step * 14 + 0.01);
            Assert.IsEmpty(arrived);
        }

        [Test]
        public void EachHitsTheFirstItMeetsOnItsWay([Values(0.01, 0.05, 0.25)] double step)
        {
            enemies.Clear();
            enemies.Add((Far, Small(17.5f)));
            enemies.Add((Near, Small(14.5f)));
            int left = 3;
            Fly(new MothRush(Big(ItemKind.PorchLight), null, 100), Flat(), step, () =>
            {
                // Three of them beat the nearer one.
                if (--left == 0)
                    enemies.RemoveAll(one => one.Enemy == Near);
            });
            CollectionAssert.AreEqual(Enumerable.Repeat(Near, 3).Concat(Enumerable.Repeat(Far, 5)), arrived.Select(one => one.Target.Number));
            Assert.IsFalse(arrived.Any(one => one.Target.IsFriend));
        }

        [Test]
        public void StraightOnTooTheyLeaveOneAfterTheOther()
        {
            enemies.Clear();
            enemies.Add((Near, Small(14.5f)));
            Fly(new MothRush(Big(ItemKind.PorchLight), null, 100), Flat(), 0.01);
            Assert.AreEqual(8, arrived.Count);
            for (int i = 1; i < 8; i++)
                Assert.AreEqual(i * 0.08, arrived[i].At - arrived[0].At, 0.011);
        }

        [TestCase(18.7f, 8)]
        [TestCase(19.1f, 0)]
        public void WhatIsFurtherThanEightTheyDoNotReach(float x, int hits)
        {
            enemies.Clear();
            enemies.Add((Near, Small(x)));
            Fly(new MothRush(Big(ItemKind.PorchLight), null, 100), Flat(), 0.05);
            Assert.AreEqual(hits, arrived.Count);
        }

        [TestCase(14.5f, 8)]
        [TestCase(16.5f, 0)]
        public void ABlockStopsThemButNotAPlatform(float x, int hits)
        {
            World world = Flat();
            world[new Spot(12, 5)] = new Block(BlockKind.Stone, BlockShape.Platform);
            world[new Spot(15, 5)] = new Block(BlockKind.Stone);
            enemies.Clear();
            enemies.Add((Near, Small(x)));
            Fly(new MothRush(Big(ItemKind.PorchLight), null, 100), world, 0.05);
            Assert.AreEqual(hits, arrived.Count);
        }

        // ---- What the Host says to it

        private static readonly Body Seen = new Body(10.5f, 5.4f, 0.8f, 0.8f);

        private static Bag Carrying(params ItemKind[] kinds)
        {
            var bag = new Bag();
            for (int i = 0; i < kinds.Length; i++)
                bag.Put(i + 1, new Stack(kinds[i], 1));
            return bag;
        }

        [Test]
        public void TheHostRefusesWhatCannotBe()
        {
            var host = new WeaponHost();
            Bag bag = Carrying(ItemKind.PocketCandle, ItemKind.Springbow);
            HitRefusal Use(Blow blow, int has) => host.Use(blow, bag, Seen, 100, out _, has);
            Assert.AreEqual(HitRefusal.UnknownUse, Use(Big(ItemKind.Springbow, use: 1), 9), "no Spark weapon");
            Assert.AreEqual(HitRefusal.NotCarried, Use(Big(ItemKind.LowNote, use: 2), 9));
            Assert.AreEqual(HitRefusal.NoLight, Use(Big(ItemKind.PocketCandle, use: 3), 2));
            Assert.AreEqual(HitRefusal.TooFar, Use(Big(ItemKind.PocketCandle, x: 20, use: 4), 9));
            Assert.AreEqual(HitRefusal.UnknownUse, Use(new Blow(Anna, 5, ItemKind.PorchLight, ItemKind.PocketCandle, 10.5f, 5.5f, 1, 0, 100, isBig: true), 9),
                "only of the weapon in the hand");
            Assert.AreEqual(HitRefusal.None, Use(Big(ItemKind.PocketCandle, use: 6), 3));
            Assert.AreEqual(HitRefusal.UnknownUse, Use(Big(ItemKind.PocketCandle, use: 6), 9), "each number once");
            Assert.AreEqual(HitRefusal.NoLight, host.Hit(Anna, 3, Near, Small(11.5f), 100.1).Refusal, "nor does it hit");
        }

        [Test]
        public void ABigFlameHitsEachOnceForFortyAndGivesNoLight()
        {
            var host = new WeaponHost();
            Assert.AreEqual(HitRefusal.None, host.Use(Big(ItemKind.PocketCandle, strength: 2), Carrying(ItemKind.PocketCandle), Seen, 100, out Blow taken, 3));
            Assert.AreEqual((true, 1), (taken.IsBig, taken.Strength));
            HitAnswer Hit(int enemy, float x, int piece = 0) => host.Hit(Anna, 1, enemy, Small(x), 100.5, piece: piece);
            foreach (int enemy in new[] { Near, Far })
            {
                HitAnswer answer = Hit(enemy, 14.5f);
                Assert.AreEqual((HitRefusal.None, 40, 0), (answer.Refusal, answer.Damage, answer.Light));
            }
            Assert.AreEqual(HitRefusal.AlreadyHit, Hit(Near, 14.5f).Refusal);
            Assert.AreEqual(HitRefusal.UnknownUse, Hit(9, 14.5f, 1).Refusal, "it is one flame");
            Assert.AreEqual(HitRefusal.TooFar, Hit(9, 30f).Refusal);
            World world = Flat();
            Assert.AreEqual(HitRefusal.UnknownUse, host.Stick(Anna, 1, world, new Spot(14, 4), CellSide.Top, 100.5), "it does not stick");
        }

        [TestCase(9.3f, true)]
        [TestCase(9.7f, false)]
        public void TheHostKnowsHowLargeItIs(float y, bool hits)
        {
            // 0.7 for the flame, 0.25 as for any shot, 2.5 because what is seen is late, and half of the target.
            var host = new WeaponHost();
            host.Use(Big(ItemKind.PocketCandle), Carrying(ItemKind.PocketCandle), Seen, 100, out _, 3);
            Assert.AreEqual(hits ? HitRefusal.None : HitRefusal.TooFar, host.Hit(Anna, 1, Near, Small(14.5f, y), 100.5).Refusal);
        }

        [Test]
        public void ABigOneAfterAPlainOneIsNotTheSecondFlameThatSticks()
        {
            var host = new WeaponHost();
            Bag bag = Carrying(ItemKind.PocketCandle);
            host.Use(new Blow(Anna, 1, ItemKind.PocketCandle, ItemKind.PocketCandle, 10.5f, 5.5f, 1, 0, 100), bag, Seen, 100, out _);
            host.Use(new Blow(Anna, 2, ItemKind.PocketCandle, ItemKind.PocketCandle, 10.5f, 5.5f, 1, 0, 101, 2, isBig: true), bag, Seen, 101, out Blow big, 3);
            Assert.AreEqual((true, 1), (big.IsBig, big.Strength));
            Assert.AreEqual(HitRefusal.UnknownUse, host.Stick(Anna, 2, Flat(), new Spot(14, 4), CellSide.Top, 101.5));
        }

        [Test]
        public void NoSecondFlameComesAfterABigOne()
        {
            var host = new WeaponHost();
            Bag bag = Carrying(ItemKind.PocketCandle);
            host.Use(Big(ItemKind.PocketCandle), bag, Seen, 100, out _, 3);
            host.Use(new Blow(Anna, 2, ItemKind.PocketCandle, ItemKind.PocketCandle, 10.5f, 5.5f, 1, 0, 101, 2), bag, Seen, 101, out Blow second);
            Assert.AreEqual(1, second.Strength);
        }

        [Test]
        public void ABigNoteHitsEachOnceByTheLineThatIsNamed()
        {
            var host = new WeaponHost();
            World world = Flat();
            host.Use(Big(ItemKind.LowNote, y: 5.4f), Carrying(ItemKind.LowNote), Seen, 100, out _, 3);
            HitAnswer Hit(int enemy, float x, float y, int piece, bool boss = false) => host.Hit(Anna,
                new WeaponHit(Anna, 1, boss ? HitTarget.Boss(0) : HitTarget.Mob(enemy), 100.1, piece), Small(x, y), world, 100.1);
            Assert.AreEqual(HitRefusal.UnknownUse, Hit(Near, 13, 5.4f, 4).Refusal);
            Assert.AreEqual(HitRefusal.TooFar, Hit(Near, 4.5f, 5.4f, 0).Refusal, "that is the other side");
            Assert.AreEqual(HitRefusal.TooFar, Hit(Near, 14.5f, 5.4f, 1).Refusal, "and so is that, of the line to the left");
            HitAnswer left = Hit(Near, 6.5f, 5.4f, 1);
            Assert.AreEqual((HitRefusal.None, 60, 0), (left.Refusal, left.Damage, left.Light));
            Assert.AreEqual(HitRefusal.AlreadyHit, Hit(Near, 10.5f, 7f, 2).Refusal);
            Assert.AreEqual(30, Hit(Far, 10.5f, 7f, 2).Damage);
            Assert.AreEqual(30, Hit(0, 10.5f, 1.5f, 3, boss: true).Damage, "a boss behind Blocks takes half");
        }

        [Test]
        public void APlainNoteHasOneLine()
        {
            var host = new WeaponHost();
            host.Use(new Blow(Anna, 1, ItemKind.LowNote, ItemKind.LowNote, 10.5f, 5.4f, 1, 0, 100), Carrying(ItemKind.LowNote), Seen, 100, out _);
            Assert.AreEqual(HitRefusal.UnknownUse, host.HitNote(Anna, 1, Near, Small(9f, 5.4f), false, Flat(), 100.1, 1).Refusal);
            Assert.AreEqual(1, host.HitNote(Anna, 1, Near, Small(12f, 5.4f), false, Flat(), 100.1).Light);
        }

        [Test]
        public void TheMothsAreTheHostsAlone()
        {
            var host = new WeaponHost();
            Assert.AreEqual(HitRefusal.None, host.Use(Big(ItemKind.PorchLight), Carrying(ItemKind.PorchLight), Seen, 100, out _, 3));
            Assert.AreEqual(HitRefusal.UnknownUse, host.Hit(Anna, 1, Near, Small(11.5f), 100.1).Refusal);
            Assert.AreEqual(HitRefusal.UnknownUse, host.HoldPorchLight(Anna, 1, 10.5f, 5.5f, lamp => null, 100.5));
            Assert.IsEmpty(host.HungLamps.All);
        }
    }
}
