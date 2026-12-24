using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class BlockGuessTests
    {
        private const int Me = 1;
        private static readonly Body[] Nobody = new Body[0];
        private static readonly Body Player = new Body(10.5f, 10.4f, 0.8f, 0.8f);
        private static readonly Spot Ground = new Spot(12, 9), Free = new Spot(12, 10);

        private World truth, mine;
        private BlockHost host;
        private BlockGuess guess;

        [SetUp]
        public void TheSameFloorOnBothPCs()
        {
            truth = Floor();
            mine = Floor();
            host = new BlockHost(truth);
            guess = new BlockGuess(mine);
        }

        [Test]
        public void MyDigShowsAtOnceAndTheHostAgrees()
        {
            BlockRequest request = Dig();
            Assert.AreEqual(BlockKind.None, mine[Ground].Kind);
            Assert.AreEqual(BlockKind.Stone, truth[Ground].Kind);

            BlockAnswer answer = Ask(request);
            guess.Hear(answer);

            Assert.AreEqual(BlockKind.Stone, answer.CameOut);
            Assert.AreEqual(truth[Ground], mine[Ground]);
        }

        [Test]
        public void MyPlacingShowsAtOnceAndTheHostAgrees()
        {
            BlockRequest request = Place(BlockKind.Timber);
            Assert.AreEqual(BlockKind.Timber, mine[Free].Kind);

            BlockAnswer answer = Ask(request);
            guess.Hear(answer);

            Assert.AreEqual(Refusal.None, answer.Refusal);
            Assert.AreEqual(BlockKind.Timber, truth[Free].Kind);
            Assert.AreEqual(truth[Free], mine[Free]);
        }

        [Test]
        public void MyPlacingShowsTheShapeIAskedFor()
        {
            guess.Place(Free, BlockKind.Timber, BlockShape.Half, Player, Nobody, out _);

            Assert.AreEqual(default(Block).Placed(BlockKind.Timber, BlockShape.Half), mine[Free]);
        }

        [Test]
        public void ARepeatedAnswerDoesNotCountForTheRequestThatStillWaits()
        {
            BlockRequest place = Place(BlockKind.Timber);
            guess.Hear(Ask(place));
            Dig();

            guess.Hear(Ask(place));
            guess.Hear(Ground, truth[Ground].Switched(true));

            Assert.AreEqual(BlockKind.None, mine[Ground].Kind, "The dig has no answer yet.");
        }

        [Test]
        public void AnAnswerThatComesFirstCountsForItsOwnRequestOnly()
        {
            Place(BlockKind.Timber);
            guess.Hear(Ask(Dig()));

            guess.Hear(Free, default);

            Assert.AreEqual(BlockKind.Timber, mine[Free].Kind, "The placing has no answer yet.");
        }

        [Test]
        public void WhatTheRulesForbidHereIsNotEvenShown()
        {
            Assert.AreEqual(Refusal.NothingThere, guess.Dig(Free, 1, Player, out _));
            Assert.AreEqual(Refusal.Taken, guess.Place(Ground, BlockKind.Stone, BlockShape.Full, Player, Nobody, out _));
            AssertEqual(truth, mine);
        }

        [Test]
        public void AProtectedSpotIsLeftAloneHereToo()
        {
            guess = new BlockGuess(mine, spot => spot == Ground || spot == Free);

            Assert.AreEqual(Refusal.Protected, guess.Dig(Ground, 1, Player, out _));
            Assert.AreEqual(Refusal.Protected, guess.Place(Free, BlockKind.Stone, BlockShape.Full, Player, Nobody, out _));
            AssertEqual(truth, mine);
        }

        [Test]
        public void NothingIsShownInsideSomebodyThisPCSees()
        {
            var friend = new Body(12.5f, 10.4f, 0.8f, 0.8f);

            Assert.AreEqual(Refusal.SomebodyThere,
                guess.Place(Free, BlockKind.Stone, BlockShape.Full, Player, new[] { friend }, out _));
            AssertEqual(truth, mine);
        }

        [Test]
        public void EveryRequestHasAHigherNumber()
        {
            int first = Place(BlockKind.Stone).Number, second = Dig().Number;

            Assert.Greater(first, 0);
            Assert.Greater(second, first);
        }

        [Test]
        public void TheHostHearsWhereIStoodWhenIDugAndPlaced()
        {
            // Far to the right, so that across and up cannot be taken for each other.
            World hosts = Floor(40);
            host = new BlockHost(hosts);
            guess = new BlockGuess(Floor(40));
            var there = new Body(30.5f, 10.4f, 0.8f, 0.8f);

            guess.Dig(new Spot(32, 9), 1, there, out BlockRequest dig);
            guess.Place(new Spot(33, 10), BlockKind.Timber, BlockShape.Full, there, Nobody, out BlockRequest place);

            Assert.AreEqual(Refusal.None, host.Decide(Me, dig, there, Nobody).Refusal);
            Assert.AreEqual(Refusal.None, host.Decide(Me, place, there, Nobody).Refusal);
        }

        [Test]
        public void TheHostHearsHowStrongMyPickIs()
        {
            truth[Ground] = mine[Ground] = new Block(BlockKind.HardStone);

            Assert.AreEqual(Refusal.None, guess.Dig(Ground, 3, Player, out BlockRequest request));

            Assert.AreEqual(Refusal.None, Ask(request).Refusal);
        }

        [Test]
        public void ANoPutsBackWhatWasThere()
        {
            truth[Ground] = truth[Ground].Placed(BlockKind.Timber, BlockShape.Half);

            guess.Hear(Ask(Dig()));

            Assert.AreEqual(truth[Ground], mine[Ground]);
            Assert.AreEqual(BlockKind.Timber, mine[Ground].Kind);
        }

        [Test]
        public void SomebodyElsesChangeIsShown()
        {
            Block timber = default(Block).Placed(BlockKind.Timber);

            guess.Hear(Free, timber);

            Assert.AreEqual(timber, mine[Free]);
        }

        [Test]
        public void AChangeOutsideTheWorldIsIgnored()
        {
            Assert.DoesNotThrow(() => guess.Hear(new Spot(-1, 5), default));
        }

        [Test]
        public void AnOlderChangeDoesNotFlickerThroughMyOwn()
        {
            // The Host switched it off before it heard that this player had dug it out.
            Dig();

            guess.Hear(Ground, truth[Ground].Switched(true));

            Assert.AreEqual(BlockKind.None, mine[Ground].Kind);
        }

        [Test]
        public void TheAnswerToMyFirstRequestDoesNotUndoMySecondAtTheSameSpot()
        {
            BlockRequest place = Place(BlockKind.Timber);
            Assert.AreEqual(Refusal.None, guess.Dig(Free, 1, Player, out BlockRequest dig));

            guess.Hear(Ask(place));
            Assert.AreEqual(BlockKind.None, mine[Free].Kind, "shown before the second answer");

            guess.Hear(Ask(dig));
            Assert.AreEqual(default(Block), truth[Free]);
            Assert.AreEqual(default(Block), mine[Free]);
        }

        [Test]
        public void WhatWasBuiltOnARefusedPlacingGoesToo()
        {
            var above = new Spot(12, 11);
            BlockRequest lower = Place(BlockKind.Stone);
            Assert.AreEqual(Refusal.None, guess.Place(above, BlockKind.Stone, BlockShape.Full, Player, Nobody, out BlockRequest upper));

            // On the Host a Mob stands where the lower one should go.
            var mob = new[] { new Body(12.5f, 10.3f, 0.6f, 0.6f) };
            guess.Hear(host.Decide(Me, lower, Player, mob));
            BlockAnswer second = host.Decide(Me, upper, Player, mob);
            guess.Hear(second);

            Assert.AreEqual(Refusal.NothingToHoldOn, second.Refusal);
            AssertEqual(truth, mine);
        }

        [Test]
        public void TheAnswerToARepeatedRequestLeavesTheTruth()
        {
            BlockRequest request = Dig();
            guess.Hear(Ask(request));
            truth[Ground] = truth[Ground].Placed(BlockKind.Timber);

            guess.Hear(Ask(request));

            Assert.AreEqual(BlockKind.Timber, mine[Ground].Kind);
        }

        // A Host whose own player digs too, and three Guests. Everything is late, some requests come twice, a Mob only
        // the Host sees stands in the way, the World changes by itself, some requests overtake others, and now and then
        // a Guest leaves and comes back.
        [Test]
        public void AtTheEndEveryPCHasTheSameWorld([Range(1, 40)] int seed)
        {
            var game = new RandomGame(seed);
            for (int tick = 0; tick < 1500; tick++)
                game.Tick(quiet: false);
            for (int tick = 0; tick < 100; tick++)
                game.Tick(quiet: true);

            for (int guest = 1; guest < RandomGame.Players; guest++)
                AssertEqual(game.Truth, game.Mine[guest]);
            game.AssertEveryBlockIsAccountedFor();

            // Otherwise the game was too tame to prove anything.
            Assert.Greater(game.TimesLeft, 0, "times a Guest left");
            Assert.Greater(game.TimesOvertaken, 0, "requests that came after a later one");
            Assert.Greater(game.TimesDifferent, 100, "ticks on which a guess was not yet the truth");
            foreach (Refusal refusal in new[] { Refusal.None, Refusal.NothingThere, Refusal.Taken, Refusal.SomebodyThere, Refusal.AlreadyAnswered })
                Assert.Greater(game.Answers.Count(answer => answer == refusal), 0, $"answers of the kind {refusal}");
        }

        private BlockRequest Dig()
        {
            Assert.AreEqual(Refusal.None, guess.Dig(Ground, 1, Player, out BlockRequest request));
            return request;
        }

        private BlockRequest Place(BlockKind kind)
        {
            Assert.AreEqual(Refusal.None, guess.Place(Free, kind, BlockShape.Full, Player, Nobody, out BlockRequest request));
            return request;
        }

        private BlockAnswer Ask(BlockRequest request) => host.Decide(Me, request, Player, Nobody);

        private static World Floor(int width = 20)
        {
            var world = new World(width, 20);
            for (int x = 0; x < width; x++)
                world[new Spot(x, 9)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            return world;
        }

        private static void AssertEqual(World expected, World actual)
        {
            for (int x = 0; x < expected.Width; x++)
                for (int y = 0; y < expected.Height; y++)
                    Assert.AreEqual(expected[new Spot(x, y)], actual[new Spot(x, y)], $"at {new Spot(x, y)}");
        }

        private sealed class RandomGame
        {
            public const int Players = 4;
            private const int Size = 10;
            private static readonly BlockKind[] Kinds = { BlockKind.Stone, BlockKind.Timber, BlockKind.HardStone };

            public readonly World Truth = new World(Size, Size);
            public readonly World[] Mine = new World[Players];
            public readonly List<Refusal> Answers = new List<Refusal>();
            public int TimesDifferent, TimesLeft, TimesOvertaken;

            private readonly Random random;
            private readonly BlockHost host;
            private readonly BlockGuess[] guesses = new BlockGuess[Players];
            private readonly Line[] toHost = new Line[Players], toGuest = new Line[Players];
            // Where each player is on their own PC, and where the Host sees them. The last body is the Mob.
            private readonly Body[] places = new Body[Players + 1], seen = new Body[Players + 1];

            // The books are kept apart from the code under test. A request is a promise of at most one Block, however
            // often it comes: so digs and placings are counted for each request once, whatever the Host said.
            private readonly Dictionary<BlockKind, int> madeByTheWorld = new Dictionary<BlockKind, int>();
            private readonly Dictionary<(int Player, int Visit, int Number), (BlockKind Kind, int Change)> books =
                new Dictionary<(int, int, int), (BlockKind, int)>();
            private readonly int[] visit = new int[Players], highest = new int[Players];
            private int now, hostNumber;

            public RandomGame(int seed)
            {
                random = new Random(seed);
                host = new BlockHost(Truth);
                for (int guest = 0; guest < Players; guest++)
                {
                    Mine[guest] = new World(Size, Size);
                    guesses[guest] = new BlockGuess(Mine[guest]);
                    toHost[guest] = new Line();
                    toGuest[guest] = new Line();
                }
                foreach (Spot spot in AllSpots().Where(_ => random.Next(2) == 0))
                {
                    var block = new Block(Kinds[random.Next(Kinds.Length)], wall: WallKind.Stone);
                    Truth[spot] = block;
                    foreach (World world in Mine)
                        world[spot] = block;
                    Made(block.Kind, 1);
                }
                for (int i = 0; i < places.Length; i++)
                    places[i] = seen[i] = Somewhere();
            }

            public void Tick(bool quiet)
            {
                now++;
                for (int player = 0; player < Players; player++)
                {
                    toHost[player].Deliver(now);
                    toGuest[player].Deliver(now);
                }
                if (quiet)
                    return;

                for (int i = 0; i < places.Length; i++)
                {
                    if (random.Next(4) == 0)
                        seen[i] = places[i];
                    if (random.Next(20) == 0)
                        places[i] = Somewhere();
                }
                if (random.Next(3) == 0)
                    ChangeByItself();
                HostActs();
                for (int guest = 1; guest < Players; guest++)
                {
                    if (random.Next(400) == 0)
                        LeaveAndComeBack(guest);
                    GuestActs(guest);
                    if (AllSpots().Any(spot => Truth[spot] != Mine[guest][spot]))
                        TimesDifferent++;
                }
            }

            public void AssertEveryBlockIsAccountedFor()
            {
                foreach (BlockKind kind in Kinds)
                    Assert.AreEqual(madeByTheWorld[kind] + books.Values.Where(entry => entry.Kind == kind).Sum(entry => entry.Change),
                        AllSpots().Count(spot => Truth[spot].Kind == kind), $"{kind} left");
            }

            // The connection takes everything on its way along. Back again, the Guest gets the World as it is.
            private void LeaveAndComeBack(int guest)
            {
                TimesLeft++;
                host.Forget(guest);
                visit[guest]++;
                highest[guest] = 0;
                toHost[guest] = new Line();
                toGuest[guest] = new Line();
                Mine[guest] = new World(Size, Size);
                foreach (Spot spot in AllSpots())
                    Mine[guest][spot] = Truth[spot];
                guesses[guest] = new BlockGuess(Mine[guest]);
            }

            private void HostActs()
            {
                Spot spot = AnySpot();
                Body at = places[0];
                BlockRequest request = random.Next(2) == 0
                    ? BlockRequest.Dig(++hostNumber, spot, at.X, at.Y, 7, Truth[spot])
                    : BlockRequest.Place(++hostNumber, spot, at.X, at.Y, AnyKind(), AnyShape());
                seen[0] = at;
                if (random.Next(4) == 0)
                    Decide(0, request);
            }

            private void GuestActs(int guest)
            {
                if (random.Next(3) != 0)
                    return;
                BlockRequest request;
                Refusal refusal = random.Next(2) == 0
                    ? guesses[guest].Dig(AnySpot(), 7, places[guest], out request)
                    : guesses[guest].Place(AnySpot(), AnyKind(), AnyShape(), places[guest], Nobody, out request);
                if (refusal != Refusal.None)
                    return;
                for (int times = random.Next(5) == 0 ? 2 : 1; times > 0; times--)
                    toHost[guest].Send(now + random.Next(1, 12), () => Decide(guest, request), mayOvertake: random.Next(4) == 0);
            }

            private void Decide(int player, BlockRequest request)
            {
                Block before = Truth[request.Spot];
                bool isLate = request.Number <= highest[player];
                highest[player] = Math.Max(highest[player], request.Number);

                BlockAnswer answer = host.Decide(player, request, seen[player], seen.Where((_, i) => i != player).ToArray());
                Answers.Add(answer.Refusal);
                bool isYes = answer.Refusal == Refusal.None;
                var name = (player, visit[player], request.Number);
                if (isLate)
                {
                    Assert.AreEqual(Refusal.AlreadyAnswered, answer.Refusal, $"request {name}");
                    if (!books.ContainsKey(name))
                        TimesOvertaken++;
                }
                Assert.AreEqual(isYes && request.IsDig ? before.Kind : BlockKind.None, answer.CameOut, $"what came out for {name}");
                if (!isYes)
                    Assert.AreEqual(before, Truth[request.Spot], $"changed by a no to {name}");
                if (!books.ContainsKey(name))
                    books[name] = !isYes ? (BlockKind.None, 0) : request.IsDig ? (before.Kind, -1) : (request.Kind, 1);
                if (isYes)
                    Tell(answer.Spot, answer.Truth, except: player);
                if (player != 0)
                    toGuest[player].Send(now + random.Next(1, 12), () => guesses[player].Hear(answer));
            }

            private void ChangeByItself()
            {
                Spot spot = AnySpot();
                Block before = Truth[spot];
                Block after = random.Next(4) switch
                {
                    0 => before.Turned((Sickness)random.Next(3)),
                    1 => before.Switched(!before.IsOff),
                    2 => before.Dug(),
                    _ => new Block(AnyKind(), wall: before.Wall),
                };
                if (before.Kind == BlockKind.None && after.Kind == BlockKind.None)
                    return;
                Truth[spot] = after;
                Made(before.Kind, -1);
                Made(after.Kind, 1);
                Tell(spot, after, except: 0);
            }

            private void Tell(Spot spot, Block truth, int except)
            {
                for (int guest = 1; guest < Players; guest++)
                {
                    BlockGuess listener = guesses[guest];
                    if (guest != except)
                        toGuest[guest].Send(now + random.Next(1, 12), () => listener.Hear(spot, truth));
                }
            }

            private void Made(BlockKind kind, int change)
            {
                madeByTheWorld.TryGetValue(kind, out int count);
                madeByTheWorld[kind] = count + change;
            }

            private Body Somewhere() => new Body(3 + 4 * (float)random.NextDouble(), 3 + 4 * (float)random.NextDouble(), 0.8f, 0.8f);
            private Spot AnySpot() => new Spot(random.Next(Size), random.Next(Size));
            private BlockKind AnyKind() => Kinds[random.Next(Kinds.Length)];
            private BlockShape AnyShape() => random.Next(3) == 0 ? BlockShape.Half : BlockShape.Full;
            private static IEnumerable<Spot> AllSpots() =>
                from x in Enumerable.Range(0, Size) from y in Enumerable.Range(0, Size) select new Spot(x, y);
        }

        // One way between two PCs: late, and in order unless a message may overtake the others.
        private sealed class Line
        {
            private readonly List<(int When, Action What)> messages = new List<(int, Action)>();
            private int last;

            public void Send(int when, Action what, bool mayOvertake = false)
            {
                if (!mayOvertake)
                    when = last = Math.Max(last, when);
                messages.Add((when, what));
            }

            public void Deliver(int now)
            {
                (int When, Action What)[] due = messages.Where(message => message.When <= now).OrderBy(message => message.When).ToArray();
                messages.RemoveAll(message => message.When <= now);
                foreach ((_, Action what) in due)
                    what();
            }
        }
    }
}
