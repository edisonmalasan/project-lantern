using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>Telling the two players apart on each screen.</summary>
    public sealed class SpiritLookTests : CombatTestBase
    {
        [UnityTest]
        public IEnumerator OnEachScreenYourOwnAndYourFriendsDifferInShapeAndColour()
        {
            yield return Connect();

            foreach ((LanternVitals own, LanternVitals friend) in new[] { (guest, hostOnGuest), (host, guestOnHost) })
            {
                var mine = own.GetComponent<SpiritLook>();
                var theirs = friend.GetComponent<SpiritLook>();
                Assert.IsTrue(mine.ShowsOwn && !mine.ShowsFriend, "A marker over your own.");
                Assert.IsTrue(theirs.ShowsFriend && !theirs.ShowsOwn, "A notch in your friend's.");
                Assert.AreNotEqual(own.GetComponent<SpriteRenderer>().color, friend.GetComponent<SpriteRenderer>().color);
            }

            // Still apart as a Ghost.
            Assert.IsTrue(guestOnHost.Hurt(99));
            yield return HostGuestRig.WaitUntil(
                () => guest.GetComponent<GhostView>().ShowsGhost && guestOnHost.GetComponent<GhostView>().ShowsGhost,
                "both screens to show the Ghost");
            yield return null;
            yield return null;
            Assert.AreNotEqual(GhostColour(guest), GhostColour(guestOnHost));
            Assert.IsTrue(guest.GetComponent<SpiritLook>().ShowsOwn);
            Assert.IsTrue(guestOnHost.GetComponent<SpiritLook>().ShowsFriend);
        }

        private static Color GhostColour(LanternVitals spirit) =>
            spirit.transform.Find("GhostShape").GetComponentsInChildren<SpriteRenderer>().First().color;
    }
}
