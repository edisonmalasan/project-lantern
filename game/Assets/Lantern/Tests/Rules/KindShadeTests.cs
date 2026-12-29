using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class KindShadeTests
    {
        [Test]
        public void TheBirdHasTheNumbersOfTheDunesSheet()
        {
            string[] row = Sheets.Table(Sheets.Read("docs/sandbox/first-lands-mobs.md"), "## The numbers")
                .Single(line => line[1] == "Kind Shade");
            Mob mob = Mob.Of((MobKind)40);
            CollectionAssert.AreEqual(row, new[] { $"{(int)mob.Kind}", mob.Name, "day", "walk, fly",
                $"{mob.Health} ({mob.Hits})", $"heavy {mob.Hit}",
                FormattableString.Invariant($"{mob.Width} × {mob.Height}"), $"{mob.Speed}; flying {KindShade.Flight}",
                FormattableString.Invariant($"{mob.Warning}"), FormattableString.Invariant($"{mob.Rest:0.0}, head down"),
                $"who is hurt, {mob.Sight}", "Beak straight down, 1 wide" });
            Assert.AreEqual((2, true, 1), (mob.Stage, mob.Walks, mob.MostNearOne));
        }

        [Test]
        public void SkinEveryTimeALongBoneInThreeAndAHatInTen()
        {
            var lines = MobDrops.LinesOf(MobKind.KindShade);
            Assert.AreEqual(4, lines.Count);
            Assert.AreEqual((ItemKind.StripedSkin, 2, 4, Odds.Always), (lines[1].Item, lines[1].Least, lines[1].Most, lines[1].Odds));
            Assert.AreEqual((ItemKind.LongBone, 1, 1, new Odds(1, 3)), (lines[2].Item, lines[2].Least, lines[2].Most, lines[2].Odds));
            Assert.AreEqual((ItemKind.ParasolHat, 1, 1, new Odds(1, 10, 20)), (lines[3].Item, lines[3].Least, lines[3].Most, lines[3].Odds));
        }

        [Test]
        public void OneFavouriteHatIsEnoughButOnlyWhileHoldingUpInFreeFall()
        {
            var bag = new Bag();
            float Limit(bool up = true, bool dash = false, bool forced = false) =>
                ParasolHat.FallLimit(bag, 20, up, dash, forced);
            Assert.AreEqual(20, Limit());
            bag.Put(9, new Stack(ItemKind.ParasolHat, 1), favourite: true);
            Assert.AreEqual(20, Limit());
            var place = new WearPlace(WearKind.Accessory, 1);
            Assert.IsTrue(bag.Wear(9, ItemKind.ParasolHat, place));
            Assert.AreEqual(10, Limit());
            bag.SetHidden(place, true);
            Assert.AreEqual(10, Limit());
            Assert.AreEqual(20, Limit(up: false));
            Assert.AreEqual(20, Limit(dash: true));
            Assert.AreEqual(20, Limit(forced: true));
            bag.Put(10, new Stack(ItemKind.ParasolHat, 1));
            Assert.IsTrue(bag.Wear(10, ItemKind.ParasolHat));
            Assert.AreEqual(10, Limit());
            Assert.AreEqual(8, ParasolHat.FallLimit(bag, 16, true, false, false));
        }
    }
}
