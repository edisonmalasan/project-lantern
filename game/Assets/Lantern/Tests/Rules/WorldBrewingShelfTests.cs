using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // docs/sandbox/ticket-brewing-shelf.md (3I.1), proofs 1 and 2 over the line: once as Host and once as Guest.
    public sealed partial class WorldMessagesTests
    {
        // Its right half stands in the next Chunk.
        private static readonly Spot ShelfAt = new Spot(159, Ground);

        private Pc AtTheShelf(bool isTheHosts, params Stack[] stacks) =>
            isTheHosts ? JoinedHere(1, 160.5f, With(stacks)) : Joined(1, 160.5f, With(stacks));

        [Test]
        public void ABrewingShelfIsMadeOfExactlyItsPriceAndOnePipeShortChangesNothing([Values] bool isTheHosts)
        {
            Stands(ItemKind.Workbench, 162);
            Pc reed = AtTheShelf(isTheHosts, new Stack(ItemKind.Glass, 12), new Stack(ItemKind.LeadPipe, 7), new Stack(ItemKind.BrassBar, 4));
            for (int time = 0; time < 2; time++)
            {
                Assert.AreEqual(Refusal.None, reed.Guest.Make(RecipeFor(ItemKind.BrewingShelf), reed.Body));
                Play(1);
                Assert.AreEqual((1, 6, 3, 2), (HostsBag(reed).CountOf(ItemKind.BrewingShelf), HostsBag(reed).CountOf(ItemKind.Glass),
                    HostsBag(reed).CountOf(ItemKind.LeadPipe), HostsBag(reed).CountOf(ItemKind.BrassBar)), $"time {time}");
                AssertTheSame(reed);
            }
        }

        [Test]
        public void AForgedMakeBesideAShelfGivesNoBottles([Values] bool isTheHosts)
        {
            objects.Put(new WorldObject(ItemKind.BrewingShelf, ShelfAt));
            Pc reed = AtTheShelf(isTheHosts, new Stack(ItemKind.Glass, 9), new Stack(ItemKind.Lampcap, 9), new Stack(ItemKind.Glowbud, 9));
            int rest = RecipeFor(ItemKind.RestPotion);
            ItemKind[] rows = MadeOn(reed.Guest.CraftingPage(reed.Body));
            CollectionAssert.Contains(rows, ItemKind.BrewingShelf);
            CollectionAssert.DoesNotContain(rows, ItemKind.RestPotion, "the Shelf has a page of its own");

            reed.Guest.Make(rest, reed.Body);
            Play(1);

            Assert.AreEqual((0, 9, 9, 9), (HostsBag(reed).CountOf(ItemKind.RestPotion), HostsBag(reed).CountOf(ItemKind.Glass),
                HostsBag(reed).CountOf(ItemKind.Lampcap), HostsBag(reed).CountOf(ItemKind.Glowbud)));
            if (!isTheHosts)
                Assert.AreEqual(Refusal.Changed, AnswerTo(reed));
            AssertTheSame(reed);
        }

        [Test]
        public void AShelfOverAChunksEdgeIsOneForEverybodyFromBothEnds([Values] bool isTheHosts, [Values] bool leftIsMissing)
        {
            var hole = new Spot(leftIsMissing ? ShelfAt.X : ShelfAt.X + 1, Ground - 1);
            truth[hole] = default;
            Pc reed = AtTheShelf(isTheHosts, new Stack(ItemKind.BrewingShelf, 2)), wick = Joined(2, 163.5f);
            Assert.AreEqual(Refusal.NothingToHoldOn, reed.Guest.PutObject(10, ShelfAt, reed.Body, Nobody));

            truth[hole] = new Block(BlockKind.Stone);
            host.Changed(hole);
            Play(1);
            Assert.AreEqual(Refusal.None, reed.Guest.PutObject(10, ShelfAt, reed.Body, Nobody));
            Play(1);

            var right = new Spot(ShelfAt.X + 1, Ground);
            foreach (WorldObjects seen in new[] { objects, reed.Guest.Objects, wick.Guest.Objects })
            {
                Assert.AreEqual((ObjectKind.BrewingShelf, ShelfAt), (seen[ShelfAt].Kind, seen[ShelfAt].Spot));
                Assert.AreSame(seen[ShelfAt], seen[right]);
            }
            Assert.AreEqual(Refusal.Taken, reed.Guest.PutObject(10, right, reed.Body, Nobody));
            Assert.AreEqual(1, HostsBag(reed).CountOf(ItemKind.BrewingShelf));
            AssertTheSame(reed);
            AssertTheSame(wick);

            Assert.AreEqual(Refusal.None, wick.Guest.TakeObject(right, wick.Body), "anybody, at either half");
            Play(1);
            Assert.IsEmpty(objects.All);
            Assert.AreEqual(1, loose.Ids.Count(id => loose[id].Kind == ItemKind.BrewingShelf));
            AssertTheSame(reed);
            AssertTheSame(wick);
        }
    }
}
