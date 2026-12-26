using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The quick bar: what the screen draws as eight places, and the swap between the weapon and the rest.
    public sealed partial class WorldMessagesTests
    {
        // One press of the swap button: down for one step, then up again.
        private void Swap(WorldHand hand, Pc pc)
        {
            Use(hand, pc, new HandInput { Swap = true }, Tick);
            Use(hand, pc, new HandInput(), Tick);
        }

        private void Take(WorldHand hand, Pc pc, int place) => Use(hand, pc, new HandInput { Choose = place }, Tick);

        private static int Chosen(WorldHand hand) => hand.Bar().Select((place, number) => (place, number)).Single(one => one.place.IsChosen).number;

        [Test]
        public void TheBarHasEightPlacesWithWhatAndHowMany()
        {
            (Pc _, WorldHand hand) = Handed((3, new Stack(ItemKind.Stone, 40)));

            var bar = hand.Bar();

            CollectionAssert.AreEqual(new[]
            {
                (ItemKind.ScrapPick, 1), (ItemKind.StrayHand, 1), (ItemKind.Lamp, 2), (ItemKind.Stone, 40),
                (ItemKind.None, 0), (ItemKind.None, 0), (ItemKind.None, 0), (ItemKind.None, 0)
            }, bar.Select(place => (place.Kind, place.Count)));
            CollectionAssert.AreEqual(new[] { true, false, false, false, false, false, false, false }, bar.Select(place => place.IsChosen));
            Assert.IsFalse(bar.Any(place => place.IsFavourite || place.IsMoving));
        }

        [Test]
        public void TheChosenPlaceIsTheOneInTheHand()
        {
            (Pc reed, WorldHand hand) = Handed();

            Take(hand, reed, 2);
            Assert.AreEqual(2, Chosen(hand));

            Use(hand, reed, new HandInput { Turn = -3 }, Tick);
            Assert.AreEqual(7, Chosen(hand));
        }

        [Test]
        public void AFavouriteShows()
        {
            (Pc reed, WorldHand hand) = Handed();

            Assert.AreEqual(Refusal.None, reed.Guest.Mark(2, true, reed.Body));
            Play(1);

            Assert.IsTrue(hand.Bar()[2].IsFavourite);
            Assert.IsFalse(hand.Bar()[1].IsFavourite);
        }

        [Test]
        public void APlaceThatTheHostWasAskedAboutShowsAsMoving()
        {
            (Pc reed, WorldHand hand) = Handed();

            Assert.AreEqual(Refusal.None, reed.Guest.MoveInBag(2, 20, false, reed.Body));
            Assert.IsTrue(hand.Bar()[2].IsMoving);
            Assert.IsFalse(hand.Bar()[1].IsMoving);

            Play(1);

            Assert.IsFalse(hand.Bar()[2].IsMoving);
        }

        [Test]
        public void PlaceOneShowsTheAxeWhileATreeIsAimedAt()
        {
            objects.Put(new WorldObject(ObjectKind.Tree, new Spot(163, 150), 5));
            Set(158, 150, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed();

            Use(hand, reed, Point(163.5f, 150.5f), Tick);
            Assert.AreEqual(ItemKind.Axe, hand.Bar()[0].Kind);

            Use(hand, reed, Point(158.5f, 150.5f), Tick);
            Assert.AreEqual(ItemKind.ScrapPick, hand.Bar()[0].Kind);

            Use(hand, reed, Point(163.5f, 150.5f), Tick);
            Use(hand, reed, new HandInput(), Tick);
            Assert.AreEqual(ItemKind.ScrapPick, hand.Bar()[0].Kind, "with nothing aimed at");
        }

        [Test]
        public void SwapGoesFromTheWeaponToTheLastOtherPlaceAndBack()
        {
            (Pc reed, WorldHand hand) = Handed((3, new Stack(ItemKind.Stone, 40)), (5, new Stack(ItemKind.Springbow, 1)));
            Take(hand, reed, 3);
            Take(hand, reed, 5);

            Swap(hand, reed);
            Assert.AreEqual(3, hand.Held);
            Swap(hand, reed);
            Assert.AreEqual(5, hand.Held, "the last weapon, not the first");
        }

        [Test]
        public void TheToolsCountAsTheLastOtherPlaceAndTheFirstWeaponIsTheOneToBeginWith()
        {
            (Pc reed, WorldHand hand) = Handed();

            Swap(hand, reed);
            Assert.AreEqual(1, hand.Held);
            Swap(hand, reed);
            Assert.AreEqual(0, hand.Held);
        }

        [Test]
        public void AnEmptyPlaceIsNotRemembered()
        {
            (Pc reed, WorldHand hand) = Handed((3, new Stack(ItemKind.Stone, 40)));
            Take(hand, reed, 3);
            Take(hand, reed, 6);

            Swap(hand, reed);
            Assert.AreEqual(1, hand.Held);
            Swap(hand, reed);
            Assert.AreEqual(3, hand.Held);
        }

        [Test]
        public void SwapBackToAPlaceThatIsEmptyByNowTakesTheTools()
        {
            (Pc reed, WorldHand hand) = Handed();
            Take(hand, reed, 2);
            Take(hand, reed, 1);
            Assert.AreEqual(Refusal.None, reed.Guest.MoveInBag(2, 20, false, reed.Body));
            Play(1);

            Swap(hand, reed);

            Assert.AreEqual(0, hand.Held);
        }

        [Test]
        public void SwapFindsTheWeaponThatIsLeftWhenTheLastOneHasGone()
        {
            (Pc reed, WorldHand hand) = Handed((5, new Stack(ItemKind.Springbow, 1)));
            Take(hand, reed, 5);
            Take(hand, reed, 0);
            Assert.AreEqual(Refusal.None, reed.Guest.MoveInBag(5, 20, false, reed.Body));
            Play(1);

            Swap(hand, reed);

            Assert.AreEqual(1, hand.Held);
        }

        [Test]
        public void SwapWithNoWeaponOnTheBarChangesNothing()
        {
            (Pc reed, WorldHand hand) = Handed();
            Assert.AreEqual(Refusal.None, reed.Guest.MoveInBag(1, 20, false, reed.Body));
            Play(1);
            Take(hand, reed, 2);

            Swap(hand, reed);

            Assert.AreEqual(2, hand.Held);
        }

        [Test]
        public void ASwapButtonThatIsHeldSwapsOnce()
        {
            (Pc reed, WorldHand hand) = Handed();

            var held = new HandInput { Swap = true };
            Use(hand, reed, held, Tick);
            Assert.AreEqual(1, hand.Held, "swaps on the press");
            Use(hand, reed, held, Tick);
            Assert.AreEqual(1, hand.Held, "still there on the second step");
        }
    }
}
