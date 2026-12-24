using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WeaponHost
    {
        // No stone is in the air this long after it last left: nine skips with three seconds each.
        private const double LongestFlight = 30;
        // How far the batter may say the stone was from where the Host has it.
        private const float BatSlack = 2.5f;
        // The furthest a note gets from where it starts.
        private const float NoteReach = LowNote.Finds + LowNote.Through;

        private sealed class InAir
        {
            internal SkipStone Stone;
            // Whom each flight has hit, and which uses have batted it.
            internal readonly List<HashSet<int>> Struck = new List<HashSet<int>> { new HashSet<int>() };
            internal readonly HashSet<(int Player, int Use)> Batted = new HashSet<(int, int)>();
        }

        private readonly Dictionary<(int Thrower, int Use), InAir> stones = new Dictionary<(int, int), InAir>();

        /// <summary>The Host's copy of a stone that is, or was until a moment ago, in the air; null if it knows none.</summary>
        public SkipStone StoneOf(int thrower, int throwUse) =>
            stones.TryGetValue((thrower, throwUse), out InAir one) ? one.Stone : null;

        /// <summary>The blow of a pull-out has happened.</summary>
        public HitRefusal Pull(int player, int use, double now) => HitRefusal.UnknownUse;

        /// <summary>
        /// A player's PC says that the use `use` of theirs batted a stone. x, y: where it was held; leaves: when it flew
        /// on; skips: how many their PC counted.
        /// </summary>
        public HitRefusal Bat(int player, int use, int thrower, int throwUse, int flight, float x, float y, float dirX,
            float dirY, bool facesLeft, double leaves, int skips, World world, double now, out StoneBat accepted)
        {
            accepted = default;
            if (!stones.TryGetValue((thrower, throwUse), out InAir one))
                return HitRefusal.NothingThere;
            Made made = Find(player, use);
            if (made == null || made.Stopped || made.Arrived <= now - Keep)
                return HitRefusal.UnknownUse;
            if (made.Refusal != HitRefusal.None)
                return made.Refusal;
            Weapon weapon = Weapon.Find(made.Blow.Weapon);
            // A stone bats no stone.
            if (weapon.Style == HandStyle.Throw)
                return HitRefusal.UnknownUse;
            if (one.Batted.Contains((player, use)))
                return HitRefusal.AlreadyHit;

            SkipStone stone = one.Stone;
            if (flight != stone.Flight)
                return flight >= 0 && flight < stone.Flight ? HitRefusal.TooLate : HitRefusal.UnknownUse;
            if (double.IsNaN(leaves) || ShotPath.Way(dirX, dirY) == (0f, 0f))
                return HitRefusal.UnknownUse;
            if (!(now - leaves <= Late))
                return HitRefusal.TooLate;
            double touched = Math.Max(stone.LeftAt(flight), Math.Min(now + Ahead, leaves) - SkipStone.Held);
            StoneState state = stone.At(world, touched);
            if (touched > stone.EndsAt + Ahead)
                return HitRefusal.NothingThere;
            if (player == stone.Owner && !state.Turned)
                return HitRefusal.NotTurned;

            // The batter's weapon can get there, and the batter's PC means the same stone's place.
            var there = new Body(state.X, state.Y, 2 * Shot.Radius, 2 * Shot.Radius);
            Power power = weapon.Of(made.Blow.Strength);
            bool shot = weapon.Style == HandStyle.Wound || weapon.Style == HandStyle.Candle;
            float distance = shot ? FromFlight(made.Blow, power, there, now) : Gap(there, made.Blow.X, made.Blow.Y);
            // A note reaches as far as its line, a swing as far as its arm.
            float reach = weapon.Style == HandStyle.Once ? NoteReach + LowNote.HalfBody : power.Reach * made.Blow.Size;
            float most = (shot ? TargetRadius : reach) + Beyond;
            float across = x - state.X, upwards = y - state.Y;
            if (!(distance <= most && across * across + upwards * upwards <= BatSlack * BatSlack))
                return HitRefusal.TooFar;

            // A count of skips that is nearly the Host's own stands.
            int counted = skips >= 0 && Math.Abs((long)skips - state.Skips) <= 1 ? skips : state.Skips;
            stone.Bat(world, player, x, y, dirX, dirY, facesLeft, touched + SkipStone.Held, counted);
            one.Batted.Add((player, use));
            one.Struck.Add(new HashSet<int>());
            return HitRefusal.None;
        }

        /// <summary>A player's PC says that a stone of theirs hit, in this flight, at this time.</summary>
        public HitAnswer HitStone(int player, int thrower, int throwUse, int flight, int enemy, Body target, double time,
            World world, double now)
        {
            if (!stones.TryGetValue((thrower, throwUse), out InAir one) || flight < 0 || flight > one.Stone.Flight
                || one.Stone.OwnerOf(flight) != player || double.IsNaN(time))
                return new HitAnswer(HitRefusal.UnknownUse);
            SkipStone stone = one.Stone;
            if (!(now - time <= Late))
                return new HitAnswer(HitRefusal.TooLate);
            time = Math.Max(stone.LeftAt(flight), Math.Min(now + Ahead, time));
            // A flight that a bat ended hits nothing after it.
            double over = flight < stone.Flight ? stone.TouchedAt(flight + 1) : double.PositiveInfinity;
            if (time > over)
                return new HitAnswer(HitRefusal.TooLate);
            if (one.Struck[flight].Contains(enemy))
                return new HitAnswer(HitRefusal.AlreadyHit);

            float nearest = float.PositiveInfinity;
            double last = Math.Min(over, time + Ahead);
            for (double at = stone.LeftAt(flight); ; at = Math.Min(last, at + FlightStep))
            {
                StoneState state = stone.At(world, at);
                nearest = Math.Min(nearest, Gap(target, state.X, state.Y));
                if (at >= last)
                    break;
            }
            if (!(nearest <= TargetRadius + Beyond))
                return new HitAnswer(HitRefusal.TooFar);

            int light = one.Struck[flight].Count == 0 ? 1 : 0;
            one.Struck[flight].Add(enemy);
            return new HitAnswer(HitRefusal.None, SkipStone.Damage(stone.At(world, time).Skips), light);
        }

        /// <summary>A player's PC says that a note of theirs struck. The strength is the Host's own, from its Blocks.</summary>
        public HitAnswer HitNote(int player, int use, int enemy, Body target, bool boss, World world, double now)
        {
            Made made = Find(player, use);
            if (made == null || made.Stopped || made.Arrived <= now - Keep)
                return new HitAnswer(HitRefusal.UnknownUse);
            if (made.Refusal != HitRefusal.None)
                return new HitAnswer(made.Refusal);
            if (Weapon.Find(made.Blow.Weapon).Style != HandStyle.Once)
                return new HitAnswer(HitRefusal.UnknownUse);
            if (made.Struck.Contains(enemy))
                return new HitAnswer(HitRefusal.AlreadyHit);

            NoteLine line = LowNote.Strike(world, made.Blow);
            (float x, float y) = line.Path[0];
            if (!(Gap(target, x, y) <= NoteReach + Beyond))
                return new HitAnswer(HitRefusal.TooFar);

            int light = made.Struck.Count == 0 ? 1 : 0;
            made.Struck.Add(enemy);
            return new HitAnswer(HitRefusal.None, line.DamageOn(world, target, boss), light);
        }

        // How far a Guest's late picture may put them from their post, and their planting from where they swung.
        private const float PullSlack = 0.5f, PlantSlack = 1f;

        /// <summary>
        /// The Street Lamps that stand, as the Host has them. It takes away: Remove for who has fallen, Clear at a
        /// restart and when the World closes, Unheld after digging.
        /// </summary>
        public PlantedLamps Lamps { get; }

        /// <summary>lamps: the World's (WorldObjects.Lamps), or null where there is no World with objects.</summary>
        public WeaponHost(PlantedLamps lamps = null) => Lamps = lamps ?? new PlantedLamps();

        // A swing only with the lamp in the hand; a pull-out only beside your own.
        private HitRefusal JudgeLamp(Blow said)
        {
            PlantedLamp? lamp = Lamps.Of(said.Player);
            if (said.Strength < 2)
                return lamp == null ? HitRefusal.None : HitRefusal.NotCarried;
            if (lamp == null)
                return HitRefusal.NothingThere;
            return lamp.Value.Distance(said.X, said.Y) <= StreetLamp.Near + PullSlack ? HitRefusal.None : HitRefusal.TooFar;
        }

        /// <summary>A player's PC says that the swing of a use left the lamp standing there.</summary>
        public HitRefusal Plant(int player, int use, World world, Spot foot, ILampRoom room, Body seen, double now)
        {
            Made made = Find(player, use);
            if (made == null || made.Stopped || made.Arrived <= now - Keep)
                return HitRefusal.UnknownUse;
            if (made.Refusal != HitRefusal.None)
                return made.Refusal;
            // Only the swing plants, and only once.
            if (made.Blow.Weapon != ItemKind.StreetLamp || made.Blow.Strength != 1 || made.Planted)
                return HitRefusal.UnknownUse;
            float feet = made.Blow.Y - LowNote.HalfBody;
            if (!(Math.Abs(foot.X + 0.5f - made.Blow.X) <= StreetLamp.Ahead + 0.5f + PlantSlack
                && Math.Abs(foot.Y - feet) <= 1f + PlantSlack))
                return HitRefusal.TooFar;
            if (!Lamps.Stand(world, player, foot, room))
                return HitRefusal.NothingThere;
            made.Planted = true;
            return HitRefusal.None;
        }

        /// <summary>A player's PC says that it has called its lamp back.</summary>
        public HitRefusal Recall(int player, Bag bag)
        {
            if (bag == null)
                throw new ArgumentNullException(nameof(bag));
            if (!Carries(bag, ItemKind.StreetLamp, ItemKind.StreetLamp))
                return HitRefusal.NotCarried;
            return Lamps.Remove(player) ? HitRefusal.None : HitRefusal.NothingThere;
        }

        private void Throw(Blow blow, double now)
        {
            foreach ((int, int) gone in stones
                .Where(pair => now - pair.Value.Stone.LeftAt(pair.Value.Stone.Flight) > LongestFlight
                    || now - pair.Value.Stone.EndsAt > Keep)
                .Select(pair => pair.Key).ToArray())
                stones.Remove(gone);
            stones[(blow.Player, blow.Use)] = new InAir { Stone = new SkipStone(blow) };
        }

        private void ForgetStones(int player)
        {
            foreach ((int, int) gone in stones.Keys.Where(key => key.Thrower == player).ToArray())
                stones.Remove(gone);
            foreach (InAir one in stones.Values)
                one.Batted.RemoveWhere(bat => bat.Player == player);
        }
    }
}
