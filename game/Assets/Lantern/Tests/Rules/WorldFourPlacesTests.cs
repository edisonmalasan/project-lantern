using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// Four players in four places (#26, 3S.1): the Host's own player and three Guests, so far apart that no two of their
    /// 5 x 5 neighbourhoods of Chunks touch, and who hears of which Block. It shows the Host as it is today, and says
    /// nothing about load.
    /// </summary>
    public sealed partial class WorldMessagesTests
    {
        // Numbers of MessageKind, as they stand first in what goes over a line.
        private const int ChunkSent = 66, ChangedSent = 67, AnswerSent = 68, LooseSent = 72;

        // The middle of four neighbourhoods side by side, each of 5 Chunks of 32 Blocks.
        private static readonly float[] Places = { 80.5f, 240.5f, 400.5f, 560.5f };

        // The Block beside their feet.
        private static Spot Beside(float x) => new Spot((int)x + 1, Ground - 1);

        // The Host's own player at the first place and a Guest at each of the others.
        private Pc[] FourPlayers()
        {
            MakeWorld(640);
            var four = new Pc[Places.Length];
            four[0] = JoinedHere(0, Places[0], NewCharacter("Wick"));
            for (int i = 1; i < four.Length; i++)
                four[i] = Joined(i, Places[i]);
            return four;
        }

        // Their PC crashed or they left: the same character again, from a file that knows of no visit.
        private static SavedCharacter SameAgain(Pc pc) => new SavedCharacter(pc.Character.Id, "Reed", Bag.ToStartWith());

        private void Digs(Pc pc, Spot spot) =>
            Assert.AreEqual(Refusal.None, pc.Guest.Dig(spot, pc.Body), $"player {pc.Player} digs {spot}");

        // Which kinds of message went to this Guest after the first "since" of them, sorted.
        private static int[] Heard(Pc pc, int since) =>
            pc.ToGuest.Sent.Skip(since).Select(message => (int)message[0]).OrderBy(kind => kind).ToArray();

        [Test]
        public void InFourPlacesEachSeesTheirOwnChangeAndHearsNothingOfTheOthers()
        {
            Pc[] four = FourPlayers();
            Spot[] dug = Places.Select(Beside).ToArray();
            int[] before = four.Select(pc => pc.ToGuest?.Sent.Count ?? 0).ToArray();

            for (int i = 0; i < four.Length; i++)
                Digs(four[i], dug[i]);
            Play(2);

            foreach (Spot spot in dug)
                Assert.AreEqual(BlockKind.None, truth[spot].Kind, $"dug at {spot}");
            Assert.AreSame(truth, four[0].Guest.World, "the Host's own player sees the World itself");
            for (int i = 1; i < four.Length; i++)
            {
                Pc pc = four[i];
                AssertTheSame(pc);
                Assert.AreEqual(BlockKind.None, pc.Guest.World[dug[i]].Kind, $"player {i}: their own");
                foreach (Spot other in dug.Where((_, at) => at != i))
                    Assert.IsTrue(pc.Guest.Ground.IsUnknown(other), $"player {i} does not have {other} at all");
                // What their own dig brought, and nothing of the three others: the answer and the Stone that came out.
                CollectionAssert.AreEqual(new[] { AnswerSent, LooseSent }, Heard(pc, before[i]), $"player {i}");
            }
        }

        [Test]
        public void InFourPlacesWhoLeavesInTheMiddleOfAChangeComesBackToWhatTheHostHas()
        {
            Pc[] four = FourPlayers();
            Spot never = Beside(Places[1]), done = Beside(Places[2]), told = Beside(Places[3]);

            // Gone before the Host heard of it: it never was.
            Digs(four[1], never);
            Play(0.04);
            Leave(four[1]);
            // Gone after the Host did it, before the answer was there.
            Digs(four[2], done);
            for (double end = now + 1; truth[done].Kind != BlockKind.None && now < end;)
                PlayATick();
            Assert.AreEqual(BlockKind.None, truth[done].Kind, "the Host has done it");
            Leave(four[2]);
            // Gone while somebody else's change was on its way to them: the Host's own player walks over and digs.
            WalkTo(four[0], Places[3] + 2);
            int sent = four[3].ToGuest.Sent.Count;
            Digs(four[0], told);
            CollectionAssert.Contains(Heard(four[3], sent), ChangedSent, "it is on its way");
            Leave(four[3]);
            Play(1);

            Assert.AreEqual(BlockKind.Stone, truth[never].Kind, "what never reached the Host");
            for (int i = 1; i < four.Length; i++)
            {
                Pc back = Joined(i, Places[i], SameAgain(four[i]));
                AssertTheSame(back);
                Spot theirs = Beside(Places[i]);
                Assert.AreEqual(truth[theirs].Kind, back.Guest.World[theirs].Kind, $"player {i} at {theirs}");
                foreach (float place in Places.Where((_, at) => at != i))
                    Assert.IsTrue(back.Guest.Ground.IsUnknown(Beside(place)), $"player {i} does not have {place}");
            }
        }

        [Test]
        public void InFourPlacesAChangeWhileTheGroundIsStillOnItsWayToWhoComesBackIsNotLost()
        {
            Pc[] four = FourPlayers();
            Leave(four[3]);
            // Ground that packs badly, so that their 25 Chunks take a while at 32 KB a second.
            var random = new Random(3);
            for (int y = 0; y < Ground; y++)
                for (int x = 480; x < truth.Width; x++)
                    truth[new Spot(x, y)] = new Block(random.Next(2) == 0 ? BlockKind.Stone : BlockKind.Silt, wall: WallKind.Stone)
                        .Painted((byte)random.Next(28)).WallPainted((byte)random.Next(28));
            Pc back = Connect(3, Places[3], SameAgain(four[3]));
            back.Guest.Join();
            for (double end = now + 1; !back.ToGuest.Sent.Any(message => message[0] == ChunkSent) && now < end;)
                PlayATick();
            int chunks = back.ToGuest.Sent.Count(message => message[0] == ChunkSent);
            Assert.That(chunks, Is.InRange(1, 24), "some Chunks are on their way and some are not");

            // Under their feet, which goes first, and in the far corner of their neighbourhood, which goes last.
            Spot near = Beside(Places[3]), far = new Spot(637, 66);
            int sent = back.ToGuest.Sent.Count;
            foreach (Spot spot in new[] { near, far })
            {
                truth[spot] = default;
                host.Changed(spot);
            }
            // Only of what is on its way does the Host say anything: the other comes within its Chunk.
            CollectionAssert.AreEqual(new[] { ChangedSent }, Heard(back, sent));
            Play(6);

            Assert.IsTrue(back.Guest.IsIn);
            AssertTheSame(back);
            foreach (Spot spot in new[] { near, far })
            {
                Assert.IsFalse(back.Guest.Ground.IsUnknown(spot), $"{spot} has arrived");
                Assert.AreEqual(BlockKind.None, back.Guest.World[spot].Kind, $"the change at {spot}");
            }
        }

        // What 3S.2 is to change (docs/sandbox/step-3.md): having been sent a Chunk once shall give no right to later
        // changes. Today it does, for as long as the Guest stays in the World. Then the second of these lists is empty.
        [Test]
        public void InFourPlacesTodayWhoHadAChunkOnceStillHearsOfEveryChangeInIt()
        {
            Pc[] four = FourPlayers();
            Pc walker = four[1], other = four[2], apart = four[3];
            int[] theirs = { apart.ToGuest.Sent.Count };

            // Two neighbourhoods overlap: the change is told once.
            WalkTo(walker, Places[2] - 2);
            Play(5);
            int before = walker.ToGuest.Sent.Count;
            Digs(other, Beside(Places[2]));
            Play(1);
            CollectionAssert.AreEqual(new[] { ChangedSent, LooseSent }, Heard(walker, before), "together");
            AssertTheSame(walker);

            // They part: the walker is 5 Chunks away again.
            WalkTo(walker, Places[1]);
            Play(5);
            before = walker.ToGuest.Sent.Count;
            Digs(other, new Spot((int)Places[2] - 1, Ground - 1));
            Play(1);
            CollectionAssert.AreEqual(new[] { ChangedSent, LooseSent }, Heard(walker, before), "far apart, and still told");
            AssertTheSame(walker);

            CollectionAssert.IsEmpty(Heard(apart, theirs[0]), "who never was there hears nothing");
        }
    }
}
