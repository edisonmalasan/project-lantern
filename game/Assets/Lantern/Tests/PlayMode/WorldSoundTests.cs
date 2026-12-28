using System.Collections.Generic;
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
        public void OnlyThePlayerAtTheNewLampHearsItAndLooseGroundSoundsAtBothEnds()
        {
            var world = new World(40, 40);
            for (int x = 0; x < world.Width; x++)
                world[new Spot(x, 9)] = new Block(BlockKind.Stone);
            var saved = new SavedWorld(System.Guid.NewGuid(), "Room", world);
            saved.Objects.Put(new WorldObject(ObjectKind.Lamp, new Spot(12, 10)));
            var host = new WorldHost(saved);
            Body At(float x) => new Body(x, 10.4f, 0.8f, 0.8f);
            WorldGuest Join(int player, string name, float x) => host.JoinHere(player,
                new SavedCharacter(System.Guid.NewGuid(), name, Bag.ToStartWith()), At(x));
            WorldGuest wick = Join(1, "Wick", 10.5f), reed = Join(2, "Reed", 14.5f);
            var here = new List<(string, Spot?)>();
            var there = new List<(string, Spot?)>();
            using var listener = new WorldCueSounds(wick, (name, spot) => here.Add((name, spot)));
            using (new WorldCueSounds(reed, (name, spot) => there.Add((name, spot))))
            {
                host.See(1, At(12.5f));
                host.Tick(0.1);
                host.Tick(0.2);
                CollectionAssert.AreEqual(new (string, Spot?)[] { ("lamp-touched", null) }, here);
                Assert.IsEmpty(there);

                var from = new Spot(16, 15);
                world[from] = new Block(BlockKind.Rubble);
                host.Changed(from);
                host.LooseGroundLandsNow();
                host.LooseGroundLandsNow();
                var expected = new (string, Spot?)[] { ("loose-trickle", from), ("loose-lands", new Spot(16, 10)) };
                CollectionAssert.AreEqual(expected, there);
                CollectionAssert.AreEqual(expected, here.GetRange(1, here.Count - 1));
            }
            var next = new Spot(17, 15);
            world[next] = new Block(BlockKind.Rubble);
            host.Changed(next);
            host.LooseGroundLandsNow();
            Assert.AreEqual(5, here.Count);
            Assert.AreEqual(2, there.Count, "The previous session no longer hears the ground.");
        }

        [Test]
        public void LooseGroundFadesFromTheCentreOfTheSpotAndTheLampIsPrivate()
        {
            var effects = WorldEffects.Load();
            Assert.AreEqual((1f, 0f), effects.Mix("lamp-touched", false, 0, 0));
            Assert.AreEqual(0f, effects.Mix("lamp-touched", true, 0, 0).volume);
            var listener = new Body(16.25f, 10.5f, 0.8f, 0.8f);
            foreach (string name in new[] { "loose-trickle", "loose-lands" })
            {
                Assert.AreEqual((0.25f, 0.5f), effects.MixAt(name, new Spot(30, 10), listener));
                Assert.Less(effects.MixAt(name, new Spot(10, 10), listener).pan, 0f);
                Assert.AreEqual(0.5f, effects.MixAt(name, new Spot(16, 3), listener).volume);
                Assert.AreEqual(0f, effects.MixAt(name, new Spot(16, 19), listener).volume);
            }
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
