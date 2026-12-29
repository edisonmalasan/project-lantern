using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // Schedule, plot checks, StallProtected, dawn and twin spawning/wandering of the Night of Lost Things (#98, slices 2R-1 & 2R-2).
    public sealed partial class WorldHost
    {
        private readonly WorldNight night;
        private readonly Area? stallPlot;
        // Somebody has touched a lost thing since everybody last heard of them.
        private bool isNightTouched;

        public WorldNight Night => night;
        public Area? StallPlot => stallPlot;
        public bool IsNightRunning => night.Phase == NightPhase.Open;
        public bool IsEventOrBoss => IsAnyFight || night.HoldsClock(lasting.Clock, stallPlot != null);

        /// <summary>
        /// Two mates have found each other: so many pairs by now, this Night's goal, and which players brought them, one or
        /// two. Everybody has their Claim tickets already.
        /// </summary>
        public event Action<int, int, IReadOnlyList<int>> PairScored;

        public bool ClearNightPair(int pairId)
        {
            if (!night.ClearPair(pairId))
                return false;
            TendCross();
            BroadcastNightState();
            return true;
        }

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

        private void StepNight(double passed)
        {
            EndLostThreads();
            FollowCross();
            var standing = new List<(int Player, Body Body)>();
            foreach ((int player, Guest guest) in Players())
                if (guest.Stands && guest.Seen is Body seen)
                    standing.Add((player, seen));

            (bool stateChanged, bool movedTwins, NightNotice? notice) = night.Step(
                world, objects, lasting.Clock, lasting, stallPlot, NightSeed, IsAnyFight,
                StandingPlayersCount(), standing, clock, passed);
            TendCross();
            // Also those on what the morning or its mate took away.
            EndLostThreads();
            var found = night.TakeFound().ToList();
            foreach ((ushort _, IReadOnlyList<int> movers) in found)
                GiveTickets(movers.Count > 1 ? 2 : 1);
            if (stateChanged || isNightTouched)
                BroadcastNightState();
            else if (movedTwins)
                BroadcastMovedTwins();
            if (notice is NightNotice told)
                TellEverybody(Messages.Write(MessageKind.NightNotice, told.Write));
            foreach ((ushort pairs, IReadOnlyList<int> movers) in found)
                PairScored?.Invoke(pairs, night.Goal, movers);
        }

        // Everybody who is in the World, wherever they are.
        private void GiveTickets(int count)
        {
            foreach (Guest guest in Everybody())
            {
                var loot = new Loot();
                loot.Things.Add(new Stack(ItemKind.ClaimTicket, count));
                Takes(guest, loot);
                guest.Send(Messages.Write(MessageKind.Got, writer =>
                {
                    writer.Write(0);
                    Messages.Write(writer, loot);
                }));
            }
        }

        // A lost thing is held only while it is there and its holder near the plot.
        private void EndLostThreads()
        {
            foreach ((int player, Guest guest) in Players())
                if (guest.Thread.To == ThreadTo.LostThing && (night.BodyOf(guest.Thread.Id) == null || !(guest.Seen is Body seen)
                    || !WorldNight.IsWithinThread(stallPlot.Value, seen, threadTuning.Reach * threadTuning.BreakStretch)))
                    EndThread(player, guest);
        }

        private Refusal MayReachLost(Asked asked, int twin)
        {
            if (!(night.BodyOf(twin) is Body it))
                return Refusal.NothingThere;
            if (night.HolderOf(twin) is int holder && holder != asked.Player)
                return Refusal.NotYet;
            return asked.There.IsWithin(threadTuning.Reach + MobBehind, it.X, it.Y) ? Refusal.None : Refusal.TooFar;
        }

        // It is no enemy: no damage, no Light, no part in any drops, and no splinter is spent or counted.
        private HitAnswer Shoves(Asked asked, WeaponHit hit, Body room, Trail trail)
        {
            Blow? own = hit.Player == asked.Player ? Weapons.BlowOf(asked.Player, hit.Use) : null;
            if (own is Blow stab && stab.Weapon == ItemKind.Icicle && !Icicle.IsInView(world, stab, room, trail?.Bodies))
                return new HitAnswer(HitRefusal.NothingThere);
            if (own is Blow kick && kick.Weapon == ItemKind.OtherBoot && !OtherBoot.IsInView(world, objects, kick, room, trail?.Bodies))
                return new HitAnswer(HitRefusal.NothingThere);
            Body? end = own == null ? null : Weapons.EndOf(asked.Player, hit.Use, WhereIs);
            HitAnswer answer = own?.Weapon == ItemKind.Conker ? ConkerHit(asked, hit, room, hit.Target.Enemy)
                : Weapons.Hit(asked.Player, hit, room, world, clock, hit.Target.Enemy, objects, end);
            if (answer.Refusal != HitRefusal.None)
                return answer;
            Shoves(hit.Target.Number, asked.Player, asked.Seen.X, own?.FacesLeft == true);
            return new HitAnswer(HitRefusal.None);
        }

        // facesLeft: how whoever strikes it looks, for one that is right where the blow comes from.
        private void Shoves(int twin, int player, float fromX, bool facesLeft)
        {
            night.Shove(twin, player, fromX, !facesLeft, stallPlot.Value, clock);
            isNightTouched = true;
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
            {
                StallBuyerChanged(joining.Who);
                joining.NightTwinsNext = clock + MobsEvery;
                joining.Send(NightStateMessage());
            }
        }

        private void BroadcastNightState()
        {
            isNightTouched = false;
            byte[] message = NightStateMessage();
            foreach (Guest guest in Everybody())
            {
                guest.NightTwinsNext = clock + MobsEvery;
                guest.Send(message);
            }
        }

        private void BroadcastMovedTwins()
        {
            byte[] message = null;
            foreach (Guest guest in Everybody())
            {
                if (!guest.IsOfTheHost && (clock < guest.NightTwinsNext || !WorldNight.IsWithinSyncRange(stallPlot, guest.Seen)))
                    continue;
                guest.NightTwinsNext = clock + MobsEvery;
                message ??= NightStateMessage();
                guest.Send(message);
            }
        }

        private byte[] NightStateMessage() =>
            Messages.Write(MessageKind.NightState, night.Snapshot(stallPlot, SoldTonight()).Write);
    }
}
