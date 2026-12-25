using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        [Test]
        public void PantomimeCamelHasTheDunesNumbers()
        {
            var row = Sheets.Table(Sheets.Read("docs/sandbox/first-lands-mobs.md"), "## The numbers")
                .Single(line => line[1] == "Pantomime Camel");
            Mob line = Mob.Of((MobKind)42);
            CollectionAssert.AreEqual(row, new[] { $"{(int)line.Kind}", line.Name, "night", "walk",
                $"{line.Health} ({line.Hits})", $"{line.Hit}", FormattableString.Invariant($"{line.Width} × {line.Height}"),
                $"{line.Speed}", FormattableString.Invariant($"{line.Warning}, then 0.6"),
                FormattableString.Invariant($"{line.Rest}"), $"{line.Sight}", "Noose 5 far, pulls, kicks 2 far" });
            Assert.AreEqual((true, 2, 6), (line.Walks, line.Stage, line.Coins));
        }

        [Test]
        public void CamelRollsBothSpecialsSeparately()
        {
            var drops = MobDrops.LinesOf(MobKind.PantomimeCamel);
            Assert.AreEqual(5, drops.Count);
            Assert.AreEqual((ItemKind.Sacking, 2, 4, Odds.Always), (drops[1].Item, drops[1].Least, drops[1].Most, drops[1].Odds));
            Assert.AreEqual((ItemKind.Button, 3, 3, new Odds(1, 3)), (drops[2].Item, drops[2].Least, drops[2].Most, drops[2].Odds));
            foreach (var pair in new[] { (3, ItemKind.WoodenHead), (4, ItemKind.CamelSpit) })
            {
                var line = drops[pair.Item1];
                Assert.AreEqual(pair.Item2, line.Item);
                Assert.AreEqual(new Odds(1, 25, 50), line.Odds);
                Assert.AreEqual(Counter.Mob(line.Item), line.Counter);
            }
        }

        private int CamelAt(float x = 160) => Mobs.Add(new MobState(MobKind.PantomimeCamel, x, Ground + 0.95f, false));

        private void CamelSteps(AttackTurns turns, int ticks)
        {
            for (int i = 0; i < ticks; i++)
            {
                PlayATick();
                host.StepCamels(turns);
            }
        }

        [Test]
        public void CamelWarnsAlongOneLineAndCatchesTheFirstToCrossIt()
        {
            Pc reed = Joined(1, 165), wick = Joined(2, 169);
            int id = CamelAt();
            var turns = new AttackTurns();
            host.StepCamels(turns);
            Assert.AreEqual((MobAct.Warns, true, 165f, reed.Body.Y), (Mobs[id].Act, Mobs[id].FacesRight, Mobs[id].AimX, Mobs[id].AimY));
            host.See(1, new Body(167, reed.Body.Y, 1, 1));
            host.See(2, wick.Body = new Body(163.5f, Ground + 1, 0.8f, 0.8f));
            CamelSteps(turns, 34);
            Assert.AreEqual((MobAct.Warns, 165f), (Mobs[id].Act, Mobs[id].AimX));
            CamelSteps(turns, 6);
            Assert.AreEqual(MobAct.Noose, Mobs[id].Act);
            CamelSteps(turns, 10);
            Assert.AreEqual((MobAct.Tight, true, 100), (Mobs[id].Act, turns.Has(id), Life(2).Health));
            Assert.AreEqual(2, reed.Guest.CaughtBy(id));
            Body pulled = wick.Guest.StepNoose(wick.Body, now, 0.1f, dash: false);
            Assert.AreEqual(0.5, Math.Sqrt(Math.Pow(pulled.X - wick.Body.X, 2) + Math.Pow(pulled.Y - wick.Body.Y, 2)), 0.0001);
            Assert.AreEqual(reed.Body, reed.Guest.StepNoose(reed.Body, now, 0.1f, dash: false));
            Assert.AreEqual(pulled, wick.Guest.StepNoose(pulled, now, Tick, dash: true));
            Assert.IsNull(wick.Guest.CaughtBy(id));
            CamelSteps(turns, 15);
            Assert.AreEqual((MobAct.Rests, false, 100), (Mobs[id].Act, turns.Has(id), Life(2).Health));
            Assert.IsNull(reed.Guest.CaughtBy(id));
        }

        [Test]
        public void CamelWarnsBothWaysOnReleaseAndOnlyHitsWhoIsThereAtTheKick()
        {
            Pc reed = Joined(1, 165), wick = Joined(2, 153), middle = Joined(3, 170);
            var turns = new AttackTurns();
            int id = CamelAt();
            host.StepCamels(turns);
            CamelSteps(turns, 57);
            Body stopped = reed.Guest.StepNoose(reed.Body, now, 1, dash: false);
            Assert.AreEqual(0.5, Math.Sqrt(Math.Pow(stopped.X - 161.2, 2) + Math.Pow(stopped.Y - Ground - 1.5, 2)), 0.0001);
            host.See(1, stopped);
            host.See(2, new Body(157, Ground + 0.4f, 0.8f, 0.8f));
            host.See(3, new Body(160, Ground + 0.4f, 0.8f, 0.8f));
            CamelSteps(turns, 30);
            Assert.AreEqual((MobAct.Kicks, true, 100), (Mobs[id].Act, turns.Has(id), Life(1).Health));
            CamelSteps(turns, 1);
            Assert.AreEqual((MobAct.Rests, false, 74, 74, 100), (Mobs[id].Act, turns.Has(id), Life(1).Health, Life(2).Health, Life(3).Health));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void AThreadTapOnTheCamelHeadByEitherPlayerBlindsItWithoutAnotherRest(bool captive)
        {
            Pc reed = Joined(1, 165), friend = Joined(2, 169);
            var turns = new AttackTurns();
            int id = CamelAt();
            host.StepCamels(turns);
            CamelSteps(turns, 57);
            Move(friend, 160);
            Pc who = captive ? reed : friend;
            Assert.AreEqual(1, who.Guest.CaughtBy(id));
            Assert.AreEqual(Refusal.NothingThere, who.Guest.Hold(ThreadEnd.OnCamelHead(id), who.Body));
            Assert.AreEqual(Refusal.None, who.Guest.Pull(ThreadEnd.OnCamelHead(id), who.Body));
            CamelSteps(turns, 18);
            Assert.AreEqual((MobAct.Blind, false, 80), (Mobs[id].Act, turns.Has(id), Mobs[id].Health));
            Assert.IsNull(reed.Guest.CaughtBy(id));
            Assert.AreEqual(MobAct.Blind, reed.Guest.Mobs[id].Act);
            double start = Mobs[id].Since;
            while (now + Tick < start + 3 - 0.0001)
                CamelSteps(turns, 1);
            Assert.AreEqual(MobAct.Blind, Mobs[id].Act);
            CamelSteps(turns, 1);
            Assert.AreEqual(MobAct.Goes, Mobs[id].Act);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void ABlowAcrossTheCamelRopeCutsItAndAButtonHitAlsoHurts(bool buttons)
        {
            Pc reed = Joined(1, 165, Armed()), friend = Joined(2, 169, Armed());
            var turns = new AttackTurns();
            int id = CamelAt();
            host.StepCamels(turns);
            CamelSteps(turns, 57);
            Move(friend, buttons ? 159 : 163);
            Assert.AreEqual(1, friend.Guest.CaughtBy(id));
            HitTarget where = Camel.Touches(id, Mobs[id], new Body(buttons ? 160 : 163, Ground + 1, 0.5f, 1), reed.Body).Value;
            Assert.AreEqual(buttons ? 1 : 2, where.Part);
            Hit(reed, Swing(reed), HitTarget.Mob(id, Camel.Rope));
            Fight(0.24, () => host.StepCamels(turns));
            Assert.AreEqual(MobAct.Tight, Mobs[id].Act, "they cannot cut their own rope");
            Hit(friend, Swing(friend), where);
            Fight(0.5, () => host.StepCamels(turns));
            Assert.AreEqual((MobAct.Rests, false, buttons ? 70 : 80, 100), (Mobs[id].Act, turns.Has(id), Mobs[id].Health, Life(1).Health));
            Assert.IsNull(reed.Guest.CaughtBy(id));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void CamelMissesAtNewCoverOrTheWarnedDistance(bool block)
        {
            Pc reed = Joined(1, 165);
            var turns = new AttackTurns();
            int id = CamelAt();
            host.StepCamels(turns);
            if (block)
                truth[new Spot(163, Ground + 1)] = new Block(BlockKind.Stone);
            else
                Move(reed, 166);
            CamelSteps(turns, 55);
            Assert.AreEqual((MobAct.Rests, false), (Mobs[id].Act, turns.Has(id)));
        }

        [Test]
        public void TheCamelLosesItsTurnEvenIfTheCaughtPlayerNeverAnswers()
        {
            Joined(1, 165);
            var turns = new AttackTurns();
            int id = CamelAt();
            host.StepCamels(turns);
            CamelSteps(turns, 55);
            double since = Mobs[id].Since;
            while (now + Tick < since + 1.2 - 0.0001)
                CamelSteps(turns, 1);
            Assert.AreEqual(MobAct.Tight, Mobs[id].Act);
            CamelSteps(turns, 1);
            Assert.AreEqual((MobAct.Rests, false), (Mobs[id].Act, turns.Has(id)));
        }

        [Test]
        public void OnlyTheCaptiveCanDashOutAndAnOldCamelCatchCannotComeBack()
        {
            Pc reed = Joined(1, 165), friend = Joined(2, 169);
            var turns = new AttackTurns();
            int id = CamelAt();
            host.StepCamels(turns);
            CamelSteps(turns, 57);
            byte[] start = reed.ToGuest.Sent.Last(m => m[0] == 129);
            reed.Guest.StepNoose(reed.Body, now, Tick, true);
            byte[] dash = reed.ToHost.Sent.Last(m => m[0] == 56);
            reed.ToHost.Cut();
            reed.Guest.Hear(start);
            Assert.IsNull(reed.Guest.CaughtBy(id));
            var wrong = (byte[])dash.Clone();
            BitConverter.GetBytes((ushort)2).CopyTo(wrong, 1);
            host.Hear(2, wrong);
            Assert.AreEqual(MobAct.Tight, Mobs[id].Act);
            host.Hear(1, dash);
            Assert.AreEqual(MobAct.Rests, Mobs[id].Act);
            CamelSteps(turns, 80);
            Assert.AreEqual(MobAct.Goes, Mobs[id].Act);
            CamelSteps(turns, 58);
            Assert.AreEqual(1, reed.Guest.CaughtBy(id));
            BitConverter.GetBytes(1000).CopyTo(dash, 3);
            host.Hear(1, dash);
            Assert.AreEqual(MobAct.Tight, Mobs[id].Act);
            host.Hurt(1, 200, HurtFrom.NoArmourHelps);
            Assert.AreEqual((MobAct.Rests, false), (Mobs[id].Act, turns.Has(id)));
            Play(0.4);
            Assert.IsNull(friend.Guest.CaughtBy(id));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void AWallAcrossATightCamelRopeOrDepartureLetsGo(bool wall)
        {
            Pc reed = Joined(1, 165);
            var turns = new AttackTurns();
            int id = CamelAt();
            host.StepCamels(turns);
            CamelSteps(turns, 57);
            Assert.AreEqual(1, reed.Guest.CaughtBy(id));
            if (wall)
            {
                Wall(163);
                CamelSteps(turns, 1);
            }
            else
                Leave(reed);
            Assert.AreEqual((MobAct.Rests, false), (Mobs[id].Act, turns.Has(id)));
        }

        [Test]
        public void ACamelCanOnlyWarnInSightAndTheTurnEndsIfItIsMoved()
        {
            Pc reed = Joined(1, 165);
            var turns = new AttackTurns();
            int id = CamelAt();
            Wall(163);
            host.StepCamels(turns);
            Assert.IsFalse(turns.Has(id));
            Move(reed, 153);
            host.StepCamels(turns);
            Assert.IsFalse(turns.Has(id));
            Move(reed, 155);
            host.StepCamels(turns);
            Assert.AreEqual((MobAct.Warns, false), (Mobs[id].Act, Mobs[id].FacesRight));
            Mobs.Set(id, Mobs[id].At(161, Mobs[id].Y, false));
            CamelSteps(turns, 1);
            Assert.AreEqual((MobAct.Rests, false), (Mobs[id].Act, turns.Has(id)));
        }

        [Test]
        public void CamelKicksEndAtCoverAndTheRopeIsThinnerThanTheLoop()
        {
            int id = CamelAt();
            MobState it = Mobs[id].At(160, Ground + 0.95f, true).Doing(MobAct.Tight, 1);
            Wall(162);
            Assert.AreEqual(0.8f, Camel.Kick(it, truth, objects, true).Width, 0.0001);
            Assert.AreEqual(2, Camel.Kick(it, truth, objects, false).Width);
            Assert.AreEqual(1.4f, Camel.Kick(it, truth, objects, false).Height);
            var friend = new Body(165, Ground + 1.5f, 1, 1);
            HitTarget? At(float y) => Camel.Touches(id, it, new Body(163, Ground + y, 0.1f, 0.1f), friend);
            Assert.IsNull(At(1.71f));
            Assert.AreEqual(Camel.Rope, At(1.69f).Value.Part);
            Assert.AreEqual(Camel.Buttons, Camel.Touches(id, it, new Body(160.24f, Ground + 1, 0.01f, 1)).Value.Part);
            Assert.AreEqual(0, Camel.Touches(id, it, new Body(160.26f, Ground + 1, 0.01f, 1)).Value.Part);
        }

        [Test]
        public void TheCamelSeesNoOneThroughAShutDoor()
        {
            Joined(1, 165);
            objects.Put(new WorldObject(ObjectKind.Door, new Spot(163, Ground)));
            int id = CamelAt();
            host.StepCamels(new AttackTurns());
            Assert.AreEqual(MobAct.Goes, Mobs[id].Act);
        }

        [Test]
        public void TheCamelOwnerStopsAtAShoulderEvenWithAClearRope()
        {
            Pc reed = JoinedHere(1, 165, Armed());
            var turns = new AttackTurns();
            int id = CamelAt();
            host.StepCamels(turns);
            CamelSteps(turns, 57);
            Assert.AreEqual(1, reed.Guest.CaughtBy(id));
            truth[new Spot(163, Ground + 2)] = new Block(BlockKind.Stone);
            Body stopped = reed.Guest.StepNoose(new Body(165, Ground + 1.5f, 0.8f, 1.6f), now, 1, false);
            Assert.AreEqual(164.4, stopped.X, 0.001);
            Assert.IsNull(reed.Guest.CaughtBy(id));
            Assert.AreEqual(MobAct.Rests, Mobs[id].Act);
        }

        [Test]
        public void AShotCanCutTheCamelRopeWithoutHurtingEitherEnd()
        {
            Joined(1, 165);
            Pc wick = Joined(2, 169, Armed(ItemKind.StayThere));
            var turns = new AttackTurns();
            int id = CamelAt();
            host.StepCamels(turns);
            CamelSteps(turns, 57);
            Move(wick, 163);
            Hit(wick, Swing(wick, ItemKind.StayThere), HitTarget.Mob(id, Camel.Rope));
            Fight(0.4, () => host.StepCamels(turns));
            Assert.AreEqual((MobAct.Rests, 80, 100), (Mobs[id].Act, Mobs[id].Health, Life(1).Health));
        }

        [TestCase("dash")]
        [TestCase("cut")]
        [TestCase("tap")]
        public void EscapeMidwayThroughAMovingCamelPullOnTheSlowLine(string escape)
        {
            Pc reed = Joined(1, 166), wick = Joined(2, 169, Armed());
            var turns = new AttackTurns();
            int id = CamelAt();
            host.StepCamels(turns);
            CamelSteps(turns, 60);
            Assert.AreEqual(1, reed.Guest.CaughtBy(id));
            Move(wick, 162);
            void Step()
            {
                host.StepCamels(turns);
                Assert.AreNotEqual(MobAct.Kicks, Mobs[id].Act);
                reed.Body = reed.Guest.StepNoose(reed.Body, now, Tick, false);
                host.See(1, reed.Body);
            }
            Fight(0.36, Step);
            Assert.That(reed.Body.X, Is.InRange(164f, 164.5f));
            if (escape == "dash")
            {
                reed.Guest.StepNoose(reed.Body, now, Tick, true);
                Assert.IsNull(reed.Guest.CaughtBy(id));
            }
            else if (escape == "tap")
                Assert.AreEqual(Refusal.None, wick.Guest.Pull(ThreadEnd.OnCamelHead(id), wick.Body));
            else
                Hit(wick, Swing(wick), HitTarget.Mob(id, Camel.Rope));
            Fight(0.9, Step);
            Assert.AreEqual(escape == "tap" ? MobAct.Blind : MobAct.Rests, Mobs[id].Act);
            Assert.IsFalse(turns.Has(id));
            Assert.IsNull(reed.Guest.CaughtBy(id));
            Assert.AreEqual(100, Life(1).Health);
        }

        [Test]
        public void AHitDuringTheCamelPullLeavesTwentyAndNineteenEvenForALateGuest()
        {
            Pc reed = Joined(1, 165), wick = Joined(2, 169, Armed());
            int id = CamelAt();
            Mobs.Set(id, Mobs[id].With(49));
            var turns = new AttackTurns();
            host.StepCamels(turns);
            CamelSteps(turns, 57);
            Move(wick, 159);
            Assert.AreEqual(1, wick.Guest.CaughtBy(id));
            Assert.AreEqual(Refusal.None, wick.Guest.Hold(ThreadEnd.OnMob(id), wick.Body));
            CamelSteps(turns, 10);
            Assert.AreEqual(1, host.HoldersOf(ThreadEnd.OnMob(id)).Count);
            Hit(wick, Swing(wick), HitTarget.Mob(id));
            Fight(0.4, () => host.StepCamels(turns));
            Assert.AreEqual(2, Mobs.Ids.Count());
            Assert.IsFalse(turns.Has(id));
            Assert.IsNull(reed.Guest.CaughtBy(id));
            Assert.IsEmpty(host.HoldersOf(ThreadEnd.OnMob(id)));
            Assert.AreEqual(0, wick.Character.Coins);
            Pc late = Joined(3, 161);
            foreach (Pc pc in new[] { reed, wick, late })
            {
                var halves = pc.Guest.Mobs.Values.OrderByDescending(m => m.X).ToArray();
                Assert.AreEqual(2, halves.Length);
                Assert.AreEqual((20, 1f, 1.9f, 5f), (halves[0].Health, halves[0].Line.Width, halves[0].Line.Height, halves[0].Line.Speed));
                Assert.AreEqual((19, 1f, 1.4f, 6f), (halves[1].Health, halves[1].Line.Width, halves[1].Line.Height, halves[1].Line.Speed));
                Assert.AreEqual(160.7, halves[0].X, 0.001);
                Assert.AreEqual(159.3, halves[1].X, 0.001);
                foreach (MobState half in halves)
                {
                    Assert.AreEqual(MobAct.Rests, half.Act);
                    Assert.AreEqual(Ground, half.Y - half.Line.Height / 2, 0.001);
                }
            }
        }

        private (int Front, int Back) SplitAtForty(Pc player)
        {
            int id = CamelAt();
            Mobs.Set(id, Mobs[id].With(50));
            Hit(player, Swing(player), HitTarget.Mob(id));
            Fight(0.4);
            Assert.AreEqual(2, Mobs.Ids.Count());
            return (Mobs.Ids.Single(i => Mobs[i].Form == MobForm.Front), Mobs.Ids.Single(i => Mobs[i].Form == MobForm.Back));
        }

        [Test]
        public void BothCamelHalvesTogetherTakeOnePlaceEvenWhenTheyRunApart()
        {
            Dunes();
            Pc reed = Joined(1, 159, Armed());
            var (front, back) = SplitAtForty(reed);
            Dummy(155);
            Assert.AreEqual(3, Tracks(reed).Count, "two places taken, three still free");
            foreach (int trail in Mobs.Ids.Where(i => Mobs[i].Kind == MobKind.NobodysTracks).ToArray())
                host.MobTakenAway(trail);
            Mobs.Set(front, Mobs[front].At(70, Mobs[front].Y, false));
            Dummy(156);
            Assert.IsEmpty(Tracks(reed), "the back alone still takes one nearby place");
        }

        [TestCase(true)]
        [TestCase(false)]
        public void OneCamelRewardAcrossBothHalvesAndTheOriginalBody(bool frontFirst)
        {
            Pc reed = Joined(1, 159, Armed()), wick = Joined(2), gold = Joined(3);
            var (front, back) = SplitAtForty(reed);
            int first = frontFirst ? front : back, last = frontFirst ? back : front;
            var lucky = new Rolls(n => 0);
            host.MobBeaten(first, new[] { 2 }, lucky, player => 0);
            Play(0.3);
            Assert.AreEqual((0, 0), (reed.Character.Coins, wick.Character.Coins));
            Leave(wick);
            Pc stranger = Joined(2), returned = Joined(4, character: new SavedCharacter(wick.Character.Id, "Reed", Bag.ToStartWith()));
            host.MobBeaten(last, new[] { 3, 3 }, lucky, player => 0);
            Play(0.4);
            Assert.AreEqual(0, stranger.Character.Coins);
            foreach (Pc pc in new[] { reed, returned, gold })
            {
                Assert.AreEqual(6, pc.Character.Coins);
                Assert.AreEqual(2, pc.Character.Bag.CountOf(ItemKind.Sacking));
                Assert.AreEqual(1, pc.Character.Bag.CountOf(ItemKind.WoodenHead));
                Assert.AreEqual(1, pc.Character.Bag.CountOf(ItemKind.CamelSpit));
            }
        }

        private void RestOfCamel(AttackTurns turns, int half)
        {
            double end = Mobs[half].Since + 1.6;
            while (now + Tick < end - 0.0001)
                CamelSteps(turns, 1);
            Assert.AreEqual(MobAct.Rests, Mobs[half].Act);
            CamelSteps(turns, 1);
            Assert.AreEqual(MobAct.Goes, Mobs[half].Act);
        }

        [Test]
        public void CamelHalvesTakeSeparateTurnsAndOnlyTheBackKicks()
        {
            Pc reed = Joined(1, 159, Armed());
            var (front, back) = SplitAtForty(reed);
            Move(reed, 158.5f);
            var turns = new AttackTurns();
            RestOfCamel(turns, front);
            CamelSteps(turns, 1);
            Assert.AreEqual((MobAct.Warns, MobAct.Kicks), (Mobs[front].Act, Mobs[back].Act));
            Assert.IsTrue(turns.Has(front) && turns.Has(back));
            Assert.AreEqual(1.5f, Camel.Kick(Mobs[back], truth, objects, false).Width, 0.001);
            CamelSteps(turns, 29);
            Assert.AreEqual(100, Life(1).Health);
            CamelSteps(turns, 1);
            Assert.AreEqual((74, true, false), (Life(1).Health, turns.Has(front), turns.Has(back)));
            CamelSteps(turns, 13);
            Assert.AreEqual(MobAct.Tight, Mobs[front].Act);
            Assert.AreEqual(1, reed.Guest.CaughtBy(front));
            host.See(1, new Body(158.4f, Ground + 1.5f, 0.8f, 0.8f));
            CamelSteps(turns, 1);
            Assert.AreEqual((MobAct.Rests, false), (Mobs[front].Act, turns.Has(front)));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void TheCamelBackRunsAtSixAndTurnsAtWallsAndEdges(bool wall)
        {
            Pc reed = Joined(1, 159, Armed());
            var (front, back) = SplitAtForty(reed);
            Move(reed, 145);
            if (wall)
                Wall(164);
            else
                truth[new Spot(164, Ground - 1)] = default;
            var turns = new AttackTurns();
            RestOfCamel(turns, back);
            CamelSteps(turns, 15);
            Assert.AreEqual(162.5, Mobs[back].X, 0.001);
            CamelSteps(turns, 10);
            Assert.IsFalse(Mobs[back].FacesRight);
            Assert.LessOrEqual(Mobs[back].X, 163.5f);
            CamelSteps(turns, 10);
            Assert.Less(Mobs[back].X, 162.5f);
            Assert.AreEqual(MobForm.Back, reed.Guest.Mobs[back].Form);
            Assert.AreEqual(0, Camel.Touches(back, Mobs[back], Mobs[back].Room).Value.Part);
            Assert.IsFalse(turns.Has(back));
        }

        [Test]
        public void OnlyTheFrontSurvivesTheLastPointOfACamel()
        {
            Pc reed = Joined(1, 159, Armed());
            int id = CamelAt();
            Mobs.Set(id, Mobs[id].With(11));
            Hit(reed, Swing(reed), HitTarget.Mob(id));
            Fight(0.4);
            int front = Mobs.Ids.Single();
            Assert.AreEqual((MobForm.Front, 1), (Mobs[front].Form, Mobs[front].Health));
            Assert.AreEqual(Camel.Buttons, Camel.Touches(front, Mobs[front], Mobs[front].Room).Value.Part);
            Hit(reed, Swing(reed), HitTarget.Mob(front));
            Fight(0.4);
            Assert.IsEmpty(Mobs.Ids);
            Assert.AreEqual(6, reed.Character.Coins);
        }

        [Test]
        public void ADeadCamelAtFortyOnePaysOnceAndNeverSplits()
        {
            Pc reed = Joined(1, 158, Armed(ItemKind.LowNote));
            int id = CamelAt();
            Mobs.Set(id, Mobs[id].With(41));
            Fight(0.3);
            Hit(reed, ThrowsLight(reed, ItemKind.LowNote), HitTarget.Mob(id));
            Fight(0.5);
            Assert.IsEmpty(Mobs.Ids);
            Assert.IsEmpty(reed.Guest.Mobs);
            Assert.AreEqual(6, reed.Character.Coins);
        }

        [TestCase(80)]
        [TestCase(81)]
        public void FireCanSplitACamelAndTheNewBodiesDoNotBurn(int health)
        {
            Pc reed = Joined(1, 158, Armed(ItemKind.PocketCandle));
            int id = CamelAt();
            Mobs.Set(id, Mobs[id].With(health));
            Fight(0.3);
            SetsAlight(reed, HitTarget.Mob(id));
            Fight(0.4);
            if (health == 81)
                Assert.AreEqual((41, MobForm.Whole, true), (Mobs[id].Health, Mobs[id].Form, Mobs[id].Lasting.Burns(now)));
            Fight(4);
            Assert.AreEqual(2, Mobs.Ids.Count());
            foreach (int half in Mobs.Ids)
            {
                Assert.AreEqual(20, Mobs[half].Health);
                Assert.AreEqual(default(Lasting), reed.Guest.Mobs[half].Lasting);
            }
        }

        [Test]
        public void ACamelHalfThatGoesAwayAliveLeavesNoReward()
        {
            Pc reed = Joined(1, 159, Armed());
            var (front, back) = SplitAtForty(reed);
            host.MobTakenAway(front);
            host.MobBeaten(back, new[] { 1 }, new Rolls(n => 0), player => 0);
            Play(0.4);
            Assert.AreEqual(0, reed.Character.Coins);
        }

        [Test]
        public void AGuestRejectsAnUnknownCamelFormAndAHalfOfAnotherMob()
        {
            Pc reed = Joined(1, 159);
            int id = CamelAt();
            Play(0.3);
            byte[] message = reed.ToGuest.Sent.Last(m => m[0] == 75).ToArray();
            MobState before = reed.Guest.Mobs[id];
            BitConverter.GetBytes(200f).CopyTo(message, 6);
            message[message.Length - 1] = 255;
            reed.Guest.Hear(message);
            Assert.AreEqual(before, reed.Guest.Mobs[id]);
            message[5] = (byte)MobKind.Trundler;
            message[message.Length - 1] = (byte)MobForm.Back;
            reed.Guest.Hear(message);
            Assert.AreEqual(before, reed.Guest.Mobs[id]);
        }

        [Test]
        public void TheCamelFrontCanLoseItsHeadAndTheBackHasNoButtons()
        {
            Pc reed = Joined(1, 159, Armed());
            var (front, back) = SplitAtForty(reed);
            var answers = AnswersOf(reed);
            Hit(reed, Swing(reed), HitTarget.Mob(back, Camel.Buttons));
            Fight(0.4);
            Assert.AreEqual(HitRefusal.NothingThere, answers.Single().Answer.Refusal);
            host.MobTakenAway(back);
            Move(reed, 155);
            var turns = new AttackTurns();
            RestOfCamel(turns, front);
            CamelSteps(turns, 58);
            Assert.AreEqual(1, reed.Guest.CaughtBy(front));
            Assert.AreEqual(Refusal.None, reed.Guest.Pull(ThreadEnd.OnCamelHead(front), reed.Body));
            CamelSteps(turns, 15);
            Assert.AreEqual((MobAct.Blind, MobForm.Front), (Mobs[front].Act, reed.Guest.Mobs[front].Form));
        }

        [Test]
        public void PinningTheCamelFrontDuringAWarningCancelsItsTurnAndKeepsItOnTheWall()
        {
            Pc reed = Joined(1, 159, Armed());
            var (front, back) = SplitAtForty(reed);
            host.MobTakenAway(back);
            Pc shot = Shooter(158, 2);
            Wall(161);
            Mobs.Set(front, Mobs[front].At(160.5f, Ground + 0.95f, false).Doing(MobAct.Goes, now));
            var turns = new AttackTurns();
            host.StepCamels(turns);
            Assert.IsTrue(turns.Has(front));
            Shoot(shot, front);
            Assert.AreEqual((MobAct.OnWall, false), (Mobs[front].Act, turns.Has(front)));
            host.StepCamels(turns);
            Assert.AreEqual((MobAct.OnWall, false), (Mobs[front].Act, turns.Has(front)));
        }

        [TestCase("dash")]
        [TestCase("tap")]
        [TestCase("fall")]
        [TestCase("leave")]
        public void AWallThatTakesTheTightCamelFrontFreesTheCaughtAndKeepsIt(string after)
        {
            Pc reed = Joined(1, 159, Armed());
            var (front, back) = SplitAtForty(reed);
            host.MobTakenAway(back);
            Pc shot = Shooter(150, 2);
            Move(reed, 157);
            Wall(161);
            Mobs.Set(front, Mobs[front].At(160.5f, Ground + 0.95f, false).Doing(MobAct.Goes, now));
            var turns = new AttackTurns();
            host.StepCamels(turns);
            for (int i = 0; i < 80 && Mobs[front].Act != MobAct.Tight; i++)
                CamelSteps(turns, 1);
            Assert.AreEqual((MobAct.Tight, true), (Mobs[front].Act, turns.Has(front)));
            CamelSteps(turns, 10);
            Assert.AreEqual((MobAct.Tight, 1), (Mobs[front].Act, reed.Guest.CaughtBy(front)));
            Move(shot, 158);
            Shoot(shot, front);
            Assert.AreEqual((MobAct.OnWall, false), (Mobs[front].Act, turns.Has(front)));
            if (after == "dash")
                // Their PC does not know of the wall yet.
                reed.Guest.StepNoose(reed.Body, now, Tick, dash: true);
            else if (after == "tap")
                shot.Guest.Pull(ThreadEnd.OnCamelHead(front), shot.Body);
            else if (after == "fall")
                host.Hurt(1, 200, HurtFrom.NoArmourHelps);
            else
                Leave(reed);
            Assert.AreEqual(MobAct.OnWall, Mobs[front].Act);
            CamelSteps(turns, 20);
            Assert.AreEqual(MobAct.OnWall, Mobs[front].Act);
            Assert.IsNull(shot.Guest.CaughtBy(front));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void TheCamelsKickStillLandsOnTheOtherWhenItsFirstAimIsGone(bool falls)
        {
            Pc reed = Joined(1, 165), wick = Joined(2, 153);
            var turns = new AttackTurns();
            int id = CamelAt();
            host.StepCamels(turns);
            CamelSteps(turns, 57);
            host.See(1, reed.Guest.StepNoose(reed.Body, now, 1, dash: false));
            host.See(2, new Body(157, Ground + 0.4f, 0.8f, 0.8f));
            CamelSteps(turns, 1);
            Assert.AreEqual(MobAct.Kicks, Mobs[id].Act);
            if (falls)
                host.Hurt(1, 200, HurtFrom.NoArmourHelps);
            else
                Leave(reed);
            Assert.AreEqual((MobAct.Kicks, true), (Mobs[id].Act, turns.Has(id)));
            CamelSteps(turns, 32);
            Assert.AreEqual((MobAct.Rests, false, 74), (Mobs[id].Act, turns.Has(id), Life(2).Health));
        }

        [Test]
        public void TheCamelsLoopStillCatchesTheOtherWhenItsFirstAimIsGone()
        {
            Pc reed = Joined(1, 165), wick = Joined(2, 169);
            var turns = new AttackTurns();
            int id = CamelAt();
            host.StepCamels(turns);
            Assert.AreEqual(MobAct.Warns, Mobs[id].Act);
            host.See(2, new Body(163.5f, Ground + 1, 0.8f, 0.8f));
            Leave(reed);
            CamelSteps(turns, 50);
            Assert.AreEqual((MobAct.Tight, true), (Mobs[id].Act, turns.Has(id)));
            Assert.AreEqual(2, wick.Guest.CaughtBy(id));
        }

        [TestCase(MobAct.Noose, false)]
        [TestCase(MobAct.Tight, false)]
        [TestCase(MobAct.Kicks, false)]
        [TestCase(MobAct.Goes, true)]
        public void JellyPushesNoCamelInItsAttack(MobAct act, bool pushed)
        {
            Pc reed = Shooter();
            int mob = Dummy(163);
            Fight(0.5);
            Mobs.Set(mob, Mobs[mob].Doing(act, now, 165, Ground + 1));
            Shoot(reed, mob);
            Ticks(20);
            Assert.AreEqual(pushed ? 1 : 0, pushes.Count);
        }

        // ---- With Under Glass and what takes a Mob along

        // The front half with Reed in its loop, and Wick with the glass far off.
        private (Pc Reed, Pc Wick, int Front, AttackTurns Turns) TightFront()
        {
            Pc reed = Joined(1, 159, Armed()), wick = Glazier(150, 2);
            var (front, back) = SplitAtForty(reed);
            host.MobTakenAway(back);
            Move(reed, 157);
            Mobs.Set(front, Mobs[front].At(160.5f, Ground + 0.95f, false).Doing(MobAct.Goes, now));
            var turns = new AttackTurns();
            host.StepCamels(turns);
            for (int i = 0; i < 80 && Mobs[front].Act != MobAct.Tight; i++)
                CamelSteps(turns, 1);
            CamelSteps(turns, 5);
            Assert.AreEqual((MobAct.Tight, true, 1), (Mobs[front].Act, turns.Has(front), reed.Guest.CaughtBy(front)));
            Mobs.Set(front, Mobs[front].With(60_000));
            return (reed, wick, front, turns);
        }

        [Test]
        public void AJarOverTheTightCamelFrontFreesTheCaughtAndStays()
        {
            var (reed, wick, front, turns) = TightFront();
            Move(wick, 158);
            ThrowsAt(wick, front);
            Assert.AreEqual((MobAct.InJar, false), (Mobs[front].Act, turns.Has(front)));
            CamelSteps(turns, 20);
            Assert.AreEqual((MobAct.InJar, front), (Mobs[front].Act, host.Jars.Single().On.Number));
            Assert.IsNull(reed.Guest.CaughtBy(front));
        }

        [Test]
        public void ACamelFrontThatIsTakenAlongInItsWarningGivesItsTurnBack()
        {
            Pc reed = Joined(1, 159, Armed());
            var (front, back) = SplitAtForty(reed);
            host.MobTakenAway(back);
            Mobs.Set(front, Mobs[front].At(163, Ground + 0.95f, false).Doing(MobAct.Goes, now));
            var turns = new AttackTurns();
            host.StepCamels(turns);
            Assert.AreEqual((MobAct.Warns, true), (Mobs[front].Act, turns.Has(front)));
            Assert.IsTrue(host.TakeAlong(front, Ball, now + 2));
            Assert.IsFalse(turns.Has(front));
            CamelSteps(turns, 20);
            Assert.AreEqual(MobAct.Along, Mobs[front].Act);
        }

        [Test]
        public void ACamelThatSplitsUnderItsHatLosesItAndItsHalvesTakeNoRing()
        {
            Pc reed = Glazier(158), wick = JoinedHere(2, 158, Armed(ItemKind.UnderGlass));
            int id = CamelAt(161), other = Dummy(164);
            Fight(0.5);
            ThrowsAt(reed, id);
            Assert.AreEqual((id, 59), (host.Jars.Single().On.Number, Mobs[id].Health));
            ThrowsAt(wick, id);
            int[] halves = Mobs.Ids.Where(i => Mobs[i].Form != MobForm.Whole).ToArray();
            CollectionAssert.AreEquivalent(new[] { 19, 19 }, halves.Select(i => Mobs[i].Health));
            Assert.AreEqual(UnderGlass.RingDamage, Lost(other), "the hat rang for it");
            Ticks(2);
            Assert.IsEmpty(host.Jars);
            Assert.IsEmpty(wick.Guest.Jars);
        }

        [TestCase(MobAct.Noose, false)]
        [TestCase(MobAct.Tight, false)]
        [TestCase(MobAct.Kicks, false)]
        [TestCase(MobAct.Goes, true)]
        public void ADraggedJarPushesNoCamelInItsAttack(MobAct act, bool pushed)
        {
            Pc reed = Glazier();
            int mob = Dummy(160);
            CaughtAndHeldFrom(reed, 156);
            Mobs.Set(mob, Mobs[mob].Doing(act, now, 165, Ground + 1));
            Ticks(40);
            Assert.AreEqual((pushed ? 1 : 0, 10), (pushes.Count, Lost(mob)));
        }

        // Reed is in the loop of a whole Camel, and Wick stands far off with this.
        private (Pc Reed, Pc Wick, int Camel) CaughtBefore(ItemKind weapon)
        {
            Pc reed = Joined(1, 165), wick = Joined(2, 169, Armed(weapon));
            var turns = new AttackTurns();
            int id = CamelAt();
            host.StepCamels(turns);
            CamelSteps(turns, 57);
            Assert.AreEqual((MobAct.Tight, 1), (Mobs[id].Act, wick.Guest.CaughtBy(id)));
            return (reed, wick, id);
        }

        [Test]
        public void ANoteThatRunsAlongTheThreadToTheCaughtCutsTheRopeThere()
        {
            var (reed, wick, id) = CaughtBefore(ItemKind.LowNote);
            Blow blow = Along(wick, ItemKind.LowNote, ThreadEnd.OnPlayer(1), reed.Body.X, reed.Body.Y);
            Fight(0.3);
            Hit(wick, blow, HitTarget.Mob(id, Camel.Rope));
            Fight(0.4);
            Assert.AreEqual((MobAct.Rests, 80, 100), (Mobs[id].Act, Mobs[id].Health, Life(1).Health));
        }

        [TestCase(163, MobAct.Rests)]
        [TestCase(154, MobAct.Tight)]
        public void ALampOfABigPullCutsTheRopeThatItReaches(int lamp, MobAct after)
        {
            LampAt(lamp);
            var (_, wick, id) = CaughtBefore(ItemKind.BellPull);
            Hit(wick, Pulls(wick).Blow, HitTarget.Mob(id, Camel.Rope), 1 + Ground * truth.Width + lamp);
            Fight(0.4);
            Assert.AreEqual((after, 80, 100), (Mobs[id].Act, Mobs[id].Health, Life(1).Health));
        }
    }
}
