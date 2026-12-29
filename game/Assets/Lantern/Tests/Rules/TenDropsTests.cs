using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Ten Drops, a gift of Great-Uncle Gulp's: docs/sandbox/uncle-weapons.md, section 2.</summary>
    public sealed class TenDropsTests
    {
        private const ItemKind Drops = ItemKind.TenDrops;
        private const double Thrown = 100;
        // Everything is thrown from here.
        private const float X = 30, Y = 30;

        private World world;

        [SetUp]
        public void OpenAir() => world = new World(60, 60);

        private static (HitTarget Target, Body Body) Mob(int number, float x, float y = Y) => (HitTarget.Mob(number), new Body(x, y, 1, 1));

        private HitTarget[] Aim(params (HitTarget, Body)[] seen) => TenDrops.Aim(world, X, Y, 1, 0, seen);

        private static Blow Blow(HitTarget[] aims = null, float dirX = 1, float dirY = 0, int use = 1, ItemKind held = Drops, double time = Thrown) =>
            new Blow(1, use, held, Drops, X, Y, dirX, dirY, time, aims: aims);

        // All hits of a throw that finds these where they are.
        private List<WeaponHit> Throw(params (HitTarget, Body)[] seen) => Fly(new DropThrow(Blow(Aim(seen))), seen);

        private List<WeaponHit> Fly(DropThrow drops, params (HitTarget, Body)[] seen)
        {
            var hits = new List<WeaponHit>();
            for (int i = 1; i <= 50; i++)
                hits.AddRange(drops.FlyTo(world, Thrown + 0.02 * i, seen));
            Assert.IsTrue(drops.Gone);
            return hits;
        }

        private static int[] ForEach(IEnumerable<HitTarget> targets, int most) =>
            Enumerable.Range(1, most).Select(number => targets.Count(one => one.Equals(HitTarget.Mob(number)))).ToArray();

        [Test]
        public void ItsNumbersAreTheSheets()
        {
            float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);
            string[] row = Sheets.Read("docs/sandbox/weapons-by-step.md").Split('\n').Single(line => line.Contains("| **Ten Drops** |"))
                .Trim().Trim('|').Split('|').Select(cell => cell.Trim()).ToArray();
            string sheet = Sheets.Read("docs/sandbox/uncle-weapons.md");
            string own = sheet.Substring(sheet.IndexOf("## 2. Ten Drops", StringComparison.Ordinal));
            float Says(string pattern)
            {
                Match said = Regex.Match(own, pattern);
                Assert.IsTrue(said.Success, pattern);
                return Number(said.Groups[1].Value);
            }
            Weapon weapon = Weapon.TenDrops;
            Power drop = weapon.Of(1);

            Assert.AreEqual((Drops, HandStyle.Scatter, 1, 10), (weapon.Kind, weapon.Style, weapon.Strengths, weapon.Pieces));
            Assert.AreEqual((Number(row[3]), 0f, Number(row[5])), ((float)weapon.Start, (float)weapon.Hit, (float)weapon.Rest));
            Assert.AreEqual((Number(row[7]), Number(row[9])), ((float)drop.Damage, drop.Reach));
            Assert.AreEqual((Says("([0-9]+) a second, for at most"), Says("for at most ([0-9.]+) s")), (drop.Speed, drop.Life));
            Assert.AreEqual((Says("At most ([0-9]+) for one target"), Says("in a fan of ([0-9]+) degrees")), ((float)TenDrops.MostOnOne, (float)TenDrops.FanDegrees));
            for (int piece = 0; piece < 10; piece++)
                Assert.AreEqual((AttackKind.Follows, drop), (weapon.Piece(piece, 1).Kind, weapon.Piece(piece, 1).Power));
        }

        [Test]
        public void HeldItThrowsEvery166Hundredths()
        {
            var hand = new Hand(Weapon.TenDrops);
            double[] blows = hand.Press(100).Concat(hand.Advance(104)).Where(one => one.Kind == HandEventKind.Blow).Select(one => one.At).ToArray();

            Assert.AreEqual(3, blows.Length);
            for (int i = 0; i < 3; i++)
                Assert.AreEqual(100.2 + 1.66 * i, blows[i], 1e-6);
        }

        // ---- Who gets one

        [TestCase(1, "6")]
        [TestCase(2, "5 5")]
        [TestCase(3, "4 3 3")]
        [TestCase(4, "3 3 2 2")]
        [TestCase(12, "1 1 1 1 1 1 1 1 1 1 0 0")]
        public void TheNearestGetsTheFirstAndThenTheyGoRound(int many, string each)
        {
            var seen = Enumerable.Range(1, many).Select(number => Mob(number, X + 1 + 0.5f * number)).Reverse().ToArray();

            HitTarget[] aims = Aim(seen);

            Assert.AreEqual(10, aims.Length);
            Assert.AreEqual(each, string.Join(" ", ForEach(aims, many)));
            Assert.AreEqual(HitTarget.Mob(1), aims[0]);
            Assert.AreEqual(many == 1, aims[9].IsNobody);
        }

        [Test]
        public void WithNobodyThereAllFlyStraightOn() => Assert.IsTrue(Aim().All(one => one.IsNobody));

        // Its nearer side counts, and what lies just to the side.
        [TestCase(38.45f, 30f, true)]
        [TestCase(38.55f, 30f, false)]
        [TestCase(30f, 35f, true)]
        [TestCase(29.9f, 35f, false)]
        [TestCase(25f, 30f, false)]
        public void OnlyWithin8BlocksInTheHalfThatIsAimedAt(float x, float y, bool gets) =>
            Assert.AreEqual(gets ? 6 : 0, ForEach(Aim(Mob(1, x, y)), 1)[0]);

        [TestCase(BlockShape.Full, false)]
        [TestCase(BlockShape.Platform, true)]
        public void NobodyBehindABlockGetsOne(BlockShape shape, bool gets)
        {
            for (int y = 20; y < 40; y++)
                world[new Spot(33, y)] = new Block(BlockKind.Stone, shape);

            Assert.AreEqual(gets ? 6 : 0, ForEach(Aim(Mob(1, 36)), 1)[0]);
        }

        // ---- The flight

        [Test]
        public void OneMobIsHitSixTimes()
        {
            List<WeaponHit> hits = Throw(Mob(7, 34));

            Assert.AreEqual(6, hits.Count);
            CollectionAssert.AreEqual(Enumerable.Range(0, 6), hits.Select(one => one.Piece).OrderBy(piece => piece));
            Assert.IsTrue(hits.All(one => one.Player == 1 && one.Use == 1 && one.Target.Equals(HitTarget.Mob(7)) && one.Flight == 0));
            // 3.25 Blocks at 14 a second, and a little more for the bend.
            Assert.That(hits.Select(one => one.Time - Thrown), Is.All.InRange(0.2, 0.35));
        }

        [Test]
        public void TheyGoPastTheOthersToTheirOwn()
        {
            CollectionAssert.AreEqual(new[] { 5, 5 }, ForEach(Throw(Mob(1, 33), Mob(2, 36)).Select(one => one.Target), 2));
        }

        [Test]
        public void EverybodyWhoGetsOneIsReached([Values(-90, -60, -30, 0, 45, 90)] int degrees, [Values(1f, 4f, 7.9f)] float away)
        {
            double angle = degrees * Math.PI / 180;
            float far = away + 0.5f;
            var there = Mob(1, X + far * (float)Math.Cos(angle) + 0.001f, Y + far * (float)Math.Sin(angle));

            Assert.AreEqual(6, Throw(there).Count);
        }

        [Test]
        public void TheyFollowOneThatRuns()
        {
            var drops = new DropThrow(Blow(Aim(Mob(1, 34))));
            int hits = 0;
            for (int i = 1; i <= 50; i++)
                hits += drops.FlyTo(world, Thrown + 0.02 * i, new[] { Mob(1, 34, Y + 0.12f * i) }).Count;

            Assert.AreEqual(6, hits);
        }

        [Test]
        public void IfTheirTargetIsGoneTheyFlyStraightOnAndHitWhoIsInTheirWay()
        {
            HitTarget[] aims = Aim(Mob(1, 36));
            var drops = new DropThrow(Blow(aims));
            // After 0.2 s they fly level with it, for the bend is over.
            for (int i = 1; i <= 10; i++)
                Assert.IsEmpty(drops.FlyTo(world, Thrown + 0.02 * i, new[] { Mob(1, 36), Mob(2, 33.5f, 25) }));
            float[] ways = drops.Drops.Take(6).Select(one => one.Y).ToArray();
            List<WeaponHit> hits = Fly(drops, (HitTarget.Mob(3), new Body(36, Y, 1, 6)), Mob(4, 36, 25));

            Assert.That(ways, Is.All.InRange(28.5f, 31.5f));
            CollectionAssert.AreEqual(new[] { 0, 0, 6, 0 }, ForEach(hits.Select(one => one.Target), 4));
        }

        [Test]
        public void NoDropComesBackForATargetThatIsThereAgain()
        {
            var drops = new DropThrow(Blow(Aim(Mob(1, 33, 33))));
            drops.FlyTo(world, Thrown + 0.02, new (HitTarget, Body)[0]);

            Assert.IsTrue(drops.Drops.All(one => one.Follows.IsNobody));
            Assert.IsEmpty(Fly(drops, Mob(1, 28)));
        }

        [TestCase(BlockShape.Full, 0)]
        [TestCase(BlockShape.Platform, 6)]
        public void ABlockEndsThem(BlockShape shape, int hits)
        {
            var drops = new DropThrow(Blow(Aim(Mob(1, 36))));
            for (int y = 20; y < 40; y++)
                world[new Spot(33, y)] = new Block(BlockKind.Stone, shape);

            Assert.AreEqual(hits, Fly(drops, Mob(1, 36)).Count);
            if (shape == BlockShape.Full)
                Assert.That(drops.Drops.Select(one => one.X), Is.All.InRange(32.5f, 33f));
        }

        // Whoever stands has the ground just under the hand, and the fan goes 30 degrees down.
        [TestCase(31.5f)]
        [TestCase(33f)]
        [TestCase(38f)]
        public void FromTheGroundNoneIsLostAtTheThrowersFeet(float x)
        {
            for (int at = 0; at < 60; at++)
                world[new Spot(at, 29)] = new Block(BlockKind.Stone);
            const float hand = 30.4f;
            var mob = (HitTarget.Mob(1), new Body(x, 30.6f, 1.6f, 1.2f));
            var drops = new DropThrow(new Blow(1, 1, Drops, Drops, X, hand, 1, 0, Thrown, aims: Enumerable.Repeat(HitTarget.Mob(1), 6).ToArray()));

            Assert.AreEqual(6, Fly(drops, mob).Count);
        }

        [Test]
        public void WhoLeansOnTheBlockIsStillHit()
        {
            for (int y = 20; y < 40; y++)
                world[new Spot(34, y)] = new Block(BlockKind.Stone);

            Assert.AreEqual(6, Throw((HitTarget.Mob(1), new Body(33.8f, Y, 0.4f, 0.4f))).Count);
        }

        [Test]
        public void TheOnesLeftOverFillAFanOf60DegreesAnd8Blocks()
        {
            var alone = new DropThrow(Blow(dirX: 0, dirY: 3));
            Fly(alone);
            for (int i = 0; i < 10; i++)
            {
                double angle = Math.Atan2(alone.Drops[i].Y - Y, alone.Drops[i].X - X) * 180 / Math.PI;
                Assert.AreEqual(60 + 60.0 / 9 * i, angle, 0.01);
                Assert.AreEqual(8, Math.Sqrt(Math.Pow(alone.Drops[i].X - X, 2) + Math.Pow(alone.Drops[i].Y - Y, 2)), 0.01);
            }

            // Four are left over from one target, and they fill it too.
            var drops = new DropThrow(Blow(Aim(Mob(1, 34))));
            Fly(drops, Mob(1, 34));
            double[] angles = drops.Drops.Skip(6).Select(one => Math.Atan2(one.Y - Y, one.X - X) * 180 / Math.PI).ToArray();
            for (int i = 0; i < 4; i++)
                Assert.AreEqual(-30 + 20 * i, angles[i], 0.01);
        }

        [Test]
        public void ASingleOneLeftOverFliesWhereItWasAimed()
        {
            var drops = new DropThrow(Blow(Enumerable.Repeat(HitTarget.Mob(1), 9).ToArray()));
            Fly(drops, Mob(1, 34));

            Assert.IsTrue(drops.Drops[9].Follows.IsNobody);
            Assert.AreEqual(38, drops.Drops[9].X, 0.001f);
            Assert.AreEqual(30, drops.Drops[9].Y, 0.001f);
        }

        [Test]
        public void TheyHitWhoeverComesInTheirWayButNeverASeventhTime()
        {
            var wide = (HitTarget.Mob(1), new Body(36, Y, 1, 12));

            Assert.AreEqual(6, Fly(new DropThrow(Blow()), wide).Count);
            Assert.AreEqual(6, Fly(new DropThrow(Blow(Aim(Mob(1, 36)))), wide).Count);
        }

        [Test]
        public void ADropIsNoShotAndAShotNoDrop()
        {
            Assert.Throws<ArgumentException>(() => new Shot(Blow()));
            Assert.Throws<ArgumentException>(() => new DropThrow(new Blow(1, 1, ItemKind.Springbow, ItemKind.Springbow, X, Y, 1, 0, 0)));
        }

        // ---- What the Host says

        private static (WeaponHost Host, Bag Bag) Armed(ItemKind held = Drops)
        {
            var bag = new Bag();
            bag.Put(1, held == Drops ? new Stack(Drops, 1) : new Stack(new Thing(held, 0, Tuning.None, 0, Drops), 1));
            bag.Put(2, new Stack(ItemKind.StrayHand, 1));
            return (new WeaponHost(), bag);
        }

        private static readonly Body Thrower = new Body(X, Y, 0.8f, 0.8f);

        private HitAnswer Hit(WeaponHost host, int use, int piece, HitTarget target, float near = 3, double after = 0.3) =>
            host.Hit(1, new WeaponHit(1, use, target, Thrown + after, piece), new Body(X + near + 0.5f, Y, 1, 1), world, Thrown + after);

        [Test]
        public void SixDropsHurtOneTargetAndTheThrowGivesOneLight()
        {
            (WeaponHost host, Bag bag) = Armed();
            Assert.AreEqual(HitRefusal.None, host.Use(Blow(), bag, Thrower, Thrown, out _));

            for (int piece = 0; piece < 6; piece++)
            {
                HitAnswer answer = Hit(host, 1, piece, HitTarget.Mob(1));
                Assert.AreEqual((HitRefusal.None, 5, piece == 0 ? 1 : 0), (answer.Refusal, answer.Damage, answer.Light));
            }
            Assert.AreEqual(HitRefusal.AlreadyHit, Hit(host, 1, 6, HitTarget.Mob(1)).Refusal, "a seventh");
            Assert.AreEqual(HitRefusal.AlreadyHit, Hit(host, 1, 0, HitTarget.Mob(2)).Refusal, "that drop is gone");
            HitAnswer other = Hit(host, 1, 6, HitTarget.Mob(2));
            Assert.AreEqual((HitRefusal.None, 0), (other.Refusal, other.Light));
            Assert.AreEqual(HitRefusal.UnknownUse, Hit(host, 1, 10, HitTarget.Mob(2)).Refusal, "there are ten");
        }

        [Test]
        public void KindShadeHeadAndLegsShareSixDropsAtTheHost()
        {
            (WeaponHost host, Bag bag) = Armed();
            host.Use(Blow(), bag, Thrower, Thrown, out _);
            for (int piece = 0; piece < 7; piece++)
                Assert.AreEqual(piece < 6 ? HitRefusal.None : HitRefusal.AlreadyHit,
                    Hit(host, 1, piece, HitTarget.Mob(4, (byte)(piece % 3))).Refusal);
        }

        [Test]
        public void KindShadeGetsOnePlaceInTheFanAndNoSeventhDropInFlight()
        {
            HitTarget head = HitTarget.Mob(4), leg = HitTarget.Mob(4, 2);
            HitTarget[] aims = Aim((head, new Body(X + 2, Y, 1, 1)), (leg, new Body(X + 1, Y, 1, 1)));
            CollectionAssert.AreEqual(Enumerable.Repeat(leg, 6).Concat(Enumerable.Repeat(default(HitTarget), 4)), aims);
            var throwNow = new DropThrow(Blow(Enumerable.Range(0, 10).Select(i => i % 2 == 0 ? leg : head).ToArray()));
            var here = new Body(X + 1, Y, 1, 2);
            Assert.AreEqual(6, Fly(throwNow, (head, here), (leg, here)).Count);
        }

        [Test]
        public void ABossAndItsBossPartAreTwoTargets()
        {
            (WeaponHost host, Bag bag) = Armed();
            host.Use(Blow(), bag, Thrower, Thrown, out _);

            for (int piece = 0; piece < 10; piece++)
                Assert.AreEqual(HitRefusal.None, Hit(host, 1, piece, piece % 2 == 0 ? HitTarget.Boss(3) : HitTarget.BossPart(3)).Refusal);
        }

        [TestCase(12.9f, 1, HitRefusal.None)]
        [TestCase(13.1f, 1, HitRefusal.TooFar)]
        [TestCase(6.3f, 0, HitRefusal.None)]
        [TestCase(6.5f, 0, HitRefusal.TooFar)]
        public void AHitIsAsFarAsADropCanBeAndItsTargetCanRun(float near, double after, HitRefusal expected)
        {
            (WeaponHost host, Bag bag) = Armed();
            host.Use(Blow(), bag, Thrower, Thrown, out _);

            Assert.AreEqual(expected, Hit(host, 1, 0, HitTarget.Mob(1), near, after).Refusal);
        }

        [Test]
        public void TwoThrowsAtTheSameMomentFromAnotherThingBothHit()
        {
            (WeaponHost host, Bag bag) = Armed(ItemKind.StrayHand);

            for (int use = 1; use <= 2; use++)
            {
                Assert.AreEqual(HitRefusal.None, host.Use(Blow(use: use, held: ItemKind.StrayHand), bag, Thrower, Thrown, out Blow accepted));
                Assert.AreEqual(10, new DropThrow(accepted).Drops.Count);
                for (int piece = 0; piece < 6; piece++)
                {
                    HitAnswer answer = Hit(host, use, piece, HitTarget.Mob(1));
                    Assert.AreEqual((HitRefusal.None, 5, piece == 0 ? 1 : 0), (answer.Refusal, answer.Damage, answer.Light));
                }
            }
        }

        [Test]
        public void TheTargetsArePassedOnForThisWeaponOnly()
        {
            (WeaponHost host, Bag bag) = Armed();
            HitTarget[] aims = Aim(Mob(1, 33), Mob(2, 34));

            host.Use(Blow(aims), bag, Thrower, Thrown, out Blow drops);
            host.Use(new Blow(1, 2, ItemKind.StrayHand, ItemKind.StrayHand, X, Y, 1, 0, Thrown, aims: aims), bag, Thrower, Thrown, out Blow swing);

            CollectionAssert.AreEqual(aims, drops.Aims);
            Assert.IsEmpty(swing.Aims);
        }
    }

    public sealed partial class WorldMessagesTests
    {
        [Test]
        public void AThrowOfTenDropsIsSeenByFriendsWithItsTargetsAndGivesOneLight()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.TenDrops)), friend = Joined(2, 158.5f), wick = JoinedHere(3, 157.5f, With());
            int near = Dummy(163), far = Dummy(165);
            var seen = new List<Blow>();
            friend.Guest.WeaponUsed += seen.Add;
            wick.Guest.WeaponUsed += seen.Add;
            int light = 0;
            host.LightWon += (player, much) => light += much;
            Fight(1);
            (HitTarget, Body)[] Seen() => reed.Guest.Mobs.Select(one => (HitTarget.Mob(one.Key),
                new Body(one.Value.X, one.Value.Y, Mob.Of(one.Value.Kind).Width, Mob.Of(one.Value.Kind).Height))).ToArray();
            HitTarget[] aims = TenDrops.Aim(truth, reed.Body.X, reed.Body.Y, 1, 0, Seen());
            var blow = new Blow(1, ++lastUse, ItemKind.TenDrops, ItemKind.TenDrops, reed.Body.X, reed.Body.Y, 1, 0, now, aims: aims);
            reed.Guest.Use(blow, reed.Body);
            var drops = new DropThrow(blow);
            Fight(2, () =>
            {
                foreach (WeaponHit hit in drops.FlyTo(truth, now, Seen()))
                    reed.Guest.Hit(hit, now, reed.Body);
            });

            Assert.AreEqual((60_000 - 25, 60_000 - 25, 1), (Mobs[near].Health, Mobs[far].Health, light));
            Assert.AreEqual(2, seen.Count);
            foreach (Blow one in seen)
            {
                CollectionAssert.AreEqual(aims, one.Aims);
                Assert.AreEqual(All(blow), All(one));
            }
        }

        [Test]
        public void ThoseThatFollowNobodyAreSentTooAndMoreThanTenAreCutOff()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.TenDrops)), friend = Joined(2, 158.5f);
            var seen = new List<Blow>();
            friend.Guest.WeaponUsed += seen.Add;
            void Throw(HitTarget[] aims) => reed.Guest.Use(new Blow(1, ++lastUse, ItemKind.TenDrops, ItemKind.TenDrops, 160.5f, Ground + 0.4f, 1, 0, now, aims: aims), reed.Body);
            HitTarget[] one = { HitTarget.Boss(5), default, HitTarget.BossPart(5) };
            Throw(new HitTarget[11]);
            Fight(1);
            Assert.AreEqual(10, seen.Single().Aims.Count);
            seen.Clear();
            Throw(one);
            Fight(1);
            CollectionAssert.AreEqual(one, seen.Single().Aims);
        }
    }
}
