using FishNet.Managing;
using UnityEngine;

namespace Lantern
{
    /// <summary>Starts this game as the Host when the scene opens. A solo game is a Host with no Guests.</summary>
    public sealed class HostStarter : MonoBehaviour
    {
        [SerializeField] private NetworkManager networkManager;

        private void Start()
        {
            networkManager.ServerManager.StartConnection();
            networkManager.ClientManager.StartConnection("127.0.0.1");
        }
    }
}
