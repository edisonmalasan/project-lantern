using System;
using Steamworks;

namespace Lantern.Steam
{
    /// <summary>The real Steam, through Steamworks.NET.</summary>
    public sealed class SteamworksApi : ISteamApi
    {
        // Tells Steam which app this is, so a copied build should work without a steam_appid.txt beside it.
        // Set before the first call into steam_api64.dll, which may read it only as it loads.
        public SteamworksApi()
        {
            Environment.SetEnvironmentVariable("SteamAppId", SteamService.AppId.ToString());
            Environment.SetEnvironmentVariable("SteamGameId", SteamService.AppId.ToString());
        }

        public bool IsSteamRunning() => SteamAPI.IsSteamRunning();

        public bool Start(out string error)
        {
            if (SteamAPI.InitEx(out error) != ESteamAPIInitResult.k_ESteamAPIInitResult_OK)
                return false;

            // Steam's relay takes a few seconds to get ready, so ask for it now rather than when connecting.
            SteamNetworkingUtils.InitRelayNetworkAccess();
            return true;
        }

        public ulong MySteamId => SteamUser.GetSteamID().m_SteamID;

        public void RunCallbacks() => SteamAPI.RunCallbacks();

        public void Shutdown() => SteamAPI.Shutdown();
    }
}
