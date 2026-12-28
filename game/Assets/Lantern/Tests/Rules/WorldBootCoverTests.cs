using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        // Try the very same kick again, before the clock advances. A hidden hit must spend nothing.
        private void BehindDoor(Pc wick, int x, Action<bool> tryHit)
        {
            var door = new Spot(x, Ground);
            objects.Put(new WorldObject(ObjectKind.Door, door));
            tryHit(false);
            Assert.AreEqual(Refusal.None, wick.Guest.UseDoor(door, true, wick.Body));
            Assert.IsFalse(objects.IsShutDoor(door));
            tryHit(true);
        }

        [Test]
        public void TheBootMustSeeSomeOfTheNoose()
        {
            var (_, _, id) = CaughtBefore(Boot);
            Pc wick = JoinedHere(9, 167.5f, Armed(Boot));
            Blow kick = Kicks(wick, -1f, 0, true);
            var answers = AnswersOf(wick);
            BehindDoor(wick, 166, open =>
            {
                Hit(wick, kick, HitTarget.Mob(id, Camel.Rope));
                Assert.AreEqual(open ? HitRefusal.None : HitRefusal.TooFar, answers.Last().Answer.Refusal);
                Assert.AreEqual(open ? MobAct.Rests : MobAct.Tight, Mobs[id].Act);
            });
        }

        [Test]
        public void TheBootCanCutALaterKnotWhenTheMouthIsHidden()
        {
            var (_, _, id) = CaughtBefore(Boot);
            Pc wick = JoinedHere(9, 164.5f, Armed(Boot));
            objects.Put(new WorldObject(ObjectKind.Door, new Spot(162, Ground)));
            Kicks(wick, -1, 0, true, HitTarget.Mob(id, Camel.Rope));
            Assert.AreEqual(MobAct.Rests, Mobs[id].Act);
        }

        [Test]
        public void TheBootMustSeeTheWhistlingKettle()
        {
            Pc reed = Owner(), wick = Kicker(true);
            Helper kettle = Boil(reed);
            int door = (int)Math.Floor(kettle.X) - 2;
            Move(wick, door - 0.5f);
            Blow kick = Kicks(wick);
            BehindDoor(wick, door, open =>
            {
                wick.Guest.Kick(kick.Use, reed.Player, wick.Body);
                Assert.AreEqual(open ? HelperMood.Flies : HelperMood.Whistles, kettle.Mood);
            });
        }

        [Test]
        public void TheBootMustSeeTheFlameBeforeItLeaps()
        {
            Pc wick = Kicker(true);
            var wall = new Spot(163, Ground);
            truth[wall] = new Block(BlockKind.Stone);
            Dummy(162.4f);
            Fight(0.1);
            Assert.IsTrue(host.Weapons.Flames.Stick(truth, wick.Player, wall, CellSide.Left, now));
            Blow kick = Kicks(wick);
            int leaps = 0;
            wick.Guest.FlameLeaps += _ => leaps++;
            BehindDoor(wick, 161, open =>
            {
                wick.Guest.HitFlame(kick.Use, wall, CellSide.Left, wick.Body);
                Assert.AreEqual(open ? 1 : 0, leaps);
                Assert.AreEqual(!open, host.Weapons.Flames.Of(truth, wall, CellSide.Left, now).HasValue);
            });
        }

        [Test]
        public void TheBootMustSeeTheStoneBeforeItBatsIt([Values] bool reportedNearer)
        {
            Pc wick = Kicker(true), reed = JoinedHere(2, 162.5f, Armed(ItemKind.NineSkips));
            Fight(0.1);
            Blow stone = Swing(reed, ItemKind.NineSkips);
            Blow kick = Kicks(wick);
            int turns = 0;
            reed.Guest.Turned += (_, _, _) => turns++;
            BehindDoor(wick, 161, open =>
            {
                // The line allows a little disagreement. The stone itself is behind the door either way.
                float said = reportedNearer ? wick.Body.X : stone.X;
                var bat = new StoneBat(wick.Player, said, stone.Y, 1, 0, false, now + SkipStone.Held, 0);
                wick.Guest.Bat(kick.Use, reed.Player, stone.Use, 0, bat, wick.Body);
                Assert.AreEqual(open ? 1 : 0, turns);
            });
        }

        [Test]
        public void TheBootMustSeeTheLetterBeforeItTurnsIt()
        {
            Pc wick = Kicker(true);
            int id = ThrowLetters(0.7);
            HurtBy by = HurtBy.Mob(id, Mobs[id]);
            Blow kick = Kicks(wick);
            var answers = new List<LetterTurn>();
            wick.Guest.LetterTurned += answers.Add;
            BehindDoor(wick, 161, open =>
            {
                wick.Guest.ReturnLetter(by, kick, 2, now, wick.Body);
                Assert.AreEqual(open ? LetterAction.Turned : LetterAction.Refused, answers.Last().Action);
            });
        }
    }
}
