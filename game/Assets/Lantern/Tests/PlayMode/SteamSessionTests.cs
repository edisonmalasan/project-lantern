using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using FishNet.Managing;
using FishNet.Managing.Transporting;
using FishNet.Transporting;
using Lantern.Steam;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>
    /// The session with Steam, using stand-ins and the local network. None of this proves that real Steam works.
    /// </summary>
    public sealed class SteamSessionTests
    {
        private const ulong HostId = 111, FriendId = 222, OtherId = 333;
        private const ulong MyLobby = 1, FriendsLobby = 2, OthersLobby = 3;

        private readonly List<GameSession> sessions = new();
        private readonly List<SteamStandIn> standIns = new();
        private ushort port;

        [SetUp]
        public void PickPort()
        {
            using var socket = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
            port = (ushort)((IPEndPoint)socket.Client.LocalEndPoint).Port;
        }

        [UnityTearDown]
        public IEnumerator EndAllSessions()
        {
            // Guests first, so that nobody is waiting for a Host that is already gone.
            for (int i = sessions.Count - 1; i >= 0; i--)
            {
                GameSession session = sessions[i];
                session.Leave();
                yield return Ended(session);
                Object.Destroy(session.gameObject);
            }

            sessions.Clear();
            yield return null;
            foreach (SteamStandIn standIn in standIns)
                Object.Destroy(standIn.Service.gameObject);
            standIns.Clear();
            foreach (LanternSpirit leftover in Object.FindObjectsByType<LanternSpirit>(FindObjectsInactive.Include))
                Object.Destroy(leftover.gameObject);
            yield return null;
        }

        [Test]
        public void TheSteamNetworkConnectsThroughSteamsRelay()
        {
            var steam = Resources.Load<NetworkManager>(new SteamSetup().NetworkPrefab);
            Assert.IsNotNull(steam, "Resources/LanternNetworkSteam.prefab is missing.");

            Transport transport = steam.GetComponent<TransportManager>().Transport;
            Assert.IsInstanceOf<FishySteamworks.FishySteamworks>(transport);
            StringAssert.Contains("\"_peerToPeer\":true", JsonUtility.ToJson(transport));
            Assert.IsNotNull(steam.GetComponent<RoomDoor>());
            Assert.AreEqual("76561198000000000", new SteamSetup().Address(76561198000000000));

            var local = Resources.Load<NetworkManager>("LanternNetwork");
            Assert.IsInstanceOf<FishNet.Transporting.Tugboat.Tugboat>(local.GetComponent<TransportManager>().Transport);
        }

        [UnityTest]
        public IEnumerator WithoutSteamPlayStillWorksAndInviteSaysWhatToDo()
        {
            SteamStandIn steam = NewStandIn(network: null);
            steam.Steam.Running = false;
            GameSession host = NewSession(steam), guest = NewSession();
            host.ListenForInvites();
            Assert.AreEqual("", host.Notice, "A missing Steam should not be announced.");

            yield return HostAndGuest(host, guest);
            yield return Sees(host, 2);
            Assert.AreEqual("", host.Notice);

            host.Invite();

            StringAssert.StartsWith(SteamService.NotRunningMessage, host.Notice);
            StringAssert.Contains(UiText.ThenHostAgain, host.Notice);
            Assert.AreEqual(0, steam.Lobbies.Created);
        }

        [UnityTest]
        public IEnumerator ACopyWithoutTheSteamFileSaysSoAndStopsLooking()
        {
            SteamStandIn steam = NewStandIn();
            steam.Steam.NoSteamFile = true;
            LogAssert.Expect(LogType.Warning, "[Lantern] " + SteamService.MissingFileMessage);
            GameSession host = NewSession(steam);
            host.ListenForInvites();
            host.Play();
            yield return Playing(host);

            host.Invite();

            Assert.AreEqual(SteamService.MissingFileMessage, host.Notice, "No advice to host again.");
            int asked = steam.Steam.Asked;
            yield return new WaitForSecondsRealtime(3.5f);
            host.Invite();
            Assert.AreEqual(asked, steam.Steam.Asked, "No more looking.");
        }

        [UnityTest]
        public IEnumerator AGameStartedWithoutSteamAsksForANewOne()
        {
            SteamStandIn steam = NewStandIn();
            steam.Steam.Running = false;
            GameSession host = NewSession(steam);
            host.Play();
            yield return Playing(host);

            // The player opens Steam in the middle of the game.
            steam.Steam.Running = true;
            host.Invite();
            Assert.AreEqual(UiText.StartedWithoutSteam, host.Notice);
            Assert.AreEqual(0, steam.Lobbies.Created);

            host.Leave();
            yield return Ended(host);
            host.Play();
            yield return Playing(host);
            steam.Lobbies.FinishCreate(MyLobby);
            host.Invite();

            Assert.AreEqual(MyLobby, steam.Lobbies.InvitedInto);
            Assert.AreEqual("", host.Notice);
        }

        [UnityTest]
        public IEnumerator ASessionThatCannotUseSteamSaysHowToStartOneThatCan()
        {
            GameSession host = NewSession();
            host.Play();
            yield return Playing(host);

            host.Invite();
            Assert.AreEqual(UiText.NeedsNormalStart, host.Notice);

            host.Leave();
            yield return Ended(host);
            Assert.AreEqual("", host.Notice, "A hint about inviting should not follow the player out.");
        }

        [UnityTest]
        public IEnumerator TheHostOpensALobbyOnceHostingAndCanInvite()
        {
            SteamStandIn steam = NewStandIn();
            GameSession host = NewSession(steam);
            bool serving = false;
            steam.Lobbies.Creating = () => serving = host.Network != null && host.Network.IsServerStarted;

            host.Play();
            yield return Playing(host);

            Assert.AreEqual(1, steam.Lobbies.Created);
            Assert.IsTrue(serving, "The lobby should open once the server has started.");
            Assert.AreEqual(GameSession.MaxPlayers, steam.Lobbies.MaxPlayers);

            host.Invite();
            Assert.AreEqual(UiText.StillOpeningRoom, host.Notice);
            steam.Lobbies.FinishCreate(MyLobby);
            Assert.AreEqual("", host.Notice);

            steam.Lobbies.Overlay = false;
            host.Invite();
            Assert.AreEqual(SteamLobby.NoOverlayMessage, host.Notice);

            steam.Lobbies.Overlay = true;
            host.Invite();
            Assert.AreEqual(MyLobby, steam.Lobbies.InvitedInto);
            Assert.AreEqual("", host.Notice);

            host.Leave();
            yield return Ended(host);
            CollectionAssert.AreEqual(new[] { MyLobby }, steam.Lobbies.Left);
        }

        [UnityTest]
        public IEnumerator ALobbySteamCouldNotOpenIsReportedAndTriedAgain()
        {
            SteamStandIn steam = NewStandIn();
            GameSession host = NewSession(steam);
            host.Play();
            yield return Playing(host);

            steam.Lobbies.FinishCreate(0);
            Assert.AreEqual(SteamLobby.CreateFailedMessage, host.Notice);
            Assert.AreEqual(SessionState.Playing, host.State);

            host.Invite();
            Assert.AreEqual(2, steam.Lobbies.Created);
        }

        [UnityTest]
        public IEnumerator AnInvitationAcceptedWhileIdleJoinsThatHost()
        {
            SteamStandIn hosting = NewStandIn(HostId), joining = NewStandIn(FriendId);
            GameSession host = NewSession(hosting), guest = NewSession(joining);
            host.Play();
            yield return Playing(host);
            hosting.Lobbies.FinishCreate(MyLobby);
            guest.ListenForInvites();

            Accept(joining, FriendsLobby, HostId);

            Assert.AreEqual(SessionState.Joining, guest.State);
            yield return Playing(guest);
            yield return Sees(host, 2);
            yield return Sees(guest, 2);
            CollectionAssert.AreEqual(new[] { HostId }, joining.ConnectedTo);
            Assert.AreEqual(HostId, guest.HostSteamId);
            CollectionAssert.IsEmpty(joining.Lobbies.Left);

            // A Guest is never offered an invitation to send.
            guest.Invite();
            Assert.AreEqual("", guest.Notice);
            Assert.AreEqual(0ul, joining.Lobbies.InvitedInto);

            guest.Leave();
            yield return Ended(guest);
            CollectionAssert.AreEqual(new[] { FriendsLobby }, joining.Lobbies.Left);
        }

        [UnityTest]
        public IEnumerator AGuestWhoAcceptsAnotherInvitationMovesThereAndKeepsTheNewLobby()
        {
            SteamStandIn joining = NewStandIn(FriendId);
            GameSession host = NewSession(), guest = NewSession(joining);
            host.Play();
            yield return Playing(host);
            guest.ListenForInvites();
            Accept(joining, FriendsLobby, HostId);
            yield return Playing(guest);

            // Accepting the same invitation again changes nothing.
            joining.Lobbies.Accept(FriendsLobby);
            Assert.AreEqual(SessionState.Playing, guest.State);

            Accept(joining, OthersLobby, OtherId);

            Assert.AreEqual(SessionState.Leaving, guest.State);
            yield return HostGuestRig.WaitUntil(
                () => guest.State == SessionState.Playing && guest.HostSteamId == OtherId, "the new game");
            CollectionAssert.AreEqual(new[] { HostId, OtherId }, joining.ConnectedTo);
            CollectionAssert.AreEqual(new[] { FriendsLobby }, joining.Lobbies.Left);
        }

        [UnityTest]
        public IEnumerator AHostWhoAcceptsAnInvitationSaysGoodbyeThenJoins()
        {
            SteamStandIn steam = NewStandIn(HostId);
            GameSession host = NewSession(steam), guest = NewSession();
            yield return HostAndGuest(host, guest);
            steam.Lobbies.FinishCreate(MyLobby);

            Accept(steam, FriendsLobby, FriendId);

            yield return Ended(guest);
            Assert.AreEqual(SessionEnd.HostLeft, guest.LastEnd);
            yield return HostGuestRig.WaitUntil(() => host.State == SessionState.Joining, "the join to start");
            Assert.IsFalse(host.IsHost);
            CollectionAssert.AreEqual(new[] { FriendId }, steam.ConnectedTo);
            CollectionAssert.AreEqual(new[] { MyLobby }, steam.Lobbies.Left);
        }

        [UnityTest]
        public IEnumerator AFailedJoinLeavesTheLobbyAndSaysSo()
        {
            SteamStandIn joining = NewStandIn(FriendId);
            GameSession player = NewSession(joining);
            player.ListenForInvites();

            // Nobody is hosting.
            Accept(joining, FriendsLobby, HostId);
            yield return Ended(player, seconds: 25f);

            Assert.AreEqual(SessionEnd.CouldNotJoinThroughSteam, player.LastEnd);
            StringAssert.Contains("through Steam", UiText.Message(player.LastEnd));
            CollectionAssert.AreEqual(new[] { FriendsLobby }, joining.Lobbies.Left);
        }

        [UnityTest]
        public IEnumerator AJoinThatSteamNeverAnswersIsGivenUpAfterAbout20Seconds()
        {
            // The real Steam network, on a PC where Steam was never started, says nothing back.
            SteamStandIn joining = NewStandIn(FriendId, network: null);
            GameSession player = NewSession(joining);
            player.ListenForInvites();
            LogAssert.Expect(LogType.Error, new Regex("RelayNetworkAccess could not be initialized"));

            float asked = Time.realtimeSinceStartup;
            Accept(joining, FriendsLobby, HostId);
            yield return Ended(player, seconds: 30f);

            Assert.That(Time.realtimeSinceStartup - asked, Is.InRange(19f, 25f));
            Assert.AreEqual(SessionEnd.CouldNotJoinThroughSteam, player.LastEnd);
            CollectionAssert.AreEqual(new[] { FriendsLobby }, joining.Lobbies.Left);
        }

        [UnityTest]
        public IEnumerator HostingWithSteamRunningUsesTheSteamNetwork()
        {
            SteamStandIn steam = NewStandIn(network: null);
            GameSession host = NewSession(steam);
            // Only the Steam network asks for Steam's relay, which this PC does not have.
            LogAssert.Expect(LogType.Error, new Regex("RelayNetworkAccess could not be initialized"));

            host.Play();
            yield return Ended(host);

            Assert.AreEqual(SessionEnd.CouldNotHostThroughSteam, host.LastEnd);
            Assert.AreEqual(0, steam.Lobbies.Created);
        }

        [UnityTest]
        public IEnumerator SteamStoppingClosesTheGameWhileSteamStillWorks()
        {
            SteamStandIn steam = NewStandIn();
            GameSession host = NewSession(steam);
            host.Play();
            yield return Playing(host);
            steam.Lobbies.FinishCreate(MyLobby);
            Assert.IsFalse(PortIsFree(), "The Host should be listening.");
            bool closedInTime = false;
            // Subscribed last, so it runs just before Steam shuts down.
            steam.Service.Stopping += () => closedInTime = steam.Steam.Shutdowns == 0 && PortIsFree();

            steam.Service.Stop();

            Assert.IsTrue(closedInTime, "The network should close before Steam shuts down.");
            yield return Ended(host);
            Assert.AreEqual(SessionEnd.SteamClosed, host.LastEnd);
            Assert.IsTrue(host.Network == null);
            CollectionAssert.AreEqual(new[] { MyLobby }, steam.Lobbies.Left);
            Assert.IsTrue(steam.Lobbies.Disposed);
            Assert.AreEqual(1, steam.Steam.Shutdowns);
        }

        private bool PortIsFree()
        {
            try
            {
                new UdpClient(new IPEndPoint(IPAddress.Any, port)).Dispose();
                return true;
            }
            catch (SocketException)
            {
                return false;
            }
        }

        [UnityTest]
        public IEnumerator ClosingSteamWhileHostingEndsTheGameAndPlayStillWorks()
        {
            SteamStandIn steam = NewStandIn();
            GameSession host = NewSession(steam), guest = NewSession();
            host.Play();
            yield return Playing(host);
            FakeLobbies first = steam.Lobbies;
            first.FinishCreate(MyLobby);

            // The player chooses Steam > Exit.
            steam.Steam.Running = false;
            yield return Ended(host);

            Assert.AreEqual(SessionEnd.SteamClosed, host.LastEnd);
            Assert.AreEqual(1, steam.Steam.Shutdowns);
            Assert.IsTrue(first.Disposed);
            CollectionAssert.AreEqual(new[] { MyLobby }, first.Left);

            yield return HostAndGuest(host, guest);
            yield return Sees(host, 2);
            host.Invite();
            StringAssert.StartsWith(SteamService.NotRunningMessage, host.Notice);
            guest.Leave();
            yield return Ended(guest);
            host.Leave();
            yield return Ended(host);

            steam.Steam.Running = true;
            host.Play();
            yield return Playing(host);
            Assert.AreNotSame(first, steam.Lobbies);
            Assert.AreEqual(1, steam.Lobbies.Created);
        }

        [UnityTest]
        public IEnumerator SteamClosedAndReopenedWhileWaitingIsHeardFromAgain()
        {
            SteamStandIn joining = NewStandIn(FriendId);
            GameSession player = NewSession(joining);
            player.ListenForInvites();
            FakeLobbies first = joining.Lobbies;

            joining.Steam.Running = false;
            yield return HostGuestRig.WaitUntil(() => !joining.Service.IsRunning, "Steam's closing to be noticed", 3f);
            Assert.IsTrue(first.Disposed);
            Assert.AreEqual(SessionState.Idle, player.State);
            Assert.AreEqual("", player.Notice);

            player.Play();
            yield return Playing(player);
            yield return Sees(player, 1);
            player.Leave();
            yield return Ended(player);

            // Nothing is pressed: the session looks again by itself.
            joining.Steam.Running = true;
            yield return HostGuestRig.WaitUntil(() => joining.Lobbies != first, "a new SteamLobby", 6f);

            Accept(joining, FriendsLobby, HostId);
            Assert.AreEqual(SessionState.Joining, player.State);
            CollectionAssert.AreEqual(new[] { HostId }, joining.ConnectedTo);
        }

        private static void Accept(SteamStandIn standIn, ulong lobbyId, ulong hostId)
        {
            standIn.Lobbies.AddFriendsLobby(lobbyId, SteamLobby.MarkerValue, hostId);
            standIn.Lobbies.Accept(lobbyId);
            standIn.Lobbies.FinishJoin(true);
        }

        private SteamStandIn NewStandIn(ulong myId = HostId, string network = "LanternNetwork")
        {
            var standIn = new SteamStandIn(myId, network);
            standIns.Add(standIn);
            return standIn;
        }

        private GameSession NewSession(SteamStandIn steam = null)
        {
            GameSession session = GameSession.Create(changesScenes: false, port, steam?.Setup);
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
            HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(session.Network).Length == spirits, $"{spirits} Lantern Spirits");
    }
}
