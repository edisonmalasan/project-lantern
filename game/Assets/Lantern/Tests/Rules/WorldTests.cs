using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class WorldTests
    {
        [Test]
        public void ANewWorldIsAllAir()
        {
            var world = new World(400, 120);

            foreach (Spot spot in new[] { new Spot(0, 0), new Spot(399, 119), new Spot(200, 60) })
                Assert.AreEqual(BlockKind.None, world[spot].Kind);
        }
    }
}
