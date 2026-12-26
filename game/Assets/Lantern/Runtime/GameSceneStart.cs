using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Sits in the game scene. Adds the pause menu and the sound, and when the scene was opened directly in the Editor
    /// starts a solo game. A solo game is a Host with no Guests.
    /// </summary>
    public sealed class GameSceneStart : MonoBehaviour
    {
        private void Start()
        {
            gameObject.AddComponent<PauseMenu>();
            if (gameObject.scene.name == GameSession.WorldScene)
            {
                if (GameSession.Current.State == SessionState.Idle)
                    GameSession.Current.PlayWorld();
                return;
            }
            gameObject.AddComponent<RoomBoss>();
            GameSound.InGame(gameObject);
            if (GameSession.Current.State == SessionState.Idle)
                GameSession.Current.Play();
        }
    }
}
