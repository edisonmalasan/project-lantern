using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Whose thread is tied to what (#63).
    public sealed partial class WorldMessagesTests
    {
        private const int Ceiling = Ground + 4;

        private static readonly ThreadEnd OnCeiling = ThreadEnd.OnBlock(new Spot(161, Ceiling), CellSide.Bottom);
        private static readonly ThreadEnd OnHook = ThreadEnd.OnObject(new Spot(162, Ceiling - 1));
        private static readonly ThreadEnd OnLampPost = ThreadEnd.OnObject(new Spot(158, Ground));

        // A ceiling to swing from, a hook under it and a lamp post.
        private void ARoomToSwingIn()
        {
            for (int x = 145; x < 180; x++)
                truth[new Spot(x, Ceiling)] = new Block(BlockKind.Stone);
            objects.Put(new WorldObject(ItemKind.Hook, OnHook.Spot));
            objects.Put(new WorldObject(ItemKind.LampPost, OnLampPost.Spot));
        }

        private int Moth(float x) => Mobs.Add(new MobState(MobKind.MothLamp, x, Ground + 1.5f, true));

        private static List<ThreadLoss> Losses(Pc pc)
        {
            var losses = new List<ThreadLoss>();
            pc.Guest.ThreadLost += losses.Add;
            return losses;
        }

        private static Refusal LastAnswer(Pc pc) => (Refusal)pc.ToGuest.Sent.Last(message => message[0] == 71)[5];

        private void AssertTheSameThreads(Pc pc)
        {
            CollectionAssert.AreEquivalent(
                pcs.Where(one => !host.ThreadOf(one.Player).IsNothing).Select(one => (one.Player, host.ThreadOf(one.Player))),
                pc.Guest.Threads.Select(one => (one.Key, one.Value)), $"player {pc.Player}");
            Assert.AreEqual(host.ThreadOf(pc.Player), pc.Guest.Held, $"player {pc.Player}: their own");
        }

        private void Holds(Pc pc, ThreadEnd end)
        {
            Assert.AreEqual(Refusal.None, pc.Guest.Hold(end, pc.Body));
            Play(0.3);
            Assert.AreEqual(end, host.ThreadOf(pc.Player));
            Assert.AreEqual(end, pc.Guest.Held);
        }

        private void HoldsNot(Pc pc, ThreadEnd end, Refusal why, Body? from = null)
        {
            List<ThreadLoss> losses = Losses(pc);
            Assert.AreEqual(Refusal.None, pc.Guest.Hold(end, from ?? pc.Body));
            Play(0.3);
            Assert.AreEqual(why, LastAnswer(pc), end.ToString());
            CollectionAssert.AreEqual(new[] { ThreadLoss.Refused }, losses, end.ToString());
            Assert.IsTrue(pc.Guest.Held.IsNothing, end.ToString());
            Assert.IsTrue(host.ThreadOf(pc.Player).IsNothing, end.ToString());
        }

        [Test]
        public void AThreadIsThereAtOnceForItsOwnerAndThenForEverybodyUntilTheyLetGo()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1), glim = Joined(2, 163.5f), wick = JoinedHere(3, 162.5f, With());
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, pcs.Select(pc => pc.Guest.Player));
            foreach (Pc holder in new[] { reed, wick })
                foreach (ThreadEnd end in new[] { OnCeiling, OnHook, OnLampPost, ThreadEnd.OnPlayer(2), ThreadEnd.OnMob(Moth(161)) })
                {
                    Assert.AreEqual(Refusal.None, holder.Guest.Hold(end, holder.Body));
                    Assert.AreEqual(end, holder.Guest.Held, "at once");
                    Play(0.3);
                    Assert.AreEqual(end, host.ThreadOf(holder.Player));
                    CollectionAssert.AreEqual(new[] { holder.Player }, host.HoldersOf(end));
                    foreach (Pc pc in pcs)
                        AssertTheSameThreads(pc);

                    holder.Guest.LetGo(holder.Body);
                    Assert.IsTrue(holder.Guest.Held.IsNothing, "at once");
                    Play(0.3);
                    Assert.IsTrue(host.ThreadOf(holder.Player).IsNothing);
                    foreach (Pc pc in pcs)
                        AssertTheSameThreads(pc);
                    Play(0.5);
                }
            Assert.IsEmpty(host.HoldersOf(default));
        }

        [Test]
        public void AnObjectIsNamedByItsLowestSpotWhicheverTheyNamed()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1);
            reed.Guest.Hold(ThreadEnd.OnObject(new Spot(158, Ground + 2)), reed.Body);
            Play(0.3);
            Assert.AreEqual(OnLampPost, host.ThreadOf(1));
            AssertTheSameThreads(reed);
        }

        [Test]
        public void TheHostRefusesWhatHoldsNoThreadOrIsTooFar()
        {
            ARoomToSwingIn();
            truth[new Spot(160, Ceiling)] = new Block(BlockKind.Silt);
            truth[new Spot(163, Ceiling - 1)] = new Block(BlockKind.Stone);
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(162, Ground)));
            objects.Put(new WorldObject(ItemKind.Hook, new Spot(166, Ceiling - 1)));
            // Behind that stone.
            objects.Put(new WorldObject(ItemKind.Hook, new Spot(164, Ceiling - 1)));
            Connect(3);
            Pc reed = Joined(1);
            Joined(2, 180.7f);
            int pipe = Mobs.Add(new MobState(MobKind.Downpipe, 161, Ground + 1, true)), diver = Mobs.Add(new MobState(MobKind.SiltDiver, 161, Ground - 1, true));
            Mobs.Set(diver, Mobs[diver].Doing(MobAct.Hidden, now));
            foreach ((ThreadEnd end, Refusal why) in new[]
            {
                (ThreadEnd.OnBlock(new Spot(161, Ceiling + 1), CellSide.Bottom), Refusal.NothingThere),
                (ThreadEnd.OnBlock(new Spot(9999, 9999), CellSide.Bottom), Refusal.NothingThere),
                (ThreadEnd.OnBlock(new Spot(160, Ceiling), CellSide.Bottom), Refusal.HoldsNoThread),
                (ThreadEnd.OnBlock(new Spot(163, Ceiling), CellSide.Bottom), Refusal.HoldsNoThread),
                (ThreadEnd.OnBlock(new Spot(166, Ceiling), CellSide.Bottom), Refusal.TooFar),
                (ThreadEnd.OnObject(new Spot(161, Ground)), Refusal.NothingThere),
                (ThreadEnd.OnObject(new Spot(162, Ground)), Refusal.HoldsNoThread),
                (ThreadEnd.OnObject(new Spot(166, Ceiling - 1)), Refusal.TooFar),
                (ThreadEnd.OnObject(new Spot(164, Ceiling - 1)), Refusal.HoldsNoThread),
                (ThreadEnd.OnPlayer(1), Refusal.NothingThere),
                (ThreadEnd.OnPlayer(3), Refusal.NothingThere),
                (ThreadEnd.OnPlayer(9), Refusal.NothingThere),
                (ThreadEnd.OnPlayer(2), Refusal.TooFar),
                (ThreadEnd.OnMob(99), Refusal.NothingThere),
                (ThreadEnd.OnMob(diver), Refusal.NothingThere),
                (ThreadEnd.OnMob(pipe), Refusal.HoldsNoThread),
                (ThreadEnd.OnMob(Moth(170.7f)), Refusal.TooFar)
            })
                HoldsNot(reed, end, why);
            // They say they are where the Host does not see them.
            foreach (ThreadEnd end in new[] { OnCeiling, OnHook, ThreadEnd.OnPlayer(2) })
                HoldsNot(reed, end, Refusal.TooFar, new Body(164.5f, Ground + 0.4f, 0.8f, 0.8f));
        }

        [Test]
        public void WhatIsJustNearEnoughIsHeld()
        {
            ARoomToSwingIn();
            // 5.9 from the middle of the hook, 19.8 from the friend, 9.8 from the Mob.
            objects.Put(new WorldObject(ItemKind.Hook, new Spot(165, Ceiling - 1)));
            // A thread goes through a Platform.
            truth[new Spot(164, Ground + 2)] = new Block(BlockKind.Timber, BlockShape.Platform);
            Pc reed = Joined(1);
            Joined(2, 180.3f);
            Holds(reed, ThreadEnd.OnObject(new Spot(165, Ceiling - 1)));
            Holds(reed, ThreadEnd.OnPlayer(2));
            Holds(reed, ThreadEnd.OnMob(Moth(170.3f)));
        }

        [Test]
        public void ALampPostIsHeldByItsTop()
        {
            objects.Put(new WorldObject(ItemKind.LampPost, OnLampPost.Spot));
            Pc reed = Joined(1);
            // 5.4 from its top and 7.3 from its foot.
            reed.Body = new Body(160.5f, Ground + 7.5f, 0.8f, 0.8f);
            host.See(1, reed.Body);
            Holds(reed, OnLampPost);
        }

        [Test]
        public void ANewThreadEndsTheOldOneEvenIfItIsRefused()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            Holds(reed, OnCeiling);
            Holds(reed, OnHook);
            HoldsNot(reed, ThreadEnd.OnMob(99), Refusal.NothingThere);
            AssertTheSameThreads(wick);

            // More than anybody can press.
            Play(3);
            for (int i = 0; i < 40; i++)
                reed.Guest.Hold(i % 2 == 0 ? OnCeiling : OnHook, reed.Body);
            Play(0.3);
            Assert.AreEqual(Refusal.TooFast, LastAnswer(reed));
            Assert.IsTrue(host.ThreadOf(1).IsNothing);
            AssertTheSameThreads(reed);
            AssertTheSameThreads(wick);
        }

        [Test]
        public void ANoToAnOldThreadDoesNotEndTheNewOne()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1);
            List<ThreadLoss> losses = Losses(reed);
            reed.Guest.Hold(ThreadEnd.OnMob(99), reed.Body);
            Play(0.1);
            reed.Guest.Hold(OnCeiling, reed.Body);
            // The end of the first comes while the second is on its way.
            Play(0.1);
            reed.Guest.LetGo(reed.Body);
            reed.Guest.Hold(OnHook, reed.Body);
            Play(1);
            Assert.IsEmpty(losses);
            Assert.AreEqual(OnHook, reed.Guest.Held);
            AssertTheSameThreads(reed);
        }

        [Test]
        public void LettingGoIsNeverTooFast()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            Holds(reed, ThreadEnd.OnPlayer(2));
            for (int i = 0; i < 40; i++)
            {
                reed.Guest.SortBag(reed.Body);
                wick.Guest.SortBag(wick.Body);
            }
            reed.Guest.LetGo(reed.Body);
            Play(0.3);
            Assert.AreEqual(Refusal.None, LastAnswer(reed));
            Assert.IsTrue(host.ThreadOf(1).IsNothing);

            Play(3);
            Holds(reed, ThreadEnd.OnPlayer(2));
            for (int i = 0; i < 40; i++)
                wick.Guest.SortBag(wick.Body);
            wick.Guest.ShakeOff(wick.Body);
            Play(0.3);
            Assert.AreEqual(Refusal.None, LastAnswer(wick));
            Assert.IsTrue(host.ThreadOf(1).IsNothing);
        }

        [Test]
        public void LettingGoAndShakingOffTakeNothingFromWhatElseMayBeAsked()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            Holds(reed, ThreadEnd.OnPlayer(2));
            Play(2);
            // Nobody has told their PC yet that it is over, so each jump says it again.
            for (int i = 0; i < 40; i++)
                wick.Guest.ShakeOff(wick.Body);
            wick.Guest.SortBag(wick.Body);
            Play(0.3);
            Assert.AreEqual(Refusal.None, LastAnswer(wick));
        }

        [Test]
        public void AThreadEndsWithWhatItIsTiedTo()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            List<ThreadLoss> losses = Losses(reed);
            int moth = Moth(161), diver = Mobs.Add(new MobState(MobKind.SiltDiver, 161, Ground + 0.5f, true));
            foreach ((ThreadEnd end, Action goes) in new (ThreadEnd, Action)[]
            {
                (OnCeiling, () => Assert.AreEqual(Refusal.None, wick.Guest.Dig(OnCeiling.Spot, wick.Body))),
                (OnHook, () => Assert.AreEqual(Refusal.None, wick.Guest.TakeObject(OnHook.Spot, wick.Body))),
                (ThreadEnd.OnMob(moth), () => host.MobTakenAway(moth)),
                (ThreadEnd.OnMob(diver), () => Mobs.Set(diver, Mobs[diver].Doing(MobAct.Hidden, now))),
                (ThreadEnd.OnPlayer(2), () => Leave(wick))
            })
            {
                losses.Clear();
                Holds(reed, end);
                Play(1);
                Assert.IsEmpty(losses, "it stays while that is there");
                goes();
                Play(0.4);
                CollectionAssert.AreEqual(new[] { ThreadLoss.Ended }, losses, end.ToString());
                Assert.IsTrue(host.ThreadOf(1).IsNothing, end.ToString());
                foreach (Pc pc in pcs)
                    AssertTheSameThreads(pc);
            }
        }

        [Test]
        public void AThreadOnAMobEndsBeforeTheMobIsGone()
        {
            Pc reed = Joined(1);
            int moth = Moth(161), diver = Mobs.Add(new MobState(MobKind.SiltDiver, 161, Ground + 0.5f, true));
            foreach ((int mob, Action goes) in new (int, Action)[]
            {
                (moth, () => host.MobTakenAway(moth)), (diver, () => Mobs.Set(diver, Mobs[diver].Doing(MobAct.Hidden, now)))
            })
            {
                Holds(reed, ThreadEnd.OnMob(mob));
                Mobs.Set(mob, Mobs[mob].Doing(MobAct.Warns, now));
                Assert.IsFalse(host.ThreadOf(1).IsNothing, "whatever else it does");
                int sent = reed.ToGuest.Sent.Count;
                goes();
                Assert.IsTrue(host.ThreadOf(1).IsNothing, "at once, for whoever comes in now");
                Assert.AreEqual(79, reed.ToGuest.Sent[sent][0], "the thread first, then the news of the Mob");
                Assert.AreEqual(2, reed.ToGuest.Sent.Count - sent);
            }
        }

        [Test]
        public void WhoLeavesTakesTheirThreadWithThem()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            Holds(reed, OnCeiling);
            Leave(reed);
            Play(0.3);
            Assert.IsEmpty(wick.Guest.Threads);
            Pc again = Joined(1, character: NewCharacter("Tallow"));
            AssertTheSameThreads(again);
            Holds(again, OnCeiling);
        }

        [Test]
        public void WhoComesInWhileOthersSwingSeesTheirThreads()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            Holds(reed, OnCeiling);
            Holds(wick, ThreadEnd.OnPlayer(1));
            Pc late = Joined(3), here = JoinedHere(4, 162.5f, With());
            Assert.AreEqual(2, late.Guest.Threads.Count);
            AssertTheSameThreads(late);
            AssertTheSameThreads(here);
        }

        // ---- Friends

        [Test]
        public void TwoWhoHoldEachOtherAtOnceEndWithOneThread()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            for (int i = 0; i < 20; i++)
            {
                reed.Guest.Hold(ThreadEnd.OnPlayer(2), reed.Body);
                wick.Guest.Hold(ThreadEnd.OnPlayer(1), wick.Body);
                Play(0.4);
                Assert.AreEqual(1, new[] { 1, 2 }.Count(player => !host.ThreadOf(player).IsNothing));
                AssertTheSameThreads(reed);
                AssertTheSameThreads(wick);
                reed.Guest.LetGo(reed.Body);
                wick.Guest.LetGo(wick.Body);
                Play(1);
            }
        }

        [Test]
        public void NoRingOfFriendsButAChain()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1), wick = Joined(2, 163.5f), glim = Joined(3, 162.5f), tallow = Joined(4, 161.5f);
            Holds(reed, ThreadEnd.OnPlayer(2));
            Holds(wick, ThreadEnd.OnPlayer(3));
            HoldsNot(glim, ThreadEnd.OnPlayer(1), Refusal.HoldsNoThread);
            Holds(tallow, ThreadEnd.OnPlayer(1));
            Holds(glim, OnCeiling);
            Assert.AreEqual(4, new[] { 1, 2, 3, 4 }.Count(player => !host.ThreadOf(player).IsNothing));
        }

        [Test]
        public void AfterAnyEndingAFriendIsFreeForHalfASecond()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1), wick = Joined(2, 163.5f), glim = Joined(3, 162.5f);
            foreach (Action ends in new Action[]
            {
                () => reed.Guest.LetGo(reed.Body), () => wick.Guest.ShakeOff(wick.Body), () => host.EndThreads(2), () => host.EndThreads(1),
                () => reed.Guest.Hold(OnCeiling, reed.Body)
            })
            {
                Holds(reed, ThreadEnd.OnPlayer(2));
                ends();
                Play(0.2);
                // By nobody.
                HoldsNot(glim, ThreadEnd.OnPlayer(2), Refusal.NotYet);
                Play(0.2);
                Holds(glim, ThreadEnd.OnPlayer(2));
                glim.Guest.LetGo(glim.Body);
                Play(1);
            }
        }

        [Test]
        public void ATapPullsAFriendAndEndsTheThreadsThatJoinThem()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1), wick = Joined(2, 163.5f), here = JoinedHere(3, 162.5f, With());
            var pulled = new List<(int Seen, ThreadEnd End, int By)>();
            host.Pulled += (end, by) => pulled.Add((0, end, by));
            foreach (Pc pc in pcs)
                pc.Guest.Pulled += (end, by) => pulled.Add((pc.Player, end, by));
            List<ThreadLoss> reeds = Losses(reed), wicks = Losses(wick);
            Holds(reed, ThreadEnd.OnPlayer(2));
            Assert.AreEqual(Refusal.None, reed.Guest.Pull(ThreadEnd.OnPlayer(2), reed.Body));
            Assert.IsTrue(reed.Guest.Held.IsNothing, "at once");
            Play(0.3);
            CollectionAssert.AreEquivalent(new[] { 0, 1, 2, 3 }.Select(seen => (seen, ThreadEnd.OnPlayer(2), 1)), pulled);
            Assert.IsTrue(host.ThreadOf(1).IsNothing);
            Assert.IsEmpty(reeds);

            // While it lasts and half a second longer nobody pulls or holds them.
            reed.Guest.Pull(ThreadEnd.OnPlayer(2), reed.Body);
            Play(0.3);
            Assert.AreEqual(Refusal.NotYet, LastAnswer(reed));
            HoldsNot(reed, ThreadEnd.OnPlayer(2), Refusal.NotYet);
            Assert.AreEqual(4, pulled.Count);
            Play(0.5);

            // Wick hangs from Reed, and Reed pulls them up.
            Holds(wick, ThreadEnd.OnPlayer(1));
            reed.Guest.Pull(ThreadEnd.OnPlayer(2), reed.Body);
            Play(0.3);
            Assert.AreEqual(8, pulled.Count);
            CollectionAssert.AreEqual(new[] { ThreadLoss.Ended }, wicks);
            foreach (Pc pc in pcs)
                AssertTheSameThreads(pc);
        }

        [Test]
        public void OfTwoWhoPullEachOtherAtOnceOnlyTheFirstDoes()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            int pulls = 0;
            host.Pulled += (end, by) => pulls++;
            for (int i = 1; i <= 10; i++)
            {
                reed.Guest.Pull(ThreadEnd.OnPlayer(2), reed.Body);
                wick.Guest.Pull(ThreadEnd.OnPlayer(1), wick.Body);
                Play(0.4);
                Assert.AreEqual(i, pulls);
                CollectionAssert.AreEquivalent(new[] { Refusal.None, Refusal.NotYet }, new[] { LastAnswer(reed), LastAnswer(wick) });
                Play(1.6);
            }
        }

        [Test]
        public void WhoIsPulledPullsNobodyUntilItIsOver()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            Joined(3, 162.5f);
            int moth = Moth(161);
            reed.Guest.Pull(ThreadEnd.OnPlayer(2), reed.Body);
            Play(0.2);
            foreach (ThreadEnd end in new[] { ThreadEnd.OnPlayer(3), ThreadEnd.OnMob(moth) })
            {
                wick.Guest.Pull(end, wick.Body);
                Play(0.2);
                Assert.AreEqual(Refusal.NotYet, LastAnswer(wick), end.ToString());
            }
            wick.Guest.ShakeOff(wick.Body);
            wick.Guest.Pull(ThreadEnd.OnPlayer(3), wick.Body);
            Play(0.2);
            Assert.AreEqual(Refusal.None, LastAnswer(wick));
        }

        [Test]
        public void ARefusedPullIsALettingGoToo()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            Connect(3);
            Joined(4, 180.7f);
            foreach ((ThreadEnd end, Refusal why, Body from) in new[]
            {
                (ThreadEnd.OnPlayer(1), Refusal.NothingThere, reed.Body), (ThreadEnd.OnPlayer(3), Refusal.NothingThere, reed.Body),
                (ThreadEnd.OnPlayer(4), Refusal.TooFar, reed.Body), (ThreadEnd.OnMob(99), Refusal.NothingThere, reed.Body),
                (ThreadEnd.OnPlayer(2), Refusal.TooFar, new Body(164.5f, Ground + 0.4f, 0.8f, 0.8f))
            })
            {
                Holds(reed, OnCeiling);
                reed.Guest.Pull(end, from);
                Play(0.3);
                Assert.AreEqual(why, LastAnswer(reed), end.ToString());
                Assert.IsTrue(host.ThreadOf(1).IsNothing);
                AssertTheSameThreads(wick);
            }
            Play(3);
            Holds(reed, OnCeiling);
            for (int i = 0; i < 40; i++)
                reed.Guest.SortBag(reed.Body);
            reed.Guest.Pull(ThreadEnd.OnPlayer(2), reed.Body);
            Play(0.3);
            Assert.AreEqual(Refusal.TooFast, LastAnswer(reed));
            Assert.IsTrue(host.ThreadOf(1).IsNothing);
        }

        [Test]
        public void AFriendShakesOffWhoeverHoldsThem()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f), glim = Joined(3, 162.5f);
            Holds(reed, ThreadEnd.OnPlayer(2));
            Holds(glim, ThreadEnd.OnPlayer(2));
            CollectionAssert.AreEquivalent(new[] { 1, 3 }, host.HoldersOf(ThreadEnd.OnPlayer(2)));
            List<ThreadLoss> reeds = Losses(reed), glims = Losses(glim);
            wick.Guest.ShakeOff(wick.Body);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { ThreadLoss.Ended }, reeds);
            CollectionAssert.AreEqual(new[] { ThreadLoss.Ended }, glims);
            AssertTheSameThreads(wick);
            int sent = wick.ToHost.Sent.Count;
            wick.Guest.ShakeOff(wick.Body);
            reed.Guest.ShakeOff(reed.Body);
            Assert.AreEqual(sent, wick.ToHost.Sent.Count, "nobody holds them");
        }

        [Test]
        public void APullIsOverWhenTheFriendSaysSoAndTheirFreeTimeBeginsThen()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f), glim = Joined(3, 162.5f);
            var over = new List<(int, int)>();
            foreach (Pc pc in pcs)
                pc.Guest.PullOver += player => over.Add((pc.Player, player));

            // Broken off early: free sooner than a whole pull would leave them.
            reed.Guest.Pull(ThreadEnd.OnPlayer(2), reed.Body);
            Play(0.26);
            wick.Guest.ShakeOff(wick.Body);
            int sent = wick.ToHost.Sent.Count;
            wick.Guest.ShakeOff(wick.Body);
            Assert.AreEqual(sent, wick.ToHost.Sent.Count, "once is enough");
            Play(0.3);
            CollectionAssert.AreEquivalent(new[] { (1, 2), (2, 2), (3, 2) }, over);
            Play(0.36);
            Holds(reed, ThreadEnd.OnPlayer(2));
            reed.Guest.LetGo(reed.Body);
            Play(1);

            // It lasted its whole time, and that is told a little late.
            reed.Guest.Pull(ThreadEnd.OnPlayer(2), reed.Body);
            Play(0.66);
            wick.Guest.ShakeOff(wick.Body);
            Play(0.44);
            HoldsNot(reed, ThreadEnd.OnPlayer(2), Refusal.NotYet);
            Assert.AreEqual(6, over.Count);

            // Nobody pulled them for long: there is nothing to end.
            Play(3);
            reed.Guest.Pull(ThreadEnd.OnPlayer(2), reed.Body);
            Play(2);
            wick.Guest.ShakeOff(wick.Body);
            Play(0.2);
            Assert.AreEqual(6, over.Count);
            Holds(reed, ThreadEnd.OnPlayer(2));
        }

        [Test]
        public void WhoFallsOrStartsAgainHoldsNobodyAndIsHeldByNobody()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1), wick = Joined(2, 163.5f), glim = Joined(3, 162.5f);
            Holds(reed, OnCeiling);
            Holds(wick, ThreadEnd.OnPlayer(1));
            Holds(glim, OnHook);
            host.EndThreads(1);
            host.EndThreads(9);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { 3 }, glim.Guest.Threads.Keys);
            foreach (Pc pc in pcs)
                AssertTheSameThreads(pc);
        }

        [Test]
        public void WhoeverLetsGoOfAPulledFriendDoesNotMakeThemFreeSooner()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f), glim = Joined(3, 162.5f);
            Holds(glim, ThreadEnd.OnPlayer(2));
            reed.Guest.Pull(ThreadEnd.OnPlayer(2), reed.Body);
            glim.Guest.LetGo(glim.Body);
            Play(0.7);
            HoldsNot(reed, ThreadEnd.OnPlayer(2), Refusal.NotYet);
            // Nobody else was pulled.
            int sent = glim.ToHost.Sent.Count;
            glim.Guest.ShakeOff(glim.Body);
            Assert.AreEqual(sent, glim.ToHost.Sent.Count);
        }

        [Test]
        public void NobodyLosesTheirThreadByTheEndOfAnothers()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            // The first request of each, so both have the same number.
            Holds(reed, OnCeiling);
            Holds(wick, OnHook);
            List<ThreadLoss> losses = Losses(reed);
            wick.Guest.LetGo(wick.Body);
            Play(0.3);
            Assert.IsEmpty(losses);
            AssertTheSameThreads(reed);
        }

        // ---- Mobs

        [TestCase(MobAct.Strikes)]
        [TestCase(MobAct.Slides)]
        [TestCase(MobAct.Noose)]
        [TestCase(MobAct.Tight)]
        public void AMobIsPulledOnceInTwoSecondsWhoeverPullsAndNotInItsAttack(MobAct attack)
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            int moth = Moth(161), other = Moth(162);
            var pulled = new List<(ThreadEnd, int)>();
            host.Pulled += (end, by) => pulled.Add((end, by));
            int seen = 0;
            wick.Guest.Pulled += (end, by) => seen++;
            Mobs.Set(moth, Mobs[moth].Doing(attack, now));
            Pulls(reed, moth, Refusal.NotYet);
            Mobs.Set(moth, Mobs[moth].Doing(MobAct.Warns, now));
            // The one that did nothing does not count.
            Pulls(reed, moth, Refusal.None);
            Pulls(wick, moth, Refusal.NotYet);
            Pulls(wick, other, Refusal.None);
            Play(1);
            Pulls(wick, moth, Refusal.NotYet);
            Play(0.3);
            Pulls(wick, moth, Refusal.None);
            CollectionAssert.AreEqual(new[] { (ThreadEnd.OnMob(moth), 1), (ThreadEnd.OnMob(other), 2), (ThreadEnd.OnMob(moth), 2) }, pulled);
            Assert.AreEqual(3, seen);
            Pulls(reed, Mobs.Add(new MobState(MobKind.Downpipe, 161, Ground + 1, true)), Refusal.HoldsNoThread);

            void Pulls(Pc pc, int mob, Refusal answer)
            {
                Assert.AreEqual(Refusal.None, pc.Guest.Pull(ThreadEnd.OnMob(mob), pc.Body));
                Play(0.3);
                Assert.AreEqual(answer, LastAnswer(pc));
            }
        }

        [Test]
        public void TwoMayHoldTheSameMob()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            ThreadEnd moth = ThreadEnd.OnMob(Moth(161));
            Holds(reed, moth);
            Holds(wick, moth);
            CollectionAssert.AreEquivalent(new[] { 1, 2 }, host.HoldersOf(moth));
            reed.Guest.LetGo(reed.Body);
            Play(0.2);
            // A Mob needs no free time.
            Holds(reed, moth);
        }

        [Test]
        public void ACutThreadTakesHoldOfNothingForASecond()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            host.CutThread(1);
            host.CutThread(9);
            Holds(reed, OnCeiling);
            List<ThreadLoss> losses = Losses(reed);
            host.CutThread(1);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { ThreadLoss.Cut }, losses);
            AssertTheSameThreads(wick);
            HoldsNot(reed, OnHook, Refusal.NotYet);
            reed.Guest.Pull(ThreadEnd.OnPlayer(2), reed.Body);
            Play(0.3);
            Assert.AreEqual(Refusal.NotYet, LastAnswer(reed));
            Holds(wick, OnHook);
            Holds(reed, OnHook);
        }

        [Test]
        public void ACutIsKnownAsOneThoughTheyTookHoldOfAnotherMeanwhile()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1);
            Holds(reed, OnCeiling);
            List<ThreadLoss> losses = Losses(reed);
            host.CutThread(1);
            reed.Guest.Hold(OnHook, reed.Body);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { ThreadLoss.Cut }, losses);
            AssertTheSameThreads(reed);
            HoldsNot(reed, OnHook, Refusal.NotYet);

            // Their line stands still until they may hold again: so it holds, and the cut is forgotten.
            Play(2);
            Holds(reed, OnCeiling);
            losses.Clear();
            host.CutThread(1);
            reed.ToHost.StandStillUntil(now + 1.1);
            reed.Guest.Hold(OnHook, reed.Body);
            Play(1.4);
            Assert.IsEmpty(losses);
            AssertTheSameThreads(reed);
            Assert.AreEqual(OnHook, reed.Guest.Held);
            HoldsNot(reed, ThreadEnd.OnMob(99), Refusal.NothingThere);

            // They let go before they heard of it: what is refused later has nothing to do with the cut.
            Play(2);
            Holds(reed, OnCeiling);
            host.CutThread(1);
            reed.Guest.Hold(OnHook, reed.Body);
            Play(0.1);
            reed.Guest.LetGo(reed.Body);
            Play(0.3);
            HoldsNot(reed, OnHook, Refusal.NotYet);
            Play(2);
            Holds(reed, OnCeiling);
            host.CutThread(1);
            reed.Guest.LetGo(reed.Body);
            Play(0.3);
            HoldsNot(reed, OnHook, Refusal.NotYet);
        }

        // ---- What cannot be

        [Test]
        public void NothingIsAskedThatCannotBe()
        {
            Pc reed = Connect(1);
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.Hold(OnCeiling, reed.Body));
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.Pull(ThreadEnd.OnPlayer(0), reed.Body));
            reed.Guest.LetGo(reed.Body);
            reed.Guest.ShakeOff(reed.Body);
            Assert.IsEmpty(reed.ToHost.Sent);
            reed.Guest.Join();
            Play(5);
            int sent = reed.ToHost.Sent.Count;
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.Hold(default, reed.Body));
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.Pull(OnCeiling, reed.Body));
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.Pull(default, reed.Body));
            reed.Guest.LetGo(reed.Body);
            Assert.AreEqual(sent, reed.ToHost.Sent.Count);
        }

        [Test]
        public void ARequestAboutThreadsIsReadWholeOrNotAtAll()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            int moth = Moth(161), pulls = 0;
            host.Pulled += (end, by) => pulls++;
            Holds(wick, ThreadEnd.OnPlayer(1));
            int before = reed.ToHost.Sent.Count;
            foreach (ThreadEnd end in new[] { OnCeiling, OnHook, ThreadEnd.OnMob(moth) })
                reed.Guest.Hold(end, reed.Body);
            reed.Guest.LetGo(reed.Body);
            reed.Guest.ShakeOff(reed.Body);
            reed.Guest.Pull(ThreadEnd.OnMob(moth), reed.Body);
            List<byte[]> requests = reed.ToHost.Sent.Skip(before).ToList();
            reed.ToHost.Cut();
            Assert.AreEqual(4, requests.Select(request => request[0]).Distinct().Count());
            foreach (byte[] request in requests)
            {
                int answers = reed.ToGuest.Sent.Count;
                for (int length = 0; length < request.Length; length++)
                    host.Hear(1, request.Take(length).ToArray());
                host.Hear(1, request.Append((byte)0).ToArray());
                // Tied to nothing, or to what this game does not know.
                if (request[0] == 19 || request[0] == 21)
                    foreach (byte to in new byte[] { 0, (byte)(ThreadTo.CamelHead + 1), 255 })
                    {
                        var wrong = (byte[])request.Clone();
                        wrong[15] = to;
                        host.Hear(1, wrong);
                        host.Hear(1, wrong.Take(16).ToArray());
                    }
                Assert.AreEqual(answers, reed.ToGuest.Sent.Count, $"kind {request[0]}");
                host.Hear(1, request);
                Assert.Greater(reed.ToGuest.Sent.Count, answers, $"kind {request[0]}, whole");
            }
            Assert.AreEqual(1, pulls);
            Assert.IsTrue(host.ThreadOf(2).IsNothing, "shaken off");

            // A side that no Block has, and a pull at a Block.
            byte[] block = requests[0].ToArray(), pull = requests[0].ToArray();
            int sent = reed.ToGuest.Sent.Count;
            NextNumber(block);
            NextNumber(pull);
            block[20] = 5;
            pull[0] = 21;
            host.Hear(1, block);
            host.Hear(1, pull);
            Assert.AreEqual(sent, reed.ToGuest.Sent.Count);
            block[20] = 2;
            host.Hear(1, block);
            Assert.AreEqual(OnCeiling, host.ThreadOf(1), "with nothing wrong it is heard");

            void NextNumber(byte[] request) => BitConverter.GetBytes(99_999).CopyTo(request, 3);
        }

        [Test]
        public void ADamagedMessageAboutThreadsChangesNothing()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            Holds(wick, OnHook);
            Holds(wick, ThreadEnd.OnPlayer(1));
            wick.Guest.Pull(ThreadEnd.OnPlayer(1), wick.Body);
            Play(0.3);
            reed.Guest.ShakeOff(reed.Body);
            Play(0.3);
            Holds(reed, OnCeiling);
            List<byte[]> about = reed.ToGuest.Sent.Where(message => message[0] >= 79 && message[0] <= 81).ToList();
            Assert.AreEqual(3, about.Select(message => message[0]).Distinct().Count());
            int heard = 0;
            reed.Guest.ThreadLost += why => heard++;
            reed.Guest.Pulled += (end, by) => heard++;
            reed.Guest.PullOver += player => heard++;
            foreach (byte[] message in about)
            {
                for (int length = 1; length < message.Length; length++)
                    reed.Guest.Hear(message.Take(length).ToArray());
                reed.Guest.Hear(message.Append((byte)0).ToArray());
            }
            // Pulled is nothing, a Block, or a part of a boss.
            reed.Guest.Hear(new byte[] { 80, 6, 2, 0, 0, 0, 4, 1, 0, 0, 0 });
            reed.Guest.Hear(new byte[] { 80, 0, 1, 0, 0, 0 });
            reed.Guest.Hear(new byte[] { 80, 1, 161, 0, 154, 0, 2, 1, 0, 0, 0 });
            // Their own thread, tied to what this game does not know: that is no ending.
            byte[] unknown = about.Last(message => message[0] == 79).Take(11).ToArray();
            (unknown[9], unknown[10]) = ((byte)(ThreadTo.CamelHead + 1), 0);
            reed.Guest.Hear(unknown);
            // A no to a request that nobody holds by.
            reed.Guest.Hear(new byte[] { 71, 0, 0, 0, 0, 1 });
            Assert.AreEqual(0, heard);
            AssertTheSameThreads(reed);

            reed.Guest.LetGo(reed.Body);
            Play(0.3);
            reed.Guest.Hear(new byte[] { 71, 0, 0, 0, 0, 1 });
            Assert.AreEqual(0, heard, "who holds nothing loses nothing");
        }

        [Test]
        public void EverybodySeesTheSameThreadsInTheEndHoweverTheySwing([Range(1, 8)] int seed)
        {
            ARoomToSwingIn();
            var random = new Random(seed);
            var here = new List<Pc>();
            for (int player = 1; player <= 3; player++)
            {
                here.Add(Connect(player, 158.5f + player, With(), seed));
                here.Last().Guest.Join();
            }
            here.Add(JoinedHere(4, 162.5f, With()));
            var held = new HashSet<ThreadTo>();
            var losses = new HashSet<ThreadLoss>();
            foreach (Pc pc in here)
                pc.Guest.ThreadLost += why => losses.Add(why);
            int pulls = 0;
            host.Pulled += (end, by) => pulls++;
            for (int tick = 0; tick < 1500; tick++)
            {
                PlayATick();
                for (int player = 1; player <= 4; player++)
                {
                    held.Add(host.ThreadOf(player).To);
                    AssertNoRing(player);
                }
                if (Mobs.Ids.Count() < 3)
                    Moth(157 + random.Next(8));
                foreach (Pc pc in here)
                {
                    if (random.Next(10) == 0)
                        pc.Body = new Body(Math.Clamp(pc.Body.X + random.Next(-1, 2) * 0.4f, 156, 166), pc.Body.Y, 0.8f, 0.8f);
                    host.See(pc.Player, pc.Body);
                    switch (random.Next(60))
                    {
                        case 0: case 1: case 2: pc.Guest.Hold(AnEnd(), pc.Body); break;
                        case 3: pc.Guest.LetGo(pc.Body); break;
                        case 4: pc.Guest.Pull(random.Next(2) == 0 ? ThreadEnd.OnPlayer(1 + random.Next(4)) : ThreadEnd.OnMob(Mobs.Ids.First()), pc.Body); break;
                        case 5: pc.Guest.ShakeOff(pc.Body); break;
                    }
                }
                if (random.Next(20) == 0)
                {
                    var spot = new Spot(156 + random.Next(11), Ceiling);
                    truth[spot] = truth[spot].Kind == BlockKind.None ? new Block(BlockKind.Stone) : default;
                    host.Changed(spot);
                }
                if (random.Next(100) == 0)
                    host.MobTakenAway(Mobs.Ids.First());
                if (random.Next(100) == 0)
                    host.CutThread(1 + random.Next(4));
                if (random.Next(200) == 0)
                    host.EndThreads(1 + random.Next(4));
                if (random.Next(300) == 0)
                {
                    int who = random.Next(3);
                    Pc gone = here[who];
                    Leave(gone);
                    here[who] = Connect(gone.Player, gone.Body.X, With(), seed + tick);
                    here[who].Guest.Join();
                }
            }
            Play(5);
            foreach (Pc pc in here)
                Assert.AreEqual(Refusal.None, pc.Guest.Hold(AnEnd(), pc.Body));
            Play(1);

            Assert.AreEqual(5, held.Count, "otherwise it was too tame");
            Assert.AreEqual(3, losses.Count, "otherwise it was too tame");
            Assert.Greater(pulls, 5, "otherwise it was too tame");
            foreach (Pc pc in here)
                AssertTheSameThreads(pc);

            ThreadEnd AnEnd() => random.Next(5) switch
            {
                0 => ThreadEnd.OnBlock(new Spot(156 + random.Next(11), Ceiling), CellSide.Bottom),
                1 => OnHook,
                2 => ThreadEnd.OnObject(new Spot(OnLampPost.Spot.X, Ground + random.Next(3))),
                3 => ThreadEnd.OnPlayer(1 + random.Next(4)),
                _ => ThreadEnd.OnMob(Mobs.Ids.First())
            };

            void AssertNoRing(int player)
            {
                int steps = 0;
                for (ThreadEnd next = host.ThreadOf(player); next.To == ThreadTo.Player; next = host.ThreadOf(next.Id))
                    Assert.Less(steps++, 4, "a ring");
            }
        }
    }
}
