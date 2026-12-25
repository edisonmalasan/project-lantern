using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The Bell Pull between the PCs (#80). Where the cord hangs and which lamps strike is BellPullTests' matter.
    public sealed partial class WorldMessagesTests
    {
        // One that can be taken away.
        private void LampOfAPlayerAt(int x) => objects.Put(new WorldObject(ItemKind.Lamp, new Spot(x, Ground)));

        // At this time by their own word.
        private BellPull Pulls(Pc pc, bool isBig = true, double after = 0, float dirX = 1, float size = 1)
        {
            var blow = new Blow(pc.Player, ++lastUse, ItemKind.BellPull, ItemKind.BellPull, pc.Body.X, pc.Body.Y, dirX, 0, now + after, size: size, isBig: isBig);
            var pull = new BellPull(pc.Guest.World, pc.Guest.Objects, blow, pc.Guest.Mobs.Values.Select(mob => mob.Struck));
            pc.Guest.Use(blow, pc.Body);
            return pull;
        }

        // As their PC sees it.
        private void Strikes(Pc pc, BellPull pull, int mob)
        {
            int? by = pull.By(pc.Guest.Mobs[mob].Struck);
            Assert.IsTrue(by.HasValue, $"it reaches Mob {mob}");
            Hit(pc, pull.Blow, HitTarget.Mob(mob), by.Value);
        }

        [Test]
        public void APlainPullHurtsAllRoundTheCordAndGivesOneLight([Values] bool isTheHosts)
        {
            LampAt(152);
            Pc reed = Attacker(isTheHosts, 160.5f, ItemKind.BellPull);
            int at = Dummy(165), beside = Dummy(166.3f), byTheLamp = Dummy(153);
            Fight(0.5);
            host.GiveLight(reed.Player, -3);
            var answers = AnswersOf(reed);
            BellPull pull = Pulls(reed, isBig: false);
            Strikes(reed, pull, at);
            Strikes(reed, pull, beside);
            Strikes(reed, pull, at);
            Assert.IsNull(pull.By(reed.Guest.Mobs[byTheLamp].Struck));
            // A lamp strikes only with a Big Spark, whatever a PC says.
            Hit(reed, pull.Blow, HitTarget.Mob(byTheLamp), 1 + Ground * truth.Width + 152);
            Hit(reed, pull.Blow, HitTarget.Mob(byTheLamp));
            Hit(reed, pull.Blow, HitTarget.Mob(byTheLamp), -1);
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { HitRefusal.None, HitRefusal.None, HitRefusal.AlreadyHit, HitRefusal.UnknownUse, HitRefusal.TooFar, HitRefusal.UnknownUse }, Whys(answers));
            Assert.AreEqual((60_000 - 26, 60_000 - 26, 60_000), (Mobs[at].Health, Mobs[beside].Health, Mobs[byTheLamp].Health));
            Assert.AreEqual(1, Life(reed.Player).Light);
        }

        [Test]
        public void ABigPullStrikesByEveryLampAndEachTargetOnce([Values] bool isTheHosts)
        {
            LampAt(150);
            LampAt(153);
            LampAt(170);
            Pc reed = Attacker(isTheHosts, 160.5f, ItemKind.BellPull), friend = Joined(2, 158.5f);
            int between = Dummy(151.9f), right = Dummy(171), cord = Dummy(165);
            Fight(0.5);
            var answers = AnswersOf(reed);
            var seen = BigOnesSeenBy(friend);
            host.LightWon += (player, light) => Assert.Fail("its hits give none");
            BellPull pull = Pulls(reed);
            Assert.AreEqual(3, pull.Lamps.Count);
            foreach (int mob in new[] { between, right, cord, between })
                Strikes(reed, pull, mob);
            Hit(reed, pull.Blow, HitTarget.Mob(between), 1 + Ground * truth.Width + 150);
            Fight(0.8);
            CollectionAssert.AreEqual(new[] { HitRefusal.None, HitRefusal.None, HitRefusal.None, HitRefusal.AlreadyHit, HitRefusal.AlreadyHit }, Whys(answers));
            Assert.AreEqual((60_000 - 65, 60_000 - 65, 60_000 - 65), (Mobs[between].Health, Mobs[right].Health, Mobs[cord].Health));
            Assert.AreEqual((0, pull.Blow.Use), (Life(reed.Player).Light, seen.Single().Use));
            // The friend's PC sees the same pull.
            CollectionAssert.AreEqual(pull.Lamps.Select(lamp => lamp.Spot),
                new BellPull(friend.Guest.World, friend.Guest.Objects, seen.Single(), new Body[0]).Lamps.Select(lamp => lamp.Spot));
            AssertTheSameMobs(friend);
        }

        [Test]
        public void ByALampThatIsGoneItHitsNobodyButByTheOthersItDoes()
        {
            LampOfAPlayerAt(156);
            LampAt(168);
            Pc reed = Attacker(false, 160.5f, ItemKind.BellPull), wick = JoinedHere(2, 158.5f, With());
            int left = Dummy(155), right = Dummy(169);
            Fight(0.5);
            var answers = AnswersOf(reed);
            BellPull pull = Pulls(reed);
            Strikes(reed, pull, left);
            Strikes(reed, pull, right);
            // Before the Host hears of it.
            Assert.AreEqual(Refusal.None, wick.Guest.TakeObject(new Spot(156, Ground), wick.Body));
            Assert.IsNull(objects[new Spot(156, Ground)]);
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { HitRefusal.NothingThere, HitRefusal.None }, Whys(answers));
            Assert.AreEqual((60_000, 60_000 - 65), (Mobs[left].Health, Mobs[right].Health));
        }

        // 2.5 to spare for each: the lamp out of the box, and the target from the lamp or the line.
        [TestCase(145, 145.5f, HitRefusal.None)]
        [TestCase(144, 145.5f, HitRefusal.TooFar)]
        [TestCase(150, 155.8f, HitRefusal.None)]
        [TestCase(150, 156.2f, HitRefusal.TooFar)]
        [TestCase(0, 171.8f, HitRefusal.None)]
        [TestCase(0, 172.2f, HitRefusal.TooFar)]
        public void TheHostLooksWhetherTheLampAndTheTargetCanBeMeant(int lamp, float mobAt, HitRefusal refusal)
        {
            if (lamp > 0)
                LampAt(lamp);
            Pc reed = Attacker(false, 160.5f, ItemKind.BellPull);
            float half = Mob.Of(MobKind.Trundler).Width / 2;
            // Its near side is half a Block nearer than the middle of the numbers above.
            int mob = Dummy(lamp == 144 || lamp == 145 ? mobAt : mobAt - 0.5f + half);
            Fight(0.5);
            var answers = AnswersOf(reed);
            Hit(reed, Pulls(reed).Blow, HitTarget.Mob(mob), lamp > 0 ? 1 + Ground * truth.Width + lamp : 0);
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { refusal }, Whys(answers));
        }

        [Test]
        public void ALampStrikesTheBareBackThatIsTurnedToIt([Values] bool fromBehind)
        {
            LampAt(168);
            Pc reed = Attacker(false, 160.5f, ItemKind.BellPull);
            int ram = Ram(166, facesRight: !fromBehind);
            Fight(1);
            var answers = AnswersOf(reed);
            // The cord hangs near its player.
            BellPull pull = Pulls(reed, size: 0.1f);
            Strikes(reed, pull, ram);
            Fight(0.5);
            Assert.AreEqual(Mob.Of(MobKind.HillRam).DamageFrom(65, fromBehind), answers.Single().Answer.Damage);
        }

        // A Lamp Post shines from its third Spot, over whoever stands beside it.
        [Test]
        public void ATallLampStrikesFromItsLight()
        {
            objects.Put(new WorldObject(ObjectKind.LampPost, new Spot(168, Ground)));
            Pc reed = Attacker(false, 160.5f, ItemKind.BellPull);
            int lying = NineBreathsAt(166, Ground + 0.5f, MobAct.Goes, health: 60_000);
            Fight(1);
            MobState it = Mobs[lying];
            int fromAbove = it.DamageFrom(65, 168.5f, Ground + 2.5f);
            Assert.AreEqual(2 * it.DamageFrom(65, 168.5f, Ground + 0.5f), fromAbove, "it is weak from above");
            var gates = new List<(float, float)>();
            host.IsGuarded = (mob, from) => { gates.Add((from.X, from.Y)); return false; };
            var answers = AnswersOf(reed);
            BellPull pull = Pulls(reed, size: 0.1f);
            Strikes(reed, pull, lying);
            Fight(0.5);
            Assert.AreEqual(fromAbove, answers.Single().Answer.Damage);
            CollectionAssert.AreEqual(new[] { (168.5f, Ground + 2.5f) }, gates);
        }

        // Its reach is a line, and not a circle round its player.
        [Test]
        public void ItMeetsAStuckFlameOrAStoneOnlyWhereItsCordCanHang([Values] bool aims)
        {
            Pc reed = Joined(1, 155.5f, Armed(ItemKind.BellPull)), friend = JoinedHere(2, 169.5f, Armed(ItemKind.NineSkips));
            HasStuck(friend);
            var refused = RefusedOf(reed);
            reed.Guest.HitFlame(Pulls(reed, isBig: false, dirX: aims ? 1 : -1).Blow.Use, Post, CellSide.Left, reed.Body);
            Fight(1);
            CollectionAssert.AreEqual(aims ? new HitRefusal[0] : new[] { HitRefusal.TooFar }, refused.Select(one => one.Item3));
            refused.Clear();

            // From the other side of that Block, away from it.
            reed.Body = new Body(175.5f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(1, reed.Body);
            Fight(0.5);
            Blow thrown = Swing(friend, ItemKind.NineSkips);
            Fight(0.1);
            StoneState at = new SkipStone(thrown).At(truth, now);
            reed.Guest.Bat(Pulls(reed, isBig: false, dirX: aims ? -1 : 1).Blow.Use, 2, thrown.Use, 0, new StoneBat(1, at.X, at.Y, 1, 0, false, now, at.Skips), reed.Body);
            Fight(0.5);
            CollectionAssert.AreEqual(aims ? new HitRefusal[0] : new[] { HitRefusal.TooFar }, refused.Select(one => one.Item3));
        }

        // ---- Two together

        [TestCase(0.49, true)]
        [TestCase(0.51, false)]
        public void TheLampsThatTwoShareFlashOnceMore(double apart, bool together)
        {
            // Only the first has the one on the left in their box, and only the second the one on the right.
            foreach (int x in new[] { 150, 158, 166, 174 })
                LampAt(x);
            Pc wick = JoinedHere(9, 160.5f, Armed(ItemKind.BellPull)), reed = JoinedHere(8, 164.5f, Armed(ItemKind.BellPull));
            int left = Dummy(151), one = Dummy(158.5f), other = Dummy(167), right = Dummy(175), between = Dummy(162.5f);
            var struck = new List<(int Mob, int Player, int Damage, double At)>();
            host.MobStruck += (mob, player, damage) => struck.Add((mob, player, damage, now));
            Fight(0.6);
            double second = now;
            BellPull late = Pulls(reed), early = Pulls(wick, after: -apart);
            CollectionAssert.AreEquivalent(together ? new[] { 158, 166 } : new int[0], early.SharedWith(late).Select(lamp => lamp.Spot.X));
            Fight(0.25);
            Assert.IsEmpty(struck, "not yet");
            Fight(1);
            CollectionAssert.AreEquivalent(together ? new[] { (one, 8, 33), (other, 8, 33) } : new (int, int, int)[0],
                struck.Select(hit => (hit.Mob, hit.Player, hit.Damage)), "of the later one, though the Host heard of it first");
            Assert.IsTrue(struck.All(hit => hit.At - second >= 0.3 - 1e-6 && hit.At - second < 0.35));
            Assert.AreEqual((60_000, 60_000, 60_000), (Mobs[left].Health, Mobs[right].Health, Mobs[between].Health));
        }

        [Test]
        public void AThirdPullAddsNothingButGoesTogetherWithAFourth([Values] bool isThereAFourth)
        {
            LampAt(162);
            var all = Enumerable.Range(0, 4).Select(i => JoinedHere(6 + i, 159.5f + i, Armed(ItemKind.BellPull))).ToArray();
            // Within reach of two lamps at once, and it is hit once.
            LampAt(165);
            int mob = Dummy(164);
            Fight(0.6);
            for (int i = 0; i < (isThereAFourth ? 4 : 3); i++)
                Pulls(all[i], after: -0.4 + i * 0.1);
            Fight(1);
            Assert.AreEqual(60_000 - (isThereAFourth ? 66 : 33), Mobs[mob].Health);
        }

        [Test]
        public void WhatIsGoneByThenDoesNotFlash([Values("nothing", "lamp", "second", "second, and another has their number", "first")] string gone)
        {
            LampOfAPlayerAt(162);
            Pc first = Joined(1, 160.5f, Armed(ItemKind.BellPull)), second = Joined(2, 161.5f, Armed(ItemKind.BellPull));
            int mob = Dummy(164);
            Fight(0.6);
            Pulls(first);
            Pulls(second, after: 0.05);
            // The Host has heard of both, and the flash is still to come.
            Fight(0.16);
            if (gone == "lamp")
                Assert.AreEqual(Refusal.None, first.Guest.TakeObject(new Spot(162, Ground), first.Body));
            else if (gone != "nothing")
                Leave(gone == "first" ? first : second);
            if (gone.EndsWith("number"))
                JoinedHere(2, 161.5f, With());
            Fight(1);
            Assert.AreEqual(gone == "nothing" || gone == "first" ? 60_000 - 33 : 60_000, Mobs[mob].Health);
        }

        [Test]
        public void ABossAndHisPartFlashAsOne()
        {
            LampAt(162);
            Pc first = JoinedHere(8, 160.5f, Armed(ItemKind.BellPull)), second = JoinedHere(9, 161.5f, Armed(ItemKind.BellPull));
            HushFights();
            host.SeeBoss(Hush.Number, new Body(164, Ground + 1.6f, 2.4f, 3.2f), new Body(164, Ground + 1, 0.8f, 0.8f));
            var struck = new List<(int, int)>();
            host.BossStruck = (target, player, damage) =>
            {
                struck.Add((player, damage));
                return damage;
            };
            Pulls(first);
            Pulls(second, after: 0.05);
            Fight(1);
            CollectionAssert.AreEqual(new[] { (9, 33) }, struck);
        }

        [Test]
        public void TheFlashReachesTheLegsOfAKindShadeAndHitsItOnce([Values] bool isItsHeadDown)
        {
            LampAt(162);
            Pc first = JoinedHere(8, 160.5f, Armed(ItemKind.BellPull)), second = JoinedHere(9, 161.5f, Armed(ItemKind.BellPull));
            // With its head down all three parts are in reach, and it does not fly away when it is hit.
            int bird = Bird(isItsHeadDown ? 163.5f : 165);
            Mobs.Set(bird, isItsHeadDown ? Mobs[bird].With(60_000).Doing(MobAct.Rests, now) : Mobs[bird].With(60_000));
            var struck = new List<int>();
            host.MobStruck += (mob, player, damage) => struck.Add(mob);
            Fight(0.6);
            Pulls(first);
            Pulls(second, after: 0.05);
            Fight(1);
            CollectionAssert.AreEqual(new[] { bird }, struck);
        }
    }
}
