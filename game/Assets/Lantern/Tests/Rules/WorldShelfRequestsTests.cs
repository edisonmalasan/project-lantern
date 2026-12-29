using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // 3I.1, proofs 9 and 10. The Shelf stands across a Chunk boundary.
    public sealed partial class WorldMessagesTests
    {
        private static int RestBatch => RecipeFor(ItemKind.RestPotion);
        private static Shelf SeenShelf(Pc pc) => pc.Guest.Objects[ShelfAt].Shelf;

        private Pc ByShelf(bool here = false, int batches = 1)
        {
            objects.Put(new WorldObject(ItemKind.BrewingShelf, ShelfAt));
            Pc pc = AtTheShelf(here, batches == 0 ? Array.Empty<Stack>() : ForBatches(batches));
            HasLight(pc, 2);
            Play(1);
            return pc;
        }

        private static Refusal PressShelf(Pc pc, int action, Body body) => action switch
        {
            1 => pc.Guest.StartBatch(ShelfAt, RestBatch, body),
            2 => pc.Guest.FinishBatch(ShelfAt, body),
            3 => pc.Guest.TakeBottles(ShelfAt, body),
            _ => pc.Guest.TakeObject(new Spot(ShelfAt.X + 1, Ground), body)
        };

        private void BeforePress(Pc pc, int action)
        {
            if (action == 2 || action == 3)
                Brews(pc);
            if (action == 3)
                host.FinishesBatch(1, ShelfAt);
            Play(1);
        }

        [Test]
        public void ShelfPressUsesBothEndsAndBothPositions([Values] bool here, [Values(1, 2, 3, 4)] int action)
        {
            Pc pc = ByShelf(here);
            BeforePress(pc, action);
            var why = Refusal.None;
            pc.Guest.HostRefused += refusal => why = refusal;
            Body At(float x) => new Body(x, Ground + 0.5f, 0.8f, 0.8f);
            void Ask(float latest, float reported, Refusal expected)
            {
                why = Refusal.None;
                host.See(1, At(latest));
                Assert.AreEqual(Refusal.None, PressShelf(pc, action, At(reported)));
                Assert.AreEqual(!here, pc.Guest.ShelfPending);
                Play(1);
                Assert.IsFalse(pc.Guest.ShelfPending);
                Assert.AreEqual(expected, why, $"{latest}, {reported}");
            }
            Ask(165.5f, 165.51f, Refusal.TooFar);
            Ask(165.51f, 165.5f, Refusal.TooFar);
            Ask(165.5f, 154.5f, Refusal.TooFar);
            Ask(165.5f, 165.5f, Refusal.None);
            if (action == 1)
                Assert.IsNotNull(ShelfThere.Brews);
            if (action == 2)
                Assert.AreEqual(2, ShelfThere.Waiting.Count);
            if (action == 3)
                Assert.AreEqual(2, HostsBag(pc).CountOf(ItemKind.RestPotion));
            if (action == 4)
                Assert.IsNull(objects[ShelfAt]);
            AssertTheSame(pc);
        }

        [Test]
        public void ShelfPressCannotBeCarriedOutAfterWalkingAwayOrFalling([Values] bool here, [Values(1, 2, 3, 4)] int action, [Values] bool falls)
        {
            Pc pc = ByShelf(here);
            BeforePress(pc, action);
            int number = ShelfThere.Number;
            var why = Refusal.None;
            pc.Guest.HostRefused += refusal => why = refusal;
            if (!here)
                PressShelf(pc, action, pc.Body);
            if (falls)
                Assert.IsTrue(host.Hurt(1, 200, HurtFrom.NoArmourHelps));
            else
                Move(pc, 166);
            if (here)
                PressShelf(pc, action, new Body(160.5f, Ground + 0.4f, 0.8f, 0.8f));
            Play(1);
            Assert.AreEqual(falls ? Refusal.TooFast : Refusal.TooFar, why);
            Assert.AreEqual(number, ShelfThere.Number);
            Assert.IsNull(pc.Guest.ShelfInReach(ShelfAt, pc.Body));
            Assert.AreEqual(action == 3 ? 2 : 0, ShelfThere.Waiting.Count);
            Assert.AreEqual(action == 2, ShelfThere.Brews != null);
        }

        [Test]
        public void ShelfPressOnlySpendsOnTheShelfItSaw([Values(2, 4)] int action, [Values] bool replace)
        {
            Pc pc = ByShelf();
            Brews(pc);
            Play(1);
            int first = ShelfThere.Number;
            PressShelf(pc, action, pc.Body);
            BreakFloor();
            if (replace)
            {
                truth[UnderItsLeft] = new Block(BlockKind.Stone);
                objects.Put(new WorldObject(ItemKind.BrewingShelf, ShelfAt));
                Assert.AreNotEqual(first, ShelfThere.Number);
                host.ObjectsChanged(Chunk.Of(ShelfAt));
            }
            Play(1);
            Assert.AreEqual(replace ? Refusal.Changed : Refusal.NothingThere, LastAnswer(pc));
            Assert.AreEqual(2, Life(1).Light);
            Assert.AreEqual(replace, objects[ShelfAt] != null);

            void BreakFloor()
            {
                truth[UnderItsLeft] = default;
                objects.LetGo(UnderItsLeft, loose);
                host.ObjectsChanged(Chunk.Of(ShelfAt));
            }
        }

        [Test]
        public void ShelfPressIsReadToTheEndBeforeItsNumberCounts([Values(1, 2, 3, 4)] int action)
        {
            Pc pc = ByShelf();
            BeforePress(pc, action);
            PressShelf(pc, action, pc.Body);
            byte[] request = pc.ToHost.Sent.Last();
            Assert.AreEqual(action == 4 ? 6 : 208, request[0]);
            int replies = pc.ToGuest.Sent.Count(b => b[0] == 71);
            void Send(int at, byte[] bytes)
            {
                byte[] wrong = request.ToArray();
                bytes.CopyTo(wrong, at);
                host.Hear(1, wrong);
            }
            for (int i = 1; i < request.Length; i++)
                host.Hear(1, request.Take(i).ToArray());
            host.Hear(1, request.Append((byte)0).ToArray());
            Send(1, BitConverter.GetBytes((ushort)(BitConverter.ToUInt16(request, 1) + 1)));
            Send(7, BitConverter.GetBytes(float.NaN));
            Send(11, BitConverter.GetBytes(float.PositiveInfinity));
            if (action != 4)
                Send(23, new byte[] { 99 });
            Assert.AreEqual(replies, pc.ToGuest.Sent.Count(b => b[0] == 71));
            host.Hear(1, request);
            Play(1); // the original request arrives as a duplicate
            Assert.AreEqual(replies + 1, pc.ToGuest.Sent.Count(b => b[0] == 71));
            Assert.AreEqual(Refusal.None, LastAnswer(pc));
            Assert.IsFalse(pc.Guest.ShelfPending);
        }

        [Test]
        public void ShelfPressRefusesMissingSuppliesWrongRecipeAndAnEmptyHand()
        {
            Pc pc = ByShelf(false, 0);
            pc.Guest.StartBatch(ShelfAt, RestBatch, pc.Body);
            Play(1);
            Assert.AreEqual(Refusal.Changed, LastAnswer(pc));
            pc.Guest.StartBatch(ShelfAt, 0, pc.Body);
            Play(1);
            Assert.AreEqual(Refusal.Changed, LastAnswer(pc));
            pc.Guest.TakeBottles(ShelfAt, pc.Body);
            Play(1);
            Assert.AreEqual(Refusal.Changed, LastAnswer(pc));
            Assert.IsTrue(ShelfThere.IsEmpty);
        }

        [Test]
        public void ShelfPressCannotPayTwiceOrClearANewerPress()
        {
            Pc pc = ByShelf(false, 2);
            int empty = SeenShelf(pc).Number;
            Assert.Greater(empty, 0);
            pc.Guest.StartBatch(ShelfAt, RestBatch, pc.Body);
            Assert.AreNotEqual(Refusal.None, pc.Guest.StartBatch(ShelfAt, RestBatch, pc.Body));
            Assert.IsTrue(SeenShelf(pc).IsEmpty);
            Play(1);
            int batch = SeenShelf(pc).Number;
            Assert.AreNotEqual(empty, batch);
            byte[] answer = pc.ToGuest.Sent.Last(b => b[0] == 71);
            pc.Guest.FinishBatch(ShelfAt, pc.Body);
            pc.Guest.Hear(answer);
            Assert.IsTrue(pc.Guest.ShelfPending);
            Play(1);
            Assert.AreEqual((batch, 2), (SeenShelf(pc).Number, SeenShelf(pc).Waiting.Count));
            pc.Guest.TakeBottles(ShelfAt, pc.Body);
            Play(1);
            Assert.AreEqual(batch, SeenShelf(pc).Number);
            Assert.AreEqual((2, 2), (HostsBag(pc).CountOf(ItemKind.Glass), HostsBag(pc).CountOf(ItemKind.RestPotion)));
            pc.Guest.StartBatch(ShelfAt, RestBatch, pc.Body);
            Play(1);
            Assert.AreNotEqual(batch, SeenShelf(pc).Number);
        }

        [Test]
        public void ShelfPressChecksTheFootAndThePressLimit()
        {
            Pc pc = ByShelf();
            pc.Guest.StartBatch(ShelfAt, RestBatch, pc.Body);
            byte[] request = pc.ToHost.Sent.Last().ToArray();
            pc.ToHost.Cut();
            void Send(int number, int x)
            {
                BitConverter.GetBytes(number).CopyTo(request, 3);
                BitConverter.GetBytes((ushort)x).CopyTo(request, 15);
                host.Hear(1, request);
            }
            Send(100, 160); // right half
            Assert.AreEqual(Refusal.Changed, LastAnswer(pc));
            Send(101, 161); // no Shelf
            Assert.AreEqual(Refusal.NothingThere, LastAnswer(pc));
            for (int i = 102; i < 130; i++)
                Send(i, 161);
            Send(130, 159);
            Assert.AreEqual(Refusal.TooFast, LastAnswer(pc));
            Assert.IsTrue(ShelfThere.IsEmpty);
            Assert.AreEqual(2, HostsBag(pc).CountOf(ItemKind.Glass));
        }

        [Test]
        public void ShelfPressRefusesAGhost([Values] bool here, [Values(1, 2, 3, 4)] int action)
        {
            Pc pc = ByShelf(here);
            Joined(2);
            BeforePress(pc, action);
            host.Hurt(1, 100, HurtFrom.Boss);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            Refusal why = Refusal.None;
            pc.Guest.HostRefused += refusal => why = refusal;
            PressShelf(pc, action, pc.Body);
            Play(1);
            Assert.AreEqual(Refusal.TooFast, why);
            Assert.IsNull(pc.Guest.ShelfInReach(ShelfAt, pc.Body));
        }

        [Test]
        public void ShelfPressSplitsABatchAndKeepsTheLastBottleForAFriend([Values] bool here)
        {
            Pc pc = ByShelf(here), friend = Joined(2);
            Brews(pc);
            HasLight(pc, 0);
            Play(1);
            Refusal why = Refusal.None;
            pc.Guest.HostRefused += refusal => why = refusal;
            pc.Guest.FinishBatch(ShelfAt, pc.Body);
            Play(1);
            Assert.AreEqual(Refusal.NoLight, why);
            int number = ShelfThere.Number;
            HasLight(friend, 1);
            friend.Guest.FinishBatch(ShelfAt, friend.Body);
            Play(1);
            Bag bag = HostsBag(pc);
            for (int place = 1; place < Bag.Places; place++)
                bag.Put(place, new Stack(ItemKind.Brick, 1));
            bag.Put(20, new Stack(ItemKind.RestPotion, 98));
            pc.Guest.TakeBottles(ShelfAt, pc.Body);
            Play(1);
            Assert.AreEqual((99, 1, number), (bag.CountOf(ItemKind.RestPotion), SeenShelf(friend).Waiting.Count, SeenShelf(friend).Number));
            pc.Guest.TakeBottles(ShelfAt, pc.Body);
            Play(1);
            Assert.AreEqual(Refusal.NoRoom, why);
            friend.Guest.TakeBottles(ShelfAt, friend.Body);
            Play(1);
            Assert.AreEqual(1, HostsBag(friend).CountOf(ItemKind.RestPotion));
            Assert.IsTrue(SeenShelf(pc).IsEmpty);
            AssertTheSame(pc);
            AssertTheSame(friend);
        }

        [Test]
        public void ShelfPressFromAnOldBatchCannotFinishANewOne()
        {
            Pc pc = ByShelf(false, 2);
            Brews(pc);
            Play(1);
            pc.Guest.FinishBatch(ShelfAt, pc.Body);
            Assert.AreEqual(Refusal.None, host.FinishesBatch(1, ShelfAt));
            Assert.AreEqual(Refusal.None, host.TakesBottles(1, ShelfAt));
            Brews(pc);
            Play(1);
            Assert.AreEqual(Refusal.Changed, LastAnswer(pc));
            Assert.IsNotNull(SeenShelf(pc).Brews);
            Assert.AreEqual(1, Life(1).Light);
        }

        [Test]
        public void ShelfNewsSurvivesGatheringAcrossCompletion([Values] bool finishes)
        {
            Spot cap = Stands(ObjectKind.Lampcap, 157);
            Pc pc = ByShelf();
            Brews(pc);
            Play(1);
            double until = SeenShelf(pc).Until;
            int number = SeenShelf(pc).Number;
            pc.ToHost.StandStillUntil(now + 0.5);
            Assert.AreEqual(Refusal.None, pc.Guest.Gather(cap, pc.Body));
            if (finishes)
            {
                Assert.AreEqual(Refusal.None, host.FinishesBatch(1, ShelfAt));
                Assert.AreEqual(Refusal.None, host.TakesBottles(1, ShelfAt));
            }
            Play(1);
            Assert.AreEqual(number, SeenShelf(pc).Number);
            Assert.AreEqual(finishes, SeenShelf(pc).IsEmpty);
            Assert.AreEqual(finishes ? 0 : until, SeenShelf(pc).Until);
            AssertTheSame(pc);
        }

        [Test]
        public void ShelfNewsCannotBeRewoundByGatheringInAForgottenChunk()
        {
            Spot cap = Stands(ObjectKind.Lampcap, 157);
            Pc pc = ByShelf();
            Brews(pc);
            Play(1);
            pc.ToHost.StandStillUntil(now + 2);
            Assert.AreEqual(Refusal.None, pc.Guest.Gather(cap, pc.Body));
            Move(pc, 240.5f);
            Play(3);
            Assert.IsFalse(pc.Guest.Ground.Has(Chunk.Of(ShelfAt)));
            Assert.IsTrue(pc.Guest.Ground.Has(Chunk.Of(new Spot(160, Ground))));
            Assert.IsNull(pc.Guest.Objects[ShelfAt]);
            Assert.AreEqual(Refusal.NothingThere, pc.Guest.FinishBatch(ShelfAt, pc.Body));
            Move(pc, 160.5f);
            Play(5);
            Assert.AreEqual(ShelfThere.Number, pc.Guest.ShelfInReach(ShelfAt, pc.Body).Number);
            AssertTheSame(pc);
        }

        [TestCase(208)]
        [TestCase(70)]
        [TestCase(71)]
        public void ShelfNewsReachesTheLastFriendAfterTheFirstPacketIsLost(int lost)
        {
            Pc maker = ByShelf(), wick = Joined(2), reed = Joined(3);
            HasLight(wick, 1);
            HasLight(reed, 1);
            (lost == 208 ? maker.ToHost : maker.ToGuest).LoseNext = (byte)lost;
            maker.Guest.StartBatch(ShelfAt, RestBatch, maker.Body);
            Play(1);
            Assert.IsNull((lost == 208 ? maker.ToHost : maker.ToGuest).LoseNext);
            Assert.IsFalse(maker.Guest.ShelfPending);
            foreach (Pc pc in pcs)
                AssertTheSame(pc);
            Leave(maker);
            Pc late = Joined(4);
            int number = ShelfThere.Number;
            foreach (Pc pc in pcs)
            {
                Assert.AreEqual(number, SeenShelf(pc).Number);
                Assert.AreEqual(RestBatch, SeenShelf(pc).Brews.Number);
                Assert.AreEqual(Math.Ceiling(ShelfThere.Left), SeenShelf(pc).SecondsLeft(now));
                AssertTheSame(pc);
            }
            wick.Guest.FinishBatch(ShelfAt, wick.Body);
            reed.Guest.FinishBatch(ShelfAt, reed.Body);
            Play(1);
            Assert.AreEqual(1, Life(2).Light + Life(3).Light);
            CollectionAssert.AreEquivalent(new[] { Refusal.None, Refusal.Changed }, new[] { LastAnswer(wick), LastAnswer(reed) });
            late.Guest.TakeBottles(ShelfAt, late.Body);
            Play(1);
            Assert.AreEqual(2, HostsBag(late).CountOf(ItemKind.RestPotion));
            foreach (Pc pc in pcs)
            {
                Assert.IsTrue(SeenShelf(pc).IsEmpty);
                AssertTheSame(pc);
            }
        }

        [Test]
        public void ShelfNewsIncludesTheChestOnceAndWaitsAtZeroForConfirmation([Values] bool sameChunk)
        {
            var at = new Spot(sameChunk ? 157 : 163, Ground);
            objects.Put(new WorldObject(ItemKind.Chest, at));
            Chest chest = objects[at].Chest;
            int i = 0;
            foreach (Stack stack in ForBatches(1))
                chest.Put(i++, stack);
            Pc maker = ByShelf(false, 0), near = Joined(2), far = Joined(3, 20.5f);
            int News(Pc pc) => pc.ToGuest.Sent.Count(b => b[0] == 70);
            int before = News(near), away = News(far);
            maker.Guest.StartBatch(ShelfAt, RestBatch, maker.Body);
            Play(2);
            Assert.AreEqual(before + (sameChunk ? 1 : 2), News(near));
            Assert.AreEqual(away, News(far));
            Assert.IsTrue(near.Guest.Objects[at].Chest.IsEmpty);
            Move(far, 160.5f);
            Play(5);
            AssertTheSame(far);
            double until = SeenShelf(far).Until;
            Assert.AreEqual(1, SeenShelf(far).SecondsLeft(until - 0.01));
            TickAt(until);
            Assert.AreEqual(0, SeenShelf(far).SecondsLeft(now));
            Assert.IsNotNull(SeenShelf(far).Brews);
            Play(1);
            Assert.AreEqual(2, SeenShelf(far).Waiting.Count);
            Assert.AreEqual(before + (sameChunk ? 2 : 3), News(near));
            foreach (Pc pc in pcs)
                AssertTheSame(pc);
            Move(far, 20.5f);
            Play(5);
            Assert.IsNull(far.Guest.Objects[ShelfAt]);
            maker.Guest.TakeObject(ShelfAt, maker.Body);
            Play(1);
            Move(far, 160.5f);
            Play(5);
            Assert.IsNull(far.Guest.ShelfInReach(ShelfAt, far.Body));
            AssertTheSame(far);
        }
    }
}
