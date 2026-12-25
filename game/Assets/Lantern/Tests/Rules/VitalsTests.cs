using System;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class VitalsTests
    {
        private static Vitals With(int health, int light = 0, int most = 100)
        {
            var one = new Vitals(most);
            if (health < most)
                Assert.IsTrue(one.Hurt(most - health, -100));
            one.AddLight(light - one.Light);
            return one;
        }

        private static Vitals Fallen(bool asGhost, int light = 0)
        {
            Vitals one = With(0, light);
            Assert.IsTrue(one.Falls(asGhost, 10));
            return one;
        }

        [Test]
        public void OneBeginsWithFullHealthAndLightForAHeal()
        {
            var one = new Vitals(120);
            Assert.AreEqual((120, 120, 3, LifeState.Stands, false), (one.Health, one.Most, one.Light, one.State, one.IsHealing));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Vitals(0));
        }

        [Test]
        public void AHitTakesHealthAndThenNothingHurtsForASecond()
        {
            var one = new Vitals(100);
            Assert.IsTrue(one.Hurt(30, 5));
            Assert.IsFalse(one.Hurt(30, 5.89));
            Assert.AreEqual(70, one.Health);
            // Their own PC counts the second. News of the next hit may come a little sooner after that of the first.
            Assert.IsTrue(one.Hurt(30, 5.91));
            Assert.AreEqual(40, one.Health);
            Assert.IsFalse(one.Hurt(0, 9));
            Assert.IsFalse(one.Hurt(-5, 9));
            Assert.IsTrue(one.Hurt(5, 9), "a hit without damage makes nobody safe");
            Assert.AreEqual(35, one.Health);
        }

        [Test]
        public void NobodyHasLessThanNoHealthOrFallsWithSome([Values] bool asGhost)
        {
            Vitals one = With(10);
            Assert.IsFalse(one.Falls(asGhost, 1));
            Assert.AreEqual(LifeState.Stands, one.State);
            Assert.IsTrue(one.Hurt(int.MaxValue, 1));
            Assert.AreEqual(0, one.Health);
            Assert.IsFalse(one.Hurt(5, 3), "no second hit before they fall");
            Assert.IsTrue(one.Falls(asGhost, 3));
            Assert.AreEqual((asGhost ? LifeState.Ghost : LifeState.Waits, 3d), (one.State, one.Since));
            Assert.IsFalse(one.Falls(!asGhost, 4), "once");
            Assert.IsFalse(one.Hurt(5, 9));
            Assert.AreEqual((asGhost ? LifeState.Ghost : LifeState.Waits, 3d), (one.State, one.Since));
        }

        [Test]
        public void AFriendGivesTwoFifthsOfHealthAndTwoSafeSeconds()
        {
            Vitals one = Fallen(true, light: 1);
            Assert.IsFalse(one.Wakes(12), "a Ghost waits for a friend");
            Assert.IsTrue(one.GetsUp(12));
            Assert.AreEqual((40, 1, LifeState.Stands, 12d), (one.Health, one.Light, one.State, one.Since));
            Assert.IsFalse(one.Hurt(5, 13.99));
            Assert.IsTrue(one.Hurt(5, 14));
            Assert.IsFalse(one.GetsUp(15));
            Assert.AreEqual(35, one.Health);
            var small = new Vitals(1);
            small.Hurt(1, 0);
            small.Falls(true, 0);
            small.GetsUp(1);
            Assert.AreEqual(1, small.Health);
        }

        [Test]
        public void ALampGivesFullHealthAndLightForAHeal([Values(0, 2, 3, 7)] int light)
        {
            Vitals one = Fallen(false, light);
            Assert.IsFalse(one.GetsUp(12), "no friend brings back whoever waits for the lamp");
            Assert.IsTrue(one.Wakes(13));
            Assert.AreEqual((100, Math.Max(3, light), LifeState.Stands, 13d), (one.Health, one.Light, one.State, one.Since));
            Assert.IsFalse(one.Hurt(5, 14.99));
            Assert.IsTrue(one.Hurt(5, 15));
            Assert.IsFalse(one.Wakes(16));
            Assert.AreEqual(95, one.Health);
        }

        [Test]
        public void AHealThatBeganWithTheLastHealthGoneEndsWithTheFall([Values] bool asGhost)
        {
            var one = new Vitals(100);
            one.AddLight(Vitals.MostLight);
            Assert.IsTrue(one.Hurt(100, 10));
            one.StartHeal(10);
            Assert.IsTrue(one.Falls(asGhost, 10));
            Assert.IsFalse(one.IsHealing);
            Assert.IsNull(one.HealsAt);
            one.Tend(20);
            Assert.AreEqual((0, Vitals.MostLight), (one.Health, one.Light));
        }

        [Test]
        public void AGhostMayGoToItsLampAfterAll()
        {
            Vitals one = Fallen(true);
            Assert.IsTrue(one.GoesToItsLamp(20));
            Assert.AreEqual((LifeState.Waits, 20d), (one.State, one.Since));
            Assert.IsFalse(one.GoesToItsLamp(21));
            Assert.IsTrue(one.Wakes(23));
            Assert.IsFalse(one.GoesToItsLamp(24));
            Assert.AreEqual(LifeState.Stands, one.State);
        }

        [Test]
        public void AHitFromBeforeTheyWokeCostsNothing([Values] bool atALamp)
        {
            Vitals one = Fallen(!atALamp, light: 6);
            Assert.IsTrue(atALamp ? one.Wakes(13) : one.GetsUp(13));
            Assert.IsTrue(one.Hurt(5, 15.5));
            Assert.IsTrue(one.StartHeal(16));
            int health = one.Health;
            Assert.IsFalse(one.Hurt(30, 16.5, struck: 12.9), "that was at the old place");
            Assert.IsTrue(one.IsHealing, "nor does it end what they do at the new one");
            Assert.AreEqual(health, one.Health);
            Assert.IsTrue(one.Hurt(30, 16.6, struck: 16.4));
            Assert.AreEqual((health - 30, false), (one.Health, one.IsHealing));
        }

        [Test]
        public void AHealTakesItsTimeAndThreeLight()
        {
            Vitals one = With(50, light: 4);
            Assert.IsTrue(one.StartHeal(1));
            Assert.IsFalse(one.StartHeal(1.5), "it is under way");
            Assert.IsFalse(one.Tend(1.79));
            Assert.AreEqual((50, 4, true), (one.Health, one.Light, one.IsHealing));
            Assert.IsTrue(one.Tend(1.8));
            Assert.IsFalse(one.Tend(1.9));
            Assert.AreEqual((70, 1, false), (one.Health, one.Light, one.IsHealing));
            Assert.IsFalse(one.StartHeal(2), "too little Light");
            Assert.IsFalse(one.IsHealing);
        }

        [Test]
        public void TheFixedPriceOfAHealIsPaidWhenItIsDone()
        {
            Vitals one = With(20, light: 2);
            Assert.IsFalse(one.StartHeal(1), "it costs three");
            Assert.IsTrue(one.StartHeal(1, 2));
            Assert.IsTrue(one.Tend(1.8));
            Assert.AreEqual((40, 0), (one.Health, one.Light));

            // The one before is nearly done, and costs what it cost.
            one.AddLight(5);
            Assert.IsTrue(one.StartHeal(3, 2));
            Assert.IsTrue(one.StartHeal(3.75, 3));
            Assert.AreEqual((60, 3), (one.Health, one.Light));
            Assert.IsTrue(one.Tend(4.6));
            Assert.AreEqual((80, 0), (one.Health, one.Light));

            // A second try does not change the price of the first.
            one.AddLight(5);
            Assert.IsTrue(one.StartHeal(6, 2));
            Assert.IsFalse(one.StartHeal(6.2, 3));
            one.Tend(6.8);
            Assert.AreEqual((100, 3), (one.Health, one.Light));
        }

        [Test]
        public void WhoeverHasTooLittleLightLeftForThePriceIsNotHealed([Values(2, 3)] int costs)
        {
            Vitals one = With(20, light: 3);
            Assert.IsTrue(one.StartHeal(1, costs));
            one.AddLight(-(4 - costs));
            Assert.IsTrue(one.Tend(1.8));
            Assert.AreEqual((20, costs - 1), (one.Health, one.Light));
            foreach (int wrong in new[] { 0, -1, 10 })
                Assert.Throws<ArgumentOutOfRangeException>(() => one.StartHeal(5, wrong));
        }

        [Test]
        public void AHealIsAFifthOfFullHealthAndNeverMoreThanFull()
        {
            Vitals strong = With(50, light: 3, most: 300);
            strong.StartHeal(1);
            strong.Tend(2);
            Assert.AreEqual(110, strong.Health);
            Vitals nearly = With(95, light: 9);
            nearly.StartHeal(1);
            nearly.Tend(2);
            Assert.AreEqual((100, 6), (nearly.Health, nearly.Light));
            Assert.IsFalse(nearly.StartHeal(3), "nothing to heal");
            Assert.AreEqual(6, nearly.Light);
        }

        [Test]
        public void ANewHealEndsOneThatIsNearlyDone()
        {
            Vitals one = With(20, light: 9);
            one.StartHeal(1);
            Assert.IsTrue(one.StartHeal(1.72), "their PC saw the first one end");
            Assert.AreEqual((40, 6, true), (one.Health, one.Light, one.IsHealing));
            Assert.IsFalse(one.Tend(2.5), "the second takes its whole time");
            Assert.IsTrue(one.Tend(2.53));
            Assert.AreEqual((60, 3), (one.Health, one.Light));
        }

        [Test]
        public void AHealThatEndsEarlyCostsNothing([Values(1, 2, 3)] int how)
        {
            Vitals one = With(50, light: 3);
            Assert.IsTrue(one.Hurt(10, 1));
            Assert.IsTrue(one.StartHeal(1.3));
            if (how == 1)
                one.StopHeal(1.5);
            else if (how == 2)
                Assert.IsFalse(one.Hurt(10, 1.5), "it does nothing, but their PC has ended the heal");
            else
                Assert.IsTrue(one.Hurt(40, 2) && one.Falls(true, 2));
            Assert.IsFalse(one.IsHealing);
            Assert.IsFalse(one.Tend(5));
            Assert.AreEqual((how == 3 ? 0 : 40, 3), (one.Health, one.Light));
        }

        [Test]
        public void AHealThatWasDoneBeforeCounts([Values] bool isHit)
        {
            Vitals one = With(50, light: 3);
            one.StartHeal(1);
            if (isHit)
                Assert.IsTrue(one.Hurt(60, 1.85));
            else
                one.StopHeal(1.85);
            Assert.AreEqual((isHit ? 10 : 70, 0), (one.Health, one.Light));
        }

        [Test]
        public void NobodyWhoHasFallenHeals([Values] bool asGhost)
        {
            Vitals one = Fallen(asGhost, light: 9);
            Assert.IsFalse(one.StartHeal(11));
            Assert.IsFalse(one.Tend(15));
            Assert.AreEqual((0, 9), (one.Health, one.Light));
        }

        [Test]
        public void LightStaysBetweenNoneAndNine()
        {
            Vitals one = With(100);
            Assert.AreEqual(4, one.AddLight(4));
            Assert.AreEqual(5, one.AddLight(6), "what was taken of it");
            Assert.AreEqual(9, one.Light);
            Assert.AreEqual(0, one.AddLight(int.MaxValue));
            Assert.AreEqual(-9, one.AddLight(-20));
            Assert.AreEqual(0, one.Light);
        }

        [Test]
        public void FoodGivesHealthButNeverMoreThanTheyMayHave()
        {
            Vitals one = With(50);
            Assert.AreEqual((10, 60), (one.AddHealth(10), one.Health));
            Assert.AreEqual((0, 60), (one.AddHealth(-5), one.Health), "it hurts nobody");
            Assert.AreEqual((40, 100), (one.AddHealth(int.MaxValue), one.Health));
            Assert.AreEqual((0, 100), (one.AddHealth(10), one.Health));
        }

        [Test]
        public void FoodDoesNothingForSomebodyWithoutHealth([Values] bool asGhost)
        {
            Vitals one = With(0);
            Assert.AreEqual((0, 0), (one.AddHealth(10), one.Health), "they fall in this step");
            Assert.IsTrue(one.Falls(asGhost, 10));
            Assert.AreEqual((0, 0), (one.AddHealth(10), one.Health));
        }

        [Test]
        public void AHealGoesOnWhileTheyEatAndCostsNothingIfTheyAreWholeByThen([Values(10, 15)] int food)
        {
            Vitals one = With(85, 3);
            Assert.IsTrue(one.StartHeal(10));
            Assert.AreEqual(food, one.AddHealth(food));
            Assert.IsTrue(one.IsHealing);
            one.Tend(11);
            Assert.AreEqual((100, food == 10 ? 0 : 3, false), (one.Health, one.Light, one.IsHealing));
        }

        [Test]
        public void ASpareFlameGivesWhatIsNewOfFullHealth()
        {
            Vitals one = With(50);
            one.Grow(120);
            Assert.AreEqual((70, 120), (one.Health, one.Most));
            one.Grow(120);
            one.Grow(100);
            Assert.AreEqual((70, 120), (one.Health, one.Most));
            Vitals ghost = Fallen(true);
            ghost.Grow(120);
            Assert.AreEqual((0, 120), (ghost.Health, ghost.Most));
            ghost.GetsUp(20);
            Assert.AreEqual(48, ghost.Health);
        }

        [Test]
        public void WhateverHappensHealthLightAndStateFitTogether([Range(1, 5)] int seed)
        {
            var random = new Random(seed);
            var one = new Vitals(100);
            double now = 0;
            int falls = 0, heals = 0;
            for (int i = 0; i < 20_000; i++)
            {
                now += random.NextDouble() * 0.4;
                int light = one.Light;
                switch (random.Next(10))
                {
                    case 0: case 1:
                        if (one.Hurt(random.Next(40), now) && one.Health == 0)
                            falls += one.Falls(random.Next(2) == 0, now) ? 1 : 0;
                        break;
                    case 2: one.StartHeal(now); break;
                    case 3: if (random.Next(4) == 0) one.StopHeal(now); break;
                    case 4: if (random.Next(5) == 0) one.GetsUp(now); break;
                    case 5: if (random.Next(5) == 0) one.Wakes(now); break;
                    case 6: if (random.Next(20) == 0) one.GoesToItsLamp(now); break;
                    case 7: one.AddLight(1); break;
                    case 8: one.AddHealth(random.Next(-3, 6)); break;
                    default: one.Tend(now); break;
                }
                heals += one.Light < light ? 1 : 0;
                Assert.That(one.Health, Is.InRange(0, one.Most));
                Assert.That(one.Light, Is.InRange(0, 9));
                Assert.AreEqual(one.State == LifeState.Stands, one.Health > 0);
                Assert.IsFalse(one.IsHealing && one.State != LifeState.Stands);
                Assert.LessOrEqual(one.Since, now);
            }
            Assert.Greater(falls, 50, "otherwise it was too tame");
            Assert.Greater(heals, 50, "otherwise it was too tame");
        }
    }
}
