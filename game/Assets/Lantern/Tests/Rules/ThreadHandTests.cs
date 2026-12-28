using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The owner's side of the thread in a World (#40, docs/sandbox/unity-side.md, U6): ThreadHand, over a Guest's PC
    // and its line to the Host.
    public sealed partial class WorldMessagesTests
    {
        private ThreadHand tether;
        private Pc swinger;
        private readonly List<ThreadFriend> beside = new List<ThreadFriend>();

        private static readonly ThreadEnd OverHead = ThreadEnd.OnBlock(new Spot(160, Ceiling), CellSide.Bottom);

        // The room of the thread's tests, and somebody in it with their hand on the Tether.
        private void AtTheRoom(float x = 160.5f)
        {
            ARoomToSwingIn();
            InTheRoom(x);
        }

        private void InTheRoom(float x = 160.5f)
        {
            swinger = Joined(1, x);
            tether = new ThreadHand(swinger.Guest, new ThreadTuning());
            beside.Clear();
        }

        private void MoveTo(float x, float y = Ground + 0.4f)
        {
            swinger.Body = new Body(x, y, 0.8f, 0.8f);
            host.See(swinger.Player, swinger.Body);
        }

        private static ThreadInput Aim(float x, float y) =>
            new ThreadInput { Pointed = true, AimX = x, AimY = y, Facing = 1 };

        private static ThreadInput Holding(float x = 0, float y = 1)
        {
            ThreadInput input = Aim(x, y);
            input.Held = true;
            return input;
        }

        private static ThreadInput Press(float x = 0, float y = 1)
        {
            ThreadInput input = Holding(x, y);
            input.Pressed = true;
            return input;
        }

        private ThreadStep Do(ThreadInput input) => tether.Step(input, swinger.Body, beside);

        private void TakesHold(ThreadInput press, ThreadEnd end)
        {
            Assert.AreEqual(ThreadEvent.TookHold, Do(press).Event);
            Assert.AreEqual(end, tether.End);
        }

        private void HasNothing()
        {
            Assert.IsFalse(tether.IsTied);
            Assert.IsFalse(tether.Swings);
            Assert.IsTrue(swinger.Guest.Held.IsNothing, "nor has WorldGuest");
            Play(0.3);
            Assert.IsTrue(host.ThreadOf(swinger.Player).IsNothing, "nor the Host");
        }

        [Test]
        public void ThePressTakesTheCeilingAtOnceAndLettingGoEndsIt()
        {
            AtTheRoom();
            Assert.AreEqual(ThreadEvent.None, Do(Aim(0, 1)).Event);
            Assert.AreEqual(OverHead, tether.Aimed, "what a press would take");
            Assert.AreEqual((160.5f, (float)Ceiling), (tether.AimedX, tether.AimedY));
            Assert.IsFalse(tether.IsTied);

            TakesHold(Press(), OverHead);
            Assert.IsTrue(tether.Swings);
            Assert.AreEqual((160.5f, (float)Ceiling), (tether.X, tether.Y));
            Assert.AreEqual(Ceiling - swinger.Body.Y, tether.Length, 0.001f);
            Assert.AreEqual(OverHead, swinger.Guest.Held, "at once");
            Play(0.3);
            Assert.AreEqual(OverHead, host.ThreadOf(1));
            Assert.AreEqual(ThreadEvent.None, Do(Holding()).Event);

            ThreadStep step = Do(Aim(0, 1));
            Assert.AreEqual(ThreadEvent.LetGo, step.Event);
            Assert.IsTrue(step.Swung);
            HasNothing();
        }

        [Test]
        public void APressJustBeforeSomethingComesInReachStillTakesHold()
        {
            AtTheRoom();
            MoveTo(200);
            Assert.AreEqual(ThreadEvent.None, Do(Press()).Event);
            for (int i = 0; i < 3; i++)
                Assert.AreEqual(ThreadEvent.None, Do(Holding()).Event);
            MoveTo(160.5f);
            TakesHold(Holding(), OverHead);
            Do(Aim(0, 1));

            MoveTo(200);
            Do(Press());
            for (int i = 0; i < 10; i++)
                Do(Holding());
            MoveTo(160.5f);
            Assert.AreEqual(ThreadEvent.None, Do(Holding()).Event, "the press is old by now");
            Assert.IsFalse(tether.IsTied);
            Assert.AreEqual(OverHead, tether.Aimed);
        }

        [Test]
        public void LooseGroundRefusesAndSaysWhich()
        {
            ARoomToSwingIn();
            for (int x = 190; x < 220; x++)
                truth[new Spot(x, Ceiling)] = new Block(BlockKind.Silt);
            InTheRoom(204.5f);

            Assert.AreEqual(ThreadEvent.Refused, Do(Press()).Event);
            Assert.AreEqual(ThreadRefusal.Loose, tether.Refusal);
            Assert.AreEqual(new Spot(204, Ceiling), tether.RefusedAt);
            Assert.AreEqual(ThreadEvent.None, Do(Holding()).Event, "it is said once");
            HasNothing();
        }

        [Test]
        public void AHookIsTakenBeforeABlockNearbyUnlessTheBlockIsClearlyBetter()
        {
            AtTheRoom(162.5f);
            TakesHold(Press(), OnHook);
            Assert.AreEqual((162.5f, Ceiling - 0.5f), (tether.X, tether.Y));
            Do(Aim(0, 1));

            Do(Aim(-2, Ceiling - swinger.Body.Y));
            Assert.AreEqual(OverHead, tether.Aimed);
        }

        [Test]
        public void ALampPostIsTakenByItsTop()
        {
            AtTheRoom(155.5f);
            Do(Aim(3, objects[OnLampPost.Spot].ThreadY - swinger.Body.Y));
            Assert.AreEqual(OnLampPost, tether.Aimed);
            Assert.AreEqual(objects[OnLampPost.Spot].ThreadY, tether.AimedY);
        }

        [Test]
        public void TheAimDoesNotFlickerBetweenTwoBlocksThatAreAboutAsGood()
        {
            AtTheRoom(171);
            Do(Aim(-0.02f, 1));
            Assert.AreEqual(new Spot(170, Ceiling), tether.Aimed.Spot);
            Do(Aim(0.02f, 1));
            Assert.AreEqual(new Spot(170, Ceiling), tether.Aimed.Spot, "a little the other way");
            Do(Aim(0.3f, 1));
            Assert.Greater(tether.Aimed.Spot.X, 170, "clearly the other way");
            Spot then = tether.Aimed.Spot;
            Do(Aim(0.3f, 1));
            Assert.AreEqual(then, tether.Aimed.Spot);
        }

        [Test]
        public void TheAimDoesNotFlickerBetweenTwoFriends()
        {
            AtTheRoom(171);
            // Both stay inside the ten degrees for pointing at a friend, even after the aim moves.
            beside.Add(new ThreadFriend(7, new Body(170.5f, Ground + 3.7f, 0.8f, 0.8f), false));
            beside.Add(new ThreadFriend(8, new Body(171.5f, Ground + 3.7f, 0.8f, 0.8f), false));
            Do(Aim(-0.02f, 1));
            Assert.AreEqual(ThreadEnd.OnPlayer(7), tether.Aimed);
            Do(Aim(0.02f, 1));
            Assert.AreEqual(ThreadEnd.OnPlayer(7), tether.Aimed);
        }

        [Test]
        public void APlatformLetsTheThreadThroughToAHookUntilTheHookGoes()
        {
            ARoomToSwingIn();
            truth[new Spot(162, Ceiling - 2)] = new Block(BlockKind.Timber, BlockShape.Platform);
            InTheRoom(162.5f);
            TakesHold(Press(), OnHook);
            Play(0.3);
            Assert.AreEqual(OnHook, host.ThreadOf(1));
            Assert.AreEqual(ThreadEvent.None, Do(Holding()).Event);
            swinger.Guest.Ground.Forget(Chunk.Of(OnHook.Spot));
            Assert.AreEqual(ThreadEvent.Lost, Do(Holding()).Event);
            HasNothing();
        }

        [Test]
        public void AShortThreadLeavesRoomToSwingAndDoesNotFollowTheAim()
        {
            AtTheRoom(171.5f);
            MoveTo(171.5f, Ceiling - 0.6f);
            var above = ThreadEnd.OnBlock(new Spot(171, Ceiling), CellSide.Bottom);
            TakesHold(Press(), above);
            Assert.AreEqual(1.5f, tether.Length);
            MoveTo(172.5f);
            Assert.AreEqual(ThreadEvent.None, Do(Holding(1, 0)).Event);
            Assert.AreEqual(above, tether.End);
            Assert.AreEqual(1.5f, tether.Length);
        }

        [Test]
        public void ABlockInBetweenHidesAHook()
        {
            ARoomToSwingIn();
            var between = new Spot(OnHook.Spot.X, Ceiling - 2);
            truth[between] = new Block(BlockKind.Stone);
            InTheRoom(162.5f);

            TakesHold(Press(), ThreadEnd.OnBlock(between, CellSide.Bottom));
        }

        [Test]
        public void NothingOverGroundThatHasNotArrivedIsTaken()
        {
            AtTheRoom();
            Assert.IsTrue(swinger.Guest.Ground.IsUnknown(new Spot(258, Ground)));
            Assert.IsFalse(swinger.Guest.Ground.IsUnknown(new Spot(253, Ground)));
            swinger.Body = new Body(253, Ground + 0.4f, 0.8f, 0.8f);

            beside.Add(new ThreadFriend(2, new Body(250, Ground + 0.4f, 0.8f, 0.8f), false));
            Do(Aim(-1, 0));
            Assert.AreEqual(ThreadEnd.OnPlayer(2), tether.Aimed);
            beside[0] = new ThreadFriend(2, new Body(258, Ground + 0.4f, 0.8f, 0.8f), false);
            Do(Aim(1, 0));
            Assert.AreNotEqual(ThreadEnd.OnPlayer(2), tether.Aimed);
        }

        [Test]
        public void AThreadCannotCrossAMissingChunkEvenIfBothEndsAreKnown()
        {
            var ahead = new Spot(162, 161);
            var other = new Spot(159, 161);
            truth[ahead] = truth[other] = new Block(BlockKind.Stone);
            InTheRoom();
            MoveTo(159, 157.5f);
            Do(Aim(1, 1));
            Assert.AreEqual(ahead, tether.Aimed.Spot);
            // The line crosses x = 160 before y = 160. Only the intervening Chunk leaves.
            swinger.Guest.Ground.Forget(new Chunk(5, 4));
            Do(Aim(1, 1));
            Assert.AreEqual(ThreadEnd.OnBlock(other, CellSide.Bottom), tether.Aimed);
            beside.Add(new ThreadFriend(2, new Body(162, 160.5f, 0.8f, 0.8f), false));
            Do(Aim(1, 1));
            Assert.AreEqual(ThreadTo.Block, tether.Aimed.To);
        }

        [Test]
        public void AForgottenBlockCannotKeepOrTakeAThread()
        {
            AtTheRoom(159.5f);
            TakesHold(Press(1, Ceiling - swinger.Body.Y), OverHead);
            swinger.Guest.Ground.Forget(Chunk.Of(OverHead.Spot));
            Assert.AreEqual(ThreadEvent.Lost, Do(Holding()).Event);
            Do(Aim(1, Ceiling - swinger.Body.Y));
            Assert.AreNotEqual(OverHead, tether.Aimed, "the old stone is still in the World");
            Assert.AreEqual(new Spot(159, Ceiling), tether.Aimed.Spot);
        }

        [Test]
        public void ABlockDugByAFriendLetsGoAtOnce()
        {
            AtTheRoom();
            TakesHold(Press(), OverHead);
            Play(0.3);
            truth[OverHead.Spot] = truth[OverHead.Spot].Dug();
            host.Changed(OverHead.Spot);
            Play(0.3);

            ThreadStep step = Do(Holding());
            Assert.AreEqual(ThreadEvent.Lost, step.Event);
            Assert.IsTrue(step.Swung, "so the speed carries on");
            Assert.AreEqual(ThreadEvent.None, Do(Holding()).Event, "the Block beside it wants a new press");
            HasNothing();
        }

        [Test]
        public void ABlockDugOnThisPcLetsGoWithoutWaitingForTheHost()
        {
            AtTheRoom();
            TakesHold(Press(), OverHead);
            Play(0.3);
            World mine = swinger.Guest.World;
            mine[OverHead.Spot] = mine[OverHead.Spot].Dug();

            Assert.AreEqual(ThreadEvent.Lost, Do(Holding()).Event);
            HasNothing();
        }

        [Test]
        public void ABlockPutIntoTheLineLeavesItTied()
        {
            AtTheRoom();
            TakesHold(Press(), OverHead);
            Play(0.3);
            var between = new Spot(160, Ceiling - 2);
            truth[between] = new Block(BlockKind.Stone);
            host.Changed(between);
            Play(0.3);

            Assert.AreEqual(ThreadEvent.None, Do(Holding()).Event);
            Assert.AreEqual(OverHead, tether.End);
            Assert.AreEqual(OverHead, host.ThreadOf(1));
        }

        [Test]
        public void WhatTheHostRefusesIsLetGoAndNotTakenAgainWithoutANewPress()
        {
            AtTheRoom();
            // Only the Host knows yet, so this PC guesses wrongly.
            truth[OverHead.Spot] = new Block(BlockKind.Silt);
            TakesHold(Press(), OverHead);
            Play(0.3);

            Assert.AreEqual(ThreadEvent.Lost, Do(Holding()).Event);
            Assert.AreEqual(ThreadEvent.None, Do(Holding()).Event);
            HasNothing();
        }

        [Test]
        public void TooFarFromItTheThreadBreaks()
        {
            AtTheRoom();
            TakesHold(Press(), OverHead);
            MoveTo(167.5f);
            Assert.AreEqual(ThreadEvent.None, Do(Holding()).Event, "stretched, but not broken");
            MoveTo(170);
            Assert.AreEqual(ThreadEvent.Lost, Do(Holding()).Event);
            HasNothing();
        }

        // A second player beside them, to the right.
        private Pc AFriend(bool isGhost = false)
        {
            Pc glim = Joined(2, 163.5f);
            beside.Add(new ThreadFriend(2, glim.Body, isGhost));
            return glim;
        }

        private static List<(ThreadEnd, int)> FriendPullsHeard(Pc pc)
        {
            var pulls = new List<(ThreadEnd, int)>();
            pc.Guest.Pulled += (end, by) => pulls.Add((end, by));
            return pulls;
        }

        private static readonly ThreadEnd OnFriend = ThreadEnd.OnPlayer(2);

        // Steps of the hand with the button up, the Host's time going with them.
        private void Wait(double seconds)
        {
            for (int i = 0; i < seconds / Tick; i++)
            {
                Do(Aim(1, 0));
                Play(Tick);
            }
        }

        [Test]
        public void ATapOnAFriendPullsThemAndForASecondTheyAreNotOffered()
        {
            AtTheRoom();
            Pc glim = AFriend();
            var pulls = FriendPullsHeard(glim);

            TakesHold(Press(1, 0), OnFriend);
            Play(Tick);
            ThreadStep step = Do(Aim(1, 0));
            Assert.AreEqual(ThreadEvent.Tapped, step.Event);
            Assert.IsTrue(step.Swung);
            Assert.IsFalse(tether.IsTied);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { (OnFriend, 1) }, pulls);

            Wait(0.5);
            Assert.AreNotEqual(OnFriend, tether.Aimed, "their pull and the free time after it");
            Wait(0.6);
            Assert.AreEqual(OnFriend, tether.Aimed);
        }

        [Test]
        public void HoldingOnAFriendHangsFromThemAndLettingGoIsNoTap()
        {
            AtTheRoom();
            Pc glim = AFriend();
            var pulls = FriendPullsHeard(glim);

            TakesHold(Press(1, 0), OnFriend);
            Assert.IsTrue(tether.Swings);
            Assert.AreEqual((glim.Body.X, glim.Body.Y), (tether.X, tether.Y));
            for (int i = 0; i < 20; i++)
            {
                Play(Tick);
                Assert.AreEqual(ThreadEvent.None, Do(Holding(1, 0)).Event);
            }
            Assert.AreEqual(OnFriend, host.ThreadOf(1));
            // The point follows them.
            beside[0] = new ThreadFriend(2, new Body(164, Ground + 1, 0.8f, 0.8f), false);
            Do(Holding(1, 0));
            Assert.AreEqual((164f, Ground + 1f), (tether.X, tether.Y));

            Assert.AreEqual(ThreadEvent.LetGo, Do(Aim(1, 0)).Event);
            Play(0.3);
            CollectionAssert.IsEmpty(pulls);
            Assert.AreNotEqual(OnFriend, tether.Aimed, "free for half a second");
            Wait(0.6);
            Assert.AreEqual(OnFriend, tether.Aimed);
        }

        [Test]
        public void AFriendWhoHangsFromThemIsOnlyPulled()
        {
            AtTheRoom();
            Pc glim = AFriend();
            var pulls = FriendPullsHeard(glim);
            Assert.AreEqual(Refusal.None, glim.Guest.Hold(ThreadEnd.OnPlayer(1), glim.Body));
            Play(0.3);

            Assert.AreEqual(ThreadEvent.None, Do(Press(1, 0)).Event);
            Assert.IsFalse(tether.IsTied);
            Assert.AreEqual(ThreadEvent.Tapped, Do(Aim(1, 0)).Event);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { (OnFriend, 1) }, pulls);
        }

        [Test]
        public void AFriendPointedAtBeatsAHookAndABlock()
        {
            AtTheRoom(160.5f);
            beside.Add(new ThreadFriend(2, new Body(162.5f, Ceiling - 0.2f, 0.8f, 0.8f), false));
            Do(Aim(2, Ceiling - 0.2f - swinger.Body.Y));
            Assert.AreEqual(OnFriend, tether.Aimed);
            // Not pointed at, they are weighed as anything else: straight up it is the ceiling.
            Do(Aim(0, 1));
            Assert.AreEqual(OverHead, tether.Aimed);
        }

        [Test]
        public void PointingAtAFriendBeatsEvenAHookExactlyOnTheAim()
        {
            AtTheRoom(162.5f);
            beside.Add(new ThreadFriend(2, new Body(162.9f, Ground + 3, 0.8f, 0.8f), false));
            Do(new ThreadInput { MoveY = 1 });
            Assert.AreEqual(OnHook, tether.Aimed, "steering alone gives a friend no preference");
            Do(Aim(0, 1));
            Assert.AreEqual(OnFriend, tether.Aimed, "less than ten degrees away");
        }

        [Test]
        public void ARefusalOnTheHostsOwnPcNeverStartsASwing()
        {
            ARoomToSwingIn();
            var body = new Body(160.5f, Ground + 0.4f, 0.8f, 0.8f);
            WorldGuest here = host.JoinHere(1, NewCharacter("Wick"), body);
            var hand = new ThreadHand(here, new ThreadTuning());
            // The friend is still drawn on this PC but has already left the Host.
            beside.Clear();
            beside.Add(new ThreadFriend(2, new Body(163.5f, body.Y, 0.8f, 0.8f), false));
            Assert.AreEqual(ThreadEvent.Lost, hand.Step(Press(1, 0), body, beside).Event);
            Assert.IsFalse(hand.Swings);
            Assert.IsTrue(here.Held.IsNothing);
            Assert.AreEqual(ThreadEvent.None, hand.Step(Holding(1, 0), body, beside).Event);
            Assert.AreEqual(ThreadEvent.None, hand.Step(Aim(1, 0), body, beside).Event, "no tap remains");
        }

        [Test]
        public void AGhostIsHeldWithoutASwingAndGettingUpEndsIt()
        {
            AtTheRoom();
            Pc glim = AFriend(isGhost: true);

            TakesHold(Press(1, 0), OnFriend);
            Assert.IsFalse(tether.Swings);
            for (int i = 0; i < 20; i++)
                Do(Holding(1, 0));
            beside[0] = new ThreadFriend(2, glim.Body, false);
            ThreadStep step = Do(Holding(1, 0));
            Assert.AreEqual(ThreadEvent.Lost, step.Event);
            Assert.IsFalse(step.Swung);
            Assert.IsFalse(tether.IsTied);
        }

        [Test]
        public void AFriendWhoIsGoneIsLetGo()
        {
            AtTheRoom();
            AFriend();
            TakesHold(Press(1, 0), OnFriend);
            beside.Clear();
            Assert.AreEqual(ThreadEvent.Lost, Do(Holding(1, 0)).Event);
            HasNothing();
        }

        [Test]
        public void JumpDashThePauseMenuAndFallingEndIt()
        {
            AtTheRoom();
            foreach ((Action<ThreadInput[]> with, ThreadEvent why) in new (Action<ThreadInput[]>, ThreadEvent)[]
            {
                (input => input[0].Jump = true, ThreadEvent.Jumped),
                (input => input[0].Dash = true, ThreadEvent.Dashed),
                (input => input[0].Off = true, ThreadEvent.Stopped),
                (input => input[0].Unable = true, ThreadEvent.Stopped)
            })
            {
                TakesHold(Press(), OverHead);
                Play(0.3);
                ThreadInput[] one = { Holding() };
                with(one);
                ThreadStep step = Do(one[0]);
                Assert.AreEqual(why, step.Event);
                Assert.IsTrue(step.Swung, why.ToString());
                HasNothing();
            }

            TakesHold(Press(), OverHead);
            Play(0.3);
            ThreadStep dropped = tether.Drop(swinger.Body);
            Assert.AreEqual(ThreadEvent.Dropped, dropped.Event);
            Assert.IsTrue(dropped.Swung);
            HasNothing();
            Assert.AreEqual(ThreadEvent.None, tether.Drop(swinger.Body).Event, "nothing to drop");

            foreach (Action<ThreadInput[]> with in new Action<ThreadInput[]>[]
                { input => input[0].Controlled = true, input => input[0].Off = true, input => input[0].Unable = true })
            {
                ThreadInput[] one = { Press() };
                with(one);
                Assert.AreEqual(ThreadEvent.None, Do(one[0]).Event);
                HasNothing();
            }
        }

        [Test]
        public void JumpShakesOffTheFriendHangingFromThisPlayer()
        {
            AtTheRoom();
            Pc glim = AFriend();
            Assert.AreEqual(Refusal.None, glim.Guest.Hold(ThreadEnd.OnPlayer(1), glim.Body));
            Play(0.3);
            Assert.AreEqual(ThreadEnd.OnPlayer(1), host.ThreadOf(2));
            Do(new ThreadInput { Jump = true });
            Play(0.3);
            Assert.IsTrue(glim.Guest.Held.IsNothing);
        }

        [Test]
        public void ATapThatIsAJumpPullsNobody()
        {
            AtTheRoom();
            Pc glim = AFriend();
            var pulls = FriendPullsHeard(glim);
            TakesHold(Press(1, 0), OnFriend);
            ThreadInput jump = Holding(1, 0);
            jump.Jump = true;
            Do(jump);
            Assert.AreEqual(ThreadEvent.None, Do(Aim(1, 0)).Event);
            Play(0.3);
            CollectionAssert.IsEmpty(pulls);
        }

        [Test]
        public void WithoutMouseOrStickTheRoughAimTakesWhatIsUpAndAhead()
        {
            AtTheRoom();
            var press = new ThreadInput { Held = true, Pressed = true, Facing = 1 };
            Assert.AreEqual(ThreadEvent.TookHold, Do(press).Event);
            Assert.Greater(tether.X, swinger.Body.X);
            Assert.Greater(tether.Y, swinger.Body.Y + 1);
            Do(Aim(0, 1));

            press.MoveX = -1;
            press.Facing = -1;
            Assert.AreEqual(ThreadEvent.TookHold, Do(press).Event);
            Assert.Less(tether.X, swinger.Body.X);
        }

        [Test]
        public void TheButtonsNumbersAreTheTetherAssets()
        {
            static string Source([CallerFilePath] string here = "") => here;
            var folder = new FileInfo(Path.GetFullPath(Source())).Directory;
            while (folder != null && !File.Exists(Path.Combine(folder.FullName, "game/Assets/Lantern/Settings/Tether.asset")))
                folder = folder.Parent;
            if (folder == null)
                Assert.Ignore("The sources are not here, so there is no Tether.asset to read.");
            string asset = File.ReadAllText(Path.Combine(folder.FullName, "game/Assets/Lantern/Settings/Tether.asset"));
            float Set(string name) =>
                float.Parse(Regex.Match(asset, $@"\b{name}: ([\d.]+)").Groups[1].Value, CultureInfo.InvariantCulture);

            var tuning = new ThreadTuning();
            Assert.AreEqual(Set("minLength"), tuning.MinLength);
            Assert.AreEqual(Set("breakStretch"), tuning.BreakStretch);
            Assert.AreEqual(Set("pressEarlyTime"), tuning.PressEarly);
            Assert.AreEqual(Set("tapTime"), tuning.TapTime);
            Assert.AreEqual(Set("pullTime"), tuning.PullTime);
            Assert.AreEqual(Set("reattachDelay"), tuning.ReattachDelay);
            Assert.AreEqual(Set("friendPointDegrees"), tuning.FriendPointDegrees);
        }
    }
}
