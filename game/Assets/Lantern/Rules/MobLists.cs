using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>When and where a Mob comes, for the lists.</summary>
    public enum MobTime
    {
        /// <summary>On the surface in the Bright.</summary>
        Day,
        /// <summary>On the surface in the Dim.</summary>
        Night,
        /// <summary>Under the lowest dry ground, at any hour.</summary>
        Below
    }

    /// <summary>What the sky does. There is no weather in the game yet.</summary>
    public enum Weather
    {
        None,
        SootFog,
        Snowfall,
        Sandstorm
    }

    /// <summary>One line of a list: this Mob, as often as its share says against the other shares.</summary>
    public readonly struct MobShare
    {
        public readonly MobKind Kind;
        public readonly int Share;

        public MobShare(MobKind kind, int share)
        {
            Kind = kind;
            Share = share;
        }

        public static implicit operator MobShare((MobKind Kind, int Share) line) => new MobShare(line.Kind, line.Share);
    }

    /// <summary>The Mobs of one land, or of one evil. What is left out is empty.</summary>
    public sealed class MobList
    {
        public MobShare[] Day = Array.Empty<MobShare>(), Night = Array.Empty<MobShare>(), Below = Array.Empty<MobShare>();
        /// <summary>They join the lists of the surface while that weather lasts.</summary>
        public (Weather Weather, MobShare Joins)[] InWeather = Array.Empty<(Weather, MobShare)>();
        /// <summary>The rare ones, each with the times at which it comes.</summary>
        public (MobKind Kind, MobTime[] Times)[] Rare = Array.Empty<(MobKind, MobTime[])>();

        internal MobShare[] At(MobTime time, Weather weather)
        {
            if (time == MobTime.Below)
                return Below;
            MobShare[] list = time == MobTime.Day ? Day : Night;
            return weather == Weather.None
                ? list
                : list.Concat(InWeather.Where(line => line.Weather == weather).Select(line => line.Joins)).ToArray();
        }
    }

    /// <summary>
    /// Which Mob comes by itself: docs/sandbox/lands.md, "Which Mobs come there", and a test reads the tables there. The
    /// Host asks Draw at each try of SpawnClock, for the Spot it tries. Whether that Mob can come there is for
    /// Mob.MayComeIn and MobSpawning.MayAppear; if not, the try has failed.
    /// </summary>
    public sealed class MobLists
    {
        /// <summary>One in so many is a rare one, where there is one.</summary>
        public const int RareOdds = 100;

        public static readonly MobLists Real = new MobLists(new Dictionary<LandKind, MobList>
        {
            [LandKind.SunkCity] = new MobList
            {
                Day = new MobShare[] { (MobKind.Trundler, 60), (MobKind.WickSnipper, 25), (MobKind.Downpipe, 15) },
                Night = new MobShare[]
                {
                    (MobKind.Trundler, 30), (MobKind.WickSnipper, 20), (MobKind.Downpipe, 10), (MobKind.MothLamp, 25), (MobKind.ButtonThief, 15)
                },
                Below = new MobShare[]
                {
                    (MobKind.Trundler, 25), (MobKind.WickSnipper, 20), (MobKind.Downpipe, 10), (MobKind.SiltDiver, 20),
                    (MobKind.MothLamp, 15), (MobKind.ButtonThief, 10)
                },
                InWeather = new (Weather, MobShare)[] { (Weather.SootFog, (MobKind.MothLamp, 25)) }
            },
            // The others of its sheet join when they are made.
            [LandKind.LongMeadow] = new MobList
            {
                Day = new MobShare[] { (MobKind.Gulp, 65), (MobKind.HillRam, 35) },
                Night = new MobShare[] { (MobKind.Gulp, 30), (MobKind.Crowcoat, 35), (MobKind.DandelionOwlet, 35) },
                Below = new MobShare[] { (MobKind.ChimneyMole, 60), (MobKind.Gulp, 40) },
                Rare = new[] { (MobKind.LuckyGulp, new[] { MobTime.Day, MobTime.Night, MobTime.Below }) }
            },
            [LandKind.SingingDunes] = new MobList
            {
                Day = new MobShare[] { (MobKind.SandGulp, 70), (MobKind.KindShade, 30) },
                Night = new MobShare[] { (MobKind.SandGulp, 25), (MobKind.NobodysTracks, 40), (MobKind.PantomimeCamel, 35) },
                Below = new MobShare[] { (MobKind.LooseEnd, 70), (MobKind.SandGulp, 30) },
                InWeather = new (Weather, MobShare)[] { (Weather.Sandstorm, (MobKind.NobodysTracks, 30)) },
                Rare = new[] { (MobKind.FourHump, new[] { MobTime.Day }) }
            },
            [LandKind.Whitewood] = new MobList
            {
                Day = new MobShare[] { (MobKind.FrostGulp, 60), (MobKind.SevenCoats, 40) },
                Night = new MobShare[] { (MobKind.FrostGulp, 30), (MobKind.StillComing, 40), (MobKind.NineBreaths, 30) },
                Below = new MobShare[] { (MobKind.UmbrellaBat, 60), (MobKind.FrostGulp, 40) },
                InWeather = new (Weather, MobShare)[] { (Weather.Snowfall, (MobKind.NineBreaths, 20)) },
                Rare = new[] { (MobKind.SummerBeetle, new[] { MobTime.Below }) }
            }
        }, new Dictionary<Sickness, MobList>());

        private static readonly MobList nobody = new MobList();

        private readonly IReadOnlyDictionary<LandKind, MobList> lands;
        private readonly IReadOnlyDictionary<Sickness, MobList> evils;

        public MobLists(IReadOnlyDictionary<LandKind, MobList> lands, IReadOnlyDictionary<Sickness, MobList> evils)
        {
            this.lands = lands ?? throw new ArgumentNullException(nameof(lands));
            this.evils = evils ?? throw new ArgumentNullException(nameof(evils));
        }

        /// <summary>The list of a land. Empty for a land that has none.</summary>
        public MobList Of(LandKind land) => lands.TryGetValue(land, out MobList list) ? list : nobody;

        public MobList Of(Sickness evil) => evils.TryGetValue(evil, out MobList list) ? list : nobody;

        /// <summary>Which list a Spot has. isDim is the World's clock.</summary>
        public static MobTime TimeAt(World world, Spot spot, bool isDim) =>
            !LandTable.IsSurface(world, spot) ? MobTime.Below : isDim ? MobTime.Night : MobTime.Day;

        /// <summary>
        /// Who comes, or None: here is LandTable.At for the Spot, luck that of the player it comes for, and near the
        /// Mobs that are near that player: never two rare ones. worldTime is WorldClock.Time: None too for a Mob that does
        /// not come so early (Mob.NotBefore).
        /// </summary>
        public MobKind Draw(LandHere here, MobTime time, Weather weather, int luck, IEnumerable<MobKind> near, Rolls rolls,
            double worldTime)
        {
            MobKind drawn = Drawn(here, time, weather, luck, near, rolls);
            // One that does not come yet: the try fails, and nothing comes in its place.
            return worldTime < Mob.ComesFrom(drawn) ? MobKind.None : drawn;
        }

        private MobKind Drawn(LandHere here, MobTime time, Weather weather, int luck, IEnumerable<MobKind> near, Rolls rolls)
        {
            if (near == null)
                throw new ArgumentNullException(nameof(near));
            MobList list = Choose(here, time, weather, rolls);
            MobKind[] rare = list.Rare.Where(one => one.Times.Contains(time)).Select(one => one.Kind).ToArray();
            if (rare.Length > 0 && !near.Any(IsRare) && rolls.Happens(1, RareOdds, luck))
                return rare[rolls.OneOf(Array.ConvertAll(rare, one => 1))];
            MobShare[] usual = list.At(time, weather);
            return usual.Length == 0 ? MobKind.None : usual[rolls.OneOf(Array.ConvertAll(usual, line => line.Share))].Kind;
        }

        // The land's or the evil's. If one has nobody for this time, the other.
        private MobList Choose(LandHere here, MobTime time, Weather weather, Rolls rolls)
        {
            MobList land = Of(here.Land), evil = Of(here.Evil);
            if (evil.At(time, weather).Length == 0)
                return land;
            if (LandTable.IsOrdinary(here.Land) || land.At(time, weather).Length == 0)
                return evil;
            return rolls.OneOf(new[] { 1, 1 }) == 0 ? land : evil;
        }

        private bool IsRare(MobKind kind) => lands.Values.Concat(evils.Values).Any(list => list.Rare.Any(one => one.Kind == kind));
    }
}
