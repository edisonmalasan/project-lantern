using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What everybody hears of Gulps, their bees and a Lucky one's coins (#69).
    public sealed partial class WorldMessagesTests
    {
        private int Gulp(float x, Swallowed inside = Swallowed.Beehive) => Mobs.Add(new MobState(MobKind.Gulp, x, Ground + 0.5f, true, inside));

        private static readonly (float, float)[] Dark = new (float, float)[0];

        [Test]
        public void TheNumbersOfWhatAMobDoesNeverChange()
        {
            Assert.AreEqual("Goes=0 Warns=1 Strikes=2 Rests=3 Flees=4 Frozen=5 Hidden=6 Hops=7 Stamps=8 Thing=9 OnWall=10 Sleeps=11 Bare=12 Flag=13 BuildsUp=14 Spins=15 WoundPot=16 Slides=17 Flies=18 Drops=19 Noose=20 Tight=21 Kicks=22 Blind=23 InJar=24 Along=25 Follows=26 Bows=27",
                string.Join(" ", Enum.GetValues(typeof(MobAct)).Cast<MobAct>().Select(act => $"{act}={(int)act}")));
        }

        [Test]
        public void WhatAGulpAteIsKnownToEverybody([Values(1, 2, 3, 4, 5, 6)] int what)
        {
            Pc reed = Joined(1), wick = JoinedHere(2, 163.5f, With());
            int id = Gulp(165, (Swallowed)what);
            Play(1);
            foreach (Pc pc in new[] { reed, wick })
                Assert.AreEqual(((Swallowed)what, what == 3 ? 50 : 30), (pc.Guest.Mobs[id].Inside, pc.Guest.Mobs[id].Health));
            AssertTheSameMobs(reed);
        }

        [Test]
        public void AnActBeginsWhereTheMobIsAndStaysThere()
        {
            MobState mob = new MobState(MobKind.Gulp, 5, 6, true, Swallowed.FlowerBed).At(7, 8, true).Doing(MobAct.Hops, 1, 9, 8);
            Assert.AreEqual((7f, 8f), (mob.FromX, mob.FromY));
            mob = mob.At(8, 9, true);
            Assert.AreEqual((7f, 8f), (mob.FromX, mob.FromY));
            mob = mob.Doing(MobAct.Hops, 1, 9, 8);
            Assert.AreEqual((7f, 8f), (mob.FromX, mob.FromY), "The same one goes on.");
            Assert.AreEqual((8f, 9f), (mob.Doing(MobAct.Hops, 2, 9, 8).FromX, mob.Doing(MobAct.Goes, 1).FromY));
        }

        [Test]
        public void EveryPcSeesTheSameHopAlsoWhoComesInTheMiddleOfIt()
        {
            Pc reed = Joined(1);
            Mob kind = Mob.Of(MobKind.Gulp);
            var hopping = new Hopping(kind, new Spot(165, Ground));
            int id = Mobs.Add(new MobState(MobKind.Gulp, hopping.Body.X, hopping.Body.Y, true, Swallowed.FlowerBed));
            Play(1);
            Assert.IsTrue(hopping.Start(truth, new Spot(167, Ground)));
            double began = now;
            Body lands = kind.BodyAt(hopping.Now.To);
            Mobs.Set(id, Mobs[id].Doing(MobAct.Hops, now, lands.X, lands.Y));
            hopping.Passes(truth, 0.2);
            Mobs.Set(id, Mobs[id].At(hopping.Body.X, hopping.Body.Y, true));
            Pc wick = JoinedHere(2, 163.5f, With());
            Play(0.2);

            foreach (Pc pc in new[] { reed, wick })
            {
                MobState mob = pc.Guest.Mobs[id];
                Assert.AreEqual((MobAct.Hops, began), (mob.Act, mob.Since));
                Hop hop = Hop.Of(pc.Guest.World, mob);
                Assert.AreEqual((hopping.Now.From, hopping.Now.To, hopping.Now.Seconds), (hop.From, hop.To, hop.Seconds));
                Assert.AreEqual(hopping.Body, hop.At(0.2));
            }
        }

        [Test]
        public void AHopStaysAsItWasWhenABlockChangesBesideIt()
        {
            var mob = new MobState(MobKind.Gulp, 166, Ground + 0.5f, true, Swallowed.FlowerBed).Doing(MobAct.Hops, 0, 168, Ground + 0.5f);
            Hop hop = Hop.Of(truth, mob);
            Body[] before = Enumerable.Range(0, 11).Select(i => hop.At(hop.Seconds * i / 10)).ToArray();
            truth[new Spot(166, Ground + 2)] = new Block(BlockKind.Stone);
            CollectionAssert.AreEqual(before, Enumerable.Range(0, 11).Select(i => hop.At(hop.Seconds * i / 10)));
            Assert.Less(Hop.Of(truth, mob).High, hop.High, "One made now is another: so keep the first.");
        }

        [Test]
        public void WhenItsWayIsNoLongerFreeEverybodySeesItFallFromThere()
        {
            Pc reed = Joined(1);
            Mob kind = Mob.Of(MobKind.Gulp);
            var hopping = new Hopping(kind, new Spot(165, Ground));
            int id = Mobs.Add(new MobState(MobKind.Gulp, hopping.Body.X, hopping.Body.Y, true, Swallowed.FlowerBed));
            void Say(MobAct act, Spot to)
            {
                Body aim = kind.BodyAt(to);
                Mobs.Set(id, Mobs[id].At(hopping.Body.X, hopping.Body.Y, true).Doing(act, now, aim.X, aim.Y));
            }
            Assert.IsTrue(hopping.Start(truth, new Spot(167, Ground)));
            Say(MobAct.Hops, hopping.Now.To);
            hopping.Passes(truth, 0.05);
            for (int y = Ground; y < Ground + 6; y++)
                truth[new Spot(167, y)] = new Block(BlockKind.Stone);
            Assert.AreEqual(HopStep.Stopped, hopping.Passes(truth, 0.3));
            Spot stopped = hopping.At;
            Assert.IsTrue(hopping.Start(truth, MobWalking.Way(truth, kind, stopped, reed.Body).Next));
            Say(MobAct.Hops, hopping.Now.To);
            Play(1);

            MobState seen = reed.Guest.Mobs[id];
            Hop fall = Hop.Of(reed.Guest.World, seen);
            Assert.AreEqual((stopped, new Spot(165, Ground)), (fall.From, fall.To));
            Assert.Greater(stopped.Y, Ground);
        }

        // ---- Bees

        private Func<int, Body?> Standing(params int[] fallen) => player =>
            fallen.Contains(player) ? (Body?)null : pcs.Single(pc => pc.Player == player).Body;

        private void BeesPlay(double seconds, IReadOnlyCollection<(float, float)> flames = null, params int[] fallen)
        {
            for (double end = now + seconds; now < end;)
            {
                double before = now;
                PlayATick();
                host.BeesPass(now - before, Standing(fallen), flames ?? Dark);
            }
        }

        private void AssertTheSameBees(params Pc[] all)
        {
            foreach (Pc pc in all)
                CollectionAssert.AreEquivalent(host.Bees, pc.Guest.Bees, $"player {pc.Player}");
        }

        [Test]
        public void AHitLetsThreeBeesOutAndEverybodyNearSeesThemComing()
        {
            Pc reed = Joined(1), wick = JoinedHere(2, 163.5f, With()), far = Joined(3, 240.5f);
            int id = Gulp(165);
            Play(1);
            double hit = now;
            host.LetBeesOut(id, 1, 165, Ground + 0.5f);
            Assert.AreEqual(3, host.Bees.Count);
            BeesPlay(0.3);
            AssertTheSameBees(reed, wick);
            Assert.IsEmpty(far.Guest.Bees);
            CollectionAssert.AreEqual(new[] { 0.6, 0.8, 1.0 }, reed.Guest.Bees.Values.Select(bee => Math.Round(bee.Leaves - hit, 3)).OrderBy(leaves => leaves));
            Assert.IsTrue(reed.Guest.Bees.Values.All(bee => !bee.Flies && (bee.Mob, bee.Player) == (id, 1) && (bee.FromX, bee.FromY) == (165f, Ground + 0.5f)));

            // They run on: each goes to where they are when it leaves.
            BeesPlay(0.4);
            Assert.AreEqual(1, host.Bees.Values.Count(bee => bee.Flies));
            reed.Body = new Body(158, reed.Body.Y, 0.8f, 0.8f);
            BeesPlay(0.4);
            Assert.AreEqual(3, host.Bees.Values.Count(bee => bee.Flies));
            CollectionAssert.AreEquivalent(new[] { 160.5f, 158, 158 }, host.Bees.Values.Select(bee => bee.ToX));
            Play(0.2);
            AssertTheSameBees(reed, wick);

            BeesPlay(1.5);
            Play(0.3);
            Assert.IsEmpty(host.Bees);
            AssertTheSameBees(reed, wick);
        }

        [Test]
        public void OnlyABeehiveHasBees()
        {
            int id = Gulp(165, Swallowed.StoneWall);
            Assert.Throws<ArgumentException>(() => host.LetBeesOut(id, 1, 165, Ground));
        }

        [Test]
        public void AndTheyComeOutAtAPlace([Values(float.NaN, float.PositiveInfinity)] float nowhere)
        {
            int id = Gulp(165);
            Assert.Throws<ArgumentException>(() => host.LetBeesOut(id, 1, nowhere, Ground));
            Assert.Throws<ArgumentException>(() => host.LetBeesOut(id, 1, 165, nowhere));
            Assert.IsEmpty(host.Bees);
        }

        [Test]
        public void TheBeesOutliveTheirGulp()
        {
            Pc reed = Joined(1);
            int id = Gulp(165);
            Play(1);
            host.LetBeesOut(id, 1, 165, Ground + 0.5f);
            Play(0.3);
            host.MobBeaten(id, new[] { 1 }, Even(), player => 0);
            BeesPlay(0.9);
            Assert.IsEmpty(reed.Guest.Mobs);
            Assert.AreEqual(3, reed.Guest.Bees.Count);
        }

        [Test]
        public void AFlameSendsThemBackAndAFallenPlayerIsLeftAlone()
        {
            Pc reed = Joined(1);
            int id = Gulp(165);
            Play(1);
            host.LetBeesOut(id, 1, 165, Ground + 0.5f);
            BeesPlay(0.3, new[] { (164f, Ground + 0.5f) });
            Play(0.3);
            Assert.IsEmpty(host.Bees);
            AssertTheSameBees(reed);

            host.LetBeesOut(id, 1, 165, Ground + 0.5f);
            Play(0.3);
            Assert.AreEqual(3, reed.Guest.Bees.Count);
            BeesPlay(1.2, null, 1);
            Play(0.3);
            Assert.IsEmpty(host.Bees);
            AssertTheSameBees(reed);
        }

        [Test]
        public void OneThatHasStungIsGone()
        {
            Pc reed = Joined(1);
            int id = Gulp(165);
            Play(1);
            host.LetBeesOut(id, 1, 165, Ground + 0.5f);
            BeesPlay(0.7);
            int stung = host.Bees.Single(bee => bee.Value.Flies).Key;
            host.BeeStung(stung);
            host.BeeStung(stung);
            host.BeeStung(99);
            Play(0.3);
            Assert.AreEqual(2, reed.Guest.Bees.Count);
            Assert.IsFalse(reed.Guest.Bees.ContainsKey(stung));
        }

        [Test]
        public void WhereABeeIsFollowsFromWhatWasSaid()
        {
            Joined(1);
            int id = Gulp(165);
            Play(1);
            host.LetBeesOut(id, 1, 165, Ground + 0.5f);
            BeesPlay(1);
            BeeState bee = host.Bees.Values.First(one => one.Flies);
            Assert.AreEqual((165f, Ground + 0.5f), bee.At(bee.Leaves - 1));
            Assert.AreEqual(163, bee.At(bee.Leaves + 0.25).X, 0.01);
            Assert.AreEqual(157, bee.At(bee.Leaves + 9).X, 0.01, "8 far.");
        }

        [Test]
        public void ABeeThatLeavesFromRightWhereTheyAreFliesTheSameWayForEverybody()
        {
            Pc reed = Joined(1);
            int id = Gulp(165);
            Play(1);
            float x = reed.Body.X, y = reed.Body.Y;
            host.LetBeesOut(id, 1, x, y);
            BeesPlay(1);
            Play(0.3);
            BeeState seen = reed.Guest.Bees.Values.First(one => one.Flies);
            Assert.AreEqual((x, y), (seen.ToX, seen.ToY));

            var bee = new Bee(1, x, y, 0);
            Assert.AreEqual(BeeStep.Leaves, bee.Passes(truth, Bee.Warning, reed.Body, Dark));
            bee.Passes(truth, 0.25, reed.Body, Dark);
            Assert.AreEqual(x + 2, bee.X, 0.01);
            (float X, float Y) at = seen.At(seen.Leaves + 0.25);
            Assert.AreEqual(bee.X, at.X, 0.01);
            Assert.AreEqual(bee.Y, at.Y, 0.01);
        }

        // ---- Coins on the ground

        private void AssertTheSameCoins(params Pc[] all)
        {
            foreach (Pc pc in all)
                CollectionAssert.AreEquivalent(host.Coins, pc.Guest.Coins, $"player {pc.Player}");
        }

        [Test]
        public void ACoinIsForWhoeverTouchesItFirstAndEverybodySeesWho()
        {
            Pc reed = Joined(1), wick = JoinedHere(2, 163.5f, With()), ann = Joined(3, 162.5f);
            var gone = new List<(int, int, int?)>();
            foreach (Pc pc in pcs)
                pc.Guest.CoinGone += (coin, player) => gone.Add((pc.Player, coin, player));
            host.DropCoin(165, Ground + 0.3f);
            host.DropCoin(166, Ground + 0.3f);
            host.DropCoin(170, Ground + 0.3f);
            Play(0.5);
            Assert.AreEqual(3, host.Coins.Count);
            AssertTheSameCoins(reed, wick, ann);

            var there = new Body(165.5f, Ground + 0.4f, 0.8f, 0.8f);
            host.TouchCoins(3, there);
            host.TouchCoins(1, there);
            host.TouchCoins(2, new Body(166, Ground + 5, 0.8f, 0.8f));
            Play(0.5);
            Assert.AreEqual((0, 0, 2), (host.WhoIs(1).Coins, host.WhoIs(2).Coins, host.WhoIs(3).Coins));
            Assert.AreEqual(1, host.Coins.Count);
            AssertTheSameCoins(reed, wick, ann);
            foreach (Pc pc in pcs)
                AssertTheSameCharacter(pc);
            Assert.AreEqual(6, gone.Count);
            Assert.IsTrue(gone.All(one => one.Item3 == 3));
        }

        [Test]
        public void ACoinIsTouchedFromSoNear()
        {
            Joined(1);
            host.DropCoin(165, Ground + 0.3f);
            host.TouchCoins(1, new Body(164.25f, Ground + 0.4f, 0.8f, 0.8f));
            Assert.AreEqual(1, host.Coins.Count);
            host.TouchCoins(9, new Body(165, Ground + 0.4f, 0.8f, 0.8f));
            Assert.AreEqual(1, host.Coins.Count, "Nobody has that number.");
            host.TouchCoins(1, new Body(164.35f, Ground + 0.4f, 0.8f, 0.8f));
            Assert.IsEmpty(host.Coins);

            host.WhoIs(1).Coins = int.MaxValue;
            host.DropCoin(165, Ground + 0.3f);
            host.TouchCoins(1, new Body(165, Ground + 0.4f, 0.8f, 0.8f));
            Assert.AreEqual(int.MaxValue, host.WhoIs(1).Coins, "Nobody has more.");
        }

        [Test]
        public void ItIsGoneAfterAMinute()
        {
            Assert.AreEqual(60, WorldHost.CoinsLieFor);
            StringAssert.Contains($"Gone after {WorldHost.CoinsLieFor} s, never saved", Sheets.Read("docs/sandbox/meadow-mobs.md"));
            Pc reed = Joined(1);
            int? who = 9;
            reed.Guest.CoinGone += (coin, player) => who = player;
            host.DropCoin(165, Ground + 0.3f);
            Play(59.5);
            Assert.AreEqual(1, reed.Guest.Coins.Count);
            Play(1);
            Assert.IsEmpty(host.Coins);
            Assert.IsEmpty(reed.Guest.Coins);
            Assert.IsNull(who);
        }

        [Test]
        public void WhoComesLaterSeesWhatStillLiesThere()
        {
            Joined(1);
            host.DropCoin(165, Ground + 0.3f);
            host.DropCoin(240, Ground + 0.3f);
            Play(1);
            Pc wick = Joined(2);
            Assert.AreEqual(new[] { (165f, Ground + 0.3f) }, wick.Guest.Coins.Values.ToArray());
        }

        [Test]
        public void ThereAreNeverMoreThanAHundred()
        {
            Pc reed = Joined(1);
            for (int i = 0; i < 130; i++)
                host.DropCoin(150 + i * 0.1f, Ground + 0.3f);
            Assert.AreEqual(100, host.Coins.Count);
            Assert.AreEqual(153, host.Coins.Values.Min(coin => coin.X), 0.01, "The oldest go.");
            Play(1);
            AssertTheSameCoins(reed);
            for (int i = 0; i < 10; i++)
                host.DropCoin(160 + i * 0.1f, Ground + 0.3f);
            Play(1);
            AssertTheSameCoins(reed);
        }

        // ---- What they give

        [Test]
        public void ABeatenGulpGivesWhatItAteAndALuckyOneLessThanItsTrail()
        {
            Pc reed = Joined(1);
            host.MobBeaten(Gulp(165, Swallowed.GardenGate), new[] { 1 }, new Rolls(below => below - 1), player => 0);
            Assert.AreEqual((3, 3, 4), (host.WhoIs(1).Bag.CountOf(ItemKind.Timber), host.WhoIs(1).Bag.CountOf(ItemKind.Jelly), host.WhoIs(1).Coins));
            int lucky = Mobs.Add(new MobState(MobKind.LuckyGulp, 165, Ground + 0.3f, true, Swallowed.WishingWell));
            host.MobBeaten(lucky, new[] { 1 }, new Rolls(below => below - 1), player => 0, trail: 24);
            Assert.AreEqual((1, 4 + 56), (host.WhoIs(1).Bag.CountOf(ItemKind.BouncingBoots), host.WhoIs(1).Coins));
            Play(1);
            AssertTheSameCharacter(reed);
        }

        [Test]
        public void ADamagedMessageAboutBeesAndCoinsChangesNothing()
        {
            Pc reed = Joined(1);
            int id = Gulp(165);
            Play(1);
            host.LetBeesOut(id, 1, 165, Ground + 0.5f);
            host.DropCoin(165, Ground + 0.3f);
            host.DropCoin(150, Ground + 0.3f);
            BeesPlay(0.7);
            host.BeeStung(host.Bees.Keys.First());
            host.TouchCoins(1, new Body(150, Ground + 0.3f, 0.8f, 0.8f));
            Play(0.5);
            List<byte[]> about = reed.ToGuest.Sent.Where(message => message[0] >= 89 && message[0] <= 92).ToList();
            Assert.AreEqual(4, about.Select(message => message[0]).Distinct().Count());
            AssertTheSameBees(reed);
            AssertTheSameCoins(reed);
            Assert.AreEqual((2, 1), (reed.Guest.Bees.Count, reed.Guest.Coins.Count));

            foreach (byte[] message in about)
            {
                for (int length = 1; length < message.Length; length++)
                    reed.Guest.Hear(message.Take(length).ToArray());
                reed.Guest.Hear(message.Append((byte)0).ToArray());
                // No number anywhere in it is a place then.
                if (message[0] == 89 || message[0] == 91)
                    for (int at = message[0] == 89 ? 13 : 5; at + 4 <= message.Length - (message[0] == 89 ? 9 : 0); at += 4)
                    {
                        var wrong = (byte[])message.Clone();
                        wrong[1] = 77;
                        BitConverter.GetBytes(float.NaN).CopyTo(wrong, at);
                        reed.Guest.Hear(wrong);
                    }
            }
            AssertTheSameBees(reed);
            AssertTheSameCoins(reed);
        }
    }
}
