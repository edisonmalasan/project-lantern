namespace Lantern.Rules
{
    /// <summary>
    /// The places of the Long Meadow that are drawn cell by cell, the highest row first: = frame, w house timber, - a
    /// platform of it, o hook, p pot, . air, ! only a picture and air to the rules. The sheets have the same drawings.
    /// </summary>
    internal static class MeadowDrawings
    {
        /// <summary>docs/sandbox/ticket-meadow.md. Its sails are only a picture.</summary>
        public static readonly string[] Mill =
        {
            "....wwwwww....",
            "...wwwwwwww...",
            "..w........w..",
            "..w........w..",
            "..w.p......w..",
            "..w------..w..",
            "..w........w..",
            "o.w........w.o",
            "..w..------w..",
            "..w........w..",
            "..w........w..",
            "..w------..w..",
            "..............",
            "........p.....",
        };

        /// <summary>docs/sandbox/ticket-meadow.md. Nothing in it is solid.</summary>
        public static readonly string[] DeadTree =
        {
            "!........!",
            ".!......!.",
            "o.!....!.o",
            "...!..!...",
            "....!!....",
            "----!!....",
            "....!!....",
            "....!!....",
            "....!!----",
            "....!!....",
            "....!!....",
            "----!!....",
            "....!!....",
            "....!!..p.",
        };

        /// <summary>docs/sandbox/first-world-maker.md, section 11. What stands in it belongs to the fight.</summary>
        public static readonly string[] CrookedHouse =
        {
            "====================",
            "====================",
            "==................==",
            "==................==",
            "==....o......o....==",
            "==................==",
            "==................==",
            "....................",
            "....................",
            "....................",
            "====================",
            "====================",
        };
    }
}
