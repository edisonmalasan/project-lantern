using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Lantern
{
    /// <summary>Play, Join, Settings or Quit. It talks only to GameSession.</summary>
    public sealed class StartScreen : MonoBehaviour
    {
        /// <summary>What Quit does. Tests swap it, so that they are not closed.</summary>
        internal static Action CloseGame = Application.Quit;

        private GameSession session;
        private Button play, world, join, settings, quit;
        private GameObject menu;
        private MenuPage settingsPage;
        private InputField address;
        private Text message;
        private InputAction back;

        private void Start()
        {
            session = GameSession.Current;
            GameSound.OnStartScreen(gameObject);

            RectTransform column = MenuUi.Column(transform, "Start menu", new Color(0.07f, 0.08f, 0.12f));
            menu = column.parent.gameObject;
            MenuUi.Label(column, UiText.Title, 64);
            play = MenuUi.Button(column, UiText.Play, session.Play);
            MenuUi.Label(column, UiText.Address);
            address = MenuUi.Field(column, session.Address);
            join = MenuUi.Button(column, UiText.Join, Join);
            world = MenuUi.Button(column, UiText.World, session.PlayWorld);
            settings = MenuUi.Button(column, UiText.Settings, () => settingsPage.Open(menu, settings));
            quit = MenuUi.Button(column, UiText.Quit, () => CloseGame());
            message = MenuUi.Message(column);
            MenuUi.Chain(play, address, join, world, settings, quit);
            settingsPage = MenuPage.Settings(transform);
            address.onSubmit.AddListener(_ => Join());

            back = new InputAction("Back", InputActionType.Button, "<Keyboard>/escape");
            back.AddBinding("<Gamepad>/buttonEast");
            back.performed += _ =>
            {
                if (settingsPage.IsOpen)
                    settingsPage.Close();
            };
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
            if (session.State != SessionState.Idle || EventSystem.current.currentSelectedGameObject != null)
                return;

            if (settingsPage.IsOpen)
                settingsPage.Focus();
            else
                MenuUi.Focus(ReturnTo());
        }

        private void Join() => session.Join(address.text);

        private Selectable ReturnTo()
        {
            if (session.LastEnd == SessionEnd.BadAddress)
                return address;
            if (session.LastEnd is SessionEnd.None or SessionEnd.Left || session.HostSteamId != 0)
                return play;
            if (session.IsHost)
                return session.IsWorld ? world : play;
            return !session.IsWorld && session.LastEnd is SessionEnd.HostLeft or SessionEnd.ConnectionLost
                ? play : join;
        }

        private void Show()
        {
            if (session.State != SessionState.Idle)
            {
                settingsPage.Close();
                if (menu.activeSelf && EventSystem.current != null)
                    EventSystem.current.SetSelectedGameObject(null);
                menu.SetActive(false);
                return;
            }
            message.text = session.EndMessage != "" ? session.EndMessage : session.Notice;
            if (settingsPage.IsOpen)
                return;
            menu.SetActive(true);
            MenuUi.Focus(ReturnTo());
        }
    }

    // The Start scene goes away before admission. Keep the busy menu on GameSession until
    // both the ground and the local player are ready, including when starting directly.
    internal sealed class EntryMenu : IDisposable
    {
        private readonly GameSession session;
        private readonly GameObject menu;
        private readonly InputField address;
        private readonly Button cancel, retry, leaveAnyway;
        private readonly VerticalLayoutGroup layout;
        private readonly Text status;
        private readonly InputAction back;

        internal EntryMenu(GameSession session)
        {
            this.session = session;
            RectTransform column = MenuUi.Column(session.transform, "Joining menu", new Color(0.07f, 0.08f, 0.12f));
            menu = column.parent.gameObject;
            MenuUi.Label(column, UiText.Title, 64);
            MenuUi.Button(column, UiText.Play, session.Play).interactable = false;
            MenuUi.Label(column, UiText.Address);
            address = MenuUi.Field(column, session.Address);
            address.interactable = false;
            MenuUi.Button(column, UiText.Join, () => session.Join(address.text)).interactable = false;
            cancel = MenuUi.Button(column, UiText.Cancel, session.Leave);
            MenuUi.Chain(cancel);
            retry = MenuUi.Button(column, UiText.SaveAndLeave, session.Leave);
            leaveAnyway = MenuUi.Button(column, UiText.LeaveAnyway, () => session.Leave(true));
            MenuUi.Chain(retry, leaveAnyway);
            layout = column.GetComponent<VerticalLayoutGroup>();
            status = MenuUi.Message(column);
            back = new InputAction("Cancel", InputActionType.Button, "<Keyboard>/escape");
            back.AddBinding("<Gamepad>/buttonEast");
            back.performed += _ => session.Leave();
        }

        internal void Show()
        {
            address.text = session.Address;
            bool failed = session.RetrySave;
            cancel.gameObject.SetActive(!failed);
            retry.gameObject.SetActive(failed);
            leaveAnyway.gameObject.SetActive(failed);
            // Balance the extra row below with space above so retry stays exactly where Cancel was.
            int row = Mathf.RoundToInt(((RectTransform)leaveAnyway.transform).sizeDelta.y + layout.spacing);
            layout.padding = new RectOffset(0, 0, failed ? row : 0, 0);
            menu.SetActive(true);
            back.Enable();
            Refresh(refocus: true);
        }

        internal void Refresh(bool refocus = false)
        {
            // Each scene has its own EventSystem.
            MenuUi.EnsureEventSystem();
            status.text = session.RetrySave ? UiText.RetrySave : session.EntryStatus;
            GameObject selected = EventSystem.current.currentSelectedGameObject;
            if (!refocus && session.RetrySave && selected == leaveAnyway.gameObject)
                return;
            Button first = session.RetrySave ? retry : cancel;
            if (selected != first.gameObject)
                MenuUi.Focus(first);
        }

        internal void Hide()
        {
            back.Disable();
            GameObject selected = EventSystem.current?.currentSelectedGameObject;
            if (selected != null && selected.transform.IsChildOf(menu.transform))
                EventSystem.current.SetSelectedGameObject(null);
            menu.SetActive(false);
        }

        public void Dispose() => back.Dispose();
    }
}
