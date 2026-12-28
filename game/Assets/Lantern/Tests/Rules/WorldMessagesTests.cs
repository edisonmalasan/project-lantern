using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>WorldHost and WorldGuest together, over pretend lines with 150 ms there and back and 2% lost (#61).</summary>
    public sealed partial class WorldMessagesTests
    {
        private const double Tick = 0.02;
        private const int Ground = 150;

        private World truth;
        private SavedWorld harbour;
        private WorldObjects objects;
        private LooseItems loose;
        private Visits visits;
        private WorldHost host;
        private double now;
        private readonly List<Pc> pcs = new List<Pc>();

        /// <summary>A Guest's PC with its two lines.</summary>
        private sealed class Pc
        {
            public int Player;
            public SavedCharacter Character;
            public WorldGuest Guest;
            public PretendLine ToHost, ToGuest;
            public Body Body;
            /// <summary>Called inside each send of the Host to this PC.</summary>
            public Action<byte[]> WhileTold;
        }

        [SetUp]
        public void AWorldWithGroundBelowAndSkyAbove() => MakeWorld(320);

        /// <summary>A new World of this width, with its own Host and nobody in it yet.</summary>
        private void MakeWorld(int width)
        {
            pcs.Clear();
            now = 0;
            truth = new World(width, 320) { SkyFrom = 200 };
            for (int y = 0; y < Ground; y++)
                for (int x = 0; x < truth.Width; x++)
                    truth[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            harbour = new SavedWorld(Guid.NewGuid(), "Old Harbour", truth);
            objects = harbour.Objects;
            visits = harbour.Visits;
            loose = harbour.Loose;
            host = new WorldHost(harbour);
        }

        private Pc Connect(int player, float x = 160.5f, SavedCharacter character = null, int seed = 1)
        {
            var pc = new Pc { Player = player, Body = new Body(x, Ground + 0.4f, 0.8f, 0.8f) };
            pc.Character = character ?? NewCharacter("Reed");
            pc.ToHost = new PretendLine(seed * 100 + player, bytes => host.Hear(player, bytes));
            pc.ToGuest = new PretendLine(seed * 100 + 50 + player, bytes => pc.Guest.Hear(bytes));
            pc.Guest = new WorldGuest(pc.Character, bytes => pc.ToHost.Send(now, bytes));
            GoesWhereTheHostSays(pc);
            host.Connect(player, bytes =>
            {
                pc.ToGuest.Send(now, bytes);
                pc.WhileTold?.Invoke(bytes);
            });
            host.See(player, pc.Body);
            pcs.Add(pc);
            return pc;
        }

        private Pc Joined(int player, float x = 160.5f, SavedCharacter character = null, int seed = 1)
        {
            Pc pc = Connect(player, x, character, seed);
            pc.Guest.Join();
            Play(5);
            Assert.IsTrue(pc.Guest.IsIn, "they are let in");
            Assert.IsTrue(pc.Guest.Ground.Has(pc.Body), "the ground under them is there");
            return pc;
        }

        private static SavedCharacter NewCharacter(string name) => new SavedCharacter(Guid.NewGuid(), name, Bag.ToStartWith());

        private void Play(double seconds)
        {
            for (double end = now + seconds; now < end;)
                PlayATick();
        }

        private void PlayATick()
        {
            now += Tick;
            foreach (Pc pc in pcs)
            {
                // The Host's own player has no line.
                pc.ToHost?.Deliver(now);
                pc.ToGuest?.Deliver(now);
            }
            host.Tick(now);
        }

        private void Leave(Pc pc)
        {
            pcs.Remove(pc);
            pc.ToHost.Cut();
            pc.ToGuest.Cut();
            host.Disconnect(pc.Player);
        }

        private void AssertTheSame(Pc pc)
        {
            CollectionAssert.AreEquivalent(
                loose.Ids.Where(id => pc.Guest.Ground == null || pc.Guest.Ground.Has(Chunk.Of(loose.At(id)))).Select(id => (id, loose[id], loose.At(id))),
                pc.Guest.Loose.Select(one => (one.Key, one.Value.Stack, one.Value.Spot)), $"player {pc.Player}: what lies loose");
            CollectionAssert.AreEqual(host.WhoIs(pc.Player).Bag.Pack(), pc.Character.Bag.Pack(), $"player {pc.Player}: the bag");
            if (pc.Guest.Ground == null)
                return;
            int arrived = 0;
            foreach (Chunk chunk in truth.Chunks.Where(pc.Guest.Ground.Has))
            {
                arrived++;
                CollectionAssert.AreEqual(truth.Pack(chunk), pc.Guest.World.Pack(chunk), $"player {pc.Player}: Blocks of {chunk}");
                CollectionAssert.AreEqual(objects.Pack(chunk), pc.Guest.Objects.Pack(chunk), $"player {pc.Player}: objects of {chunk}");
            }
            Assert.GreaterOrEqual(arrived, ChunksRound(pc.Body), "Chunks that arrived");
        }

        // How many Chunks are within 2 of where somebody is: 25, and fewer at the World's edges.
        private int ChunksRound(Body body) => ChunksAlong(body.X, truth.Width) * ChunksAlong(body.Y, truth.Height);

        private static int ChunksAlong(float at, int spots)
        {
            int mine = (int)(at / Chunk.Size);
            return Math.Min(mine + 2, (spots - 1) / Chunk.Size) - Math.Max(mine - 2, 0) + 1;
        }

        // ---- Joining

        [Test]
        public void AGuestIsLetInAndGetsTheFactsTheirBagAndTheGroundWithinFiveSeconds()
        {
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(162, Ground)));
            Pc reed = Joined(1);

            Assert.IsTrue(host.IsIn(1));
            Assert.IsTrue(visits.IsHere(reed.Character.Id));
            Assert.AreEqual((320, 320, 200), (reed.Guest.World.Width, reed.Guest.World.Height, reed.Guest.World.SkyFrom));
            CollectionAssert.AreEqual(Bag.ToStartWith().Pack(), reed.Character.Bag.Pack());
            Assert.IsNotNull(reed.Guest.Objects[new Spot(162, Ground)], "the lamp");
            AssertTheSame(reed);
        }

        [Test]
        public void HostAndGuestCountTheSameLandWhateverIsDugAndPlaced()
        {
            const LandKind Whitewood = (LandKind)101;
            var table = new LandTable(new Land(Whitewood, LandLine.Large, 300, new[] { BlockKind.Silt }));
            // They stand 47 rows over the lowest ground: the window lies as far below them as it ever does.
            truth.LowestGround = Ground - 47;
            truth.Fix(LandKind.SunkCity, new Area(10, 20, 30, 40));
            for (int i = 0; i < 299; i++)
                truth[new Spot(136 + i % 49, Ground - 60 + i / 49)] = new Block(BlockKind.Silt);
            Pc reed = Joined(1);
            var spot = new Spot(160, Ground);
            var shown = new LandShown(reed.Guest.World, reed.Guest.Objects, reed.Guest.Ground, table);

            Assert.AreEqual((Ground - 47, "SunkCity (10, 20) to (39, 59)"), (reed.Guest.World.LowestGround, reed.Guest.World.FixedPlaces.Single().ToString()));
            Assert.AreEqual(new LandHere(LandKind.LongMeadow), shown.Look(spot), "all of the window has arrived");
            Assert.AreEqual(new LandHere(LandKind.LongMeadow), table.At(truth, objects, spot));

            truth[new Spot(184, Ground - 60 + 32)] = new Block(BlockKind.Silt);
            host.Changed(new Spot(184, Ground - 60 + 32));
            Play(1);

            Assert.AreEqual(new LandHere(Whitewood), table.At(truth, objects, spot));
            Assert.AreEqual(new LandHere(Whitewood), shown.Look(spot));
        }

        [Test]
        public void TheBagThatTheWorldKeptComesBackWithThem()
        {
            Pc reed = Joined(1);
            Leave(reed);
            var bag = new Bag();
            bag.Add(new Stack(ItemKind.Stone, 7));
            // Their PC crashed: the file still says no visit, and an older bag.
            Pc again = Joined(1, character: new SavedCharacter(reed.Character.Id, "Reed", bag));

            CollectionAssert.AreEqual(Bag.ToStartWith().Pack(), again.Character.Bag.Pack());
        }

        [Test]
        public void WhoComesBackUnderTheSameNumberAsksFromTheStartAgain()
        {
            Pc reed = Joined(1);
            foreach (int x in new[] { 159, 160, 161 })
            {
                Assert.AreEqual(Refusal.None, reed.Guest.Dig(new Spot(x, Ground - 1), reed.Body));
                Play(1);
            }
            Assert.AreEqual(Refusal.None, reed.Guest.PutObject(2, new Spot(158, Ground), reed.Body, Nobody));
            Play(1);
            Assert.IsNotNull(objects[new Spot(158, Ground)]);
            Leave(reed);

            Pc again = Joined(1, character: NewCharacter("Wick"));
            var spot = new Spot(162, Ground - 1);
            Assert.AreEqual(Refusal.None, again.Guest.Dig(spot, again.Body));
            Play(1);
            Assert.AreEqual(BlockKind.None, truth[spot].Kind, "their first request is not one of the last player's");
            Assert.AreEqual(Refusal.None, again.Guest.PutObject(2, new Spot(163, Ground), again.Body, Nobody));
            Play(1);
            Assert.IsNotNull(objects[new Spot(163, Ground)], "nor is this one");
            AssertTheSame(again);
        }

        [Test]
        public void NoChunkIsSentBeforeTheyAreIn()
        {
            Pc reed = Connect(1);
            Play(1);
            Assert.IsEmpty(reed.ToGuest.Sent);
            Assert.IsFalse(host.IsIn(1));
            reed.Guest.Join();
            Play(1);
            Assert.IsNotEmpty(reed.ToGuest.Sent);
        }

        [Test]
        public void AnotherVersionIsRefusedWithoutReadingOn()
        {
            Pc reed = Connect(1);
            reed.Guest.Join();
            byte[] hello = reed.ToHost.Sent.Single();
            reed.ToHost.Cut();
            Assert.AreEqual(64, BitConverter.ToUInt16(hello, 1), "The version sent in Hello");
            // The kind, another version, and nothing this version could read.
            host.Hear(1, new byte[] { hello[0], (byte)(hello[1] + 1), hello[2], 9, 9 });
            Play(1);

            Assert.AreEqual(JoinRefusal.OtherVersion, reed.Guest.Refused);
            Assert.IsFalse(reed.Guest.IsIn);
            Assert.IsFalse(host.IsIn(1));
        }

        [Test]
        public void AReasonThatOnlyANewerGameKnowsMeansAnotherVersion()
        {
            Pc reed = Connect(1);
            reed.Guest.Join();
            reed.ToHost.Cut();
            reed.Guest.Hear(new byte[] { 65, 200, 7, 0, 1, 2, 3 });
            Assert.AreEqual(JoinRefusal.OtherVersion, reed.Guest.Refused);
        }

        [Test]
        public void TheSameCharacterDoesNotComeInTwice()
        {
            Pc reed = Joined(1);
            Pc copy = Connect(2, character: new SavedCharacter(reed.Character.Id, "Reed", new Bag()));
            copy.Guest.Join();
            Play(1);

            Assert.AreEqual(JoinRefusal.AlreadyHere, copy.Guest.Refused);
            Assert.IsFalse(host.IsIn(2));
            Leave(copy);
            Assert.IsTrue(visits.IsHere(reed.Character.Id), "the first one stays");
        }

        [Test]
        public void ADamagedCharacterIsRefusedAndNotAskedAgain()
        {
            Pc reed = Connect(1);
            reed.Guest.Join();
            byte[] hello = reed.ToHost.Sent.Single();
            reed.ToHost.Cut();
            var damaged = (byte[])hello.Clone();
            damaged[hello.Length / 2] ^= 1;
            host.Hear(1, damaged);
            host.Hear(1, hello);
            Play(1);

            Assert.AreEqual(JoinRefusal.CharacterUnreadable, reed.Guest.Refused);
            Assert.IsFalse(host.IsIn(1), "a second Hello after a no");
            Assert.AreEqual(1, reed.ToGuest.Sent.Count);
        }

        [Test]
        public void JoiningTwiceWithTheSameEndIsAMistakeOfTheCaller()
        {
            Pc reed = Joined(1);
            Assert.Throws<InvalidOperationException>(() => reed.Guest.Join());
        }

        [Test]
        public void JoiningAgainBeforeTheAnswerIsAMistakeToo()
        {
            Pc reed = Connect(1);
            reed.Guest.Join();
            Assert.Throws<InvalidOperationException>(() => reed.Guest.Join());
            Assert.AreEqual(1, reed.ToHost.Sent.Count);
        }

        [Test]
        public void ANoWithoutAReasonIsNone()
        {
            Pc reed = Connect(1);
            reed.Guest.Join();
            reed.Guest.Hear(new byte[] { 65 });
            reed.Guest.Hear(new byte[] { 65, 0 });
            Assert.AreEqual(JoinRefusal.None, reed.Guest.Refused);
            Play(1);
            Assert.IsTrue(reed.Guest.IsIn);
        }

        // ---- Digging

        [Test]
        public void WhoDigsHearsTheAnswerAndNotTheNewsToo()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(new Spot(161, Ground - 1), reed.Body));
            Play(1);
            Assert.AreEqual((1, 0), (Heard(reed, 68), Heard(reed, 67)));
            Assert.AreEqual((0, 1), (Heard(wick, 68), Heard(wick, 67)));

            int Heard(Pc pc, byte kind) => pc.ToGuest.Sent.Count(message => message[0] == kind);
        }

        [Test]
        public void ADugBlockIsGoneAtOnceHereThenOnTheHostThenForTheOthers()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            var spot = new Spot(161, Ground - 1);

            Assert.AreEqual(Refusal.None, reed.Guest.Dig(spot, reed.Body));
            Assert.AreEqual(BlockKind.None, reed.Guest.World[spot].Kind, "at once on their own PC");
            Assert.AreEqual(BlockKind.Stone, truth[spot].Kind, "not yet on the Host");
            Play(0.14);
            Assert.AreEqual(BlockKind.None, truth[spot].Kind, "on the Host after one way");
            Play(0.14);
            Assert.AreEqual(BlockKind.None, wick.Guest.World[spot].Kind, "for the others after two");
            Assert.AreEqual(WallKind.Stone, wick.Guest.World[spot].Wall);
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void ANoPutsTheTruthBack()
        {
            Pc reed = Joined(1);
            var spot = new Spot(161, Ground - 1);
            // It turned to hard ground, and the news is still on its way.
            truth[spot] = new Block(BlockKind.HardStone);
            host.Changed(spot);
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(spot, reed.Body));
            Play(1);

            Assert.AreEqual(new Block(BlockKind.HardStone), truth[spot]);
            Assert.AreEqual(truth[spot], reed.Guest.World[spot]);
        }

        [Test]
        public void TheHostLooksAtItsOwnCopyOfThePick()
        {
            var spot = new Spot(161, Ground - 1);
            truth[spot] = new Block(BlockKind.HardStone);
            Pc cheat = Joined(1);
            Assert.AreEqual(Refusal.PickTooWeak, cheat.Guest.Dig(spot, cheat.Body));

            cheat.Character.Bag.Put(5, new Stack(ItemKind.BellPick, 1));
            Assert.IsTrue(cheat.Character.Bag.Wear(5, ItemKind.BellPick));
            Assert.AreEqual(Refusal.None, cheat.Guest.Dig(spot, cheat.Body), "their own PC believes it");
            Play(1);

            Assert.AreEqual(BlockKind.HardStone, truth[spot].Kind);
            Assert.AreEqual(BlockKind.HardStone, cheat.Guest.World[spot].Kind);
        }

        [Test]
        public void NobodyDigsWhereTheirGroundHasNotArrivedNorBeforeTheyAreIn()
        {
            Pc reed = Connect(1);
            var spot = new Spot(161, Ground - 1);
            Assert.AreEqual(Refusal.Protected, reed.Guest.Dig(spot, reed.Body));
            reed.Guest.Join();
            // Without a Tick of the Host no Chunk is sent, only the Welcome.
            reed.ToHost.Deliver(1);
            reed.ToGuest.Deliver(2);
            Assert.IsTrue(reed.Guest.IsIn);
            Assert.IsFalse(reed.Guest.Ground.Has(reed.Body));
            int sent = reed.ToHost.Sent.Count;
            Assert.AreEqual(Refusal.Protected, reed.Guest.Dig(spot, reed.Body));
            Assert.AreEqual(sent, reed.ToHost.Sent.Count);
        }

        [Test]
        public void TheSameRequestCountsOnlyOnce()
        {
            Pc reed = Joined(1);
            var spot = new Spot(161, Ground - 1);
            reed.Guest.Dig(spot, reed.Body);
            byte[] request = reed.ToHost.Sent.Last();
            Play(1);
            int answers = reed.ToGuest.Sent.Count;
            truth[spot] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            host.Hear(1, request);

            Assert.AreEqual(BlockKind.Stone, truth[spot].Kind);
            Assert.AreEqual(answers, reed.ToGuest.Sent.Count, "it is not even answered");
        }

        [Test]
        public void ARequestFromTheLastStayIsNotTakenForOneOfThis()
        {
            Pc reed = Joined(1);
            Leave(reed);
            var spot = new Spot(161, Ground - 1);
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(spot, reed.Body));
            byte[] late = reed.ToHost.Sent.Last();

            Pc again = Joined(1, character: new SavedCharacter(reed.Character.Id, "Reed", new Bag()));
            host.Hear(1, late);
            Assert.AreEqual(BlockKind.Stone, truth[spot].Kind);

            // Their own first request of this stay counts, though it has the same number.
            Assert.AreEqual(Refusal.None, again.Guest.Dig(spot, again.Body));
            Play(1);
            Assert.AreEqual(BlockKind.None, truth[spot].Kind);
            AssertTheSame(again);
        }

        [Test]
        public void AChangeInAChunkTheyDoNotHaveIsNotSent()
        {
            Pc reed = Joined(1);
            var far = new Spot(5, 5);
            int sent = reed.ToGuest.Sent.Count;
            truth[far] = truth[far].Dug();
            host.Changed(far);
            Assert.AreEqual(sent, reed.ToGuest.Sent.Count);

            var near = new Spot(161, Ground - 1);
            truth[near] = truth[near].Turned(Sickness.Hush);
            host.Changed(near);
            Assert.AreEqual(sent + 1, reed.ToGuest.Sent.Count);
            Play(1);
            AssertTheSame(reed);
        }

        // ---- Placing

        private static SavedCharacter With(params Stack[] stacks)
        {
            var bag = Bag.ToStartWith();
            for (int i = 0; i < stacks.Length; i++)
                bag.Put(10 + i, stacks[i]);
            return new SavedCharacter(Guid.NewGuid(), "Reed", bag);
        }

        private static readonly Body[] Nobody = new Body[0];

        [Test]
        public void APlacedBlockIsThereAtOnceAndLeavesTheBagWhenTheHostHasSaidYes()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 3))), wick = Joined(2, 163.5f);
            var spot = new Spot(162, Ground);

            Assert.AreEqual(Refusal.None, reed.Guest.Place(10, spot, BlockShape.RisesLeft, reed.Body, Nobody));
            Assert.AreEqual(new Block().Placed(BlockKind.Brick, BlockShape.RisesLeft), reed.Guest.World[spot]);
            Assert.AreEqual(3, reed.Character.Bag[10].Count, "it is still moving");
            Assert.AreEqual(3, host.WhoIs(1).Bag[10].Count);
            Play(0.14);
            Assert.AreEqual(2, host.WhoIs(1).Bag[10].Count);
            Assert.AreEqual(reed.Guest.World[spot], truth[spot]);
            Play(0.14);
            Assert.AreEqual(2, reed.Character.Bag[10].Count);
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void NobodyPlacesMoreThanTheyHaveHoweverSlowTheLineIs()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 1), new Stack(ItemKind.Brick, 1)));
            Assert.AreEqual(Refusal.None, reed.Guest.Place(10, new Spot(162, Ground), BlockShape.Full, reed.Body, Nobody));
            Assert.AreEqual(Refusal.None, reed.Guest.Place(10, new Spot(162, Ground + 1), BlockShape.Full, reed.Body, Nobody), "the next stack counts too");
            int sent = reed.ToHost.Sent.Count;
            Assert.AreEqual(Refusal.NotInTheBag, reed.Guest.Place(10, new Spot(162, Ground + 2), BlockShape.Full, reed.Body, Nobody));
            Assert.AreEqual(sent, reed.ToHost.Sent.Count);
            Assert.AreEqual(BlockKind.None, reed.Guest.World[new Spot(162, Ground + 2)].Kind);
            Play(1);
            Assert.AreEqual(0, reed.Character.Bag.CountOf(ItemKind.Brick));
            AssertTheSame(reed);
        }

        [Test]
        public void ANoGivesTheBlockBack()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 1)));
            var spot = new Spot(162, Ground);
            truth[spot] = new Block(BlockKind.Silt);
            host.Changed(spot);
            Assert.AreEqual(Refusal.None, reed.Guest.Place(10, spot, BlockShape.Full, reed.Body, Nobody));
            Play(1);
            Assert.AreEqual(BlockKind.Silt, reed.Guest.World[spot].Kind);
            Assert.AreEqual(Refusal.None, reed.Guest.Place(10, new Spot(159, Ground), BlockShape.Full, reed.Body, Nobody), "it may be placed elsewhere");
            Play(1);
            Assert.AreEqual(0, host.WhoIs(1).Bag.CountOf(ItemKind.Brick));
            AssertTheSame(reed);
        }

        [Test]
        public void WhatIsNotInTheHostsCopyOfTheBagIsNotPlacedAndTheTruthComesBack()
        {
            Pc cheat = Joined(1);
            cheat.Character.Bag.Put(10, new Stack(ItemKind.Brick, 50));
            Assert.AreEqual(Refusal.None, cheat.Guest.Place(10, new Spot(162, Ground), BlockShape.Full, cheat.Body, Nobody));
            Play(1);
            Assert.AreEqual(BlockKind.None, truth[new Spot(162, Ground)].Kind);
            Assert.AreEqual(0, cheat.Character.Bag.CountOf(ItemKind.Brick), "the Host's bag is the true one");
            AssertTheSame(cheat);
        }

        [Test]
        public void ThingsThatAreNoBlocksAndPlacesThatAreNoneAreRefused()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Platform, 5), new Stack(ItemKind.Timber, 5), new Stack(ItemKind.Felt, 5)));
            var spot = new Spot(162, Ground);
            int sent = reed.ToHost.Sent.Count;
            Assert.AreEqual(Refusal.CannotBePlaced, reed.Guest.Place(12, spot, BlockShape.Full, reed.Body, Nobody), "felt");
            Assert.AreEqual(Refusal.CannotBePlaced, reed.Guest.Place(10, spot, BlockShape.Full, reed.Body, Nobody), "a platform is only a platform");
            Assert.AreEqual(Refusal.CannotBePlaced, reed.Guest.Place(11, spot, BlockShape.Platform, reed.Body, Nobody), "timber is none");
            foreach (int place in new[] { -1, Bag.ToolPlace, 13, Bag.Places, 300 })
                Assert.AreEqual(Refusal.NotInTheBag, reed.Guest.Place(place, spot, BlockShape.Full, reed.Body, Nobody), place.ToString());
            Assert.AreEqual(sent, reed.ToHost.Sent.Count);
            Assert.AreEqual(Refusal.None, reed.Guest.Place(10, spot, BlockShape.Platform, reed.Body, Nobody));
            Play(1);
            Assert.AreEqual(BlockShape.Platform, truth[spot].Shape);
            AssertTheSame(reed);
        }

        [Test]
        public void TheHostLooksAtShapeAndPlaceItself()
        {
            Pc cheat = Joined(1, character: With(new Stack(ItemKind.Timber, 5)));
            var spot = new Spot(162, Ground);
            cheat.Guest.Place(10, spot, BlockShape.Full, cheat.Body, Nobody);
            byte[] place = cheat.ToHost.Sent.Last();
            cheat.ToHost.Cut();
            // Behind the kind, the stay, the number, the Spot and where they stood come the shape and the place in the bag.
            const int numberAt = 1 + 2, shapeAt = numberAt + 4 + 4 + 8, bagAt = shapeAt + 1;
            byte number = place[numberAt];
            foreach ((int at, byte wrong) in new[] { (shapeAt, (byte)BlockShape.Platform), (shapeAt, (byte)99), (bagAt, (byte)0), (bagAt, (byte)11), (bagAt, (byte)255), (bagAt + 2, (byte)255) })
            {
                var changed = (byte[])place.Clone();
                changed[at] = wrong;
                changed[numberAt] = ++number;
                host.Hear(1, changed);
                Assert.AreEqual(BlockKind.None, truth[spot].Kind, $"byte {at} is {wrong}");
            }
            Assert.AreEqual(5, host.WhoIs(1).Bag[10].Count);
        }

        [Test]
        public void NobodyIsBuiltIn()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 5))), wick = Joined(2, 163.5f);
            var mobs = new List<Body>();
            Assert.AreEqual(Refusal.SomebodyThere, reed.Guest.Place(10, new Spot(163, Ground), BlockShape.Full, reed.Body, new[] { wick.Body }));
            // Here they are not seen yet, but the Host knows.
            Assert.AreEqual(Refusal.None, reed.Guest.Place(10, new Spot(163, Ground), BlockShape.Full, reed.Body, Nobody));
            Play(1);
            Assert.AreEqual(BlockKind.None, truth[new Spot(163, Ground)].Kind);
            AssertTheSame(reed);

            host.Mobs = mobs;
            mobs.Add(new Body(162.5f, Ground + 0.5f, 1, 1));
            Assert.AreEqual(Refusal.None, reed.Guest.Place(10, new Spot(162, Ground), BlockShape.Full, reed.Body, Nobody));
            Play(1);
            Assert.AreEqual(BlockKind.None, truth[new Spot(162, Ground)].Kind, "a Mob");
            mobs.Clear();
            Assert.AreEqual(Refusal.None, reed.Guest.Place(10, new Spot(162, Ground), BlockShape.Full, reed.Body, Nobody));
            Play(1);
            Assert.AreEqual(BlockKind.Brick, truth[new Spot(162, Ground)].Kind);
        }

        [Test]
        public void ABagThatChangesByItselfIsToldToItsOwnerAndNobodyElse()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            int before = wick.ToGuest.Sent.Count;
            host.WhoIs(1).Bag.Add(new Stack(ItemKind.Felt, 4));
            Play(1);
            Assert.AreEqual(4, reed.Character.Bag.CountOf(ItemKind.Felt));
            Assert.AreEqual(before, wick.ToGuest.Sent.Count);
            int told = reed.ToGuest.Sent.Count;
            Play(1);
            Assert.AreEqual(told, reed.ToGuest.Sent.Count, "once is enough");
        }

        [Test]
        public void EveryKindOfThingIsCountedForItself()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 1), new Stack(ItemKind.Timber, 1)));
            Assert.AreEqual(Refusal.None, reed.Guest.Place(10, new Spot(162, Ground), BlockShape.Full, reed.Body, Nobody));
            Assert.AreEqual(Refusal.None, reed.Guest.Place(11, new Spot(163, Ground), BlockShape.Full, reed.Body, Nobody));
            Play(1);
            AssertTheSame(reed);
        }

        [Test]
        public void OneMayBuildWhereTheHostStillSeesOneself()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 1)));
            var stepped = new Body(162.5f, reed.Body.Y, 0.8f, 0.8f);
            Assert.AreEqual(Refusal.None, reed.Guest.Place(10, new Spot(160, Ground), BlockShape.Full, stepped, Nobody));
            Play(1);
            Assert.AreEqual(BlockKind.Brick, truth[new Spot(160, Ground)].Kind);
        }

        [Test]
        public void SomebodyTheHostDoesNotSeeYetIsInNobodysWay()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 1)));
            var wick = new WorldGuest(NewCharacter("Wick"), bytes => host.Hear(2, bytes));
            host.Connect(2, wick.Hear);
            wick.Join();
            Assert.IsTrue(wick.IsIn);
            Assert.AreEqual(Refusal.None, reed.Guest.Place(10, new Spot(162, Ground), BlockShape.Full, reed.Body, Nobody));
            Play(1);
            Assert.AreEqual(BlockKind.Brick, truth[new Spot(162, Ground)].Kind);
        }

        [Test]
        public void ANoIsToldOnlyToWhoAsked()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            truth[new Spot(161, Ground - 1)] = new Block(BlockKind.HardStone);
            int before = wick.ToGuest.Sent.Count;
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(new Spot(161, Ground - 1), reed.Body));
            Play(1);
            Assert.AreEqual(BlockKind.HardStone, reed.Guest.World[new Spot(161, Ground - 1)].Kind);
            Assert.AreEqual(before, wick.ToGuest.Sent.Count);
        }

        [Test]
        public void WhatStandsOnABlockProtectsItOnTheGuestsPcToo()
        {
            objects.Put(new WorldObject(ItemKind.Chest, new Spot(161, Ground)));
            Pc reed = Joined(1);
            int sent = reed.ToHost.Sent.Count;
            Assert.AreEqual(Refusal.Protected, reed.Guest.Dig(new Spot(161, Ground - 1), reed.Body));
            Assert.AreEqual(sent, reed.ToHost.Sent.Count);
        }

        // ---- Nothing is believed

        [Test]
        public void ASecondHelloOfSomebodyWhoIsInIsNotEvenAnswered()
        {
            Pc reed = Joined(1);
            int sent = reed.ToGuest.Sent.Count;
            host.Hear(1, reed.ToHost.Sent.First());
            Assert.AreEqual(sent, reed.ToGuest.Sent.Count);
            Assert.IsFalse(reed.ToGuest.Sent.Any(message => message[0] == 69), "the bag came with the Welcome, and once is enough");
        }

        [Test]
        public void WhoNeverAskedIsNeitherLetInNorRefused()
        {
            Pc reed = Joined(1);
            var other = new WorldGuest(new SavedCharacter(reed.Character.Id, "Reed", new Bag()), bytes => { });
            other.Hear(reed.ToGuest.Sent.First());
            other.Hear(new byte[] { 65, 2, 1, 0 });
            Assert.IsFalse(other.IsIn);
            Assert.AreEqual(JoinRefusal.None, other.Refused);

            other.Join();
            other.Hear(new byte[] { 65 });
            Assert.AreEqual(JoinRefusal.None, other.Refused, "a no that is cut off");
            other.Hear(new byte[] { 65, 0 });
            Assert.AreEqual(JoinRefusal.None, other.Refused, "a no without a reason");
            other.Hear(new byte[] { 65, 2, 1, 0 });
            Assert.AreEqual(JoinRefusal.AlreadyHere, other.Refused);
            other.Hear(reed.ToGuest.Sent.First());
            Assert.IsFalse(other.IsIn, "after a no");
        }

        [Test]
        public void PaintPotsComeWithTheCharacterFromBothPcs()
        {
            var player = NewCharacter("Reed");
            for (int colour = 1; colour <= 27; colour++)
                player.PaintPots[colour] = (byte)colour;
            Pc reed = Joined(1, character: player);
            SavedCharacter there = host.WhoIs(1);
            for (int colour = 1; colour <= 27; colour++)
            {
                Assert.AreEqual(colour, there.PaintPots[colour]);
                there.PaintPots[colour] = (byte)(30 - colour);
            }
            host.CharacterChanged(1);
            Play(1);
            for (int colour = 1; colour <= 27; colour++)
                Assert.AreEqual(30 - colour, reed.Character.PaintPots[colour]);
        }

        [Test]
        public void PaintedGroundTravelsInADigItsAnswerAndAChange()
        {
            var spot = new Spot(161, Ground - 1);
            truth[spot] = truth[spot].Painted(27).WallPainted(13);
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            Assert.AreEqual(64, BitConverter.ToUInt16(reed.ToHost.Sent.First(), 1));
            Assert.AreEqual(truth[spot], reed.Guest.World[spot]);
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(spot, reed.Body));
            byte[] dig = reed.ToHost.Sent.Last();
            Assert.AreEqual(27, dig.Length);
            CollectionAssert.AreEqual(new byte[] { 27, 13 }, dig.TakeLast(2));
            // Only the colour is wrong. The real request with the same number must still work.
            int sent = reed.ToGuest.Sent.Count;
            foreach (int at in new[] { 25, 26 })
                foreach (byte colour in new byte[] { 28, 32, 64, 128, 255 })
                {
                    var wrong = (byte[])dig.Clone();
                    wrong[at] = colour;
                    host.Hear(1, wrong);
                    Assert.AreEqual(sent, reed.ToGuest.Sent.Count, $"byte {at}, colour {colour}");
                }
            Play(1);
            var air = default(Block).Walled(WallKind.Stone).WallPainted(13);
            Assert.AreEqual(air, truth[spot]);
            Assert.AreEqual(air, reed.Guest.World[spot]);
            Assert.AreEqual(air, wick.Guest.World[spot]);
            byte[] answer = reed.ToGuest.Sent.Last(m => m[0] == 68);
            CollectionAssert.AreEqual(new byte[] { 0, 13 }, answer.Skip(16).Take(2));
            truth[spot] = air.Placed(BlockKind.Glass).Painted(25);
            host.Changed(spot);
            Play(1);
            Assert.AreEqual(truth[spot], wick.Guest.World[spot]);
        }

        [Test]
        public void BlocksAndAnswersThatThisGameDoesNotKnowChangeNothing()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            reed.Guest.Dig(new Spot(161, Ground - 1), reed.Body);
            Play(1);
            byte[] answer = reed.ToGuest.Sent.Last(message => message[0] == 68), change = wick.ToGuest.Sent.Last(message => message[0] == 67);
            Assert.AreEqual((23, 13), (answer.Length, change.Length));
            // Kind, wall, shape, marks and the two colours. In an answer also why not and what came out or down.
            foreach ((byte[] message, int at) in new[] { (change, 5), (change, 7), (change, 9), (change, 10),
                (change, 11), (change, 12), (answer, 9), (answer, 16), (answer, 17), (answer, 18), (answer, 20), (answer, 21) })
            {
                var wrong = (byte[])message.Clone();
                // Otherwise it would be air, which has neither shape nor marks.
                int block = message == change ? 5 : 10;
                wrong[block] = (byte)BlockKind.Brick;
                wrong[at] = at == block + 6 || at == block + 7 ? (byte)28 : (byte)99;
                reed.Guest.Hear(wrong);
                Assert.AreEqual(truth[new Spot(161, Ground - 1)], reed.Guest.World[new Spot(161, Ground - 1)], $"byte {at} of {message[0]}");
            }
            var known = (byte[])change.Clone();
            known[5] = (byte)BlockKind.Brick;
            reed.Guest.Hear(known);
            Assert.AreEqual(BlockKind.Brick, reed.Guest.World[new Spot(161, Ground - 1)].Kind, "the same with nothing wrong is heard");
        }

        [Test]
        public void AChunkOutsideTheWorldIsNotAskedForAgain()
        {
            Pc reed = Joined(1);
            int sent = reed.ToHost.Sent.Count;
            reed.Guest.Hear(new byte[] { 66, 44, 1, 0, 0, 9, 9, 9 });
            Assert.AreEqual(sent, reed.ToHost.Sent.Count);
            reed.Guest.Hear(new byte[] { 66, 5, 0, 4, 0, 9, 9, 9 });
            Assert.AreEqual(sent + 1, reed.ToHost.Sent.Count);
        }

        [Test]
        public void ADamagedChunkIsAskedForAgain()
        {
            Pc reed = Connect(1);
            reed.Guest.Join();
            var spoiled = false;
            // The first Chunk of the Host goes wrong on its way.
            reed.ToGuest = new PretendLine(7, bytes =>
            {
                if (bytes[0] == 66 && !spoiled)
                {
                    spoiled = true;
                    bytes = (byte[])bytes.Clone();
                    bytes[bytes.Length / 2] ^= 1;
                }
                reed.Guest.Hear(bytes);
            });
            Play(5);

            Assert.IsTrue(spoiled);
            AssertTheSame(reed);
        }

        [Test]
        public void ACutOffOrTooLongMessageChangesNothing()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 1)));
            var spot = new Spot(161, Ground - 1);
            reed.Guest.Dig(spot, reed.Body);
            byte[] hello = reed.ToHost.Sent.First(), dig = reed.ToHost.Sent.Last();
            reed.Guest.Place(10, new Spot(162, Ground), BlockShape.Full, reed.Body, Nobody);
            byte[] place = reed.ToHost.Sent.Last();
            reed.ToHost.Cut();
            Pc other = Connect(2);
            foreach (int player in new[] { 1, 2 })
                foreach (byte[] message in new[] { hello, dig, place })
                {
                    for (int length = 0; length < message.Length; length++)
                    {
                        // A Hello that lost its end is a damaged character, and that is a no: so each needs its own Guest.
                        if (player == 2)
                        {
                            Leave(other);
                            other = Connect(2);
                        }
                        host.Hear(player, message.Take(length).ToArray());
                        Assert.IsFalse(host.IsIn(2));
                    }
                    host.Hear(1, message.Append((byte)0).ToArray());
                }
            host.Hear(1, null);
            Assert.AreEqual(BlockKind.Stone, truth[spot].Kind);

            // The whole one does count, so the pieces were pieces of something real.
            Assert.AreEqual(BlockKind.None, truth[new Spot(162, Ground)].Kind);
            host.Hear(1, dig);
            Assert.AreEqual(BlockKind.None, truth[spot].Kind);
            host.Hear(1, place);
            Assert.AreEqual(BlockKind.Brick, truth[new Spot(162, Ground)].Kind);
        }

        [Test]
        public void AMessageThatIsLongerThanAnyMayBeIsNotRead()
        {
            Pc reed = Connect(1);
            reed.Guest.Join();
            byte[] hello = reed.ToHost.Sent.Single();
            reed.ToHost.Cut();
            var long_ = new byte[WorldHost.MostBytes + 1];
            hello.CopyTo(long_, 0);
            host.Hear(1, long_);
            Play(1);
            Assert.AreEqual(JoinRefusal.None, reed.Guest.Refused, "nobody answers it");
        }

        [Test]
        public void AFullCharacterFitsIntoAMessageMoreThanFourTimes()
        {
            var bag = new Bag();
            for (int place = 1; place < Bag.Places; place++)
                bag.Put(place, new Stack(ItemKind.Stone, 1));
            Assert.Less(new SavedCharacter(Guid.NewGuid(), new string('W', 20), bag).Pack().Length * 4, WorldHost.MostBytes);
        }

        [Test]
        public void ACutOffMessageFromTheHostChangesNothingAndNeverThrows()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 5))), wick = Joined(2, 163.5f);
            wick.Guest.Dig(new Spot(163, Ground - 1), wick.Body);
            reed.Guest.Place(10, new Spot(162, Ground), BlockShape.Full, reed.Body, Nobody);
            reed.Guest.Dig(new Spot(161, Ground - 1), reed.Body);
            Play(1);
            var kinds = reed.ToGuest.Sent.GroupBy(message => message[0]).Select(some => some.Last()).ToList();
            Assert.AreEqual(17, kinds.Count,
                "Welcome, a Chunk, a changed Spot, an answer, the bag, what lies loose, how they are, what they wear, the lamps, boxes, flames and Little Uncles that stand, the Porch Lights, the bosses that burn, the jars, the faces and the Quests");

            foreach (byte[] message in kinds)
                for (int length = 0; length < message.Length; length++)
                    reed.Guest.Hear(message.Take(length).ToArray());
            reed.Guest.Hear(null);
            AssertTheSame(reed);

            // And the same with somebody who is not in yet.
            Pc late = Connect(3);
            late.Guest.Join();
            late.ToHost.Cut();
            foreach (byte[] message in kinds)
                for (int length = 0; length <= message.Length; length++)
                    late.Guest.Hear(message.Take(length).ToArray());
            Assert.IsFalse(late.Guest.IsIn, "that Welcome was for another character");
        }

        [Test]
        public void RandomBytesNeverThrowAndNeverChangeTheTrueWorld([Range(1, 4)] int seed)
        {
            Pc reed = Joined(1), stranger = Connect(2);
            var before = truth.Chunks.ToDictionary(chunk => chunk, truth.VersionOf);
            var random = new Random(seed);
            Type messages = typeof(WorldHost).Assembly.GetType("Lantern.Rules.MessageKind", throwOnError: true);
            int last = Enum.GetValues(messages).Cast<byte>().Max();
            var kinds = Enumerable.Range(0, last + 1).Append(255).Select(kind => (byte)kind).ToArray();
            for (int i = 0; i < 20_000; i++)
            {
                var message = new byte[random.Next(1, 60)];
                random.NextBytes(message);
                message[0] = kinds[random.Next(kinds.Length)];
                host.Hear(1, message);
                host.Hear(2, message);
                reed.Guest.Hear(message);
                stranger.Guest.Hear(message);
            }
            Play(1);

            Assert.IsFalse(host.IsIn(2));
            Assert.IsFalse(stranger.Guest.IsIn);
            foreach (Chunk chunk in truth.Chunks)
                Assert.AreEqual(before[chunk], truth.VersionOf(chunk), chunk.ToString());
        }

        // ---- All together

        [Test]
        public void WhoJoinsWhileTwoOthersDigAndBuildAndFillChestsHasGroundWithinFiveSeconds([Range(1, 5)] int seed)
        {
            var random = new Random(seed);
            ChestWith(new Stack(ItemKind.Brick, 30), new Stack(ItemKind.Timber, 60), new Stack(ItemKind.Lamp, 20));
            Pc wick = JoinedHere(1, 162.5f, With(new Stack(ItemKind.Brick, 99))), reed = Joined(2, 163.5f, With(new Stack(ItemKind.Brick, 99)), seed), late = null;
            int done = 0;
            double joined = 0, ground = 0;
            for (int tick = 0; tick < 600; tick++)
            {
                if (tick == 200)
                {
                    late = Connect(3, 160.5f, null, seed);
                    late.Guest.Join();
                    joined = now;
                }
                PlayATick();
                foreach (Pc pc in new[] { wick, reed })
                {
                    if (random.Next(8) == 0 && pc.Guest.Dig(new Spot(158 + random.Next(9), Ground - random.Next(1, 4)), pc.Body) == Refusal.None)
                        done++;
                    if (random.Next(8) == 0 && pc.Guest.Place(10, new Spot(158 + random.Next(9), Ground + random.Next(-3, 3)), BlockShape.Full, pc.Body, Nobody) == Refusal.None)
                        done++;
                    if (random.Next(5) == 0 && AskForSomething(pc, random) == Refusal.None)
                        done++;
                }
                if (late != null && ground == 0 && late.Guest.IsIn && late.Guest.Ground.Has(late.Body))
                    ground = now;
            }
            Play(3);

            Assert.Greater(done, 100, "otherwise it was too tame");
            Assert.Greater(ground, 0, "it came at all");
            Assert.Less(ground - joined, 5);
            foreach (Pc pc in pcs)
                AssertTheSame(pc);
        }

        [Test]
        public void ThreeWhoDigTheSameGroundAndComeAndGoAgreeInTheEnd([Range(1, 8)] int seed)
        {
            var random = new Random(seed);
            var here = new List<Pc>();
            int dug = 0, placed = 0, asked = 0;
            var swept = new Dictionary<ItemKind, int>();
            int naturalAtFirst = Natural(), putBack = 0;
            Chest chest = ChestWith(new Stack(ItemKind.Brick, 30), new Stack(ItemKind.Timber, 60), new Stack(ItemKind.Lamp, 20));
            for (int player = 1; player <= 3; player++)
            {
                Pc pc = Connect(player, 158.5f + player, With(new Stack(ItemKind.Brick, 40), new Stack(ItemKind.Brick, 40)), seed);
                pc.Guest.Join();
                here.Add(pc);
            }
            Pc wick = JoinedHere(4, 162.5f, With(new Stack(ItemKind.Brick, 40), new Stack(ItemKind.Brick, 40)));
            for (int tick = 0; tick < 1500; tick++)
            {
                PlayATick();
                List<Pc> all = here.Append(wick).ToList();
                foreach (Pc pc in all)
                    if (random.Next(8) == 0 && pc.Guest.Dig(
                            new Spot((int)pc.Body.X + random.Next(-4, 5), Ground - random.Next(1, 5)), pc.Body) == Refusal.None)
                        dug++;
                foreach (Pc pc in all)
                    if (random.Next(8) == 0 && pc.Guest.Place(Enumerable.Range(1, Bag.Places - 1).FirstOrDefault(place => pc.Character.Bag[place].Kind == ItemKind.Brick),
                            new Spot((int)pc.Body.X + random.Next(-4, 5), Ground + random.Next(-4, 3)),
                            (BlockShape)random.Next(6), pc.Body, Nobody) == Refusal.None)
                        placed++;
                foreach (Pc pc in all)
                    if (random.Next(10) == 0 && AskForSomething(pc, random) == Refusal.None)
                        asked++;
                // Now and then somebody else picks something up, or the oldest would go after 400.
                foreach (int id in loose.Ids.ToList())
                {
                    if (random.Next(200) == 0)
                        loose.MoveTo(id, new Spot(random.Next(4) == 0 ? 20 : 150 + random.Next(20), Ground - random.Next(6)));
                    if (random.Next(100) != 0)
                        continue;
                    ItemKind kind = loose[id].Kind;
                    int got = loose.PickUp(id, new Bag(), 99, now);
                    Count(swept, kind, got);
                }
                if (random.Next(300) == 0)
                {
                    int who = random.Next(here.Count);
                    Pc gone = here[who];
                    Leave(gone);
                    here[who] = Connect(gone.Player, gone.Body.X, new SavedCharacter(gone.Character.Id, "Reed", gone.Guest.IsIn ? new Bag() : gone.Character.Bag), seed + tick);
                    here[who].Guest.Join();
                }
                if (random.Next(10) == 0)
                {
                    var spot = new Spot(155 + random.Next(12), Ground - random.Next(1, 5));
                    if (truth[spot].Kind == BlockKind.None && objects[spot] == null)
                    {
                        truth[spot] = new Block(BlockKind.Stone, wall: WallKind.Stone);
                        putBack++;
                        host.Changed(spot);
                    }
                }
            }
            Play(5);

            Assert.IsTrue(here.All(pc => pc.ToHost.IsQuiet && pc.ToGuest.IsQuiet), "nothing is on its way any more");
            here.Add(wick);
            foreach (Pc pc in here)
                AssertTheSame(pc);
            Assert.Greater(dug, 50, "otherwise it was too tame");
            Assert.Greater(placed, 50, "otherwise it was too tame");
            Assert.Greater(asked, 50, "otherwise it was too tame");

            Dictionary<ItemKind, int> counted = swept;
            foreach (Pc pc in here)
            {
                CountBag(counted, HostsBag(pc));
                foreach (Stack stack in host.WhoIs(pc.Player).Owed.Things)
                    Count(counted, stack.Kind, stack.Count);
            }
            for (int place = 0; place < Chest.Places; place++)
                Count(counted, chest[place].Kind, chest[place].Count);
            foreach (int id in loose.Ids)
                Count(counted, loose[id].Kind, loose[id].Count);
            foreach (WorldObject it in objects.All.Where(it => it.Chest != chest))
                Count(counted, it.Type.Item, 1);
            foreach (Block block in Blocks().Where(block => block.IsPlaced))
                Count(counted, Item.Dug(block).Kind, 1);

            Assert.Greater(counted.GetValueOrDefault(ItemKind.Platform) + counted.GetValueOrDefault(ItemKind.Workbench), 0, "something was made");
            // What was made counts as the Timber in it: 4 Platforms are one, and a Workbench is 10.
            int quarters = counted.GetValueOrDefault(ItemKind.Timber) * 4 + counted.GetValueOrDefault(ItemKind.Platform) + counted.GetValueOrDefault(ItemKind.Workbench) * 40;
            foreach (ItemKind made in new[] { ItemKind.Timber, ItemKind.Platform, ItemKind.Workbench })
                counted.Remove(made);
            Assert.AreEqual(60 * 4, quarters, "Timber and what was made of it");
            var atFirst = new Dictionary<ItemKind, int> { [ItemKind.Brick] = 30 + 4 * 80, [ItemKind.Lamp] = 20 };
            for (int i = 0; i < 4; i++)
                CountBag(atFirst, Bag.ToStartWith());
            Count(atFirst, ItemKind.Stone, naturalAtFirst + putBack - Natural());
            CollectionAssert.AreEquivalent(atFirst, counted, "every Item is there exactly once");

            IEnumerable<Block> Blocks() => Enumerable.Range(0, truth.Width * truth.Height).Select(i => truth[new Spot(i % truth.Width, i / truth.Width)]);
            int Natural() => Blocks().Count(block => block.Kind == BlockKind.Stone && !block.IsPlaced);
        }

        private static void Count(Dictionary<ItemKind, int> all, ItemKind kind, int count)
        {
            if (count > 0)
                all[kind] = all.GetValueOrDefault(kind) + count;
        }

        private static void CountBag(Dictionary<ItemKind, int> all, Bag bag)
        {
            for (int place = 0; place < Bag.Places; place++)
                Count(all, bag[place].Kind, bag[place].Count);
            foreach (Thing worn in bag.Gear.Select(one => one.Value))
                Count(all, worn.Kind, 1);
        }

        private static Refusal AskForSomething(Pc pc, Random random)
        {
            WorldGuest guest = pc.Guest;
            var spot = new Spot((int)pc.Body.X + random.Next(-4, 5), Ground + random.Next(0, 3));
            Place inBag = Place.InBag(random.Next(1, Bag.Places)), inChest = Place.InChest(random.Next(6));
            switch (random.Next(15))
            {
                case 0:
                case 1:
                    int lamp = Enumerable.Range(1, Bag.Places - 1).FirstOrDefault(place => pc.Character.Bag[place].Kind == ItemKind.Lamp);
                    return guest.PutObject(lamp, spot, pc.Body, Nobody);
                case 2: return guest.IsIn && guest.Objects[spot]?.Kind == ObjectKind.Lamp ? guest.TakeObject(spot, pc.Body) : Refusal.NothingThere;
                case 3: return guest.MoveInChest(Box, inBag, inChest, random.Next(2) == 0, pc.Body);
                case 4: return guest.MoveInChest(Box, inChest, inBag, random.Next(2) == 0, pc.Body);
                case 5: return guest.SendToOtherSide(Box, inChest, pc.Body);
                case 6: return guest.UseWholeChest(Box, (ChestWish)random.Next(1, 7), pc.Body);
                case 7: return guest.MoveInBag(random.Next(8, 14), random.Next(1, Bag.Places), random.Next(2) == 0, pc.Body);
                case 8: return guest.SortBag(pc.Body);
                case 9: return guest.Make(random.Next(3), pc.Body);
                case 11: return guest.Throw(random.Next(1, 20), random.Next(1, 9), 0, 0, pc.Body);
                case 12:
                case 13:
                    return guest.Loose.Count == 0 ? Refusal.NothingThere : guest.PickUp(guest.Loose.Keys.ElementAt(random.Next(guest.Loose.Count)), pc.Body);
                case 10: return guest.Mark(random.Next(8, 14), random.Next(2) == 0, pc.Body);
                default: return guest.Wear(random.Next(1, 14), pc.Body);
            }
        }
    }
}
