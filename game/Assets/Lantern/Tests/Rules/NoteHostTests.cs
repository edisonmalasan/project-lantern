using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The Host's answer to the Low Note.</summary>
    public sealed class NoteHostTests
    {
        private const int Anna = 1, Dummy = 7;

        private WeaponHost host;
        private World world;
        private Bag bag;

        [SetUp]
        public void OnFlatGround()
        {
            host = new WeaponHost();
            world = new World(60, 20);
            for (int x = 0; x < 60; x++)
                world[new Spot(x, 0)] = new Block(BlockKind.Stone);
            bag = new Bag();
            bag.Put(1, new Stack(ItemKind.LowNote, 1));
        }

        private HitRefusal Use(int use, double now, float y = 1.4f, float x = 10f, ItemKind weapon = ItemKind.LowNote) =>
            host.Use(new Blow(Anna, use, weapon, weapon, x, y, 1, 0, now), bag, new Body(x, y, 0.8f, 0.8f), now, out _);

        private HitAnswer Hit(int use, float x, int enemy = Dummy, float y = 1.4f, bool boss = false) =>
            host.HitNote(Anna, use, enemy, new Body(x, y, 0.8f, 0.8f), boss, world, 100.2);

        [Test]
        public void TheHostTakesTheDamageFromItsOwnBlocks()
        {
            Use(1, 100);
            Use(2, 101, 8f);

            Assert.AreEqual((HitRefusal.None, 26), (Hit(1, 13).Refusal, Hit(1, 14, Dummy + 1).Damage));
            Assert.AreEqual(13, Hit(2, 13, y: 8f).Damage);
        }

        [Test]
        public void EachEnemyOnceAndOneLightForTheUse()
        {
            Use(1, 100);

            Assert.AreEqual(1, Hit(1, 12).Light);
            Assert.AreEqual((HitRefusal.None, 0), (Hit(1, 13, Dummy + 1).Refusal, Hit(1, 14, Dummy + 2).Light));
            Assert.AreEqual(HitRefusal.AlreadyHit, Hit(1, 12).Refusal);
        }

        [Test]
        public void ABossBehindAWallTakesHalf()
        {
            for (int y = 1; y < 8; y++)
                world[new Spot(12, y)] = new Block(BlockKind.Stone);
            Use(1, 100);

            Assert.AreEqual(13, Hit(1, 15, boss: true).Damage);
            Assert.AreEqual(26, Hit(1, 14, Dummy + 1).Damage);
        }

        [Test]
        public void TooFarAndUnknownAreRefused()
        {
            Use(1, 100);

            // The furthest a note ever gets is 7 from your front, at 17.4: and 2.5 besides.
            Assert.AreEqual(HitRefusal.None, Hit(1, 20f).Refusal);
            Assert.AreEqual(HitRefusal.TooFar, Hit(1, 20.6f, Dummy + 1).Refusal);
            Assert.AreEqual(HitRefusal.UnknownUse, Hit(5, 12).Refusal);
            Assert.AreEqual(HitRefusal.UnknownUse, host.Hit(Anna, 1, Dummy, new Body(12, 1.4f, 1, 1), 100.2).Refusal,
                "A note's hits are told as such.");
        }

        [TestCase(5f, 1.4f)]
        [TestCase(12f, 6f)]
        [TestCase(10f, 6f)]
        public void OnlyWhatIsAlongTheStruckLineIsHit(float x, float y)
        {
            Use(1, 100);

            Assert.AreEqual(HitRefusal.TooFar, Hit(1, x, y: y).Refusal);
        }

        [Test]
        public void WhoStandsUpTheStairsIsOnTheLine()
        {
            for (int step = 1; step <= 3; step++)
                for (int y = 1; y <= step; y++)
                    world[new Spot(10 + step, y)] = new Block(BlockKind.Stone);
            Use(1, 100);

            // Their feet are 3 up: further from the straight way ahead than the room that is given.
            Assert.AreEqual(HitRefusal.None, Hit(1, 13.5f, y: 4.4f).Refusal);
        }

        [Test]
        public void OnlyANoteIsToldAsOne()
        {
            bag.Put(2, new Stack(ItemKind.StrayHand, 1));
            Use(1, 100, weapon: ItemKind.StrayHand);

            Assert.AreEqual(HitRefusal.UnknownUse, Hit(1, 11).Refusal);
        }

        [Test]
        public void ANoteBatsAStone()
        {
            bag.Put(2, new Stack(ItemKind.NineSkips, 1));
            host.Use(new Blow(2, 1, ItemKind.NineSkips, ItemKind.NineSkips, 18, 2, -1, 0, 100), bag, new Body(18, 2, 0.8f, 0.8f),
                100, out _);
            // 9 Blocks from the stone: further than a note is long, but not further than it can get.
            Use(1, 100.2, x: 4.5f);
            StoneState state = host.StoneOf(2, 1).At(world, 100.3);

            Assert.AreEqual(HitRefusal.None,
                host.Bat(Anna, 1, 2, 1, 0, state.X, state.Y, 1, 0, false, 100.4, state.Skips, world, 100.4, out _));
        }
    }
}
