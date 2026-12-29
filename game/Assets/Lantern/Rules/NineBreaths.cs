using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>Something warm: a player or a lit lamp, by its middle.</summary>
    public readonly struct Warm
    {
        public readonly float X, Y;
        /// <summary>It counts as half as far as it is: a lamp, or a player who heals.</summary>
        public readonly bool IsHot;
        /// <summary>For a lamp that the World maker set, its Spot: no burst takes that one down.</summary>
        public readonly Spot? OfTheWorld;

        private Warm(float x, float y, bool isHot, Spot? ofTheWorld)
        {
            X = x;
            Y = y;
            IsHot = isHot;
            OfTheWorld = ofTheWorld;
        }

        public static Warm Lamp(float x, float y, Spot? ofTheWorld = null) => new Warm(x, y, true, ofTheWorld);
        public static Warm Player(SeenPlayer player) => new Warm(player.Body.X, player.Body.Y, player.IsHealing, null);
    }

    /// <summary>
    /// Nine Breaths: it digs as the Silt Diver does, but in no ground that somebody built, and it goes to what is warm, through
    /// everything. The Host's, one for each. docs/sandbox/first-lands-mobs.md has it in detail.
    /// </summary>
    public sealed class NineBreaths
    {
        /// <summary>So many small clouds rise over it while it is unhurt.</summary>
        public const int Breaths = 9;
        /// <summary>With less than half its health it stays under no longer than this, in seconds.</summary>
        public const double UnderFor = 6;

        private static Mob Its => Mob.Of(MobKind.NineBreaths);

        private readonly MobAttack attack = MobAttack.Of(Its);
        private readonly HashSet<Spot> leftAlone = new HashSet<Spot>();
        private double under;

        public AttackPhase Phase => attack.Phase;

        /// <summary>One less for each ninth of its health. Every PC counts them itself.</summary>
        public static int BreathsAt(int health) => (health * Breaths + Its.Health - 1) / Its.Health;

        /// <summary>The nearest warm thing that it feels, or null. If two are equally near, a player.</summary>
        public Warm? Nearest(Body mob, IEnumerable<SeenPlayer> players, IEnumerable<Warm> lamps)
        {
            Warm? nearest = null;
            float best = float.MaxValue;
            void Feel(Warm one)
            {
                float x = one.X - mob.X, y = one.Y - mob.Y, away = x * x + y * y;
                if (away > Its.Sight * Its.Sight)
                    return;
                // Squared, so half as far is a quarter.
                float felt = one.IsHot ? away / 4 : away;
                if (felt >= best)
                    return;
                best = felt;
                nearest = one;
            }
            foreach (SeenPlayer player in players)
                if (!player.HasFallen && !player.HoldingBreath)
                    Feel(Warm.Player(player));
            foreach (Warm lamp in lamps)
                if (!(lamp.OfTheWorld is Spot spot && leftAlone.Contains(spot)))
                    Feel(lamp);
            return nearest;
        }

        /// <summary>Its next step: to the nearest warm thing, as near as it gets. Where it is, if it feels none.</summary>
        public Spot Swim(World world, Spot from, IEnumerable<SeenPlayer> players, IEnumerable<Warm> lamps, bool held = false) =>
            Nearest(Its.BodyAt(from), players, lamps) is Warm warm ? SiltDiver.SwimTowards(world, Its, from, warm.X, warm.Y, held) : from;

        /// <summary>
        /// Begins the warning, if it is ready: under the nearest warm thing, or anywhere if it is badly hurt and has been under
        /// for so long. The place is fixed from then on. All of it must have room above.
        /// </summary>
        public bool Start(World world, Spot at, int health, IEnumerable<SeenPlayer> players, IEnumerable<Warm> lamps)
        {
            if (Phase != AttackPhase.Ready)
                return false;
            bool mustUp = 2 * health < Its.Health && under >= UnderFor && SiltDiver.HasRoomOver(world, Its, at);
            return (mustUp || Nearest(Its.BodyAt(at), players, lamps) is Warm warm && SiltDiver.BurstsAt(world, Its, at, warm.X, warm.Y))
                && attack.Start();
        }

        /// <summary>
        /// Call it in every step. True when it bursts: Burst.Of, and tell the lamps (WorldHost.BurstsAtLamps). isUnder: it is
        /// in its ground, and no thread has dragged it out.
        /// </summary>
        public bool Passes(double seconds, bool isUnder)
        {
            under = isUnder && Phase == AttackPhase.Ready ? under + seconds : 0;
            return attack.Passes(seconds);
        }

        /// <summary>These lamps still stand after its burst, and are no longer warm for this one.</summary>
        public void LeavesAlone(IEnumerable<Spot> lamps) => leftAlone.UnionWith(lamps);

        /// <summary>A thread drags it out: DragOut.</summary>
        public void Stop() => attack.Stop();
    }
}
