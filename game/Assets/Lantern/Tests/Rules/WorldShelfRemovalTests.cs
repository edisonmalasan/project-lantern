using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // docs/sandbox/ticket-brewing-shelf.md (3I.1), proof 7 in a World with players: every way in which a Shelf goes.
    public sealed partial class WorldMessagesTests
    {
        private static Spot UnderItsLeft => new Spot(ShelfAt.X, Ground - 1);
        private static Spot UnderItsRight => new Spot(ShelfAt.X + 1, Ground - 1);

        // The Shelf, glass, lampcaps, glowbuds and Rest potions that lie there.
        private (int, int, int, int, int) Spilt =>
            (Lies(ItemKind.BrewingShelf), Lies(ItemKind.Glass), Lies(ItemKind.Lampcap), Lies(ItemKind.Glowbud), Lies(ItemKind.RestPotion));

        private static (int, int, int, int, int) FromAShelf(bool isDone) => isDone ? (1, 0, 0, 0, 2) : (1, 2, 2, 1, 0);

        private void AssertAllLieIn(Area place)
        {
            foreach (int id in loose.Ids)
                Assert.IsTrue(place.Contains(loose.At(id)), $"{loose[id].Kind} lies at {loose.At(id)}");
        }

        [Test]
        public void WhoeverTakesItBackOrDigsUnderItLeavesAllThatWasOnItForEverybody([Values] bool isTheHosts, [Values] bool isDone, [Values] bool digs, [Values] bool left)
        {
            Pc reed = AtTheShelf(isTheHosts, ForBatches(1)), wick = Joined(2, 162.5f);
            double start = Brews(reed);
            Play(isDone ? 61 : 5);
            Spot at = digs ? left ? UnderItsLeft : UnderItsRight : left ? ShelfAt : new Spot(ShelfAt.X + 1, Ground);
            Assert.AreEqual(Refusal.None, digs ? reed.Guest.Dig(at, reed.Body) : reed.Guest.TakeObject(at, reed.Body));
            Play(1);
            Assert.AreEqual(FromAShelf(isDone), Spilt);
            Assert.AreEqual(isDone ? 2 : 4, loose.Ids.Count(id => loose.At(id) == ShelfAt), "at its foot");
            foreach (Pc pc in pcs)
            {
                Assert.IsNull(pc.Guest.Objects[ShelfAt], $"player {pc.Player}");
                Assert.IsNull(pc.Guest.Objects[new Spot(ShelfAt.X + 1, Ground)], $"player {pc.Player}");
                AssertTheSame(pc);
            }
            Assert.AreEqual(Refusal.NothingThere, host.TakesBottles(1, ShelfAt));
            TickAt(start + 200);
            Assert.AreEqual(FromAShelf(isDone), Spilt, "nothing a second time");
        }

        // What takes it away does so inside the very step in which its minute is over.
        [Test]
        public void ItsTimePassesBeforeTheGroundUnderItGoesBack([Values] bool isDone, [Values] bool left)
        {
            Pc reed = AtTheShelf(true, ForBatches(1));
            double start = Brews(reed);
            Spot under = left ? UnderItsLeft : UnderItsRight;
            host.SetBoss(Sleeping);
            host.BossFightsOn(Uncle.Number, new Area(under.X, under.Y, 1, 1));
            truth[under] = default(Block).Placed(BlockKind.Brick);
            TickAt(start + (isDone ? 60 : 59.99));
            Assert.IsNull(objects[ShelfAt]);
            Assert.AreEqual(FromAShelf(isDone), Spilt);
            Assert.AreEqual(1, Lies(ItemKind.Brick));
        }

        [Test]
        public void WhatWasOnItComesBackOnTheFloorInsideWhenTheCrookedHouseShuts([Values] bool isDone)
        {
            BuildAHouseAtAChunkEdge();
            truth[At(-1, -1)] = new Block(BlockKind.Stone);
            Assert.AreEqual(ShelfAt, At(-1, 0), "its right half stands in the doorway");
            objects.Put(new WorldObject(ItemKind.BrewingShelf, ShelfAt));
            TheDimBegins();
            Pc wick = Comes(2, -3, With(ForBatches(1)));
            Assert.IsNotNull(wick.Guest.Objects[ShelfAt], "their PC has it");
            double start = Brews(wick);
            Stand(wick, 9);
            TickAt(start + (isDone ? 60 : 59.99));
            Assert.AreEqual(BossPhase.Fighting, Home.Phase);
            Assert.IsNull(objects[ShelfAt]);
            Assert.AreEqual(FromAShelf(isDone), Spilt);
            AssertAllLieIn(house.Inside);
            Play(1);
            Assert.IsNull(wick.Guest.Objects[ShelfAt], "and hears that it is gone");
        }

        // His memory lamp takes the right half's Spot. Whoever is far off knows the Shelf's Chunk alone.
        [Test]
        public void WhatWasOnItLiesBesideOldHushsLampAndWhoeverKnowsOnlyItsChunkHearsToo([Values] bool isDone)
        {
            Pc reed = AtTheShelf(false, ForBatches(1)), far = Joined(3, 80.5f);
            double start = Brews(reed);
            Assert.AreEqual(new Spot(ShelfAt.X + 1, Ground), Hall.Memory);
            Play(1);
            Assert.AreEqual((true, false), (far.Guest.Ground.Has(Chunk.Of(ShelfAt)), far.Guest.Ground.Has(Chunk.Of(Hall.Memory))));
            Assert.IsNotNull(far.Guest.Objects[ShelfAt]);
            if (isDone)
                TickAt(start + 60);
            HushFights();
            HushIsBeaten();
            Play(1);
            Assert.AreEqual(ObjectKind.MemoryLamp, objects[Hall.Memory].Kind);
            Assert.IsNull(objects[ShelfAt]);
            Assert.AreEqual(FromAShelf(isDone), Spilt);
            Assert.IsNull(far.Guest.Objects[ShelfAt], "it is gone for them too");
            AssertTheSame(reed);
            AssertTheSame(far);
        }

        // Neither a swing nor walking out of sight and back takes anything off it.
        [Test]
        public void ASwingAndAChunkThatIsForgottenSpillNothing([Values] bool isTheHosts)
        {
            Pc reed = AtTheShelf(isTheHosts, ForBatches(1));
            Brews(reed);
            Assert.AreNotEqual(Refusal.None, reed.Guest.Gather(ShelfAt, reed.Body));
            Play(1);
            Move(reed, 20.5f);
            Play(5);
            if (!isTheHosts)
                Assert.IsNull(reed.Guest.Objects[ShelfAt], "their PC has forgotten it");
            Move(reed, 160.5f);
            Play(5);
            Assert.IsNotNull(reed.Guest.Objects[ShelfAt]);
            Assert.IsEmpty(loose.Ids);
            Assert.AreEqual((RecipeFor(ItemKind.RestPotion), 3), (ShelfThere.Brews.Number, ShelfThere.Paid.Count));
        }
    }
}
