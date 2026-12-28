using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private static readonly ItemKind[] HousePieces = Enumerable.Range(156, 6).Select(n => (ItemKind)n).ToArray();
        private static readonly ItemKind[] PlainPieces = { ItemKind.Door, ItemKind.Table, ItemKind.Chair,
            ItemKind.Bed, ItemKind.Chest, ItemKind.Lamp };

        [Test]
        public void NobodyPrizeCraftAllSixPiecesAtAWorkbench()
        {
            Assert.IsFalse(UnclePond.Likes(Nail));
            Bag bag = Bag.ToStartWith();
            bag.Add(new Stack(Nail, 6));
            bag.Add(new Stack(ItemKind.Timber, 36));
            for (int i = 0; i < HousePieces.Length; i++)
            {
                ItemKind item = HousePieces[i];
                Recipe recipe = Recipe.All.Single(one => one.Makes.Any(made => made.Kind == item));
                Assert.AreEqual(ItemKind.Workbench, recipe.Station);
                Assert.IsTrue(Crafting.Make(recipe.Number, bag, Array.Empty<Chest>(), new[] { ItemKind.Workbench }).Yes);
                Assert.AreEqual(1, bag.CountOf(item));
                Assert.AreEqual(5 - i, bag.CountOf(Nail));
                Assert.AreEqual(6 * (5 - i), bag.CountOf(ItemKind.Timber));
                Assert.AreSame(ObjectType.Of(PlainPieces[i]), ObjectType.Of(item));
                Assert.AreEqual(PlainPieces[i], ObjectType.Of(item).Item);
            }
        }

        [Test]
        public void NobodyPrizeWorldAndCharacterKeepAllEightItems()
        {
            var all = Enumerable.Range(154, 8).Select(n => (ItemKind)n).ToArray();
            var disk = new PretendDisk();
            var saves = new Saves(disk);
            SavedCharacter reed = With(all.Select(kind => new Stack(kind, 1)).ToArray());
            foreach (ItemKind item in all)
                loose.Add(new Stack(item, 1), new Spot(160, Ground));
            saves.Save(reed, ThatEvening);
            saves.Save(harbour, ThatEvening);
            var opened = new Saves(new PretendDisk(disk.Files));
            SavedCharacter back = opened.OpenCharacter(reed.Id).It;
            SavedWorld world = opened.OpenWorld(harbour.Id).It;
            foreach (ItemKind item in all)
            {
                Assert.AreEqual(1, back.Bag.CountOf(item));
                Assert.AreEqual(1, world.Loose.Ids.Count(id => world.Loose[id].Kind == item));
            }
        }

        [TestCase(true)]
        [TestCase(false)]
        public void NobodyPrizePlaceSaveJoinAndTakeDownEveryPiece(bool themed)
        {
            ItemKind[] pieces = themed ? HousePieces : PlainPieces;
            OpenTheCrookedHouse(false);
            harbour.Bosses.IsBeaten(NobodyHome.Number);
            Use(Reopened(harbour));
            Play(1);
            int[] columns = { 1, 9, 11, 4, 14, 8 };
            Pc reed = Comes(1, 4, With(pieces.Select(kind => new Stack(kind, 1)).ToArray()));
            for (int i = 0; i < pieces.Length; i++)
            {
                Spot spot = At(columns[i], 0);
                Stand(reed, columns[i] + 2);
                if (objects[spot] != null)
                    Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.TakeObject(spot, reed.Body)));
                Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.PutObject(10 + i, spot, reed.Body, Nobody)));
                Assert.AreEqual(pieces[i], reed.Guest.Objects[spot].Thing.Kind);
            }
            CheckWonRoom();
            objects[At(14, 0)].Chest.Put(2, new Stack(ItemKind.Timber, 17));
            Use(Reopened(harbour));
            reed = Comes(1, 4);
            CheckWonRoom();
            Assert.IsTrue(harbour.Lamps.Touch(reed.Character.Id, truth, objects[At(4, 0)]));
            Assert.IsTrue(harbour.Lamps.Touch(reed.Character.Id, truth, objects[At(8, 0)]));
            Assert.AreEqual(17, objects[At(14, 0)].Chest[2].Count);
            Assert.AreEqual(17, reed.Guest.Objects[At(14, 0)].Chest[2].Count);
            objects[At(14, 0)].Chest.Put(2, default);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.UseDoor(At(1, 0), true, reed.Body)));
            for (int i = 0; i < pieces.Length; i++)
            {
                Spot spot = At(columns[i], 0);
                Stand(reed, columns[i] + 2);
                Assert.AreEqual(pieces[i], objects[spot].Thing.Kind);
                Assert.AreEqual(pieces[i], reed.Guest.Objects[spot].Thing.Kind);
                Assert.AreEqual(ObjectType.Of(PlainPieces[i]).Kind, objects[spot].Kind);
                int before = Lies(pieces[i]);
                Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.TakeObject(spot, reed.Body)));
                Assert.AreEqual(before + 1, Lies(pieces[i]));
                Assert.IsNull(reed.Guest.Objects[spot]);
            }
        }
    }
}
