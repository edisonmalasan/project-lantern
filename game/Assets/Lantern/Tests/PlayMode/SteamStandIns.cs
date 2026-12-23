using System;
using System.Collections.Generic;
using Lantern.Steam;

namespace Lantern.Tests
{
    /// <summary>Stands in for the running Steam program.</summary>
    internal sealed class FakeSteam : ISteamApi
    {
        public bool Running = true;
        /// <summary>As in a copy of the game without Valve's file.</summary>
        public bool NoSteamFile;
        public string Error;
        public int Starts, CallbackRuns, Shutdowns, Asked;

        public bool IsSteamRunning()
        {
            Asked++;
            return NoSteamFile ? throw new DllNotFoundException("steam_api64") : Running;
        }

        public bool Start(out string error)
        {
            Starts++;
            error = Error;
            return Error == null;
        }

        public ulong MySteamId => 111;

        public void RunCallbacks() => CallbackRuns++;

        public void Shutdown() => Shutdowns++;
    }

    /// <summary>Stands in for Steam's lobbies. The test decides when Steam answers, and how.</summary>
    internal sealed class FakeLobbies : ISteamLobbyApi
    {
        public readonly List<ulong> Left = new();
        public int MaxPlayers, Created;
        public ulong InvitedInto;
        public bool Overlay = true;
        public bool Disposed;
        public Action Creating;

        private readonly Dictionary<(ulong, string), string> data = new();
        private Action<ulong> createDone;
        private Action<bool> joinDone;

        public ulong MySteamId { get; set; } = 111;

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
            Created++;
            createDone = done;
            Creating?.Invoke();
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

    /// <summary>
    /// A SteamSetup made of stand-ins. It connects over the local network instead of Steam's relay, and
    /// remembers which Hosts it was asked to connect to.
    /// </summary>
    internal sealed class SteamStandIn
    {
        public readonly FakeSteam Steam = new();

        /// <summary>A new one for each SteamLobby made after the last was closed.</summary>
        public FakeLobbies Lobbies { get; private set; } = new();
        public readonly List<ulong> ConnectedTo = new();
        public readonly SteamService Service;
        public readonly SteamSetup Setup;

        /// <param name="network">Null keeps the real Steam network.</param>
        public SteamStandIn(ulong myId = 111, string network = "LanternNetwork")
        {
            Lobbies.MySteamId = myId;
            Service = SteamService.Create(Steam);
            Setup = new SteamSetup
            {
                Service = Service,
                LobbyApi = () =>
                {
                    if (Lobbies.Disposed)
                        Lobbies = new FakeLobbies { MySteamId = myId };
                    return Lobbies;
                },
                Address = host =>
                {
                    ConnectedTo.Add(host);
                    return GameSession.DefaultAddress;
                }
            };
            if (network != null)
                Setup.NetworkPrefab = network;
        }
    }
}
