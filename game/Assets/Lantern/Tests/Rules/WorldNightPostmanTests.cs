using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The Lost Postman comes in the Night of Lost Things and at no other time (#96, slice 2T-6;
    /// docs/sandbox/ticket-postman.md, section 6).
    /// </summary>
    public sealed class WorldNightPostmanTests
    {
        private const double Tick = 0.05;
        private const int Ground = 190;
        private static readonly DateTime Evening = new DateTime(2026, 12, 29, 21, 0, 0, DateTimeKind.Utc);
        // The stall in it is at 112 to 117.
        private static readonly Area Plot = new Area(100, Ground, WorldNight.PlotWidth, WorldNight.PlotHeight);

        private static Rolls Highest => new Rolls(n => n - 1);

        private sealed class Pc
        {
            public int Player;
            public SavedCharacter Character;
            public WorldGuest Guest;
            public PretendLine ToHost, ToGuest;
            public Body Body;
        }

        private World world;
        private SavedWorld saved;
        private WorldHost host;
        private double now;
        private readonly List<Pc> pcs = new List<Pc>();

        // The ground is flat, and its lowest place is there.
        private static World Flat()
        {
            var world = new World(240, 240) { SkyFrom = 210, LowestGround = Ground + 1 };
            for (int y = Ground - 20; y <= Ground; y++)
                for (int x = 0; x < world.Width; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            return world;
        }

        private static Body At(float x, float feet = Ground + 1) => new Body(x, feet + 0.9f, 0.8f, 1.8f);

        private void Hosts(SavedWorld it)
        {
            pcs.Clear();
            now = 0;
            saved = it;
            world = it.World;
            host = new WorldHost(saved, stallPlot: Plot);
        }

        // It is the last moment of the Bright before the first Night. Player 1 is the Host's own, the others are Guests.
        private void Evenings(params float[] players)
        {
            Hosts(new SavedWorld(new Guid(77, 0, 0, new byte[8]), "Old Harbour", Flat()));
            saved.Bosses.IsBeaten(Hush.Number);
            for (int i = 0; i < players.Length; i++)
                Joined(i + 1, players[i]);
        }

        // The stall opens in the first step of the Dim, and that is moment 0 of what the tests count.
        private double opened;

        private void OpensTheFirst(params float[] players)
        {
            Evenings(players);
            Opens();
        }

        // The Night of all other tests: a later one, for the first gives everybody more time.
        private void Opens(params float[] players)
        {
            Evenings(players);
            FirstIsOver();
            Opens();
        }

        private void FirstIsOver()
        {
            foreach (string what in new[] { nameof(WorldNight.FirstNightDone), nameof(WorldNight.NightPending) })
                typeof(WorldNight).GetProperty(what).SetValue(saved.Night, true);
        }

        private void Opens()
        {
            Step(WorldClock.DayLasts + WorldClock.BrightLasts - saved.Clock.Time);
            Assert.AreEqual(NightPhase.Open, host.Night.Phase);
            opened = now;
        }

        private Pc Joined(int player, float x)
        {
            var pc = new Pc
            {
                Player = player, Body = At(x),
                Character = new SavedCharacter(new Guid(player, 1, 0, new byte[8]), $"Player{player}", WithACandle())
            };
            if (player == 1)
            {
                pc.Guest = host.JoinHere(player, pc.Character, pc.Body);
                pcs.Add(pc);
                return pc;
            }
            pc.ToHost = new PretendLine(100 + player, bytes => host.Hear(player, bytes));
            pc.ToGuest = new PretendLine(150 + player, bytes => pc.Guest.Hear(bytes));
            pc.Guest = new WorldGuest(pc.Character, bytes => pc.ToHost.Send(now, bytes));
            host.Connect(player, bytes => pc.ToGuest.Send(now, bytes));
            host.See(player, pc.Body);
            pcs.Add(pc);
            pc.Guest.Join();
            Play(2);
            Assert.IsTrue(pc.Guest.IsIn);
            return pc;
        }

        private static Bag WithACandle()
        {
            Bag bag = Bag.ToStartWith();
            bag.Add(new Stack(ItemKind.PocketCandle, 1));
            return bag;
        }

        private void Move(Pc pc, float x, float feet = Ground + 1)
        {
            pc.Body = At(x, feet);
            host.See(pc.Player, pc.Body);
        }

        // Nobody stands still for long: once in 50 seconds everybody hops, but in the test that says so.
        private bool isWaiting;

        private void Step(double seconds)
        {
            bool hops = !isWaiting && (seconds > 1 || Math.Floor((now + seconds) / 50) > Math.Floor(now / 50));
            now += seconds;
            saved.Clock.Passes(seconds);
            foreach (Pc pc in pcs)
            {
                host.See(pc.Player, hops ? new Body(pc.Body.X, pc.Body.Y + 3, pc.Body.Width, pc.Body.Height) : pc.Body);
                pc.ToHost?.Deliver(now);
                pc.ToGuest?.Deliver(now);
            }
            host.Tick(now);
        }

        private void Play(double seconds)
        {
            for (double end = now + seconds; now + 1e-9 < end;)
                Step(Math.Min(Tick, end - now));
        }

        // So many seconds after the stall has opened.
        private void Until(double seconds) => Play(opened + seconds - now);

        private void UntilLeft(double seconds) => Play(2 * WorldClock.DayLasts - seconds - saved.Clock.Time);

        private int[] There => host.MobsThere.Ids.Where(id => host.MobsThere[id].Kind == MobKind.LostPostman).ToArray();

        private MobState Him => host.MobsThere[There.Single()];

        private void Beats(params int[] players) => host.MobBeaten(There.Single(), players, Highest, player => 0);

        [SetUp]
        public void Starts() => isWaiting = false;

        // ---- When

        [Test]
        public void InTheFirstNightOfAWorldHeComesAfterThreeMinutesAndTheNextFortyFiveSecondsAfterHeWasGone()
        {
            OpensTheFirst(114, 116);
            Until(179.9);
            Assert.IsEmpty(There);
            Until(180.1);
            Assert.AreEqual(1, There.Length);
            Beats(1);
            Play(44.9);
            Assert.IsEmpty(There);
            Play(0.3);
            Assert.AreEqual(1, There.Length);
        }

        [Test]
        public void TheFirstPostmanComesSixtySecondsAfterTheStallHasOpenedAndTheNextFortyFiveAfterHeWasGone()
        {
            Opens(114, 116);
            Until(59.9);
            Assert.IsEmpty(There);
            Until(60.1);
            Assert.AreEqual(1, There.Length);
            Assert.AreEqual(MobAct.Goes, Him.Act);
            Play(0.3);
            Assert.AreEqual(MobKind.LostPostman, pcs[1].Guest.Mobs[There[0]].Kind, "the Guest hears of him");

            // As long as he is there no other comes.
            Until(170);
            Assert.AreEqual(1, There.Length);
            Beats(1);
            double beaten = now;
            Play(44.9);
            Assert.IsEmpty(There);
            Until(beaten + 45.1 - opened);
            Assert.AreEqual(1, There.Length);

            // Whoever moves the Mobs took him away.
            host.MobTakenAway(There[0]);
            Play(44.9);
            Assert.IsEmpty(There);
            Play(0.3);
            Assert.AreEqual(1, There.Length);
        }

        [Test]
        public void FourPlayersMeetOnePostmanAtOnceAndNeverTwo()
        {
            Opens(80, 105, 125, 150);
            for (int second = 0; second < 300; second++)
            {
                Play(1);
                Assert.LessOrEqual(There.Length, 1);
                Assert.AreEqual(second >= 59, There.Length == 1, $"second {second + 1}");
            }
        }

        [TestCase(110, true)]
        [TestCase(100, false)]
        public void NoPostmanComesInTheLastMinuteOfTheDim(double beatenWithLeft, bool comes)
        {
            Opens(114);
            UntilLeft(beatenWithLeft);
            Beats(1);
            UntilLeft(1);
            Assert.AreEqual(comes ? 1 : 0, There.Length);
        }

        [Test]
        public void AtDawnThePostmanIsGone()
        {
            Opens(114, 116);
            UntilLeft(0.2);
            int id = There.Single();
            var gone = new List<(int, MobEnd)>();
            pcs[1].Guest.MobGone += (mob, last, how) => gone.Add((mob, how));
            Play(0.6);
            // The cross lost things go in the same moment.
            gone.RemoveAll(one => one.Item1 != id);
            Assert.IsFalse(host.IsNightRunning);
            Assert.IsEmpty(There);
            CollectionAssert.AreEqual(new[] { (id, MobEnd.TakenAway) }, gone);
            Play(120);
            Assert.IsEmpty(There, "he does not come by day");
        }

        [Test]
        public void InTheNextNightTheFirstPostmanTakesOnlySixtySeconds()
        {
            OpensTheFirst(114);
            Until(190);
            Beats(1);
            for (int day = 0; day < 100 && (day == 0 || !host.IsNightRunning); day++)
            {
                UntilNoon();
                Assert.IsFalse(host.IsNightRunning);
                Step((saved.Clock.Day + 1) * WorldClock.DayLasts - WorldClock.DimLasts - saved.Clock.Time);
                Step(Tick);
            }
            Assert.IsTrue(host.IsNightRunning);
            Play(59.8);
            Assert.IsEmpty(There);
            Play(0.4);
            Assert.AreEqual(1, There.Length);
        }

        private void UntilNoon() => Step((saved.Clock.Day + 1) * WorldClock.DayLasts + 100 - saved.Clock.Time);

        [Test]
        public void ThePostmansLetterThatIsCarriedAtDawnCountsOnAndOneThatLiesThereIsLost()
        {
            foreach (bool isCarried in new[] { true, false })
            {
                Opens(114, 116);
                host.Rolls = Highest;
                UntilLeft(12);
                int id = There.Single();
                host.MobsThere.Set(id, Him.At(150.5f, Ground + 1.9f, true).Doing(MobAct.Strikes, now, 160.5f, Ground + 1.9f));
                Play(0.2);
                host.MobsThere.Set(id, Him.Doing(MobAct.Goes, now));
                Play(2);
                LostLetter letter = host.LostLetters.Single();
                Assert.AreEqual(LetterPlace.Lies, letter.Is);
                if (isCarried)
                {
                    Move(pcs[1], letter.At.X + 0.5f);
                    Play(0.3);
                    Assert.AreEqual(Refusal.None, pcs[1].Guest.TakeLetter(id, pcs[1].Body));
                    Play(0.3);
                }
                UntilLeft(-0.3);
                Assert.IsEmpty(There);
                Assert.AreEqual(isCarried ? 1 : 0, host.LostLetters.Count, $"carried: {isCarried}");
            }
        }

        [Test]
        public void ThePostmanGoesBeforeTheFireOfTheMorningCanBeatHim()
        {
            Opens(114, 116);
            host.Rolls = Highest;
            UntilLeft(12);
            int id = There.Single();
            host.MobsThere.Set(id, Him.At(150.5f, Ground + 1.9f, true).Doing(MobAct.Strikes, now, 160.5f, Ground + 1.9f));
            Play(0.2);
            host.MobsThere.Set(id, Him.Doing(MobAct.Goes, now));
            Play(2);
            LostLetter letter = host.LostLetters.Single();

            // The first lights him, and the second takes the letter.
            UntilLeft(3);
            Pc reed = pcs[0], friend = pcs[1];
            Move(reed, 148);
            Play(0.1);
            host.GiveLight(1, 3);
            var blow = new Blow(1, 1, ItemKind.PocketCandle, ItemKind.PocketCandle, reed.Body.X, reed.Body.Y, 1, 0, now, isBig: true);
            reed.Guest.Use(blow, reed.Body);
            reed.Guest.Hit(new WeaponHit(1, 1, HitTarget.Mob(id), now, 0), now, reed.Body);
            for (int i = 0; i < 6; i++)
            {
                Step(Tick);
                reed.Guest.SendHits(now, reed.Body);
            }
            Move(friend, letter.At.X + 0.5f);
            Play(0.3);
            Assert.AreEqual(Refusal.None, friend.Guest.TakeLetter(id, friend.Body));
            UntilLeft(0.3);
            Assert.AreEqual(LetterPlace.Carried, host.LostLetters.Single().Is);
            for (int i = 0; i < 24; i++)
                host.WhoIs(1).Finds.BadLuck.Happens(Odds.OfSpecial(Rarity.PastMidnight), Counter.Mob(ItemKind.ReturnedPost), Highest, 0);
            Assert.IsTrue(Him.Lasting.Burns(now + 0.6), "a part of it is due in the next step");
            host.MobsThere.Set(id, Him.With(1));
            var gone = new List<MobEnd>();
            reed.Guest.MobGone += (mob, last, how) => { if (mob == id) gone.Add(how); };
            int got = 0;
            reed.Guest.Got += (mob, coins, things) => got++;

            Step(0.6);
            Assert.IsFalse(host.IsNightRunning);
            CollectionAssert.AreEqual(new[] { MobEnd.TakenAway }, gone);
            Assert.AreEqual((0, 0), (got, reed.Character.Bag.CountOf(ItemKind.ReturnedPost)));
            Assert.AreEqual(LetterPlace.Carried, host.LostLetters.Single().Is);
        }

        [Test]
        public void LettersMeetTheMorningWhileHeBurnsAndTheBootIsOnItsWay([Values] bool isCarried)
        {
            Opens(114, 116);
            host.Rolls = Highest;
            UntilLeft(12);
            int id = There.Single();
            host.MobsThere.Set(id, Him.At(150.5f, Ground + 1.9f, true).Doing(MobAct.Strikes, now, 160.5f, Ground + 1.9f));
            Play(0.2);
            host.MobsThere.Set(id, Him.Doing(MobAct.Goes, now));
            Play(2);
            LostLetter letter = host.LostLetters.Single();

            UntilLeft(3);
            Pc reed = pcs[0], friend = pcs[1];
            reed.Character.Bag.Add(new Stack(ItemKind.OtherBoot, 1));
            Move(reed, 148);
            Play(0.1);
            host.GiveLight(1, 3);
            var flame = new Blow(1, 1, ItemKind.PocketCandle, ItemKind.PocketCandle, reed.Body.X, reed.Body.Y, 1, 0, now, isBig: true);
            reed.Guest.Use(flame, reed.Body);
            reed.Guest.Hit(new WeaponHit(1, 1, HitTarget.Mob(id), now, 0), now, reed.Body);
            for (int i = 0; i < 6; i++)
            {
                Step(Tick);
                reed.Guest.SendHits(now, reed.Body);
            }
            if (isCarried)
            {
                Move(friend, letter.At.X + 0.5f);
                Play(0.3);
                Assert.AreEqual(Refusal.None, friend.Guest.TakeLetter(id, friend.Body));
            }
            UntilLeft(0.65);
            // A kick at him would end the peace. The boot of one that met nobody comes down on him either way.
            Move(reed, Him.X - 1.4f);
            var kick = new Blow(1, 2, ItemKind.OtherBoot, ItemKind.OtherBoot, reed.Body.X, reed.Body.Y, 1, 0, now);
            reed.Guest.Use(kick, reed.Body);
            int pushed = 0;
            host.MobPushed += (mob, push) => pushed++;
            if (!isCarried)
                reed.Guest.Hit(new WeaponHit(1, 2, HitTarget.Mob(id), now, 0), now, reed.Body);
            reed.Guest.SendHits(now, reed.Body);
            Step(Tick);
            Assert.AreEqual(isCarried ? 0 : 1, pushed);
            Assert.AreEqual(isCarried ? MobAct.Follows : MobAct.Goes, Him.Act);
            Assert.IsTrue(Him.Lasting.Burns(now + 0.7), "a part of it is due in the next step");
            host.MobsThere.Set(id, Him.With(1));
            var gone = new List<MobEnd>();
            reed.Guest.MobGone += (mob, last, how) => { if (mob == id) gone.Add(how); };
            int got = 0;
            reed.Guest.Got += (mob, coins, things) => got++;

            Step(0.7);
            Play(1);
            Assert.IsFalse(host.IsNightRunning);
            CollectionAssert.AreEqual(new[] { MobEnd.TakenAway }, gone);
            Assert.AreEqual(0, got);
            Assert.AreEqual(isCarried ? 1 : 0, host.LostLetters.Count);
        }

        [Test]
        public void LettersMeetGoingHomeInTheNightAndAreNamedBeforeIt()
        {
            Opens(114, 116);
            host.Rolls = Highest;
            UntilLeft(12);
            int id = There.Single();
            host.MobsThere.Set(id, Him.At(150.5f, Ground + 1.9f, true).Doing(MobAct.Strikes, now, 160.5f, Ground + 1.9f));
            Play(0.2);
            host.MobsThere.Set(id, Him.Doing(MobAct.Goes, now));
            Play(2);
            Pc friend = pcs[0], reed = pcs[1];
            Move(reed, host.LostLetters.Single().At.X + 0.5f);
            Play(0.3);
            Assert.AreEqual(HomeResult.Night, AsksToGoHome(reed), "it is not theirs yet");
            Assert.AreEqual(Refusal.None, reed.Guest.TakeLetter(id, reed.Body));
            Play(0.3);
            Assert.AreEqual(HomeResult.Letter, AsksToGoHome(reed));
            Assert.AreEqual(HomeResult.Night, AsksToGoHome(friend));

            UntilLeft(-0.3);
            Assert.IsFalse(host.IsNightRunning);
            Assert.IsTrue(host.CarriesLetter(reed.Player));
            saved.Objects.Put(new WorldObject(ObjectKind.Lamp, new Spot(130, Ground + 1)));
            Assert.AreEqual(HomeResult.Letter, AsksToGoHome(reed), "by day too");
            Assert.AreEqual(HomeResult.Lamp, AsksToGoHome(friend));
        }

        // Lets go, presses anew and hears the answer.
        private HomeResult AsksToGoHome(Pc pc)
        {
            pc.Guest.ReadHeal(false, now, pc.Body, stop: HomeStop.None);
            Assert.AreEqual(HealUse.Begin, pc.Guest.ReadHeal(true, now, pc.Body, stop: HomeStop.None));
            Play(0.4);
            return pc.Guest.HomeAnswer;
        }

        [Test]
        public void ADimWithoutTheNightBringsNoPostman()
        {
            Evenings(114);
            Step(WorldClock.BrightLasts - saved.Clock.Time);
            Assert.IsTrue(saved.Clock.IsDim);
            for (int second = 0; second < 200; second++)
            {
                Play(1);
                Assert.IsEmpty(There);
            }
            Assert.IsFalse(host.IsNightRunning);
        }

        [Test]
        public void ThePostmanIsNotSavedAndComesAsLateAsBeforeAfterTheWorldWasOpenedAgain([Values] bool isFirstNight)
        {
            double after = isFirstNight ? 180 : 60;
            if (isFirstNight)
                OpensTheFirst(114);
            else
                Opens(114);
            Until(after + 10);
            Assert.AreEqual(1, There.Length);
            var disk = new PretendDisk();
            new Saves(disk).Save(saved, Evening);
            Hosts(new Saves(disk).OpenWorld(saved.Id).It);
            // The Host's clock need not begin at 0.
            now = 500;
            host.Tick(now);
            Joined(1, 114);
            Step(Tick);
            Assert.IsTrue(host.IsNightRunning);
            Play(after - 0.2);
            Assert.IsEmpty(There);
            Play(0.4);
            Assert.AreEqual(1, There.Length);
        }

        // ---- To whom

        [Test]
        public void ThePostmanComesToEachInTurn()
        {
            // Nobody but the one he comes to is within 24 Blocks of him.
            Opens(68, 160);
            var met = new List<int>();
            Until(60.1);
            for (int i = 0; i < 4; i++)
            {
                met.Add(pcs.Single(pc => Math.Abs(pc.Body.X - Him.X) <= 24.5f).Player);
                Beats(1);
                Play(45.2);
            }
            CollectionAssert.AreEqual(new[] { 1, 2, 1, 2 }, met);
        }

        [Test]
        public void WhereThePostmanFindsNoPlaceForOneHeComesToTheNext()
        {
            Evenings(68, 160);
            // A lit lamp on each side of the first.
            foreach (int x in new[] { 48, 88 })
                saved.Objects.Put(new WorldObject(ObjectKind.Lamp, new Spot(x, Ground + 1)));
            Assert.AreEqual(2, host.WarmLamps.Count());
            FirstIsOver();
            Step(WorldClock.DayLasts + WorldClock.BrightLasts - saved.Clock.Time);
            Play(60.2);
            Assert.That(Him.X, Is.InRange(135, 185));
        }

        [Test]
        public void ThePostmanComesOnlyToWhoeverIsOnTheSurfaceNearTheStall()
        {
            // The stall's nearest edge is at 118.
            Opens(166.6f);
            Until(70);
            Assert.IsEmpty(There, "too far from the stall");
            Move(pcs[0], 114, Ground - 10);
            Play(5);
            Assert.IsEmpty(There, "in the ground");
            Move(pcs[0], 165);
            Play(1.2);
            Assert.AreEqual(1, There.Length, "on the surface and near");
        }

        [Test]
        public void NoPostmanComesToWhoeverHasStoodStill()
        {
            Evenings(114);
            isWaiting = true;
            Play(125);
            FirstIsOver();
            Step(WorldClock.DayLasts + WorldClock.BrightLasts - saved.Clock.Time);
            Play(65);
            Assert.IsTrue(host.IsNightRunning);
            Assert.IsEmpty(There);
            Move(pcs[0], 117);
            Play(1.2);
            Assert.AreEqual(1, There.Length);
        }

        [Test]
        public void NoPostmanComesToAGhost()
        {
            Opens(114, 210);
            Until(59.5);
            host.Hurt(1, 1000, HurtFrom.NoArmourHelps);
            Until(60.8);
            Assert.AreNotEqual(LifeState.Stands, host.LifeOf(1).Value.State);
            Assert.IsEmpty(There);
        }

        // The second is 87 Blocks from the stall, and he could appear between them.
        [Test]
        public void ThePostmanComesToNobodyThroughAFriendWhoIsTooFarFromTheStall([Values] bool isIdle)
        {
            Evenings(165, 205);
            if (isIdle)
            {
                isWaiting = true;
                Play(125);
            }
            FirstIsOver();
            Step(WorldClock.DayLasts + WorldClock.BrightLasts - saved.Clock.Time);
            opened = now;
            Until(59.5);
            if (isIdle)
                Hops(pcs[1]);
            else
                host.Hurt(1, 1000, HurtFrom.NoArmourHelps);
            Until(60.8);
            Assert.AreEqual(isIdle, host.LifeOf(1).Value.State == LifeState.Stands);
            Assert.IsEmpty(There);

            Move(pcs[1], 160);
            Play(1.1);
            Assert.That(Him.X, Is.InRange(136, 185), "the second has a turn of their own");
        }

        private void Hops(Pc pc)
        {
            float x = pc.Body.X;
            Move(pc, x + 3);
            Step(Tick);
            Move(pc, x);
        }

        [TestCase(165.9f, 0f, true)]
        [TestCase(166.1f, 0f, false)]
        [TestCase(64.1f, 0f, true)]
        [TestCase(63.9f, 0f, false)]
        [TestCase(114f, -1f, false)]
        [TestCase(114f, 51f, true)]
        [TestCase(114f, 55f, false)]
        [TestCase(150f, 45f, false)]
        public void ThePostmanMeetsWhoeverIsWithinFortyEightBlocksOfTheStall(float x, float up, bool may)
        {
            var tall = new World(240, 300) { SkyFrom = 210, LowestGround = Ground + 1 };
            Assert.AreEqual(may, NightPostman.MayMeet(tall, Plot, At(x, Ground + 1 + up)));
        }

        // ---- Where

        private static PlayerThere Player(Body body, bool isIdle = false) => new PlayerThere(body, MobPlace.DimOrUnderground, isIdle);

        private static int[] Columns(World world, float x, params Spot[] lamps)
        {
            Body body = At(x);
            IReadOnlyList<Spot> places = NightPostman.Places(world, Plot, Player(body), new[] { Player(body) }, lamps);
            foreach (Spot place in places)
                Assert.AreNotEqual(BlockKind.None, world[new Spot(place.X, place.Y - 1)].Kind);
            return places.Select(place => place.X).ToArray();
        }

        [Test]
        public void ThePostmanAppearsOffTheScreenAndNotInThePlot()
        {
            // The screen reaches 12.5 to each side and he keeps 3 more; no further than 24.
            CollectionAssert.AreEquivalent(Enumerable.Range(99, 1).Concat(Enumerable.Range(139, 8)), Columns(Flat(), 123));
            // The plot is 100 to 129.
            CollectionAssert.AreEquivalent(Enumerable.Range(53, 8), Columns(Flat(), 77).Where(x => x < 77));
            CollectionAssert.AreEquivalent(Enumerable.Range(93, 7), Columns(Flat(), 77).Where(x => x > 77));
            CollectionAssert.AreEquivalent(Enumerable.Range(130, 5), Columns(Flat(), 111).Where(x => x > 111));
        }

        [Test]
        public void ThePostmanAppearsNowhereNearALitLampOrInFrontOfABuiltWall()
        {
            int[] all = Columns(Flat(), 150);
            int[] left = Columns(Flat(), 150, new Spot(170, Ground + 1));
            CollectionAssert.AreEquivalent(all.Where(x => x < 150), left);
            World walled = Flat();
            for (int y = Ground + 1; y <= Ground + 2; y++)
                walled[new Spot(170, y)] = new Block(BlockKind.None, wall: WallKind.BuiltTimber);
            CollectionAssert.AreEquivalent(all.Where(x => x != 170), Columns(walled, 150));
        }

        [Test]
        public void ThePostmanAppearsOnTheTopOfTheGroundAndNotInACave()
        {
            World hills = Flat();
            // A hill 5 high, with a cave in it, and a low roof that has no room under it.
            for (int x = 166; x <= 175; x++)
                for (int y = Ground + 1; y <= Ground + 5; y++)
                    if (y == Ground + 1 || y == Ground + 5)
                        hills[new Spot(x, y)] = new Block(BlockKind.Stone);
            Body body = At(150);
            IReadOnlyList<Spot> places = NightPostman.Places(hills, Plot, Player(body), new[] { Player(body) }, new Spot[0]);
            Assert.IsNotEmpty(places.Where(place => place.X >= 166));
            Assert.IsTrue(places.Where(place => place.X >= 166).All(place => place.Y == Ground + 6));
        }

        [Test]
        public void ThePlaceOfThePostmanIsNearThePlayerWhoseTurnItIs()
        {
            // The hill is 16 high: too high for whoever is below, and not for the friend in the air.
            World hill = Flat();
            for (int x = 166; x <= 175; x++)
                for (int y = Ground + 1; y <= Ground + 16; y++)
                    hill[new Spot(x, y)] = new Block(BlockKind.Stone);
            PlayerThere below = Player(At(150)), above = Player(At(150, Ground + 11));
            int[] Of(PlayerThere player) => NightPostman.Places(hill, Plot, player, new[] { below, above }, new Spot[0]).Select(at => at.X).ToArray();
            Assert.IsTrue(Of(above).Any(x => x >= 166));
            Assert.IsNotEmpty(Of(below));
            Assert.IsFalse(Of(below).Any(x => x >= 166));
            Assert.IsEmpty(NightPostman.Places(hill, Plot, Player(At(150), isIdle: true), new[] { Player(At(150), isIdle: true), above }, new Spot[0]));
        }

        [Test]
        public void EveryPlaceOfThePostmanComesByChance()
        {
            var seen = new HashSet<int>();
            foreach (int roll in new[] { 0, 3, 100 })
            {
                Opens(150);
                host.Rolls = new Rolls(n => Math.Min(roll, n - 1));
                Until(60.1);
                seen.Add((int)Him.X);
            }
            Assert.AreEqual(3, seen.Count);
            Assert.IsTrue(Him.X > 150 && !Him.FacesRight, "he looks at the player");
        }

        [Test]
        public void ThePostmanTakesNobodysPlaceAmongTheMobs()
        {
            Opens(114);
            Until(50);
            for (int i = 0; i < 12; i++)
                host.MobsThere.Add(new MobState(MobKind.HillRam, 112 + i / 3f, Ground + 5, true));
            Until(60.1);
            Assert.AreEqual(1, There.Length, "however many are near");
            Body body = pcs[0].Body;
            Assert.IsTrue(MobSpawning.IsNear(body, Him.Room));
            Assert.AreEqual(12, host.ForSpawn(body).Count());
        }

        [Test]
        public void InAMadeWorldThePostmanComesToWhoeverStandsByTheStall()
        {
            var made = new SavedWorld(Guid.NewGuid(), "Old Harbour", WorldMaker.Make(1, WorldRecipe.Larger));
            var real = new WorldHost(made);
            Area plot = real.StallPlot.Value;
            Area stall = WorldNight.StallOf(plot);
            Body body = At(stall.X + 1, stall.Y);
            Assert.IsTrue(NightPostman.MayMeet(made.World, plot, body));
            Assert.IsNotEmpty(NightPostman.Places(made.World, plot, Player(body), new[] { Player(body) },
                real.WarmLamps.Select(lamp => new Spot((int)lamp.X, (int)lamp.Y)).ToList()));
        }

        // ---- What he gives, and the lost things

        [TestCase(true, 23, 0)]
        [TestCase(true, 24, 1)]
        [TestCase(false, 24, 0)]
        [TestCase(false, 48, 0)]
        [TestCase(false, 49, 1)]
        public void ThePostmansTwentyFifthInTheNightSurelyGivesHisBag(bool atNight, int misses, int bags)
        {
            if (atNight)
                Opens(114, 116);
            else
                Evenings(114, 116);
            for (int i = 0; i < misses; i++)
                host.WhoIs(2).Finds.BadLuck.Happens(Odds.OfSpecial(Rarity.PastMidnight), Counter.Mob(ItemKind.ReturnedPost), Highest, 0);
            int id = host.MobsThere.Add(new MobState(MobKind.LostPostman, 150, Ground + 1.9f, true));
            host.MobBeaten(id, new[] { 2 }, Highest, player => 0);
            Play(0.3);
            Assert.AreEqual(bags, pcs[1].Character.Bag.CountOf(ItemKind.ReturnedPost));
        }

        [Test]
        public void InTheNightOnlyThePostmansBagComesTwiceAsOften()
        {
            Rarity bag = Item.Of(ItemKind.ReturnedPost).Rarity;
            Assert.AreEqual(new Odds(2, 25, 25), MobDrops.LinesOf(MobKind.LostPostman, rareNight: true).Last().Odds);
            Assert.AreEqual(Odds.OfSpecial(bag), MobDrops.LinesOf(MobKind.LostPostman).Last().Odds);
            Opens(114, 116);
            ItemKind horn = Mob.Of(MobKind.HillRam).Special;
            Odds odds = Odds.OfSpecial(Item.Of(horn).Rarity);
            // As many misses as make it certain in a rare night, and not on another.
            for (int i = 0; i < odds.B; i++)
                host.WhoIs(2).Finds.BadLuck.Happens(Odds.OfSpecial(Rarity.PastMidnight), Counter.Mob(horn), Highest, 0);
            int id = host.MobsThere.Add(new MobState(MobKind.HillRam, 150, Ground + 1.9f, true));
            host.MobBeaten(id, new[] { 2 }, Highest, player => 0);
            Play(0.3);
            Assert.AreEqual(0, pcs[1].Character.Bag.CountOf(horn));
        }

        [Test]
        public void ThePostmansLettersMoveNoLostThingAndScoreNoPair()
        {
            var places = new List<string>();
            foreach (bool throws in new[] { true, false })
            {
                Opens(160);
                NightTwin twin = host.Night.Twins[0];
                if (throws)
                {
                    int id = host.MobsThere.Add(new MobState(MobKind.LostPostman, twin.X - 6, twin.Y, true));
                    host.MobsThere.Set(id, host.MobsThere[id].Doing(MobAct.Strikes, now, twin.X, twin.Y));
                }
                Play(3);
                Assert.AreEqual(0, host.Night.PairsScored);
                places.Add(string.Join(" ", host.Night.Twins.Select(one => $"{one.Id}:{one.X}:{one.Y}:{one.Mood}")));
            }
            Assert.AreEqual(places[1], places[0]);
        }
    }
}
