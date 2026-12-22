using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Sits in the game scene. Adds the pause menu, and when the scene was opened directly in the Editor
    /// starts a solo game. A solo game is a Host with no Guests.
    /// </summary>
    public sealed class GameSceneStart : MonoBehaviour
    {
        private void Start()
        {
            gameObject.AddComponent<PauseMenu>();
            gameObject.AddComponent<RoomDummy>();
            if (GameSession.Current.State == SessionState.Idle)
                GameSession.Current.Play();
        }
    }
}
