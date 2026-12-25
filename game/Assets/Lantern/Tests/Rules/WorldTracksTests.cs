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
        public void TheLastTwoTracksBeatenTogetherPayEveryoneWhoHelpedOnlyOnce()
        {
            Dunes();
            Pc reed = Joined(1);
            var pack = Tracks(reed);
            Pc wick = Joined(2);
            var lucky = new Rolls(n => 0);
            host.MobBeaten(pack[0], new[] { 1, 2 }, lucky, player => 0);
            Play(0.5);
            Assert.AreEqual(1, wick.Character.Bag.CountOf(ItemKind.Bone));
            Assert.AreEqual(0, wick.Character.Bag.CountOf(ItemKind.ThighBone));
            host.MobBeaten(pack[1], new[] { 1 }, lucky, player => 0);
            host.MobBeaten(pack[2], new[] { 1 }, lucky, player => 0);
            Play(0.5);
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
    }
}
