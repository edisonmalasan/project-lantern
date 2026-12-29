using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The Icicle online: docs/sandbox/ticket-land-weapons.md, section 1 (#64). What it touches and counts is IcicleTests' matter.
    public sealed partial class WorldMessagesTests
    {
        private const int AboutMarks = 132;

        // A use and its hit in one moment.
        private Blow Stabs(Pc pc, HitTarget target, ItemKind weapon = ItemKind.Icicle)
        {
            Blow blow = Swing(pc, weapon);
            Hit(pc, blow, target);
            pc.Guest.SendHits(now, pc.Body);
            return blow;
        }

        private void Stabs(Pc pc, HitTarget target, int times)
        {
            for (int i = 0; i < times; i++)
            {
                Stabs(pc, target);
                Fight(0.3);
            }
        }

        private Pc Wick(float x = 160.5f, params ItemKind[] also) => JoinedHere(9, x, Armed(also.Prepend(ItemKind.Icicle).ToArray()));

        private int CountOf(int mob, int player) => host.Weapons.Marks.CountOf(HitTarget.Mob(mob), player, ItemKind.Icicle);

        private IReadOnlyList<Splinter> In(int mob) => host.Weapons.Marks.SplintersIn(HitTarget.Mob(mob));

        private void AssertTheSameMarks(params HitTarget[] bodies)
        {
            HitMarks his = host.Weapons.Marks;
            foreach (Pc pc in pcs)
            {
                foreach (HitTarget body in bodies)
                {
                    CollectionAssert.AreEqual(his.SplintersIn(body), pc.Guest.Marks.SplintersIn(body), $"player {pc.Player}: {body}");
                    foreach (Pc by in pcs)
                        Assert.AreEqual(his.CountOf(body, by.Player, ItemKind.Icicle), pc.Guest.Marks.CountOf(body, by.Player, ItemKind.Icicle), $"player {pc.Player}");
                }
                foreach (Pc by in pcs)
                    Assert.AreEqual(Icicle.StrengthAt(his, by.Player, now), Icicle.StrengthAt(pc.Guest.Marks, by.Player, now), $"player {pc.Player}");
            }
        }

        [Test]
        public void FourHitsLeaveFourOfFortyAndASplinter()
        {
            Pc wick = Wick();
            int mob = Dummy(162.5f, 40);
            Fight(0.1);
            Stabs(wick, HitTarget.Mob(mob), 3);
            Assert.AreEqual((13, 3, 0, 1), (Mobs[mob].Health, CountOf(mob, 9), In(mob).Count, Icicle.StrengthAt(wick.Guest.Marks, 9, now)));
            Stabs(wick, HitTarget.Mob(mob));
            double at = now;
            Fight(0.1);
            Assert.AreEqual((4, 0, 2), (Mobs[mob].Health, CountOf(mob, 9), Icicle.StrengthAt(wick.Guest.Marks, 9, now)));
            Assert.AreEqual((9, at, at + 4), (In(mob).Single().Maker, In(mob).Single().From, In(mob).Single().Until));
        }

        [TestCase(false, 9 + 16)]
        [TestCase(true, 10 + 24)]
        public void TheNextBlowByAnybodyDrivesItInOnce(bool isAFriend, int damage)
        {
            Pc wick = Wick(), reed = Joined(1, 161.5f, Armed());
            int mob = Dummy(162.5f);
            Fight(0.1);
            Stabs(wick, HitTarget.Mob(mob), 4);
            int health = Mobs[mob].Health;
            var answers = AnswersOf(isAFriend ? reed : wick);
            ItemKind with = isAFriend ? ItemKind.StrayHand : ItemKind.Icicle;
            Stabs(isAFriend ? reed : wick, HitTarget.Mob(mob), with);
            Fight(0.4);
            Assert.AreEqual((health - damage, damage), (Mobs[mob].Health, answers.Single().Answer.Damage));
            Assert.IsEmpty(In(mob));
            Stabs(isAFriend ? reed : wick, HitTarget.Mob(mob), with);
            Fight(0.4);
            Assert.AreEqual(isAFriend ? 10 : 9, answers.Last().Answer.Damage);
        }

        [Test]
        public void OfTwoFriendsAtTheSameMomentOnlyOneDrivesIt()
        {
            Pc wick = Wick(), reed = Joined(1, 161.5f, Armed()), glim = Joined(2, 163.5f, Armed());
            int mob = Dummy(162.5f);
            Fight(0.1);
            Stabs(wick, HitTarget.Mob(mob), 4);
            int health = Mobs[mob].Health;
            Stabs(reed, HitTarget.Mob(mob), ItemKind.StrayHand);
            Stabs(glim, HitTarget.Mob(mob), ItemKind.StrayHand);
            Fight(0.5);
            Assert.AreEqual(health - 10 - 10 - 24, Mobs[mob].Health);
        }

        [TestCase(3.9, 25)]
        [TestCase(4.02, 9)]
        public void AfterFourSecondsItIsGone(double later, int damage)
        {
            Pc wick = Wick();
            int mob = Dummy(162.5f);
            Fight(0.1);
            Stabs(wick, HitTarget.Mob(mob), 3);
            Stabs(wick, HitTarget.Mob(mob));
            int health = Mobs[mob].Health;
            double at = now;
            while (now < at + later - 1e-6)
                Fight(Tick / 2);
            Stabs(wick, HitTarget.Mob(mob));
            Assert.AreEqual(health - damage, Mobs[mob].Health);
        }

        // Only the blow itself is doubled from behind, and only the blow drives.
        [Test]
        public void AWeakBackRaisesTheBlowAndNotTheSplinter()
        {
            Pc wick = Wick();
            int ram = Ram(162.5f, facesRight: true);
            Fight(0.1);
            int blow = Mobs[ram].DamageFrom(9, 160.5f);
            Assert.Greater(blow, 9, "it stands with its back to them");
            Stabs(wick, HitTarget.Mob(ram), 4);
            Assert.AreEqual(60_000 - 4 * blow, Mobs[ram].Health);
            Stabs(wick, HitTarget.Mob(ram));
            Assert.AreEqual(60_000 - 5 * blow - 16, Mobs[ram].Health);
        }

        [Test]
        public void TheSplinterCanBeWhatBeatsIt()
        {
            Pc wick = Wick();
            int mob = Dummy(162.5f, 36 + 25);
            Fight(0.1);
            Stabs(wick, HitTarget.Mob(mob), 4);
            Assert.IsTrue(Mobs.Has(mob));
            Stabs(wick, HitTarget.Mob(mob));
            Fight(0.1);
            Assert.IsFalse(Mobs.Has(mob));
            Assert.IsEmpty(In(mob));
            Assert.AreEqual(0, CountOf(mob, 9));
        }

        [Test]
        public void ItBreaksAlsoInOneThatTheFourthBlowBeats()
        {
            Pc wick = Wick();
            int mob = Dummy(162.5f, 36);
            Fight(0.1);
            Stabs(wick, HitTarget.Mob(mob), 4);
            Assert.IsFalse(Mobs.Has(mob));
            Assert.AreEqual(2, Icicle.StrengthAt(wick.Guest.Marks, 9, now));
            Assert.IsEmpty(In(mob));
        }

        [Test]
        public void AnotherWeaponInBetweenChangesNoCountAndEachPlayerCountsAlone()
        {
            Pc wick = Wick(), reed = Joined(1, 161.5f, Armed(ItemKind.Icicle));
            int mob = Dummy(162.5f), other = Dummy(161.5f);
            Fight(0.1);
            Stabs(wick, HitTarget.Mob(mob), 3);
            Stabs(reed, HitTarget.Mob(mob), 2);
            Stabs(wick, HitTarget.Mob(other), 1);
            Stabs(wick, HitTarget.Mob(mob), ItemKind.StrayHand);
            Fight(3);
            Assert.AreEqual((3, 2, 1, 0), (CountOf(mob, 9), CountOf(mob, 1), CountOf(other, 9), In(mob).Count));
            AssertTheSameMarks(HitTarget.Mob(mob), HitTarget.Mob(other));
            Stabs(wick, HitTarget.Mob(mob), 1);
            Assert.AreEqual((0, 2, 1), (CountOf(mob, 9), CountOf(mob, 1), In(mob).Count));
        }

        // ---- The stump

        [TestCase(BlockKind.Stone, false, 2)]
        [TestCase(BlockKind.Snow, false, 1)]
        [TestCase(BlockKind.ClearIce, false, 1)]
        [TestCase(BlockKind.Snow, true, 2)]
        public void TheStumpGrowsBackSoonerWhereItIsCold(BlockKind ground, bool isInTheAir, double lasts)
        {
            for (int x = 158; x < 163; x++)
                truth[new Spot(x, Ground - 1)] = new Block(ground);
            Pc wick = Wick();
            if (isInTheAir)
                host.See(9, wick.Body = new Body(160.5f, Ground + 1.4f, 0.8f, 0.8f));
            int mob = Dummy(162.5f);
            Fight(1);
            Stabs(wick, HitTarget.Mob(mob), 3);
            Stabs(wick, HitTarget.Mob(mob));
            double at = now;
            HitMarks marks = host.Weapons.Marks;
            Assert.AreEqual((2, 1), (Icicle.StrengthAt(marks, 9, at + lasts - 0.01), Icicle.StrengthAt(marks, 9, at + lasts + 0.01)));
        }

        // Stone or snow under the second break decides how long it is short from then on.
        [TestCase(BlockKind.Stone, 2)]
        [TestCase(BlockKind.Snow, 1)]
        public void AStumpBreaksToo(BlockKind ground, double lasts)
        {
            for (int x = 158; x < 163; x++)
                truth[new Spot(x, Ground - 1)] = new Block(ground);
            Pc wick = Wick();
            int mob = Dummy(162.5f), other = Dummy(161.5f);
            Fight(0.1);
            // One blow is left on each, so that the second break comes while it is still short.
            Stabs(wick, HitTarget.Mob(mob), 3);
            Stabs(wick, HitTarget.Mob(other), 3);
            Stabs(wick, HitTarget.Mob(mob), 1);
            Assert.AreEqual(2, Icicle.StrengthAt(host.Weapons.Marks, 9, now));
            Stabs(wick, HitTarget.Mob(other));
            double at = now;
            Assert.AreEqual((1, 1), (In(mob).Count, In(other).Count));
            Assert.AreEqual((2, 1), (Icicle.StrengthAt(host.Weapons.Marks, 9, at + lasts - 0.01), Icicle.StrengthAt(host.Weapons.Marks, 9, at + lasts + 0.01)));
        }

        [Test]
        public void WhateverAPcSaysTheHostKnowsWhetherItIsAStump()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.Icicle)), wick = JoinedHere(2, 158.5f, With());
            var seen = new List<int>();
            wick.Guest.WeaponUsed += blow => seen.Add(blow.Strength);
            int mob = Dummy(162.5f);
            Fight(0.3);
            Swing(reed, ItemKind.Icicle, 2);
            Fight(0.3);
            Stabs(reed, HitTarget.Mob(mob), 4);
            Swing(reed, ItemKind.Icicle, 1);
            Fight(2.5);
            Swing(reed, ItemKind.Icicle, 2);
            Fight(0.3);
            CollectionAssert.AreEqual(new[] { 1, 1, 1, 1, 1, 2, 1 }, seen);
        }

        [Test]
        public void AStripOfIceIsColdToo([Values] bool isUnderThem)
        {
            Pc wick = Wick();
            int mob = Dummy(162.5f);
            Fight(0.1);
            Stabs(wick, HitTarget.Mob(mob), 3);
            host.LeavesIce(FrostGulp(), Slides(isUnderThem ? 158.4f : 161.4f));
            Stabs(wick, HitTarget.Mob(mob));
            double at = now;
            HitMarks marks = host.Weapons.Marks;
            Assert.AreEqual((2, isUnderThem ? 1 : 2), (Icicle.StrengthAt(marks, 9, at + 0.99), Icicle.StrengthAt(marks, 9, at + 1.01)));
        }

        // ---- Who falls, leaves and comes

        [Test]
        public void AFallTakesTheirCountsAndNothingElse()
        {
            Pc wick = Wick(), reed = Joined(1, 161.5f, Armed(ItemKind.Icicle));
            int mob = Dummy(162.5f), other = Dummy(161.5f);
            Fight(0.1);
            Stabs(wick, HitTarget.Mob(other), 2);
            Stabs(reed, HitTarget.Mob(mob), 1);
            Stabs(wick, HitTarget.Mob(mob), 4);
            // It landed before the fall, and the news of it comes after.
            Blow last = Swing(wick, ItemKind.Icicle);
            host.Hurt(9, 200, HurtFrom.Boss);
            Assert.AreNotEqual(LifeState.Stands, Life(9).State);
            int health = Mobs[other].Health;
            Hit(wick, last, HitTarget.Mob(other));
            wick.Guest.SendHits(now, wick.Body);
            Fight(0.3);
            Assert.AreEqual(health - 9, Mobs[other].Health, "it hits all the same");
            Assert.AreEqual((0, 0, 1, 1, 2), (CountOf(other, 9), CountOf(mob, 9), CountOf(mob, 1), In(mob).Count, Icicle.StrengthAt(host.Weapons.Marks, 9, now)));
            AssertTheSameMarks(HitTarget.Mob(mob), HitTarget.Mob(other));
        }

        [Test]
        public void WhoeverComesLaterKnowsAllOfItAndWhoeverLeavesTakesTheirsAlong()
        {
            Pc wick = Wick(), reed = Joined(1, 161.5f, Armed(ItemKind.Icicle));
            int mob = Dummy(162.5f), other = Dummy(161.5f);
            Fight(0.1);
            Stabs(wick, HitTarget.Mob(other), 3);
            Stabs(reed, HitTarget.Mob(mob), 3);
            Stabs(reed, HitTarget.Mob(other), 1);
            // The first things a new PC hears are on their way when it breaks.
            Pc glim = Connect(2, 163.5f, Armed());
            glim.Guest.Join();
            Fight(0.6);
            Stabs(reed, HitTarget.Mob(mob), 1);
            Fight(1);
            Assert.AreEqual((1, 3, 1), (In(mob).Count, glim.Guest.Marks.CountOf(HitTarget.Mob(other), 9, ItemKind.Icicle), glim.Guest.Marks.SplintersIn(HitTarget.Mob(mob)).Count));
            AssertTheSameMarks(HitTarget.Mob(mob), HitTarget.Mob(other));

            Leave(reed);
            Fight(0.5);
            Assert.AreEqual((0, 0, 3), (In(mob).Count, CountOf(other, 1), CountOf(other, 9)));
            AssertTheSameMarks(HitTarget.Mob(mob), HitTarget.Mob(other));
        }

        [Test]
        public void WhatIsOverIsOverForEverybody()
        {
            Pc wick = Wick();
            Joined(1);
            int mob = Dummy(162.5f), other = Dummy(161.5f);
            Fight(0.1);
            Stabs(wick, HitTarget.Mob(mob), 4);
            Stabs(wick, HitTarget.Mob(other), 2);
            Fight(4.3);
            Assert.IsEmpty(In(mob));
            AssertTheSameMarks(HitTarget.Mob(mob), HitTarget.Mob(other));
            host.MobTakenAway(other);
            Fight(0.5);
            Assert.AreEqual(0, CountOf(other, 9));
            AssertTheSameMarks(HitTarget.Mob(other));
        }

        // ---- Bosses

        private readonly List<(int Damage, int DrivenIn)> bossBlows = new List<(int, int)>();

        private void BossTakes(Func<int, int> takes)
        {
            bossBlows.Clear();
            host.BossStruck = (target, player, damage) =>
            {
                bossBlows.Add((damage, host.DrivenIn));
                return takes(damage);
            };
        }

        [Test]
        public void ABossAndHisPartCountAsOneAndHeHearsWhatWasDrivenIn()
        {
            Pc wick = Wick();
            HushFights();
            host.SeeBoss(Hush.Number, new Body(162, Ground + 1.5f, 2.4f, 3.2f), new Body(162, Ground + 1, 0.8f, 0.8f));
            bool isGuarded = false;
            BossTakes(damage => isGuarded ? 0 : damage);
            Fight(0.1);
            HitTarget him = HitTarget.Boss(Hush.Number), part = HitTarget.BossPart(Hush.Number);
            foreach (HitTarget target in new[] { part, him, part, him })
                Stabs(wick, target, 1);
            isGuarded = true;
            Stabs(wick, part, 1);
            Assert.AreEqual(1, host.Weapons.Marks.SplintersIn(him).Count, "a blow that does nothing drives nothing in");
            isGuarded = false;
            Stabs(wick, part, 1);
            Assert.AreEqual(0, host.DrivenIn, "only while he hears of that blow");
            Stabs(wick, him, 1);
            CollectionAssert.AreEqual(new[] { (9, 0), (9, 0), (9, 0), (9, 0), (25, 16), (25, 16), (9, 0) }, bossBlows);
            Assert.AreEqual((2, 0), (host.Weapons.Marks.CountOf(him, 9, ItemKind.Icicle), host.DrivenIn));
        }

        [Test]
        public void ANewFightBeginsWithNothingInHim()
        {
            Pc wick = Wick();
            BossTakes(damage => damage);
            HitTarget him = HitTarget.Boss(7);
            Begins();
            Stabs(wick, him, 4);
            Assert.AreEqual(1, host.Weapons.Marks.SplintersIn(him).Count);
            Stabs(wick, him, 1);
            Stabs(wick, him, 3);
            Assert.AreEqual(1, host.Weapons.Marks.SplintersIn(him).Count);
            host.SetBoss(host.BossNow(7).Value.In(BossPhase.Lost, now));
            Begins();
            Assert.IsEmpty(host.Weapons.Marks.SplintersIn(him));
            Stabs(wick, him, 1);
            Assert.AreEqual((9, 0), bossBlows.Last());

            void Begins()
            {
                host.SetBoss(new BossState(7, new Area(150, Ground, 30, 9), BossPhase.Fighting, now, 1, 500, 0));
                host.SeeBoss(7, new Body(163, Ground + 1, 2, 2), null);
                Fight(0.1);
            }
        }

        [Test]
        public void SeveralBodiesOfABossCountAloneAndOneThatComesAgainIsNew()
        {
            Pc wick = Wick();
            ThreeLittleOnes();
            BossTakes(damage => damage);
            Fight(0.1);
            Stabs(wick, OnPart(1), 4);
            Stabs(wick, OnPart(2), 1);
            Assert.AreEqual((9, 0), bossBlows.Last());
            SetParts(Part(2), Part(3));
            Fight(0.1);
            SetParts(Part(1), Part(2), Part(3));
            host.SeeBossPart(Uncle.Number, 1, LittleAt(161.75f));
            Fight(0.1);
            Stabs(wick, OnPart(1), 1);
            Assert.AreEqual((9, 0), bossBlows.Last());
            Assert.AreEqual((1, 1), (host.Weapons.Marks.CountOf(OnPart(1), 9, ItemKind.Icicle), host.Weapons.Marks.CountOf(OnPart(2), 9, ItemKind.Icicle)));
        }

        // ---- What does not count

        [Test]
        public void FireDrivesNothingIn()
        {
            Pc wick = Wick(160.5f, ItemKind.PocketCandle);
            int mob = Dummy(162.5f);
            var burnt = Burnt();
            Fight(0.1);
            Stabs(wick, HitTarget.Mob(mob), 3);
            SetsAlight(wick, HitTarget.Mob(mob));
            wick.Guest.SendHits(now, wick.Body);
            Stabs(wick, HitTarget.Mob(mob));
            Assert.AreEqual(1, In(mob).Count);
            Fight(2.5);
            Assert.Greater(burnt.Count, 1);
            Assert.AreEqual(1, In(mob).Count);
        }

        [Test]
        public void TheHostBelievesNoHitThroughAWall([Values] bool isThere)
        {
            if (isThere)
                Wall(162);
            Pc wick = Wick();
            int mob = Dummy(163.5f);
            Fight(0.1);
            var answers = AnswersOf(wick);
            Stabs(wick, HitTarget.Mob(mob));
            Assert.AreEqual(isThere ? HitRefusal.NothingThere : HitRefusal.None, answers.Single().Answer.Refusal);
            Assert.AreEqual(isThere ? 0 : 1, CountOf(mob, 9));
        }

        // With no input and no hand behind it: any weapon's blow can be started like this.
        [Test]
        public void TwoBlowsAtTheSameMomentFromAnotherThingBothHit()
        {
            var bag = new Bag();
            bag.Put(1, new Stack(new Thing(ItemKind.StrayHand, 0, Tuning.None, 0, ItemKind.Icicle), 1));
            var marks = new WeaponHost();
            var own = new Body(10, 10, 0.8f, 0.8f);
            for (int use = 1; use <= 2; use++)
            {
                var blow = new Blow(1, use, ItemKind.StrayHand, ItemKind.Icicle, 10, 10, 1, 0, 5);
                Assert.AreEqual(HitRefusal.None, marks.Use(blow, bag, own, 5, out Blow accepted));
                HitAnswer answer = marks.Hit(1, use, 1, new Body(11.5f, 10, 0.8f, 0.8f), 5);
                Assert.AreEqual((HitRefusal.None, 9, 1), (answer.Refusal, answer.Damage, accepted.Strength));
            }
        }

        // ---- The message

        [Test]
        public void ADamagedMessageAboutMarksChangesNothing()
        {
            Pc wick = Wick(), reed = Joined(1, 161.5f, Armed(ItemKind.Icicle));
            int mob = Dummy(162.5f);
            Fight(0.1);
            Stabs(reed, HitTarget.Mob(mob), 1);
            Stabs(wick, HitTarget.Mob(mob), 4);
            Fight(0.3);
            HitTarget body = HitTarget.Mob(mob);
            byte[] sent = reed.ToGuest.Sent.Last(message => message[0] == AboutMarks && message[1] == 1);
            byte[] grows = reed.ToGuest.Sent.Last(message => message[0] == AboutMarks && message[1] == 0);
            // One count of 7 bytes, one splinter of 22, nothing grows and no address. Then the one that grows, on no body.
            Assert.AreEqual((8 + 2 + 7 + 2 + 22 + 2 + 2, 2 + 2 + 2 + 2 + 22 + 2), (sent.Length, grows.Length));
            foreach (byte[] message in new[] { sent, grows })
                for (int length = 1; length <= message.Length + 1; length++)
                    if (length != message.Length)
                        reed.Guest.Hear(message.Concat(new byte[1]).Take(length).ToArray());
            // Not yes or no, no weapon, no hit, no weapon, and no times.
            foreach ((int at, byte[] wrong) in new[]
            {
                (1, new byte[] { 2 }), (14, BitConverter.GetBytes((ushort)ItemKind.Stone)), (16, new byte[] { 0 }),
                (23, new byte[] { 0, 0 }), (25, BitConverter.GetBytes(double.NaN)), (33, BitConverter.GetBytes(double.NaN))
            })
            {
                var message = (byte[])sent.Clone();
                Array.Copy(wrong, 0, message, at, wrong.Length);
                reed.Guest.Hear(message);
                Assert.AreEqual((1, 1), (reed.Guest.Marks.CountOf(body, 1, ItemKind.Icicle), reed.Guest.Marks.SplintersIn(body).Count), $"{at}");
            }
            // On nothing: number 0, and no part, the byte after the number of a Mob. All else is as it should be.
            reed.Guest.Hear(sent.Take(2).Concat(new byte[5]).Concat(sent.Skip(8)).ToArray());
            Assert.AreEqual((0, 0), (reed.Guest.Marks.CountOf(default, 1, ItemKind.Icicle), reed.Guest.Marks.SplintersIn(default).Count));
            AssertTheSameMarks(body);
        }

        [Test]
        public void NothingOfTheIcicleIsOnTheWoundPot()
        {
            Pc wick = Wick();
            int mob = Mummy(162.5f);
            objects.Put(new WorldObject(ObjectKind.Pot, new Spot(165, Ground)));
            Fight(0.1);
            Stabs(wick, HitTarget.Mob(mob), 4);
            Assert.AreEqual((4, 1), (Mobs[mob].Health, In(mob).Count));
            Stabs(wick, HitTarget.Mob(mob));
            Assert.AreEqual((MobAct.WoundPot, 0, 0), (Mobs[mob].Act, In(mob).Count, CountOf(mob, 9)));
        }

        [Test]
        public void AndNoneOfTheHitsBeforeCountOnIt()
        {
            Pc wick = Wick();
            int mob = Mummy(162.5f, health: 36);
            objects.Put(new WorldObject(ObjectKind.Pot, new Spot(165, Ground)));
            Fight(0.1);
            Stabs(wick, HitTarget.Mob(mob), 3);
            Assert.AreEqual((9, 3), (Mobs[mob].Health, CountOf(mob, 9)));
            Stabs(wick, HitTarget.Mob(mob));
            Assert.AreEqual((MobAct.WoundPot, 0), (Mobs[mob].Act, CountOf(mob, 9)));
        }
    }
}
