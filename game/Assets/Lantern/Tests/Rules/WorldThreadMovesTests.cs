using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // A use on a thread, from the PC of its player to all others. Its rules are ThreadMovesTests' matter.
    public sealed partial class WorldMessagesTests
    {
        private Blow Plain(Pc pc, ItemKind weapon) => new Blow(pc.Player, ++lastUse, weapon, weapon, pc.Body.X, pc.Body.Y, 1, 0, now);

        private static Blow Forged(Blow blow, ThreadEnd thread, float movesX) => new Blow(blow.Player, blow.Use, blow.Held, blow.Weapon,
            blow.X, blow.Y, blow.DirX, blow.DirY, blow.Time, thread: thread, movesX: movesX);

        [Test]
        public void EverybodySeesAUseOnAThreadAsTheHostTookIt([Values] bool isTheHosts)
        {
            ARoomToSwingIn();
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, Armed(ItemKind.Springbow)) : Joined(1, character: Armed(ItemKind.Springbow)), friend = Joined(2, 163.5f);
            int dummy = Dummy(162), health = 60_000;
            var seen = new List<Blow>();
            friend.Guest.WeaponUsed += seen.Add;
            void Swings(Blow blow, int damage, string why)
            {
                reed.Guest.Use(blow, reed.Body);
                Hit(reed, blow, HitTarget.Mob(dummy));
                Fight(0.4);
                Assert.AreEqual(health -= damage, Mobs[dummy].Health, why);
            }
            Fight(1);

            Swings(reed.Guest.OnThread(Plain(reed, ItemKind.StrayHand), 22, 0), 10, "they have held none yet");
            // Before the Host has answered, and by another Spot of the lamp post than its lowest.
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(ThreadEnd.OnObject(new Spot(158, Ground + 2)), reed.Body));
            Swings(reed.Guest.OnThread(Plain(reed, ItemKind.StrayHand), 0, -30), 15, "on the thread");
            Assert.AreEqual((OnLampPost, 0f, -22f), (seen[1].Thread, seen[1].MovesX, seen[1].MovesY));
            Swings(Forged(Plain(reed, ItemKind.StrayHand), OnLampPost, float.NaN), 10, "no number");
            Swings(Forged(Plain(reed, ItemKind.StrayHand), OnCeiling, 22), 10, "of another thread");

            reed.Guest.LetGo(reed.Body);
            Fight(0.1);
            Blow bow = reed.Guest.OnThread(Plain(reed, ItemKind.Springbow), 9, 0, 0.1);
            Assert.AreEqual((OnLampPost, 9f), (bow.Thread, bow.MovesX), "just let go");
            reed.Guest.Use(bow, reed.Body);
            Assert.AreEqual(9f, reed.Guest.OnThread(Plain(reed, ItemKind.Springbow), 9, 0, 0.3).MovesX, "exactly then too");
            Assert.IsTrue(reed.Guest.OnThread(Plain(reed, ItemKind.Springbow), 9, 0, 0.31).Thread.IsNothing, "too long ago");
            Assert.IsTrue(reed.Guest.OnThread(Plain(reed, ItemKind.StrayHand), 9, 0, 0.1).Thread.IsNothing, "Steel only while they hang");
            Fight(0.6);
            Swings(Forged(Plain(reed, ItemKind.StrayHand), OnLampPost, 22), 10, "they let go long ago");
            reed.Guest.Use(Forged(Plain(reed, ItemKind.Springbow), OnLampPost, 22), reed.Body);
            Fight(0.4);

            CollectionAssert.AreEqual(new[] { 0f, 0f, 0f, 0f, 9f, 0f, 0f }, seen.Select(blow => blow.MovesX));
            CollectionAssert.AreEqual(new[] { default, OnLampPost, default, default, OnLampPost, default, default }, seen.Select(blow => blow.Thread));
        }
    }
}
