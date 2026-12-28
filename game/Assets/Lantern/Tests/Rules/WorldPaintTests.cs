using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private const byte AsksPaint = 60, PaintReply = 140, TellsPaint = 141;
        private static readonly Spot Tile = new Spot(160, Ground - 1);
        private static SavedCharacter Painter(byte colour = 4, int pots = 1) =>
            With(new Stack(ItemKind.Brush, 1), new Stack(ItemKind.Scraper, 1),
                new Stack(new Thing(ItemKind.PaintPot, colour: colour), pots), new Stack(ItemKind.Brick, 20));

        private static void Stroke(Pc pc, params Spot[] spots) =>
            Assert.AreEqual(Refusal.None, pc.Guest.Paint(spots, PaintSide.Block, 4, pc.Body));

        [Test]
        public void PaintStrokeOnePotRunsOutHalfwayAndOnlyChangesAreTold()
        {
            var who = Painter();
            who.PaintPots[4] = 2;
            who.Bag.Put(12, default);
            var next = new Spot(161, Ground - 1);
            var last = new Spot(162, Ground - 1);
            Pc reed = Joined(1, character: who), friend = Joined(2);
            Stroke(reed, last, next, Tile, next);
            Assert.AreEqual(4, reed.Guest.World[Tile].Paint);
            Assert.AreEqual(4, reed.Guest.World[next].Paint);
            Assert.AreEqual(0, reed.Guest.World[last].Paint);
            Assert.AreEqual(0, reed.Guest.PaintLeft(4));
            Assert.AreEqual(Refusal.NotInTheBag, reed.Guest.Paint(new[] { last }, PaintSide.Block, 4, reed.Body));
            Assert.AreEqual(0, truth[Tile].Paint);
            Play(0.5);
            byte[] reply = reed.ToGuest.Sent.Single(m => m[0] == PaintReply);
            Assert.AreEqual((16, 0, 3), (reply.Length, (int)reply[6], (int)reply[7]));
            Assert.AreEqual(0, reed.Character.PaintPots[4]);
            Assert.AreEqual(0, Told(reed, TellsPaint));
            Assert.AreEqual(1, Told(friend, TellsPaint));
            Assert.AreEqual(0, Told(friend, 67));
            foreach (Spot at in new[] { Tile, next, last })
                Assert.AreEqual(truth[at], friend.Guest.World[at]);
            Assert.AreEqual(0, truth[last].Paint);
        }

        [TestCase((byte)4)]
        [TestCase((byte)7)]
        public void PaintStrokeTwoFriendsPayOnlyForChanges(byte other)
        {
            Pc a = Joined(1, character: Painter()), b = Joined(2, character: Painter(other));
            Stroke(a, Tile);
            Assert.AreEqual(Refusal.None, b.Guest.Paint(new[] { Tile }, PaintSide.Block, other, b.Body));
            a.ToHost.Cut();
            b.ToHost.Cut();
            host.Hear(1, a.ToHost.Sent.Last());
            host.Hear(2, b.ToHost.Sent.Last());
            Play(0.5);
            Assert.AreEqual(other, truth[Tile].Paint);
            Assert.AreEqual(truth[Tile], a.Guest.World[Tile]);
            Assert.AreEqual(truth[Tile], b.Guest.World[Tile]);
            Assert.AreEqual(29, a.Guest.PaintLeft(4));
            Assert.AreEqual(other == 4 ? 30 : 29, b.Guest.PaintLeft(other));
            Assert.AreEqual(other == 4 ? 0 : 1, Told(a, TellsPaint));
            Assert.AreEqual(1, Told(b, TellsPaint));
            Assert.AreEqual(1, b.ToGuest.Sent.Single(m => m[0] == PaintReply)[7]);
            Assert.AreEqual(truth[Tile], Joined(3).Guest.World[Tile]);
        }

        [Test]
        public void PaintStrokeRefusedInTheMiddleLeavesTheOthersAndTheLaterDig()
        {
            Pc reed = Joined(1, character: Painter());
            var left = new Spot(159, Ground - 1);
            var right = new Spot(161, Ground - 1);
            Stroke(reed, left);
            Stroke(reed, Tile);
            Stroke(reed, right);
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(Tile, reed.Body));
            byte[][] asks = reed.ToHost.Sent.Where(m => m[0] == AsksPaint || m[0] == 3).ToArray();
            reed.ToHost.Cut();
            host.Hear(1, asks[0]);
            host.SetBoss(Sleeping);
            host.BossKeeps(Uncle.Number, new Area(Tile.X, Tile.Y, 1, 1));
            host.Hear(1, asks[1]);
            host.BossKeeps(Uncle.Number);
            host.Hear(1, asks[2]);
            Play(0.5);
            Assert.AreEqual(Refusal.Protected, (Refusal)reed.ToGuest.Sent.Where(m => m[0] == PaintReply).ElementAt(1)[5]);
            Assert.AreEqual(BlockKind.None, reed.Guest.World[Tile].Kind);
            Assert.AreEqual(4, reed.Guest.World[left].Paint);
            Assert.AreEqual(4, reed.Guest.World[right].Paint);
            Assert.AreEqual(28, reed.Guest.PaintLeft(4));
            host.Hear(1, asks[3]);
            Play(0.5);
            Assert.AreEqual(truth[Tile], reed.Guest.World[Tile]);
        }

        [Test]
        public void PaintStrokeTheHostPaintsAcrossChunksAndKeepsSeventeenOnReopening()
        {
            SavedCharacter painter = Painter();
            Pc wick = JoinedHere(1, 160.5f, painter);
            var spots = (from y in Enumerable.Range(Ground - 3, 3)
                         from x in Enumerable.Range(158, 5) select new Spot(x, y)).Take(13).ToArray();
            Stroke(wick, spots);
            Assert.AreEqual(17, painter.PaintPots[4]);
            Assert.AreEqual(0, painter.Bag.CountOf(ItemKind.PaintPot));
            host.Disconnect(1);
            pcs.Remove(wick);
            Reopen();
            Pc back = Joined(1, character: new SavedCharacter(painter.Id, "Reed", new Bag()));
            Assert.AreEqual(17, back.Guest.PaintLeft(4));
            foreach (Spot spot in spots)
                Assert.AreEqual(4, back.Guest.World[spot].Paint);
        }

        [Test]
        public void PaintStrokeAcrossTwoChunksSendsOneMaskAndCutsItForTheFarFriend()
        {
            Pc a = Joined(1, character: Painter(4, 3)), b = Joined(2), c = Joined(3, 80.5f);
            a.Body = new Body(160.5f, Ground - 5.5f, 1, 2);
            host.See(1, a.Body);
            Spot[] circle = (from y in Enumerable.Range(Ground - 11, 11)
                             from x in Enumerable.Range(155, 11)
                             let spot = new Spot(x, y)
                             where a.Body.Reaches(spot) select spot).ToArray();
            Assert.AreEqual(81, circle.Length);
            Assert.IsTrue(c.Guest.Ground.Has(Chunk.Of(new Spot(159, Tile.Y))));
            Assert.IsFalse(c.Guest.Ground.Has(Chunk.Of(Tile)));
            Stroke(a, circle);
            Assert.AreEqual(39, a.ToHost.Sent.Single(m => m[0] == AsksPaint).Length);
            Play(0.5);
            Assert.AreEqual(25, b.ToGuest.Sent.Single(m => m[0] == TellsPaint).Length);
            Assert.AreEqual(1, Told(c, TellsPaint));
            Assert.AreEqual(9, a.Guest.PaintLeft(4));
            foreach (Spot at in circle)
            {
                Assert.AreEqual(4, truth[at].Paint);
                Assert.AreEqual(4, b.Guest.World[at].Paint);
                Assert.AreEqual(at.X < 160 ? 4 : 0, c.Guest.World[at].Paint);
            }
            byte[] cut = c.ToGuest.Sent.Single(m => m[0] == TellsPaint);
            Assert.LessOrEqual(BitConverter.ToUInt16(cut, 1) + cut[5], 160);
        }

        [Test]
        public void PaintStrokeMalformedRequestsDoNotUseTheNumber()
        {
            Pc reed = Joined(1, character: Painter());
            Stroke(reed, Tile);
            byte[] real = reed.ToHost.Sent.Last();
            reed.ToHost.Cut();
            Assert.AreEqual(24, real.Length);
            foreach ((int index, int value) in new[] { (19, 0), (20, 12), (21, 2), (22, 28), (23, 0), (23, 3), (16, 2) })
            {
                byte[] wrong = real.ToArray();
                wrong[index] = (byte)value;
                host.Hear(1, wrong);
            }
            host.Hear(1, real.Take(23).ToArray());
            host.Hear(1, real.Append((byte)0).ToArray());
            Assert.AreEqual(0, Told(reed, PaintReply));
            host.Hear(1, real);
            Assert.AreEqual(4, truth[Tile].Paint);
            Assert.AreEqual(1, Told(reed, PaintReply));
        }

        [Test]
        public void PaintStrokeNotOneByteOfAnUnsentChunkEvenWhenTheOtherHalfIsKnown()
        {
            Pc reed = Joined(1, 80.5f, Painter());
            Stroke(reed, new Spot(80, Tile.Y));
            byte[] request = reed.ToHost.Sent.Last().Take(23).Append((byte)3).ToArray();
            reed.ToHost.Cut();
            request[15] = 159;
            request[19] = 2;
            BitConverter.GetBytes(160.5f).CopyTo(request, 7);
            host.See(1, new Body(160.5f, Ground + 0.4f, 1, 2));
            host.Hear(1, request);
            byte[] reply = reed.ToGuest.Sent.Single(m => m[0] == PaintReply);
            Assert.AreEqual((7, Refusal.Changed), (reply.Length, (Refusal)reply[5]));
            Assert.AreEqual(0, truth[new Spot(159, Tile.Y)].Paint);
            Assert.AreEqual(0, truth[Tile].Paint);
            Assert.AreEqual(1, HostsBag(reed).CountOf(ItemKind.PaintPot));
        }

        [Test]
        public void PaintStrokeTooFastHasItsOwnNoAndDoesNotStayOnTheScreen()
        {
            Pc reed = Joined(1, character: Painter(4, 2));
            var spots = (from y in Enumerable.Range(Ground - 5, 5)
                         from x in Enumerable.Range(155, 11)
                         let at = new Spot(x, y)
                         where reed.Body.Reaches(at) select at).Take(23).ToArray();
            foreach (Spot at in spots)
                Stroke(reed, at);
            reed.ToHost.Cut();
            foreach (byte[] request in reed.ToHost.Sent.Where(m => m[0] == AsksPaint))
                host.Hear(1, request);
            Assert.AreEqual(4, reed.Guest.World[spots.Last()].Paint);
            Assert.AreEqual(23, Told(reed, PaintReply));
            byte[] reply = reed.ToGuest.Sent.Last(m => m[0] == PaintReply);
            Assert.AreEqual((7, Refusal.TooFast, 8), (reply.Length, (Refusal)reply[5], (int)reply[6]));
            Play(1);
            Assert.AreEqual(38, reed.Guest.PaintLeft(4));
            Assert.AreEqual(0, reed.Guest.World[spots.Last()].Paint);
            Assert.AreEqual(22, spots.Count(at => truth[at].Paint == 4));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void PaintStrokeOverAnUnansweredPlacement(bool refused)
        {
            Pc reed = Joined(1, character: Painter());
            var at = new Spot(162, Ground);
            Assert.AreEqual(Refusal.None, reed.Guest.Place(13, at, BlockShape.Full, reed.Body, Nobody));
            Stroke(reed, at);
            Assert.AreEqual(4, reed.Guest.World[at].Paint);
            reed.ToHost.Cut();
            if (refused)
            {
                host.SetBoss(Sleeping);
                host.BossKeeps(Uncle.Number, new Area(at.X, at.Y, 1, 1));
            }
            host.Hear(1, reed.ToHost.Sent.Last(m => m[0] == 4));
            Play(0.5);
            Assert.AreEqual(refused ? 0 : 4, reed.Guest.World[at].Paint);
            if (refused)
                host.BossKeeps(Uncle.Number);
            host.Hear(1, reed.ToHost.Sent.Last(m => m[0] == AsksPaint));
            Play(0.5);
            Assert.AreEqual(truth[at], reed.Guest.World[at]);
            Assert.AreEqual(refused ? 30 : 29, reed.Guest.PaintLeft(4));
        }

        [Test]
        public void PaintStrokeChangedAndPaintedGoUnderTheGuessAndSurviveANo()
        {
            Pc reed = Joined(1, character: Painter()), friend = JoinedHere(2, 160.5f, Painter(7));
            Stroke(reed, Tile);
            byte[] request = reed.ToHost.Sent.Last();
            reed.ToHost.Cut();
            Becomes(Tile, new Block(BlockKind.Timber, wall: WallKind.BuiltGlass));
            Assert.AreEqual(Refusal.None, friend.Guest.Paint(new[] { Tile }, PaintSide.Block, 7, friend.Body));
            Play(0.5);
            Assert.AreEqual(4, reed.Guest.World[Tile].Paint);
            Assert.AreEqual(BlockKind.Timber, reed.Guest.World[Tile].Kind);
            host.SetBoss(Sleeping);
            host.BossKeeps(Uncle.Number, new Area(Tile.X, Tile.Y, 1, 1));
            host.Hear(1, request);
            Play(0.5);
            Assert.AreEqual(7, truth[Tile].Paint);
            Assert.AreEqual(truth[Tile], reed.Guest.World[Tile]);
            Assert.AreEqual(30, reed.Guest.PaintLeft(4));
        }

        [Test]
        public void PaintStrokeIgnoresBrokenRepliesBeforeTheRealOne()
        {
            Pc reed = Joined(1, character: Painter());
            Stroke(reed, Tile);
            reed.ToHost.Cut();
            host.Hear(1, reed.ToHost.Sent.Last());
            byte[] real = reed.ToGuest.Sent.Single(m => m[0] == PaintReply);
            reed.ToGuest.Cut();
            foreach ((int index, int value) in new[] { (1, 99), (5, 255), (6, 30), (7, 3), (7, 0) })
            {
                byte[] wrong = real.ToArray();
                wrong[index] = (byte)value;
                reed.Guest.Hear(wrong);
            }
            reed.Guest.Hear(real.Append((byte)0).ToArray());
            Assert.AreEqual(0, reed.Character.PaintPots[4]);
            reed.Guest.Hear(real);
            Assert.AreEqual(29, reed.Character.PaintPots[4]);
            Assert.AreEqual(truth[Tile], reed.Guest.World[Tile]);
        }

        [Test]
        public void PaintStrokeYesAfterAFriendsDigCannotColourAir()
        {
            Pc reed = Joined(1, character: Painter()), friend = JoinedHere(2, 160.5f, With());
            Stroke(reed, Tile);
            reed.ToHost.Cut();
            Assert.AreEqual(Refusal.None, friend.Guest.Dig(Tile, friend.Body));
            Play(0.5);
            Assert.AreEqual(BlockKind.None, reed.Guest.World[Tile].Kind);
            byte[] request = reed.ToHost.Sent.Last(m => m[0] == AsksPaint);
            host.Hear(1, request);
            byte[] answer = reed.ToGuest.Sent.Single(m => m[0] == PaintReply);
            Assert.AreEqual(16, answer.Length);
            Assert.AreEqual(0, answer[7]);
            Play(0.5);
            Assert.AreEqual(30, reed.Guest.PaintLeft(4));
            Assert.AreEqual(truth[Tile], reed.Guest.World[Tile]);
        }

        [Test]
        public void PaintStrokeAWallBrokenBeforeTheBrushAnswersStaysGone()
        {
            PutWall(WallAt, WallKind.BuiltGlass);
            Pc reed = Joined(1, character: Painter());
            Assert.AreEqual(Refusal.None, reed.Guest.Paint(new[] { WallAt }, PaintSide.Wall, 4, reed.Body));
            Assert.AreEqual(4, reed.Guest.World[WallAt].WallPaint);
            Assert.AreEqual(Refusal.None, reed.Guest.BreakWall(WallAt, reed.Body));
            reed.ToHost.Cut();
            host.Hear(1, reed.ToHost.Sent.Last(m => m[0] == AsksPaint));
            Play(0.5);
            Assert.AreEqual(4, truth[WallAt].WallPaint);
            Assert.AreEqual(WallKind.None, WallOn(reed, WallAt));
            host.Hear(1, reed.ToHost.Sent.Last(m => m[0] == 53));
            Play(0.5);
            Assert.AreEqual(WallKind.None, truth[WallAt].Wall);
            Assert.AreEqual(truth[WallAt], reed.Guest.World[WallAt]);
        }
    }
}
