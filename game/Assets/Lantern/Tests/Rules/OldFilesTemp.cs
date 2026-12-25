using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class OldFilesTemp
    {
        [Test]
        public void Print()
        {
            var world = new Guid("2b0e0f4e-9d5c-4d3e-9a57-6f1f6a0c2a11");
            var who = new Guid("5c8a3b1d-7a42-4f0b-8f0e-3d2c9b7e4a22");
            var bag = Bag.ToStartWith();
            bag.Put(10, new Stack(ItemKind.Felt, 3));
            var character = new SavedCharacter(who, "Wren", bag) { Coins = 41 };
            character.Owed.Add(new Stack(ItemKind.Scrap, 2));
            character.Gifts.Unpack(new BossGifts(new[] { ItemKind.SoftLanding }, new ItemKind[0]).Pack());
            var saved = new SavedWorld(world, "Old Harbour", new World(12, 16));
            var disk = new PretendDisk();
            var saves = new Saves(disk);
            var when = new DateTime(2026, 12, 26, 12, 0, 0, DateTimeKind.Utc);
            saves.Save(saved, when);
            saves.Save(character, when);
            Assert.Fail("WORLD " + Convert.ToBase64String(disk.Files[world.ToString("N") + ".world"])
                + " CHARACTER " + Convert.ToBase64String(disk.Files[who.ToString("N") + ".character"]) + " END");
        }
    }
}
