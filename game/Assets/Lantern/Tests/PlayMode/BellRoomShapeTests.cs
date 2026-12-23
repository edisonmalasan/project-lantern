using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Lantern.Tests
{
    /// <summary>What is drawn in a room matches what is solid there.</summary>
    public sealed class BellRoomShapeTests
    {
        [Test]
        public void EveryHookIsDrawnBehindTheBell()
        {
            GameObject room = Object.Instantiate(Resources.Load<GameObject>("BossArena"));
            GameObject boss = Object.Instantiate(Resources.Load<GameObject>("BellBoss"));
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
                Object.DestroyImmediate(boss);
            }
        }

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
