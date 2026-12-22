using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Lantern
{
    /// <summary>
    /// Resume or Leave, opened with Escape or the controller's Start button. The game keeps running for
    /// everyone; only this player's own controls stop while the menu is open.
    /// </summary>
    public sealed class PauseMenu : MonoBehaviour
    {
        private GameObject menu;
        private Button resume;
        private InputAction toggle, back;
        private InputActionMap stoppedControls;

        public bool IsOpen => menu.activeSelf;

        private void Awake()
        {
            RectTransform column = MenuUi.Column(transform, "Pause menu", new Color(0f, 0f, 0f, 0.7f));
            menu = column.parent.gameObject;
            resume = MenuUi.Button(column, UiText.Resume, Close);
            Button leave = MenuUi.Button(column, UiText.Leave, Leave);
            MenuUi.Label(column, UiText.PauseHint);
            MenuUi.Chain(resume, leave);
            menu.SetActive(false);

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
            if (GameSession.Current.State != SessionState.Playing)
                return;

            // So that the button which picks Resume does not also make the Lantern Spirit act.
            InputActionMap controls = InputSystem.actions != null ? InputSystem.actions.FindActionMap("Player") : null;
            if (controls is { enabled: true })
            {
                controls.Disable();
                stoppedControls = controls;
            }

            menu.SetActive(true);
            MenuUi.Focus(resume);
        }

        private void Close()
        {
            if (!IsOpen)
                return;

            menu.SetActive(false);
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
            GameSession.Current.Leave();
        }
    }
}
