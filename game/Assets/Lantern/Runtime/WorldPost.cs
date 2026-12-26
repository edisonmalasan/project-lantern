using System;
using FishNet.Broadcast;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Transporting;
using Lantern.Rules;

namespace Lantern
{
    // A separate postman per network, even with two games running in one Editor. The local Host
    // uses WorldHost.JoinHere and never sends its own rules messages over the line.
    internal sealed class WorldPost : IPost, IDisposable
    {
        private struct Ready : IBroadcast { }
        private struct Packet : IBroadcast { public byte[] Bytes; }

        private readonly NetworkManager network;
        private readonly bool host;
        private WorldSession session;

        internal WorldPost(NetworkManager network, bool host)
        {
            this.network = network;
            this.host = host;
        }

        internal void Start(WorldSession game)
        {
            session = game;
            if (host)
            {
                network.ServerManager.RegisterBroadcast<Packet>(FromGuest);
                network.ServerManager.OnAuthenticationResult += Authenticated;
                network.ServerManager.OnRemoteConnectionState += Remote;
                // A Guest can authenticate before the local client.
                foreach (NetworkConnection connection in network.ServerManager.Clients.Values)
                    Authenticated(connection, connection.IsAuthenticated);
            }
            else
            {
                network.ClientManager.RegisterBroadcast<Ready>(OnReady);
                network.ClientManager.RegisterBroadcast<Packet>(FromHost);
            }
        }

        private void Authenticated(NetworkConnection connection, bool accepted)
        {
            if (accepted && session.Connected(connection.ClientId))
                network.ServerManager.Broadcast(connection, new Ready());
        }

        private void Remote(NetworkConnection connection, RemoteConnectionStateArgs args)
        {
            if (args.ConnectionState == RemoteConnectionState.Stopped)
                session.Disconnected(connection.ClientId);
        }

        private void OnReady(Ready ready, Channel channel) => session.LineIsUp();

        private void FromGuest(NetworkConnection sender, Packet packet, Channel channel)
        {
            if (packet.Bytes is { Length: > 0 })
                session.Heard(sender.ClientId, packet.Bytes);
        }

        private void FromHost(Packet packet, Channel channel)
        {
            if (packet.Bytes is { Length: > 0 })
                session.Heard(WorldSession.TheHost, packet.Bytes);
        }

        public void Send(int to, byte[] message)
        {
            var packet = new Packet { Bytes = message };
            if (!host && network.IsClientStarted)
                network.ClientManager.Broadcast(packet, Channel.Reliable);
            else if (host && network.IsServerStarted &&
                     network.ServerManager.Clients.TryGetValue(to, out NetworkConnection client) && client.IsActive)
                network.ServerManager.Broadcast(client, packet, true, Channel.Reliable);
        }

        public void Dispose()
        {
            if (session == null || network == null)
                return;
            if (host)
            {
                network.ServerManager.UnregisterBroadcast<Packet>(FromGuest);
                network.ServerManager.OnAuthenticationResult -= Authenticated;
                network.ServerManager.OnRemoteConnectionState -= Remote;
            }
            else
            {
                network.ClientManager.UnregisterBroadcast<Ready>(OnReady);
                network.ClientManager.UnregisterBroadcast<Packet>(FromHost);
            }
            session = null;
        }
    }
}
