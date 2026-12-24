using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The Host's answer to a throw, a bat and a stone's hit: docs/sandbox/first-weapons.md, section 7.</summary>
    public sealed class StoneHostTests
    {
        private const int Anna = 1, Ben = 2, Dummy = 7;

        private WeaponHost host;
        private World world;
        private Bag bag;
        private int uses;
        private double now;

        [SetUp]
        public void AnnaHasThrown()
        {
            host = new WeaponHost();
            world = new World(60, 20);
            for (int x = 0; x < 60; x++)
                world[new Spot(x, 0)] = new Block(BlockKind.Stone);
            bag = new Bag();
            bag.Put(1, new Stack(ItemKind.StrayHand, 1));
            bag.Put(2, new Stack(ItemKind.NineSkips, 1));
            bag.Put(3, new Stack(ItemKind.Springbow, 1));
            uses = 0;
            now = 100;
            Assert.AreEqual(HitRefusal.None, Use(Anna, ItemKind.NineSkips, 2f));
        }

        private HitRefusal Use(int player, ItemKind weapon, float x, float y = 2f, float dirX = 1f) =>
            host.Use(new Blow(player, ++uses, weapon, weapon, x, y, dirX, 0, now), bag, new Body(x, y, 0.8f, 1.8f), now, out _);

        private SkipStone Stone => host.StoneOf(Anna, 1);

        private StoneState Now => Stone.At(world, now);

        // The use of this player that has just been made bats the stone where it is now; it flies on 0.1 s later.
        private HitRefusal Bat(int player, int use, int flight, float dirX = -1f, int? skips = null, float off = 0f)
        {
            StoneState state = Now;
            now += SkipStone.Held;
            return host.Bat(player, use, Anna, 1, flight, state.X + off, state.Y, dirX, 0f, false, now, skips ?? state.Skips,
                world, now, out _);
        }

        // A swing of this player, standing where the stone is.
        private int Swing(int player)
        {
            Assert.AreEqual(HitRefusal.None, Use(player, ItemKind.StrayHand, Now.X));
            return uses;
        }

        private HitAnswer HitStone(int player, int flight, int enemy = Dummy, float above = 0f, double? at = null)
        {
            StoneState state = Stone.At(world, at ?? now);
            return host.HitStone(player, Anna, 1, flight, enemy, new Body(state.X, state.Y + above, 0.8f, 1.8f), at ?? now,
                world, now);
        }

        [Test]
        public void AThrowPutsAStoneInTheHostsAir()
        {
            Assert.AreEqual((0, Anna, 14f), (Stone.Flight, Stone.Owner, Stone.Speed));
            Assert.IsNull(host.StoneOf(Anna, 9));
            Assert.AreEqual(HitRefusal.UnknownUse, host.Hit(Anna, 1, Dummy, new Body(3, 2, 1, 1), now).Refusal,
                "A stone's hits are told with their flight.");
        }

        [Test]
        public void AFriendBatsItAndItIsTheirs()
        {
            now += 0.4;

            Assert.AreEqual(HitRefusal.None, Bat(Ben, Swing(Ben), 0));

            Assert.AreEqual((1, Ben, 17.5f), (Stone.Flight, Stone.Owner, Stone.Speed));
        }

        [Test]
        public void OfTwoBatsForOneFlightTheFirstCounts()
        {
            now += 0.4;
            int ben = Swing(Ben), cara = Swing(3);
            double then = now;
            Assert.AreEqual(HitRefusal.None, Bat(Ben, ben, 0));
            now = then;

            Assert.AreEqual(HitRefusal.TooLate, Bat(3, cara, 0, dirX: 1f));

            Assert.AreEqual((1, Ben), (Stone.Flight, Stone.Owner));
        }

        [Test]
        public void OneUseBatsAStoneOnce()
        {
            now += 0.4;
            int ben = Swing(Ben);
            Bat(Ben, ben, 0);

            Assert.AreEqual(HitRefusal.AlreadyHit, Bat(Ben, ben, 1));
        }

        [Test]
        public void YourOwnStoneOnlyOnceSomethingHasTurnedIt()
        {
            now += 0.4;
            int anna = Swing(Anna);
            double then = now;
            Assert.AreEqual(HitRefusal.NotTurned, Bat(Anna, anna, 0));

            world[new Spot(9, 1)] = new Block(BlockKind.Stone);
            now = then + 0.3;
            Assert.IsTrue(Now.Turned);
            Assert.AreEqual(HitRefusal.None, Bat(Anna, Swing(Anna), 0, dirX: 1f));

            // And after it again only once it has been turned again.
            now += 0.01;
            Assert.AreEqual(HitRefusal.NotTurned, Bat(Anna, Swing(Anna), 1));
        }

        [Test]
        public void OnlyAKnownUseThatCountedBats()
        {
            now += 0.4;
            Assert.AreEqual(HitRefusal.UnknownUse, Bat(Ben, 99, 0));

            int stopped = Swing(Ben);
            host.Stopped(Ben, stopped);
            Assert.AreEqual(HitRefusal.UnknownUse, Bat(Ben, stopped, 0));

            bag.Put(1, default);
            Assert.AreEqual(HitRefusal.NotCarried, Use(Ben, ItemKind.StrayHand, Now.X));
            Assert.AreEqual(HitRefusal.NotCarried, Bat(Ben, uses, 0));
            Assert.AreEqual(HitRefusal.NothingThere, host.Bat(Ben, uses, Anna, 9, 0, 0, 0, 1, 0, false, now, 0, world, now, out _));
        }

        [Test]
        public void AShotBatsFromFarOff()
        {
            now += 0.4;
            // A shot goes its own way: one that leaves the stone behind does not bat it.
            double then = now;
            Assert.AreEqual(HitRefusal.None, Use(3, ItemKind.Springbow, Now.X + 3, Now.Y));
            Assert.AreEqual(HitRefusal.TooFar, Bat(3, uses, 0));
            now = then;

            // From 6 Blocks ahead of the stone, shot back at it.
            Assert.AreEqual(HitRefusal.None, Use(Ben, ItemKind.Springbow, Now.X + 6, Now.Y, dirX: -1));
            int shot = uses;
            now += 0.2;

            Assert.AreEqual(HitRefusal.None, Bat(Ben, shot, 0));
        }

        [Test]
        public void ABatMoreThan1SecondLateIsRefused()
        {
            now += 0.4;
            int ben = Swing(Ben);
            StoneState state = Now;
            double leaves = now + SkipStone.Held;

            now = leaves + 1.01;
            Assert.AreEqual(HitRefusal.TooLate,
                host.Bat(Ben, ben, Anna, 1, 0, state.X, state.Y, -1, 0, false, leaves, state.Skips, world, now, out _));
            now = leaves + 0.99;
            Assert.AreEqual(HitRefusal.None,
                host.Bat(Ben, ben, Anna, 1, 0, state.X, state.Y, -1, 0, false, leaves, state.Skips, world, now, out _));
        }

        [Test]
        public void ABatFarFromTheStoneOrTheBatterIsRefused()
        {
            now += 0.4;
            double then = now;
            Assert.AreEqual(HitRefusal.TooFar, Bat(Ben, Swing(Ben), 0, off: 2.6f));

            now = then;
            Assert.AreEqual(HitRefusal.None, Use(Ben, ItemKind.StrayHand, Now.X + 4.2f));
            Assert.AreEqual(HitRefusal.TooFar, Bat(Ben, uses, 0));
        }

        [Test]
        public void AStoneBatsNoStone()
        {
            now += 0.4;
            Assert.AreEqual(HitRefusal.None, Use(Ben, ItemKind.NineSkips, Now.X));

            Assert.AreEqual(HitRefusal.UnknownUse, Bat(Ben, uses, 0));
        }

        [Test]
        public void WhoLeavesTakesTheirStoneAlong()
        {
            host.Forget(Anna);

            Assert.IsNull(Stone);
        }

        [Test]
        public void AStoneThatBrokeCanNotBeBatted()
        {
            now += 2.5;

            Assert.AreEqual(HitRefusal.NothingThere, Bat(Ben, Swing(Ben), 0));
        }

        [TestCase(1, 1)]
        [TestCase(-1, -1)]
        [TestCase(2, 0)]
        [TestCase(-2, 0)]
        public void TheBattersCountStandsIfItIsWithin1(int off, int stands)
        {
            now += 0.5;
            int ben = Swing(Ben);
            int hosts = Now.Skips;

            Bat(Ben, ben, 0, skips: hosts + off);

            Assert.AreEqual(hosts + stands, Now.Skips);
        }

        [Test]
        public void AStoneHitsEachOnceForEachFlightAndGivesOneLightForEach()
        {
            now += 0.5;
            HitAnswer first = HitStone(Anna, 0), other = HitStone(Anna, 0, Dummy + 1);
            Assert.AreEqual((HitRefusal.None, 4 + 2 * Now.Skips, 1), (first.Refusal, first.Damage, first.Light));
            Assert.AreEqual((HitRefusal.None, 0), (other.Refusal, other.Light));
            Assert.AreEqual(HitRefusal.AlreadyHit, HitStone(Anna, 0).Refusal);

            Bat(Ben, Swing(Ben), 0);
            now += 0.1;
            HitAnswer again = HitStone(Ben, 1);

            Assert.AreEqual((HitRefusal.None, 4 + 2 * Now.Skips, 1), (again.Refusal, again.Damage, again.Light));
        }

        [Test]
        public void AHitOfAnOldFlightCountsOnlyIfItHappenedBeforeTheBat()
        {
            now += 0.5;
            double before = now - 0.1;
            Bat(Ben, Swing(Ben), 0);
            now += 0.1;

            Assert.AreEqual(HitRefusal.TooLate, HitStone(Anna, 0, at: now - 0.15).Refusal);
            Assert.AreEqual(HitRefusal.None, HitStone(Anna, 0, at: before).Refusal);
        }

        [Test]
        public void AStoneThatHasEndedHitsNothingMore()
        {
            // It breaks at its ninth skip, about 1.8 s after the throw.
            Stone.FlyTo(world, now + 10);
            double ends = Stone.EndsAt;
            Assert.Less(ends, now + 2);
            now = ends;
            Assert.AreEqual(HitRefusal.None, HitStone(Anna, 0).Refusal, "As it breaks.");

            now = ends + 0.5;
            Assert.AreEqual(HitRefusal.TooLate, HitStone(Anna, 0, Dummy + 1, at: now).Refusal);
        }

        [Test]
        public void AHitIsLookedForOnlyNearItsTime()
        {
            // The target is where the stone was 0.1 s after the throw; the hit is told as 0.9 s later.
            StoneState early = Stone.At(world, 100.1);
            now = 101;

            Assert.AreEqual(HitRefusal.TooFar,
                host.HitStone(Anna, Anna, 1, 0, Dummy, new Body(early.X, early.Y, 0.8f, 1.8f), now, world, now).Refusal);
        }

        [Test]
        public void AHitTakesTheSkipsTheStoneHadWhereItPassedNeverMore()
        {
            // It passes the target at 0.1 s, before its first skip; the hit is told after that skip.
            StoneState early = Stone.At(world, 100.1);
            now = 100.35;
            Assert.Greater(Now.Skips, 0);

            HitAnswer hit = host.HitStone(Anna, Anna, 1, 0, Dummy, new Body(early.X, early.Y, 0.8f, 1.8f), now, world, now);

            Assert.AreEqual((HitRefusal.None, 4), (hit.Refusal, hit.Damage));
        }

        [Test]
        public void NorMoreThanItHadAtTheTimeTold()
        {
            // Told as before its first skip, about a target that it reaches only just after it.
            StoneState later = Stone.At(world, 100.25);
            now = 100.2;

            HitAnswer hit = host.HitStone(Anna, Anna, 1, 0, Dummy, new Body(later.X, later.Y, 0.8f, 1.8f), 100.17, world, now);

            Assert.AreEqual((HitRefusal.None, 4), (hit.Refusal, hit.Damage));
        }

        [Test]
        public void OldStonesAreClearedWithoutANewThrow()
        {
            now += 31;

            Use(Ben, ItemKind.StrayHand, 5f);

            Assert.IsNull(Stone);
        }

        [Test]
        public void WhatTheHostAcceptedOfABatMakesTheSameStoneElsewhere()
        {
            var copy = new SkipStone(new Blow(Anna, 1, ItemKind.NineSkips, ItemKind.NineSkips, 2f, 2f, 1, 0, 100));
            now += 0.4;
            int ben = Swing(Ben);
            StoneState state = Now;
            now += SkipStone.Held;

            // A count of skips far from the Host's own, and a direction that is not yet of length 1.
            Assert.AreEqual(HitRefusal.None, host.Bat(Ben, ben, Anna, 1, 0, state.X, state.Y, -3f, 0f, true, now,
                state.Skips + 5, world, now, out StoneBat accepted));

            Assert.AreEqual((Ben, -1f, 0f, true), (accepted.Player, accepted.DirX, accepted.DirY, accepted.FacesLeft));
            copy.Bat(world, accepted.Player, accepted.X, accepted.Y, accepted.DirX, accepted.DirY, accepted.FacesLeft,
                accepted.Leaves, accepted.Skips);
            StoneState there = copy.At(world, now + 0.4), here = Stone.At(world, now + 0.4);
            Assert.AreEqual((here.X, here.Y, here.Skips), (there.X, there.Y, there.Skips));
        }

        [Test]
        public void OnlyWhoTouchedItLastTellsItsHits()
        {
            now += 0.5;

            Assert.AreEqual(HitRefusal.UnknownUse, HitStone(Ben, 0).Refusal);
            Assert.AreEqual(HitRefusal.UnknownUse, HitStone(Anna, 1).Refusal);
            Assert.AreEqual(HitRefusal.UnknownUse, host.HitStone(Anna, Anna, 9, 0, Dummy, new Body(5, 2, 1, 1), now, world, now).Refusal);
        }

        [Test]
        public void AHitFarFromTheFlightIsRefused()
        {
            now += 0.5;

            // Its side is 2.75 from the line of flight at the most: the stone's 0.25 and 2.5 besides.
            Assert.AreEqual(HitRefusal.TooLate, HitStone(Anna, 0, Dummy + 2, at: now - 1.2).Refusal, "Told too late.");
            Assert.AreEqual(HitRefusal.None, HitStone(Anna, 0, above: 3.4f).Refusal);
            Assert.AreEqual(HitRefusal.TooFar, HitStone(Anna, 0, Dummy + 1, above: 3.9f).Refusal);
        }

        // Anna is the Host's own player, so nothing of theirs is late. Ben is a Guest: 75 ms each way, and one message in
        // fifty comes 45 ms later still. Both bat the stone whenever their own copy of it is near them, and tell of a hit
        // on a Mob in the middle, twice each time.
        [Test]
        public void ARallyOf20BatsOverABadConnectionDoublesNothing()
        {
            var random = new Random(4);
            var wire = new List<(double At, Action Arrives)>();
            var copy = new SkipStone(new Blow(Anna, 1, ItemKind.NineSkips, ItemKind.NineSkips, 2f, 2f, 1, 0, 100));
            var hits = new HashSet<int>();
            var refused = new List<HitRefusal>();
            int bats = 0, counted = 0, annaWaits = 0, benWaits = 0;
            double late = 0;

            void Send(double from, Action arrives)
            {
                late = Math.Max(late, from + 0.075 + (random.Next(50) == 0 ? 0.045 : 0));
                wire.Add((late, arrives));
            }

            // What a PC does when its stone is near its player: swing, and tell the Host of swing and bat.
            void Try(int player, SkipStone stone, double time, float at, float dirX, ref int waits)
            {
                StoneState state = stone.At(world, time);
                if (bats >= 20 || stone.Owner == player || Math.Abs(state.X - at) > 1f || waits == stone.Flight + 1
                    || time >= stone.EndsAt || time < stone.LeftAt(stone.Flight))
                    return;
                waits = stone.Flight + 1;
                int flight = stone.Flight, use = ++uses, skips = state.Skips;
                double leaves = time + SkipStone.Held;
                void Tell()
                {
                    host.Use(new Blow(player, use, ItemKind.StrayHand, ItemKind.StrayHand, at, 2, dirX, 0, time), bag,
                        new Body(at, 2, 0.8f, 1.8f), now, out _);
                    HitRefusal answer = host.Bat(player, use, Anna, 1, flight, state.X, state.Y, dirX, 0.25f, false, leaves,
                        skips, world, now, out _);
                    if (answer != HitRefusal.None)
                    {
                        refused.Add(answer);
                        return;
                    }
                    bats++;
                    // Everybody hears of it: the Guest later.
                    void Apply() => copy.Bat(world, player, state.X, state.Y, dirX, 0.25f, false, leaves, skips);
                    if (player == Anna)
                        Send(now, Apply);
                    else
                        Apply();
                }
                if (player == Anna)
                    wire.Add((leaves, Tell));
                else
                    Send(leaves, Tell);
            }

            // The Mob in the middle, hit by the flight's owner, and told twice.
            void Strike(int player, SkipStone stone, double time)
            {
                StoneState state = stone.At(world, time);
                if (stone.Owner != player || Math.Abs(state.X - 9f) > 0.2f)
                    return;
                int flight = stone.Flight;
                void Tell()
                {
                    for (int twice = 0; twice < 2; twice++)
                        if (host.HitStone(player, Anna, 1, flight, Dummy, new Body(state.X, state.Y, 0.8f, 1.8f), time, world, now)
                            .Refusal == HitRefusal.None)
                        {
                            counted++;
                            Assert.IsTrue(hits.Add(flight), $"Flight {flight} hit the Mob twice.");
                        }
                }
                if (player == Anna)
                    wire.Add((time, Tell));
                else
                    Send(time, Tell);
            }

            for (int step = 0; step < 1500; step++)
            {
                double time = 100 + step * 0.01;
                foreach ((double At, Action Arrives) message in wire.Where(one => one.At <= time).OrderBy(one => one.At).ToArray())
                {
                    wire.Remove(message);
                    now = message.At;
                    message.Arrives();
                }
                if (Stone == null || time >= Stone.EndsAt)
                    continue;
                Stone.FlyTo(world, time);
                Try(Anna, Stone, time, 4f, 1f, ref annaWaits);
                Try(Ben, copy, time, 14f, -1f, ref benWaits);
                Strike(Anna, Stone, time);
                Strike(Ben, copy, time);
            }

            Assert.AreEqual(20, bats);
            Assert.AreEqual(20, Stone.Flight, "Each bat that counted made one flight, and there is one stone.");
            CollectionAssert.IsEmpty(refused);
            Assert.Greater(counted, 10);
        }
    }
}
