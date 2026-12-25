using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class MobDropsTests
    {
        // All that have a second thing of their own.
        private static readonly MobKind[] Kinds =
            { MobKind.Trundler, MobKind.WickSnipper, MobKind.Downpipe, MobKind.SiltDiver, MobKind.MothLamp };

        [TestCaseSource(nameof(Kinds))]
        public void AMobGivesCoinsMaterialSecondThingAndSpecialThing(MobKind kind)
        {
            Mob mob = Mob.Of(kind);

            IReadOnlyList<LootLine> lines = MobDrops.LinesOf(kind);

            Assert.AreEqual(4, lines.Count);
            void Is(LootLine line, ItemKind item, int least, int most, Odds odds, Counter? counter)
            {
                Assert.AreEqual((item, least, most), (line.Item, line.Least, line.Most));
                Assert.AreEqual((odds.A, odds.B, odds.SureAt), (line.Odds.A, line.Odds.B, line.Odds.SureAt), item.ToString());
                Assert.AreEqual(counter, line.Counter, item.ToString());
            }
            Is(lines[0], ItemKind.None, mob.Coins, mob.Coins, Odds.Always, null);
            Is(lines[1], mob.Material, 1, 3, Odds.Always, null);
            Is(lines[2], mob.Second, 1, 1, Odds.SecondThing, null);
            Is(lines[3], mob.Special, 1, 1, Odds.OfSpecial(Item.Of(mob.Special).Rarity), Counter.Mob(mob.Special));
        }

        // docs/sandbox/weapons-and-rarity.md, section 6: a Ticking thing comes on average with the 9th Mob, is certain
        // at the 20th, and about one player in seven needs that. A fixed start, so that luck never fails the test.
        [TestCaseSource(nameof(Kinds))]
        public void AHundredThousandOfThemComeOutAsTheSheetSays(MobKind kind)
        {
            const int Kills = 100_000;
            Mob mob = Mob.Of(kind);
            var rolls = new Rolls(new Random(48).Next);
            var badLuck = new BadLuck();
            long coins = 0;
            var many = new int[4];
            int seconds = 0, specials = 0, atTheLast = 0, since = 0, longest = 0;

            for (int kill = 0; kill < Kills; kill++)
            {
                Loot loot = Loot.Roll(MobDrops.LinesOf(kind), badLuck, rolls, luck: 0);

                coins += loot.Coins;
                Assert.AreEqual(mob.Material, loot.Things[0].Kind);
                many[loot.Things[0].Count]++;
                since++;
                bool special = loot.Things[loot.Things.Count - 1].Kind == mob.Special;
                if (loot.Things.Count == (special ? 3 : 2))
                {
                    Assert.AreEqual(mob.Second, loot.Things[1].Kind);
                    seconds++;
                }
                if (!special)
                    continue;
                specials++;
                longest = Math.Max(longest, since);
                if (since == 20)
                    atTheLast++;
                since = 0;
            }

            Assert.AreEqual((long)Kills * mob.Coins, coins);
            foreach (int count in many.Skip(1))
                Assert.That(count, Is.InRange(32_700, 34_000));
            Assert.That(seconds, Is.InRange(32_700, 34_000));
            Assert.That((double)Kills / specials, Is.InRange(8.6, 9.0));
            Assert.AreEqual(20, longest);
            Assert.That((double)atTheLast / specials, Is.InRange(0.12, 0.15));
        }

        [Test]
        public void EachCharacterCountsTheMissesForEachMobByItself()
        {
            // Every draw comes out as high as it can: nothing with a chance ever happens by luck.
            var never = new Rolls(n => n - 1);
            var ann = new BadLuck();
            var ben = new BadLuck();
            ItemKind soles = Mob.Of(MobKind.Trundler).Special, knot = Mob.Of(MobKind.WickSnipper).Special;

            for (int kill = 1; kill < 20; kill++)
                Assert.IsFalse(Has(Loot.Roll(MobDrops.LinesOf(MobKind.Trundler), ann, never, 0), soles), $"kill {kill}");

            Assert.AreEqual(19, ann.Misses(Counter.Mob(soles)));
            Assert.AreEqual(0, ann.Misses(Counter.Mob(knot)));
            Assert.AreEqual(0, ben.Misses(Counter.Mob(soles)));
            Assert.IsFalse(Has(Loot.Roll(MobDrops.LinesOf(MobKind.Trundler), ben, never, 0), soles));
            Assert.IsTrue(Has(Loot.Roll(MobDrops.LinesOf(MobKind.Trundler), ann, never, 0), soles));
            Assert.AreEqual(0, ann.Misses(Counter.Mob(soles)));
        }

        // Until there is water (step 4).
        [Test]
        public void BeatenByAHelperWhileNobodyNearMovesItLeavesOnlyCoins()
        {
            var mob = new Body(100f, 50f, 1f, 1f);
            PlayerThere Player(float x, bool still, float y = 50f) =>
                new PlayerThere(new Body(x, y, 0.8f, 0.8f), MobPlace.LitSurface, still);
            int Lines(bool byHelper, params PlayerThere[] players) =>
                MobDrops.LinesOf(MobKind.Trundler, byHelper, mob, players).Count;
            int all = MobDrops.LinesOf(MobKind.Trundler).Count;

            Assert.AreEqual(1, Lines(true, Player(101f, true), Player(110f, true)));
            // With nobody near at all it is coins only too: nobody earns a World's finds while away.
            Assert.AreEqual(1, Lines(true));
            Assert.AreEqual(1, Lines(true, Player(400f, false)));
            Assert.AreEqual(all, Lines(false));
            Assert.AreEqual(ItemKind.None, MobDrops.LinesOf(MobKind.Trundler, true, mob, new[] { Player(101f, true) })[0].Item);
            Assert.AreEqual(all, Lines(false, Player(101f, true)), "A player's own blow leaves all of it.");
            Assert.AreEqual(all, Lines(true, Player(101f, true), Player(110f, false)), "One near moved.");
            Assert.AreEqual(1, Lines(true, Player(101f, true), Player(140f, false)), "That one is not near.");
            Assert.AreEqual(1, Lines(true, Player(101f, true), Player(101f, false, 75f)), "Nor that one.");
        }

        [Test]
        public void TheDownpipesSecondThingIsASecondLeadPipe()
        {
            Loot loot = Loot.Roll(MobDrops.LinesOf(MobKind.Downpipe), new BadLuck(), new Rolls(n => 0), 0);

            Assert.AreEqual(2, loot.Things.Count(stack => stack.Kind == ItemKind.LeadPipe));
        }

        // Its second thing is what it stole, and that is not rolled.
        [Test]
        public void TheButtonThiefGivesCoinsMaterialAndSpecialThing()
        {
            Mob mob = Mob.Of(MobKind.ButtonThief);

            CollectionAssert.AreEqual(new[] { ItemKind.None, ItemKind.Button, ItemKind.ButtonMice },
                MobDrops.LinesOf(MobKind.ButtonThief).Select(line => line.Item));
            Assert.AreEqual(Counter.Mob(mob.Special), MobDrops.LinesOf(MobKind.ButtonThief)[2].Counter);
            Assert.AreEqual(Odds.OfSpecial(Rarity.Ticking), MobDrops.LinesOf(MobKind.ButtonThief)[2].Odds);
        }

        [Test]
        public void CoinsOnlyIsTheCoinsLessTheTrailAndNothingThatWasSwallowed()
        {
            Loot Roll(MobKind kind, Swallowed inside, int trail) =>
                MobDrops.Roll(kind, inside, trail, new BadLuck(), new Rolls(n => 0), 0, coinsOnly: true);

            Loot lucky = Roll(MobKind.LuckyGulp, Swallowed.WishingWell, 3);
            Assert.AreEqual((Mob.Of(MobKind.LuckyGulp).Coins - 3, 0), (lucky.Coins, lucky.Things.Count));
            Loot gulp = Roll(MobKind.Gulp, Swallowed.Beehive, 0);
            Assert.AreEqual((Mob.Of(MobKind.Gulp).Coins, 0), (gulp.Coins, gulp.Things.Count));
        }

        private static bool Has(Loot loot, ItemKind item) => loot.Things.Any(stack => stack.Kind == item);
    }
}
