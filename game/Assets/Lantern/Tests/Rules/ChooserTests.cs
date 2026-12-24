using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The two lists a player chooses from: modes-and-together.md, "Choosing a character and a World".</summary>
    public sealed class ChooserTests
    {
        private static readonly DateTime Now = new DateTime(2026, 12, 24, 12, 0, 0, DateTimeKind.Utc);

        private static Guid Id(int number) => new Guid(number, 0, 0, new byte[8]);

        private static SaveInfo World(int id, DateTime saved, string name = "Old Harbour", long seconds = 0, int width = 400) =>
            new SaveInfo(Id(id), name, seconds, saved, width, 120);

        private static ChoiceList Choose(params SaveInfo[] list) => Chooser.Rows(list, Now, TimeZoneInfo.Utc);

        [Test]
        public void TheLastPlayedStandsFirstAndIsChosenAlready()
        {
            ChoiceList list = Choose(World(1, Now.AddDays(-3)), World(2, Now.AddHours(-1)), World(3, Now.AddDays(-1)));
            CollectionAssert.AreEqual(new[] { Id(2), Id(3), Id(1) }, list.Rows.Select(row => row.Id).ToArray());
            Assert.AreEqual(0, list.Chosen);
        }

        [Test]
        public void WhatCannotBeOpenedStandsAtTheEndAndSaysWhy()
        {
            SaveInfo elsewhere = new SaveInfo(Id(1), "Elsewhere", 7200, Now, 0, 0).Refused(SaveRefusal.OpenElsewhere);
            var damaged = new SaveInfo(Id(2), SaveRefusal.Damaged);
            var newer = new SaveInfo(Id(3), SaveRefusal.NewerGame);
            ChoiceList list = Choose(damaged, newer, elsewhere, World(4, Now.AddDays(-9)));

            CollectionAssert.AreEqual(new[] { Id(4), Id(1), Id(3), Id(2) }, list.Rows.Select(row => row.Id).ToArray());
            Assert.AreEqual(0, list.Chosen);
            Assert.IsTrue(list.Rows[0].CanChoose);
            Assert.IsNull(list.Rows[0].Refusal);
            Assert.IsFalse(list.Rows[1].CanChoose);
            Assert.AreEqual(SaveRefusal.OpenElsewhere, list.Rows[1].Refusal);
            Assert.AreEqual("Elsewhere", list.Rows[1].Name);
            Assert.AreEqual(2, list.Rows[1].Hours);
            Assert.AreEqual(SaveRefusal.NewerGame, list.Rows[2].Refusal);
            Assert.AreEqual(SaveRefusal.Damaged, list.Rows[3].Refusal);
            Assert.IsNull(list.Rows[2].Name);
            Assert.IsNull(list.Rows[2].DaysAgo);
            Assert.IsNull(list.Rows[2].Size);
        }

        [Test]
        public void WhereTheTimeIsTheSameOrUnknownTheNameAndThenTheNumberDecide()
        {
            ChoiceList list = Choose(World(3, Now, "Salt Row"), World(2, Now, "Salt Row"), World(5, Now, "Lamp End"),
                new SaveInfo(Id(9), SaveRefusal.Damaged), new SaveInfo(Id(8), SaveRefusal.Damaged));
            CollectionAssert.AreEqual(new[] { Id(5), Id(2), Id(3), Id(8), Id(9) }, list.Rows.Select(row => row.Id).ToArray());
        }

        [Test]
        public void WithNothingToOpenNothingIsChosen()
        {
            Assert.AreEqual(-1, Choose().Chosen);
            Assert.AreEqual(-1, Choose(new SaveInfo(Id(1), SaveRefusal.Damaged)).Chosen);
        }

        [Test]
        public void HoursAreWholeOnesRoundedDown()
        {
            long Hours(long seconds) => Choose(World(1, Now, seconds: seconds)).Rows[0].Hours;
            Assert.AreEqual(0, Hours(0));
            Assert.AreEqual(0, Hours(3599));
            Assert.AreEqual(1, Hours(3600));
            Assert.AreEqual(41, Hours(42 * 3600 - 1));
        }

        [Test]
        public void TheDayIsTheOneOnThePlayersCalendar()
        {
            int Days(DateTime saved, int hoursEast)
            {
                TimeZoneInfo zone = TimeZoneInfo.CreateCustomTimeZone("test", TimeSpan.FromHours(hoursEast), "test", "test");
                return Chooser.Rows(new[] { World(1, saved) }, Now, zone).Rows[0].DaysAgo.Value;
            }

            Assert.AreEqual(0, Days(Now.AddHours(-12), 0), "Just after midnight.");
            Assert.AreEqual(1, Days(Now.AddHours(-12.1), 0), "Just before it.");
            Assert.AreEqual(0, Days(Now.AddHours(-12.1), 8));
            Assert.AreEqual(1, Days(Now.AddHours(-23), 0));
            Assert.AreEqual(30, Days(Now.AddDays(-30), 0));
            Assert.AreEqual(1, Days(Now.AddHours(-2), 13), "Today is the next day already there.");
            Assert.AreEqual(0, Days(Now.AddDays(2), 0), "A clock that was wrong does not count backwards.");
        }

        [Test]
        public void TheSizeOfAWorldComesFromItsWidth()
        {
            SaveSize? Size(int width) => Choose(World(1, Now, width: width)).Rows[0].Size;
            Assert.AreEqual(SaveSize.Small, Size(400));
            Assert.AreEqual(SaveSize.Small, Size(2000));
            Assert.AreEqual(SaveSize.Medium, Size(2001));
            Assert.AreEqual(SaveSize.Medium, Size(3500));
            Assert.AreEqual(SaveSize.Large, Size(3501));
            Assert.IsNull(Size(0), "A character has none.");
        }

        [Test]
        public void TheListSaysWhatAnotherCopyOfTheGameHasOpen()
        {
            var first = new PretendDisk();
            var wren = new SavedCharacter(Id(1), "Wren", new Bag());
            var harbour = new SavedWorld(Id(1), "Old Harbour", new World(40, 35));
            var saves = new Saves(first);
            saves.Save(wren, Now);
            saves.Save(harbour, Now);
            var other = new Saves(first.OtherProgram());

            SaveInfo held = other.ListWorlds().Single();
            Assert.AreEqual(SaveRefusal.OpenElsewhere, held.Refusal);
            Assert.AreEqual("Old Harbour", held.Name);
            Assert.AreEqual(40, held.Width);
            Assert.AreEqual(Now, held.SavedAt);
            Assert.AreEqual(SaveRefusal.OpenElsewhere, other.ListCharacters().Single().Refusal);
            Assert.IsNull(saves.ListWorlds().Single().Refusal, "Not for who has it open.");
            Assert.AreEqual(SaveRefusal.OpenElsewhere, other.ListWorlds().Single().Refusal, "And it stays theirs.");

            saves.Close(harbour);
            Assert.IsNull(other.ListWorlds().Single().Refusal);
            saves.Save(harbour, Now);
            Assert.AreEqual(SaveRefusal.OpenElsewhere, other.ListWorlds().Single().Refusal);
        }

        [Test]
        public void ADamagedOneStaysDamagedWhoeverHoldsIt()
        {
            var first = new PretendDisk();
            string name = Id(2).ToString("N") + ".character";
            first.Files[name] = new byte[] { 1, 2, 3 };
            first.OtherProgram().Hold(name + ".lock");
            Assert.AreEqual(SaveRefusal.Damaged, new Saves(first.OtherProgram()).ListCharacters().Single().Refusal);
        }

        [Test]
        public void ListingMakesNoLockOfItsOwn()
        {
            var first = new PretendDisk();
            var wren = new SavedCharacter(Id(1), "Wren", new Bag());
            var saves = new Saves(first);
            saves.Save(wren, Now);
            saves.Close(wren);
            string lockFile = Id(1).ToString("N") + ".character.lock";
            first.Files.Remove(lockFile);

            Assert.IsNull(new Saves(first.OtherProgram()).ListCharacters().Single().Refusal);
            Assert.IsFalse(first.Files.ContainsKey(lockFile));
        }

        [Test]
        public void ListingLeavesNothingHeld()
        {
            var first = new PretendDisk();
            var wren = new SavedCharacter(Id(1), "Wren", new Bag());
            var saves = new Saves(first);
            saves.Save(wren, Now);
            saves.Close(wren);

            var one = new Saves(first.OtherProgram());
            Assert.IsNull(one.ListCharacters().Single().Refusal);
            Assert.DoesNotThrow(() => new Saves(first.OtherProgram()).OpenCharacter(Id(1)));
        }
    }
}
