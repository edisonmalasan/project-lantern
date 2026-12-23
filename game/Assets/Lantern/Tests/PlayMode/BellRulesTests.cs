using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    public sealed class BellRulesTests : BellTestBase
    {
        [UnityTest]
        public IEnumerator InAFightTheHostTakesTurnsAndLeavesFallenPlayersAlone()
        {
            HurryUp();
            yield return EnterArena();
            var seen = new List<BellPattern>();
            bell.AttackEnded += seen.Add;
            yield return StartFight();

            yield return HostGuestRig.WaitUntil(() => seen.Count >= 8, "eight attacks", 20f);

            for (int i = 1; i < seen.Count; i++)
                Assert.AreNotEqual(seen[i - 1].Order.TargetId, seen[i].Order.TargetId, "Targets alternate.");
            for (int i = 2; i < seen.Count; i++)
                Assert.IsFalse(seen.Skip(i - 2).Take(3).Select(attack => attack.Order.Move).Distinct().Count() == 1);

            guestOnHost.Hurt(9);
            yield return null;
            int before = seen.Count;
            yield return HostGuestRig.WaitUntil(() => seen.Count >= before + 4, "four more attacks", 20f);

            foreach (BellPattern attack in seen.Skip(before + 1))
                Assert.AreEqual(hostOnGuest.ObjectId, attack.Order.TargetId, "Only the Host is standing.");
        }

        [UnityTest]
        public IEnumerator TheRoomHasSolidWallsLedgesAndPlacesForHooks()
        {
            yield return EnterArena();

            var numbers = new HashSet<int>();
            foreach (string hook in new[] { "HookLeft", "HookCentre", "HookRight" })
            {
                Transform place = arena.transform.Find(hook);
                Assert.IsNotNull(place, hook);
                Assert.IsTrue(place.TryGetComponent(out TetherTarget target), $"{hook} can be tethered to.");
                Assert.IsTrue(numbers.Add(target.Number), $"{hook} has a number of its own.");
                Assert.IsNotNull(place.Find("glow"), $"{hook} glows.");
                Assert.IsTrue(arena.Bounds.Contains(place.position), $"{hook} is inside the room.");
            }
            foreach (string solid in new[] { "Floor", "LeftWall", "RightWall", "LeftLedge", "RightLedge" })
                Assert.AreEqual(LayerMask.NameToLayer("Ground"), arena.transform.Find(solid).gameObject.layer, solid);
            Assert.AreSame(bell, arena.SpawnBell(rig.Host), "Only ever one boss.");

            guestInput.Move = 1f;
            yield return new WaitForSeconds(1.6f);
            Assert.AreEqual(settings.arenaHalfWidth - 0.4f, InRoom(guest).x, 0.1f, "The wall stops them.");

            // Up onto the right ledge.
            guestInput.Move = 0f;
            Place(guest, new Vector2(4.8f, 0f));
            yield return new WaitForSeconds(0.2f);
            guestInput.Move = 1f;
            guestInput.PressJump();
            yield return new WaitForSeconds(0.35f);
            guestInput.JumpHeld = false;
            guestInput.Move = 0f;
            yield return new WaitForSeconds(0.6f);
            Assert.AreEqual(2.8f + 0.4f, InRoom(guest).y, 0.1f, "Standing on the ledge.");
        }
    }
}
