using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>A character's mask, flame and colour, and how they are saved (#88).</summary>
    public sealed class FaceTests
    {
        private static readonly Guid Id = new Guid("5e9c667a-7425-40de-944b-e07fc1f90ae7");
        private static readonly DateTime Evening = new DateTime(2026, 12, 25, 20, 30, 0, DateTimeKind.Utc);
        private static readonly string Name = Id.ToString("N") + ".character";
        private static readonly Face Last = new Face(MaskShape.Glim, FlameShape.Glim, FlameColour.Blue), Mixed = new Face(MaskShape.Tallow, FlameShape.Reed, FlameColour.Blue);

        private static SavedCharacter Wearing(Face face)
        {
            var bag = new Bag();
            bag.Put(9, new Stack(ItemKind.Brick, 7));
            return new SavedCharacter(Id, "Reed", bag, 42) { Face = face, Coins = 3 };
        }

        private static byte[] FileOf(SavedCharacter character)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(character, Evening);
            return disk.Files[Name];
        }

        private static SavedCharacter Open(byte[] file) =>
            new Saves(new PretendDisk(new Dictionary<string, byte[]> { [Name] = file })).OpenCharacter(Id).It;

        private static byte[] Closed(IEnumerable<byte> bytes)
        {
            byte[] all = bytes.ToArray();
            uint number = 2166136261;
            foreach (byte one in all)
                number = unchecked((number ^ one) * 16777619);
            return all.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        [Test]
        public void TheNumbersInFilesAndMessagesNeverChange()
        {
            string Numbers<T>() => string.Join(" ", Enum.GetValues(typeof(T)).Cast<T>().Select(one => $"{one}={Convert.ToInt32(one)}"));
            Assert.AreEqual("Wick=0 Reed=1 Tallow=2 Glim=3", Numbers<MaskShape>());
            Assert.AreEqual("Wick=0 Reed=1 Tallow=2 Glim=3", Numbers<FlameShape>());
            Assert.AreEqual("Gold=0 Green=1 CandleWhite=2 Blue=3", Numbers<FlameColour>());
        }

        [Test]
        public void AnotherColourLeavesTheMaskAndTheFlame()
        {
            Face green = Mixed.With(FlameColour.Green);
            Assert.AreEqual((MaskShape.Tallow, FlameShape.Reed, FlameColour.Green), (green.Mask, green.Flame, green.Colour));
        }

        [Test]
        public void OneTooHighIsNone()
        {
            Assert.DoesNotThrow(() => new Face((MaskShape)3, (FlameShape)3, (FlameColour)3));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Face((MaskShape)4, 0, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Face(0, (FlameShape)4, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Face(0, 0, (FlameColour)4));
        }

        [Test]
        public void OnlyWhatIsTheSameInAllThreeIsTheSame()
        {
            Assert.AreEqual(Mixed, new Face(MaskShape.Tallow, FlameShape.Reed, FlameColour.Blue));
            foreach (Face other in new[] { new Face(MaskShape.Wick, FlameShape.Reed, FlameColour.Blue), new Face(MaskShape.Tallow, FlameShape.Wick, FlameColour.Blue), Mixed.With(FlameColour.Gold) })
                Assert.AreNotEqual(Mixed, other);
        }

        [Test]
        public void ItIsSavedAndSentAsItWasChosen()
        {
            foreach (Face face in new[] { default, Last, Mixed })
            {
                SavedCharacter saved = Wearing(face), opened = Open(FileOf(saved));
                Assert.AreEqual((face, 3, 7), (opened.Face, opened.Coins, opened.Bag.CountOf(ItemKind.Brick)));
                Assert.AreEqual(face, SavedCharacter.Visitor(saved.Pack()).Face);
            }
        }

        [Test]
        public void WhoeverComesBackWithAnotherFaceKeepsItAlsoWhenTheBagOfTheWorldCounts()
        {
            var visits = new Visits();
            SavedCharacter who = Wearing(Mixed), back = Open(FileOf(who));
            visits.Enter(who, Guid.NewGuid());
            who.Bag.Put(10, new Stack(ItemKind.Brick, 5));
            visits.Leave(Id);

            // Their own PC had not saved that visit, and they chose anew since.
            back.Face = Last;
            Assert.AreEqual(Entered.AsKept, visits.Enter(back, Guid.NewGuid()));
            Assert.AreEqual((Last, 12), (back.Face, back.Bag.CountOf(ItemKind.Brick)));
        }

        [Test]
        public void ANewCharacterHasTheFirstOfEach() =>
            Assert.AreEqual(new Face(MaskShape.Wick, FlameShape.Wick, FlameColour.Gold), new SavedCharacter(Id, "Reed", new Bag()).Face);

        // Behind the face of a character who was never in a World: that they have held nothing and met nobody.
        private static byte[] NothingHeld
        {
            get
            {
                var who = new SavedCharacter(Id, "Reed", new Bag());
                byte[] known = who.PackKnown(), met = who.Met.Pack();
                return BitConverter.GetBytes(known.Length).Concat(known)
                    .Concat(BitConverter.GetBytes(met.Length)).Concat(met).ToArray();
            }
        }

        [Test]
        public void AFileOfTheEighthVersionHasNoneAndOpensWithTheFirstOfEach()
        {
            byte[] older = FileOf(Wearing(Mixed)).SkipLast(4 + 3 + 27 + NothingHeld.Length).ToArray();
            older[5] = 8;
            SavedCharacter opened = Open(Closed(older));
            Assert.AreEqual((default(Face), 3), (opened.Face, opened.Coins));
        }

        [Test]
        public void ANumberThatNobodyKnowsIsDamageAndSoIsOneTooFew()
        {
            byte[] good = FileOf(Wearing(Last)).SkipLast(4 + NothingHeld.Length).ToArray();
            Assert.AreEqual(Last, Open(Closed(good.Concat(NothingHeld))).Face, "This is how it is forged.");
            for (int i = 1; i <= 3; i++)
            {
                var wrong = (byte[])good.Clone();
                Assert.AreEqual(3, wrong[wrong.Length - i]++);
                Damaged(wrong, $"the {i}. from the end");
            }
            Damaged(good.SkipLast(1), "one too few");
            Damaged(good.Append((byte)0), "one too many");

            void Damaged(IEnumerable<byte> bytes, string what) =>
                Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => Open(Closed(bytes.Concat(NothingHeld))), what).Why, what);
        }

        // Written by version 9, by a GitHub run. Never make it again: it stands for what players already have.
        private const string NinthCharacter = "TE5UTgIJBQB6ZpxeJXTeQJRL4H/B+QrnAQAAAAAAAAAA1BTZxWLfCARSZWVkKgAAAAAAAAASAAAAQgMBCQAHACcAAQAAAABrJasDAAAAAAAAAAAAAAAAAAAAABMAAABIAQgAAABNAQAAU6HxbwBACHMWCAAAAEcBAADtJuiODgAAAFMBAAAAAAAAAAA5aqggAwAAAAIBA7vaE1U=";

        [Test]
        public void AFileOfTheNinthVersionStillOpens()
        {
            byte[] now = FileOf(Wearing(Mixed));
            Assert.IsNotEmpty(NinthCharacter, "Write this down: " + Convert.ToBase64String(now));
            SavedCharacter opened = Open(Convert.FromBase64String(NinthCharacter));
            Assert.AreEqual((Mixed, 3, 7, 42), (opened.Face, opened.Coins, opened.Bag.CountOf(ItemKind.Brick), opened.SecondsPlayed));
        }
    }
}
