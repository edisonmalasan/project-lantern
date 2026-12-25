using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Using something up out of the bag by asking the Host (#77). What a potion does is UsedUpTests' matter.
    public sealed partial class WorldMessagesTests
    {
        private static SavedCharacter WithPotions(int many = 2) => With(new Stack(ItemKind.RestPotion, many), new Stack(ItemKind.Brick, 5));

        private static Refusal AnswerTo(Pc pc) => (Refusal)pc.ToGuest.Sent.Last(message => message[0] == 71)[5];

        private Refusal Drinks(Pc pc, int place = 10)
        {
            Assert.AreEqual(Refusal.None, pc.Guest.UseUp(place, pc.Body));
            Play(0.5);
            return AnswerTo(pc);
        }

        [Test]
        public void ARestPotionHealsAtOnceIsUsedUpAndEverybodySeesIt([Values] bool isTheHosts)
        {
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, WithPotions()) : Joined(1, character: WithPotions()), friend = Joined(2, 163.5f);
            host.Hurt(1, 60, HurtFrom.NoArmourHelps);
            Play(0.5);
            double before = now;
            Assert.AreEqual(Refusal.None, reed.Guest.UseUp(10, reed.Body));
            if (isTheHosts)
                Assert.AreEqual(70, reed.Guest.Lives[1].Health, "at once");
            else
                Assert.IsTrue(reed.Guest.IsMoving(10));
            Play(0.5);
            Assert.AreEqual((70, 1), (Life(1).Health, HostsBag(reed).CountOf(ItemKind.RestPotion)));
            Assert.That(friend.Guest.Lives[1].DrinksAgainAt, Is.InRange(before + 60, before + 60.5));
            Assert.IsNull(friend.Guest.Lives[2].DrinksAgainAt);
            AssertTheSameLives(reed);
            AssertTheSameLives(friend);
            if (!isTheHosts)
                AssertTheSame(reed);
        }

        [Test]
        public void WhatIsRefusedIsNotUsedUpAndTheyHearWhy()
        {
            Pc reed = Joined(1, character: WithPotions()), friend = Joined(2, 163.5f);
            Assert.AreEqual(Refusal.NotNeeded, Drinks(reed));
            host.Hurt(1, 80, HurtFrom.NoArmourHelps);
            Assert.AreEqual(Refusal.None, Drinks(reed));
            Assert.AreEqual(Refusal.NotYet, Drinks(reed));
            Assert.AreEqual((50, 1), (Life(1).Health, HostsBag(reed).CountOf(ItemKind.RestPotion)));
            Play(60);
            host.Hurt(1, 500, HurtFrom.NoArmourHelps);
            Play(0.3);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            Assert.AreEqual(Refusal.TooFast, Drinks(reed), "a Ghost");
            Assert.AreEqual((0, 1), (Life(1).Health, HostsBag(reed).CountOf(ItemKind.RestPotion)));
            AssertTheSame(reed);
            AssertTheSameLives(friend);
        }

        [Test]
        public void WhatCannotBeUsedUpIsNotAskedFor()
        {
            Pc reed = Joined(1, character: WithPotions(1)), stranger = Connect(2);
            int sent = reed.ToHost.Sent.Count;
            Assert.AreEqual(Refusal.CannotBeUsedUp, reed.Guest.UseUp(11, reed.Body), "a brick");
            foreach (int nothing in new[] { -1, 30, 48, 256 + 10 })
                Assert.AreEqual(Refusal.NotInTheBag, reed.Guest.UseUp(nothing, reed.Body));
            Assert.AreEqual(Refusal.NotInTheBag, stranger.Guest.UseUp(1, stranger.Body), "not in yet");
            Assert.AreEqual(sent, reed.ToHost.Sent.Count);
            Assert.IsEmpty(stranger.ToHost.Sent);
            Assert.AreEqual(Refusal.None, reed.Guest.UseUp(10, reed.Body));
            Assert.AreEqual(Refusal.NotInTheBag, reed.Guest.UseUp(10, reed.Body), "the only one is on its way");
        }

        [Test]
        public void LeavingAndComingBackIsNoWayRoundTheWait()
        {
            Pc reed = Joined(1, character: WithPotions(3)), friend = Joined(2, 163.5f);
            host.Hurt(1, 80, HurtFrom.NoArmourHelps);
            Assert.AreEqual(Refusal.None, Drinks(reed));
            Leave(reed);
            reed = Joined(1, character: new SavedCharacter(reed.Character.Id, "Reed", new Bag()));
            Assert.AreEqual(Refusal.NotYet, Drinks(reed));
            AssertTheSameLives(friend);
            Play(60);
            Assert.AreEqual(Refusal.None, Drinks(reed));
        }

        [Test]
        public void AFightThatStartsAnewEndsTheWaitOfWhoeverFell()
        {
            Pc reed = Joined(1, character: WithPotions()), friend = Joined(2, 163.5f, WithPotions());
            foreach (Pc pc in new[] { reed, friend })
            {
                host.Hurt(pc.Player, 50, HurtFrom.NoArmourHelps);
                Assert.AreEqual(Refusal.None, Drinks(pc));
            }
            Play(1);
            host.Hurt(1, 500, HurtFrom.NoArmourHelps);
            host.StartAgain(new[] { 1, 2 });
            // Until they wake, and until something can hurt them again.
            Play(7);
            Assert.AreEqual(LifeState.Stands, Life(1).State);
            Assert.IsNull(friend.Guest.Lives[1].DrinksAgainAt);
            Assert.IsNotNull(friend.Guest.Lives[2].DrinksAgainAt, "they never fell");
            Assert.IsTrue(host.Hurt(1, 50, HurtFrom.NoArmourHelps));
            Assert.AreEqual(Refusal.None, Drinks(reed));
            AssertTheSameLives(friend);
        }

        // ---- Whoever cheats

        [Test]
        public void ForgedAndDamagedRequestsUseNothingUpAndTheSameOneCountsOnce()
        {
            Pc cheat = Joined(1, character: WithPotions(5));
            host.Hurt(1, 90, HurtFrom.NoArmourHelps);
            Play(0.5);
            Assert.AreEqual(Refusal.None, cheat.Guest.UseUp(10, cheat.Body));
            byte[] honest = cheat.ToHost.Sent.Last();
            cheat.ToHost.Cut();
            Assert.AreEqual((43, 10), ((int)honest[0], (int)honest[15]));
            for (int length = 0; length < honest.Length; length++)
                host.Hear(1, honest.Take(length).ToArray());
            host.Hear(1, honest.Append((byte)0).ToArray());
            int number = 1000;
            foreach (byte place in new byte[] { 0, 1, 11, 12, 48, 255 })
            {
                byte[] forged = Numbered();
                forged[15] = place;
                host.Hear(1, forged);
            }
            Assert.AreEqual((10, 5), (Life(1).Health, HostsBag(cheat).CountOf(ItemKind.RestPotion)));
            byte[] good = Numbered();
            host.Hear(1, good);
            host.Hear(1, good);
            host.Hear(1, Numbered());
            Assert.AreEqual((40, 4), (Life(1).Health, HostsBag(cheat).CountOf(ItemKind.RestPotion)));

            byte[] Numbered()
            {
                var copy = (byte[])honest.Clone();
                Array.Copy(BitConverter.GetBytes(++number), 0, copy, 3, 4);
                return copy;
            }
        }

        [Test]
        public void WhatOnlyTheirPcBelievesInHealsNobody()
        {
            Pc cheat = Joined(1);
            host.Hurt(1, 50, HurtFrom.NoArmourHelps);
            Play(0.5);
            cheat.Character.Bag.Put(20, new Stack(ItemKind.RestPotion, 9));
            Assert.AreEqual(Refusal.NotInTheBag, Drinks(cheat, 20));
            Assert.AreEqual(50, Life(1).Health);
            AssertTheSame(cheat);
        }

        [Test]
        public void AThingThatIsNotUsedUpStaysWhateverTheyAsk()
        {
            Pc cheat = Joined(1, character: WithPotions());
            host.Hurt(1, 50, HurtFrom.NoArmourHelps);
            Play(0.5);
            cheat.Character.Bag.Put(11, new Stack(ItemKind.RestPotion, 1));
            HostsBag(cheat).Put(11, new Stack(ItemKind.RestPotion, 1));
            cheat.Guest.UseUp(11, cheat.Body);
            byte[] request = cheat.ToHost.Sent.Last();
            cheat.ToHost.Cut();
            HostsBag(cheat).Put(11, new Stack(ItemKind.Brick, 5));
            // The same request for the bricks that are there: their number is where the potion's was.
            int at = Array.IndexOf(request, (byte)ItemKind.RestPotion, 16);
            request[at] = (byte)ItemKind.Brick;
            host.Hear(1, request);
            Play(0.5);
            Assert.AreEqual(Refusal.CannotBeUsedUp, AnswerTo(cheat));
            Assert.AreEqual((50, 5), (Life(1).Health, HostsBag(cheat).CountOf(ItemKind.Brick)));
        }

        // ---- All together

        [Test]
        public void NoPotionIsLostAndNoneWorksTwiceWhateverTheyDo([Range(1, 4)] int seed)
        {
            var random = new Random(seed);
            const int Each = 12;
            var here = new List<Pc>();
            for (int player = 1; player <= 3; player++)
                here.Add(Joined(player, 157.5f + player * 2, WithPotions(Each), seed));
            here.Add(JoinedHere(4, 165.5f, WithPotions(Each)));
            int drunk = 0, asked = 0;
            var last = new double?[5];
            for (double end = now + 200; now < end;)
            {
                PlayATick();
                foreach (Pc pc in here)
                {
                    See(pc);
                    switch (random.Next(60))
                    {
                        case 0: host.Hurt(pc.Player, random.Next(8), HurtFrom.NoArmourHelps); break;
                        case 1:
                        case 2:
                            if (UsedUp.BestHealing(pc.Character.Bag) is int place && pc.Guest.UseUp(place, pc.Body) == Refusal.None)
                                asked++;
                            break;
                        case 3: pc.Guest.MoveInBag(random.Next(8, 14), random.Next(8, 14), random.Next(2) == 0, pc.Body); break;
                        case 4 when random.Next(4) == 0: pc.Guest.Throw(random.Next(8, 14), 1, 0, 0, pc.Body); break;
                        case 5 when pc.Guest.Loose.Count > 0:
                            pc.Guest.PickUp(pc.Guest.Loose.Keys.ElementAt(random.Next(pc.Guest.Loose.Count)), pc.Body);
                            break;
                        case 6: pc.Guest.Heal(pc.Body); break;
                    }
                    See(pc);
                }
            }
            Play(3);
            foreach (Pc pc in here)
                See(pc);
            int left = here.Sum(pc => HostsBag(pc).CountOf(ItemKind.RestPotion))
                + loose.Ids.Where(id => loose[id].Kind == ItemKind.RestPotion).Sum(id => loose[id].Count);
            Assert.AreEqual(4 * Each, left + drunk, "each is there or was drunk");
            Assert.Greater(drunk, 7, "otherwise it was too tame");
            Assert.Greater(asked, 100, "otherwise it was too tame");
            foreach (Pc pc in here)
            {
                AssertTheSame(pc);
                AssertTheSameLives(pc);
            }

            // Each that works makes them wait anew, and never before the last wait is over.
            void See(Pc pc)
            {
                double? wait = Life(pc.Player).DrinksAgainAt;
                if (wait == last[pc.Player])
                    return;
                Assert.IsTrue(!last[pc.Player].HasValue || wait >= last[pc.Player] + 60, $"player {pc.Player}: {last[pc.Player]}, then {wait}");
                last[pc.Player] = wait;
                drunk++;
            }
        }
    }
}
