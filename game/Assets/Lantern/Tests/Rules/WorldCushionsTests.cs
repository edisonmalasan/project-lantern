using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What everybody hears of the cushions of jelly under those who have Soft Landing (#74).
    public sealed partial class WorldMessagesTests
    {
        private static readonly Stack Jelly = new Stack(ItemKind.SoftLanding, 1);

        private static SavedCharacter WithCushion(bool hidden = false)
        {
            SavedCharacter who = With(Jelly);
            Assert.IsTrue(who.Bag.Wear(10, ItemKind.SoftLanding));
            who.Bag.SetHidden(new WearPlace(WearKind.Accessory), hidden);
            return who;
        }

        [Test]
        public void EverybodySeesTheCushionAndAFriendStandsOnIt([Values] bool isOfTheHost, [Values] bool hidden)
        {
            Pc reed = isOfTheHost ? JoinedHere(1, 160.5f, WithCushion(hidden)) : Joined(1, character: WithCushion(hidden)), wick = Joined(2, 164.5f);
            Assert.IsFalse(reed.Guest.IsOnACushion(reed.Body));
            reed.Guest.LandsOnACushion(reed.Body, now);
            Assert.IsTrue(reed.Guest.IsOnACushion(reed.Body), "at once");
            var cushion = new JellyCushion(160.5f, Ground, new Spot(160, Ground - 1), now);
            Play(0.5);

            foreach (Pc pc in pcs)
            {
                pc.Guest.CushionsPass(now);
                CollectionAssert.AreEqual(new[] { (1, cushion) }, pc.Guest.Cushions.Select(one => (one.Key, one.Value)));
            }
            Assert.IsFalse(wick.Guest.IsOnACushion(wick.Body));
            WalkTo(wick, 161.5f);
            Assert.IsTrue(wick.Guest.IsOnACushion(wick.Body));

            // A new one takes the old one away, and that of somebody else stays.
            WalkTo(reed, 168.5f);
            reed.Guest.LandsOnACushion(reed.Body, now);
            Play(0.5);
            foreach (Pc pc in pcs)
                CollectionAssert.AreEqual(new[] { 168.5f }, pc.Guest.Cushions.Values.Select(one => one.X));
            Play(2.6);
            foreach (Pc pc in pcs)
            {
                pc.Guest.CushionsPass(now);
                Assert.IsEmpty(pc.Guest.Cushions, "Its time is over.");
            }
        }

        [Test]
        public void ItGoesWithItsGroundAndDoesNotComeBackWithIt()
        {
            Pc reed = Joined(1, character: WithCushion()), wick = Joined(2, 164.5f);
            reed.Guest.LandsOnACushion(reed.Body, now);
            Play(0.3);
            var ground = new Spot(160, Ground - 1);
            Block was = truth[ground];
            foreach (Block now in new[] { default, was })
            {
                truth[ground] = now;
                host.Changed(ground);
                Play(0.4);
                foreach (Pc pc in pcs)
                {
                    pc.Guest.CushionsPass(this.now);
                    Assert.IsEmpty(pc.Guest.Cushions);
                }
            }
            Assert.IsFalse(wick.Guest.IsOnACushion(wick.Body));
        }

        [Test]
        public void ACushionThatCannotBeIsNotPassedOn()
        {
            Pc reed = Joined(1, character: WithCushion()), wick = Joined(2, 164.5f);
            void Refused(Refusal why, string what)
            {
                Play(1);
                Assert.IsEmpty(wick.Guest.Cushions, what);
                Assert.AreEqual(why, LastAnswer(reed), what);
            }

            HostsBag(wick).Put(10, Jelly);
            Play(0.5);
            int before = wick.ToHost.Sent.Count;
            wick.Guest.LandsOnACushion(wick.Body, now);
            Assert.IsEmpty(wick.Guest.Cushions);
            Assert.AreEqual(before, wick.ToHost.Sent.Count);
            // A dishonest PC wears it locally while the real one is still in the bag.
            Assert.IsTrue(wick.Character.Bag.Wear(10, Jelly.Thing));
            wick.Guest.LandsOnACushion(wick.Body, now);
            Play(1);
            Assert.IsEmpty(reed.Guest.Cushions, "The Host checks what is worn.");
            Assert.AreEqual(Refusal.NotInTheBag, LastAnswer(wick));
            Play(3);
            wick.Guest.CushionsPass(now);

            reed.Guest.LandsOnACushion(new Body(175.5f, Ground + 0.4f, 0.8f, 0.8f), now);
            Refused(Refusal.TooFar, "They are not there.");
            reed.Guest.LandsOnACushion(reed.Body, now - 1.1);
            Refused(Refusal.NothingThere, "That was long ago.");
            int sent = reed.ToHost.Sent.Count;
            reed.Guest.LandsOnACushion(new Body(160.5f, Ground + 5, 0.8f, 0.8f), now);
            Assert.AreEqual(sent, reed.ToHost.Sent.Count, "In the air nobody lands.");
            var ground = new Spot(160, Ground - 1);
            Block was = truth[ground];
            truth[ground] = default;
            reed.Guest.LandsOnACushion(reed.Body, now);
            Refused(Refusal.NothingThere, "Its ground is gone.");
            truth[ground] = was;

            // From a game that lies: behind the kind, the stay, the number and the place stand X, the feet, the Spot and since when.
            reed.Guest.LandsOnACushion(reed.Body, now);
            Play(1);
            Assert.AreEqual((1, Refusal.None), (wick.Guest.Cushions.Count, LastAnswer(reed)));
            byte[] good = reed.ToHost.Sent.Last();
            Assert.AreEqual((50, 35), (good[0], good.Length));
            Play(3);
            wick.Guest.CushionsPass(now);
            int number = BitConverter.ToInt32(good, 3);
            byte[] Forged(int at, byte[] bytes)
            {
                byte[] message = good.ToArray();
                BitConverter.GetBytes(++number).CopyTo(message, 3);
                BitConverter.GetBytes(now).CopyTo(message, 27);
                bytes.CopyTo(message, at);
                return message;
            }
            host.Hear(1, Forged(15, BitConverter.GetBytes(170f)));
            Refused(Refusal.TooFar, "not under them");
            host.Hear(1, Forged(23, BitConverter.GetBytes((ushort)170)));
            Refused(Refusal.TooFar, "its ground is elsewhere");
            int answers = reed.ToGuest.Sent.Count(message => message[0] == 71);
            foreach (byte[] broken in new[] { Forged(15, BitConverter.GetBytes(float.NaN)), Forged(27, BitConverter.GetBytes(double.NaN)), Forged(27, BitConverter.GetBytes(double.PositiveInfinity)), Forged(27, new byte[8]).SkipLast(1).ToArray(), Forged(27, new byte[8]).Append((byte)0).ToArray() })
                host.Hear(1, broken);
            Play(1);
            Assert.IsEmpty(wick.Guest.Cushions);
            Assert.AreEqual(answers, reed.ToGuest.Sent.Count(message => message[0] == 71), "That is no message.");
            host.Hear(1, Forged(27, BitConverter.GetBytes(now + 50)));
            Play(0.5);
            Assert.LessOrEqual(wick.Guest.Cushions.Values.Single().Since, now, "It lies there no longer than others.");
        }

        [Test]
        public void ADamagedMessageAboutACushionChangesNothing()
        {
            Pc reed = Joined(1, character: WithCushion()), wick = Joined(2, 164.5f);
            reed.Guest.LandsOnACushion(reed.Body, now);
            Play(0.5);
            byte[] about = wick.ToGuest.Sent.Last(message => message[0] == 124);
            wick.Guest.CushionsPass(now + 10);
            Assert.IsEmpty(wick.Guest.Cushions);
            for (int length = 1; length < about.Length; length++)
                wick.Guest.Hear(about.Take(length).ToArray());
            wick.Guest.Hear(about.Append((byte)0).ToArray());
            Assert.IsEmpty(wick.Guest.Cushions);
            wick.Guest.Hear(about);
            Assert.AreEqual(1, wick.Guest.Cushions.Count);
        }

        [Test]
        public void AGhostLandsOnNothing()
        {
            Pc reed = Joined(1, character: WithCushion()), wick = Joined(2, 164.5f);
            host.Hurt(1, 100, HurtFrom.NoArmourHelps);
            Play(0.3);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            reed.Guest.LandsOnACushion(reed.Body, now);
            Play(0.5);
            Assert.IsEmpty(wick.Guest.Cushions);
        }
    }
}
