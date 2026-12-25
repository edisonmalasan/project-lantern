using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>The Umbrella Bat, held to docs/sandbox/first-lands-mobs.md (#85).</summary>
    public sealed class UmbrellaBatTests
    {
        private static readonly Mob Its = Mob.Of(MobKind.UmbrellaBat);
        private const double Tick = 0.02;
        // The floor is five thick, and nine over it is a ceiling of stone from 10 to 40. The bat hangs in column 20.
        private const int Floor = 5, Ceiling = 14;
        private static readonly Spot Perch = new Spot(20, Ceiling - 2);
        private static readonly SeenPlayer Under = Someone(21);

        private World world;
        private UmbrellaBat it;
        private MobState shown;
        private double clock;

        [SetUp]
        public void ACave()
        {
            world = Hall(60, 60);
            for (int x = 0; x < 60; x++)
                for (int y = 1; y < Floor; y++)
                    Put(x, y);
            for (int x = 10; x <= 40; x++)
                Put(x, Ceiling);
            HangsAt(Perch);
        }

        private void HangsAt(Spot perch)
        {
            it = new UmbrellaBat(perch);
            shown = new MobState(MobKind.UmbrellaBat, it.Body.X, it.Body.Y, true);
            clock = 0;
        }

        private void Put(int x, int y, BlockKind kind = BlockKind.Stone, BlockShape shape = BlockShape.Full) =>
            world[new Spot(x, y)] = kind == BlockKind.None ? default : new Block(kind, shape);

        private void Dig(int x, int y) => Put(x, y, BlockKind.None);

        private void NoCeiling()
        {
            for (int x = 10; x <= 40; x++)
                Dig(x, Ceiling);
        }

        // As large as a player's hit box.
        private static SeenPlayer Someone(float x, float feet = Floor, bool fallen = false) =>
            new SeenPlayer(1, new Body(x, feet + 0.4f, 0.8f, 0.8f), 0, 9, false, true, fallen);

        private void Play(double seconds, params SeenPlayer[] players)
        {
            for (double end = clock + seconds - Tick / 2; clock < end;)
            {
                clock += Tick;
                it.Passes(world, Tick, players);
                shown = it.Shown(shown, clock);
                Assert.AreEqual((it.Act, it.Body.X, it.Body.Y), (shown.Act, shown.X, shown.Y));
                Assert.AreEqual((it.Body.Width, it.Body.Height), (shown.Room.Width, shown.Room.Height));
            }
        }

        // How long until it does that.
        private double Until(MobAct act, double atMost = 10)
        {
            double from = clock;
            while (it.Act != act)
            {
                Play(Tick);
                Assert.Less(clock - from, atMost, $"It never {act}, but {it.Act}.");
            }
            return clock - from;
        }

        private void FallsAndSticks()
        {
            Play(Tick, Under);
            Until(MobAct.Rests);
        }

        private static void IsAt(float x, float feet, Body body)
        {
            Assert.AreEqual(x, body.X, 0.01f);
            Assert.AreEqual(feet, body.Y - body.Height / 2, 0.01f);
        }

        private static string Sheet => Sheets.Read("docs/sandbox/first-lands-mobs.md");

        private static float[] Said(string pattern)
        {
            Match match = Regex.Match(Sheet, pattern);
            Assert.IsTrue(match.Success, $"The sheet no longer says: {pattern}");
            return match.Groups.Cast<Group>().Skip(1)
                .Select(group => float.Parse(group.Value, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        }

        // ---- The sheet

        [Test]
        public void ItsLineInTheTable()
        {
            string[] row = Sheets.Table(Sheet, "## The numbers").Single(line => line[1] == "Umbrella Bat");
            var fall = (FallShape)Its.Attack;

            Assert.AreEqual(row[0], $"{(int)MobKind.UmbrellaBat}");
            Assert.AreEqual(("Umbrella Bat", 2, MobMoves.Hangs), (Its.Name, Its.Stage, Its.Moves));
            Assert.AreEqual(row[4], $"{Its.Health} ({Its.Hits})");
            Assert.AreEqual(row[5], $"{Its.Hit}");
            Assert.AreEqual(row[6], FormattableString.Invariant($"{Its.Width} × {Its.Height}; open {Its.Open.Width} × {Its.Open.Height}"));
            Assert.AreEqual(row[7], FormattableString.Invariant($"{Its.Open.Speed}, flying"));
            Assert.AreEqual(row[8], FormattableString.Invariant($"{Its.Warning}"));
            Assert.AreEqual(row[9], FormattableString.Invariant($"{Its.Rest:0.0}, stuck"));
            Assert.AreEqual(row[10], FormattableString.Invariant($"{fall.Aside} to each side, {fall.Far} down"));
            Assert.AreEqual(row[11], FormattableString.Invariant($"Falls at {fall.Speed}"));
        }

        [Test]
        public void WhatItsEntrySays()
        {
            CollectionAssert.AreEqual(Said(@"Measure \*\*(\d+) to (\d+)\*\* from the underside"), new[] { UmbrellaBat.LowestCeiling, UmbrellaBat.HighestCeiling });
            CollectionAssert.AreEqual(Said(@"nearest suitable ceiling within (\d+)"), new[] { UmbrellaBat.Finds });
            CollectionAssert.AreEqual(Said(@"a height of (\d+) above where it opened\. Stay within (\d+) to either side"), new[] { UmbrellaBat.SeeksOver, UmbrellaBat.SeeksAside });
            CollectionAssert.AreEqual(Said(@"within (\d+) columns of the first and at most (\d+) Blocks higher or lower\. Keep every pair at least (\d+) columns apart"),
                new[] { UmbrellaBat.GroupAside, UmbrellaBat.GroupOver, UmbrellaBat.Apart });
        }

        [Test]
        public void WhatItDrops()
        {
            var lines = MobDrops.LinesOf(MobKind.UmbrellaBat);
            float[] said = Said(@"\| (\d) ice\. Special: \*Icicle\*, the weapon, 1 in (\d+)");
            CollectionAssert.AreEqual(new[] { ItemKind.None, ItemKind.Ice, ItemKind.Icicle }, lines.Select(line => line.Item));
            Assert.AreEqual((said[0], said[0]), ((float)lines[1].Least, (float)lines[1].Most));
            Assert.AreEqual(said[1], lines[2].Odds.B);
        }

        // ---- Where it hangs

        [Test]
        public void FromFourToFourteenOverWhatCarriesFeet([Values(BlockShape.Full, BlockShape.Platform)] BlockShape shape)
        {
            foreach ((int high, bool can) in new[] { (3, false), (4, true), (9, true), (14, true), (15, false) })
            {
                world = Hall(60, 60);
                Put(20, 40);
                Put(20, 39 - high, shape: shape);
                Assert.AreEqual(can, UmbrellaBat.CanHang(world, new Spot(20, 38)), $"{high}");
            }
        }

        [TestCase(BlockKind.Stone, true)]
        [TestCase(BlockKind.HardStone, true)]
        [TestCase(BlockKind.Ice, true)]
        [TestCase(BlockKind.ClearIce, false)]
        [TestCase(BlockKind.Timber, false)]
        [TestCase(BlockKind.Snow, false)]
        [TestCase(BlockKind.None, false)]
        public void OnlyFromStoneAndIce(BlockKind kind, bool can)
        {
            Put(20, Ceiling, kind);
            Assert.AreEqual(can, UmbrellaBat.CanHang(world, Perch));
        }

        [Test]
        public void ItNeedsRoomAndAWholeBlockToHangFrom()
        {
            Assert.IsFalse(UmbrellaBat.CanHang(world, new Spot(20, Ceiling - 3)), "There is air over it.");
            Put(20, Ceiling, shape: BlockShape.Platform);
            Assert.IsFalse(UmbrellaBat.CanHang(world, Perch));
            Put(20, Ceiling);
            Put(20, Ceiling - 2);
            Assert.IsFalse(UmbrellaBat.CanHang(world, Perch));
        }

        // Everybody who comes with the one at the perch. Each pick is the first there is, or the last.
        private IReadOnlyList<Spot> ComeWith(bool last, Body[] mobs = null, Spot[] lamps = null) => ComeWith(Perch, 38, last, mobs, lamps);

        private IReadOnlyList<Spot> ComeWith(Spot perch, float player, bool last, Body[] mobs = null, Spot[] lamps = null) => UmbrellaBat.ComeWith(world, perch,
            new[] { new PlayerThere(Someone(player).Body, MobPlace.DimOrUnderground) }, mobs ?? new Body[0], lamps ?? new Spot[0],
            under => last ? under - 1 : 0);

        [Test]
        public void TwoOrThreeComeTogether()
        {
            CollectionAssert.AreEqual(new[] { new Spot(15, Perch.Y) }, ComeWith(false));
            // The player's screen begins too near to the right of it, so the last is still left of column 22.
            IReadOnlyList<Spot> two = ComeWith(true);
            Assert.AreEqual(2, two.Count);
            int[] columns = two.Select(spot => spot.X).Append(Perch.X).OrderBy(x => x).ToArray();
            Assert.GreaterOrEqual(columns[1] - columns[0], UmbrellaBat.Apart);
            Assert.GreaterOrEqual(columns[2] - columns[1], UmbrellaBat.Apart);
        }

        [Test]
        public void AlsoToTheRightAndNoFurtherThanFive()
        {
            // The player's screen, and 3 beside it, ends before column 32. The ceiling goes on to column 40.
            var perch = new Spot(33, Perch.Y);
            CollectionAssert.AreEqual(new[] { new Spot(38, perch.Y), new Spot(36, perch.Y) }, ComeWith(perch, 16.5f, true));
        }

        [TestCase(3, false)]
        [TestCase(2, true)]
        [TestCase(-2, true)]
        [TestCase(-3, false)]
        public void NoMoreThanTwoHigherOrLower(int higher, bool comes)
        {
            for (int x = 10; x <= 40; x++)
                if (x != Perch.X)
                    Dig(x, Ceiling);
            Put(16, Ceiling + higher);
            CollectionAssert.AreEqual(comes ? new[] { new Spot(16, Perch.Y + higher) } : new Spot[0], ComeWith(false));
        }

        [Test]
        public void EachOfThemHangsAsOneAloneWould()
        {
            // The ceiling is one higher in column 16, three higher in column 15, and clear ice in column 17.
            Dig(15, Ceiling);
            Put(15, Ceiling + 3);
            Dig(16, Ceiling);
            Put(16, Ceiling + 1);
            Put(17, Ceiling, BlockKind.ClearIce);
            CollectionAssert.AreEqual(new[] { new Spot(16, Perch.Y + 1) }, ComeWith(false));
            for (int x = 10; x <= 40; x++)
                if (x != Perch.X)
                    Dig(x, Ceiling);
            Dig(16, Ceiling + 1);
            CollectionAssert.IsEmpty(ComeWith(true));
        }

        [Test]
        public void OnlyAsManyComeAsThereIsRoomFor()
        {
            // In the dark there are five near one player at the most.
            Body Mob(int x) => new Body(x, 6, 1, 1);
            Assert.AreEqual(2, ComeWith(true, new[] { Mob(50), Mob(52) }).Count);
            Assert.AreEqual(1, ComeWith(true, new[] { Mob(50), Mob(52), Mob(54) }).Count);
            CollectionAssert.IsEmpty(ComeWith(true, new[] { Mob(50), Mob(52), Mob(54), Mob(56) }));
        }

        [Test]
        public void NoneOfThemComesNearALitLamp()
        {
            // It keeps 12 off: columns 15 and 16 are too near to this one, and column 17 is not.
            CollectionAssert.AreEqual(new[] { new Spot(17, Perch.Y) }, ComeWith(false, lamps: new[] { new Spot(5, Perch.Y - 3) }));
        }

        [Test]
        public void ThereItMayAppear()
        {
            bool Comes(Spot at) => MobSpawning.MayAppear(world, Its, at, new[] { new PlayerThere(Someone(38).Body, default) }, new Body[0], new Spot[0]);
            Assert.IsTrue(Comes(Perch));
            Assert.IsFalse(Comes(new Spot(20, Floor)));
            Assert.IsFalse(Comes(new Spot(30, Ceiling - 2)), "They would see it come.");
        }

        // ---- Its fall

        [Test]
        public void ItHangsUntilSomebodyIsUnderIt()
        {
            Play(5);
            Play(1, Someone(22.1f));
            Play(1, Someone(20.5f, fallen: true));
            Assert.AreEqual(BatPhase.Hangs, it.Phase);
            Assert.AreEqual((20.5f, 13.4f), (it.Body.X, it.Body.Y));
            Play(Tick, Someone(21.9f));
            Assert.AreEqual(BatPhase.Warns, it.Phase);
        }

        // Its middle is so high over theirs, and their screen shows 7 up and down.
        [TestCase(26, true)]
        [TestCase(30, false)]
        public void OnlyWhoHasItOnTheirScreenSetsItOff(int ceiling, bool warns)
        {
            for (int x = 10; x < 40; x++)
                Put(x, 19);
            Put(20, ceiling);
            HangsAt(new Spot(20, ceiling - 2));
            Assert.IsTrue(UmbrellaBat.CanHang(world, new Spot(20, ceiling - 2)));
            Play(Tick, Someone(20.5f, 20));
            Assert.AreEqual(warns ? BatPhase.Warns : BatPhase.Hangs, it.Phase);
        }

        [Test]
        public void ItWarnsFallsSticksAndHangsAgainWhateverTheyDo()
        {
            Play(Tick, Under);
            Assert.AreEqual(MobAct.Warns, it.Act);
            Assert.AreEqual(0.6, Until(MobAct.Strikes), 0.021);
            // Nobody is there any longer.
            Assert.IsTrue(it.Hurts);
            Assert.AreEqual((20.5f, 13.4f), (shown.FromX, shown.FromY));
            Assert.AreEqual(clock, shown.Since);
            // 7.8 from its point to the floor, at 20.
            Assert.AreEqual(0.39, Until(MobAct.Rests), 0.021);
            IsAt(20.5f, Floor, it.Body);
            Assert.AreEqual(2, Until(MobAct.Flies), 0.021);
            Assert.That(Until(MobAct.Goes), Is.InRange(1.1, 1.7));
            Assert.AreEqual((20.5f, 13.4f), (it.Body.X, it.Body.Y));
            Play(Tick, Under);
            Assert.AreEqual(MobAct.Warns, it.Act, "And again.");
        }

        [Test]
        public void EveryPcMakesTheSameFallOutOfWhatItHears()
        {
            Play(Tick, Under);
            Until(MobAct.Strikes);
            Plunge fall = UmbrellaBat.FallOf(shown.At(1, 1, true));
            bool hurts = false;
            while (it.Act == MobAct.Strikes)
            {
                Play(Tick);
                fall.Passes(world, Tick);
                Assert.AreEqual(it.Body.Y, fall.Body.Y, 0.001f);
                hurts |= fall.TryHit(1, Under.Body);
            }
            Assert.IsTrue(hurts && fall.IsOver);
        }

        [TestCase(0)]
        [TestCase(0.56)]
        public void WithoutItsCeilingItFallsAtOnceAndHurtsNobody(double warned)
        {
            if (warned > 0)
                Play(warned, Under);
            Dig(20, Ceiling);
            Play(Tick, Under);
            Assert.AreEqual((MobAct.Drops, false), (it.Act, it.Hurts));
            Until(MobAct.Rests);
            IsAt(20.5f, Floor, it.Body);
            Assert.AreEqual(2, Until(MobAct.Flies), 0.021);
        }

        // ---- While it sticks

        // Only its own column is free, up to the ceiling.
        private void InAShaft()
        {
            for (int y = Floor; y < Ceiling; y++)
            {
                Put(19, y);
                Put(21, y);
            }
        }

        [Test]
        public void WithNoRoomToOpenItSticksUntilThereIs()
        {
            InAShaft();
            Play(Tick, Someone(20.5f));
            Until(MobAct.Rests);
            Play(4);
            Assert.AreEqual(MobAct.Rests, it.Act);
            Dig(21, Floor);
            Play(Tick);
            Assert.AreEqual(MobAct.Flies, it.Act);
        }

        [Test]
        public void WhenTheFloorIsDugAwayItOpensAtOnce()
        {
            FallsAndSticks();
            Play(1);
            Dig(20, Floor - 1);
            Play(Tick);
            Assert.AreEqual(MobAct.Flies, it.Act);
        }

        [Test]
        public void OrFallsAndSticksAgainIfThereIsNoRoom()
        {
            InAShaft();
            Play(Tick, Someone(20.5f));
            Until(MobAct.Rests);
            Play(1);
            Dig(20, Floor - 1);
            Dig(20, Floor - 2);
            Play(Tick);
            Assert.AreEqual((MobAct.Drops, false), (it.Act, it.Hurts));
            Until(MobAct.Rests);
            IsAt(20.5f, Floor - 2, it.Body);
            Dig(21, Floor - 2);
            Assert.AreEqual(2, Until(MobAct.Flies), 0.021, "A fresh 2 s.");
        }

        [Test]
        public void ItIsAStepWhileItSticksAndOnlyThen()
        {
            Body On(float x, float feet) => new Body(x, feet + 0.4f, 0.8f, 0.8f);
            FallsAndSticks();
            Assert.IsTrue(UmbrellaBat.Carries(shown, On(20.5f, Floor + 1.2f)));
            Assert.IsTrue(UmbrellaBat.Carries(shown, On(21.1f, Floor + 1.2f)));
            Assert.IsFalse(UmbrellaBat.Carries(shown, On(21.3f, Floor + 1.2f)));
            Assert.IsFalse(UmbrellaBat.Carries(shown, On(20.5f, Floor + 1.1f)));
            Assert.IsFalse(UmbrellaBat.Carries(shown, On(20.5f, Floor + 1.3f)));
            Assert.AreEqual(20.5f, UmbrellaBat.HookOf(shown).X);
            Assert.AreEqual(Floor + 1.2f, UmbrellaBat.HookOf(shown).Y, 0.001f);
            Assert.IsTrue(shown.HoldsThread);
            foreach (MobAct act in new[] { MobAct.Goes, MobAct.Warns, MobAct.Strikes, MobAct.Drops, MobAct.Flies })
            {
                MobState other = shown.Doing(act, 1);
                Assert.IsFalse(UmbrellaBat.Carries(other, On(20.5f, Floor + 1.2f)) || other.HoldsThread, act.ToString());
            }
            Assert.IsFalse(UmbrellaBat.Carries(new MobState(MobKind.Trundler, 20.5f, Floor + 0.6f, true).Doing(MobAct.Rests, 1), On(20.5f, Floor + 1.2f)));
        }

        // ---- Open

        [Test]
        public void ItFliesToAnotherCeilingWithinTwelveAtSix()
        {
            FallsAndSticks();
            NoCeiling();
            Put(27, Ceiling, BlockKind.Ice);
            Until(MobAct.Flies);
            Body was = it.Body;
            while (it.Act == MobAct.Flies)
            {
                Play(Tick);
                if (it.Act == MobAct.Flies)
                    Assert.LessOrEqual(Math.Sqrt(Math.Pow(it.Body.X - was.X, 2) + Math.Pow(it.Body.Y - was.Y, 2)), 6 * Tick + 0.001);
                was = it.Body;
                Assert.Less(clock, 10);
            }
            Assert.AreEqual((MobAct.Goes, 27.5f, 13.4f), (it.Act, it.Body.X, it.Body.Y));
        }

        [Test]
        public void RoundWhatIsInItsWay()
        {
            FallsAndSticks();
            NoCeiling();
            Put(20, Ceiling);
            // A roof of wood under it.
            for (int x = 17; x <= 24; x++)
                Put(x, 9, BlockKind.Timber);
            Until(MobAct.Goes, 15);
            Assert.AreEqual((20.5f, 13.4f), (it.Body.X, it.Body.Y));
        }

        // The place where it opened is the one left of its middle.
        private void AssertItGoesToAndFro()
        {
            float least = 99, most = 0;
            for (double end = clock + 6; clock < end;)
            {
                Play(Tick);
                IsAt(it.Body.X, Floor + 4, it.Body);
                (least, most) = (Math.Min(least, it.Body.X), Math.Max(most, it.Body.X));
            }
            Assert.AreEqual(16, least, 0.13f);
            Assert.AreEqual(24, most, 0.13f);
            Assert.AreEqual(MobAct.Flies, it.Act);
        }

        [Test]
        public void WithNoCeilingItFliesToAndFroUntilThereIsOne()
        {
            FallsAndSticks();
            NoCeiling();
            Until(MobAct.Flies);
            Play(2);
            Assert.AreEqual(BatPhase.Seeks, it.Phase);
            AssertItGoesToAndFro();
            Put(22, Ceiling);
            Play(0.3);
            Assert.AreEqual(BatPhase.Flies, it.Phase);
            Until(MobAct.Goes);
            Assert.AreEqual(22.5f, it.Body.X);
        }

        [Test]
        public void AWallTurnsItSooner()
        {
            FallsAndSticks();
            NoCeiling();
            for (int y = Floor; y < 20; y++)
                Put(23, y);
            Until(MobAct.Flies);
            Play(2);
            float least = 99, most = 0;
            for (double end = clock + 6; clock < end;)
            {
                Play(Tick);
                (least, most) = (Math.Min(least, it.Body.X), Math.Max(most, it.Body.X));
            }
            Assert.AreEqual(16, least, 0.13f);
            Assert.AreEqual(22, most, 0.13f);
        }

        [Test]
        public void WhenTheCeilingThatItFliesToGoesItLooksAgain()
        {
            FallsAndSticks();
            NoCeiling();
            Put(27, Ceiling);
            Until(MobAct.Flies);
            Play(0.3);
            Assert.AreEqual(BatPhase.Flies, it.Phase);
            Dig(27, Ceiling);
            Play(0.5);
            Assert.AreEqual(BatPhase.Seeks, it.Phase);
            Put(17, Ceiling);
            Until(MobAct.Goes);
            Assert.AreEqual(17.5f, it.Body.X);
        }

        [Test]
        public void AlsoWhenItIsAlmostThere()
        {
            FallsAndSticks();
            Until(MobAct.Flies);
            while (it.Body.Y < 13.39f)
                Play(Tick);
            Assert.AreEqual(MobAct.Flies, it.Act);
            NoCeiling();
            Play(1);
            Assert.AreEqual(BatPhase.Seeks, it.Phase);
        }

        [Test]
        public void WhatIsFurtherThanTwelveItDoesNotFind()
        {
            FallsAndSticks();
            NoCeiling();
            Put(40, Ceiling);
            Until(MobAct.Flies);
            Play(4);
            Assert.AreEqual(BatPhase.Seeks, it.Phase);
        }

        [Test]
        public void HitWhileItSeeksItFallsAndHurtsNobody()
        {
            FallsAndSticks();
            NoCeiling();
            Until(MobAct.Flies);
            Play(2.5);
            it.Struck();
            Play(Tick);
            Assert.AreEqual((MobAct.Drops, false), (it.Act, it.Hurts));
            Assert.AreEqual((0.6f, 1.2f), (shown.Room.Width, shown.Room.Height));
            float x = it.Body.X;
            Until(MobAct.Rests);
            IsAt(x, Floor, it.Body);
            Assert.AreEqual(2, Until(MobAct.Flies), 0.021);
        }

        [Test]
        public void HitOnItsWayUpOrHangingItGoesOn()
        {
            void Goes(BatPhase on)
            {
                it.Struck();
                Play(Tick);
                Assert.AreEqual(on, it.Phase);
            }
            Goes(BatPhase.Hangs);
            FallsAndSticks();
            Goes(BatPhase.Sticks);
            Until(MobAct.Flies);
            Play(0.3);
            Goes(BatPhase.Flies);
            Until(MobAct.Goes);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void StuckItStaysInTheAirAndAHitDoesNotDropItThenNorLater(bool seeks)
        {
            FallsAndSticks();
            if (seeks)
                NoCeiling();
            Until(MobAct.Flies);
            Play(0.5);
            BatPhase phase = it.Phase;
            Assert.AreEqual(seeks ? BatPhase.Seeks : BatPhase.Flies, phase);
            Body there = it.Body;
            // The hit that holds it is told first.
            for (int i = 0; i < 100; i++)
            {
                it.Struck();
                it.Passes(world, Tick, new[] { Under }, isStuck: true);
                Assert.AreEqual((phase, there.X, there.Y), (it.Phase, it.Body.X, it.Body.Y));
            }
            // In the last moment before it is free.
            it.Struck();
            Play(Tick);
            Assert.AreEqual((phase, MobAct.Flies), (it.Phase, it.Act));
            Assert.AreNotEqual((there.X, there.Y), (it.Body.X, it.Body.Y));
            it.Struck();
            Play(Tick);
            Assert.AreEqual(seeks ? MobAct.Drops : MobAct.Flies, it.Act, "Free, a hit counts again.");
        }

        [Test]
        public void StuckOnItsWayToACeilingThatGoesItLooksAgain()
        {
            FallsAndSticks();
            Until(MobAct.Flies);
            Play(0.5);
            Assert.AreEqual(BatPhase.Flies, it.Phase);
            NoCeiling();
            it.Passes(world, 1, new[] { Under }, isStuck: true);
            Play(1);
            Assert.AreEqual(BatPhase.Seeks, it.Phase);
        }

        [Test]
        public void OpenItHasItsOtherShapeAndKeepsItsPlaceWhenHit()
        {
            MobState open = new MobState(MobKind.UmbrellaBat, 20, 9, true).Doing(MobAct.Flies, 1);
            Assert.AreSame(Its.Open, open.Line);
            Assert.AreEqual((1.6f, 0.8f), (open.Struck.Width, open.Struck.Height));
            Assert.AreEqual((9f, 10), (open.With(10).Y, open.With(10).Health));
        }
    }
}
