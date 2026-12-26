using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>A picture that is missing must never stop the game or hide a danger.</summary>
    public sealed class PictureSheetTests
    {
        [Test]
        public void AMissingPictureIsAPlainShapeOfTheSameSizeAndSaysSoOnce()
        {
            LogAssert.Expect(LogType.Error, new Regex("No picture \"wave\""));
            PictureSheet nothing = PictureSheet.For("no such sheet");

            Assert.AreEqual(0.6f, nothing["wave"].bounds.size.x, 0.001f);
            Assert.AreEqual(0.5f, nothing["wave"].bounds.size.y, 0.001f);
            Assert.AreEqual(0f, nothing["wave"].bounds.min.y, 0.001f, "It stands on the floor.");
            Assert.AreEqual(2.4f, nothing["body"].bounds.size.x, 0.001f);
            Assert.IsNotNull(nothing["no such picture"]);
            Assert.AreEqual(1f, nothing["beam"].texture.GetPixel(0, 0).a, "The thread of light is still seen.");
        }

        [Test]
        public void ADrawingThatIsNotOnItsSheetIsReplacedToo()
        {
            LogAssert.Expect(LogType.Error, new Regex("No picture \"no such picture\""));

            Assert.IsNotNull(PictureSheet.For("dangers")["no such picture"]);
        }

        [Test]
        public void ACharacterWithoutPicturesIsSaidToHaveNone()
        {
            LogAssert.Expect(LogType.Error, new Regex("No pictures of \"nobody\""));

            Assert.IsFalse(SpiritPictures.Has("nobody"));
        }

        [Test]
        public void EveryMaskWithEveryFireInEveryColourHasAllItsPictures()
        {
            var places = new SpiritRig.Place[SpiritRig.Most];
            foreach (MaskShape mask in System.Enum.GetValues(typeof(MaskShape)))
            foreach (FlameShape flame in System.Enum.GetValues(typeof(FlameShape)))
            foreach (FlameColour colour in System.Enum.GetValues(typeof(FlameColour)))
            {
                SpiritPictures pictures = SpiritPictures.For(new Face(mask, flame, colour));
                Assert.IsNotNull(pictures, $"{mask} {flame} {colour}");
                var puppet = new SpiritPuppet(SpiritPictures.Motion, pictures.Rig, pictures.Mask, 0);
                foreach (SpiritMove move in System.Enum.GetValues(typeof(SpiritMove)))
                {
                    puppet.Play(move);
                    puppet.Update(0.1f, 3f, 0f);
                    for (int i = pictures.Rig.Arrange(puppet.Pose, places) - 1; i >= 0; i--)
                        Assert.IsNotNull(pictures[places[i].Part], places[i].Part);
                }
                foreach (float revive in new[] { 0f, 0.5f, 1f })
                    for (int i = pictures.Rig.ArrangeGhost(puppet.Pose, revive, 0f, places) - 1; i >= 0; i--)
                        Assert.IsNotNull(pictures[places[i].Part], places[i].Part);
            }
        }
    }
}
