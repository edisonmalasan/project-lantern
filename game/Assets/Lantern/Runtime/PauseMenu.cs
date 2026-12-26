using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Lantern
{
    /// <summary>
    /// Resume, Invite, Controls, Settings or Leave, opened with Escape or the controller's Start button. The game
    /// keeps running for everyone; only this player's own controls stop while the menu is open. Only a Host who
    /// can use Steam sees Invite.
    /// </summary>
    public sealed class PauseMenu : MonoBehaviour
    {
        private GameSession session;
        private GameObject menu;
        private Button resume, invite, controls, settings, leave, leaveAnyway;
        private MenuPage controlsPage, settingsPage;
        private Text notice;
        private InputAction toggle, back;
        private InputActionMap stoppedControls;

        /// <summary>True on its Controls and Settings pages too.</summary>
        public bool IsOpen { get; private set; }

        /// <summary>A pause menu is open on this PC. What is drawn over the game hides meanwhile.</summary>
        public static bool IsCovering { get; private set; }

        // Entering Play mode does not reset static fields.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastRun() => IsCovering = false;

        private void Awake()
        {
            RectTransform column = MenuUi.Column(transform, "Pause menu", new Color(0f, 0f, 0f, 0.7f));
            menu = column.parent.gameObject;
            resume = MenuUi.Button(column, UiText.Resume, Close);
            invite = MenuUi.Button(column, UiText.Invite, () => session.Invite());
            controls = MenuUi.Button(column, UiText.Controls, () => controlsPage.Open(menu, controls));
            settings = MenuUi.Button(column, UiText.Settings, () => settingsPage.Open(menu, settings));
            leave = MenuUi.Button(column, UiText.Leave, Leave);
            leaveAnyway = MenuUi.Button(column, UiText.LeaveAnyway, () => session.Leave(true));
            leaveAnyway.gameObject.SetActive(false);
            MenuUi.Label(column, UiText.PauseHint);
            notice = MenuUi.Message(column);
            menu.SetActive(false);
            controlsPage = MenuPage.Controls(transform);
            settingsPage = MenuPage.Settings(transform);

            session = GameSession.Current;
            session.Changed += ShowNotice;

            toggle = new InputAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            toggle.AddBinding("<Gamepad>/start");
            toggle.performed += _ =>
            {
                if (IsOpen)
                    GoBack();
                else
                    Open();
            };
            toggle.Enable();

            back = new InputAction("Back", InputActionType.Button, "<Gamepad>/buttonEast");
            back.performed += _ => GoBack();
            back.Enable();
        }

        private void OnDestroy()
        {
            IsCovering = false;
            if (session != null)
                session.Changed -= ShowNotice;
            toggle.Dispose();
            back.Dispose();
            GiveControlsBack();
        }

        private void Update()
        {
            if (!IsOpen || EventSystem.current.currentSelectedGameObject != null)
                return;

            if (controlsPage.IsOpen)
                controlsPage.Focus();
            else if (settingsPage.IsOpen)
                settingsPage.Focus();
            else
                MenuUi.Focus(resume);
        }

        private void Open()
        {
            if (session.State != SessionState.Playing)
                return;

            // So that the button which picks Resume does not also make the Lantern Spirit act.
            InputActionMap player = InputSystem.actions != null ? InputSystem.actions.FindActionMap("Player") : null;
            if (player is { enabled: true })
            {
                player.Disable();
                stoppedControls = player;
            }

            bool canInvite = session.CanOfferInvite;
            invite.gameObject.SetActive(canInvite);
            if (canInvite)
                MenuUi.Chain(resume, invite, controls, settings, leave);
            else
                MenuUi.Chain(resume, controls, settings, leave);
            menu.SetActive(true);
            IsOpen = true;
            ShowNotice();
            IsCovering = true;
            MenuUi.Focus(resume);
        }

        private void ShowNotice()
        {
            notice.text = session.Notice;
            if (!session.RetrySave)
                return;
            if (!IsOpen)
                Open();
            leaveAnyway.gameObject.SetActive(true);
            MenuUi.Chain(resume, controls, settings, leave, leaveAnyway);
        }

        /// <summary>From a page to the menu, and from the menu to the game.</summary>
        private void GoBack()
        {
            if (controlsPage.IsOpen)
                controlsPage.Close();
            else if (settingsPage.IsOpen)
                settingsPage.Close();
            else
                Close();
        }

        private void Close()
        {
            if (!IsOpen)
                return;

            IsOpen = false;
            menu.SetActive(false);
            IsCovering = false;
            EventSystem.current.SetSelectedGameObject(null);
            GiveControlsBack();
        }

        private void GiveControlsBack()
        {
            stoppedControls?.Enable();
            stoppedControls = null;
        }

        private void Leave()
        {
            session.Leave();
            if (!session.RetrySave)
                Close();
        }
    }
}
