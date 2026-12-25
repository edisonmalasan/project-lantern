using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Who gets the Reel, from Old Hush and at his memory lamp (#86): docs/sandbox/bosses-and-their-weapons.md, "Old Hush among
    // Blocks". How it flies is ReelTests' matter.
    public sealed partial class WorldMessagesTests
    {
        private static readonly DateTime ThatEvening = new DateTime(2026, 12, 25, 20, 30, 0, DateTimeKind.Utc);

        private const byte ObjectsMessage = 70, CharacterMessage = 74;

        private static string AboutHush() => Sheets.Read("docs/sandbox/bosses-and-their-weapons.md");

        /// <summary>What his own code will do at a win.</summary>
        private void HushIsBeaten(params int[] players)
        {
            host.SetBoss(Now.In(BossPhase.Beaten, now));
            harbour.Bosses.IsBeaten(Hush.Number);
            host.HushLeavesHisLamp(Hall);
            host.GivePrize(Hush.Prize, players, Any);
            Play(0.3);
        }

        private void AssertHaveReel(params int[] players)
        {
            CollectionAssert.AreEquivalent(players, pcs.Where(pc => host.WhoIs(pc.Player).HasReel).Select(pc => pc.Player), "for the Host");
            CollectionAssert.AreEquivalent(players, pcs.Where(pc => pc.Character.HasReel).Select(pc => pc.Player), "on their own PC");
        }

        // ---- At a win

        [Test]
        public void OldHushGivesWhatTheSheetSays()
        {
            string text = AboutHush();
            Match always = Regex.Match(text, @"\*\*What he gives each time:\*\* (\d+) bell bronze for each player who took part\..* With all four weapons (\d+) more, so (\d+)\. The Reel goes to whoever has not got it\.");
            Assert.IsTrue(always.Success, "The sheet no longer says so.");
            int Number(int group) => int.Parse(always.Groups[group].Value);
            Assert.AreEqual(new Stack(ItemKind.BellBronze, Number(1)), Hush.Prize.Material);
            Assert.AreEqual((BossGifts.MaterialInstead, Number(1) + BossGifts.MaterialInstead), (Number(2), Number(3)));
            Assert.AreEqual((ItemKind.None, ItemKind.Reel), (Hush.Prize.First, Hush.Prize.Remembered));

            // His own four, as far as there are such Items. Whoever makes the next one adds it to his prize.
            string[] his = Regex.Match(text, @"^\| Old Hush \| ([^|]+) \| ([^|]+) \| ([^|]+) \| ([^|]+) \|\r?$", RegexOptions.Multiline)
                .Groups.Cast<Group>().Skip(1).Select(one => one.Value.Trim('*', ' ')).ToArray();
            CollectionAssert.AreEqual(new[] { "Doorknocker", "Under Glass", "Bell Pull", "Sleepy Bells" }, his);
            CollectionAssert.AreEquivalent(
                Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Skip(1).Where(kind => his.Contains(Item.Of(kind).Name)), Hush.Prize.Weapons);
            Assert.IsTrue(Hush.Prize.Weapons.All(kind => Item.Of(kind).Group == ItemGroup.Weapon));
        }

        [Test]
        public void AtEveryWinWhoeverHasNotGotItHasTheReelFromThenOn()
        {
            Pc reed = Joined(1, 150.5f, With()), wick = JoinedHere(2, 152.5f, With());
            JoinedHere(3, 154.5f, With());
            HushFights();
            AssertHaveReel();
            HushIsBeaten(1, 2);
            AssertHaveReel(1, 2);
            foreach (Pc pc in new[] { reed, wick })
                Assert.AreEqual((24, 0, 0), (pc.Character.Bag.CountOf(ItemKind.BellBronze), pc.Character.Bag.CountOf(ItemKind.Reel), pc.Character.Owed.Things.Count()));

            host.SetBoss(Hanging);
            HushFights();
            HushIsBeaten(1, 2, 3);
            AssertHaveReel(1, 2, 3);
            foreach (Pc pc in pcs)
            {
                Assert.AreEqual(1, pc.Character.Gifts.Given.Count(kind => kind == ItemKind.Reel));
                Assert.AreEqual(0, pc.Character.Bag.CountOf(ItemKind.Reel));
                AssertTheSameCharacter(pc);
            }
        }

        [Test]
        public void AFullBagDoesNotKeepTheReelAwayAndItIsNotOwed()
        {
            var full = new Bag();
            for (int place = 1; place < Bag.Places; place++)
                full.Put(place, new Stack(ItemKind.StrayHand, 1));
            Pc reed = Joined(1, 150.5f, new SavedCharacter(Guid.NewGuid(), "Reed", full));
            HushFights();
            HushIsBeaten(1);
            AssertHaveReel(1);
            CollectionAssert.AreEqual(new[] { new Stack(ItemKind.BellBronze, 24) }, reed.Character.Owed.Things);
        }

        [Test]
        public void TheReelIsInTheCharactersFileAndCountsInEveryWorld()
        {
            Pc reed = Joined(1, 150.5f, With());
            HushFights();
            HushIsBeaten(1);
            var saved = new SavedCharacter(reed.Character.Id, "Reed", new Bag());
            Assert.IsFalse(saved.HasReel);
            saved.Gifts.Unpack(reed.Character.Gifts.Pack());
            var disk = new PretendDisk();
            new Saves(disk).Save(saved, ThatEvening);
            SavedCharacter opened = new Saves(new PretendDisk(disk.Files.ToDictionary(one => one.Key, one => one.Value))).OpenCharacter(saved.Id).It;
            Assert.IsTrue(opened.HasReel);
        }

        // ---- His memory lamp

        [Test]
        public void HisMemoryLampStandsWhereTheSheetSays()
        {
            Match where = Regex.Match(AboutHush(), @"on the floor of his hall, in column (\d+) of its inside.*?It is not solid");
            Assert.IsTrue(where.Success, "The sheet no longer says so.");
            Assert.AreEqual(new Spot(Hall.Inside.X + int.Parse(where.Groups[1].Value), (int)Hall.Floor), Hall.Memory);
            Assert.That(Hall.Middle - (Hall.Memory.X + 0.5f), Is.InRange(0, 1), "just left of the middle");
            int far = int.Parse(Regex.Match(AboutHush(), @"It shines as a lit lamp does, (\d+) Blocks").Groups[1].Value);
            ObjectType lamp = ObjectType.Of(ObjectKind.MemoryLamp);
            Assert.AreEqual((far, false, ItemKind.None, 1, 1), (lamp.Shines, lamp.HoldsThread, lamp.Item, lamp.Width, lamp.Height));
        }

        [Test]
        public void ItComesAtHisFirstWinForEverybodyAndOnlyOnce()
        {
            Pc reed = Joined(1, 150.5f), wick = JoinedHere(2, 152.5f, With());
            HushFights();
            host.HushLeavesHisLamp(Hall);
            Assert.IsNull(objects[Hall.Memory], "He is not beaten.");
            HushIsBeaten();
            Assert.AreEqual(ObjectKind.MemoryLamp, objects[Hall.Memory].Kind);
            Assert.IsTrue(objects.Lights.Any(light => light.At == Hall.Memory), "It shines, for Mobs too.");
            AssertTheSame(reed);
            AssertTheSame(wick);
            Assert.AreEqual(ObjectKind.MemoryLamp, reed.Guest.Objects[Hall.Memory].Kind);

            int told = reed.ToGuest.Sent.Count(message => message[0] == ObjectsMessage);
            HushIsBeaten();
            Assert.AreEqual(1, objects.All.Count(it => it.Kind == ObjectKind.MemoryLamp));
            Assert.AreEqual(told, reed.ToGuest.Sent.Count(message => message[0] == ObjectsMessage));
            Assert.IsFalse(harbour.Bosses.IsStillToLeave(Hush.Number));
        }

        [Test]
        public void TouchingItGivesTheReelToWhoeverHasNotGotIt()
        {
            Pc reed = Joined(1, 150.5f), wick = JoinedHere(2, 152.5f, With());
            HushFights();
            HushIsBeaten();
            host.SetBoss(Hanging);
            Play(0.5);
            AssertHaveReel();
            // Beside it is not touching.
            WalkTo(reed, Hall.Memory.X - 0.5f);
            Play(0.3);
            AssertHaveReel();
            WalkTo(reed, Hall.Memory.X - 0.2f);
            Play(0.3);
            AssertHaveReel(1);
            WalkTo(wick, Hall.Memory.X + 0.5f);
            AssertHaveReel(1, 2);

            int told = reed.ToGuest.Sent.Count(message => message[0] == CharacterMessage);
            Play(1);
            Assert.AreEqual(told, reed.ToGuest.Sent.Count(message => message[0] == CharacterMessage), "Whoever has it is told nothing.");
            Assert.AreEqual(1, reed.Character.Gifts.Given.Count);
            Assert.IsEmpty(harbour.Lamps.Of(reed.Character.Id), "Nobody wakes there.");
            AssertTheSameCharacter(reed);
        }

        [Test]
        public void ItGivesNothingWhileHeFightsAndAsSoonAsHeDoesNot([Values(BossPhase.Lost, BossPhase.Beaten, BossPhase.Waiting)] BossPhase then)
        {
            Pc reed = Joined(1, 150.5f);
            HushFights();
            HushIsBeaten();
            host.SetBoss(Hanging);
            HushFights();
            WalkTo(reed, Hall.Memory.X + 0.5f);
            Play(0.5);
            AssertHaveReel();
            host.SetBoss(Now.In(then, now));
            Play(0.3);
            AssertHaveReel(1);
        }

        [Test]
        public void AGhostCannotTouchIt()
        {
            Pc reed = Joined(1, 150.5f);
            Joined(2, 152.5f);
            HushFights();
            HushIsBeaten();
            host.Hurt(1, 100, HurtFrom.Boss);
            WalkTo(reed, Hall.Memory.X + 0.5f);
            Play(0.3);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            AssertHaveReel();
        }

        [Test]
        public void ItIsTouchedAlsoWithAnotherLampBesideIt()
        {
            LampAt(Hall.Memory.X - 1);
            Pc reed = Joined(1, 150.5f);
            HushFights();
            HushIsBeaten();
            WalkTo(reed, Hall.Memory.X - 0.5f);
            Play(0.3);
            AssertHaveReel();
            WalkTo(reed, Hall.Memory.X);
            Play(0.3);
            AssertHaveReel(1);
            CollectionAssert.AreEqual(new[] { new Spot(Hall.Memory.X - 1, Ground) }, harbour.Lamps.Of(reed.Character.Id));
        }

        [Test]
        public void NobodyTakesItAwayAndNothingIsBuiltIntoIt()
        {
            Pc reed = Joined(1, Hall.Memory.X + 2.5f, With(new Stack(ItemKind.Stone, 5)));
            HushFights();
            HushIsBeaten();
            reed.Guest.TakeObject(Hall.Memory, reed.Body);
            Play(0.5);
            Assert.AreEqual(Refusal.Protected, LastAnswer(reed));
            Assert.IsTrue(objects.IsProtected(Hall.Memory), "no Block goes there");
            Assert.IsTrue(objects.IsProtected(new Spot(Hall.Memory.X, Hall.Memory.Y - 1)), "and nobody digs its ground away");
            Assert.AreEqual(ObjectKind.MemoryLamp, objects[Hall.Memory].Kind);
        }

        [Test]
        public void WhatStoodThereLiesThereAsAThing([Range(1, 4)] int what)
        {
            Pc reed = Joined(1, 150.5f), wick = JoinedHere(2, 152.5f, With());
            HushFights();
            var left = new List<Stack>();
            Chest open = null;
            Spot lies = Hall.Memory;
            switch (what)
            {
                case 1:
                    objects.Put(new WorldObject(ItemKind.Lamp, Hall.Memory));
                    left.Add(new Stack(ItemKind.Lamp, 1));
                    break;
                case 2:
                    // It is two wide, and stands there with its right half.
                    lies = new Spot(Hall.Memory.X - 1, Hall.Memory.Y);
                    objects.Put(new WorldObject(ItemKind.Table, lies));
                    left.Add(new Stack(ItemKind.Table, 1));
                    break;
                case 3:
                    var chest = new WorldObject(ItemKind.Chest, Hall.Memory);
                    chest.Chest.Put(0, new Stack(ItemKind.Felt, 9));
                    chest.Chest.Put(Chest.Places - 1, new Stack(ItemKind.Brick, 5));
                    objects.Put(chest);
                    open = chest.Chest;
                    left.AddRange(new[] { new Stack(ItemKind.Felt, 9), new Stack(ItemKind.Brick, 5), new Stack(ItemKind.Chest, 1) });
                    break;
                default:
                    // A lamp stands on the Block, and falls with it.
                    truth[Hall.Memory] = default(Block).Placed(BlockKind.Stone);
                    host.Changed(Hall.Memory);
                    objects.Put(new WorldObject(ItemKind.Lamp, new Spot(Hall.Memory.X, Hall.Memory.Y + 1)));
                    left.AddRange(new[] { new Stack(ItemKind.Stone, 1), new Stack(ItemKind.Lamp, 1) });
                    break;
            }
            foreach (WorldObject it in objects.All)
                host.ObjectsChanged(Chunk.Of(it.Spot));
            Play(0.3);
            AssertTheSame(reed);
            HushIsBeaten();
            Assert.AreEqual((ObjectKind.MemoryLamp, BlockKind.None, 1), (objects[Hall.Memory].Kind, truth[Hall.Memory].Kind, objects.All.Count()));
            Assert.IsTrue(open == null || open.IsEmpty && open.IsGone, "Whoever has it open sees that it is gone.");
            CollectionAssert.AreEquivalent(left, loose.Ids.Select(id => loose[id]));
            Assert.IsTrue(loose.Ids.All(id => loose.At(id) == (what == 4 && loose[id].Kind == ItemKind.Lamp ? new Spot(lies.X, lies.Y + 1) : lies)));
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        // ---- In a World that was saved

        [Test]
        public void AWorldInWhichHeWasBeatenBeforeHasTheLampWhenItIsOpened([Range(1, 3)] int seed)
        {
            MadeWorld made = WorldMaker.Make((ulong)seed, WorldRecipe.First);
            var saved = new SavedWorld(Guid.NewGuid(), "Old Harbour", made);
            Spot memory = new HushHall(made.Plan.Belfry).Memory;
            new WorldHost(saved);
            Assert.IsNull(saved.Objects[memory], "Nobody has beaten him.");
            Assert.IsTrue(made.World[memory].Kind == BlockKind.None && made.World[new Spot(memory.X, memory.Y - 1)].Kind != BlockKind.None, "It stands on his floor.");
            saved.Bosses.IsBeaten(Hush.Number);

            SavedWorld opened = Reopened(saved);
            Assert.IsNull(opened.Objects[memory]);
            new WorldHost(opened);
            Assert.AreEqual(ObjectKind.MemoryLamp, opened.Objects[memory].Kind);

            // And once more: it is in the file, and does not come twice.
            SavedWorld again = Reopened(opened);
            Assert.AreEqual(ObjectKind.MemoryLamp, again.Objects[memory].Kind);
            Assert.IsFalse(again.Bosses.IsStillToLeave(Hush.Number));
            new WorldHost(again);
            Assert.AreEqual(1, again.Objects.All.Count(it => it.Kind == ObjectKind.MemoryLamp));
        }

        private static SavedWorld Reopened(SavedWorld world)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(world, ThatEvening);
            return new Saves(new PretendDisk(disk.Files.ToDictionary(one => one.Key, one => one.Value))).OpenWorld(world.Id).It;
        }
    }
}
