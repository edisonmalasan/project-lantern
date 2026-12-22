using System;
using System.Collections;
using System.Collections.Generic;
using FishNet.Authenticating;
using FishNet.Broadcast;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Transporting;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Sits on LanternNetwork.prefab and decides who gets in. The Host welcomes a player, the player gets
    /// ready (loads the game scene) and says so, and only then does the Host spawn their Lantern Spirit.
    /// It uses only FishNet messages, so it works over any kind of connection.
    /// </summary>
    public sealed class RoomDoor : Authenticator
    {
        private const float ShowOutSeconds = 3f;

        private readonly HashSet<NetworkConnection> inside = new();

        public override event Action<NetworkConnection, bool> OnAuthenticationResult;

        /// <summary>Player side: get ready, then call the argument. Without this the player is ready at once.</summary>
        public Action<Action> BeforeEntering { get; set; }

        /// <summary>Player side: the Host refused this player, or is leaving.</summary>
        public event Action<SessionEnd> TurnedAway;

        public override void InitializeOnce(NetworkManager networkManager)
        {
            base.InitializeOnce(networkManager);
            networkManager.ServerManager.RegisterBroadcast<Ready>(OnReady, false);
            networkManager.ServerManager.OnRemoteConnectionState += OnRemoteState;
            networkManager.ServerManager.OnServerConnectionState += OnServerState;
            networkManager.ClientManager.RegisterBroadcast<Welcome>(OnWelcome);
            networkManager.ClientManager.RegisterBroadcast<Closed>(OnClosed);
        }

        public override void OnRemoteConnection(NetworkConnection connection)
        {
            if (inside.Count >= GameSession.MaxPlayers)
            {
                NetworkManager.ServerManager.Broadcast(connection, new Closed { Why = SessionEnd.GameFull }, false);
                StartCoroutine(ShowOut(connection));
                return;
            }

            inside.Add(connection);
            NetworkManager.ServerManager.Broadcast(connection, new Welcome(), false);
        }

        /// <summary>Host side: tells everyone that the Host is leaving.</summary>
        public void SayGoodbye() =>
            NetworkManager.ServerManager.Broadcast(new Closed { Why = SessionEnd.HostLeft });

        /// <summary>
        /// A refused player leaves as soon as they read why. Disconnecting them at once could lose that message
        /// on a bad connection, so only a player who stays is disconnected.
        /// </summary>
        private IEnumerator ShowOut(NetworkConnection connection)
        {
            yield return new WaitForSecondsRealtime(ShowOutSeconds);
            if (connection.IsActive)
                connection.Disconnect(true);
        }

        private void OnReady(NetworkConnection connection, Ready ready, Channel channel)
        {
            if (!connection.IsAuthenticated && inside.Contains(connection))
                OnAuthenticationResult?.Invoke(connection, true);
        }

        private void OnRemoteState(NetworkConnection connection, RemoteConnectionStateArgs args)
        {
            if (args.ConnectionState == RemoteConnectionState.Stopped)
                inside.Remove(connection);
        }

        private void OnServerState(ServerConnectionStateArgs args)
        {
            if (args.ConnectionState == LocalConnectionState.Stopped)
                inside.Clear();
        }

        private void OnWelcome(Welcome welcome, Channel channel)
        {
            void SayReady() => NetworkManager.ClientManager.Broadcast(new Ready());

            if (BeforeEntering != null)
                BeforeEntering(SayReady);
            else
                SayReady();
        }

        private void OnClosed(Closed closed, Channel channel) => TurnedAway?.Invoke(closed.Why);

        private struct Welcome : IBroadcast
        {
        }

        private struct Ready : IBroadcast
        {
        }

        private struct Closed : IBroadcast
        {
            public SessionEnd Why;
        }
    }
}
