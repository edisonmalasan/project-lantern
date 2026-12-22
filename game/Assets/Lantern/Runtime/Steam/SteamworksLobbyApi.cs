using System;
using System.Collections.Generic;
using Steamworks;

namespace Lantern.Steam
{
    /// <summary>Real Steam lobbies, through Steamworks.NET. Create it only while Steam is running.</summary>
    public sealed class SteamworksLobbyApi : ISteamLobbyApi
    {
        // Steam's answers are lost if these are garbage collected, so they are kept until they arrive.
        private readonly Callback<GameLobbyJoinRequested_t> inviteCallback;
        private readonly List<IDisposable> waiting = new List<IDisposable>();

        public SteamworksLobbyApi()
        {
            inviteCallback = Callback<GameLobbyJoinRequested_t>.Create(
                request => InviteAccepted?.Invoke(request.m_steamIDLobby.m_SteamID));
        }

        public event Action<ulong> InviteAccepted;

        public ulong MySteamId => SteamUser.GetSteamID().m_SteamID;

        public void CreateFriendsOnlyLobby(int maxPlayers, Action<ulong> done) =>
            WaitFor<LobbyCreated_t>(
                SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypeFriendsOnly, maxPlayers),
                (result, failed) =>
                    done(!failed && result.m_eResult == EResult.k_EResultOK ? result.m_ulSteamIDLobby : 0));

        public void JoinLobby(ulong lobbyId, Action<bool> done) =>
            WaitFor<LobbyEnter_t>(
                SteamMatchmaking.JoinLobby(new CSteamID(lobbyId)),
                (result, failed) => done(!failed && result.m_EChatRoomEnterResponse ==
                    (uint)EChatRoomEnterResponse.k_EChatRoomEnterResponseSuccess));

        public void LeaveLobby(ulong lobbyId) => SteamMatchmaking.LeaveLobby(new CSteamID(lobbyId));

        public void SetData(ulong lobbyId, string key, string value) =>
            SteamMatchmaking.SetLobbyData(new CSteamID(lobbyId), key, value);

        public string GetData(ulong lobbyId, string key) =>
            SteamMatchmaking.GetLobbyData(new CSteamID(lobbyId), key);

        public bool OpenInviteWindow(ulong lobbyId)
        {
            if (!SteamUtils.IsOverlayEnabled())
                return false;

            SteamFriends.ActivateGameOverlayInviteDialog(new CSteamID(lobbyId));
            return true;
        }

        public void Dispose()
        {
            inviteCallback.Dispose();
            foreach (IDisposable call in waiting)
                call.Dispose();
            waiting.Clear();
        }

        private void WaitFor<T>(SteamAPICall_t call, Action<T, bool> done)
        {
            CallResult<T> answer = null;
            answer = CallResult<T>.Create((result, failed) =>
            {
                waiting.Remove(answer);
                answer.Dispose();
                done(result, failed);
            });
            waiting.Add(answer);
            answer.Set(call);
        }
    }
}
