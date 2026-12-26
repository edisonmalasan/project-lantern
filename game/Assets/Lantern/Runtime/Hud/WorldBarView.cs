using System;
using Lantern.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace Lantern
{
    // The plain first-evening bar, at the bottom left of the same 1920 by 1080 layer as the rest of the HUD.
    internal sealed class WorldBarView : IDisposable
    {
        private readonly Canvas layer = HudParts.Layer("World quick bar");
        private readonly Image[] borders = new Image[Bag.QuickPlaces];
        private readonly Text[] labels = new Text[Bag.QuickPlaces];
        private readonly Text chosen, refusal, pickup;
        private QuickPlace[] last;
        private float refuseUntil, foundUntil;

        public WorldBarView()
        {
            for (int i = 0; i < borders.Length; i++)
            {
                var frame = HudParts.Picture(layer.transform, $"Place {i + 1}", Vector2.zero,
                    new Vector2(48 + 70 * i, 10), new Vector2(56, 56), HudParts.Mist);
                borders[i] = frame;
                var inside = HudParts.Picture(frame.transform, "Backing", HudParts.Middle, Vector2.zero,
                    new Vector2(52, 52), HudParts.PlayerBacking);
                labels[i] = HudParts.Words(inside.transform, "Item", HudParts.Middle, Vector2.zero,
                    new Vector2(52, 52), 14, TextAnchor.MiddleCenter);
            }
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
                new Vector2(width, 40), 22, TextAnchor.MiddleCenter);
        }

        public void Show(QuickPlace[] bar)
        {
            for (int i = 0; i < bar.Length; i++)
            {
                QuickPlace place = bar[i];
                if (last != null && last[i].Kind == place.Kind && last[i].Count == place.Count
                    && last[i].IsChosen == place.IsChosen && last[i].IsFavourite == place.IsFavourite
                    && last[i].IsMoving == place.IsMoving)
                    continue;
                bool empty = place.Kind == ItemKind.None;
                string name = empty ? "" : Item.Of(place.Kind).Name;
                string shortName = name.Length <= 6 ? name : name.Substring(0, 5) + "…";
                string number = place.IsChosen ? $"[{i + 1}]" : (i + 1).ToString();
                string mark = place.IsFavourite ? " *" : "";
                labels[i].text = empty ? number : $"{number}{mark}\n{shortName}\n{place.Count}";
                labels[i].color = place.IsMoving ? HudParts.Mist : HudParts.Paper;
                borders[i].color = place.IsChosen ? HudParts.Light : HudParts.Mist;
                if (place.IsChosen)
                {
                    chosen.text = $"{name}  × {place.Count}";
                    HudParts.Show(chosen.transform.parent, !empty);
                }
            }
            last = bar;
            HudParts.Show(refusal.transform.parent, Time.time < refuseUntil);
            HudParts.Show(pickup.transform.parent, Time.time < foundUntil);
        }

        public void Found(ItemKind kind, int count)
        {
            pickup.text = $"+ {count} {Item.Of(kind).Name}";
            foundUntil = Time.time + 2;
        }

        public void Say(Refusal why, int? power)
        {
            refusal.text = why switch
            {
                Refusal.TooFar => "Too far away.",
                Refusal.Protected => "This has to stay.",
                Refusal.PickTooWeak when power.HasValue => $"Too hard. This needs a pick with power {power}.",
                Refusal.Taken => "Something is there already.",
                Refusal.NothingToHoldOn => "It needs a Block beside it, or a wall behind it.",
                Refusal.SomebodyThere => "Somebody stands there.",
                Refusal.NotInTheBag => "You have no more of these.",
                Refusal.NoRoom => "Your bag is full.",
                Refusal.WallThere => "Take the old wall down first.",
                Refusal.NotEmpty => "This chest is not empty.",
                Refusal.Changed or Refusal.TakenAlready => "A friend was faster.",
                _ => "You cannot place this."
            };
            refuseUntil = Time.time + 2;
        }

        public void Dispose() => UnityEngine.Object.Destroy(layer.gameObject);
    }
}
