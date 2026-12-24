using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// The wild plants of a World that come back after somebody picked them: docs/sandbox/first-world-maker.md, "Enough
    /// for four players". Only the Host has this, one for the open World.
    /// </summary>
    public sealed class Regrowth
    {
        /// <summary>One of each kind for so many seconds played.</summary>
        public const double Every = 60;

        private static readonly (FindKind Find, ObjectKind Plant)[] Kinds =
        {
            (FindKind.Lampcap, ObjectKind.Lampcap), (FindKind.Glowbud, ObjectKind.Glowbud)
        };

        private readonly WorldObjects objects;
        // For each kind, where the World maker set it.
        private readonly Spot[][] places;
        private double waited;

        /// <summary>The SavedWorld's own. Without a Plan, as in a World of an old save, nothing grows.</summary>
        public Regrowth(WorldObjects objects, WorldPlan plan)
        {
            this.objects = objects ?? throw new ArgumentNullException(nameof(objects));
            places = Array.ConvertAll(Kinds, kind => plan == null
                ? Array.Empty<Spot>()
                : plan.Finds.Where(find => find.Kind == kind.Find).Select(find => find.Spot).ToArray());
        }

        /// <summary>
        /// So many more seconds were played. Gives what has grown, for their Chunks to be sent. Each grows at one of the
        /// Spots where the World maker set its kind, by lot among those that are free and have ground. standing is
        /// everybody in the World, Mobs too: nothing grows in somebody. The minute that has begun is not saved.
        /// </summary>
        public IReadOnlyList<WorldObject> Continue(double seconds, IEnumerable<Body> standing, Rolls rolls)
        {
            if (standing == null)
                throw new ArgumentNullException(nameof(standing));
            var grown = new List<WorldObject>();
            if (!double.IsFinite(seconds) || seconds <= 0)
                return grown;
            waited += seconds;
            Body[] bodies = standing.ToArray();
            int before = -1;
            // Once a minute gave nothing, the next ones give nothing either.
            for (; waited >= Every && grown.Count > before; waited -= Every)
            {
                before = grown.Count;
                for (int kind = 0; kind < Kinds.Length; kind++)
                {
                    ObjectKind plant = Kinds[kind].Plant;
                    Spot[] free = Array.FindAll(places[kind], spot => objects.MayGrow(plant, spot, bodies));
                    if (free.Length == 0)
                        continue;
                    var it = new WorldObject(plant, free[rolls.OneOf(Array.ConvertAll(free, spot => 1))]);
                    objects.Put(it);
                    grown.Add(it);
                }
            }
            waited %= Every;
            return grown;
        }
    }
}
