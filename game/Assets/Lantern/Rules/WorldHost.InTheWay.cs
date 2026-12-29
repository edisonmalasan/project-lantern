using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // Who is in the way of loose ground that comes down: ticket-lands-maker.md, ticket 2d, "In the way".
    public sealed partial class WorldHost
    {
        /// <summary>So much health a piece takes from a player it comes down on, before Armour. Never their last.</summary>
        public const int LooseGroundHurts = 10;

        // So far off room is looked for, in Blocks: out of a shaft it is over all that fell into it.
        private const int RoomWithin = LooseGround.Largest + 4;

        // Whom each piece in the air has hit.
        private readonly Dictionary<int, HashSet<int>> struckBy = new Dictionary<int, HashSet<int>>();

        /// <summary>
        /// Loose ground landed where this Mob was, and it is on top of it or beside it at once. Go on from there: what it had
        /// begun is over, and it falls if nothing is under it (for a hopping one Hopping.Put).
        /// </summary>
        public event Action<int> MobLifted;

        // Its foot came through these rows.
        private void ComesDownOn(int number, LooseFall fall, Area rows)
        {
            // Out of all that it falls through and still is in.
            var column = new Area(rows.X, fall.Landing, 1, rows.Y + fall.Blocks.Count - fall.Landing);
            foreach ((int player, Guest guest) in Players())
            {
                if (!CanBeInTheWay(player, guest) || !IsIn(guest.Seen.Value, rows))
                    continue;
                if (!struckBy.TryGetValue(number, out HashSet<int> struck))
                    struckBy.Add(number, struck = new HashSet<int>());
                if (struck.Add(player))
                    HurtByGround(player, guest);
                if (RoomBeside(guest.Seen.Value, column) is Body place)
                    Put(player, guest, place, MovedWhy.Pushed);
            }
        }

        private void HurtByGround(int player, Guest guest)
        {
            int damage = Math.Min(AfterArmour(guest, LooseGroundHurts, HurtFrom.Mob), guest.Life.Health - 1);
            if (damage > 0)
                Hurt(player, damage, HurtFrom.NoArmourHelps);
        }

        // The Blocks land from this Spot upwards. Gives how many of them may: from the first on that a Mob cannot get out of,
        // they are things, for nothing would hold those above. A player is never wider than the way up.
        private int MakeRoom(Spot foot, IReadOnlyList<Block> blocks)
        {
            int many = blocks.Count;
            var column = new Area(foot.X, foot.Y, 1, many);
            foreach (int mob in MobsThere.Ids)
                if (CanBeInTheWay(MobsThere[mob]) && FirstIn(MobsThere[mob].Room) < many && RoomOver(MobsThere[mob], column) == null)
                    many = FirstIn(MobsThere[mob].Room);
            column = new Area(foot.X, foot.Y, 1, many);
            foreach ((int player, Guest guest) in Players())
                if (CanBeInTheWay(player, guest) && FirstIn(guest.Seen.Value) < many
                    && RoomBeside(guest.Seen.Value, column) is Body place)
                    Put(player, guest, place, MovedWhy.Pushed);
            foreach (int mob in MobsThere.Ids.ToList())
                // Whoever heard of another may have taken it away.
                if (MobsThere.Has(mob) && CanBeInTheWay(MobsThere[mob]) && FirstIn(MobsThere[mob].Room) < many)
                    Lift(mob, RoomOver(MobsThere[mob], column).Value);
            // Release before the ground lifts loose stacks. Even on a flat walk home, a disconnect
            // before the next step would put the stack back at the Nose's buried feet.
            foreach (Helper helper in Weapons.Helpers.All)
                if (helper.Nose != null
                    && (helper.Mood is HelperMood.Climbs or HelperMood.Hauls or HelperMood.Holds
                        || helper.Mood == HelperMood.Walks && loads.ContainsKey(helper))
                    && FirstIn(helper.Body) < many)
                    DropNose(helper);
            return many;

            // The lowest of them that would be in it.
            int FirstIn(Body body)
            {
                int first = 0;
                while (first < blocks.Count && !body.IsIn(new Spot(foot.X, foot.Y + first), blocks[first].Shape))
                    first++;
                return first;
            }
        }

        // A Ghost goes through all ground, and whoever is inside Great-Uncle Gulp is not there.
        private bool CanBeInTheWay(int player, Guest guest) => guest.Stands && guest.Seen != null && !IsInside(player, clock);

        // A thing of the landscape is no Mob, and one in its pipes is not in the open.
        private static bool CanBeInTheWay(MobState mob) =>
            mob.Act != MobAct.Thing && !(mob.Act == MobAct.Hidden && mob.Line.Moves == MobMoves.Pipes);

        private static bool IsIn(Body body, Area area) =>
            body.Overlaps(area.X + Body.Touch, area.Y + Body.Touch, area.Right + 1 - Body.Touch, area.Top + 1 - Body.Touch);

        // Straight up onto what landed, or the nearest room if a roof is in the way. Null if there is none, or if it cannot
        // leave its pipe.
        private Body? RoomOver(MobState mob, Area column)
        {
            if (mob.Line.Moves == MobMoves.Pipes)
                return null;
            Body body = mob.Room;
            for (int feet = (int)Math.Floor(body.Y - body.Height / 2 + Body.Touch) + 1; ; feet++)
            {
                var higher = new Body(body.X, feet + body.Height / 2, body.Width, body.Height);
                if (!HasRoomFor(higher))
                    return RoomBeside(body, column);
                if (feet > column.Top)
                    return higher;
            }
        }

        // The nearest room outside this column that it gets to without a wall between, the left one of two. The column is
        // still empty, so there is a way up through it. Null if there is none.
        private Body? RoomBeside(Body body, Area column)
        {
            int wide = (int)Math.Ceiling(body.Width - Body.Touch);
            var from = new Spot((int)Math.Floor(body.X - wide / 2f + 0.5f), (int)Math.Floor(body.Y - body.Height / 2 + Body.Touch));
            Body? best = null;
            float bestAway = float.PositiveInfinity;
            var seen = new HashSet<Spot> { from };
            var next = new Queue<Spot>();
            next.Enqueue(from);
            while (next.Count > 0)
                foreach (Spot spot in Footing.Beside(next.Dequeue()))
                {
                    var there = new Body(spot.X + wide / 2f, spot.Y + body.Height / 2, body.Width, body.Height);
                    if (Math.Abs(spot.X - from.X) > RoomWithin || Math.Abs(spot.Y - from.Y) > RoomWithin || !seen.Add(spot) || !HasRoomFor(there))
                        continue;
                    next.Enqueue(spot);
                    if (IsIn(there, column))
                        continue;
                    float across = there.X - body.X, up = there.Y - body.Y, away = across * across + up * up;
                    if (away > bestAway + CellCast.Hair || away >= bestAway - CellCast.Hair && there.X >= best.Value.X)
                        continue;
                    best = there;
                    bestAway = away;
                }
            return best;
        }

        private void Lift(int mob, Body to)
        {
            // Nothing holds it where it was.
            sprung.Remove(mob);
            LetGoOfWall(mob);
            LetGoOfTaken(mob);
            if (!MobsThere.Has(mob))
                return;
            MobState it = MobsThere[mob];
            it = it.At(to.X, to.Y, it.FacesRight);
            bool builds = it.Act == MobAct.Flag && sands.TryGetValue(mob, out Sand sand) && sand.Flag != null;
            if (builds)
            {
                // It comes up here.
                sands[mob].Flag = null;
                sands[mob].BuildsSince = clock;
                it = it.Doing(MobAct.BuildsUp, clock);
            }
            else if (it.Act is MobAct.Hops or MobAct.Strikes or MobAct.Slides or MobAct.Drops)
                it = it.Doing(MobAct.Rests, clock);
            else if (it.Act == MobAct.WoundPot)
                it = it.Doing(MobAct.WoundPot, clock);
            GlassJar jar = jars.On(HitTarget.Mob(mob));
            if (jar?.Caught != null)
                jar.Caught = it;
            MobsThere.Set(mob, it);
            MobLifted?.Invoke(mob);
            if (builds && MobsThere.Has(mob))
                MobBuildsUp?.Invoke(mob);
        }
    }
}
