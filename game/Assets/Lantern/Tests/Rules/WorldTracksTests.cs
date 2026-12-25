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
