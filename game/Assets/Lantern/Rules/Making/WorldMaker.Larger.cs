using System.Collections.Generic;

namespace Lantern.Rules
{
    // The larger World of step 2: docs/sandbox/ticket-lands-maker.md. So far: the ground of its lands and
    // the places that stand whatever is built later, the Long Meadow with what stands in it, and the chambers under it all. A
    // step that the first World has too keeps its number.
    public sealed partial class WorldMaker
    {
        private void RunLargerSteps()
        {
            ChooseFixedPlaces(ChanceOf(3));
            plan.Surface = new int[recipe.Width];
            for (int x = 0; x < recipe.Width; x++)
                plan.Surface[x] = recipe.FlatRow;
            LayMeadowSurface(ChanceOf(42));
            FillGround(ChanceOf(2));
            StampBelfry();
            StampMeadow();
            StampMeadowPlaces(ChanceOf(43));
            StrewStonePatches(ChanceOf(41));
            DigBurrows(ChanceOf(45));
            FindMobStretches();
            SetCrumb();
            plan.Finds.Add(new Find(FindKind.Start, plan.Start));
            plan.Finds.Add(new Find(FindKind.Lamp, new Spot(lampColumn, StandingRow)));
            PlantMeadow(ChanceOf(44));
            ChooseSlots(ChanceOf(46));
            CutChambers(ChanceOf(4));
            CutWays(ChanceOf(5));
            LayBurrowFloors();
            Roughen(ChanceOf(6));
            world.SkyFrom = plan.SkyFrom;
            // The lowest row of dry ground, basins too. A sea bed, when there is one, is not to count.
            world.LowestGround = plan.SkyFrom;
            world.Fix(LandKind.SunkCity, recipe.SunkCity);
            world.Fix(LandKind.SunkCity, plan.Belfry);
        }

        // The sheet gives the columns for the Belfry to the right. For the left, a place at x, w wide, stands at
        // width - x - w. The start and Crumb do not move.
        private void ChooseFixedPlaces(Chance chance)
        {
            belfryIsLeft = chance.Range(0, 1) == 0;
            int away = belfryIsLeft ? 1 : -1;
            int belfry = recipe.StartColumn + Pick(chance, recipe.BelfryFromStart);
            if (belfryIsLeft)
                belfry = recipe.Width - belfry - BelfryDrawing.Width;
            plan.Belfry = new Area(belfry, recipe.FlatRow - 1, BelfryDrawing.Width, BelfryDrawing.Height);
            plan.BelfryFloor = new Spot(belfry + BelfryDrawing.Width / 2, StandingRow);
            plan.Start = new Spot(recipe.StartColumn, StandingRow);
            lampColumn = recipe.StartColumn + away * Pick(chance, recipe.LampFromStart);

            plan.Reserved.Add(plan.Belfry);
            plan.Reserved.Add(StartZone);
            plan.Reserved.Add(recipe.CrumbPocket);
        }

        // The ways down at the sides, then the small rooms: none in a slot column with a way down.
        private void ChooseSlots(Chance chance)
        {
            foreach (int slot in recipe.EntranceSlots)
                plan.Entrances.Add(new Area(chance.Range(SlotStart(slot), SlotStart(slot + 1) - recipe.ShaftWidth), recipe.FlatRow, recipe.ShaftWidth, 1));

            var upper = new List<(int Slot, int Row)>();
            var lower = new List<(int Slot, int Row)>();
            int half = recipe.SlotRows.Length / 2;
            for (int row = 0; row < recipe.SlotRows.Length; row++)
                for (int slot = 0; slot < recipe.SlotColumns; slot++)
                    if (!plan.Entrances.Exists(entrance => SlotOf(entrance.X) == slot))
                        if (row < half)
                            lower.Add((slot, row));
                        else if (recipe.CitySlots.Contains(slot))
                            upper.Add((slot, row));
            Shuffle(chance, upper);
            cellars.AddRange(upper.GetRange(0, recipe.Cellars));
            room = lower[chance.Range(0, lower.Count - 1)];
        }

        // The pocket is one Block wide and two high, in natural ground: the first pick digs straight down to it.
        private void SetCrumb()
        {
            Put(recipe.Crumb, BlockKind.None);
            Put(new Spot(recipe.Crumb.X, recipe.Crumb.Y + 1), BlockKind.None);
            plan.Finds.Add(new Find(FindKind.Crumb, recipe.Crumb));
        }
    }
}
