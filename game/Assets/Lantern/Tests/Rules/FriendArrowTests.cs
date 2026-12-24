using System;
using System.Collections.Generic;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The arrows to friends and the marks of pings at the edge of the picture: screens-and-controls.md.</summary>
    public sealed class FriendArrowTests
    {
        // 14 Blocks high on 1080 pixels: 77.14 to a Block, and 24.89 across. The player stands in the middle of it.
        private static readonly Picture View = new Picture(100, 50);
        private static readonly Body You = new Body(100, 50, 0.6f, 1.4f);

        private static readonly ScreenArea[] KeptFree = { new ScreenArea(48, 48, 446, 128), new ScreenArea(48, 240, 316, 208), new ScreenArea(48, 1014, 550, 56) };

        private static FriendThere Friend(float x, float y, int health = 100, bool isGhost = false, int player = 1) =>
            new FriendThere(player, new Body(x, y, 0.6f, 1.4f), health, 100, isGhost);

        private static EdgeMarks Marks(ScreenArea[] keptFree, params FriendThere[] friends) =>
            EdgeMarks.Place(View, You, friends, Array.Empty<Ping>(), keptFree ?? Array.Empty<ScreenArea>());

        private static FriendArrow Only(float x, float y) => Marks(null, Friend(x, y)).Arrows[0];

        private static void IsAt(float x, float y, FriendArrow arrow)
        {
            Assert.AreEqual(x, arrow.X, 0.5f, "across");
            Assert.AreEqual(y, arrow.Y, 0.5f, "down");
        }

        [Test]
        public void ThePictureIsMeasuredFromItsTopLeft()
        {
            Assert.AreEqual(960, View.PixelX(100), 0.01f);
            Assert.AreEqual(540, View.PixelY(50), 0.01f);
            Assert.AreEqual(1037.14f, View.PixelX(101), 0.01f);
            Assert.AreEqual(462.86f, View.PixelY(51), 0.01f);
        }

        [Test]
        public void AFriendInThePictureHasNoArrow()
        {
            Assert.IsEmpty(Marks(null, Friend(105, 52)).Arrows);
            // A part still shows: 12.44 Blocks to the side, and they are 0.6 wide.
            Assert.IsEmpty(Marks(null, Friend(112.7f, 50)).Arrows);
            Assert.IsEmpty(Marks(null, Friend(100, 57.6f)).Arrows);
        }

        [Test]
        public void AFriendOfWhomNothingShowsHasOne()
        {
            Assert.AreEqual(1, Marks(null, Friend(112.9f, 50)).Arrows.Count);
            Assert.AreEqual(1, Marks(null, Friend(87.1f, 50)).Arrows.Count);
            Assert.AreEqual(1, Marks(null, Friend(100, 57.8f)).Arrows.Count);
            Assert.AreEqual(1, Marks(null, Friend(100, 42.2f)).Arrows.Count);
        }

        [Test]
        public void ItStandsAtTheEdgeTowardTheFriendAndPointsThere()
        {
            FriendArrow right = Only(140, 50);
            IsAt(1860, 540, right);
            Assert.AreEqual(0, right.Degrees, 0.01f);
            Assert.AreEqual(1, right.Player);

            FriendArrow up = Only(100, 80);
            IsAt(960, 60, up);
            Assert.AreEqual(90, up.Degrees, 0.01f);

            FriendArrow left = Only(60, 50);
            IsAt(60, 540, left);
            Assert.AreEqual(180, left.Degrees, 0.01f);

            FriendArrow down = Only(100, 20);
            IsAt(960, 1020, down);
            Assert.AreEqual(270, down.Degrees, 0.01f);
        }

        [Test]
        public void ItStandsWhereTheLineLeavesThePictureAndThenComesSixtyInward()
        {
            // 40 across and 10 up: the edge is 960 pixels from the middle, so 240 up.
            FriendArrow arrow = Only(140, 60);
            IsAt(1860, 300, arrow);
            Assert.AreEqual(14.04f, arrow.Degrees, 0.05f);
        }

        [Test]
        public void AtTheTopAndBottomItKeepsRoomForItsWords()
        {
            IsAt(144, 60, Only(85.5f, 58.5f));
            IsAt(1776, 1020, Only(114.5f, 41.5f));
        }

        [Test]
        public void FromOutsideThePictureTheLineStartsInItsMiddle()
        {
            var fallenBehind = new Body(100, 80, 0.6f, 1.4f);
            FriendArrow arrow = EdgeMarks.Place(View, fallenBehind, new[] { Friend(140, 50) }, Array.Empty<Ping>(), Array.Empty<ScreenArea>()).Arrows[0];
            IsAt(1860, 540, arrow);
            Assert.AreEqual(323.13f, arrow.Degrees, 0.05f, "It still points from you to them.");
            Assert.AreEqual(50, arrow.Blocks);
        }

        [Test]
        public void ItSaysTheWholeBlocksFromMiddleToMiddle()
        {
            Assert.AreEqual(40, Only(140, 50).Blocks);
            Assert.AreEqual(50, Only(130, 90).Blocks);
            Assert.AreEqual(20, Only(119.5f, 50).Blocks);
            Assert.AreEqual(19, Only(119.4f, 50).Blocks);
        }

        [Test]
        public void ItDroopsAtTwoFifthsOfFullHealth()
        {
            Assert.IsFalse(Marks(null, Friend(140, 50, health: 41)).Arrows[0].Droops);
            Assert.IsTrue(Marks(null, Friend(140, 50, health: 40)).Arrows[0].Droops);
            Assert.IsTrue(Marks(null, new FriendThere(1, new Body(140, 50, 0.6f, 1.4f), 2, 5, false)).Arrows[0].Droops);
            Assert.IsFalse(Marks(null, new FriendThere(1, new Body(140, 50, 0.6f, 1.4f), 3, 5, false)).Arrows[0].Droops);
        }

        [Test]
        public void AGhostShowsAnEmberAndDoesNotDroop()
        {
            FriendArrow ghost = Marks(null, Friend(140, 50, health: 0, isGhost: true)).Arrows[0];
            Assert.IsTrue(ghost.IsEmber);
            Assert.IsFalse(ghost.Droops);
            Assert.IsFalse(Only(140, 50).IsEmber);
        }

        [Test]
        public void ItSlidesOutOfWhatIsKeptFreeTheShorterWay()
        {
            // Without the health display it would stand at the top, 312 from the left. That is kept free up to
            // 626 across on the top edge, and down to 496 on the left one with the friends under it.
            FriendArrow arrow = Marks(KeptFree, Friend(70, 75)).Arrows[0];
            Assert.AreEqual(60, Only(70, 75).Y, 0.5f, "It is at the top without them.");
            IsAt(626, 60, arrow);
        }

        [Test]
        public void ItSlidesDownTheLeftEdgeWhenThatIsShorter()
        {
            FriendArrow arrow = Marks(KeptFree, Friend(60, 58)).Arrows[0];
            IsAt(60, 496, arrow);
        }

        [Test]
        public void ItStillPointsAtTheFriendFromWhereItSlidTo()
        {
            Assert.AreEqual(Only(70, 75).Degrees, Marks(KeptFree, Friend(70, 75)).Arrows[0].Degrees, 0.001f);
        }

        [Test]
        public void ItGoesRoundTheCornerWhenThatIsShorter()
        {
            FriendArrow arrow = Marks(new[] { new ScreenArea(200, 0, 600, 200) }, Friend(70, 75)).Arrows[0];
            IsAt(60, 248, arrow);
        }

        [Test]
        public void ThoseThatSlidToTheSamePlaceKeepTheOrderOfTheirTruePlaces()
        {
            EdgeMarks marks = Marks(KeptFree, Friend(60, 57, player: 1), Friend(60, 58, player: 2));
            IsAt(60, 592, marks.Arrows[0]);
            IsAt(60, 496, marks.Arrows[1]);
        }

        [Test]
        public void TheyKeepThatOrderAtTheLowerEndOfAFreeStretchToo()
        {
            EdgeMarks marks = Marks(new[] { new ScreenArea(1500, 850, 372, 156) }, Friend(140, 36, player: 1), Friend(140, 35, player: 2));
            IsAt(1860, 706, marks.Arrows[0]);
            IsAt(1860, 802, marks.Arrows[1]);
        }

        [Test]
        public void WhoHasNoRoomOnAShortStretchSlidesFromTheirOwnPlace()
        {
            // Only 256 pixels of the top are free: room for two. All three belong a little left of the middle.
            var keptFree = new[] { new ScreenArea(0, 0, 700, 200), new ScreenArea(1220, 0, 700, 200) };
            EdgeMarks marks = Marks(keptFree, Friend(96.667f, 80, player: 1), Friend(96.667f, 80, player: 2), Friend(96.667f, 80, player: 3));
            IsAt(832, 60, marks.Arrows[0]);
            IsAt(1084, 60, marks.Arrows[1]);
            IsAt(60, 248, marks.Arrows[2]);
        }

        [Test]
        public void TwoInTheSameDirectionStandBesideEachOther()
        {
            EdgeMarks marks = Marks(null, Friend(140, 50, player: 1), Friend(160, 50, player: 2));
            IsAt(1860, 492, marks.Arrows[0]);
            IsAt(1860, 588, marks.Arrows[1]);
            Assert.AreEqual(1, marks.Arrows[0].Player);
            Assert.AreEqual(2, marks.Arrows[1].Player);
        }

        [Test]
        public void ThreeStandInTheOrderOfTheirPlaces()
        {
            EdgeMarks marks = Marks(null, Friend(140, 49.9f, player: 1), Friend(140, 50.1f, player: 2), Friend(140, 50, player: 3));
            Assert.AreEqual(540, marks.Arrows[2].Y, 2, "The middle one stays.");
            Assert.AreEqual(marks.Arrows[2].Y + 96, marks.Arrows[0].Y, 0.5f, "The lower one below.");
            Assert.AreEqual(marks.Arrows[2].Y - 96, marks.Arrows[1].Y, 0.5f, "The higher one above.");
        }

        [Test]
        public void AtTheTopTheWordsLieSideBySide()
        {
            EdgeMarks marks = Marks(null, Friend(100, 80, player: 1), Friend(100, 90, player: 2));
            IsAt(834, 60, marks.Arrows[0]);
            IsAt(1086, 60, marks.Arrows[1]);
        }

        [Test]
        public void EachHasTheBoxOfItsWords()
        {
            void Box(float x, float y, float width, float height, FriendArrow arrow)
            {
                Assert.AreEqual(x, arrow.Box.X, 0.5f);
                Assert.AreEqual(y, arrow.Box.Y, 0.5f);
                Assert.AreEqual(width, arrow.Box.Width, 0.5f);
                Assert.AreEqual(height, arrow.Box.Height, 0.5f);
            }

            Box(1572, 504, 324, 72, Only(140, 50));
            Box(24, 504, 324, 72, Only(60, 50));
            Box(840, 24, 240, 148, Only(100, 80));
            Box(840, 908, 240, 148, Only(100, 20));
        }

        private static bool Overlap(ScreenArea a, ScreenArea b, float margin) =>
            a.X < b.Right + margin - 0.5f && a.Right > b.X - margin + 0.5f && a.Y < b.Bottom + margin - 0.5f && a.Bottom > b.Y - margin + 0.5f;

        [Test]
        public void NothingLiesOnAnythingElse()
        {
            var chance = new Random(1);
            for (int round = 0; round < 3000; round++)
            {
                var friends = new FriendThere[3];
                var pings = new Ping[4];
                for (int i = 0; i < 7; i++)
                {
                    float angle = round % 2 == 0 ? (float)(chance.NextDouble() * 6.3) : round * 0.01f + i * 0.005f;
                    float x = 100 + 60 * (float)Math.Cos(angle), y = 50 + 60 * (float)Math.Sin(angle);
                    if (i < 3)
                        friends[i] = Friend(x, y, player: i + 1);
                    else
                        pings[i - 3] = new Ping(i - 3, PingWord.Here, PingOn.Place, 0, x, y);
                }
                EdgeMarks marks = EdgeMarks.Place(View, You, friends, pings, KeptFree);
                Assert.AreEqual(3, marks.Arrows.Count);
                Assert.AreEqual(4, marks.Pings.Count, $"Round {round}: all fit.");
                var boxes = new List<ScreenArea>();
                foreach (FriendArrow arrow in marks.Arrows)
                    boxes.Add(arrow.Box);
                foreach (PingMark mark in marks.Pings)
                    boxes.Add(mark.Box);
                for (int i = 0; i < boxes.Count; i++)
                {
                    Assert.IsTrue(boxes[i].X >= -0.5f && boxes[i].Right <= 1920.5f && boxes[i].Y >= -0.5f && boxes[i].Bottom <= 1080.5f,
                        $"Round {round}: in the picture.");
                    foreach (ScreenArea area in KeptFree)
                        Assert.IsFalse(Overlap(boxes[i], area, 12), $"Round {round}: {boxes[i].X}, {boxes[i].Y} is on what is kept free.");
                    for (int j = i + 1; j < boxes.Count; j++)
                        Assert.IsFalse(Overlap(boxes[i], boxes[j], 0), $"Round {round}: {i} lies on {j}.");
                }
            }
        }

        [Test]
        public void WithoutRoomAPingIsLeftOutAndAFriendNever()
        {
            var all = new[] { new ScreenArea(0, 0, 1920, 1080) };
            var ping = new Ping(2, PingWord.Help, PingOn.Place, 0, 140, 50);
            EdgeMarks marks = EdgeMarks.Place(View, You, new[] { Friend(140, 50) }, new[] { ping }, all);
            IsAt(1860, 540, marks.Arrows[0]);
            Assert.IsEmpty(marks.Pings);
        }

        [Test]
        public void TheNewestPingChoosesFirst()
        {
            var old = new Ping(1, PingWord.Here, PingOn.Place, 0, 140, 50, 3);
            var young = new Ping(2, PingWord.Here, PingOn.Place, 0, 160, 50, 9);
            EdgeMarks marks = EdgeMarks.Place(View, You, Array.Empty<FriendThere>(), new[] { old, young }, Array.Empty<ScreenArea>());
            Assert.AreSame(young, marks.Pings[0].Ping);
            Assert.AreEqual(540, marks.Pings[0].Y, 0.5f);
            Assert.AreEqual(636, marks.Pings[1].Y, 0.5f);
        }

        [Test]
        public void APingOutOfViewStandsAtTheEdgeAndGivesWayToArrows()
        {
            Ping far = new Ping(2, PingWord.Help, PingOn.Place, 0, 140, 50);
            Ping near = new Ping(1, PingWord.Here, PingOn.Place, 0, 105, 50);
            EdgeMarks marks = EdgeMarks.Place(View, You, new[] { Friend(140, 50) }, new[] { near, far }, Array.Empty<ScreenArea>());
            Assert.AreEqual(1, marks.Pings.Count, "The one in view is drawn where it is.");
            Assert.AreSame(far, marks.Pings[0].Ping);
            IsAt(1860, 540, marks.Arrows[0]);
            Assert.AreEqual(1860, marks.Pings[0].X, 0.5f);
            Assert.AreEqual(636, marks.Pings[0].Y, 0.5f);
            Assert.AreEqual(0, marks.Pings[0].Degrees, 0.01f);
        }
    }
}
