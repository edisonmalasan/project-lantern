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
    /// Sits on LanternNetwork.prefab and decides who gets in. A player knocks, the Host welcomes or refuses,
    /// a welcomed player gets ready (loads the game scene) and says so, and only then does the Host spawn
    /// their Lantern Spirit. One place is always kept for the Host's own player, whoever connects first.
    /// It uses only FishNet messages, so it works over any kind of connection.
    /// </summary>
    public sealed class RoomDoor : Authenticator
    {
        private const float ShowOutSeconds = 3f;

        private readonly HashSet<NetworkConnection> welcomed = new();
        private readonly HashSet<NetworkConnection> guests = new();

        // Only the Host's own player can know this, because it uses this same component.
        private readonly string hostKey = Guid.NewGuid().ToString();

        public override event Action<NetworkConnection, bool> OnAuthenticationResult;

        /// <summary>Player side: get ready, then call the argument. Without this the player is ready at once.</summary>
        public Action<Action> BeforeEntering { get; set; }
        internal bool IsWorld { get; set; }

        /// <summary>Player side: the Host refused this player, or is leaving.</summary>
        public event Action<SessionEnd> TurnedAway;

        public override void InitializeOnce(NetworkManager networkManager)
        {
            base.InitializeOnce(networkManager);
            networkManager.ServerManager.RegisterBroadcast<Hello>(OnHello, false);
            networkManager.ServerManager.RegisterBroadcast<Ready>(OnReady, false);
            networkManager.ServerManager.OnRemoteConnectionState += OnRemoteState;
            networkManager.ServerManager.OnServerConnectionState += OnServerState;
            networkManager.ClientManager.RegisterBroadcast<Knock>(OnKnock);
            networkManager.ClientManager.RegisterBroadcast<Welcome>(OnWelcome);
            networkManager.ClientManager.RegisterBroadcast<Closed>(OnClosed);
        }

        public override void OnRemoteConnection(NetworkConnection connection) =>
            NetworkManager.ServerManager.Broadcast(connection, new Knock(), false);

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

        private void OnHello(NetworkConnection connection, Hello hello, Channel channel)
        {
            if (connection.IsAuthenticated || welcomed.Contains(connection))
                return;

            if (hello.HostKey != hostKey)
            {
                if (guests.Count >= GameSession.MaxPlayers - 1)
                {
                    NetworkManager.ServerManager.Broadcast(connection, new Closed { Why = SessionEnd.GameFull }, false);
                    StartCoroutine(ShowOut(connection));
                    return;
                }

                guests.Add(connection);
            }

            welcomed.Add(connection);
            NetworkManager.ServerManager.Broadcast(connection, new Welcome { World = IsWorld }, false);
        }

        private void OnReady(NetworkConnection connection, Ready ready, Channel channel)
        {
            if (!connection.IsAuthenticated && welcomed.Contains(connection))
                OnAuthenticationResult?.Invoke(connection, true);
        }

        private void OnRemoteState(NetworkConnection connection, RemoteConnectionStateArgs args)
        {
            if (args.ConnectionState != RemoteConnectionState.Stopped)
                return;

            welcomed.Remove(connection);
            guests.Remove(connection);
        }

        private void OnServerState(ServerConnectionStateArgs args)
        {
            if (args.ConnectionState != LocalConnectionState.Stopped)
                return;

            welcomed.Clear();
            guests.Clear();
        }

        private void OnKnock(Knock knock, Channel channel) =>
            NetworkManager.ClientManager.Broadcast(
                new Hello { HostKey = NetworkManager.IsServerStarted ? hostKey : "" });

        private void OnWelcome(Welcome welcome, Channel channel)
        {
            IsWorld = welcome.World;
            void SayReady() => NetworkManager.ClientManager.Broadcast(new Ready());

            if (BeforeEntering != null)
                BeforeEntering(SayReady);
            else
                SayReady();
        }

        private void OnClosed(Closed closed, Channel channel) => TurnedAway?.Invoke(closed.Why);

        private struct Knock : IBroadcast
        {
        }

        private struct Hello : IBroadcast
        {
            public string HostKey;
        }

        private struct Welcome : IBroadcast
        {
            public bool World;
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
