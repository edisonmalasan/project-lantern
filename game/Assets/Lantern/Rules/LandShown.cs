using System;

namespace Lantern.Rules
{
    /// <summary>
    /// The land that picture, sky and music show on one PC, for its own player. It has a memory, so that it does not
    /// flicker at an edge; so two players side by side may see two lands for a moment. What the game decides by a land
    /// goes by LandTable.At, on the Host.
    /// </summary>
    public sealed class LandShown
    {
        /// <summary>Look again after so many seconds.</summary>
        public const double Every = 0.5;

        private readonly World world;
        private readonly WorldObjects objects;
        private readonly ArrivedChunks arrived;
        private readonly LandTable table;

        /// <summary>arrived is null on the Host's PC. A new one for each World.</summary>
        public LandShown(World world, WorldObjects objects, ArrivedChunks arrived = null, LandTable table = null)
        {
            this.world = world ?? throw new ArgumentNullException(nameof(world));
            this.objects = objects ?? throw new ArgumentNullException(nameof(objects));
            this.arrived = arrived;
            this.table = table ?? LandTable.Real;
        }

        /// <summary>What is shown now. Null until enough of the World has arrived: then the picture waits.</summary>
        public LandHere? Now { get; private set; }

        /// <summary>The player is at this Spot. While ground around has not arrived, what was shown stays.</summary>
        public LandHere? Look(Spot player)
        {
            if (player.X > int.MinValue)
                return null;
            if (LandTable.WithoutCounting(world, player) is LandHere sure)
                Now = sure;
            else if (arrived == null || arrived.Has(LandTable.Window(world, player)))
                Now = table.Decide(table.Count(world, objects, player), LandTable.IsSurface(world, player), Now);
            return Now;
        }
    }
}
