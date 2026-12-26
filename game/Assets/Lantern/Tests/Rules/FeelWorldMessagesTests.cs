using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The fixed World of the first evening, hosted and joined like any other.
    public sealed partial class WorldMessagesTests
    {
        private void HostTheFeelWorld()
        {
            harbour = FeelWorld.New(Guid.NewGuid(), "Feel");
            truth = harbour.World;
            objects = harbour.Objects;
            visits = harbour.Visits;
            loose = harbour.Loose;
            host = new WorldHost(harbour);
        }

        // Somebody who stands with their feet in this Spot.
        private Pc JoinedAt(int player, float x, int feet)
        {
            Pc pc = Connect(player, x);
            pc.Body = new Body(x, feet + 0.4f, 0.8f, 0.8f);
            host.See(player, pc.Body);
            pc.Guest.Join();
            Play(5);
            Assert.IsTrue(pc.Guest.IsIn, "they are let in");
            Assert.IsTrue(pc.Guest.Ground.Has(pc.Body), "the ground under them is there");
            return pc;
        }

        private void Move(Pc pc, float x, int feet)
        {
            pc.Body = new Body(x, feet + 0.4f, 0.8f, 0.8f);
            host.See(pc.Player, pc.Body);
            Play(5);
        }

        [Test]
        public void AGuestOfTheFeelWorldHasTheSameWorld()
        {
            HostTheFeelWorld();
            Pc reed = JoinedAt(1, 11.5f, 51);
            var seen = new HashSet<Chunk>();

            foreach ((float x, int feet) in new[] { (11.5f, 51), (100.5f, 51), (190.5f, 51), (190.5f, 35) })
            {
                Move(reed, x, feet);
                foreach (Chunk chunk in truth.Chunks.Where(reed.Guest.Ground.Has))
                {
                    seen.Add(chunk);
                    CollectionAssert.AreEqual(truth.Pack(chunk), reed.Guest.World.Pack(chunk), $"Blocks of {chunk}");
                    CollectionAssert.AreEqual(objects.Pack(chunk), reed.Guest.Objects.Pack(chunk), $"objects of {chunk}");
                }
            }

            Assert.AreEqual(truth.Chunks.Count(), seen.Count, "all of it was seen");
            Assert.AreEqual(truth.SkyFrom, reed.Guest.World.SkyFrom);
            CollectionAssert.AreEquivalent(harbour.Traps.All.Select(trap => (trap.Number, trap.Kind, trap.At)),
                reed.Guest.Traps.Values.Select(trap => (trap.Number, trap.Kind, trap.At)));
        }

        [Test]
        public void TheTrapsOfTheFeelWorldGoOffForAGuestWhoCrossesTheThread()
        {
            HostTheFeelWorld();
            Pc reed = JoinedAt(1, 180.5f, 35);
            int organ = harbour.Traps.All.Single(trap => trap.Kind == TrapKind.PinOrgan).Number;
            Assert.AreEqual(PinPhase.Idle, reed.Guest.Traps[organ].Phase);

            TrapWalk(reed, 178.5f);
            Play(0.2);

            Assert.AreNotEqual(PinPhase.Idle, reed.Guest.Traps[organ].Phase, "the organ turns its key");

            // The pins fly past whoever stands in their way.
            var flown = new HashSet<int>();
            for (int step = 0; step < 100; step++)
            {
                Play(0.02);
                for (int pin = 0; pin < PinOrgan.Pins; pin++)
                    if (reed.Guest.Traps[organ].PinAt(pin, now) != null)
                        flown.Add(pin);
            }
            Assert.AreEqual(PinOrgan.Pins, flown.Count, "every pin flew");
        }
    }
}
