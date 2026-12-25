using System;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private int ThrowLetters(double fly = 0.8)
        {
            int id = Postman();
            Play(0.4);
            Mobs.Set(id, Mobs[id].Doing(MobAct.Strikes, now, 160.5f, Ground + 0.9f));
            Play(fly);
            return id;
        }

        private void BatLetter(Pc pc, int id, int mask = 2, ItemKind weapon = ItemKind.StrayHand)
        {
            Blow blow = Swing(pc, weapon);
            byte[] header = pc.ToHost.Sent.Last();
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write((byte)61);
            writer.Write(header, 1, 2);
            writer.Write(BitConverter.ToInt32(header, 3) + 1);
            writer.Write(pc.Body.X);
            writer.Write(pc.Body.Y);
            writer.Write(id);
            writer.Write(pc.Guest.Mobs[id].Since);
            writer.Write(blow.Use);
            writer.Write((byte)mask);
            writer.Write(now);
            pc.ToHost.Send(now, stream.ToArray());
        }

        [Test]
        public void TwoPlayersBatTheSamePostmanLetterOnlyOnce()
        {
            Pc reed = Joined(1, 160.5f, Armed()), wick = Joined(2, 160.5f, Armed());
            int id = ThrowLetters();
            BatLetter(reed, id);
            BatLetter(wick, id);
            Play(0.25);
            Assert.AreEqual(70, Mobs[id].Health, "still on its way back");
            Play(0.5);
            Assert.IsTrue(Mobs.Has(id), "the second swing did not turn it again");
            Assert.AreEqual(35, Mobs[id].Health);
            Assert.AreEqual((3, 3), (Life(1).Light, Life(2).Light));
        }

        [Test]
        public void OneSwingCanSendTwoPostmanLettersBackAndWinTheDrops()
        {
            Pc reed = Joined(1, 160.5f, Armed());
            int id = ThrowLetters();
            BatLetter(reed, id, 3);
            Play(1);
            Assert.IsFalse(Mobs.Has(id));
            Assert.Greater(reed.Character.Bag.CountOf(ItemKind.Stamp), 0);
            Assert.AreEqual(3, Life(1).Light);
        }

        [Test]
        public void APostmanLetterAlreadyTurnedCannotHurtSomebodyLater()
        {
            Pc reed = Joined(1, 160.5f, Armed()), wick = Joined(2);
            int id = ThrowLetters();
            BatLetter(reed, id);
            Play(0.3);
            wick.Guest.BeHit(HurtBy.Letter(id, wick.Guest.Mobs[id], 1), now, wick.Body);
            Play(0.6);
            Assert.AreEqual(100, Life(2).Health);
            Assert.AreEqual(35, Mobs[id].Health);
        }
    }
}
