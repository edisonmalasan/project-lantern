using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    // The ground of the Whitewood and the Singing Dunes: docs/sandbox/ticket-lands-maker.md, slice 2b-3. It comes after
    // everything is cut and strewn, and changes only the kind of natural ground and the wall behind it, never a shape or a
    // hole. SideLayout says which land is on which side. Its steps are 48 and 49.
    public sealed partial class WorldMaker
    {
        // The west land, then the east one.
        private IReadOnlyList<SideLayout> sides;

        private void LaySideLands(Chance lines, Chance patches)
        {
            // What stands on the Meadow's grass keeps its soil.
            var carrying = new HashSet<Spot>();
            foreach (Find find in plan.Finds)
                carrying.Add(new Spot(find.Spot.X, find.Spot.Y - 1));
            int[] under = WavyLine(lines, recipe.SideLandsUnder);
            foreach (SideLayout side in sides)
            {
                bool isWhitewood = side.Land == SideLand.Whitewood;
                LandArea area = recipe.Areas[side.IsEast ? recipe.Areas.Length - 1 : 0];
                BlockKind ground = isWhitewood ? BlockKind.FrozenSoil : BlockKind.Sandstone;
                LayGround(lines, side.IsEast, area, under, carrying, ground, isWhitewood ? BlockKind.Snow : BlockKind.Sand,
                    isWhitewood ? recipe.SnowDeep : recipe.SandDeep, isWhitewood ? WallKind.FrozenSoil : WallKind.Sandstone);
                StrewPatches(patches, area, ground, BlockKind.Stone, recipe.SideStonePatches, recipe.StonePatchWidth);
                if (isWhitewood)
                    StrewPatches(patches, area, ground, BlockKind.Ice, recipe.IcePatches, recipe.IcePatchWidth);
            }
        }

        private void LayGround(Chance chance, bool isEast, LandArea area, int[] under, HashSet<Spot> carrying, BlockKind ground, BlockKind top,
            Amount topDeep, WallKind wall)
        {
            int[] deep = WavyLine(chance, topDeep);
            int border = isEast ? area.Columns.Least : area.Columns.Most, inwards = isEast ? -1 : 1;
            int least = isEast ? border - recipe.BorderStrays : area.Columns.Least, most = isEast ? area.Columns.Most : border + recipe.BorderStrays;
            // How far the land reaches into the middle here. On the grass it is where the sheet says.
            int reach = 0;
            for (int y = recipe.FlatRow; y >= area.Down; y--)
            {
                for (int x = least; x <= most; x++)
                {
                    var spot = new Spot(x, y);
                    if (y > plan.Surface[x] || IsReserved(spot) || carrying.Contains(spot))
                        continue;
                    BlockKind kind = world[spot].Kind;
                    if ((x - border) * inwards > reach)
                    {
                        // Not this land's any more: above the City it is the Meadow's.
                        if (area.Columns.Contains(x) && y >= Meadow.Down && kind == BlockKind.Stone)
                            Change(spot, Meadow.Ground);
                        continue;
                    }
                    if (y < under[x])
                        continue;
                    world[spot] = world[spot].Walled(wall);
                    // Stone in the Meadow's soil is a stepping stone or a patch of its own.
                    if (kind != (IsInTheMeadow(spot) ? Meadow.Ground : BlockKind.Stone))
                        continue;
                    // Where a piece stands its drawing says how deep.
                    bool isTop = drawnFrom[x] == 0 && y > plan.Surface[x] - deep[x];
                    // Sand is never the wall or the ceiling of a way.
                    if (isTop && BlockType.Of(top).Falls && (waysides.Contains(spot) || !world[new Spot(x, y - 1)].IsSolid))
                        isTop = false;
                    Change(spot, isTop ? top : ground);
                }
                reach = Math.Min(Math.Max(reach + chance.Range(-1, 1), -recipe.BorderStrays), recipe.BorderStrays);
            }
        }

        private void StrewPatches(Chance chance, LandArea area, BlockKind ground, BlockKind kind, Amount count, Amount wide)
        {
            for (int left = Pick(chance, count); left > 0; left--)
            {
                int width = Pick(chance, wide), height = Pick(chance, recipe.StonePatchHeight);
                int x = chance.Range(area.Columns.Least, area.Columns.Most - width + 1), y = chance.Range(area.Down, recipe.FlatRow - 1);
                foreach (Spot spot in SpotsOf(new Area(x, y, width, height)))
                    if (world[spot].Kind == ground)
                        Change(spot, kind);
            }
        }
    }
}
