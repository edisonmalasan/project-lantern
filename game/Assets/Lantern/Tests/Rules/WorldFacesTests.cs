using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What everybody looks like in a World (#88). The face itself and its file are FaceTests' matter.
    public sealed partial class WorldMessagesTests
    {
        private static readonly Face BlueReed = new Face(MaskShape.Reed, FlameShape.Glim, FlameColour.Blue);

        private static SavedCharacter Looking(Face face)
        {
            SavedCharacter who = NewCharacter("Moss");
            who.Face = face;
            return who;
        }

        private void AssertTheSameFaces(params (int Player, Face? Face)[] faces)
        {
            foreach (Pc pc in pcs)
                foreach ((int player, Face? face) in faces)
                    Assert.AreEqual(face, pc.Guest.FaceOf(player), $"player {pc.Player} of player {player}");
        }

        [Test]
        public void EverybodySeesEveryFaceAlsoWhoeverComesInLater([Values] bool isTheHosts)
        {
            Face first = new Face(MaskShape.Glim, FlameShape.Tallow, FlameColour.Green), second = BlueReed;
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, Looking(first)) : Joined(1, character: Looking(first));
            AssertTheSameFaces((1, first), (2, null));
            Joined(2, 163.5f, Looking(second));
            AssertTheSameFaces((1, first), (2, second), (3, null));
            Assert.AreEqual(first, reed.Character.Face);
        }

        [Test]
        public void FourWhoAllBringTheSameColourGetFourAndTheirCharactersKeepTheirs([Values] FlameColour colour)
        {
            Face face = BlueReed.With(colour);
            FlameColour[] others = Enum.GetValues(typeof(FlameColour)).Cast<FlameColour>().Where(one => one != colour).ToArray();
            JoinedHere(1, 160.5f, Looking(face));
            for (int player = 2; player <= 4; player++)
                Joined(player, 158.5f + player, Looking(face));

            AssertTheSameFaces((1, face), (2, face.With(others[0])), (3, face.With(others[1])), (4, face.With(others[2])));
            foreach (Pc pc in pcs)
                Assert.AreEqual(face, pc.Character.Face, "for this visit only");
        }

        [Test]
        public void WhoeverLeavesFreesTheirColourAndGetsTheirOwnBackWhenItIsFree()
        {
            Pc first = Joined(1, character: Looking(BlueReed)), second = Joined(2, 163.5f, Looking(BlueReed));
            AssertTheSameFaces((1, BlueReed), (2, BlueReed.With(FlameColour.Gold)));
            Leave(first);
            Play(0.5);
            AssertTheSameFaces((1, null), (2, BlueReed.With(FlameColour.Gold)));

            // Nobody changes colour while they are here. What is free is for whoever comes.
            Joined(3, 161.5f, Looking(BlueReed.With(FlameColour.Gold)));
            AssertTheSameFaces((2, BlueReed.With(FlameColour.Gold)), (3, BlueReed.With(FlameColour.Green)));
            Leave(second);
            Play(0.5);
            Joined(2, 163.5f, Looking(BlueReed));
            AssertTheSameFaces((2, BlueReed), (3, BlueReed.With(FlameColour.Green)));
        }

        [Test]
        public void WhatTheHostSaysOfABagDoesNotChangeTheFace()
        {
            Joined(1, character: Looking(BlueReed));
            Pc second = Joined(2, 163.5f, Looking(BlueReed));
            Assert.AreEqual(BlueReed, host.WhoIs(2).Face, "The other colour is for this visit only.");
            // All of the character comes from the Host then, in one piece.
            host.WhoIs(2).Coins = 9;
            second.Character.Follow(host.WhoIs(2).Pack());
            Assert.AreEqual((9, BlueReed), (second.Character.Coins, second.Character.Face));
            Assert.AreEqual(BlueReed.With(FlameColour.Gold), second.Guest.FaceOf(2));
        }

        [Test]
        public void AFaceThatNobodyKnowsIsNotHeard()
        {
            Pc reed = Joined(1, character: Looking(BlueReed));
            byte[] said = reed.ToGuest.Sent.Single(message => message[0] == 130);
            Assert.AreEqual(8, said.Length);
            foreach (int at in new[] { 5, 6, 7 })
            {
                var wrong = (byte[])said.Clone();
                wrong[5] = 0;
                wrong[at] = 4;
                reed.Guest.Hear(wrong);
                Assert.AreEqual(BlueReed, reed.Guest.FaceOf(1), $"byte {at}");
            }
            said[5] = (byte)MaskShape.Tallow;
            reed.Guest.Hear(said);
            Assert.AreEqual(MaskShape.Tallow, reed.Guest.FaceOf(1).Value.Mask, "the same with nothing wrong is heard");
        }
    }
}
