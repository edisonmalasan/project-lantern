using System;

namespace Lantern.Steam
{
    public enum SteamLobbyState
    {
        Idle,
        Creating,
        Hosting,
        Joining,
        Joined
    }

    /// <summary>
    /// The Steam lobby friends are invited into. It only finds out who the Host is:
    /// the game itself connects to that Steam ID, and the lobby carries no game data.
    /// </summary>
    public sealed class SteamLobby : IDisposable
    {
        /// <summary>Every developer can use app 480, so only lobbies with this mark are ours.</summary>
        public const string MarkerKey = "lantern_marker";
        public const string MarkerValue = "project-lantern-6f1d9b52";
        public const string HostKey = "lantern_host";

        public const string CreateFailedMessage = "Steam could not open a room to invite your friend into. Try again.";
        public const string JoinFailedMessage =
            "Could not join through Steam. The Host may have left, or the game is full.";
        public const string WrongGameMessage = "That invitation is for a different game.";
        public const string NotHostingMessage = "Start a game first, then invite your friend.";
        public const string NoOverlayMessage =
            "Steam cannot show your friend list over the game. Turn the overlay on " +
            "(Steam > Settings > In Game), then restart the game.";

        private readonly ISteamLobbyApi api;
        private readonly int maxPlayers;

        private SteamService steam; // Null when made without For.
        private ulong joiningLobbyId;
        private int latestRequest;
        private bool disposed;

        /// <summary>For tests, which pass a stand-in for Steam. The game uses For.</summary>
        public SteamLobby(ISteamLobbyApi api, int maxPlayers = 2)
        {
            this.api = api;
            this.maxPlayers = maxPlayers;
            api.InviteAccepted += OnInviteAccepted;
        }

        /// <summary>
        /// A lobby on a running Steam, which closes itself when Steam stops. Make it as soon as Steam starts:
        /// an invitation accepted while there is no SteamLobby is lost.
        /// </summary>
        public static SteamLobby For(SteamService steam, int maxPlayers = 2) =>
            For(steam, () => new SteamworksLobbyApi(), maxPlayers);

        /// <summary>The same, with the lobby calls of your choice. Tests pass a stand-in.</summary>
        public static SteamLobby For(SteamService steam, Func<ISteamLobbyApi> api, int maxPlayers = 2)
        {
            if (!steam.IsRunning)
                throw new InvalidOperationException("Start Steam before making a SteamLobby.");

            var lobby = new SteamLobby(api(), maxPlayers) { steam = steam };
            steam.Stopping += lobby.Dispose;
            return lobby;
        }

        public SteamLobbyState State { get; private set; }

        /// <summary>The lobby this player is in, or 0.</summary>
        public ulong LobbyId { get; private set; }

        /// <summary>The Steam ID to connect to: this lobby's Host. 0 while in no lobby.</summary>
        public ulong HostSteamId { get; private set; }

        /// <summary>The last problem, in words for the player. Empty if there is none.</summary>
        public string Message { get; private set; } = "";

        public event Action Changed;

        /// <summary>An invitation was accepted and checked. Leave any current game and join this Steam ID.</summary>
        public event Action<ulong> HostFound;

        /// <summary>Opens a friends-only lobby for the Host. Does nothing if already in one or busy.</summary>
        public void Create()
        {
            if (disposed || State != SteamLobbyState.Idle)
                return;

            int request = ++latestRequest;
            Enter(SteamLobbyState.Creating);
            api.CreateFriendsOnlyLobby(maxPlayers, lobbyId => OnCreated(request, lobbyId));
        }

        /// <summary>Opens Steam's friend list so the Host can send an invitation.</summary>
        public bool OpenInviteWindow()
        {
            if (disposed || State != SteamLobbyState.Hosting)
                return Fail(NotHostingMessage);
            if (!api.OpenInviteWindow(LobbyId))
                return Fail(NoOverlayMessage);

            Message = "";
            Changed?.Invoke();
            return true;
        }

        /// <summary>Leaves the lobby, and gives up on anything still waiting for Steam.</summary>
        public void Leave()
        {
            latestRequest++;
            joiningLobbyId = 0;
            if (LobbyId != 0)
                api.LeaveLobby(LobbyId);

            LobbyId = 0;
            HostSteamId = 0;
            Enter(SteamLobbyState.Idle);
        }

        public void Dispose()
        {
            if (disposed)
                return;

            Leave();
            disposed = true;
            // "is not null", because a destroyed Unity object must still let go of this.
            if (steam is not null)
                steam.Stopping -= Dispose;
            api.InviteAccepted -= OnInviteAccepted;
            api.Dispose();
        }

        private void OnCreated(int request, ulong lobbyId)
        {
            if (disposed || request != latestRequest)
            {
                if (lobbyId != 0 && !disposed)
                    api.LeaveLobby(lobbyId);
                return;
            }

            if (lobbyId == 0)
            {
                State = SteamLobbyState.Idle;
                Fail(CreateFailedMessage);
                return;
            }

            api.SetData(lobbyId, MarkerKey, MarkerValue);
            api.SetData(lobbyId, HostKey, api.MySteamId.ToString());
            LobbyId = lobbyId;
            HostSteamId = api.MySteamId;
            Enter(SteamLobbyState.Hosting);
        }

        private void OnInviteAccepted(ulong lobbyId)
        {
            if (lobbyId == joiningLobbyId)
                return;

            if (lobbyId == LobbyId)
            {
                // A Guest who lost the connection may accept the same invitation again.
                if (State == SteamLobbyState.Joined)
                    HostFound?.Invoke(HostSteamId);
                return;
            }

            int request = ++latestRequest;
            joiningLobbyId = lobbyId;
            Enter(SteamLobbyState.Joining);
            api.JoinLobby(lobbyId, joined => OnJoined(request, lobbyId, joined));
        }

        private void OnJoined(int request, ulong lobbyId, bool joined)
        {
            if (disposed || request != latestRequest)
            {
                if (joined && !disposed && lobbyId != LobbyId && lobbyId != joiningLobbyId)
                    api.LeaveLobby(lobbyId);
                return;
            }

            joiningLobbyId = 0;
            if (!joined)
            {
                GiveUpJoining(JoinFailedMessage);
                return;
            }

            if (api.GetData(lobbyId, MarkerKey) != MarkerValue)
            {
                api.LeaveLobby(lobbyId);
                GiveUpJoining(WrongGameMessage);
                return;
            }

            if (!ulong.TryParse(api.GetData(lobbyId, HostKey), out ulong host) || host == 0 || host == api.MySteamId)
            {
                api.LeaveLobby(lobbyId);
                GiveUpJoining(JoinFailedMessage);
                return;
            }

            // Only now leave the old lobby, so a bad invitation changes nothing.
            if (LobbyId != 0)
                api.LeaveLobby(LobbyId);
            LobbyId = lobbyId;
            HostSteamId = host;
            Enter(SteamLobbyState.Joined);
            HostFound?.Invoke(host);
        }

        private void GiveUpJoining(string message)
        {
            if (LobbyId == 0)
                State = SteamLobbyState.Idle;
            else
                State = HostSteamId == api.MySteamId ? SteamLobbyState.Hosting : SteamLobbyState.Joined;
            Fail(message);
        }

        private bool Fail(string message)
        {
            Message = message;
            Changed?.Invoke();
            return false;
        }

        private void Enter(SteamLobbyState state)
        {
            State = state;
            Message = "";
            Changed?.Invoke();
        }
    }
}
