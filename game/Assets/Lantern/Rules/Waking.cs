using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>Where somebody wakes who fell alone, or went to their lamp.</summary>
    public static class Waking
    {
        /// <summary>
        /// Beside the newest of these lamps that still stands and has room beside it. If none has, at the World's first
        /// lamp, which nobody can take away, or in the nearest free room to it, however far. width and height are the
        /// body's that wakes. The Host asks, with LastLamps.Of.
        /// </summary>
        public static Body Place(World world, WorldObjects objects, IReadOnlyList<Spot> lamps, float width, float height)
        {
            var footing = new Footing(world, objects, width, height);
            foreach (WorldObject it in Remembered(world, objects, lamps))
                if (BesideIt(footing, it) is Spot feet)
                    return footing.At(feet);

            WorldObject first = FirstLamp(objects);
            if (first != null && BesideIt(footing, first) is Spot there)
                return footing.At(there);
            // A World that no World maker made has no first lamp.
            Spot from = first?.Spot ?? new Spot(world.Width / 2, world.Height - 1);
            return footing.At(footing.Nearest(from) ?? from);
        }

        /// <summary>Only identify the first lamp once the Guest can see the starting place.</summary>
        public static bool IsFirstLamp(WorldObjects objects, Spot at) =>
            objects[at] is WorldObject lamp && lamp.Kind == ObjectKind.Lamp && lamp.IsOfTheWorld
            && objects.All.Any(it => it.Kind == ObjectKind.Start) && FirstLamp(objects) == lamp;

        /// <summary>A living player needs solid footing and an unoccupied landing away from the starting feet.</summary>
        public static (WorldObject Lamp, Body Body)? Home(World world, WorldObjects objects,
            IReadOnlyList<Spot> lamps, Body start, Func<Body, bool> occupied)
        {
            var footing = new Footing(world, objects, start.Width, start.Height);
            Spot from = Footing.FeetOf(start);
            bool Free(Spot feet) => feet != from && footing.CarriesAt(feet) && !occupied(footing.At(feet));

            foreach (WorldObject lamp in Remembered(world, objects, lamps))
                if (BesideIt(footing, lamp, Free) is Spot feet)
                    return (lamp, footing.At(feet));

            WorldObject first = FirstLamp(objects);
            if (first == null)
                return null;
            Spot? landing = BesideIt(footing, first, Free) ?? footing.Nearest(first.Spot, Free);
            if (landing == null)
                return null;
            return (first, footing.At(landing.Value));
        }

        private static IEnumerable<WorldObject> Remembered(World world, WorldObjects objects, IReadOnlyList<Spot> lamps)
        {
            foreach (Spot lamp in lamps)
                if (objects[lamp] is WorldObject it && it.Spot == lamp && LastLamps.Counts(world, it))
                    yield return it;
        }

        /// <summary>The lamp of the World maker's that stands nearest to where everybody starts.</summary>
        private static WorldObject FirstLamp(WorldObjects objects)
        {
            WorldObject[] set = objects.All.Where(it => it.IsOfTheWorld && (it.Kind == ObjectKind.Lamp || it.Kind == ObjectKind.Start)).ToArray();
            WorldObject start = Array.Find(set, it => it.Kind == ObjectKind.Start);
            return set.Where(it => it.Kind == ObjectKind.Lamp)
                .OrderBy(it => start == null ? 0 : Math.Abs(it.Spot.X - start.Spot.X) + Math.Abs(it.Spot.Y - start.Spot.Y))
                .ThenBy(it => it.Spot.X).ThenBy(it => it.Spot.Y).FirstOrDefault();
        }

        // At its right, at its left, or in front of it. One that hangs has its room below.
        private static Spot? BesideIt(Footing footing, WorldObject it, Func<Spot, bool> free = null)
        {
            var columns = new List<int> { it.Spot.X + it.Type.Width, it.Spot.X - 1 };
            bool bed = free != null && it.Kind == ObjectKind.Bed;
            if (!bed)
                columns.AddRange(Enumerable.Range(it.Spot.X, it.Type.Width));
            foreach (int x in columns)
                for (int down = 0; down <= Footing.DeepestDrop && (!bed || down == 0); down++)
                {
                    var feet = new Spot(x, it.Spot.Y - down);
                    // Not through a floor or a wall.
                    if (!footing.IsOpen(feet))
                        break;
                    if (footing.IsGood(feet) && (free == null || free(feet)))
                        return feet;
                }
            return null;
        }
    }
}
