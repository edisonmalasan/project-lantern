using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Lantern.Tests
{
    /// <summary>Where the Tether meets a restart of the fight.</summary>
    public sealed class FriendTetherSeamTests : FriendTetherRig
    {
        [UnityTest]
        public IEnumerator NothingTakesHoldWhileTheScreensFade([Values(false, true)] bool hostHolds)
        {
            yield return Play(hostHolds);
            FightDirector fight = FightDirector.For(rig.Host);
            fight.RequestRestart();
            yield return Until(() => Fading(holder) && Fading(friend), "both screens to start going black", 30);

            yield return Tap();
            AimAtFriend();
            holderThread.Press();
            yield return Steps(3);
            Assert.IsNull(holderTether.Aimed, "offered during the fade");
            Assert.IsFalse(holderTether.IsAttached, "attached during the fade");
            Assert.IsTrue(fight.IsRestarting, "all of that happened before the restart");
            holderThread.LetGo();

            yield return Until(() => !fight.IsRestarting && !Fading(holder) && !Fading(friend), "the restart", 100);
            yield return Steps(20);
            Assert.AreEqual(0, friendTether.PullsStarted, "pulled by a tap during the fade");
            Assert.IsTrue(NothingShown(), "a thread is drawn");
        }

        [UnityTest]
        public IEnumerator APullIsRefusedByAFriendWhoseScreenIsFading([Values(false, true)] bool hostHolds)
        {
            yield return Play(hostHolds);
            var view = friend.GetComponent<GhostView>();
            view.FadeTo(1f, 30f);
            yield return Tap();
            yield return Steps(30);
            Assert.AreEqual(0, friendTether.PullsStarted, "pulled while fading");

            view.FadeTo(0f, 0f);
            yield return Steps(70);
            yield return Tap();
            yield return Until(() => friendTether.PullsStarted == 1, "a pull once the screen is clear", 30);
        }

        [UnityTest]
        public IEnumerator ARestartEndsEveryThreadOnTheHostAtOnce([Values(false, true)] bool hostHolds)
        {
            FallSettings real = FallSettings.Current;
            FallSettings quick = Object.Instantiate(real);
            // No fade, so that the Host restarts before either PC could let go by itself.
            quick.fadeOutSeconds = quick.blackSeconds = 0f;
            try
            {
                yield return Play(hostHolds);
                yield return Hold();
                Hook(friend.Position.x, 3f);
                friendThread.Aim = Vector2.up;
                friendThread.Press();
                yield return Until(() => holderOnHost.Shared.Attached && friendOnHost.Shared.Attached,
                    "the Host to learn of both threads", 30);

                bool stillAttached = true;
                FightDirector fight = FightDirector.For(rig.Host);
                fight.Restarted += () => stillAttached = holderOnHost.Shared.Attached || friendOnHost.Shared.Attached;
                FallSettings.Current = quick;
                fight.RequestRestart();

                yield return Until(() => !stillAttached, "the restart to end both threads on the Host", 10);
                yield return Until(() => !holderTether.IsAttached && !friendTether.IsAttached && NothingShown(),
                    "both threads to be gone from both screens", 50);
            }
            finally
            {
                FallSettings.Current = real;
                Object.Destroy(quick);
            }
        }

        private static bool Fading(Component player) => player.GetComponent<GhostView>().IsFadingOut;
    }
}
