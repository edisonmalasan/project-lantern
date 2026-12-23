using System.Text.RegularExpressions;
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

            Assert.IsNull(SpiritPictures.For("nobody"));
        }
    }
}
