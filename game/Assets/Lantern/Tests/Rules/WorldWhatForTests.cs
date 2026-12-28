using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Slice 3 of docs/sandbox/ticket-ask-crumb.md (#100): each PC makes the card by itself.
    public sealed partial class WorldMessagesTests
    {
        [Test]
        public void TheHostsPlayerAndAGuestInTheSamePlaceSeeTheSameCard()
        {
            ChestWith(new Stack(ItemKind.Button, 4));
            var found = new WorldObject(ObjectKind.Chest, new Spot(165, Ground));
            found.Chest.Put(0, new Stack(ItemKind.Button, 50));
            objects.Put(found);
            Stack[] things = { new Stack(ItemKind.Button, 12), new Stack(ItemKind.Scrap, 3) };
            Pc wick = JoinedHere(1, 160.5f, With(things)), reed = Joined(2, 160.5f, With(things));
            int thief = Mobs.Add(New(MobKind.ButtonThief, 163.5f, Ground + 0.5f, true));
            Play(0.3);
            host.MobBeaten(thief, new[] { 1, 2 }, Even(), player => 0);
            Play(1);
            int sent = reed.ToHost.Sent.Count;

            foreach (Pc pc in new[] { wick, reed })
            {
                WhatFor card = pc.Guest.WhatIsFor(ItemKind.Button, pc.Body);
                Assert.AreEqual((4, true), (card.InChests, card.HasChests), $"player {pc.Player}: not the found one's 50");
                Assert.AreEqual(pc.Character.Bag.CountOf(ItemKind.Button), card.InBag);
                CollectionAssert.AreEqual(new[] { ItemKind.Bed }, card.Makes);
                CollectionAssert.AreEqual(new[] { ItemKind.Scrap }, card.Swaps);
                Assert.AreEqual(3, card.CrumbPays);
                CollectionAssert.AreEqual(new[] { Source.MobOften(MobKind.ButtonThief), Source.Chests }, card.From);
                Assert.AreEqual(2, card.Unknown);
            }
            Assert.AreEqual(sent, reed.ToHost.Sent.Count, "Nothing is asked.");
        }
    }
}
