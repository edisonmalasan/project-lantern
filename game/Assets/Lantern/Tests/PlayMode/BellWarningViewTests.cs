using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>The room is wider than the screen, so every warning must reach a player wherever they stand.</summary>
    public sealed class BellWarningViewTests : BellTestBase
    {
        // What BellLook draws to warn, apart from the bell itself.
        private static readonly string[] Warnings = { "Path", "Arrow", "Origin", "SnareMark" };

        private GameObject camera;

        [UnityTest]
        public IEnumerator EveryWarningIsInViewFromEitherEndOfTheRoom([Values(-13f, 13f)] float end)
        {
            settings.slamDamage = settings.sweepDamage = settings.tollDamage = 0;
            settings.restSeconds = 100f;
            yield return EnterArena();
            // The camera the game has, following the Guest.
            camera = new GameObject("View", typeof(Camera)) { tag = "MainCamera" };
            var view = camera.GetComponent<Camera>();
            view.orthographic = true;
            view.aspect = 16f / 9f;
            camera.AddComponent<FollowCamera>().Network = rig.Guest;
            yield return StartFight();

            foreach (BellMove move in new[] { BellMove.Slam, BellMove.Sweep, BellMove.Toll, BellMove.Snare })
                // Aimed at the friend at the other end, and at the Guest, for whom a Sweep starts out of sight.
                foreach (LanternVitals target in new[] { host, guestOnHost })
                {
                    Place(guest, new Vector2(end, 0f));
                    Place(host, new Vector2(-end, 0f));
                    yield return new WaitForSeconds(0.6f);
                    Assert.AreEqual(Mathf.Sign(end), Mathf.Sign(view.transform.position.x), "The camera is there.");
                    yield return Attack(move, target);

                    int looked = 0;
                    while (bellOnGuest.Pattern != null)
                    {
                        // What is seen now was drawn at the end of the frame before, for the time it was then.
                        float drawnAt = bellOnGuest.PatternTime - Time.deltaTime;
                        if (drawnAt >= bellOnGuest.Pattern.Warning - 0.05f)
                            break;
                        if (drawnAt > 0.05f)
                        {
                            looked++;
                            Assert.IsTrue(InView(view),
                                $"{move} at {(target == host ? "the friend" : "the Guest")}: nothing to see.");
                        }
                        yield return null;
                    }
                    Assert.Greater(looked, 0);

                    if (move == BellMove.Snare)
                    {
                        bell.ResetFight();
                        yield return StartFight();
                    }
                    else
                        yield return PlayOut();
                }
        }

        [TearDown]
        public void RemoveCamera() => Object.Destroy(camera);

        private bool InView(Camera view)
        {
            Vector3 centre = view.transform.position;
            var half = new Vector2(view.orthographicSize * view.aspect, view.orthographicSize);
            return bellOnGuest.GetComponentsInChildren<SpriteRenderer>(true).Any(shape =>
                shape.enabled && Warnings.Contains(shape.name)
                && shape.bounds.min.x < centre.x + half.x && shape.bounds.max.x > centre.x - half.x
                && shape.bounds.min.y < centre.y + half.y && shape.bounds.max.y > centre.y - half.y);
        }
    }
}
