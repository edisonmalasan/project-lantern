using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>The tests of docs/tether-between-players.md, section 5, and of what a player is shown.</summary>
    public sealed class FriendTetherTests : FriendTetherRig
    {
        private const float LargestSpeedChange = 6.5f;
        private const float LargestStretch = 2.5f;
        // 0.4 s and 1 s: too soon to hold the friend again, and late enough.
        private const int TooSoon = 20;
        private const int LongEnough = 50;

        public enum Ledge
        {
            FriendLevel,
            FriendFallingBeside,
            FriendOnTheFloorBelow,
            FriendHanging
        }

        public enum Ending
        {
            LettingGo,
            FriendJumps,
            FriendDashes,
            HolderJumps,
            HolderDashes,
            HolderPauses,
            StretchedTooFar,
            HolderKnockedBack,
            HolderMovedInstantly,
            FriendMovedInstantly,
            FriendBecomesAGhost,
            Restart,
            Pull
        }

        [UnityTest]
        public IEnumerator SwingingFromAStandingFriendIsLikeSwingingFromAHook([Values(false, true)] bool hostHolds)
        {
            const float length = 4f;
            const int threeSeconds = 150;
            yield return Play(hostHolds, holderX: -30f, friendX: -20f);
            var anchor = new Vector2(0f, 8.4f);
            Vector2 start = anchor + new Vector2(Mathf.Sin(1f), -Mathf.Cos(1f)) * length;

            TetherTarget hook = Hook(anchor.x, anchor.y);
            var fromHook = new List<Vector2>();
            yield return SwingFrom(hook.Position, start, threeSeconds, fromHook);
            Object.Destroy(hook.gameObject);
            yield return Steps(60);

            // A perch narrow enough for the swing to pass under it.
            Block(anchor.x - 0.5f, anchor.y - 0.6f, anchor.x + 0.5f, anchor.y - 0.4f);
            Put(friend, anchor);
            yield return HostGuestRig.WaitUntil(() => Near(friendOnHolder, anchor), "the holder to see the friend");
            yield return Steps(20);
            Vector2 stood = friend.Position;
            var fromFriend = new List<Vector2>();
            yield return SwingFrom(friendOnHolder.transform.position, start, threeSeconds, fromFriend);

            float farthestApart = 0f, lowest = float.MaxValue;
            for (int i = 0; i < threeSeconds; i++)
            {
                farthestApart = Mathf.Max(farthestApart, Vector2.Distance(fromHook[i], fromFriend[i]));
                lowest = Mathf.Min(lowest, fromFriend[i].y);
            }
            Debug.Log($"Swing from a standing friend: at most {farthestApart:F4} from the hook's path.");
            Assert.LessOrEqual(farthestApart, 0.1f, "farthest from the path on a hook");
            Assert.Less(lowest, -0.9f * length, "it really swung");
            Assert.Less(Vector2.Distance(friend.Position, stood), 0.01f, "the friend did not move");
        }

        [UnityTest]
        public IEnumerator AHolderOnTheGroundCanWalkTowardsAStandingFriend([Values(false, true)] bool hostHolds)
        {
            yield return Play(hostHolds);
            yield return Hold();
            yield return Steps(20);
            holderInput.Move = 1f;
            yield return Steps(15);
            Assert.Greater(holder.Position.x, 1f, "the holder could not walk towards the friend");
            Assert.IsTrue(holderTether.IsAttached, "the Tether broke");
        }

        [UnityTest]
        public IEnumerator AHolderIsTowedByAFriendWhoRunsFallsAndSwings([Values(false, true)] bool hostHolds)
        {
            yield return Play(hostHolds);
            var towed = new Towing();

            // Runs.
            yield return Hold();
            friendInput.Move = 1f;
            yield return Watch(75, towed);
            Assert.Greater(holder.Position.x, 4f, "the holder was towed along the floor");
            friendInput.Move = 0f;
            holderThread.LetGo();

            // Falls: walks off a high ledge and past the holder hanging from them.
            yield return Steps(70);
            Block(2.4f, 19.5f, 6f, 20f);
            Put(friend, new Vector2(2.6f, 20.4f));
            yield return Until(() => Near(friendOnHolder, new Vector2(2.6f, 20.4f)), "the holder to see the friend");
            Put(holder, new Vector2(0f, 17f));
            yield return Hold();
            yield return Watch(100, towed);
            friendInput.Move = -1f;
            yield return Watch(75, towed);
            friendInput.Move = 0f;
            holderThread.LetGo();

            // Swings on a hook, and drags the holder off the ledge they stand on.
            yield return Steps(70);
            Hook(30f, 14f);
            Block(23f, 6.5f, 25f, 7f);
            Put(holder, new Vector2(24f, 7.4f));
            Put(friend, new Vector2(25f, 12f));
            friendThread.Aim = new Vector2(5f, 2f).normalized;
            friendThread.Press();
            yield return Until(() => friendOnHolder.transform.position.x > 24f, "the holder to see the friend");
            yield return Hold();
            float fastest = 0f;
            for (int i = 0; i < 100; i++)
            {
                friendInput.Move = friend.Velocity.x >= 0f ? 1f : -1f;
                yield return Watch(1, towed);
                fastest = Mathf.Max(fastest, friend.Velocity.magnitude);
            }
            Assert.IsTrue(friendTether.IsAttached && fastest > 10f, "the friend really swung");

            Debug.Log($"Towed: largest speed change {towed.LargestChange:F2}, largest stretch {towed.Stretch:F2}, " +
                      $"over {towed.Samples} steps in the air.");
            Assert.Greater(towed.Samples, 60, "steps measured in the air");
            Assert.LessOrEqual(towed.LargestChange, LargestSpeedChange, "speed change in one step");
            Assert.LessOrEqual(towed.Stretch, LargestStretch, "stretch beyond the length");
        }

        [UnityTest]
        public IEnumerator ATapFromALedgePullsTheFriendOntoIt([Values(false, true)] bool hostHolds, [Values] Ledge ledge)
        {
            const float top = 2f;
            float floor = ledge == Ledge.FriendFallingBeside ? -30f : FloorTop;
            GameObject perch = null;
            var onLedge = new Vector2(0.4f, top + 0.4f);
            yield return Play(hostHolds, holderX: -30f, friendX: -20f, floorTop: floor);
            Block(0f, top - 0.5f, 12f, top);
            Put(holder, onLedge);

            if (ledge == Ledge.FriendLevel)
            {
                Block(-8f, top - 0.5f, -2f, top);
                Put(friend, new Vector2(-3.5f, top + 0.4f));
                yield return Steps(30);
            }
            else if (ledge == Ledge.FriendOnTheFloorBelow)
            {
                Put(friend, new Vector2(-3.2f, RestingY));
                yield return Steps(30);
            }
            else if (ledge == Ledge.FriendHanging)
            {
                Hook(-3f, 4.5f);
                Put(friend, new Vector2(-3f, 1.5f));
                friendThread.Aim = Vector2.up;
                friendThread.Press();
                yield return Steps(30);
                Assert.IsTrue(friendTether.IsAttached, "the friend hangs from the hook");
            }
            else
            {
                perch = Block(-2.5f, top - 0.5f, -1.5f, top);
                Put(friend, new Vector2(-2f, top + 0.4f));
                yield return Steps(30);
            }

            yield return Tap();
            // The ground goes from under the friend as the holder taps.
            if (perch != null)
                Object.Destroy(perch);
            // The button was let go one step ago. Game time, as a frame below runs steps that are not counted.
            float tappedAt = Time.fixedTime - Time.fixedDeltaTime;
            Assert.IsFalse(holderTether.IsAttached);
            yield return null;
            Assert.IsTrue(holderTether.Line.enabled, "the holder sees the thread fly out at once");

            if (perch != null)
            {
                yield return Until(() => friendTether.IsPulled, "the pull", 30);
                Debug.Log($"Falling beside: the pull began {top + 0.4f - friend.Position.y:F2} below the ledge.");
                Assert.Less(friend.Position.y, top - 0.5f, "the friend had fallen below the ledge");
            }
            yield return Until(() => friend.IsGrounded && Mathf.Abs(friend.Position.y - (top + 0.4f)) < 0.05f &&
                friend.Position.x > -0.4f, $"the friend to land on the ledge (at {friend.Position})", 60);
            float taken = Time.fixedTime - tappedAt;
            Debug.Log($"Pulled onto the ledge, {ledge}: {taken:F2} s after the tap.");
            Assert.LessOrEqual(taken, 1.2f, "from the tap to standing on the ledge");
            Assert.AreEqual(1, friendTether.PullsStarted, "one pull");
            Assert.Less(Vector2.Distance(holder.Position, onLedge), 0.1f, "the holder stayed");
        }

        [UnityTest]
        public IEnumerator APullCancelsAHealAndNoneStartsUntilItIsOver()
        {
            yield return Play(hostHolds: true, friendX: 5f);
            var healer = friend.GetComponent<LanternVitals>();
            var healerOnHost = friendOnHost.GetComponent<LanternVitals>();
            CombatSettings combat = CombatSettings.Current;
            healerOnHost.AddLight(combat.healCost);
            Assert.IsTrue(healerOnHost.Hurt(1));
            int hurt = combat.maxHealth - 1;
            yield return Until(() => healer.Health == hurt && healer.Light == combat.healCost, "something to heal");

            // Far enough into the heal that it would be done before the pull is.
            int healSteps = Mathf.RoundToInt(combat.healSeconds / Time.fixedDeltaTime);
            friendInput.HealHeld = true;
            yield return Steps(healSteps / 2);
            Assert.IsTrue(healer.ShouldStandStill, "healing");

            yield return Tap();
            yield return Until(() => friendTether.IsPulled, "the pull", 30);
            yield return Steps(1);
            Assert.IsFalse(healer.ShouldStandStill, "the pull cancels the heal");

            // Pressing Heal again in flight starts nothing either.
            friendInput.HealHeld = false;
            yield return Steps(2);
            friendInput.HealHeld = true;
            yield return Steps(2);
            Assert.IsTrue(friendTether.IsPulled, "still in flight");
            Assert.IsFalse(healer.ShouldStandStill, "no heal starts during a pull");

            yield return Until(() => !friendTether.IsPulled, "the pull to end", 40);
            yield return Steps(2);
            Assert.IsTrue(healer.ShouldStandStill, "Heal is still held, so a new one starts");
            Assert.AreEqual(hurt, healerOnHost.Health, "the Host gave health for the cancelled heal");
            Assert.AreEqual(combat.healCost, healerOnHost.Light, "the Host took Light for the cancelled heal");

            // The new one counts from zero.
            yield return Steps(healSteps - 10);
            Assert.AreEqual(hurt, healerOnHost.Health, "the new heal finished early");
            yield return Until(() => healerOnHost.Health == combat.maxHealth, "the new heal to finish", 30);
            Assert.AreEqual(0, healerOnHost.Light);
        }

        [UnityTest]
        public IEnumerator AHoldTheHostEndsIsNoTap([Values(false, true)] bool hostHolds)
        {
            yield return Play(hostHolds);
            // Long enough that the Host's ending arrives while letting go would still count as a tap.
            Change(tuned => tuned.tapTime = 1f);
            yield return Hold();
            yield return Until(() => holderOnHost.Shared.Attached, "the Host to hear of it", 20);

            friendOnHost.EndTethers();
            yield return Until(() => !holderTether.IsAttached, "the holder to be let go", TooSoon);
            holderThread.LetGo();
            yield return Steps(1);
            yield return null;

            Assert.IsFalse(holderTether.Line.enabled, "a thread flies out as for a tap");
            yield return Steps(30);
            Assert.AreEqual(0, friendTether.PullsStarted, "pulled");
        }

        [UnityTest]
        public IEnumerator AFriendWhoJumpsOrDashesStopsAPullAtOnceAndFreesTheHolder(
            [Values(false, true)] bool hostHolds, [Values(false, true)] bool dash)
        {
            yield return Play(hostHolds, friendX: 5f);

            // Held.
            yield return Hold();
            yield return Until(() => friendTether.IsHeld, "the friend to see that they are held");
            PressJumpOrDash(dash);
            int pressedAt = now;
            yield return Until(() => !holderTether.IsAttached, "the holder to be let go", TooSoon);
            Debug.Log($"Holder freed {(now - pressedAt) * Time.fixedDeltaTime:F2} s after the friend's " +
                      $"{(dash ? "dash" : "jump")} (host holds: {hostHolds}).");
            holderThread.LetGo();
            friendInput.JumpHeld = false;
            yield return Steps(80);

            // Pulled.
            Put(friend, new Vector2(5f, RestingY));
            yield return Steps(30);
            yield return Tap();
            yield return Until(() => friendTether.IsPulled, "the pull", 30);
            yield return Steps(2);
            Assert.IsTrue(friendTether.IsPulled, "still being pulled");
            PressJumpOrDash(dash);
            yield return Steps(1);
            Assert.IsFalse(friendTether.IsPulled, "the pull stops in the same step");
            if (dash)
                Assert.IsTrue(friend.IsDashing, "and the friend dashes");
            else
                // Upwards may be an ordinary late jump: the friend stood on the floor a moment ago.
                Assert.LessOrEqual(Mathf.Abs(friend.Velocity.x), settings.pullEndSpeed, "with little speed kept");
        }

        [UnityTest]
        public IEnumerator BothHoldingThenBothTappingInOneStepLeavesOneTetherAndOnePull()
        {
            yield return Play(hostHolds: false);

            AimBothAtEachOther();
            holderThread.Press();
            friendThread.Press();
            yield return Steps(25);
            Assert.IsTrue(holderTether.IsAttached ^ friendTether.IsAttached, "exactly one Tether joins the two");
            Assert.IsTrue(holderOnHost.Shared.Attached ^ friendOnHost.Shared.Attached, "also on the Host");
            holderThread.LetGo();
            friendThread.LetGo();
            yield return Steps(80);

            AimBothAtEachOther();
            holderThread.Press();
            friendThread.Press();
            yield return Steps(3);
            holderThread.LetGo();
            friendThread.LetGo();
            yield return Steps(75);
            Assert.AreEqual(1, holderTether.PullsStarted + friendTether.PullsStarted, "pulls");
            Assert.IsFalse(holderTether.IsAttached || friendTether.IsAttached);
            Assert.IsTrue(NothingShown(), "a thread is still drawn");
        }

        /// <summary>Also section 3: every way a Tether ends leaves nothing shown on either screen.</summary>
        [UnityTest]
        public IEnumerator AfterAnyEndingTheFriendIsFreeForHalfASecond([Values(false, true)] bool hostHolds)
        {
            yield return Play(hostHolds);
            int tooSoon = hostHolds ? TooSoon : TooSoon - 5;
            foreach (Ending ending in System.Enum.GetValues(typeof(Ending)))
            {
                string when = ending.ToString();
                holderThread.LetGo();
                holderThread.Off = false;
                friendInput.JumpHeld = false;
                Put(holder, new Vector2(0f, RestingY));
                Put(friend, new Vector2(4f, RestingY));
                yield return Steps(70);

                // Counted from the cause: what the holder sees of it may be later.
                int ended;
                if (ending == Ending.Pull)
                {
                    yield return Tap();
                    yield return Until(() => friendTether.IsPulled, "the pull", 30);
                    yield return Until(() => !friendTether.IsPulled, "the end of the pull", 40);
                    ended = now;
                }
                else
                {
                    yield return Hold();
                    yield return Until(() => friendTether.IsHeld && holderOnHost.Shared.Attached,
                        $"the Host and friend to learn of it, before {when}", 30);
                    yield return Steps(10);
                    ended = now;
                    yield return End(ending, when);
                    // The thread breaks only once the friend has run far enough.
                    if (ending == Ending.StretchedTooFar)
                        ended = now;
                }
                yield return Until(() => !holderTether.IsAttached, $"the holder to be let go by {when}", 18);
                Assert.IsFalse(holder.IsControlled, $"something still drives the holder after {when}");

                holderThread.LetGo();
                holderThread.Off = false;
                yield return Until(NothingShown, $"both screens to show nothing after {when}", ended + tooSoon - now);
                Assert.IsFalse(friendTether.IsPulled, when);
                yield return Steps(Mathf.Max(0, ended + tooSoon - now));

                // Even a holder's PC that forgot to wait is refused by the Host. A Guest's request takes about
                // 0.1 s to get there, so it is sent that much sooner.
                friendOnHolder.ForgetWaitsHere();
                StandBesideFriend();
                AimAtFriend();
                holderThread.Press();
                yield return Steps(2);
                Assert.IsTrue(holderTether.IsAttached, $"the holder did not even try, after {when}");
                // The answer takes a round trip, up to 0.3 s with the network's ticks.
                bool accepted = false;
                for (int i = 0; i < 25 && holderTether.IsAttached; i++)
                {
                    yield return Steps(1);
                    accepted |= holderOnHost.Shared.Attached;
                }
                Assert.IsFalse(accepted, $"the Host let them be held again too soon after {when}");
                Assert.IsFalse(holderTether.IsAttached, $"the holder was never told, after {when}");
                // Held long enough that letting go is no tap.
                yield return Steps(8);
                holderThread.LetGo();

                yield return Steps(Mathf.Max(0, ended + LongEnough - now));
                StandBesideFriend();
                yield return Hold();
                yield return Steps(20);
                Assert.IsTrue(holderTether.IsAttached, $"refused 1 s after {when}");
            }
        }

        /// <summary>
        /// Moves the holder within reach of where they see the friend now. Moving the holder is instant for
        /// them; a friend put back would still be seen far off.
        /// </summary>
        private void StandBesideFriend() =>
            holder.Teleport(new Vector2(friendOnHolder.transform.position.x - 4f, RestingY));

        [UnityTest]
        public IEnumerator AHolderDoesNotOfferAFriendWhoMustStillBeFree([Values(false, true)] bool hostHolds)
        {
            yield return Play(hostHolds);
            yield return Hold();
            Assert.AreSame(friendOnHolder.transform, holderTether.Shown.transform);
            holderThread.LetGo();
            yield return Steps(TooSoon);
            AimAtFriend();
            holderThread.Press();
            yield return Steps(3);
            Assert.IsNull(holderTether.Aimed, "offered too soon");
            Assert.IsFalse(holderTether.IsAttached);
            holderThread.LetGo();
        }

        [UnityTest]
        public IEnumerator AFriendWhoDisconnectsMidSwingOrMidPullLeavesNobodyStuck(
            [Values(false, true)] bool guestHolds, [Values(false, true)] bool midPull)
        {
            yield return Play(hostHolds: !guestHolds, friendX: 5f);
            LanternTether stays = guestHolds ? friendTether : holderTether;
            LanternMovement staying = guestHolds ? friend : holder;
            if (midPull)
            {
                // Slow enough to still be going when the other leaves.
                Change(s => { s.pullSpeed = 1f; s.pullTime = 5f; });
                yield return Tap();
                if (guestHolds)
                    yield return Until(() => friendTether.IsPulled, "the pull", 30);
                else
                    yield return Until(() => holderTether.Line.enabled, "the thread", 30);
                yield return Steps(20);
            }
            else
            {
                yield return Hold();
                yield return Until(() => friendTether.IsHeld, "the friend to be held", 30);
            }

            rig.Guest.ClientManager.StopConnection();
            yield return HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(rig.Host).Length == 1, "the Host to remove the Guest");
            yield return Steps(25);
            Assert.IsFalse(stays.IsAttached, "still attached");
            Assert.IsFalse(stays.IsHeld, "still held or pulled");
            Assert.IsFalse(staying.IsControlled, "still driven");
            Assert.IsFalse(stays.Line.enabled, "a thread is still drawn");
        }

        [UnityTest]
        public IEnumerator AHolderWhoDisagreesWithTheHostForASecondGivesUp([Values(false, true)] bool hostHolds)
        {
            yield return Play(hostHolds);
            yield return Hold();
            yield return Until(() => holderOnHost.Shared.Attached, "the Host to learn of it", 30);
            holderOnHost.DropLinkWithoutTelling();
            yield return Steps(40);
            Assert.IsTrue(holderTether.IsAttached, "less than a second is allowed");
            yield return Until(() => !holderTether.IsAttached, "the holder to give up", 45);
        }

        [UnityTest]
        public IEnumerator AFallenPlayerCannotHoldButCanBePulled([Values(false, true)] bool hostHolds)
        {
            yield return Play(hostHolds);
            TetherTarget hook = Hook(0f, 3f);
            var holderVitals = holderOnHost.GetComponent<LanternVitals>();
            var friendVitals = friendOnHost.GetComponent<LanternVitals>();

            holderThread.Aim = Vector2.up;
            holderThread.Press();
            yield return Steps(2);
            Assert.AreSame(hook, holderTether.Shown, "on the hook");
            holderVitals.Hurt(1000);
            yield return Until(() => !holderTether.IsAttached, "a fallen holder to drop", 30);
            holderThread.LetGo();
            yield return Steps(2);
            holderThread.Press();
            yield return Steps(5);
            Assert.IsFalse(holderTether.IsAttached, "a fallen player attached to a hook");
            holderThread.LetGo();
            holderVitals.Restore();
            Object.Destroy(hook.gameObject);
            yield return Steps(80);

            friendVitals.Hurt(1000);
            yield return Steps(30);
            yield return Tap();
            yield return Until(() => friendTether.PullsStarted == 1, "a fallen friend to be pulled", 30);
            Assert.IsFalse(holderTether.IsAttached);
        }

        [UnityTest]
        public IEnumerator APullIsIgnoredByAFriendWhoIsPausedOrDashing([Values(false, true)] bool dashing)
        {
            yield return Play(hostHolds: false);
            MovementSettings movement = friend.Settings;
            string original = JsonUtility.ToJson(movement);
            try
            {
                if (dashing)
                {
                    // A long, slow dash: it covers the moment the pull arrives and stays within reach.
                    movement.dashTime = 1f;
                    movement.dashSpeed = 0.5f;
                    friendInput.PressDash();
                }
                friendThread.Off = !dashing;
                yield return Tap();
                yield return Steps(30);
                Assert.AreEqual(dashing, friend.IsDashing, "set up as meant");
                Assert.AreEqual(0, friendTether.PullsStarted, "pulled all the same");
            }
            finally
            {
                JsonUtility.FromJsonOverwrite(original, movement);
            }
        }

        [UnityTest]
        public IEnumerator OnlyAQuickReleaseIsATapAndAHeldFriendCanOnlyBeTapped()
        {
            yield return Play(hostHolds: false);

            // Held a little too long.
            yield return Hold();
            yield return Steps(10);
            holderThread.LetGo();
            yield return Steps(60);
            Assert.AreEqual(0, friendTether.PullsStarted, "a long press pulled");

            // Pressed and let go between two physics steps.
            AimAtFriend();
            holderThread.Press();
            holderThread.LetGo();
            yield return Steps(50);
            Assert.AreEqual(1, friendTether.PullsStarted, "the quickest tap");
            yield return Steps(60);

            // The friend hangs from the holder: the holder's button only pulls them.
            Put(holder, new Vector2(0f, RestingY));
            Put(friend, new Vector2(4f, RestingY));
            yield return Steps(30);
            friendThread.Aim = Vector2.left;
            friendThread.Press();
            yield return Until(() => holderTether.IsHeld, "the holder to see the friend's thread", 30);
            AimAtFriend();
            holderThread.Press();
            yield return Steps(3);
            Assert.IsFalse(holderTether.IsAttached, "hung from a friend who hangs from them");
            holderThread.LetGo();
            yield return Until(() => friendTether.IsPulled, "the pull", 30);
            Assert.IsFalse(friendTether.IsAttached, "a pull ends the Tethers joining the two");
        }

        [UnityTest]
        public IEnumerator TheFriendSeesAndHearsThatAThreadTookHold([Values(false, true)] bool hostHolds)
        {
            yield return Play(hostHolds);
            var glow = friend.GetComponent<FriendTarget>();
            AimAtFriend();
            yield return Steps(2);
            Assert.AreSame(friendOnHolder.GetComponent<FriendTarget>(), holderTether.Aimed);
            Assert.IsTrue(holderTether.Aimed.IsHighlighted, "a friend in reach is highlighted");
            Assert.AreEqual(0, friendTether.SoundsPlayed);
            Assert.IsFalse(glow.IsGlowing);

            yield return Hold();
            yield return Until(() => friendTether.IsHeld, "the friend to see it", 30);
            yield return null;
            Assert.AreEqual(1, friendTether.SoundsPlayed, "one chime");
            Assert.IsTrue(glow.IsGlowing, "and a glow");
            Assert.IsTrue(holderOnFriend.Line.enabled, "and the thread");

            holderThread.LetGo();
            yield return Until(() => !friendTether.IsHeld, "the friend to see the end", 30);
            yield return null;
            Assert.IsFalse(glow.IsGlowing);
            Assert.AreEqual(1, friendTether.SoundsPlayed);
        }

        [UnityTest]
        public IEnumerator PointingAtAFriendChoosesThemOverANearerHook()
        {
            yield return Play(hostHolds: false, friendX: 30f);
            // A perch small enough that nothing stands between the two.
            Block(3.7f, 1.8f, 4.3f, 2f);
            Put(friend, new Vector2(4f, 2.4f));
            yield return Until(() => Near(friendOnHolder, new Vector2(4f, 2.4f)), "the holder to see the friend");
            Vector2 toFriend = (Vector2)friendOnHolder.transform.position - holder.Position;
            float angle = Mathf.Atan2(toFriend.y, toFriend.x) * Mathf.Rad2Deg;
            Vector2 toHook = Direction(angle + 5f) * 2f;
            TetherTarget hook = Hook(holder.Position.x + toHook.x, holder.Position.y + toHook.y);
            TetherTarget friendTarget = friendOnHolder.GetComponent<FriendTarget>();

            holderThread.Aim = toFriend.normalized;
            yield return Steps(2);
            Assert.AreSame(friendTarget, holderTether.Aimed, "pointing straight at the friend");
            holderThread.Aim = Direction(angle + 13f);
            yield return Steps(2);
            Assert.AreSame(hook, holderTether.Aimed, "pointing well away from the friend, near the hook");
            holderThread.Aim = Vector2.zero;
            holderThread.Steer = toFriend.normalized;
            yield return Steps(2);
            Assert.AreSame(hook, holderTether.Aimed, "a rough aim chooses as before");
        }

        private static Vector2 Direction(float degrees) =>
            new Vector2(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));

        private void AimBothAtEachOther()
        {
            AimAtFriend();
            friendThread.Aim = ((Vector2)holderOnFriend.transform.position - friend.Position).normalized;
        }

        private void PressJumpOrDash(bool dash)
        {
            if (dash)
                friendInput.PressDash();
            else
                friendInput.PressJump();
        }

        private IEnumerator End(Ending ending, string when)
        {
            switch (ending)
            {
                case Ending.LettingGo:
                    holderThread.LetGo();
                    break;
                case Ending.FriendJumps:
                    friendInput.PressJump();
                    break;
                case Ending.FriendDashes:
                    friendInput.PressDash();
                    break;
                case Ending.HolderJumps:
                    holderInput.PressJump();
                    break;
                case Ending.HolderDashes:
                    holderInput.PressDash();
                    break;
                case Ending.HolderPauses:
                    holderThread.Off = true;
                    break;
                case Ending.StretchedTooFar:
                    // Something holds the holder back while the friend runs on.
                    GameObject wall = Block(holder.Position.x + 0.5f, FloorTop, holder.Position.x + 0.8f, 1f);
                    friendInput.Move = 1f;
                    yield return Until(() => !holderTether.IsAttached, $"the thread to break, {when}", 100);
                    friendInput.Move = 0f;
                    Object.Destroy(wall);
                    break;
                case Ending.HolderKnockedBack:
                    holder.AddVelocity(new Vector2(-6f, 8f));
                    break;
                case Ending.HolderMovedInstantly:
                    holder.Teleport(holder.Position);
                    break;
                case Ending.FriendMovedInstantly:
                    Put(friend, friend.Position + Vector2.right);
                    break;
                case Ending.FriendBecomesAGhost:
                    var vitals = friendOnHost.GetComponent<LanternVitals>();
                    vitals.Hurt(1000);
                    yield return Steps(5);
                    vitals.Restore();
                    break;
                case Ending.Restart:
                    holderOnHost.EndTethers();
                    break;
            }

            yield return Steps(1);
        }

        private IEnumerator SwingFrom(Vector2 anchor, Vector2 start, int steps, List<Vector2> path)
        {
            holderThread.LetGo();
            yield return Steps(5);
            Put(holder, start);
            holderThread.Aim = (anchor - start).normalized;
            holderThread.Press();
            for (int i = 0; i < steps; i++)
            {
                yield return Steps(1);
                Assert.IsTrue(holderTether.IsAttached, $"not attached at step {i}");
                path.Add(holder.Position - anchor);
            }
            holderThread.LetGo();
        }

        /// <summary>What the holder feels while attached to a friend, step by step.</summary>
        private sealed class Towing
        {
            public float LargestChange, Stretch;
            public int Samples;
        }

        private IEnumerator Watch(int steps, Towing towed)
        {
            for (int i = 0; i < steps; i++)
            {
                Vector2 before = holder.Velocity;
                bool airborne = !holder.IsGrounded;
                yield return Steps(1);
                Assert.IsTrue(holderTether.IsAttached, $"the Tether broke at step {i}");
                Assert.LessOrEqual(holder.Velocity.magnitude, settings.maxSpeed + 0.01f, "speed");
                float distance = Vector2.Distance(holder.Position, friendOnHolder.transform.position);
                towed.Stretch = Mathf.Max(towed.Stretch, distance - holderTether.Length);
                if (!airborne || holder.IsGrounded)
                    continue;
                towed.Samples++;
                towed.LargestChange = Mathf.Max(towed.LargestChange, Vector2.Distance(holder.Velocity, before));
            }
        }
    }
}
