using System.Globalization;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Stay There, a gift of Great-Uncle Gulp's: docs/sandbox/weapons-by-step.md and boss-fights.md.</summary>
    public sealed class StayThereTests
    {
        private static readonly Weapon Gun = Weapon.StayThere;

        private static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        [Test]
        public void ItsNumbersAreTheSheets()
        {
            string[] row = Sheets.Read("docs/sandbox/weapons-by-step.md").Split('\n').Single(line => line.Contains("| **Stay There** |"))
                .Trim().Trim('|').Split('|').Select(cell => cell.Trim()).ToArray();

            Assert.AreEqual((ItemKind.StayThere, HandStyle.Shoot, 1), (Gun.Kind, Gun.Style, Gun.Strengths));
            Assert.AreEqual((Number(row[3]), 0f, Number(row[5])), ((float)Gun.Start, (float)Gun.Hit, (float)Gun.Rest));
            Assert.AreEqual((Number(row[7]), Number(row[9]), 0f), ((float)Gun.Of(1).Damage, Gun.Of(1).Reach, Gun.Of(1).Falls));
            Assert.AreEqual(Number(row[9]) / Gun.Of(1).Speed, Gun.Of(1).Life, 1e-6f, "It goes as far as that, and no further.");
        }

        [Test]
        public void HeldItShootsTwiceASecond()
        {
            var hand = new Hand(Gun);
            var blows = hand.Press(100).Concat(hand.Advance(101.2)).Where(one => one.Kind == HandEventKind.Blow).ToArray();

            Assert.AreEqual(3, blows.Length);
            for (int i = 0; i < 3; i++)
                Assert.AreEqual(100.08 + 0.5 * i, blows[i].At, 1e-6);
        }

        [Test]
        public void AfterLettingGoItShootsNoMore()
        {
            var hand = new Hand(Gun);
            var said = hand.Press(100).Concat(hand.Release(100.05)).Concat(hand.Advance(102));

            Assert.AreEqual(1, said.Count(one => one.Kind == HandEventKind.Blow));
        }

        [Test]
        public void ADashInItsStartBreaksItOff()
        {
            var hand = new Hand(Gun);
            var said = hand.Press(100).Concat(hand.Dash(100.05)).Concat(hand.Release(100.06)).Concat(hand.Advance(102)).ToArray();

            CollectionAssert.DoesNotContain(said.Select(one => one.Kind), HandEventKind.Blow);
            CollectionAssert.Contains(said.Select(one => one.Kind), HandEventKind.BrokenOff);
        }

        [Test]
        public void ItsShotFliesStraightAndAsFarAsTheSheetSays()
        {
            var shot = new Shot(new Blow(1, 1, Gun.Kind, Gun.Kind, 5, 10, 1, 0, 100, 1));
            shot.FlyTo(new World(40, 40), 5);

            Assert.IsTrue(shot.Gone);
            Assert.AreEqual(17f, shot.X, 0.001f);
            Assert.AreEqual(10f, shot.Y, 0.001f);
        }

        [Test]
        public void OneShotHitsOneMobAndNotTheNextBehindIt()
        {
            var host = new WeaponHost();
            var bag = new Bag();
            bag.Put(1, new Stack(Gun.Kind, 1));
            var hand = new Body(5, 10, 0.8f, 0.8f);
            Assert.AreEqual(HitRefusal.None, host.Use(new Blow(1, 1, Gun.Kind, Gun.Kind, 5, 10, 1, 0, 100, 1), bag, hand, 100, out _));

            double there = 100 + 3 / Gun.Of(1).Speed;
            HitAnswer first = host.Hit(1, 1, 7, new Body(8, 10, 0.8f, 0.8f), there);
            Assert.AreEqual((HitRefusal.None, Gun.Of(1).Damage), (first.Refusal, first.Damage));
            Assert.AreEqual(HitRefusal.AlreadyHit, host.Hit(1, 1, 8, new Body(8.5f, 10, 0.8f, 0.8f), there + 0.02).Refusal);
        }
    }
}
