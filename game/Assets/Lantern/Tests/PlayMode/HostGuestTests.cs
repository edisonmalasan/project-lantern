using System.Collections;
using System.Linq;
using FishNet.Broadcast;
using FishNet.Managing;
using FishNet.Transporting;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    public sealed class HostGuestTests
    {
        private HostGuestRig rig;

        [SetUp]
        public void CreateRig() => rig = new HostGuestRig();

        [UnityTearDown]
        public IEnumerator ShutDownRig() => rig.Shutdown();

        [UnityTest]
        public IEnumerator HostAndGuestSeeEachOthersLanternSpirit()
        {
            yield return rig.Connect();

            AssertSeesOwnAndFriends(rig.Host);
            AssertSeesOwnAndFriends(rig.Guest);
        }

        [UnityTest]
        public IEnumerator HostAndGuestSeeEachOtherWithDelayAndPacketLoss()
        {
            rig.SimulateBadConnection(roundTripMs: 150, packetLoss: 0.02);
            yield return rig.Connect();

            AssertSeesOwnAndFriends(rig.Host);
            AssertSeesOwnAndFriends(rig.Guest);
            // Proves the delay is really on: without it the round trip on one PC is far below this.
            yield return HostGuestRig.WaitUntil(
                () => rig.Guest.TimeManager.RoundTripTime >= 150,
                "the Guest to measure a round trip of at least 150 ms");
        }

        [UnityTest]
        public IEnumerator PacketLossSwitchDropsUnreliableMessages()
        {
            int unreliable = 0, reliable = 0;
            rig.Host.ServerManager.RegisterBroadcast<Ping>((_, _, channel) =>
            {
                if (channel == Channel.Unreliable) unreliable++;
                else reliable++;
            });
            yield return rig.Connect();

            rig.SimulateBadConnection(roundTripMs: 0, packetLoss: 1);
            rig.Guest.ClientManager.Broadcast(new Ping(), Channel.Unreliable);
            rig.Guest.ClientManager.Broadcast(new Ping(), Channel.Reliable);
            yield return HostGuestRig.WaitUntil(() => reliable == 1, "the reliable message");

            Assert.AreEqual(0, unreliable, "The unreliable message should have been lost.");
        }

        private static void AssertSeesOwnAndFriends(NetworkManager side)
        {
            LanternSpirit[] spirits = HostGuestRig.SpiritsSeenBy(side);

            Assert.AreEqual(1, spirits.Count(spirit => spirit.IsOwner), $"{side.name}: own Lantern Spirit");
            Assert.AreEqual(1, spirits.Count(spirit => !spirit.IsOwner), $"{side.name}: friend's Lantern Spirit");
            foreach (LanternSpirit spirit in spirits)
            {
                var shape = spirit.GetComponent<SpriteRenderer>();
                Assert.IsTrue(shape.enabled && shape.sprite != null, $"{side.name}: a Lantern Spirit has no visible shape");
            }
        }

        private struct Ping : IBroadcast
        {
        }
    }
}
