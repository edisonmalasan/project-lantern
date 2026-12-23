using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>The Host and the Guest of a test each bump only into what exists on their own side, as on two PCs.</summary>
    public sealed class TwoPhysicsSpacesTests : CombatTestBase
    {
        // To the right of both players, who stand at -4 and 4.
        private const float WallLeft = 7f;

        private GameObject wall;

        [TearDown]
        public void RemoveTheScenery()
        {
            Time.captureDeltaTime = 0f;
            Object.Destroy(wall);
        }

        [UnityTest]
        public IEnumerator AWallOnOneSideStopsOnlyThePlayersOfThatSide([Values] bool onTheHost)
        {
            yield return Connect();
            BuildWall(onTheHost, new Vector2(WallLeft + 0.5f, 0f), new Vector2(1f, 6f));
            yield return Steps(2);

            // Both players as the Host has them, then both as the Guest has them.
            foreach (LanternVitals spirit in new[] { host, guestOnHost })
                Assert.AreEqual(onTheHost, IsStopped(spirit), $"{(spirit == host ? "The Host" : "The Guest")} on the Host's side.");
            foreach (LanternVitals spirit in new[] { hostOnGuest, guest })
                Assert.AreEqual(!onTheHost, IsStopped(spirit), $"{(spirit == guest ? "The Guest" : "The Host")} on the Guest's side.");

            // And when they really run against it.
            hostInput.Move = guestInput.Move = 1f;
            yield return HostGuestRig.WaitUntil(
                () => (onTheHost ? guest : host).transform.position.x > WallLeft + 5f, "the other one to run through");
            yield return new WaitForSeconds(0.5f);

            Assert.Less((onTheHost ? host : guest).transform.position.x, WallLeft, "Stopped by the wall.");
        }

        [UnityTest]
        public IEnumerator AWallOnOneSideHidesAHookOnlyFromThePlayerOfThatSide([Values] bool onTheHost)
        {
            yield return Connect();
            // Beside each other, so that looking up neither aims at the friend.
            Place(host, new Vector2(-0.5f, 0f));
            Place(guest, new Vector2(0.5f, 0f));
            var hook = new GameObject("Hook").AddComponent<TetherTarget>();
            hook.transform.position = new Vector2(0f, 4f);
            hook.Number = 100;
            BuildWall(onTheHost, new Vector2(0f, 2f), new Vector2(2f, 0.5f));
            hook.transform.SetParent(wall.transform, true);
            foreach (LanternVitals spirit in new[] { host, guest })
                spirit.GetComponent<LanternTether>().InputSource = new ScriptedTether { Aim = Vector2.up };
            yield return Steps(5);

            Assert.AreEqual(onTheHost, host.GetComponent<LanternTether>().Aimed != hook, "Hidden from the Host.");
            Assert.AreEqual(!onTheHost, guest.GetComponent<LanternTether>().Aimed != hook, "Hidden from the Guest.");
        }

        [UnityTest]
        public IEnumerator OnBothSidesAPlayerGlidesBetweenPhysicsSteps()
        {
            yield return Connect();
            // Four pictures for each physics step.
            Time.captureDeltaTime = Time.fixedDeltaTime / 4f;
            hostInput.Move = guestInput.Move = 1f;
            yield return new WaitForSeconds(0.5f);

            foreach (LanternVitals spirit in new[] { host, guest })
            {
                float before = spirit.transform.position.x, start = before, most = 0f;
                for (int i = 0; i < 40; i++)
                {
                    yield return null;
                    most = Mathf.Max(most, spirit.transform.position.x - before);
                    before = spirit.transform.position.x;
                }
                // Ten steps were run. Without gliding, each of them would be one jump.
                string who = spirit == host ? "The Host" : "The Guest";
                Assert.Greater(before - start, 1f, $"{who} runs.");
                Assert.Less(most, (before - start) / 20f, $"{who} moves in every picture, not only at each step.");
            }
        }

        [UnityTest]
        public IEnumerator BuildingBetweenStepsHoldsNobodyBack()
        {
            yield return Connect();
            Time.captureDeltaTime = Time.fixedDeltaTime / 4f;
            hostInput.Move = guestInput.Move = 1f;
            yield return new WaitForSeconds(0.5f);

            float hostStart = host.transform.position.x, guestStart = guest.transform.position.x;
            int built = 0;
            for (int i = 0; i < 40; i++)
            {
                // Early between two steps, so that at least one more picture follows before the next step.
                float way = (Time.time - Time.fixedTime) / Time.fixedDeltaTime;
                if (way > 0.1f && way < 0.6f)
                {
                    // As every test does that builds something.
                    Physics2D.SyncTransforms();
                    built++;
                }
                yield return null;
            }
            Assert.GreaterOrEqual(built, 9, "Something was built between nearly all steps.");

            float hostRan = host.transform.position.x - hostStart, guestRan = guest.transform.position.x - guestStart;
            Assert.Greater(hostRan, 1f, "The Host runs.");
            Assert.AreEqual(hostRan, guestRan, 0.05f, "The Guest runs as far.");
        }

        [UnityTest]
        public IEnumerator APlayerPutBackOutOfAGapIsNeverSeenOnTheWay([Values] bool isTheHost)
        {
            const float overTheGap = 16f;
            yield return Connect();
            GameObject.Find("Floor").SetActive(false);
            wall = Object.Instantiate(Resources.Load<GameObject>("TestRoom"));
            rig.AlsoForGuest(wall);
            Physics2D.SyncTransforms();
            LanternVitals spirit = isTheHost ? host : guest;
            Time.captureDeltaTime = Time.fixedDeltaTime / 4f;
            Place(spirit, new Vector2(overTheGap, 2f));

            float ledge = overTheGap;
            int seen = 0;
            for (int i = 0; i < 1000 && seen < 12; i++)
            {
                yield return null;
                float x = spirit.transform.position.x;
                if (seen == 0 && Mathf.Abs(x - overTheGap) < 0.01f)
                    continue;
                if (seen++ == 0)
                    ledge = x;
                Assert.AreEqual(ledge, x, 0.01f, "Seen at once where they are put back.");
            }
            Assert.AreEqual(12, seen, "Put back out of the gap.");
        }

        private void BuildWall(bool onTheHost, Vector2 middle, Vector2 size)
        {
            wall = new GameObject("Wall") { layer = LayerMask.NameToLayer("Ground") };
            wall.transform.position = middle;
            wall.AddComponent<BoxCollider2D>().size = size;
            if (!onTheHost)
                rig.OnlyForGuest(wall);
            Physics2D.SyncTransforms();
        }

        private static bool IsStopped(LanternVitals spirit) =>
            Movement(spirit).Reachable(Vector2.right * 20f).x < WallLeft;
    }
}
