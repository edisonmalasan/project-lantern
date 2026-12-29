using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // Little Uncle (#74): the Host steps him and tells everybody.
    public sealed partial class WorldHost
    {
        private LittleState[] unclesTold = Array.Empty<LittleState>();

        // When a player last hit a Mob with a blow of their own: such a Mob does not turn to a guard.
        private readonly Dictionary<(int Mob, int Player), double> ownHits = new Dictionary<(int, int), double>();

        private void StepUncles()
        {
            if (Weapons.Uncles.All.Count == 0)
                return;
            foreach (LittleUncle uncle in Weapons.Uncles.All.ToArray())
            {
                if (!guests.TryGetValue(uncle.Owner, out Guest guest) || !(guest.Seen is Body seen))
                    continue;
                List<(HitTarget Target, int Enemy, Body Body)> near = WhatHelpersSee(uncle.Body);
                int? struck = Weapons.Uncles.Step(uncle, world, seen, !guest.Stands,
                    near.Select(one => (one.Enemy, one.Body)).ToList(), clock);
                if (!(struck is int enemy))
                    continue;
                HitTarget target = near.Find(one => one.Enemy == enemy).Target;
                if (!Stopped(target, uncle.Body))
                    Hurt(target, uncle.Owner, Weapons.HelperHit(uncle.Owner, enemy, LittleUncle.Damage, clock).Damage, uncle.Body.X, byHelper: true,
                        origin: uncle.Body);
            }
        }

        /// <summary>
        /// The guards that this Mob goes for, each by its player, as if they were one more player whom it sees. A Button
        /// Thief goes for none, and a boss never asks.
        /// </summary>
        public IReadOnlyList<LittleUncle> GuardsFor(int mob)
        {
            MobState it = MobsThere[mob];
            if (it.Kind == MobKind.ButtonThief)
                return Array.Empty<LittleUncle>();
            var players = guests.Where(one => one.Value.Stands && one.Value.Seen.HasValue).Select(one => (one.Value.Seen.Value,
                ownHits.TryGetValue((mob, one.Key), out double at) ? at : double.NegativeInfinity)).ToList();
            return Weapons.Uncles.All.Where(uncle => uncle.Draws(world, it.Room, players, clock)).ToList();
        }

        /// <summary>
        /// A Mob's attack hits the guard of this player, with what it takes from a player without Armour. False if there is
        /// none. A boss's attack does nothing to him.
        /// </summary>
        public bool HurtGuard(int owner, int damage) => Weapons.Uncles.Hurt(owner, damage, clock);

        // Nobody builds in a bridge. except: a player whose own does not count.
        private bool IsBridged(Spot spot, int? except = null) => Weapons.Uncles.All.Any(uncle => uncle.Owner != except && uncle.Bridges(spot));

        // Another's uncle, who would lie across the same hole, meets it too. Who calls his own back puts nothing there.
        private bool MeetsABridge(int player, LeftThing what, Spot spot)
        {
            if (what != LeftThing.Uncle)
                return RoomFor(what, spot).Any(one => IsBridged(one));
            // Two mouths are the same or have no Spot in common, so one Spot says it.
            return !Weapons.Uncles.IsAt(player, spot) && world.Contains(spot)
                && IsBridged(LittleHole.Measure(world, spot).Mouth, player);
        }

        private void TellUncles()
        {
            LittleState[] there = Weapons.Uncles.All.Select(LittleState.Of).ToArray();
            if (there.SequenceEqual(unclesTold))
                return;
            unclesTold = there;
            TellEverybody(AboutUncles());
        }

        private byte[] AboutUncles() => Messages.Write(MessageKind.Uncles, writer =>
        {
            writer.Write((byte)Weapons.Uncles.All.Count);
            foreach (LittleUncle uncle in Weapons.Uncles.All)
                Messages.Write(writer, LittleState.Of(uncle));
        });
    }
}
