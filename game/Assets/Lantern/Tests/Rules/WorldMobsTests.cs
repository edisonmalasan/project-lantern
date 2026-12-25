using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What everybody hears of Mobs (#63).
    public sealed partial class WorldMessagesTests
    {
        private static readonly MobKind[] EveryMob = Enum.GetValues(typeof(MobKind)).Cast<MobKind>().Where(kind => kind != MobKind.None).ToArray();

        private MobsThere Mobs => host.MobsThere;

        private int Trundler(float x) => Mobs.Add(new MobState(MobKind.Trundler, x, Ground + 0.6f, true));

        // One of its kind. A Gulp is never empty.
        private static MobState New(MobKind kind, float x, float y, bool facesRight) => new MobState(kind, x, y, facesRight,
            kind == MobKind.Gulp ? Swallowed.Beehive : kind == MobKind.LuckyGulp ? Swallowed.WishingWell : Swallowed.Nothing);

        private static Rolls Even(int seed = 1) => new Rolls(new Random(seed).Next);

        // Those near this player, and only those, just as the Host has them.
        private void AssertTheSameMobs(Pc pc)
        {
            CollectionAssert.IsSubsetOf(pc.Guest.Mobs.Keys, Mobs.Ids);
            foreach (int id in Mobs.Ids)
            {
                float across = Math.Abs(Mobs[id].X - pc.Body.X);
                if (across <= MobSpawning.NearAcross)
                    Assert.IsTrue(pc.Guest.Mobs.ContainsKey(id), $"player {pc.Player}: Mob {id}, {across} away");
                if (pc.Guest.Mobs.TryGetValue(id, out MobState seen))
                    Assert.AreEqual(Mobs[id], seen, $"player {pc.Player}: Mob {id}");
            }
        }

        // All that must fit together. Their bags are compared too.
        private void AssertTheSameCharacter(Pc pc)
        {
            SavedCharacter there = host.WhoIs(pc.Player);
            CollectionAssert.AreEqual(there.Bag.Pack(), pc.Character.Bag.Pack(), $"player {pc.Player}: the bag");
            CollectionAssert.AreEqual(there.Owed.Things, pc.Character.Owed.Things, $"player {pc.Player}: what is owed");
            Assert.AreEqual((there.Coins, there.Owed.Coins), (pc.Character.Coins, pc.Character.Owed.Coins), $"player {pc.Player}: the coins");
            CollectionAssert.AreEqual(there.Finds.BadLuck.Pack(), pc.Character.Finds.BadLuck.Pack(), $"player {pc.Player}: the bad luck");
        }

        [Test]
        public void EveryKindOfMobIsSeenAsTheHostHasIt([ValueSource(nameof(EveryMob))] MobKind kind)
        {
            Pc reed = Joined(1), wick = JoinedHere(2, 163.5f, With());
            int id = Mobs.Add(New(kind, 170.25f, Ground + 1.5f, true));
            Play(0.3);
            Assert.AreEqual(kind, reed.Guest.Mobs[id].Kind);
            Assert.AreEqual(Mob.Of(kind).Health, reed.Guest.Mobs[id].Health);

            foreach (MobAct act in Enum.GetValues(typeof(MobAct)))
            {
                Mobs.Set(id, Mobs[id].At(171, Ground + 2, false).Doing(act, now, 160.5f, Ground + 0.25f).With(7));
                Play(0.3);
                Assert.AreEqual(act, reed.Guest.Mobs[id].Act);
                AssertTheSameMobs(reed);
                AssertTheSameMobs(wick);
            }
        }

        // 0.5 s is the shortest warning there is.
        [Test]
        public void AWarningIsThereAfterOneWayAndSaysWhenItBegan()
        {
            Pc reed = Joined(1);
            int id = Trundler(168);
            Play(1);
            for (int i = 0; i < 100; i++)
            {
                double began = now;
                Mobs.Set(id, Mobs[id].Doing(MobAct.Warns, now, i));
                // The longest way there is, one step of the clock, and nothing besides.
                Play(PretendLine.OneWay + 0.045 + Tick);
                Assert.AreEqual((MobAct.Warns, began, (float)i),
                    (reed.Guest.Mobs[id].Act, reed.Guest.Mobs[id].Since, reed.Guest.Mobs[id].AimX), $"warning {i}");
                Mobs.Set(id, Mobs[id].Doing(MobAct.Goes, now));
                Play(0.1);
            }
        }

        [Test]
        public void EveryChangeIsHeardOfByItself()
        {
            Pc reed = Joined(1);
            int id = Trundler(168);
            foreach (Func<MobState, MobState> change in new Func<MobState, MobState>[]
            {
                mob => mob.At(169, mob.Y, mob.FacesRight), mob => mob.At(mob.X, mob.Y + 1, mob.FacesRight),
                mob => mob.At(mob.X, mob.Y, false), mob => mob.With(3), mob => mob.Doing(MobAct.Warns, 1, 5, 6),
                mob => mob.Doing(MobAct.Warns, 2, 5, 6), mob => mob.Doing(MobAct.Warns, 2, 7, 6), mob => mob.Doing(MobAct.Warns, 2, 7, 8)
            })
            {
                MobState before = Mobs[id];
                Mobs.Set(id, change(before));
                Assert.AreNotEqual(before, Mobs[id]);
                Play(0.5);
                Assert.AreEqual(Mobs[id], reed.Guest.Mobs[id]);
            }
        }

        [Test]
        public void NoNumberIsGivenTwice()
        {
            int first = Trundler(165), second = Trundler(166);
            host.MobTakenAway(first);
            int third = Trundler(167);
            host.MobTakenAway(third);
            Assert.AreEqual(4, new[] { first, second, third, Trundler(168) }.Distinct().Count());
            Assert.AreEqual(2, Mobs.Ids.Count());
        }

        [Test]
        public void MobsAreHeardOfWhenTheyComeNearAndNoLongerWhenTheyAreFarOff()
        {
            Pc reed = Joined(1);
            var gone = new List<(int, MobEnd)>();
            reed.Guest.MobGone += (mob, last, how) => gone.Add((mob, how));
            int id = Trundler(160.5f + 33);
            Play(1);
            Mobs.Set(id, Mobs[id].Doing(MobAct.Warns, now));
            Play(1);
            Assert.IsEmpty(reed.Guest.Mobs);
            Assert.IsEmpty(gone);

            Walk(32);
            Assert.AreEqual(1, reed.Guest.Mobs.Count);
            // At the edge it does not come and go.
            for (int i = 0; i < 5; i++)
            {
                Walk(35.5f);
                Walk(31.5f);
            }
            Assert.IsEmpty(gone);
            Walk(36.5f);
            Assert.IsEmpty(reed.Guest.Mobs);
            CollectionAssert.AreEqual(new[] { (id, MobEnd.OutOfReach) }, gone);
            Walk(20);
            AssertTheSameMobs(reed);
            Assert.AreEqual(1, reed.Guest.Mobs.Count);

            // Up and down it is nearer.
            Mobs.Set(id, Mobs[id].At(160.5f, reed.Body.Y + 24.5f, true));
            Play(0.5);
            Assert.IsEmpty(reed.Guest.Mobs);
            Mobs.Set(id, Mobs[id].At(160.5f, reed.Body.Y - 19.5f, true));
            Play(0.5);
            Assert.AreEqual(1, reed.Guest.Mobs.Count);

            void Walk(float away)
            {
                Mobs.Set(id, Mobs[id].At(160.5f + away, Mobs[id].Y, false));
                Play(0.5);
            }
        }

        [Test]
        public void ADozenMobsThatNeverStandStillTakeLittle()
        {
            Pc reed = Joined(1);
            var ids = new List<int>();
            for (int i = 0; i < MobSpawning.MostOnOneScreen; i++)
                ids.Add(Trundler(150 + i));
            Play(6);
            int before = reed.ToGuest.Bytes;
            for (int tick = 0; tick < 500; tick++)
            {
                foreach (int id in ids)
                    Mobs.Set(id, Mobs[id].At(Mobs[id].X + (tick / 50 % 2 == 0 ? 0.04f : -0.04f), Mobs[id].Y, tick / 50 % 2 == 0));
                PlayATick();
            }
            double each = (reed.ToGuest.Bytes - before) / 10.0;
            Measured($"{ids.Count} Mobs that walk: {each} bytes a second to each Guest");
            Assert.Less(each, 2_500);
            Assert.Greater(each, 1_000, "ten times a second");
        }

        [Test]
        public void MobsThatStandStillSayNothing()
        {
            Pc reed = Joined(1);
            int id = Trundler(165);
            Play(6);
            int before = reed.ToGuest.Bytes;
            for (int tick = 0; tick < 100; tick++)
            {
                Mobs.Set(id, Mobs[id]);
                PlayATick();
            }
            Assert.AreEqual(before, reed.ToGuest.Bytes);
        }

        [Test]
        public void AMobThatHasWalkedIsToldOnceMoreWhenItStandsAndAgainWhenItGoesBack()
        {
            Pc reed = Joined(1);
            int id = Trundler(165);
            Play(6);
            Mobs.Set(id, Mobs[id].At(166, Mobs[id].Y, true));
            Play(1);
            Assert.AreEqual(166, reed.Guest.Mobs[id].X);
            int before = reed.ToGuest.Bytes;
            Play(2);
            Assert.AreEqual(before, reed.ToGuest.Bytes, "it stands, and that is known");
            Mobs.Set(id, Mobs[id].At(165, Mobs[id].Y, true));
            Play(1);
            Assert.AreEqual(165, reed.Guest.Mobs[id].X, "where it was when they first saw it");
        }

        [Test]
        public void WhoTakesPartGetsTheirOwnDropsOnceAndNobodyElseDoes()
        {
            Pc reed = Joined(1), late = Joined(2, 163.5f), wick = JoinedHere(3, 162.5f, With());
            var got = new List<(int Player, int Mob, int Coins, int Scrap)>();
            foreach (Pc pc in pcs)
                pc.Guest.Got += (mob, coins, things) => got.Add((pc.Player, mob, coins, things.Where(one => one.Kind == ItemKind.Scrap).Sum(one => one.Count)));
            var gone = new List<(int, MobState, MobEnd)>();
            reed.Guest.MobGone += (mob, last, how) => gone.Add((mob, last, how));
            int id = Trundler(165);
            Play(1);
            Mobs.Set(id, Mobs[id].With(0));
            // Twice, and one who left meanwhile.
            host.MobBeaten(id, new[] { 1, 3, 1, 9 }, Even(), player => 0);
            Assert.IsFalse(Mobs.Has(id));
            Play(1);

            CollectionAssert.AreEquivalent(new[] { 1, 3 }, got.Select(one => one.Player));
            foreach ((int player, int mob, int coins, int scrap) in got)
            {
                Assert.AreEqual((id, 4), (mob, coins));
                Assert.That(scrap, Is.InRange(1, 3));
                Assert.AreEqual(4, host.WhoIs(player).Coins);
                Assert.AreEqual(scrap, host.WhoIs(player).Bag.CountOf(ItemKind.Scrap));
            }
            Assert.AreEqual(4, reed.Character.Coins);
            Assert.AreEqual(0, host.WhoIs(2).Coins);
            Assert.AreEqual(1, gone.Count);
            Assert.AreEqual((id, MobEnd.Beaten), (gone[0].Item1, gone[0].Item3));
            Assert.IsEmpty(late.Guest.Mobs);
            Assert.IsEmpty(wick.Guest.Mobs);
            foreach (Pc pc in pcs)
                AssertTheSame(pc);
        }

        [Test]
        public void EachPlayersLuckAndBadLuckCount()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            Rolls rolls = Even(3), same = Even(3);
            var badLuck = new[] { new BadLuck(), new BadLuck() };
            var scrap = new int[2];
            for (int i = 0; i < 60; i++)
            {
                host.MobBeaten(Trundler(165), new[] { 1, 2 }, rolls, player => player == 1 ? 50 : -20);
                for (int who = 0; who < 2; who++)
                    scrap[who] += Loot.Roll(MobDrops.LinesOf(MobKind.Trundler), badLuck[who], same, who == 0 ? 50 : -20)
                        .Things.Where(one => one.Kind == ItemKind.Scrap).Sum(one => one.Count);
            }
            Play(1);
            Assert.Greater(scrap[0], scrap[1]);
            foreach (Pc pc in pcs)
            {
                Assert.AreEqual(scrap[pc.Player - 1], pc.Character.Bag.CountOf(ItemKind.Scrap));
                CollectionAssert.AreEqual(badLuck[pc.Player - 1].Pack(), pc.Character.Finds.BadLuck.Pack());
                AssertTheSameCharacter(pc);
            }
        }

        [Test]
        public void WhatHasNoRoomInTheBagIsOwed()
        {
            var full = new Bag();
            for (int place = 1; place < Bag.Places; place++)
                full.Put(place, new Stack(ItemKind.StrayHand, 1));
            Pc reed = Joined(1, character: new SavedCharacter(Guid.NewGuid(), "Reed", full));
            int id = Trundler(165);
            host.MobBeaten(id, new[] { 1 }, Even(), player => 0);
            Play(1);

            Assert.That(reed.Character.Owed.Things.Where(one => one.Kind == ItemKind.Scrap).Sum(one => one.Count), Is.InRange(1, 3));
            AssertTheSameCharacter(reed);
        }

        // ---- The Button Thief

        private (Pc Reed, int Thief) Robbed(float thiefAt = 162)
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Felt, 9)));
            int thief = Mobs.Add(new MobState(MobKind.ButtonThief, thiefAt, Ground + 0.75f, true));
            Play(0.3);
            Assert.IsTrue(host.MobGrabs(thief, 1, Even()));
            Play(0.3);
            Assert.AreEqual(6, reed.Character.Bag.CountOf(ItemKind.Felt));
            Assert.AreEqual(3, reed.Character.Owed.Things.Single().Count, "it is still theirs");
            Assert.IsTrue(reed.Guest.Mobs[thief].Carries);
            return (reed, thief);
        }

        private void AssertAllIsBack(Pc reed)
        {
            Play(1);
            Assert.AreEqual(9, reed.Character.Bag.CountOf(ItemKind.Felt));
            Assert.IsTrue(reed.Character.Owed.IsNothing);
            AssertTheSameCharacter(reed);
            AssertTheSame(reed);
        }

        [Test]
        public void ABeatenThiefGivesBack()
        {
            (Pc reed, int thief) = Robbed();
            host.MobBeaten(thief, new int[0], Even(), player => 0);
            AssertAllIsBack(reed);
        }

        [Test]
        public void AThiefThatIsTakenAwayGivesBack()
        {
            (Pc reed, int thief) = Robbed();
            MobEnd why = default;
            reed.Guest.MobGone += (mob, last, how) => why = how;
            host.MobTakenAway(thief);
            AssertAllIsBack(reed);
            Assert.AreEqual(MobEnd.TakenAway, why);
        }

        [Test]
        public void AThiefThatGivesUpNearByDropsItWhereItIs()
        {
            (Pc reed, int thief) = Robbed();
            Mobs.Set(thief, new MobState(MobKind.ButtonThief, 180.5f, Ground + 0.7499f, true).Doing(MobAct.Flees, now));
            Play(0.3);
            Assert.IsTrue(reed.Guest.Mobs[thief].Carries, "whoever moves it need not know");
            host.MobGivesUp(thief);
            Play(1);

            Assert.IsTrue(reed.Character.Owed.IsNothing);
            Assert.AreEqual(6, reed.Character.Bag.CountOf(ItemKind.Felt));
            LooseThing lies = reed.Guest.Loose.Values.Single();
            Assert.AreEqual((ItemKind.Felt, 3, new Spot(180, Ground)), (lies.Stack.Kind, lies.Stack.Count, lies.Spot));
            Assert.IsFalse(reed.Guest.Mobs[thief].Carries);
            AssertTheSame(reed);
        }

        [Test]
        public void AThiefThatGivesUpFarOffGivesItStraightBack()
        {
            (Pc reed, int thief) = Robbed();
            Mobs.Set(thief, Mobs[thief].At(200.5f, Ground + 0.75f, true));
            host.MobGivesUp(thief);
            AssertAllIsBack(reed);
            Assert.IsFalse(Mobs[thief].Carries);
        }

        [Test]
        public void AThiefWhoseOwnerLeavesHoldsNothingForTheOthersEither()
        {
            (Pc reed, int thief) = Robbed();
            Pc wick = Joined(2, 163.5f);
            Assert.IsTrue(wick.Guest.Mobs[thief].Carries, "seen as it is by who comes later");
            Leave(reed);
            Play(1);
            Assert.IsFalse(wick.Guest.Mobs[thief].Carries);
            host.MobGivesUp(thief);
            Play(1);
            Assert.IsEmpty(loose.Ids);

            Pc again = Joined(1, character: new SavedCharacter(reed.Character.Id, "Reed", new Bag()));
            Assert.AreEqual(9, again.Character.Bag.CountOf(ItemKind.Felt));
        }

        [Test]
        public void AThiefGetsNothingFromWhoHasNothingOrIsNotIn()
        {
            Pc reed = Joined(1);
            Connect(2);
            int thief = Mobs.Add(new MobState(MobKind.ButtonThief, 162, Ground + 0.75f, true));
            Assert.IsFalse(host.MobGrabs(thief, 1, Even()));
            Assert.IsFalse(host.MobGrabs(thief, 2, Even()));
            Assert.IsFalse(host.MobGrabs(thief, 9, Even()));
            host.MobGivesUp(thief);
            Play(1);
            Assert.IsFalse(reed.Guest.Mobs[thief].Carries);
        }

        // ---- Joining, damage and all together

        [Test]
        public void WhoJoinsInTheMiddleOfAFightSeesItAsItIs()
        {
            JoinedHere(1, 162.5f, With());
            double began = now;
            MobAct[] acts = Enum.GetValues(typeof(MobAct)).Cast<MobAct>().ToArray();
            var ids = EveryMob.Select((kind, i) => Mobs.Add(New(kind, 150 + i * 2, Ground + 1, false)
                .Doing(acts[i % acts.Length], began, 160, Ground).With(5 + i))).ToList();
            int beaten = Trundler(161);
            Play(0.1);
            host.MobBeaten(beaten, new[] { 1 }, Even(), player => 0);
            Pc reed = Joined(2);

            CollectionAssert.AreEquivalent(ids, reed.Guest.Mobs.Keys);
            AssertTheSameMobs(reed);
        }

        [Test]
        public void ADamagedMessageAboutMobsChangesNothing()
        {
            Pc reed = Joined(1);
            int id = Trundler(165);
            Play(1);
            Mobs.Set(id, Mobs[id].At(166, Ground + 0.6f, false));
            Play(1);
            int other = Trundler(166);
            Play(1);
            host.MobBeaten(other, new[] { 1 }, Even(), player => 0);
            Play(1);
            List<byte[]> about = reed.ToGuest.Sent.Where(message => message[0] >= 75 && message[0] <= 78).ToList();
            Assert.AreEqual(4, about.Select(message => message[0]).Distinct().Count());
            int got = 0, gone = 0;
            reed.Guest.Got += (mob, coins, things) => got++;
            reed.Guest.MobGone += (mob, last, how) => gone++;
            MobState before = reed.Guest.Mobs[id];

            foreach (byte[] message in about)
            {
                for (int length = 1; length < message.Length; length++)
                    reed.Guest.Hear(message.Take(length).ToArray());
                reed.Guest.Hear(message.Append((byte)0).ToArray());
            }
            byte[] first = about.First(message => message[0] == 75);
            // Another game's Mob, one with an act that is none, and one at no place.
            foreach ((int at, byte[] bytes) in new[]
                { (5, new byte[] { 0 }), (5, new byte[] { 250 }), (15, new byte[] { 99 }), (35, new byte[] { 1 }), (35, new byte[] { 99 }), (36, BitConverter.GetBytes(float.NaN)), (6, BitConverter.GetBytes(float.NaN)),
                    (16, BitConverter.GetBytes(double.PositiveInfinity)) })
            {
                var wrong = (byte[])first.Clone();
                bytes.CopyTo(wrong, at);
                reed.Guest.Hear(wrong);
            }

            // Gone for no reason, and coins that are taken.
            reed.Guest.Hear(new byte[] { 77 }.Concat(BitConverter.GetBytes(id)).Append((byte)0).ToArray());
            byte[] taken = about.First(message => message[0] == 78).ToArray();
            BitConverter.GetBytes(-4).CopyTo(taken, 5);
            reed.Guest.Hear(taken);

            Assert.AreEqual(before, reed.Guest.Mobs[id]);
            Assert.AreEqual((1, 0, 0), (reed.Guest.Mobs.Count, got, gone));
        }

        [Test]
        public void AGuestWhoSpeaksLikeTheHostIsNotHeard()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            int id = Trundler(165);
            Play(1);
            foreach (byte[] message in reed.ToGuest.Sent.ToList())
                host.Hear(1, message);
            Play(1);
            Assert.AreEqual(Mob.Of(MobKind.Trundler).Health, Mobs[id].Health);
            AssertTheSameMobs(wick);
            AssertTheSame(wick);
        }

        [Test]
        public void AMobThatCannotBeIsAMistakeOfTheCaller()
        {
            int id = Trundler(165);
            Assert.Throws<ArgumentOutOfRangeException>(() => Mobs.Add(default));
            Assert.Throws<ArgumentException>(() => Mobs.Add(new MobState(MobKind.Gulp, 1, 1, true)), "No Gulp is empty.");
            Assert.Throws<ArgumentException>(() => Mobs.Add(new MobState(MobKind.Gulp, 1, 1, true, Swallowed.WishingWell)));
            Assert.Throws<ArgumentException>(() => Mobs.Add(new MobState(MobKind.LuckyGulp, 1, 1, true, Swallowed.Beehive)));
            Assert.Throws<ArgumentException>(() => Mobs.Add(new MobState(MobKind.Trundler, 1, 1, true, Swallowed.Beehive)));
            Assert.Throws<ArgumentException>(() => Mobs.Set(id, Mobs[id].At(float.NaN, 0, true)));
            Assert.Throws<ArgumentException>(() => Mobs.Set(id, Mobs[id].At(0, float.PositiveInfinity, true)));
            Assert.Throws<ArgumentException>(() => Mobs.Set(id, Mobs[id].With(-1)));
            Assert.Throws<ArgumentException>(() => Mobs.Set(id, Mobs[id].With(65_536)));
            Assert.Throws<ArgumentException>(() => Mobs.Set(id, Mobs[id].Doing(MobAct.Warns, double.NaN)));
            Assert.Throws<ArgumentException>(() => Mobs.Set(id, Mobs[id].Doing(MobAct.Warns, 1, float.NaN)));
            Assert.Throws<ArgumentException>(() => Mobs.Set(id, Mobs[id].Doing(MobAct.Warns, 1, 1, float.NaN)));
        }

        [Test]
        public void EverybodySeesTheSameMobsInTheEndHoweverTheyComeAndGo([Range(1, 8)] int seed)
        {
            var random = new Random(seed);
            var here = new List<Pc>();
            for (int player = 1; player <= 3; player++)
            {
                here.Add(Connect(player, 158.5f + player, With(new Stack(ItemKind.Felt, 40), new Stack(ItemKind.Button, 40)), seed));
                here.Last().Guest.Join();
            }
            here.Add(JoinedHere(4, 162.5f, With(new Stack(ItemKind.Felt, 40))));
            Rolls rolls = Even(seed);
            int acts = 0, beaten = 0, grabbed = 0;
            for (int tick = 0; tick < 1500; tick++)
            {
                PlayATick();
                if (Mobs.Ids.Count() < 12 && random.Next(20) == 0)
                    // Enough of them thieves, however many kinds there are.
                    Mobs.Add(New(random.Next(4) == 0 ? MobKind.ButtonThief : EveryMob[random.Next(EveryMob.Length)], 120 + random.Next(80), Ground + 1, true));
                foreach (int id in Mobs.Ids.ToList())
                {
                    MobState mob = Mobs[id];
                    if (random.Next(3) != 0)
                        Mobs.Set(id, mob = mob.At(mob.X + random.Next(-2, 3) * 0.4f, mob.Y, random.Next(2) == 0));
                    if (random.Next(40) == 0)
                    {
                        Mobs.Set(id, mob = mob.Doing((MobAct)random.Next(8), now, random.Next(320)));
                        acts++;
                    }
                    if (random.Next(60) == 0)
                        Mobs.Set(id, mob = mob.With(Math.Max(0, mob.Health - 10)));
                    if (mob.Health == 0)
                    {
                        host.MobBeaten(id, new[] { 1 + random.Next(4), 1 + random.Next(4) }, rolls, player => 0);
                        beaten++;
                    }
                    else if (random.Next(1000) == 0)
                        host.MobTakenAway(id);
                    else if (mob.Kind == MobKind.ButtonThief && random.Next(20) == 0 && host.MobGrabs(id, 1 + random.Next(4), rolls))
                        grabbed++;
                    else if (mob.Kind == MobKind.ButtonThief && random.Next(60) == 0)
                        host.MobGivesUp(id);
                }
                if (random.Next(300) == 0)
                {
                    int who = random.Next(3);
                    Pc gone = here[who];
                    Leave(gone);
                    here[who] = Connect(gone.Player, gone.Body.X, new SavedCharacter(gone.Character.Id, "Reed", gone.Guest.IsIn ? new Bag() : gone.Character.Bag), seed + tick);
                    here[who].Guest.Join();
                }
            }
            foreach (int id in Mobs.Ids.ToList())
                host.MobGivesUp(id);
            Play(5);

            Assert.Greater(acts, 50, "otherwise it was too tame");
            Assert.Greater(beaten, 5, "otherwise it was too tame");
            Assert.Greater(grabbed, 1, "otherwise it was too tame");
            foreach (Pc pc in here)
            {
                AssertTheSameMobs(pc);
                AssertTheSame(pc);
                AssertTheSameCharacter(pc);
                Assert.IsTrue(host.WhoIs(pc.Player).Owed.IsNothing, "nobody holds anything of theirs");
            }
        }
    }
}
