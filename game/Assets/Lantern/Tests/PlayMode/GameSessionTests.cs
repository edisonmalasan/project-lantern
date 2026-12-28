using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using FishNet.Managing;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>
    /// Several sessions in this one Unity process, each a player's copy of the game without its scenes,
    /// talking over the local connection on a free port.
    /// </summary>
    public sealed class GameSessionTests
    {
        private readonly List<GameSession> sessions = new();
        private ushort port;

        [SetUp]
        public void PickPort() => port = FreeUdpPort();

        [UnityTearDown]
        public IEnumerator EndAllSessions()
        {
            // Guests first, so that nobody is waiting for a Host that is already gone.
            for (int i = sessions.Count - 1; i >= 0; i--)
            {
                GameSession session = sessions[i];
                if (session.Network != null)
                    session.Network.gameObject.SetActive(true);
                session.Leave();
                yield return Ended(session);
                Object.Destroy(session.gameObject);
            }

            sessions.Clear();
            yield return null;
            foreach (LanternSpirit leftover in Object.FindObjectsByType<LanternSpirit>(FindObjectsInactive.Include))
                Object.Destroy(leftover.gameObject);
            yield return null;
        }

        [UnityTest]
        public IEnumerator PlayingAloneGivesOneLanternSpirit()
        {
            GameSession host = NewSession();

            host.Play();
            yield return Playing(host);

            yield return Sees(host, 1);
            Assert.IsTrue(host.IsHost);
        }

        [UnityTest]
        public IEnumerator GuestJoinsAndBothSeeTwoLanternSpirits()
        {
            GameSession host = NewSession(), guest = NewSession();
            yield return HostAndGuest(host, guest);

            yield return Sees(host, 2);
            yield return Sees(guest, 2);
        }

        [UnityTest]
        public IEnumerator ThirdPlayerIsToldTheGameIsFull()
        {
            GameSession host = NewSession(), guest = NewSession(), third = NewSession();
            yield return HostAndGuest(host, guest);

            third.Join(GameSession.DefaultAddress);
            yield return Ended(third);

            Assert.AreEqual(SessionEnd.GameFull, third.LastEnd);
            Assert.AreEqual("This game is full.\n2 can play here at the same time.", UiText.Message(third.LastEnd));
            Assert.AreEqual(SessionState.Playing, guest.State);
            yield return Sees(host, 2);
            yield return Sees(guest, 2);
        }

        [UnityTest]
        public IEnumerator TheThirdPlayerIsStillToldOnASlowConnectionAndTheOthersCanCarryOn()
        {
            GameSession host = NewSession(), guest = NewSession(), third = NewSession();
            yield return HostAndGuest(host, guest);
            Slow(host);

            third.Join(GameSession.DefaultAddress);
            Slow(third);
            yield return Ended(third);

            Assert.AreEqual(SessionEnd.GameFull, third.LastEnd);
            yield return Sees(host, 2);

            // The place is free again once the Guest goes.
            guest.Leave();
            yield return Ended(guest);
            yield return Sees(host, 1);
            third.Join(GameSession.DefaultAddress);
            yield return Playing(third);
            yield return Sees(third, 2);
        }

        [UnityTest]
        public IEnumerator GuestsWhoArriveBeforeTheHostsOwnPlayerCannotTakeTheHostsPlace()
        {
            var rig = new HostGuestRig();
            try
            {
                ushort rigPort = rig.Host.TransportManager.Transport.GetPort();
                Assert.IsTrue(rig.Host.ServerManager.StartConnection());
                yield return HostGuestRig.WaitUntil(() => rig.Host.IsServerStarted, "the Host's server to start");
                GameSession first = NewSession(rigPort), second = NewSession(rigPort);

                first.Join(GameSession.DefaultAddress);
                yield return Playing(first);
                second.Join(GameSession.DefaultAddress);
                yield return Ended(second);
                Assert.AreEqual(SessionEnd.GameFull, second.LastEnd);

                rig.Host.ClientManager.StartConnection(GameSession.DefaultAddress, rigPort);
                yield return HostGuestRig.WaitUntil(
                    () => HostGuestRig.SpiritsSeenBy(rig.Host).Length == 2, "the Host's own player to get in");

                first.Leave();
                yield return Ended(first);
            }
            finally
            {
                rig.Host.ClientManager.StopConnection();
                rig.Host.ServerManager.StopConnection(true);
                Object.Destroy(rig.Host.gameObject);
                Object.Destroy(rig.Guest.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator WhenTheGuestLeavesTheHostKeepsPlaying()
        {
            GameSession host = NewSession(), guest = NewSession();
            yield return HostAndGuest(host, guest);

            guest.Leave();
            yield return Ended(guest);

            yield return Sees(host, 1);
            Assert.AreEqual(SessionState.Playing, host.State);
            Assert.AreEqual(SessionEnd.Left, guest.LastEnd);
        }

        [UnityTest]
        public IEnumerator WhenTheHostLeavesTheGuestIsToldAndCanJoinAgain()
        {
            GameSession host = NewSession(), guest = NewSession();
            yield return HostAndGuest(host, guest);

            host.Leave();
            yield return Ended(guest);
            yield return Ended(host);

            Assert.AreEqual(SessionEnd.HostLeft, guest.LastEnd);
            Assert.AreEqual("The Host left the game.", UiText.Message(guest.LastEnd));

            yield return HostAndGuest(host, guest);
            yield return Sees(guest, 2);
        }

        [UnityTest]
        public IEnumerator WhenTheHostStopsRespondingTheGuestIsTold()
        {
            GameSession host = NewSession(), guest = NewSession();
            yield return HostAndGuest(host, guest);

            // A frozen or crashed game: it sends nothing more, not even a goodbye.
            host.Network.gameObject.SetActive(false);
            yield return Ended(guest, seconds: 15f);

            Assert.AreEqual(SessionEnd.ConnectionLost, guest.LastEnd);
        }

        [UnityTest]
        public IEnumerator WhenAGuestStopsRespondingTheHostCarriesOnAndTheirPlaceIsFreed()
        {
            GameSession host = NewSession(), guest = NewSession(), next = NewSession();
            yield return HostAndGuest(host, guest);
            yield return Sees(host, 2);

            // A frozen or crashed game: it sends nothing more, not even a goodbye.
            float frozen = Time.realtimeSinceStartup;
            guest.Network.gameObject.SetActive(false);
            yield return HostGuestRig.WaitUntil(
                () => SpiritsSeenBy(host.Network) == 1, "the frozen Guest to be removed", 15f);

            Assert.Greater(Time.realtimeSinceStartup - frozen, 5f, "A short stall should not remove a Guest.");
            Assert.AreEqual(SessionState.Playing, host.State);
            next.Join(GameSession.DefaultAddress);
            yield return Playing(next);
            yield return Sees(host, 2);
            yield return Sees(next, 2);
        }

        [UnityTest]
        public IEnumerator JoiningWhereNobodyIsHostingGivesUpAndPlayStillWorks()
        {
            GameSession player = NewSession();

            float asked = Time.realtimeSinceStartup;
            player.Join(GameSession.DefaultAddress);
            yield return Ended(player, seconds: 12f);

            Assert.AreEqual(SessionEnd.CouldNotJoin, player.LastEnd);
            Assert.Less(Time.realtimeSinceStartup - asked, 10f);

            player.Play();
            yield return Playing(player);
            yield return Sees(player, 1);
        }

        [UnityTest]
        public IEnumerator AMissingOrMisspeltAddressIsReported()
        {
            GameSession player = NewSession();

            foreach (string address in new[] { "", "   ", "not an address!" })
            {
                player.Join(address);
                yield return Ended(player, seconds: 12f);
                Assert.AreEqual(SessionEnd.BadAddress, player.LastEnd, $"address '{address}'");
            }
        }

        [UnityTest]
        public IEnumerator ASecondHostOnTheSamePortIsToldItCouldNotStart()
        {
            GameSession first = NewSession(), second = NewSession();
            first.Play();
            yield return Playing(first);

            // FishNet reports the taken port as an error of its own.
            LogAssert.Expect(LogType.Error, new Regex("Server failed to start"));
            second.Play();
            yield return Ended(second, seconds: 12f);

            Assert.AreEqual(SessionEnd.CouldNotHost, second.LastEnd);
            Assert.AreEqual(SessionState.Playing, first.State);
        }

        /// <summary>150 ms round trip and 2% loss, as HostGuestRig does it.</summary>
        private static void Slow(GameSession session)
        {
            var simulator = session.Network.TransportManager.LatencySimulator;
            simulator.SetLatency(75);
            simulator.SetPacketLoss(0.02);
            simulator.SetEnabled(true);
        }

        private GameSession NewSession() => NewSession(port);

        private GameSession NewSession(ushort onPort)
        {
            GameSession session = GameSession.Create(changesScenes: false, onPort);
            sessions.Add(session);
            return session;
        }

        private static IEnumerator HostAndGuest(GameSession host, GameSession guest)
        {
            host.Play();
            yield return Playing(host);
            guest.Join(GameSession.DefaultAddress);
            yield return Playing(guest);
        }

        private static IEnumerator Playing(GameSession session) =>
            HostGuestRig.WaitUntil(() => session.State == SessionState.Playing, "the session to be playing");

        private static IEnumerator Ended(GameSession session, float seconds = 10f) =>
            HostGuestRig.WaitUntil(() => session.State == SessionState.Idle, "the session to end", seconds);

        private static IEnumerator Sees(GameSession session, int spirits) =>
            HostGuestRig.WaitUntil(() => SpiritsSeenBy(session.Network) == spirits, $"{spirits} Lantern Spirits");

        private static int SpiritsSeenBy(NetworkManager network) => HostGuestRig.SpiritsSeenBy(network).Length;

        private static ushort FreeUdpPort()
        {
            using var socket = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
            return (ushort)((IPEndPoint)socket.Client.LocalEndPoint).Port;
        }
    }
}
