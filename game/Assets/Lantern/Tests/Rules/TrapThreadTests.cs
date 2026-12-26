using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The Trip thread, and the devices of a World together: docs/sandbox/places-step-3.md, "Pin organ and Trip thread",
    /// with the numbers of step-3-numbers.md, 3C.
    /// </summary>
    public sealed class TrapThreadTests
    {
        // Highest row first. P is the organ, at (4, 1). t and : are the thread, from (11, 1) to (11, 4).
        private static readonly string[] cellar =
        {
            "............................",
            "............................",
            "............................",
            "............................",
            ".......---------............",
            "............................",
            "...........t................",
            ".....------:-------.........",
            "...........:................",
            "....P......t................",
            "############################"
        };

        private static readonly Guid Ada = new Guid("11111111-1111-1111-1111-111111111111");
        private static readonly Guid Bo = new Guid("22222222-2222-2222-2222-222222222222");

        private static readonly Spot Low = new Spot(11, 1), High = new Spot(11, 4), Hole = new Spot(4, 1);

        private static World Cellar() => Draw(cellar);

        // One wide and two high, with the feet on that row.
        private static Body Stands(float x, float feet = 1) => new Body(x, feet + 1, 1, 2);

        private static TrapBody Mob(float from, float to, float feet = 1, Guid who = default) =>
            new TrapBody(TrapBodyKind.Mob, who == default ? Ada : who, Stands(from, feet), Stands(to, feet));

        private static TrapBody Player(float from, float to, TrapBodyKind kind = TrapBodyKind.Player) =>
            new TrapBody(kind, Ada, Stands(from), Stands(to), 100);

        private static readonly TrapBody[] nobody = new TrapBody[0];

        // ---- The thread

        [TestCase(10, 13, 1, true, "Walking through.")]
        [TestCase(13, 10, 1, true, "From the other side.")]
        [TestCase(10, 11.2f, 1, true, "Up to it, and a little over.")]
        [TestCase(2, 20, 1, true, "A dash that is past it in one step.")]
        [TestCase(10, 13, 4, true, "Over the upper end, which counts.")]
        [TestCase(10, 13, 4.9f, true, "Still in the cell of the upper end.")]
        [TestCase(10, 13, 5, false, "High above the upper end.")]
        [TestCase(9, 10.9f, 1, false, "Not as far as the line.")]
        [TestCase(11.5f, 14, 1, false, "Whoever stands in it has not crossed it.")]
        [TestCase(11.5f, 11.5f, 1, false, "Appearing in it is no crossing.")]
        [TestCase(8, 8, 1, false, "Standing still beside it.")]
        public void ACrossingIsComingToTheThread(float from, float to, float feet, bool crosses, string why) =>
            Assert.AreEqual(crosses, TripThread.Crosses(Low, High, Stands(from, feet), Stands(to, feet)), why);

        [TestCase(5, 2, 5, 5, true, "Falling through it.")]
        [TestCase(5, 5, 5, 5, false, "Beside its end.")]
        public void AThreadMayLieLevel(int left, int low, int x, int high, bool crosses, string why)
        {
            // Ends at (5, 3) and (9, 3): it lies along the middle of that row, from 5 to 10.
            float at = crosses ? 7 : 11;
            Assert.AreEqual(crosses,
                TripThread.Crosses(new Spot(9, 3), new Spot(5, 3), new Body(at, 6, 1, 2), new Body(at, 2, 1, 2)), why);
        }

        [Test]
        public void ABodyThatIsNowhereCrossesNothing()
        {
            Assert.IsFalse(TripThread.Crosses(Low, High, Stands(10), new Body(float.NaN, 2, 1, 2)));
            Assert.IsFalse(TripThread.Crosses(Low, High, Stands(10), new Body(float.PositiveInfinity, 2, 1, 2)));
        }

        [TestCase(11, 1, 11, 17, true, "Sixteen between the ends.")]
        [TestCase(11, 1, 27, 1, true, "Level, sixteen.")]
        [TestCase(11, 1, 11, 18, false, "Seventeen.")]
        [TestCase(11, 1, 28, 1, false, "Level, seventeen.")]
        [TestCase(11, 1, 12, 4, false, "Slanting.")]
        [TestCase(11, 1, 11, 1, false, "No length.")]
        public void AThreadIsAStraightLineOfAtMostSixteen(int x, int y, int toX, int toY, bool may, string why) =>
            Assert.AreEqual(may, TripThread.MayStretch(new Spot(x, y), new Spot(toX, toY)), why);

        // ---- The organ that a thread is tied to

        [Test]
        public void ATiedOrganDoesNotLookForItself()
        {
            var organ = new PinOrgan(Hole, true, wired: true);
            Assert.IsEmpty(organ.Passes(Cellar(), 0.02, new[] { Player(10, 6) }));
            Assert.AreEqual(PinPhase.Idle, organ.Phase);
        }

        [Test]
        public void ASignalStartsTheWarningOnce()
        {
            var organ = new PinOrgan(Hole, true, wired: true);
            var id = Guid.NewGuid();
            Assert.IsTrue(organ.Signal(id));
            Assert.AreEqual((PinPhase.Warning, id), (organ.Phase, organ.Activation));
            Assert.IsFalse(organ.Signal(Guid.NewGuid()), "At work already.");
            Assert.AreEqual(id, organ.Activation);
        }

        // ---- All the devices of a World

        private sealed class Set
        {
            public readonly WorldTraps Traps = new WorldTraps();
            public readonly World World;
            public readonly List<(double When, int Trap, PinEvent What)> News = new List<(double, int, PinEvent)>();
            public double Now;
            public Func<Spot, bool> IsNear = spot => true;

            public Set(World world = null) => World = world ?? Cellar();

            public void Run(double seconds, TrapBody[] players = null, TrapBody[] mobs = null)
            {
                for (int i = (int)Math.Round(seconds * 100); i > 0; i--)
                    Step(0.01, players, mobs);
            }

            public void Step(double seconds, TrapBody[] players = null, TrapBody[] mobs = null)
            {
                Now += seconds;
                foreach ((int trap, PinEvent what) in Traps.Passes(World, Now, seconds, players ?? nobody, mobs ?? nobody, IsNear))
                    News.Add((Now, trap, what));
            }

            public bool Cross(int thread) => Traps.Cross(thread, Now, IsNear);
            public PinPhase Phase(int organ) => Traps.Find(organ).Organ.Phase;
            public int Count(PinNews what) => News.Count(one => one.What.News == what);
        }

        // The cellar as the place has it: the thread and the organ that it is tied to.
        private static Set Tied(out int thread, out int organ, World world = null)
        {
            var set = new Set(world);
            thread = set.Traps.AddThread(Low, High);
            organ = set.Traps.AddOrgan(Hole, true, thread);
            return set;
        }

        [Test]
        public void EachDeviceHasItsOwnNumber()
        {
            Set set = Tied(out int thread, out int organ);
            Assert.AreNotEqual(thread, organ);
            Assert.Greater(Math.Min(thread, organ), 0);
            Assert.IsTrue(set.Traps.Remove(organ));
            Assert.IsNull(set.Traps.Find(organ));
            Assert.AreNotEqual(organ, set.Traps.AddOrgan(Hole, true), "No number is used twice.");
        }

        [Test]
        public void CrossingAtNothingOneAndThreeAndThreeQuartersGivesTwoWarnings()
        {
            Set set = Tied(out int thread, out int organ);
            Assert.IsTrue(set.Cross(thread));
            set.Run(1);
            Assert.IsTrue(set.Cross(thread), "The thread is ready again, and the organ uses the signal up.");
            set.Run(2.75);
            Assert.AreEqual(PinPhase.Idle, set.Phase(organ), "Ready in this very step.");
            set.Cross(thread);
            Assert.AreEqual(PinPhase.Warning, set.Phase(organ));
            set.Run(2);
            Assert.AreEqual(2 * PinOrgan.Pins, set.Count(PinNews.Fires));
        }

        [Test]
        public void ASignalDuringTheRestIsNotKeptForLater()
        {
            Set set = Tied(out int thread, out int organ);
            set.Cross(thread);
            set.Run(2);
            set.Cross(thread);
            set.Run(3);
            Assert.AreEqual(PinPhase.Idle, set.Phase(organ));
            Assert.AreEqual(PinOrgan.Pins, set.Count(PinNews.Fires));
        }

        [Test]
        public void TheThreadIsReadyASecondAfterItFired()
        {
            Set set = Tied(out int thread, out _);
            Assert.IsTrue(set.Cross(thread));
            set.Run(0.99);
            Assert.IsFalse(set.Cross(thread));
            set.Run(0.01);
            Assert.IsTrue(set.Cross(thread));
        }

        [Test]
        public void AMobThatCrossesFiresItAndASmallAnimalDoesNot()
        {
            Set set = Tied(out _, out int organ);
            var mouse = new TrapBody(TrapBodyKind.SmallAnimal, Ada, Stands(13), Stands(10));
            set.Step(0.02, mobs: new[] { mouse });
            set.Step(0.02, mobs: new[] { new TrapBody(TrapBodyKind.Ghost, Ada, Stands(13), Stands(10)) });
            Assert.AreEqual(PinPhase.Idle, set.Phase(organ));
            set.Step(0.02, mobs: new[] { Mob(13, 10) });
            Assert.AreEqual(PinPhase.Warning, set.Phase(organ));
        }

        [Test]
        public void TheStepInWhichTheThreadIsReadyAgainDoesNotCount()
        {
            Set set = Tied(out int thread, out _);
            set.Cross(thread);
            set.Run(4);
            set.Cross(thread);
            set.Run(0.99);
            set.Step(0.01, mobs: new[] { Mob(13, 10) });
            Assert.IsTrue(set.Cross(thread), "Nothing fired it in that step.");
        }

        [Test]
        public void AnUntiedOrganStillLooksForItself()
        {
            var set = new Set();
            int organ = set.Traps.AddOrgan(Hole, true);
            set.Step(0.02, players: new[] { Player(10, 6, TrapBodyKind.Ghost) });
            Assert.AreEqual(PinPhase.Idle, set.Phase(organ));
            set.Step(0.02, players: new[] { Player(10, 6) });
            Assert.AreEqual(PinPhase.Warning, set.Phase(organ));
        }

        [Test]
        public void TheStepInWhichAnOrganIsReadyDoesNotCountForItsOwnEyes()
        {
            var set = new Set();
            int organ = set.Traps.AddOrgan(Hole, true);
            set.Step(0.02, players: new[] { Player(10, 6) });
            set.Run(3.74);
            Assert.AreEqual(PinPhase.Resetting, set.Phase(organ));
            set.Step(0.01, players: new[] { Player(10, 6) });
            Assert.AreEqual(PinPhase.Idle, set.Phase(organ));
        }

        [Test]
        public void TiedOrgansGoOffAsOneAndHurtEachTargetOnce()
        {
            Set set = Tied(out int thread, out int left);
            int right = set.Traps.AddOrgan(new Spot(20, 1), false, thread);
            set.Cross(thread);
            Assert.AreNotEqual(Guid.Empty, set.Traps.Find(left).Organ.Activation);
            Assert.AreEqual(set.Traps.Find(left).Organ.Activation, set.Traps.Find(right).Organ.Activation);
            // The Mob stands between them, in reach of both.
            set.Run(2, mobs: new[] { Mob(12.5f, 12.5f) });
            Assert.AreEqual(1, set.Count(PinNews.Hits));
        }

        [Test]
        public void ATiedOrganOfAWorldWaitsForItsThread()
        {
            Set set = Tied(out _, out int organ);
            set.Step(0.02, players: new[] { Player(10, 6) });
            Assert.AreEqual(PinPhase.Idle, set.Phase(organ));
        }

        [Test]
        public void WithoutItsThreadAnOrganLooksForItselfAgain()
        {
            Set set = Tied(out int thread, out int organ);
            Assert.IsTrue(set.Traps.Remove(thread));
            Assert.AreEqual(0, set.Traps.Find(organ).TiedTo);
            set.Step(0.02, players: new[] { Player(10, 6) });
            Assert.AreEqual(PinPhase.Warning, set.Phase(organ));
        }

        // ---- Land that nobody is near

        [Test]
        public void ADeviceThatNobodyIsNearStandsStillAndItsTimeWithIt()
        {
            Set set = Tied(out int thread, out int organ);
            set.Cross(thread);
            set.Run(0.7);
            float? tip = set.Traps.Find(organ).Organ.PinAt(0);
            set.IsNear = spot => false;
            set.Run(10);
            Assert.AreEqual((PinPhase.Firing, tip), (set.Phase(organ), set.Traps.Find(organ).Organ.PinAt(0)));
            Assert.IsFalse(set.Cross(thread), "Its thread stands still too.");
            set.IsNear = spot => true;
            set.Step(0.01);
            Assert.AreEqual(tip.Value + 0.16f, set.Traps.Find(organ).Organ.PinAt(0).Value, 0.001f);
            Assert.AreEqual(set.Now - 0.71, set.Traps.Began(organ).Value, 1e-6, "Its pins are where they were.");
        }

        [TestCase(11, 4, "The far end of its thread.")]
        [TestCase(16, 1, "The end of its pins' way.")]
        public void ACircuitRunsOnlyWhileAllOfItIsNearSomebody(int x, int y, string what)
        {
            Set set = Tied(out int thread, out int organ);
            set.IsNear = spot => spot != new Spot(x, y);
            Assert.IsFalse(set.Cross(thread), what);
            Assert.AreEqual(PinPhase.Idle, set.Phase(organ), what);
        }

        // ---- At most twelve move

        // So many organs tied to one thread, one above the other.
        private static Set Many(int many, out int thread, out List<int> organs)
        {
            var set = new Set(new World(64, 64));
            thread = set.Traps.AddThread(new Spot(40, 1), new Spot(40, 4));
            organs = new List<int>();
            for (int i = 0; i < many; i++)
                organs.Add(set.Traps.AddOrgan(new Spot(4, 40 - i), true, thread));
            return set;
        }

        [Test]
        public void TheThirteenthWaitsForAPlaceAndThenWarnsInFull()
        {
            Set set = Many(13, out int thread, out List<int> organs);
            set.Cross(thread);
            // They were given from the top down, and go by the row: the highest waits.
            int last = organs[0];
            Assert.AreEqual(PinPhase.Idle, set.Phase(last));
            Assert.IsTrue(organs.Skip(1).All(one => set.Phase(one) == PinPhase.Warning));
            set.Run(1.74);
            Assert.AreEqual(PinPhase.Idle, set.Phase(last));
            set.Run(0.01);
            Assert.AreEqual(PinPhase.Warning, set.Phase(last), "A resting organ takes no place.");
            Assert.AreEqual(set.Traps.Find(organs[1]).Organ.Activation, set.Traps.Find(last).Organ.Activation);
            set.Run(0.59);
            Assert.IsNull(set.Traps.Find(last).Organ.PinAt(0));
            set.Run(0.01);
            Assert.IsNotNull(set.Traps.Find(last).Organ.PinAt(0));
        }

        [Test]
        public void InOneRowTheLeftmostGoesFirst()
        {
            var set = new Set(new World(64, 64));
            int thread = set.Traps.AddThread(new Spot(40, 1), new Spot(40, 4));
            var organs = Enumerable.Range(0, 13).Select(i => set.Traps.AddOrgan(new Spot(30 - 2 * i, 5), false, thread)).ToList();
            set.Cross(thread);
            Assert.AreEqual(PinPhase.Idle, set.Phase(organs[0]));
            Assert.AreEqual(PinPhase.Warning, set.Phase(organs[12]));
        }

        [Test]
        public void OneThatIsRemovedWhileItWaitsHoldsNobodyUp()
        {
            Set set = Many(14, out int thread, out List<int> organs);
            set.Cross(thread);
            // organs[1] is before organs[0] in the queue.
            Assert.IsTrue(set.Traps.Remove(organs[1]));
            set.Run(1.75);
            Assert.AreEqual(PinPhase.Warning, set.Phase(organs[0]));
        }

        // ---- Who says that a pin hit

        // The thread was crossed at 0 and the clock is at 1: pin 0 left at 0.6 and has gone 6.4 Blocks.
        private static Set InFlight(out int organ, World world = null, double until = 1)
        {
            Set set = Tied(out int thread, out organ, world);
            set.Cross(thread);
            set.Run(until);
            return set;
        }

        // Its near side is 3 Blocks from the muzzle: pin 0 is there at 0.7875.
        private static bool MayHit(Set set, int organ, Guid who = default, int pin = 0, float x = 8.5f, double began = 0,
            double struck = 0.8, float feet = 1) =>
            set.Traps.MayHit(organ, began, pin, who == default ? Ada : who, Stands(x, feet), struck, set.Now);

        [Test]
        public void APinThatCouldBeWhereTheySayItWasMayHit()
        {
            Set set = InFlight(out int organ);
            Assert.IsTrue(MayHit(set, organ));
        }

        [TestCase(0, 15, 0, 0.8, 1, "Too far from where the pin was.")]
        [TestCase(0, 5.5f, 0, 0.8, 1, "The pin was past them.")]
        [TestCase(0, 8.5f, 0, 0.8, 4, "A row above.")]
        [TestCase(4, 8.5f, 0, 0.8, 1, "That pin had not left.")]
        [TestCase(5, 8.5f, 0, 0.8, 1, "There is no sixth pin.")]
        [TestCase(-1, 8.5f, 0, 0.8, 1, "Nor one before the first.")]
        [TestCase(0, 8.5f, 0.5, 0.8, 1, "Another time that it went off.")]
        [TestCase(0, 8.5f, 0, 1.2, 1, "That is still to come.")]
        [TestCase(0, 8.5f, 0, double.NaN, 1, "No time.")]
        [TestCase(0, 16, 0, 1.3, 1, "Where the pin will only be, further ahead than clocks differ.")]
        [TestCase(4, 6, 0, 0.8, 1, "Right at the muzzle, before that pin had left.")]
        public void AClaimThatCannotBeIsRefused(int pin, float x, double began, double struck, float feet, string why)
        {
            Set set = InFlight(out int organ);
            Assert.IsFalse(MayHit(set, organ, pin: pin, x: x, began: began, struck: struck, feet: feet), why);
        }

        [Test]
        public void APinThatHitStopsForEverybodyAndHitsOnce()
        {
            Set set = InFlight(out int organ);
            set.Traps.Hits(organ, 0, 0, Ada, 0.8);
            Assert.IsNull(set.Traps.Find(organ).Organ.PinAt(0));
            Assert.IsNotNull(set.Traps.Find(organ).Organ.PinAt(1));
            Assert.IsFalse(MayHit(set, organ), "The same claim again.");
            Assert.IsFalse(MayHit(set, organ, Bo), "The first to reach the Host has it.");
            Assert.IsFalse(MayHit(set, organ, pin: 1, struck: 0.9), "One hit in one activation.");
            Assert.IsTrue(MayHit(set, organ, Bo, pin: 1, struck: 0.9));
            CollectionAssert.AreEqual(new[] { Ada }, set.Traps.Find(organ).Organ.Save().Hit);
        }

        [Test]
        public void TiedOrgansShareWhoWasHit()
        {
            Set set = Tied(out int thread, out int organ);
            int second = set.Traps.AddOrgan(new Spot(2, 1), true, thread);
            set.Cross(thread);
            set.Run(1);
            set.Traps.Hits(organ, 0, 0, Ada, 0.8);
            Assert.IsFalse(MayHit(set, second, struck: 0.9));
        }

        [Test]
        public void APinThatAWallStoppedHitsNobodyBehindIt()
        {
            World world = Cellar();
            world[new Spot(7, 1)] = new Block(BlockKind.Stone);
            Set set = InFlight(out int organ, world);
            Assert.IsNull(set.Traps.Find(organ).Organ.PinAt(0));
            Assert.IsFalse(MayHit(set, organ));
            Assert.IsTrue(MayHit(set, organ, x: 6, struck: 0.65), "Before the wall it may, though the pin is gone.");
        }

        [Test]
        public void NewsOfAHitMayBeThreeSecondsLate()
        {
            Set set = InFlight(out int organ, until: 3.7);
            Assert.IsTrue(MayHit(set, organ));
            set.Run(0.2);
            Assert.AreEqual(PinPhase.Idle, set.Phase(organ));
            Assert.IsFalse(MayHit(set, organ));
        }

        [Test]
        public void AClaimIsStillGoodJustAfterTheOrganIsReadyAgain()
        {
            Set set = InFlight(out int organ, until: 3.76);
            Assert.AreEqual(PinPhase.Idle, set.Phase(organ));
            Assert.IsFalse(MayHit(set, organ, struck: 0.75), "Too late.");
            Assert.IsTrue(set.Traps.MayHit(organ, 0, 0, Ada, Stands(8.5f), 0.8, set.Now));
        }

        // ---- The ground under it

        [TestCase(4, 0, "Under the organ.")]
        [TestCase(11, 0, "Under the lower end of the thread.")]
        public void ADeviceGoesWithTheBlockThatItStandsOn(int x, int y, string what)
        {
            Set set = Tied(out int thread, out int organ);
            var spot = new Spot(x, y);
            set.Traps.GroundChanged(set.World, spot);
            Assert.AreEqual(2, set.Traps.All.Count, "The Block is still there.");
            set.World[spot] = default;
            set.Traps.GroundChanged(set.World, spot);
            Assert.AreEqual(1, set.Traps.All.Count, what);
            Assert.IsNull(set.Traps.Find(x == 4 ? organ : thread));
        }

        [TestCase(5, true, "Under one end.")]
        [TestCase(9, true, "Under the other.")]
        [TestCase(7, false, "Under its middle, on which it does not stand.")]
        public void ALevelThreadStandsUnderItsTwoEnds(int x, bool goes, string what)
        {
            var set = new Set();
            set.Traps.AddThread(new Spot(5, 1), new Spot(9, 1));
            set.World[new Spot(x, 0)] = default;
            set.Traps.GroundChanged(set.World, new Spot(x, 0));
            Assert.AreEqual(goes ? 0 : 1, set.Traps.All.Count, what);
        }

        // ---- What a save keeps

        private static Set Reloaded(Set set, byte[] bytes = null)
        {
            var again = new Set(set.World) { Now = 100 };
            again.Traps.Unpack(bytes ?? set.Traps.Pack());
            return again;
        }

        [Test]
        public void ASaveGoesOnFromWhereItWas()
        {
            Set set = InFlight(out int organ, until: 0.9);
            set.Traps.Hits(organ, 0, 0, Ada, 0.8);
            Set again = Reloaded(set);
            Assert.AreEqual(set.Traps.All.Count, again.Traps.All.Count);
            Assert.AreEqual((set.Phase(organ), set.Traps.Find(organ).TiedTo, set.Traps.Find(organ).Organ.PinAt(1)),
                (again.Phase(organ), again.Traps.Find(organ).TiedTo, again.Traps.Find(organ).Organ.PinAt(1)));
            again.Step(0.01);
            Assert.AreEqual(again.Now - 0.91, again.Traps.Began(organ).Value, 1e-6);
            Assert.IsFalse(again.Traps.MayHit(organ, again.Traps.Began(organ).Value, 1, Ada, Stands(8.5f),
                again.Traps.Began(organ).Value + 0.9, again.Now), "Ada was hit already.");
            Assert.IsFalse(again.Traps.MayHit(organ, again.Traps.Began(organ).Value, 0, Bo, Stands(8.5f),
                again.Traps.Began(organ).Value + 0.8, again.Now), "That pin had hit before the save.");
            Assert.IsTrue(again.Traps.MayHit(organ, again.Traps.Began(organ).Value, 1, Bo, Stands(8.5f),
                again.Traps.Began(organ).Value + 0.9, again.Now));
            int thread = again.Traps.Find(organ).TiedTo;
            Assert.IsFalse(again.Cross(thread), "The thread is still resting.");
        }

        [Test]
        public void TheQueueIsSaved()
        {
            Set set = Many(13, out int thread, out List<int> organs);
            set.Cross(thread);
            Set again = Reloaded(set);
            again.Run(1.75);
            Assert.AreEqual(PinPhase.Warning, again.Phase(organs[0]));
        }

        [Test]
        public void ADamagedDeviceOpensAsANewIdleOne()
        {
            Set set = InFlight(out int organ);
            byte[] bytes = set.Traps.Pack();
            // The activation id is the only thing of which the bytes are known here: a busy organ without one is damaged.
            byte[] id = set.Traps.Find(organ).Organ.Activation.ToByteArray();
            int at = Enumerable.Range(0, bytes.Length - 15).First(i => bytes.Skip(i).Take(16).SequenceEqual(id));
            Array.Clear(bytes, at, 16);
            Set again = Reloaded(set, bytes);
            Assert.AreEqual((2, PinPhase.Idle), (again.Traps.All.Count, again.Phase(organ)));
            Assert.AreEqual((Hole, true), (again.Traps.Find(organ).At, again.Traps.Find(organ).FacesRight));
        }

        [Test]
        public void NoDevicesAreSavedAsNone()
        {
            var again = new WorldTraps();
            again.Unpack(new WorldTraps().Pack());
            Assert.IsEmpty(again.All);
        }
    }
}
