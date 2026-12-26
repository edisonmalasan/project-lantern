using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class CaptureOldForgeTemp
    {
        [Test]
        public void PrintsAWorldWithAForge2AsThisGameWritesIt()
        {
            var world = new World(32, 16);
            for (int y = 0; y < 4; y++)
                for (int x = 0; x < world.Width; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
            var saved = new SavedWorld(new Guid("7c1e0b52-3f55-4f43-9c2e-5a2d1a0f3b17"), "Old Forge", world);
            saved.Objects.Put(new WorldObject(ItemKind.Forge2, new Spot(6, 4)));
            var disk = new PretendDisk();
            new Saves(disk).Save(saved, new DateTime(2026, 12, 26, 12, 0, 0, DateTimeKind.Utc));
            Assert.Fail(string.Join(" ", disk.Files.Select(file => "FILE " + file.Key + " " + Convert.ToBase64String(file.Value) + " ENDFILE")));
        }
    }
}
