using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Lantern
{
    /// <summary>Builds the plain menus in code, so there are no UI prefabs to keep in step.</summary>
    internal static class MenuUi
    {
        private const int FontSize = 32;
        private static readonly Vector2 ControlSize = new(440, 64);
        private static readonly float[] ColumnStarts = { 0f, 320f, 760f };

        /// <summary>A full-screen layer with a centred column to put controls in.</summary>
        public static RectTransform Column(Transform parent, string name, Color background)
        {
            EnsureEventSystem();

            var root = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(Image));
            root.transform.SetParent(parent, false);
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            // A window of another shape shows more around the menu, never less of it.
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            root.GetComponent<Image>().color = background;

            var column = new GameObject("Column", typeof(VerticalLayoutGroup));
            column.transform.SetParent(root.transform, false);
            var rect = (RectTransform)column.transform;
            Fill(rect);
            var layout = column.GetComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = 20;
            layout.childControlWidth = layout.childControlHeight = false;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;
            return rect;
        }

        public static Text Label(Transform parent, string text, int size = FontSize)
        {
            Text label = NewText(parent, text, size, Color.white);
            label.rectTransform.sizeDelta = new Vector2(1200, size * 1.8f);
            return label;
        }

        /// <summary>A label with room for a message of several lines.</summary>
        public static Text Message(Transform parent)
        {
            Text label = Label(parent, "");
            label.rectTransform.sizeDelta = new Vector2(1200, FontSize * 4f);
            label.verticalOverflow = VerticalWrapMode.Overflow;
            return label;
        }

        public static Button Button(Transform parent, string text, UnityEngine.Events.UnityAction onClick)
        {
            var button = Control<Button>(parent, text);
            button.onClick.AddListener(onClick);
            Text label = NewText(button.transform, text, FontSize, Color.black);
            Fill(label.rectTransform);
            return button;
        }

        public static InputField Field(Transform parent, string value)
        {
            var field = Control<AddressField>(parent, "Address field");
            Text text = NewText(field.transform, "", FontSize, Color.black);
            Fill(text.rectTransform);
            text.supportRichText = false;
            field.textComponent = text;
            field.text = value;
            return field;
        }

        /// <summary>A choice that left and right change. See MenuOption.</summary>
        public static MenuOption Option(Transform parent, string name, System.Func<string> show,
            System.Action<int> step, bool onSubmit)
        {
            var option = Control<MenuOption>(parent, name);
            Text label = NewText(option.transform, "", FontSize, Color.black);
            Fill(label.rectTransform);
            option.SetUp(label, show, step, onSubmit);
            return option;
        }

        /// <summary>One line of a table with three columns. The last of only two cells runs on over the third.</summary>
        public static void Row(Transform parent, string[] cells)
        {
            var row = new GameObject("Row", typeof(RectTransform));
            row.transform.SetParent(parent, false);
            ((RectTransform)row.transform).sizeDelta = new Vector2(1560, 38);
            for (int i = 0; i < cells.Length; i++)
            {
                Text cell = NewText(row.transform, cells[i], 27, Color.white);
                cell.alignment = TextAnchor.MiddleLeft;
                cell.horizontalOverflow = HorizontalWrapMode.Overflow;
                Fill(cell.rectTransform);
                cell.rectTransform.offsetMin = new Vector2(ColumnStarts[i], 0f);
            }
        }

        /// <summary>Up and down move through these controls, in this order, and wrap around.</summary>
        public static void Chain(params Selectable[] controls)
        {
            for (int i = 0; i < controls.Length; i++)
            {
                controls[i].navigation = new Navigation
                {
                    mode = Navigation.Mode.Explicit,
                    selectOnUp = controls[(i + controls.Length - 1) % controls.Length],
                    selectOnDown = controls[(i + 1) % controls.Length]
                };
            }
        }

        public static void Focus(Selectable control) =>
            EventSystem.current.SetSelectedGameObject(control.gameObject);

        private static T Control<T>(Transform parent, string name) where T : Selectable
        {
            var target = new GameObject(name, typeof(Image), typeof(T));
            target.transform.SetParent(parent, false);
            ((RectTransform)target.transform).sizeDelta = ControlSize;
            var control = target.GetComponent<T>();
            // The focused control turns yellow, so it is clear what Enter or the A button will do.
            ColorBlock colors = control.colors;
            colors.normalColor = new Color(0.72f, 0.72f, 0.76f);
            colors.highlightedColor = Color.white;
            colors.selectedColor = new Color(1f, 0.82f, 0.2f);
            colors.pressedColor = new Color(0.85f, 0.65f, 0.1f);
            colors.disabledColor = new Color(0.35f, 0.35f, 0.38f);
            control.colors = colors;
            RectTransform corners = HudParts.Corners((RectTransform)target.transform);
            var focus = target.AddComponent<EventTrigger>();
            var selected = new EventTrigger.Entry { eventID = EventTriggerType.Select };
            var cleared = new EventTrigger.Entry { eventID = EventTriggerType.Deselect };
            selected.callback.AddListener(_ => HudParts.Show(corners, true));
            cleared.callback.AddListener(_ => HudParts.Show(corners, false));
            focus.triggers.Add(selected);
            focus.triggers.Add(cleared);
            return control;
        }

        private static Text NewText(Transform parent, string text, int size, Color color)
        {
            var target = new GameObject("Text", typeof(Text));
            target.transform.SetParent(parent, false);
            var label = target.GetComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = size;
            label.color = color;
            label.alignment = TextAnchor.MiddleCenter;
            label.text = text;
            return label;
        }

        private static void Fill(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        /// <summary>
        /// Menus get their own input actions. The project's UI actions also move the focus with W, A, S and D,
        /// which would jump out of the address field while typing.
        /// </summary>
        internal static void EnsureEventSystem()
        {
            if (EventSystem.current != null)
                return;

            var actions = ScriptableObject.CreateInstance<InputActionAsset>();
            InputActionMap map = actions.AddActionMap("Menu");

            InputAction move = map.AddAction("Move", InputActionType.PassThrough);
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
            move.AddBinding("<Gamepad>/dpad");
            move.AddBinding("<Gamepad>/leftStick");

            InputAction submit = map.AddAction("Submit", InputActionType.Button);
            submit.AddBinding("<Keyboard>/enter");
            submit.AddBinding("<Keyboard>/numpadEnter");
            submit.AddBinding("<Gamepad>/buttonSouth");

            InputAction point = map.AddAction("Point", InputActionType.PassThrough, "<Mouse>/position");
            InputAction click = map.AddAction("Click", InputActionType.PassThrough, "<Mouse>/leftButton");

            var events = new GameObject("EventSystem", typeof(EventSystem));
            var module = events.AddComponent<InputSystemUIInputModule>();
            module.actionsAsset = actions;
            module.move = InputActionReference.Create(move);
            module.submit = InputActionReference.Create(submit);
            module.point = InputActionReference.Create(point);
            module.leftClick = InputActionReference.Create(click);
            module.cancel = null;
        }
    }
}
