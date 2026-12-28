using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WeaponHost
    {
        // No stone is in the air this long after it last left: nine skips with three seconds each.
        private const double LongestFlight = 30;
        // A stone's hit is looked for this long before the time it is told: the Host sees a Mob where it is now.
        private const double Look = 0.3;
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

        /// <summary>
        /// A player's PC says that the blow of a pull-out has happened: the lamp leaves the ground now, and not when the
        /// use began, so that a start that is broken off leaves it standing.
        /// </summary>
        public HitRefusal Pull(int player, int use, double now)
        {
            Made made = Find(player, use);
            if (made == null || made.Stopped || made.Arrived <= now - Keep)
                return HitRefusal.UnknownUse;
            if (made.Refusal != HitRefusal.None)
                return made.Refusal;
            if (made.Blow.Weapon != ItemKind.StreetLamp || made.Blow.Strength < 2)
                return HitRefusal.UnknownUse;
            return TakeUp(made) ? HitRefusal.None : HitRefusal.NothingThere;
        }

        // Once for a use: false if the lamp is no longer there to be taken up.
        private bool TakeUp(Made made) => made.Pulled || (made.Pulled = Lamps.Remove(made.Blow.Player));

        /// <summary>
        /// A player's PC says that the use `use` of theirs batted a stone. x, y: where it was held; leaves: when it flew
        /// on; skips: how many their PC counted.
        /// </summary>
        public HitRefusal Bat(int player, int use, int thrower, int throwUse, int flight, float x, float y, float dirX,
            float dirY, bool facesLeft, double leaves, int skips, World world, double now, out StoneBat accepted, WorldObjects objects = null)
        {
            accepted = default;
            if (!stones.TryGetValue((thrower, throwUse), out InAir one))
                return HitRefusal.NothingThere;
            Made made = Find(player, use);
            if (made == null || made.Stopped || made.Arrived <= now - Keep)
                return HitRefusal.UnknownUse;
            if (made.Refusal != HitRefusal.None)
                return made.Refusal;
            Weapon weapon = find(made.Blow.Weapon);
            // A stone bats no stone, nor does a ball, and moths that seek a target bat none, nor does what runs along a thread.
            if (weapon.Style is HandStyle.Throw or HandStyle.Roll || ThreadSpark.Runs(made.Blow) || made.Blow.IsBig && weapon.Style == HandStyle.Hang)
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
            Power power = weapon.Of(made.Blow);
            bool shot = weapon.Shoots;
            bool pull = weapon.Style == HandStyle.Pull;
            float distance = shot ? FromFlight(made.Blow, power, there, now)
                : pull ? FromCord(made.Blow, there)
                : Gap(there, made.Blow.X, made.Blow.Y);
            // A note reaches as far as its line, a cord all round it, a swing as far as its arm.
            float reach = weapon.Style == HandStyle.Once ? NoteReach + LowNote.HalfBody
                : pull ? BellPull.RoundOf(made.Blow)
                : power.Reach * made.Blow.Size;
            float most = (shot ? power.Round : reach) + Beyond;
            float across = x - state.X, upwards = y - state.Y;
            if (!(distance <= most && across * across + upwards * upwards <= BatSlack * BatSlack))
                return HitRefusal.TooFar;

            if (made.Blow.Weapon == ItemKind.OtherBoot && !OtherBoot.IsInView(world, objects, made.Blow, there))
                return HitRefusal.TooFar;

            // Allow for lag along a clear path. A bat cannot move the hold across cover.
            if (CellCast.First(world, state.X, state.Y, x, y, 0f, platformsStop: false, objects: objects) != null)
                (x, y) = (state.X, state.Y);

            // A count of skips that is nearly the Host's own stands.
            int counted = skips >= 0 && Math.Abs((long)skips - state.Skips) <= 1 ? skips : state.Skips;
            stone.Bat(world, player, x, y, dirX, dirY, facesLeft, touched + SkipStone.Held, counted);
            (float wayX, float wayY) = ShotPath.Way(dirX, dirY);
            accepted = new StoneBat(player, x, y, wayX, wayY, facesLeft, touched + SkipStone.Held, counted);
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
            stone.FlyTo(world, time);
            // Nor does a stone that has ended.
            if (time > over || time > stone.EndsAt + Ahead)
                return new HitAnswer(HitRefusal.TooLate);
            if (one.Struck[flight].Contains(enemy))
                return new HitAnswer(HitRefusal.AlreadyHit);

            // Only near the time told, so that the work is small and the hit is where the stone passed then.
            float nearest = float.PositiveInfinity;
            double last = Math.Min(Math.Min(over, stone.EndsAt), time + Ahead);
            double from = Math.Max(stone.LeftAt(flight), Math.Min(time, last) - Look), passed = from;
            for (double at = from; ; at = Math.Min(last, at + FlightStep))
            {
                StoneState state = stone.At(world, at);
                float gap = Gap(target, state.X, state.Y);
                // A stone is often over its target for a moment, with a hop under it: then the time told counts.
                if (gap < nearest || gap == nearest && Math.Abs(at - time) < Math.Abs(passed - time))
                {
                    nearest = gap;
                    passed = at;
                }
                if (at >= last)
                    break;
            }
            if (!(nearest <= TargetRadius + Beyond))
                return new HitAnswer(HitRefusal.TooFar);

            int light = one.Struck[flight].All(HitTarget.IsNoEnemy) ? 1 : 0;
            one.Struck[flight].Add(enemy);
            int damage = SkipStone.Damage(Math.Min(stone.At(world, passed).Skips, stone.At(world, time).Skips));
            return new HitAnswer(HitRefusal.None, Doors.Raised(enemy, damage, now), light);
        }

        /// <summary>
        /// A player's PC says that a note of theirs struck. The strength is the Host's own, from its Blocks. way: by which of
        /// the four lines of a Big Spark, LowNote.Ways.
        /// </summary>
        public HitAnswer HitNote(int player, int use, int enemy, Body target, bool boss, World world, double now, int way = 0,
            IEnumerable<Body> places = null)
        {
            Made made = Find(player, use);
            if (made == null || made.Stopped || made.Arrived <= now - Keep)
                return new HitAnswer(HitRefusal.UnknownUse);
            if (made.Refusal != HitRefusal.None)
                return new HitAnswer(made.Refusal);
            Blow[] ways = made.Blow.IsBig ? LowNote.Ways(made.Blow) : new[] { made.Blow };
            if (find(made.Blow.Weapon).Style != HandStyle.Once || way < 0 || way >= ways.Length)
                return new HitAnswer(HitRefusal.UnknownUse);
            // On however many lines it is.
            if (made.Struck.Contains((0, enemy)))
                return new HitAnswer(HitRefusal.AlreadyHit);

            // Worked out once for a use, however many hits are told of it: it is a long look at the Blocks.
            made.Lines ??= new NoteLine[ways.Length];
            NoteLine line = made.Lines[way] ??= LowNote.Strike(world, ways[way]);
            if (!(FromLine(ways[way], line, target) <= Beyond))
                return new HitAnswer(HitRefusal.TooFar);

            int light = NoEnemyIn(made.Struck) && !made.Blow.IsBig ? 1 : 0;
            made.Struck.Add((0, enemy));
            int noteDamage = boss ? BodiesForCover(target, places).Max(body => line.DamageOn(world, body, boss)) : line.Damage;
            return new HitAnswer(HitRefusal.None, Doors.Raised(enemy, noteDamage, now), light);
        }

        // From the target to the line: where it runs in the Host's World, and straight on as far as a note ever gets,
        // for the striker may have heard it through a wall that has just been dug.
        private static float FromLine(Blow blow, NoteLine line, Body target)
        {
            (int wayX, int wayY) = LowNote.Way(blow);
            (float X, float Y) start = LowNote.Start(blow);
            float nearest = FromPiece(target, start, (start.X + wayX * NoteReach, start.Y + wayY * NoteReach));
            for (int i = 1; i < line.Path.Count; i++)
                nearest = Math.Min(nearest, FromPiece(target, line.Path[i - 1], line.Path[i]));
            return nearest;
        }

        // Looked at every quarter of a Block.
        private static float FromPiece(Body target, (float X, float Y) from, (float X, float Y) to)
        {
            int steps = Math.Max(1, (int)Math.Ceiling(4 * Math.Max(Math.Abs(to.X - from.X), Math.Abs(to.Y - from.Y))));
            float nearest = float.PositiveInfinity;
            for (int i = 0; i <= steps; i++)
                nearest = Math.Min(nearest,
                    Gap(target, from.X + (to.X - from.X) * i / steps, from.Y + (to.Y - from.Y) * i / steps));
            return nearest;
        }

        // How far a Guest's late picture may put them from their post.
        private const float PullSlack = 0.5f;

        /// <summary>
        /// The Street Lamps that stand, as the Host has them. It takes away: Remove for who has fallen, Clear at a
        /// restart and when the World closes, Unheld after digging.
        /// </summary>
        public PlantedLamps Lamps { get; }

        private readonly Func<ItemKind, Weapon> find;

        /// <summary>
        /// lamps and boxes: the World's (WorldObjects), or null where there is no World with objects. weapons: whose
        /// numbers count, or null for the game's own, Weapon.Find.
        /// </summary>
        public WeaponHost(PlantedLamps lamps = null, GrumpyBoxes boxes = null, Func<ItemKind, Weapon> weapons = null)
        {
            find = weapons ?? Weapon.Find;
            Stings.Aim += FollowLine;
            Lamps = lamps ?? new PlantedLamps();
            Boxes = boxes ?? new GrumpyBoxes();
        }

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
            // Where the Host sees the player now: they may have run or fallen far since the swing began.
            float feet = seen.Y - seen.Height / 2f;
            if (!(Math.Abs(foot.X + 0.5f - seen.X) <= StreetLamp.Ahead + 0.5f + PlaceSlack
                && Math.Abs(foot.Y - feet) <= 1f + PlaceSlack))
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

        // Those that are long gone.
        private void ClearStones(double now)
        {
            foreach ((int, int) gone in stones
                .Where(pair => now - pair.Value.Stone.LeftAt(pair.Value.Stone.Flight) > LongestFlight
                    || now - pair.Value.Stone.EndsAt > Keep)
                .Select(pair => pair.Key).ToArray())
                stones.Remove(gone);
        }

        private void Throw(Blow blow)
        {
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
