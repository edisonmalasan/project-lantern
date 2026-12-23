using System;
using System.Collections;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using FishNet.Managing;
using FishNet.Transporting;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Lantern.Tests
{
    /// <summary>
    /// A Host and a Guest in this one Unity process, talking over the local connection on a free port.
    /// Use it like this: new rig, optionally SimulateBadConnection, yield Connect, test, yield Shutdown.
    /// As on two PCs, each side has its own physics space: what a test builds is solid for the Host only, until
    /// AlsoForGuest gives the Guest the same.
    /// </summary>
    public sealed class HostGuestRig
    {
        private const float TimeoutSeconds = 10f;

        public NetworkManager Host { get; }
        public NetworkManager Guest { get; }

        private readonly ushort port = FreeUdpPort();
        private readonly GuestSpace guestSpace = GuestSpace.Create();

        public HostGuestRig()
        {
            Host = CreateNetwork("Host");
            Guest = CreateNetwork("Guest");
        }

        /// <summary>
        /// Gives the Guest's side a copy of this scenery: only what is solid or catches a fall, without pictures.
        /// It is switched on and off and removed with the original, but does not move with it.
        /// </summary>
        public void AlsoForGuest(GameObject scenery) => guestSpace.Copy(scenery);

        /// <summary>Takes this scenery from the Host's side to the Guest's.</summary>
        public void OnlyForGuest(GameObject scenery) => guestSpace.Take(scenery);

        /// <summary>
        /// Delays and drops what both sides send. Loss is 0 to 1. A lost unreliable message is gone;
        /// a "lost" reliable message arrives 30% later, as a resend would.
        /// </summary>
        public void SimulateBadConnection(int roundTripMs = 150, double packetLoss = 0.02)
        {
            foreach (NetworkManager network in new[] { Host, Guest })
            {
                var simulator = network.TransportManager.LatencySimulator;
                simulator.SetLatency(roundTripMs / 2);
                simulator.SetPacketLoss(packetLoss);
                simulator.SetEnabled(true);
            }
        }

        /// <summary>
        /// Starts both and waits until each side has both Lantern Spirits. beforeGuestJoins runs while
        /// the Host is still alone, for testing what someone joining late sees.
        /// </summary>
        public IEnumerator Connect(Func<IEnumerator> beforeGuestJoins = null)
        {
            Assert.IsTrue(Host.ServerManager.StartConnection(), "The Host could not start its server.");
            yield return WaitUntil(() => Host.IsServerStarted, "the Host's server to start");

            Host.ClientManager.StartConnection("127.0.0.1", port);
            yield return WaitUntil(() => Host.IsClientStarted, "the Host to join its own game");
            if (beforeGuestJoins != null)
            {
                yield return WaitUntil(() => SpiritsSeenBy(Host).Length == 1, "the Host's Lantern Spirit");
                yield return beforeGuestJoins();
            }

            Guest.ClientManager.StartConnection("127.0.0.1", port);
            yield return WaitUntil(() => Guest.IsClientStarted, "the Guest to connect");
            yield return WaitUntil(
                () => SpiritsSeenBy(Host).Length == 2 && SpiritsSeenBy(Guest).Length == 2,
                "both sides to see two Lantern Spirits");
        }

        /// <summary>The Lantern Spirits that exist on this side's screen.</summary>
        public static LanternSpirit[] SpiritsSeenBy(NetworkManager network) =>
            network.ClientManager.Objects.Spawned.Values
                .Select(spawned => spawned.GetComponent<LanternSpirit>())
                .Where(spirit => spirit != null)
                .ToArray();

        /// <summary>Waits for something to become true, and fails the test instead of hanging.</summary>
        public static IEnumerator WaitUntil(Func<bool> condition, string what, float seconds = TimeoutSeconds)
        {
            float deadline = Time.realtimeSinceStartup + seconds;
            while (!condition())
            {
                if (Time.realtimeSinceStartup > deadline)
                    Assert.Fail($"Timed out after {seconds} s waiting for {what}.");
                yield return null;
            }
        }

        /// <summary>Disconnects and removes everything, so the next test starts from nothing.</summary>
        public IEnumerator Shutdown()
        {
            Guest.ClientManager.StopConnection();
            Host.ClientManager.StopConnection();
            Host.ServerManager.StopConnection(true);

            yield return WaitUntil(
                () => Stopped(Guest) && Stopped(Host) && !Host.ServerManager.Started,
                "the Host and Guest to stop");

            Object.Destroy(Guest.gameObject);
            Object.Destroy(Host.gameObject);
            yield return null;

            // FishNet may keep despawned objects for reuse. Remove any so they cannot leak into the next test.
            foreach (LanternSpirit leftover in Object.FindObjectsByType<LanternSpirit>(FindObjectsInactive.Include))
                Object.Destroy(leftover.gameObject);
            yield return null;
            yield return guestSpace.Remove();
        }

        private static bool Stopped(NetworkManager network) =>
            network.TransportManager.Transport.GetConnectionState(false) == LocalConnectionState.Stopped;

        private NetworkManager CreateNetwork(string name)
        {
            var prefab = Resources.Load<NetworkManager>("LanternNetwork");
            Assert.IsNotNull(prefab, "Resources/LanternNetwork.prefab is missing.");

            NetworkManager network = name == "Guest" ? guestSpace.CreateNetwork(prefab) : Object.Instantiate(prefab);
            network.name = name;

            Transport transport = network.TransportManager.Transport;
            transport.SetPort(port);
            transport.SetServerBindAddress("127.0.0.1", IPAddressType.IPv4);
            return network;
        }

        private static ushort FreeUdpPort()
        {
            using var socket = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
            return (ushort)((IPEndPoint)socket.Client.LocalEndPoint).Port;
        }
    }
}
