using System;
using Lantern.Steam;

namespace Lantern
{
    /// <summary>What a GameSession needs to play over Steam. Tests swap in stand-ins.</summary>
    public sealed class SteamSetup
    {
        public SteamService Service;

        /// <summary>Called only once Steam is running.</summary>
        public Func<ISteamLobbyApi> LobbyApi;

        /// <summary>The network in Resources that connects through Steam.</summary>
        public string NetworkPrefab = "LanternNetworkSteam";

        /// <summary>What to connect to for a Host's Steam ID. FishySteamworks takes the ID itself.</summary>
        public Func<ulong, string> Address = hostSteamId => hostSteamId.ToString();

        public static SteamSetup Real() => new()
        {
            Service = SteamService.Current,
            LobbyApi = () => new SteamworksLobbyApi()
        };
    }
}
