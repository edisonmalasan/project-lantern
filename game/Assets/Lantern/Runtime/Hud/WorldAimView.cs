using System;
using Lantern.Rules;
using UnityEngine;

namespace Lantern
{
    // Above the player and the layer that takes light. Two frames for the two Spots of a swing.
    internal sealed class WorldAimView : IDisposable
    {
        private readonly Sprite square = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 4f, 4f),
            new Vector2(0.5f, 0.5f), 4f);
        private readonly Frame target, second;

        public WorldAimView()
        {
            target = new Frame(square);
            second = new Frame(square);
        }

        public int Shown { get; private set; }

        public void Show(Spot? at, Spot? other, Refusal why)
        {
            target.Show(at, why);
            second.Show(other, why);
            Shown = (at.HasValue ? 1 : 0) + (other.HasValue ? 1 : 0);
        }

        public void Dispose()
        {
            target.Dispose();
            second.Dispose();
            UnityEngine.Object.Destroy(square);
        }

        private sealed class Frame
        {
            private readonly GameObject root = new("Hand aim");
            private readonly SpriteRenderer[] strokes = new SpriteRenderer[8];

            public Frame(Sprite square)
            {
                for (int i = 0; i < strokes.Length; i++)
                {
                    var part = new GameObject("Corner");
                    part.transform.SetParent(root.transform, false);
                    var stroke = part.AddComponent<SpriteRenderer>();
                    stroke.sprite = square;
                    stroke.sortingOrder = 6;
                    strokes[i] = stroke;
                }
                root.SetActive(false);
            }

            public void Show(Spot? at, Refusal why)
            {
                if (root.activeSelf != at.HasValue)
                    root.SetActive(at.HasValue);
                if (!(at is Spot spot))
                    return;
                root.transform.position = new Vector3(spot.X + 0.5f, spot.Y + 0.5f, 0f);
                // Full outline, faint corners out of reach, broken sides for a refusal.
                float length = why == Refusal.None ? 0.5f : why == Refusal.TooFar ? 0.18f : 0.32f;
                Color colour = why == Refusal.None ? HudParts.Light : HudParts.Paper;
                if (why == Refusal.TooFar)
                    colour.a = 0.5f;
                const float width = 0.045f;
                for (int i = 0; i < strokes.Length; i++)
                {
                    var line = strokes[i];
                    float x = i % 2 == 0 ? length : width;
                    float y = i % 2 == 0 ? width : length;
                    line.transform.localScale = new Vector3(x, y, 1);
                    line.transform.localPosition = new Vector3((i < 4 ? -1 : 1) * (1 - x) / 2,
                        (i % 4 < 2 ? -1 : 1) * (1 - y) / 2, 0);
                    line.color = colour;
                }
            }

            public void Dispose() => UnityEngine.Object.Destroy(root);
        }
    }
}
