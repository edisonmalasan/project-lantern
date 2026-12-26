using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>Supporting a friend through the Tether: passing them Light, and holding and pulling their Ghost.</summary>
    public sealed class FriendTetherSupportTests : FriendTetherRig
    {
        public enum Interruption
        {
            LettingGoOfHeal,
            LettingGoOfTheThread,
            HolderKnockedBack,
            HolderJumps,
            HolderDashes,
            HolderPauses,
            HolderFalls,
            FriendJumps,
            FriendDashes,
            FriendFalls,
            HostEndsIt
        }

        public enum GhostDrop
        {
            LettingGo,
            HolderDashes,
            HolderKnockedBack,
            HolderMovedInstantly,
            HolderPauses,
            SomethingElseTakesOver,
            GhostJumps,
            GhostDashes,
            GhostRevived
        }

        private int attack;

        private LanternVitals Giver => holderOnHost.GetComponent<LanternVitals>();
        private LanternVitals Taker => friendOnHost.GetComponent<LanternVitals>();

        [UnityTest]
        public IEnumerator HoldingHealPassesThreeLightAndNoneIsLostOrMade([Values(false, true)] bool hostHolds)
        {
            yield return Play(hostHolds);
            yield return Give(5, 1);
            // Hurt and with Light to spare, so that a heal would start if the press reached combat.
            Assert.IsTrue(Giver.Hurt(1));
            var own = holder.GetComponent<LanternVitals>();
            yield return Until(() => own.Health == 4, "the holder to know they are hurt", 30);
            yield return Hold();
            yield return Until(() => friendTether.IsHeld, "the friend to see the thread", 30);
            Assert.IsTrue(holderOnHost.HostHolds(friendOnHost));
            Assert.IsFalse(holderOnHost.HostHolds(null), "holding nobody in particular");

            holderInput.HealHeld = true;
            float pressed = Time.time;
            yield return Until(() => Gold(holderTether) && Gold(holderOnFriend),
                "the thread to turn gold on both screens", 25);
            Assert.IsTrue(LightIs(5, 1), "moved at once");

            // The giver does not have to stand still.
            float from = holder.Position.x;
            holderInput.Move = 1f;
            yield return Steps(10);
            holderInput.Move = 0f;
            Assert.Greater(holder.Position.x, from + 0.5f, "the holder could not move");

            yield return Until(() => Giver.Light == 2, "the Light to move", 100);
            Assert.That(Time.time - pressed, Is.InRange(0.75f, 1.5f), "seconds of holding before it moved");
            yield return Until(() => LightIs(2, 4) && !Gold(holderTether) && !Gold(holderOnFriend),
                "both screens to show the move", 30);

            (TeamDeed deed, int count, _, _) = FightDirector.For(holderOnHost.NetworkManager).Tally.Best();
            Assert.AreEqual((TeamDeed.LightPassed, 3), (deed, count), "counted for the line after a loss");

            // One press, one pass.
            yield return Steps(75);
            Assert.IsTrue(LightIs(2, 4), "a second pass from one press");
            Assert.IsFalse(own.ShouldStandStill);
            Assert.AreEqual(4, Giver.Health, "the holder healed");
            Assert.IsTrue(holderTether.IsAttached, "the thread stays");
        }

        [UnityTest]
        public IEnumerator OnlyWhatIsThereAndFitsIsMoved([Values(false, true)] bool hostHolds)
        {
            yield return Play(hostHolds);
            yield return Hold();
            foreach ((int has, int friendHas, int moves) in new[] { (2, 0, 2), (9, 8, 1), (9, 9, 0), (0, 4, 0) })
            {
                yield return Give(has, friendHas);
                holderInput.HealHeld = true;
                yield return Steps(20);
                Assert.AreEqual(moves > 0, Gold(holderTether), $"a gold thread from {has} to {friendHas}");
                yield return Steps(55);
                holderInput.HealHeld = false;
                yield return Steps(20);
                Assert.IsTrue(holderTether.IsAttached, "the thread broke");
                Assert.IsTrue(LightIs(has - moves, friendHas + moves),
                    $"from {has} to {friendHas}: now {Giver.Light} and {Taker.Light}");
            }
        }

        [UnityTest]
        public IEnumerator TheThreadIsNoLongerGoldOnceNothingCanPass(
            [Values(false, true)] bool hostHolds, [Values(false, true)] bool friendIsFull)
        {
            yield return Play(hostHolds);
            // Long, so that the thread cannot lose its gold only because the pass is over.
            Change(numbers => numbers.lightPassSeconds = 10f);
            yield return Give(5, 1);
            yield return Hold();
            holderInput.HealHeld = true;
            yield return Until(() => Gold(holderTether), "the thread to turn gold", 25);

            if (friendIsFull)
                Taker.AddLight(8);
            else
                Giver.AddLight(-5);
            yield return Until(() => !Gold(holderTether) && !Gold(holderOnFriend), "the gold to go", 40);
            Assert.IsTrue(holderTether.IsAttached, "the thread stays");
        }

        [UnityTest]
        [Timeout(300000)]
        public IEnumerator AnInterruptedPassMovesNothing([Values(false, true)] bool hostHolds)
        {
            yield return Play(hostHolds);
            foreach (Interruption how in Enum.GetValues(typeof(Interruption)))
            {
                yield return StandApart();
                yield return Give(5, 0);
                yield return Hold();
                yield return Until(() => friendTether.IsHeld, $"the friend to see the thread, before {how}", 30);
                holderInput.HealHeld = true;
                yield return Steps(20);
                Assert.IsTrue(Gold(holderTether), $"no Light on its way, before {how}");

                Interrupt(how);
                yield return Steps(60);
                Assert.AreEqual(5, Giver.Light, $"the holder's Light, after {how}");
                Assert.AreEqual(0, Taker.Light, $"the friend's Light, after {how}");
                Assert.IsFalse(Gold(holderTether) || Gold(holderOnFriend), $"still gold, after {how}");
            }
        }

        [UnityTest]
        public IEnumerator HealStillHeldAsTheThreadDropsDoesNotHeal([Values(false, true)] bool hostHolds)
        {
            yield return Play(hostHolds);
            yield return Give(9, 0);
            Assert.IsTrue(Giver.Hurt(2));
            var own = holder.GetComponent<LanternVitals>();
            yield return Until(() => own.Health == 3, "the holder to know they are hurt", 30);
            yield return Hold();
            holderInput.HealHeld = true;
            yield return Steps(10);
            holderThread.LetGo();
            for (int i = 0; i < 75; i++)
            {
                yield return Steps(1);
                Assert.IsFalse(own.ShouldStandStill, $"healing at step {i} after letting go of the thread");
            }
            Assert.AreEqual(3, Giver.Health);
            Assert.AreEqual(9, Giver.Light);

            // Without a thread, the next press heals as ever.
            holderInput.HealHeld = false;
            yield return Steps(5);
            holderInput.HealHeld = true;
            yield return Until(() => Giver.Health == 4 && Giver.Light == 6, "an ordinary heal", 100);
        }

        [UnityTest]
        public IEnumerator TheThreadLeavesTheHoldersHandAndEndsAtTheFriendsChestOrAGhostsEmber()
        {
            yield return Play(hostHolds: false);
            yield return Hold();
            yield return Until(() => holderOnFriend.Line.enabled && holderOnFriend.Shown != null,
                "the friend's screen to show the thread", 30);
            // The arm has finished its throw.
            yield return Steps(40);
            yield return null;

            foreach ((LanternTether from, LanternTether to) in
                new[] { (holderTether, friendOnHolder), (holderOnFriend, friendTether) })
            {
                Assert.Less(Vector2.Distance(FreeHand(from), from.Line.GetPosition(0)), 0.05f, "It begins in the free hand.");
                // The chest is this far up the spine, from the hip to the collar.
                Vector2 chest = Vector2.Lerp(Drawn(to, "torso").position, Drawn(to, "mask").position, 0.62f);
                Assert.Less(Vector2.Distance(chest, from.Line.GetPosition(1)), 0.05f, "It ends at the friend's chest.");
            }

            holderThread.LetGo();
            yield return Steps(5);
            yield return Fell();
            yield return Hold();
            yield return Until(() => holderOnFriend.Line.enabled && holderOnFriend.Shown != null,
                "the Ghost's screen to show the thread", 30);
            yield return Steps(40);
            yield return null;

            foreach ((LanternTether from, LanternTether to) in
                new[] { (holderTether, friendOnHolder), (holderOnFriend, friendTether) })
                Assert.Less(Vector2.Distance(Drawn(to, "ember").position, from.Line.GetPosition(1)), 0.05f,
                    "It ends at the Ghost's ember.");
        }

        private static Transform Drawn(LanternTether player, string picture) =>
            player.GetComponentsInChildren<SpriteRenderer>()
                .Single(part => part.enabled && part.name == "Part" && part.sprite.name == picture).transform;

        /// <summary>Of the two hands, the one drawn behind the body.</summary>
        private static Vector2 FreeHand(LanternTether player) => player.GetComponentsInChildren<SpriteRenderer>()
            .Where(part => part.enabled && part.name == "Part" && part.sprite.name.StartsWith("hand-"))
            .OrderBy(part => part.sortingOrder).First().transform.position;

        [UnityTest]
        public IEnumerator AHeldGhostGivesNoSwingAndTheHolderRunsAndJumpsAsUsual([Values(false, true)] bool hostHolds)
        {
            yield return Play(hostHolds);
            yield return Fell();
            yield return Hold();
            Assert.IsFalse(holder.IsControlled, "a thread to a Ghost drives the holder");
            yield return Until(() => holderOnFriend.Line.enabled && holderOnFriend.Shown != null,
                "the Ghost's screen to show the thread", 30);

            holderInput.Move = -1f;
            yield return Steps(15);
            holderInput.Move = 0f;
            Assert.Less(holder.Position.x, -1.5f, "the holder ran");
            Assert.IsTrue(holderTether.IsAttached && holderTether.Line.enabled, "the holder's thread");
            Assert.IsTrue(holderOnFriend.Line.enabled, "the Ghost's view of it");
            yield return Steps(15);

            // An ordinary jump, which also drops the thread.
            holderInput.PressJump();
            float highest = 0f;
            for (int i = 0; i < 30; i++)
            {
                yield return Steps(1);
                highest = Mathf.Max(highest, holder.Position.y - RestingY);
            }
            Assert.Greater(highest, 2.5f, "not an ordinary jump");
            Assert.IsFalse(holderTether.IsAttached);
            yield return Until(NothingShown, "both screens to show nothing", 30);
        }

        [UnityTest]
        [Timeout(300000)]
        public IEnumerator AThreadToAGhostIsDropped([Values(false, true)] bool hostHolds)
        {
            yield return Play(hostHolds);
            foreach (GhostDrop how in Enum.GetValues(typeof(GhostDrop)))
            {
                yield return StandApart();
                yield return Fell();
                yield return Hold();
                yield return Until(() => friendTether.IsHeld && holderOnHost.Shared.Attached,
                    $"the Host and Ghost to learn of it, before {how}", 30);
                yield return Steps(10);

                DropBy(how);
                yield return Steps(1);
                if (how == GhostDrop.HolderDashes)
                    Assert.IsTrue(holder.IsDashing, "the dash was used up");
                yield return Until(() => !holderTether.IsAttached && NothingShown(), $"the thread to go: {how}", 40);
                Assert.IsFalse(holderOnHost.Shared.Attached, $"the Host still has it: {how}");
            }
        }

        [UnityTest]
        public IEnumerator ARevivedGhostIsBackSoonerWhileTethered(
            [Values(false, true)] bool hostHolds, [Values(false, true)] bool tethered)
        {
            yield return Play(hostHolds);
            yield return Fell();
            var ghost = friendOnHost.GetComponent<LanternGhost>();
            if (tethered)
            {
                yield return Hold();
                yield return Steps(50);
                Assert.AreEqual(0f, ghost.ReviveProgress, "revived from a distance");
                holderThread.LetGo();
                yield return Steps(50);
            }

            Put(holder, friend.Position + Vector2.left * 1.1f);
            if (tethered)
                yield return Hold();
            yield return HostGuestRig.WaitUntil(() => ghost.ReviveProgress > 0f, "the revive to start");
            float started = Time.unscaledTime;
            yield return HostGuestRig.WaitUntil(() => !ghost.IsGhost, "the revive");

            float took = Time.unscaledTime - started;
            Debug.Log($"Revive, tethered {tethered}, host holds {hostHolds}: {took:F2} s.");
            Assert.That(took, tethered ? Is.InRange(1.3f, 1.8f) : Is.InRange(2.3f, 2.8f));
            yield return Until(() => !holderTether.IsAttached && NothingShown(), "no thread after a revive", 40);
        }

        [UnityTest]
        public IEnumerator ATapPullsAGhostToTheHolderWhereItStays(
            [Values(false, true)] bool hostHolds, [Values(false, true)] bool above)
        {
            yield return Play(hostHolds);
            yield return Fell();
            var away = above ? new Vector2(2f, 4f) : new Vector2(5f, RestingY);
            Put(friend, away);
            yield return Until(() => Near(friendOnHolder, away), "the holder to see the Ghost there", 50);
            yield return Steps(10);
            Vector2 stood = holder.Position;

            yield return Tap();
            yield return Until(() => friendTether.PullsStarted == 1, "the pull", 30);
            yield return Until(() => !friendTether.IsPulled, "the end of the pull", 40);
            float reach = FallSettings.Current.reviveDistance;
            Assert.LessOrEqual(Vector2.Distance(friend.Position, holder.Position), reach, "too far to revive");

            Vector2 left = friend.Position;
            yield return Steps(40);
            Assert.Less(Vector2.Distance(friend.Position, left), 0.1f, "the Ghost drifted on");
            Assert.Less(Vector2.Distance(holder.Position, stood), 0.1f, "the holder moved");
            Assert.Less(Vector2.Distance(friendOnHolder.transform.position, holder.Position), reach,
                "the holder sees it elsewhere");
        }

        [UnityTest]
        public IEnumerator AGhostWhoJumpsOrDashesStopsAPull(
            [Values(false, true)] bool hostHolds, [Values(false, true)] bool dash)
        {
            yield return Play(hostHolds, friendX: 5f);
            yield return Fell();
            yield return Tap();
            yield return Until(() => friendTether.IsPulled, "the pull", 30);
            yield return Steps(2);
            Assert.IsTrue(friendTether.IsPulled, "still being pulled");

            if (dash)
                friendInput.PressDash();
            else
                friendInput.PressJump();
            yield return Steps(1);
            Assert.IsFalse(friendTether.IsPulled, "the pull goes on");
            Vector2 stopped = friend.Position;
            yield return Steps(10);
            Assert.Less(Vector2.Distance(friend.Position, stopped), 0.2f, "the Ghost drifted on");

            // Too soon, even from a PC that forgot to wait.
            friendOnHolder.ForgetWaitsHere();
            yield return Tap();
            yield return Steps(40);
            Assert.AreEqual(1, friendTether.PullsStarted, "pulled again too soon");

            yield return Steps(30);
            yield return Tap();
            yield return Until(() => friendTether.PullsStarted == 2, "a later pull", 30);
        }

        /// <summary>Takes all of the friend's health and waits until both screens have the Ghost.</summary>
        private IEnumerator Fell()
        {
            Assert.IsTrue(Taker.Hurt(1000), "the friend should fall");
            yield return Until(() => IsGhost(friendTether) && IsGhost(friendOnHolder), "both screens to have the Ghost", 40);
            yield return Steps(10);
        }

        private static bool IsGhost(Component player) =>
            player.GetComponent<LanternGhost>().IsGhost && player.GetComponent<LanternVitals>().IsFallen;

        /// <summary>Everything let go, both standing again where they began, and free to be tethered.</summary>
        private IEnumerator StandApart()
        {
            holderThread.LetGo();
            holderThread.Off = false;
            holderInput.HealHeld = holderInput.JumpHeld = friendInput.JumpHeld = false;
            Giver.Restore();
            Taker.Restore();
            yield return Steps(10);
            Put(holder, new Vector2(0f, RestingY));
            Put(friend, new Vector2(4f, RestingY));
            yield return Steps(70);
        }

        /// <summary>Sets both players' Light and waits until every screen knows.</summary>
        private IEnumerator Give(int holderLight, int friendLight)
        {
            Giver.AddLight(holderLight - Giver.Light);
            Taker.AddLight(friendLight - Taker.Light);
            yield return Until(() => LightIs(holderLight, friendLight), "both screens to know the Light", 40);
        }

        private bool LightIs(int holderLight, int friendLight) =>
            Array.TrueForAll(new[] { holderTether, holderOnFriend, holderOnHost },
                copy => copy.GetComponent<LanternVitals>().Light == holderLight) &&
            Array.TrueForAll(new[] { friendTether, friendOnHolder, friendOnHost },
                copy => copy.GetComponent<LanternVitals>().Light == friendLight);

        /// <summary>A drawn thread in the colour and width of passing Light.</summary>
        private bool Gold(LanternTether tether) =>
            tether.Line.enabled && tether.Line.startColor.b < 0.5f && tether.Line.widthMultiplier > settings.lineWidth;

        private void KnockHolderBack() => Assert.IsTrue(
            holder.GetComponent<LanternVitals>().Touched(null, ++attack, holder.Position + Vector2.right),
            "the holder was not knocked back");

        private void Interrupt(Interruption how)
        {
            switch (how)
            {
                case Interruption.LettingGoOfHeal:
                    holderInput.HealHeld = false;
                    break;
                case Interruption.LettingGoOfTheThread:
                    holderThread.LetGo();
                    break;
                case Interruption.HolderKnockedBack:
                    KnockHolderBack();
                    break;
                case Interruption.HolderJumps:
                    holderInput.PressJump();
                    break;
                case Interruption.HolderDashes:
                    holderInput.PressDash();
                    break;
                case Interruption.HolderPauses:
                    holderThread.Off = true;
                    break;
                case Interruption.HolderFalls:
                    Assert.IsTrue(Giver.Hurt(1000));
                    break;
                case Interruption.FriendJumps:
                    friendInput.PressJump();
                    break;
                case Interruption.FriendDashes:
                    friendInput.PressDash();
                    break;
                case Interruption.FriendFalls:
                    Assert.IsTrue(Taker.Hurt(1000));
                    break;
                case Interruption.HostEndsIt:
                    holderOnHost.EndTethers();
                    break;
            }
        }

        /// <summary>Stands in for anything else that takes over a player's movement, for one step.</summary>
        private sealed class Takeover : IMovementControl
        {
            public bool Step(ref Vector2 velocity, in MovementInput input, float deltaTime) => false;
        }

        private void DropBy(GhostDrop how)
        {
            switch (how)
            {
                case GhostDrop.LettingGo:
                    holderThread.LetGo();
                    break;
                case GhostDrop.HolderDashes:
                    holderInput.PressDash();
                    break;
                case GhostDrop.HolderKnockedBack:
                    KnockHolderBack();
                    break;
                case GhostDrop.HolderMovedInstantly:
                    holder.Teleport(holder.Position);
                    break;
                case GhostDrop.HolderPauses:
                    holderThread.Off = true;
                    break;
                case GhostDrop.SomethingElseTakesOver:
                    holder.TakeControl(new Takeover());
                    break;
                case GhostDrop.GhostJumps:
                    friendInput.PressJump();
                    break;
                case GhostDrop.GhostDashes:
                    friendInput.PressDash();
                    break;
                case GhostDrop.GhostRevived:
                    Taker.Revive(2, 0f);
                    break;
            }
        }
    }
}
