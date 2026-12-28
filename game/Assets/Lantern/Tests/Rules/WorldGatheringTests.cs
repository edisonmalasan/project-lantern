using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Felling, picking, breaking, searching, and chests with everybody's own contents (#83).
    public sealed partial class WorldMessagesTests
    {
        private const byte AsksGather = 47, AsksOpenChest = 48, AsksWholeChest = 10, TellsObjects = 70, TellsDone = 71, TellsTaken = 119, TellsFoundChest = 120, TellsFound = 121;

        private Spot Stands(ObjectKind kind, int x, int height = 1)
        {
            var spot = new Spot(x, Ground);
            objects.Put(new WorldObject(kind, spot, height));
            return spot;
        }

        // Their file from before they came in: what they have since then is what the Host kept.
        private static SavedCharacter AsTheyWere(Pc pc) => new SavedCharacter(pc.Character.Id, "Reed", Bag.ToStartWith());

        private static Spot Above(Spot spot, int by) => new Spot(spot.X, spot.Y + by);

        // All of this kind that lies loose or that players have.
        private int InAll(ItemKind kind) => loose.Ids.Where(id => loose[id].Kind == kind).Sum(id => loose[id].Count) + pcs.Sum(pc => Owns(pc, kind));

        private int Owns(Pc pc, ItemKind kind) => HostsBag(pc).CountOf(kind)
            + host.WhoIs(pc.Player).Owed.Things.Where(stack => stack.Kind == kind).Sum(stack => stack.Count);

        // As an honest PC would write it, but with whatever numbers. The stay is that of its last request.
        private void HostHears(Pc pc, int number, Spot spot, ObjectKind kind, float? x = null)
        {
            byte[] stay = pc.ToHost.Sent.Last(message => message[0] >= 3);
            host.Hear(pc.Player, new[] { AsksGather, stay[1], stay[2] }.Concat(BitConverter.GetBytes(number))
                .Concat(BitConverter.GetBytes(x ?? pc.Body.X)).Concat(BitConverter.GetBytes(pc.Body.Y))
                .Concat(BitConverter.GetBytes((ushort)spot.X)).Concat(BitConverter.GetBytes((ushort)spot.Y)).Append((byte)kind).ToArray());
        }

        private static Refusal AnswerTo(Pc pc) => (Refusal)pc.ToGuest.Sent.Last(message => message[0] == TellsDone)[5];

        private SavedWorld SavedAndOpened()
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(harbour, new DateTime(2026, 12, 25, 20, 0, 0, DateTimeKind.Utc));
            return new Saves(new PretendDisk(new Dictionary<string, byte[]>(disk.Files))).OpenWorld(harbour.Id).It;
        }

        // ---- What is used up

        [Test]
        public void ATreeComesDownFromTheCutUpwards([Values(0, 2, 4)] int cut)
        {
            Spot foot = Stands(ObjectKind.Tree, 162, 5);
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            Assert.AreEqual(Refusal.None, reed.Guest.Gather(Above(foot, cut), reed.Body));
            Assert.AreEqual(cut == 0 ? (int?)null : cut, reed.Guest.Objects[foot]?.Height, "at once");
            Assert.AreEqual(5, friend.Guest.Objects[foot].Height);
            Play(0.5);

            Assert.AreEqual(cut == 0 ? (int?)null : cut, objects[foot]?.Height);
            int lies = loose.Ids.Single(id => loose[id].Kind == ItemKind.Timber);
            Assert.AreEqual((new Stack(ItemKind.Timber, 5 - cut), Above(foot, cut)), (loose[lies], loose.At(lies)));
            AssertTheSame(reed);
            AssertTheSame(friend);
        }

        [TestCase(0, 99, 0, 1)]
        [TestCase(0, 100, 0, 0)]
        [TestCase(0, 100, 1, 1)]
        [TestCase(1, 0, 0, 0)]
        public void AChestnutForTheConkerRollsOnlyOnceAtTheFoot(int cut, int draw, int luck, int expected)
        {
            Spot foot = Stands(ObjectKind.Tree, 162, 5);
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            int draws = 0;
            host.Rolls = new Rolls(n => { Assert.AreEqual(500, n); draws++; return draw; });
            host.Luck = player => player == 1 ? luck : 0;
            Assert.AreEqual(Refusal.None, reed.Guest.Gather(Above(foot, cut), reed.Body));
            Play(0.5);
            Assert.AreEqual(cut == 0 ? 1 : 0, draws);
            Assert.AreEqual(expected, InAll(ItemKind.Chestnut));
            Assert.AreEqual(5 - cut, InAll(ItemKind.Timber));
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        // The sheet's own example: a fir of 8, at its foot and at its fourth Spot.
        [TestCase(0, 8, true)]
        [TestCase(3, 5, false)]
        public void AFirGivesItsConesOnlyWhenItIsFelledAtItsFoot(int cut, int timber, bool hasCones)
        {
            Spot foot = Stands(ObjectKind.Fir, 162, 8);
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            Assert.AreEqual(Refusal.None, reed.Guest.Gather(Above(foot, cut), reed.Body));
            Play(1);
            Assert.AreEqual(timber, InAll(ItemKind.Timber));
            Assert.That(InAll(ItemKind.FirCone), hasCones ? Is.InRange(1, 2) : Is.Zero);
            AssertTheSame(reed);
            AssertTheSame(friend);
        }

        [Test]
        public void TwoWhoCutTheSameTreeGetItOnce([Values(1, 3)] int friends)
        {
            Spot foot = Stands(ObjectKind.Tree, 162, 5);
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            Assert.AreEqual(Refusal.None, friend.Guest.Gather(Above(foot, friends), friend.Body));
            Assert.AreEqual(Refusal.None, reed.Guest.Gather(Above(foot, 1), reed.Body));
            Play(1);
            Assert.AreEqual(1, objects[foot].Height);
            Assert.AreEqual(4, InAll(ItemKind.Timber));
            AssertTheSame(reed);
            AssertTheSame(friend);
        }

        [Test]
        public void ATreeOverTheEdgeOfAChunkFallsForEverybody()
        {
            var foot = new Spot(162, 158);
            truth[Above(foot, -1)] = new Block(BlockKind.Stone);
            objects.Put(new WorldObject(ObjectKind.Tree, foot, 5));
            Assert.AreNotEqual(Chunk.Of(foot), Chunk.Of(Above(foot, 3)));
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            reed.Body = new Body(160.5f, 159.4f, 0.8f, 0.8f);
            host.See(1, reed.Body);
            Assert.AreEqual(Refusal.None, reed.Guest.Gather(Above(foot, 3), reed.Body));
            Assert.AreEqual(3, reed.Guest.Objects[foot].Height);
            Play(1);
            Assert.AreEqual(3, objects[foot].Height);
            AssertTheSame(reed);
            AssertTheSame(friend);
        }

        [Test]
        public void WhatHeldUpRubbleLetsItDownForEverybody([Values(ObjectKind.Pot, ObjectKind.Tree)] ObjectKind kind)
        {
            Spot foot = Stands(kind, 162, kind == ObjectKind.Tree ? 3 : 1);
            int top = objects[foot].Height;
            Pile(162, Ground + top, 2);
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            // Of the tree the lower two Spots stay, and it lies on those.
            int stays = kind == ObjectKind.Tree ? 2 : 0;
            Assert.AreEqual(Refusal.None, reed.Guest.Gather(Above(foot, stays), reed.Body));
            Play(3);
            foreach (Pc pc in new[] { reed, friend })
            {
                Assert.AreEqual($"{Ground + stays} {Ground + stays + 1}", RubbleIn(pc.Guest.World, 162));
                Assert.AreEqual(stays, pc.Guest.Objects[foot]?.Height ?? 0);
                AssertTheSame(pc);
            }
        }

        [Test]
        public void WhatIsPickedLiesThereOnce([Values(ObjectKind.Lampcap, ObjectKind.Glowbud, ObjectKind.FrostMint, ObjectKind.Saltwort)] ObjectKind plant)
        {
            Spot spot = Stands(plant, 162);
            var gives = (ItemKind)Enum.Parse(typeof(ItemKind), plant.ToString());
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            Assert.AreEqual(Refusal.None, reed.Guest.Gather(spot, reed.Body));
            Assert.AreEqual(Refusal.None, friend.Guest.Gather(spot, friend.Body));
            Assert.IsNull(reed.Guest.Objects[spot]);
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.Gather(spot, reed.Body));
            Play(1);
            Assert.AreEqual(1, InAll(gives));
            Assert.IsNull(objects[spot]);
            AssertTheSame(reed);
            AssertTheSame(friend);
        }

        [Test]
        public void TheHostsOwnPlayerFellsAndSearchesToo()
        {
            Spot foot = Stands(ObjectKind.Tree, 162, 3), heap = Stands(ObjectKind.ScrapHeap, 164);
            Pc wick = JoinedHere(2, 163.5f, With()), reed = Joined(1);
            int told = 0;
            wick.Guest.Found += (spot, loot) => told++;
            Assert.AreEqual(Refusal.None, wick.Guest.Gather(Above(foot, 1), wick.Body));
            Assert.AreEqual(Refusal.None, wick.Guest.Gather(heap, wick.Body));
            Assert.AreEqual(1, objects[foot].Height, "at once and for good");
            Assert.AreEqual(Refusal.TakenAlready, wick.Guest.Gather(heap, wick.Body));
            Assert.AreEqual((1, 4), (told, HostsBag(wick).CountOf(ItemKind.Scrap)));
            Play(1);
            AssertTheSame(reed);
        }

        // ---- A guess that was wrong

        [Test]
        public void WhatTheHostRefusesStandsThereAgain()
        {
            Spot foot = Stands(ObjectKind.Tree, 190, 4), near = Stands(ObjectKind.Tree, 162, 4);
            Pc reed = Joined(1);
            var there = new Body(189.5f, Ground + 0.4f, 0.8f, 0.8f);
            Assert.AreEqual(Refusal.None, reed.Guest.Gather(foot, there));
            Assert.AreEqual(Refusal.None, reed.Guest.Gather(Above(near, 1), reed.Body));
            Assert.IsNull(reed.Guest.Objects[foot]);
            Play(1);
            Assert.AreEqual(4, reed.Guest.Objects[foot].Height);
            Assert.AreEqual((4, 1), (objects[foot].Height, objects[near].Height));
            AssertTheSame(reed);
        }

        [Test]
        public void OtherNewsDoesNotBringBackWhatIsStillAskedFor()
        {
            Spot cap = Stands(ObjectKind.Lampcap, 161), foot = Stands(ObjectKind.Tree, 162, 4);
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            reed.ToHost.StandStillUntil(now + 1);
            reed.Guest.Gather(cap, reed.Body);
            reed.Guest.Gather(Above(foot, 2), reed.Body);
            var lamp = new Spot(164, Ground);
            friend.Guest.PutObject(2, lamp, friend.Body, Nobody);
            Play(0.6);
            Assert.IsNotNull(reed.Guest.Objects[lamp], "the news is there");
            Assert.IsNotNull(objects[cap], "and the Host has not heard yet");
            Assert.IsNull(reed.Guest.Objects[cap]);
            Assert.AreEqual(2, reed.Guest.Objects[foot].Height);
            // The ground itself comes again.
            reed.Guest.Hear(ChunkMessage(Chunk.Of(cap)));
            Assert.IsNull(reed.Guest.Objects[cap]);
            Assert.AreEqual(2, reed.Guest.Objects[foot].Height);
            Play(1);
            AssertTheSame(reed);
            AssertTheSame(friend);
        }

        private byte[] ChunkMessage(Chunk chunk)
        {
            var sender = new ChunkSender(truth, objects);
            for (byte[] packed; (packed = sender.Next(new Body(160.5f, Ground + 0.4f, 0.8f, 0.8f), now += 1, out Chunk which)) != null;)
                if (which == chunk)
                    return new byte[] { 66 }.Concat(BitConverter.GetBytes((ushort)chunk.X)).Concat(BitConverter.GetBytes((ushort)chunk.Y)).Concat(packed).ToArray();
            throw new InvalidOperationException("It was not sent.");
        }

        [Test]
        public void ANoToOneLeavesTheOthersThatWait()
        {
            Spot cap = Stands(ObjectKind.Lampcap, 161), bud = Stands(ObjectKind.Glowbud, 162);
            Pc reed = Joined(1);
            objects.UseUp(cap, ObjectKind.Lampcap);
            reed.Guest.Gather(cap, reed.Body);
            Play(0.1);
            reed.Guest.Gather(bud, reed.Body);
            for (int i = 0; i < 100 && !reed.ToGuest.Sent.Any(message => message[0] == TellsDone); i++)
                PlayATick();
            // The first answer is on its way, the second not yet.
            for (int i = 0; i < 100 && reed.Guest.Objects[cap] == null; i++)
            {
                PlayATick();
                Assert.IsNull(reed.Guest.Objects[bud]);
            }
            Assert.AreEqual(ObjectKind.Lampcap, reed.Guest.Objects[cap].Kind, "as the Host said last");
            host.ObjectsChanged(Chunk.Of(cap));
            Play(1);
            AssertTheSame(reed);
        }

        // ---- What the Host refuses

        [Test]
        public void TheHostJudgesEveryWish()
        {
            Spot foot = Stands(ObjectKind.Tree, 162, 3), far = Stands(ObjectKind.Lampcap, 170), hook = Stands(ObjectKind.Hook, 159);
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            Assert.AreEqual(Refusal.TooFar, reed.Guest.Gather(far, reed.Body));
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.Gather(hook, reed.Body));
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.Gather(new Spot(161, Ground), reed.Body));
            Assert.AreEqual(Refusal.None, reed.Guest.Mark(1, true, reed.Body));
            Play(0.5);
            int number = 1000;

            void No(Refusal why, Spot spot, ObjectKind kind, float? x = null)
            {
                HostHears(reed, ++number, spot, kind, x);
                Assert.AreEqual(why, AnswerTo(reed), $"{kind} at {spot}");
            }
            No(Refusal.TooFar, far, ObjectKind.Lampcap);
            No(Refusal.TooFar, far, ObjectKind.Lampcap, 169.5f);
            No(Refusal.TooFar, foot, ObjectKind.Tree, float.NaN);
            No(Refusal.Changed, foot, ObjectKind.Pot);
            No(Refusal.NothingThere, hook, ObjectKind.Hook);
            No(Refusal.NothingThere, new Spot(161, Ground), ObjectKind.Tree);
            No(Refusal.NothingThere, new Spot(60000, 60000), ObjectKind.Tree);
            No(Refusal.Changed, foot, (ObjectKind)200);
            HostsBag(reed).TakeOff(WearPlace.Of(Tool.Axe), ItemKind.Axe);
            No(Refusal.PickTooWeak, foot, ObjectKind.Tree);
            Play(0.5);
            Assert.AreEqual(Refusal.PickTooWeak, reed.Guest.Gather(foot, reed.Body));
            HostsBag(reed).Wear(Enumerable.Range(1, Bag.Places - 1).Single(place => HostsBag(reed)[place].Kind == ItemKind.Axe), ItemKind.Axe);

            host.Hurt(1, 500, HurtFrom.NoArmourHelps);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            No(Refusal.TooFast, foot, ObjectKind.Tree);
            Assert.AreEqual(3, objects[foot].Height);
            Assert.IsEmpty(loose.Ids);
            Play(0.5);
            AssertTheSame(friend);
        }

        [Test]
        public void OnlyATreeNeedsAnAxe([Values(ObjectKind.Lampcap, ObjectKind.Glowbud, ObjectKind.Pot, ObjectKind.ScrapHeap, ObjectKind.OldBed,
            ObjectKind.FlatStone, ObjectKind.StreetLamp, ObjectKind.SpareFlame, ObjectKind.Tree)] ObjectKind kind)
        {
            Spot spot = Stands(kind, 162);
            Pc reed = Joined(1);
            Assert.IsTrue(HostsBag(reed).TakeOff(WearPlace.Of(Tool.Axe), ItemKind.Axe));
            reed.Guest.Mark(1, true, reed.Body);
            Play(0.5);
            Assert.AreEqual(0, reed.Character.Bag.PowerOf(Tool.Axe));
            Refusal says = kind == ObjectKind.Tree ? Refusal.PickTooWeak : Refusal.None;
            HostHears(reed, 1000, spot, kind);
            Assert.AreEqual(says, AnswerTo(reed));
            Spot another = Stands(kind, 160);
            host.ObjectsChanged(Chunk.Of(another));
            Play(0.5);
            Assert.AreEqual(says, reed.Guest.Gather(another, reed.Body));
        }

        [Test]
        public void NobodyFellsFasterThanTwoCanAndAnHonestPlayerIsNeverRefused()
        {
            Pc reed = Joined(1);
            for (int x = 157; x <= 164; x++)
                Stands(ObjectKind.Tree, x, 1);
            host.ObjectsChanged(Chunk.Of(new Spot(157, Ground)));
            host.ObjectsChanged(Chunk.Of(new Spot(164, Ground)));
            Play(2);
            for (int x = 157; x <= 159; x++)
            {
                Assert.AreEqual(Refusal.None, reed.Guest.Gather(new Spot(x, Ground), reed.Body));
                Play(Gather.SecondsToCut(1).Value);
            }
            Play(2);
            Assert.AreEqual(3, InAll(ItemKind.Timber));
            for (int x = 160; x <= 164; x++)
                HostHears(reed, 1000 + x, new Spot(x, Ground), ObjectKind.Tree);
            Assert.AreEqual(Refusal.TooFast, AnswerTo(reed));
            Assert.AreEqual(5, InAll(ItemKind.Timber), "two more, out of what was saved up");
        }

        // ---- Pots

        [Test]
        public void APotGivesToWhoeverBreaksItAndToEachFriendNearIt()
        {
            truth.LowestGround = Ground;
            truth.Fix(LandKind.SunkCity, new Area(0, 0, 320, 320));
            host.Rolls = Even(3);
            Pc reed = Joined(1, character: With()), friend = Joined(2, 163.5f, With()), far = Joined(3, 183.5f, With()), wick = JoinedHere(4, 158.5f, With());
            host.Hurt(2, 500, HurtFrom.NoArmourHelps);
            Pc[] all = { reed, friend, far, wick };
            var got = all.ToDictionary(pc => pc, pc => new List<Loot>());
            foreach (Pc pc in all)
                pc.Guest.Found += (spot, loot) =>
                {
                    Assert.AreEqual(new Spot(162, Ground), spot);
                    got[pc].Add(loot);
                };
            Bag before = Bag.ToStartWith();
            for (int i = 0; i < 40; i++)
            {
                Spot pot = Stands(ObjectKind.Pot, 162);
                host.ObjectsChanged(Chunk.Of(pot));
                Play(0.2);
                Assert.AreEqual(Refusal.None, reed.Guest.Gather(pot, reed.Body));
                Assert.IsNull(reed.Guest.Objects[pot]);
                Play(0.2);
                Assert.IsNull(objects[pot]);
            }
            Play(1);
            Assert.AreEqual((40, 40, 0, 40), (got[reed].Count, got[friend].Count, got[far].Count, got[wick].Count));
            Assert.AreEqual(0, got[friend].Sum(loot => loot.Light), "a Ghost gets oil");
            Assert.Greater(got[reed].Sum(loot => loot.Light), 0);
            CollectionAssert.AreNotEqual(got[reed].Select(loot => loot.Coins), got[wick].Select(loot => loot.Coins), "each has a roll of their own");
            foreach (Pc pc in all)
            {
                SavedCharacter who = host.WhoIs(pc.Player);
                Assert.AreEqual(got[pc].Sum(loot => loot.Coins), who.Coins);
                Assert.IsTrue(got[pc].All(loot => loot.Coins is 1 or 2), "stage 1");
                foreach (ItemKind kind in got[pc].SelectMany(loot => loot.Things).Select(stack => stack.Kind).Distinct())
                    Assert.AreEqual(before.CountOf(kind) + got[pc].SelectMany(loot => loot.Things).Where(stack => stack.Kind == kind).Sum(stack => stack.Count), Owns(pc, kind));
                AssertTheSameCharacter(pc);
            }
            foreach (Pc pc in new[] { reed, wick })
            {
                Assert.AreEqual(Vitals.MostLight, Life(pc.Player).Light);
                int light = Vitals.HealCosts;
                foreach (Loot loot in got[pc])
                {
                    Assert.IsTrue(light < Vitals.MostLight || loot.Light == 0, "oil once the lamp is full");
                    light = Math.Min(Vitals.MostLight, light + loot.Light);
                }
            }
        }

        // ---- What is there for each player once

        [Test]
        public void EverybodyTakesTheirsOnceAndItStaysForTheOthers(
            [Values(ObjectKind.ScrapHeap, ObjectKind.OldBed, ObjectKind.FlatStone, ObjectKind.StreetLamp)] ObjectKind kind)
        {
            Spot spot = Stands(kind, 162);
            Stack gives = Gather.Of(kind).Gives;
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            Assert.IsFalse(reed.Guest.HasTaken(spot));
            Assert.AreEqual(Refusal.None, reed.Guest.Gather(spot, reed.Body));
            Assert.AreEqual(Refusal.None, friend.Guest.Gather(spot, friend.Body));
            Assert.IsTrue(reed.Guest.HasTaken(spot), "it shows at once");
            Assert.AreEqual(Refusal.TakenAlready, reed.Guest.Gather(spot, reed.Body));
            Play(1);
            foreach (Pc pc in new[] { reed, friend })
            {
                Assert.AreEqual(gives.Count, Owns(pc, gives.Kind));
                Assert.IsTrue(pc.Guest.HasTaken(spot));
                Assert.AreEqual(kind, pc.Guest.Objects[spot].Kind);
                AssertTheSame(pc);
            }
            HostHears(reed, 1000, spot, kind);
            Assert.AreEqual(Refusal.TakenAlready, AnswerTo(reed));
            Assert.AreEqual(gives.Count, Owns(reed, gives.Kind));

            Leave(reed);
            Pc again = Joined(1, character: AsTheyWere(reed)), late = Joined(3, 160.5f);
            Assert.IsTrue(again.Guest.HasTaken(spot), "they hear of it when they come back");
            Assert.IsFalse(late.Guest.HasTaken(spot));
        }

        [Test]
        public void AStreetLampIsDugOutFirst()
        {
            var spot = new Spot(162, Ground - 1);
            objects.Put(new WorldObject(ObjectKind.StreetLamp, spot));
            Pc reed = Joined(1);
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.Gather(spot, reed.Body));
            reed.Guest.Dig(spot, reed.Body);
            Assert.AreEqual(Refusal.None, reed.Guest.Gather(spot, reed.Body));
            Play(1);
            Assert.AreEqual(1, Owns(reed, ItemKind.StreetLamp));
            AssertTheSame(reed);
        }

        [Test]
        public void AFullBagLosesNothing()
        {
            Spot heap = Stands(ObjectKind.ScrapHeap, 162);
            var bag = Bag.ToStartWith();
            for (int place = 1; place < Bag.Places; place++)
                bag.Put(place, new Stack(ItemKind.StrayHand, 99));
            Pc reed = Joined(1, character: new SavedCharacter(Guid.NewGuid(), "Reed", bag));
            reed.Guest.Gather(heap, reed.Body);
            Play(1);
            Assert.AreEqual((0, 4), (HostsBag(reed).CountOf(ItemKind.Scrap), Owns(reed, ItemKind.Scrap)));
            AssertTheSameCharacter(reed);
            Assert.AreEqual(Refusal.None, reed.Guest.Throw(5, 99, 0, 0, reed.Body));
            Play(1);
            Assert.AreEqual(4, HostsBag(reed).CountOf(ItemKind.Scrap));
            AssertTheSameCharacter(reed);
        }

        [Test]
        public void ASpareFlameGivesMoreHealthForGoodAndFillsIt()
        {
            Spot flame = Stands(ObjectKind.SpareFlame, 162);
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            host.Hurt(1, 30, HurtFrom.NoArmourHelps);
            Play(0.5);
            Assert.AreEqual(Refusal.None, reed.Guest.Gather(flame, reed.Body));
            Assert.AreEqual(Refusal.TakenAlready, reed.Guest.Gather(flame, reed.Body));
            Play(0.5);
            Assert.AreEqual((120, 120), (Life(1).Health, Life(1).Most));
            Assert.AreEqual((120, 120), (friend.Guest.Lives[1].Health, friend.Guest.Lives[1].Most));
            Assert.AreEqual((1, 100), (reed.Character.Finds.Flames, Life(2).Most));
            Assert.IsNotNull(objects[flame]);
            HostHears(reed, 1000, flame, ObjectKind.SpareFlame);
            Assert.AreEqual((Refusal.TakenAlready, 120), (AnswerTo(reed), Life(1).Most));
            Leave(reed);
            Assert.IsTrue(Joined(1, character: AsTheyWere(reed)).Guest.HasTaken(flame));
            Assert.AreEqual(Refusal.None, friend.Guest.Gather(flame, friend.Body));
            Play(0.5);
            Assert.AreEqual(120, Life(2).Most);
        }

        [Test]
        public void WhoeverHasTenFlamesLeavesTheNextOne()
        {
            Spot flame = Stands(ObjectKind.SpareFlame, 162);
            SavedCharacter full = With();
            for (int i = 0; i < Finds.MostFlames; i++)
                full.Finds.TakeFlame(new Guid(1, 2, 3, new byte[8]), new Spot(i, 1));
            Pc reed = Joined(1, character: full);
            Assert.IsFalse(reed.Guest.HasTaken(new Spot(1, 1)), "that was in another World");
            Assert.AreEqual(Refusal.HasEnough, reed.Guest.Gather(flame, reed.Body));
            reed.Guest.Mark(1, true, reed.Body);
            Play(0.5);
            HostHears(reed, 1000, flame, ObjectKind.SpareFlame);
            Assert.AreEqual((Refusal.HasEnough, 300), (AnswerTo(reed), Life(1).Most));
            Play(0.5);
            Assert.IsFalse(reed.Guest.HasTaken(flame));
        }

        // ---- Growing again

        [Test]
        public void WhatWasPickedGrowsAgainForEverybody()
        {
            var plan = new WorldPlan();
            Spot spot = Stands(ObjectKind.Lampcap, 162);
            plan.Finds.Add(new Find(FindKind.Lampcap, spot));
            host = new WorldHost(truth, objects, loose, visits, plan: plan);
            Pc reed = Joined(1);
            reed.Guest.Gather(spot, reed.Body);
            Play(1);
            Assert.IsNull(objects[spot]);
            // A PC that slept has not been played on.
            now += 600;
            Play(50);
            Assert.IsNull(objects[spot]);
            Play(6);
            Assert.AreEqual(ObjectKind.Lampcap, objects[spot].Kind);
            AssertTheSame(reed);

            reed.Guest.Gather(spot, reed.Body);
            reed.Body = new Body(162.5f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(1, reed.Body);
            Play(61);
            Assert.IsNull(objects[spot], "somebody stands there");
            Assert.AreEqual(2, InAll(ItemKind.Lampcap));
        }

        // ---- The World maker's chests

        [Test]
        public void EverybodyFindsTheirOwnInAChestAndTheRestWaitsForThem()
        {
            truth.LowestGround = Ground;
            truth.Fix(LandKind.SunkCity, new Area(0, 0, 320, 320));
            host.Rolls = Even(4);
            Spot spot = Stands(ObjectKind.Chest, 162);
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            Assert.IsNull(reed.Guest.ChestAt(spot));
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.UseWholeChest(spot, ChestWish.TakeAll, reed.Body));
            Assert.AreEqual(Refusal.None, reed.Guest.OpenChest(spot, reed.Body));
            Play(1);
            Chest seen = reed.Guest.ChestAt(spot);
            byte[] whole = seen.Pack();
            Assert.IsFalse(seen.IsEmpty);
            Assert.That(host.WhoIs(1).Coins, Is.InRange(12, 20));
            Assert.IsFalse(friend.ToGuest.Sent.Any(message => message[0] == TellsFoundChest || message[0] == TellsFound), "it is nobody else's");
            AssertTheSameCharacter(reed);
            int coins = host.WhoIs(1).Coins;

            Thing first = seen[0].Thing;
            int many = seen[0].Count, had = Owns(reed, first.Kind);
            Assert.AreEqual(Refusal.None, reed.Guest.SendToOtherSide(spot, Place.InChest(0), reed.Body));
            Play(1);
            Assert.AreEqual(had + many, Owns(reed, first.Kind));
            Assert.AreSame(seen, reed.Guest.ChestAt(spot), "somebody has it open");
            Assert.IsTrue(seen[0].IsNothing);

            // Opened again, it has nothing new to say.
            Assert.AreEqual(1, reed.ToGuest.Sent.Count(message => message[0] == TellsFound));
            Assert.AreEqual(Refusal.None, reed.Guest.OpenChest(spot, reed.Body));
            Play(1);
            Assert.AreEqual(Refusal.None, AnswerTo(reed));
            Assert.AreEqual(1, reed.ToGuest.Sent.Count(message => message[0] == TellsFound), "no second find");
            Assert.AreEqual(coins, host.WhoIs(1).Coins);

            friend.Guest.OpenChest(spot, friend.Body);
            Play(1);
            CollectionAssert.AreNotEqual(whole, friend.Guest.ChestAt(spot).Pack());
            Assert.IsFalse(friend.Guest.ChestAt(spot)[0].IsNothing);

            byte[] left = seen.Pack();
            Leave(reed);
            Pc again = Joined(1, character: AsTheyWere(reed));
            Assert.IsNull(again.Guest.ChestAt(spot));
            again.Guest.OpenChest(spot, again.Body);
            Play(1);
            CollectionAssert.AreEqual(left, again.Guest.ChestAt(spot).Pack());
            Assert.AreEqual(coins, host.WhoIs(1).Coins, "the coins came once");
            Assert.IsFalse(again.ToGuest.Sent.Any(message => message[0] == TellsFound), "nor a find");
            AssertTheSame(again);
        }

        [Test]
        public void AChestIsNotOpenedFromFarAwayNorOneThatAPlayerPutDown()
        {
            ChestWith(new Stack(ItemKind.Felt, 9));
            Spot far = Stands(ObjectKind.Chest, 175);
            Pc reed = Joined(1);
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.OpenChest(Box, reed.Body));
            Assert.AreEqual(9, reed.Guest.ChestAt(Box)[0].Count);
            Assert.IsNull(reed.Guest.ChestAt(new Spot(161, Ground)));
            foreach (Body from in new[] { reed.Body, new Body(174.5f, Ground + 0.4f, 0.8f, 0.8f) })
            {
                Assert.AreEqual(Refusal.None, reed.Guest.OpenChest(far, from));
                Play(0.5);
                Assert.AreEqual(Refusal.TooFar, AnswerTo(reed));
            }
            byte[] forged = (byte[])reed.ToHost.Sent.Last(message => message[0] == AsksOpenChest).Clone();
            Array.Copy(BitConverter.GetBytes(1000), 0, forged, 3, 4);
            Array.Copy(BitConverter.GetBytes(reed.Body.X), 0, forged, 7, 4);
            Array.Copy(BitConverter.GetBytes((ushort)Box.X), 0, forged, 15, 2);
            Array.Copy(BitConverter.GetBytes((ushort)Box.Y), 0, forged, 17, 2);
            host.Hear(1, forged);
            Assert.AreEqual(Refusal.NothingThere, AnswerTo(reed));
            Play(0.5);
            Assert.IsNull(reed.Guest.ChestAt(far));
            Assert.AreEqual(0, host.WhoIs(1).Coins);
        }

        [Test]
        public void NobodyUsesAChestOfTheWorldThatTheyHaveNotOpened()
        {
            Spot spot = Stands(ObjectKind.Chest, 162);
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            friend.Guest.OpenChest(spot, friend.Body);
            reed.Guest.Mark(1, true, reed.Body);
            Play(0.5);
            byte[] before = HostsBag(reed).Pack(), theirs = friend.Guest.ChestAt(spot).Pack();
            byte[] stay = reed.ToHost.Sent.Last(message => message[0] >= 3);
            // Their own PC would not ask.
            host.Hear(1, new byte[] { AsksWholeChest, stay[1], stay[2] }.Concat(BitConverter.GetBytes(1000))
                .Concat(BitConverter.GetBytes(reed.Body.X)).Concat(BitConverter.GetBytes(reed.Body.Y))
                .Concat(BitConverter.GetBytes((ushort)spot.X)).Concat(BitConverter.GetBytes((ushort)spot.Y)).Append((byte)ChestWish.TakeAll).ToArray());
            Assert.AreEqual(Refusal.NothingThere, AnswerTo(reed));
            Assert.IsFalse(harbour.Finds.HasOpened(reed.Character.Id, spot));
            CollectionAssert.AreEqual(before, HostsBag(reed).Pack());
            CollectionAssert.AreEqual(theirs, harbour.Finds.Open(friend.Character.Id, spot, null, out _).Pack());
        }

        public enum Owned { Nowhere, InTheBag, InAFoundChest, InTheirOwnChest, InAFriendsChest }

        [Test]
        public void NobodyFindsASpecialThingThatTheyHaveAlready([Values] Owned where)
        {
            truth.LowestGround = Ground;
            truth.Fix(LandKind.SunkCity, new Area(0, 0, 320, 320));
            // Every chance is a yes.
            host.Rolls = new Rolls(below => 0);
            Spot spot = Stands(ObjectKind.Chest, 162);
            Pc reed = Joined(1, character: where == Owned.InTheBag ? With(new Stack(ItemKind.NineSkips, 1)) : With());
            if (where == Owned.InAFoundChest)
            {
                var other = new Loot();
                other.Things.Add(new Stack(ItemKind.NineSkips, 1));
                harbour.Finds.Open(reed.Character.Id, new Spot(5, 5), () => other, out _);
            }
            if (where == Owned.InTheirOwnChest || where == Owned.InAFriendsChest)
            {
                var box = new WorldObject(ItemKind.Chest, new Spot(20, Ground), where == Owned.InTheirOwnChest ? reed.Character.Id : Guid.NewGuid());
                box.Chest.Put(3, new Stack(ItemKind.NineSkips, 1));
                objects.Put(box);
            }
            reed.Guest.OpenChest(spot, reed.Body);
            Play(1);
            Chest found = reed.Guest.ChestAt(spot);
            bool isThere = Enumerable.Range(0, Chest.Places).Any(place => found[place].Kind == ItemKind.NineSkips);
            Assert.AreEqual(where == Owned.Nowhere || where == Owned.InAFriendsChest, isThere);
        }

        [Test]
        public void AnAccessoryAlreadyWornIsSkippedInAFoundChest([Values] bool worn)
        {
            truth.LowestGround = Ground;
            truth.Fix(LandKind.LongMeadow, new Area(0, 0, 320, 320));
            host.Rolls = new Rolls(below => 0);
            Spot spot = Stands(ObjectKind.Chest, 162);
            SavedCharacter who = With();
            if (worn)
            {
                who.Bag.Put(10, new Stack(ItemKind.BouncingBoots, 1));
                Assert.IsTrue(who.Bag.Wear(10, ItemKind.BouncingBoots));
            }
            Pc reed = Joined(1, character: who);
            reed.Guest.OpenChest(spot, reed.Body);
            Play(1);
            Chest found = reed.Guest.ChestAt(spot);
            Assert.AreEqual(!worn, Enumerable.Range(0, Chest.Places).Any(place => found[place].Kind == ItemKind.BouncingBoots));
        }

        [Test]
        public void AWorldThatWasMadeHasItsPlanItsFindsAndItsNameWithItsHost()
        {
            var made = new SavedWorld(Guid.NewGuid(), "Old Harbour", WorldMaker.Make(1, WorldRecipe.First));
            foreach ((Spot chest, ItemKind holds) in new[] { (made.Plan.GrumpyBoxChest, ItemKind.GrumpyBox), (made.Plan.LowNoteChest, ItemKind.LowNote) })
            {
                Assert.AreEqual(ObjectKind.Chest, made.Objects[chest].Kind);
                var body = new Body(chest.X + 0.5f, chest.Y + 0.4f, 0.8f, 0.8f);
                SavedCharacter wick = With();
                WorldGuest guest = new WorldHost(made).JoinHere(1, wick, body);
                Assert.AreEqual(Refusal.None, guest.OpenChest(chest, body));
                Assert.AreEqual(holds, guest.ChestAt(chest)[0].Kind);
                Assert.IsTrue(made.Finds.HasOpened(wick.Id, chest));
            }
        }

        [Test]
        public void TheTwoFixedChestsOfThePlanHoldTheirThing()
        {
            truth.LowestGround = Ground;
            truth.Fix(LandKind.SunkCity, new Area(0, 0, 320, 320));
            var plan = new WorldPlan { GrumpyBoxChest = Stands(ObjectKind.Chest, 162), LowNoteChest = Stands(ObjectKind.Chest, 159) };
            Spot plain = Stands(ObjectKind.Chest, 161);
            host = new WorldHost(truth, objects, loose, visits, plan: plan) { Rolls = Even(2) };
            Pc reed = Joined(1);
            foreach (Spot spot in new[] { plan.GrumpyBoxChest, plan.LowNoteChest, plain })
                reed.Guest.OpenChest(spot, reed.Body);
            Play(1);
            Assert.AreEqual(ItemKind.GrumpyBox, reed.Guest.ChestAt(plan.GrumpyBoxChest)[0].Kind);
            Assert.AreEqual(ItemKind.LowNote, reed.Guest.ChestAt(plan.LowNoteChest)[0].Kind);
            Assert.AreEqual(ItemKind.BrassBar, reed.Guest.ChestAt(plain)[0].Kind);
            Assert.That(reed.Guest.ChestAt(plain)[0].Count, Is.InRange(2, 3), "a World larger than the first");
        }

        [Test]
        public void TheFirstWorldHasFewerBarsInItsChests()
        {
            var bars = new HashSet<int>();
            for (int seed = 1; seed <= 12; seed++)
            {
                var small = new World(400, 120) { LowestGround = 50 };
                small.Fix(LandKind.SunkCity, new Area(0, 0, 400, 120));
                var things = new WorldObjects(small);
                var chest = new Spot(20, 50);
                things.Put(new WorldObject(ObjectKind.Chest, chest));
                var there = new WorldHost(small, things, new LooseItems(), new Visits()) { Rolls = Even(seed) };
                var body = new Body(20.5f, 50.4f, 0.8f, 0.8f);
                WorldGuest wick = there.JoinHere(1, With(), body);
                wick.OpenChest(chest, body);
                bars.Add(wick.ChestAt(chest)[0].Count);
            }
            CollectionAssert.AreEquivalent(new[] { 1, 2 }, bars);
        }

        // ---- Saving, and whatever else may come

        [Test]
        public void ASaveInBetweenKeepsAllOfIt()
        {
            Spot foot = Stands(ObjectKind.Tree, 162, 5), heap = Stands(ObjectKind.ScrapHeap, 161), chest = Stands(ObjectKind.Chest, 160), pot = Stands(ObjectKind.Pot, 159);
            Pc reed = Joined(1);
            reed.Guest.Gather(Above(foot, 2), reed.Body);
            reed.Guest.Gather(heap, reed.Body);
            reed.Guest.Gather(pot, reed.Body);
            reed.Guest.OpenChest(chest, reed.Body);
            Play(1);
            byte[] left = reed.Guest.ChestAt(chest).Pack();
            int scrap = Owns(reed, ItemKind.Scrap);
            Assert.GreaterOrEqual(scrap, 4);
            harbour = SavedAndOpened();
            (truth, objects, visits, loose) = (harbour.World, harbour.Objects, harbour.Visits, harbour.Loose);
            IsGone(reed);
            host = new WorldHost(harbour);
            now = 0;

            Assert.AreEqual((2, true), (objects[foot].Height, objects[pot] == null));
            Assert.AreEqual(new Stack(ItemKind.Timber, 3), loose[loose.Ids.Single(id => loose[id].Kind == ItemKind.Timber)]);
            Pc again = Joined(1, character: new SavedCharacter(reed.Character.Id, "Reed", Bag.ToStartWith()));
            Assert.IsTrue(again.Guest.HasTaken(heap));
            Assert.AreEqual(scrap, Owns(again, ItemKind.Scrap), "what the World kept for them");
            again.Guest.OpenChest(chest, again.Body);
            Play(1);
            CollectionAssert.AreEqual(left, again.Guest.ChestAt(chest).Pack());
            AssertTheSame(again);
        }

        [Test]
        public void ADamagedMessageOfThisChangesNothing()
        {
            Spot foot = Stands(ObjectKind.Tree, 162, 5), heap = Stands(ObjectKind.ScrapHeap, 161), chest = Stands(ObjectKind.Chest, 160);
            Pc reed = Joined(1), other = Joined(2, 163.5f);
            reed.Guest.Gather(heap, reed.Body);
            reed.Guest.OpenChest(chest, reed.Body);
            Play(1);
            int events = 0;
            other.Guest.Found += (spot, loot) => events++;
            foreach (byte kind in new[] { TellsTaken, TellsFoundChest, TellsFound })
            {
                byte[] whole = reed.ToGuest.Sent.Last(message => message[0] == kind);
                for (int length = 1; length <= whole.Length + 1; length++)
                    if (length != whole.Length)
                        other.Guest.Hear(whole.Concat(new byte[1]).Take(length).ToArray());
            }
            byte[] poor = (byte[])reed.ToGuest.Sent.Last(message => message[0] == TellsFound).Clone();
            Array.Copy(BitConverter.GetBytes(-1), 0, poor, 6, 4);
            other.Guest.Hear(poor);
            Assert.AreEqual(0, events);
            Assert.IsFalse(other.Guest.HasTaken(heap));
            Assert.IsNull(other.Guest.ChestAt(chest));

            // And what a Guest sends.
            other.ToHost.Cut();
            other.Guest.Gather(foot, other.Body);
            byte[] honest = other.ToHost.Sent.Last();
            other.ToHost.Cut();
            for (int length = 1; length <= honest.Length + 1; length++)
                if (length != honest.Length)
                    host.Hear(2, honest.Concat(new byte[1]).Take(length).ToArray());
            Assert.AreEqual(5, objects[foot].Height);
            host.Hear(2, honest);
            host.Hear(2, honest);
            Assert.IsNull(objects[foot]);
            Assert.AreEqual(5, InAll(ItemKind.Timber));
            Play(1);
            AssertTheSame(reed);
            AssertTheSame(other);
        }

        // 2,500 wishes for each seed, so 10,000 in all.
        [Test]
        public void AfterTenThousandWishesAllAgreeAndNothingIsLostOrDoubled([Range(1, 4)] int seed)
        {
            var random = new Random(seed);
            host.Rolls = Even(seed);
            var kinds = new[] { ObjectKind.Tree, ObjectKind.Tree, ObjectKind.Tree, ObjectKind.Lampcap, ObjectKind.Glowbud, ObjectKind.Pot, ObjectKind.ScrapHeap, ObjectKind.OldBed, ObjectKind.FlatStone, ObjectKind.SpareFlame, ObjectKind.Chest };
            var here = new List<Pc>();
            for (int player = 1; player <= 3; player++)
                here.Add(Joined(player, 157.5f + player * 2, With(), seed));
            Pc wick = JoinedHere(4, 165.5f, With());
            int planted = 0, caps = 0, wishes = 0, yes = 0, left = 0, no = 0, gone = 0, timberGone = 0;
            var heaps = new HashSet<Spot>();
            Play(1);
            while (wishes < 2500)
            {
                PlayATick();
                if (random.Next(3) == 0)
                {
                    var spot = new Spot(random.Next(154, 172), Ground);
                    ObjectKind kind = kinds[random.Next(kinds.Length)];
                    bool isForEach = ObjectType.Of(kind).IsForEach || kind == ObjectKind.Chest;
                    if (objects[spot] == null && truth[spot].Kind == BlockKind.None && truth[Above(spot, -1)].Kind != BlockKind.None && (!isForEach || heaps.Count < 6))
                    {
                        int height = kind == ObjectKind.Tree ? random.Next(1, 6) : 1;
                        objects.Put(new WorldObject(kind, spot, height));
                        host.ObjectsChanged(Chunk.Of(spot));
                        planted += kind == ObjectKind.Tree ? height : 0;
                        caps += kind == ObjectKind.Lampcap ? 1 : 0;
                        if (isForEach)
                            heaps.Add(spot);
                    }
                }
                foreach (Pc pc in here.Append(wick))
                {
                    if (!pc.Guest.IsIn || random.Next(5) != 0)
                        continue;
                    wishes++;
                    // Mostly for what they have not taken yet, or nearly all of it would be a no.
                    bool again = random.Next(8) == 0;
                    WorldObject[] near = pc.Guest.Objects.All.Where(it => Math.Abs(it.Spot.X + 0.5f - pc.Body.X) < 5 && (again || !pc.Guest.HasTaken(it.Spot))).ToArray();
                    Refusal answer = Refusal.NothingThere;
                    int what = random.Next(12);
                    if (what < 9 && near.Length > 0)
                    {
                        WorldObject it = near[random.Next(near.Length)];
                        answer = it.Kind == ObjectKind.Chest
                            ? pc.Guest.ChestAt(it.Spot) == null ? pc.Guest.OpenChest(it.Spot, pc.Body) : pc.Guest.UseWholeChest(it.Spot, random.Next(2) == 0 ? ChestWish.TakeAll : ChestWish.Sort, pc.Body)
                            : pc.Guest.Gather(Above(it.Spot, random.Next(it.Height)), pc.Body);
                    }
                    else if (what == 9 && random.Next(20) == 0)
                        answer = pc.Guest.Dig(new Spot((int)pc.Body.X + random.Next(-3, 4), Ground - 1), pc.Body);
                    else if (what == 10 && pc.Guest.Loose.Count > 0)
                        answer = pc.Guest.PickUp(pc.Guest.Loose.Keys.ElementAt(random.Next(pc.Guest.Loose.Count)), pc.Body);
                    else if (what == 11 && random.Next(20) == 0)
                        answer = pc.Guest.PutObject(2, new Spot((int)pc.Body.X + random.Next(-3, 4), Ground), pc.Body, Nobody);
                    if (answer == Refusal.None)
                        yes++;
                }
                if (random.Next(400) == 0)
                {
                    int who = random.Next(here.Count);
                    Pc leaves = here[who];
                    Leave(leaves);
                    no += leaves.ToGuest.Sent.Count(message => message[0] == TellsDone && message[5] != 0);
                    // They keep all: they come back as who they are.
                    here[who] = Connect(leaves.Player, leaves.Body.X, AsTheyWere(leaves), seed + ++left);
                    here[who].Guest.Join();
                }
            }
            Play(5);
            no += here.Sum(pc => pc.ToGuest.Sent.Count(message => message[0] == TellsDone && message[5] != 0));
            gone = objects.All.Where(it => it.Kind == ObjectKind.Tree).Sum(it => it.Height);
            timberGone = InAll(ItemKind.Timber) - Bag.ToStartWith().CountOf(ItemKind.Timber) * 4;
            Assert.AreEqual(planted - gone, timberGone, "timber");
            Assert.AreEqual(caps - objects.All.Count(it => it.Kind == ObjectKind.Lampcap), InAll(ItemKind.Lampcap), "lampcaps");
            Assert.IsTrue(yes > 400 && no > 20 && left > 1 && timberGone > 100, $"otherwise it was too tame: {yes}, {no}, {left}, {timberGone}");
            foreach (Pc pc in here.Append(wick))
            {
                AssertTheSame(pc);
                AssertTheSameCharacter(pc);
                foreach (Spot spot in heaps.Where(spot => objects[spot] != null))
                {
                    Guid id = pc.Character.Id;
                    Assert.AreEqual(harbour.Finds.HasTaken(id, spot) || host.WhoIs(pc.Player).Finds.HasTaken(harbour.Id, spot), pc.Guest.HasTaken(spot), $"player {pc.Player}: {objects[spot]}");
                    if (pc.Guest.ChestAt(spot) is Chest chest && objects[spot].IsOfTheWorld)
                        CollectionAssert.AreEqual(harbour.Finds.Open(id, spot, null, out _).Pack(), chest.Pack(), $"player {pc.Player}: {objects[spot]}");
                }
            }
        }
    }
}
