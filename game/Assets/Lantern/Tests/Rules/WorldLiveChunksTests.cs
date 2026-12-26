using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// Only the Chunks near a Guest are theirs (#62, 3S.2 slice 1, docs/sandbox/ticket-four-places.md): sent within 2
    /// Chunks of their own, left 8 Blocks further, and nothing of the Blocks, objects and loose things of what was left.
    /// </summary>
    public sealed partial class WorldMessagesTests
    {
        // MessageKind.Left.
        private const int LeftSent = 147;

        private static int CountOf(Pc pc, int kind, int since = 0) =>
            pc.ToGuest.Sent.Skip(since).Count(message => message[0] == kind);

        private static int BytesOf(Pc pc, int since) => pc.ToGuest.Sent.Skip(since).Sum(message => message.Length);

        // Not by a request: as an evil or a boss changes the World.
        private void Changes(Spot spot, Block block = default)
        {
            truth[spot] = block;
            host.Changed(spot);
        }

        private void PutsUpALamp(Spot spot)
        {
            objects.Put(new WorldObject(ItemKind.Lamp, spot));
            host.ObjectsChanged(Chunk.Of(spot));
        }

        // One Guest in the middle of a wide World: their Chunk is column 7, and they have columns 5 to 9.
        private Pc OneInAWideWorld()
        {
            MakeWorld(640);
            return Joined(1, 240.5f);
        }

        // The row of Chunks in which they stand.
        private static Chunk AtColumn(int column) => new Chunk(column, (Ground - 1) / Chunk.Size);

        [Test]
        public void LiveChunksAreLeftOnlyEightBlocksFurtherThanTheyAreSent()
        {
            Pc reed = OneInAWideWorld();
            // Across the edge of a Chunk, at 256: column 10 comes, and column 5 is kept.
            WalkTo(reed, 262);
            Play(1);
            Assert.IsTrue(reed.Guest.Ground.Has(AtColumn(10)), "sent");
            Assert.IsTrue(reed.Guest.Ground.Has(AtColumn(5)), "kept");

            int sent = reed.ToGuest.Sent.Count;
            for (int i = 0; i < 5; i++)
            {
                WalkTo(reed, 250);
                WalkTo(reed, 262);
            }
            WalkTo(reed, 263.9f);
            Play(1);
            Assert.AreEqual((0, 0), (CountOf(reed, LeftSent, sent), CountOf(reed, ChunkSent, sent)), "pacing sends nothing");

            // 8 Blocks past where column 5 stopped being within 2 Chunks.
            WalkTo(reed, 264.1f);
            Play(1);
            Assert.AreEqual(1, CountOf(reed, LeftSent, sent));
            Assert.IsFalse(reed.Guest.Ground.Has(AtColumn(5)), "left");
            Assert.IsTrue(reed.Guest.Ground.Has(AtColumn(6)), "within 2 Chunks");
            AssertTheSame(reed);
        }

        [Test]
        public void LiveChunksAreLeftAboveAndBelowAsToTheSide()
        {
            // They stand in row 4 of the Chunks, and have rows 2 to 6.
            Pc reed = OneInAWideWorld();
            Chunk low = new Chunk(7, 2), high = new Chunk(7, 6);
            void IsAtHeight(float y)
            {
                reed.Body = new Body(reed.Body.X, y, 0.8f, 0.8f);
                host.See(1, reed.Body);
                Play(1);
            }

            // Up: 8 Blocks past where row 2 stopped being within 2 Chunks.
            IsAtHeight(167.9f);
            Assert.IsTrue(reed.Guest.Ground.Has(low), "kept below");
            IsAtHeight(168.1f);
            Assert.IsFalse(reed.Guest.Ground.Has(low), "left below");

            // And down again, past where row 6 stopped.
            IsAtHeight(120.1f);
            Assert.IsTrue(reed.Guest.Ground.Has(low), "sent again");
            Assert.IsTrue(reed.Guest.Ground.Has(high), "kept above");
            IsAtHeight(119.9f);
            Assert.IsFalse(reed.Guest.Ground.Has(high), "left above");
            AssertTheSame(reed);
        }

        [Test]
        public void LiveChunksComeBackToWhoTurnsRoundWhileTheWordThatTheyWereLeftIsOnItsWay()
        {
            Pc reed = OneInAWideWorld();
            var spot = new Spot(170, Ground - 1);
            // 300 ms there and back: what the Host says now is long on its way.
            reed.ToGuest.StandStillUntil(now + 0.3);
            WalkTo(reed, 270);
            Assert.AreEqual(1, CountOf(reed, LeftSent), "column 5 is left");
            Assert.IsTrue(reed.Guest.Ground.Has(Chunk.Of(spot)), "they have not heard of it yet");
            int left = reed.ToGuest.Sent.FindIndex(message => message[0] == LeftSent);

            WalkTo(reed, 240.5f);
            Changes(spot);
            Play(2);

            Assert.Greater(reed.ToGuest.Sent.FindLastIndex(message => message[0] == ChunkSent), left, "sent again");
            Assert.IsTrue(reed.Guest.Ground.Has(Chunk.Of(spot)));
            Assert.AreEqual(BlockKind.None, reed.Guest.World[spot].Kind);
            AssertTheSame(reed);
        }

        [Test]
        public void LiveChunksAreToComeBackToAsAFreshJoinFindsThem()
        {
            Pc reed = OneInAWideWorld();
            Spot lamp = new Spot(170, Ground), hole = new Spot(171, Ground - 1), newLamp = new Spot(172, Ground);
            PutsUpALamp(lamp);
            int stone = loose.Add(new Stack(ItemKind.Stone, 3), new Spot(173, Ground));
            Play(1);
            Assert.IsNotNull(reed.Guest.Objects[lamp]);
            Assert.IsTrue(reed.Guest.Loose.ContainsKey(stone));

            WalkTo(reed, 560.5f);
            Play(3);
            Assert.IsTrue(reed.Guest.Ground.IsUnknown(hole));
            Assert.IsNull(reed.Guest.Objects[lamp], "what stood there is gone with the ground");
            Assert.IsFalse(reed.Guest.Loose.ContainsKey(stone), "and what lay there");

            int before = reed.ToGuest.Sent.Count;
            Changes(hole);
            PutsUpALamp(newLamp);
            int later = loose.Add(new Stack(ItemKind.Stone, 1), new Spot(174, Ground));
            Play(1);
            CollectionAssert.IsEmpty(Heard(reed, before), "nothing of what happens there");

            WalkTo(reed, 240.5f);
            Play(3);
            Pc wick = Joined(2, 240.5f);
            AssertTheSame(reed);
            AssertTheSame(wick);
            Assert.AreEqual(BlockKind.None, reed.Guest.World[hole].Kind);
            Assert.IsNotNull(reed.Guest.Objects[newLamp]);
            CollectionAssert.AreEquivalent(new[] { stone, later }, reed.Guest.Loose.Keys);
            CollectionAssert.AreEquivalent(wick.Guest.Loose.Keys, reed.Guest.Loose.Keys);
        }

        [Test]
        public void LiveChunksThatAreLeftWithADigAndAChangeOnTheWayAreRightWhenTheyComeBack()
        {
            MakeWorld(640);
            Pc wick = JoinedHere(0, 240.5f, NewCharacter("Wick")), reed = Joined(1, 240.5f);
            Spot theirs = new Spot(239, Ground - 1), mine = new Spot(242, Ground - 1);
            reed.ToGuest.StandStillUntil(now + 0.3);
            // A change on its way to them, and their own request on its way to the Host.
            Assert.AreEqual(Refusal.None, wick.Guest.Dig(theirs, wick.Body));
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(mine, reed.Body));
            WalkTo(reed, 560.5f);
            Play(3);
            Assert.IsTrue(reed.Guest.Ground.IsUnknown(theirs));

            WalkTo(reed, 240.5f);
            Play(3);
            AssertTheSame(reed);
            Assert.AreEqual(truth[mine], reed.Guest.World[mine]);
            Assert.AreEqual(BlockKind.None, reed.Guest.World[theirs].Kind);
        }

        [Test]
        public void LiveChunksFollowWhoWakesAtAFarLamp()
        {
            MakeWorld(640);
            WorldObject lamp = LampAt(500);
            Pc reed = Joined(1, 240.5f);
            harbour.Lamps.Touch(reed.Character.Id, truth, lamp);
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(10);

            AssertAt(501.5f, reed.Body);
            Assert.IsTrue(reed.Guest.Ground.Has(reed.Body), "the ground there has arrived");
            Assert.IsTrue(reed.Guest.Ground.IsUnknown(new Spot(240, Ground - 1)), "and the old one is left");
            AssertTheSame(reed);
        }

        [Test]
        public void LiveChunksSpareAFarGuestWhatHappensWhereTheyWere()
        {
            MakeWorld(640);
            Pc reed = Joined(1, 240.5f), wick = Joined(2, 400.5f);
            // Reed has been at Wick's place once, and has gone again.
            WalkTo(reed, 398.5f);
            Play(3);
            WalkTo(reed, 240.5f);
            Play(3);
            int reeds = reed.ToGuest.Sent.Count, wicks = wick.ToGuest.Sent.Count;
            for (int i = 0; i < 20; i++)
                Changes(new Spot(385 + i, Ground - 1));
            for (int i = 0; i < 5; i++)
            {
                PutsUpALamp(new Spot(385 + 2 * i, Ground));
                loose.Add(new Stack(ItemKind.Stone, 1), new Spot(400 + i, Ground));
                Play(0.2);
            }
            Play(1);

            // Wick is told what everybody who had been there was told until now, Reed among them.
            Measured("3S.2 slice 1, 20 Blocks, 5 lamps and 5 things changed 160 Blocks from a Guest who was there once: "
                + $"{CountOf(wick, ChangedSent, wicks) + CountOf(wick, ObjectsSent, wicks) + CountOf(wick, LooseSent, wicks)} messages, "
                + $"{BytesOf(wick, wicks)} bytes before; {reed.ToGuest.Sent.Count - reeds} messages, {BytesOf(reed, reeds)} bytes now");
            Assert.AreEqual(20, CountOf(wick, ChangedSent, wicks));
            Assert.AreEqual(0, reed.ToGuest.Sent.Count - reeds);

            // The price: the Chunks come again.
            reeds = reed.ToGuest.Sent.Count;
            WalkTo(reed, 398.5f);
            Play(3);
            Measured($"3S.2 slice 1, coming back 160 Blocks in a World of plain stone: {CountOf(reed, ChunkSent, reeds)} Chunks, "
                + $"{BytesOf(reed, reeds)} bytes in all");
            AssertTheSame(reed);
        }
    }
}
