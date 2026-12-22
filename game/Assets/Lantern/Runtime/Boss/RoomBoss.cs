using System.Collections;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Sits in the game scene. Once this PC is hosting a game, it hangs the Bell in the scene's BossArena for
    /// everyone. The fight starts when somebody hits the Clapper.
    /// </summary>
    public sealed class RoomBoss : MonoBehaviour
    {
        private IEnumerator Start()
        {
            GameSession session = GameSession.Current;
            while (session.State != SessionState.Playing)
                yield return null;

            // A Guest gets the Bell from the Host.
            if (session.IsHost)
                FindAnyObjectByType<BossArena>().SpawnBell(session.Network);
        }
    }
}
