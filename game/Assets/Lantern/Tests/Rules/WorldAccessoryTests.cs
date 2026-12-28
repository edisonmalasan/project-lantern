using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private static WearPlace Accessory(int i) => new WearPlace(WearKind.Accessory, i);

        private static SavedCharacter WithAccessories() => With(new Stack(ItemKind.FeltSoles, 1),
            new Stack(ItemKind.SecondKnot, 1), new Stack(ItemKind.SpareFuse, 1), new Stack(ItemKind.SoftLanding, 1));

        private static byte[][] PicturesOf(Pc watcher, int player, int place) =>
            watcher.ToGuest.Sent.Where(b => b[0] == 114 && BitConverter.ToInt32(b, 1) == player
                && b[5] == 7 && b[6] == place).ToArray();

        [Test]
        public void AccessoryPicturesArePublicAndTheBagIsPrivate([Values] bool local)
        {
            Pc a = local ? JoinedHere(1, 160.5f, WithAccessories()) : Joined(1, character: WithAccessories());
            Pc b = Joined(2);
            WearPlace first = Accessory(0);
            for (int place = 10; place <= 12; place++)
            {
                Assert.AreEqual(Refusal.None, a.Guest.Wear(place, a.Body));
                Play(0.5);
            }
            Assert.AreEqual(Refusal.NoRoom, a.Guest.Wear(13, a.Body));
            Assert.AreEqual(Refusal.Changed, a.Guest.Wear(13, a.Body, Accessory(3)));
            foreach (Pc pc in pcs)
                Assert.AreEqual(ItemKind.FeltSoles, pc.Guest.WornBy(1)[first].Kind);
            int before = b.ToGuest.Sent.Count;
            int ownerBefore = local ? 0 : a.ToGuest.Sent.Count;
            Assert.AreEqual(Refusal.None, a.Guest.HideWear(first, true, a.Body));
            if (!local)
            {
                Assert.IsTrue(a.Guest.IsMoving(first));
                Assert.IsFalse(a.Guest.IsMoving(Accessory(1)));
                Assert.AreEqual(Refusal.Changed, a.Guest.HideWear(first, true, a.Body));
                Assert.IsFalse(a.Character.Bag.IsHidden(first));
            }
            Play(0.5);
            Assert.IsFalse(a.Guest.IsMoving(first));
            Assert.IsTrue(a.Character.Bag.IsHidden(first));
            Assert.IsTrue(a.Character.Bag.IsWearing(ItemKind.FeltSoles));
            if (!local)
                Assert.AreEqual(1, Told(a, TellsCharacter, ownerBefore));
            Assert.AreEqual(0, Told(b, TellsCharacter, before) + Told(b, TellsBag, before));
            CollectionAssert.AreEqual(new byte[] { 1, 0 }, PicturesOf(b, 1, 0).Select(bytes => bytes[7]));
            Assert.AreEqual(Refusal.None, a.Guest.Wear(13, a.Body, first));
            Play(0.5);
            Assert.AreEqual(2, PicturesOf(b, 1, 0).Length, "a hidden swap sends no picture");
            Pc c = Joined(3), d = Joined(4);
            Assert.IsEmpty(PicturesOf(c, 1, 0));
            Assert.IsEmpty(PicturesOf(d, 1, 0));
            foreach (Pc pc in pcs)
            {
                AssertTheSameWorn(pc);
                Assert.IsFalse(pc.Guest.WornBy(1).ContainsKey(first));
                Assert.AreEqual(ItemKind.SecondKnot, pc.Guest.WornBy(1)[Accessory(1)].Kind);
            }
            Assert.IsTrue(a.Character.Bag.IsWearing(ItemKind.SoftLanding));
            Assert.AreEqual(Refusal.None, a.Guest.HideWear(first, false, a.Body));
            Play(0.5);
            foreach (Pc pc in pcs)
                Assert.AreEqual(ItemKind.SoftLanding, pc.Guest.WornBy(1)[first].Kind);
            Assert.AreEqual(1, PicturesOf(c, 1, 0).Length);
        }

        [Test]
        public void AccessoryVisitorBringsMoreOpenPlacesAndNeverShowsHiddenOnes()
        {
            Pc a = Joined(1);
            var who = WithAccessories();
            AccessoryTests.Open(who.Bag, 7);
            who.Bag.Wear(10, ItemKind.FeltSoles, Accessory(6));
            who.Bag.Wear(11, ItemKind.SecondKnot, Accessory(3));
            who.Bag.SetHidden(Accessory(6), true);
            Pc b = Joined(2, character: who);
            void Check(Pc watcher)
            {
                Assert.IsEmpty(PicturesOf(watcher, 2, 6));
                Assert.AreEqual(ItemKind.SecondKnot, watcher.Guest.WornBy(2)[Accessory(3)].Kind);
            }
            Check(a);
            Check(b);
            Assert.IsFalse(a.Character.Bag.IsOpen(Accessory(3)));
            Assert.AreEqual(Refusal.None, Asked(b, b.Guest.HideWear(Accessory(6), false, b.Body)));
            Assert.AreEqual(ItemKind.FeltSoles, a.Guest.WornBy(2)[Accessory(6)].Kind);
            Assert.AreEqual(Refusal.None, Asked(b, b.Guest.HideWear(Accessory(6), true, b.Body)));
            SavedCharacter back = AsTheyWere(b);
            Leave(b);
            Play(0.5);
            b = Joined(2, character: back);
            Check(b);
            var evening = new DateTime(2026, 12, 28, 20, 30, 0, DateTimeKind.Utc);
            new Saves(new PretendDisk()).Save(harbour, evening);
            Play(1);
            var saves = new Saves(new PretendDisk());
            saves.Save(b.Character, evening);
            saves.Close(b.Character);
            Leave(b);
            back = saves.OpenCharacter(b.Character.Id).It;
            MakeWorld(320);
            b = Joined(2, character: back);
            Check(b);
            CollectionAssert.AreEqual(who.Bag.Pack(), b.Character.Bag.Pack());
            Assert.AreEqual(7, b.Character.Bag.AccessoryPlaces);
            Assert.IsTrue(b.Character.Bag.IsHidden(Accessory(6)));
            Assert.AreEqual(ItemKind.FeltSoles, b.Character.Bag.Worn(Accessory(6)).Kind);
        }

        [Test]
        public void AccessoryChangesAreAllowedInAFightAndAsAGhost([Values] bool ghost)
        {
            Pc a = Joined(1, character: WithAccessories()), b = Joined(2);
            Assert.AreEqual(Refusal.None, Asked(a, a.Guest.Wear(10, a.Body)));
            if (ghost)
                host.Hurt(1, 500, HurtFrom.NoArmourHelps);
            else
                HushFights();
            Play(0.5);
            if (ghost)
                Assert.AreEqual(LifeState.Ghost, Life(1).State);
            else
                Assert.AreEqual(BossPhase.Fighting, Now.Phase);
            Assert.AreEqual(ItemKind.FeltSoles, b.Guest.WornBy(1)[Accessory(0)].Kind);
            Assert.AreEqual(Refusal.None, Asked(a, a.Guest.Wear(11, a.Body)));
            Assert.AreEqual(Refusal.None, Asked(a, a.Guest.HideWear(Accessory(1), true, a.Body)));
            Assert.AreEqual(Refusal.None, Asked(a, a.Guest.TakeOff(Accessory(1), a.Body)));
            Assert.IsTrue(HostsBag(a).IsHidden(Accessory(1)));
            Assert.AreEqual(1, HostsBag(a).CountOf(ItemKind.SecondKnot));
        }

        [Test]
        public void AccessoryPicturesAndRequestsCannotOpenMorePlaces()
        {
            Pc a = Joined(1, character: WithAccessories()), b = Joined(2);
            Assert.AreEqual(Refusal.None, a.Guest.Wear(10, a.Body));
            byte[] request = a.ToHost.Sent.Last();
            a.ToHost.Cut();
            Assert.AreEqual(Refusal.Changed, Forged(a, request, bytes => bytes[bytes.Length - 1] = 3));
            Assert.AreEqual(1, HostsBag(a).CountOf(ItemKind.FeltSoles));
            Assert.IsEmpty(PicturesOf(b, 1, 3));
            Assert.AreEqual(Refusal.None, Forged(a, request));
            byte[] picture = (byte[])PicturesOf(b, 1, 0).Single().Clone();
            picture[6] = 7;
            b.Guest.Hear(picture);
            Assert.IsFalse(b.Guest.WornBy(1).ContainsKey(Accessory(7)));
            Assert.AreEqual(ItemKind.FeltSoles, b.Guest.WornBy(1)[Accessory(0)].Kind);
        }

        [Test]
        public void HideWearIsOnlyForOpenAccessoryPlacesAndNeedsAYesOrNo()
        {
            Pc a = Joined(1, character: WithAccessories()), stranger = Connect(2);
            WearPlace first = Accessory(0);
            Assert.AreEqual(Refusal.Changed, stranger.Guest.HideWear(first, true, stranger.Body));
            Assert.AreEqual(Refusal.Changed, a.Guest.HideWear(Accessory(3), true, a.Body));
            Assert.AreEqual(Refusal.Changed, a.Guest.HideWear(OnBody, true, a.Body));
            Assert.AreEqual(Refusal.None, a.Guest.HideWear(first, true, a.Body));
            byte[] request = a.ToHost.Sent.Last();
            a.ToHost.Cut();
            Assert.AreEqual(204, request[0]);
            CollectionAssert.AreEqual(new byte[] { 7, 0, 1 }, request.Skip(15));
            int answers = Told(a, TellsAnswer);
            Arrives(a, request, bytes => bytes[17] = 2);
            Arrives(a, request.Take(17).ToArray());
            Arrives(a, request.Append((byte)0).ToArray());
            Play(0.5);
            Assert.AreEqual(answers, Told(a, TellsAnswer));
            Assert.AreEqual(Refusal.Changed, Forged(a, request, bytes => bytes[15] = (byte)WearKind.Coat));
            Assert.AreEqual(Refusal.Changed, Forged(a, request, bytes => bytes[16] = 3));
            Assert.IsFalse(HostsBag(a).IsHidden(first));
            Assert.AreEqual(Refusal.None, Forged(a, request));
            Assert.IsTrue(a.Character.Bag.IsHidden(first));
            Assert.AreEqual(Refusal.Changed, Forged(a, request));
            Assert.IsEmpty(PicturesOf(a, 1, 0));
        }

        [Test]
        public void AFullBagGetsNoRoomForAnAccessoryThatWouldNotFit()
        {
            var who = FullBag(0, new Stack(ItemKind.FeltSoles, 1), new Stack(ItemKind.BouncingBoots, 2));
            who.Bag.Wear(10, ItemKind.FeltSoles);
            who.Bag.Put(10, new Stack(ItemKind.Brick, 1));
            Pc a = Joined(1, character: who);
            Assert.AreEqual(Refusal.NoRoom, Asked(a, a.Guest.Wear(11, a.Body, Accessory(0))));
            Assert.AreEqual(Refusal.NoRoom, Asked(a, a.Guest.TakeOff(Accessory(0), a.Body)));
            Assert.AreEqual(ItemKind.FeltSoles, HostsBag(a).Worn(Accessory(0)).Kind);
            Assert.AreEqual(2, HostsBag(a)[11].Count);
        }
    }
}
