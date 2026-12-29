using System;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>One set of numbers for each weapon: docs/sandbox/first-weapons.md.</summary>
    public sealed class WeaponTests
    {
        private static string Sheet() => Sheets.Read("docs/sandbox/first-weapons.md");

        private static float Number(string text) => float.Parse(text, System.Globalization.CultureInfo.InvariantCulture);

        private static float[] Says(string section, string pattern)
        {
            string sheet = Sheet();
            string own = sheet.Substring(sheet.IndexOf("\n## " + section, StringComparison.Ordinal) + 1);
            own = own.Substring(0, own.IndexOf("\n## ", 3, StringComparison.Ordinal));
            Match match = Regex.Match(own, pattern);
            Assert.IsTrue(match.Success, $"The sheet no longer says: {pattern}");
            return match.Groups.Cast<Group>().Skip(1).Select(group => Number(group.Value)).ToArray();
        }

        private static string[] Row(string name) => Sheets.Table(Sheet(), "| Order | Weapon |").Single(one => one[1].StartsWith(name));

        [Test]
        public void TheSpringbowsNumbersAreTheSheets()
        {
            Weapon bow = Weapon.Springbow;
            string[] row = Row("Springbow");

            Assert.AreEqual((ItemKind.Springbow, HandStyle.Wound, 3), (bow.Kind, bow.Style, bow.Strengths));
            Assert.AreEqual((Number(row[3]), 0f, Number(row[5])), ((float)bow.Start, (float)bow.Hit, (float)bow.Rest));
            CollectionAssert.AreEqual(Says("4.", "At ([0-9.]+), ([0-9.]+) and ([0-9.]+) s"),
                new[] { (float)(bow.Start / 3), (float)(bow.Start / 3 * 2), (float)bow.Start });
            float[] clicks = Says("4.", "first: ([0-9]+) damage, ([0-9]+) a second, about ([0-9]+) Blocks. Second: ([0-9]+), ([0-9]+) a second, "
                + "([0-9]+) Blocks. Third: ([0-9]+), ([0-9]+) a second, ([0-9]+) Blocks");
            float[] life = Says("4.", "Life ([0-9.]+), ([0-9.]+) or ([0-9.]+) s");
            float falls = Says("4.", "Falls gently, by ([0-9]+) a second each second")[0];
            for (int click = 0; click < 3; click++)
            {
                Power power = bow.Of(click + 1);
                CollectionAssert.AreEqual(new[] { clicks[click * 3], clicks[click * 3 + 1], clicks[click * 3 + 2], life[click], falls },
                    new[] { power.Damage, power.Speed, power.Reach, power.Life, power.Falls }, $"Click {click + 1}");
            }
            Assert.AreEqual(Number(row[7]), bow.Of(3).Damage);
        }

        [Test]
        public void ThePocketCandlesNumbersAreTheSheets()
        {
            Weapon candle = Weapon.PocketCandle;
            string[] row = Row("Pocket Candle");

            Assert.AreEqual((ItemKind.PocketCandle, HandStyle.Candle, 2), (candle.Kind, candle.Style, candle.Strengths));
            Assert.AreEqual((Number(row[3]), 0f, Number(row[5])), ((float)candle.Start, (float)candle.Hit, (float)candle.Rest));
            float[] throws = Says("5.", "throws a flame, ([0-9]+) a second, straight, ([0-9]+) Blocks far. ([0-9]+) damage");
            foreach (int strength in new[] { 1, 2 })
            {
                Power power = candle.Of(strength);
                CollectionAssert.AreEqual(new[] { throws[0], throws[1], throws[2], 0f }, new[] { power.Speed, power.Reach, (float)power.Damage, power.Falls });
                Assert.AreEqual(throws[1] / throws[0], power.Life, 1e-6f, "It goes as far as that, and no further.");
            }
            Assert.AreEqual(Says("5.", "Keep holding for ([0-9.]+) s after the first flame")[0], (float)Hand.StickHold);
        }

        [Test]
        public void EveryWeaponThatIsBuiltIsFoundByItsKind()
        {
            foreach (Weapon weapon in new[] { Weapon.StrayHand, Weapon.Springbow, Weapon.PocketCandle, Weapon.NineSkips, Weapon.LowNote, Weapon.StreetLamp, Weapon.GrumpyBox, Weapon.Doorknocker, Weapon.WalkingKettle, Weapon.PorchLight, Weapon.StayThere, Weapon.TenDrops, Weapon.PondOnAStick, Weapon.LittleUncle, Weapon.SleepyBells, Weapon.ButtonMice, Weapon.BellPull, Weapon.UnderGlass, Weapon.Icicle, Weapon.SnowRoller, Weapon.CamelSpit, Weapon.OtherBoot, Weapon.ReturnedPost })
                Assert.AreSame(weapon, Weapon.Find(weapon.Kind));
            Assert.IsNull(Weapon.Find(ItemKind.Brick));
            Assert.IsNull(Weapon.Find(ItemKind.None));
        }

        [Test]
        public void AShotFliesStraightAndFallsGently()
        {
            var shot = new ShotPath(2f, 5f, 3f, 4f, 28f, 6f);

            (float x, float y) = shot.At(0.5);

            // 28 a second at 3 to 4, and half of 6 times the square of the time downward.
            Assert.AreEqual(2 + 28 * 0.6 * 0.5, x, 1e-4);
            Assert.AreEqual(5 + 28 * 0.8 * 0.5 - 3 * 0.25, y, 1e-4);
            Assert.AreEqual((2f, 5f), shot.At(0));
        }

        [Test]
        public void AShotWithoutAWayIsRefused()
        {
            Assert.Throws<ArgumentException>(() => new ShotPath(0, 0, 0, 0, 14, 6));
            Assert.Throws<ArgumentException>(() => new ShotPath(0, 0, float.NaN, 1, 14, 6));
            Assert.Throws<ArgumentException>(() => new ShotPath(0, 0, float.PositiveInfinity, 1, 14, 6));
        }
    }
}
