using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Lantern
{
    /// <summary>
    /// Resume, Invite or Leave, opened with Escape or the controller's Start button. The game keeps running for
    /// everyone; only this player's own controls stop while the menu is open. Only the Host sees Invite.
    /// </summary>
    public sealed class PauseMenu : MonoBehaviour
    {
        private GameSession session;
        private GameObject menu;
        private Button resume, invite, leave;
        private Text notice;
        private InputAction toggle, back;
        private InputActionMap stoppedControls;

        public bool IsOpen => menu.activeSelf;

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
            leave = MenuUi.Button(column, UiText.Leave, Leave);
            MenuUi.Label(column, UiText.PauseHint);
            notice = MenuUi.Message(column);
            menu.SetActive(false);

            session = GameSession.Current;
            session.Changed += ShowNotice;

            toggle = new InputAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            toggle.AddBinding("<Gamepad>/start");
            toggle.performed += _ =>
            {
                if (IsOpen)
                    Close();
                else
                    Open();
            };
            toggle.Enable();

            back = new InputAction("Back", InputActionType.Button, "<Gamepad>/buttonEast");
            back.performed += _ => Close();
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
            if (IsOpen && EventSystem.current.currentSelectedGameObject == null)
                MenuUi.Focus(resume);
        }

        private void Open()
        {
            if (session.State != SessionState.Playing)
                return;

            // So that the button which picks Resume does not also make the Lantern Spirit act.
            InputActionMap controls = InputSystem.actions != null ? InputSystem.actions.FindActionMap("Player") : null;
            if (controls is { enabled: true })
            {
                controls.Disable();
                stoppedControls = controls;
            }

            invite.gameObject.SetActive(session.IsHost);
            if (session.IsHost)
                MenuUi.Chain(resume, invite, leave);
            else
                MenuUi.Chain(resume, leave);
            ShowNotice();
            menu.SetActive(true);
            IsCovering = true;
            MenuUi.Focus(resume);
        }

        private void ShowNotice() => notice.text = session.Notice;

        private void Close()
        {
            if (!IsOpen)
                return;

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
            Close();
            session.Leave();
        }
    }
}
