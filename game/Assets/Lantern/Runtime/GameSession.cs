using System;
using System.Collections;
using FishNet.Managing;
using FishNet.Transporting;
using Lantern.Steam;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lantern
{
    public enum SessionState
    {
        Idle,
        Starting,
        Joining,
        Playing,
        Leaving
    }

    /// <summary>Why the last session ended.</summary>
    public enum SessionEnd
    {
        None,
        Left,
        HostLeft,
        ConnectionLost,
        CouldNotJoin,
        BadAddress,
        GameFull,
        CouldNotHost,
        CouldNotJoinThroughSteam,
        CouldNotHostThroughSteam,
        SteamClosed,
        OtherVersion,
        AlreadyHere,
        CharacterUnreadable,
        SaveInUse,
        CannotOpenWorld,
        SaveFailed
    }

    /// <summary>
    /// The one thing that starts, joins and leaves games, and remembers why the last one ended.
    /// Screens talk only to this class, so they do not know which kind of connection is used.
    /// Each game gets a new network, destroyed when it ends: LanternNetwork.prefab for the local network,
    /// or LanternNetworkSteam.prefab for a game hosted or joined through Steam.
    /// </summary>
    public sealed class GameSession : MonoBehaviour
    {
        /// <summary>Host included. The one place this limit is set.</summary>
        public const int MaxPlayers = 2;

        public const string DefaultAddress = "127.0.0.1";
        public const string StartScene = "StartScreen";
        public const string GameScene = "Playable";
        public const string WorldScene = "World";

        internal const float GiveUpSeconds = 8f;
        // A first connection through Steam's relay takes longer than one over the local network.
        private const float SteamGiveUpSeconds = 20f;
        private const float SteamRetrySeconds = 3f;
        private const ushort SilenceSeconds = 8;
        private const float GoodbyeSeconds = 1f;

        private static GameSession current;

        private bool changesScenes;
        private ushort port;
        private bool quitWhenIdle;
        private SteamSetup steam;
        private SteamLobby lobby;
        private bool overSteam;
        private ulong invitedBy;
        private bool wantsSteam;
        private float nextSteamTry;
        private AsyncOperation sceneLoad;
        private EntryMenu entry;
        internal string EndMessage { get; private set; } = "";
        internal bool Busy => State is SessionState.Starting or SessionState.Joining;
        internal string EntryStatus => IsHost ? (IsWorld ? UiText.Words("load.loading") : UiText.Starting)
            : World?.Session?.State is Rules.WorldSessionState.Loading or Rules.WorldSessionState.Playing
                ? UiText.Words("join.arriving") : UiText.Joining;

        /// <summary>
        /// The session the screens use. It survives scene changes. It can use Steam, except in the Editor,
        /// which stays on the local network. So does a command-line start, which calls Create first.
        /// </summary>
        public static GameSession Current =>
            current != null ? current : Create(steam: Application.isEditor ? null : SteamSetup.Real());

        public SessionState State { get; private set; }
        public SessionEnd LastEnd { get; private set; }
        public bool IsHost { get; private set; }
        internal bool IsWorld { get; private set; }
        internal WorldSessionView World { get; private set; }
        // Tests can give two copies the same root or deliberately open the very same character.
        internal string WorldRoot { get; set; }
        private string explicitFolder;
        internal string WorldFolder
        {
            get => explicitFolder ?? System.IO.Path.Combine(WorldRoot ?? Application.persistentDataPath,
                Rules.FirstEvening.Folder(IsHost, overSteam ? null : Address));
            set => explicitFolder = value;
        }
        internal bool RetrySave { get; private set; }

        /// <summary>The address last passed to Join, so a screen can show it again.</summary>
        public string Address { get; private set; } = DefaultAddress;

        /// <summary>The Steam ID of the Host joined through Steam. 0 for any other game.</summary>
        public ulong HostSteamId { get; private set; }

        /// <summary>A problem or hint about invitations, in words for the player. Empty if there is none.</summary>
        public string Notice { get; private set; } = "";

        /// <summary>This game's network while one runs. For tests; screens must not use it.</summary>
        public NetworkManager Network { get; private set; }

        public event Action Changed;

        /// <summary>
        /// Makes a new session. Tests run several in one process: they turn scene changes off, and give a port.
        /// A session that changes scenes becomes Current. Port 0 means the port set on the network prefab.
        /// Without a SteamSetup the session never touches Steam.
        /// </summary>
        public static GameSession Create(bool changesScenes = true, ushort port = 0, SteamSetup steam = null)
        {
            var session = new GameObject(nameof(GameSession)).AddComponent<GameSession>();
            DontDestroyOnLoad(session.gameObject);
            session.changesScenes = changesScenes;
            session.port = port;
            session.steam = steam;
            if (steam != null)
                steam.Service.Stopping += session.OnSteamStopping;
            if (changesScenes)
                current = session;
            return session;
        }

        /// <summary>
        /// Gets ready to hear of an accepted invitation, if Steam is there. Says nothing when it is not.
        /// </summary>
        public void ListenForInvites() => SteamIsReady();

        /// <summary>Starts a game as Host. It works alone. Friends can be invited if Steam is running.</summary>
        public void Play() => StartGame(false);

        public void PlayWorld() => StartGame(true);

        private void StartGame(bool world)
        {
            if (State != SessionState.Idle)
                return;

            IsHost = true;
            IsWorld = world;
            ForgetInvitations();
            overSteam = !world && SteamIsReady();
            Enter(SessionState.Starting);
            StartCoroutine(GiveUpAfter(GiveUpSeconds, CouldNotHost));
            StartCoroutine(HostGame());
        }

        /// <summary>Joins a Host's game over the local network.</summary>
        public void Join(string address)
        {
            if (State != SessionState.Idle)
                return;

            IsHost = false;
            IsWorld = false;
            ForgetInvitations();
            overSteam = false;
            Address = address?.Trim() ?? "";
            Enter(SessionState.Joining);
            if (Uri.CheckHostName(Address) == UriHostNameType.Unknown)
            {
                End(SessionEnd.BadAddress);
                return;
            }

            StartCoroutine(GiveUpAfter(GiveUpSeconds, SessionEnd.CouldNotJoin));
            CreateNetwork();
            Network.ClientManager.StartConnection(Address, Transport.GetPort());
        }

        /// <summary>Joins the Host with this Steam ID, as an accepted invitation does.</summary>
        public void JoinSteam(ulong hostSteamId)
        {
            if (State != SessionState.Idle)
                return;

            IsHost = false;
            IsWorld = false;
            HostSteamId = hostSteamId;
            Notice = "";
            overSteam = SteamIsReady();
            Enter(SessionState.Joining);
            if (!overSteam)
            {
                End(SessionEnd.CouldNotJoinThroughSteam);
                return;
            }

            // FishySteamworks' own timeout does not work, so this is the only one.
            StartCoroutine(GiveUpAfter(SteamGiveUpSeconds, CouldNotJoin));
            CreateNetwork();
            Network.ClientManager.StartConnection(steam.Address(hostSteamId), Transport.GetPort());
        }

        /// <summary>
        /// Whether to offer Invite: a Host, in a copy that can use Steam. It is also true while Steam is closed,
        /// because Invite then says what to do about it.
        /// </summary>
        public bool CanOfferInvite => IsHost && !IsWorld && steam != null && !steam.Service.CanNeverStart;

        /// <summary>
        /// Opens Steam's friend list so the Host can invite a friend. When that cannot be done,
        /// Notice says why and what to do.
        /// </summary>
        public void Invite()
        {
            if (!IsHost || State != SessionState.Playing)
                return;

            if (!overSteam)
                Tell(WhyNobodyCanBeInvited());
            else if (lobby.State == SteamLobbyState.Hosting)
                lobby.OpenInviteWindow();
            else
            {
                // Steam could not open the lobby, or has not answered yet.
                lobby.Create();
                Tell(UiText.StillOpeningRoom);
            }
        }

        /// <summary>Leaves the game, or stops trying to get into one. A Host first tells the Guests.</summary>
        public void Leave() => Leave(false);

        internal void Leave(bool anyway)
        {
            if (State == SessionState.Idle || State == SessionState.Leaving)
                return;

            if (World != null && !World.Leave(anyway && RetrySave))
            {
                quitWhenIdle = false;
                invitedBy = 0;
                RetrySave = true;
                Notice = UiText.RetrySave;
                Changed?.Invoke(); // Even the same error must bring retry back from a subpage.
                if (Busy)
                    entry?.Show();
                return;
            }
            RetrySave = false;
            if (IsHost && State == SessionState.Playing)
                StartCoroutine(SayGoodbyeThenEnd());
            else
                End(SessionEnd.Left);
        }

        private Transport Transport => Network.TransportManager.Transport;

        private void Awake() => Application.wantsToQuit += OnWantsToQuit;

        private void Update()
        {
            if (World != null && State != SessionState.Leaving)
            {
                SessionEnd why = World.Step();
                if (why != SessionEnd.None)
                    End(why);
                else if (State != SessionState.Playing && World.Playing)
                    Enter(SessionState.Playing);
                else if (RetrySave && World.Session.SaveWrong == null)
                {
                    RetrySave = false;
                    Tell("");
                    if (Busy)
                        entry?.Show();
                }
            }
            if (Busy)
                entry?.Refresh();
            // Steam may be opened, or opened again, while the player waits. Without it no invitation is heard.
            if (wantsSteam && lobby == null && !steam.Service.CanNeverStart &&
                Time.realtimeSinceStartup >= nextSteamTry)
            {
                nextSteamTry = Time.realtimeSinceStartup + SteamRetrySeconds;
                SteamIsReady();
            }
        }

        private void OnDestroy()
        {
            Application.wantsToQuit -= OnWantsToQuit;
            entry?.Dispose();
            World?.Dispose();
            if (steam == null)
                return;

            steam.Service.Stopping -= OnSteamStopping;
            if (lobby != null)
            {
                lobby.Changed -= OnLobbyChanged;
                lobby.HostFound -= OnHostFound;
                lobby.Leave();
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastRun() => current = null;

        private void CreateNetwork()
        {
            string prefab = overSteam ? steam.NetworkPrefab : "LanternNetwork";
            Network = Instantiate(Resources.Load<NetworkManager>(prefab), transform);
            if (port != 0)
                Transport.SetPort(port);

            // Notice a crashed or unreachable friend within seconds. FishNet's own default is a minute.
            Network.ClientManager.SetRemoteServerTimeout(RemoteTimeoutType.Development, SilenceSeconds);
            Network.ServerManager.SetRemoteClientTimeout(RemoteTimeoutType.Development, SilenceSeconds);

            Network.ClientManager.OnClientConnectionState += OnClientState;
            Network.ServerManager.OnServerConnectionState += OnServerState;
            Network.ClientManager.OnAuthenticated += OnEntered;

            var door = Network.GetComponent<RoomDoor>();
            door.IsWorld = IsWorld;
            door.BeforeEntering = ready =>
            {
                IsWorld = door.IsWorld;
                StartCoroutine(ShowGameSceneThen(ready));
            };
            door.TurnedAway += OnTurnedAway;
        }

        private IEnumerator HostGame()
        {
            yield return ShowScene(IsWorld ? WorldScene : GameScene);
            CreateNetwork();
            if (!Network.ServerManager.StartConnection())
                End(CouldNotHost);
        }

        private IEnumerator ShowGameSceneThen(Action ready)
        {
            yield return ShowScene(IsWorld ? WorldScene : GameScene);
            ready();
        }

        private IEnumerator ShowScene(string scene)
        {
            if (!changesScenes)
                yield break;

            // A load carries on when the coroutine that started it is stopped. Until it finishes, the
            // active scene is still the old one, so wait before deciding what to show.
            while (sceneLoad is { isDone: false })
                yield return null;

            if (SceneManager.GetActiveScene().name != scene)
            {
                sceneLoad = SceneManager.LoadSceneAsync(scene);
                yield return sceneLoad;
            }
        }

        private void OnServerState(ServerConnectionStateArgs args)
        {
            if (State != SessionState.Starting && State != SessionState.Playing)
                return;

            if (args.ConnectionState == LocalConnectionState.Started)
            {
                // Over Steam the address is ignored: the server is this same game.
                Network.ClientManager.StartConnection(DefaultAddress, Transport.GetPort());
                if (overSteam)
                    lobby.Create();
            }
            else if (args.ConnectionState == LocalConnectionState.Stopped)
                End(State == SessionState.Starting ? CouldNotHost : SessionEnd.ConnectionLost);
        }

        private void OnClientState(ClientConnectionStateArgs args)
        {
            if (args.ConnectionState != LocalConnectionState.Stopped)
                return;

            if (State == SessionState.Starting)
                End(CouldNotHost);
            else if (State == SessionState.Joining)
                End(CouldNotJoin);
            else if (State == SessionState.Playing)
                End(SessionEnd.ConnectionLost);
        }

        private void OnEntered()
        {
            if (State != SessionState.Starting && State != SessionState.Joining)
                return;
            if (!IsWorld)
            {
                Enter(SessionState.Playing);
                return;
            }
            World = new WorldSessionView(Network, IsHost);
            SessionEnd why = World.Open(IsHost, WorldFolder);
            if (why != SessionEnd.None)
                End(why);
            else
                entry?.Refresh();
        }

        private void OnTurnedAway(SessionEnd why)
        {
            // The Host's own player also hears the Host's goodbye.
            if (!IsHost && State != SessionState.Leaving)
                End(why);
        }

        private IEnumerator GiveUpAfter(float seconds, SessionEnd why)
        {
            yield return new WaitForSecondsRealtime(seconds);
            // The Host can already have unsaved changes before its own player appears.
            if (Busy && !RetrySave)
                End(why);
        }

        private IEnumerator SayGoodbyeThenEnd()
        {
            Enter(SessionState.Leaving);
            Network.GetComponent<RoomDoor>().SayGoodbye();

            // Guests leave as soon as they hear it. Only the Host's own player then remains.
            float deadline = Time.realtimeSinceStartup + GoodbyeSeconds;
            while (Network.ServerManager.Clients.Count > 1 && Time.realtimeSinceStartup < deadline)
                yield return null;

            End(SessionEnd.Left);
        }

        private SessionEnd CouldNotHost =>
            overSteam ? SessionEnd.CouldNotHostThroughSteam : SessionEnd.CouldNotHost;

        private SessionEnd CouldNotJoin =>
            overSteam ? SessionEnd.CouldNotJoinThroughSteam : SessionEnd.CouldNotJoin;

        /// <summary>
        /// Starts Steam if it can, and makes the one lobby straight away: an invitation accepted while
        /// there is none is lost.
        /// </summary>
        private bool SteamIsReady()
        {
            wantsSteam = steam != null;
            if (!wantsSteam || !steam.Service.TryStart())
                return false;

            if (lobby == null)
            {
                lobby = SteamLobby.For(steam.Service, steam.LobbyApi, MaxPlayers);
                lobby.Changed += OnLobbyChanged;
                lobby.HostFound += OnHostFound;
            }

            return true;
        }

        private string WhyNobodyCanBeInvited()
        {
            if (steam == null)
                return UiText.NeedsNormalStart;
            if (!SteamIsReady())
            {
                // Hosting again would not help a copy that can never use Steam.
                return steam.Service.CanNeverStart
                    ? steam.Service.Problem
                    : $"{steam.Service.Problem}\n{UiText.ThenHostAgain}";
            }
            return UiText.StartedWithoutSteam;
        }

        /// <summary>A player who chooses Play or Join no longer wants an invitation or its messages.</summary>
        private void ForgetInvitations()
        {
            lobby?.Leave();
            HostSteamId = 0;
            Notice = "";
        }

        private void OnLobbyChanged() => Tell(lobby?.Message ?? "");

        private void Tell(string notice)
        {
            if (Notice == notice)
                return;

            Notice = notice;
            Changed?.Invoke();
        }

        private void OnHostFound(ulong host)
        {
            bool alreadyThere = !IsHost && HostSteamId == host &&
                                State is SessionState.Joining or SessionState.Playing;
            if (alreadyThere || quitWhenIdle)
                return;

            if (State == SessionState.Idle)
            {
                JoinSteam(host);
                return;
            }

            // Join once this game has ended.
            invitedBy = host;
            Leave();
        }

        private void OnSteamStopping()
        {
            lobby = null; // It closes itself.
            invitedBy = 0;
            nextSteamTry = Time.realtimeSinceStartup + SteamRetrySeconds;
            if (!overSteam)
                return;

            if (State != SessionState.Idle && State != SessionState.Leaving)
                End(SessionEnd.SteamClosed);

            // Now, not a frame later: if the game is stopping Steam, it shuts down as soon as this returns.
            StopNetwork();
        }

        private void StopNetwork()
        {
            if (Network == null)
                return;

            Network.ClientManager.StopConnection();
            Network.ServerManager.StopConnection(true);
        }

        private void End(SessionEnd why)
        {
            StopAllCoroutines();
            var visit = World?.Session;
            if (World != null)
            {
                if (!IsHost && why != SessionEnd.Left)
                    World.Lost(why == SessionEnd.HostLeft);
                World.Dispose();
                if (World.Session?.End is Rules.WorldSessionEnd.Left or Rules.WorldSessionEnd.HostLeft
                    or Rules.WorldSessionEnd.LineLost && World.Session.SaveWrong != null)
                    why = SessionEnd.SaveFailed;
                World = null;
                RetrySave = false;
            }
            // WorldSession opens the character first. A Guest never opens a local World file.
            EndMessage = UiText.Message(why, IsWorld, visit?.GuestSavedOnExit == true, visit?.SaveRefused,
                character: !IsHost || visit != null && visit.CharacterSavedAt == default);
            if (why == SessionEnd.SaveFailed)
            {
                quitWhenIdle = false;
                invitedBy = 0;
            }
            // A hint about inviting belongs to the game that is ending. LastEnd says why it ended.
            Notice = "";
            // A game left for an invitation keeps the lobby, which has already moved to the new Host's.
            if (invitedBy == 0)
                lobby?.Leave();
            if (State != SessionState.Leaving)
                Enter(SessionState.Leaving);
            StartCoroutine(CleanUp(why));
        }

        private IEnumerator CleanUp(SessionEnd why)
        {
            // We may be inside one of FishNet's own callbacks, so wait before taking the network apart.
            yield return null;

            if (Network != null)
            {
                StopNetwork();
                Destroy(Network.gameObject);
                Network = null;
                yield return null;
            }

            yield return ShowScene(StartScene);

            LastEnd = why;
            Enter(SessionState.Idle);
            if (quitWhenIdle)
                Application.Quit();
            else if (invitedBy != 0)
            {
                ulong host = invitedBy;
                invitedBy = 0;
                JoinSteam(host);
            }
        }

        internal bool OnWantsToQuit()
        {
            if (State == SessionState.Leaving)
                return false;
            if (World == null && (!IsHost || State != SessionState.Playing))
                return true;

            quitWhenIdle = true;
            Leave();
            return false;
        }

        private void Enter(SessionState state)
        {
            State = state;
            if (Busy)
            {
                LastEnd = SessionEnd.None;
                EndMessage = "";
            }
            else
                entry?.Hide();
            Debug.Log(state == SessionState.Idle
                ? $"[Lantern] Session: Idle, ended because {LastEnd}"
                : $"[Lantern] Session: {state}");
            Changed?.Invoke();
            if (changesScenes && Busy)
            {
                entry ??= new EntryMenu(this);
                entry.Show();
            }
        }
    }
}
