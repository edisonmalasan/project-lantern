using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>What Great-Uncle Gulp does. The numbers will be sent: never change one.</summary>
    public enum UncleMove : byte
    {
        Flop = 0,
        Pips = 1,
        Pour = 2,
        Topple = 3,
        Clap = 4,
        Roll = 5,
        LittleFlop = 6,
        Bite = 7,
        Slurp = 8,
        /// <summary>He climbs out of his hole in his new shape. He hurts nobody then, nor while he hops.</summary>
        ClimbsOut = 9,
        Hop = 10
    }

    /// <summary>One attack: what, by which of his bodies, and whom it means.</summary>
    public readonly struct UncleTurn
    {
        public readonly UncleMove Move;
        /// <summary>0, but for three little uncles: the number of the one whose turn it is.</summary>
        public readonly int Body;
        /// <summary>One player, or two for Pips. Nobody: his first Pour, which goes to his bed.</summary>
        public readonly IReadOnlyList<int> Targets;

        internal UncleTurn(UncleMove move, int body, params int[] targets)
        {
            Move = move;
            Body = body;
            Targets = targets;
        }
    }

    /// <summary>
    /// The Host's: what he does next, when, and to whom. He keeps each shape for a while and then pours himself out. From
    /// half his health he slurps and then bites a hole of his own first, and leaves everybody time to spoil it.
    /// </summary>
    public sealed class UncleChooser
    {
        private readonly UncleGreen green;
        private readonly BossTurns turns;
        // Which little uncles have had their turn in this round.
        private readonly HashSet<int> done = new HashSet<int>();
        // The last: when the last little flop is over, with its Open time.
        private double shapeSince, nextAt, littleIsOver;
        private bool hasPoured, hasBitten, mustSpit, mayHop;
        // In this round, and in the last one.
        private bool hasSlurped, slurpedLast;
        private UncleMove last;
        private (int Wide, int High) box;
        private int thingsOut;

        public UncleShape Shape { get; private set; }

        /// <summary>Given n, draw gives a whole number from 0 to n - 1.</summary>
        public UncleChooser(UncleGreen green, Func<int, int> draw)
        {
            this.green = green;
            turns = new BossTurns(draw);
        }

        /// <summary>He wakes.</summary>
        public void Begin(double now)
        {
            turns.Forget();
            hasPoured = slurpedLast = false;
            Becomes(new UncleForm(UncleShape.Hill, false, 0), now, isBelowHalf: false);
            nextAt = now + Boss.FirstAttack;
        }

        /// <summary>He has climbed out of his hole like this.</summary>
        public void Becomes(UncleForm form, double now, bool isBelowHalf)
        {
            Shape = form.Shape;
            box = form.Box;
            thingsOut = form.ThingsOut;
            shapeSince = now;
            hasBitten = hasSlurped = mustSpit = mayHop = false;
            done.Clear();
            turns.ForgetMoves();
            nextAt = now + RestFor(isBelowHalf);
        }

        /// <summary>
        /// His attack is over, with the time he is Open afterwards. Not for a little flop. hasTurned: as UncleFall says. Then
        /// he spits next, or nobody could reach whoever stands in that corner.
        /// </summary>
        public void Over(double now, bool isBelowHalf, bool hasTurned = false)
        {
            nextAt = now + (last == UncleMove.Bite ? Uncle.AfterBite : RestFor(isBelowHalf));
            mustSpit = hasTurned;
            // After a bite he stays beside the hole that his wave is to find.
            mayHop = last == UncleMove.Flop || last == UncleMove.Slurp || last == UncleMove.Pips && Shape == UncleShape.Hill;
        }

        /// <summary>For so many seconds from now he may hop, for UncleWalk.Hop: only the hill does, and only in his rests.</summary>
        public float HopsFor(double now) => mayHop ? (float)Math.Max(0, nextAt - now) : 0;

        private static float RestFor(bool isBelowHalf) => isBelowHalf ? Boss.RestBelowHalf : Boss.Rest;

        /// <summary>
        /// Null while he rests or attacks, or if nobody stands near. bodies: where he is, by number; more than one only as
        /// three little ones, and only those that are left.
        /// </summary>
        public UncleTurn? Next(double now, bool isBelowHalf, IReadOnlyDictionary<int, float> bodies, IEnumerable<BossPlayer> players)
        {
            List<BossPlayer> near = players.Where(player => !player.IsDown && bodies.Values.Any(x => green.IsNear(player.Body, x, box))).ToList();
            if (now < nextAt || near.Count == 0)
                return null;

            UncleTurn turn;
            if (now - shapeSince < Uncle.KeepsShape)
                turn = Shape switch
                {
                    UncleShape.Tower => Rooted(UncleMove.Topple, Uncle.ToppleNear, bodies, near),
                    UncleShape.Pancake => Rooted(UncleMove.Clap, Uncle.ClapNear, bodies, near),
                    UncleShape.Ball => AtTheNearest(UncleMove.Roll, bodies, near),
                    UncleShape.Three => LittleFlop(now, bodies, near),
                    _ => AsAHill(bodies, near)
                };
            else if (Shape == UncleShape.Three && now < littleIsOver)
                return null;
            else if (isBelowHalf && hasPoured && !hasBitten)
            {
                // For that he is a hill again.
                Shape = UncleShape.Hill;
                box = Uncle.Hill[thingsOut];
                bool slurps = Slurps(near.Count == 1);
                hasBitten = !slurps;
                turn = AtTheNearest(slurps ? UncleMove.Slurp : UncleMove.Bite, bodies, near);
            }
            else
            {
                turn = hasPoured ? AtTheNearest(UncleMove.Pour, bodies, near) : new UncleTurn(UncleMove.Pour, bodies.Keys.First());
                hasPoured = true;
            }
            last = turn.Move;
            mayHop = false;
            if (last != UncleMove.LittleFlop)
                nextAt = double.PositiveInfinity;
            return turn;
        }

        // Once before each bite, and for whoever is alone every other time.
        private bool Slurps(bool isAlone)
        {
            if (hasSlurped)
                return false;
            hasSlurped = true;
            return slurpedLast = !isAlone || !slurpedLast;
        }

        private UncleTurn AsAHill(IReadOnlyDictionary<int, float> bodies, List<BossPlayer> near)
        {
            var move = (UncleMove)turns.Any((int)UncleMove.Flop, (int)UncleMove.Pips);
            turns.Did((int)move);
            return move == UncleMove.Flop ? AtTheNearest(move, bodies, near) : Pips(bodies, near);
        }

        // Tower and pancake cannot follow anybody.
        private UncleTurn Rooted(UncleMove move, float reach, IReadOnlyDictionary<int, float> bodies, List<BossPlayer> near) =>
            !mustSpit && Nearest(bodies, near).Away <= box.Wide / 2f + reach ? AtTheNearest(move, bodies, near) : Pips(bodies, near);

        private UncleTurn Pips(IReadOnlyDictionary<int, float> bodies, List<BossPlayer> near)
        {
            int first = turns.Next(near.Select(player => player.Id));
            return near.Count < Uncle.TwoRowsFrom
                ? new UncleTurn(UncleMove.Pips, bodies.Keys.First(), first)
                : new UncleTurn(UncleMove.Pips, bodies.Keys.First(), first, turns.Next(near.Select(player => player.Id)));
        }

        private static UncleTurn AtTheNearest(UncleMove move, IReadOnlyDictionary<int, float> bodies, List<BossPlayer> near)
        {
            (int body, int player, _) = Nearest(bodies, near);
            return new UncleTurn(move, body, player);
        }

        // Whoever of them is nearest to a player first, until each has had a turn.
        private UncleTurn LittleFlop(double now, IReadOnlyDictionary<int, float> bodies, List<BossPlayer> near)
        {
            if (bodies.Keys.All(done.Contains))
                done.Clear();
            var waiting = bodies.Where(one => !done.Contains(one.Key)).ToDictionary(one => one.Key, one => one.Value);
            UncleTurn turn = AtTheNearest(UncleMove.LittleFlop, waiting, near);
            done.Add(turn.Body);
            littleIsOver = now + Uncle.LittleWarning + Uncle.LittleTakes + Uncle.LittleOpen;
            nextAt = bodies.Count > 1 ? now + Uncle.LittleWarning + Uncle.LittleOpen : littleIsOver;
            return turn;
        }

        internal static (int Body, int Player, float Away) Nearest(IReadOnlyDictionary<int, float> bodies, List<BossPlayer> standing) =>
            bodies.SelectMany(body => standing.Select(player => (Body: body.Key, Player: player.Id, Away: Math.Abs(player.Body.X - body.Value))))
                .OrderBy(pair => pair.Away).First();
    }
}
