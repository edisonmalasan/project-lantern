using NUnit.Framework;

namespace Lantern.Tests
{
    public sealed class GameOptionsTests
    {
        [SetUp]
        public void StartFresh()
        {
            GameOptions.ReadAgain("Test ");
            GameOptions.Erase();
        }

        [TearDown]
        public void PutBack()
        {
            GameOptions.Erase();
            GameOptions.ReadAgain("");
        }

        [Test]
        public void StartsAtEightWithShakeOn()
        {
            Assert.AreEqual(8, GameOptions.MusicLevel);
            Assert.AreEqual(8, GameOptions.EffectsLevel);
            Assert.IsTrue(GameOptions.CameraShake);
        }

        [Test]
        public void ChoicesAreStillThereAfterReadingThemAgain()
        {
            GameOptions.MusicLevel = 3;
            GameOptions.EffectsLevel = 0;
            GameOptions.CameraShake = false;

            GameOptions.ReadAgain("Test ");
            Assert.AreEqual(3, GameOptions.MusicLevel);
            Assert.AreEqual(0, GameOptions.EffectsLevel);
            Assert.IsFalse(GameOptions.CameraShake);
        }

        [Test]
        public void SaysSoOnceForEachRealChange()
        {
            int told = 0;
            void Count() => told++;
            GameOptions.Changed += Count;
            try
            {
                GameOptions.MusicLevel = 8;
                GameOptions.CameraShake = true;
                Assert.AreEqual(0, told, "nothing changed");
                GameOptions.MusicLevel = 9;
                GameOptions.EffectsLevel = 2;
                GameOptions.CameraShake = false;
                Assert.AreEqual(3, told);
            }
            finally
            {
                GameOptions.Changed -= Count;
            }
        }

        [Test]
        public void LevelsStayBetweenSilentAndLoudest()
        {
            GameOptions.MusicLevel = 99;
            Assert.AreEqual(10, GameOptions.MusicLevel);
            Assert.AreEqual(1f, GameOptions.MusicVolume);
            GameOptions.EffectsLevel = -4;
            Assert.AreEqual(0, GameOptions.EffectsLevel);
            Assert.AreEqual(0f, GameOptions.EffectsVolume);
        }
    }
}
