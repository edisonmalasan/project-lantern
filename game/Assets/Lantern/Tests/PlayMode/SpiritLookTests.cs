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
        public IEnumerator EveryoneIsTheSameCharacterOnBothScreensAndAnArrowMarksYourOwn()
        {
            yield return Connect();

            foreach (LanternVitals hosts in new[] { host, hostOnGuest })
                Assert.AreEqual(SpiritIdentity.FaceOf(true), hosts.GetComponent<SpiritFigure>().Face);
            foreach (LanternVitals guests in new[] { guest, guestOnHost })
                Assert.AreEqual(SpiritIdentity.FaceOf(false), guests.GetComponent<SpiritFigure>().Face);
            foreach ((LanternVitals own, LanternVitals friend) in new[] { (guest, hostOnGuest), (host, guestOnHost) })
            {
                Assert.IsTrue(own.GetComponent<SpiritLook>().ShowsOwn, "An arrow over your own.");
                Assert.IsFalse(friend.GetComponent<SpiritLook>().ShowsOwn, "None over your friend.");
                Assert.AreNotEqual(own.GetComponent<SpriteRenderer>().color, friend.GetComponent<SpriteRenderer>().color);
            }

            // Large enough to find at a glance, and clear of the mask and fire under it.
            Bounds arrow = guest.GetComponentsInChildren<SpriteRenderer>().Single(part => part.name == "OwnMarker").bounds;
            Assert.Greater(arrow.size.x, 0.4f);
            Assert.Greater(arrow.min.y, guest.transform.position.y + 1f);

            // Still apart as a Ghost.
            Assert.IsTrue(guestOnHost.Hurt(99));
            yield return HostGuestRig.WaitUntil(
                () => guest.GetComponent<GhostView>().ShowsGhost && guestOnHost.GetComponent<GhostView>().ShowsGhost,
                "both screens to show the Ghost");
            yield return null;
            yield return null;
            Texture reed = SpiritPictures.For(SpiritIdentity.FaceOf(false))["ghost-mask"].texture;
            Assert.AreNotEqual(SpiritPictures.For(SpiritIdentity.FaceOf(true))["ghost-mask"].texture, reed);
            Assert.AreEqual(reed, GhostMask(guest), "Its own mask, and an ember of its own colour.");
            Assert.AreEqual(reed, GhostMask(guestOnHost), "The same on the friend's screen.");
            Assert.IsTrue(guest.GetComponent<SpiritLook>().ShowsOwn);
            Assert.IsFalse(guestOnHost.GetComponent<SpiritLook>().ShowsOwn);
        }

        private static Texture GhostMask(LanternVitals spirit) => spirit.GetComponentsInChildren<SpriteRenderer>()
            .Single(part => part.enabled && part.sprite != null && part.sprite.name == "ghost-mask").sprite.texture;
    }
}
