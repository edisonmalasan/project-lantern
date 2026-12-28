using System;
using System.Linq;

namespace Lantern.Rules
{
    // The ground of the Long Meadow: docs/sandbox/ticket-meadow.md, in the columns that MeadowLayout gives each piece and
    // stretch. The shapes of the forms are in lands-fit.md, section 4. What stands on it is in
    // WorldMaker.MeadowPlaces.cs. Its steps have numbers of their own: 41 to 45, beside the layout's 40.
    public sealed partial class WorldMaker
    {
        // Of a fallen trunk, a bank and a stream. A bank's face is so many columns before the end of its stretch.
        private const int DitchWide = 8, DitchDeep = 4, BankHigh = 3, HollowDeep = 3;
        internal const int BankFace = 4;

        private MeadowLayout meadow;

        // Where its parts lie. The Meadow of a Small World reaches eleven columns further to each side, for the House Oaks.
        private Amount MeadowColumns => new Amount(meadow.Parts[0].X, meadow.Parts[meadow.Parts.Count - 1].Right);

        private LandArea Meadow => Array.Find(recipe.Areas, land => land.Ground == BlockKind.MeadowSoil);

        // A part's own column i, counted as it is drawn before it is mirrored.
        internal static int ColumnOf(MeadowPart part, int i) => part.Flipped ? part.Right - i : part.X + i;

        private void LayMeadowSurface(Chance chance)
        {
            meadow = recipe.IsSmall ? SmallLayouts.Draw(seed, attempt).Meadow : MeadowLayout.Draw(seed, attempt);
            if (belfryIsLeft)
                meadow = meadow.Mirrored();
            foreach (MeadowPart part in meadow.Parts)
            {
                int hill = part.Form == MeadowForm.RollingHill ? Pick(chance, recipe.HillHigh) : 0;
                for (int i = 0; i < part.Width; i++)
                    plan.Surface[ColumnOf(part, i)] = recipe.FlatRow + Rise(part, i, hill);
            }
        }

        // How far above the flat a column of a part is. Every part begins and ends at 0, so any order joins.
        private int Rise(MeadowPart part, int i, int hill)
        {
            int fromEnd = Math.Min(i, part.Width - 1 - i);
            if (part.Kind == MeadowKind.MillHill)
                return Math.Min(fromEnd, recipe.MillHigh);
            if (part.Kind == MeadowKind.Pond)
                return IsInTheBed(i) ? -BedDeep : 0;
            switch (part.Form)
            {
                case MeadowForm.RollingHill:
                    // Never more than one step up in a column, so a narrow hill is lower.
                    int ramp = (part.Width - 1) / 2;
                    return fromEnd * Math.Min(hill, ramp) / ramp;
                case MeadowForm.StreamHollow:
                    return IsSteppingStone(part, i) ? 1 - HollowDeep : -Math.Min(fromEnd, HollowDeep);
                case MeadowForm.FallenTrunk:
                    int across = i - (part.Width - DitchWide) / 2;
                    if (across < 0 || across >= DitchWide)
                        return 0;
                    // Half way down at each side.
                    return across == 0 || across == DitchWide - 1 ? -DitchDeep / 2 : -DitchDeep;
                case MeadowForm.Burrow:
                    return i < part.Width - BankFace ? Math.Min(i, BankHigh) : 0;
                default:
                    return 0;
            }
        }

        // On every third column of a stream's floor.
        private static bool IsSteppingStone(MeadowPart part, int i) =>
            i > HollowDeep && i < part.Width - 1 - HollowDeep && (i - HollowDeep) % 3 == 1;

        // What belongs to a form besides its line: the trunk over its ditch, the ledge of a bank, stepping stones.
        private void StampMeadow()
        {
            foreach (MeadowPart part in meadow.Parts)
                for (int i = 0; i < part.Width; i++)
                {
                    int x = ColumnOf(part, i);
                    if (part.Form == MeadowForm.FallenTrunk && plan.Surface[x] < recipe.FlatRow)
                        LayPlatform(new Area(x, recipe.FlatRow, 1, 1));
                    if (part.Form == MeadowForm.Burrow && i == part.Width - BankFace)
                        LayPlatform(new Area(x, recipe.FlatRow + BankHigh - 1, 1, 1));
                    if (part.Form == MeadowForm.StreamHollow && IsSteppingStone(part, i))
                        Change(new Spot(x, plan.Surface[x]), BlockKind.Stone);
                }
        }

        private void StrewStonePatches(Chance chance)
        {
            LandArea land = Meadow;
            for (int left = Pick(chance, recipe.StonePatches); left > 0; left--)
            {
                int width = Pick(chance, recipe.StonePatchWidth), height = Pick(chance, recipe.StonePatchHeight);
                int x = chance.Range(MeadowColumns.Least, MeadowColumns.Most - width + 1);
                int y = chance.Range(land.Down, recipe.FlatRow - 1);
                foreach (Spot spot in SpotsOf(new Area(x, y, width, height)))
                    // Never the top Block, where the grass is.
                    if (world[spot].Kind == land.Ground && spot.Y < plan.Surface[spot.X] && !IsReserved(spot))
                        Change(spot, BlockKind.Stone);
            }
        }

        // The flat runs of the Meadow, away from the start and from everything built, and those of the side lands under open
        // sky: room for Mobs. A boss's ground is one like any other until the boss comes.
        private void FindMobStretches()
        {
            FindMobStretches(MeadowColumns, x => Math.Abs(x - recipe.StartColumn) >= recipe.MobStretchFromStart
                && !built.Exists(area => area.HasColumn(x)));
            foreach (SideLayout side in sides)
                FindMobStretches(new Amount(side.Parts[0].X, side.Parts[side.Parts.Count - 1].Right), x => !isCovered[x]
                    && !side.Shafts.Any(shaft => x >= shaft && x < shaft + recipe.ShaftWidth));
            if (plan.MobStretches.Count < recipe.MobStretches)
                throw new NoRoom("a flat stretch for Mobs");
        }

        // A long run holds several stretches.
        private void FindMobStretches(Amount columns, Func<int, bool> Fits)
        {
            for (int x = columns.Least; x <= columns.Most; x++)
            {
                if (!Fits(x))
                    continue;
                int right = x;
                while (right < columns.Most && Fits(right + 1) && plan.Surface[right + 1] == plan.Surface[x])
                    right++;
                int length = right - x + 1, many = length / recipe.MobStretchWidth.Least;
                for (int i = 0; i < many; i++)
                {
                    int from = x + length * i / many, width = x + length * (i + 1) / many - from;
                    plan.MobStretches.Add(new Area(from, plan.Surface[x], Math.Min(width, recipe.MobStretchWidth.Most), 1));
                }
                x = right;
            }
        }
    }
}
