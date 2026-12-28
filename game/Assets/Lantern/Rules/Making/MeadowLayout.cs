using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>What one part of the Long Meadow is.</summary>
    public enum MeadowKind
    {
        /// <summary>Level, and too narrow for a form.</summary>
        Grass,
        /// <summary>A drawn stretch: its Form says which.</summary>
        Stretch,
        Pond, StallPlot, CrookedHouse, MillHill, DarkWood,
        WayDown, Start, Belfry
    }

    /// <summary>What a drawn stretch is shaped as.</summary>
    public enum MeadowForm
    {
        None, FlatGreen, RollingHill, OakGrove, StreamHollow, Burrow, FallenTrunk, CottageGarden
    }

    /// <summary>One piece, stretch or fixed place, with its columns.</summary>
    public readonly struct MeadowPart
    {
        public readonly MeadowKind Kind;
        public readonly MeadowForm Form;
        public readonly int X, Width;
        /// <summary>Of a way down: the leftmost column of its shaft.</summary>
        public readonly int? ShaftX;
        /// <summary>Its drawing is the mirrored one.</summary>
        public readonly bool Flipped;

        public MeadowPart(MeadowKind kind, int x, int width, MeadowForm form = MeadowForm.None, int? shaftX = null,
            bool flipped = false)
        {
            Kind = kind;
            X = x;
            Width = width;
            Form = form;
            ShaftX = shaftX;
            Flipped = flipped;
        }

        /// <summary>Its last column.</summary>
        public int Right => X + Width - 1;

        public override string ToString() =>
            $"{(Kind == MeadowKind.Stretch ? Form.ToString() : Kind.ToString())} {X}..{Right}"
            + (ShaftX == null ? "" : $" shaft {ShaftX}") + (Flipped ? " flipped" : "");
    }

    /// <summary>
    /// Which pieces and stretches the Long Meadow of one seed has, and in which columns: slice 1 of
    /// docs/sandbox/ticket-meadow.md. No Blocks yet. The columns are for the Belfry to the right; the World maker
    /// takes Mirrored for the other side.
    /// </summary>
    public sealed class MeadowLayout
    {
        // The number of its row of random numbers, as a step of the World maker has one.
        private const int Step = 40;

        private const int WorldWidth = 800, ShaftWidth = 4;
        private const int StretchLeast = 12, GroveLeast = 20;

        // The fixed places, from west to east: docs/sandbox/ticket-meadow.md, The layout.
        private const int WestFrom = 208, BetweenFrom = 344, NearFrom = 360, StartFrom = 380, MiddleFrom = 420,
            BelfryFrom = 486, FarFrom = 526, EastFrom = 532, End = 592;

        // The west way down is 8 wide, its shaft in the middle, and the shaft is in columns 258 to 303.
        private const int WayWidth = 8, WayLeast = 256, WayMost = 298;

        // The pond begins here or further west, when it is west of the start: then it ends 80 or more from it.
        private const int PondMost = 261;

        private const int West = 0, Middle = 1, East = 2;
        private static readonly int[] AreaFrom = { WestFrom, MiddleFrom, EastFrom };
        private static readonly int[] AreaEnd = { BetweenFrom, BelfryFrom, End };

        private static readonly MeadowKind[] Pieces =
            { MeadowKind.Pond, MeadowKind.StallPlot, MeadowKind.CrookedHouse, MeadowKind.MillHill, MeadowKind.DarkWood };

        private static readonly MeadowForm[] Fillers =
        {
            MeadowForm.FlatGreen, MeadowForm.RollingHill, MeadowForm.StreamHollow, MeadowForm.Burrow,
            MeadowForm.FallenTrunk, MeadowForm.OakGrove
        };

        private static int WidthOf(MeadowKind kind) =>
            kind == MeadowKind.Pond ? 60
            : kind == MeadowKind.StallPlot ? 34
            : kind == MeadowKind.CrookedHouse ? 28
            : kind == MeadowKind.WayDown ? WayWidth
            : 30;

        // Which pieces stand in which area, in which order.
        private sealed class Arrangement
        {
            public readonly MeadowKind[][] Areas;
            /// <summary>The same for all orders of the same pieces in the same areas.</summary>
            public readonly string Sharing;
            private int[] plans;

            public Arrangement(MeadowKind[][] areas)
            {
                Areas = areas;
                Sharing = string.Join("|", areas.Select(area => string.Join(",", area.OrderBy(piece => piece))));
            }

            /// <summary>Every way to place the way down, the grove and the cottages that fits.</summary>
            public int[] Plans => plans ?? (plans = AllPlans(this).ToArray());
        }

        // Sharing by sharing, the layouts of each. Made once.
        private static readonly Lazy<Arrangement[][]> Sharings = new Lazy<Arrangement[][]>(() => Arrangements()
            .Where(one => AllPlans(one).Any())
            .GroupBy(one => one.Sharing)
            .Select(group => group.ToArray())
            .ToArray());

        public IReadOnlyList<MeadowPart> Parts { get; }

        private readonly int worldWidth;

        internal MeadowLayout(IReadOnlyList<MeadowPart> parts, int width = WorldWidth)
        {
            Parts = parts;
            worldWidth = width;
        }

        /// <summary>The same seed and attempt give the same Meadow on every PC.</summary>
        public static MeadowLayout Draw(ulong seed, int attempt = 0)
        {
            var chance = new Chance(seed, attempt, Step);
            // The sharing first, then the order, so that rare sharings are not rare to players.
            Arrangement[] orders = Sharings.Value[chance.Range(0, Sharings.Value.Length - 1)];
            Arrangement arrangement = orders[chance.Range(0, orders.Length - 1)];
            var plan = new Plan(arrangement, arrangement.Plans[chance.Range(0, arrangement.Plans.Length - 1)]);
            return new MeadowLayout(Lay(chance, arrangement, plan));
        }

        /// <summary>The whole Meadow the other way round, for a World with its Belfry to the left.</summary>
        public MeadowLayout Mirrored() => new MeadowLayout(Parts.Reverse()
            .Select(part => new MeadowPart(part.Kind, worldWidth - part.X - part.Width, part.Width, part.Form,
                worldWidth - part.ShaftX - ShaftWidth, !part.Flipped))
            .ToArray(), worldWidth);

        private static IEnumerable<Arrangement> Arrangements()
        {
            for (int code = 0; code < 243; code++)
            {
                var areas = new[] { new List<MeadowKind>(), new List<MeadowKind>(), new List<MeadowKind>() };
                for (int i = 0, rest = code; i < Pieces.Length; i++, rest /= 3)
                    areas[rest % 3].Add(Pieces[i]);
                // Neither the pond nor the dark wood stands between the start and the Belfry.
                if (areas[Middle].Contains(MeadowKind.Pond) || areas[Middle].Contains(MeadowKind.DarkWood))
                    continue;
                foreach (MeadowKind[] west in Orders(areas[West]))
                    foreach (MeadowKind[] middle in Orders(areas[Middle]))
                    {
                        // There the stall plot is only the last, beside the Belfry.
                        if (middle.Contains(MeadowKind.StallPlot) && middle.Last() != MeadowKind.StallPlot)
                            continue;
                        foreach (MeadowKind[] east in Orders(areas[East]))
                            yield return new Arrangement(new[] { west, middle, east });
                    }
            }
        }

        private static IEnumerable<MeadowKind[]> Orders(List<MeadowKind> pieces)
        {
            if (pieces.Count == 0)
            {
                yield return new MeadowKind[0];
                yield break;
            }
            foreach (MeadowKind first in pieces)
                foreach (MeadowKind[] rest in Orders(pieces.Where(piece => piece != first).ToList()))
                    yield return rest.Prepend(first).ToArray();
        }

        // What the gaps of one layout must hold at the least, and what is left over. The gaps are the columns before,
        // between and after the things of each area, numbered west to east over all three; in the west the way down is
        // one of the things. The last number after them is the fixed stretch between the west area and the way down.
        private sealed class Plan
        {
            public readonly int WayAt, Grove, Fixed;
            public readonly int[] Cottages, Need;
            public readonly MeadowKind[][] Things;
            public readonly int[] FirstGap = new int[3], Extra = new int[3];
            /// <summary>So much of the west's extra stands before the way down, at least and at most.</summary>
            public readonly int WayLow, WayHigh;
            /// <summary>Where the pond is among the west's things, or -1; and how much extra it may have before it.</summary>
            public readonly int PondAt = -1, PondRoom;
            /// <summary>The stall plot is between the start and the Belfry: it touches the Belfry, with no gap after it.</summary>
            public readonly bool StallBesideBelfry;
            public readonly bool Fits;

            public Plan(Arrangement arrangement, int code)
            {
                WayAt = code & 15;
                Grove = code >> 4 & 15;
                Cottages = new[] { code >> 8 & 15, code >> 12 & 15, code >> 16 & 15 };

                var west = arrangement.Areas[West].ToList();
                west.Insert(WayAt, MeadowKind.WayDown);
                Things = new[] { west.ToArray(), arrangement.Areas[Middle], arrangement.Areas[East] };
                int gaps = 0;
                for (int area = 0; area < 3; area++)
                {
                    FirstGap[area] = gaps;
                    gaps += Things[area].Length + 1;
                }
                Fixed = gaps;

                Need = new int[gaps];
                for (int gap = 0; gap < gaps; gap++)
                    Need[gap] = Least(CottagesIn(gap), Grove == gap);
                Fits = true;
                for (int area = 0; area < 3; area++)
                {
                    Extra[area] = AreaEnd[area] - AreaFrom[area] - Things[area].Sum(WidthOf)
                        - Need.Skip(FirstGap[area]).Take(Things[area].Length + 1).Sum();
                    Fits &= Extra[area] >= 0;
                }
                // The fixed stretch holds one cottage at the most, and then the gap before it none.
                int inFixed = CottagesIn(Fixed);
                Fits &= inFixed == 0 || inFixed == 1 && CottagesIn(FirstGap[Middle] - 1) == 0;
                StallBesideBelfry = arrangement.Areas[Middle].LastOrDefault() == MeadowKind.StallPlot;
                Fits &= !StallBesideBelfry || Need[FirstGap[East] - 1] == 0;

                // Where the things stand with no extra before them.
                int At(int thing) => WestFrom + west.Take(thing).Sum(WidthOf) + Need.Take(thing + 1).Sum();
                WayLow = Math.Max(0, WayLeast - At(WayAt));
                WayHigh = Math.Min(Extra[West], WayMost - At(WayAt));
                PondAt = west.IndexOf(MeadowKind.Pond);
                if (PondAt >= 0)
                {
                    PondRoom = PondMost - At(PondAt);
                    Fits &= PondRoom >= 0;
                    // East of the way down, its extra is that of the way and more.
                    if (PondAt > WayAt)
                        WayHigh = Math.Min(WayHigh, PondRoom);
                }
                Fits &= WayLow <= WayHigh;
            }

            public int CottagesIn(int gap) => Cottages.Count(cottage => cottage == gap);

            // Cottages side by side need another stretch between them.
            private static int Least(int cottages, bool grove) =>
                grove
                    ? GroveLeast + (cottages == 3 ? 4 : cottages) * StretchLeast
                    : cottages == 0 ? 0 : (2 * cottages - 1) * StretchLeast;
        }

        private static IEnumerable<int> AllPlans(Arrangement arrangement)
        {
            int westThings = arrangement.Areas[West].Length + 1;
            int gaps = westThings + 1 + arrangement.Areas[Middle].Length + 1 + arrangement.Areas[East].Length + 1;
            for (int way = 0; way < westThings; way++)
                for (int grove = 0; grove < gaps; grove++)
                    // The three cottages by where they stand, the fixed stretch being the last number.
                    for (int a = 0; a <= gaps; a++)
                        for (int b = a; b <= gaps; b++)
                            for (int c = b; c <= gaps; c++)
                            {
                                int code = way | grove << 4 | a << 8 | b << 12 | c << 16;
                                if (new Plan(arrangement, code).Fits)
                                    yield return code;
                            }
        }

        // A stretch whose form is still open has None.
        private static List<MeadowPart> Lay(Chance chance, Arrangement arrangement, Plan plan)
        {
            var parts = new List<MeadowPart>();
            bool Flip() => chance.OneIn(2);

            for (int area = 0; area < 3; area++)
            {
                if (area == Middle)
                {
                    parts.Add(new MeadowPart(MeadowKind.Stretch, BetweenFrom, NearFrom - BetweenFrom,
                        plan.CottagesIn(plan.Fixed) > 0 ? MeadowForm.CottageGarden : MeadowForm.None, flipped: Flip()));
                    parts.Add(new MeadowPart(MeadowKind.WayDown, NearFrom, StartFrom - NearFrom,
                        shaftX: chance.Range(NearFrom, StartFrom - ShaftWidth)));
                    parts.Add(new MeadowPart(MeadowKind.Start, StartFrom, MiddleFrom - StartFrom));
                }
                if (area == East)
                {
                    parts.Add(new MeadowPart(MeadowKind.Belfry, BelfryFrom, FarFrom - BelfryFrom));
                    parts.Add(new MeadowPart(MeadowKind.WayDown, FarFrom, EastFrom - FarFrom, shaftX: FarFrom + 1));
                }

                int[] extra = area == West ? WestExtra(chance, plan)
                    : area == Middle && plan.StallBesideBelfry
                        ? Spread(chance, plan.Extra[area], plan.Things[area].Length).Append(0).ToArray()
                        : Spread(chance, plan.Extra[area], plan.Things[area].Length + 1);
                int x = AreaFrom[area];
                for (int i = 0; i <= plan.Things[area].Length; i++)
                {
                    int gap = plan.FirstGap[area] + i;
                    x = Fill(chance, parts, x, plan.Need[gap] + extra[i], plan.CottagesIn(gap), plan.Grove == gap);
                    if (i == plan.Things[area].Length)
                        break;
                    MeadowKind kind = plan.Things[area][i];
                    parts.Add(kind == MeadowKind.WayDown
                        ? new MeadowPart(kind, x, WayWidth, shaftX: x + (WayWidth - ShaftWidth) / 2)
                        : new MeadowPart(kind, x, WidthOf(kind), flipped: Flip()));
                    x += WidthOf(kind);
                }
            }
            ChooseForms(chance, parts);
            return parts;
        }

        // The west's extra, gap by gap, so that the way down and the pond are where they may be.
        private static int[] WestExtra(Chance chance, Plan plan)
        {
            int gaps = plan.Things[West].Length + 1, all = plan.Extra[West], way = plan.WayAt, pond = plan.PondAt;
            int beforeWay = chance.Range(plan.WayLow, plan.WayHigh);
            var extra = new List<int>();
            if (pond >= 0 && pond < way)
            {
                int beforePond = chance.Range(0, Math.Min(plan.PondRoom, beforeWay));
                extra.AddRange(Spread(chance, beforePond, pond + 1));
                extra.AddRange(Spread(chance, beforeWay - beforePond, way - pond));
                extra.AddRange(Spread(chance, all - beforeWay, gaps - way - 1));
            }
            else
            {
                extra.AddRange(Spread(chance, beforeWay, way + 1));
                if (pond > way)
                {
                    int between = chance.Range(0, Math.Min(plan.PondRoom, all) - beforeWay);
                    extra.AddRange(Spread(chance, between, pond - way));
                    extra.AddRange(Spread(chance, all - beforeWay - between, gaps - pond - 1));
                }
                else
                    extra.AddRange(Spread(chance, all - beforeWay, gaps - way - 1));
            }
            return extra.ToArray();
        }

        // So many whole numbers that make the total together, each cut of it as likely as another.
        private static int[] Spread(Chance chance, int total, int count)
        {
            var cuts = new int[count + 1];
            for (int i = 1; i < count; i++)
                cuts[i] = chance.Range(0, total);
            cuts[count] = total;
            Array.Sort(cuts);
            return Enumerable.Range(0, count).Select(i => cuts[i + 1] - cuts[i]).ToArray();
        }

        // Cuts one gap into stretches, or leaves it grass. Returns the column after it.
        private static int Fill(Chance chance, List<MeadowPart> parts, int x, int width, int cottages, bool grove)
        {
            // None stands for a stretch of any form.
            var forms = new List<MeadowForm>();
            for (int i = 0; i < cottages; i++)
            {
                // The grove parts the first two cottages; any other stretch parts the rest.
                if (i > 0)
                    forms.Add(grove && i == 1 ? MeadowForm.OakGrove : MeadowForm.None);
                forms.Add(MeadowForm.CottageGarden);
            }
            if (grove && cottages < 2)
                forms.Insert(chance.Range(0, forms.Count), MeadowForm.OakGrove);

            int LeastOf(MeadowForm form) => form == MeadowForm.OakGrove ? GroveLeast : StretchLeast;
            int slack = width - forms.Sum(LeastOf);
            if (forms.Count == 0 && width < StretchLeast)
            {
                if (width > 0)
                    parts.Add(new MeadowPart(MeadowKind.Grass, x, width));
                return x + width;
            }
            for (int more = chance.Range(forms.Count == 0 ? 1 : 0, slack / StretchLeast); more > 0; more--)
            {
                forms.Insert(chance.Range(0, forms.Count), MeadowForm.None);
                slack -= StretchLeast;
            }
            int[] wider = Spread(chance, slack, forms.Count);
            for (int i = 0; i < forms.Count; i++)
            {
                int wide = LeastOf(forms[i]) + wider[i];
                parts.Add(new MeadowPart(MeadowKind.Stretch, x, wide, forms[i], flipped: chance.OneIn(2)));
                x += wide;
            }
            return x;
        }

        // Every open stretch gets a form that neither neighbour has.
        private static void ChooseForms(Chance chance, List<MeadowPart> parts)
        {
            // None for what is no stretch. Grass is a whole gap, so it never lies between two stretches.
            MeadowForm FormAt(int i) => i >= 0 && i < parts.Count ? parts[i].Form : MeadowForm.None;

            for (int i = 0; i < parts.Count; i++)
            {
                MeadowPart part = parts[i];
                if (part.Kind != MeadowKind.Stretch || part.Form != MeadowForm.None)
                    continue;
                MeadowForm left = FormAt(i - 1), right = FormAt(i + 1);
                List<MeadowForm> may = Fillers
                    .Where(form => form != left && form != right && (form != MeadowForm.OakGrove || part.Width >= GroveLeast))
                    .ToList();
                parts[i] = new MeadowPart(part.Kind, part.X, part.Width, may[chance.Range(0, may.Count - 1)],
                    flipped: part.Flipped);
            }
        }
    }
}
