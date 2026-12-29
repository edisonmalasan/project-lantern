using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // docs/sandbox/ticket-brewing-shelf.md (3I.1), proofs 4 to 6 in a World with players, whose clock, Light and bags count.
    public sealed partial class WorldMessagesTests
    {
        private Shelf ShelfThere => objects[ShelfAt].Shelf;

        private static Stack[] ForBatches(int many) => new[]
        {
            new Stack(ItemKind.Glass, 2 * many), new Stack(ItemKind.Lampcap, 2 * many), new Stack(ItemKind.Glowbud, many)
        };

        // This player has started a batch just now. When that was.
        private double Brews(Pc pc)
        {
            if (objects[ShelfAt] == null)
            {
                objects.Put(new WorldObject(ItemKind.BrewingShelf, ShelfAt));
                host.ObjectsChanged(Chunk.Of(ShelfAt));
            }
            host.Tick(now);
            Assert.AreEqual(Refusal.None, host.StartsBatch(pc.Player, ShelfAt, RecipeFor(ItemKind.RestPotion)));
            return now;
        }

        private void HasLight(Pc pc, int many)
        {
            host.GiveLight(pc.Player, -9);
            host.GiveLight(pc.Player, many);
            Assert.AreEqual(many, Life(pc.Player).Light);
        }

        // ---- The clock

        [Test]
        public void TwoBatchesBrewAMinuteEachWithNobodyNear([Values] bool isTheHosts)
        {
            var other = new Spot(162, Ground);
            objects.Put(new WorldObject(ItemKind.BrewingShelf, other));
            Pc reed = AtTheShelf(isTheHosts, ForBatches(2));
            double start = Brews(reed);
            TickAt(start + 10);
            Assert.AreEqual(Refusal.None, host.StartsBatch(1, other, RecipeFor(ItemKind.RestPotion)));
            Move(reed, 20.5f);
            TickAt(start + 59.99);
            Assert.AreEqual((0, 0), (ShelfThere.Waiting.Count, objects[other].Shelf.Waiting.Count));
            TickAt(start + 60);
            Assert.AreEqual((2, 0), (ShelfThere.Waiting.Count, objects[other].Shelf.Waiting.Count));
            TickAt(start + 1000);
            Assert.AreEqual((2, 2), (ShelfThere.Waiting.Count, objects[other].Shelf.Waiting.Count));
        }

        // A Guest joins in the first second back. Its countdown comes from the deadline in the Chunk.
        private void AGuestSeesFortySecondsLeft()
        {
            double back = now;
            Pc friend = Connect(3, ShelfAt.X + 0.5f);
            friend.Guest.Join();
            Play(0.5);
            Assert.IsTrue(friend.Guest.Ground.Has(Chunk.Of(ShelfAt)));
            Shelf shelf = SeenShelf(friend);
            Assert.AreEqual(40, shelf.SecondsLeft(now));
            Assert.AreEqual(back + 40, shelf.Until, 1e-6);
        }

        [Test]
        public void NothingBrewsWhileNobodyPlays([Values] bool isTheHosts, [Values] bool hostGoesOn)
        {
            Pc reed = AtTheShelf(isTheHosts, ForBatches(1));
            double start = Brews(reed);
            TickAt(start + 20);
            pcs.Remove(reed);
            host.Disconnect(1);
            for (int hour = 0; hour < 24; hour++)
                if (hostGoesOn)
                    TickAt(now + 3600);
                else
                    now += 3600;
            Pc wick = JoinedHere(2, 160.5f, With());
            TickAt(now + 0.02);
            Assert.AreEqual(40, ShelfThere.Left, 1e-6);
            double back = now;
            AGuestSeesFortySecondsLeft();
            TickAt(back + 39.99);
            Assert.AreEqual(0, ShelfThere.Waiting.Count);
            TickAt(back + 40);
            Assert.AreEqual((2, 0), (ShelfThere.Waiting.Count, HostsBag(wick).CountOf(ItemKind.RestPotion)));
        }

        // As after opening the World: the first reading of its clock may be any number.
        [Test]
        public void TheFirstReadingOfANewHostsClockFinishesNothing()
        {
            Pc reed = AtTheShelf(true, ForBatches(1));
            double start = Brews(reed);
            TickAt(start + 20);
            pcs.Clear();
            host.Disconnect(1);
            var disk = new PretendDisk();
            var saves = new Saves(disk);
            saves.Save(harbour, new System.DateTime(2026, 12, 29, 12, 0, 0, System.DateTimeKind.Utc));
            harbour = new Saves(disk).OpenWorld(harbour.Id).It;
            truth = harbour.World;
            objects = harbour.Objects;
            visits = harbour.Visits;
            loose = harbour.Loose;
            host = new WorldHost(harbour);
            Assert.AreEqual(40, ShelfThere.Left, 1e-6);
            TickAt(1000);
            JoinedHere(2, 160.5f, With());
            TickAt(1000);
            AGuestSeesFortySecondsLeft();
            TickAt(1039.99);
            Assert.AreEqual(0, ShelfThere.Waiting.Count);
            TickAt(1040);
            Assert.AreEqual(2, ShelfThere.Waiting.Count);
        }

        [TestCase(true, true)]
        [TestCase(false, true)]
        [TestCase(false, false)]
        public void ItBrewsOnWhenItsMakerFallsOrLeavesAFriendThere(bool leaves, bool withAFriend)
        {
            Pc reed = AtTheShelf(true, ForBatches(1));
            if (withAFriend)
                JoinedHere(2, 163.5f, With());
            double start = Brews(reed);
            TickAt(start + 20);
            if (leaves)
            {
                pcs.Remove(reed);
                host.Disconnect(1);
            }
            else
                Assert.IsTrue(host.Hurt(1, 200, HurtFrom.NoArmourHelps));
            TickAt(start + 59.99);
            Assert.AreEqual(0, ShelfThere.Waiting.Count);
            TickAt(start + 60);
            Assert.AreEqual(2, ShelfThere.Waiting.Count);
        }

        [Test]
        public void ARepeatedOrEarlierTickBrewsNothing()
        {
            Pc reed = AtTheShelf(true, ForBatches(1));
            double start = Brews(reed);
            TickAt(start + 30);
            host.Tick(start + 30);
            host.Tick(start + 5);
            host.Tick(start + 30);
            Assert.AreEqual(30, ShelfThere.Left, 1e-6);
        }

        // ---- Finishing it

        [Test]
        public void OnlyTheFirstOfTwoFriendsPaysAndNobodyPaysAtItsMinute([Values] bool reedIsFirst, [Values] bool isTheHosts)
        {
            Pc reed = AtTheShelf(isTheHosts, ForBatches(2)), wick = Joined(2, 162.5f);
            HasLight(reed, 1);
            HasLight(wick, 1);
            int first = reedIsFirst ? 1 : 2, second = 3 - first;
            double start = Brews(reed);
            TickAt(start + 59.99);
            Assert.AreEqual((Refusal.None, Refusal.Changed), (host.FinishesBatch(first, ShelfAt), host.FinishesBatch(second, ShelfAt)));
            Assert.AreEqual((0, 1, 2), (Life(first).Light, Life(second).Light, ShelfThere.Waiting.Count));
            Assert.AreEqual((0, 0), (HostsBag(reed).CountOf(ItemKind.RestPotion), HostsBag(wick).CountOf(ItemKind.RestPotion)), "only Take gives them");

            Assert.AreEqual(Refusal.None, host.TakesBottles(1, ShelfAt));
            HasLight(reed, 1);
            HasLight(wick, 1);
            start = Brews(reed);
            TickAt(start + 60);
            Assert.AreEqual((Refusal.Changed, Refusal.Changed), (host.FinishesBatch(first, ShelfAt), host.FinishesBatch(second, ShelfAt)));
            Assert.AreEqual((1, 1, 2), (Life(1).Light, Life(2).Light, ShelfThere.Waiting.Count));
        }

        [Test]
        public void WhoeverHasALightFinishesAFriendsBatchAndTheMakerPaysNothing([Values] bool makerHasLight)
        {
            Pc reed = AtTheShelf(true, ForBatches(1)), wick = Joined(2, 162.5f);
            HasLight(reed, makerHasLight ? 3 : 0);
            HasLight(wick, 0);
            Brews(reed);
            Assert.AreEqual(Refusal.NoLight, host.FinishesBatch(2, ShelfAt));
            Assert.AreEqual((false, 0), (ShelfThere.Brews == null, Life(2).Light));
            HasLight(wick, 2);
            Assert.AreEqual(Refusal.None, host.FinishesBatch(2, ShelfAt));
            Assert.AreEqual((makerHasLight ? 3 : 0, 1, 2), (Life(1).Light, Life(2).Light, ShelfThere.Waiting.Count));
            Assert.AreEqual((0, 0), (HostsBag(reed).CountOf(ItemKind.RestPotion), HostsBag(wick).CountOf(ItemKind.RestPotion)));
        }

        [Test]
        public void AHealThatCanNoLongerPayTakesNothing()
        {
            Pc reed = AtTheShelf(true, ForBatches(1));
            Assert.IsTrue(host.Hurt(1, 50, HurtFrom.NoArmourHelps));
            HasLight(reed, 3);
            double start = Brews(reed);
            reed.Guest.Heal(reed.Body);
            Assert.IsNotNull(Life(1).HealsAt);
            Assert.AreEqual(Refusal.None, host.FinishesBatch(1, ShelfAt));
            TickAt(start + 3);
            Assert.AreEqual((50, 2), (Life(1).Health, Life(1).Light));
            Assert.IsNull(Life(1).HealsAt);
        }

        // Whoever hears that Light was spent asks again in that same moment.
        [Test]
        public void ASecondFinishFromInsideTheNewsOfTheFirstCostsNothing()
        {
            Pc reed = AtTheShelf(true, ForBatches(1)), wick = Joined(2, 162.5f);
            HasLight(reed, 3);
            HasLight(wick, 3);
            Brews(reed);
            Refusal? again = null, takes = null;
            wick.WhileTold = _ =>
            {
                if (again != null)
                    return;
                again = Refusal.AlreadyAnswered;
                again = host.FinishesBatch(2, ShelfAt);
                takes = host.TakesBottles(2, ShelfAt);
            };
            Assert.AreEqual(Refusal.None, host.FinishesBatch(1, ShelfAt));
            Assert.AreEqual((Refusal.Changed, Refusal.None), (again, takes));
            Assert.AreEqual((2, 3), (Life(1).Light, Life(2).Light));
            Assert.AreEqual((0, 2), (ShelfThere.Waiting.Count, HostsBag(wick).CountOf(ItemKind.RestPotion)));
        }

        // ---- Taking the bottles

        [Test]
        public void OneFitsAndAFriendGetsTheOther([Values] bool isTheHosts)
        {
            Pc reed = AtTheShelf(isTheHosts, ForBatches(1)), wick = Joined(2, 162.5f);
            double start = Brews(reed);
            Bag bag = HostsBag(reed);
            for (int place = 1; place < Bag.Places; place++)
                bag.Put(place, new Stack(ItemKind.Brick, 1));
            bag.Put(20, new Stack(ItemKind.RestPotion, 98));
            TickAt(start + 60);

            Assert.AreEqual(Refusal.None, host.TakesBottles(1, ShelfAt));
            Assert.AreEqual((99, 1), (bag.CountOf(ItemKind.RestPotion), ShelfThere.Waiting.Count));
            Assert.AreEqual(Refusal.NoRoom, host.TakesBottles(1, ShelfAt));
            Assert.AreEqual(Refusal.None, host.TakesBottles(2, ShelfAt));
            Assert.AreEqual((1, true), (HostsBag(wick).CountOf(ItemKind.RestPotion), ShelfThere.IsEmpty));
            Assert.IsTrue(host.WhoIs(2).Known.Contains(ItemKind.RestPotion));
            Assert.IsEmpty(loose.Ids);
            Play(1);
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        // ---- Who may

        [Test]
        public void OnlyWhoeverStandsWithinReachUsesIt()
        {
            Pc reed = AtTheShelf(true, ForBatches(2)), wick = JoinedHere(2, 162.5f, With());
            int rest = RecipeFor(ItemKind.RestPotion);
            objects.Put(new WorldObject(ItemKind.BrewingShelf, ShelfAt));
            host.Tick(now);
            Refusal[] All() => new[] { host.StartsBatch(1, ShelfAt, rest), host.FinishesBatch(1, ShelfAt), host.TakesBottles(1, ShelfAt) };

            Move(reed, ShelfAt.X + 1.5f + 5.01f);
            CollectionAssert.AreEqual(Enumerable.Repeat(Refusal.TooFar, 3), All());
            Move(reed, ShelfAt.X + 1.5f + 4.99f);
            CollectionAssert.AreEqual(Enumerable.Repeat(Refusal.None, 3), All());
            Assert.IsTrue(ShelfThere.IsEmpty);

            Move(reed, 160.5f);
            Assert.IsTrue(host.Hurt(1, 200, HurtFrom.NoArmourHelps));
            CollectionAssert.AreEqual(Enumerable.Repeat(Refusal.TooFast, 3), All());
            Assert.IsTrue(ShelfThere.IsEmpty);
            Assert.AreEqual(Refusal.TooFast, host.TakesBottles(9, ShelfAt), "nobody has that number");
            Assert.AreEqual(Refusal.NothingThere, host.TakesBottles(2, new Spot(163, Ground)));
        }
    }
}
