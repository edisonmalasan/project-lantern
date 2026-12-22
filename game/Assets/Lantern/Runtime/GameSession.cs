using System;
using System.Collections;
using FishNet.Managing;
using FishNet.Transporting;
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
        CouldNotHost
    }

    /// <summary>
    /// The one thing that starts, joins and leaves games, and remembers why the last one ended.
    /// Screens talk only to this class, so they do not know which kind of connection is used.
    /// Each game gets a new network from LanternNetwork.prefab, destroyed when it ends.
    /// </summary>
    public sealed class GameSession : MonoBehaviour
    {
        /// <summary>Host included. The one place this limit is set.</summary>
        public const int MaxPlayers = 2;

        public const string DefaultAddress = "127.0.0.1";
        public const string StartScene = "StartScreen";
        public const string GameScene = "Playable";

        private const float GiveUpSeconds = 8f;
        private const ushort SilenceSeconds = 8;
        private const float GoodbyeSeconds = 1f;

        private static GameSession current;

        private bool changesScenes;
        private ushort port;
        private bool quitWhenIdle;

        /// <summary>The session the screens use. It survives scene changes.</summary>
        public static GameSession Current => current != null ? current : Create();

        public SessionState State { get; private set; }
        public SessionEnd LastEnd { get; private set; }
        public bool IsHost { get; private set; }

        /// <summary>The address last passed to Join, so a screen can show it again.</summary>
        public string Address { get; private set; } = DefaultAddress;

        /// <summary>This game's network while one runs. For tests; screens must not use it.</summary>
        public NetworkManager Network { get; private set; }

        public event Action Changed;

        /// <summary>
        /// Makes a new session. Tests run several in one process: they turn scene changes off, and give a port.
        /// A session that changes scenes becomes Current. Port 0 means the port set on the network prefab.
        /// </summary>
        public static GameSession Create(bool changesScenes = true, ushort port = 0)
        {
            var session = new GameObject(nameof(GameSession)).AddComponent<GameSession>();
            DontDestroyOnLoad(session.gameObject);
            session.changesScenes = changesScenes;
            session.port = port;
            if (changesScenes)
                current = session;
            return session;
        }

        /// <summary>Starts a game as Host. It works alone.</summary>
        public void Play()
        {
            if (State != SessionState.Idle)
                return;

            IsHost = true;
            Enter(SessionState.Starting);
            StartCoroutine(GiveUpAfter(GiveUpSeconds, SessionEnd.CouldNotHost));
            StartCoroutine(HostGame());
        }

        /// <summary>Joins a Host's game.</summary>
        public void Join(string address)
        {
            if (State != SessionState.Idle)
                return;

            IsHost = false;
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

        /// <summary>Leaves the game, or stops trying to get into one. A Host first tells the Guests.</summary>
        public void Leave()
        {
            if (State == SessionState.Idle || State == SessionState.Leaving)
                return;

            if (IsHost && State == SessionState.Playing)
                StartCoroutine(SayGoodbyeThenEnd());
            else
                End(SessionEnd.Left);
        }

        private Transport Transport => Network.TransportManager.Transport;

        private void Awake() => Application.wantsToQuit += OnWantsToQuit;

        private void OnDestroy() => Application.wantsToQuit -= OnWantsToQuit;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastRun() => current = null;

        private void CreateNetwork()
        {
            Network = Instantiate(Resources.Load<NetworkManager>("LanternNetwork"), transform);
            if (port != 0)
                Transport.SetPort(port);

            // Notice a crashed or unreachable friend within seconds. FishNet's own default is a minute.
            Network.ClientManager.SetRemoteServerTimeout(RemoteTimeoutType.Development, SilenceSeconds);
            Network.ServerManager.SetRemoteClientTimeout(RemoteTimeoutType.Development, SilenceSeconds);

            Network.ClientManager.OnClientConnectionState += OnClientState;
            Network.ServerManager.OnServerConnectionState += OnServerState;
            Network.ClientManager.OnAuthenticated += OnEntered;

            var door = Network.GetComponent<RoomDoor>();
            door.BeforeEntering = ready => StartCoroutine(ShowGameSceneThen(ready));
            door.TurnedAway += OnTurnedAway;
        }

        private IEnumerator HostGame()
        {
            yield return ShowScene(GameScene);
            CreateNetwork();
            if (!Network.ServerManager.StartConnection())
                End(SessionEnd.CouldNotHost);
        }

        private IEnumerator ShowGameSceneThen(Action ready)
        {
            yield return ShowScene(GameScene);
            ready();
        }

        private IEnumerator ShowScene(string scene)
        {
            if (changesScenes && SceneManager.GetActiveScene().name != scene)
                yield return SceneManager.LoadSceneAsync(scene);
        }

        private void OnServerState(ServerConnectionStateArgs args)
        {
            if (State != SessionState.Starting && State != SessionState.Playing)
                return;

            if (args.ConnectionState == LocalConnectionState.Started)
                Network.ClientManager.StartConnection(DefaultAddress, Transport.GetPort());
            else if (args.ConnectionState == LocalConnectionState.Stopped)
                End(State == SessionState.Starting ? SessionEnd.CouldNotHost : SessionEnd.ConnectionLost);
        }

        private void OnClientState(ClientConnectionStateArgs args)
        {
            if (args.ConnectionState != LocalConnectionState.Stopped)
                return;

            if (State == SessionState.Starting)
                End(SessionEnd.CouldNotHost);
            else if (State == SessionState.Joining)
                End(SessionEnd.CouldNotJoin);
            else if (State == SessionState.Playing)
                End(SessionEnd.ConnectionLost);
        }

        private void OnEntered()
        {
            if (State == SessionState.Starting || State == SessionState.Joining)
                Enter(SessionState.Playing);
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
            if (State == SessionState.Starting || State == SessionState.Joining)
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

        private void End(SessionEnd why)
        {
            StopAllCoroutines();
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
                Network.ClientManager.StopConnection();
                Network.ServerManager.StopConnection(true);
                Destroy(Network.gameObject);
                Network = null;
                yield return null;
            }

            yield return ShowScene(StartScene);

            LastEnd = why;
            Enter(SessionState.Idle);
            if (quitWhenIdle)
                Application.Quit();
        }

        private bool OnWantsToQuit()
        {
            if (quitWhenIdle || !IsHost || State != SessionState.Playing)
                return true;

            quitWhenIdle = true;
            Leave();
            return false;
        }

        private void Enter(SessionState state)
        {
            State = state;
            if (state == SessionState.Starting || state == SessionState.Joining)
                LastEnd = SessionEnd.None;
            Debug.Log(state == SessionState.Idle
                ? $"[Lantern] Session: Idle, ended because {LastEnd}"
                : $"[Lantern] Session: {state}");
            Changed?.Invoke();
        }
    }
}
