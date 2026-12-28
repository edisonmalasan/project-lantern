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

        [TestCase("wall")]
        [TestCase("door")]
        [TestCase("clear")]
        public void AStoneBattedByTheBootCannotJumpAcrossCover(string between)
        {
            Pc wick = Kicker(true), reed = JoinedHere(2, 160.5f, Armed(ItemKind.NineSkips));
            Fight(0.1);
            var spot = new Spot(161, Ground);
            if (between == "wall")
                truth[spot] = new Block(BlockKind.Stone);
            if (between == "door")
                objects.Put(new WorldObject(ObjectKind.Door, spot));
            Blow thrown = Swing(reed, ItemKind.NineSkips);
            Blow kick = Kicks(wick, -1f, 0, true);
            var told = new List<StoneBat>();
            reed.Guest.Turned += (_, _, bat) => told.Add(bat);
            double leaves = now + SkipStone.Held;
            var said = new StoneBat(wick.Player, 162.5f, thrown.Y + 0.2f, -1, 0, true, leaves, 0);
            wick.Guest.Bat(kick.Use, reed.Player, thrown.Use, 0, said, wick.Body);

            float x = between == "clear" ? said.X : thrown.X;
            float y = between == "clear" ? said.Y : thrown.Y;
            SkipStone stone = host.Weapons.StoneOf(reed.Player, thrown.Use);
            StoneState held = stone.At(truth, leaves - 0.05);
            Assert.AreEqual((x, y), (held.X, held.Y));
            StoneState flying = stone.At(truth, leaves + 0.01);
            Assert.AreEqual(x - stone.Speed * 0.01, flying.X, 0.001);
            Assert.AreEqual(y, flying.Y, 0.01);
            Assert.AreEqual((x, y), (told.Single().X, told.Single().Y));
        }

        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        public void TheBootMustSeeARealPlaceOfTheMob(bool firstVisible, bool lastVisible)
        {
            Pc wick = Kicker(true);
            truth[new Spot(161, Ground)] = new Block(BlockKind.Stone);
            int mob = Dummy(162.9f, up: firstVisible ? 1.9f : 1.4f);
            Fight(0.1);
            // The old left edge and the new top make a visible corner even when both bodies are hidden.
            Mobs.Set(mob, Mobs[mob].At(lastVisible ? 162.9f : 163.4f, Ground + 1.9f, true));
            var answers = AnswersOf(wick);
            Kicks(wick, mob);
            bool seen = firstVisible || lastVisible;
            Assert.AreEqual(seen ? HitRefusal.None : HitRefusal.NothingThere, answers.Single().Answer.Refusal);
            Assert.AreEqual(seen ? 59_990 : 60_000, Mobs[mob].Health);
        }

        [Test]
        public void TheBootCannotKickTheEmptyCornerOfAJumpingKettlesTrail()
        {
            Pc reed = Owner(), wick = Kicker(true);
            Helper kettle = Boil(reed);
            kettle.Order(new Spot(162, Ground), now);
            Fight(1.1);
            Assert.AreEqual(162.5f, kettle.X, 0.06);
            truth[new Spot(161, Ground)] = new Block(BlockKind.Stone);
            truth[new Spot(163, Ground)] = new Block(BlockKind.Stone);
            kettle.Order(new Spot(165, Ground), now);
            TickAt(now + 0.11);
            Assert.Greater(kettle.X, 162.8f);
            Assert.Greater(kettle.Y, Ground + 2);
            Blow kick = Kicks(wick);
            wick.Guest.Kick(kick.Use, reed.Player, wick.Body);
            Assert.AreEqual(HelperMood.Whistles, kettle.Mood);
            truth[new Spot(161, Ground)] = default;
            wick.Guest.Kick(kick.Use, reed.Player, wick.Body);
            Assert.AreEqual(HelperMood.Flies, kettle.Mood);
        }

        [Test]
        public void TheBootCanKickWhereTheKettleWasVisible()
        {
            Pc reed = Owner(), wick = Kicker(true);
            Helper kettle = Boil(reed);
            kettle.Order(new Spot(160, Ground), now);
            Fight(1);
            kettle.Order(new Spot(163, Ground), now);
            Fight(0.32);
            Assert.Greater(kettle.X, 163);
            objects.Put(new WorldObject(ObjectKind.Door, new Spot(161, Ground)));
            wick.Guest.Kick(Kicks(wick).Use, reed.Player, wick.Body);
            Assert.AreEqual(HelperMood.Flies, kettle.Mood);
        }

        [Test]
        public void TheBootBatterHearsOnlyOfACorrectedPlace([Values] bool wall)
        {
            if (wall)
                Wall(161);
            Pc wick = Kicker(false), reed = JoinedHere(2, 160.5f, Armed(ItemKind.NineSkips));
            var heard = new List<StoneBat>();
            reed.Guest.Turned += (_, _, bat) => heard.Add(bat);
            Blow thrown = Swing(reed, ItemKind.NineSkips);
            Blow kick = Kicks(wick, -1f, 0, true);
            var said = new StoneBat(wick.Player, 162.5f, thrown.Y, -1, 0, true, now + SkipStone.Held, 0);
            var mine = new SkipStone(thrown);
            mine.Bat(wick.Guest.World, wick.Player, said.X, said.Y, -1, 0, true, said.Leaves, 0);
            float speed = mine.Speed;
            int turns = 0, corrections = 0;
            wick.Guest.Turned += (_, _, _) => turns++;
            wick.Guest.BatCorrected += (thrower, use, flight, bat) =>
            {
                Assert.AreEqual((reed.Player, thrown.Use, 1), (thrower, use, flight));
                if (mine.CorrectBat(flight, bat))
                    corrections++;
            };
            wick.Guest.Bat(kick.Use, reed.Player, thrown.Use, 0, said, wick.Body);
            Fight(0.3, () => mine.FlyTo(wick.Guest.World, now));
            Assert.AreEqual(wall ? thrown.X : said.X, heard.Single().X);
            byte[][] replies = wick.ToGuest.Sent.Where(message => message[0] == 95).ToArray();
            Assert.AreEqual(wall ? 1 : 0, replies.Length);
            if (wall)
                wick.Guest.Hear(replies.Single());
            Assert.AreEqual((0, wall ? 1 : 0, 1, speed), (turns, corrections, mine.Flight, mine.Speed));
            SkipStone actual = host.Weapons.StoneOf(reed.Player, thrown.Use);
            Assert.AreEqual(actual.At(truth, now), mine.At(wick.Guest.World, now));
            Assert.AreEqual(heard.Single().X, mine.At(wick.Guest.World, said.Leaves - 0.05).X);

            int mob = Dummy(mine.At(wick.Guest.World, now).X);
            var answers = AnswersOf(wick);
            wick.Guest.Hit(new WeaponHit(reed.Player, thrown.Use, HitTarget.Mob(mob), now, flight: mine.Flight), now, wick.Body);
            Fight(0.35);
            Assert.AreEqual(HitRefusal.None, answers.Single().Answer.Refusal);
            Assert.Less(Mobs[mob].Health, 60_000);
        }
    }
}
