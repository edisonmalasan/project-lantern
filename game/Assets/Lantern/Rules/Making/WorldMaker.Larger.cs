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
            sides = SideLayout.Draw(seed, attempt);
            LaySideSurface();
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
            ChooseGreatPlaces(ChanceOf(54));
            CutChambers(ChanceOf(4));
            AddDeepPlaces(ChanceOf(55));
            DigPegsCellar(ChanceOf(13));
            CutWays(ChanceOf(5));
            LayBurrowFloors();
            FitOutChambers(ChanceOf(52), isInASideLand: false);
            Roughen(ChanceOf(6));
            StrewLooseGround(ChanceOf(8));
            LayOres(ChanceOf(9));
            LaySideLands(ChanceOf(48), ChanceOf(49));
            StampSidePieces();
            StampGreatPlaces();
            ChooseNiches(ChanceOf(53));
            FitOutChambers(ChanceOf(52), isInASideLand: true);
            PlantSideLands(ChanceOf(50));
            StrewFinds(ChanceOf(10));
            CutSlopes();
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

            Reserve(plan.Belfry);
            Reserve(StartZone);
            Reserve(recipe.CrumbPocket);
        }

        // The ways down at the sides, then the small rooms: none in a slot column with a way down.
        private void ChooseSlots(Chance chance)
        {
            foreach (SideLayout side in sides)
                foreach (int shaft in side.Shafts)
                    plan.Entrances.Add(new Area(shaft, recipe.FlatRow, recipe.ShaftWidth, 1));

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

        private void DigPegsCellar(Chance chance)
        {
            int highest = recipe.SlotRows.Length - 1;
            int[] slots = System.Array.FindAll(recipe.PegSlots, slot => !ChamberAt((slot, highest)).IsSmallRoom);
            pegSlot = slots[chance.Range(0, slots.Length - 1)];
            DigPegsCellar(ChamberAt((pegSlot, highest)));
        }

        // Where it is under a chamber with this middle, and the column of the shaft to it.
        private (Area Cellar, int Shaft, bool IsRight) PegsCellarUnder(int slot, int middle)
        {
            const int Width = 12, Height = 8;
            int shaft = ShaftAround(middle);
            // To the side with more room in the slot.
            bool isRight = middle < SlotStart(slot) + recipe.SlotWidth / 2;
            return (new Area(isRight ? shaft + recipe.ShaftWidth : shaft - Width, recipe.PegRow, Width, Height), shaft, isRight);
        }

        // Under a chamber of the highest row, in place of a way down from it: section 11 has the drawing. The door that fell
        // is towards the shaft, and the first pick opens it.
        private void DigPegsCellar(Chamber over)
        {
            const int DoorHigh = 2, FromDoor = 6;
            (Area cellar, int shaft, bool isRight) = PegsCellarUnder(over.Slot, over.Middle);
            Reserve(cellar);
            Cut(cellar.Around(-1));
            for (int up = 1; up <= DoorHigh; up++)
                Change(new Spot(isRight ? cellar.X : cellar.Right, cellar.Y + up), BlockKind.Timber);
            Add(FindKind.Peg, new Spot(isRight ? cellar.X + FromDoor : cellar.Right - FromDoor, cellar.Y + 1));
            CutShaft(shaft, cellar.Y + 1, over.Floor - 1);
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
