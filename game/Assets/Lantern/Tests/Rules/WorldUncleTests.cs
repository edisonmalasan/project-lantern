using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Where falling and the weapons meet Great-Uncle Gulp (#74, #47, #63): docs/sandbox/boss-fights.md, sections 1 and 5.
    public sealed partial class WorldMessagesTests
    {
        private void HeFights()
        {
            host.SetBoss(new BossState(Uncle.Number, Green.Ground, BossPhase.Waiting, now, 2, Uncle.Health, 0));
            HeFightsAgain();
        }

        private void HeFightsAgain() => host.SetBoss(host.BossNow(Uncle.Number).Value.In(BossPhase.Fighting, now));

        private void StandsAt(Pc pc, float x, float y)
        {
            pc.Body = new Body(x, y, 0.8f, 0.8f);
            host.See(pc.Player, pc.Body);
        }

        [Test]
        public void WhoFallsInsideHimIsOutAndNobodyWhoHasFallenGoesIn([Values] bool isOfTheHost)
        {
            Pc wick = Joined(2, 164.5f), reed = isOfTheHost ? JoinedHere(1, 160.5f, With()) : Joined(1);
            HeFights();
            List<(int, int, SnareEnd, int?)> over = HearsOfSnares();
            Assert.IsTrue(host.Snare(Uncle.Number, 1));
            Play(0.3);
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(0.3);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            Assert.IsNull(host.SnareOf(Uncle.Number));
            CollectionAssert.AreEquivalent(new[] { 0, 1, 2 }.Select(to => (to, 1, SnareEnd.Over, (int?)null)), over);
            Assert.IsFalse(reed.Guest.JumpsOut(reed.Body));
            Assert.IsFalse(host.Snare(Uncle.Number, 1), "a Ghost");

            WalkTo(wick, 161.5f);
            Play(2.8);
            Assert.AreEqual(LifeState.Stands, Life(1).State);
            Assert.IsTrue(host.Snare(Uncle.Number, 1), "they stand again");
        }

        [Test]
        public void WhenAllStartAgainNobodyIsInHim()
        {
            LampAt(200);
            Pc reed = Joined(1), wick = JoinedHere(2, 164.5f, With());
            HeFights();
            host.Snare(Uncle.Number, 1);
            host.Hurt(2, 100, HurtFrom.Boss);
            Play(0.3);
            Assert.IsNotNull(host.SnareOf(Uncle.Number), "somebody else fell");
            host.Hurt(1, 100, HurtFrom.Boss);
            host.SetBoss(host.BossNow(Uncle.Number).Value.In(BossPhase.Lost, now));
            host.StartAgain(new[] { 1, 2 }, new Spot(200, Ground));
            HushFights();
            Assert.IsFalse(host.Snare(Hush.Number, 1), "they wait for their lamp");
            Play(3.4);
            Assert.AreEqual((LifeState.Stands, LifeState.Stands), (Life(1).State, Life(2).State));
            Assert.IsEmpty(reed.Guest.Snares);
            Assert.IsEmpty(wick.Guest.Snares);
            HeFightsAgain();
            Assert.IsTrue(host.Snare(Uncle.Number, 1));
        }

        [Test]
        public void NothingElseHurtsWhoIsInsideHim([Values] bool isOfTheHost)
        {
            int[] mobs = { Dummy(170), Dummy(172), Dummy(174) };
            Pc reed = isOfTheHost ? JoinedHere(1, 160.5f, With()) : Joined(1);
            HeFights();
            HurtBy[] strikes = mobs.Select(mob => Strike(reed, mob)).ToArray();
            double before = now;
            Play(0.1);
            host.Snare(Uncle.Number, 1);
            double since = now;
            Play(0.3);
            var hurts = HurtsOf(reed);
            reed.Guest.BeHit(strikes[0], since, reed.Body);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { (HurtOf.Mob, 0) }, hurts);
            Assert.AreEqual(100, Life(1).Health);

            Assert.IsTrue(host.Hurt(1, Uncle.SlurpDamage, HurtFrom.Boss), "going in itself does");
            Play(1.2);
            reed.Guest.BeHit(strikes[1], before, reed.Body);
            Play(1.2);
            Assert.AreEqual(100 - Uncle.SlurpDamage - TrundlerHit, Life(1).Health, "late news from before that");
            host.EndSnare(Uncle.Number, SnareEnd.TimeUp);
            reed.Guest.BeHit(strikes[2], now, reed.Body);
            Play(0.3);
            Assert.AreEqual(100 - Uncle.SlurpDamage - 2 * TrundlerHit, Life(1).Health, "out again");
        }

        [Test]
        public void OthersAreHurtWhileSomebodyIsInHimAndASnareProtectsNobody()
        {
            int[] mobs = { Dummy(170), Dummy(172) };
            Pc reed = Joined(1), wick = Joined(2, 164.5f);
            HeFights();
            HushFights();
            HurtBy[] strikes = mobs.Select(mob => Strike(reed, mob)).ToArray();
            host.Snare(Uncle.Number, 1);
            host.Snare(Hush.Number, 2);
            wick.Guest.BeHit(strikes[0], now, wick.Body);
            Play(0.3);
            Assert.AreEqual((100, 100 - TrundlerHit), (Life(1).Health, Life(2).Health));
        }

        [Test]
        public void NoBlowGetsAnybodyOutOfHimButAFriendsThreadDoes()
        {
            Pc reed = Joined(1, character: Armed()), wick = JoinedHere(2, 162.5f, Armed());
            HeFights();
            host.SeeBoss(Uncle.Number, new Body(161.5f, Ground + 2, 6, 4), null);
            var blows = new List<(int Player, bool FromInside)>();
            host.BossStruck = (target, player, damage) =>
            {
                blows.Add((player, host.SnareOf(Uncle.Number)?.Player == player));
                return damage;
            };
            host.Snare(Uncle.Number, 2);
            Fight(1);
            var answers = AnswersOf(reed);
            for (int i = 0; i < 4; i++)
            {
                Hit(reed, Swing(reed), HitTarget.Snare(Uncle.Number));
                Fight(0.5);
            }
            CollectionAssert.AreEqual(Enumerable.Repeat(HitRefusal.NothingThere, 4), Whys(answers));
            Assert.IsNotNull(host.SnareOf(Uncle.Number));

            Hit(reed, Swing(reed), HitTarget.Boss(Uncle.Number));
            Fight(0.5);
            Hit(wick, Swing(wick), HitTarget.Boss(Uncle.Number));
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { (1, false), (2, true) }, blows);
            reed.Guest.Pull(ThreadEnd.OnPlayer(2), reed.Body);
            Play(0.3);
            Assert.IsNull(host.SnareOf(Uncle.Number));
        }

        [Test]
        public void NothingOfAWeaponStandsInHisPondWhileHeSleeps([Values(LeftThing.Lamp, LeftThing.Box)] LeftThing what)
        {
            ItemKind weapon = what == LeftThing.Lamp ? ItemKind.StreetLamp : ItemKind.GrumpyBox;
            Pc reed = Joined(1, character: Armed(weapon));
            host.SetBoss(new BossState(Uncle.Number, Green.Ground, BossPhase.Waiting, now, 1, Uncle.Health, 0));
            host.BossKeeps(Uncle.Number, new Area(162, Ground, 1, 1));
            var refused = RefusedOf(reed);
            Blow blow = Swing(reed, weapon);
            Fight(0.4);
            reed.Guest.Leave(what, blow.Use, new Spot(162, Ground), reed.Body);
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { (WeaponAsk.Leave, blow.Use, HitRefusal.NothingThere) }, refused);
            Assert.AreEqual((0, 0), (objects.Lamps.All.Count, objects.Boxes.All.Count));

            HeFightsAgain();
            if (what == LeftThing.Lamp)
                Plant(reed, new Spot(162, Ground));
            else
                PutBox(reed, new Spot(162, Ground));
        }

        [Test]
        public void AFlameSticksToTheGroundRoundHisPond()
        {
            var block = new Spot(163, Ground);
            truth[block] = new Block(BlockKind.Stone);
            Pc reed = Joined(1, character: Armed(ItemKind.PocketCandle));
            host.SetBoss(new BossState(Uncle.Number, Green.Ground, BossPhase.Waiting, now, 1, Uncle.Health, 0));
            host.BossKeeps(Uncle.Number, new Area(163, Ground, 1, 1));
            Swing(reed, ItemKind.PocketCandle);
            Fight(0.5);
            Blow second = Swing(reed, ItemKind.PocketCandle, 2);
            Fight(0.25);
            reed.Guest.Leave(LeftThing.Flame, second.Use, block, reed.Body, CellSide.Left);
            Fight(0.5);
            Assert.AreEqual(1, host.Weapons.Flames.All.Count);
        }

        [Test]
        public void HisGroundWaitsForNobodyWhoHasFallen()
        {
            Pc reed = Joined(1), wick = Joined(2, 164.5f);
            host.SetBoss(new BossState(Uncle.Number, Green.Ground, BossPhase.Waiting, now, 2, Uncle.Health, 0));
            host.BossFightsOn(Uncle.Number, Green.Ground);
            HeFightsAgain();
            var hole = new Spot(161, Ground - 1);
            truth[hole] = default;
            host.Changed(hole);
            StandsAt(reed, 161.5f, Ground - 0.6f);
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(0.3);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            host.SetBoss(host.BossNow(Uncle.Number).Value.In(BossPhase.Beaten, now));
            Play(0.5);
            Assert.AreEqual(BlockKind.Stone, truth[hole].Kind);
            WalkTo(wick, 162.5f);
            Play(2.8);
            Assert.AreEqual(LifeState.Stands, Life(1).State);
            Assert.AreEqual(Ground + 0.4f, reed.Body.Y, 1e-3, "on the ground, not in it");
        }

        [Test]
        public void EverybodySeesTheBoatGoIntoHimAndStandThereAgain()
        {
            var place = new Spot(163, Ground);
            objects.Put(new WorldObject(ItemKind.Boat, place));
            Pc reed = Joined(1);
            Assert.AreEqual(ObjectKind.Boat, reed.Guest.Objects[place]?.Kind);
            Assert.Throws<InvalidOperationException>(() => host.BossLeaves(Uncle.Number, ItemKind.AppleTree, place), "There is no boss.");
            host.SetBoss(new BossState(Uncle.Number, Green.Ground, BossPhase.Waiting, now, 1, Uncle.Health, 0));
            host.BossFightsOn(Uncle.Number, Green.Ground, Uncle.Swallows);
            HeFightsAgain();
            Play(0.3);
            Assert.IsNull(reed.Guest.Objects[place]);

            var tree = new Spot(170, Ground);
            foreach (ItemKind wrong in new[] { ItemKind.Honey, ItemKind.None })
                Assert.Throws<ArgumentException>(() => host.BossLeaves(Uncle.Number, wrong, tree));
            host.BossLeaves(Uncle.Number, ItemKind.AppleTree, tree);
            Play(0.5);
            Assert.IsNull(reed.Guest.Objects[tree], "He still fights.");
            host.SetBoss(host.BossNow(Uncle.Number).Value.In(BossPhase.Beaten, now));
            Play(0.8);
            Assert.AreEqual((ObjectKind.Boat, ObjectKind.AppleTree), (reed.Guest.Objects[place]?.Kind, reed.Guest.Objects[tree]?.Kind));
        }

        [Test]
        public void WhoFallsInAHoleOfHisGreenIsInHisFight()
        {
            Pc reed = Joined(1);
            Joined(2, 164.5f);
            HeFights();
            for (int deep = 1; deep <= 5; deep++)
                truth[new Spot(161, Ground - deep)] = default;
            StandsAt(reed, 161.5f, Ground - 4.6f);
            host.Hurt(1, 100, HurtFrom.Boss);
            reed.Guest.ToLamp(reed.Body);
            Play(0.3);
            Assert.AreEqual(LifeState.Ghost, Life(1).State, "in a fight nobody goes to their lamp");
            host.SetBoss(host.BossNow(Uncle.Number).Value.In(BossPhase.Beaten, now));
            reed.Guest.ToLamp(reed.Body);
            Play(0.3);
            Assert.AreEqual(LifeState.Waits, Life(1).State);
        }
    }
}
