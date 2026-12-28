using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The Other Boot in the Night: what its kick and its sole do to lost things, and winning one from a Cross Boot
    // (2S-4; docs/sandbox/ticket-boot.md, sections 3 and 5).
    public sealed partial class WorldNightCrossTests
    {
        private const ItemKind Boot = ItemKind.OtherBoot;
        private static Rolls Never => new Rolls(n => n - 1);
        private static Rolls Always => new Rolls(_ => 0);

        // ---- Kicks

        private static SavedCharacter WithABoot()
        {
            Bag bag = Pockets();
            bag.Add(new Stack(Boot, 1));
            return new SavedCharacter(Guid.NewGuid(), "Booted", bag);
        }

        private Pc Kicker(bool ofAGuest)
        {
            if (ofAGuest)
                return Joined(9, 15, WithABoot());
            pcs[0].Character.Bag.Add(new Stack(Boot, 1));
            return pcs[0];
        }

        private Blow Kicks(Pc pc, float way = 1, float up = 0)
        {
            var kick = new Blow(pc.Player, ++lastUse, Boot, Boot, pc.Body.X, pc.Body.Y, up == 0 ? way : 0, up, now, facesLeft: way < 0);
            pc.Guest.Use(kick, pc.Body);
            return kick;
        }

        // To just before the boot of this player leaves the ceiling.
        private BootShadow AboutToFall(Pc pc)
        {
            Until(() =>
            {
                Apart();
                return host.BootsOf(pc.Player).Waiting != null;
            }, "the Host has its shadow", most: 0.5);
            double leaves = host.BootsOf(pc.Player).Waiting.Value.Leaves;
            Play(leaves - now - 0.001, Apart);
            return host.BootsOf(pc.Player).Waiting.Value;
        }

        // It is there and stays there until something moves it.
        private void Stands(int twin, float x, bool facesRight)
        {
            Set(twin, "X", x);
            Set(twin, "FacesRight", facesRight);
            Set(twin, "BowLeft", 10.0);
        }

        private void ComesDown(bool inOneStep, Action after = null)
        {
            for (int step = 0; step < (inOneStep ? 1 : 14); step++)
            {
                Step(inOneStep ? 0.21 : 0.015);
                after?.Invoke();
            }
        }

        [Test]
        public void AKickMovesACalmOneThreeBlocksAndPaysNothing([Values] bool ofAGuest)
        {
            Opens(LostThingKind.Boot);
            Pc pc = Kicker(ofAGuest);
            int light = 0;
            host.LightWon += (_, won) => light += won;
            Goes(pc, 9);
            Play(0.7, () =>
            {
                Apart();
                Put(a, 10, false);
            });
            pc.Answers.Clear();
            Stands(a, Plot.X + 10, false);
            Blow kick = Kicks(pc);
            pc.Guest.Hit(new WeaponHit(pc.Player, kick.Use, HitTarget.LostThing(a), now), now, pc.Body);
            pc.Guest.SendHits(now, pc.Body);
            float farthest = 0;
            Play(0.5, () => farthest = Math.Max(farthest, At(a)));
            Assert.AreEqual(13, farthest, 0.01f);
            Assert.AreEqual((HitRefusal.None, 0, 0), (pc.Answers.Single().Refusal, pc.Answers[0].Damage, pc.Answers[0].Light));
            Assert.AreEqual(0, light);
            Assert.IsEmpty(host.TakingPart.Of(a, now));
        }

        [Test]
        public void NoKickMovesOneBehindAWall([Values] bool withAWall)
        {
            Opens(LostThingKind.Boot);
            Pc wick = Kicker(false);
            Goes(wick, 8.6f);
            if (withAWall)
                for (int y = 1; y <= 2; y++)
                    saved.World[new Spot(Plot.X + 9, Ground + y)] = new Block(BlockKind.Stone);
            Play(0.7, () => Put(a, 10.45f, false));
            Set(a, "BowLeft", 10.0);
            Put(a, 10.45f, false);
            wick.Answers.Clear();
            Blow kick = Kicks(wick);
            wick.Guest.Hit(new WeaponHit(1, kick.Use, HitTarget.LostThing(a), now), now, wick.Body);
            wick.Guest.SendHits(now, wick.Body);
            Assert.AreEqual(withAWall ? HitRefusal.NothingThere : HitRefusal.None, wick.Answers.Single().Refusal);
            Step(0.2);
            Assert.AreEqual(withAWall ? 10.45f : 13.45f, At(a), 0.01f);
        }

        [Test]
        public void TheBootCannotMoveACalmBootHeldOnAFriendsThread()
        {
            Opens(LostThingKind.Boot);
            Pc pc = Kicker(false), friend = JoinedHere(2, 10);
            Goes(pc, 9);
            Stands(a, Plot.X + 10, false);
            Holds(friend, a);
            ThreadEnd held = ThreadEnd.OnLostThing(a);
            Assert.AreEqual(held, host.ThreadOf(2));
            int light = 0;
            host.LightWon += (_, won) => light += won;
            Strikes(pc, a, Boot);
            Assert.AreEqual((HitRefusal.None, 0, 0), (pc.Answers.Single().Refusal, pc.Answers[0].Damage, pc.Answers[0].Light));
            BootShadow shadow = host.BootsOf(1).Waiting.Value;
            Assert.That(Now(a).X, Is.InRange(shadow.Left, shadow.Right));
            Play(1, () =>
            {
                Assert.AreEqual(10, At(a), 0.01f);
                Assert.AreEqual(held, host.ThreadOf(2));
            });
            Assert.IsTrue(host.BootsOf(1).AreNone);
            Assert.AreEqual((TwinMood.Calm, 0), (Now(a).Mood, light));
            Assert.IsEmpty(host.TakingPart.Of(a, now));
            friend.Guest.LetGo(friend.Body);
            Play(0.3);
            Assert.AreEqual(10, At(a), 0.01f, "no waiting shove after release");
        }

        // ---- The sole

        // off: how far right of the sole's middle it is. A last kick that looks the other way has no say but on a tie.
        [TestCase(0.6f, 1, 3)]
        [TestCase(-0.6f, 1, -3)]
        [TestCase(0.6f, -1, 3)]
        [TestCase(0f, 1, 3)]
        [TestCase(0f, -1, -3)]
        public void TheSoleMovesACalmOneOnceAwayFromItsMiddle(float off, float way, float goes)
        {
            foreach (bool ofAGuest in new[] { false, true })
                foreach (bool inOneStep in new[] { false, true })
                {
                    Opens(LostThingKind.Boot);
                    Pc pc = Kicker(ofAGuest);
                    int light = 0;
                    host.LightWon += (_, won) => light += won;
                    Goes(pc, 15 - way * OtherBoot.Reach);
                    Kicks(pc, way);
                    BootShadow sole = AboutToFall(pc);
                    float middle = (sole.Left + sole.Right) / 2, from = middle + off, farthest = 0;
                    Stands(a, from, goes < 0);
                    // Where they are now is nobody's concern.
                    Goes(pc, off < 0 ? 10 : 20);
                    ComesDown(inOneStep, () => farthest = Math.Max(farthest, Math.Abs(Now(a).X - from)));
                    Play(0.3, () => farthest = Math.Max(farthest, Math.Abs(Now(a).X - from)));
                    string what = $"of a Guest: {ofAGuest}, in one step: {inOneStep}";
                    Assert.AreEqual(3, farthest, 0.01f, what);
                    Assert.AreEqual(Math.Sign(goes), Math.Sign(Now(a).X - from), what);
                    Assert.AreEqual((TwinMood.Calm, 0), (Now(a).Mood, light), what);
                    Assert.IsEmpty(host.TakingPart.Of(a, now), what);
                }
        }

        [Test]
        public void StraightUpTheSoleGoesByWhereTheKickerLooked([Values(1, -1)] int way)
        {
            Opens(LostThingKind.Boot);
            Pc wick = Kicker(false);
            Goes(wick, 15);
            Kicks(wick, way, up: 1);
            BootShadow sole = AboutToFall(wick);
            Stands(a, (sole.Left + sole.Right) / 2, way < 0);
            float from = Now(a).X;
            ComesDown(true);
            Assert.AreEqual(from + 3 * way, Now(a).X, 0.01f);
        }

        [Test]
        public void OneBesideTheSoleStaysAndTwoUnderItBothGo()
        {
            Opens(LostThingKind.Boot);
            Pc wick = Kicker(false);
            Goes(wick, 13.6f);
            Kicks(wick);
            AboutToFall(wick);
            Stands(a, Plot.X + 14.5f, true);
            Stands(b, Plot.X + 15.5f, false);
            ComesDown(true);
            Assert.AreEqual((11.5f, 18.5f), ((float)Math.Round(At(a), 2), (float)Math.Round(At(b), 2)));
            Assert.AreEqual(0, host.Night.PairsScored);

            Play(1, Apart);
            Kicks(wick);
            AboutToFall(wick);
            // The sole is 2 wide, from 14 to 16.
            Stands(a, Plot.X + 16.5f, true);
            Set(b, "X", Plot.X + 27f);
            ComesDown(true);
            Assert.AreEqual(16.5f, At(a), 0.01f);
        }

        [Test]
        public void WhatTheSoleBringsToItsMateIsItsPlayersPair()
        {
            Opens(LostThingKind.Boot);
            Pc reed = Kicker(true);
            Goes(reed, 13.6f);
            Kicks(reed);
            AboutToFall(reed);
            Stands(a, Plot.X + 15.5f, true);
            Stands(b, Plot.X + 18.5f, false);
            ComesDown(false);
            Play(0.2);
            Assert.AreEqual(new[] { 9 }, scored.Single().Movers);
        }

        [Test]
        public void ACrossOneThatTheSoleCalmsLiesWhereItWas([Values] bool inOneStep)
        {
            Opens(LostThingKind.Boot);
            Pc wick = Kicker(false);
            Turns(a);
            Goes(wick, 13.6f);
            Kicks(wick);
            Play(0.59, () => PutMob(a, 25));
            PutMob(a, 15.5f);
            host.MobsThere.Set(MobOf(a), Its(a).With(1).Doing(MobAct.Goes, now));
            ComesDown(inOneStep);
            Assert.AreEqual(TwinMood.Calmed, Now(a).Mood);
            float lies = At(a);
            Assert.AreEqual(15.5f, lies, 0.8f, "it may have hopped");
            Play(0.5);
            Assert.AreEqual((TwinMood.Calmed, lies), (Now(a).Mood, At(a)));
            Assert.AreEqual(1, MissesOf(1), "who kicked had a chance");
        }

        [Test]
        public void OneThatTurnsCrossUnderTheSoleHasHadItsShare()
        {
            Opens(LostThingKind.Boot);
            Pc wick = Kicker(false);
            Goes(wick, 13.6f);
            Kicks(wick);
            BootShadow sole = AboutToFall(wick);
            Stands(a, Plot.X + 14.8f, true);
            Set(a, "TimerLeft", 0.001);
            // Its upper side is met 0.155 s after the boot has left.
            Step(sole.Leaves + 0.15 - now);
            Assert.AreEqual(TwinMood.Calm, Now(a).Mood);
            Step(0.01);
            Assert.AreEqual(TwinMood.Cross, Now(a).Mood, "it was moved, and its time was up");
            for (int step = 0; step < 6; step++)
            {
                PutMob(a, 14.8f);
                Step(0.01);
            }
            Assert.IsNull(host.BootsOf(1).Falling);
            Assert.AreEqual(35, Its(a).Health);
        }

        [Test]
        public void ItsOneBlowMovesACalmOneToo([Values(1, -1)] int way)
        {
            Opens(LostThingKind.Boot);
            foreach (float off in new[] { 2f, -2f, 0f })
            {
                Play(0.5, Apart);
                Stands(a, Plot.X + 15 + off, false);
                float goes = off == 0 ? way : Math.Sign(off);
                host.DropsBoot(1, Plot.X + 15, Ground + 1.4f, 128, facesLeft: way < 0);
                Step(0.2);
                Assert.AreEqual(15 + off + 3 * goes, At(a), 0.01f);
            }
        }

        // ---- A chance of The Other Boot

        private void Misses(int player, int times, ItemKind special = Boot)
        {
            for (int miss = 0; miss < times; miss++)
                Assert.IsFalse(host.WhoIs(player).Finds.BadLuck.Happens(new Odds(1, 1000), Counter.Mob(special), Never, 0));
        }

        private int MissesOf(int player, ItemKind special = Boot) => host.WhoIs(player).Finds.BadLuck.Misses(Counter.Mob(special));

        private static (int InTheBag, int Owed) BootsOf(SavedCharacter who) => (who.Bag.CountOf(Boot),
            who.Owed.Things.Where(one => one.Kind == Boot).Sum(one => one.Count));

        private static void Fill(Bag bag)
        {
            while (bag.Add(new Stack(ItemKind.Stone, 999)).IsNothing)
            {
            }
        }

        private static List<(int Mob, int Coins, string Things)> WhatTheyGet(Pc pc)
        {
            var got = new List<(int, int, string)>();
            pc.Guest.Got += (mob, coins, things) => got.Add((mob, coins, string.Join(" ", things.Select(one => $"{one.Kind}:{one.Count}"))));
            return got;
        }

        // The Host saves its World, then the Guest's PC its character. This is the character when its file is opened later.
        private SavedCharacter FileOf(Pc guest)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(saved, Evening);
            Play(0.4, Apart);
            new Saves(disk).Save(guest.Character, Evening);
            return new Saves(disk).OpenCharacter(guest.Character.Id).It;
        }

        [Test]
        public void OnItsFirstDefeatEachWhoTookPartHasOneChance()
        {
            Opens(LostThingKind.Boot, players: 4);
            Pc wick = pcs[0], reed = pcs[1], ash = pcs[2], gone = pcs[3];
            Misses(1, 24);
            Misses(1, 7, ItemKind.ReturnedPost);
            Misses(2, 3);
            Misses(3, 5);
            SavedCharacter left = host.WhoIs(4);
            var (wicks, reeds, ashs) = (WhatTheyGet(wick), WhatTheyGet(reed), WhatTheyGet(ash));
            Goes(ash, 28);
            Goes(gone, 28);
            int mob = Turns(a);
            PutMob(a, 10.5f);
            Goes(reed, 9.5f);
            Step(Tick);
            host.TakingPart.Hit(mob, 2);
            host.TakingPart.Hit(mob, 4);
            Assert.IsTrue(host.Hurt(2, 9999, HurtFrom.NoArmourHelps), "a Ghost by now");
            pcs.Remove(gone);
            host.Disconnect(4);
            int coins = wick.Character.Coins;
            Beats(wick, a);
            Play(0.4);
            Assert.AreEqual((0, 7, 4, 5), (MissesOf(1), MissesOf(1, ItemKind.ReturnedPost), MissesOf(2), MissesOf(3)));
            Assert.AreEqual(((1, 0), (0, 0), (0, 0)), (BootsOf(wick.Character), BootsOf(reed.Character), BootsOf(ash.Character)));
            Assert.AreEqual(new[] { (mob, 0, "OtherBoot:1") }, wicks);
            Assert.IsEmpty(reeds);
            Assert.IsEmpty(ashs);
            Assert.AreEqual(coins, wick.Character.Coins);
            Assert.AreEqual(4, reed.Character.Finds.BadLuck.Misses(Counter.Mob(Boot)), "a miss is told too");
            Assert.AreEqual(0, left.Finds.BadLuck.Misses(Counter.Mob(Boot)));
            Assert.AreEqual((true, true, false), (wick.Character.Met.Has(MobKind.CrossBoot), reed.Character.Met.Has(MobKind.CrossBoot),
                ash.Character.Met.Has(MobKind.CrossBoot)));

            // The same one again, also with whoever had none.
            Play(2.2, () => Put(b, 27, false));
            mob = Turns(a);
            host.TakingPart.Hit(mob, 3);
            Beats(wick, a);
            Assert.AreEqual((0, 4, 5), (MissesOf(1), MissesOf(2), MissesOf(3)));
            // Its mate has its own.
            mob = Turns(b);
            host.TakingPart.Hit(mob, 3);
            Beats(wick, b);
            Assert.AreEqual((1, 4, 6), (MissesOf(1), MissesOf(2), MissesOf(3)));
            Assert.AreEqual((1, 0), BootsOf(wick.Character));
        }

        // 2 in 25: under 200 of 2500, and each point of Luck adds 2.
        [TestCase(0, 199, true)]
        [TestCase(0, 200, false)]
        [TestCase(10, 219, true)]
        [TestCase(10, 220, false)]
        public void TheOddsAreThoseOfARareNight(int luck, int drawn, bool wins)
        {
            Opens(LostThingKind.Boot);
            var asked = new List<int>();
            host.Luck = _ => luck;
            host.Rolls = new Rolls(n =>
            {
                asked.Add(n);
                return Math.Min(drawn, n - 1);
            });
            Turns(a);
            asked.Clear();
            Beats(pcs[0], a);
            Assert.AreEqual(new[] { 2500 }, asked);
            Assert.AreEqual(wins ? (1, 0, 0) : (0, 0, 1), (BootsOf(pcs[0].Character).InTheBag, BootsOf(pcs[0].Character).Owed, MissesOf(1)));
        }

        [Test]
        public void TheTwentyFifthIsSureAlsoLaterOrInAnotherWorld([Values] bool elsewhere)
        {
            Opens(LostThingKind.Boot);
            SavedCharacter who = new SavedCharacter(Guid.NewGuid(), "Reed", Pockets());
            Pc reed = Joined(2, 15, who);
            Misses(2, 23);
            Turns(a);
            Beats(reed, a);
            Play(0.4);
            Assert.AreEqual((24, 24, 0), (MissesOf(2), who.Finds.BadLuck.Misses(Counter.Mob(Boot)), BootsOf(who).InTheBag));
            who = FileOf(reed);
            if (elsewhere)
            {
                pcs.Remove(reed);
                host.Disconnect(2);
                Opens(LostThingKind.Boot);
            }
            else
            {
                Reopens();
                JoinedHere(1);
            }
            reed = Joined(2, 15, who);
            Assert.AreEqual(24, MissesOf(2));
            Turns(b);
            Beats(reed, b);
            Assert.AreEqual((0, (1, 0)), (MissesOf(2), BootsOf(who)));
        }

        [Test]
        public void WithAFullBagItIsOwed([Values] bool ofAGuest)
        {
            Opens(LostThingKind.Boot, players: 2);
            Pc pc = pcs[ofAGuest ? 1 : 0];
            SavedCharacter there = host.WhoIs(pc.Player);
            var got = WhatTheyGet(pc);
            Fill(there.Bag);
            Misses(pc.Player, 24);
            int mob = Turns(a);
            Beats(pc, a);
            Play(0.4);
            Assert.AreEqual((0, 1), BootsOf(there));
            Assert.AreEqual((0, 1), BootsOf(pc.Character));
            Assert.AreEqual(0, MissesOf(pc.Player));
            Assert.AreEqual(new[] { (mob, 0, "OtherBoot:1") }, got);
            there.Bag.Put(Enumerable.Range(0, Bag.Places).First(place => there.Bag[place].Kind == ItemKind.Stone), default);
            there.TakeOwed();
            Assert.AreEqual((1, 0), BootsOf(there));
        }

        // The Host has given and saved it. Then the line breaks before their PC hears a word.
        [Test]
        public void AWinThatTheyNeverHeardOfIsTheirsOnce([Values] bool withAFullBag, [Values] bool isOpenedAgain)
        {
            Opens(LostThingKind.Boot);
            var who = new SavedCharacter(Guid.NewGuid(), "Reed", Pockets());
            for (int miss = 0; miss < 24; miss++)
                who.Finds.BadLuck.Happens(new Odds(1, 1000), Counter.Mob(Boot), Never, 0);
            if (withAFullBag)
                Fill(who.Bag);
            Pc reed = Joined(2, 15, who);
            who = FileOf(reed);
            Turns(a);
            reed.ToGuest = new PretendLine(999, _ => { });
            Beats(reed, a);
            (int, int) one = withAFullBag ? (0, 1) : (1, 0);
            Assert.AreEqual((one, (0, 0)), (BootsOf(host.WhoIs(2)), BootsOf(who)));
            Assert.AreEqual(24, who.Finds.BadLuck.Misses(Counter.Mob(Boot)));
            if (isOpenedAgain)
            {
                Reopens();
                JoinedHere(1);
            }
            else
            {
                new Saves(new PretendDisk()).Save(saved, Evening);
                pcs.Remove(reed);
                host.Disconnect(2);
            }
            reed = Joined(2, 15, who);
            Assert.AreEqual((one, one, 0), (BootsOf(host.WhoIs(2)), BootsOf(who), MissesOf(2)));
            Until(() => Now(a).Mood == TwinMood.Calm, "it gets up");
            Put(a, 5, true);
            Put(b, 27, false);
            Turns(a);
            Beats(reed, a);
            Assert.AreEqual((one, 0), (BootsOf(who), MissesOf(2)), "it had been beaten");
        }

        [Test]
        public void BeatenByAHelperWhileAllStandStillItIsNobodysMiss()
        {
            Opens(LostThingKind.Boot);
            host.Rolls = Always;
            Misses(1, 24);
            Play(StillWatch.StillAfter + 1, Apart, 0.1);
            if (Now(a).Mood != TwinMood.Cross)
                Turns(a);
            host.MobBeaten(MobOf(a), new[] { 1 }, Always, _ => 0, byHelper: true);
            Assert.AreEqual((24, (0, 0)), (MissesOf(1), BootsOf(pcs[0].Character)));
        }

        [Test]
        public void AnUmbrellaGivesNoneAndIsNoMiss([Values] bool ofAGuest)
        {
            Opens(LostThingKind.Umbrella, players: 2);
            Pc pc = pcs[ofAGuest ? 1 : 0];
            host.Rolls = Always;
            Misses(pc.Player, 24);
            Turns(a);
            Beats(pc, a);
            Play(0.3);
            Assert.AreEqual((24, (0, 0)), (MissesOf(pc.Player), BootsOf(pc.Character)));
            Assert.IsTrue(pc.Character.Met.Has(MobKind.CrossUmbrella));
        }

        [Test]
        public void NeitherItsMateNorTheMorningGivesAnotherChance()
        {
            Opens(LostThingKind.Boot);
            Pc wick = pcs[0];
            Turns(a);
            Beats(wick, a);
            Assert.AreEqual(1, MissesOf(1));
            Put(b, At(a) + 0.5f, false);
            Strikes(wick, b);
            Step(Tick);
            Assert.AreEqual((1, 1), (host.Night.PairsScored, MissesOf(1)));
            Step(2 * WorldClock.DayLasts - saved.Clock.Time);
            Assert.AreEqual((NightPhase.None, 1), (host.Night.Phase, MissesOf(1)));
        }
    }
}
