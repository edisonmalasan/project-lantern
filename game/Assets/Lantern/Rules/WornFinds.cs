using System;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    // Only what another player needs to hear and see. The finds themselves may be hidden.
    public sealed partial class WorldHost
    {
        private (bool Silent, double Until) FeetAndLightOf(Guest guest)
        {
            if (!guest.Stands || guest.FuseUntil <= clock || !guest.Who.Bag.IsWearing(ItemKind.SpareFuse))
                guest.FuseUntil = 0;
            return (guest.Stands && guest.Who.Bag.IsWearing(ItemKind.FeltSoles), guest.FuseUntil);
        }

        /// <summary>Light from standing players in front of them, ignoring lamps.</summary>
        public bool ThiefIsLit(Body thief) => ButtonThief.IsLit(world, thief, ShiningHere());

        private IEnumerable<SeenPlayer> ShiningHere()
        {
            foreach (var pair in guests)
            {
                Guest guest = pair.Value;
                if (guest.Stands && guest.Seen is Body body)
                    yield return new SeenPlayer(pair.Key, body, guest.Life.Light, Vitals.MostLight,
                        guest.Life.IsHealing, !guest.FacesLeft, false, guest.FuseUntil > clock);
            }
        }

        private void TellFeet(int player, Guest guest)
        {
            var state = FeetAndLightOf(guest);
            if (guest.FeetTold == state)
                return;
            guest.FeetTold = state;
            TellEverybody(AboutFeet(player, state));
        }

        private static byte[] AboutFeet(int player, (bool Silent, double Until) state) =>
            Messages.Write(MessageKind.FeetAndLight, writer =>
            {
                writer.Write(player);
                writer.Write(state.Silent);
                writer.Write(state.Until);
            });

        /// <summary>Use as the sight input to OwletMind.Passes. A hit still wakes it directly.</summary>
        public bool OwletSees(OwletMind mind, Body owlet)
        {
            foreach (Guest guest in guests.Values)
                if (guest.Stands && guest.Seen is Body body && !(mind.IsAsleep && FeetAndLightOf(guest).Silent)
                    && MobSight.Sees(world, owlet.X, owlet.Y, body, Mob.Of(MobKind.DandelionOwlet).Sight))
                    return true;
            return false;
        }
    }

    public sealed partial class WorldGuest
    {
        private readonly Dictionary<int, (bool Silent, double Until)> feet = new Dictionary<int, (bool, double)>();

        /// <summary>Suppress this player's steps and landings only. Home, tools, dash and falling ground keep their sounds.</summary>
        public bool SilentFeet(int player) => feet.TryGetValue(player, out var state) && state.Silent;

        /// <summary>The confirmed Spirit for LightPicture.Update, at the current Host time.</summary>
        public ShiningPlayer? Shining(int player, Body body, double now)
        {
            if (!lives.TryGetValue(player, out LifeNow life) || life.State != LifeState.Stands)
                return null;
            bool fused = feet.TryGetValue(player, out var state) && now < state.Until;
            return new ShiningPlayer(player, body, life.Light, Vitals.MostLight, fused);
        }

        /// <summary>Only this player's picture. Call after LightPicture.Update, with the same view.</summary>
        public bool Outlines(int mob, Body owner, Picture view, LightPicture light, double now)
        {
            if (!character.Bag.IsWearing(ItemKind.RoundEyes) || !(Shining(Player, owner, now) is ShiningPlayer spirit)
                || !mobs.TryGetValue(mob, out MobState it) || it.Act is MobAct.Hidden or MobAct.Flag or MobAct.Thing
                || SiltDiver.IsBuried(World, it) || !view.Shows(it.X, it.Y) || !spirit.InOutlineRange(it.Room))
                return false;
            int x = (int)Math.Floor(it.X) - light.Corner.X, y = (int)Math.Floor(it.Y) - light.Corner.Y;
            return x >= 0 && y >= 0 && x < light.Width && y < light.Height
                && light.Darkness[y * light.Width + x] >= 128
                && CellCast.First(World, owner.X, owner.Y, it.X, it.Y, 0, false, Ground, Objects) == null;
        }

        private void HearFeet(BinaryReader reader)
        {
            var state = Messages.ReadAll(reader, r =>
                (Player: r.ReadInt32(), Silent: Messages.ReadUpTo(r, 1) == 1, Until: r.ReadDouble()));
            if (lives.ContainsKey(state.Player) && double.IsFinite(state.Until) && state.Until >= 0)
                feet[state.Player] = (state.Silent, state.Until);
        }
    }
}
