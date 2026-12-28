using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private Pc WearingFinds(bool local, params ItemKind[] kinds)
        {
            SavedCharacter who = With(kinds.Select(kind => new Stack(kind, 1)).ToArray());
            for (int i = 0; i < kinds.Length; i++)
            {
                Assert.IsTrue(who.Bag.Wear(10 + i, kinds[i], Accessory(i)));
                Assert.IsTrue(who.Bag.SetHidden(Accessory(i), true));
            }
            return local ? JoinedHere(1, 160.5f, who) : Joined(1, character: who);
        }

        [Test]
        public void FeltSolesSilenceFeetForEveryListenerEvenWhenHidden([Values] bool local)
        {
            Pc reed = WearingFinds(local, ItemKind.FeltSoles, ItemKind.FeltSoles);
            Pc wick = Joined(2, 170);
            foreach (Pc listener in pcs)
            {
                Assert.IsTrue(listener.Guest.SilentFeet(1));
                Assert.IsFalse(listener.Guest.SilentFeet(2));
                Assert.IsFalse(listener.Guest.WornBy(1).ContainsKey(Accessory(0)));
            }
            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(0), reed.Body));
            Play(0.4);
            Assert.IsTrue(wick.Guest.SilentFeet(1));
            wick.ToGuest.StandStillUntil(now + 0.5);
            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(1), reed.Body));
            Play(0.3);
            Assert.IsTrue(wick.Guest.SilentFeet(1));
            Play(0.3);
            Assert.IsFalse(wick.Guest.SilentFeet(1));
            Assert.IsFalse(reed.Guest.SilentFeet(1));
        }

        [Test]
        public void FeltSolesLetAnOwletSleepUntilItSeesAFriend()
        {
            WearingFinds(true, ItemKind.FeltSoles);
            var mind = new OwletMind();
            var here = new Body(162.5f, Ground + 0.4f, 1, 1);
            mind.Passes(Tick, host.OwletSees(mind, here));
            Assert.IsTrue(mind.IsAsleep);
            Pc wick = Joined(2, 176.5f);
            mind.Passes(Tick, host.OwletSees(mind, here));
            Assert.IsFalse(mind.IsAsleep);
            Leave(wick);
            Assert.IsTrue(host.OwletSees(mind, here));
        }

        [Test]
        public void FeltSolesLeaveWithTheWearerAndFallSilentOnlyAfterConfirmation()
        {
            Pc wick = JoinedHere(2, 165, With());
            Pc reed = Joined(1, character: WithAccessories());
            reed.ToHost.StandStillUntil(now + 0.5);
            Assert.AreEqual(Refusal.None, reed.Guest.Wear(10, reed.Body));
            Play(0.3);
            Assert.IsFalse(reed.Guest.SilentFeet(1));
            Assert.IsFalse(wick.Guest.SilentFeet(1));
            Play(0.5);
            Assert.IsTrue(wick.Guest.SilentFeet(1));
            Leave(reed);
            Assert.IsFalse(wick.Guest.SilentFeet(1));
            Joined(1);
            Assert.IsFalse(wick.Guest.SilentFeet(1));
        }

        [Test]
        public void FeltSolesIgnoreBrokenFeetAndLightMessagesAndStopOnFalling()
        {
            WearingFinds(true, ItemKind.FeltSoles);
            Pc wick = Joined(2);
            byte[] state = wick.ToGuest.Sent.Last(b => b[0] == 161 && BitConverter.ToInt32(b, 1) == 1);
            Assert.AreEqual(14, state.Length);
            byte[] loud = (byte[])state.Clone();
            loud[5] = 0;
            wick.Guest.Hear(loud.Append((byte)0).ToArray());
            foreach (double bad in new[] { double.NaN, double.PositiveInfinity, -1 })
            {
                BitConverter.GetBytes(bad).CopyTo(loud, 6);
                wick.Guest.Hear(loud);
                Assert.IsTrue(wick.Guest.SilentFeet(1));
            }
            host.Hurt(1, 200, HurtFrom.Boss);
            Play(0.4);
            Assert.IsFalse(wick.Guest.SilentFeet(1));
            state = (byte[])state.Clone();
            state[5] = 2;
            wick.Guest.Hear(state);
            Assert.IsFalse(wick.Guest.SilentFeet(1));
        }
    }
}
