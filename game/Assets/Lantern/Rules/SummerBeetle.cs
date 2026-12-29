using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public enum BeetlePhase
    {
        /// <summary>It goes its way, and nobody has disturbed it.</summary>
        Goes,
        Flees,
        /// <summary>It stands and looks round. Now nobody frightens it.</summary>
        Looks,
        /// <summary>Somebody is near, and it waits whether they hold still.</summary>
        Waits,
        /// <summary>To whoever has held still longest.</summary>
        Comes,
        Opens,
        /// <summary>Into a crack, or its case is open.</summary>
        Gone
    }

    /// <summary>
    /// The Summer Beetle: it climbs, hurts nobody, flees from everybody and comes to whoever holds still. The Host's, one for
    /// each. docs/sandbox/first-lands-mobs.md has it in detail.
    /// </summary>
    public sealed class SummerBeetle
    {
        public const float FleesAt = 6;
        public const double FleesFor = 3, LooksFor = 2, CalmAfter = 3, OpensFor = 2;
        /// <summary>How long it stays from when it first saw somebody.</summary>
        public const double StaysFor = 90;
        /// <summary>
        /// Whoever is within the first must hold still, and it stops the second before them. Whoever has gone further than the
        /// third from where they stood has moved, and every jump goes further.
        /// </summary>
        public const float Near = 4, StopsAt = 2, StillWithin = 0.5f;

        /// <summary>
        /// Less than this from it is touched. Round an outer corner it hangs a tenth of a Block off, and must not melt that; in
        /// a way one Block high there are two tenths over it.
        /// </summary>
        public const float Touch = 0.15f;

        private static Mob Its => Mob.Of(MobKind.SummerBeetle);

        private sealed class Stillness
        {
            public float X, Y;
            public double For;
        }

        // Of everybody who stands, from when it began to look round.
        private readonly Dictionary<int, Stillness> still = new Dictionary<int, Stillness>();
        private bool hasSeen;
        private double there, since;
        private int comesTo;
        private float goalX, goalY;
        // The place it comes from. Until it is at At, it is between the two and can turn round.
        private Climb came;
        private HashSet<Spot> touched = new HashSet<Spot>();

        public SummerBeetle(Climb at) => At = came = at;

        /// <summary>The place it is at, or is on its way to.</summary>
        public Climb At { get; private set; }
        public BeetlePhase Phase { get; private set; }
        /// <summary>How fast it goes there now. 0 while it stands, also between two places.</summary>
        public float Speed => Phase switch
        {
            BeetlePhase.Flees => FleesAt,
            BeetlePhase.Goes or BeetlePhase.Comes => Its.Speed,
            _ => 0
        };

        /// <summary>What everybody sees of it.</summary>
        public MobAct Act => Phase switch
        {
            BeetlePhase.Flees => MobAct.Flees,
            BeetlePhase.Looks or BeetlePhase.Waits => MobAct.Frozen,
            BeetlePhase.Opens => MobAct.Rests,
            _ => MobAct.Goes
        };

        /// <summary>
        /// Call it in every step with its body as it is now. True when its case is open: WorldHost.CaseOpens. If it lost its
        /// hold, At is the place under it that it falls to.
        /// </summary>
        public bool Passes(World world, double seconds, Body body, IEnumerable<SeenPlayer> players)
        {
            if (Phase == BeetlePhase.Gone)
                return false;
            SeenPlayer[] seen = players.Where(one => one.VisibleFrom(body.X, body.Y) && MobSight.Sees(world, body.X, body.Y, one.Body, Its.Sight)).ToArray();
            SeenPlayer[] near = seen.Where(one => Square(body, one) <= Near * Near).ToArray();
            if (hasSeen)
                there += seconds;
            hasSeen |= seen.Length > 0;
            since += seconds;
            HashSet<int> moved = WhoMoved(seconds, seen);

            if (!MobWalking.HasRoom(world, Its, At.At))
                TurnsBack(world);
            if (Falls(world))
                Flee(world, body, seen);
            else if (Phase == BeetlePhase.Goes || Phase == BeetlePhase.Looks && since >= LooksFor && near.Length == 0)
                GoesOn(world, body, seen);
            else if (Phase == BeetlePhase.Flees)
            {
                if (since >= FleesFor)
                {
                    still.Clear();
                    Begin(BeetlePhase.Looks);
                }
            }
            else if (Phase == BeetlePhase.Looks)
            {
                if (since >= LooksFor)
                    Begin(BeetlePhase.Waits);
            }
            else if (near.Length == 0)
                GoesOn(world, body, seen);
            else if (near.Any(one => moved.Contains(one.Id)))
                Flee(world, body, seen);
            else if (Phase == BeetlePhase.Opens)
            {
                if (since >= OpensFor)
                {
                    Begin(BeetlePhase.Gone);
                    return true;
                }
            }
            else
                ComesTo(world, body, near);

            if (there >= StaysFor && Phase != BeetlePhase.Comes && Phase != BeetlePhase.Opens)
                Begin(BeetlePhase.Gone);
            return false;
        }

        /// <summary>
        /// The clear ice that it has touched and no longer does: WorldHost.Melt. Call it in every step after Passes, with the
        /// same body.
        /// </summary>
        public IReadOnlyList<Spot> Melts(World world, Body body)
        {
            var touches = new HashSet<Spot>();
            // Gone, it touches nothing.
            if (Phase != BeetlePhase.Gone)
                for (int x = Cell(body.X - body.Width / 2 - Touch); x <= Cell(body.X + body.Width / 2 + Touch); x++)
                    for (int y = Cell(body.Y - body.Height / 2 - Touch); y <= Cell(body.Y + body.Height / 2 + Touch); y++)
                        if (world[new Spot(x, y)].Kind == BlockKind.ClearIce)
                            touches.Add(new Spot(x, y));
            Spot[] left = touched.Where(spot => !touches.Contains(spot) && world[spot].Kind == BlockKind.ClearIce).ToArray();
            touched = touches;
            return left;
        }

        private static int Cell(float at) => (int)Math.Floor(at);

        /// <summary>Its next step: ask when it has come to At. It stays where it is while it stands.</summary>
        public Climb Next(World world)
        {
            Climb here = At;
            switch (Phase)
            {
                case BeetlePhase.Goes:
                    Climb on = MobClimbing.Next(world, Its, At);
                    At = on.At != At.At ? on : MobClimbing.Next(world, Its, MobClimbing.Turned(world, Its, At));
                    break;
                case BeetlePhase.Flees:
                    // It does not turn back to them where its way ends.
                    At = MobClimbing.Next(world, Its, At);
                    break;
                case BeetlePhase.Comes:
                    Climb nearer = MobClimbing.Nearer(world, Its, At, goalX, goalY);
                    if (nearer.At == At.At)
                        Begin(BeetlePhase.Opens);
                    else
                        At = nearer;
                    break;
            }
            came = here;
            return At;
        }

        // Somebody built where it was going. From where it came it finds another way, which may be up what they built.
        private void TurnsBack(World world)
        {
            if (MobClimbing.CanStay(world, Its, came))
                (At, came) = (came, MobClimbing.Turned(world, Its, At));
        }

        // Whether it lost its hold and falls. On Frame, which holds nobody, it lies and does all the rest as anywhere.
        private bool Falls(World world)
        {
            if (MobClimbing.Grip(world, Its, At) != null)
                return false;
            Climb ground = MobClimbing.Falls(world, Its, At);
            if (ground.At == At.At)
                return false;
            At = came = ground;
            return true;
        }

        // Nobody is near it any longer.
        private void GoesOn(World world, Body body, SeenPlayer[] seen)
        {
            if (seen.Length > 0)
                Flee(world, body, seen);
            else if (Phase != BeetlePhase.Goes)
                Begin(BeetlePhase.Goes);
        }

        private void Flee(World world, Body body, SeenPlayer[] seen)
        {
            Begin(BeetlePhase.Flees);
            if (seen.Length == 0)
                return;
            Body from = seen.OrderBy(one => Square(body, one)).First().Body;
            if (MobClimbing.Away(world, Its, At, from.X, from.Y).Forwards != At.Forwards)
                TurnRound(world);
        }

        // Also between two places, so that it never goes on towards whom it flees, or away from whom it comes to.
        private void TurnRound(World world)
        {
            Climb back = MobClimbing.Turned(world, Its, came);
            came = MobClimbing.Turned(world, Its, At);
            // Somebody may have built there meanwhile.
            At = MobClimbing.CanStay(world, Its, back) ? back : came;
        }

        // To the one who has held still longest, and once it is on its way to them for as long as they are near.
        private void ComesTo(World world, Body body, SeenPlayer[] near)
        {
            SeenPlayer longest = near.OrderByDescending(one => Phase == BeetlePhase.Comes && one.Id == comesTo)
                .ThenByDescending(one => still[one.Id].For).First();
            if (still[longest.Id].For < CalmAfter)
            {
                // The one it was coming to is gone, and it waits for the next.
                if (Phase == BeetlePhase.Comes)
                    Begin(BeetlePhase.Waits);
                return;
            }
            bool isAnother = Phase != BeetlePhase.Comes || comesTo != longest.Id;
            comesTo = longest.Id;
            goalX = longest.Body.X;
            goalY = longest.Body.Y;
            if (Square(body, longest) <= StopsAt * StopsAt)
                Begin(BeetlePhase.Opens);
            else if (isAnother)
            {
                Begin(BeetlePhase.Comes);
                if (MobClimbing.IsNearer(Its, came, At, goalX, goalY))
                    TurnRound(world);
            }
        }

        private HashSet<int> WhoMoved(double seconds, SeenPlayer[] seen)
        {
            var moved = new HashSet<int>();
            // Whoever it lost sight of begins again.
            foreach (int id in still.Keys.Where(id => seen.All(one => one.Id != id)).ToArray())
                still.Remove(id);
            foreach (SeenPlayer one in seen)
            {
                if (still.TryGetValue(one.Id, out Stillness it))
                {
                    float x = one.Body.X - it.X, y = one.Body.Y - it.Y;
                    if (x * x + y * y <= StillWithin * StillWithin)
                    {
                        it.For += seconds;
                        continue;
                    }
                    moved.Add(one.Id);
                }
                still[one.Id] = new Stillness { X = one.Body.X, Y = one.Body.Y };
            }
            return moved;
        }

        private void Begin(BeetlePhase phase)
        {
            Phase = phase;
            since = 0;
        }

        private static float Square(Body body, SeenPlayer player) =>
            (player.Body.X - body.X) * (player.Body.X - body.X) + (player.Body.Y - body.Y) * (player.Body.Y - body.Y);
    }
}
