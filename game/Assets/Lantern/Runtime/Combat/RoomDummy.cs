using System.Collections;
using FishNet.Object;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Sits in the game scene. Once this PC is hosting a game, it spawns one training dummy for everyone.
    /// </summary>
    public sealed class RoomDummy : MonoBehaviour
    {
        private IEnumerator Start()
        {
            GameSession session = GameSession.Current;
            while (session.State != SessionState.Playing)
                yield return null;

            // A Guest gets the dummy from the Host.
            if (!session.IsHost)
                yield break;

            CombatSettings settings = CombatSettings.Current;
            var prefab = Resources.Load<NetworkObject>("TrainingDummy");
            NetworkObject dummy = Instantiate(prefab, settings.roomDummyPosition, Quaternion.identity);
            session.Network.ServerManager.Spawn(dummy);
            dummy.GetComponent<TrainingDummy>().Attacks = settings.roomDummyAttacks;
        }
    }
}
