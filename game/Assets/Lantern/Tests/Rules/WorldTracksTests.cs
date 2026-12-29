using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private IReadOnlyList<int> Tracks(Pc player, int places = 3)
        {
            var spots = Enumerable.Range(0, places).Select(i => new Spot(177 + i * 2, Ground)).ToArray();
            var players = new[] { new PlayerThere(player.Body, MobPlace.DimOrUnderground) };
            return host.TryTracks(spots, players, Array.Empty<Spot>());
        }

        private void Dunes()
        {
            for (int x = 120; x < 200; x++)
                truth[new Spot(x, Ground - 1)] = new Block(BlockKind.Sand);
        }

        [Test]
        public void TracksComeAsThreeOrNotAtAllAndALateGuestSeesThePrints()
        {
            Dunes();
            Pc reed = Joined(1);
            Assert.IsEmpty(Tracks(reed, 2));
            truth[new Spot(182, Ground - 1)] = new Block(BlockKind.Stone);
            Assert.IsEmpty(Tracks(reed));
            Assert.IsEmpty(Mobs.Ids);
            truth[new Spot(182, Ground - 1)] = new Block(BlockKind.Sand);
            var pack = Tracks(reed);
            Assert.AreEqual(3, pack.Count);
            Assert.IsEmpty(Tracks(reed));
            Pc wick = Joined(2);
            CollectionAssert.AreEquivalent(pack, wick.Guest.Mobs.Keys);
            foreach (int id in pack)
                Assert.AreEqual((MobKind.NobodysTracks, MobAct.Hidden, 20),
                    (wick.Guest.Mobs[id].Kind, wick.Guest.Mobs[id].Act, wick.Guest.Mobs[id].Health));
        }

        [Test]
        public void TracksShareOneWarningAndLoseTheLeapWhenThePlayerBuilds()
        {
            Dunes();
            var pack = Tracks(Joined(1));
            var turns = new AttackTurns();
            var players = new[] { TrackPlayer(2, 185), TrackPlayer(1, 175) };
            void Step()
            {
                PlayATick();
                host.StepTracks(players, turns);
            }
            Step();
            Assert.AreEqual(pack[0], pack.Single(id => Mobs[id].Act == MobAct.Warns));
            Assert.AreEqual(175, Mobs[pack[0]].AimX);
            Assert.IsTrue(turns.Has(pack[0]));
            for (int i = 0; i < 25; i++)
                Step();
            Assert.AreEqual(1, pack.Count(turns.Has));
            for (int x = 174; x < 177; x++)
                truth[new Spot(x, Ground - 1)] = new Block(BlockKind.Timber);
            for (int i = 0; i < 7; i++)
                Step();
            Assert.AreEqual(MobAct.Rests, Mobs[pack[0]].Act);
            Assert.IsFalse(turns.Has(pack[0]));
            Assert.IsFalse(pack.Any(id => Mobs[id].Act == MobAct.Strikes));
        }

        private static SeenPlayer TrackPlayer(int id, float x) =>
            new SeenPlayer(id, new Body(x, Ground + 0.5f, 0.8f, 1), 1, 1, false, true, false);

        [Test]
        public void TracksAimAgainAtLaunchAndGiveBackTheTurnOnLanding()
        {
            Dunes();
            var pack = Tracks(Joined(1));
            int first = pack[0];
            var turns = new AttackTurns();
            void Step(float x)
            {
                PlayATick();
                host.StepTracks(new[] { TrackPlayer(1, x) }, turns);
            }
            Step(174);
            for (int i = 0; i < 34 && Mobs[first].Act == MobAct.Warns; i++)
                Step(173);
            Assert.AreEqual((MobAct.Strikes, 173f), (Mobs[first].Act, Mobs[first].AimX));
            Assert.IsTrue(turns.Has(first));
            for (int i = 0; i < 10; i++)
                Step(170);
            Assert.AreEqual(175.6f, Mobs[first].X, 0.01);
            Assert.AreEqual(Ground + 2.5f, Mobs[first].Y, 0.01);
            for (int i = 0; i < 11; i++)
                Step(170);
            Assert.AreEqual((MobAct.Rests, 173f), (Mobs[first].Act, Mobs[first].X));
            Assert.IsFalse(turns.Has(first));
            for (int i = 0; i < 51; i++)
                Step(170);
            Assert.AreEqual(MobAct.Hidden, Mobs[first].Act);
        }

        [Test]
        public void TracksRunSevenAcrossAndTheOtherTwoFlankWithoutJumpingToTheirPlaces()
        {
            Dunes();
            var pack = Tracks(Joined(1));
            var turns = new AttackTurns();
            var players = new[] { TrackPlayer(1, 166) };
            for (int i = 0; i < 25; i++)
            {
                PlayATick();
                host.StepTracks(players, turns);
            }
            CollectionAssert.AreEqual(new[] { 175f, 177f, 179f }, pack.Select(id => Mobs[id].X));
            for (int i = 0; i < 26; i++)
            {
                PlayATick();
                host.StepTracks(players, turns);
            }
            Assert.AreEqual(MobAct.Warns, Mobs[pack[0]].Act);
            Assert.AreEqual(171, Mobs[pack[0]].X);
            Assert.AreEqual(173, Mobs[pack[1]].X);
        }

        [Test]
        public void TracksHaveNoBodyForFireOrThreadUntilTheWarningAndLoseBothAfterRest()
        {
            Dunes();
            var pack = Tracks(Joined(1));
            int id = pack[0];
            Pc wick = Striker(176.5f, 2);
            Fight(0.5);
            SetsAlight(wick, HitTarget.Mob(id));
            wick.Guest.SendHits(now, wick.Body);
            wick.Guest.Hold(ThreadEnd.OnMob(id), wick.Body);
            Assert.IsTrue(host.ThreadOf(2).IsNothing);
            Assert.AreEqual(20, Mobs[id].Health);
            Assert.IsFalse(Mobs[id].Lasting.Burns(now));
            Fight(1);
            var turns = new AttackTurns();
            var players = new[] { TrackPlayer(2, 176) };
            host.StepTracks(players, turns);
            Assert.AreEqual(MobAct.Warns, Mobs[id].Act);
            wick.Guest.Hold(ThreadEnd.OnMob(id), wick.Body);
            Assert.AreEqual(ThreadEnd.OnMob(id), host.ThreadOf(2));
            // The big flame takes 40. Keep this one alive to see what becomes of the fire.
            Mobs.Set(id, Mobs[id].With(60));
            SetsAlight(wick, HitTarget.Mob(id));
            wick.Guest.SendHits(now, wick.Body);
            Assert.IsTrue(Mobs[id].Lasting.Burns(now));
            truth[new Spot(175, Ground - 1)] = new Block(BlockKind.Stone);
            Play(0.64);
            host.StepTracks(players, turns);
            Assert.AreEqual(MobAct.Rests, Mobs[id].Act);
            Play(1.02);
            host.StepTracks(players, turns);
            Assert.AreEqual(MobAct.Hidden, Mobs[id].Act);
            Assert.IsTrue(host.ThreadOf(2).IsNothing);
            Assert.IsFalse(Mobs[id].Lasting.Burns(now));
            int health = Mobs[id].Health;
            Play(1);
            Assert.AreEqual(health, Mobs[id].Health, "The fire is out on the Host as well as in the picture.");
        }

        [Test]
        public void TracksWaitForAnOrdinaryTurnAndAnOpenArc()
        {
            Dunes();
            var pack = Tracks(Joined(1));
            var turns = new AttackTurns();
            var players = new[] { TrackPlayer(1, 174) };
            for (int i = 0; i < AttackTurns.AtOnce; i++)
                turns.TryTake(50 + i, 1);
            host.StepTracks(players, turns);
            Assert.IsTrue(pack.All(id => Mobs[id].Act == MobAct.Hidden));
            turns.Give(50);
            for (int x = 170; x <= 185; x++)
                truth[new Spot(x, Ground + 2)] = new Block(BlockKind.Stone);
            host.StepTracks(players, turns);
            Assert.IsTrue(pack.All(id => Mobs[id].Act == MobAct.Hidden));
            for (int x = 170; x <= 185; x++)
                truth[new Spot(x, Ground + 2)] = default;
            host.StepTracks(players, turns);
            Assert.AreEqual(MobAct.Warns, Mobs[pack[0]].Act);
            Play(0.64);
            host.StepTracks(players, turns);
            Assert.AreEqual(MobAct.Strikes, Mobs[pack[0]].Act);
            Wall(175);
            Play(0.5);
            host.StepTracks(players, turns);
            Assert.AreEqual(MobAct.Rests, Mobs[pack[0]].Act);
            Assert.Greater(Mobs[pack[0]].X, 176);
            Assert.IsFalse(turns.Has(pack[0]));
            // It has met the wall high up. It falls, and finishes its rest on the ground.
            float high = Mobs[pack[0]].Y, across = Mobs[pack[0]].X;
            Assert.Greater(high, Ground + 1.5f);
            PlayATick();
            host.StepTracks(players, turns);
            Assert.AreEqual(high - 0.4f, Mobs[pack[0]].Y, 0.01);
            Play(0.3);
            host.StepTracks(players, turns);
            Assert.AreEqual((MobAct.Rests, across, Ground + 0.5f), (Mobs[pack[0]].Act, Mobs[pack[0]].X, Mobs[pack[0]].Y));
        }

        [Test]
        public void TracksFallWhenTheirGroundIsDugAwayDuringTheWarning()
        {
            Dunes();
            var pack = Tracks(Joined(1));
            int first = pack[0];
            var turns = new AttackTurns();
            var players = new[] { TrackPlayer(1, 174) };
            host.StepTracks(players, turns);
            Assert.AreEqual(MobAct.Warns, Mobs[first].Act);
            for (int column = 177; column <= 178; column++)
                truth[new Spot(column, Ground - 1)] = default;
            Play(0.2);
            host.StepTracks(players, turns);
            Assert.AreEqual((MobAct.Warns, 178f, Ground - 0.5f), (Mobs[first].Act, Mobs[first].X, Mobs[first].Y));
            Play(0.5);
            host.StepTracks(players, turns);
            Assert.AreEqual((MobAct.Rests, false), (Mobs[first].Act, turns.Has(first)), "It stands on firm ground now.");
        }

        [Test]
        public void TracksThatLandBetweenTwoColumnsAreHeldByAnyBlockUnderThem([Values(173, 175)] int left)
        {
            Dunes();
            int first = Tracks(Joined(1))[0];
            var turns = new AttackTurns();
            void Step(params SeenPlayer[] players)
            {
                PlayATick();
                host.StepTracks(players, turns);
            }
            for (int i = 0; i < 60 && Mobs[first].Act != MobAct.Rests; i++)
                Step(TrackPlayer(1, 174.5f));
            Assert.AreEqual((MobAct.Rests, 174.5f, Ground + 0.5f), (Mobs[first].Act, Mobs[first].X, Mobs[first].Y));

            // It is 1.2 wide, so it reaches over 173, 174 and 175.
            for (int column = 173; column <= 175; column++)
                if (column != left)
                    truth[new Spot(column, Ground - 1)] = default;
            for (int i = 0; i < 60; i++)
            {
                Step();
                Assert.AreEqual((174.5f, Ground + 0.5f), (Mobs[first].X, Mobs[first].Y), $"step {i}, {Mobs[first].Act}");
            }
            Assert.AreEqual(MobAct.Hidden, Mobs[first].Act, "The prints are held in the same way.");

            truth[new Spot(left, Ground - 1)] = default;
            Step();
            Assert.AreEqual((174.5f, Ground - 0.5f), (Mobs[first].X, Mobs[first].Y));
        }

        [Test]
        public void TracksTakeTurnsAlsoWhenTheFirstCouldLeapAgain()
        {
            Dunes();
            var pack = Tracks(Joined(1));
            var turns = new AttackTurns();
            void Steps(int count, params SeenPlayer[] players)
            {
                for (int i = 0; i < count; i++)
                {
                    PlayATick();
                    host.StepTracks(players, turns);
                }
            }
            Steps(34, TrackPlayer(1, 174));
            Assert.AreEqual(MobAct.Strikes, Mobs[pack[0]].Act);
            // Nobody is to be seen until all three are prints again.
            Steps(80);
            Assert.IsTrue(pack.All(id => Mobs[id].Act == MobAct.Hidden));
            Steps(1, TrackPlayer(1, 174));
            Assert.AreEqual(pack[1], pack.Single(turns.Has));
        }

        [Test]
        public void TracksCannotCrossThreePlanksEvenWhenBothEndsAreLoose()
        {
            Dunes();
            var pack = Tracks(Joined(1));
            var turns = new AttackTurns();
            var players = new[] { TrackPlayer(1, 173) };
            for (int x = 174; x <= 176; x++)
                truth[new Spot(x, Ground - 1)] = new Block(BlockKind.Timber);
            host.StepTracks(players, turns);
            Assert.IsTrue(pack.All(id => Mobs[id].Act == MobAct.Hidden));
            truth[new Spot(176, Ground - 1)] = new Block(BlockKind.Snow);
            host.StepTracks(players, turns);
            Assert.AreEqual(MobAct.Warns, Mobs[pack[0]].Act);
        }

        [Test]
        public void TracksFallWhenUndercutAndWaitOnFirmGround()
        {
            Dunes();
            var pack = Tracks(Joined(1));
            int first = pack[0];
            for (int x = 177; x <= 178; x++)
                truth[new Spot(x, Ground - 1)] = default;
            var turns = new AttackTurns();
            var players = new[] { TrackPlayer(1, 175) };
            Play(0.5);
            host.StepTracks(players, turns);
            Assert.AreEqual((178f, Ground - 0.5f, MobAct.Hidden), (Mobs[first].X, Mobs[first].Y, Mobs[first].Act));
            Assert.AreEqual(pack[1], pack.Single(turns.Has));
        }

        [Test]
        public void TracksLeaveAfterEightSecondsWithNoLooseApproach()
        {
            Dunes();
            var pack = Tracks(Joined(1));
            var turns = new AttackTurns();
            var players = new[] { TrackPlayer(1, 173) };
            for (int x = 172; x <= 174; x++)
                truth[new Spot(x, Ground - 1)] = new Block(BlockKind.Timber);
            host.StepTracks(players, turns);
            Play(7.96);
            host.StepTracks(players, turns);
            Assert.IsTrue(pack.All(id => Mobs[id].Act == MobAct.Hidden));
            Play(0.08);
            host.StepTracks(players, turns);
            Assert.IsEmpty(Mobs.Ids);
        }

        [TestCase(MobAct.InJar)]
        [TestCase(MobAct.Along)]
        public void TracksDoNotLeaveWhileOneOfThemIsHeld(MobAct held)
        {
            Dunes();
            var pack = Tracks(Joined(1));
            var turns = new AttackTurns();
            var players = new[] { TrackPlayer(1, 173) };
            for (int x = 172; x <= 174; x++)
                truth[new Spot(x, Ground - 1)] = new Block(BlockKind.Timber);
            host.StepTracks(players, turns);
            Play(7.96);
            Mobs.Set(pack[0], Mobs[pack[0]].Doing(held, now));
            Play(0.08);
            host.StepTracks(players, turns);
            CollectionAssert.IsSubsetOf(pack, Mobs.Ids.ToArray());
        }

        [Test]
        public void TheLastOfTheTracksWaitsAtTenForSixSecondsBeforeClosing()
        {
            Dunes();
            var pack = Tracks(Joined(1));
            host.MobTakenAway(pack[1]);
            host.MobTakenAway(pack[2]);
            int last = pack[0];
            var turns = new AttackTurns();
            void Step()
            {
                PlayATick();
                host.StepTracks(new[] { TrackPlayer(1, 174) }, turns);
            }
            for (int i = 0; i < 299; i++)
                Step();
            Assert.AreEqual((MobAct.Hidden, 184f), (Mobs[last].Act, Mobs[last].X));
            for (int i = 0; i < 43; i++)
                Step();
            Assert.AreEqual(MobAct.Warns, Mobs[last].Act);
            host.MobTakenAway(last);
            Assert.IsFalse(turns.Has(last));
        }

        [Test]
        public void TheLastTwoTracksBeatenTogetherPayEveryoneWhoHelpedOnlyOnce()
        {
            Dunes();
            Pc reed = Joined(1);
            var pack = Tracks(reed);
            Pc wick = Joined(2);
            int specials = 0;
            var lucky = new Rolls(n =>
            {
                if (n == 2500)
                    specials++;
                return 0;
            });
            host.MobBeaten(pack[0], new[] { 1, 2 }, lucky, player => 0);
            Play(0.5);
            Assert.AreEqual(1, wick.Character.Bag.CountOf(ItemKind.Bone));
            Assert.AreEqual(0, wick.Character.Bag.CountOf(ItemKind.ThighBone));
            host.MobBeaten(pack[1], new[] { 1 }, lucky, player => 0);
            host.MobBeaten(pack[2], new[] { 1 }, lucky, player => 0);
            Play(0.5);
            Assert.AreEqual(2, specials);
            foreach (Pc pc in new[] { reed, wick })
            {
                Assert.AreEqual(pc == reed ? 5 : 3, pc.Character.Bag.CountOf(ItemKind.Bone));
                Assert.AreEqual(1, pc.Character.Bag.CountOf(ItemKind.ThighBone));
            }
        }

        [Test]
        public void ATrackLeavingAliveIsNotAThirdDefeat()
        {
            Dunes();
            Pc reed = Joined(1);
            var pack = Tracks(reed);
            host.MobTakenAway(pack[0]);
            foreach (int id in pack.Skip(1))
                host.MobBeaten(id, new[] { 1 }, new Rolls(n => 0), player => 0);
            Play(0.5);
            Assert.AreEqual(2, reed.Character.Bag.CountOf(ItemKind.Bone));
            Assert.AreEqual(0, reed.Character.Bag.CountOf(ItemKind.ThighBone));
        }

        [Test]
        public void EvenWhenThereAreTwoPlacesLeftUnderTheCapNoTracksCome()
        {
            Dunes();
            Pc reed = Joined(1);
            for (int i = 0; i < 3; i++)
                Trundler(150 + 2 * i);
            Assert.IsEmpty(Tracks(reed));
            Assert.AreEqual(3, Mobs.Ids.Count());
        }

        [Test]
        public void TheTracksRewardFollowsTheCharacterAndNotTheirOldNumber()
        {
            Dunes();
            var pack = Tracks(Joined(1));
            Pc helper = Joined(2);
            var lucky = new Rolls(n => 0);
            host.MobBeaten(pack[0], new[] { 1, 2 }, lucky, player => 0);
            Play(0.5);
            Assert.AreEqual(1, helper.Character.Bag.CountOf(ItemKind.Bone));
            Leave(helper);
            Pc stranger = Joined(2);
            Pc back = Joined(3, character: new SavedCharacter(helper.Character.Id, "Reed", Bag.ToStartWith()));
            int before = back.Character.Bag.CountOf(ItemKind.Bone);
            host.MobBeaten(pack[1], new[] { 1 }, lucky, player => 0);
            host.MobBeaten(pack[2], new[] { 1 }, lucky, player => 0);
            Play(0.5);
            Assert.AreEqual((0, 0), (stranger.Character.Bag.CountOf(ItemKind.Bone), stranger.Character.Bag.CountOf(ItemKind.ThighBone)));
            Assert.AreEqual((before + 2, 1), (back.Character.Bag.CountOf(ItemKind.Bone), back.Character.Bag.CountOf(ItemKind.ThighBone)));
        }

        [Test]
        public void TracksThatASpringThrewUpAreLeftAlone()
        {
            Dunes();
            Pc reed = WithHead(PondHead.Springy);
            int first = Tracks(reed)[0];
            Mobs.Set(first, Mobs[first].With(60000).Doing(MobAct.Rests, now));
            StandsAt(reed, 175.5f, Ground + 0.4f);
            var turns = new AttackTurns();
            void Step()
            {
                PlayATick();
                host.StepTracks(Array.Empty<SeenPlayer>(), turns);
            }
            Step();
            float from = Mobs[first].Y;
            Hit(reed, SwingPond(reed, Springy), HitTarget.Mob(first));
            for (int i = 0; i < 18; i++)
                Step();
            Assert.AreEqual(from + 5, Mobs[first].Y, 0.03f);
            for (int i = 0; i < 20; i++)
                Step();
            Assert.AreEqual((false, from), (host.IsSprung(first), Mobs[first].Y));
        }
    }
}
