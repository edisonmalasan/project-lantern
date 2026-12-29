using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What keeps a traveller here: a boss fight, the Night of Lost Things, a fresh hit and a Mob that threatens them.
    public sealed partial class WorldMessagesTests
    {
        // Lets go, presses anew and hears the answer.
        private HomeResult HomeAnswers(Pc pc)
        {
            HomeKey(pc, false);
            Assert.AreEqual(HealUse.Begin, HomeKey(pc));
            if (pc.ToHost != null)
                Play(0.4);
            return pc.Guest.HomeAnswer;
        }

        private void HostTime(double at)
        {
            now = at;
            host.Tick(now);
        }

        [Test]
        public void GoingHomeStopsForAFightAnywhereButNotForASleepingBoss([Values] bool local)
        {
            LampAt(170);
            Pc a = local ? JoinedHere(1, 160.5f, With()) : Joined(1), b = Joined(2, 162.5f);
            host.SetBoss(new BossState(Hush.Number, new Area(230, Ground, 60, 20), BossPhase.Waiting, now, 2, 100, 10));
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a));
            SendHeld(a);
            Play(2.3);
            host.SetBoss(Now.In(BossPhase.Fighting, now));
            Play(1);
            Assert.AreEqual(HomeResult.Boss, a.Guest.HomeAnswer);
            AssertAt(160.5f, a.Body);
            Assert.AreEqual(HomeResult.Boss, HomeAnswers(a));
            Assert.AreEqual(HomeResult.Boss, HomeAnswers(b));
            host.SetBoss(Now.In(BossPhase.Lost, now));
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a));
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(b));
        }

        [Test]
        public void GoingHomeWaitsForDawnOnlyWhileTheNightIsOpen([Values] bool local)
        {
            host = new WorldHost(harbour, stallPlot: new Area(40, Ground - 1, WorldNight.PlotWidth, WorldNight.PlotHeight));
            LampAt(170);
            Pc a = local ? JoinedHere(1, 160.5f, With()) : Joined(1);
            void ClockTo(long day, double intoDay)
            {
                harbour.Clock.Passes(day * WorldClock.DayLasts + intoDay - harbour.Clock.Time);
                PlayATick();
            }

            harbour.Bosses.IsBeaten(Hush.Number);
            ClockTo(1, WorldClock.BrightLasts - WorldNight.WarningSeconds);
            Assert.AreEqual(NightPhase.Warning, host.Night.Phase);
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a));
            SendHeld(a);
            Play(2.3);
            ClockTo(1, WorldClock.BrightLasts);
            Assert.IsTrue(host.IsNightRunning);
            Play(1);
            Assert.AreEqual(HomeResult.Night, a.Guest.HomeAnswer);
            AssertAt(160.5f, a.Body);
            Assert.AreEqual(HomeResult.Night, HomeAnswers(a));
            ClockTo(2, 0);
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a));
            ClockTo(2, WorldClock.BrightLasts);
            Assert.IsTrue(harbour.Clock.IsDim);
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a), "an ordinary Dim");
        }

        [Test]
        public void GoingHomeWaitsFiveSecondsAfterEitherKindOfHit([Values] bool theirPcSaysSo)
        {
            LampAt(170);
            Pc a = JoinedHere(1, 160.5f, With()), b = Joined(2, 162.5f);
            host.GiveLight(1, -3);
            int mob = Mobs.Add(new MobState(MobKind.Trundler, 165.5f, Ground + 0.6f, false));
            Play(0.5);
            HurtBy by = Strike(a, mob);
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Goes, now));
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a));
            SendHeld(a);
            Play(1);
            if (theirPcSaysSo)
                a.Guest.BeHit(by, now, a.Body);
            else
                host.Hurt(1, 20, HurtFrom.NoArmourHelps);
            double hit = now;
            Assert.AreEqual(80, Life(1).Health);
            PlayATick();
            Assert.AreEqual((HomeResult.Hit, 5), (a.Guest.HomeAnswer, a.Guest.HomeSecondsLeft));
            Assert.IsFalse(host.Hurt(1, 5, HurtFrom.NoArmourHelps), "too soon to hurt, so it adds no time");
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(b), "only whoever was hit waits");
            HomeKey(b, false);
            foreach ((double after, int seconds) in new[] { (2.5, 3), (4.99, 1) })
            {
                HostTime(hit + after);
                Assert.AreEqual((HomeResult.Hit, seconds), (HomeAnswers(a), a.Guest.HomeSecondsLeft));
            }
            HostTime(hit + 5);
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a));
            AssertAt(160.5f, a.Body);
        }

        [Test]
        public void ComingBackDoesNotForgetTheHitBeforeGoingHome()
        {
            LampAt(170);
            Pc a = JoinedHere(1, 160.5f, With());
            host.GiveLight(1, -3);
            host.Hurt(1, 20, HurtFrom.NoArmourHelps);
            double hit = now;
            pcs.Remove(a);
            host.Disconnect(1);
            HostTime(hit + 1);
            a = JoinedHere(1, 160.5f, AsTheyWere(a));
            Assert.AreEqual((HomeResult.Hit, 4), (HomeAnswers(a), a.Guest.HomeSecondsLeft));
            HostTime(hit + 5);
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a));
        }

        // Eight Blocks for the short ones, and their whole reach for those who throw.
        [TestCase(MobKind.WickSnipper, 8f, MobAct.Warns, true)]
        [TestCase(MobKind.WickSnipper, 8.01f, MobAct.Warns, false)]
        [TestCase(MobKind.MothLamp, 9f, MobAct.Warns, true)]
        [TestCase(MobKind.MothLamp, 9.01f, MobAct.Warns, false)]
        [TestCase(MobKind.LostPostman, 11f, MobAct.Strikes, true)]
        [TestCase(MobKind.LostPostman, 12f, MobAct.Strikes, true)]
        [TestCase(MobKind.LostPostman, 12.01f, MobAct.Strikes, false)]
        [TestCase(MobKind.Trundler, 3f, MobAct.Hops, true)]
        [TestCase(MobKind.Trundler, 3f, MobAct.Slides, true)]
        [TestCase(MobKind.PantomimeCamel, 3f, MobAct.Noose, true)]
        [TestCase(MobKind.WickSnipper, 3f, MobAct.Goes, false)]
        [TestCase(MobKind.WickSnipper, 3f, MobAct.Rests, false)]
        [TestCase(MobKind.SummerBeetle, 3f, MobAct.Hops, false)]
        public void GoingHomeStopsAtTheLastMomentUnderAThreat(MobKind kind, float away, MobAct act, bool stops)
        {
            LampAt(140);
            Pc a = JoinedHere(1, 160.5f, With());
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a));
            SendHeld(a);
            Play(2.9);
            int mob = Mobs.Add(new MobState(kind, a.Body.X + away, a.Body.Y, false).Doing(act, now, a.Body.X, a.Body.Y));
            Play(0.2);
            Assert.AreEqual(stops ? HomeResult.Fight : HomeResult.Arrived, a.Guest.HomeAnswer);
            AssertAt(stops ? 160.5f : 141.5f, a.Body);
            if (!stops)
                return;
            Assert.AreEqual(HomeResult.Fight, HomeAnswers(a));
            Mobs.Set(mob, Mobs[mob].With(0));
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a), "one without health threatens nobody");
        }

        [TestCase(BlockShape.Full, HomeResult.Lamp)]
        [TestCase(BlockShape.Platform, HomeResult.Fight)]
        public void GoingHomeIsSafeBehindStoneButNotBehindAPlatform(BlockShape between, HomeResult answer)
        {
            LampAt(140);
            Pc a = JoinedHere(1, 160.5f, With()), b = Joined(2, 190.5f);
            truth[new Spot(163, Ground)] = new Block(BlockKind.Timber, between);
            Mobs.Add(new MobState(MobKind.MothLamp, 165.5f, a.Body.Y, false).Doing(MobAct.Warns, now, a.Body.X, a.Body.Y));
            Assert.AreEqual(answer, HomeAnswers(a));
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(b), "it is too far from this one");
        }

        // ---- What a Guest's PC asks for meanwhile

        // What follows the first fifteen bytes of a request. Numbers and Spots at which there is nothing: asking is enough.
        private static byte[] Payload(params object[] parts)
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            foreach (object part in parts)
                switch (part)
                {
                    case bool yes: writer.Write(yes); break;
                    case byte one: writer.Write(one); break;
                    case ushort two: writer.Write(two); break;
                    case int four: writer.Write(four); break;
                    case float number: writer.Write(number); break;
                    case double time: writer.Write(time); break;
                    case byte[] many: writer.Write(many); break;
                    default: throw new ArgumentException($"No way to write {part}.");
                }
            writer.Flush();
            return bytes.ToArray();
        }

        private static TestCaseData Asks(string name, byte kind, params object[] parts) =>
            new TestCaseData(kind, Payload(parts)).SetArgDisplayNames(name);

        private const byte No = 0, One = 1;
        private const int NoSuch = 999;
        private static readonly byte[] Somewhere = Payload((ushort)150, (ushort)120);
        private static readonly byte[] ABrick = Payload((ushort)ItemKind.Brick, One, No, No, No);
        private static readonly byte[] ABlow = Payload(1, (ushort)ItemKind.StrayHand, (ushort)ItemKind.StrayHand,
            160.5f, 150.4f, 1f, 0f, 0d, One, 1f, false, false, No, No);

        private static IEnumerable<TestCaseData> WhatThePlayerDoes()
        {
            yield return Asks("Dig", 3, Somewhere, new byte[8]);
            yield return Asks("Place", 4, Somewhere, No, One, ABrick);
            yield return Asks("PutObject", 5, Somewhere, One, ABrick);
            yield return Asks("TakeObject", 6, Somewhere, (byte)ObjectKind.Lamp);
            yield return Asks("UseDoor", 7, Somewhere, true);
            yield return Asks("MoveInChest", 8, Somewhere, false, No, true, No, false, false, false);
            yield return Asks("SendToOtherSide", 9, Somewhere, false, No, ABrick);
            yield return Asks("WholeChest", 10, Somewhere, (byte)ChestWish.Sort);
            yield return Asks("MoveInBag", 11, One, No, ABrick, false);
            yield return Asks("Mark", 12, One, ABrick, true);
            yield return Asks("Wear", 13, One, ABrick, (byte)WearKind.Boots, No);
            yield return Asks("SortBag", 14);
            yield return Asks("Make", 15, (ushort)0);
            yield return Asks("Upgrade", 16, (ushort)0, One, ABrick);
            yield return Asks("Throw", 17, One, ABrick, (ushort)1, 161f, 151f, false);
            yield return Asks("LetGo", 20);
            yield return Asks("ShakeOff", 22);
            yield return Asks("ChooseCard", 23, (ushort)ItemKind.StrayHand);
            yield return Asks("Use", 24, ABlow);
            yield return Asks("BreakOff", 25, 1);
            yield return Asks("Bat", 27, 1, NoSuch, 1, 1, 160.5f, 150.4f, 1f, 0f, false, 0d, 0);
            yield return Asks("Leave a lamp", 28, (byte)LeftThing.Lamp, 1, Somewhere, No);
            yield return Asks("Leave a box", 28, (byte)LeftThing.Box, 1, Somewhere, No);
            yield return Asks("Leave Little Uncle", 28, (byte)LeftThing.Uncle, 1, Somewhere, No);
            yield return Asks("PullOut", 29, 1);
            yield return Asks("CallBack", 30);
            yield return Asks("Heal", 33, 0);
            yield return Asks("StopHeal", 34);
            yield return Asks("ToLamp", 35);
            yield return Asks("Shove", 36);
            yield return Asks("PassLight", 37);
            yield return Asks("StopPassing", 38);
            yield return Asks("Order", 40, 1, Somewhere);
            yield return Asks("Kick", 41, 1, NoSuch);
            yield return Asks("TakeOff", 42, (byte)WearKind.Boots, No, ABrick);
            yield return Asks("UseUp", 43, One, ABrick);
            yield return Asks("HoldLamp", 44, 1);
            yield return Asks("Gather", 47, Somewhere, (byte)ObjectKind.Lamp);
            yield return Asks("OpenChest", 48, Somewhere);
            yield return Asks("TakeShape", 51, 1, Somewhere);
            yield return Asks("PlaceWall", 52, Somewhere, (ushort)WallKind.BuiltStone);
            yield return Asks("BreakWall", 53, Somewhere, (ushort)WallKind.BuiltStone);
            yield return Asks("WatchDoor", 54, Somewhere);
            yield return Asks("EscapeNoose", 56, NoSuch, 0d);
            yield return Asks("Open a shop", 57, One, One);
            yield return Asks("Close a shop", 57, (byte)6);
            yield return Asks("UsePersonal", 58, new byte[16], byte.MaxValue);
            yield return Asks("Quest", 59, One);
            yield return Asks("Paint", 60, Somewhere, One, One, No, No, One);
            yield return Asks("ReturnLetter", 61, NoSuch, 0d, 1, One, 0d);
            yield return Asks("Sit", 63, 0d, Somewhere, No);
            yield return Asks("BuyStall", 202, (ushort)ItemKind.Brick);
            yield return Asks("CastConker", 203, ABlow);
            yield return Asks("HideWear", 204, (byte)WearKind.Accessory, No, true);
        }

        private static IEnumerable<TestCaseData> WhatThePcSaysByItself()
        {
            yield return Asks("PickUp", 18, NoSuch);
            yield return Asks("Hits", 26, One, 1, 1, 0, 0, (byte)HitOn.Mob, NoSuch, No, 0d);
            yield return Asks("Leave a flame", 28, (byte)LeftThing.Flame, 1, Somewhere, No);
            yield return Asks("StartTune", 31, NoSuch, 0d);
            yield return Asks("BeHit", 32, (byte)HurtOf.Mob, NoSuch, 0d, No, 0d);
            yield return Asks("Here", 39, NoSuch);
            yield return Asks("StopShot", 45, (byte)HurtOf.Mob, NoSuch, 0d, No, No);
            yield return Asks("Ring", 46, NoSuch);
            yield return Asks("HitFlame", 49, 1, Somewhere, No);
            yield return Asks("Cushion", 50, 150.5f, 120f, Somewhere, 0d);
            yield return Asks("StopWatching", 55);
            yield return Asks("CrossLine", 200, NoSuch, 160.5f, 150.4f, 160.6f, 150.4f);
            yield return Asks("SwingHand", 201, No);
            yield return Asks("DropHand", 206, true);
        }

        // Only the Host's side: this PC never says that it stopped, whatever else it asks for.
        private void HoldsAndSaysNoMore(Pc pc, byte kind, byte[] holds, out byte[] cancel)
        {
            HomeKey(pc);
            byte[] begin = pc.ToHost.Sent.Last();
            pc.ToHost.Cut();
            int hold = 0;
            Arrives(pc, begin, message => hold = BitConverter.ToInt32(message, 3));
            Assert.AreEqual(HomeResult.Lamp, LastHomeAnswer(pc));
            Arrives(pc, begin.Take(15).Append((byte)3).Concat(BitConverter.GetBytes(hold)).ToArray());
            byte[] request = begin.Take(15).Concat(holds).ToArray();
            request[0] = kind;
            Arrives(pc, request);
            cancel = begin.Take(15).Append((byte)2).Concat(BitConverter.GetBytes(hold)).ToArray();
        }

        private static HomeResult LastHomeAnswer(Pc pc) =>
            (HomeResult)pc.ToGuest.Sent.Last(message => message[0] == 155)[8];

        [TestCaseSource(nameof(WhatThePlayerDoes))]
        public void GoingHomeEndsWithWhateverTheirPlayerDoesMeanwhile(byte kind, byte[] holds)
        {
            LampAt(170);
            Pc a = Joined(1);
            var moves = MovesOn(a);
            HoldsAndSaysNoMore(a, kind, holds, out _);
            Assert.AreEqual(HomeResult.Cancelled, LastHomeAnswer(a));
            Play(3.5);
            Assert.IsEmpty(moves);
        }

        [TestCaseSource(nameof(WhatThePcSaysByItself))]
        public void GoingHomeGoesOnWhileTheirPcOnlySaysWhatItSees(byte kind, byte[] holds)
        {
            LampAt(170);
            Pc a = Joined(1);
            var moves = MovesOn(a);
            HoldsAndSaysNoMore(a, kind, holds, out byte[] cancel);
            // Under the same number once more. Had the Host not understood the request, this would end the hold.
            Arrives(a, cancel, message => Array.Copy(BitConverter.GetBytes(1000 + forged - 1), 0, message, 3, 4));
            Assert.AreEqual(HomeResult.Lamp, LastHomeAnswer(a));
            Play(3.5);
            Assert.AreEqual(1, moves.Count);
            Assert.AreEqual(HomeResult.Arrived, LastHomeAnswer(a));
        }

        // Also one that the Host refuses. It has its own reason.
        [TestCase(19)]
        [TestCase(21)]
        public void GoingHomeEndsWithEveryThreadTheyThrow(byte kind)
        {
            LampAt(170);
            Pc a = Joined(1);
            var moves = MovesOn(a);
            HoldsAndSaysNoMore(a, kind, Payload((byte)ThreadTo.Mob, NoSuch), out _);
            Assert.AreEqual(HomeResult.Thread, LastHomeAnswer(a));
            Play(3.5);
            Assert.IsEmpty(moves);
        }

        // Peg's bun (#99). The load is named before a thread or a fight.
        [Test]
        public void AWarmBunStopsGoingHomeEvenAtTheLastMomentAndAColdOneTravels()
        {
            SetupPegAndCrumb();
            float crumb = host.Counters(BakerKind).Value.X;
            Pc a = JoinedHere(1, crumb, With()), b = JoinedHere(2, crumb + 1, With());
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(b));
            HomeKey(b, false);
            Assert.AreEqual(Refusal.None, AskQuestSync(b, QuestWish.TakeBun));
            double taken = now;
            Assert.AreEqual(HomeResult.Bun, HomeAnswers(b));
            HomeKey(b, false);

            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a), "only its carrier stays");
            b.Guest.Throw(FindPlace(b, ItemKind.Bun), 1, a.Body.X, a.Body.Y, b.Body);
            int bun = loose.Ids.Single(id => loose[id].Kind == ItemKind.Bun);
            loose.MoveTo(bun, OnGround((int)a.Body.X));
            SendHeld(a);
            Play(2.9);
            Assert.AreEqual((HomeResult.Lamp, true), (a.Guest.HomeAnswer, a.Guest.HomeRing));
            Assert.AreEqual(Refusal.None, a.Guest.PickUp(bun, a.Body));
            Play(0.2);
            Assert.AreEqual(HomeResult.Bun, a.Guest.HomeAnswer);
            AssertAt(crumb, a.Body);
            Assert.AreEqual(1, HostsBag(a).CountOf(ItemKind.Bun));
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(b), "it is no longer theirs");
            HomeKey(b, false);

            Assert.AreEqual(Refusal.None, b.Guest.Hold(ThreadEnd.OnPlayer(1), b.Body));
            Assert.AreEqual(HomeResult.Bun, HomeAnswers(a));
            b.Guest.LetGo(b.Body);
            host.SetBoss(new BossState(Hush.Number, new Area(1, Ground, 20, 20), BossPhase.Waiting, now, 2, 100, 10));
            host.SetBoss(Now.In(BossPhase.Fighting, now));
            Assert.AreEqual(HomeResult.Bun, HomeAnswers(a));
            host.SetBoss(Now.In(BossPhase.Lost, now));

            HostTime(taken + 300);
            Assert.AreEqual(HomeResult.Bun, HomeAnswers(a), "still warm, and no trip gave it more time");
            HostTime(taken + 300.1);
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(a));
            SendHeld(a);
            Play(3.2);
            Assert.AreEqual(HomeResult.Arrived, a.Guest.HomeAnswer);
            Assert.AreEqual(1, HostsBag(a).CountOf(ItemKind.ColdBun));
        }

        [Test]
        public void AWarmBunOnTheirButtonMouseStopsGoingHomeToo()
        {
            SetupPegAndCrumb();
            float crumb = host.Counters(BakerKind).Value.X;
            Pc thrower = JoinedHere(2, crumb, With()), keeper = MouseKeeper(x: crumb + 9);
            IReadOnlyList<Helper> mice = CallMice(keeper);
            Assert.AreEqual(Refusal.None, AskQuestSync(thrower, QuestWish.TakeBun));
            thrower.Guest.Throw(FindPlace(thrower, ItemKind.Bun), 1, crumb + 2, Ground + 0.4f, thrower.Body);
            int bun = loose.Ids.Single(id => loose[id].Kind == ItemKind.Bun);
            loose.MoveTo(bun, OnGround((int)crumb + 2));
            PlayUntil(() => mice.Any(mouse => mouse.Carries == ItemKind.Bun), 2.5);
            // Far enough that it is still on its way when the answer comes.
            PutPlayerAt(keeper, mice.Single(mouse => mouse.Carries == ItemKind.Bun).X + 13);
            Assert.AreEqual(HomeResult.Bun, HomeAnswers(keeper));
            Assert.AreEqual((1, 0), (mice.Count(mouse => mouse.Carries == ItemKind.Bun), HostsBag(keeper).CountOf(ItemKind.Bun)));
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(thrower));
        }
    }
}
