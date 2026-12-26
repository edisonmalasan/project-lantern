using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        [TestCase(5, -1)]
        [TestCase(8, -1)]
        [TestCase(9, 0)]
        [TestCase(11, 0)]
        [TestCase(12, 1)]
        public void ThePostmanKeepsNineToElevenBlocksAway(int away, int direction)
        {
            var here = new Spot(160, Ground);
            var player = new Body(160.5f + away, Ground + 0.9f, 0.8f, 1.8f);
            Mob line = Mob.Of(MobKind.LostPostman);
            MobWay way = MobWalking.Keep(truth, line, here, player, new[] { player });
            Assert.AreEqual(direction, Math.Sign(way.Next.X - here.X));
            var attack = MobAttack.Of(line);
            Assert.AreEqual(direction == 0, LostPostman.StartThrow(attack, line.BodyAt(here), player));
            if (direction != 0)
                return;
            Assert.IsFalse(attack.Passes(0.59));
            Assert.IsTrue(attack.Passes(0.02));
            Assert.AreEqual(AttackPhase.Rest, attack.Phase);
            attack.Passes(1.58);
            Assert.AreEqual(AttackPhase.Rest, attack.Phase);
            attack.Passes(0.02);
            Assert.AreEqual(AttackPhase.Ready, attack.Phase);
        }

        [TestCase(8, true)]
        [TestCase(9, false)]
        public void AJumpBetweenThePostmansLettersNeedsNineBlocks(int away, bool hit)
        {
            var it = new MobState(MobKind.LostPostman, 150, Ground + 5, true);
            MothFan fan = LostPostman.Letters(it.Doing(MobAct.Strikes, now, 162, it.Y));
            // Feet just above the middle letter. Let the upper one go all the way past.
            var player = new Body(150 + away, Ground + 6.11f, 0.8f, 1.8f);
            bool touched = false;
            for (int step = 0; step < 220; step++)
            {
                fan.Passes(truth, 0.005);
                touched |= fan.Hurts(1, player);
            }
            Assert.AreEqual(hit, touched);
        }

        private int Postman() => Mobs.Add(new MobState(MobKind.LostPostman, 170.5f, Ground + 0.9f, true));

        [Test]
        public void ThePostmansLowestLetterMeetsTheGroundAboutThreeBlocksAway()
        {
            var it = new MobState(MobKind.LostPostman, 150, Ground + 0.9f, true);
            MothFan fan = LostPostman.Letters(it.Doing(MobAct.Strikes, now, 160, it.Y));
            for (int step = 0; step < 100; step++)
                fan.Passes(truth, 0.005);
            Assert.AreEqual((false, true, true), (fan.IsFlying(0), fan.IsFlying(1), fan.IsFlying(2)));
            Assert.That(fan.At(0).X - 150, Is.InRange(2.5f, 3.5f));
        }

        [Test]
        public void ThePostmansFanNamesTheLetterThatTouchedMe()
        {
            var it = new MobState(MobKind.LostPostman, 150, Ground + 5, false);
            MothFan fan = LostPostman.Letters(it.Doing(MobAct.Strikes, now, 162, it.Y));
            fan.Passes(truth, 0.6);
            for (int i = 0; i < 3; i++)
            {
                var (x, y) = fan.At(i);
                var body = new Body(x, y, 0.8f, 1.8f);
                Assert.IsTrue(fan.Hurts(i + 1, body, out int letter));
                Assert.AreEqual(i, letter);
                Assert.IsFalse(fan.IsFlying(i));
            }
            Assert.Throws<ArgumentOutOfRangeException>(() => HurtBy.Letter(1, it, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => HurtBy.Letter(1, it, 3));
            var lamp = new MobState(MobKind.MothLamp, 150, Ground + 5, false);
            Assert.Throws<ArgumentException>(() => HurtBy.Letter(1, lamp, 0));
            Assert.Throws<ArgumentException>(() => LostPostman.Letters(it));
            Assert.Throws<ArgumentException>(() => LostPostman.Letters(lamp.Doing(MobAct.Strikes, now)));
        }

        [Test]
        public void AJoinerSeesWhereThePostmanThrewFromEvenAfterHeMoved()
        {
            Pc reed = Joined(1);
            int id = Postman();
            Play(0.5);
            Strike(reed, id);
            Mobs.Set(id, Mobs[id].At(171, Ground + 1.5f, true));
            Pc friend = Joined(2, 162.5f);
            MobState seen = friend.Guest.Mobs[id];
            Assert.AreEqual(MobAct.Strikes, seen.Act);
            Assert.AreEqual(171f, seen.X);
            MothFan fan = LostPostman.Letters(seen);
            Assert.AreEqual((170.5f, Ground + 0.9f), fan.At(1), "it left before he moved");
            fan.Passes(truth, 0.2);
            Assert.Less(fan.At(1).X, 169, "he aimed to the left");
            Assert.Less(fan.At(1).Y, Ground + 0.9f, "he aimed down");
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        public void ThePostmansThrowHurtsEachPlayerOnceWhicheverLetterHitsFirst(int first)
        {
            Pc reed = Joined(1), friend = Joined(2, 162.5f);
            int id = Postman();
            Play(0.5);
            Strike(reed, id);
            MobState seen = reed.Guest.Mobs[id];
            var heard = new List<(int, int)>();
            reed.Guest.WasHurt += (by, damage) => heard.Add((by.Part, damage));
            double touched = now;
            for (int i = 0; i < 3; i++)
            {
                int shot = (first + i) % 3;
                reed.Guest.BeHit(HurtBy.Letter(id, seen, shot), touched, reed.Body);
                if (i == 1)
                {
                    Play(0.2); // Reed's duplicate did not use up this letter for a friend.
                    friend.Guest.BeHit(HurtBy.Letter(id, friend.Guest.Mobs[id], shot), touched + 0.1, friend.Body);
                }
                Play(1.2); // Long enough for a fresh hit to count.
            }
            CollectionAssert.AreEqual(new[] { (first + 2, 34), ((first + 1) % 3 + 2, 0), ((first + 2) % 3 + 2, 0) }, heard);
            Assert.AreEqual((66, 66), (Life(1).Health, Life(2).Health));
            Strike(reed, id);
            reed.Guest.BeHit(HurtBy.Letter(id, reed.Guest.Mobs[id], first), now, reed.Body);
            Play(0.5);
            Assert.AreEqual(32, Life(1).Health);
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(5)]
        [TestCase(255)]
        public void OnlyAPostmansLetterCanReportHisHit(int part)
        {
            Pc reed = Joined(1);
            int id = Postman();
            Play(0.5);
            reed.Guest.BeHit(Strike(reed, id), now, reed.Body);
            byte[] bad = reed.ToHost.Sent.Last(), good = (byte[])bad.Clone();
            reed.ToHost.Cut();
            const int where = 15 + 1 + 4 + 8; // request header, kind, Mob number and time of throw
            bad[where] = (byte)part;
            good[where] = 2;
            BitConverter.GetBytes(BitConverter.ToInt32(bad, 3) + 1).CopyTo(good, 3);
            host.Hear(1, bad);
            Assert.AreEqual(100, Life(1).Health);
            host.Hear(1, good);
            Assert.AreEqual(66, Life(1).Health, "the first letter can still hit");
        }

        [Test]
        public void ThePorchLightStopsOnePostmansLetter()
        {
            (Pc reed, Pc friend, Pc _) = Circled(2);
            int id = Postman();
            Play(0.5);
            HurtBy by = Strike(friend, id);
            MothFan fan = LostPostman.Letters(reed.Guest.Mobs[id]);
            reed.Guest.ShotStopped += (what, shot) =>
            {
                if (what.Equals(by))
                    fan.TakeOut(shot);
            };
            Assert.IsTrue(friend.Guest.StopShot(by, 2, now, friend.Body));
            Fight(0.5);
            Assert.AreEqual(1, friend.Guest.StopsLeft(now));
            Assert.AreEqual((true, true, false), (fan.IsFlying(0), fan.IsFlying(1), fan.IsFlying(2)));
            Assert.AreEqual(100, Life(2).Health);
        }

        [Test]
        public void ThePostmansThreeDropsHaveTheirOwnPlacesInTheBag()
        {
            Mob mob = Mob.Of(MobKind.LostPostman);
            Assert.AreEqual(((ItemKind)143, (ItemKind)144, (ItemKind)145), (mob.Material, mob.Second, mob.Special));
            Assert.AreEqual((1, 3, 1), (mob.MaterialFrom, mob.MaterialTo, mob.SecondCount));
            Assert.AreEqual(ItemGroup.Material, Item.Of(mob.Material).Group);
            Assert.AreEqual(ItemGroup.Potion, Item.Of(mob.Second).Group);
            Assert.AreEqual(ItemGroup.Weapon, Item.Of(mob.Special).Group);
            Assert.AreEqual(Rarity.Chiming, Item.Of(mob.Special).Rarity);
            CollectionAssert.AreEqual(new[]
            {
                LootLine.Coins(9, 9),
                new LootLine(mob.Material, 1, 3, Odds.Always),
                new LootLine(mob.Second, 1, 1, new Odds(1, 3)),
                new LootLine(mob.Special, 1, 1, new Odds(1, 25, 50), Counter.Mob(mob.Special))
            }, MobDrops.LinesOf(mob.Kind));
        }
    }
}
