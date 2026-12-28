using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// The fixed World of the first evening, read from its sheet (docs/sandbox/first-playtest-world.md, section 1). Its
    /// marks are the sheet's own, not WorldText's: K is a workbench here. No World maker made it, so it has no Plan.
    /// It is a World like any other: saved, opened and joined as they are.
    /// </summary>
    public static partial class FeelWorld
    {
        private const int Wide = 200, High = 100;
        // What the sheet says in words and draws nowhere. Every Spot up to the surface has a back wall of stone, but not
        // the swing gap, whose floor is the lowest row that sees the sky. The two rooms have walls that somebody built.
        private const int Surface = 50, Sky = 41;
        private static readonly Area gap = new Area(78, Sky, 14, Surface - Sky + 1);
        private static readonly Area[] rooms = { new Area(151, 51, 10, 5), new Area(165, 51, 10, 5) };

        /// <summary>A new one, as the sheet draws it.</summary>
        public static SavedWorld New(Guid id, string name) => Read(id, name, Text);

        /// <summary>
        /// The same from another text in the sheet's marks, which must be 200 by 100 too. Throws FormatException if it is
        /// no whole drawing.
        /// </summary>
        public static SavedWorld Read(Guid id, string name, string text)
        {
            string[] rows = Rows(text);
            var world = new World(Wide, High) { SkyFrom = Sky, LowestGround = Sky };
            for (int y = 0; y < High; y++)
                for (int x = 0; x < Wide; x++)
                    world[new Spot(x, y)] = BlockAt(rows[y][x], new Spot(x, y));
            CutSlopes(world);
            var saved = new SavedWorld(id, name, world);
            PutObjects(saved.Objects, rows);
            SetTraps(saved.Traps, rows);
            return saved;
        }

        private static void CutSlopes(World world)
        {
            var shapes = new BlockShape[Wide, High];
            for (int y = 0; y < High; y++)
                for (int x = 0; x < Wide; x++)
                {
                    var spot = new Spot(x, y);
                    Block block = world[spot];
                    shapes[x, y] = Slopes.IsNatural(block.Kind)
                        ? Slopes.ShapeAt(world, spot, cutFloors: true)
                        : block.Shape;
                }
            for (int y = 0; y < High; y++)
                for (int x = 0; x < Wide; x++)
                {
                    var spot = new Spot(x, y);
                    Block block = world[spot];
                    if (shapes[x, y] != block.Shape)
                        world[spot] = block.Shaped(shapes[x, y]);
                }
        }

        // The lowest row first, without its number.
        private static string[] Rows(string text)
        {
            string[] lines = (text ?? throw new ArgumentNullException(nameof(text))).Split('\n');
            if (lines.Length != High)
                throw new FormatException($"It has {lines.Length} rows and not {High}.");
            var rows = new string[High];
            for (int i = 0; i < High; i++)
            {
                int y = High - 1 - i;
                string line = lines[i].TrimEnd('\r'), number = $"{y:00}  ";
                if (line.Length != number.Length + Wide || !line.StartsWith(number, StringComparison.Ordinal))
                    throw new FormatException($"Row {y} is not its number and {Wide} marks.");
                rows[y] = line.Substring(number.Length);
            }
            return rows;
        }

        private static Block BlockAt(char mark, Spot spot)
        {
            WallKind wall = Array.Exists(rooms, room => room.Contains(spot)) ? WallKind.BuiltTimber
                : spot.Y <= Surface && !gap.Contains(spot) ? WallKind.Stone : WallKind.None;
            BlockKind kind = mark switch
            {
                'E' => BlockKind.Frame,
                '#' => BlockKind.Stone,
                'd' => BlockKind.MeadowSoil,
                'r' => BlockKind.Rubble,
                's' => BlockKind.Silt,
                'h' => BlockKind.HardStone,
                'v' => BlockKind.BrassOre,
                'i' => BlockKind.ColdIronOre,
                'w' => BlockKind.HouseTimber,
                '-' => BlockKind.Timber,
                // Air, and what stands or is stretched in it.
                _ when mark == '.' || mark == 'P' || mark == 't' || mark == ':' || ObjectAt(mark) != ObjectKind.None => BlockKind.None,
                _ => throw new FormatException($"Nobody knows the mark '{mark}' at {spot}.")
            };
            return new Block(kind, mark == '-' ? BlockShape.Platform : BlockShape.Full, wall);
        }

        private static ObjectKind ObjectAt(char mark) => mark switch
        {
            'S' => ObjectKind.Start,
            'L' => ObjectKind.Lamp,
            'o' => ObjectKind.Hook,
            'T' => ObjectKind.Tree,
            'D' => ObjectKind.Door,
            'A' => ObjectKind.Table,
            'C' => ObjectKind.Chair,
            'c' => ObjectKind.Chest,
            'K' => ObjectKind.Workbench,
            'B' => ObjectKind.Bed,
            _ => ObjectKind.None
        };

        private static void PutObjects(WorldObjects objects, string[] rows)
        {
            for (int y = 0; y < High; y++)
                for (int x = 0; x < Wide; x++)
                {
                    char mark = rows[y][x];
                    ObjectKind kind = ObjectAt(mark);
                    var corner = new Spot(x, y);
                    // The lowest Spot on the left of each comes first here, and takes the rest.
                    if (kind == ObjectKind.None || objects[corner] != null)
                        continue;
                    ObjectType type = ObjectType.Of(kind);
                    int height = type.Height;
                    if (kind == ObjectKind.Tree)
                        for (height = 1; y + height < High && rows[y + height][x] == mark; height++) { }
                    foreach (Spot spot in WorldObject.SpotsOf(corner, type.Width, height))
                        if (spot.X >= Wide || spot.Y >= High || rows[spot.Y][spot.X] != mark || objects[spot] != null)
                            throw new FormatException($"The {kind} at {corner} is not whole.");
                    // The maker of a World sets these. What only players put down is put down here as they do it, so that
                    // they can take it back, and so that the chest holds what they put in.
                    bool isOfTheWorld = kind == ObjectKind.Start || kind == ObjectKind.Lamp || kind == ObjectKind.Hook || kind == ObjectKind.Tree;
                    // Only a tree has a height of its own.
                    objects.Put(!isOfTheWorld ? new WorldObject(type.Item, corner)
                        : new WorldObject(kind, corner, kind == ObjectKind.Tree ? height : 1));
                }
        }

        // Upright threads, and organs that face right. An organ is tied to the thread, and there is no mark that could
        // say to which of two.
        private static void SetTraps(WorldTraps traps, string[] rows)
        {
            var organs = new List<Spot>();
            var strung = new HashSet<Spot>();
            int thread = 0;
            for (int y = 0; y < High; y++)
                for (int x = 0; x < Wide; x++)
                    if (rows[y][x] == 'P')
                        organs.Add(new Spot(x, y));
                    else if (rows[y][x] == 't' && !strung.Contains(new Spot(x, y)))
                    {
                        int top = y + 1;
                        while (top < High && rows[top][x] == ':')
                            top++;
                        if (top == y + 1 || top >= High || rows[top][x] != 't' || thread != 0)
                            throw new FormatException($"The thread at {new Spot(x, y)} is not one whole thread, or there is a second.");
                        thread = traps.AddThread(new Spot(x, y), new Spot(x, top));
                        for (int at = y; at <= top; at++)
                            strung.Add(new Spot(x, at));
                    }
            for (int y = 0; y < High; y++)
                for (int x = 0; x < Wide; x++)
                    if (rows[y][x] == ':' && !strung.Contains(new Spot(x, y)))
                        throw new FormatException($"Nothing holds the thread at {new Spot(x, y)}.");
            foreach (Spot organ in organs)
                traps.AddOrgan(organ, true, thread);
        }
    }
}
