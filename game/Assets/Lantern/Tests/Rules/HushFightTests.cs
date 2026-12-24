using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class HushFightTests
    {
        private const float Outside = 10, Inside = 30, Doorway = 15;

        private HushFight fight;

        [SetUp]
        public void SetUp() => fight = new HushFight(HushPlace.Hall);

        // ---- It begins

        [Test]
        public void HittingTheClapperBeginsItOnceForWhoStandsInHisPlace()
        {
            Assert.AreEqual(HushPhase.Waiting, fight.Phase);

            Assert.IsTrue(fight.Strike(new[] { At(1, Inside), At(2, Doorway), At(3, Outside), At(4, Inside, isDown: true) }));

            Assert.AreEqual((HushPhase.Fighting, 2), (fight.Phase, fight.Players));
            CollectionAssert.AreEqual(new[] { true, true, false, false }, Enumerable.Range(1, 4).Select(fight.IsIn));
            Assert.IsFalse(fight.Strike(new[] { At(1, Inside) }));
        }

        [Test]
        public void AHitFromOutsideWakesNobody()
        {
            Assert.IsFalse(fight.Strike(new[] { At(1, Outside) }));
            Assert.AreEqual(HushPhase.Waiting, fight.Phase);
        }

        // ---- Who fights

        [Test]
        public void WhoComesInLaterMakesItAFightForMoreAndEachCountsOnce()
        {
            Begin(At(1, Inside), At(2, Outside));

            Assert.AreEqual(HushNews.None, fight.Look(1, new[] { At(1, Inside), At(2, Outside) }));
            Assert.AreEqual(HushNews.Joined, fight.Look(2, new[] { At(1, Inside), At(2, Inside) }));
            Assert.AreEqual(2, fight.Players);
            Assert.AreEqual(HushNews.None, fight.Look(3, new[] { At(1, Inside), At(2, Outside) }));
            Assert.AreEqual(HushNews.None, fight.Look(4, new[] { At(1, Inside), At(2, Inside) }));
            Assert.AreEqual(HushNews.None, fight.Look(5, new[] { At(1, Inside) }), "one left the game");
            Assert.AreEqual(2, fight.Players, "it never shrinks");
        }

        // Or friends could take turns against the health for one.
        [Test]
        public void TakingTurnsCountsEverybody()
        {
            Begin(At(1, Inside), At(2, Outside));

            Assert.AreEqual(HushNews.Joined, fight.Look(1, new[] { At(1, Outside), At(2, Inside) }));
            Assert.AreEqual(2, fight.Players);
        }

        [Test]
        public void MoreThanFourCountAsFour()
        {
            Begin(Enumerable.Range(1, 5).Select(id => At(id, Inside)).ToArray());
            Assert.AreEqual(4, fight.Players);

            Assert.AreEqual(HushNews.None, fight.Look(1, Enumerable.Range(1, 6).Select(id => At(id, Inside)).ToArray()));
            Assert.AreEqual(4, fight.Players);
        }

        [TestCase(1050, 1050, 1400, 1400)]
        [TestCase(525, 1050, 1400, 700)]
        [TestCase(1, 1050, 1400, 2)]
        [TestCase(1, 2100, 2800, 2)]
        [TestCase(0, 263, 350, 0)]
        [TestCase(100, 263, 350, 134)]
        public void HisHealthKeepsItsShare(int health, int before, int now, int grown) =>
            Assert.AreEqual(grown, HushFight.Grown(health, before, now));

        // ---- It is left

        [Test]
        public void WhenNobodyStandsInHisPlaceForThreeSecondsHeHeals()
        {
            Begin(At(1, Inside));

            Assert.AreEqual(HushNews.Leaving, fight.Look(10, new[] { At(1, Outside) }));
            Assert.AreEqual(HushNews.None, fight.Look(12.9, new[] { At(1, Outside) }));
            Assert.AreEqual(HushPhase.Fighting, fight.Phase);
            Assert.AreEqual(HushNews.Healed, fight.Look(13, new[] { At(1, Outside) }));
            Assert.AreEqual(HushPhase.Waiting, fight.Phase);
            Assert.IsTrue(fight.Strike(new[] { At(1, Inside) }));
        }

        [Test]
        public void WhoComesBackInTimeGoesOnAndTheTimeBeginsAnew()
        {
            Begin(At(1, Inside));
            fight.Look(10, new[] { At(1, Outside) });

            Assert.AreEqual(HushNews.CameBack, fight.Look(12.9, new[] { At(1, Doorway) }));
            Assert.AreEqual(HushNews.Leaving, fight.Look(14, new[] { At(1, Outside) }));
            Assert.AreEqual(HushNews.None, fight.Look(16.9, new[] { At(1, Outside) }));
            Assert.AreEqual(HushNews.Healed, fight.Look(17, new[] { At(1, Outside) }));
        }

        [Test]
        public void ANewFightDoesNotRememberThatTheLastWasLeft()
        {
            Begin(At(1, Inside));
            fight.Look(10, new[] { At(1, Outside) });
            fight.Look(13, new[] { At(1, Outside) });
            Begin(At(1, Inside));

            Assert.AreEqual(HushNews.None, fight.Look(20, new[] { At(1, Inside) }));
            Assert.AreEqual(HushNews.Leaving, fight.Look(21, new[] { At(1, Outside) }));
        }

        [Test]
        public void AFriendHoldsHimAndAGhostDoesNot()
        {
            Begin(At(1, Inside), At(2, Inside));

            Assert.AreEqual(HushNews.None, fight.Look(1, new[] { At(1, Outside), At(2, Inside) }));
            Assert.AreEqual(HushNews.Leaving, fight.Look(2, new[] { At(1, Outside), At(2, Inside, isDown: true) }));
            Assert.AreEqual(HushNews.Healed, fight.Look(5, new[] { At(1, Outside), At(2, Inside, isDown: true) }));
        }

        [Test]
        public void WhenAllLeaveTheGameHeHealsAndNobodyLost()
        {
            Begin(At(1, Inside));

            Assert.AreEqual(HushNews.Leaving, fight.Look(1, new BossPlayer[0]));
            Assert.AreEqual(HushNews.Healed, fight.Look(4, new[] { At(3, Outside, isDown: true) }));
        }

        // ---- It is lost

        [Test]
        public void ItIsLostWhenAllWhoFoughtAreDownWhateverOthersDo()
        {
            Begin(At(1, Inside), At(2, Inside));

            Assert.AreEqual(HushNews.None, fight.Look(1, new[] { At(1, Inside, isDown: true), At(2, Inside), At(3, Outside) }));
            Assert.AreEqual(HushNews.Lost, fight.Look(2, new[] { At(1, Inside, isDown: true), At(2, Outside, isDown: true), At(3, Outside) }));
            Assert.AreEqual(HushPhase.Lost, fight.Phase);
            CollectionAssert.AreEqual(new[] { true, true, false }, Enumerable.Range(1, 3).Select(fight.IsIn), "who wakes at his door");
        }

        [Test]
        public void ItIsNotLostWhileOneWhoFoughtStandsOutside()
        {
            Begin(At(1, Inside), At(2, Inside));

            Assert.AreEqual(HushNews.Leaving, fight.Look(1, new[] { At(1, Inside, isDown: true), At(2, Outside) }));
        }

        // Ten seconds from losing to fighting again: the wait, the way from the door to under him at 9 a second, a jump.
        [Test]
        public void TenSecondsAfterALossOneFightsAgain()
        {
            Begin(At(1, Inside));
            Assert.AreEqual(HushNews.Lost, fight.Look(50, new[] { At(1, Inside, isDown: true) }));
            Assert.IsFalse(fight.Strike(new[] { At(1, Inside) }));
            Assert.AreEqual(HushNews.None, fight.Look(52.9, new[] { At(1, Outside) }));
            Assert.AreEqual(HushNews.HangsAgain, fight.Look(53, new[] { At(1, Outside) }));

            Assert.IsTrue(fight.Strike(new[] { At(1, Inside) }));

            Assert.AreEqual((HushPhase.Fighting, 1), (fight.Phase, fight.Players));
            float way = HushPlace.Hall.Middle - Outside;
            Assert.Less(HushFight.AgainAfterLoss + way / 9 + 0.36f, 10);
        }

        [Test]
        public void ANewFightIsForWhoIsThereNow()
        {
            Begin(At(1, Inside), At(2, Inside));
            fight.Look(1, new[] { At(1, Inside, isDown: true), At(2, Inside, isDown: true) });
            fight.Look(4, new[] { At(1, Outside), At(2, Outside) });

            Begin(At(1, Inside), At(2, Outside));

            Assert.AreEqual(1, fight.Players);
            Assert.IsFalse(fight.IsIn(2));
        }

        // ---- It is won

        [Test]
        public void HeIsBeatenOnceAndStaysSoUntilHeIsWoken()
        {
            Assert.IsFalse(fight.Beat());
            Assert.IsFalse(fight.WakeAgain());
            Begin(At(1, Inside));

            Assert.IsTrue(fight.Beat());

            Assert.IsFalse(fight.Beat());
            Assert.AreEqual(HushNews.None, fight.Look(1000, new[] { At(1, Inside, isDown: true) }), "falling now loses nothing");
            Assert.IsFalse(fight.Strike(new[] { At(1, Inside) }));
            Assert.IsTrue(fight.WakeAgain());
            Assert.IsTrue(fight.Strike(new[] { At(1, Inside) }));
        }

        [Test]
        public void ALostFightCannotBeWon()
        {
            Begin(At(1, Inside));
            fight.Look(1, new[] { At(1, Inside, isDown: true) });

            Assert.IsFalse(fight.Beat());
            Assert.AreEqual(HushPhase.Lost, fight.Phase);
        }

        // ---- He is opened

        [Test]
        public void HeIsOpenForASecondAndAHalfAndNotAgainForFive()
        {
            Assert.IsFalse(fight.TryOpen(0));
            Begin(At(1, Inside));
            Assert.IsFalse(fight.IsOpen(10));

            Assert.IsTrue(fight.TryOpen(10));

            Assert.IsTrue(fight.IsOpen(11.4));
            Assert.IsFalse(fight.IsOpen(11.5));
            Assert.IsFalse(fight.TryOpen(14.9));
            Assert.IsFalse(fight.IsOpen(14.9), "a refused one opens nothing");
            Assert.IsTrue(fight.TryOpen(15), "and does not begin the time anew");
        }

        [Test]
        public void InANewFightHeCanBeOpenedAtOnce()
        {
            Begin(At(1, Inside));
            fight.TryOpen(10);
            fight.Look(10.1, new[] { At(1, Inside, isDown: true) });
            Assert.IsFalse(fight.IsOpen(10.2));
            fight.Look(13.2, new[] { At(1, Outside) });
            Begin(At(1, Inside));

            Assert.IsTrue(fight.TryOpen(14));
        }

        [Test]
        public void TheTimesAreThoseOfTheSheets()
        {
            string sheet = Sheets.Read("docs/sandbox/bosses-and-their-weapons.md");
            StringAssert.Contains($"When no standing player has been in it for {HushFight.HealsAfter} s, he heals", sheet);
            StringAssert.Contains($"After {HushFight.AgainAfterLoss} s those who fell wake at the lamp by the door", sheet);
            StringAssert.Contains($"**{HushFight.OpenAgainAfter} s until he can be opened again**", sheet);
            StringAssert.Contains($"A boss {HushFight.OpenFor.ToString(System.Globalization.CultureInfo.InvariantCulture)} s. It cannot be opened again until 5 s",
                Sheets.Read("docs/sandbox/first-weapons.md"));
        }

        private void Begin(params BossPlayer[] players) => Assert.IsTrue(fight.Strike(players));

        private static BossPlayer At(int id, float x, bool isDown = false) => new BossPlayer(id, HushPlace.Standing(x, 11), isDown);
    }
}
