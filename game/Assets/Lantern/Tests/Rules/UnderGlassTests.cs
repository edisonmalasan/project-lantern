using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The throw of Under Glass, and its numbers: docs/sandbox/weapons-by-step.md, "Under Glass, exactly".</summary>
    public sealed class UnderGlassTests
    {
        private static readonly Weapon Glass = Weapon.UnderGlass;

        private static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        private static string Sheet => Sheets.Read("docs/sandbox/weapons-by-step.md");

        private static float[] Says(string pattern)
        {
            Match said = Regex.Match(Sheet.Substring(Sheet.IndexOf("#### Under Glass, exactly", StringComparison.Ordinal)), pattern);
            Assert.IsTrue(said.Success, pattern);
            return said.Groups.Cast<Group>().Skip(1).Select(group => Number(group.Value)).ToArray();
        }

        private static Shot Thrown(float dirX, float dirY) => new Shot(new Blow(1, 1, Glass.Kind, Glass.Kind, 5, 10, dirX, dirY, 100, 1));

        [Test]
        public void ItsNumbersAreTheSheets()
        {
            string[] row = Sheet.Split('\n').Single(line => line.Contains("| **Under Glass** |"))
                .Trim().Trim('|').Split('|').Select(cell => cell.Trim()).ToArray();
            Power power = Glass.Of(1);

            Assert.AreEqual((ItemKind.UnderGlass, HandStyle.Shoot, 1), (Glass.Kind, Glass.Style, Glass.Strengths));
            Assert.AreEqual((Number(row[3]), 0f, Number(row[5])), ((float)Glass.Start, (float)Glass.Hit, (float)Glass.Rest));
            Assert.AreEqual((Number(row[7]), 10f), ((float)power.Damage, power.Reach));
            CollectionAssert.AreEqual(new[] { (float)Glass.Start, power.Speed, power.Falls, power.Reach, 2 * power.Round, power.Damage },
                Says("After the start of ([0-9.]+) it flies ([0-9]+) a second and falls ([0-9]+) a second for each second, about ([0-9]+) Blocks far. For targets it is ([0-9]+) wide. ([0-9]+) damage"));
            CollectionAssert.AreEqual(new[] { (float)UnderGlass.Sits, UnderGlass.Sinks },
                Says(@"the jar sits over it for ([0-9]+) s\..* sinks to the ground, ([0-9]+) a second"));
            CollectionAssert.AreEqual(new[] { (float)UnderGlass.RingDamage, UnderGlass.RingRound },
                Says("rings: ([0-9]+) damage to all others within ([0-9]+) in clear view"));
            CollectionAssert.AreEqual(new[] { (float)UnderGlass.Again }, Says("no jar catches the same Mob for ([0-9]+) s"));
            CollectionAssert.AreEqual(new[] { UnderGlass.DragSpeed, UnderGlass.DragNear, UnderGlass.DragFar },
                Says("the jar comes ([0-9]+) a second towards who holds, until ([0-9]+) away. .*Further than ([0-9]+) away"));
            CollectionAssert.AreEqual(new[] { UnderGlass.BumpDamage, (float)UnderGlass.BumpEvery },
                Says("whatever Mob it touches takes ([0-9]+) damage and an ordinary push, the same one once in ([0-9]+) s"));
            StringAssert.Contains("After the fifth the jar breaks", Sheet);
            Assert.AreEqual(5, UnderGlass.Rings);
            Assert.AreEqual(Rarity.Chiming, Item.Of(ItemKind.UnderGlass).Rarity);
            StringAssert.Contains("**41. Under Glass** · Chiming · Shot · stage 2", Sheets.Read("docs/sandbox/bosses-and-their-weapons.md"));
        }

        [Test]
        public void ItComesDownAbout10BlocksAway()
        {
            var world = new World(40, 40);
            Shot shot = Thrown(1, 1);
            for (double age = 0; !shot.Gone && (age < 0.1 || shot.Y > 10); age += 0.01)
                shot.FlyTo(world, age);
            Assert.IsFalse(shot.Gone);
            Assert.AreEqual(5 + 9.8f, shot.X, 0.2f);
        }

        [TestCase(0.45f, true)]
        [TestCase(0.55f, false)]
        public void ItIsOneWideForTargets(float gap, bool hits)
        {
            Assert.AreEqual(hits, Thrown(1, 0).Strikes(new Body(5 + gap + 0.5f, 10, 1, 1)));
        }

        [Test]
        public void ItSlipsThroughATunnelAndAPlatformAndEndsAtABlock()
        {
            var world = new World(40, 40);
            for (int x = 0; x < 40; x++)
                world[new Spot(x, 11)] = new Block(BlockKind.Stone);
            world[new Spot(20, 20)] = new Block(BlockKind.Stone, BlockShape.Platform);
            world[new Spot(20, 18)] = new Block(BlockKind.Stone);
            var under = new Shot(new Blow(1, 1, Glass.Kind, Glass.Kind, 5, 10.5f, 1, 0, 100, 1));
            under.FlyTo(world, 0.1);
            Assert.IsFalse(under.Gone);
            var down = new Shot(new Blow(1, 1, Glass.Kind, Glass.Kind, 20.5f, 22, 0, -1, 100, 1));
            down.FlyTo(world, 1);
            Assert.AreEqual(new Spot(20, 18), down.Stuck?.Spot);
        }
    }
}
