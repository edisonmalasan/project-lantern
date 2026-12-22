using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Lantern.Steam
{
    /// <summary>
    /// Starts Steam, keeps its messages flowing and shuts it down.
    /// Nothing starts Steam by itself: the game works without it until somebody calls TryStart.
    /// </summary>
    [NoAutoStaticsCleanup] // ForgetLastRun below does it.
    public sealed class SteamService : MonoBehaviour
    {
        /// <summary>Valve's public test app, "Spacewar". Change this once the game has its own App ID.</summary>
        public const uint AppId = 480;

        public const string NotRunningMessage =
            "Steam is not running. Start Steam and sign in (install it first if you do not have it), then try again.";
        public const string StartFailedMessage = "Steam could not start. Restart Steam and try again. Steam said: ";
        public const string MissingFileMessage =
            "A Steam file is missing from the game (steam_api64.dll). Get a fresh copy of the game.";

        private static SteamService current;

        private ISteamApi api;
        private bool stopping;

        /// <summary>The one Steam connection of the game. Asking for it does not start Steam.</summary>
        public static SteamService Current
        {
            get
            {
                if (current == null)
                    current = Create(new SteamworksApi());
                return current;
            }
        }

        public bool IsRunning { get; private set; }

        /// <summary>Why the last TryStart failed, in words for the player. Empty if it did not fail.</summary>
        public string Problem { get; private set; } = "";

        /// <summary>This player's Steam ID, or 0 while Steam is not running.</summary>
        public ulong MySteamId => IsRunning ? api.MySteamId : 0;

        /// <summary>Raised just before Steam shuts down, while it still works. Close Steam connections here.</summary>
        public event Action Stopping;

        /// <summary>For tests, which pass a stand-in for Steam. The game uses Current.</summary>
        public static SteamService Create(ISteamApi api)
        {
            var service = new GameObject(nameof(SteamService)).AddComponent<SteamService>();
            DontDestroyOnLoad(service.gameObject);
            service.api = api;
            return service;
        }

        /// <summary>Starts Steam. Safe to call again, for example after the player has opened Steam.</summary>
        public bool TryStart()
        {
            if (IsRunning)
                return true;

            try
            {
                if (!api.IsSteamRunning())
                    return Fail(NotRunningMessage);
                if (!api.Start(AppId, out string error))
                    return Fail(StartFailedMessage + error);
            }
            catch (DllNotFoundException)
            {
                return Fail(MissingFileMessage);
            }

            Problem = "";
            IsRunning = true;
            return true;
        }

        public void Stop()
        {
            if (!IsRunning || stopping)
                return;

            stopping = true;
            try
            {
                Stopping?.Invoke();
            }
            finally
            {
                IsRunning = false;
                stopping = false;
                api.Shutdown();
            }
        }

        private bool Fail(string problem)
        {
            Problem = problem;
            Debug.LogWarning("[Lantern] " + problem);
            return false;
        }

        private void Update()
        {
            if (IsRunning)
                api.RunCallbacks();
        }

        private void OnApplicationQuit() => Stop();

        private void OnDestroy() => Stop();

        // Entering Play mode does not reset static fields.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastRun() => current = null;
    }
}
