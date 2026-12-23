using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Lantern
{
    /// <summary>Play, Join or Quit. It talks only to GameSession.</summary>
    public sealed class StartScreen : MonoBehaviour
    {
        /// <summary>What Quit does. Tests swap it, so that they are not closed.</summary>
        internal static Action CloseGame = Application.Quit;

        private GameSession session;
        private Button play, join, cancel, quit;
        private InputField address;
        private Text message;
        private InputAction back;

        private void Start()
        {
            session = GameSession.Current;

            RectTransform column = MenuUi.Column(transform, "Start menu", new Color(0.07f, 0.08f, 0.12f));
            MenuUi.Label(column, UiText.Title, 64);
            play = MenuUi.Button(column, UiText.Play, session.Play);
            MenuUi.Label(column, UiText.Address);
            address = MenuUi.Field(column, session.Address);
            join = MenuUi.Button(column, UiText.Join, Join);
            cancel = MenuUi.Button(column, UiText.Cancel, session.Leave);
            quit = MenuUi.Button(column, UiText.Quit, () => CloseGame());
            message = MenuUi.Message(column);
            MenuUi.Chain(play, address, join, quit);
            address.onSubmit.AddListener(_ => Join());

            back = new InputAction("Back", InputActionType.Button, "<Keyboard>/escape");
            back.AddBinding("<Gamepad>/buttonEast");
            back.performed += _ => session.Leave();
            back.Enable();

            session.Changed += Show;
            Show();
            // So that a player waiting here can accept a friend's invitation.
            session.ListenForInvites();
        }

        // Entering Play mode does not reset static fields.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastRun() => CloseGame = Application.Quit;

        private void OnDestroy()
        {
            back?.Dispose();
            if (session != null)
                session.Changed -= Show;
        }

        private void Update()
        {
            // Clicking the background clears the focus, which would strand a keyboard or controller player.
            if (EventSystem.current.currentSelectedGameObject == null)
                MenuUi.Focus(session.State == SessionState.Idle ? play : cancel);
        }

        private void Join() => session.Join(address.text);

        private void Show()
        {
            bool idle = session.State == SessionState.Idle;
            play.interactable = address.interactable = join.interactable = idle;
            cancel.gameObject.SetActive(!idle);
            quit.gameObject.SetActive(idle);
            message.text = session.State switch
            {
                SessionState.Starting => UiText.Starting,
                SessionState.Joining => UiText.Joining,
                _ => session.Notice != "" ? session.Notice : UiText.Message(session.LastEnd)
            };
            MenuUi.Focus(idle ? play : cancel);
        }
    }
}
