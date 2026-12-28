using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // A letter of the Lost Postman is carried to its door (#96, slice 3).
    public sealed partial class WorldMessagesTests
    {
        private const byte TakeLetterRequest = 62, LostLetterMessage = 143;

        private static Rolls Highest => new Rolls(n => n - 1);

        // He throws at 160.5, everybody lets the letters by, and the lowest lies there. Its door is as far right as it can be.
        private int LosesALetter(int? again = null)
        {
            host.Rolls = Highest;
            int id = again ?? Postman();
            Play(0.4);
            Mobs.Set(id, Mobs[id].At(170.5f, Ground + 0.9f, false).Doing(MobAct.Strikes, now, 160.5f, Ground + 0.9f));
            Play(0.2);
            Mobs.Set(id, Mobs[id].Doing(MobAct.Goes, now));
            Play(1.7);
            return id;
        }

        private LostLetter? LetterOf(int id) => host.LostLetters.Where(one => one.Mob == id).Select(one => (LostLetter?)one).SingleOrDefault();

        private void Takes(Pc pc, int id)
        {
            LostLetter letter = LetterOf(id).Value;
            Assert.AreEqual(LetterPlace.Lies, letter.Is);
            Move(pc, letter.At.X + 0.5f);
            Play(0.1);
            Assert.AreEqual(id, pc.Guest.LetterToTake(pc.Body));
            Assert.AreEqual(Refusal.None, pc.Guest.TakeLetter(id, pc.Body));
            Play(0.3);
            Assert.AreEqual((LetterPlace.Carried, pc.Player), (LetterOf(id).Value.Is, LetterOf(id).Value.Carrier));
        }

        private int Carried(Pc by)
        {
            int id = LosesALetter();
            Takes(by, id);
            return id;
        }

        private static List<LetterPlace> EndsOf(Pc pc)
        {
            var ends = new List<LetterPlace>();
            pc.Guest.LetterEnded += letter => ends.Add(letter.Is);
            return ends;
        }

        // ---- Where the door is

        private static World Flat(int width = 100, BlockKind of = BlockKind.Stone)
        {
            var world = new World(width, 80) { SkyFrom = 40 };
            for (int x = 0; x < width; x++)
                for (int y = 0; y < 20; y++)
                    world[new Spot(x, y)] = new Block(of);
            return world;
        }

        private static float DoorAway(Spot letter, Spot door)
        {
            float across = door.X + 1 - letter.X - 0.5f, up = door.Y + 1.5f - letter.Y - 0.5f;
            return (float)Math.Sqrt(across * across + up * up);
        }

        [Test]
        public void ThePostmansDoorIsFarEnoughOnFirmFlatGroundOnAThousandGrounds()
        {
            int found = 0, left = 0;
            Mob him = Mob.Of(MobKind.LostPostman);
            for (int seed = 0; seed < 1000; seed++)
            {
                var random = new Random(seed);
                var world = new World(70, 60) { SkyFrom = 50 };
                int high = 25;
                for (int x = 0; x < world.Width; x++)
                {
                    if (random.Next(3) == 0)
                        high = Math.Max(15, Math.Min(35, high + random.Next(-3, 4)));
                    BlockKind top = random.Next(8) == 0 ? BlockKind.Sand : BlockKind.Stone;
                    for (int y = 0; y < high; y++)
                        world[new Spot(x, y)] = new Block(y == high - 1 ? top : BlockKind.Stone);
                    if (random.Next(12) == 0)
                        world[new Spot(x, high + random.Next(4))] = new Block(BlockKind.Timber);
                }
                var objects = new WorldObjects(world);
                if (!(LostLetter.GroundUnder(world, 35.5f, 55) is Spot letter)
                    || !(LostLetter.PlaceDoor(world, objects, null, letter, new Rolls(random.Next)) is Spot door))
                    continue;
                found++;
                left += door.X < letter.X ? 1 : 0;
                Assert.That(DoorAway(letter, door), Is.InRange(12f, 20f), $"seed {seed}");
                for (int x = door.X; x <= door.X + 1; x++)
                {
                    Assert.That(world[new Spot(x, door.Y - 1)].Kind, Is.EqualTo(BlockKind.Stone).Or.EqualTo(BlockKind.Timber), $"seed {seed}");
                    for (int y = door.Y; y < door.Y + 3; y++)
                        Assert.AreEqual(BlockKind.None, world[new Spot(x, y)].Kind, $"seed {seed}");
                }
                if (seed % 5 != 0)
                    continue;
                // He walks there himself.
                Spot at = letter;
                var there = new Body(door.X + 0.5f, door.Y + 0.9f, 0.8f, 1.8f);
                for (int step = 0; step < 100 && !(at.Y == door.Y && Math.Abs(at.X - door.X) <= 1); step++)
                {
                    MobWay way = MobWalking.Way(world, him, at, there);
                    Assert.IsTrue(way.Reaches, $"seed {seed}");
                    at = way.Next;
                }
                Assert.AreEqual(door.Y, at.Y, $"seed {seed}");
            }
            Assert.Greater(found, 300);
            Assert.That(left, Is.InRange(found / 4, found * 3 / 4));
        }

        [Test]
        public void ThePostmansDoorTakesEveryPlaceFromTwelveToTwentyBlocksByChance()
        {
            World world = Flat();
            var objects = new WorldObjects(world);
            var letter = new Spot(50, 20);
            var places = new List<int>();
            int many = 0;
            LostLetter.PlaceDoor(world, objects, null, letter, new Rolls(n => { many = n; return 0; }));
            for (int i = 0; i < many; i++)
                places.Add(LostLetter.PlaceDoor(world, objects, null, letter, new Rolls(n => i)).Value.X);
            // The middle of the door is 1 further than its left Spot.
            CollectionAssert.AreEquivalent(Enumerable.Range(0, 100).Where(x => Math.Abs(DoorAway(letter, new Spot(x, 20)) - 16) <= 4), places);
            Assert.AreEqual(16, places.Count);
        }

        [TestCase(5)]
        [TestCase(0)]
        public void ThePostmansDoorIsOnlyWhereHeCanWalk(int island)
        {
            World world = Flat();
            if (island > 0)
                for (int x = 0; x < 100; x++)
                    if (Math.Abs(x - 50) > island / 2)
                        for (int y = 0; y < 20; y++)
                            world[new Spot(x, y)] = default;
            foreach (int x in new[] { 40, 60 })
                for (int y = 20; y < 80 && island == 0; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
            Assert.IsNull(LostLetter.PlaceDoor(world, new WorldObjects(world), null, new Spot(50, 20), Highest));
            if (island > 0)
                return;
            // One of the two walls is gone.
            for (int y = 20; y < 80; y++)
                world[new Spot(60, y)] = default;
            for (int pick = 0; pick < 8; pick++)
                Assert.Greater(LostLetter.PlaceDoor(world, new WorldObjects(world), null, new Spot(50, 20), new Rolls(n => pick)).Value.X, 60);
        }

        [Test]
        public void ThePostmansDoorNeedsFirmFreeGroundOutsideTheStallsPlot()
        {
            var letter = new Spot(50, 20);
            World sand = Flat(of: BlockKind.PackedSand);
            Assert.IsNull(LostLetter.PlaceDoor(sand, new WorldObjects(sand), null, letter, Highest));

            World world = Flat();
            var objects = new WorldObjects(world);
            var right = new Area(55, 20, 30, 15);
            Assert.Less(LostLetter.PlaceDoor(world, objects, right, letter, Highest).Value.X, 50);
            // One column further on, the last place of all is free of it.
            Assert.AreEqual(69, LostLetter.PlaceDoor(world, objects, null, letter, Highest).Value.X);
            Assert.AreEqual(69, LostLetter.PlaceDoor(world, objects, new Area(39, 20, 30, 15), letter, Highest).Value.X);
            Assert.Less(LostLetter.PlaceDoor(world, objects, new Area(40, 20, 30, 15), letter, Highest).Value.X, 50);
            Assert.Less(LostLetter.PlaceDoor(world, objects, new Area(70, 20, 30, 15), letter, Highest).Value.X, 69);
            Assert.AreEqual(69, LostLetter.PlaceDoor(world, objects, new Area(55, 23, 30, 15), letter, Highest).Value.X);

            var door = new Spot(69, 20);
            Assert.IsTrue(LostLetter.DoorStands(world, objects, door));
            foreach (var there in new[] { new Spot(69, 20), new Spot(70, 22) })
            {
                world[there] = new Block(BlockKind.Timber, BlockShape.Platform);
                Assert.IsFalse(LostLetter.DoorStands(world, objects, door));
                world[there] = default;
            }
            world[new Spot(70, 23)] = world[new Spot(71, 20)] = new Block(BlockKind.Stone);
            Assert.IsTrue(LostLetter.DoorStands(world, objects, door));
            world[new Spot(70, 19)] = new Block(BlockKind.Stone, BlockShape.Half);
            Assert.IsFalse(LostLetter.DoorStands(world, objects, door));
        }

        [Test]
        public void APostmanLetterLiesOnTheGroundRightUnderWhereItEnded()
        {
            World world = Flat();
            Assert.AreEqual(new Spot(50, 20), LostLetter.GroundUnder(world, 50.9f, 33.4f));
            world[new Spot(50, 25)] = new Block(BlockKind.Timber, BlockShape.Platform);
            Assert.AreEqual(new Spot(50, 26), LostLetter.GroundUnder(world, 50.9f, 33.4f));
            // Where he has no room himself, nobody would find it.
            world[new Spot(50, 21)] = new Block(BlockKind.Stone);
            Assert.IsNull(LostLetter.GroundUnder(world, 50.9f, 20.4f));
            Assert.IsNull(LostLetter.GroundUnder(world, 50.9f, 19.4f));
            Assert.IsNull(LostLetter.GroundUnder(world, -1, 33.4f));
            for (int y = 0; y < 20; y++)
                world[new Spot(60, y)] = default;
            Assert.IsNull(LostLetter.GroundUnder(world, 60.5f, 33.4f));
        }

        // ---- From the throw to the gift

        [Test]
        public void APostmanLetterIsCarriedToItsDoorAndHeThanksOnce([Values] bool isTheHosts)
        {
            Pc reed = isTheHosts ? JoinedHere(9, 160.5f, Armed()) : Joined(1, 160.5f, Armed()), friend = Joined(2, 160.5f);
            int id = LosesALetter();
            LostLetter lies = LetterOf(id).Value;
            Assert.AreEqual((LetterPlace.Lies, Ground, Ground), (lies.Is, lies.At.Y, lies.Door.Y));
            Assert.That(lies.At.X, Is.InRange(166, 168));
            Assert.That(DoorAway(lies.At, lies.Door), Is.InRange(12f, 20f));
            Assert.AreEqual(lies, reed.Guest.LostLetters[id]);
            Assert.AreEqual(lies, friend.Guest.LostLetters[id]);
            Assert.IsFalse(host.CarriesLetter(reed.Player));

            Takes(reed, id);
            Assert.IsTrue(host.CarriesLetter(reed.Player));
            Assert.IsFalse(host.CarriesLetter(friend.Player));
            Assert.IsFalse(host.CarriesLetter(77));
            Assert.AreEqual(MobAct.Follows, friend.Guest.Mobs[id].Act);
            Assert.AreEqual((LetterPlace.Carried, reed.Player, lies.Door), (friend.Guest.LostLetters[id].Is, friend.Guest.LostLetters[id].Carrier,
                friend.Guest.LostLetters[id].Door));
            Assert.That(friend.Guest.LostLetters[id].Until - now, Is.InRange(44.6, 45));
            Assert.IsNull(reed.Guest.LetterToTake(reed.Body));

            List<LetterPlace> mine = EndsOf(reed), theirs = EndsOf(friend);
            var got = new List<(int, int, int)>();
            reed.Guest.Got += (mob, coins, things) => got.Add((mob, coins, things.Single().Count));
            var handedIn = new List<(int, int)>();
            host.LetterHandedIn += (mob, player) => handedIn.Add((mob, player));
            var gone = new List<MobEnd>();
            friend.Guest.MobGone += (mob, last, how) => gone.Add(how);
            // His nearest side is still a hair outside.
            Move(reed, lies.Door.X - 0.41f);
            Play(0.3);
            Assert.IsEmpty(handedIn);
            Move(reed, lies.Door.X - 0.3f);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { (id, reed.Player) }, handedIn);
            // With the highest rolls: 3 stamps and one more, and nothing rare.
            CollectionAssert.AreEqual(new[] { (id, 9, 4) }, got);
            Assert.AreEqual(4, reed.Character.Bag.CountOf(ItemKind.Stamp));
            Assert.IsTrue(host.WhoIs(reed.Player).Met.Has(MobKind.LostPostman));
            Assert.AreEqual(1, reed.Character.Finds.BadLuck.Misses(Counter.Mob(ItemKind.ReturnedPost)));
            CollectionAssert.AreEqual(new[] { LetterPlace.HandedIn }, mine);
            CollectionAssert.AreEqual(new[] { LetterPlace.HandedIn }, theirs);
            Assert.IsEmpty(reed.Guest.LostLetters);
            Assert.IsEmpty(host.LostLetters);
            Assert.AreEqual(MobAct.Bows, friend.Guest.Mobs[id].Act);

            Move(reed, lies.Door.X - 5);
            Play(0.5);
            Move(reed, lies.Door.X + 1);
            Play(0.3);
            Assert.IsTrue(Mobs.Has(id));
            Play(0.7);
            Assert.IsFalse(Mobs.Has(id));
            CollectionAssert.AreEqual(new[] { MobEnd.Thanked }, gone);
            Assert.AreEqual((1, 1), (got.Count, handedIn.Count));
        }

        [Test]
        public void ThePostmansGiftIsForAllWithinTwentyBlocksOfTheDoorAndForGhosts()
        {
            Pc reed = Joined(1), ghost = Joined(2), near = Joined(3), far = Joined(4);
            int id = Carried(reed);
            float door = LetterOf(id).Value.Door.X + 1;
            Move(ghost, door - 3);
            Move(near, door - 19.9f);
            Move(far, door - 21);
            Play(0.1);
            host.Hurt(2, 100, HurtFrom.Mob);
            Play(0.1);
            Assert.AreEqual(LifeState.Ghost, Life(2).State);
            Assert.AreEqual(LetterPlace.Carried, LetterOf(id).Value.Is, "only the carrier's fall counts");
            List<LetterPlace> heard = EndsOf(far);
            Move(reed, door);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { 4, 4, 4, 0 }, new[] { reed, ghost, near, far }.Select(pc => pc.Character.Bag.CountOf(ItemKind.Stamp)));
            CollectionAssert.AreEqual(new[] { LetterPlace.HandedIn }, heard);
        }

        [Test]
        public void WhoeverComesAtTheLastMomentHearsWhatThePostmansGiftIsFor()
        {
            Pc reed = Joined(1), friend = Joined(2, 60.5f);
            int id = Carried(reed);
            Assert.IsEmpty(friend.Guest.LostLetters);
            List<LetterPlace> heard = EndsOf(friend);
            float door = LetterOf(id).Value.Door.X + 1;
            Move(reed, door);
            Move(friend, door - 5);
            Play(0.3);
            Assert.AreEqual(4, friend.Character.Bag.CountOf(ItemKind.Stamp));
            CollectionAssert.AreEqual(new[] { LetterPlace.HandedIn }, heard);
        }

        [Test]
        public void ThePostmansGiftIsOwedToAFullBag()
        {
            Pc reed = Joined(1);
            int id = Carried(reed);
            Bag bag = host.WhoIs(1).Bag;
            while (bag.Add(new Stack(ItemKind.StrayHand, 1)).IsNothing)
            {
            }
            Move(reed, LetterOf(id).Value.Door.X + 1);
            PlayATick();
            Assert.AreEqual((0, 4), (host.WhoIs(1).Bag.CountOf(ItemKind.Stamp),
                host.WhoIs(1).Owed.Things.Where(one => one.Kind == ItemKind.Stamp).Sum(one => one.Count)));
        }

        // ---- Who may take it

        [Test]
        public void OnlyOneTakesThePostmansLetterAndOnlyFromBesideIt()
        {
            Pc reed = Joined(1), friend = Joined(2);
            int id = LosesALetter();
            float x = LetterOf(id).Value.At.X + 0.5f;
            Move(reed, x - 2.05f);
            Play(0.1);
            Assert.IsNull(reed.Guest.LetterToTake(reed.Body));
            Assert.AreEqual(Refusal.TooFar, reed.Guest.TakeLetter(id, reed.Body));
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.TakeLetter(id + 1, reed.Body));
            Move(reed, x - 1.95f);
            Move(friend, x);
            Play(0.1);
            var refused = new List<Refusal>();
            reed.Guest.HostRefused += refused.Add;
            friend.Guest.HostRefused += refused.Add;
            Assert.AreEqual(Refusal.None, reed.Guest.TakeLetter(id, reed.Body));
            Assert.AreEqual(Refusal.None, friend.Guest.TakeLetter(id, friend.Body));
            Play(0.3);
            CollectionAssert.AreEqual(new[] { Refusal.NothingThere }, refused);
            Assert.AreEqual(1, new[] { 1, 2 }.Count(host.CarriesLetter));
            Assert.AreEqual(Refusal.NothingThere, friend.Guest.TakeLetter(id, friend.Body));

            // Another one of his kind: nobody carries two.
            Pc carrier = host.CarriesLetter(1) ? reed : friend, other = carrier == reed ? friend : reed;
            int second = LosesALetter();
            Move(carrier, LetterOf(second).Value.At.X + 0.5f);
            Play(0.1);
            Assert.IsNull(carrier.Guest.LetterToTake(carrier.Body));
            Assert.AreEqual(Refusal.None, carrier.Guest.TakeLetter(second, carrier.Body));
            Play(0.3);
            Assert.AreEqual(Refusal.NotNeeded, refused.Last());
            Takes(other, second);
        }

        [Test]
        public void ThePostmansLetterIsNotForAGhostOrAForgedRequest()
        {
            Pc reed = Joined(1), friend = Joined(2);
            int id = LosesALetter();
            Move(reed, LetterOf(id).Value.At.X + 0.5f);
            Play(0.1);
            Assert.AreEqual(Refusal.None, reed.Guest.TakeLetter(id, reed.Body));
            byte[] good = reed.ToHost.Sent.Last();
            Assert.AreEqual(TakeLetterRequest, good[0]);
            reed.ToHost.Cut();
            for (int n = 0; n < good.Length; n++)
                host.Hear(1, good.Take(n).ToArray());
            host.Hear(1, good.Append((byte)0).ToArray());
            // They say that they stand there, and the Host sees them far away.
            Move(reed, 140);
            Play(4);
            host.Hear(1, good);
            Assert.AreEqual(LetterPlace.Lies, LetterOf(id).Value.Is);

            // Now they are where they say, and that is too far away.
            var far = (byte[])good.Clone();
            BitConverter.GetBytes(BitConverter.ToInt32(good, 3) + 1).CopyTo(far, 3);
            BitConverter.GetBytes(140f).CopyTo(far, 7);
            host.Hear(1, far);
            Assert.AreEqual(LetterPlace.Lies, LetterOf(id).Value.Is);

            Move(friend, LetterOf(id).Value.At.X + 0.5f);
            Play(0.1);
            host.Hurt(2, 100, HurtFrom.Mob);
            Assert.AreEqual(Refusal.None, friend.Guest.TakeLetter(id, friend.Body), "their PC has not heard of it yet");
            Play(0.3);
            Assert.AreEqual(LifeState.Ghost, Life(2).State);
            Assert.IsNull(friend.Guest.LetterToTake(friend.Body));
            Assert.AreEqual(LetterPlace.Lies, LetterOf(id).Value.Is);
        }

        [Test]
        public void AMessageOfThePostmansLetterIsWholeOrNothing()
        {
            Pc reed = Joined(1);
            int id = LosesALetter();
            byte[] good = reed.ToGuest.Sent.Last(message => message[0] == LostLetterMessage);
            LostLetter before = reed.Guest.LostLetters[id];
            var bad = (byte[])good.Clone();
            bad[1 + 4] = (byte)LetterPlace.Lost;
            List<LetterPlace> ends = EndsOf(reed);
            for (int n = 0; n < good.Length; n++)
                reed.Guest.Hear(bad.Take(n).ToArray());
            reed.Guest.Hear(bad.Append((byte)0).ToArray());
            bad[1 + 4] = 4;
            reed.Guest.Hear(bad);
            Assert.IsEmpty(ends);
            Assert.AreEqual(before, reed.Guest.LostLetters[id]);
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3 }, Enum.GetValues(typeof(LetterPlace)).Cast<LetterPlace>().Select(one => (int)one));
            Assert.AreEqual((4, 26, 27), ((int)MobEnd.Thanked, (int)MobAct.Follows, (int)MobAct.Bows));
        }

        // ---- While it is carried

        [Test]
        public void ThePostmanFollowsWhoeverCarriesHisLetterAndComesNoNearerThanTwo()
        {
            Pc reed = Joined(1);
            int id = Carried(reed);
            Play(1);
            Assert.That(Mobs[id].X - reed.Body.X, Is.InRange(2f, 3.1f));
            float from = Mobs[id].X;
            Move(reed, 140);
            Play(1);
            Assert.That(from - Mobs[id].X, Is.InRange(7f, 8.1f));
            Assert.IsFalse(Mobs[id].FacesRight);
            Play(3);
            Assert.That(Mobs[id].X - 140, Is.InRange(2f, 3.1f));
            Assert.AreEqual(Ground + 0.9f, Mobs[id].Y, 0.01f);
            // Whoever comes to him does not drive him away.
            float stands = Mobs[id].X;
            Move(reed, stands + 0.5f);
            Play(1);
            Assert.AreEqual(stands, Mobs[id].X);
            Assert.AreEqual(100, Life(1).Health);
        }

        [Test]
        public void ThePostmanFollowsUpAStepAndDownAgain()
        {
            Pc reed = Joined(1);
            int id = Carried(reed);
            for (int x = 140; x < 150; x++)
                for (int y = Ground; y < Ground + 2; y++)
                    truth[new Spot(x, y)] = new Block(BlockKind.Stone);
            reed.Body = new Body(142.5f, Ground + 2.4f, 0.8f, 0.8f);
            host.See(1, reed.Body);
            Play(5);
            Assert.AreEqual(Ground + 2.9f, Mobs[id].Y, 0.01f);
            Assert.That(Mobs[id].X - 142.5f, Is.InRange(2f, 3.1f));
            Move(reed, 160.5f);
            Play(4);
            Assert.AreEqual(Ground + 0.9f, Mobs[id].Y, 0.01f);
            Assert.That(160.5f - Mobs[id].X, Is.InRange(2f, 3.1f));
        }

        [Test]
        public void WhateverIsSaidOfAFollowingPostmanHeAttacksNobody()
        {
            Pc reed = Joined(1);
            int id = Carried(reed);
            Mobs.Set(id, Mobs[id].Doing(MobAct.Warns, now, reed.Body.X, reed.Body.Y));
            PlayATick();
            Assert.AreEqual(MobAct.Follows, Mobs[id].Act);
            Move(reed, 140);
            Play(0.33);
            Assert.That(Mobs[id].X, Is.InRange(150f, 170f), "he is on his way");
            Mobs.Set(id, Mobs[id].At(130.5f, Ground + 0.9f, true));
            Play(3);
            Assert.That(140 - Mobs[id].X, Is.InRange(2f, 3.1f), "he goes on from where something put him");
            // The Host keeps him in a jar.
            Mobs.Set(id, Mobs[id].Doing(MobAct.InJar, now));
            Play(0.2);
            Assert.AreEqual(MobAct.InJar, Mobs[id].Act);
        }

        [Test]
        public void NothingThatFightsByItselfAttacksAPostmanWhoFollows([Values] bool withABox)
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.WalkingKettle, ItemKind.GrumpyBox));
            int id = Carried(reed);
            Move(reed, 160.5f);
            Fight(1.5);
            if (withABox)
                PutBox(reed, new Spot(162, Ground));
            else
                CallKettle(reed);
            Fight(3);
            Assert.AreEqual((70, MobAct.Follows), (Mobs[id].Health, Mobs[id].Act));

            // One blow of a player, and he is an enemy again.
            List<LetterPlace> ends = EndsOf(reed);
            Mobs.Set(id, Mobs[id].At(162.2f, Ground + 0.9f, false));
            Fight(0.1);
            Hit(reed, Swing(reed), HitTarget.Mob(id));
            Fight(0.3);
            CollectionAssert.AreEqual(new[] { LetterPlace.Lost }, ends);
            int health = Mobs[id].Health;
            Assert.Less(health, 70);
            Mobs.Set(id, Mobs[id].At(164, Ground + 0.9f, false).With(70));
            Fight(3);
            Assert.IsTrue(!Mobs.Has(id) || Mobs[id].Health < 70);
        }

        [Test]
        public void APinThatHitsAPostmanWhoFollowsDoesNotEndThePeace()
        {
            Pc reed = Joined(1);
            int id = Carried(reed);
            (int thread, _) = TrapCellar();
            List<LetterPlace> ends = EndsOf(reed);
            Move(reed, 157);
            Mobs.Set(id, Mobs[id].At(155.5f, Ground + 0.9f, false));
            Assert.IsTrue(harbour.Traps.Cross(thread, now, null));
            Play(4);
            Assert.Less(Mobs[id].Health, 70, "it hit him");
            Assert.AreEqual((MobAct.Follows, true), (Mobs[id].Act, host.CarriesLetter(1)));
            Assert.IsEmpty(ends);
        }

        [Test]
        public void WhoeverStrikesThePostmanGetsNoOtherLetterFromHim()
        {
            Pc reed = Joined(1), friend = Joined(2, 160.5f, Armed());
            int id = Carried(reed);
            List<LetterPlace> ends = EndsOf(reed);
            Move(reed, 160);
            Mobs.Set(id, Mobs[id].At(162, Ground + 0.9f, false));
            Fight(0.05);
            Hit(friend, Swing(friend), HitTarget.Mob(id));
            Fight(0.3);
            CollectionAssert.AreEqual(new[] { LetterPlace.Lost }, ends);
            Assert.AreEqual(MobAct.Goes, Mobs[id].Act);
            Assert.IsFalse(host.CarriesLetter(1));
            LosesALetter(id);
            Assert.IsNull(LetterOf(id));
            host.MobBeaten(id, new[] { 2 }, Highest, player => 0);
            Play(0.3);
            Assert.AreEqual(3, friend.Character.Bag.CountOf(ItemKind.Stamp), "as usual");
        }

        [TestCase("falls")]
        [TestCase("leaves")]
        [TestCase("time")]
        [TestCase("dug")]
        [TestCase("built")]
        [TestCase("object")]
        public void EveryWayToLoseThePostmansLetterGivesItBackToHim(string why)
        {
            Pc reed = Joined(1), friend = Joined(2);
            int id = Carried(reed);
            Spot door = LetterOf(id).Value.Door;
            List<LetterPlace> ends = EndsOf(friend);
            Play(0.2);
            switch (why)
            {
                case "falls":
                    host.Hurt(1, 100, HurtFrom.Mob);
                    break;
                case "leaves":
                    Leave(reed);
                    break;
                case "time":
                    Play(LetterOf(id).Value.Until - now - 0.1);
                    Assert.IsEmpty(ends);
                    break;
                case "dug":
                    truth[new Spot(door.X + 1, door.Y - 1)] = default;
                    break;
                case "built":
                    truth[new Spot(door.X, door.Y + 2)] = new Block(BlockKind.Timber);
                    break;
                case "object":
                    Stands(ObjectKind.Chest, door.X);
                    break;
            }
            Play(0.4);
            CollectionAssert.AreEqual(new[] { LetterPlace.Lost }, ends);
            Assert.IsEmpty(friend.Guest.LostLetters);
            Assert.IsFalse(host.CarriesLetter(1));
            Assert.AreEqual(MobAct.Goes, friend.Guest.Mobs[id].Act);
            Assert.AreEqual(0, friend.Character.Bag.CountOf(ItemKind.Stamp));
            LosesALetter(id);
            Assert.AreEqual(LetterPlace.Lies, LetterOf(id)?.Is, "he may lose another");
        }

        [Test]
        public void WhoeverGetsTheNumberOfThePostmansCarrierHasNoLetter()
        {
            Pc reed = Joined(1), friend = Joined(2);
            int id = Carried(reed);
            List<LetterPlace> ends = EndsOf(friend);
            Leave(reed);
            JoinedHere(1, 160.5f, With());
            Assert.IsFalse(host.CarriesLetter(1));
            Play(0.3);
            CollectionAssert.AreEqual(new[] { LetterPlace.Lost }, ends);
            Assert.AreEqual(MobAct.Goes, Mobs[id].Act);
        }

        [Test]
        public void ABatterWhoLeftBeforeThePostmansLetterArrivedHasHitNobodyAndNorHasTheNext()
        {
            Pc reed = Joined(1, 160.5f, Armed()), friend = Joined(2);
            int id = ThrowLetters();
            BatLetter(reed, id);
            Play(0.12);
            Assert.AreEqual(1, friend.ToGuest.Sent.Count(message => message[0] == 142), "it is on its way back");
            Leave(reed);
            JoinedHere(1, 160.5f, With());
            Play(1);
            Assert.AreEqual(70, Mobs[id].Health);
            host.MobBeaten(id, host.TakingPart.Of(id, now), Highest, player => 0);
            Assert.AreEqual(0, host.WhoIs(1).Bag.CountOf(ItemKind.Stamp));
        }

        // ---- While it lies there

        [Test]
        public void ThePostmansLetterLiesTwentySecondsAndHeLosesThreeAtTheMost()
        {
            Pc reed = Joined(1);
            List<LetterPlace> ends = EndsOf(reed);
            int id = LosesALetter();
            double until = LetterOf(id).Value.Until;
            // Another throw while it lies there leaves none.
            LosesALetter(id);
            Assert.AreEqual(until, LetterOf(id).Value.Until);
            Play(until - now - 0.1);
            Assert.IsNotNull(LetterOf(id));
            Play(0.4);
            CollectionAssert.AreEqual(new[] { LetterPlace.Lost }, ends);
            for (int more = 2; more <= 4; more++)
            {
                double before = now;
                LosesALetter(id);
                Assert.AreEqual(more <= 3, LetterOf(id) != null, $"letter {more}");
                if (more <= 3)
                    Assert.That(LetterOf(id).Value.Until - before, Is.InRange(20.5, 22.4));
                Play(20.5);
            }
            Assert.AreEqual(3, ends.Count);
        }

        [Test]
        public void ThePostmansLetterFallsWithTheGroundAndIsLostUnderABlock()
        {
            Pc reed = Joined(1);
            int id = LosesALetter();
            LostLetter letter = LetterOf(id).Value;
            truth[new Spot(letter.At.X, Ground - 1)] = default;
            Play(0.3);
            Assert.AreEqual(new Spot(letter.At.X, Ground - 1), reed.Guest.LostLetters[id].At);
            Assert.AreEqual((letter.Door, letter.Until), (reed.Guest.LostLetters[id].Door, reed.Guest.LostLetters[id].Until));
            truth[new Spot(letter.At.X, Ground - 1)] = new Block(BlockKind.Stone);
            Play(0.3);
            Assert.IsEmpty(reed.Guest.LostLetters);
        }

        [Test]
        public void ThePostmanLosesNoLetterWithoutAPlaceForItsDoor()
        {
            Pc reed = Joined(1);
            // Walls higher than he jumps, too near for a door between them.
            foreach (int x in new[] { 157, 178 })
                for (int y = Ground; y < Ground + 30; y++)
                    truth[new Spot(x, y)] = new Block(BlockKind.Stone);
            int id = LosesALetter();
            Assert.IsNull(LetterOf(id));
            for (int y = Ground; y < Ground + 30; y++)
                truth[new Spot(178, y)] = default;
            for (int i = 1; i <= 3; i++)
            {
                LosesALetter(id);
                Assert.IsNotNull(LetterOf(id), $"the ones that he did not lose do not count: {i}");
                Play(20.5);
            }
        }

        [Test]
        public void ThePostmansLetterIsLostWithItsDoorAlsoBeforeSomebodyTakesIt()
        {
            Pc reed = Joined(1);
            int id = LosesALetter();
            List<LetterPlace> ends = EndsOf(reed);
            truth[new Spot(LetterOf(id).Value.Door.X, Ground - 1)] = default;
            Play(0.3);
            CollectionAssert.AreEqual(new[] { LetterPlace.Lost }, ends);
        }

        [Test]
        public void ThePostmansDoorKeepsOffTheStallsPlotInTheWorldToo()
        {
            host = new WorldHost(harbour, stallPlot: new Area(175, Ground - 1, 30, 15));
            Joined(1);
            int id = LosesALetter();
            Assert.Less(LetterOf(id).Value.Door.X, 160);
        }

        [Test]
        public void AThrowThatEndsWhileThePostmanBowsLeavesNoLetter()
        {
            Pc reed = Joined(1);
            int id = Carried(reed);
            List<LetterPlace> ends = EndsOf(reed);
            Mobs.Set(id, Mobs[id].Doing(MobAct.Strikes, now, 160.5f, Ground + 0.9f));
            Play(0.8);
            Move(reed, LetterOf(id).Value.Door.X + 1);
            Play(1.2);
            Assert.AreEqual(MobAct.Bows, Mobs[id].Act);
            Assert.IsEmpty(host.LostLetters);
            Play(1);
            CollectionAssert.AreEqual(new[] { LetterPlace.HandedIn }, ends);
        }

        // ---- When he is gone

        [Test]
        public void ThePostmansLetterOutlivesHimOnlyWhileItIsCarried()
        {
            Pc reed = Joined(1), friend = Joined(2);
            List<LetterPlace> ends = EndsOf(friend);
            int id = LosesALetter();
            host.MobTakenAway(id);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { LetterPlace.Lost }, ends);

            id = Carried(reed);
            LostLetter carried = LetterOf(id).Value;
            var gone = new List<MobEnd>();
            friend.Guest.MobGone += (mob, last, how) => gone.Add(how);
            host.MobTakenAway(id);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { MobEnd.TakenAway }, gone);
            Pc late = Joined(3, 172.5f);
            foreach (Pc pc in new[] { reed, friend, late })
                Assert.AreEqual(carried, pc.Guest.LostLetters[id], $"player {pc.Player}");
            var follows = new List<int>();
            late.Guest.PostmanFollows += follows.Add;
            Move(reed, carried.Door.X + 1);
            Play(0.3);
            Assert.AreEqual((4, 4), (reed.Character.Bag.CountOf(ItemKind.Stamp), late.Character.Bag.CountOf(ItemKind.Stamp)));
            CollectionAssert.AreEqual(new[] { LetterPlace.Lost, LetterPlace.HandedIn }, ends);
            Assert.IsEmpty(follows);
            Move(reed, carried.Door.X - 5);
            Play(0.2);
            Move(reed, carried.Door.X + 1);
            Play(2);
            Assert.AreEqual(4, reed.Character.Bag.CountOf(ItemKind.Stamp));
            Pc last = Joined(4, 172.5f);
            Assert.IsFalse(last.ToGuest.Sent.Any(message => message[0] == LostLetterMessage), "it is over");
        }

        [Test]
        public void ABeatenPostmansCarriedLetterIsLost()
        {
            Pc reed = Joined(1);
            int id = Carried(reed);
            List<LetterPlace> ends = EndsOf(reed);
            host.MobBeaten(id, new int[0], Highest, player => 0);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { LetterPlace.Lost }, ends);
            Assert.IsEmpty(host.LostLetters);
        }

        [TestCase(true, 24, 1)]
        [TestCase(true, 23, 0)]
        [TestCase(false, 24, 0)]
        [TestCase(false, 49, 1)]
        public void ThePostmansGiftHasTheOddsOfTheHourOfTheThrow(bool atNight, int misses, int bags)
        {
            harbour.Bosses.IsBeaten(Hush.Number);
            host = new WorldHost(harbour, stallPlot: new Area(60, Ground - 1, 30, 15));
            Pc reed = Joined(1);
            if (atNight)
            {
                harbour.Clock.Passes(WorldClock.DayLasts + WorldClock.BrightLasts - harbour.Clock.Time);
                Play(0.1);
            }
            Assert.AreEqual(atNight, host.IsNightRunning);
            for (int i = 0; i < misses; i++)
                host.WhoIs(1).Finds.BadLuck.Happens(Odds.OfSpecial(Rarity.PastMidnight), Counter.Mob(ItemKind.ReturnedPost), Highest, 0);
            int id = Carried(reed);
            if (atNight)
            {
                harbour.Clock.Passes(2 * WorldClock.DayLasts - harbour.Clock.Time);
                Play(0.1);
                Assert.IsFalse(host.IsNightRunning);
                host.MobTakenAway(id);
            }
            Move(reed, LetterOf(id).Value.Door.X + 1);
            Play(0.3);
            Assert.AreEqual((4, bags), (reed.Character.Bag.CountOf(ItemKind.Stamp), reed.Character.Bag.CountOf(ItemKind.ReturnedPost)));
            Assert.AreEqual(bags == 1 ? 0 : misses + 1, reed.Character.Finds.BadLuck.Misses(Counter.Mob(ItemKind.ReturnedPost)));
        }

        // ---- What friends see, and the bow

        [Test]
        public void OnlyFriendsAreToldNotToHitThePostmanAndOnceEach()
        {
            Pc reed = Joined(1), friend = Joined(2);
            var told = new List<int>();
            reed.Guest.PostmanFollows += mob => told.Add(1);
            friend.Guest.PostmanFollows += mob => told.Add(2);
            int id = Carried(reed);
            Move(reed, 160.5f);
            Play(2);
            // What somebody said by mistake does not tell them again.
            Mobs.Set(id, Mobs[id].Doing(MobAct.Warns, now));
            Play(0.5);
            CollectionAssert.AreEqual(new[] { 2 }, told);
            Pc late = Connect(3);
            late.Guest.PostmanFollows += mob => told.Add(3);
            late.Guest.Join();
            Play(3);
            CollectionAssert.AreEqual(new[] { 2, 3 }, told);
            host.Hurt(1, 100, HurtFrom.Mob);
            Play(0.5);
            LosesALetter(id);
            Takes(friend, id);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { 1, 3 }, told.Skip(2).OrderBy(player => player));
        }

        [Test]
        public void ABowingPostmanCannotBeHitHeldOrBurnt()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PocketCandle)), friend = Joined(2);
            int id = LosesALetter();
            Move(reed, 168.5f);
            Fight(0.1);
            SetsAlight(reed, HitTarget.Mob(id));
            Fight(0.3);
            Assert.IsTrue(Mobs[id].Lasting.Burns(now));
            Takes(reed, id);
            Mobs.Set(id, Mobs[id].With(1));
            LostLetter letter = LetterOf(id).Value;
            var ends = new List<MobEnd>();
            friend.Guest.MobGone += (mob, last, how) => ends.Add(how);
            Move(reed, letter.Door.X + 1);
            Mobs.Set(id, Mobs[id].At(letter.Door.X + 2.5f, Ground + 0.9f, false));
            Fight(0.1);
            Assert.AreEqual(MobAct.Bows, Mobs[id].Act);
            Mobs.Set(id, Mobs[id].Doing(MobAct.Goes, now));
            PlayATick();
            Assert.AreEqual(MobAct.Bows, Mobs[id].Act);
            Hit(reed, Swing(reed), HitTarget.Mob(id));
            var refused = new List<Refusal>();
            reed.Guest.HostRefused += refused.Add;
            reed.Guest.Hold(ThreadEnd.OnMob(id), reed.Body);
            Fight(0.6);
            Assert.AreEqual((1, MobAct.Bows), (Mobs[id].Health, Mobs[id].Act));
            CollectionAssert.AreEqual(new[] { Refusal.NothingThere }, refused);
            Fight(1.2);
            CollectionAssert.AreEqual(new[] { MobEnd.Thanked }, ends);
            Assert.AreEqual(4, reed.Character.Bag.CountOf(ItemKind.Stamp), "one gift, and no drops");
        }
    }
}
