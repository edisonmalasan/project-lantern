using System;
using System.Linq;

namespace Lantern.Rules
{
    // The trees of the Long Meadow: slice 5 of docs/sandbox/ticket-meadow.md. Its step has the number 44. The dark wood
    // has its own already.
    public sealed partial class WorldMaker
    {
        private void PlantMeadow(Chance chance)
        {
            foreach (MeadowPart part in meadow.Parts)
                if (part.Form == MeadowForm.OakGrove)
                    PlantOaks(chance, part);

            // Timber, from one end to the other.
            Amount columns = Meadow.Columns;
            for (int x = columns.Least; x <= columns.Most; x++)
            {
                if (!MayHaveATree(x))
                    continue;
                Add(FindKind.Tree, OnTheGround(x), Pick(chance, recipe.MeadowTreeHeight));
                x += Pick(chance, recipe.MeadowTreesApart) - 1;
            }
            int cells = 0;
            foreach (Find find in plan.Finds)
                cells += find.Kind == FindKind.Tree ? find.Size : 0;
            if (cells < recipe.TreeCells)
                throw new NoRoom("timber for four");
        }

        // An oak is its hook to the rules, and nobody fells it. As many as there is room for, each a swing from the next.
        private void PlantOaks(Chance chance, MeadowPart grove)
        {
            Amount apart = recipe.OaksApart;
            // Not in the outermost columns.
            int left = grove.Width - 3, gaps = left / apart.Least, x = grove.X + 1;
            left -= gaps * apart.Least;
            for (int i = 0; i <= gaps; i++)
            {
                Add(FindKind.Hook, new Spot(x, plan.Surface[x] + 1 + HookUp));
                int wider = chance.Range(0, Math.Min(left, apart.Most - apart.Least));
                left -= wider;
                x += apart.Least + wider;
            }
        }

        // On the open grass, not in a stream or a ditch, and not where something else is or comes.
        private bool MayHaveATree(int x)
        {
            Spot ground = new Spot(x, plan.Surface[x]);
            MeadowPart part = meadow.Parts.First(one => x >= one.X && x <= one.Right);
            if (part.Kind == MeadowKind.WayDown || part.Kind == MeadowKind.DarkWood || part.Kind == MeadowKind.Belfry
                || ground.Y < recipe.FlatRow || world[ground].Kind != Meadow.Ground || used.Contains(OnTheGround(x)))
                return false;
            for (int up = 1; up <= recipe.MeadowTreeHeight.Most; up++)
                if (world[new Spot(x, ground.Y + up)].Kind != BlockKind.None || IsReserved(new Spot(x, ground.Y + up)))
                    return false;
            // Not at the foot of an oak.
            return !plan.Finds.Exists(find => find.Kind == FindKind.Hook && Math.Abs(find.Spot.X - x) < 2)
                // Nor nearer to one of the dark wood than to any other.
                && !plan.Finds.Exists(find => find.Kind == FindKind.Tree && Math.Abs(find.Spot.X - x) < recipe.MeadowTreesApart.Least);
        }
    }
}
