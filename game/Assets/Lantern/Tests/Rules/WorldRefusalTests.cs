using System.Collections.Generic;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What a PC asked for and did not refuse itself, and the Host refuses: its player has to be told why.
    public sealed partial class WorldMessagesTests
    {
        [Test]
        public void AnObjectThatTheHostWillNotTakeIsSaidToTheScreen()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Lamp, 2)));
            var said = new List<Refusal>();
            reed.Guest.HostRefused += said.Add;
            // Somebody else is there, and it is none of their business.
            Pc wren = Joined(2, 157.5f);
            var overheard = new List<Refusal>();
            wren.Guest.HostRefused += overheard.Add;

            Assert.AreEqual(Refusal.None, reed.Guest.PutObject(10, new Spot(162, Ground), reed.Body, Nobody));
            Play(1);
            CollectionAssert.IsEmpty(said, "the Host said yes");

            // A Block is there that this PC has not heard of.
            truth[new Spot(159, Ground)] = new Block(BlockKind.Stone);
            Assert.AreEqual(Refusal.None, reed.Guest.PutObject(10, new Spot(159, Ground), reed.Body, Nobody), "their own PC sees room");
            CollectionAssert.IsEmpty(said, "not before the answer");
            Play(1);

            CollectionAssert.AreEqual(new[] { Refusal.Taken }, said);
            CollectionAssert.IsEmpty(overheard, "only whoever asked hears it");
        }

        [Test]
        public void ABlockThatTheHostWillNotPlaceIsSaidToTheScreen()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Stone, 5)));
            var said = new List<Refusal>();
            reed.Guest.HostRefused += said.Add;

            Assert.AreEqual(Refusal.None, reed.Guest.Place(10, new Spot(162, Ground), BlockShape.Full, reed.Body, Nobody));
            Play(1);
            CollectionAssert.IsEmpty(said, "the Host said yes");

            // Somebody stands a lamp there, and this PC has not heard.
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(159, Ground)));
            Assert.AreEqual(Refusal.None, reed.Guest.Place(10, new Spot(159, Ground), BlockShape.Full, reed.Body, Nobody), "their own PC sees room");
            Play(1);

            // Where something stands no Block goes: that is what the Host says.
            CollectionAssert.AreEqual(new[] { Refusal.Protected }, said);
        }
    }
}
