using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>The short-lived pictures: sparks, dust and the drawn thread.</summary>
    public sealed class SparksTests
    {
        [UnityTest]
        public IEnumerator SparksShowWhereTheBladeLandsGoOutAndAreUsedAgain()
        {
            var thing = new GameObject("Thing");
            try
            {
                var where = new Vector2(3f, 2f);
                Sparks sparks = Sparks.Of(thing);
                sparks.Hit(where, Vector2.right);
                Assert.Greater(sparks.Shown, 3);
                SpriteRenderer[] pieces = Pieces();
                Assert.IsTrue(pieces.All(piece => piece.sprite != null && Vector2.Distance(piece.transform.position, where) < 1f));

                yield return new WaitForSeconds(0.6f);
                Assert.AreEqual(0, sparks.Shown);
                Assert.IsFalse(sparks.enabled, "It costs nothing while nothing is shown.");
                Assert.IsTrue(Pieces().All(piece => !piece.enabled));

                sparks.Hit(where, Vector2.right);
                Assert.AreEqual(pieces.Length, Pieces().Length, "The same pieces are used again.");
                Assert.AreSame(sparks, Sparks.Of(thing));
            }
            finally
            {
                Object.Destroy(thing);
            }
            yield return null;
            yield return null;
            Assert.IsEmpty(Pieces(), "They go with the thing they belong to.");
        }

        [UnityTest]
        public IEnumerator ADashLeavesItsLinesBehindItAndNotInFront([Values(1f, -1f)] float way)
        {
            var thing = new GameObject("Thing");
            try
            {
                Sparks sparks = Sparks.Of(thing);
                sparks.Rush(new Vector2(3f, 2f), way);
                Assert.Greater(sparks.Shown, 1);
                Assert.IsTrue(Pieces().All(piece => (piece.transform.position.x - 3f) * way < 0f));
                yield return new WaitForSeconds(0.5f);
                Assert.AreEqual(0, sparks.Shown);
            }
            finally
            {
                Object.Destroy(thing);
            }
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator TheDrawnThreadReachesFromOneEndToTheOtherAndGoesWithTheLine()
        {
            var thing = new GameObject("Line");
            var line = thing.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.widthMultiplier = 0.1f; // Unity's own is 1, far wider than any thread.
            line.enabled = false;
            var look = thing.AddComponent<ThreadLook>();
            try
            {
                yield return null;
                Assert.IsFalse(look.IsShown);

                Vector2 from = new(-2f, 1f), to = new(4f, 5f);
                line.SetPosition(0, from);
                line.SetPosition(1, to);
                line.enabled = true;
                yield return null;
                yield return null;
                Assert.IsTrue(look.IsShown);
                Assert.IsTrue(line.forceRenderingOff, "The plain line is not drawn under it.");
                Bounds body = Object.FindObjectsByType<SpriteRenderer>().Single(part => part.name == "Body" && part.transform.parent.name == "Thread").bounds;
                Assert.Less(Vector2.Distance(body.center, (from + to) / 2f), 0.05f);
                Assert.That(body.size.x, Is.EqualTo(6f).Within(0.4f));
                Assert.That(body.size.y, Is.EqualTo(4f).Within(0.4f));

                line.enabled = false;
                yield return null;
                yield return null;
                Assert.IsFalse(look.IsShown);
            }
            finally
            {
                Object.Destroy(thing);
            }
        }

        [UnityTest]
        public IEnumerator SparksAreMadeAnewWhenTheirPicturesAreGone()
        {
            var thing = new GameObject("Thing");
            try
            {
                Sparks sparks = Sparks.Of(thing);
                sparks.Hit(Vector2.zero, Vector2.right);
                // As when the scene they were made in goes and the thing they belong to stays.
                Object.DestroyImmediate(GameObject.Find("Sparks of Thing"));
                Assert.IsFalse(sparks.Shows("sliver"));
                yield return null;
                yield return null;
                Assert.AreEqual(0, sparks.Shown);
                Assert.IsFalse(sparks.enabled);

                sparks.Hit(Vector2.zero, Vector2.right);
                Assert.Greater(sparks.Shown, 3);
                Assert.IsTrue(sparks.Shows("sliver"));
                yield return new WaitForSeconds(0.6f);
                Assert.AreEqual(0, sparks.Shown);

                // Gone while all of them wait to be used again.
                Object.DestroyImmediate(GameObject.Find("Sparks of Thing"));
                sparks.Hit(Vector2.zero, Vector2.right);
                Assert.Greater(sparks.Shown, 3);
                Assert.IsTrue(Pieces().Any(piece => piece.enabled));
            }
            finally
            {
                Object.Destroy(thing);
            }
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator TheThreadIsDrawnAnewWhenItsPicturesAreGone()
        {
            var thing = new GameObject("Line");
            var line = thing.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.widthMultiplier = 0.1f;
            line.SetPosition(0, new Vector2(-2f, 1f));
            line.SetPosition(1, new Vector2(4f, 5f));
            var look = thing.AddComponent<ThreadLook>();
            try
            {
                // It has snapped tight by now.
                yield return new WaitForSeconds(0.4f);
                Assert.IsTrue(look.IsShown);
                Vector3 size = GameObject.Find("Thread").transform.Find("Body").localScale;

                Object.DestroyImmediate(GameObject.Find("Thread"));
                yield return null;
                yield return null;
                Assert.IsTrue(look.IsShown);
                Assert.Less(Vector3.Distance(size, GameObject.Find("Thread").transform.Find("Body").localScale), 0.001f,
                    "It does not snap a second time.");

                line.enabled = false;
                yield return null;
                yield return null;
                Object.DestroyImmediate(Object.FindObjectsByType<Transform>(FindObjectsInactive.Include)
                    .Single(part => part.name == "Thread").gameObject);
                yield return null;
                yield return null;
                Assert.IsFalse(look.IsShown);
                Assert.IsFalse(Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Any(part => part.name == "Thread"),
                    "Nothing is made while there is no thread.");

                line.enabled = true;
                yield return null;
                yield return null;
                Assert.IsTrue(look.IsShown);
            }
            finally
            {
                Object.Destroy(thing);
            }
            yield return null;
            yield return null;
        }

        private static SpriteRenderer[] Pieces() => Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include)
            .Where(piece => piece.name == "Spark" && piece.transform.root.name == "Sparks of Thing").ToArray();
    }
}
