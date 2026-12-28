using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public sealed partial class WorldMaker
    {
        /// <summary>Turn the ground and its Plan in place, before fixing the lands in the finished World.</summary>
        public static void TurnRound(World world, WorldPlan plan)
        {
            for (int y = 0; y < world.Height; y++)
                for (int x = 0; x < (world.Width + 1) / 2; x++)
                {
                    var left = new Spot(x, y);
                    var right = new Spot(world.Width - 1 - x, y);
                    Block before = world[left];
                    world[left] = Turned(world[right]);
                    world[right] = Turned(before);
                }

            Spot Foot(Spot spot, int width = 1) => new Spot(world.Width - spot.X - width, spot.Y);
            Area Across(Area area) => new Area(world.Width - area.X - area.Width, area.Y, area.Width, area.Height);
            void TurnAreas(List<Area> areas)
            {
                for (int i = 0; i < areas.Count; i++)
                    areas[i] = Across(areas[i]);
            }

            plan.Small?.TurnRound();
            Array.Reverse(plan.Surface);
            Array.Reverse(plan.LayerBorder);
            plan.Start = Foot(plan.Start);
            Area belfry = plan.Belfry;
            if (plan.Belfry.Width > 0)
            {
                plan.Belfry = Across(plan.Belfry);
                plan.BelfryFloor = new Spot(plan.Belfry.X + plan.Belfry.Width / 2, plan.BelfryFloor.Y);
            }
            TurnAreas(plan.Houses);
            TurnAreas(plan.Reserved);
            TurnAreas(plan.Entrances);
            TurnAreas(plan.MobStretches);
            TurnAreas(plan.SiltBeds);
            TurnAreas(plan.StreamBeds);
            for (int i = 0; i < plan.Ways.Count; i++)
            {
                Way way = plan.Ways[i];
                plan.Ways[i] = new Way(Across(way.Space), way.IsShaft);
            }
            for (int i = 0; i < plan.Chambers.Count; i++)
            {
                Chamber room = plan.Chambers[i];
                var other = new Chamber(Across(room.Inside), 40 - room.Slot, room.IsUpper, room.IsSmallRoom) { Kind = room.Kind };
                foreach (Area ledge in room.Ledges)
                    other.Ledges.Add(Across(ledge));
                plan.Chambers[i] = other;
            }
            if (plan.GrumpyBoxChest != default)
                plan.GrumpyBoxChest = Foot(plan.GrumpyBoxChest);
            if (plan.LowNoteChest != default)
                plan.LowNoteChest = Foot(plan.LowNoteChest);
            for (int i = 0; i < plan.Finds.Count; i++)
            {
                Find find = plan.Finds[i];
                int width = find.Kind == FindKind.EmptyPlot ? ObjectType.Of(ObjectKind.EmptyPlot).Width : 1;
                // The Belfry stands the same way in every World, and its middle hook is not in the middle.
                bool isInTheBelfry = belfry.Contains(find.Spot);
                plan.Finds[i] = new Find(find.Kind, isInTheBelfry ? new Spot(find.Spot.X - belfry.X + plan.Belfry.X, find.Spot.Y)
                    : Foot(find.Spot, width), find.Size);
            }
        }

        private static Block Turned(Block block) => block.Shape switch
        {
            BlockShape.RisesLeft => block.Shaped(BlockShape.RisesRight),
            BlockShape.RisesRight => block.Shaped(BlockShape.RisesLeft),
            BlockShape.CeilingRisesLeft => block.Shaped(BlockShape.CeilingRisesRight),
            BlockShape.CeilingRisesRight => block.Shaped(BlockShape.CeilingRisesLeft),
            _ => block
        };
    }
}
