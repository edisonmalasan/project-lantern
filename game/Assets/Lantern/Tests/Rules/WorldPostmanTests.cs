using System;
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
            MobWay way = MobWalking.Keep(truth, Mob.Of((MobKind)7), here, player, new[] { player });
            Assert.AreEqual(direction, Math.Sign(way.Next.X - here.X));
        }

        [TestCase(8, true)]
        [TestCase(9, false)]
        public void AJumpBetweenThePostmansLettersNeedsNineBlocks(int away, bool hit)
        {
            var fan = new MothFan(150, Ground + 5, 162, Ground + 5, (FanShape)Mob.Of((MobKind)7).Attack);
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

        private int Postman() => Mobs.Add(new MobState((MobKind)7, 170.5f, Ground + 0.9f, true));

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
            var fan = new MothFan(170, Ground + 1, 160, Ground + 1, (FanShape)Mobs[id].Line.Attack);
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
            Mob mob = Mob.Of((MobKind)7);
            Assert.AreEqual(((ItemKind)143, (ItemKind)144, (ItemKind)145), (mob.Material, mob.Second, mob.Special));
            Assert.AreEqual((1, 3, 1), (mob.MaterialFrom, mob.MaterialTo, mob.SecondCount));
            Assert.AreEqual(ItemGroup.Material, Item.Of(mob.Material).Group);
            Assert.AreEqual(ItemGroup.Potion, Item.Of(mob.Second).Group);
            Assert.AreEqual(ItemGroup.Weapon, Item.Of(mob.Special).Group);
            Assert.AreEqual(Rarity.Chiming, Item.Of(mob.Special).Rarity);
        }
    }
}
