using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>The three drawn lands of a Small World, in World columns, from west to east.</summary>
    public sealed class SmallLayouts
    {
        // From the columns of the 800 x 240 World. Only the dark wood grows, by 20 columns.
        private const int ToTheMeadow = 485, BehindTheWood = 505, ToTheWhitewood = 482, ToTheDunes = 508;

        public MeadowLayout Meadow { get; }
        public IReadOnlyList<SideLayout> Sides { get; }

        private SmallLayouts(MeadowLayout meadow, IReadOnlyList<SideLayout> sides)
        {
            Meadow = meadow;
            Sides = sides;
        }

        /// <summary>Use the same attempt as the Plan, and face the same way.</summary>
        public static SmallLayouts Of(ulong seed, int attempt, SmallPlan plan)
        {
            SmallLayouts drawn = Draw(seed, attempt);
            return plan.Mirrored
                ? new SmallLayouts(drawn.Meadow.Mirrored(), drawn.Sides.Reverse().Select(side => side.Mirrored(SmallPlaces.Width)).ToArray())
                : drawn;
        }

        /// <summary>
        /// The drawn lands of a World that the World maker made, in its own columns, and the row of its level ground: of one of
        /// 800 and of a Small one. Null for every other.
        /// </summary>
        internal static (SmallLayouts Lands, int FlatRow)? In(World world, WorldPlan plan)
        {
            if (plan?.Small != null)
                return (Of(plan.Seed, plan.Attempt, plan.Small), SmallPlaces.FlatRow);
            if (plan == null || world.Width != WorldRecipe.Larger.Width)
                return null;
            // There only the Meadow turns with the Belfry.
            MeadowLayout meadow = MeadowLayout.Draw(plan.Seed, plan.Attempt);
            return (new SmallLayouts(plan.Belfry.X < plan.Start.X ? meadow.Mirrored() : meadow, SideLayout.Draw(plan.Seed, plan.Attempt)), WorldRecipe.Larger.FlatRow);
        }

        /// <summary>The one part of this kind in the two side lands.</summary>
        internal SidePart SideOf(SideKind kind) => Sides.SelectMany(side => side.Parts).Single(part => part.Kind == kind);

        // The Plan itself starts with these, before turning the whole World round.
        internal static SmallLayouts Draw(ulong seed, int attempt)
        {
            var parts = new List<MeadowPart>();
            int move = ToTheMeadow;
            foreach (MeadowPart part in MeadowLayout.Draw(seed, attempt).Parts)
            {
                bool wood = part.Kind == MeadowKind.DarkWood;
                parts.Add(new MeadowPart(part.Kind, part.X + move, wood ? 50 : part.Width, part.Form, part.ShaftX + move, part.Flipped));
                if (wood)
                    move = BehindTheWood;
            }
            var sides = SideLayout.Draw(seed, attempt).Select(MoveSide).OrderBy(side => side.IsEast).ToArray();
            return new SmallLayouts(new MeadowLayout(parts, SmallPlaces.Width), sides);
        }

        private static SideLayout MoveSide(SideLayout side)
        {
            bool east = side.Land == SideLand.SingingDunes;
            if (side.IsEast != east)
                side = side.Mirrored();
            int move = east ? ToTheDunes : ToTheWhitewood;
            return new SideLayout(side.Land, east,
                side.Parts.Select(part => new SidePart(part.Kind, part.X + move, part.Width, part.Form, part.Flipped)).ToArray(),
                side.Shafts.Select(x => x + move).ToArray());
        }
    }
}
