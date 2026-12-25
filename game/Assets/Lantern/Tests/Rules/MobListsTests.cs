using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Which Mob comes in which land: docs/sandbox/lands.md, "Which Mobs come there" (#66).</summary>
    public sealed class MobListsTests
    {
        private static string Name(MobShare line) => $"{Mob.Of(line.Kind).Name} {line.Share}";

        private const LandKind Whitewood = (LandKind)101;
        private const MobKind Gulp = (MobKind)101, Ram = (MobKind)102, Mole = (MobKind)103, LuckyGulp = (MobKind)104, Frog = (MobKind)105,
            Ape = (MobKind)106, WhiteOne = (MobKind)107, Pumpkin = (MobKind)108, Prize = (MobKind)109;
        private static readonly MobKind[] Nobody = new MobKind[0];
        private static readonly MobTime[] Always = { MobTime.Day, MobTime.Night, MobTime.Below };

        /// <summary>The Orchard has no Mobs by night.</summary>
        private static readonly MobLists Lists = new MobLists(new Dictionary<LandKind, MobList>
        {
            [LandKind.LongMeadow] = new MobList
            {
                Day = new MobShare[] { (Gulp, 65), (Ram, 35) },
                Night = new MobShare[] { (Gulp, 1) },
                Below = new MobShare[] { (Mole, 60), (Gulp, 40) },
                InWeather = new (Weather, MobShare)[] { (Weather.SootFog, (Frog, 40)) },
                Rare = new[] { (LuckyGulp, Always) }
            },
            [Whitewood] = new MobList { Day = new MobShare[] { (Ape, 100) }, Night = new MobShare[] { (Ape, 100) }, Rare = new[] { (WhiteOne, new[] { MobTime.Night }) } },
            [LandKind.Caverns] = new MobList { Below = new MobShare[] { (Ape, 100) } }
        }, new Dictionary<Sickness, MobList>
        {
            [Sickness.Crumble] = new MobList { Day = new MobShare[] { (Pumpkin, 100) }, Below = new MobShare[] { (Pumpkin, 100) }, Rare = new[] { (Prize, new[] { MobTime.Day }) } }
        });

        /// <summary>These numbers are drawn, one after the other, and no others.</summary>
        private static MobKind Draw(LandHere here, MobTime time, Weather weather, MobKind[] near, int luck, params int[] draws)
        {
            var left = new Queue<int>(draws);
            MobKind drawn = Lists.Draw(here, time, weather, luck, near, new Rolls(below =>
            {
                Assert.Less(left.Peek(), below);
                return left.Dequeue();
            }), worldTime: 0);
            Assert.IsEmpty(left, "draws that nobody asked for");
            return drawn;
        }

        private const int NotRare = 9999;

        private static MobKind Draw(LandHere here, MobTime time, params int[] draws) => Draw(here, time, Weather.None, Nobody, 0, draws);

        private static LandHere Meadow(Sickness evil = Sickness.None) => new LandHere(LandKind.LongMeadow, evil);

        // ---- The sheet

        [Test]
        public void TheListsAreTheSheets()
        {
            string sheet = Sheets.Read("docs/sandbox/lands.md");
            var rows = Sheets.Table(sheet, "A share is a weight.");
            foreach (LandKind land in Enum.GetValues(typeof(LandKind)))
            {
                MobList list = MobLists.Real.Of(land);
                string name = land == LandKind.SunkCity ? "Sunk City" : land == LandKind.LongMeadow ? "Long Meadow"
                    : land == LandKind.SingingDunes ? "Singing Dunes" : land.ToString();
                // Those that are made: the Meadow has more on its sheet.
                string[] made = Enum.GetValues(typeof(MobKind)).Cast<MobKind>().Skip(1).Select(kind => Mob.Of(kind).Name).ToArray();
                string Said(string when) => string.Join(", ", (rows.SingleOrDefault(row => row[0] == name && row[1] == when)?[2] ?? "")
                    .Split(',').Select(one => one.Trim()).Where(one => made.Contains(one.TrimEnd("0123456789 ".ToCharArray()))));
                Assert.AreEqual(Said("day"), string.Join(", ", list.Day.Select(Name)), name);
                Assert.AreEqual(Said("night"), string.Join(", ", list.Night.Select(Name)), name);
                Assert.AreEqual(Said("below"), string.Join(", ", list.Below.Select(Name)), name);
                string rare = rows.SingleOrDefault(row => row[0] == name && row[1] == "rare")?[2] ?? "";
                Assert.AreEqual(rare, string.Join(", ", list.Rare.Select(one => $"{Mob.Of(one.Kind).Name}: {string.Join(", ", one.Times).ToLowerInvariant()}")), name);
            }
            Assert.AreEqual("Gulp 65, Hill Ram 35; Gulp 30, Crowcoat 35, Dandelion Owlet 35; Chimney Mole 60, Gulp 40", string.Join("; ", new[] { MobLists.Real.Of(LandKind.LongMeadow) }
                .SelectMany(list => new[] { list.Day, list.Night, list.Below }).Select(list => string.Join(", ", list.Select(Name)))));
            Assert.AreEqual("Trundler 60, Wick Snipper 25, Downpipe 15", string.Join(", ", MobLists.Real.Of(LandKind.SunkCity).Day.Select(Name)));
            string[] fog = Sheets.Table(sheet, "**Weather** joins").Single(row => row[1] == "Soot fog");
            Assert.AreEqual(new[] { "Sunk City", "Soot fog", "Moth Lamp 25" }, fog);
            Assert.AreEqual((Weather.SootFog, "Moth Lamp 25"),
                MobLists.Real.Of(LandKind.SunkCity).InWeather.Select(one => (one.Weather, Name(one.Joins))).Single());
            string[] snow = Sheets.Table(sheet, "**Weather** joins").Single(row => row[1] == "Snowfall");
            Assert.AreEqual(new[] { "Whitewood", "Snowfall", "Nine Breaths 20" }, snow);
            Assert.AreEqual((Weather.Snowfall, "Nine Breaths 20"),
                MobLists.Real.Of(LandKind.Whitewood).InWeather.Select(one => (one.Weather, Name(one.Joins))).Single());
            Assert.AreEqual("Frost Gulp 60, Seven Coats 40; Frost Gulp 30, Still Coming 40, Nine Breaths 30; Umbrella Bat 60, Frost Gulp 40", string.Join("; ",
                new[] { MobLists.Real.Of(LandKind.Whitewood) }.SelectMany(list => new[] { list.Day, list.Night, list.Below }).Select(list => string.Join(", ", list.Select(Name)))));
            StringAssert.Contains($"**1 in {MobLists.RareOdds}** a rare one", sheet);
        }

        // ---- Today's World

        private static MobKind[] Come(LandHere here, MobTime time, Weather weather = Weather.None)
        {
            var random = new Random(3);
            // After the first Dim, so that all of them come.
            return Enumerable.Range(0, 2000)
                .Select(i => MobLists.Real.Draw(here, time, weather, 0, Nobody, new Rolls(random.Next), WorldClock.BrightLasts))
                .Distinct().OrderBy(kind => kind).ToArray();
        }

        [Test]
        public void InAnOldWorldTheSixOfTodayCome()
        {
            var city = new LandHere(LandKind.SunkCity);
            MobKind[] day = { MobKind.Trundler, MobKind.WickSnipper, MobKind.Downpipe };
            Assert.AreEqual(day, Come(city, MobTime.Day));
            Assert.AreEqual(day.Append(MobKind.MothLamp).Append(MobKind.ButtonThief), Come(city, MobTime.Night));
            // These six, whatever is made for other lands.
            Assert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, Come(city, MobTime.Below).Select(kind => (int)kind));
            Assert.AreEqual(day.Append(MobKind.MothLamp), Come(city, MobTime.Day, Weather.SootFog));
            Assert.AreEqual(day, Come(city, MobTime.Day, (Weather)99), "another weather");
        }

        [Test]
        public void InTheMeadowComeItsOwn()
        {
            var meadow = new LandHere(LandKind.LongMeadow);
            MobKind[] gulps = { MobKind.Gulp, MobKind.LuckyGulp };
            Assert.AreEqual(gulps.Append(MobKind.HillRam), Come(meadow, MobTime.Day));
            CollectionAssert.AreEquivalent(gulps.Append(MobKind.Crowcoat).Append(MobKind.DandelionOwlet), Come(meadow, MobTime.Night));
            Assert.AreEqual(gulps.Append(MobKind.ChimneyMole), Come(meadow, MobTime.Below));
        }

        [Test]
        public void FourHumpIsRareOnlyByDayAndTheDunesHaveAllTheirMobs()
        {
            var dunes = new LandHere(LandKind.SingingDunes);
            MobList list = MobLists.Real.Of(dunes.Land);
            Assert.AreEqual("Sand Gulp 70, Kind Shade 30", string.Join(", ", list.Day.Select(Name)));
            Assert.AreEqual("Sand Gulp 25, Nobody's Tracks 40, Pantomime Camel 35", string.Join(", ", list.Night.Select(Name)));
            Assert.AreEqual("Loose End 70, Sand Gulp 30", string.Join(", ", list.Below.Select(Name)));
            Assert.AreEqual(("Sandstorm", "Nobody's Tracks 30"), list.InWeather.Select(one => (one.Weather.ToString(), Name(one.Joins))).Single());
            MobKind caravan = (MobKind)44;
            Assert.AreEqual(caravan, list.Rare.Single().Kind);
            CollectionAssert.AreEqual(new[] { MobTime.Day }, list.Rare.Single().Times);
            var line = Mob.Of(caravan);
            Assert.AreEqual(("Four-Hump", 5f, 3.5f, 2f), (line.Name, line.Width, line.Height, line.Speed));
            Assert.AreEqual((0, 0, 0, false, true), (line.Health, line.Hit, line.Coins, line.HoldsThread, line.IsLeftAlone));
            Assert.IsEmpty(MobDrops.LinesOf(caravan));
            Assert.AreEqual(caravan, MobLists.Real.Draw(dunes, MobTime.Day, Weather.None, 0, Nobody, new Rolls(n => 0), 0));
            Assert.AreEqual(MobKind.SandGulp, MobLists.Real.Draw(dunes, MobTime.Day, Weather.None, 0, new[] { caravan }, new Rolls(n => 0), 0));
        }

        [Test]
        public void InTheWhitewoodComeItsOwn()
        {
            var wood = new LandHere(LandKind.Whitewood);
            MobKind[] day = { MobKind.FrostGulp, MobKind.SevenCoats }, night = { MobKind.FrostGulp, MobKind.StillComing, MobKind.NineBreaths };
            Assert.AreEqual(day, Come(wood, MobTime.Day));
            Assert.AreEqual(day.Append(MobKind.NineBreaths), Come(wood, MobTime.Day, Weather.Snowfall));
            Assert.AreEqual(night, Come(wood, MobTime.Night));
            MobKind[] below = { MobKind.FrostGulp, MobKind.UmbrellaBat, MobKind.SummerBeetle };
            Assert.AreEqual(below, Come(wood, MobTime.Below));
            Assert.AreEqual(below, Come(wood, MobTime.Below, Weather.Snowfall), "No snow falls there.");
        }

        [Test]
        public void EachComesAsOftenAsItsShareSays()
        {
            var random = new Random(7);
            var city = new LandHere(LandKind.SunkCity);
            int trundlers = Enumerable.Range(0, 10000)
                .Count(i => MobLists.Real.Draw(city, MobTime.Day, Weather.None, 0, Nobody, new Rolls(random.Next), 0) == MobKind.Trundler);
            Assert.That(trundlers, Is.InRange(5800, 6200));
        }

        [Test]
        public void ALandWithoutAListHasNoMobs()
        {
            foreach (LandKind land in new[] { LandKind.Caverns, LandKind.OpenSky })
                foreach (MobTime time in Always)
                    Assert.AreEqual(new[] { MobKind.None }, Come(new LandHere(land), time), $"{land}, {time}");
            Assert.AreEqual(MobKind.None, Draw(new LandHere(Whitewood), MobTime.Below));
        }

        [Test]
        public void WhichListGoesByTheSpotAndTheClock()
        {
            var world = new World(100, 100) { LowestGround = 50 };
            Assert.AreEqual(MobTime.Day, MobLists.TimeAt(world, new Spot(5, 50), false));
            Assert.AreEqual(MobTime.Night, MobLists.TimeAt(world, new Spot(5, 50), true));
            Assert.AreEqual(MobTime.Below, MobLists.TimeAt(world, new Spot(5, 49), false), "also at noon");
            Assert.AreEqual(MobTime.Below, MobLists.TimeAt(world, new Spot(5, 49), true));
        }

        // ---- The draw

        [Test]
        public void TheSharesOfAListAreDrawn()
        {
            Assert.AreEqual(Gulp, Draw(Meadow(), MobTime.Day, NotRare, 64));
            Assert.AreEqual(Ram, Draw(Meadow(), MobTime.Day, NotRare, 65));
            Assert.AreEqual(Gulp, Draw(Meadow(), MobTime.Night, NotRare, 0));
            Assert.AreEqual(Mole, Draw(Meadow(), MobTime.Below, NotRare, 59));
        }

        [Test]
        public void OneInAHundredIsTheRareOneAndLuckHelps()
        {
            Assert.AreEqual(LuckyGulp, Draw(Meadow(), MobTime.Day, 99, 0));
            Assert.AreEqual(Gulp, Draw(Meadow(), MobTime.Day, 100, 0));
            Assert.AreEqual(LuckyGulp, Draw(Meadow(), MobTime.Day, Weather.None, Nobody, 50, 149, 0));
            Assert.AreEqual(Gulp, Draw(Meadow(), MobTime.Day, Weather.None, Nobody, 50, 150, 0));
        }

        [Test]
        public void ARareOneHasItsOwnTimes()
        {
            Assert.AreEqual(WhiteOne, Draw(new LandHere(Whitewood), MobTime.Night, 0, 0));
            Assert.AreEqual(Ape, Draw(new LandHere(Whitewood), MobTime.Day, 0), "by day nobody asks for it");
        }

        [Test]
        public void NeverTwoRareOnesNearTheSamePlayer()
        {
            Assert.AreEqual(Gulp, Draw(Meadow(), MobTime.Day, Weather.None, new[] { Gulp, WhiteOne }, 0, 0), "one of another land counts too");
            Assert.AreEqual(Gulp, Draw(Meadow(), MobTime.Day, Weather.None, new[] { Prize }, 0, 0), "and one of an evil");
            Assert.AreEqual(LuckyGulp, Draw(Meadow(), MobTime.Day, Weather.None, new[] { Gulp, Ape }, 0, 0, 0));
            Assert.Throws<ArgumentNullException>(() => Lists.Draw(Meadow(), MobTime.Day, Weather.None, 0, null, new Rolls(below => 0), 0));
        }

        [Test]
        public void WeatherJoinsOnTheSurfaceOnly()
        {
            Assert.AreEqual(Ram, Draw(Meadow(), MobTime.Day, Weather.SootFog, Nobody, 0, NotRare, 99));
            Assert.AreEqual(Frog, Draw(Meadow(), MobTime.Day, Weather.SootFog, Nobody, 0, NotRare, 100));
            Assert.AreEqual(Frog, Draw(Meadow(), MobTime.Night, Weather.SootFog, Nobody, 0, NotRare, 1));
            // The very last of the list: one that had joined would stand there.
            MobKind Last(MobTime time) => Lists.Draw(Meadow(), time, Weather.SootFog, 0, Nobody, new Rolls(below => below - 1), 0);
            Assert.AreEqual(Frog, Last(MobTime.Day));
            Assert.AreEqual(Gulp, Last(MobTime.Below));
        }

        // ---- An evil on top

        [Test]
        public void OnAnyOtherLandTheEvilAndTheLandSendHalfEach()
        {
            var both = new LandHere(Whitewood, Sickness.Crumble);
            Assert.AreEqual(Ape, Draw(both, MobTime.Day, 0, 0));
            Assert.AreEqual(Pumpkin, Draw(both, MobTime.Day, 1, NotRare, 0));
            Assert.AreEqual(Prize, Draw(both, MobTime.Day, 1, 0, 0), "with its own rare one");
        }

        [Test]
        public void InTheMeadowAndTheCavernsOnlyTheEvilSendsItsMobs()
        {
            Assert.AreEqual(Pumpkin, Draw(Meadow(Sickness.Crumble), MobTime.Day, NotRare, 0));
            Assert.AreEqual(Pumpkin, Draw(new LandHere(LandKind.Caverns, Sickness.Crumble), MobTime.Below, 0));
            Assert.AreEqual(Ape, Draw(new LandHere(LandKind.Caverns), MobTime.Below, 0), "without an evil they have their own");
        }

        [Test]
        public void IfOneOfTheTwoHasNobodyForThisTimeTheOtherIsTakenAlone()
        {
            Assert.AreEqual(Ape, Draw(new LandHere(Whitewood, Sickness.Crumble), MobTime.Night, NotRare, 0), "the evil does not come by night");
            Assert.AreEqual(Gulp, Draw(Meadow(Sickness.Hush), MobTime.Day, NotRare, 0), "an evil without Mobs");
            Assert.AreEqual(Pumpkin, Draw(new LandHere(LandKind.OpenSky, Sickness.Crumble), MobTime.Day, NotRare, 0), "a land without Mobs");
        }
    }
}
