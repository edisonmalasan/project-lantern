using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// Who a Mob is. The number is the one in docs/sandbox/mobs.md, and from 27 on in the sheet of its land: never
    /// change one, and never use one again.
    /// </summary>
    public enum MobKind : byte
    {
        None = 0,
        Trundler = 1,
        WickSnipper = 2,
        Downpipe = 3,
        SiltDiver = 4,
        MothLamp = 5,
        ButtonThief = 6,
        Gulp = 27,
        LuckyGulp = 28,
        HillRam = 29,
        Crowcoat = 30,
        ChimneyMole = 31
    }

    /// <summary>How a Mob gets about.</summary>
    public enum MobMoves
    {
        Walks,
        /// <summary>Through pipes, from mouth to mouth.</summary>
        Pipes,
        /// <summary>Through loose ground.</summary>
        Digs,
        /// <summary>Through the air.</summary>
        Floats,
        /// <summary>In hops along the ground, never on feet.</summary>
        Hops
    }

    /// <summary>
    /// The numbers of one kind of Mob. Distances are in Blocks, speeds in Blocks a second, times in seconds.
    /// They are those of docs/sandbox/mobs.md and mob-numbers.md, and a test reads them there.
    /// </summary>
    public sealed class Mob
    {
        /// <summary>Every usual Mob drops 1 to 3 of its material.</summary>
        public const int LeastMaterial = 1, MostMaterial = 3;

        /// <summary>In the dark it sees a player's Light from this many times as far.</summary>
        public const float DarkSight = 1.5f;

        /// <summary>The shape of its attack; null where none is built yet.</summary>
        public readonly AttackShape Attack;
        public readonly MobKind Kind;
        public readonly string Name;
        public readonly int Stage, Health, Hits, Hit;
        /// <summary>The room it takes up. For the Downpipe, the room it needs; what can be hit while it leans out is
        /// PipeMouths.LeaningOut.</summary>
        public readonly float Width, Height;
        public readonly MobMoves Moves;
        /// <summary>It goes on its feet.</summary>
        public bool Walks => Moves == MobMoves.Walks;
        /// <summary>How it hops; null if it does not.</summary>
        public readonly HopShape Hop;
        /// <summary>What its heavy hit takes; 0 if it has none.</summary>
        public readonly int HeavyHit;
        /// <summary>How far over the ground it hangs.</summary>
        public readonly float Lift;
        /// <summary>A Mob of the dark: it never comes on the lit surface.</summary>
        public readonly bool IsOfTheDark;
        /// <summary>A thread can be tied to it, while it is neither in the ground nor in a pipe.</summary>
        public readonly bool HoldsThread;

        public readonly float Above, Dazzled, KeptUpFor;
        public readonly double StampsFor, NotBefore;
        public readonly int MostNearOne;
        public bool ShunsBuilt => false;
        public int DamageFrom(int damage, bool fromBehind) => damage;
        public float RestAfter(RushEnd end) => Rest;

        // From when on the surface in the Dim is dark enough for a Mob of the dark, in WorldClock.Dimness.
        private const float DarkOnesFrom = 0.5f;

        /// <summary>
        /// Whether it may come to a Spot that is such a place. For a Spot on the surface, dimness is
        /// WorldClock.Dimness: as the Dim falls, a Mob of the dark waits until it is half dark.
        /// </summary>
        public bool MayComeIn(MobPlace place, float dimness = 1) => !(IsOfTheDark
            && (place == MobPlace.LitSurface || place == MobPlace.DimOrUnderground && dimness < DarkOnesFrom));

        /// <summary>How far it sees a player here.</summary>
        public float SightIn(bool dark) => dark ? Sight * DarkSight : Sight;

        /// <summary>How many Spots it takes up, across and upwards.</summary>
        public int Columns => (int)Math.Ceiling(Width);
        public int Rows => (int)Math.Ceiling(Height);

        /// <summary>
        /// Its body there: at is the left one of the Spots it takes up, in the row of its feet, or the pipe mouth it
        /// looks out of.
        /// </summary>
        public Body BodyAt(Spot at) => new Body(at.X + Columns / 2f, at.Y + Lift + Height / 2f, Width, Height);
        public readonly float Speed;
        /// <summary>How long it shows that an attack is coming, and how long it does nothing after one.</summary>
        public readonly float Warning, Rest, RestAfterWall;
        /// <summary>How far its attack goes, how fast, and how wide what it throws is; 0 if it throws nothing.</summary>
        public readonly float AttackFar, AttackSpeed, ShotWidth;
        /// <summary>How far it sees a player, and how far a taut thread; 0 if it does not care.</summary>
        public readonly float Sight, ThreadSight;
        public readonly int Coins;
        /// <summary>
        /// What it drops: always its material, sometimes its second thing, and rarely its special thing. A second thing
        /// of None is none: the Button Thief's is what it stole, a Gulp's what it ate.
        /// </summary>
        public readonly ItemKind Material, Second, Special;

        // A line with an attack shape says how far, how fast and how large there, and no more.
        private Mob(MobKind kind, string name, int stage, int health, int hits, int hit, float width, float height,
            float speed, float warning, float rest, float restAfterWall, float sight, float threadSight, int coins,
            ItemKind material, ItemKind second, ItemKind special, AttackShape attack = null, float attackFar = 0,
            float attackSpeed = 0, float shotWidth = 0, MobMoves moves = MobMoves.Walks, int heavyHit = 0,
            float lift = 0, bool dark = false, bool holdsThread = true, HopShape hop = null)
        {
            Hop = hop;
            Attack = attack;
            Moves = moves;
            HeavyHit = heavyHit;
            Lift = lift;
            IsOfTheDark = dark;
            HoldsThread = holdsThread;
            Kind = kind;
            Name = name;
            Stage = stage;
            Health = health;
            Hits = hits;
            Hit = hit;
            Width = width;
            Height = height;
            Speed = speed;
            Warning = warning;
            Rest = rest;
            RestAfterWall = restAfterWall;
            AttackFar = attack?.Far ?? attackFar;
            AttackSpeed = attack?.Speed ?? attackSpeed;
            ShotWidth = (attack as FanShape)?.Across ?? shotWidth;
            Sight = sight;
            ThreadSight = threadSight;
            Coins = coins;
            Material = material;
            Second = second;
            Special = special;
        }

        private static readonly Mob[] All =
        {
            new Mob(MobKind.Trundler, "Trundler", stage: 1, health: 30, hits: 3, hit: 20, width: 1.6f, height: 1.2f,
                speed: 2, warning: 0.6f, rest: 1.2f, restAfterWall: 2.4f, attack: new RushShape(far: 8, speed: 12),
                sight: 10, threadSight: 0, coins: 4, material: ItemKind.Scrap, second: ItemKind.Felt,
                special: ItemKind.FeltSoles),
            new Mob(MobKind.WickSnipper, "Wick Snipper", stage: 2, health: 40, hits: 3, hit: 26, width: 1, height: 1.6f,
                speed: 4, warning: 0.5f, rest: 1, restAfterWall: 1, attackFar: 3, attackSpeed: 14, shotWidth: 0,
                sight: 9, threadSight: 14, coins: 6, material: ItemKind.SnipperIron, second: ItemKind.ThreadWax,
                special: ItemKind.SecondKnot),
            new Mob(MobKind.Downpipe, "Downpipe", stage: 2, health: 40, hits: 3, hit: 26, width: 1, height: 1,
                speed: 5, warning: 0.7f, rest: 1.8f, restAfterWall: 1.8f, attackFar: 12, attackSpeed: 6, shotWidth: 1,
                sight: 12, threadSight: 0, coins: 6, material: ItemKind.LeadPipe, second: ItemKind.LeadPipe,
                special: ItemKind.SpareFuse, moves: MobMoves.Pipes, holdsThread: false),
            new Mob(MobKind.SiltDiver, "Silt Diver", stage: 2, health: 40, hits: 3, hit: 26, width: 1.2f, height: 1,
                speed: 5, warning: 0.8f, rest: 1.5f, restAfterWall: 1.5f,
                attack: new BurstShape(wide: (int)SiltDiver.BurstWide, high: 4, lasts: Burst.LastsFor),
                sight: 8, threadSight: 0, coins: 6, material: ItemKind.SiltPearl, second: ItemKind.SiltPearl,
                special: ItemKind.LamplighterCage, moves: MobMoves.Digs, heavyHit: 52),
            new Mob(MobKind.MothLamp, "Moth Lamp", stage: 2, health: 40, hits: 3, hit: 26, width: 1, height: 1.9f,
                speed: 1.5f, warning: 0.6f, rest: 2, restAfterWall: 2,
                attack: new FanShape(MothLamp.Moths, MothLamp.FanDegrees, speed: 6, far: 9, across: 0.4f),
                sight: 12, threadSight: 0, coins: 6, material: ItemKind.PaperWing, second: ItemKind.LampOil,
                special: ItemKind.PorchLight, moves: MobMoves.Floats, lift: 0.1f, dark: true),
            // It rests only after giving up: see ButtonThief.
            new Mob(MobKind.ButtonThief, "Button Thief", stage: 2, health: 40, hits: 3, hit: 26, width: 1,
                height: 1.5f, speed: 3, warning: 0.8f, rest: 0, restAfterWall: 0, attackFar: 1.5f, attackSpeed: 0,
                shotWidth: 0, sight: 10, threadSight: 0, coins: 6, material: ItemKind.Button, second: ItemKind.None,
                special: ItemKind.ButtonMice, dark: true),
            // What it ate changes some of this: GulpInside.
            new Mob(MobKind.Gulp, "Gulp", stage: 1, health: 30, hits: 3, hit: 20, width: 1.2f, height: 1, speed: 2.5f,
                warning: 0.6f, rest: 1.2f, restAfterWall: 1.2f, attack: new LeapShape(far: 5, high: 3, takes: 0.7f),
                sight: 10, threadSight: 0, coins: 4, material: ItemKind.Jelly, second: ItemKind.None,
                special: ItemKind.BouncingBoots, moves: MobMoves.Hops,
                hop: new HopShape(far: 2, high: 1.5f, air: 0.5f, ground: 0.3f)),
            // It attacks nobody. It gives the coins of 20 Mobs, less those of its trail.
            new Mob(MobKind.LuckyGulp, "Lucky Gulp", stage: 1, health: 20, hits: 2, hit: 0, width: 0.7f, height: 0.6f,
                speed: 8, warning: 0, rest: 0, restAfterWall: 0, sight: 12, threadSight: 0, coins: 80,
                material: ItemKind.None, second: ItemKind.None, special: ItemKind.BouncingBoots, moves: MobMoves.Hops,
                hop: new HopShape(far: 4, high: 1, air: 0.4f, ground: 0.1f))
        };

        private static readonly Dictionary<MobKind, Mob> ByKind = All.ToDictionary(mob => mob.Kind);

        public static Mob Of(MobKind kind) => ByKind.TryGetValue(kind, out Mob mob)
            ? mob
            : throw new ArgumentOutOfRangeException(nameof(kind), kind, "There is no such Mob.");
    }
}
