using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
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

        private NobodyHouse(Area whole)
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

        /// <summary>Columns 2 to 17, rows 0 to 7.</summary>
        public Area Inside { get; }

        /// <summary>The two doorways, the left one first: where the shutters come down.</summary>
        public IReadOnlyList<Area> Gaps { get; }

        /// <summary>Whether the middle of this body is inside: then they are in the fight.</summary>
        public bool Holds(Body body) => body.X >= Inside.X && body.X < Inside.Right + 1
            && body.Y >= Inside.Y && body.Y < Inside.Top + 1;

        /// <summary>Whether whoever stands there has come far enough in to wake him.</summary>
        public bool Wakes(Body body) => Holds(body) && body.X >= Whole.X + WakesFrom && body.X <= Whole.X + WakesTo;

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
