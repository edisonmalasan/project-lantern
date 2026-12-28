using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>The two lands beside the Long Meadow.</summary>
    public enum SideLand
    {
        Whitewood, SingingDunes
    }

    /// <summary>What one part of a side land is: docs/sandbox/ticket-lands-places.md.</summary>
    public enum SideKind
    {
        // The Whitewood's.
        WhiteStair, FrozenFall, FrozenLake, FirWood,
        /// <summary>A drawn stretch: its Form says which.</summary>
        Stretch,
        // The Singing Dunes'.
        NeverbackRun, SandglassGround, LeaningTower, Ribs, StoneShelf
    }

    /// <summary>What the Whitewood's stretch is shaped as.</summary>
    public enum SideForm
    {
        None, SnowField, Drifts, Crevasse, Ruin, HareHollow
    }

    /// <summary>One piece of a side land, with its columns. It begins and ends level, at least two columns wide.</summary>
    public readonly struct SidePart
    {
        public readonly SideKind Kind;
        public readonly SideForm Form;
        public readonly int X, Width;
        /// <summary>Its drawing is the mirrored one.</summary>
        public readonly bool Flipped;

        public SidePart(SideKind kind, int x, int width, SideForm form = SideForm.None, bool flipped = false)
        {
            Kind = kind;
            X = x;
            Width = width;
            Form = form;
            Flipped = flipped;
        }

        /// <summary>Its last column.</summary>
        public int Right => X + Width - 1;

        public override string ToString() =>
            $"{(Kind == SideKind.Stretch ? Form.ToString() : Kind.ToString())} {X}..{Right}" + (Flipped ? " flipped" : "");
    }

    /// <summary>
    /// Which pieces the Whitewood and the Singing Dunes of one seed have, and in which columns: slice 1 of
    /// docs/sandbox/ticket-lands-places.md. No Blocks yet.
    /// </summary>
    public sealed class SideLayout
    {
        // The number of its row of random numbers, as a step of the World maker has one.
        private const int Step = 47;

        // On the west side. Between the World's edge and From is a cliff, and from End to the Meadow it is level.
        private const int From = 14, End = 200;
        private const int WorldWidth = 800, FirstSlot = 16, SlotWidth = 48, ShaftWidth = 4, ShaftsApart = 60;

        private static readonly SideKind[] WhitewoodPieces = { SideKind.WhiteStair, SideKind.FrozenFall, SideKind.FrozenLake, SideKind.FirWood };

        private static readonly SideKind[] DunesPieces =
            { SideKind.NeverbackRun, SideKind.SandglassGround, SideKind.LeaningTower, SideKind.Ribs, SideKind.StoneShelf };

        // From the World's edge: Neverback's run is the first or the second, and Old Sandglass is nearer to the Meadow.
        private static readonly SideKind[][] DunesOrders = Orders(DunesPieces).Where(order =>
            order[0] == SideKind.NeverbackRun || order[1] == SideKind.NeverbackRun && order[0] != SideKind.SandglassGround).ToArray();

        private static readonly SideKind[][] WhitewoodOrders = Orders(WhitewoodPieces).ToArray();

        public SideLand Land { get; }
        public bool IsEast { get; }
        /// <summary>From west to east.</summary>
        public IReadOnlyList<SidePart> Parts { get; }
        /// <summary>The leftmost column of the shaft of each of its two ways down.</summary>
        public IReadOnlyList<int> Shafts { get; }

        internal SideLayout(SideLand land, bool isEast, IReadOnlyList<SidePart> parts, IReadOnlyList<int> shafts)
        {
            Land = land;
            IsEast = isEast;
            Parts = parts;
            Shafts = shafts;
        }

        /// <summary>The west land, then the east one. The same seed and attempt give the same on every PC.</summary>
        public static IReadOnlyList<SideLayout> Draw(ulong seed, int attempt = 0)
        {
            var chance = new Chance(seed, attempt, Step);
            bool isWhitewoodEast = chance.OneIn(2);
            SideLayout whitewood = Lay(chance, SideLand.Whitewood, WhitewoodOrder(chance));
            SideLayout dunes = Lay(chance, SideLand.SingingDunes, DunesOrders[chance.Range(0, DunesOrders.Length - 1)]);
            return isWhitewoodEast ? new[] { dunes, whitewood.Mirrored() } : new[] { whitewood, dunes.Mirrored() };
        }

        public override string ToString() => $"{Land}: {string.Join(", ", Parts)}, shafts {string.Join(" ", Shafts)}";

        internal SideLayout Mirrored(int width = WorldWidth) => new SideLayout(Land, !IsEast,
            Parts.Reverse().Select(part => new SidePart(part.Kind, width - part.X - part.Width, part.Width, part.Form, !part.Flipped)).ToArray(),
            Shafts.Reverse().Select(shaft => width - shaft - ShaftWidth).ToArray());

        private static int WidthOf(SideKind kind) => kind switch
        {
            SideKind.WhiteStair => 36,
            SideKind.FrozenFall => 64,
            SideKind.FrozenLake => 36,
            SideKind.FirWood => 28,
            SideKind.Stretch => 22,
            SideKind.NeverbackRun => 72,
            SideKind.SandglassGround => 50,
            SideKind.LeaningTower => 24,
            SideKind.Ribs => 24,
            _ => 16
        };

        private static IReadOnlyList<SideKind> WhitewoodOrder(Chance chance)
        {
            List<SideKind> order = WhitewoodOrders[chance.Range(0, WhitewoodOrders.Length - 1)].ToList();
            order.Insert(chance.Range(0, order.Count), SideKind.Stretch);
            return order;
        }

        private static IEnumerable<SideKind[]> Orders(SideKind[] pieces)
        {
            if (pieces.Length == 0)
                return new[] { new SideKind[0] };
            return pieces.SelectMany(first => Orders(pieces.Where(piece => piece != first).ToArray())
                .Select(rest => rest.Prepend(first).ToArray()));
        }

        // As on the west side.
        private static SideLayout Lay(Chance chance, SideLand land, IReadOnlyList<SideKind> order)
        {
            var parts = new List<SidePart>();
            int x = From;
            foreach (SideKind kind in order)
            {
                SideForm form = kind == SideKind.Stretch ? (SideForm)chance.Range((int)SideForm.SnowField, (int)SideForm.HareHollow) : SideForm.None;
                parts.Add(new SidePart(kind, x, WidthOf(kind), form, chance.OneIn(2)));
                x += WidthOf(kind);
            }
            return new SideLayout(land, false, parts, ChooseShafts(chance, parts));
        }

        // Two joints, so far from each other that nobody walks a whole land for a way home. The outermost two always are.
        private static int[] ChooseShafts(Chance chance, List<SidePart> parts)
        {
            var may = new List<int>();
            for (int i = 1; i < parts.Count; i++)
            {
                // Two columns of each thing, but none of Neverback's run.
                int x = parts[i].X - (parts[i - 1].Kind == SideKind.NeverbackRun ? 0 : parts[i].Kind == SideKind.NeverbackRun ? ShaftWidth : ShaftWidth / 2);
                // All over one slot of chambers.
                if ((x - FirstSlot) / SlotWidth == (x + ShaftWidth - 1 - FirstSlot) / SlotWidth)
                    may.Add(x);
            }
            var pairs = new List<int[]>();
            foreach (int one in may)
                foreach (int other in may)
                    if (other - one >= ShaftsApart)
                        pairs.Add(new[] { one, other });
            return pairs[chance.Range(0, pairs.Count - 1)];
        }
    }
}
