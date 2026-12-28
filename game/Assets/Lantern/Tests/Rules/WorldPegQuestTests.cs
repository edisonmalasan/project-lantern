using System;
using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        [Test]
        public void PegsDoorIsTheOneTheyCameInByEvenAfterSaving()
        {
            PegWorld();
            House(220, isDoorAtBothEnds: true);
            Pc reed = FreePeg();
            Assert.IsNull(reed.Guest.Quests.Mark);
            host.Tick(35);
            Assert.AreEqual(ResidentAct.Housed, Peg.Act);
            Assert.AreEqual(OnGround(220), reed.Guest.Quests.Mark);
            Reopen();
            Assert.AreEqual(OnGround(220), harbour.Quests.Mark);
            Assert.AreEqual(OnGround(220), JoinedHere(2, 210, With()).Guest.Quests.Mark);
        }

        [Test]
        public void PegsDirectionsAndAWarmBunComeAfterLivesAndDoNotRepeat([Values(-1, 1)] int side)
        {
            PegWorld(side, crumb: true);
            Pc reed = JoinedHere(1, 160, With());
            Assert.AreEqual(side < 0, reed.Guest.Quests.PegRight);
            Assert.AreEqual(BunStage.NotYet, reed.Guest.Quests.Bun);
            typeof(WorldHost).GetMethod("BunOut", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(host, new object[] { 1, 123.0 });
            Pc friend = Joined(2);
            var messages = friend.ToGuest.Sent.Select(bytes => (MessageKind)bytes[0]).ToList();
            Assert.Less(messages.IndexOf(MessageKind.Life), messages.IndexOf(MessageKind.Quests));
            Assert.AreEqual(1, messages.Count(kind => kind == MessageKind.Quests));
            QuestState read = friend.Guest.Quests;
            Assert.AreEqual(BunStage.Warm, read.Bun);
            Assert.AreEqual(1, read.Carrier);
            Assert.That(read.Seconds, Is.InRange(120f, 123f));
            Reopen();
            Assert.AreEqual(BunStage.NotYet, JoinedHere(3, 160, With()).Guest.Quests.Bun);
        }

        [Test]
        public void PegsQuestMessagesCheckWhoAndWhatBeforeShowingAReward()
        {
            Assert.AreEqual((59, 139, 64), ((int)MessageKind.Quest, (int)MessageKind.Quests, (int)Messages.Version));
            Pc reed = JoinedHere(1, 160, With());
            var pc = reed.Guest;
            var looseBun = new QuestState(BunStage.Cold, pegRight: false, depth: 50, mark: OnGround(120));
            pc.Hear(looseBun.Pack());
            Assert.AreEqual(looseBun, pc.Quests);
            int rewards = 0;
            QuestReward last = default;
            pc.QuestDone += it => { rewards++; last = it; };
            byte[] Done(byte a = 1, byte b = 7, byte c = 12, int by = 1) =>
                new QuestState(BunStage.Done, doorDone: true).Pack(new QuestReward(by, true, true, a, b, c));
            foreach (byte[] bad in new[]
            {
                new QuestState(BunStage.Warm, 2, 12).Pack(), new QuestState(BunStage.Warm, 1, float.NaN).Pack(),
                new QuestState(BunStage.Warm, 1, 301).Pack(), new QuestState((BunStage)9).Pack(),
                Done(0), Done(b: 13), Done(c: 7), Done(by: 2), Done().Append((byte)1).ToArray(),
                new QuestState(BunStage.Ready, mark: OnGround(400)).Pack()
            })
            {
                pc.Hear(bad);
                Assert.AreEqual(looseBun, pc.Quests);
                Assert.AreEqual(0, rewards);
            }
            pc.Hear(Done());
            Assert.AreEqual(1, rewards);
            Assert.AreEqual(new QuestReward(1, true, true, 1, 7, 12), last);
            Assert.AreEqual(new QuestState(BunStage.Done, doorDone: true), pc.Quests);
            pc.Hear(pc.Quests.Pack());
            Assert.AreEqual(1, rewards);
            pc.Hear(new QuestState(BunStage.Done).Pack(new QuestReward(1, false, false)));
            Assert.AreEqual(new QuestReward(1, false, false), last);
            Assert.AreEqual(2, rewards);
        }

        [Test]
        public void PegsThreeRequestsAreNumberedAndAnsweredOnce()
        {
            PegWorld();
            Pc reed = Joined(1, 110);
            var refusals = new System.Collections.Generic.List<Refusal>();
            reed.Guest.HostRefused += refusals.Add;
            foreach (QuestWish wish in new[] { QuestWish.TakeBun, QuestWish.GiveBun, QuestWish.Door })
                reed.Guest.AskQuest(wish, reed.Body);
            Play(1);
            CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, reed.ToHost.Sent.Where(b => b[0] == 59).Select(b => b.Last()));
            CollectionAssert.AreEqual(Enumerable.Repeat(Refusal.TooFar, 3), refusals);
            reed.Guest.Hold(ThreadEnd.OnObject(Cellar(1)), reed.Body);
            Play(1);
            Assert.IsNull(reed.Guest.Quests.PegRight);
            int sent = reed.ToGuest.Sent.Count(b => b[0] == 139);
            reed.Guest.AskQuest(QuestWish.Door, reed.Body);
            Play(1);
            Assert.AreEqual(Refusal.Changed, refusals.Last());
            Assert.AreEqual(sent + 1, reed.ToGuest.Sent.Count(b => b[0] == 139));
        }
    }
}
