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
        public void ShelfOnBossGroundSpillsBeforeTheLastSave([Values] bool ready)
        {
            Pc reed = ByShelf();
            Brews(reed);
            if (ready)
                host.FinishesBatch(1, ShelfAt);
            host.SetBoss(Sleeping);
            host.BossFightsOn(Uncle.Number, new Area(UnderItsRight.X, UnderItsRight.Y, 1, 1));
            truth[UnderItsRight] = default(Block).Placed(BlockKind.Brick);
            host.GroundGoesBackNow();
            host.LooseGroundLandsNow();
            Assert.AreEqual(FromAShelf(ready), Spilt);
            var disk = new PretendDisk();
            new Saves(disk).Save(harbour, ThatEvening);
            SavedWorld again = new Saves(disk).OpenWorld(harbour.Id).It;
            new WorldHost(again).GroundGoesBackNow();
            Assert.IsNull(again.Objects[ShelfAt]);
            CollectionAssert.AreEquivalent(loose.Ids.Select(id => loose[id]), again.Loose.Ids.Select(id => again.Loose[id]));
        }

        [Test]
        public void ShelfLosesMeltingIceButHoldsRubbleUntilTaken([Values] bool melts, [Values] bool ready)
        {
            truth[UnderItsRight] = new Block(melts ? BlockKind.ClearIce : BlockKind.Rubble);
            Pc reed = ByShelf();
            Brews(reed);
            if (ready)
                host.FinishesBatch(1, ShelfAt);
            if (melts)
                host.Melt(new[] { UnderItsRight });
            else
            {
                Undercut(UnderItsRight.X, Ground - 2);
                Play(3);
                Assert.AreEqual(BlockKind.Rubble, truth[UnderItsRight].Kind);
                Assert.AreEqual(ready, ShelfThere.Waiting.Count == 2);
                Assert.IsEmpty(loose.Ids);
                Assert.AreEqual(Refusal.None, reed.Guest.TakeObject(ShelfAt, reed.Body));
            }
            Play(3);
            Assert.AreEqual(BlockKind.None, truth[UnderItsRight].Kind);
            if (!melts)
                Assert.AreEqual(BlockKind.Rubble, truth[new Spot(UnderItsRight.X, Ground - 2)].Kind);
            Assert.IsNull(objects[ShelfAt]);
            Assert.AreEqual(FromAShelf(ready), Spilt);
            AssertTheSame(reed);
        }

        [Test]
        public void ShelfLosesItsFloorToTheSlam([Values] bool ready)
        {
            OpenTheCrookedHouse();
            host.Rolls = new Rolls(n => 0);
            Spot foot = At(11, 1);
            truth[At(11, 0)] = truth[At(12, 0)] = default(Block).Placed(BlockKind.Brick);
            objects.Put(new WorldObject(ItemKind.BrewingShelf, foot));
            Pc reed = Comes(1, 9, With(ForBatches(1)));
            Assert.AreEqual(Refusal.None, host.StartsBatch(1, foot, RestBatch));
            if (ready)
            {
                HasLight(reed, 1);
                Assert.AreEqual(Refusal.None, host.FinishesBatch(1, foot));
            }
            WaitFor(() => reed.Guest.Attacks.ContainsKey(NobodyHome.Number));
            int before = reed.ToGuest.Sent.Count(b => b[0] == 70);
            WaitForTheOpenStove();
            Fight(0.3);
            Assert.IsNull(objects[foot]);
            Assert.IsNull(reed.Guest.Objects[foot]);
            Assert.AreEqual(before + 1, reed.ToGuest.Sent.Count(b => b[0] == 70));
            Assert.AreEqual(FromAShelf(ready), Spilt);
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

        // The Objects message starts with the column and row of the Chunk.
        private static int ShelfUpdates(Pc pc, Spot foot)
        {
            Chunk chunk = Chunk.Of(foot);
            return pc.ToGuest.Sent.Count(b => b[0] == ObjectsMessage &&
                System.BitConverter.ToUInt16(b, 1) == chunk.X && System.BitConverter.ToUInt16(b, 3) == chunk.Y);
        }

        // The placed Block under one foot is cleared first. All stacks belong to the same Shelf.
        [Test]
        public void ClearingAShelfSupportSendsItsChunkOnce([Values] bool doorway, [Values] bool across, [Values] bool ready)
        {
            if (doorway)
            {
                BuildAHouseAtAChunkEdge();
                TheDimBegins();
            }
            Spot under = doorway ? At(0, 0) : Hall.Memory;
            Spot foot = new Spot(under.X - (across ? 1 : 0), under.Y + 1);
            truth[under] = default(Block).Placed(BlockKind.Brick);
            truth[new Spot(under.X + (across ? -1 : 1), under.Y)] = default(Block).Placed(BlockKind.Brick);
            objects.Put(new WorldObject(ItemKind.BrewingShelf, foot));
            Pc reed = doorway ? Comes(1, -3, With(ForBatches(1))) : AtTheShelf(false, ForBatches(1));
            Assert.AreEqual(Refusal.None, host.StartsBatch(1, foot, RestBatch));
            if (ready)
            {
                HasLight(reed, 1);
                Assert.AreEqual(Refusal.None, host.FinishesBatch(1, foot));
            }
            Play(1);
            Assert.IsNotNull(reed.Guest.Objects[foot]);
            int before = ShelfUpdates(reed, foot);
            if (doorway)
                Stand(reed, 9);
            else
            {
                HushFights();
                HushIsBeaten();
            }
            Play(1);
            Assert.IsNull(objects[foot]);
            Assert.IsNull(reed.Guest.Objects[foot]);
            Assert.AreEqual(FromAShelf(ready), Spilt);
            if (doorway)
                AssertAllLieIn(house.Inside);
            else
                Assert.AreEqual(ObjectKind.MemoryLamp, reed.Guest.Objects[under].Kind);
            Assert.AreEqual(1, ShelfUpdates(reed, foot) - before);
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
