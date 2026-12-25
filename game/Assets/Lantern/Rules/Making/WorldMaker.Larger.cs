namespace Lantern.Rules
{
    // The larger World of step 2: docs/sandbox/ticket-lands-maker.md. So far slice 2b-1: the ground of its lands and
    // the places that stand whatever is built later, and the Long Meadow with what stands in it. A step that the first World has
    // too keeps its number.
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

        // The pocket is one Block wide and two high, in natural ground: the first pick digs straight down to it.
        private void SetCrumb()
        {
            Put(recipe.Crumb, BlockKind.None);
            Put(new Spot(recipe.Crumb.X, recipe.Crumb.Y + 1), BlockKind.None);
            plan.Finds.Add(new Find(FindKind.Crumb, recipe.Crumb));
        }
    }
}
