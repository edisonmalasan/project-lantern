using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>Nobody Home, the third boss (#93). The number is sent and saved: never change it.</summary>
    public static class NobodyHome
    {
        public const int Number = 3;

        public static readonly BossPrize Prize = new BossPrize(Number, new Stack(ItemKind.HouseNail, 12),
            Array.Empty<ItemKind>(), ItemKind.Latchkey);

        /// <summary>So long it waits with nobody inside until it is whole again.</summary>
        public const float HealsAfter = 3;

        /// <summary>His health for one player and the damage of each attack.</summary>
        public const int Health = 700, SlamDamage = 40, GustDamage = 20, CoughDamage = 20, FetchDamage = 20;

        /// <summary>So long his stove stands open after each attack, and so much longer for a thread, in seconds.</summary>
        public const float OpenAfterSlam = 1.2f, OpenAfterGust = 0.8f, OpenAfterCough = 2.5f, OpenAfterFetch = 1,
            HeldOpen = 2;

        public const float CalmSeconds = 2, TiltSeconds = 3;
    }

    /// <summary>
    /// Nobody Home's place in a World, the crooked house (docs/sandbox/ticket-nobody-home.md). Columns and rows are counted
    /// from the left in every World: column 0 is the outer wall, row 0 the floor that one stands on.
    /// </summary>
    public sealed class NobodyHouse
    {
        // The row of the drawing that is row 0 of the fight, and the columns of its two hooks.
        private const int Floor = 2, HookUp = 7, LeftHook = 6, RightHook = 13;

        // His place for a fight, and how near the middle somebody wakes him.
        private const int InsideFrom = 2, InsideWide = 16, InsideHigh = 8, WakesFrom = 4, WakesTo = 16;

        private const int DoorWide = 2, DoorHigh = 3;

        // The line for whoever is outside shows so near before a shutter. And so near counts as against it, or on the floor.
        private const float HomeInShows = 3, Against = 0.05f;

        /// <summary>So long before the Dim his chimney smokes, in seconds.</summary>
        public const double SmokesBefore = 180;

        /// <summary>whole is BossState.Place: so a Guest's PC, which has no Plan, knows the house too.</summary>
        public NobodyHouse(Area whole)
        {
            Whole = whole;
            Inside = new Area(whole.X + InsideFrom, whole.Y + Floor, InsideWide, InsideHigh);
            Gaps = new[]
            {
                new Area(whole.X, whole.Y + Floor, DoorWide, DoorHigh),
                new Area(whole.Right - DoorWide + 1, whole.Y + Floor, DoorWide, DoorHigh)
            };
        }

        /// <summary>The whole house as the World maker reserved it, frame and all.</summary>
        public Area Whole { get; }

        /// <summary>The outline while the won house waits to settle, including on a first snapshot.</summary>
        public static Area? Outline(BossState state) => state.Boss == NobodyHome.Number && state.Phase == BossPhase.Beaten
            && state.PartHealth == 1 ? state.Place : (Area?)null;

        /// <summary>Only someone in the way of a new door or lintel sees home.wait.</summary>
        public bool ShowsWait(BossState state, Body own) => Outline(state).HasValue && WouldCatch(own);

        internal bool WouldCatch(Body body)
        {
            foreach (Area gap in Gaps)
            {
                int door = gap.X == Whole.X ? gap.Right : gap.X;
                if (IsInTheWayOf(body, new Area(door, gap.Y, 1, 2))
                    || IsInTheWayOf(body, new Area(gap.X, gap.Top, 2, 1)))
                    return true;
            }
            return false;
        }

        /// <summary>Columns 2 to 17, rows 0 to 7.</summary>
        public Area Inside { get; }

        /// <summary>The little door of the stove, at column 5 on the floor.</summary>
        public Body Stove => new Body(Whole.X + 5.5f, Inside.Y + 0.5f, 1, 1);

        /// <summary>The number for a new part of his after this one: never 0, and never the one that is taken.</summary>
        public static byte NextPart(byte last, byte taken)
        {
            do
                last = (byte)(last % byte.MaxValue + 1);
            while (last == taken);
            return last;
        }

        /// <summary>The set of chairs and table that slides: so wide and high, and its left edge never further right.</summary>
        public const int SetWide = 4, SetHigh = 2, SetFurthest = 16;

        /// <summary>
        /// The column of the set's left edge while it rests, from the boss's parts. While a Gust is on, it is where it
        /// started: then ask NobodyGust.LeftAt. 0 while there is no fight.
        /// </summary>
        public float SetLeft(IReadOnlyList<BossPart> parts)
        {
            foreach (BossPart part in parts)
                if (part.Kind == (byte)NobodyPart.Set)
                    return part.X - SetWide / 2f - Whole.X;
            return 0;
        }

        /// <summary>The whole set with its left edge in this column. The shutters hide what of it is outside the room.</summary>
        public Body Set(float left) => new Body(Whole.X + left + SetWide / 2f, Inside.Y + SetHigh / 2f, SetWide, SetHigh);

        /// <summary>Whether somebody stands on the set there. It is a Platform: from above it holds them.</summary>
        public bool SetCarries(float left, Body stands)
        {
            float from = Math.Max(Whole.X + left, Inside.X), to = Math.Min(Whole.X + left + SetWide, Inside.Right + 1);
            return Math.Abs(stands.Y - stands.Height / 2f - (Inside.Y + SetHigh)) <= Against
                && stands.X + stands.Width / 2f > from && stands.X - stands.Width / 2f < to;
        }

        /// <summary>The two doorways, the left one first: where the shutters come down.</summary>
        public IReadOnlyList<Area> Gaps { get; }

        /// <summary>Whether the middle of this body is inside: then they are in the fight.</summary>
        public bool Holds(Body body) => body.X >= Inside.X && body.X < Inside.Right + 1
            && body.Y >= Inside.Y && body.Y < Inside.Top + 1;

        /// <summary>Whether whoever stands there has come far enough in to wake him.</summary>
        public bool Wakes(Body body) => Holds(body) && body.X >= Whole.X + WakesFrom && body.X <= Whole.X + WakesTo;

        /// <summary>
        /// For each PC and its own player, in every step: if the house has shut while they stand in a doorway, where they
        /// go: the nearest place inside, on the floor or on what is built on it. Null: they stay where they are, also while
        /// no place is known to be safe. The Host waits for each doorway to be clear before its shutter comes down.
        /// isUnknown is ArrivedChunks.IsUnknown on a Guest's PC, and null on the Host's.
        /// </summary>
        public Body? OutOfTheDoorway(World world, WorldObjects objects, BossState now, Body own, Func<Spot, bool> isUnknown = null)
        {
            if (now.Phase != BossPhase.Fighting)
                return null;
            for (int side = 0; side < Gaps.Count; side++)
                if (IsInTheWayOf(own, Gaps[side]))
                    return ClearFloor(world, objects, own, fromTheLeft: side == 0, isUnknown);
            return null;
        }

        /// <summary>
        /// For each PC and its own player: somebody outside who walks against a shutter while the house fights comes in.
        /// walks: the way they are walking, above 0 to the right, below 0 to the left, 0 if they are not: whoever only
        /// stands beside it stays out, and so does a Ghost. Where they go, or null. Once inside, they are in the fight.
        /// </summary>
        public Body? LetIn(World world, WorldObjects objects, BossState now, Body own, int walks, bool stands,
            Func<Spot, bool> isUnknown = null)
        {
            if (now.Phase != BossPhase.Fighting || !stands || !(own.Y - own.Height / 2f < Inside.Y + DoorHigh && own.Y + own.Height / 2f > Inside.Y))
                return null;
            bool fromTheLeft = walks > 0 && own.X < Whole.X && own.X + own.Width / 2f >= Whole.X - Against;
            bool fromTheRight = walks < 0 && own.X > Whole.Right + 1 && own.X - own.Width / 2f <= Whole.Right + 1 + Against;
            return fromTheLeft || fromTheRight ? ClearFloor(world, objects, own, fromTheLeft, isUnknown) : null;
        }

        /// <summary>
        /// Whether this PC shows help.home_in: its own player stands on the floor within 3 Blocks before a shutter, and the
        /// house fights. Nothing is sent for it.
        /// </summary>
        public bool ShowsHomeIn(BossState now, Body own, bool stands)
        {
            float before = own.X < Whole.X ? Whole.X - own.X : own.X - (Whole.Right + 1);
            return now.Phase == BossPhase.Fighting && stands && before > 0 && before <= HomeInShows
                && Math.Abs(own.Y - own.Height / 2f - Inside.Y) <= Against;
        }

        /// <summary>
        /// What this PC's view shows, standing still: the whole house for whoever is in the fight. Null: the view follows
        /// its player, as it does elsewhere.
        /// </summary>
        public Area? View(BossState now, Body own) => now.Phase == BossPhase.Fighting && Holds(own) ? Whole : (Area?)null;

        /// <summary>Whether his chimney smokes: in the last 3 minutes of the Bright, until he is beaten.</summary>
        public static bool Smokes(WorldClock clock, BossState now) =>
            now.Phase != BossPhase.Beaten && !clock.IsDim && clock.IntoDay >= WorldClock.BrightLasts - SmokesBefore;

        /// <summary>Whether the chimney has ever smoked in this World: from the evening of its first Bright on.</summary>
        internal static bool HasSmoked(WorldClock clock) => clock.Time >= WorldClock.BrightLasts - SmokesBefore;

        /// <summary>Whether his window is lit: in the Dim, until he is beaten.</summary>
        public static bool IsLit(WorldClock clock, BossState now) => now.Phase != BossPhase.Beaten && clock.IsDim;

        internal static bool IsInTheWayOf(Body body, Area gap)
        {
            for (int x = gap.X; x <= gap.Right; x++)
                for (int y = gap.Y; y <= gap.Top; y++)
                    if (body.IsIn(new Spot(x, y), BlockShape.Full))
                        return true;
            return false;
        }

        // Inside and on something, as near to that doorway as there is room: the floor first, then what is built on it.
        private Body? ClearFloor(World world, WorldObjects objects, Body own, bool fromTheLeft, Func<Spot, bool> isUnknown)
        {
            var footing = new Footing(world, objects, own.Width, own.Height, isUnknown);
            for (int row = 0; row < Inside.Height; row++)
                for (int i = 0; i < Inside.Width; i++)
                {
                    var feet = new Spot(fromTheLeft ? Inside.X + i : Inside.Right - i, Inside.Y + row);
                    Body there = footing.At(feet);
                    if (there.Y + there.Height / 2f <= Inside.Top + 1 && footing.Fits(feet) && footing.CarriesAt(feet))
                        return there;
                }
            return null; // Nowhere is known to be safe: they wait.
        }

        /// <summary>
        /// The house of this World: the one place that the Plan reserved for it, known by its two hooks and, until it has
        /// turned, by the frame that nobody can dig. Null without a Plan, without such a place and with more than one:
        /// a guess could build over somebody's home. The seed and Plan.Houses, which lists cottages, say nothing here.
        /// </summary>
        public static NobodyHouse Find(World world, WorldPlan plan, bool isTurned)
        {
            if (plan == null)
                return null;
            var hooks = new HashSet<Spot>(plan.Finds.Where(find => find.Kind == FindKind.Hook).Select(find => find.Spot));
            Area[] found = plan.Reserved.Where(place => IsDrawnSo(place, hooks) && (isTurned || HasItsFrame(world, place))).Distinct()
                .ToArray();
            return found.Length == 1 ? new NobodyHouse(found[0]) : null;
        }

        private static bool IsDrawnSo(Area place, HashSet<Spot> hooks) =>
            place.Width == MeadowDrawings.CrookedHouse[0].Length && place.Height == MeadowDrawings.CrookedHouse.Length
            && hooks.Contains(new Spot(place.X + LeftHook, place.Y + HookUp))
            && hooks.Contains(new Spot(place.X + RightHook, place.Y + HookUp));

        private static bool HasItsFrame(World world, Area place)
        {
            string[] drawing = MeadowDrawings.CrookedHouse;
            for (int up = 0; up < place.Height; up++)
                for (int i = 0; i < place.Width; i++)
                {
                    var spot = new Spot(place.X + i, place.Y + up);
                    if (drawing[drawing.Length - 1 - up][i] == '=' && (!world.Contains(spot) || world[spot].Kind != BlockKind.Frame))
                        return false;
                }
            return true;
        }
    }
}
