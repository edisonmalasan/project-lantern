using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The Doorknocker and the baton in the hand and before the Host.</summary>
    public sealed class DoorknockerTests
    {
        private const int Anna = 1, Ben = 2, Dummy = 7;

        private WeaponHost host;
        private Bag bag;
        private int uses;

        [SetUp]
        public void BothCarryOne()
        {
            host = new WeaponHost();
            bag = new Bag();
            bag.Put(1, new Stack(ItemKind.Doorknocker, 1));
            bag.Put(2, new Stack(ItemKind.StrayHand, 1));
            uses = 0;
        }

        private static Body Target => new Body(11.5f, 1.4f, 0.8f, 0.8f);

        // A swing that began at this time, heard of by the Host at `now`, and its hit at once.
        private HitAnswer Knock(int player, double struck, double? now = null, int enemy = Dummy, bool boss = false,
            ItemKind weapon = ItemKind.Doorknocker)
        {
            double at = now ?? struck;
            Assert.AreEqual(HitRefusal.None, host.Use(new Blow(player, ++uses, weapon, weapon, 10.5f, 1.4f, 1, 0, struck), bag,
                new Body(10.5f, 1.4f, 0.8f, 0.8f), at, out _));
            return host.Hit(player, uses, enemy, Target, at, boss);
        }

        [Test]
        public void TheNumbersAreTheSheets()
        {
            string sheet = Sheets.Read("docs/sandbox/first-weapons.md");
            string own = sheet.Substring(sheet.IndexOf("## 10. Doorknocker", StringComparison.Ordinal));
            own = own.Substring(0, own.IndexOf("## 11.", StringComparison.Ordinal)).Replace("*", "");
            double[] Says(string pattern)
            {
                Match said = Regex.Match(own, pattern);
                Assert.IsTrue(said.Success, pattern);
                return said.Groups.Cast<Group>().Skip(1)
                    .Select(group => double.Parse(group.Value, CultureInfo.InvariantCulture)).ToArray();
            }
            Weapon weapon = Weapon.Doorknocker;

            Assert.AreSame(weapon, Weapon.Find(ItemKind.Doorknocker));
            Assert.AreEqual((HandStyle.Swing, 1), (weapon.Style, weapon.Strengths));
            CollectionAssert.AreEqual(Says("Start ([0-9]+\\.[0-9]+), hit ([0-9]+\\.[0-9]+), rest ([0-9]+\\.[0-9]+)"),
                new[] { weapon.Start, weapon.Hit, weapon.Rest });
            CollectionAssert.AreEqual(Says("([0-9]+\\.[0-9]+) long"), new[] { Math.Round((double)weapon.Of(1).Reach, 2) });
            CollectionAssert.AreEqual(Says("([0-9]+) damage, hardly"), new double[] { weapon.Of(1).Damage });
            CollectionAssert.AreEqual(Says("within ([0-9]+) s of the last"), new[] { OpenDoors.Within });
            CollectionAssert.AreEqual(Says("Open for ([0-9]+) s"), new[] { OpenDoors.Open });
            CollectionAssert.AreEqual(Says("A boss ([0-9]+\\.[0-9]+) s. It cannot be opened again until ([0-9]+) s"),
                new[] { OpenDoors.BossOpen, OpenDoors.Again });
        }

        [Test]
        public void ItIsAnItemOfTheSecondStageWithTheNumber61()
        {
            Item item = Item.Of(ItemKind.Doorknocker);

            Assert.AreEqual(61, (int)ItemKind.Doorknocker);
            Assert.AreEqual(("Doorknocker", ItemGroup.Weapon, 2, Rarity.Ticking),
                (item.Name, item.Group, item.Stage, item.Rarity));
        }

        [Test]
        public void HeldItKnocksFourTimesASecond()
        {
            var heard = new Hand(Weapon.Doorknocker);
            var all = heard.Press(100).Concat(heard.Advance(101)).ToArray();

            Assert.AreEqual(5, all.Count(one => one.Kind == HandEventKind.Blow));
            CollectionAssert.DoesNotContain(all.Select(one => one.Kind), HandEventKind.Order);
        }

        [Test]
        public void TwiceByOneAndOnceByAnotherOpensIt()
        {
            HitAnswer first = Knock(Anna, 100), second = Knock(Ben, 100.4), third = Knock(Anna, 100.8);

            Assert.AreEqual((false, false, true), (first.Opens, second.Opens, third.Opens));
            Assert.AreEqual((9, 9, 9), (first.Damage, second.Damage, third.Damage), "The third is not raised.");
            Assert.AreEqual(11, Knock(Ben, 101.2).Damage);
            Assert.AreEqual(13, Knock(Anna, 101.6, weapon: ItemKind.StrayHand).Damage, "Everybody's hits.");
            Assert.IsTrue(host.Doors.IsOpen(Dummy, 103.7));
        }

        [Test]
        public void ASecondAndATenthBetweenTwoDoesNotOpenIt()
        {
            Knock(Anna, 100);
            Knock(Anna, 100.5);

            Assert.IsFalse(Knock(Anna, 101.6).Opens);
        }

        [Test]
        public void TheTimeOfTheSwingCountsNotWhenTheNewsCame()
        {
            Knock(Anna, 100);
            Knock(Anna, 100.9);

            // A Guest's swing that began 0.9 s later, heard of 0.4 s after that.
            Assert.IsTrue(Knock(Ben, 101.8, 102.2).Opens);
        }

        [Test]
        public void OnlyADoorknockerKnocks()
        {
            for (int i = 0; i < 3; i++)
                Assert.IsFalse(Knock(Anna, 100 + 0.4 * i, weapon: ItemKind.StrayHand).Opens);
            Assert.IsFalse(host.Doors.IsOpen(Dummy, 101));
        }

        [Test]
        public void ABossIsOpenShorterAndTheSameNumberIsTheSameTarget()
        {
            // The Clapper and the Bell are one number.
            Knock(Anna, 100, boss: true);
            Knock(Ben, 100.3, boss: true);
            Assert.IsTrue(Knock(Anna, 100.6, boss: true).Opens);

            Assert.IsTrue(host.Doors.IsOpen(Dummy, 102));
            Assert.IsFalse(host.Doors.IsOpen(Dummy, 102.2));
        }

        [Test]
        public void AStoneAndANoteDoMoreOnAnOpenTargetToo()
        {
            var world = new World(60, 20);
            for (int x = 0; x < 60; x++)
                world[new Spot(x, 0)] = new Block(BlockKind.Stone);
            bag.Put(3, new Stack(ItemKind.NineSkips, 1));
            bag.Put(4, new Stack(ItemKind.LowNote, 1));
            host.Doors.TryOpen(Dummy, false, 100);
            host.Use(new Blow(Anna, 1, ItemKind.NineSkips, ItemKind.NineSkips, 2f, 2f, 1, 0, 100), bag,
                new Body(2, 2, 0.8f, 0.8f), 100, out _);
            StoneState stone = host.StoneOf(Anna, 1).At(world, 100.1);

            Assert.AreEqual(5, host.HitStone(Anna, Anna, 1, 0, Dummy, new Body(stone.X, stone.Y, 0.8f, 0.8f), 100.1,
                world, 100.1).Damage);
            host.Use(new Blow(Anna, 2, ItemKind.LowNote, ItemKind.LowNote, 10f, 1.4f, 1, 0, 100.2), bag,
                new Body(10, 1.4f, 0.8f, 0.8f), 100.2, out _);
            Assert.AreEqual(33, host.HitNote(Anna, 2, Dummy, new Body(12, 1.4f, 0.8f, 0.8f), false, world, 100.3).Damage);
        }
    }
}
