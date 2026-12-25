using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The Sand Gulp runs apart and builds itself up again: docs/sandbox/first-lands-mobs.md (#87). It is 1.2 wide and 1 high
    // and stands in two columns, so one at 163 is in 162 and 163.
    public sealed partial class WorldMessagesTests
    {
        private readonly List<(string What, int Mob, double At)> sand = new List<(string, int, double)>();
        private readonly List<int> struck = new List<int>();

        private IEnumerable<string> SandDid => sand.Select(one => one.What);

        // The Host's own player: what they do reaches the Host at once.
        private Pc Striker(float x = 161, int player = 1)
        {
            if (player == 1)
            {
                sand.Clear();
                struck.Clear();
                host.MobRunsApart += mob => sand.Add(("apart", mob, now));
                host.MobBuildsUp += mob => sand.Add(("builds", mob, now));
                host.MobIsWhole += mob => sand.Add(("whole", mob, now));
                host.MobStruck += (mob, by, damage) => struck.Add(damage);
            }
            return JoinedHere(player, x, Armed(ItemKind.StayThere, ItemKind.PocketCandle));
        }

        // Its top is so high in these columns, and it is of this kind.
        private void Floor(int fromX, int toX, int top = Ground, BlockKind kind = BlockKind.Sand)
        {
            for (int x = fromX; x <= toX; x++)
                for (int y = Ground - 10; y < Ground + 10; y++)
                    truth[new Spot(x, y)] = y >= top ? default : new Block(y == top - 1 ? kind : BlockKind.Stone);
        }

        private int SandGulpAt(float x = 163, bool facesRight = true, float feet = Ground) =>
            Mobs.Add(new MobState(MobKind.SandGulp, x, feet + 0.5f, facesRight).With(60_000));

        private void HitWith(Pc pc, int mob, ItemKind weapon = ItemKind.StrayHand) =>
            Shoot(pc, mob, dirX: Mobs[mob].X < pc.Body.X ? -1 : 1, weapon: weapon);

        // It stands on loose ground, and every way is stone.
        private int SandGulpWithNoWay(bool facesRight = true)
        {
            Floor(130, 190, kind: BlockKind.Stone);
            Floor(162, 163);
            return SandGulpAt(facesRight: facesRight);
        }

        [Test]
        public void HitItRunsApartAndComesUp8BlocksFurtherAndEverybodySeesIt()
        {
            Floor(130, 190);
            Pc friend = Joined(2, 158.5f), reed = Striker();
            int gulp = SandGulpAt();
            Mobs.Set(gulp, Mobs[gulp].Doing(MobAct.Warns, now, 160, Ground));
            Fight(0.5);
            double from = now;

            HitWith(reed, gulp);

            CollectionAssert.AreEqual(new[] { ("apart", gulp, from) }, sand);
            Assert.AreEqual((MobAct.Flag, from, 171f, Ground + 0.5f, 60_000 - 10),
                (Mobs[gulp].Act, Mobs[gulp].Since, Mobs[gulp].AimX, Mobs[gulp].AimY, Mobs[gulp].Health));
            for (int tick = 1; tick < 49; tick++)
            {
                // Whoever moves it does not know yet.
                Mobs.Set(gulp, Mobs[gulp].At(150, Ground + 3, false).Doing(MobAct.Strikes, now));
                PlayATick();
                Assert.AreEqual((MobAct.Flag, from, true), (Mobs[gulp].Act, Mobs[gulp].Since, Mobs[gulp].FacesRight));
                Assert.AreEqual(163 + 8 * (now - from), Mobs[gulp].X, 1e-3);
                Assert.AreEqual(Ground + 0.5f, Mobs[gulp].Y, 1e-4);
            }
            Ticks(4);
            Assert.AreEqual(("builds", gulp), (sand.Last().What, sand.Last().Mob));
            double up = sand.Last().At;
            Assert.AreEqual(from + 1, up, 0.03);
            Assert.AreEqual((MobAct.BuildsUp, up, 171f, Ground + 0.5f), (Mobs[gulp].Act, Mobs[gulp].Since, Mobs[gulp].X, Mobs[gulp].Y));
            Ticks(20);
            AssertTheSameMobs(friend);
            Assert.AreEqual(MobAct.BuildsUp, friend.Guest.Mobs[gulp].Act);
            Ticks(24);
            CollectionAssert.AreEqual(new[] { "apart", "builds", "whole" }, SandDid);
            Assert.AreEqual(up + 0.8, sand.Last().At, 0.03);
            Assert.AreEqual((MobAct.Goes, sand.Last().At, 171f), (Mobs[gulp].Act, Mobs[gulp].Since, Mobs[gulp].X));
            Mobs.Set(gulp, Mobs[gulp].At(172, Ground + 0.5f, false).Doing(MobAct.Warns, now, 160, Ground));
            Fight(0.5);
            Assert.AreEqual((172f, MobAct.Warns), (Mobs[gulp].X, Mobs[gulp].Act), "it is free again");
            AssertTheSameMobs(friend);
        }

        [TestCase(161f, true, 171f)]
        [TestCase(161f, false, 171f)]
        [TestCase(165f, true, 155f)]
        [TestCase(165f, false, 155f)]
        [TestCase(163f, true, 171f)]
        [TestCase(163f, false, 155f)]
        public void ItsFlagGoesAwayFromWhereTheBlowCame(float striker, bool facesRight, float end)
        {
            Floor(130, 190);
            Pc reed = Striker(striker);
            int gulp = SandGulpAt(facesRight: facesRight);
            Fight(0.5);
            HitWith(reed, gulp);
            Assert.AreEqual(end, Mobs[gulp].AimX);
            Ticks(52);
            Assert.AreEqual((MobAct.BuildsUp, end, facesRight), (Mobs[gulp].Act, Mobs[gulp].X, Mobs[gulp].FacesRight));
        }

        // Its first column from 167 on is another ground.
        [TestCase("stone", 166f, 0)]
        [TestCase("one up", 171f, 1)]
        [TestCase("one up, of stone", 166f, 0)]
        [TestCase("one up under a roof", 166f, 0)]
        [TestCase("two up", 166f, 0)]
        [TestCase("two down", 171f, -2)]
        [TestCase("two down, of stone", 167f, 0)]
        [TestCase("three down", 167f, 0)]
        [TestCase("a hole", 171f, 0)]
        [TestCase("a platform", 166f, 0)]
        [TestCase("a door", 166f, 0)]
        [TestCase("a low roof", 166f, 0)]
        public void WhereItsFlagStops(string what, float end, int up)
        {
            Floor(130, 190);
            switch (what)
            {
                case "stone": Floor(167, 190, kind: BlockKind.Stone); break;
                case "one up": Floor(167, 190, Ground + 1); break;
                case "one up, of stone": Floor(167, 190, Ground + 1, BlockKind.Stone); break;
                case "one up under a roof": Floor(167, 190, Ground + 1); truth[new Spot(165, Ground + 1)] = new Block(BlockKind.Stone); break;
                case "two up": Floor(167, 190, Ground + 2); break;
                case "two down": Floor(167, 190, Ground - 2); break;
                case "two down, of stone": Floor(167, 190, Ground - 2, BlockKind.Stone); break;
                case "three down": Floor(167, 190, Ground - 3); break;
                case "a hole": Floor(167, 167, Ground - 6); break;
                case "a platform": truth[new Spot(167, Ground - 1)] = new Block(BlockKind.Timber, BlockShape.Platform); break;
                case "a door": objects.Put(new WorldObject(ObjectKind.Door, new Spot(167, Ground))); break;
                case "a low roof": truth[new Spot(167, Ground)] = new Block(BlockKind.Stone); truth[new Spot(167, Ground + 1)] = new Block(BlockKind.Stone); break;
            }
            Pc reed = Striker();
            int gulp = SandGulpAt();
            Fight(0.5);
            double from = now;
            HitWith(reed, gulp);
            Assert.AreEqual((end, Ground + up + 0.5f), (Mobs[gulp].AimX, Mobs[gulp].AimY), "it says so at once");
            Ticks(52);
            Assert.AreEqual((MobAct.BuildsUp, end, Ground + up + 0.5f), (Mobs[gulp].Act, Mobs[gulp].X, Mobs[gulp].Y));
            Assert.AreEqual(from + (end - 163) / 8, Mobs[gulp].Since, 0.03, "it does not wait there");
        }

        [Test]
        public void ItsFlagStopsAtTheEdgeOfTheWorld()
        {
            Floor(300, 319);
            Pc reed = Striker(314);
            int gulp = SandGulpAt(316);
            Fight(0.5);
            HitWith(reed, gulp);
            Ticks(52);
            Assert.AreEqual((MobAct.BuildsUp, 319f), (Mobs[gulp].Act, Mobs[gulp].X));
        }

        [TestCase(BlockKind.Sand, true)]
        [TestCase(BlockKind.PackedSand, true)]
        [TestCase(BlockKind.Silt, true)]
        [TestCase(BlockKind.Rubble, true)]
        [TestCase(BlockKind.Snow, true)]
        [TestCase(BlockKind.Stone, false)]
        [TestCase(BlockKind.Sandstone, false)]
        [TestCase(BlockKind.Timber, false)]
        public void OnlyOnLooseGroundUnderAllOfIt(BlockKind kind, bool runs)
        {
            Floor(130, 190);
            Floor(163, 163, kind: kind);
            Pc reed = Striker();
            int gulp = SandGulpAt();
            Fight(0.5);
            HitWith(reed, gulp);
            Assert.AreEqual(runs ? MobAct.Flag : MobAct.Goes, Mobs[gulp].Act);
            Assert.AreEqual(60_000 - 10, Mobs[gulp].Health);
        }

        [Test]
        public void OneFootOverNothingIsNoFootOnStone()
        {
            Floor(130, 190);
            Floor(162, 162, Ground - 5);
            Pc reed = Striker();
            int gulp = SandGulpAt();
            Fight(0.5);
            HitWith(reed, gulp);
            Assert.AreEqual(MobAct.Flag, Mobs[gulp].Act);
        }

        [TestCase(MobAct.Goes, true)]
        [TestCase(MobAct.Warns, true)]
        [TestCase(MobAct.Rests, true)]
        [TestCase(MobAct.Strikes, false)]
        [TestCase(MobAct.Hops, false)]
        [TestCase(MobAct.OnWall, false)]
        public void InTheAirOrOnAWallItDoesNotAndThenTheNextBlowMay(MobAct act, bool runs)
        {
            Floor(130, 190);
            Pc reed = Striker();
            int gulp = SandGulpAt();
            Mobs.Set(gulp, Mobs[gulp].Doing(act, now, 164, Ground));
            Fight(0.5);
            HitWith(reed, gulp);
            Assert.AreEqual(runs ? MobAct.Flag : act, Mobs[gulp].Act);
            if (runs)
                return;
            CollectionAssert.IsEmpty(sand);
            Mobs.Set(gulp, Mobs[gulp].Doing(MobAct.Goes, now));
            Fight(1);
            HitWith(reed, gulp);
            Assert.AreEqual(MobAct.Flag, Mobs[gulp].Act, "that one did not count");
        }

        [Test]
        public void WhileItIsHighOverTheGroundItDoesNot()
        {
            Floor(130, 190);
            Pc reed = Striker();
            int gulp = SandGulpAt(feet: Ground + 0.3f);
            Fight(0.5);
            HitWith(reed, gulp);
            Assert.AreEqual((MobAct.Goes, 60_000 - 10), (Mobs[gulp].Act, Mobs[gulp].Health));
        }

        [Test]
        public void WhileItIsStuckItDoesNot()
        {
            Pc wick = Sticky(), reed = JoinedHere(2, 161, Armed());
            Floor(162, 190, kind: BlockKind.Stone);
            int gulp = SandGulpAt();
            Fight(0.5);
            StickTo(wick, HitTarget.Mob(gulp));
            Assert.IsTrue(Mobs[gulp].IsStuck(now), "on stone");
            Floor(162, 190);
            HitWith(reed, gulp);
            Assert.AreEqual(MobAct.Goes, Mobs[gulp].Act);
            Fight(3.1);
            HitWith(reed, gulp);
            Assert.AreEqual(MobAct.Flag, Mobs[gulp].Act);
        }

        [Test]
        public void AHeadThatSticksDoesNotStickToItsFlag()
        {
            Pc wick = Sticky();
            Floor(162, 190);
            int gulp = SandGulpAt();
            Fight(0.5);
            StickTo(wick, HitTarget.Mob(gulp));
            Assert.AreEqual((MobAct.Flag, false), (Mobs[gulp].Act, Mobs[gulp].IsStuck(now)));
        }

        [Test]
        public void WithNoWayItBuildsItselfUpAtOnceAndOnlyOnceIn3Seconds()
        {
            Pc reed = Striker();
            int gulp = SandGulpWithNoWay();
            Fight(0.5);
            double from = now;
            HitWith(reed, gulp);
            CollectionAssert.AreEqual(new[] { ("apart", gulp, from), ("builds", gulp, from) }, sand);
            Assert.AreEqual((MobAct.BuildsUp, from, 163f), (Mobs[gulp].Act, Mobs[gulp].Since, Mobs[gulp].X));
            while (now < from + 2.94)
                PlayATick();
            HitWith(reed, gulp);
            Assert.AreEqual((MobAct.Goes, 60_000 - 20, 3), (Mobs[gulp].Act, Mobs[gulp].Health, sand.Count));
            Fight(0.6);
            HitWith(reed, gulp);
            Assert.AreEqual((MobAct.BuildsUp, now), (Mobs[gulp].Act, Mobs[gulp].Since), "3 s after it ran apart, not after the last blow");
        }

        [Test]
        public void EvenAfterALateTickItMustFinishBuildingBeforeItCanRunApartAgain()
        {
            Floor(130, 190, kind: BlockKind.Stone);
            Floor(162, 164);
            Pc reed = Striker(162);
            int gulp = SandGulpAt();
            Fight(0.5);
            HitWith(reed, gulp);
            Assert.AreEqual(MobAct.Flag, Mobs[gulp].Act);

            // The next tick comes after the three seconds. It has only just begun to build.
            now += 3;
            PlayATick();
            double up = now;
            Assert.AreEqual((MobAct.BuildsUp, 164f), (Mobs[gulp].Act, Mobs[gulp].X));
            Ticks(10);
            HitWith(reed, gulp);
            Assert.AreEqual((60_000 - 30, up), (Mobs[gulp].Health, Mobs[gulp].Since));
            Ticks(32);
            CollectionAssert.AreEqual(new[] { "apart", "builds", "whole" }, SandDid);
        }

        [Test]
        public void ABlowThatBeatsItDoesNotMakeItRunApart()
        {
            Floor(130, 190);
            Pc reed = Striker();
            int gulp = SandGulpAt();
            Mobs.Set(gulp, Mobs[gulp].With(10));
            // The hit is reported before the beaten Mob disappears. Even then there must be no flag.
            MobAct? atHit = null;
            host.MobStruck += (mob, by, damage) => atHit = Mobs[mob].Act;
            Fight(0.5);
            HitWith(reed, gulp);
            Assert.AreEqual(MobAct.Goes, atHit);
            Assert.IsFalse(Mobs.Has(gulp));
            CollectionAssert.IsEmpty(sand);
        }

        [Test]
        public void NoOtherMobRunsApart()
        {
            Floor(130, 190);
            Pc reed = Striker();
            int gulp = Gulp(163);
            Fight(0.5);
            HitWith(reed, gulp);
            Assert.AreEqual(MobAct.Goes, Mobs[gulp].Act);
            CollectionAssert.IsEmpty(sand);
        }

        [Test]
        public void NothingHitsItsFlagAndAThreadOnItEnds()
        {
            Floor(130, 168);
            Pc reed = Joined(2, 160.5f), wick = Striker();
            int gulp = SandGulpAt();
            Fight(0.5);
            Holds(reed, ThreadEnd.OnMob(gulp));
            HitWith(wick, gulp);
            Assert.IsTrue(host.ThreadOf(reed.Player).IsNothing);
            Fight(0.1);
            HoldsNot(reed, ThreadEnd.OnMob(gulp), Refusal.NothingThere);
            Assert.AreEqual(MobAct.Flag, Mobs[gulp].Act);
            HitWith(wick, gulp);
            Assert.AreEqual(60_000 - 10, Mobs[gulp].Health);
            Fight(0.3);
            double up = Mobs[gulp].Since;
            Assert.AreEqual(MobAct.BuildsUp, Mobs[gulp].Act);
            Holds(reed, ThreadEnd.OnMob(gulp));
            Assert.AreEqual(Refusal.None, reed.Guest.Pull(ThreadEnd.OnMob(gulp), reed.Body));
            Play(0.3);
            Assert.AreEqual(Refusal.None, LastAnswer(reed));
            Assert.AreEqual((MobAct.BuildsUp, up), (Mobs[gulp].Act, Mobs[gulp].Since), "it goes on building");
        }

        [Test]
        public void WhileItBuildsItselfUpAllDamageCountsDoubleAndItDoesNotRunApartAgain()
        {
            Pc reed = Striker(), wick = Striker(160.8f, 2);
            int gulp = SandGulpWithNoWay();
            Fight(0.5);
            HitWith(reed, gulp);
            Ticks(20);
            HitWith(wick, gulp);
            CollectionAssert.AreEqual(new[] { 10, 20 }, struck);
            Assert.AreEqual((60_000 - 30, 2), (Mobs[gulp].Health, sand.Count));
            Fight(0.8);
            HitWith(reed, gulp);
            CollectionAssert.AreEqual(new[] { 10, 20, 10 }, struck, "whole again");
        }

        [Test]
        public void AHelpersBlowMakesItRunApartToo()
        {
            Pc reed = Owner();
            CallKettle(reed);
            sand.Clear();
            host.MobRunsApart += mob => sand.Add(("apart", mob, now));
            Floor(130, 190);
            int gulp = SandGulpAt(162.2f);
            Fight(3);
            CollectionAssert.IsNotEmpty(sand);
            Assert.AreEqual(gulp, sand[0].Mob);
        }

        [Test]
        public void FireOnItsFlagGoesOutAndABurningBlowDoesNotLightIt()
        {
            // One step only: it has already come up when the next fire damage is due.
            Floor(130, 190, kind: BlockKind.Stone);
            Floor(162, 164);
            Pc reed = Striker();
            int gulp = SandGulpAt(), other = SandGulpAt();
            var burnt = Burnt();
            Mobs.Set(gulp, Mobs[gulp].Doing(MobAct.Hops, now, 164, Ground));
            Fight(0.5);
            SetsAlight(reed, HitTarget.Mob(gulp));
            reed.Guest.SendHits(now, reed.Body);
            Assert.IsTrue(Mobs[gulp].Lasting.Burns(now), "in the air");
            Mobs.Set(gulp, Mobs[gulp].Doing(MobAct.Goes, now));
            Fight(0.6);
            bool? burnsAtHit = null;
            host.MobStruck += (mob, by, damage) => burnsAtHit = reed.Guest.Mobs[mob].Lasting.Burns(now);
            HitWith(reed, gulp);
            Assert.AreEqual(false, burnsAtHit, "the very first news of the flag");
            Assert.AreEqual((MobAct.Flag, false), (Mobs[gulp].Act, Mobs[gulp].Lasting.Burns(now)));
            Fight(0.6);
            SetsAlight(reed, HitTarget.Mob(other));
            reed.Guest.SendHits(now, reed.Body);
            Assert.AreEqual((MobAct.Flag, false), (Mobs[other].Act, Mobs[other].Lasting.Burns(now)));
            Fight(5);
            CollectionAssert.IsEmpty(burnt);
        }

        [Test]
        public void FireDoesNotMakeItRunApartNorCountDouble()
        {
            Pc reed = Striker();
            int gulp = SandGulpWithNoWay();
            var burnt = Burnt();
            Mobs.Set(gulp, Mobs[gulp].Doing(MobAct.Hops, now, 164, Ground));
            Fight(0.5);
            SetsAlight(reed, HitTarget.Mob(gulp));
            reed.Guest.SendHits(now, reed.Body);
            Mobs.Set(gulp, Mobs[gulp].Doing(MobAct.Goes, now));
            Fight(1.2);
            Assert.AreEqual((1, 0), (burnt.Count, sand.Count));
            HitWith(reed, gulp);
            Fight(0.6);
            Assert.AreEqual((MobAct.BuildsUp, true), (Mobs[gulp].Act, burnt.Count > 1));
            Assert.That(burnt.Select(one => one.Damage), Is.All.EqualTo(1));
        }

        [Test]
        public void IfTheGroundUnderItsFlagIsDugAwayItComesUpWhereItLands()
        {
            Floor(130, 190);
            Pc reed = Striker();
            int gulp = SandGulpAt();
            Fight(0.5);
            HitWith(reed, gulp);
            Ticks(14);
            // Its flag is in 164 and 165, and a little further.
            Floor(160, 175, Ground - 4, BlockKind.Stone);
            Ticks(10);
            Assert.AreEqual((MobAct.Flag, 165f), (Mobs[gulp].Act, Mobs[gulp].X), "it falls");
            Assert.That(Mobs[gulp].Y, Is.InRange(Ground - 3f, Ground + 0.4f));
            Ticks(14);
            Assert.AreEqual((MobAct.BuildsUp, 165f, Ground - 3.5f), (Mobs[gulp].Act, Mobs[gulp].X, Mobs[gulp].Y), "on stone as well");
            CollectionAssert.AreEqual(new[] { "apart", "builds" }, SandDid);
        }

        [Test]
        public void HalfBuiltItMayBeMovedAndGoesOnBuilding()
        {
            Pc reed = Striker(), friend = Joined(2, 158.5f);
            int gulp = SandGulpWithNoWay();
            Fight(0.5);
            double from = now;
            HitWith(reed, gulp);
            Ticks(10);
            for (int i = 0; i < 28; i++)
            {
                Mobs.Set(gulp, Mobs[gulp].At(164, Ground - 2, false).Doing(MobAct.Hops, now, 164, Ground - 4));
                PlayATick();
                Assert.AreEqual((MobAct.BuildsUp, from, 164f, Ground - 2f), (Mobs[gulp].Act, Mobs[gulp].Since, Mobs[gulp].X, Mobs[gulp].Y));
            }
            Ticks(4);
            Assert.AreEqual((MobAct.Goes, 164f), (Mobs[gulp].Act, Mobs[gulp].X));
            Fight(0.5);
            AssertTheSameMobs(friend);
        }

        [Test]
        public void TheJellyThatMakesItRunApartDoesNotPushItAndNoWallHoldsItMeanwhile()
        {
            Pc reed = Shooter();
            int gulp = SandGulpWithNoWay();
            Wall(164);
            Fight(0.5);
            Shoot(reed, gulp);
            Ticks(60);
            Assert.AreEqual((0, 0, MobAct.Goes), (pushes.Count, hung.Count, Mobs[gulp].Act));
        }

        [Test]
        public void AnotherJellyPushesItWhileItBuildsButHangsItNowhere([Values] bool besideAWall, [Values(0, 5)] int ticks)
        {
            Pc reed = Shooter(), wick = Shooter(160.8f, 2);
            int gulp = SandGulpWithNoWay();
            if (besideAWall)
                Wall(164);
            Fight(0.5);
            Shoot(reed, gulp, weapon: ItemKind.StrayHand);
            Ticks(ticks);
            Shoot(wick, gulp);
            Ticks(20);
            Assert.AreEqual((1, 0, MobAct.BuildsUp), (pushes.Count, hung.Count, Mobs[gulp].Act));
        }

        [TestCase("struck")]
        [TestCase("apart")]
        public void WhoeverHearsOfItMayTakeItAwayAtOnce(string when)
        {
            Pc reed = Striker();
            int gulp = SandGulpWithNoWay();
            if (when == "struck")
                host.MobStruck += (mob, by, damage) => host.MobTakenAway(mob);
            else
                host.MobRunsApart += mob => host.MobTakenAway(mob);
            Fight(0.5);
            HitWith(reed, gulp);
            Fight(1);
            CollectionAssert.AreEqual(when == "struck" ? new string[0] : new[] { "apart" }, SandDid);
        }

        [Test]
        public void OneThatIsTakenAwayAsAFlagIsForgottenAlsoByWhoeverHearsOfAnother()
        {
            Floor(130, 190);
            Pc reed = Striker(), wick = Striker(160.8f, 2);
            int first = SandGulpAt(), other = SandGulpAt(), third = SandGulpAt();
            Fight(0.5);
            host.MobBuildsUp += mob => host.MobTakenAway(other);
            HitWith(reed, first);
            HitWith(wick, other);
            Ticks(20);
            Assert.AreEqual((MobAct.Flag, MobAct.Flag), (Mobs[first].Act, Mobs[other].Act));
            HitWith(reed, third);
            host.MobTakenAway(third);
            Fight(3);
            Assert.AreEqual((MobAct.Goes, false, false), (Mobs[first].Act, Mobs.Has(other), Mobs.Has(third)));
        }
    }
}
