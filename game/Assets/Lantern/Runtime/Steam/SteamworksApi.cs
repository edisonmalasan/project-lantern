using System;
using Steamworks;

namespace Lantern.Steam
{
    /// <summary>The real Steam, through Steamworks.NET.</summary>
    public sealed class SteamworksApi : ISteamApi
    {
        public bool IsSteamRunning() => SteamAPI.IsSteamRunning();

        public bool Start(uint appId, out string error)
        {
            // Tells Steam which app this is, so a copied build works without a steam_appid.txt beside it.
            Environment.SetEnvironmentVariable("SteamAppId", appId.ToString());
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
