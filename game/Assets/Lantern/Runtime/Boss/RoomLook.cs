using System.Collections.Generic;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Draws the Bell's room: a city behind the hall in layers, and the floor, walls, ledges, rail and hooks. It is
    /// only a picture. What is solid stays the boxes in BossArena.prefab, which are made see-through; without the
    /// pictures they stay as they are, so what is solid is always seen. The pictures are made by
    /// docs/design-system/tools/build-room.mjs and build-sheets.mjs.
    /// </summary>
    [DefaultExecutionOrder(100)] // After the camera has moved.
    public sealed class RoomLook : MonoBehaviour
    {
        // The floor and walls hide the part of a Toll ring that is outside the room, and are behind the players. A Slam's
        // waves have the same order, so the floor and walls are also a little further from the camera.
        private const int InFront = 4, Behind = -4, HookOrder = -10, ChainOrder = -12;
        private const float FurtherBack = 0.5f;

        // How the glow round a hook is drawn. TetherTarget makes it larger and stronger while the hook is the chosen one.
        private static readonly Color HookGlow = new(0.39f, 0.89f, 1f, 0.35f);
        private const float HookGlowRadius = 1.16f, HookTop = 0.62f, RingTurns = 20f;

        // From far to near. Follows: 1 would stay with the camera, as if endlessly far away, and 0 stays in the room.
        private static readonly (string Name, float Follows, int Order)[] Distances =
        {
            ("far", 0.9f, -60), ("city", 0.7f, -50), ("mid", 0.45f, -40), ("beams", 0.3f, -35), ("near", 0.15f, -30)
        };

        private readonly List<(Transform Layer, float Follows)> layers = new();
        private readonly List<(TetherTarget Hook, SpriteRenderer Ring)> rings = new();
        private readonly List<Sprite> made = new();
        private Vector2 middle;
        private Material material;
        private Camera view;

        private void Awake()
        {
            PictureSheet solid = PictureSheet.For("room"), signs = PictureSheet.For("signs");
            if (!solid.IsHere || !signs.IsHere)
            {
                Debug.LogError("The pictures of the room are missing from Resources/Drawn. Plain shapes are drawn instead.");
                return;
            }

            Transform floor = transform.Find("Floor");
            material = floor.GetComponent<SpriteRenderer>().sharedMaterial;
            Rect area = GetComponent<RoomBounds>().Area;
            middle = area.center;
            foreach ((string name, float follows, int order) in Distances)
                AddLayer(name, follows, order, area.width);

            Vector2 half = floor.localScale / 2f;
            Replace("Floor", solid["floor"], InFront, new Vector2(0f, half.y));
            Replace("LeftLedge", solid["ledge-left"], Behind);
            Replace("RightLedge", solid["ledge-right"], Behind);
            Replace("Rail", solid["rail"], Behind);
            foreach ((string wall, float side) in new[] { ("LeftWall", -1f), ("RightWall", 1f) })
            {
                Transform box = Hide(wall);
                float x = box.localPosition.x - side * box.localScale.x / 2f, tall = solid["wall"].bounds.size.y;
                for (float y = 0f; y < area.yMax - transform.position.y; y += tall)
                    Add(wall, transform, solid["wall"], InFront, new Vector2(x, y)).transform.localScale = new Vector3(side, 1f, 1f);
            }
            foreach (TetherTarget hook in GetComponentsInChildren<TetherTarget>())
                Dress(hook, solid["hanging-chain"], signs);
        }

        private void AddLayer(string name, float follows, int order, float width)
        {
            var picture = Resources.Load<Texture2D>("Room/" + name);
            if (picture == null)
                return; // The layer in front of it is enough to play.

            Sprite sprite = Sprite.Create(picture, new Rect(0f, 0f, picture.width, picture.height),
                new Vector2(0.5f, 0.5f), picture.width / width, 0, SpriteMeshType.FullRect);
            sprite.name = name;
            made.Add(sprite);
            Transform layer = Add("Layer " + name, transform, sprite, order, Vector2.zero).transform;
            layer.position = middle;
            layers.Add((layer, follows));
        }

        /// <summary>Makes a plain shape of the prefab see-through, and gives its place.</summary>
        private Transform Hide(string name)
        {
            Transform thing = transform.Find(name);
            thing.GetComponent<SpriteRenderer>().color = Color.clear;
            return thing;
        }

        private void Replace(string name, Sprite sprite, int order, Vector2 from = default)
        {
            Vector2 at = Hide(name).localPosition;
            Add(name, transform, sprite, order, at + from);
        }

        private SpriteRenderer Add(string name, Transform parent, Sprite sprite, int order, Vector2 at)
        {
            var part = new GameObject(name + " picture").AddComponent<SpriteRenderer>();
            part.transform.SetParent(parent, false);
            part.transform.localPosition = new Vector3(at.x, at.y, order == InFront ? FurtherBack : 0f);
            part.sprite = sprite;
            part.sharedMaterial = material;
            part.sortingOrder = order;
            return part;
        }

        private void Dress(TetherTarget hook, Sprite chain, PictureSheet signs)
        {
            Transform at = hook.transform;
            at.GetComponent<SpriteRenderer>().color = Color.clear;
            // The hook is scaled down for its plain round shape, and the drawing is not.
            float unscale = 1f / at.localScale.y;
            Transform drawn = Add("Hook", at, signs["hook"], HookOrder, Vector2.zero).transform;
            drawn.localScale = Vector3.one * unscale;
            // It is also turned, to stand on a corner while it was a plain square.
            drawn.rotation = Quaternion.identity;
            SpriteRenderer ring = Add("Ring", at, signs["hook-ring"], HookOrder + 1, Vector2.zero);
            ring.transform.localScale = Vector3.one * unscale;
            ring.enabled = false;
            rings.Add((hook, ring));

            if (at.Find("glow") is { } round)
            {
                var glow = round.GetComponent<SpriteRenderer>();
                glow.sprite = PictureSheet.For("dangers")["glow"];
                glow.color = HookGlow;
                round.localScale = Vector3.one * (HookGlowRadius * unscale);
            }

            // It hangs from the rail. A whole number of pieces, pulled a little shorter or longer to fit.
            float bottom = at.localPosition.y + HookTop, length = BossArena.RailHeight - bottom, each = chain.bounds.size.y;
            int pieces = Mathf.Max(1, Mathf.RoundToInt(length / each));
            for (int i = 0; i < pieces; i++)
                Add("Chain", transform, chain, ChainOrder, new Vector2(at.localPosition.x, bottom + length * (i + 1) / pieces))
                    .transform.localScale = new Vector3(1f, length / pieces / each, 1f);
        }

        private void LateUpdate()
        {
            if (view == null)
                view = Camera.main;
            if (view != null)
            {
                Vector2 moved = (Vector2)view.transform.position - middle;
                foreach ((Transform layer, float follows) in layers)
                    layer.position = middle + moved * follows;
            }

            foreach ((TetherTarget hook, SpriteRenderer ring) in rings)
            {
                ring.enabled = hook != null && hook.IsHighlighted;
                if (ring.enabled)
                    ring.transform.localRotation = Quaternion.Euler(0f, 0f, -RingTurns * Time.time);
            }
        }

        private void OnDestroy()
        {
            foreach (Sprite sprite in made)
                Destroy(sprite);
        }
    }
}
