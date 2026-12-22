using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using FishNet.Managing;
using FishNet.Managing.Transporting;
using Lantern.Steam;
using NUnit.Framework;
using Steamworks;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Lantern.Tests
{
    /// <summary>The rules around Steam, checked with stand-ins. None of this proves that real Steam works.</summary>
    public sealed class SteamServiceTests
    {
        private FakeSteam api;
        private SteamService steam;

        [SetUp]
        public void CreateService()
        {
            api = new FakeSteam();
            steam = SteamService.Create(api);
        }

        [TearDown]
        public void RemoveService() => Object.DestroyImmediate(steam.gameObject);

        [Test]
        public void SaysWhenSteamIsNotRunning()
        {
            api.Running = false;
            LogAssert.Expect(LogType.Warning, new Regex("Steam is not running"));

            Assert.IsFalse(steam.TryStart());

            Assert.IsFalse(steam.IsRunning);
            Assert.AreEqual(SteamService.NotRunningMessage, steam.Problem);
            Assert.AreEqual(0, api.Starts, "Steam should not be started when it is not running.");
            Assert.AreEqual(0ul, steam.MySteamId);
        }

        [Test]
        public void PassesOnWhatSteamSaidWhenItCannotStart()
        {
            api.Error = "No App ID";
            LogAssert.Expect(LogType.Warning, new Regex("No App ID"));

            Assert.IsFalse(steam.TryStart());

            Assert.AreEqual(SteamService.StartFailedMessage + "No App ID", steam.Problem);
        }

        [Test]
        public void CanStartOnceThePlayerHasOpenedSteam()
        {
            api.Running = false;
            LogAssert.Expect(LogType.Warning, new Regex("Steam is not running"));
            steam.TryStart();
            api.Running = true;

            Assert.IsTrue(steam.TryStart());
            Assert.IsTrue(steam.TryStart());

            Assert.AreEqual(1, api.Starts);
            Assert.AreEqual("", steam.Problem);
            Assert.AreEqual(480u, api.AppId);
        }

        [UnityTest]
        public IEnumerator RunsCallbacksEveryFrameUntilStopped()
        {
            steam.TryStart();
            yield return null;
            yield return null;
            Assert.GreaterOrEqual(api.CallbackRuns, 1);

            steam.Stop();
            int runs = api.CallbackRuns;
            yield return null;

            Assert.AreEqual(runs, api.CallbackRuns);
        }

        [Test]
        public void ClosesConnectionsBeforeShuttingSteamDownOnce()
        {
            bool stillRunning = false;
            steam.Stopping += () => stillRunning = steam.IsRunning && api.Shutdowns == 0;
            steam.TryStart();

            steam.Stop();
            steam.Stop();

            Assert.IsTrue(stillRunning, "Stopping should be raised while Steam still works.");
            Assert.AreEqual(1, api.Shutdowns);
            Assert.IsFalse(steam.IsRunning);
        }

        /// <summary>The one test that uses the real Steam library. It never starts Steam.</summary>
        [Test]
        public void TheRealSteamLibraryLoadsAndReportsSteamMissing()
        {
            if (SteamAPI.IsSteamRunning())
                Assert.Ignore("Steam is running on this PC. This test checks a PC without it.");

            SteamService real = SteamService.Create(new SteamworksApi());
            LogAssert.Expect(LogType.Warning, new Regex("Steam is not running"));
            Assert.IsFalse(real.TryStart());
            Assert.AreEqual(SteamService.NotRunningMessage, real.Problem);
            Object.DestroyImmediate(real.gameObject);
        }

        private sealed class FakeSteam : ISteamApi
        {
            public bool Running = true;
            public string Error;
            public uint AppId;
            public int Starts, CallbackRuns, Shutdowns;

            public bool IsSteamRunning() => Running;

            public bool Start(uint appId, out string error)
            {
                Starts++;
                AppId = appId;
                error = Error;
                return Error == null;
            }

            public ulong MySteamId => 111;

            public void RunCallbacks() => CallbackRuns++;

            public void Shutdown() => Shutdowns++;
        }
    }

    public sealed class SteamLobbyTests
    {
        private const ulong Me = 111, Friend = 222;
        private const ulong MyLobby = 1, FriendsLobby = 2;

        private FakeLobbies api;
        private SteamLobby lobby;
        private List<ulong> hosts;

        [SetUp]
        public void CreateLobby()
        {
            api = new FakeLobbies();
            lobby = new SteamLobby(api);
            hosts = new List<ulong>();
            lobby.HostFound += hosts.Add;
        }

        [Test]
        public void TheHostGetsAMarkedFriendsLobbyForTwo()
        {
            lobby.Create();
            Assert.AreEqual(SteamLobbyState.Creating, lobby.State);
            api.FinishCreate(MyLobby);

            Assert.AreEqual(SteamLobbyState.Hosting, lobby.State);
            Assert.AreEqual(2, api.MaxPlayers);
            Assert.AreEqual(Me, lobby.HostSteamId);
            Assert.AreEqual(SteamLobby.MarkerValue, api.GetData(MyLobby, SteamLobby.MarkerKey));
            Assert.AreEqual(Me.ToString(), api.GetData(MyLobby, SteamLobby.HostKey));
        }

        [Test]
        public void SaysWhenTheLobbyCannotBeCreated()
        {
            lobby.Create();
            api.FinishCreate(0);

            Assert.AreEqual(SteamLobbyState.Idle, lobby.State);
            Assert.AreEqual(SteamLobby.CreateFailedMessage, lobby.Message);
        }

        [Test]
        public void OnlyTheHostCanOpenTheInviteWindow()
        {
            Assert.IsFalse(lobby.OpenInviteWindow());
            Assert.AreEqual(SteamLobby.NotHostingMessage, lobby.Message);

            Host();
            Assert.IsTrue(lobby.OpenInviteWindow());
            Assert.AreEqual(MyLobby, api.InvitedInto);
            Assert.AreEqual("", lobby.Message);
        }

        [Test]
        public void SaysWhenTheOverlayCannotOpen()
        {
            Host();
            api.Overlay = false;

            Assert.IsFalse(lobby.OpenInviteWindow());
            Assert.AreEqual(SteamLobby.NoOverlayMessage, lobby.Message);
        }

        [Test]
        public void AnAcceptedInvitationGivesTheHostsSteamId()
        {
            api.AddFriendsLobby(FriendsLobby, SteamLobby.MarkerValue, Friend);

            api.Accept(FriendsLobby);
            Assert.AreEqual(SteamLobbyState.Joining, lobby.State);
            api.FinishJoin(true);

            Assert.AreEqual(SteamLobbyState.Joined, lobby.State);
            Assert.AreEqual(Friend, lobby.HostSteamId);
            CollectionAssert.AreEqual(new[] { Friend }, hosts);
        }

        [Test]
        public void AcceptingTheSameInvitationAgainGivesTheHostAgain()
        {
            api.AddFriendsLobby(FriendsLobby, SteamLobby.MarkerValue, Friend);
            api.Accept(FriendsLobby);
            api.FinishJoin(true);

            api.Accept(FriendsLobby);

            CollectionAssert.AreEqual(new[] { Friend, Friend }, hosts);
        }

        [Test]
        public void AnotherGamesLobbyIsIgnoredAndTheOwnLobbyKept()
        {
            Host();
            api.AddFriendsLobby(FriendsLobby, marker: "", host: Friend);

            api.Accept(FriendsLobby);
            api.FinishJoin(true);

            Assert.AreEqual(SteamLobbyState.Hosting, lobby.State);
            Assert.AreEqual(MyLobby, lobby.LobbyId);
            Assert.AreEqual(SteamLobby.WrongGameMessage, lobby.Message);
            CollectionAssert.AreEqual(new[] { FriendsLobby }, api.Left);
            CollectionAssert.IsEmpty(hosts);
        }

        [Test]
        public void SaysWhenTheFriendsLobbyCannotBeJoined()
        {
            api.Accept(FriendsLobby);
            api.FinishJoin(false);

            Assert.AreEqual(SteamLobbyState.Idle, lobby.State);
            Assert.AreEqual(SteamLobby.JoinFailedMessage, lobby.Message);
            CollectionAssert.IsEmpty(hosts);
        }

        [Test]
        public void JoiningAFriendLeavesTheOwnLobby()
        {
            Host();
            api.AddFriendsLobby(FriendsLobby, SteamLobby.MarkerValue, Friend);

            api.Accept(FriendsLobby);
            api.Accept(FriendsLobby);
            api.FinishJoin(true);

            CollectionAssert.AreEqual(new[] { MyLobby }, api.Left);
            Assert.AreEqual(FriendsLobby, lobby.LobbyId);
            Assert.AreEqual(1, hosts.Count);
        }

        [Test]
        public void ALateAnswerAfterLeavingDoesNotPutThePlayerBack()
        {
            lobby.Create();
            lobby.Leave();
            api.FinishCreate(MyLobby);
            api.AddFriendsLobby(FriendsLobby, SteamLobby.MarkerValue, Friend);
            api.Accept(FriendsLobby);
            lobby.Leave();
            api.FinishJoin(true);

            Assert.AreEqual(SteamLobbyState.Idle, lobby.State);
            Assert.AreEqual(0ul, lobby.LobbyId);
            CollectionAssert.AreEqual(new[] { MyLobby, FriendsLobby }, api.Left);
            CollectionAssert.IsEmpty(hosts);
        }

        [Test]
        public void DisposingLeavesTheLobbyAndStopsListening()
        {
            Host();

            lobby.Dispose();
            api.Accept(FriendsLobby);

            CollectionAssert.AreEqual(new[] { MyLobby }, api.Left);
            Assert.AreEqual(SteamLobbyState.Idle, lobby.State);
            Assert.IsTrue(api.Disposed);
        }

        private void Host()
        {
            lobby.Create();
            api.FinishCreate(MyLobby);
        }

        private sealed class FakeLobbies : ISteamLobbyApi
        {
            public readonly List<ulong> Left = new List<ulong>();
            public int MaxPlayers;
            public ulong InvitedInto;
            public bool Overlay = true;
            public bool Disposed;

            private readonly Dictionary<(ulong, string), string> data = new Dictionary<(ulong, string), string>();
            private Action<ulong> createDone;
            private Action<bool> joinDone;

            public ulong MySteamId => Me;

            public event Action<ulong> InviteAccepted;

            public void Accept(ulong lobbyId) => InviteAccepted?.Invoke(lobbyId);

            public void AddFriendsLobby(ulong lobbyId, string marker, ulong host)
            {
                SetData(lobbyId, SteamLobby.MarkerKey, marker);
                SetData(lobbyId, SteamLobby.HostKey, host.ToString());
            }

            public void CreateFriendsOnlyLobby(int maxPlayers, Action<ulong> done)
            {
                MaxPlayers = maxPlayers;
                createDone = done;
            }

            public void FinishCreate(ulong lobbyId) => createDone(lobbyId);

            public void JoinLobby(ulong lobbyId, Action<bool> done) => joinDone = done;

            public void FinishJoin(bool joined) => joinDone(joined);

            public void LeaveLobby(ulong lobbyId) => Left.Add(lobbyId);

            public void SetData(ulong lobbyId, string key, string value) => data[(lobbyId, key)] = value;

            public string GetData(ulong lobbyId, string key) =>
                data.TryGetValue((lobbyId, key), out string value) ? value : "";

            public bool OpenInviteWindow(ulong lobbyId)
            {
                if (Overlay)
                    InvitedInto = lobbyId;
                return Overlay;
            }

            public void Dispose() => Disposed = true;
        }
    }

    /// <summary>
    /// Uses real Steam, so it only runs when picked by hand in the Test Runner window, with Steam open.
    /// One account is enough. It opens a lobby, reads the mark back and shuts Steam down again.
    /// </summary>
    public sealed class RealSteamTests
    {
        [UnityTest, Explicit("Starts real Steam. Run it by hand with Steam open.")]
        public IEnumerator RealSteamOpensAMarkedLobby()
        {
            SteamService steam = SteamService.Create(new SteamworksApi());
            Assert.IsTrue(steam.TryStart(), steam.Problem);
            var api = new SteamworksLobbyApi();
            var lobby = new SteamLobby(api);
            steam.Stopping += lobby.Dispose;

            lobby.Create();
            yield return HostGuestRig.WaitUntil(
                () => lobby.State != SteamLobbyState.Creating, "Steam to create a lobby", 30);

            Assert.AreEqual(SteamLobbyState.Hosting, lobby.State, lobby.Message);
            Assert.AreEqual(steam.MySteamId, lobby.HostSteamId);
            Assert.AreEqual(SteamLobby.MarkerValue, api.GetData(lobby.LobbyId, SteamLobby.MarkerKey));

            steam.Stop();
            Object.Destroy(steam.gameObject);
        }
    }

    /// <summary>What can be checked of the Steam connection for FishNet on a PC without Steam.</summary>
    public sealed class SteamTransportTests
    {
        [UnityTest]
        public IEnumerator FishNetAcceptsFishySteamworksAndItRefusesToStartWithoutSteam()
        {
            // The network wakes up only once it leaves this inactive parent, after the connection is swapped.
            var holder = new GameObject("Holder");
            holder.SetActive(false);
            NetworkManager network = Object.Instantiate(Resources.Load<NetworkManager>("LanternNetwork"), holder.transform);
            var transport = network.gameObject.AddComponent<FishySteamworks.FishySteamworks>();
            network.GetComponent<TransportManager>().Transport = transport;
            network.transform.SetParent(null);
            yield return null;

            Assert.AreSame(transport, network.TransportManager.Transport);
            LogAssert.Expect(LogType.Error, new Regex("RelayNetworkAccess could not be initialized"));
            Assert.IsFalse(network.ServerManager.StartConnection());

            Object.Destroy(network.gameObject);
            Object.Destroy(holder);
            yield return null;
        }

        [UnityTest]
        public IEnumerator ALocalGameDoesNotStartSteam()
        {
            var rig = new HostGuestRig();
            yield return rig.Connect();

            Assert.IsFalse(CallbackDispatcher.IsInitialized, "Steam was started.");

            yield return rig.Shutdown();
        }
    }
}
