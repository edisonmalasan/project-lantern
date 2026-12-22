namespace Lantern.Steam
{
    /// <summary>The few Steam calls SteamService needs, so its rules can be tested without Steam.</summary>
    public interface ISteamApi
    {
        bool IsSteamRunning();

        /// <summary>Connects this game to the running Steam. On failure, error is Steam's own explanation.</summary>
        bool Start(uint appId, out string error);

        ulong MySteamId { get; }

        void RunCallbacks();

        void Shutdown();
    }
}
