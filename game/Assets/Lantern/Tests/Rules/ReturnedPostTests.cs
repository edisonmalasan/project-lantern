using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Returned Post: its numbers, whom a shot follows, how it flies and what the Host allows (#96, docs/sandbox/ticket-postman.md, section 5).</summary>
    public sealed class ReturnedPostTests
    {
        private const double Fired = 100;
        private static readonly HitTarget It = HitTarget.Mob(7), Other = HitTarget.Mob(8);

        private World world;
        private HitMarks marks;
        private ShotWays ways;

        [SetUp]
        public void AnEmptyWorld()
        {
            world = new World(100, 60);
            marks = new HitMarks();
            ways = new ShotWays();
        }

        private void Wall(int x, int from, int to)
        {
            for (int y = from; y <= to; y++)
                world[new Spot(x, y)] = new Block(BlockKind.Stone);
        }

        // The way leads up over the first wall, down between the two and under the second.
        private void TwoCorners()
        {
            Wall(22, 0, 21);
            Wall(24, 21, 59);
        }

        private static Blow Throw(float dirX, float dirY = 0, ItemKind weapon = ItemKind.ReturnedPost, float x = 20.5f, float y = 20.5f, int player = 1,
            int use = 1, bool isBig = false, params HitTarget[] aims) =>
            new Blow(player, use, weapon, weapon, x, y, dirX, dirY, Fired, Weapon.Find(weapon).Strengths, isBig: isBig, aims: aims);

        private static (HitTarget, Body)[] Seen(float x, float y = 20.5f) => new[] { (It, new Body(x, y, 0.8f, 0.8f)) };

        // In steps of the game, to its end.
        private Shot Fly(Blow blow, Func<double, IReadOnlyList<(HitTarget, Body)>> seen, Action<Shot> eachStep = null)
        {
            var shot = new Shot(blow);
            for (int step = 1; step <= 300 && !shot.Gone; step++)
            {
                shot.FlyTo(world, step * 0.02, seen(step * 0.02), ways);
                eachStep?.Invoke(shot);
            }
            Assert.IsTrue(shot.Gone, "it ends");
            return shot;
        }

        // ---- The numbers

        [Test]
        public void ItsNumbersAreTheSheets()
        {
            float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);
            string[] row = Sheets.Read("docs/sandbox/weapons-by-step.md").Split('\n').Single(line => line.Contains("| **Returned Post** |"))
                .Trim().Trim('|').Split('|').Select(cell => cell.Trim()).ToArray();
            Weapon post = Weapon.Find(ItemKind.ReturnedPost);
            Assert.AreEqual((HandStyle.Shoot, WeaponClass.Shot, 1), (post.Style, post.Class, post.Strengths));
            Assert.AreEqual((Number(row[3]), 0f, Number(row[5])), ((float)post.Start, (float)post.Hit, (float)post.Rest));
            Assert.AreEqual((Number(row[7]), Number(row[9]), 20f, 0f), ((float)post.Of(1).Damage, post.Of(1).Reach, post.Of(1).Speed, post.Of(1).Falls));
            Assert.AreEqual(0.9, post.Of(1).Life, 1e-6, "It goes as far as that, and no further.");
            StringAssert.Contains("writes the address for 5 s", row[10]);
            StringAssert.Contains("24 Blocks at most", row[10]);
            Assert.AreEqual((5d, 24), (Address.Stays, ShotWays.Farthest));
        }

        [Test]
        public void OnlyTheThreeStraightShotsTurn()
        {
            CollectionAssert.AreEquivalent(new[] { ItemKind.ReturnedPost, ItemKind.Springbow, ItemKind.StayThere },
                Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Where(kind => Weapon.Find(kind)?.Turns == true));
            foreach (ItemKind weapon in new[] { ItemKind.PocketCandle, ItemKind.UnderGlass, ItemKind.PorchLight })
                Assert.IsTrue(new Shot(Throw(1, weapon: weapon, aims: It)).Follows.IsNobody, $"{weapon}");
            Assert.AreEqual(It, new Shot(Throw(1, aims: It)).Follows);
        }

        // ---- The address

        [Test]
        public void AnAddressLastsUntilItsEndAndEachPlayerHasOne()
        {
            marks.Write(It, 1, 105);
            marks.Write(It, 2, 106);
            Assert.AreEqual((true, false, true), (marks.IsAddressedBy(It, 1, 104.9), marks.IsAddressedBy(It, 1, 105), marks.IsAddressed(It, 105.9)));
            Assert.IsFalse(marks.IsAddressed(It, 106));
            marks.Write(It, 1, 107);
            Assert.AreEqual(2, marks.AddressesOn(It).Count, "written again, not twice");
            marks.Write(Other, 1, 108);
            Assert.AreEqual((false, true, true), (marks.IsAddressedBy(It, 1, 104), marks.IsAddressedBy(It, 2, 104), marks.IsAddressedBy(Other, 1, 104)));
            marks.Falls(1);
            Assert.IsTrue(marks.IsAddressedBy(Other, 1, 104), "a fall takes only counts");
            marks.Forget(1);
            Assert.IsEmpty(marks.AddressesOn(Other));
            marks.Gone(It);
            Assert.IsEmpty(marks.AddressesOn(It));
        }

        // ---- Whom it follows

        // Each time as if it had not searched for a while.
        private HitTarget[] Aims(Blow blow, params (HitTarget, Body)[] seen) => new ShotWays().Aim(world, marks, blow, seen).Aims.ToArray();

        [TestCase(23.9f, true)]
        [TestCase(24f, true)]
        [TestCase(25f, false)]
        public void AWayOf24BlocksIsTheLongest(float away, bool follows)
        {
            marks.Write(It, 1, 105);
            CollectionAssert.AreEqual(follows ? new[] { It } : new HitTarget[0], Aims(Throw(-1), Seen(20.5f + away)));
        }

        [Test]
        public void AStraightSlantingWayOf20With28StepsCounts()
        {
            marks.Write(It, 1, 105);
            CollectionAssert.AreEqual(new[] { It }, Aims(Throw(1), Seen(34.5f, 34.5f)));
            // One Block between them, and it is 28 steps.
            world[new Spot(27, 27)] = new Block(BlockKind.Stone);
            CollectionAssert.IsEmpty(Aims(Throw(1), Seen(34.5f, 34.5f)));
        }

        [Test]
        public void RoundCornersTheStepsCount()
        {
            marks.Write(It, 1, 105);
            Wall(22, 0, 21);
            // 2 up, 20 along and 2 down.
            CollectionAssert.AreEqual(new[] { It }, Aims(Throw(1), Seen(40.5f)));
            CollectionAssert.IsEmpty(Aims(Throw(1), Seen(42.5f)));
            Wall(22, 22, 59);
            CollectionAssert.IsEmpty(Aims(Throw(1), Seen(26.5f)), "shut in");
        }

        [Test]
        public void TheOwnAddressComesFirstAndThenTheNearestOfTheFriends()
        {
            var seen = new[] { (It, new Body(30.5f, 20.5f, 0.8f, 0.8f)), (Other, new Body(25.5f, 20.5f, 0.8f, 0.8f)) };
            CollectionAssert.IsEmpty(Aims(Throw(1), seen), "nobody has one");
            marks.Write(It, 2, 105);
            marks.Write(Other, 3, 105);
            CollectionAssert.AreEqual(new[] { Other }, Aims(Throw(1), seen));
            CollectionAssert.AreEqual(new[] { It }, Aims(Throw(1), seen.Take(1).ToArray()), "of what this PC sees");
            marks.Write(It, 1, 105);
            CollectionAssert.AreEqual(new[] { It }, Aims(Throw(1), seen));
            marks.Write(It, 1, Fired);
            CollectionAssert.AreEqual(new[] { It }, Aims(Throw(1), seen.Take(1).ToArray()), "the friend's still counts there");
            CollectionAssert.AreEqual(new[] { Other }, Aims(Throw(1), seen), "the own one is over");
            CollectionAssert.IsEmpty(Aims(Throw(1, weapon: ItemKind.PocketCandle), seen));
        }

        [Test]
        public void OfTheFriendsItIsTheWayThatCountsAndNotHowNearItIs()
        {
            Wall(22, 0, 24);
            var seen = new[] { (It, new Body(23.5f, 20.5f, 0.8f, 0.8f)), (Other, new Body(10.5f, 20.5f, 0.8f, 0.8f)) };
            marks.Write(It, 2, 105);
            marks.Write(Other, 3, 105);
            CollectionAssert.AreEqual(new[] { Other }, Aims(Throw(1), seen), "10 are fewer than 13 round the wall");
        }

        // ---- How it flies

        [Test]
        public void ItLeavesAsAimedAndThenComesBackRoundTwoCorners()
        {
            TwoCorners();
            float furthest = 99;
            Shot shot = Fly(Throw(-1, aims: It), at => Seen(26.5f), one =>
            {
                furthest = Math.Min(furthest, one.X);
                if (one.Age <= 0.1)
                    Assert.AreEqual(20.5 - 20 * one.Age, one.X, 1e-3);
            });
            Assert.AreEqual(18.5f, furthest, 1e-3f, "0.1 s over the shoulder");
            Assert.AreEqual(It, shot.Struck);
            Assert.IsNull(shot.Stuck);
        }

        [TestCase(20f, true)]
        [TestCase(24f, false)]
        public void ItIsGoneAfter24BlocksTrulyFlown(float away, bool hits)
        {
            Shot shot = Fly(Throw(-1, aims: It), at => Seen(20.5f + away));
            Assert.AreEqual(hits, shot.Struck.HasValue);
            // 2 away and 22 back, up to the edge of its target.
            Assert.AreEqual(hits ? 23.35 : 24, shot.Flown, hits ? 0.4 : 1e-3);
            Assert.AreEqual(hits ? 1.17 : 1.2, shot.Age, 0.03);
        }

        [Test]
        public void WhileItFollowsItDoesNotFallAndItsEndIsAnother()
        {
            Shot shot = Fly(Throw(1, weapon: ItemKind.Springbow, aims: It), at => Seen(44f), one => Assert.AreEqual(20.5f, one.Y));
            Assert.AreEqual(It, shot.Struck);
            Shot first = Fly(new Blow(1, 1, ItemKind.Springbow, ItemKind.Springbow, 20.5f, 20.5f, 1, 0, Fired, 1, aims: new[] { It }), at => Seen(40f));
            Assert.AreEqual(It, first.Struck, "10 Blocks are its reach else");
        }

        [Test]
        public void ItKeepsTheSpeedThatTheThreadGave()
        {
            var fast = new Blow(1, 1, ItemKind.Springbow, ItemKind.Springbow, 20.5f, 20.5f, -1, 0, Fired, 3, aims: new[] { It }, movesX: -22);
            Shot shot = Fly(fast, at => Seen(30.5f));
            Assert.AreEqual(It, shot.Struck);
            // 4.5 on and 14.5 back, up to the edge of its target.
            Assert.AreEqual(18.35 / 45, shot.Age, 0.03);
        }

        [Test]
        public void ItPassesEverybodyElse()
        {
            Shot shot = Fly(Throw(1, aims: It), at => new[] { (Other, new Body(25f, 20.5f, 2, 2)), (It, new Body(30f, 20.5f, 0.8f, 0.8f)) },
                one => Assert.IsFalse(one.Strikes(new Body(one.X, one.Y, 2, 2)), "nobody hears it from there"));
            Assert.AreEqual(It, shot.Struck);
        }

        [Test]
        public void ItSaysWhichPartItHit()
        {
            HitTarget leg = HitTarget.Mob(7, 1);
            Shot shot = Fly(Throw(1, aims: It), at => new[] { (It, new Body(30f, 24f, 0.5f, 0.5f)), (leg, new Body(27f, 22.5f, 1, 3)) });
            Assert.AreEqual(leg, shot.Struck);
        }

        [Test]
        public void WhenItsTargetIsGoneItIsOverAndHitsNobody()
        {
            var others = new[] { (Other, new Body(26f, 20.5f, 1, 1)) };
            Shot shot = Fly(Throw(1, aims: It), at => at < 0.15 ? Seen(30f).Concat(others).ToArray() : others);
            Assert.IsNull(shot.Struck);
            Assert.IsNull(shot.Stuck);
            Assert.AreEqual(0.14, shot.Age, 1e-6);
        }

        [Test]
        public void WithoutAStepItFliesOn()
        {
            Wall(24, 0, 59);
            Shot shot = Fly(Throw(0, 1, aims: It), at => Seen(27.5f));
            Assert.AreEqual(20.5f, shot.X, 1e-3f);
            Assert.AreEqual(44.5f, shot.Y, 1e-3f, "shut in: 24 Blocks up");
        }

        [Test]
        public void ItFindsItsWayAgainWhenItsTargetComesNear()
        {
            Wall(24, 0, 59);
            Shot shot = Fly(Throw(0, 1, aims: It), at => Seen(at < 0.3 ? 27.5f : 21.5f, 20.5f));
            Assert.AreEqual(It, shot.Struck);
        }

        // It has searched a moment ago, and for a tenth of a second it does not again.
        [Test]
        public void ABlockPutIntoItsWayBetweenTwoSearchesEndsIt()
        {
            Wall(22, 0, 21);
            Wall(22, 23, 59);
            bool isShut = false;
            Shot shot = Fly(Throw(0, 1, aims: It), at => Seen(27.5f, 20.5f), one =>
            {
                if (isShut || one.X < 20.9f || one.Y < 22)
                    return;
                isShut = true;
                Wall(22, 22, 22);
            });
            Assert.IsTrue(isShut);
            Assert.AreEqual(new Spot(22, 22), shot.Stuck?.Spot);
            Assert.Less(shot.Age, 0.2, "it did not turn back first");
            Assert.IsNull(shot.Struck);
        }

        [Test]
        public void AWallThatOpensLetsItThrough()
        {
            Wall(24, 0, 59);
            Shot shot = Fly(Throw(-1, aims: It), at => Seen(27.5f), one =>
            {
                if (one.Age > 0.2)
                    // Not in the line to it: only a new search finds this.
                    world[new Spot(24, 23)] = default;
            });
            Assert.AreEqual(It, shot.Struck);
        }

        // No corner stops it, wherever it starts and however it is thrown.
        [Test]
        public void ItCutsNoCorner([Range(1, 10)] int seed)
        {
            var random = new Random(seed);
            int thrown = 0;
            for (int round = 0; round < 500; round++)
            {
                AnEmptyWorld();
                marks.Write(It, 1, 105);
                for (int x = 10; x < 45; x++)
                    for (int y = 8; y < 35; y++)
                        if (random.Next(6) == 0)
                            world[new Spot(x, y)] = new Block(BlockKind.Stone);
                float X() => 14 + 26 * (float)random.NextDouble();
                float Y() => 12 + 18 * (float)random.NextDouble();
                float fromX = X(), fromY = Y(), toX = X(), toY = Y();
                if (IsIn(fromX, fromY) || IsIn(toX, toY))
                    continue;
                double angle = random.NextDouble() * 2 * Math.PI;
                Blow blow = ways.Aim(world, marks, Throw((float)Math.Cos(angle), (float)Math.Sin(angle), x: fromX, y: fromY), Seen(toX, toY));
                if (blow.Aims.Count == 0)
                    continue;
                bool hasWay = false;
                Shot shot = Fly(blow, at => Seen(toX, toY), one =>
                {
                    if (!one.Gone && Math.Abs(one.Age - 0.1) < 1e-6)
                        hasWay = ways.Aim(world, marks, Throw(1, x: one.X, y: one.Y), Seen(toX, toY)).Aims.Count > 0;
                });
                // In its first moment it may fly into anything, or too far away.
                if (!hasWay)
                    continue;
                thrown++;
                Assert.IsNull(shot.Stuck, $"round {round}: from ({fromX}, {fromY}) to ({toX}, {toY}), at ({shot.X}, {shot.Y}) after {shot.Flown}");
                Assert.IsTrue(shot.Struck != null || shot.Flown > 23.99, $"round {round}: it stopped after {shot.Flown}");
            }
            Assert.Greater(thrown, 50);

            bool IsIn(float x, float y) => CellCast.First(world, x, y, x, y, 0.45f, false) != null;
        }

        // ---- The search

        [Test]
        public void FourPlayersWith32ShotsSearchTenTimesASecondForOneTarget()
        {
            Wall(30, 0, 40);
            var air = new ShotsInTheAir();
            int use = 0;
            for (int step = 0; step <= 100; step++)
            {
                double now = Fired + step * 0.02;
                // It runs, through a new Spot every step or two, behind the wall.
                var seen = Seen(33.5f + step % 20 * 0.7f, 30.5f);
                for (int player = 1; step % 10 == 0 && player <= 4; player++)
                    air.Add(new Shot(new Blow(player, ++use, ItemKind.ReturnedPost, ItemKind.ReturnedPost, 25.5f, 5.5f + player, 0, 1, now, aims: new[] { It })));
                air.Advance(world, now, seen);
            }
            Assert.That(air.Flying.Count, Is.InRange(16, 32));
            Assert.That(air.Ways.Searches, Is.InRange(10, 21));
        }

        [Test]
        public void WhereNothingChangesItSearchesOnce()
        {
            TwoCorners();
            Fly(Throw(-1, aims: It), at => Seen(26.5f));
            Assert.AreEqual(1, ways.Searches);
        }

        // ---- Shut doors

        private static WorldObject Door(int x, int y) => new WorldObject(ObjectKind.Door, new Spot(x, y));

        // A wall with a doorway in line with the throw, and higher up a way round it.
        private WorldObjects ADoorway(bool hasAWayRound)
        {
            Wall(27, 0, 19);
            Wall(27, 23, 59);
            if (hasAWayRound)
                world[new Spot(27, 24)] = world[new Spot(27, 25)] = default;
            return new WorldObjects(world);
        }

        [Test]
        public void LettersMeetAShutDoorAndGoRoundItOrNotAtAll([Values] bool hasAWayRound)
        {
            WorldObjects objects = ADoorway(hasAWayRound);
            marks.Write(It, 1, 105);
            var seen = Seen(30.5f);
            CollectionAssert.AreEqual(new[] { It }, ways.Aim(world, marks, Throw(1), seen, objects).Aims);
            objects.Put(Door(27, 20));
            Blow blow = ways.Aim(world, marks, Throw(1), seen, objects);
            Assert.AreEqual(hasAWayRound ? 1 : 0, blow.Aims.Count);
            if (!hasAWayRound)
                return;
            var shot = new Shot(blow);
            for (int step = 1; step <= 300 && !shot.Gone; step++)
                shot.FlyTo(world, step * 0.02, seen, ways, objects);
            Assert.AreEqual((It, (CellHit?)null), (shot.Struck, shot.Stuck));
            Assert.Greater(shot.Flown, 14, "over the door");
        }

        [Test]
        public void LettersMeetADoorThatShutsBeforeThemOnTheWay([Values] bool hasAWayRound)
        {
            WorldObjects objects = ADoorway(hasAWayRound);
            // Behind a second wall, so that they ask for the way.
            Wall(30, 0, 21);
            var air = new ShotsInTheAir();
            var seen = Seen(31.5f);
            air.Add(new Shot(Throw(1, aims: It)));
            var ended = new List<Shot>();
            for (int step = 1; step < 200 && ended.Count == 0; step++)
            {
                if (step == 10)
                {
                    Assert.Less(air.Flying.Single().X, 26);
                    objects.Put(Door(27, 20));
                }
                ended.AddRange(air.Advance(world, Fired + step * 0.02, seen, objects));
            }
            Shot shot = ended.Single();
            Assert.AreEqual(hasAWayRound ? It : (HitTarget?)null, shot.Struck);
            Assert.AreEqual(hasAWayRound, shot.Stuck == null, "it sticks in the door");
            if (!hasAWayRound)
                Assert.Less(shot.X, 27);
        }

        // ---- In the air

        [Test]
        public void TheSameUseTakesThePlaceOfTheFirst()
        {
            var air = new ShotsInTheAir();
            air.Add(new Shot(Throw(1, aims: It)));
            air.Add(new Shot(Throw(1, use: 2, aims: It)));
            air.Add(new Shot(Throw(1, player: 2, aims: It)));
            air.Add(new Shot(Throw(1)));
            CollectionAssert.AreEqual(new[] { (1, 2, false), (2, 1, false), (1, 1, true) },
                air.Flying.Select(one => (one.Blow.Player, one.Blow.Use, one.Follows.IsNobody)));
        }

        [Test]
        public void AShotThatStruckIsAmongTheEndedOnes()
        {
            var air = new ShotsInTheAir();
            air.Add(new Shot(Throw(1, aims: It)));
            var ended = new List<Shot>();
            for (int step = 1; step < 60; step++)
                ended.AddRange(air.Advance(world, Fired + step * 0.02, Seen(26f)));
            Assert.AreEqual(It, ended.Single().Struck);
            Assert.IsEmpty(air.Flying);
        }

        // ---- What the Host allows

        private WeaponHost host;
        private Bag bag;

        private Blow Accepted(Blow said, double now = Fired, ThreadHistory thread = default)
        {
            Assert.AreEqual(HitRefusal.None, host.Use(said, bag, new Body(said.X, said.Y, 0.8f, 1.8f), now, out Blow accepted, thread: thread));
            return accepted;
        }

        private HitRefusal Hit(HitTarget target, float x, double now, int use = 1) =>
            host.Hit(1, new WeaponHit(1, use, target, now), new Body(x, 20.5f, 0.8f, 0.8f), world, now).Refusal;

        [SetUp]
        public void AHost()
        {
            host = new WeaponHost();
            bag = new Bag();
            int place = 1;
            foreach (ItemKind weapon in new[] { ItemKind.ReturnedPost, ItemKind.Springbow, ItemKind.StayThere, ItemKind.PocketCandle })
                bag.Put(place++, new Stack(weapon, 1));
        }

        [TestCase(ItemKind.ReturnedPost, true)]
        [TestCase(ItemKind.Springbow, true)]
        [TestCase(ItemKind.StayThere, true)]
        [TestCase(ItemKind.PocketCandle, false)]
        public void TheAimOfAShotThatTurnsStays(ItemKind weapon, bool stays)
        {
            host.Marks.Write(It, 2, Fired + 5);
            CollectionAssert.AreEqual(stays ? new[] { It } : new HitTarget[0], Accepted(Throw(1, weapon: weapon, aims: It)).Aims);
        }

        [Test]
        public void WithoutAnAddressTheAimGoesAndTheUseCounts()
        {
            CollectionAssert.IsEmpty(Accepted(Throw(1, aims: It)).Aims);
            host.Marks.Write(It, 2, Fired + 5);
            CollectionAssert.IsEmpty(Accepted(Throw(1, use: 2, aims: Other)).Aims);
            CollectionAssert.IsEmpty(Accepted(Throw(1, use: 3, aims: new[] { It, It })).Aims, "one shot follows one");
            CollectionAssert.IsEmpty(Accepted(Throw(1, use: 4, aims: default(HitTarget))).Aims);
            Assert.AreEqual(HitRefusal.None, Hit(Other, 21.5f, Fired, 2), "an ordinary shot");
        }

        // The news of a use is on its way for a while.
        [TestCase(-0.1, true)]
        [TestCase(0, false)]
        public void WhatCountsIsWhetherItHadOneAtTheThrow(double after, bool stays)
        {
            host.Marks.Write(It, 1, Fired - after);
            host.Marks.Passes(Fired + 0.5);
            Assert.AreEqual(stays ? 1 : 0, Accepted(Throw(1, aims: It), Fired + 0.5).Aims.Count);
            host.Marks.Passes(Fired + 1.2);
            Assert.IsEmpty(host.Marks.AddressesOn(It), "not for ever");
        }

        [Test]
        public void OnlyTheNamedOneIsHit()
        {
            host.Marks.Write(It, 1, Fired + 5);
            Accepted(Throw(1, aims: It));
            Assert.AreEqual(HitRefusal.UnknownUse, Hit(Other, 22, Fired + 0.1));
            Assert.AreEqual(HitRefusal.None, Hit(HitTarget.Mob(7, 1), 22, Fired + 0.1), "whichever part of it");
            Assert.AreEqual(HitRefusal.AlreadyHit, Hit(It, 22, Fired + 0.1));
        }

        [Test]
        public void ItHitsNoFurtherThanItCanHaveFlown()
        {
            host.Marks.Write(It, 1, Fired + 5);
            Accepted(Throw(-1, aims: It));
            // 20 a second for 0.5 s and the 0.1 that a clock may be off, and 5 to spare: 17 to its edge.
            Assert.AreEqual(HitRefusal.TooFar, Hit(It, 20.5f + 17.6f, Fired + 0.5));
            Assert.AreEqual(HitRefusal.None, Hit(It, 20.5f + 17.2f, Fired + 0.5), "though it was thrown the other way");
            Accepted(Throw(-1, use: 2, aims: It), Fired);
            Assert.AreEqual(HitRefusal.TooFar, Hit(It, 20.5f + 29.6f, Fired + 3, 2));
            Assert.AreEqual(HitRefusal.None, Hit(It, 20.5f + 29.2f, Fired + 3, 2));
        }

        [Test]
        public void FromAFastThreadItIsJudgedByItsTrueSpeed()
        {
            ThreadEnd hook = ThreadEnd.OnObject(new Spot(3, 14));
            host.Marks.Write(It, 1, Fired + 5);
            var said = new Blow(1, 1, ItemKind.Springbow, ItemKind.Springbow, 20.5f, 20.5f, 1, 0, Fired, 3, aims: new[] { It }, thread: hook, movesX: 22);
            CollectionAssert.AreEqual(new[] { It }, Accepted(said, thread: new ThreadHistory(hook, default, 0)).Aims);
            // 45 a second, not 28 and not 50.
            Assert.AreEqual(HitRefusal.TooFar, Hit(It, 20.5f + 0.4f + 5 + 45 * 0.4f + 0.2f, Fired + 0.3));
            Assert.AreEqual(HitRefusal.None, Hit(It, 20.5f + 0.4f + 5 + 45 * 0.4f - 0.2f, Fired + 0.3));
        }

        [Test]
        public void WhatItPassesItDoesNotTouch()
        {
            host.Marks.Write(It, 1, Fired + 5);
            Accepted(Throw(1, weapon: ItemKind.StayThere, aims: It));
            world[new Spot(23, 20)] = new Block(BlockKind.Stone);
            Assert.AreEqual(HitRefusal.None, host.Use(new Blow(1, 2, ItemKind.PocketCandle, ItemKind.PocketCandle, 20.5f, 20.5f, 1, 0, Fired), bag,
                new Body(20.5f, 20.5f, 0.8f, 1.8f), Fired, out Blow _));
            Assert.IsTrue(host.Flames.Stick(world, 1, new Spot(23, 20), CellSide.Left, Fired));
            Assert.AreEqual(HitRefusal.UnknownUse, host.HitFlame(1, 1, world, new Spot(23, 20), CellSide.Left, Fired + 0.1));
            Assert.AreEqual(HitRefusal.None, host.HitFlame(1, 2, world, new Spot(23, 20), CellSide.Left, Fired + 0.1));
        }
    }
}
