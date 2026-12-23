using System.Collections.Generic;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Short-lived pieces of light and dust: where a blade lands, where it bounces off, under the feet and behind a dash. They are
    /// only pictures and use none of the danger colours. The pieces are kept and used again.
    /// </summary>
    public sealed class Sparks : MonoBehaviour
    {
        // In front of the players, and dust behind them but on the floor.
        private const int Front = 20, OnFloor = 4;
        private const int Slivers = 5;
        // How long a sliver is drawn.
        private const float Drag = 9f, SliverLong = 0.34f;

        private static readonly Color Light = new(1f, 0.97f, 0.88f), Grey = new(0.75f, 0.77f, 0.8f), Dust = new(0.72f, 0.84f, 0.82f, 0.75f);

        private sealed class Piece
        {
            public SpriteRenderer Shape;
            public Vector2 Speed, From, To;
            public Color Colour;
            public float Age, Lasts;
        }

        private readonly List<Piece> pieces = new();
        private Transform holder;
        private Material material;
        private int turns;

        /// <summary>How many pieces are seen now.</summary>
        public int Shown { get; private set; }

        /// <summary>Whether a piece with this picture is seen now. For tests.</summary>
        internal bool Shows(string picture) =>
            holder != null && pieces.Exists(piece => piece.Age < piece.Lasts && piece.Shape.sprite.name == picture);

        /// <summary>Those of this thing, which makes them if it has none yet.</summary>
        public static Sparks Of(GameObject thing) =>
            thing.TryGetComponent(out Sparks found) ? found : thing.AddComponent<Sparks>();

        /// <summary>A hit that counts: all twelve hours of a clock flash up there, and slivers of light fly on.</summary>
        public void Hit(Vector2 at, Vector2 onwards)
        {
            float turn = NextTurn();
            Add("glow", at, Vector2.zero, 0f, 0.12f, Vector2.one * 0.5f, Vector2.one * 0.8f, Fade(Light, 0.75f), Front);
            Add("hit-burst", at, Vector2.zero, turn % 90f, 0.15f, Vector2.one * 0.75f, Vector2.one * 1.2f, Light, Front + 1);
            Fly(at, onwards, 70f, 9f, Light, 0.26f);
        }

        /// <summary>The blade met something shielded: a small grey spark, and grey slivers that fly back.</summary>
        public void Clink(Vector2 at, Vector2 back)
        {
            Add("clink", at, Vector2.zero, NextTurn() % 90f, 0.15f, Vector2.one * 0.8f, Vector2.one, Grey, Front + 1);
            Fly(at, back, 50f, 5f, Grey, 0.18f);
        }

        /// <summary>Feet come down there, or push off from there: dust to both sides. strength is from 0 to 1.</summary>
        public void Puff(Vector2 feet, float strength)
        {
            for (int side = -1; side <= 1; side += 2)
                Add("puff", feet + new Vector2(side * 0.16f, 0.12f), new Vector2(side * (1.5f + 2f * strength), 0.35f), 0f, 0.34f,
                    new Vector2(0.36f, 0.24f), new Vector2(1.05f, 0.6f) * (0.6f + 0.4f * strength), Fade(Dust, 0.5f + 0.5f * strength), OnFloor);
        }

        /// <summary>
        /// Someone dashes past there: thin lines of light are left behind them. way is 1 to the right and -1 to the left.
        /// Called again and again while the dash lasts.
        /// </summary>
        public void Rush(Vector2 middle, float way)
        {
            float shake = NextTurn();
            Add("glow", middle + new Vector2(-way * 0.2f, 0.2f), Vector2.zero, 0f, 0.2f, new Vector2(0.55f, 0.36f), new Vector2(0.6f, 0.12f), Fade(Dust, 0.4f), OnFloor);
            for (int i = 0; i < 2; i++)
            {
                float high = (i == 0 ? 0.34f : -0.16f) + 0.2f * Mathf.Sin(shake + i * 2f), length = 1f + 0.35f * Mathf.Sin(shake * 1.3f + i);
                Add("sliver", middle + new Vector2(-way * (0.25f + length / 2f), high), new Vector2(way * 2f, 0f), 0f, 0.22f,
                    new Vector2(length / SliverLong, 1f), new Vector2(length * 0.7f / SliverLong, 0.4f), Fade(Light, 0.85f), OnFloor);
            }
        }

        private void Fly(Vector2 at, Vector2 way, float spread, float speed, Color colour, float lasts)
        {
            float middle = Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg, first = NextTurn();
            for (int i = 0; i < Slivers; i++)
            {
                // Spread evenly, then shaken a little, so that no two bursts are alike.
                float degrees = middle + spread * (2f * (i + 0.5f) / Slivers - 1f) + Mathf.Sin(first + i * 2.4f) * 12f;
                float fast = speed * (0.65f + 0.35f * Mathf.Sin(first * 1.7f + i * 4.1f));
                var direction = new Vector2(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));
                Add("sliver", at + direction * 0.42f, direction * fast, degrees, lasts * (0.8f + 0.2f * (i % 3)),
                    new Vector2(1.2f, 1f), new Vector2(0.5f, 0.3f), colour, Front);
            }
        }

        private void Add(string picture, Vector2 at, Vector2 speed, float turn, float lasts, Vector2 from, Vector2 to, Color colour, int order)
        {
            ForgetLost();
            Piece piece = null;
            foreach (Piece one in pieces)
                if (one.Age >= one.Lasts)
                {
                    piece = one;
                    break;
                }
            if (piece == null)
            {
                if (holder == null)
                    Build();
                piece = new Piece { Shape = new GameObject("Spark").AddComponent<SpriteRenderer>() };
                piece.Shape.transform.SetParent(holder, false);
                piece.Shape.sharedMaterial = material;
                pieces.Add(piece);
            }

            piece.Shape.sprite = PictureSheet.For(picture is "glow" or "puff" ? "dangers" : "signs")[picture];
            piece.Shape.sortingOrder = order;
            // Those on the floor have the same order as a Slam's wave, so they are a little further from the camera, behind it.
            piece.Shape.transform.SetPositionAndRotation(
                new Vector3(at.x, at.y, order == OnFloor ? 0.02f : 0f), Quaternion.Euler(0f, 0f, turn));
            piece.Speed = speed;
            piece.From = from;
            piece.To = to;
            piece.Colour = colour;
            piece.Lasts = lasts;
            piece.Age = 0f;
            Show(piece);
            piece.Shape.enabled = true;
            Shown++;
            enabled = true;
        }

        /// <summary>The scene the pieces were made in can go while the thing they belong to stays.</summary>
        private void ForgetLost()
        {
            if (holder != null)
                return;
            pieces.Clear();
            Shown = 0;
        }

        private void Build()
        {
            // Not under the thing itself: that moves, turns and is scaled.
            holder = new GameObject("Sparks of " + name).transform;
            if (TryGetComponent(out SpriteRenderer shape))
                material = shape.sharedMaterial;
        }

        private static void Show(Piece piece)
        {
            float share = piece.Age / piece.Lasts, late = 1f - share;
            Vector2 size = Vector2.Lerp(piece.From, piece.To, 1f - late * late);
            piece.Shape.transform.localScale = new Vector3(size.x, size.y, 1f);
            piece.Shape.color = Fade(piece.Colour, Mathf.Clamp01(late * 1.8f));
        }

        private void LateUpdate()
        {
            ForgetLost();
            Shown = 0;
            foreach (Piece piece in pieces)
            {
                if (piece.Age >= piece.Lasts)
                    continue;

                piece.Age += Time.deltaTime;
                if (piece.Age >= piece.Lasts)
                {
                    piece.Shape.enabled = false;
                    continue;
                }
                Shown++;
                piece.Speed *= Mathf.Exp(-Drag * Time.deltaTime);
                piece.Shape.transform.position += (Vector3)(piece.Speed * Time.deltaTime);
                Show(piece);
            }
            if (Shown == 0)
                enabled = false;
        }

        private static Color Fade(Color colour, float share) => new(colour.r, colour.g, colour.b, colour.a * share);

        private float NextTurn() => ++turns * 47f;

        private void OnDestroy()
        {
            if (holder != null)
                Destroy(holder.gameObject);
        }
    }
}
