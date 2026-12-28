using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private void Furniture(ItemKind kind, int column, int row = 0) =>
            objects.Put(new WorldObject(kind, At(column, row)));

        private BossPart Sign(NobodyPart kind) => Parts.Single(part => part.Kind == (byte)kind);

        private Pc Furnish(int players = 1, bool all = true)
        {
            OpenTheCrookedHouse(isDim: false);
            host.Rolls = new Rolls(n => n == 3 ? 1 : 0);
            Pc reed = Comes(1, 10);
            for (int p = 2; p <= players; p++)
                Comes(p, 14);
            if (all)
            {
                Furniture(ItemKind.Chair, 11);
                Furniture(ItemKind.Table, 9);
                Furniture(ItemKind.PearlLamp, 8);
                Fight(11);
            }
            TheDimBegins();
            PlayATick();
            Assert.IsTrue(IsFighting);
            return reed;
        }

        [TestCase(1, 700, 234)]
        [TestCase(2, 933, 311)]
        [TestCase(3, 1400, 467)]
        [TestCase(4, 1866, 622)]
        public void NobodyFurnishOneTurnAtATimeEvenIfAllStoodBeforeTheFight(int players, int full, int share)
        {
            Pc reed = Furnish(players);
            Assert.AreEqual(At(8, 0).X + 0.5f, Sign(NobodyPart.GlowLight).X);
            Assert.AreEqual(2, Parts.Count);
            Fight(9.94);
            Assert.AreEqual(full, Home.Health);
            Assert.IsTrue(reed.Guest.Attacks.ContainsKey(NobodyHome.Number));
            Fight(0.12);
            Assert.AreEqual(full - share, Home.Health);
            Assert.AreEqual(At(9, 0).X + 1, Sign(NobodyPart.GlowTable).X);
            Sign(NobodyPart.CountedLight);
            Fight(9.8);
            Assert.AreEqual(full - share, Home.Health);
            Fight(0.2);
            Assert.AreEqual(full - 2 * share, Home.Health);
            Sign(NobodyPart.CountedTable);
            Sign(NobodyPart.GlowChair);
            Fight(9.8);
            Assert.IsTrue(IsFighting);
            Fight(0.5);
            Assert.AreEqual((BossPhase.Beaten, 0), (Home.Phase, Home.Health));
            Assert.IsEmpty(Parts);
            Assert.IsEmpty(reed.Guest.PartsOf(NobodyHome.Number));
            Assert.AreEqual(ObjectKind.PearlLamp, objects[At(8, 0)].Kind);
        }

        [Test]
        public void NobodyFurnishLateFriendSeesTheSignsAndTheThirdShareAlwaysWins()
        {
            Furnish();
            Fight(10.2);
            Pc second = Comes(2, 14);
            Assert.AreEqual(2, Home.Players);
            var seen = new NobodySigns();
            seen.Read(second.Guest.PartsOf(NobodyHome.Number), now);
            Assert.IsTrue(seen.Visible && seen.Light && !seen.Table && !seen.Chair);
            Assert.AreEqual(0, seen.Glow);
            Fight(5);
            Assert.AreEqual(311, Home.Health);
            // Even a point left by scaling between party sizes must not need a fourth kind.
            host.SetBoss(Home.With(312, 0));
            Fight(9.6);
            Assert.AreEqual((BossPhase.Beaten, 0), (Home.Phase, Home.Health));
        }

        [Test]
        public void NobodyFurnishFirstOfItsKindOnlyAndTheNextStartsAtZeroAfterRemoval()
        {
            Pc reed = Furnish(all: false);
            Furniture(ItemKind.Chair, 11);
            Fight(0.2);
            Furniture(ItemKind.LampPost, 10);
            Fight(0.2);
            Furniture(ItemKind.Lamp, 8);
            Furniture(ItemKind.Table, 12);
            Fight(8.6);
            Sign(NobodyPart.GlowChair);
            Spot floor = At(11, -1);
            Block was = truth[floor];
            truth[floor] = default;
            objects.LetGo(floor, loose);
            truth[floor] = was;
            Stand(reed, 11);
            Fight(0.2);
            Assert.AreEqual(At(10, 0).X + 0.5f, Sign(NobodyPart.GlowLight).X);
            Fight(9.6);
            Assert.AreEqual(700, Home.Health);
            Fight(0.4);
            Assert.AreEqual(466, Home.Health);
            Sign(NobodyPart.GlowTable);
            Fight(24);
            Assert.AreEqual(232, Home.Health, "the spare lamp earns nothing");
        }

        [Test]
        public void NobodyFurnishOnlyWholeThingsInsideAndTheLeftOfTwoOldLamps()
        {
            OpenTheCrookedHouse(isDim: false);
            Comes(1, 10);
            Furniture(ItemKind.Table, 17, 4);
            Furniture(ItemKind.LampPost, 7, 6);
            Furniture(ItemKind.Bed, 5);
            Furniture(ItemKind.PaperLantern, 12, 6);
            Furniture(ItemKind.Lamp, 8);
            TheDimBegins();
            PlayATick();
            Assert.AreEqual(At(8, 0).X + 0.5f, Sign(NobodyPart.GlowLight).X);
            Fight(35);
            Assert.AreEqual(466, Home.Health);
            Assert.IsFalse(Parts.Any(part => part.Kind >= 3 && part.Kind <= 5));
        }

        [Test]
        public void NobodyFurnishTheMovingFrontVisitsEachCentreOnceEvenAfterAStop()
        {
            var place = new NobodyHouse(new Area(100, 40, 20, 12));
            var right = new NobodyGust(place, 0, true);
            Assert.IsNull(right.Contact(108.5f, 0, 1.24f));
            Assert.AreEqual(1.25f, right.Contact(108.5f, 1.24f, 1.25f));
            Assert.IsNull(right.Contact(108.5f, 1.25f, right.Length));
            Assert.IsNull(right.Contact(102.5f, 0, right.Warning));
            Assert.AreEqual(right.Warning, right.Contact(102.5f, right.Warning, 0.81f));
            Assert.IsNull(right.Contact(102.5f, 0.81f, right.Length));
            var resumed = new NobodyGust(place, 3, true);
            Assert.IsNull(resumed.Contact(107, 0, resumed.Length));
            Assert.IsNull(resumed.Contact(106.5f, 0, resumed.Length));
            Assert.AreEqual(0.95f, resumed.Contact(108.5f, 0, 1).Value, 0.0001);
            var left = new NobodyGust(place, 10, false);
            Assert.IsNull(left.Contact(110, 0, left.Length));
            Assert.IsNull(left.Contact(112, 0, left.Length));
            Assert.AreEqual(0.95f, left.Contact(108.5f, 0, 1).Value, 0.0001);
            var fromRight = new NobodyGust(place, 16, false);
            Assert.AreEqual(fromRight.Warning, fromRight.Contact(117.5f, 0, 1));
        }

        [TestCase(6.5f, 0, true)]
        [TestCase(6.4f, 0, false)]
        [TestCase(8.5f, 2, true)]
        [TestCase(8.5f, 2.1f, false)]
        [TestCase(7, 1.5f, false)]
        public void NobodyFurnishFeetGuardAtContactInBothDirections(float column, float up, bool guards)
        {
            Pc reed = Furnish();
            BossAttack gust = NextGust(reed);
            Stand(reed, column, up);
            WaitFor(() => now - gust.Begins >= 1.22);
            Sign(NobodyPart.GlowLight);
            Fight(0.05);
            Sign(guards ? NobodyPart.GlowLight : NobodyPart.TippedTurnLight);
            Stand(reed, 14);
            Fight(0.3);
            Sign(guards ? NobodyPart.GlowLight : NobodyPart.TippedTurnLight);
            Sign(NobodyPart.TippedTable);
            Sign(NobodyPart.TippedChair);
            Assert.AreEqual(4, Parts.Count);
        }

        [Test]
        public void NobodyFurnishAGhostCanGuardWithTheirFeet()
        {
            Pc reed = Furnish(2);
            BossAttack gust = NextGust(reed);
            Stand(reed, 6.5f);
            host.Hurt(1, 500, HurtFrom.NoArmourHelps);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            WaitFor(() => now - gust.Begins > 1.3);
            Sign(NobodyPart.GlowLight);
        }

        [Test]
        public void NobodyFurnishTippingKeepsTheTurnButRestartsItsTenSeconds()
        {
            Pc reed = Furnish();
            BossPart lamp = Sign(NobodyPart.GlowLight);
            BossAttack gust = NextGust(reed);
            Stand(reed, 14);
            WaitFor(() => now - gust.Begins > 1.3);
            Sign(NobodyPart.TippedTurnLight);
            Stand(reed, 10);
            WaitForTheOpenStove();
            Assert.AreNotEqual(lamp.Number, Sign(NobodyPart.GlowLight).Number);
            Fight(9.9);
            Assert.AreEqual(700, Home.Health);
            Fight(0.2);
            Assert.AreEqual(466, Home.Health);
            Sign(NobodyPart.GlowTable);
        }

        [Test]
        public void NobodyFurnishTakingAwayAndReplacingTheSameLampStartsAFreshGlow()
        {
            Furnish(all: false);
            Furniture(ItemKind.Lamp, 8);
            var signs = new NobodySigns();
            signs.Read(Parts, now);
            BossPart first = signs.Glowing.Value;
            Fight(9);
            Spot floor = At(8, -1);
            Block before = truth[floor];
            truth[floor] = default;
            objects.LetGo(floor, loose);
            truth[floor] = before;
            Furniture(ItemKind.Lamp, 8);
            signs.Read(Parts, now);
            Assert.AreEqual(0, signs.Glow);
            Assert.AreNotEqual(first.Number, signs.Glowing.Value.Number);
            Fight(9.9);
            Assert.AreEqual(700, Home.Health);
            Fight(0.3);
            Assert.AreEqual(466, Home.Health);
            Furniture(ItemKind.Lamp, 9);
            Fight(12);
            Assert.AreEqual(466, Home.Health);
        }

        [Test]
        public void NobodyFurnishProgressIsClearedOnLeavingAndOnReopening([Values] bool reopen)
        {
            Pc reed = Furnish();
            Fight(11);
            Sign(NobodyPart.CountedLight);
            if (reopen)
            {
                Use(Reopened(harbour));
                Assert.IsEmpty(Parts);
                reed = Comes(1, 10);
            }
            else
            {
                Stand(reed, -6);
                Fight(4);
                Assert.IsEmpty(Parts);
                Stand(reed, 10);
                Fight(0.5);
            }
            Assert.AreEqual((BossPhase.Fighting, 700), (Home.Phase, Home.Health));
            Assert.AreEqual(2, Parts.Count, "only the set and the new glow");
            Sign(NobodyPart.GlowLight);
            Fight(9);
            Assert.AreEqual(700, Home.Health);
        }

        [Test]
        public void NobodyFurnishATipAtNineSecondsKeepsThePreviousShareAndTheTableGoesFirst()
        {
            Pc reed = Furnish(all: false);
            Furniture(ItemKind.Lamp, 8);
            // Long steps put the return Gust exactly where we want it on the table's clock.
            void After(double seconds)
            {
                now += seconds;
                host.Tick(now);
            }
            After(10.01);
            Assert.AreEqual(466, Home.Health);
            After(2.41);
            Assert.AreEqual(16, SetLeft(Parts));
            After(0.81);
            Furniture(ItemKind.Table, 9);
            After(0.1);
            Furniture(ItemKind.Chair, 11);
            Stand(reed, 14);
            After(7.5);
            After(1.39);
            Sign(NobodyPart.GlowTable);
            After(0.02);
            Sign(NobodyPart.TippedTurnTable);
            Sign(NobodyPart.CountedLight);
            Stand(reed, 10);
            WaitForTheOpenStove();
            Sign(NobodyPart.GlowTable);
            Fight(9.9);
            Assert.AreEqual(466, Home.Health);
            Fight(0.2);
            Assert.AreEqual(232, Home.Health);
            Sign(NobodyPart.GlowChair);
        }

        [Test]
        public void NobodyFurnishALongStepCanFinishTheFreshTurnAfterAGust()
        {
            Pc reed = Furnish(all: false);
            Furniture(ItemKind.Chair, 11);
            Stand(reed, 14);
            BossAttack gust = NextGust(reed);
            now = gust.Begins + 2.4 + 10.01;
            host.Tick(now);
            Sign(NobodyPart.CountedChair);
            Assert.AreEqual(466, Home.Health);
        }

        [Test]
        public void NobodyFurnishWrappingNumbersSkipTheSetTheOpenStoveAndTheCountedChair()
        {
            Furnish(all: false);
            Furniture(ItemKind.Chair, 11);
            Fight(10.1);
            byte chair = Sign(NobodyPart.CountedChair).Number;
            WaitForTheOpenStove();
            byte door = Door.Number;
            Spot floor = At(8, -1);
            Block before = truth[floor];
            for (int i = 0; i < 260; i++)
            {
                Furniture(ItemKind.Lamp, 8);
                Assert.AreEqual(door, Door.Number);
                Assert.AreEqual(chair, Sign(NobodyPart.CountedChair).Number);
                Assert.AreEqual(4, Parts.Select(one => one.Number).Distinct().Count());
                truth[floor] = default;
                objects.LetGo(floor, loose);
                truth[floor] = before;
            }
        }

        [Test]
        public void NobodyFurnishOnlyTheOldestOfEachKindTips()
        {
            Pc reed = Furnish(all: false);
            Furniture(ItemKind.Lamp, 10);
            Fight(0.1);
            Furniture(ItemKind.Lamp, 8);
            Furniture(ItemKind.Table, 11);
            Furniture(ItemKind.Chair, 13);
            Stand(reed, 5);
            BossAttack gust = NextGust(reed);
            WaitFor(() => now - gust.Begins > 1.3);
            Sign(NobodyPart.GlowLight);
            WaitFor(() => now - gust.Begins > 1.9);
            Assert.AreEqual(At(10, 0).X + 0.5f, Sign(NobodyPart.TippedTurnLight).X);
            Sign(NobodyPart.TippedTable);
            Sign(NobodyPart.TippedChair);
            Assert.AreEqual(4, Parts.Count);
            var signs = new NobodySigns();
            signs.Read(Parts, now);
            Assert.IsNull(signs.Glowing);
            Assert.IsFalse(signs.Visible);
        }

        [TestCase(NobodyPart.CountedLight, true, false, false)]
        [TestCase(NobodyPart.CountedTable, false, true, false)]
        [TestCase(NobodyPart.CountedChair, false, false, true)]
        public void NobodyFurnishEachSignCanBeFirstAndGoesAwayWithTheParts(NobodyPart first,
            bool light, bool table, bool chair)
        {
            var signs = new NobodySigns();
            signs.Read(new[] { new BossPart((byte)first, 1, 0, 8, 0) }, 1);
            Assert.IsTrue(signs.Visible);
            Assert.AreEqual((light, table, chair), (signs.Light, signs.Table, signs.Chair));
            signs.Read(System.Array.Empty<BossPart>(), 2);
            Assert.IsFalse(signs.Visible);
        }

        [Test]
        public void NobodyFurnishGlowKeepsItsTimeWhenTheListComesAgain()
        {
            Pc reed = Furnish();
            Fight(0.3);
            var signs = new NobodySigns();
            signs.Read(reed.Guest.PartsOf(NobodyHome.Number), now);
            Assert.IsFalse(signs.Visible);
            Assert.AreEqual(0, signs.Glow);
            Assert.AreEqual((At(8, 0).X - 1.5f, At(8, 0).X + 2.5f, (float)house.Inside.Y),
                (signs.Left, signs.Right, signs.Floor));
            double start = now;
            WaitForTheOpenStove();
            Fight(0.3);
            signs.Read(reed.Guest.PartsOf(NobodyHome.Number), now);
            Assert.AreEqual((now - start) / 10, signs.Glow, 0.0001);
            Fight(7);
            signs.Read(reed.Guest.PartsOf(NobodyHome.Number), now);
            Assert.AreEqual(0, signs.Glow);
            Assert.IsTrue(signs.Visible && signs.Light);
            Assert.AreEqual((At(9, 0).X - 1f, At(9, 0).X + 3f), (signs.Left, signs.Right));
        }
    }
}
