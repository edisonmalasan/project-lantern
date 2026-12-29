using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What everybody hears of loose ground in the air, and that their World is the Host's afterwards (#75, slice 3).
    public sealed partial class WorldMessagesTests
    {
        private const byte FallMessage = 158;

        private static int FallsSentTo(Pc pc) => pc.ToGuest.Sent.Count(bytes => bytes[0] == FallMessage);

        private static string AboutFalls(Pc pc) => string.Join("; ", pc.Guest.LooseFalls.OrderBy(one => one.Key).Select(one =>
            $"{one.Key}: {one.Value.From} to {one.Value.Landing} at {one.Value.Since:R}, {string.Join(" + ", one.Value.Blocks)}"));

        private void PileOnStone(int x, int from, int many)
        {
            Pile(x, from, many);
            truth[new Spot(x, from - 1)] = new Block(BlockKind.Stone);
        }

        private static string Rows(int from, int many) => string.Join(" ", Enumerable.Range(from, many));

        [Test]
        public void EverybodyHearsOnceWhatFallsFromWhereToWhereAndSinceWhen()
        {
            var blocks = new[]
            {
                new Block(BlockKind.Sand).Painted(27), new Block(BlockKind.Rubble), default(Block).Placed(BlockKind.Rubble, BlockShape.Half)
            };
            for (int i = 0; i < blocks.Length; i++)
                truth[new Spot(162, Ground + 30 + i)] = blocks[i].Walled(WallKind.Stone);
            truth[new Spot(162, Ground + 29)] = new Block(BlockKind.Stone);
            Pc reed = Joined(1), wick = JoinedHere(2, 164.5f, With()), far = Joined(3, 40.5f);
            Undercut(162, Ground + 29);
            double dug = now;
            int reeds = reed.ToGuest.Sent.Count, fars = far.ToGuest.Sent.Count;
            Play(0.4);
            Assert.IsEmpty(wick.Guest.LooseFalls, "first there is only dust");
            Play(0.4);

            LooseFall fall = wick.Guest.LooseFalls.Single().Value;
            Assert.AreEqual((new Spot(162, Ground + 30), Ground), (fall.From, fall.Landing));
            CollectionAssert.AreEqual(blocks, fall.Blocks);
            Assert.AreEqual(dug + 0.5, fall.Since, Tick * 1.01);
            Assert.AreEqual(AboutFalls(wick), AboutFalls(reed));
            Assert.AreEqual(AboutFalls(wick), AboutFalls(far), "wherever they are");

            Play(4);
            foreach (Pc pc in pcs)
                Assert.IsEmpty(pc.Guest.LooseFalls);
            Assert.AreEqual(blocks[2].Kind, truth[new Spot(162, Ground + 2)].Kind);
            AssertTheSame(reed);
            // It is there before its Spots are empty, and until they are full.
            string News(Pc pc, int from) => string.Join(" ", pc.ToGuest.Sent.Skip(from).Select(bytes => bytes[0]).Where(kind => kind == 67 || kind == FallMessage));
            Assert.AreEqual("158 67 67 67 67 67 67 158", News(reed, reeds));
            Assert.AreEqual("158 158", News(far, fars));
        }

        [Test]
        public void ThePictureFallsAsTheHostsPieceDoes()
        {
            PileOnStone(162, Ground + 30, 1);
            Pc wick = JoinedHere(2, 164.5f, With());
            Undercut(162, Ground + 29);
            Play(0.6);
            (int number, LooseFall fall) = (wick.Guest.LooseFalls.Single().Key, wick.Guest.LooseFalls.Single().Value);
            foreach ((double after, float foot) in new (double, float)[] { (-3, 30), (0, 30), (0.25, 29), (0.5, 26), (1.5, 10), (2.125, 0), (9, 0) })
                Assert.AreEqual(Ground + foot, wick.Guest.FootOf(number, fall.Since + after), 1e-3, $"after {after}");
            while (wick.Guest.LooseFalls.Count > 0)
                PlayATick();
            Assert.AreEqual(fall.Since + 2.125, now, Tick * 1.01, "it lies when the picture is down");
        }

        [Test]
        public void WhoeverComesInDuringAFallSeesTheSamePiece()
        {
            PileOnStone(161, Ground + 60, 20);
            Pc reed = Joined(1);
            Undercut(161, Ground + 59);
            Play(1.2);
            Pc late = Connect(2, 163.5f), wick = JoinedHere(3, 165.5f, With());
            Assert.AreEqual(2, wick.Guest.LooseFalls.Count);
            late.Guest.Join();
            Play(1);
            Assert.AreEqual(2, late.Guest.LooseFalls.Count);
            Assert.AreEqual(AboutFalls(reed), AboutFalls(late));
            Assert.AreEqual(AboutFalls(reed), AboutFalls(wick));
            Play(6);
            Assert.AreEqual(Rows(Ground, 20), RubbleIn(truth, 161));
            foreach (Pc pc in pcs)
            {
                Assert.IsEmpty(pc.Guest.LooseFalls);
                AssertTheSame(pc);
            }
            Pc last = Joined(4, 159.5f);
            Assert.AreEqual(0, FallsSentTo(last), "it is over");
            AssertTheSame(last);
        }

        [TestCase(Ground + 10, true, Ground + 11)]
        [TestCase(Ground - 1, false, Ground - 1)]
        public void WhoeverBuildsOrDigsUnderItChangesWhereItLandsForEverybody(int row, bool builds, int lands)
        {
            PileOnStone(162, Ground + 40, 2);
            Pc reed = Joined(1), wick = JoinedHere(2, 164.5f, With());
            Undercut(162, Ground + 39);
            Play(1);
            Assert.AreEqual((Ground, 1), (reed.Guest.LooseFalls.Single().Value.Landing, FallsSentTo(reed)));
            truth[new Spot(162, row)] = builds ? new Block(BlockKind.Stone) : truth[new Spot(162, row)].Dug();
            host.Changed(new Spot(162, row));
            Play(0.4);
            Assert.AreEqual((lands, 2), (reed.Guest.LooseFalls.Single().Value.Landing, FallsSentTo(reed)));
            Assert.AreEqual(AboutFalls(wick), AboutFalls(reed));
            Play(4);
            Assert.AreEqual((Rows(lands, 2), 3), (RubbleIn(truth, 162), FallsSentTo(reed)));
            Assert.IsEmpty(reed.Guest.LooseFalls);
            AssertTheSame(reed);
        }

        [Test]
        public void OneThatCatchesUpWithAnotherIsNeverSeenInIt()
        {
            PileOnStone(162, Ground + 40, 2);
            PileOnStone(162, Ground + 34, 3);
            Pc reed = Joined(1);
            Undercut(162, Ground + 39);
            Play(0.3);
            // The upper one leaves first, and both are in the air before it would lie on the other.
            Undercut(162, Ground + 33);
            Play(0.7);
            LooseFall[] both = reed.Guest.LooseFalls.OrderBy(one => one.Key).Select(one => one.Value).ToArray();
            Assert.AreEqual((Ground + 3, Ground), (both[0].Landing, both[1].Landing));
            int upper = reed.Guest.LooseFalls.Keys.Min(), lower = reed.Guest.LooseFalls.Keys.Max();
            int held = 0;
            for (double at = both[1].Since; at < both[1].Since + 4; at += 0.05)
            {
                Assert.GreaterOrEqual(reed.Guest.FootOf(upper, at), reed.Guest.FootOf(lower, at) + 3);
                held += both[0].FootAt(at) < reed.Guest.FootOf(upper, at) ? 1 : 0;
                Assert.AreEqual(both[1].FootAt(at), reed.Guest.FootOf(lower, at), "it does not wait for the one above it");
            }
            Assert.Greater(held, 0, "it caught up");
            Play(4);
            Assert.AreEqual(Rows(Ground, 5), RubbleIn(truth, 162));
            AssertTheSame(reed);
        }

        [Test]
        public void OneInTheNextColumnDoesNotHoldItUp()
        {
            PileOnStone(162, Ground + 40, 1);
            // It falls into a hole, so it comes to lie lower, and it is down first.
            PileOnStone(163, Ground + 15, 3);
            truth[new Spot(163, Ground - 1)] = truth[new Spot(163, Ground - 1)].Dug();
            Pc reed = Joined(1);
            Undercut(162, Ground + 39);
            Undercut(163, Ground + 14);
            Play(0.7);
            Assert.AreEqual(2, reed.Guest.LooseFalls.Count);
            (int number, LooseFall high) = reed.Guest.LooseFalls.Where(one => one.Value.From.X == 162).Select(one => (one.Key, one.Value)).Single();
            LooseFall beside = reed.Guest.LooseFalls.Values.Single(fall => fall.From.X == 163);
            Assert.AreEqual((Ground, Ground - 1), (high.Landing, beside.Landing));
            for (double at = high.Since; at < high.Since + 4; at += 0.05)
                Assert.AreEqual(high.FootAt(at), reed.Guest.FootOf(number, at));

            while (reed.Guest.LooseFalls.Count == 2)
                PlayATick();
            Assert.AreEqual(number, reed.Guest.LooseFalls.Keys.Single(), "the other one is down");
            Assert.AreEqual(high.FootAt(now), reed.Guest.FootOf(number, now));
            Assert.Greater(reed.Guest.FootOf(number, now), Ground + 5f, "this one falls on");
            Play(4);
            Assert.AreEqual((Rows(Ground, 1), Rows(Ground - 1, 3)), (RubbleIn(truth, 162), RubbleIn(truth, 163)));
            AssertTheSame(reed);
        }

        [Test]
        public void WhatIsBuiltBetweenTwoPiecesHoldsOnlyTheUpperOne()
        {
            PileOnStone(162, Ground + 60, 1);
            PileOnStone(162, Ground + 40, 3);
            // Lower down in the next column, and in nobody's way.
            PileOnStone(163, Ground + 25, 1);
            Pc reed = Joined(1);
            Undercut(163, Ground + 24);
            Undercut(162, Ground + 59);
            Undercut(162, Ground + 39);
            Play(0.9);
            truth[new Spot(162, Ground + 45)] = new Block(BlockKind.Stone);
            host.Changed(new Spot(162, Ground + 45));
            Play(0.2);
            CollectionAssert.AreEquivalent(new[] { Ground + 46, Ground, Ground }, reed.Guest.LooseFalls.Values.Select(fall => fall.Landing));
            Play(4);
            Assert.AreEqual($"{Rows(Ground, 3)} {Ground + 46}", RubbleIn(truth, 162));
            AssertTheSame(reed);
        }

        [Test]
        public void ThirtyTwoAreSeenInTheAirAtMostAndTheOthersWhenTheirTurnComes()
        {
            for (int x = 100; x < 140; x++)
                PileOnStone(x, Ground + 20, 1);
            Pc reed = Joined(1), wick = JoinedHere(2, 164.5f, With());
            for (int x = 100; x < 140; x++)
                Undercut(x, Ground + 19);
            Play(1);
            Assert.AreEqual(32, reed.Guest.LooseFalls.Count);
            CollectionAssert.AreEqual(Enumerable.Range(132, 8), Enumerable.Range(100, 40).Where(x => RubbleIn(truth, x) != ""), "these wait");
            var columns = new HashSet<int>();
            for (double end = now + 5; now < end;)
            {
                PlayATick();
                Assert.LessOrEqual(wick.Guest.LooseFalls.Count, 32);
                columns.UnionWith(reed.Guest.LooseFalls.Values.Select(fall => fall.From.X));
            }
            Assert.AreEqual(40, columns.Count);
            Assert.AreEqual(80, FallsSentTo(reed));
            Assert.IsEmpty(reed.Guest.LooseFalls);
            Assert.IsTrue(Enumerable.Range(100, 40).All(x => RubbleIn(truth, x) == $"{Ground}"));
            AssertTheSame(reed);
        }

        [Test]
        public void ASaveEndsTheFallOnEveryPc()
        {
            PileOnStone(162, Ground + 30, 20);
            Pc reed = Joined(1), wick = JoinedHere(2, 164.5f, With());
            Undercut(162, Ground + 29);
            Play(0.8);
            Assert.AreEqual(1, reed.Guest.LooseFalls.Count);
            host.LooseGroundLandsNow();
            Assert.IsEmpty(wick.Guest.LooseFalls);
            Play(0.3);
            Assert.IsEmpty(reed.Guest.LooseFalls);
            Assert.AreEqual(2, FallsSentTo(reed), "nothing of the four that were still waiting");
            Assert.AreEqual(Rows(Ground, 20), RubbleIn(reed.Guest.World, 162));
            AssertTheSame(reed);
        }

        [Test]
        public void WhenABossFightEndsUnderItEverybodyHearsWhereItLandsNow([Values] bool closes)
        {
            PileOnStone(162, Ground + 60, 1);
            Pc reed = Joined(1);
            host.SetBoss(Sleeping);
            HeWakes();
            Undercut(162, Ground - 1);
            Undercut(162, Ground + 59);
            Play(1);
            Assert.AreEqual(Ground - 1, reed.Guest.LooseFalls.Single().Value.Landing);
            if (closes)
            {
                // As WorldSession leaves a World.
                host.GroundGoesBackNow();
                host.LooseGroundLandsNow();
            }
            else
            {
                host.SetBoss(Sleeping);
                Play(1);
                Assert.AreEqual(Ground, reed.Guest.LooseFalls.Single().Value.Landing);
                Play(5);
            }
            Play(1);
            Assert.IsEmpty(reed.Guest.LooseFalls);
            Assert.AreEqual($"{Ground}", RubbleIn(truth, 162));
            AssertTheSame(reed);
        }

        // A message about a piece. Its numbers may be any.
        private static byte[] SayFall(int number, byte isThere, int x, int y, int landing, double since, int count, params Block[] blocks)
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            writer.Write(FallMessage);
            writer.Write(number);
            writer.Write(isThere);
            writer.Write((ushort)x);
            writer.Write((ushort)y);
            writer.Write((ushort)landing);
            writer.Write(since);
            writer.Write((byte)count);
            foreach (Block block in blocks)
            {
                writer.Write((ushort)block.Kind);
                writer.Write((ushort)block.Wall);
                writer.Write((byte)block.Shape);
                writer.Write((byte)(block.IsOff ? 4 : 0));
                writer.Write(block.Paint);
                writer.Write(block.WallPaint);
            }
            writer.Flush();
            return bytes.ToArray();
        }

        [Test]
        public void NothingFallsThatCannotBe()
        {
            Pc reed = Joined(1);
            var rubble = new Block(BlockKind.Rubble);
            byte[] Two(Block second) => SayFall(9, 1, 162, Ground + 9, Ground, now, 2, rubble, second);
            byte[] good = Two(rubble);
            var wrong = new Dictionary<string, byte[]>
            {
                ["cut off"] = good.Take(good.Length - 1).ToArray(),
                ["too long"] = good.Append((byte)0).ToArray(),
                ["neither there nor over"] = SayFall(9, 2, 162, Ground + 9, Ground, now, 1, rubble),
                ["nothing falls"] = SayFall(9, 1, 162, Ground + 9, Ground, now, 0),
                ["seventeen"] = SayFall(9, 1, 162, Ground + 9, Ground, now, 17, Enumerable.Repeat(rubble, 17).ToArray()),
                ["stone"] = Two(new Block(BlockKind.Stone)),
                ["air"] = Two(default),
                ["no such Block"] = Two(new Block((BlockKind)60000)),
                ["with its wall"] = Two(new Block(BlockKind.Rubble, wall: WallKind.Stone)),
                ["switched off"] = Two(rubble.Switched(true)),
                ["upwards"] = SayFall(9, 1, 162, Ground + 9, Ground + 10, now, 1, rubble),
                ["at no time"] = SayFall(9, 1, 162, Ground + 9, Ground, double.NaN, 1, rubble),
                ["beside the World"] = SayFall(9, 1, 320, Ground + 9, Ground, now, 1, rubble),
                ["out of the World"] = SayFall(9, 1, 162, 319, Ground, now, 2, rubble, rubble),
                ["one that never was is over"] = SayFall(9, 0, 0, 0, 0, 0, 0).Take(6).ToArray()
            };
            foreach (KeyValuePair<string, byte[]> one in wrong)
            {
                Assert.DoesNotThrow(() => reed.Guest.Hear(one.Value), one.Key);
                Assert.IsEmpty(reed.Guest.LooseFalls, one.Key);
            }
            reed.Guest.Hear(good);
            CollectionAssert.AreEqual(new[] { 9 }, reed.Guest.LooseFalls.Keys);
            // Sixteen, up to the highest row, that need not fall at all.
            reed.Guest.Hear(SayFall(10, 1, 319, 304, 304, now, 16, Enumerable.Repeat(rubble, 16).ToArray()));
            CollectionAssert.AreEquivalent(new[] { 9, 10 }, reed.Guest.LooseFalls.Keys);
            // One beside it is not in its way, though its upper Block lies higher than this one's foot.
            reed.Guest.Hear(SayFall(11, 1, 163, Ground + 9, Ground - 1, now, 2, rubble, rubble));
            Assert.AreEqual(Ground, reed.Guest.FootOf(9, now + 99));
            reed.Guest.Hear(SayFall(11, 0, 0, 0, 0, 0, 0).Take(6).ToArray());
            reed.Guest.Hear(SayFall(9, 0, 0, 0, 0, 0, 0).Take(6).ToArray());
            CollectionAssert.AreEqual(new[] { 10 }, reed.Guest.LooseFalls.Keys);
        }

        [Test]
        public void NoGuestCanSayThatSomethingFalls()
        {
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            Assert.DoesNotThrow(() => host.Hear(1, SayFall(9, 1, 162, Ground + 9, Ground, now, 1, new Block(BlockKind.Rubble))));
            Play(1);
            Assert.IsEmpty(friend.Guest.LooseFalls);
            Assert.AreEqual("", RubbleIn(truth, 162));
            AssertTheSame(reed);
        }

        [Test]
        public void WhateverIsDugAndBuiltWhileItFallsEveryPcHasTheHostsWorldInTheEnd([Range(1, 3)] int seed)
        {
            var random = new Random(seed);
            for (int x = 152; x < 170; x++)
                PileOnStone(x, Ground + 5 + random.Next(20), 1 + random.Next(20));
            Pc reed = Joined(1, seed: seed), wick = JoinedHere(2, 165.5f, With());
            int InAll() => Enumerable.Range(150, 22).Sum(x => RubbleIn(truth, x).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length)
                + loose.Ids.Where(id => loose[id].Kind == ItemKind.Rubble).Sum(id => loose[id].Count)
                + wick.Guest.LooseFalls.Values.Sum(fall => fall.Blocks.Count);
            int there = InAll(), mostInAir = 0;
            for (int step = 0; step < 300; step++)
            {
                if (step == 150)
                    Connect(3, 158.5f, seed: seed).Guest.Join();
                var spot = new Spot(152 + random.Next(18), Ground - 3 + random.Next(35));
                bool builds = random.Next(4) == 0;
                if (builds != (truth[spot].Kind == BlockKind.None))
                    continue;
                there -= truth[spot].Kind == BlockKind.Rubble ? 1 : 0;
                truth[spot] = builds ? truth[spot].Placed(BlockKind.Stone) : truth[spot].Dug();
                host.Changed(spot);
                if (random.Next(40) == 0)
                    host.LooseGroundLandsNow();
                Play(0.1);
                mostInAir = Math.Max(mostInAir, reed.Guest.LooseFalls.Count);
                Assert.AreEqual(there, InAll(), $"after step {step}");
            }
            Assert.Greater(mostInAir, 1);
            Play(9);
            foreach (Pc pc in pcs)
            {
                Assert.IsEmpty(pc.Guest.LooseFalls);
                AssertTheSame(pc);
                Assert.AreEqual(LifeState.Stands, Life(pc.Player).State, "none of it kills");
            }
        }
    }
}
