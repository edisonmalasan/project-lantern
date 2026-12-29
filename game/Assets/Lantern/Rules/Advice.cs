using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// What Crumb tells of beside the way: docs/sandbox/ticket-ask-crumb.md, section 6. The numbers are sent: never change
    /// one, add new ones at the end. A boss gets one only together with his fight.
    /// </summary>
    public enum Rumour : byte
    {
        GreatUncleGulp = 1,
        NobodyHome = 2
    }

    /// <summary>
    /// Which of the places that Crumb speaks of are in this World. Crumb never sends anybody after what is not there: a
    /// line or a rumour whose place is missing is passed over.
    /// </summary>
    public sealed class AdvicePlaces
    {
        public readonly bool HasBelfry, HasUncleGreen, HasCrookedHouse;
        /// <summary>The ground to stand in once, or null: beside the frozen fall, Old Sandglass's in the Dunes and the Great Cave.</summary>
        public readonly Area? RingingWood, Sandglass, GreatCave;
        public readonly bool CaveUnderSand;
        public AdviceLine CaveLine => CaveUnderSand ? AdviceLine.CaveUnderSand : AdviceLine.CaveUnderSnow;

        public AdvicePlaces(bool hasBelfry = false, bool hasUncleGreen = false, Area? ringingWood = null, Area? sandglass = null,
            bool hasCrookedHouse = false, Area? greatCave = null, bool caveUnderSand = false)
        {
            HasBelfry = hasBelfry;
            HasUncleGreen = hasUncleGreen;
            RingingWood = ringingWood;
            Sandglass = sandglass;
            HasCrookedHouse = hasCrookedHouse;
            GreatCave = greatCave;
            CaveUnderSand = caveUnderSand;
        }

        /// <summary>
        /// Those that the World maker laid into this World. Without a Plan it knows of none. The Plan does not keep the side
        /// lands, but the same seed draws them again.
        /// </summary>
        public static AdvicePlaces Of(World world, WorldPlan plan)
        {
            if (plan == null)
                return new AdvicePlaces();
            bool hasGreen = plan.Finds.Exists(find => find.Kind == FindKind.EmptyPlot);
            // Once it has turned its owner is beaten, and nothing is told of it any more.
            bool hasHouse = NobodyHouse.Find(world, plan, isTurned: false) != null;
            if (world.Width != WorldRecipe.Larger.Width)
                return new AdvicePlaces(true, hasGreen, hasCrookedHouse: hasHouse);
            IReadOnlyList<SideLayout> sides = SideLayout.Draw(plan.Seed, plan.Attempt);
            Area? cave = CaveOf(plan);
            bool underSand = cave is Area box && sides[box.X < world.Width / 2 ? 0 : 1].Land == SideLand.SingingDunes;
            SidePart[] parts = sides.SelectMany(side => side.Parts).ToArray();
            SidePart fall = parts.Single(part => part.Kind == SideKind.FrozenFall), sand = parts.Single(part => part.Kind == SideKind.SandglassGround);
            int above = WorldRecipe.Larger.FlatRow + 1;
            return new AdvicePlaces(true, hasGreen,
                new Area(fall.Flipped ? fall.X : fall.X + WorldMaker.RingingField, above, fall.Width - WorldMaker.RingingField, 16),
                new Area(sand.X, above, sand.Width, 20), hasHouse, cave, underSand);
        }

        // The two storeys include the space between their chambers. Older Plans have no chamber kinds.
        private static Area? CaveOf(WorldPlan plan)
        {
            Area[] parts = plan.Chambers.Where(c => c.Kind == ChamberKind.GreatCave).Select(c => c.Inside).ToArray();
            if (parts.Length != 4)
                return null;
            int x = parts.Min(p => p.X), y = parts.Min(p => p.Y);
            return new Area(x, y, parts.Max(p => p.Right) - x + 1, parts.Max(p => p.Top) - y + 1);
        }
    }

    /// <summary>
    /// What Crumb answers to "What now?" in this World at this moment: one line, the same for everybody, and what lies
    /// beside the way. Numbers and never words. The Host works it out; every PC has it as WorldGuest.Advice.
    /// </summary>
    public sealed class Advice : IEquatable<Advice>
    {
        public readonly AdviceLine Line;
        /// <summary>In the order in which Crumb tells them.</summary>
        public readonly IReadOnlyList<Rumour> Rumours;

        /// <summary>Throws ArgumentException for a line or a rumour that this game does not know, and for one told twice.</summary>
        public Advice(AdviceLine line, params Rumour[] rumours)
        {
            if (line < AdviceLine.Room || line > AdviceLine.CaveUnderSand)
                throw new ArgumentOutOfRangeException(nameof(line), line, "There is no such line.");
            if (rumours.Any(one => one < Rumour.GreatUncleGulp || one > Rumour.NobodyHome) || rumours.Distinct().Count() != rumours.Length)
                throw new ArgumentException("A rumour is unknown or told twice.", nameof(rumours));
            Line = line;
            Rumours = Array.AsReadOnly((Rumour[])rumours.Clone());
        }

        /// <summary>
        /// The first that is not done, in the order of the ticket's table and not of the numbers. All but been looks at what
        /// is so now.
        /// </summary>
        public static Advice Of(bool hasCrumbARoom, bool isThereAForge2, WorldBosses bosses, WorldBeen been, AdvicePlaces places,
            WorldClock clock)
        {
            AdviceLine line = !hasCrumbARoom ? AdviceLine.Room
                : !isThereAForge2 ? AdviceLine.Forge
                : places.HasBelfry && !bosses.WasBeaten(Hush.Number) ? AdviceLine.OldHush
                : places.RingingWood.HasValue && !been.Has(AdviceLine.RingingWood) ? AdviceLine.RingingWood
                : places.Sandglass.HasValue && !been.Has(AdviceLine.Sandglass) ? AdviceLine.Sandglass
                : places.GreatCave.HasValue && !been.Has(places.CaveLine) ? places.CaveLine
                : AdviceLine.AllTold;
            var rumours = new List<Rumour>();
            if (places.HasUncleGreen && isThereAForge2 && !bosses.WasBeaten(Uncle.Number))
                rumours.Add(Rumour.GreatUncleGulp);
            if (places.HasCrookedHouse && NobodyHouse.HasSmoked(clock) && !bosses.WasBeaten(NobodyHome.Number))
                rumours.Add(Rumour.NobodyHome);
            return new Advice(line, rumours.ToArray());
        }

        public bool Equals(Advice other) => other != null && Line == other.Line && Rumours.SequenceEqual(other.Rumours);
        public override bool Equals(object other) => Equals(other as Advice);
        public override int GetHashCode() => HashCode.Combine(Line, Rumours.Count);
        public override string ToString() => string.Join(" + ", Rumours.Select(one => one.ToString()).Prepend(Line.ToString()));
    }
}
