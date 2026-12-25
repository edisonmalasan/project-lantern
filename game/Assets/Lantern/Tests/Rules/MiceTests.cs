using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The Button Mice by themselves: docs/sandbox/weapons-by-step.md, "Button Mice, exactly" (2P).</summary>
    public sealed class MiceTests
    {
        private const int Anna = 1;
        private const double Tick = 0.02;

        private World world;
        private Helpers helpers;
        private IReadOnlyList<Helper> mice;
        private Body owner;
        private double now;
        private readonly List<(int Mob, Body Body)> mobs = new List<(int, Body)>();
        private readonly Dictionary<Helper, HelperErrand> errands = new Dictionary<Helper, HelperErrand>();
        private readonly Dictionary<Helper, HelperStep> last = new Dictionary<Helper, HelperStep>();
        private readonly List<(int Mouse, int Mob, int Damage)> hits = new List<(int, int, int)>();

        // Flat ground: its top is at height 1. Anna stands at 30.5 and looks to the right.
        [SetUp]
        public void FlatGround()
        {
            world = new World(80, 30);
            for (int x = 0; x < 80; x++)
                world[new Spot(x, 0)] = new Block(BlockKind.Stone);
            helpers = new Helpers();
            owner = At(30.5f);
            now = 100;
            mobs.Clear();
            errands.Clear();
            last.Clear();
            hits.Clear();
            helpers.Call(Anna, HelperKind.ButtonMice);
            mice = helpers.AllOf(Anna);
            Run(Tick);
        }

        private static Body At(float x, float feet = 1f) => new Body(x, feet + 0.4f, 0.8f, 0.8f);

        private void Wall(int x, int high)
        {
            for (int y = 1; y <= high; y++)
                world[new Spot(x, y)] = new Block(BlockKind.Stone);
        }

        private void Run(double seconds, Action everyTick = null)
        {
            for (int ticks = (int)Math.Round(seconds / Tick); ticks > 0; ticks--)
            {
                now += Tick;
                foreach (Helper mouse in mice)
                {
                    last[mouse] = mouse.Step(world, new HelperOwner(owner, false), mobs, now, Tick,
                        errands.TryGetValue(mouse, out HelperErrand errand) ? errand : (HelperErrand?)null, mice);
                    hits.AddRange(last[mouse].Hits.Select(hit => (mouse.Number, hit.Mob, hit.Damage)));
                }
                everyTick?.Invoke();
            }
        }

        private void Until(Func<bool> holds, double most = 10)
        {
            for (double end = now + most; !holds(); Run(Tick))
                Assert.Less(now, end, "It did not happen.");
        }

        // ---- The sheet

        private static double[] Says(string pattern)
        {
            string sheet = Sheets.Read("docs/sandbox/weapons-by-step.md");
            string own = sheet.Substring(sheet.IndexOf("#### Button Mice, exactly", StringComparison.Ordinal));
            own = own.Substring(0, own.IndexOf("**The seven of the lands**", StringComparison.Ordinal)).Replace("*", "");
            Match said = Regex.Match(own, pattern);
            Assert.IsTrue(said.Success, $"The sheet no longer says: {pattern}");
            return said.Groups.Cast<Group>().Skip(1).Select(group => double.Parse(group.Value, CultureInfo.InvariantCulture)).ToArray();
        }

        private static double[] Round(params double[] numbers) => numbers.Select(number => Math.Round(number, 3)).ToArray();

        [Test]
        public void TheirNumbersAreTheSheets()
        {
            HelperKind mice = HelperKind.ButtonMice, kettle = HelperKind.WalkingKettle;
            Assert.AreSame(mice, HelperKind.Find(ItemKind.ButtonMice));
            CollectionAssert.AreEqual(Says("Each ([0-9.]+) × ([0-9.]+)\\. They run ([0-9]+), jump ([0-9]+), and trot ([0-9.]+), ([0-9.]+) and ([0-9.]+) behind"),
                Round(mice.Width, mice.Height, mice.Speed, mice.JumpHeight, mice.TrotsBehind, mice.TrotsBehind + mice.Apart, mice.TrotsBehind + 2 * mice.Apart));
            CollectionAssert.AreEqual(Says("nearest Mob within ([0-9]+) of you"), Round(mice.Sight));
            CollectionAssert.AreEqual(Says("Start ([0-9.]+), hit ([0-9.]+), rest ([0-9.]+), ([0-9]+) damage, ([0-9.]+) far"),
                Round(mice.Start, mice.Hit, mice.Rest, mice.Damage, mice.Reach));
            CollectionAssert.AreEqual(Says("The ([0-9]+)th bite"), Round(Mice.BitesToUnscrew));
            CollectionAssert.AreEqual(Says("a loose thing within ([0-9]+) of you"), Round(Mice.FetchFar));
            CollectionAssert.AreEqual(Says("when the mouse is within ([0-9]+) of you"), Round(HelperErrand.Near));
            CollectionAssert.AreEqual(Says("left alone for ([0-9]+) s"), Round(Mice.LeftAlone));
            CollectionAssert.AreEqual(Says("Point at a friend within ([0-9]+) \\(mouse within ([0-9]+) of them, or the right stick within ([0-9]+) degrees"),
                Round(Mice.SendFar, Mice.PointNear, Mice.PointWithin));
            CollectionAssert.AreEqual(Says("more than ([0-9]+) from you: the mouse brings it back"), Round(Mice.LostFar));
            CollectionAssert.AreEqual(Says("Stuck for ([0-9]+) s: steam"), Round(mice.StuckAfter));
            Assert.AreEqual((3, true, 0), (mice.Many, mice.Fetches, mice.HitsToBoil));
            // Where nothing is said, a mouse does what the Kettle does.
            Assert.AreEqual((kettle.Leash, kettle.LeftAlone, kettle.StandsWithin, kettle.OrderFar, kettle.Guards, kettle.OrderLasts),
                (mice.Leash, mice.LeftAlone, mice.StandsWithin, mice.OrderFar, mice.Guards, mice.OrderLasts));
            Assert.AreEqual((1, false), (kettle.Many, kettle.Fetches));

            Match baton = Regex.Match(Sheets.Read("docs/sandbox/weapons-by-step.md"), "3 times a second, ([0-9.]+) far: ([0-9]+),");
            Weapon weapon = Weapon.Find(ItemKind.ButtonMice);
            Assert.AreEqual((HandStyle.Baton, 1), (weapon.Style, weapon.Strengths));
            Assert.AreEqual((baton.Groups[1].Value, baton.Groups[2].Value),
                (weapon.Of(1).Reach.ToString(CultureInfo.InvariantCulture), weapon.Of(1).Damage.ToString()));
            Assert.AreEqual(1 / 3.0, weapon.Start + weapon.Hit + weapon.Rest, 0.01);
        }

        // ---- Three of them

        [Test]
        public void ThreeComeAtOneCallAndTrotOneBehindTheOther()
        {
            CollectionAssert.AreEqual(new[] { 0, 1, 2 }, mice.Select(mouse => mouse.Number));
            Assert.AreSame(mice[0], helpers.Of(Anna));
            Assert.AreSame(mice[0], helpers.Call(Anna, HelperKind.ButtonMice), "they are out already");
            Assert.AreEqual(3, helpers.All.Count);
            CollectionAssert.AreEqual(new[] { Anna }, helpers.Owners);
            owner = At(40.5f);
            Run(4);
            Assert.AreEqual(39.5f, mice[0].X, 0.06f);
            Assert.AreEqual(38.9f, mice[1].X, 0.06f);
            Assert.AreEqual(38.3f, mice[2].X, 0.06f);
            Assert.IsTrue(helpers.Remove(Anna));
            CollectionAssert.IsEmpty(helpers.All);
        }

        [Test]
        public void EachTakesAMobThatNoOtherHasAndOnlyWithFewerDoTheyShare()
        {
            mobs.AddRange(new[] { (5, At(33.5f)), (6, At(35.5f)), (7, At(37.5f)) });
            Run(0.1);
            CollectionAssert.AreEquivalent(new[] { 5, 6, 7 }, mice.Select(mouse => mouse.Target.Value));
            // Each stays with its own.
            int?[] had = mice.Select(mouse => mouse.Target).ToArray();
            Run(2, () => CollectionAssert.AreEqual(had, mice.Select(mouse => mouse.Target)));
            mobs.RemoveAt(2);
            Run(1.2);
            CollectionAssert.AreEquivalent(new[] { 5, 6 }, mice.Select(mouse => mouse.Target.Value).Distinct());
            mobs.RemoveAt(1);
            Run(1.2);
            CollectionAssert.AreEqual(new int?[] { 5, 5, 5 }, mice.Select(mouse => mouse.Target));
            mobs.Clear();
            Run(1.2);
            CollectionAssert.AreEqual(new int?[3], mice.Select(mouse => mouse.Target));
        }

        [Test]
        public void TheMarkedMobIsForAllThreeAndSoIsAnOrder()
        {
            mobs.AddRange(new[] { (5, At(32.5f)), (6, At(34.5f)), (7, At(36.5f)) });
            helpers.Mark(Anna, 7);
            Run(1.5);
            CollectionAssert.AreEqual(new int?[] { 7, 7, 7 }, mice.Select(mouse => mouse.Target));
            mobs.Clear();
            foreach (Helper mouse in mice)
                mouse.Order(new Spot(25, 1), now);
            Run(3);
            foreach (Helper mouse in mice)
                Assert.AreEqual(25.5f, mouse.X, 0.06f);
        }

        [Test]
        public void ABiteIsFourAndEachMouseBitesOnceASecond()
        {
            mobs.Add((5, At(32.5f)));
            Until(() => hits.Select(hit => hit.Mouse).Distinct().Count() == 3);
            hits.Clear();
            Run(5);
            Assert.That(hits.Count, Is.InRange(14, 16));
            CollectionAssert.AreEqual(new[] { (5, 4) }, hits.Select(hit => (hit.Mob, hit.Damage)).Distinct());
        }

        [Test]
        public void EachGetsStuckAndSteamsForItself()
        {
            Wall(40, 8);
            mobs.Add((5, At(42.5f)));
            owner = At(38.5f);
            Run(1);
            helpers.Mark(Anna, 5);
            byte[] before = mice.Select(mouse => mouse.Steams).ToArray();
            // Only the first has somewhere else to be.
            errands[mice[0]] = new HelperErrand(owner, first: true);
            Run(2.5);
            Assert.AreEqual(before[0], mice[0].Steams);
            Assert.Greater(mice[1].Steams, before[1]);
            Assert.Greater(mice[2].Steams, before[2]);
        }

        // ---- Errands

        [Test]
        public void ItRunsToAThingAndSaysWhenItIsThere()
        {
            var thing = new Body(37.5f, 1.5f, 0, 0);
            errands[mice[1]] = new HelperErrand(thing, first: false);
            Until(() => last[mice[1]].Arrived, 3);
            Assert.AreEqual(1, Math.Abs(mice[1].X - 37.5f), 0.2f);
            Assert.IsFalse(last[mice[0]].Arrived);
        }

        [Test]
        public void AMobAndAnOrderComeBeforeAThingButNotBeforeWhatIsInItsMouth([Values] bool isInItsMouth, [Values] bool isOrdered)
        {
            if (isOrdered)
                mice[0].Order(new Spot(38, 1), now);
            else
                mobs.Add((5, At(38.5f)));
            errands[mice[0]] = new HelperErrand(new Body(24.5f, 1.5f, 0, 0), isInItsMouth);
            Run(1.5);
            Assert.AreEqual(isInItsMouth, last[mice[0]].Arrived);
            Assert.AreEqual(isInItsMouth ? 25.4f : 38.5f, mice[0].X, 1.2f);
            Assert.AreEqual(isInItsMouth || isOrdered ? (int?)null : 5, mice[0].Target);
        }

        [Test]
        public void ItReachesNothingThroughABlock()
        {
            Wall(35, 8);
            // In the wall, 0.75 from where the mouse stands before it.
            errands[mice[0]] = new HelperErrand(new Body(35.5f, 1.5f, 0, 0), first: false);
            bool arrived = false, stuck = false;
            Run(3, () =>
            {
                arrived |= last[mice[0]].Arrived;
                stuck |= last[mice[0]].StuckOnErrand;
            });
            Assert.AreEqual((false, true), (arrived, stuck));
        }

        [Test]
        public void StuckOnTheWayToAFriendItSteamsToThemAndElseToItsPlayer([Values] bool toAFriend)
        {
            Wall(40, 8);
            Body friend = At(50.5f);
            errands[mice[0]] = toAFriend
                ? new HelperErrand(friend, true, new HelperOwner(friend, false))
                : new HelperErrand(friend, true);
            Until(() => last[mice[0]].StuckOnErrand, 5);
            Assert.IsTrue(last[mice[0]].Steamed);
            Assert.AreEqual(toAFriend ? 49.5f : 29.5f, mice[0].X, 0.01f);
            // More than 15 from its player, and it is there still.
            Run(Tick);
            Assert.AreEqual(toAFriend, last[mice[0]].Arrived);
            // With nothing to bring any longer it comes back at once.
            errands.Clear();
            Run(Tick);
            Assert.AreEqual(30.5f, mice[0].X, 1.01f);
        }

        [Test]
        public void AMobOnTheWayDoesNotCountAsAnErrandItGotStuckOn()
        {
            Wall(40, 8);
            owner = At(38.5f);
            mobs.Add((5, At(42.5f)));
            helpers.Mark(Anna, 5);
            errands[mice[0]] = new HelperErrand(new Body(33.5f, 1.5f, 0, 0), first: false);
            byte before = mice[0].Steams;
            Until(() => mice[0].Steams > before, 4);
            Assert.IsFalse(last[mice[0]].StuckOnErrand);
        }

        // ---- Whom one points at

        [Test]
        public void TheMousePointsAtTheFriendNextToItWhoIsNearEnough()
        {
            var friends = new[] { (2, At(36.5f)), (3, At(38.5f)), (4, At(46f)) };
            Assert.AreEqual(2, Mice.FriendAt(owner, 36.5f, 1.4f, friends));
            Assert.AreEqual(3, Mice.FriendAt(owner, 37.8f, 1.4f, friends), "the nearer of two");
            Assert.AreEqual(3, Mice.FriendAt(owner, 37.8f, 1.4f, Enumerable.Reverse(friends)), "in whatever order");
            Assert.AreEqual(3, Mice.FriendAt(owner, 39.8f, 1.4f, friends), "0.9 beside them");
            Assert.IsNull(Mice.FriendAt(owner, 40.1f, 1.4f, friends), "1.2 beside them");
            Assert.IsNull(Mice.FriendAt(owner, 46f, 1.4f, friends), "15.5 away");
            Assert.IsNull(Mice.FriendAt(owner, 30f, 9f, friends));
        }

        [Test]
        public void TheStickPointsAtTheFriendWhoseDirectionIsNearestToIt()
        {
            (int, Body) At20(int number, double degrees, float far) => (number, new Body(
                owner.X + far * (float)Math.Cos(degrees * Math.PI / 180), owner.Y + far * (float)Math.Sin(degrees * Math.PI / 180), 0.8f, 0.8f));
            Assert.AreEqual(2, Mice.FriendToward(owner, 1, 0, new[] { At20(2, 19, 10) }));
            Assert.AreEqual(2, Mice.FriendToward(owner, 0.3f, 0, new[] { At20(2, -19, 14.9f) }));
            Assert.IsNull(Mice.FriendToward(owner, 1, 0, new[] { At20(2, 21, 10) }));
            Assert.IsNull(Mice.FriendToward(owner, 1, 0, new[] { At20(2, 180, 10) }), "behind them");
            Assert.IsNull(Mice.FriendToward(owner, 1, 0, new[] { At20(2, 0, 15.2f) }), "too far");
            Assert.AreEqual(3, Mice.FriendToward(owner, 1, 0, new[] { At20(2, 12, 5), At20(3, -6, 12) }));
            Assert.AreEqual(3, Mice.FriendToward(owner, 1, 0, new[] { At20(3, -6, 12), At20(2, 12, 5) }), "in whatever order");
            Assert.IsNull(Mice.FriendToward(owner, 0, 0, new[] { At20(2, 0, 5) }), "the stick is let go");
        }

        // ---- The bites

        [Test]
        public void TheEighthBiteCountsOnceForEachCharacterAndMob()
        {
            var bites = new MouseBites();
            Guid anna = Guid.NewGuid(), ben = Guid.NewGuid();
            for (int bite = 1; bite <= 17; bite++)
            {
                Assert.AreEqual(bite == 8, bites.Bite(5, anna), $"bite {bite}");
                Assert.AreEqual(bite == 8, bites.Bite(5, ben), $"bite {bite} of the other's");
                Assert.AreEqual(bite == 8, bites.Bite(6, anna), $"bite {bite} on another");
            }
            bites.Gone(5);
            for (int bite = 1; bite <= 8; bite++)
                Assert.AreEqual((bite == 8, false), (bites.Bite(5, anna), bites.Bite(6, anna)));
        }
    }
}
