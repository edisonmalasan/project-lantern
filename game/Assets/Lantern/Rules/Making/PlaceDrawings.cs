namespace Lantern.Rules
{
    // Written by `python tools/rules/side_drawings.py --code` from docs/sandbox/ticket-great-places.md, which says what
    // each letter is. Change the sheet, never this file.
    internal static class PlaceDrawings
    {
        public static readonly SideDrawing Hall = new SideDrawing(-1,
            "IIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIII",
            "IIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIII",
            "II...I.....I...I........I...I.....I...II",
            "II...I.....I...I........I...I.....I...II",
            "II.................!!.................II",
            "II.c..............!!!...............p.II",
            "II--------........!!!!........--------II",
            "II...............!!!!!................II",
            "II...............!!!!!!...............II",
            "........-------..!!!!!!..-------........",
            ".................!!!!!!.................",
            "............p...........................",
            "IIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIII",
            "IIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIII");

        public static readonly SideDrawing Tomb = new SideDrawing(-1,
            "uuuuuuuuuuuuuuuuUUUUUUUUUUUUUUUUUUUUUUUU",
            "uuuuuuuuuuuuuuuuUUUUUUUUUUUUUUUUUUUUUUUU",
            "uuuuuuuuuuuuuuuuUU...!..!........!....UU",
            "uuuuuuuuuuuuuuuuUU...!..!........!....UU",
            "uuuuuuuuuuuuuuuuUU...!..!........!....UU",
            "uuuuuuuuuuuu..........................UU",
            "uuuuuuuuuuuu...............!!!!.......UU",
            "uuuuuuuuuuuu........p.....UUUUUU..p.c.UU",
            "uuuuuuuuuuuu----UUUUUUUUUUUUUUUUUUUUUUUU",
            "uuuuuuuuuuuu....UUUUUUUUUUUUUUUUUUUUUUUU",
            "uuuuuuuuuuuu....uuuuuuuuuuuuuuuuuuuuuuuu",
            "............----........................",
            "........................................",
            "........................................",
            "uuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuu",
            "uuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuu");
    }
}
