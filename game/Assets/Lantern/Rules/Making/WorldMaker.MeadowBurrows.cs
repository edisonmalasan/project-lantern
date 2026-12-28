using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    // What lies under the grass of the Long Meadow: slice 4 of docs/sandbox/ticket-meadow.md. Its step has the number 45.
    // Each way down leads into a burrow, with a den or more in it. No burrow passes under the pond or through Crumb's
    // pocket, so there are two or three of them.
    public sealed partial class WorldMaker
    {
        // The row in which one stands in a burrow, column by column. 0 where there is none.
        private int[] burrowFloor;

        // Of the stairs from the banks: the row in which one stands, by column.
        private readonly Dictionary<int, int> stairFloor = new Dictionary<int, int>();

        // The columns of the ways down and the stairs, and one on each side.
        private readonly HashSet<int> waysIn = new HashSet<int>();

        private void DigBurrows(Chance chance)
        {
            burrowFloor = new int[recipe.Width];
            foreach (MeadowPart part in meadow.Parts)
                if (part.ShaftX != null)
                    plan.Entrances.Add(new Area(part.ShaftX.Value, recipe.FlatRow, recipe.ShaftWidth, 1));
            // The near one first, as in the first World.
            plan.Entrances.Sort((one, other) => FromStart(one.X) != FromStart(other.X)
                ? FromStart(one.X).CompareTo(FromStart(other.X)) : one.X.CompareTo(other.X));
            foreach (Area shaft in plan.Entrances)
            {
                built.Add(shaft);
                for (int x = shaft.X - 1; x <= shaft.Right + 1; x++)
                    waysIn.Add(x);
            }

            List<Area> runs = BurrowRuns();
            var stairs = new List<int[]>();
            foreach (MeadowPart part in meadow.Parts)
                if (part.Form == MeadowForm.Burrow)
                    ChooseStairs(part, runs, stairs);
            List<Area> dens = ChooseDens(chance, runs);

            foreach (Area run in runs)
                DigBurrow(chance, run, stairs, dens);
            foreach (int[] columns in stairs)
                CutStairs(columns);
            for (int i = 0; i < dens.Count; i++)
            {
                dens[i] = new Area(dens[i].X, burrowFloor[dens[i].X], recipe.DenWidth, recipe.DenHeight);
                Cut(dens[i]);
                Reserve(dens[i].Around(1), isBuilt: false);
            }
            Spread(chance, FindKind.Chest, 1, PlacesOn(new[] { dens[chance.Range(0, dens.Count - 1)] }));
        }

        // The ways down go on to the City. One walks on over them in a burrow.
        private void LayBurrowFloors()
        {
            foreach (Area shaft in plan.Entrances)
                if (burrowFloor[shaft.X] > 0)
                    LayPlatform(new Area(shaft.X, burrowFloor[shaft.X] - 1, shaft.Width, 1));
        }

        // From one reserved place to the next, those with a way down in them. Their rows do not count.
        private List<Area> BurrowRuns()
        {
            int down = recipe.BurrowRows.Least - 1, top = recipe.BurrowRows.Most + recipe.DenHeight;
            var kept = new List<Area>(plan.Reserved);
            // A nook in a cellar and the way to it keep one column to themselves. A burrow may cross a way down.
            if (plan.Small != null)
                foreach (SmallPlace place in plan.Small.Places)
                    if (place.Kind != SmallKind.Road)
                        kept.Add(place.Bounds.Around(1, 0));
            bool IsFree(int x) => !kept.Exists(area => area.HasColumn(x) && area.Y <= top && area.Top >= down);
            var runs = new List<Area>();
            // Not in the outermost columns.
            int last = MeadowColumns.Most - 1;
            for (int x = MeadowColumns.Least + 1; x <= last; x++)
            {
                if (!IsFree(x))
                    continue;
                int right = x;
                while (right < last && IsFree(right + 1))
                    right++;
                var run = new Area(x, down, right - x + 1, 1);
                if (plan.Entrances.Exists(shaft => run.HasColumn(shaft.X)))
                    runs.Add(run);
                x = right;
            }
            return runs;
        }

        // From the foot of a bank's face down to the lowest row of a burrow, one down in each column. A bank keeps its face
        // whole where they would meet something else.
        private void ChooseStairs(MeadowPart bank, List<Area> runs, List<int[]> stairs)
        {
            var columns = new int[recipe.FlatRow - recipe.BurrowRows.Least + 1];
            for (int down = 0; down < columns.Length; down++)
                columns[down] = ColumnOf(bank, bank.Width - 1 - BankFace - down);
            if (Array.Exists(columns, waysIn.Contains)
                || !runs.Exists(run => run.HasColumn(columns[0]) && run.HasColumn(columns[columns.Length - 1])))
                return;
            stairs.Add(columns);
            for (int down = 0; down < columns.Length; down++)
            {
                stairFloor[columns[down]] = recipe.FlatRow - down;
                for (int x = columns[down] - 1; x <= columns[down] + 1; x++)
                    waysIn.Add(x);
            }
        }

        // One in each burrow first, then anywhere. Their rows come with the burrow's.
        private List<Area> ChooseDens(Chance chance, List<Area> runs)
        {
            var dens = new List<Area>();
            for (int left = Pick(chance, recipe.Dens); left > 0; left--)
            {
                int from = dens.Count < runs.Count ? runs[dens.Count].X : MeadowColumns.Least;
                int to = dens.Count < runs.Count ? runs[dens.Count].Right : MeadowColumns.Most;
                int x = PickColumn(chance, from, to, column => MayHaveADen(column, runs, dens)) ?? throw new NoRoom("a den");
                dens.Add(new Area(x, recipe.BurrowRows.Least, recipe.DenWidth, recipe.DenHeight));
            }
            return dens;
        }

        // Not under a stream or a ditch: a den is higher than a burrow.
        private bool MayHaveADen(int left, List<Area> runs, List<Area> dens)
        {
            var den = new Area(left, recipe.BurrowRows.Least, recipe.DenWidth, recipe.DenHeight);
            if (!runs.Exists(run => run.X < den.X && run.Right > den.Right)
                || dens.Exists(other => other.ColumnsFrom(den) < recipe.DensApart))
                return false;
            for (int x = den.X; x <= den.Right; x++)
                if (plan.Surface[x] < recipe.FlatRow || waysIn.Contains(x))
                    return false;
            return true;
        }

        // It winds from the first thing in its run to the last, one up or down at a time, and is level in a den and under
        // a way down.
        private void DigBurrow(Chance chance, Area run, List<int[]> stairs, List<Area> dens)
        {
            int from = run.Right, to = run.X;
            var level = new HashSet<int>();
            void Reach(int left, int right)
            {
                from = Math.Min(from, left);
                to = Math.Max(to, right);
            }

            foreach (List<Area> places in new[] { plan.Entrances, dens })
                foreach (Area place in places)
                {
                    if (!run.HasColumn(place.X))
                        continue;
                    Reach(place.X, place.Right);
                    for (int x = place.X + 1; x <= place.Right; x++)
                        level.Add(x);
                }
            Amount rows = recipe.BurrowRows;
            foreach (int[] columns in stairs)
            {
                // Where the stairs are as low as a burrow may be: somewhere there they meet.
                int foot = columns[columns.Length - 1], first = columns[columns.Length - 1 - (rows.Most - rows.Least)];
                if (run.HasColumn(foot))
                    Reach(Math.Min(foot, first), Math.Max(foot, first));
            }

            int floor = Pick(chance, rows), left = Pick(chance, recipe.BurrowLevel);
            for (int x = from; x <= to; x++)
            {
                if (--left < 0 && !level.Contains(x))
                {
                    floor += floor == rows.Least ? 1 : floor == rows.Most ? -1 : chance.OneIn(2) ? 1 : -1;
                    left = Pick(chance, recipe.BurrowLevel) - 1;
                }
                // The lowest ditch leaves only two Blocks above a tunnel with feet at 412.
                // Dens are already confined to columns at or above the flat.
                int feet = recipe.IsSmall ? Math.Min(floor, recipe.HighestBurrowFeet(plan.Surface[x], recipe.TunnelHeight)) : floor;
                if (feet < rows.Least)
                    throw new NoRoom("ground above a burrow");
                burrowFloor[x] = feet;
            }
            // No blind end behind the stairs.
            while (IsUnderStairs(from))
                burrowFloor[from++] = 0;
            while (IsUnderStairs(to))
                burrowFloor[to--] = 0;

            for (int x = from; x <= to; x++)
            {
                int right = x;
                while (right < to && burrowFloor[right + 1] == burrowFloor[x])
                    right++;
                CutTunnel(x, right, burrowFloor[x]);
                x = right;
            }
        }

        private bool IsUnderStairs(int x) => stairFloor.TryGetValue(x, out int stair) && stair > burrowFloor[x];

        // Down to where they meet the burrow. Where it runs on below them its roof is gone, and they are Platforms.
        private void CutStairs(int[] columns)
        {
            foreach (int x in columns)
            {
                int stair = stairFloor[x], floor = burrowFloor[x];
                if (stair <= floor)
                    return;
                Cut(new Area(x, stair, 1, recipe.TunnelHeight));
                var under = new Spot(x, stair - 1);
                if (floor > 0 && under.Y > floor && !world[under].IsSolid)
                    LayPlatform(new Area(x, under.Y, 1, 1));
            }
        }
    }
}
