using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // A connection that breaks while the Host is telling something: nobody hears of a player who is gone already.
    public sealed partial class WorldMessagesTests
    {
        private const byte TellsTune = 102, TellsLife = 104, TellsLifeGone = 105;

        // From now on nothing goes to them or comes from them. The Host may not know it yet.
        private void IsGone(Pc pc)
        {
            pcs.Remove(pc);
            pc.ToHost?.Cut();
            pc.ToGuest?.Cut();
        }

        // They are lost while this kind of message is sent to them.
        private void IsLostHearing(Pc pc, byte kind) => pc.WhileTold = message =>
        {
            if (message[0] == kind)
                host.Disconnect(pc.Player);
        };

        [Test]
        public void ANewcomerMayBeLostAtAnyMessageOfTheirWelcome()
        {
            Pc reed = Joined(1), friend = Joined(3, 163.5f);
            for (int last = 1; last <= 9; last++)
            {
                Pc late = Connect(2);
                int told = 0;
                late.WhileTold = _ =>
                {
                    if (++told == last)
                        host.Disconnect(2);
                };
                late.Guest.Join();
                for (double end = now + 5; told < last && now < end;)
                    PlayATick();
                Assert.GreaterOrEqual(told, last, "otherwise they were never lost");
                IsGone(late);
                Play(0.5);
                Assert.IsFalse(host.IsIn(2), $"message {last}");
                Assert.IsFalse(visits.IsHere(late.Character.Id), $"message {last}");
                AssertTheSameLives(reed);
                AssertTheSameLives(friend);
            }
        }

        [Test]
        public void WhoeverIsLostWhileAllHearOfThemIsForgottenByAll()
        {
            Pc reed = Joined(1), lost = Joined(2), friend = Joined(3, 163.5f);
            IsLostHearing(lost, TellsLife);
            host.Hurt(2, 10, HurtFrom.Boss);
            Play(Tick);
            IsGone(lost);
            Play(0.5);
            Assert.IsFalse(host.IsIn(2));
            AssertTheSameLives(reed);
            AssertTheSameLives(friend);
        }

        [Test]
        public void WhoeverWasLostSoMayComeBackAtOnceUnderTheSameNumber([Values] bool isTheHosts)
        {
            Pc lost = Joined(2), friend = Joined(3, 163.5f);
            IsLostHearing(lost, TellsLife);
            host.Hurt(2, 10, HurtFrom.Boss);
            IsGone(lost);
            var again = new SavedCharacter(lost.Character.Id, "Reed", new Bag());
            Pc back = isTheHosts ? JoinedHere(2, 160.5f, again) : Joined(2, character: again);
            Play(0.5);
            Assert.IsTrue(host.IsIn(2) && back.Guest.IsIn);
            AssertTheSameLives(friend);
            AssertTheSameLives(back);
        }

        [Test]
        public void WhoeverComesBackStaysAlsoWhenTheOldOneIsReportedLostTwice([Values] bool isTheHosts)
        {
            Pc lost = Joined(2), friend = Joined(3, 163.5f);
            IsLostHearing(lost, TellsLife);
            host.Hurt(2, 10, HurtFrom.Boss);
            IsGone(lost);
            int again = 0;
            friend.WhileTold = message =>
            {
                if (message[0] != TellsLifeGone)
                    return;
                again++;
                host.Disconnect(2);
            };
            var character = new SavedCharacter(lost.Character.Id, "Reed", new Bag());
            Pc back = isTheHosts ? JoinedHere(2, 160.5f, character) : Joined(2, character: character);
            Play(0.5);
            Assert.AreEqual(1, again, "only the old one went");
            Assert.IsTrue(host.IsIn(2) && back.Guest.IsIn);
            AssertTheSameLives(friend);
        }

        [Test]
        public void AfterASendThatFailedWhoeverLeavesIsGoneAtOnce()
        {
            Pc lost = Joined(2);
            Joined(3, 163.5f);
            lost.WhileTold = _ => throw new InvalidOperationException("The line is closed.");
            Assert.Throws<InvalidOperationException>(() => host.Hurt(2, 10, HurtFrom.Boss));
            // As when the World is closed: no Tick comes after it.
            host.Disconnect(2);
            host.Disconnect(3);
            Assert.IsFalse(host.IsIn(2) || host.IsIn(3));
            Assert.IsFalse(visits.IsHere(lost.Character.Id), "their bag is put away");
        }

        [Test]
        public void AlsoWhenTheHostsOwnPlayerSendsThemAwayOverWhatItHears()
        {
            Pc wick = JoinedHere(1, 158.5f, With()), owner = Joined(2, character: Armed(ItemKind.GrumpyBox)), friend = Joined(3, 170.5f);
            PutBox(owner, new Spot(162, Ground));
            wick.Guest.TunePlays += (player, from) => host.Disconnect(player);
            int before = friend.ToGuest.Sent.Count;
            Dummy(164);
            Play(0.5);
            IsGone(owner);
            Assert.IsFalse(host.IsIn(2));
            List<byte> heard = friend.ToGuest.Sent.Skip(before).Select(message => message[0]).ToList();
            Assert.Greater(heard.IndexOf(TellsTune), -1);
            Assert.Greater(heard.IndexOf(TellsLifeGone), heard.IndexOf(TellsTune), "nothing of them after that");
            Play(0.5);
            AssertTheSameLives(friend);
        }
    }
}
