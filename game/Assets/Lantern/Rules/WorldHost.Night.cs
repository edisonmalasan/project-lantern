using System;
using System.Linq;

namespace Lantern.Rules
{
    // Schedule, plot checks, StallProtected and dawn of the Night of Lost Things (#98, slice 2R-1).
    public sealed partial class WorldHost
    {
        private readonly WorldNight night;
        private readonly Area? stallPlot;

        public WorldNight Night => night;
        public Area? StallPlot => stallPlot;
        public bool IsNightRunning => night.Phase == NightPhase.Open;
        public bool IsEventOrBoss => IsAnyFight || night.HoldsClock(lasting.Clock, stallPlot != null);

        private bool IsStallProtected(Spot spot) =>
            night.Phase == NightPhase.Open && stallPlot is Area plot && plot.Contains(spot);

        private int StandingPlayersCount() => Everybody().Count(guest => guest.Stands);

        private ulong NightSeed => plan != null ? plan.Seed : BitConverter.ToUInt64(id.ToByteArray(), 0);

        private static Area? ValidatePlot(World world, Area? plot)
        {
            if (plot == null)
                return null;
            Area it = plot.Value;
            if (it.Width != WorldNight.PlotWidth || it.Height != WorldNight.PlotHeight
                || !world.Contains(new Spot(it.X, it.Y)) || !world.Contains(new Spot(it.Right, it.Top)))
                throw new ArgumentException("The stall plot must fit the World and be 30 x 15.", nameof(plot));
            return it;
        }

        internal static Area? FindStallPlot(World world, WorldPlan plan)
        {
            if (plan == null || world.Width != WorldRecipe.Larger.Width)
                return null;
            MeadowLayout layout = MeadowLayout.Draw(plan.Seed, plan.Attempt);
            if (plan.Belfry.X < plan.Start.X)
                layout = layout.Mirrored();
            foreach (MeadowPart part in layout.Parts)
                if (part.Kind == MeadowKind.StallPlot)
                {
                    Area plot = WorldMaker.StallPlotIn(part, WorldRecipe.Larger.FlatRow);
                    return plan.Reserved.Any(one => one.X == plot.X && one.Y == plot.Y
                        && one.Width == plot.Width && one.Height == plot.Height) ? plot : (Area?)null;
                }
            return null;
        }

        private void StepNight()
        {
            (bool stateChanged, NightNotice? notice) = night.Step(
                world, objects, lasting.Clock, lasting, stallPlot, NightSeed, IsAnyFight, StandingPlayersCount());
            if (stateChanged)
                BroadcastNightState();
            if (notice is NightNotice told)
                TellEverybody(Messages.Write(MessageKind.NightNotice, told.Write));
        }

        private void TellAllNight(Guest joining)
        {
            bool grew = night.GrowPeakPlayers(StandingPlayersCount());
            if (grew)
            {
                BroadcastNightState();
                return;
            }
            if (night.Phase != NightPhase.None)
                joining.Send(NightStateMessage());
        }

        private void BroadcastNightState() => TellEverybody(NightStateMessage());

        private byte[] NightStateMessage() =>
            Messages.Write(MessageKind.NightState, night.Snapshot(stallPlot).Write);
    }
}
