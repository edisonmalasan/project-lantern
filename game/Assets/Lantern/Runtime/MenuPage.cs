using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lantern
{
    /// <summary>A page that takes the place of the menu it was opened from, until Back.</summary>
    internal sealed class MenuPage
    {
        private static readonly Color Background = new(0.07f, 0.08f, 0.12f, 0.96f);

        private readonly GameObject root;
        private readonly Selectable first;
        private GameObject menu;
        private Selectable openedBy;

        public bool IsOpen => root.activeSelf;

        private MenuPage(GameObject page, Selectable focus)
        {
            root = page;
            first = focus;
            root.SetActive(false);
        }

        /// <summary>Music, Effects and Camera shake. Each acts at once and is kept on this PC (GameOptions).</summary>
        public static MenuPage Settings(Transform parent)
        {
            MenuPage page = null;
            RectTransform column = MenuUi.Column(parent, "Settings page", Background);
            MenuUi.Label(column, UiText.Settings, 48);
            MenuOption music = Level(column, UiText.Music, () => GameOptions.MusicLevel, v => GameOptions.MusicLevel = v);
            MenuOption effects = Level(column, UiText.Effects, () => GameOptions.EffectsLevel, v => GameOptions.EffectsLevel = v);
            MenuOption shake = MenuUi.Option(column, UiText.CameraShake,
                () => $"{UiText.CameraShake}    <  {(GameOptions.CameraShake ? UiText.On : UiText.Off)}  >",
                _ => GameOptions.CameraShake = !GameOptions.CameraShake, onSubmit: true);
            Button back = MenuUi.Button(column, UiText.Back, () => page.Close());
            MenuUi.Label(column, UiText.SettingsHint);
            MenuUi.Chain(music, effects, shake, back);
            return page = new MenuPage(column.parent.gameObject, music);
        }

        /// <summary>Keyboard and controller side by side.</summary>
        public static MenuPage Controls(Transform parent, bool world)
        {
            MenuPage page = null;
            RectTransform column = MenuUi.Column(parent, "Controls page", Background);
            column.GetComponent<VerticalLayoutGroup>().spacing = 8;
            MenuUi.Label(column, UiText.Controls, 48);
            MenuUi.Row(column, new[] { "", UiText.Keyboard, UiText.Controller });
            List<string[]> rows = ControlsList.Rows(world);
            foreach (string[] row in rows)
                MenuUi.Row(column, row);
            Button back = MenuUi.Button(column, UiText.Back, () => page.Close());
            MenuUi.Chain(back);
            return page = new MenuPage(column.parent.gameObject, back);
        }

        /// <summary>Hides the menu and shows this instead.</summary>
        public void Open(GameObject from, Selectable by)
        {
            menu = from;
            openedBy = by;
            EventSystem.current.SetSelectedGameObject(null);
            menu.SetActive(false);
            root.SetActive(true);
            Focus();
        }

        /// <summary>Back to the menu, on the button that opened this.</summary>
        public void Close()
        {
            if (!IsOpen)
                return;

            EventSystem.current.SetSelectedGameObject(null);
            root.SetActive(false);
            menu.SetActive(true);
            MenuUi.Focus(openedBy);
        }

        public void Focus() => MenuUi.Focus(first);

        private static MenuOption Level(Transform parent, string name, Func<int> get, Action<int> set) =>
            MenuUi.Option(parent, name, () => $"{name}    <  {get()}  >", step => set(get() + step), onSubmit: false);
    }
}
