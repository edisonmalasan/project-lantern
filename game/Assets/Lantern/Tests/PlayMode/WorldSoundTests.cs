using Lantern.Rules;
using NUnit.Framework;
using UnityEngine;

namespace Lantern.Tests
{
    public sealed class WorldSoundTests
    {
        [Test]
        public void EveryListedClipIsInTheGame()
        {
            WorldEffects effects = WorldEffects.Load();
            Assert.AreEqual(36, effects.sounds.Length);
            Assert.AreEqual(24, effects.mostAtOnce);
            int clips = 0;
            foreach (var sound in effects.sounds)
            {
                Assert.Greater(sound.atOnce, 0);
                Assert.AreEqual(2, sound.pitch.Length);
                foreach (AudioClip clip in sound.Clips)
                {
                    Assert.IsNotNull(clip, sound.name);
                    Assert.AreEqual(1, clip.channels, clip.name);
                    clips++;
                }
            }
            Assert.AreEqual(81, clips);
            Assert.AreEqual("ore", effects.Material(BlockKind.ColdIronOre));
            Assert.AreEqual("loose", effects.Material(BlockKind.Silt));
            Assert.AreEqual("timber", effects.Material(BlockKind.HouseTimber));
            Assert.AreEqual("soil", effects.Material(BlockKind.MeadowSoil));
        }

        [Test]
        public void AFriendFadesPastTheScreenAndPrivateSoundsNeverCrossIt()
        {
            WorldEffects effects = WorldEffects.Load();
            Assert.AreEqual((1f, 0f), effects.Mix("jump", false, 0, 0));
            Assert.AreEqual((0.5f, -0.5f), effects.Mix("jump", true, -12.5f, 7));
            Assert.AreEqual((0.25f, 0.5f), effects.Mix("jump", true, 14.25f, 0));
            Assert.AreEqual(0, effects.Mix("jump", true, 0, -9).volume);
            Assert.AreEqual(0, effects.Mix("pickup", true, 0, 0).volume);
        }

        [Test]
        public void PickupsTakeTurnsAndTheFifthWaitsForTheFirstToBeASecondOld()
        {
            WorldEffects effects = WorldEffects.Load();
            AudioClip first = effects.Take("pickup", 1, 0);
            Assert.IsNotNull(first);
            Assert.IsNull(effects.Take("pickup", 1, 0.04));
            AudioClip second = effects.Take("pickup", 1, 0.1);
            Assert.IsNotNull(second);
            Assert.AreNotSame(first, second);
            Assert.IsNotNull(effects.Take("pickup", 1, 0.2));
            Assert.IsNotNull(effects.Take("pickup", 1, 0.3));
            Assert.IsNull(effects.Take("pickup", 1, 0.99));
            Assert.AreSame(first, effects.Take("pickup", 1, 1));
            Assert.IsNotNull(effects.Take("jump", 1, 2));
            Assert.IsNull(effects.Take("jump", 1, 2.01));
            Assert.IsNotNull(effects.Take("jump", 2, 2.01));
        }

        [Test]
        public void ABackWallUsesItsOwnMaterialAndObjectsUseTimber()
        {
            WorldEffects effects = WorldEffects.Load();
            Assert.AreEqual("place-timber", effects.Placed(new Block(BlockKind.None, wall: WallKind.BuiltTimber), null));
            Assert.AreEqual("place-stone", effects.Placed(new Block(BlockKind.None, wall: WallKind.BuiltStone), null));
            Assert.AreEqual("place-soil", effects.Placed(new Block(BlockKind.MeadowSoil, wall: WallKind.BuiltStone), null));
            Assert.AreEqual("place-timber", effects.Placed(new Block(BlockKind.None, wall: WallKind.BuiltStone), ObjectKind.Door));
            Assert.AreEqual("lamp-on", effects.Placed(default, ObjectKind.Lamp));
        }

        [Test]
        public void TheBlowThatEndsOneBlockAlsoStartsTheNext()
        {
            var blows = new WorldBlows(0.33);
            var first = new Spot(3, 5);
            var next = new Spot(4, 5);
            Assert.IsNull(blows.Swing(first, "stone", false, 0.66, 0, 0));
            Assert.AreEqual("dig-stone-hit", blows.Swing(first, "stone", false, 0.66, 0.01, 0.01));
            Assert.IsNull(blows.Swing(first, "stone", false, 0.66, 0.4, 0.26));
            Assert.AreEqual("dig-stone-hit", blows.Swing(first, "stone", false, 0.66, 0.5, 0.33));
            Assert.AreEqual("dig-stone-break", blows.Swing(first, null, false, 0.66, 1, 0.66));
            Assert.IsNull(blows.Swing(next, "loose", false, 0.3, 0.01, 0.67));
            Assert.AreEqual("dig-loose-break", blows.Swing(next, null, false, 0.3, 1, 0.96));
            Assert.AreEqual("dig-timber-hit", blows.Swing(first, null, true, 0.6, 0.1, 2));
            Assert.AreEqual("tree-falls", blows.Swing(first, null, true, 0.6, 1, 2.6));
        }

        [Test]
        public void AnAimOrAnEmptyPressCannotSoundLikeARefusal()
        {
            Assert.IsNull(WorldSound.ThreadCue(ThreadEvent.None, ThreadRefusal.TooFar));
            Assert.IsNull(WorldSound.ThreadCue(ThreadEvent.Refused, ThreadRefusal.NothingThere));
            Assert.AreEqual("tether-refused", WorldSound.ThreadCue(ThreadEvent.Refused, ThreadRefusal.Covered));
            Assert.AreEqual("tether-let-go", WorldSound.ThreadCue(ThreadEvent.Jumped, ThreadRefusal.None));
            Assert.AreEqual("tether-hold", WorldSound.ThreadCue(ThreadEvent.TookHold, ThreadRefusal.None));
        }
    }
}
