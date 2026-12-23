using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lantern
{
    /// <summary>
    /// One line under Settings. Left and right change it, and it acts at once. With a mouse, click its left or
    /// right half.
    /// </summary>
    internal sealed class MenuOption : Selectable, IPointerClickHandler, ISubmitHandler
    {
        private Text label;
        private Func<string> read;
        private Action<int> change;
        private bool changesOnSubmit;

        /// <param name="show">The words to show now.</param>
        /// <param name="step">Told -1 for left and 1 for right.</param>
        /// <param name="onSubmit">Whether Enter or A changes it too, as suits an on/off choice.</param>
        public void SetUp(Text text, Func<string> show, Action<int> step, bool onSubmit)
        {
            label = text;
            read = show;
            change = step;
            changesOnSubmit = onSubmit;
            Show();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            Show();
        }

        public override void OnMove(AxisEventData eventData)
        {
            if (eventData.moveDir == MoveDirection.Left)
                Change(-1);
            else if (eventData.moveDir == MoveDirection.Right)
                Change(1);
            else
                base.OnMove(eventData);
        }

        public void OnSubmit(BaseEventData eventData)
        {
            if (changesOnSubmit)
                Change(1);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            var rect = (RectTransform)transform;
            if (eventData.button == PointerEventData.InputButton.Left && RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    rect, eventData.position, eventData.pressEventCamera, out Vector2 where))
                Change(where.x < rect.rect.center.x ? -1 : 1);
        }

        private void Change(int direction)
        {
            change(direction);
            Show();
        }

        // Also runs while it is being made, before SetUp.
        private void Show()
        {
            if (read != null)
                label.text = read();
        }
    }
}
