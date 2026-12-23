using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>What is drawn in a room matches what is solid there.</summary>
    public sealed class BellRoomShapeTests
    {
        [Test]
        public void EveryHookIsDrawnBehindTheBell()
        {
            GameObject room = Object.Instantiate(Resources.Load<GameObject>("BossArena"));
            // Only looked at, not made: FishNet reports an error for a networked thing made before any game was started.
            var boss = Resources.Load<GameObject>("BellBoss");
            try
            {
                int bell = boss.GetComponentsInChildren<SpriteRenderer>(true).Min(shape => shape.sortingOrder);
                TetherTarget[] hooks = room.GetComponentsInChildren<TetherTarget>();
                Assert.AreEqual(3, hooks.Length);
                foreach (SpriteRenderer shape in hooks.SelectMany(hook => hook.GetComponentsInChildren<SpriteRenderer>()))
                    // The chain is drawn a little further back than anything saved in the Bell.
                    Assert.Less(shape.sortingOrder, bell - 2, shape.transform.parent.name);
            }
            finally
            {
                Object.DestroyImmediate(room);
            }
        }

        [Test]
        public void EverySolidBoxOfTheBellsRoomIsCoveredByAPictureAndItsPlainShapeIsHidden()
        {
            GameObject room = Object.Instantiate(Resources.Load<GameObject>("BossArena"));
            try
            {
                Physics2D.SyncTransforms();
                SpriteRenderer[] pictures = room.GetComponentsInChildren<SpriteRenderer>();
                foreach (string name in new[] { "Floor", "LeftWall", "RightWall", "LeftLedge", "RightLedge" })
                {
                    Transform solid = room.transform.Find(name);
                    Assert.AreEqual(0f, solid.GetComponent<SpriteRenderer>().color.a, $"The plain shape of {name} is hidden.");
                    Bounds box = solid.GetComponent<BoxCollider2D>().bounds;
                    // The floor's picture lies under the walls.
                    SpriteRenderer[] over = pictures.Where(part => part.name == name + " picture" || part.name == "Floor picture").ToArray();
                    Assert.IsTrue(over.All(part => part.sortingOrder < 5), $"{name} is behind the players.");
                    foreach (float x in new[] { box.min.x + 0.02f, box.center.x, box.max.x - 0.02f })
                        for (float y = box.min.y + 0.02f; y < box.max.y; y += 0.1f)
                            Assert.IsTrue(over.Any(part => Contains(part.bounds, x, y)), $"{name} is not drawn at {x}, {y}.");
                }
            }
            finally
            {
                Object.DestroyImmediate(room);
            }
        }

        [UnityTest]
        public IEnumerator TheCityBehindFillsTheViewAtBothEndsOfTheRoomAndFollowsTheCamera()
        {
            GameObject room = Object.Instantiate(Resources.Load<GameObject>("BossArena"));
            var view = new GameObject("View") { tag = "MainCamera" }.AddComponent<Camera>();
            try
            {
                Assert.AreSame(view, Camera.main, "Nothing else may be the main camera during this test.");
                Rect area = room.GetComponent<RoomBounds>().Area;
                view.orthographic = true;
                view.orthographicSize = area.height / 2f;
                view.aspect = 16f / 9f;
                float half = view.orthographicSize * view.aspect;
                SpriteRenderer[] layers = room.GetComponentsInChildren<SpriteRenderer>().Where(part => part.name.StartsWith("Layer ")).ToArray();
                Assert.AreEqual(5, layers.Length);

                var places = new float[2, 5];
                for (int end = 0; end < 2; end++)
                {
                    float x = end == 0 ? area.xMin + half : area.xMax - half;
                    view.transform.position = new Vector3(x, area.center.y, -10f);
                    yield return null;
                    yield return null;
                    for (int i = 0; i < layers.Length; i++)
                    {
                        places[end, i] = layers[i].transform.position.x;
                        foreach (float edge in new[] { x - half + 0.01f, x + half - 0.01f })
                            foreach (float y in new[] { area.yMin + 0.01f, area.yMax - 0.01f })
                                Assert.IsTrue(Contains(layers[i].bounds, edge, y), $"{layers[i].name} ends inside the view at {edge}, {y}.");
                    }
                }
                for (int i = 1; i < layers.Length; i++)
                    Assert.Less(places[1, i] - places[0, i], places[1, i - 1] - places[0, i - 1], "The further layer stays more with the camera.");
            }
            finally
            {
                Object.DestroyImmediate(room);
                Object.DestroyImmediate(view.gameObject);
            }
        }

        private static bool Contains(Bounds bounds, float x, float y) =>
            x >= bounds.min.x && x <= bounds.max.x && y >= bounds.min.y && y <= bounds.max.y;

        [Test]
        public void EverySolidBoxIsDrawnAsASquareOfTheSameSize([Values("BossArena", "TestRoom")] string name)
        {
            GameObject room = Object.Instantiate(Resources.Load<GameObject>(name));
            try
            {
                Physics2D.SyncTransforms();
                BoxCollider2D[] solids = room.GetComponentsInChildren<BoxCollider2D>()
                    .Where(box => !box.isTrigger && box.gameObject.layer == LayerMask.NameToLayer("Ground")).ToArray();
                Assert.IsNotEmpty(solids);

                foreach (BoxCollider2D box in solids)
                {
                    Assert.IsTrue(box.TryGetComponent(out SpriteRenderer shape), $"{box.name} is not drawn.");
                    // A round sprite has the same bounds as a square one, so the sprite is checked by name.
                    Assert.AreEqual("Square", shape.sprite.texture.name, $"{box.name} is not drawn as a square.");
                    Assert.Less(Vector2.Distance(box.bounds.min, shape.bounds.min), 0.05f, box.name);
                    Assert.Less(Vector2.Distance(box.bounds.max, shape.bounds.max), 0.05f, box.name);
                }
            }
            finally
            {
                Object.DestroyImmediate(room);
            }
        }
    }
}
