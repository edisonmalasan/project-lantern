using System;
using System.Collections.Generic;
using Lantern.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace Lantern
{
    internal sealed class WorldBarView : IDisposable
    {
        private readonly Canvas layer = HudParts.Layer("World quick bar");
        private readonly Slot[] slots = new Slot[Bag.QuickPlaces];
        private readonly Text chosen, refusal, pickup;
        private readonly WorldFeedback feedback = new();
        private QuickPlace[] last;
        private float foundUntil;

        private readonly WorldHand hand;
        private readonly FirstEvening evening;
        internal PromptLine Help { get; }

        public WorldBarView(WorldHand hand, Bag bag)
        {
            this.hand = hand;
            evening = new FirstEvening(bag);
            Help = new PromptLine(layer.transform, 126f);
            for (int i = 0; i < slots.Length; i++)
                slots[i] = new Slot(layer.transform, i);
            chosen = Line("In hand", new Vector2(48, 74), 546);
            refusal = Line("Refusal", new Vector2(540, 930), 840);
            pickup = Line("Picked up", new Vector2(1500, 74), 372);
            HudParts.Show(refusal.transform.parent, false);
            HudParts.Show(pickup.transform.parent, false);
        }

        private Text Line(string name, Vector2 position, int width)
        {
            var back = HudParts.Picture(layer.transform, name, Vector2.zero, position,
                new Vector2(width, 40), HudParts.PlayerBacking);
            return HudParts.Words(back.transform, "Line", HudParts.Middle, Vector2.zero,
                new Vector2(width, 40), 27, TextAnchor.MiddleCenter);
        }

        private sealed class Slot
        {
            private readonly Image frame;
            private readonly Text mark, count;
            private readonly RectTransform corners, pending, favourite;
            private readonly string number;

            internal Slot(Transform parent, int i)
            {
                number = (i + 1).ToString();
                frame = HudParts.Picture(parent, "Place " + number, Vector2.zero,
                    new Vector2(48 + 70 * i, 10), new Vector2(56, 56), HudParts.Mist);
                var inside = HudParts.Picture(frame.transform, "Backing", HudParts.Middle, Vector2.zero,
                    new Vector2(52, 52), HudParts.PlayerBacking).rectTransform;
                corners = HudParts.Corners(frame.rectTransform);
                mark = HudParts.Words(inside, "Mark", HudParts.Middle, Vector2.zero,
                    new Vector2(52, 26), 27, TextAnchor.MiddleCenter);
                count = HudParts.Words(inside, "Count", HudParts.Middle, Vector2.zero,
                    new Vector2(52, 26), 27, TextAnchor.MiddleCenter);
                favourite = HudParts.Part(inside, "Favourite", HudParts.Middle, new Vector2(17, 16), Vector2.zero);
                for (int ray = 0; ray < 5; ray++)
                {
                    var arm = HudParts.Picture(favourite, "Ray", HudParts.Middle, Vector2.zero, new Vector2(3, 7), HudParts.Light);
                    arm.rectTransform.pivot = HudParts.Bottom;
                    arm.transform.localRotation = Quaternion.Euler(0, 0, ray * 72);
                }
                pending = HudParts.Part(inside, "Pending", HudParts.Middle, Vector2.zero, Vector2.zero);
                for (int side = -1; side <= 1; side += 2)
                    for (int d = -20; d <= 20; d += 10)
                    {
                        HudParts.Picture(pending, "Dash", HudParts.Middle, new Vector2(d, side * 25), new Vector2(6, 2), HudParts.Paper);
                        HudParts.Picture(pending, "Dash", HudParts.Middle, new Vector2(side * 25, d), new Vector2(2, 6), HudParts.Paper);
                    }
            }

            internal void Show(QuickPlace place, string name)
            {
                bool empty = place.Kind == ItemKind.None;
                frame.color = place.IsChosen ? HudParts.Light : HudParts.Mist;
                HudParts.Show(corners, place.IsChosen);
                HudParts.Show(pending, place.IsMoving);
                HudParts.Show(favourite, !empty && place.IsFavourite);
                HudParts.Show(mark, !empty);
                count.rectTransform.anchoredPosition = empty ? Vector2.zero : new Vector2(0, -12);
                count.text = empty ? number : place.Count.ToString();
                if (empty)
                    return;
                // Two letters until the item pictures arrive. Leave room for the star.
                int space = name.LastIndexOf(' ');
                mark.text = space > 0 ? name.Substring(0, 1) + name[space + 1] : name.Substring(0, Math.Min(2, name.Length));
                mark.rectTransform.anchoredPosition = new Vector2(place.IsFavourite ? -7 : 0, 12);
                if (mark.preferredWidth > (place.IsFavourite ? 34 : 48))
                    mark.text = name.Substring(0, 1);
            }
        }

        public void Show(DeviceKind device, bool standing)
        {
            QuickPlace[] bar = hand.Bar();
            for (int i = 0; i < bar.Length; i++)
            {
                QuickPlace place = bar[i];
                if (last != null && last[i].Kind == place.Kind && last[i].Count == place.Count
                    && last[i].IsChosen == place.IsChosen && last[i].IsFavourite == place.IsFavourite
                    && last[i].IsMoving == place.IsMoving)
                    continue;
                bool empty = place.Kind == ItemKind.None;
                string name = empty ? "" : Item.Of(place.Kind).Name;
                slots[i].Show(place, name);
                if (place.IsChosen)
                {
                    chosen.text = empty ? "" : $"{name} × {place.Count}";
                    HudParts.Show(chosen.transform.parent, !empty);
                }
            }
            last = bar;
            layer.enabled = !PauseMenu.IsCovering;
            string message = feedback.Show(Time.time, PauseMenu.IsCovering);
            refusal.text = message ?? "";
            HudParts.Show(refusal.transform.parent, message != null);
            WorldHint hint = evening.Show(hand, Time.deltaTime, !standing || !layer.enabled || message != null);
            Help.Show(Prompt.ForWorld(hint), device);
            HudParts.Show(pickup.transform.parent, Time.time < foundUntil);
        }

        public void Found(ItemKind kind, int count)
        {
            string line = UiText.Words("pickup.line").Replace("{number}", count.ToString()).Replace("{item}", Item.Of(kind).Name);
            pickup.text = line;
            while (pickup.preferredWidth > pickup.rectTransform.sizeDelta.x && line.Length > 1)
            {
                line = line.Substring(0, line.Length - 1);
                pickup.text = line + "…";
            }
            foundUntil = Time.time + 2;
        }

        public void Say(string key, int? power = null) => feedback.Say(key, power);

        public void Dispose() => UnityEngine.Object.Destroy(layer.gameObject);
    }

    // The sound and frame still answer each attempt. Only the written line waits.
    internal sealed class WorldFeedback
    {
        private const string Full = "refuse.bag_full";
        private readonly Dictionary<string, float> shown = new();
        private string pending, line;
        private float until;
        private bool fullWaiting;
        private float? hiddenAt;
        private float remainingFull;

        internal void Say(string key, int? power = null)
        {
            if (key == Full)
                fullWaiting = true;
            else
                pending = UiText.Words(key).Replace("{number}", power.ToString());
        }

        internal string Show(float now, bool covered)
        {
            if (covered)
            {
                if (now < until)
                    hiddenAt ??= now;
                return null;
            }
            if (hiddenAt.HasValue)
            {
                until += now - hiddenAt.Value;
                hiddenAt = null;
            }
            if (pending != null)
            {
                Display(pending, now);
                pending = null;
            }
            if (now >= until && remainingFull > 0)
            {
                // Continue the same one-shot notice without recording a second display.
                line = UiText.Words(Full);
                until = now + remainingFull;
                remainingFull = 0;
            }
            if (now >= until && fullWaiting)
            {
                Display(UiText.Words(Full), now);
                fullWaiting = false;
            }
            return now < until ? line : null;
        }

        private void Display(string text, float now)
        {
            if (shown.TryGetValue(text, out float before) && now - before < 5)
                return;
            if (line == UiText.Words(Full) && now < until)
                remainingFull = until - now;
            shown[text] = now;
            line = text;
            until = now + 2;
        }
    }
}
