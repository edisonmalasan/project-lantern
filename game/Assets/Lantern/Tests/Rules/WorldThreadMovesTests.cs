using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // A use on a thread, from the PC of its player to all others. Its rules are ThreadMovesTests' matter.
    public sealed partial class WorldMessagesTests
    {
        private const byte PullRequest = 21;

        private Blow Plain(Pc pc, ItemKind weapon) => new Blow(pc.Player, ++lastUse, weapon, weapon, pc.Body.X, pc.Body.Y, 1, 0, now);

        private static Blow Forged(Blow blow, ThreadEnd thread, float movesX) => new Blow(blow.Player, blow.Use, blow.Held, blow.Weapon,
            blow.X, blow.Y, blow.DirX, blow.DirY, blow.Time, thread: thread, movesX: movesX);

        [Test]
        public void ATapOnTheirOwnHelperCallsIt([Values] bool isTheHosts)
        {
            Pc reed = Owner(isTheHosts), friend = Joined(2, 163.5f);
            Helper kettle = CallKettle(reed);
            Fight(1);
            ThreadEnd itself = ThreadEnd.OnHelper(reed.Player);
            var pulls = new List<(ThreadEnd, int)>();
            friend.Guest.Pulled += (end, by) => pulls.Add((end, by));
            var struck = new List<(HelperMood, int)>();
            host.MobStruck += (mob, player, damage) => struck.Add((kettle.Mood, damage));
            int light = 0;
            host.LightWon += (player, much) => light += much;
            bool isSeen = false;

            Assert.AreEqual(Refusal.HoldsNoThread, reed.Guest.Hold(itself, reed.Body), "it is not for hanging from");
            Assert.IsTrue(reed.Guest.Held.IsNothing);
            Move(reed, 164.5f);
            Dummy(162.2f);
            Assert.AreEqual(Refusal.None, reed.Guest.Pull(itself, reed.Body));
            Fight(0.5, () => isSeen |= friend.Guest.Helpers[reed.Player].Mood == HelperMood.Comes);
            Assert.IsTrue(isSeen);
            CollectionAssert.AreEqual(new[] { (itself, reed.Player) }, pulls);
            Assert.AreEqual((HelperMood.Comes, 9), struck[0]);
            Assert.AreEqual(1, struck.Count(one => one.Item1 == HelperMood.Comes));
            Assert.AreEqual(0, light);
            Assert.IsTrue(host.ThreadOf(reed.Player).IsNothing);
        }

        [Test]
        public void OnlyTheirOwnNearAndInView()
        {
            // Their PC has it with the ground.
            Wall(162);
            Pc reed = Owner(), friend = Joined(2, 163.5f, Armed(ItemKind.WalkingKettle));
            Helper kettle = CallKettle(reed);
            Fight(1);
            ThreadEnd itself = ThreadEnd.OnHelper(1);
            int Asked() => reed.ToHost.Sent.Concat(friend.ToHost.Sent).Count(message => message[0] == PullRequest);
            Assert.AreEqual(Refusal.NothingThere, friend.Guest.Pull(itself, friend.Body), "a friend's");
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.Pull(ThreadEnd.OnHelper(1, 1), reed.Body), "a second Kettle");
            Body At(float away) => new Body(kettle.X + away, kettle.Y, 0.8f, 0.8f);
            Assert.AreEqual(Refusal.TooFar, reed.Guest.Pull(itself, At(6.01f)));
            Assert.Less(kettle.X, 162);
            Assert.AreEqual(Refusal.HoldsNoThread, reed.Guest.Pull(itself, At(5)), "the wall is between them");
            Assert.AreEqual(0, Asked(), "none of it is asked of the Host");
            Assert.AreEqual(Refusal.None, reed.Guest.Pull(itself, At(1)));
            Fight(0.5);
            Assert.AreEqual(Refusal.None, LastAnswer(reed));

            // The friend's is out too, and near enough: only whose it is keeps it from coming.
            CallKettle(friend);
            // What no honest PC asks for. The end is the last six bytes: what, whose, and which.
            void Forged(int from, byte value, Refusal why)
            {
                Fight(1);
                Assert.AreEqual(Refusal.None, reed.Guest.Pull(itself, reed.Body));
                byte[] message = reed.ToHost.Sent.Last();
                message[message.Length - from] = value;
                Fight(0.3);
                Assert.AreEqual(why, LastAnswer(reed));
                Assert.AreNotEqual(HelperMood.Comes, kettle.Mood);
            }
            Forged(1, 1, Refusal.NothingThere);
            Forged(5, 2, Refusal.NothingThere);
            // As a hold.
            void Held()
            {
                Assert.AreEqual(Refusal.None, reed.Guest.Hold(ThreadEnd.OnBossPart(1, 0), reed.Body));
                byte[] message = reed.ToHost.Sent.Last();
                message[message.Length - 6] = (byte)ThreadTo.Helper;
                Fight(0.3);
                Assert.AreEqual(Refusal.HoldsNoThread, LastAnswer(reed));
                Assert.IsTrue(host.ThreadOf(1).IsNothing);
            }
            Held();
        }

        [Test]
        public void TheHostAllowsFourBlocksMoreForTheDelay([Values(9.99f, 10.05f)] float away)
        {
            Pc reed = Owner();
            Helper kettle = CallKettle(reed);
            Fight(1);
            Assert.AreEqual(Refusal.None, reed.Guest.Pull(ThreadEnd.OnHelper(1), reed.Body));
            // The Host has them this far apart as it hears of it. Where they were comes behind the kind, the stay and the number.
            Move(reed, kettle.X + away);
            System.BitConverter.GetBytes(reed.Body.X).CopyTo(reed.ToHost.Sent.Last(), 7);
            reed.ToHost.Deliver(now + 1);
            Assert.AreEqual(away < 10 ? HelperMood.Comes : HelperMood.Walks, kettle.Mood);
            Assert.AreEqual(away < 10 ? Refusal.None : Refusal.TooFar, LastAnswer(reed));
        }

        [Test]
        public void ACalledMouseHurtsButBitesNothingOff()
        {
            Pc reed = MouseKeeper(isTheHosts: true);
            IReadOnlyList<Helper> mice = CallMice(reed);
            int bites = 0;
            host.MobStruck += (mob, player, damage) =>
            {
                bites++;
                Assert.AreEqual(4, damage);
            };
            Dummy(162.2f);
            PlayUntil(() => bites >= 5);
            Move(reed, 165.5f);
            Fight(Tick);
            for (byte number = 0; number < 3; number++)
                Assert.AreEqual(Refusal.None, reed.Guest.Pull(ThreadEnd.OnHelper(reed.Player, number), reed.Body));
            Assert.IsTrue(mice.All(mouse => mouse.Mood == HelperMood.Comes));
            int before = bites;
            Assert.Less(before, 8, "The eighth bite is the one that unscrews.");
            PlayUntil(() => mice.All(mouse => mouse.Mood != HelperMood.Comes), 1);
            Assert.AreEqual(3, bites - before);
            Assert.GreaterOrEqual(bites, 8);
            Assert.IsEmpty(loose.Ids);
        }

        // ---- Sparks that run along it

        // They hang from this, which their PC sees there, and use it without an aim, though they face away.
        private Blow Along(Pc pc, ItemKind weapon, ThreadEnd end, float x, float y)
        {
            Holds(pc, end);
            Blow away = Plain(pc, weapon);
            Blow blow = pc.Guest.AlongThread(new Blow(away.Player, away.Use, weapon, weapon, away.X, away.Y, -1, 0, now), x, y);
            Assert.IsTrue(ThreadSpark.Runs(blow));
            Assert.AreEqual(end, blow.Thread);
            pc.Guest.Use(blow, pc.Body);
            return blow;
        }

        private List<(float X, float Y)> WhereBlowsComeFrom()
        {
            var places = new List<(float, float)>();
            host.IsGuarded = (mob, from) =>
            {
                places.Add((from.X, from.Y));
                return false;
            };
            return places;
        }

        // Each told alone, one after the other.
        private void AssertHits(Pc pc, Blow by, params (HitTarget Target, HitRefusal Why, int Damage)[] hits)
        {
            var answers = AnswersOf(pc);
            foreach ((HitTarget target, _, _) in hits)
            {
                Hit(pc, by, target);
                Fight(0.2);
            }
            Fight(0.2);
            CollectionAssert.AreEqual(hits, answers.Select(one => (one.Hit.Target, one.Answer.Refusal, one.Answer.Damage)));
        }

        [Test]
        public void ACandlesFlameRunsToTheMobOnTheThread([Values] bool isTheHosts)
        {
            Pc reed = Attacker(isTheHosts, 160.5f, ItemKind.PocketCandle), friend = Joined(2, 158.5f);
            int moth = Moth(163), beside = Dummy(163), light = 0;
            host.LightWon += (player, much) => light += player == reed.Player ? much : 0;
            var seen = new List<Blow>();
            friend.Guest.WeaponUsed += seen.Add;
            List<(float X, float Y)> places = WhereBlowsComeFrom();

            Blow blow = Along(reed, ItemKind.PocketCandle, ThreadEnd.OnMob(moth), 163, Ground + 1.5f);
            Fight(0.3);
            Assert.AreEqual(1, seen.Count);
            Assert.AreEqual((ThreadEnd.OnMob(moth), true), (seen[0].Thread, ThreadSpark.Runs(seen[0])));
            Assert.AreEqual(1.1f / 2.5f, seen[0].DirY / seen[0].DirX, 1e-4, "towards the end");
            AssertHits(reed, blow, (HitTarget.Mob(beside), HitRefusal.TooFar, 0), (HitTarget.Mob(moth), HitRefusal.None, 8), (HitTarget.Mob(moth), HitRefusal.AlreadyHit, 0));
            Assert.AreEqual(1, light);
            CollectionAssert.AreEqual(new[] { (163f, Ground + 1.5f), (160.5f, reed.Body.Y), (160.5f, reed.Body.Y) }, places, "to that one along the thread");
        }

        [Test]
        public void FromAHookItLeapsAlsoIfThatIsTakenAwayMeanwhile([Values] bool isTakenAway)
        {
            ARoomToSwingIn();
            Pc reed = Joined(1, character: Armed(ItemKind.PocketCandle));
            int near = Dummy(162), far = Dummy(170);
            Blow blow = Along(reed, ItemKind.PocketCandle, OnCeiling, 161.5f, Ceiling);
            Fight(0.2);
            if (isTakenAway)
                truth[OnCeiling.Spot] = truth[OnCeiling.Spot].Dug();
            Fight(0.2);
            Assert.AreEqual(isTakenAway, host.ThreadOf(1).IsNothing);
            List<(float X, float Y)> places = WhereBlowsComeFrom();
            AssertHits(reed, blow, (HitTarget.Mob(far), HitRefusal.TooFar, 0), (HitTarget.Mob(near), HitRefusal.None, 8));
            Assert.AreEqual((161.5f, (float)Ceiling), places.Last(), "the blow comes from there");
        }

        [Test]
        public void EachHookEndsWhereItIs()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1, character: Armed(ItemKind.PocketCandle, ItemKind.StreetLamp));
            Assert.IsTrue(host.Weapons.Lamps.Stand(truth, 1, new Spot(165, Ground), objects));
            Fight(0.5);
            int dummy = Dummy(162);
            List<(float X, float Y)> places = WhereBlowsComeFrom();
            foreach ((ThreadEnd end, float x, float y) in new[]
            {
                (OnHook, objects[OnHook.Spot].ThreadX, objects[OnHook.Spot].ThreadY),
                (OnLampPost, objects[OnLampPost.Spot].ThreadX, objects[OnLampPost.Spot].ThreadY),
                (ThreadEnd.OnLamp(1), 165.5f, Ground + StreetLamp.HookHigh)
            })
            {
                Blow blow = Along(reed, ItemKind.PocketCandle, end, x, y);
                Fight(0.3);
                AssertHits(reed, blow, (HitTarget.Mob(dummy), HitRefusal.None, 8));
                Assert.AreEqual((x, y), places.Last(), end.ToString());
                Fight(0.5);
            }
        }

        [Test]
        public void FromAFriendItLeapsFurtherWhileTheyAreThere([Values] bool isGone, [Values] bool letsGo)
        {
            Pc reed = Joined(1, character: Armed(ItemKind.PocketCandle)), friend = Joined(2, 163.5f);
            // 6.3 from the friend: more than the Host allows from a hook.
            int dummy = Dummy(170.6f);
            Blow blow = Along(reed, ItemKind.PocketCandle, ThreadEnd.OnPlayer(2), 163.5f, friend.Body.Y);
            Fight(0.2);
            if (letsGo)
                reed.Guest.LetGo(reed.Body);
            Fight(0.2);
            if (isGone)
            {
                IsGone(friend);
                host.Disconnect(2);
            }
            AssertHits(reed, blow, (HitTarget.Mob(dummy), isGone ? HitRefusal.NothingThere : HitRefusal.None, isGone ? 0 : 8));
        }

        [Test]
        public void LetGoOnItsWayItEndsWhereTheMobWasThen([Values] bool isGone)
        {
            Pc reed = Joined(1, character: Armed(ItemKind.PocketCandle));
            int moth = Moth(163), near = Dummy(163);
            Blow blow = Along(reed, ItemKind.PocketCandle, ThreadEnd.OnMob(moth), 163, Ground + 1.5f);
            Fight(0.2);
            reed.Guest.LetGo(reed.Body);
            Fight(0.2);
            if (isGone)
                host.MobTakenAway(moth);
            else
                Mobs.Set(moth, Mobs[moth].At(175, Ground + 1.5f, true));
            AssertHits(reed, blow, (HitTarget.Mob(near), isGone ? HitRefusal.NothingThere : HitRefusal.None, isGone ? 0 : 8));
        }

        [Test]
        public void TheNoteStrikesAllRoundTheMobAlsoIfThatFallsFirst([Values] bool isGoneBefore)
        {
            Pc reed = Joined(1, character: Armed(ItemKind.LowNote));
            int moth = Mobs.Add(new MobState(MobKind.MothLamp, 163, Ground + 1.5f, true).With(10)), near = Dummy(165), far = Dummy(169);
            Blow blow = Along(reed, ItemKind.LowNote, ThreadEnd.OnMob(moth), 163, Ground + 1.5f);
            Fight(0.4);
            if (isGoneBefore)
            {
                host.MobTakenAway(moth);
                AssertHits(reed, blow, (HitTarget.Mob(near), HitRefusal.NothingThere, 0));
                return;
            }
            AssertHits(reed, blow, (HitTarget.Mob(far), HitRefusal.TooFar, 0), (HitTarget.Mob(moth), HitRefusal.None, 26), (HitTarget.Mob(near), HitRefusal.None, 26));
            Assert.IsFalse(Mobs.Has(moth));
        }

        [Test]
        public void ItRunsToAPartOfABossToo([Values] bool isGone)
        {
            Pc reed = Joined(1, character: Armed(ItemKind.LowNote));
            host.BossStruck = (target, player, damage) => damage;
            HeFights();
            SetParts(Part(1), Part(2));
            host.SeeBossPart(Uncle.Number, 1, LittleAt(162));
            host.SeeBossPart(Uncle.Number, 2, LittleAt(163), holdsThread: true);
            Fight(0.5);
            Blow blow = Along(reed, ItemKind.LowNote, ThreadEnd.OnBossPart(Uncle.Number, 2), 163, Ground + 1.5f);
            Fight(0.4);
            if (isGone)
                host.SeeBossPart(Uncle.Number, 2, null);
            AssertHits(reed, blow, (OnPart(1), isGone ? HitRefusal.NothingThere : HitRefusal.None, isGone ? 0 : 26));
        }

        [Test]
        public void ItRunsOnlyWhereTheyHangAndAimAlong()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.PocketCandle, ItemKind.PorchLight)), friend = Joined(2, 158.5f);
            int moth = Moth(163);
            float y = reed.Body.Y;
            var seen = new List<Blow>();
            friend.Guest.WeaponUsed += seen.Add;
            bool Runs(ItemKind weapon = ItemKind.PocketCandle, float x = 163, float aimX = 0, float aimY = 0) =>
                ThreadSpark.Runs(reed.Guest.AlongThread(Plain(reed, weapon), x, y, aimX, aimY));

            Assert.IsFalse(Runs(), "they hang from nothing");
            Holds(reed, ThreadEnd.OnMob(moth));
            Assert.IsTrue(Runs() && Runs(aimX: 5) && Runs(aimX: 5, aimY: 1.5f));
            Assert.IsFalse(Runs(aimX: 5, aimY: 2) || Runs(aimX: -1), "they aim elsewhere");
            Assert.IsFalse(Runs(ItemKind.PorchLight) || Runs(ItemKind.StrayHand));
            Assert.IsFalse(Runs(x: 160.5f), "it has no way to go");
            Assert.IsTrue(reed.Guest.OnThread(Plain(reed, ItemKind.PocketCandle), 9, 0).Thread.IsNothing, "that is for Steel and for shots");

            reed.Guest.Use(Forged(Plain(reed, ItemKind.PocketCandle), OnHook, 0), reed.Body);
            Fight(0.5);
            Assert.IsTrue(seen.Single().Thread.IsNothing, "the Host knows from what they hang");
        }

        [Test]
        public void EverybodySeesAUseOnAThreadAsTheHostTookIt([Values] bool isTheHosts)
        {
            ARoomToSwingIn();
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, Armed(ItemKind.Springbow)) : Joined(1, character: Armed(ItemKind.Springbow)), friend = Joined(2, 163.5f);
            int dummy = Dummy(162), health = 60_000;
            var seen = new List<Blow>();
            friend.Guest.WeaponUsed += seen.Add;
            void Swings(Blow blow, int damage, string why)
            {
                reed.Guest.Use(blow, reed.Body);
                Hit(reed, blow, HitTarget.Mob(dummy));
                Fight(0.4);
                Assert.AreEqual(health -= damage, Mobs[dummy].Health, why);
            }
            Fight(1);

            Swings(reed.Guest.OnThread(Plain(reed, ItemKind.StrayHand), 22, 0), 10, "they have held none yet");
            // Before the Host has answered, and by another Spot of the lamp post than its lowest.
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(ThreadEnd.OnObject(new Spot(158, Ground + 2)), reed.Body));
            Swings(reed.Guest.OnThread(Plain(reed, ItemKind.StrayHand), 0, -30), 15, "on the thread");
            Assert.AreEqual((OnLampPost, 0f, -22f), (seen[1].Thread, seen[1].MovesX, seen[1].MovesY));
            Swings(Forged(Plain(reed, ItemKind.StrayHand), OnLampPost, float.NaN), 10, "no number");
            Swings(Forged(Plain(reed, ItemKind.StrayHand), OnCeiling, 22), 10, "of another thread");

            reed.Guest.LetGo(reed.Body);
            Fight(0.1);
            Blow bow = reed.Guest.OnThread(Plain(reed, ItemKind.Springbow), 9, 0, 0.1);
            Assert.AreEqual((OnLampPost, 9f), (bow.Thread, bow.MovesX), "just let go");
            reed.Guest.Use(bow, reed.Body);
            Assert.AreEqual(9f, reed.Guest.OnThread(Plain(reed, ItemKind.Springbow), 9, 0, 0.3).MovesX, "exactly then too");
            Assert.IsTrue(reed.Guest.OnThread(Plain(reed, ItemKind.Springbow), 9, 0, 0.31).Thread.IsNothing, "too long ago");
            Assert.IsTrue(reed.Guest.OnThread(Plain(reed, ItemKind.StrayHand), 9, 0, 0.1).Thread.IsNothing, "Steel only while they hang");
            Fight(0.6);
            Swings(Forged(Plain(reed, ItemKind.StrayHand), OnLampPost, 22), 10, "they let go long ago");
            reed.Guest.Use(Forged(Plain(reed, ItemKind.Springbow), OnLampPost, 22), reed.Body);
            Fight(0.4);

            CollectionAssert.AreEqual(new[] { 0f, 0f, 0f, 0f, 9f, 0f, 0f }, seen.Select(blow => blow.MovesX));
            CollectionAssert.AreEqual(new[] { default, OnLampPost, default, default, OnLampPost, default, default }, seen.Select(blow => blow.Thread));
        }
    }
}
