using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>ChunkSender and ArrivedChunks together, over a pretend line with 150 ms round trip.</summary>
    public sealed class SendingTests
    {
        private const double OneWay = 0.075, Tick = 0.02;

        // docs/sandbox/technical-plan.md plans with 1,500 bytes for a Chunk of a built-up Base, and ticket #39 asks
        // for a late Guest to stand in the right World within 5 seconds.
        [Test]
        public void AJoiningGuestHasTheFiveByFiveOfABuiltUpBaseWithinFiveSeconds()
        {
            var truth = new World(320, 320);
            var random = new Random(1);
            var near = truth.Chunks.Where(chunk => chunk.X >= 2 && chunk.X <= 6 && chunk.Y >= 2 && chunk.Y <= 6).ToList();
            foreach (Chunk chunk in near)
                while (truth.Pack(chunk).Length < 1500)
                    for (int i = 0; i < 40; i++)
                        truth[new Spot(chunk.Corner.X + random.Next(32), chunk.Corner.Y + random.Next(32))] =
                            new Block((BlockKind)random.Next(2, 9), (BlockShape)random.Next(6), WallKind.Stone);

            var sender = new ChunkSender(truth, Furnished(truth, near, random));
            var mine = new World(320, 320);
            var arrived = new ArrivedChunks(mine, new WorldObjects(mine));
            var line = new Line();
            var guest = new Body(144, 144, 0.8f, 0.8f);

            // The Host hears of the Guest one way later, and asks no more often than four times a second.
            double now = 0;
            for (int tick = 0; near.Any(chunk => !arrived.Has(chunk)); tick++)
            {
                now = tick * 0.25;
                Assert.Less(now, 10, "they never all arrive");
                line.Deliver(now);
                for (byte[] packed; (packed = sender.Next(guest, now + OneWay, out Chunk chunk)) != null;)
                {
                    Chunk announced = chunk;
                    byte[] sent = packed;
                    line.Send(now + OneWay + OneWay, () => arrived.Receive(announced, sent));
                }
            }

            Assert.Less(now, 5);
        }

        /// <summary>In each Chunk of the Base twelve lamps and a chest that is full.</summary>
        private static WorldObjects Furnished(World truth, List<Chunk> near, Random random)
        {
            var objects = new WorldObjects(truth);
            foreach (Chunk chunk in near)
            {
                for (int i = 0; i < 12; i++)
                    objects.Put(new WorldObject(new Thing(ItemKind.Lamp, colour: (byte)random.Next(28)), new Spot(chunk.Corner.X + 2 * i, chunk.Corner.Y + random.Next(32))));
                var chest = new WorldObject(ItemKind.Chest, new Spot(chunk.Corner.X + 31, chunk.Corner.Y));
                for (int place = 0; place < Chest.Places; place++)
                    chest.Chest.Put(place, new Stack((ItemKind)random.Next(1, 30), 1));
                objects.Put(chest);
            }
            return objects;
        }

        // Everybody digs and places all the time while the World is being sent, the World changes by itself, Guests
        // dash about, are carried far away, leave and come back, and some ask for Spots they have not got. Some copies
        // arrive damaged and are asked for again, and now and then a Guest asks again for a Chunk that it has.
        [Test]
        public void EverySpotInEveryArrivedChunkEndsUpTheSame([Range(1, 12)] int seed)
        {
            var game = new Game(seed);
            for (int tick = 0; tick < 1500; tick++)
                game.Play();
            for (int tick = 0; tick < 250; tick++)
                game.Settle();

            game.AssertTheSame();

            // Otherwise the game was too tame to prove anything.
            Assert.Greater(game.ChunksSent, 100, $"seed {seed}: Chunks sent");
            Assert.Greater(game.ChangesSent, 100, $"seed {seed}: changed Spots sent");
            Assert.Greater(game.ChangesLeftForTheirChunk, 100, $"seed {seed}: changes left for their Chunk");
            Assert.Greater(game.RefusedForUnknownGround, 0, $"seed {seed}: digs and placings refused for unknown ground");
            Assert.Greater(game.AskedForWhatTheyHaveNotGot, 0, $"seed {seed}: requests for Spots they have not got");
            Assert.Greater(game.StoppedAtAnEdge, 0, $"seed {seed}: moves stopped at an edge");
            Assert.Greater(game.HeldStill, 0, $"seed {seed}: moves held still");
            Assert.Greater(game.TimesLeft, 0, $"seed {seed}: times a Guest left");
            Assert.Greater(game.CopiesRefused, 0, $"seed {seed}: damaged copies");
            Assert.Greater(game.SentAgain, 0, $"seed {seed}: Chunks to be sent again");
            Assert.Greater(game.AskedAgainForOneTheyHave, 0, $"seed {seed}: asked again for a Chunk they have");
            Assert.Greater(game.ObjectChangesSent, 100, $"seed {seed}: changed objects sent");
            Assert.Greater(game.ObjectsAtTheEnd, 20, $"seed {seed}: objects that Guests have");
        }

        private sealed class Game
        {
            private const int Width = 330, Height = 170, Guests = 3;
            private static readonly BlockKind[] Kinds = { BlockKind.Stone, BlockKind.Timber, BlockKind.Rubble };

            public int ChunksSent, ChangesSent, ChangesLeftForTheirChunk, RefusedForUnknownGround,
                AskedForWhatTheyHaveNotGot, StoppedAtAnEdge, HeldStill, TimesLeft, CopiesRefused, SentAgain,
                AskedAgainForOneTheyHave, ObjectChangesSent, ObjectsAtTheEnd;

            private bool quiet;

            private readonly int seed;
            private readonly Random random;
            private readonly World truth = new World(Width, Height);
            private readonly WorldObjects trueObjects;
            private readonly BlockHost host;
            private readonly Guest[] guests = new Guest[Guests];
            private Body hostAt;
            private int hostNumber;
            private double now;

            private sealed class Guest
            {
                public int Number;
                public World Mine;
                public WorldObjects Objects;
                public ArrivedChunks Arrived;
                public BlockGuess Guess;
                public ChunkSender Sender;
                public Line ToHost, ToGuest;
                // Chunks of which a damaged copy came, and Chunks they had when they asked again.
                public HashSet<Chunk> Spoiled, AskedThoughHeld;
                // Where they are on their own PC, where the Host thinks they are, and how fast they go.
                public Body At, Seen;
                public float Across, Up;
            }

            public Game(int seed)
            {
                this.seed = seed;
                random = new Random(seed);
                host = new BlockHost(truth);
                trueObjects = new WorldObjects(truth);
                for (int x = 0; x < Width; x++)
                    for (int y = 0; y < Height; y++)
                        if (random.Next(3) == 0)
                            truth[new Spot(x, y)] = new Block(AnyKind(), wall: WallKind.Stone);
                hostAt = Somewhere();
                for (int i = 0; i < Guests; i++)
                {
                    guests[i] = new Guest { Number = i + 1 };
                    Join(guests[i]);
                }
            }

            private void Join(Guest guest)
            {
                guest.Mine = new World(Width, Height);
                guest.Objects = new WorldObjects(guest.Mine);
                guest.Arrived = new ArrivedChunks(guest.Mine, guest.Objects);
                guest.Guess = new BlockGuess(guest.Mine, guest.Arrived.IsUnknown);
                guest.Sender = new ChunkSender(truth, trueObjects);
                guest.ToHost = new Line();
                guest.ToGuest = new Line();
                guest.Spoiled = new HashSet<Chunk>();
                guest.AskedThoughHeld = new HashSet<Chunk>();
                guest.At = guest.Seen = Somewhere();
                host.Forget(guest.Number);
            }

            public void Play()
            {
                Deliver();
                for (int i = 0; i < 3; i++)
                    ChangeByItself();
                ChangeAnObject();
                HostDigsOrPlaces();
                foreach (Guest guest in guests)
                {
                    if (random.Next(600) == 0)
                    {
                        TimesLeft++;
                        Join(guest);
                    }
                    Walk(guest);
                    DigOrPlace(guest);
                    AskForWhatIsNotThere(guest);
                    AskAgainForOneTheyHave(guest);
                }
                Send();
            }

            /// <summary>Nobody does anything more, and what is on its way arrives.</summary>
            public void Settle()
            {
                quiet = true;
                Deliver();
                Send();
            }

            public void AssertTheSame()
            {
                foreach (Guest guest in guests)
                {
                    foreach (Chunk chunk in truth.Chunks)
                    {
                        string which = $"seed {seed}, Guest {guest.Number}, {chunk}";
                        // One they had and asked for again is out of date only until they come near it.
                        if (!guest.Sender.HasSent(chunk))
                        {
                            Assert.IsTrue(!guest.Arrived.Has(chunk) || guest.AskedThoughHeld.Contains(chunk), which);
                            continue;
                        }
                        Assert.IsTrue(guest.Arrived.Has(chunk), $"{which} was sent and never arrived");
                        Assert.AreEqual(trueObjects.Pack(chunk), guest.Objects.Pack(chunk), $"{which}: its objects");
                        ObjectsAtTheEnd += guest.Objects.All.Count(it => Chunk.Of(it.Spot) == chunk);
                        for (int x = chunk.Corner.X; x < chunk.Corner.X + Chunk.Size; x++)
                            for (int y = chunk.Corner.Y; y < chunk.Corner.Y + Chunk.Size; y++)
                                if (truth[new Spot(x, y)] != guest.Mine[new Spot(x, y)])
                                    Assert.Fail($"seed {seed}, Guest {guest.Number}, {new Spot(x, y)}: the Host has " +
                                        $"{truth[new Spot(x, y)]}, the Guest {guest.Mine[new Spot(x, y)]}");
                    }
                    Assert.IsTrue(guest.Arrived.Has(guest.At), $"seed {seed}, Guest {guest.Number} stands in unknown ground");
                }
            }

            private void Deliver()
            {
                now += Tick;
                foreach (Guest guest in guests)
                {
                    guest.ToHost.Deliver(now);
                    guest.ToGuest.Deliver(now);
                }
            }

            private void Send()
            {
                foreach (Guest guest in guests)
                    for (byte[] packed; (packed = guest.Sender.Next(guest.Seen, now, out Chunk chunk)) != null;)
                    {
                        ChunksSent++;
                        var sent = (byte[])packed.Clone();
                        if (!quiet && random.Next(20) == 0)
                            sent[sent.Length / 2]++;
                        Take(guest, chunk, sent);
                    }
            }

            private void Take(Guest guest, Chunk announced, byte[] sent)
            {
                ArrivedChunks arrived = guest.Arrived;
                ChunkSender sender = guest.Sender;
                HashSet<Chunk> spoiled = guest.Spoiled;
                ToGuest(guest, () =>
                {
                    try
                    {
                        arrived.Receive(announced, sent);
                    }
                    catch (InvalidDataException)
                    {
                        CopiesRefused++;
                        spoiled.Add(announced);
                        guest.ToHost.Send(Later(), () => AskAgain(sender, announced));
                    }
                });
            }

            private void AskAgain(ChunkSender sender, Chunk chunk)
            {
                if (sender.AskAgain(chunk))
                    SentAgain++;
            }

            private void AskAgainForOneTheyHave(Guest guest)
            {
                Chunk chunk = Chunk.Of(Near(guest.At, 40));
                if (random.Next(50) != 0 || !guest.Arrived.Has(chunk))
                    return;
                AskedAgainForOneTheyHave++;
                guest.AskedThoughHeld.Add(chunk);
                ChunkSender sender = guest.Sender;
                guest.ToHost.Send(Later(), () => AskAgain(sender, chunk));
            }

            private void Walk(Guest guest)
            {
                if (random.Next(100) == 0)
                {
                    // A fall, a lamp or the Long Thread, and they dash off before the ground has come.
                    guest.At = Somewhere();
                    guest.Across = random.Next(2) == 0 ? 22 : -22;
                    guest.Up = -22;
                }
                else if (random.Next(100) == 0)
                {
                    guest.Across = random.Next(-22, 23);
                    guest.Up = random.Next(-30, 23);
                }

                Body from = guest.At;
                // Walking rarely catches up with what is sent. Now and then one step is enormous, as after a hitch.
                float seconds = random.Next(50) == 0 ? 10 : (float)Tick;
                float x = Math.Clamp(from.X + guest.Across * seconds, 0.4f, Width - 0.4f);
                float y = Math.Clamp(from.Y + guest.Up * seconds, 0.4f, Height - 0.4f);
                Body to = guest.Arrived.Move(from, x, y);

                if (!guest.Arrived.Has(from))
                {
                    HeldStill++;
                    Assert.AreEqual((from.X, from.Y), (to.X, to.Y), $"seed {seed}: moved in unknown ground");
                }
                else
                {
                    if (to.X != x || to.Y != y)
                        StoppedAtAnEdge++;
                    // The whole way, across and then up or down.
                    for (int step = 0; step <= 32; step++)
                    {
                        Assert.IsTrue(guest.Arrived.Has(new Body(from.X + (to.X - from.X) * step / 32, from.Y, 0.8f, 0.8f)), $"seed {seed}");
                        Assert.IsTrue(guest.Arrived.Has(new Body(to.X, from.Y + (to.Y - from.Y) * step / 32, 0.8f, 0.8f)), $"seed {seed}");
                    }
                }
                guest.At = to;
                guest.ToHost.Send(Later(), () => guest.Seen = to);
            }

            private void DigOrPlace(Guest guest)
            {
                Spot spot = Near(guest.At);
                BlockRequest request;
                Refusal refusal = random.Next(2) == 0
                    ? guest.Guess.Dig(spot, 7, guest.At, out request)
                    : guest.Guess.Place(spot, AnyKind(), BlockShape.Full, guest.At, new Body[0], out request);
                if (refusal == Refusal.Protected && guest.Arrived.IsUnknown(spot))
                    RefusedForUnknownGround++;
                if (refusal != Refusal.None)
                    return;
                Assert.IsFalse(guest.Arrived.IsUnknown(spot), $"seed {seed}: changed unknown ground");
                guest.ToHost.Send(Later(), () => Decide(guest, request));
            }

            // A Guest whose game does not look first. It uses numbers that its own requests do not reach.
            private void AskForWhatIsNotThere(Guest guest)
            {
                Spot spot = Near(guest.At);
                if (random.Next(5) != 0 || guest.Sender.HasSent(spot) || !truth.Contains(spot))
                    return;
                AskedForWhatTheyHaveNotGot++;
                BlockRequest request = BlockRequest.Place(0, spot, guest.At.X, guest.At.Y, AnyKind(), BlockShape.Full);
                guest.ToHost.Send(Later(), () =>
                {
                    host.Forget(-guest.Number);
                    Answer(guest, host.Decide(-guest.Number, request, guest.Seen, new Body[0]));
                });
            }

            private void HostDigsOrPlaces()
            {
                if (random.Next(100) == 0)
                    hostAt = Somewhere();
                Spot spot = Near(hostAt);
                BlockRequest request = random.Next(2) == 0
                    ? BlockRequest.Dig(++hostNumber, spot, hostAt.X, hostAt.Y, 7, truth[spot])
                    : BlockRequest.Place(++hostNumber, spot, hostAt.X, hostAt.Y, AnyKind(), BlockShape.Full);
                BlockAnswer answer = host.Decide(0, request, hostAt, new Body[0]);
                if (answer.Refusal == Refusal.None)
                    Tell(answer.Spot, except: null);
            }

            private void Decide(Guest guest, BlockRequest request) =>
                Answer(guest, host.Decide(guest.Number, request, guest.Seen, new Body[0]));

            private void Answer(Guest guest, BlockAnswer answer)
            {
                if (answer.Refusal == Refusal.None)
                    Tell(answer.Spot, except: guest);
                BlockGuess guess = guest.Guess;
                ToGuest(guest, () => guess.Hear(answer));
            }

            // Where most changes fall: round the players, where somebody is about to be sent them.
            private void ChangeByItself()
            {
                Spot spot = Near(random.Next(2) == 0 ? guests[random.Next(Guests)].Seen : Somewhere(), 80);
                if (!truth.Contains(spot))
                    return;
                Block before = truth[spot];
                truth[spot] = before.Kind == BlockKind.None ? new Block(AnyKind(), wall: before.Wall) : before.Dug();
                Tell(spot, except: null);
            }

            // A pot or a high tree comes, breaks or is felled, or something changes in a chest. Many stand over an edge.
            private void ChangeAnObject()
            {
                Spot spot = Near(random.Next(2) == 0 ? guests[random.Next(Guests)].Seen : Somewhere(), 40);
                WorldObject there = trueObjects[spot];
                if (there == null)
                {
                    int kind = random.Next(3);
                    there = kind == 0 ? new WorldObject(ItemKind.Chest, spot) : kind == 1 ? new WorldObject(ObjectKind.Pot, spot)
                        : new WorldObject(ObjectKind.Tree, spot, random.Next(1, 33));
                    if (!there.Spots.All(one => truth.Contains(one) && trueObjects[one] == null))
                        return;
                    trueObjects.Put(there);
                }
                else if (there.Chest != null)
                    there.Chest.Put(random.Next(Chest.Places), new Stack(ItemKind.Stone, random.Next(1, 999)));
                else
                    trueObjects.UseUp(spot, there.Kind);

                Chunk chunk = Chunk.Of(there.Spot);
                byte[] all = trueObjects.Pack(chunk);
                foreach (Guest guest in guests.Where(guest => guest.Sender.HasSent(chunk)))
                {
                    ObjectChangesSent++;
                    ArrivedChunks arrived = guest.Arrived;
                    ToGuest(guest, () => arrived.ReceiveObjects(chunk, all));
                }
            }

            private void Tell(Spot spot, Guest except)
            {
                Block now = truth[spot];
                foreach (Guest guest in guests)
                {
                    if (guest == except)
                        continue;
                    if (!guest.Sender.HasSent(spot))
                    {
                        ChangesLeftForTheirChunk++;
                        continue;
                    }
                    ChangesSent++;
                    ArrivedChunks arrived = guest.Arrived;
                    BlockGuess guess = guest.Guess;
                    HashSet<Chunk> spoiled = guest.Spoiled;
                    ToGuest(guest, () =>
                    {
                        Assert.IsTrue(arrived.Has(Chunk.Of(spot)) || spoiled.Contains(Chunk.Of(spot)),
                            $"seed {seed}: the change at {spot} came before its Chunk");
                        guess.Hear(spot, now);
                    });
                }
            }

            private void ToGuest(Guest guest, Action what) => guest.ToGuest.Send(Later(), what);

            // Now and then a message is lost and sent again, which only makes it late, and everything behind it.
            // Once in a long while the line stands still for a second.
            private double Later() => now + OneWay + (random.Next(500) == 0 ? 1 : random.Next(50) == 0 ? 0.045 : 0);

            private Body Somewhere() =>
                new Body(1 + (Width - 2) * (float)random.NextDouble(), 1 + (Height - 2) * (float)random.NextDouble(), 0.8f, 0.8f);

            private Spot Near(Body body, int far = 5) =>
                new Spot((int)body.X + random.Next(-far, far + 1), (int)body.Y + random.Next(-far, far + 1));

            private BlockKind AnyKind() => Kinds[random.Next(Kinds.Length)];
        }

        // One way between two PCs: late, and in the order sent.
        private sealed class Line
        {
            private readonly Queue<(double When, Action What)> messages = new Queue<(double, Action)>();
            private double last;

            public void Send(double when, Action what)
            {
                last = Math.Max(last, when);
                messages.Enqueue((last, what));
            }

            public void Deliver(double now)
            {
                while (messages.Count > 0 && messages.Peek().When <= now)
                    messages.Dequeue().What();
            }
        }
    }
}
