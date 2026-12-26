using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// The colours and shapes of the plain Blocks, back walls and objects, read from the Art Director's sheet
    /// (docs/design-system/plain-blocks.json; the game's copy is Resources/PlainBlocks.json). The code holds none of its
    /// own. Paint, sickness and switched-off Blocks have no look there.
    /// </summary>
    public sealed class PlainLook
    {
        internal sealed class BlockLook
        {
            public uint Fill, Top, Bottom, Band;
            public float BandHeight;
            // IsGrass: the top edge is grass, and is there only where grass grows.
            public bool IsBroken, IsGrass, HasEdgeLine;
            public LookShape[] Marks;
        }

        internal sealed class WallLook
        {
            public uint Fill;
            // Over the fill, in one Spot.
            public LookShape[] Seams;
        }

        internal sealed class BoardLook
        {
            public float Height;
            public bool HasEdgeLine;
            public LookShape[] Beam, AtTheLeftEnd, AtTheRightEnd;
        }

        internal sealed class ObjectLook
        {
            public float Height;
            public bool IsBehind;
            // The outline first, if it has one, then the object. Empty for what nobody sees.
            public LookShape[] Shapes;
        }

        internal uint Ink { get; private set; }
        public uint DeepInk { get; private set; }
        internal uint Crack { get; private set; }
        internal float InkWidth { get; private set; }
        internal float TopWidth { get; private set; }
        internal float BottomWidth { get; private set; }
        internal float CrackWidth { get; private set; }
        internal (float From, float To)[] Broken { get; private set; }
        internal BoardLook Board { get; private set; }

        private readonly Dictionary<BlockKind, BlockLook> blocks = new Dictionary<BlockKind, BlockLook>();
        private readonly Dictionary<WallKind, WallLook> walls = new Dictionary<WallKind, WallLook>();
        private readonly Dictionary<ObjectKind, ObjectLook> objects = new Dictionary<ObjectKind, ObjectLook>();
        private BlockLook otherBlock;
        private WallLook otherWall;

        private PlainLook() { }

        /// <summary>Whether the sheet draws it itself, and no stand-in.</summary>
        public bool Knows(BlockKind kind) => blocks.ContainsKey(kind);

        public bool Knows(WallKind kind) => walls.ContainsKey(kind);
        public bool Knows(ObjectKind kind) => objects.ContainsKey(kind);

        internal BlockLook Of(BlockKind kind) => blocks.TryGetValue(kind, out BlockLook look) ? look : otherBlock;
        internal WallLook Of(WallKind kind) => walls.TryGetValue(kind, out WallLook look) ? look : otherWall;

        /// <summary>Null: the sheet has no drawing of it, and nothing is shown.</summary>
        internal ObjectLook Of(ObjectKind kind) => objects.TryGetValue(kind, out ObjectLook look) ? look : null;

        /// <summary>Throws FormatException if it is not such a sheet.</summary>
        public static PlainLook Read(string text)
        {
            Dictionary<string, object> sheet = Members(Json.Read(text ?? throw new ArgumentNullException(nameof(text))), "the sheet");
            var look = new PlainLook { Ink = ColourOf(sheet, "ink") };
            look.DeepInk = Has(sheet, "deepInk") ? ColourOf(sheet, "deepInk") : look.Ink;

            Dictionary<string, object> lines = Members(sheet, "lines");
            look.InkWidth = Number(lines, "ink");
            look.TopWidth = Number(lines, "top");
            look.BottomWidth = Number(lines, "bottom");
            look.CrackWidth = Number(lines, "crack");
            float outline = Number(lines, "outline"), outlineTriangle = Number(lines, "outlineTriangle");

            Dictionary<string, object> crack = Members(sheet, "crack");
            look.Crack = ColourOf(crack, "color") & 0xFFFFFF00u | (uint)Math.Clamp((int)(Number(crack, "alpha") * 255), 0, 255);
            look.Broken = Items(sheet, "broken").Select(one => Numbers(one, 2)).Select(one => (one[0], one[1])).ToArray();

            foreach (KeyValuePair<string, object> entry in Members(sheet, "blocks"))
                if (Enum.TryParse(entry.Key, out BlockKind kind) && kind != BlockKind.None)
                    look.blocks[kind] = BlockOf(Members(entry.Value, entry.Key));
            foreach (KeyValuePair<string, object> entry in Members(sheet, "walls"))
                if (Enum.TryParse(entry.Key, out WallKind kind) && kind != WallKind.None)
                    look.walls[kind] = WallOf(Members(entry.Value, entry.Key));
            // A name that is no ObjectKind, as of a trap, is for somebody else.
            foreach (KeyValuePair<string, object> entry in Members(sheet, "objects"))
                if (Enum.TryParse(entry.Key, out ObjectKind kind) && kind != ObjectKind.None)
                    look.objects[kind] = ObjectOf(Members(entry.Value, entry.Key), look.Ink, outline, outlineTriangle);
            look.Board = BoardOf(Members(Members(sheet, "shapes"), "Platform"));

            Dictionary<string, object> standIn = Members(sheet, "standIn");
            if (!Enum.TryParse(Word(standIn, "block"), out BlockKind block) || !look.blocks.TryGetValue(block, out look.otherBlock)
                || !Enum.TryParse(Word(standIn, "wall"), out WallKind wall) || !look.walls.TryGetValue(wall, out look.otherWall))
                throw new FormatException("A stand-in is not in the sheet itself.");
            return look;
        }

        private static BlockLook BlockOf(Dictionary<string, object> entry)
        {
            var look = new BlockLook
            {
                Fill = ColourOf(entry, "fill"), Top = ColourOf(entry, "top"), Bottom = ColourOf(entry, "bottom"),
                IsBroken = Word(entry, "topStyle") == "broken", IsGrass = Word(entry, "topStyle") == "grass", HasEdgeLine = Truth(entry, "edgeLine"),
                Marks = Has(entry, "marks") ? Items(entry, "marks").Select(Shape).ToArray() : Array.Empty<LookShape>()
            };
            if (Has(entry, "surfaceBand"))
            {
                Dictionary<string, object> band = Members(entry, "surfaceBand");
                look.Band = ColourOf(band, "color");
                look.BandHeight = Number(band, "height");
            }
            return look;
        }

        private static WallLook WallOf(Dictionary<string, object> entry)
        {
            var look = new WallLook { Fill = ColourOf(entry, "fill"), Seams = Array.Empty<LookShape>() };
            if (Has(entry, "seams"))
            {
                uint seam = ColourOf(entry, "seam");
                look.Seams = Items(entry, "seams").Select(one => Numbers(one, 4))
                    .Select(one => LookShape.Box(one[0], one[1], one[0] + one[2], one[1] + one[3], seam)).ToArray();
            }
            return look;
        }

        private static BoardLook BoardOf(Dictionary<string, object> entry) => new BoardLook
        {
            Height = Number(entry, "height"),
            HasEdgeLine = Truth(entry, "edgeLine"),
            Beam = Items(entry, "shapes").Select(Shape).ToArray(),
            AtTheLeftEnd = new[] { Shape(Get(entry, "leftBracket")) },
            AtTheRightEnd = new[] { Shape(Get(entry, "rightBracket")) }
        };

        private static ObjectLook ObjectOf(Dictionary<string, object> entry, uint ink, float outline, float outlineTriangle)
        {
            if (!Truth(entry, "visibleInPlay"))
                return new ObjectLook { Shapes = Array.Empty<LookShape>() };
            List<object> parts = Items(entry, "shapes");
            var shapes = new List<LookShape>();
            if (Has(entry, "edgeLine") && Truth(entry, "edgeLine"))
                shapes.AddRange(parts.Select(part => Shape(part, ink, outline, outline * outlineTriangle)));
            shapes.AddRange(parts.Select(Shape));
            return new ObjectLook
            {
                Height = Number(entry, "height"), IsBehind = Has(entry, "behind") && Truth(entry, "behind"),
                Shapes = shapes.ToArray()
            };
        }

        private static LookShape Shape(object part) => Shape(part, 0, 0, 0);

        // A part of a drawing: a rect, a tri or a line. With an outline width, its backing in that ink instead.
        private static LookShape Shape(object part, uint ink, float outline, float outlineTriangle)
        {
            Dictionary<string, object> entry = Members(part, "a shape");
            bool isBacking = outline > 0;
            uint colour = isBacking ? ink : ColourOf(entry, "color");
            bool glows = !isBacking && Has(entry, "selfLit") && Truth(entry, "selfLit");
            switch (Word(entry, "kind"))
            {
                case "rect":
                    float x = Number(entry, "x"), y = Number(entry, "y");
                    return LookShape.Box(x - outline, y - outline, x + Number(entry, "w") + outline, y + Number(entry, "h") + outline,
                        colour, glows);
                case "tri":
                    List<object> points = Items(entry, "points");
                    if (points.Count != 3)
                        throw new FormatException("A tri has 3 points.");
                    (float X, float Y)[] at = points.Select(one => Numbers(one, 2)).Select(one => (one[0], one[1])).ToArray();
                    if (isBacking)
                    {
                        // Each corner further from the middle.
                        float middleX = at.Average(one => one.X), middleY = at.Average(one => one.Y);
                        at = at.Select(one =>
                        {
                            float awayX = one.X - middleX, awayY = one.Y - middleY;
                            float far = Math.Max(1e-6f, MathF.Sqrt(awayX * awayX + awayY * awayY));
                            return (one.X + awayX / far * outlineTriangle, one.Y + awayY / far * outlineTriangle);
                        }).ToArray();
                    }
                    return LookShape.Three(at[0], at[1], at[2], colour, glows);
                case "line":
                    float fromX = Number(entry, "x1"), fromY = Number(entry, "y1"), toX = Number(entry, "x2"), toY = Number(entry, "y2");
                    float length = MathF.Sqrt((toX - fromX) * (toX - fromX) + (toY - fromY) * (toY - fromY));
                    if (length <= 0)
                        throw new FormatException("A line has a length.");
                    float half = Number(entry, "w") / 2 + outline;
                    float sideX = -(toY - fromY) / length * half, sideY = (toX - fromX) / length * half;
                    return LookShape.Four((fromX + sideX, fromY + sideY), (toX + sideX, toY + sideY),
                        (toX - sideX, toY - sideY), (fromX - sideX, fromY - sideY), colour, glows);
                default:
                    throw new FormatException($"Nobody draws a \"{Word(entry, "kind")}\".");
            }
        }

        private static bool Has(Dictionary<string, object> entry, string name) => entry.TryGetValue(name, out object value) && value != null;

        private static object Get(Dictionary<string, object> entry, string name) => Has(entry, name)
            ? entry[name] : throw new FormatException($"\"{name}\" is missing.");

        private static Dictionary<string, object> Members(object value, string name) =>
            value as Dictionary<string, object> ?? throw new FormatException($"{name} is no object.");

        private static Dictionary<string, object> Members(Dictionary<string, object> entry, string name) => Members(Get(entry, name), name);

        private static List<object> Items(Dictionary<string, object> entry, string name) =>
            Get(entry, name) as List<object> ?? throw new FormatException($"\"{name}\" is no list.");

        private static string Word(Dictionary<string, object> entry, string name) =>
            Get(entry, name) as string ?? throw new FormatException($"\"{name}\" is no word.");

        private static bool Truth(Dictionary<string, object> entry, string name) =>
            Get(entry, name) is bool truth ? truth : throw new FormatException($"\"{name}\" is not true or false.");

        private static float Number(Dictionary<string, object> entry, string name) =>
            Get(entry, name) is double number ? (float)number : throw new FormatException($"\"{name}\" is no number.");

        private static float[] Numbers(object value, int count) =>
            value is List<object> list && list.Count == count && list.All(one => one is double)
                ? list.Select(one => (float)(double)one).ToArray()
                : throw new FormatException($"A list of {count} numbers was expected.");

        private static uint ColourOf(Dictionary<string, object> entry, string name)
        {
            string word = Word(entry, name);
            return word.Length == 7 && word[0] == '#'
                && uint.TryParse(word.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint colour)
                ? colour << 8 | 0xFF
                : throw new FormatException($"\"{word}\" is no colour.");
        }
    }
}
