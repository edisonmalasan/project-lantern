using System;

namespace Lantern.Steam
{
    /// <summary>The few Steam lobby calls SteamLobby needs, so its rules can be tested without Steam.</summary>
    public interface ISteamLobbyApi : IDisposable
    {
        ulong MySteamId { get; }

        /// <summary>This player accepted a friend's invitation to the lobby with this ID.</summary>
        event Action<ulong> InviteAccepted;

        /// <summary>Calls done with the new lobby's ID, or 0 if Steam could not create it.</summary>
        void CreateFriendsOnlyLobby(int maxPlayers, Action<ulong> done);

        /// <summary>Calls done with true once this player is in the lobby.</summary>
        void JoinLobby(ulong lobbyId, Action<bool> done);

        void LeaveLobby(ulong lobbyId);

        void SetData(ulong lobbyId, string key, string value);

        /// <summary>Empty if the lobby has no such data.</summary>
        string GetData(ulong lobbyId, string key);

        /// <summary>Opens Steam's friend list to invite into the lobby. False if Steam's overlay cannot open.</summary>
        bool OpenInviteWindow(ulong lobbyId);
    }
}
