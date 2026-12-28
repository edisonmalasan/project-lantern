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
        LostPostman = 7,
        Gulp = 27,
        LuckyGulp = 28,
        HillRam = 29,
        Crowcoat = 30,
        ChimneyMole = 31,
        DandelionOwlet = 32,
        FrostGulp = 33,
        SevenCoats = 34,
        StillComing = 35,
        NineBreaths = 36,
        UmbrellaBat = 37,
        SummerBeetle = 38,
        SandGulp = 39,
        KindShade = 40,
        NobodysTracks = 41,
        PantomimeCamel = 42,
        LooseEnd = 43,
        FourHump = 44,
        /// <summary>Lost things of the Night (#98): WorldHost.StepCross moves them, and beating one only calms it.</summary>
        CrossBoot = 45,
        CrossUmbrella = 46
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
        Hops,
        /// <summary>In circles over a player (Circling). It waits on something that carries it.</summary>
        Flies,
        /// <summary>Along floor, wall and ceiling.</summary>
        Climbs,
        /// <summary>It hangs from a ceiling, falls, and flies up again: UmbrellaBat.</summary>
        Hangs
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
        /// <summary>How it circles; null if it does not fly.</summary>
        public readonly CircleShape Circle;
        /// <summary>It gets about on the ground, also if only now and then. MobWalking asks this.</summary>
        public bool GoesOnGround => Walks || Hop != null || Moves == MobMoves.Flies;
        /// <summary>So many of them attack one player at once, whatever the others do; 0 if it has no such rule (AttackTurns).</summary>
        public readonly int MostAtOnce;
        /// <summary>What its heavy hit takes; 0 if it has none.</summary>
        public readonly int HeavyHit;
        /// <summary>How far over the ground it hangs.</summary>
        public readonly float Lift;
        /// <summary>A Mob of the dark: it never comes on the lit surface.</summary>
        public readonly bool IsOfTheDark;
        /// <summary>A thread can be tied to it, while it is neither in the ground nor in a pipe.</summary>
        public readonly bool HoldsThread;

        /// <summary>It is a hook while it rests, and else no thread takes it: MobState.HoldsThread. No tap pulls it.</summary>
        public readonly bool IsHook;
        /// <summary>Its numbers while it Flies, open; null if it always has one shape. MobState.Line is the one to ask.</summary>
        public readonly Mob Open;

        /// <summary>
        /// What it carries over its body, which is not hit but needs room: the Hill Ram's oak.
        /// </summary>
        public readonly float Above;
        /// <summary>A hit on its back takes this many times as much: DamageFrom.</summary>
        public readonly float WeakBack;
        /// <summary>While it rests, a hit on its front takes this many times as much: MobState.DamageFrom.</summary>
        public readonly int HollowFront;
        /// <summary>
        /// While it lies there, a hit from above takes this many times as much: MobState.DamageFrom.
        /// </summary>
        public readonly int WeakTop;
        /// <summary>
        /// How long it stamps before it is cross with whoever stays near it (Temper); 0 if only a hit does that.
        /// </summary>
        public readonly double StampsFor;
        /// <summary>No more of them than so many come near one player; 0 if it has no such rule.</summary>
        public readonly int MostNearOne;
        /// <summary>None comes while the World's clock is under this.</summary>
        public readonly double NotBefore;
        /// <summary>So much longer it rests after its attack in a player's Light (MobAttack.Dazzle).</summary>
        public readonly float Dazzled;
        /// <summary>
        /// A digger's chimney shows where fewer Blocks than this lie above it (SiltDiver.Chimney), and its warning ends
        /// a thread on it; 0 if it has none.
        /// </summary>
        public readonly int ChimneyUnder;
        /// <summary>So long a thread can keep it above the ground after a burst (DragOut).</summary>
        public readonly float KeptUpFor;
        /// <summary>
        /// Until its turn to attack comes it stays between so near and so far from its player: MobWalking.Keep. 0 if it
        /// comes straight at them.
        /// </summary>
        public readonly float KeepsFrom, KeepsTo;
        /// <summary>
        /// What of it can be hit while it rests, on the ground in the middle of its room (MobState.Struck); 0 if all of
        /// it can.
        /// </summary>
        public readonly float RestsWide, RestsHigh;
        /// <summary>How much of its material it drops.</summary>
        public readonly int MaterialFrom, MaterialTo;
        /// <summary>How much of its second thing, when it drops it.</summary>
        public readonly int SecondCount;

        // What it is from so much health down, the lowest first.
        private readonly (int From, Mob Line)[] later;

        /// <summary>
        /// Its numbers with so much health left. Most are the same to the end; one that has another shape from some health
        /// down has another line then, of the same kind. MobState.Line is the one to ask for a Mob that is there.
        /// </summary>
        public Mob At(int health)
        {
            foreach ((int from, Mob line) in later)
                if (health <= from)
                    return line;
            return this;
        }

        /// <summary>
        /// It hurts nobody, and what fights by itself leaves it alone: Helpers, moths, bells, boxes and fire that leaps.
        /// </summary>
        public readonly bool IsLeftAlone;

        /// <summary>It digs in meadow soil too, which is firm ground.</summary>
        public readonly bool DigsSoil;

        /// <summary>It digs in no ground that somebody built, and comes up through none.</summary>
        public bool ShunsBuilt => Attack is BurstShape burst && burst.SparesBuilt;

        /// <summary>What a hit of so much takes from it.</summary>
        public int DamageFrom(int damage, bool fromBehind) =>
            fromBehind ? (int)Math.Round(damage * WeakBack, MidpointRounding.AwayFromZero) : damage;

        /// <summary>How long it rests after a rush that ended so: longer unless it ran its whole way.</summary>
        public float RestAfter(RushEnd end) => end == RushEnd.Far ? Rest : RestAfterWall;

        /// <summary>From which time on this one comes, also for a number that has no line.</summary>
        public static double ComesFrom(MobKind kind) => ByKind.TryGetValue(kind, out Mob mob) ? mob.NotBefore : 0;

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

        /// <summary>For every weapon that does more to small ones. A boss, a Boss Part and a mini boss are no small Mobs.</summary>
        public bool IsSmall => Width <= 2 && Height <= 2;

        /// <summary>How many Spots it needs, across and upwards: with what it carries.</summary>
        public int Columns => (int)Math.Ceiling(Width);
        public int Rows => (int)Math.Ceiling(Height + Above);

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
        public readonly ItemKind Material, Second, Special, OtherSpecial;


        // A line with an attack shape says how far, how fast and how large there, and no more.
        private Mob(MobKind kind, string name, int stage, int health, int hits, int hit, float width, float height,
            float speed, float warning, float rest, float restAfterWall, float sight, float threadSight, int coins,
            ItemKind material, ItemKind second, ItemKind special, AttackShape attack = null, float attackFar = 0,
            float attackSpeed = 0, float shotWidth = 0, MobMoves moves = MobMoves.Walks, int heavyHit = 0,
            float lift = 0, bool dark = false, bool holdsThread = true, HopShape hop = null, float above = 0,
            float weakBack = 1, double stamps = 0, int mostNearOne = 0, double notBefore = 0, float dazzled = 0,
            int chimneyUnder = 0, float keptUp = 0, bool digsSoil = false, float keepsFrom = 0, float keepsTo = 0,
            float restsWide = 0, float restsHigh = 0, int materialFrom = LeastMaterial, int materialTo = MostMaterial,
            int secondCount = 1, CircleShape circle = null, int mostAtOnce = 0, int hollowFront = 1,
            int weakTop = 1, bool leftAlone = false, ItemKind otherSpecial = ItemKind.None,
            bool hook = false, Mob open = null, params (int From, Mob Line)[] later)
        {
            KeepsFrom = keepsFrom;
            KeepsTo = keepsTo;
            RestsWide = restsWide;
            RestsHigh = restsHigh;
            MaterialFrom = materialFrom;
            MaterialTo = materialTo;
            HollowFront = hollowFront;
            SecondCount = secondCount;
            WeakTop = weakTop;
            IsLeftAlone = leftAlone;
            IsHook = hook;
            Open = open;
            this.later = later;
            Circle = circle;
            MostAtOnce = mostAtOnce;
            Above = above;
            WeakBack = weakBack;
            StampsFor = stamps;
            MostNearOne = mostNearOne;
            NotBefore = notBefore;
            Dazzled = dazzled;
            ChimneyUnder = chimneyUnder;
            KeptUpFor = keptUp;
            DigsSoil = digsSoil;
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
            OtherSpecial = otherSpecial;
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
            new Mob(MobKind.LostPostman, "Lost Postman", stage: 3, health: 70, hits: 4, hit: 34, width: 1,
                height: 1.8f, speed: 4, warning: 0.6f, rest: 1.6f, restAfterWall: 1.6f,
                attack: new FanShape(shots: 3, degrees: 30, speed: 11, far: 12, across: 0.4f),
                sight: 12, threadSight: 0, coins: 9, material: ItemKind.Stamp, second: ItemKind.MapLetter,
                special: ItemKind.ReturnedPost, keepsFrom: 9, keepsTo: 11),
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
                hop: new HopShape(far: 4, high: 1, air: 0.4f, ground: 0.1f)),
            // Calm until it is hit, or somebody stays while it stamps. It runs as the Trundler does.
            new Mob(MobKind.HillRam, "Hill Ram", stage: 1, health: 40, hits: 4, hit: 20, width: 2.4f, height: 2,
                speed: 3, warning: 0.7f, rest: 1.2f, restAfterWall: 2.4f, attack: new RushShape(far: 10, speed: 13),
                sight: 8, threadSight: 0, coins: 4, material: ItemKind.MossWool, second: ItemKind.RootHorn,
                special: ItemKind.HardHead, above: 1.5f, weakBack: 1.5f, stamps: 1),
            // It moves only unlit: CoatMind.
            new Mob(MobKind.Crowcoat, "Crowcoat", stage: 1, health: 30, hits: 3, hit: 20, width: 1, height: 1.8f,
                speed: 5, warning: 0.8f, rest: 1.5f, restAfterWall: 1.5f, attack: new SwingShape(far: 2, lasts: 0.2f),
                sight: 12, threadSight: 0, coins: 4, material: ItemKind.PatchCloth, second: ItemKind.TurnipLantern,
                special: ItemKind.TurnipGrin, mostNearOne: 2, dark: true),
            // It digs as the Silt Diver does, with that one's rules in SiltDiver.
            new Mob(MobKind.ChimneyMole, "Chimney Mole", stage: 1, health: 30, hits: 3, hit: 20, width: 1.2f, height: 1,
                speed: 4, warning: 0.8f, rest: 1.8f, restAfterWall: 1.8f,
                attack: new BurstShape(wide: 2, high: 3, lasts: Burst.LastsFor, sparesBuilt: true),
                sight: 6, threadSight: 0, coins: 4, material: ItemKind.Velvet, second: ItemKind.BrassOre,
                special: ItemKind.DirtyFingernails, moves: MobMoves.Digs, heavyHit: 40,
                notBefore: WorldClock.BrightLasts, dazzled: 1, chimneyUnder: 2, keptUp: 3, digsSoil: true),
            // It sleeps, circles and swoops, and loses its seeds: OwletMind.
            new Mob(MobKind.DandelionOwlet, "Dandelion Owlet", stage: 1, health: 20, hits: 2, hit: 20, width: 1, height: 0.9f,
                speed: 6, warning: 0.7f, rest: 1.5f, restAfterWall: (float)OwletMind.SitsFor,
                attack: new SwoopShape(far: 14, speed: 14, wide: 1), sight: 14, threadSight: 0, coins: 4,
                material: ItemKind.DandelionDown, second: ItemKind.None, special: ItemKind.RoundEyes, moves: MobMoves.Flies,
                dark: true, circle: new CircleShape(over: 5, aside: 4, upAndDown: 1), mostAtOnce: 1),
            // It slides on after its leap, and is soft where it is warm: FrostGulp.
            new Mob(MobKind.FrostGulp, "Frost Gulp", stage: 2, health: 40, hits: 4, hit: 26, width: 1.2f, height: 1, speed: 2.5f,
                warning: 0.6f, rest: 1.2f, restAfterWall: 1.2f, attack: new LeapShape(far: 4, high: 2.5f, takes: 0.6f),
                sight: 10, threadSight: 0, coins: 6, material: ItemKind.Jelly, second: ItemKind.Ice,
                special: ItemKind.ThumbSkates, moves: MobMoves.Hops,
                hop: new HopShape(far: 2, high: 1.5f, air: 0.5f, ground: 0.3f), secondCount: 2),
            SevenCoatsLine(),
            // How hard it hits depends on how far it has walked, RollingBalls. The largest ball is its heavy hit.
            new Mob(MobKind.StillComing, "Still Coming", stage: 2, health: 80, hits: 8, hit: 26, width: 2, height: 1.9f,
                speed: 2.5f, warning: 0.8f, rest: 2, restAfterWall: 2, attack: new ThrowShape(far: 10, speed: 10, between: 0.4f),
                sight: 14, threadSight: 0, coins: 6, material: ItemKind.Timber, second: ItemKind.Door,
                special: ItemKind.SnowRoller, heavyHit: 52, materialFrom: 2, materialTo: 4, hollowFront: 2),
            // It digs as the Silt Diver does, but goes to what is warm: NineBreaths. What it sees is how far it feels that.
            new Mob(MobKind.NineBreaths, "Nine Breaths", stage: 2, health: 80, hits: 8, hit: 26, width: 6, height: 1,
                speed: 5, warning: 0.9f, rest: 2.5f, restAfterWall: 2.5f,
                attack: new BurstShape(wide: 4, high: 3, lasts: Burst.LastsFor, sparesBuilt: true),
                sight: 16, threadSight: 0, coins: 6, material: ItemKind.WhiteHide, second: ItemKind.Claw,
                special: ItemKind.HoldYourBreath, moves: MobMoves.Digs, heavyHit: 52, mostNearOne: 1, materialFrom: 2,
                materialTo: 4, weakTop: 2),
            // Any hit ends it, whatever its health: MobState.DamageFrom. What it gives is in its case: WorldHost.CaseOpens.
            UmbrellaBatLine(),
            new Mob(MobKind.SummerBeetle, "Summer Beetle", stage: 2, health: 20, hits: 2, hit: 0, width: 1, height: 0.8f,
                speed: 3, warning: 0, rest: 0, restAfterWall: 0, sight: 8, threadSight: 0, coins: 0,
                material: ItemKind.SummerGem, second: ItemKind.None, special: ItemKind.None, moves: MobMoves.Climbs,
                holdsThread: false, leftAlone: true),
            // It has always eaten a sandcastle, so GulpInside has nothing for it. Hit, it runs apart: SandGulp.
            new Mob(MobKind.SandGulp, "Sand Gulp", stage: 2, health: 40, hits: 4, hit: 26, width: 1.2f, height: 1, speed: 2.5f,
                warning: 0.6f, rest: 1.2f, restAfterWall: 1.2f, attack: new LeapShape(far: 5, high: 3, takes: 0.7f),
                sight: 10, threadSight: 0, coins: 6, material: ItemKind.Jelly, second: ItemKind.Sand, secondCount: 3,
                special: ItemKind.BucketAndSpade, moves: MobMoves.Hops,
                hop: new HopShape(far: 2, high: 1.5f, air: 0.5f, ground: 0.3f)),
            new Mob(MobKind.KindShade, "Kind Shade", stage: 2, health: 80, hits: 8, hit: 52, width: 1.6f, height: 4,
                speed: 4, warning: 0.9f, rest: 2, restAfterWall: 2, sight: 24, threadSight: 0, coins: 6, mostNearOne: 1,
                material: ItemKind.StripedSkin, materialFrom: 2, materialTo: 4, second: ItemKind.LongBone, special: ItemKind.ParasolHat),
            new Mob(MobKind.NobodysTracks, "Nobody's Tracks", stage: 2, health: 20, hits: 2, hit: 26, width: 1.2f, height: 1,
                speed: 7, warning: 0.6f, rest: 1, restAfterWall: 1, sight: 16, threadSight: 0, coins: 6,
                material: ItemKind.Bone, materialFrom: 1, materialTo: 1, second: ItemKind.None, special: ItemKind.ThighBone,
                attack: new LeapShape(far: 5, high: 2, takes: 5f / 12)),
            new Mob(MobKind.PantomimeCamel, "Pantomime Camel", stage: 2, health: 80, hits: 8, hit: 26, width: 2.4f, height: 1.9f,
                speed: 3, warning: 0.7f, rest: 1.6f, restAfterWall: 1.6f, sight: 12, threadSight: 0, coins: 6,
                material: ItemKind.Sacking, materialFrom: 2, materialTo: 4, second: ItemKind.Button, secondCount: 3,
                special: ItemKind.WoodenHead, otherSpecial: ItemKind.CamelSpit),
            LooseEndLine(),
            new Mob(MobKind.FourHump, "Four-Hump", stage: 2, health: 0, hits: 0, hit: 0, width: 5, height: 3.5f,
                speed: 2, warning: 0, rest: 0, restAfterWall: 0, sight: 0, threadSight: 0, coins: 0,
                material: ItemKind.None, second: ItemKind.None, special: ItemKind.None, holdsThread: false, leftAlone: true),
            // Beating one of these two gives nothing by itself: WorldHost.CrossBootCalmed. The kick is in CrossBoot.
            new Mob(MobKind.CrossBoot, "Cross Boot", stage: 3, health: 35, hits: 2, hit: 34, width: 0.9f, height: 0.9f,
                speed: 5, warning: 0.6f, rest: 1.4f, restAfterWall: 1.4f, attack: new SwingShape(far: CrossBoot.KickFar, lasts: 0.2f),
                sight: 12, threadSight: 0, coins: 0, material: ItemKind.None, second: ItemKind.None, special: ItemKind.None,
                moves: MobMoves.Hops, hop: new HopShape(far: 2, high: 0.8f, air: 0.3f, ground: 0.1f)),
            // Its dive is in CrossUmbrella.
            new Mob(MobKind.CrossUmbrella, "Cross Umbrella", stage: 3, health: 35, hits: 2, hit: 34, width: 0.9f, height: 0.9f,
                speed: 4, warning: 0.7f, rest: 1.2f, restAfterWall: 1.2f, attackFar: 9, attackSpeed: 12, sight: 12, threadSight: 0,
                coins: 0, material: ItemKind.None, second: ItemKind.None, special: ItemKind.None, moves: MobMoves.Floats)
        };

        private static readonly Mob CamelFront = Half(front: true), CamelBack = Half(front: false);

        private static Mob Half(bool front) => new Mob(MobKind.PantomimeCamel, "Pantomime Camel", stage: 2,
            health: 20, hits: 2, hit: 26, width: 1, height: front ? 1.9f : 1.4f, speed: front ? 5 : 6,
            warning: front ? 0.7f : 0.6f, rest: 1.6f, restAfterWall: 1.6f, sight: 12, threadSight: 0,
            coins: 0, material: ItemKind.None, second: ItemKind.None, special: ItemKind.None);

        internal Mob InForm(MobForm form) => form switch
        {
            MobForm.Whole => this,
            MobForm.Front when Kind == MobKind.PantomimeCamel => CamelFront,
            MobForm.Back when Kind == MobKind.PantomimeCamel => CamelBack,
            _ => throw new ArgumentException("That Mob has no such form.", nameof(form))
        };

        private static Mob LooseEndLine()
        {
            var arm = new ArmShape(far: 4, high: 1, lasts: 0.2f);
            Mob WithArms(float rest, params (int From, Mob Line)[] later) => new Mob(MobKind.LooseEnd, "Loose End",
                stage: 2, health: 40, hits: 4, hit: 26, width: 1, height: 1.9f, speed: 4, warning: 0.6f, rest: rest,
                restAfterWall: rest, attack: arm, sight: 10, threadSight: 0, coins: 6, material: ItemKind.Bandage,
                second: ItemKind.None, special: ItemKind.ShoppingList, later: later);
            return WithArms(1.4f, (20, WithArms(2)));
        }

        // Lower after four of its coats, and under the last one the general on foot.
        private static Mob SevenCoatsLine()
        {
            var lance = new RushShape(far: 10, speed: 12, ahead: 1.5f, high: 1);
            Mob Drift(float height, params (int From, Mob Line)[] later) => new Mob(MobKind.SevenCoats, "Seven Coats",
                stage: 2, health: 80, hits: 8, hit: 26, width: 3, height: height, speed: 3, warning: 0.7f, rest: 2.5f,
                restAfterWall: 3.5f, attack: lance, sight: 14, threadSight: 0, coins: 6, material: ItemKind.Fur,
                second: ItemKind.Button, special: ItemKind.OneMoreCoat, keepsFrom: 8, keepsTo: 12, restsWide: 1.2f,
                restsHigh: 1.2f, materialFrom: 2, materialTo: 4, later: later);
            var general = new Mob(MobKind.SevenCoats, "Seven Coats", stage: 2, health: 80, hits: 8, hit: 13, width: 0.7f,
                height: 0.7f, speed: 5, warning: 0.6f, rest: 1, restAfterWall: 1,
                attack: new SwingShape(far: 1.5f, lasts: 0.2f), sight: 14, threadSight: 0, coins: 6,
                material: ItemKind.Fur, second: ItemKind.Button, special: ItemKind.OneMoreCoat, materialFrom: 2,
                materialTo: 4);
            return Drift(1.9f, (10, general), (40, Drift(1.4f)));
        }

        // Shut it hangs, falls and sticks; open it flies.
        private static Mob UmbrellaBatLine()
        {
            var fall = new FallShape(aside: 1.5f, down: 12, speed: 20);
            Mob Bat(float width, float height, Mob open = null) => new Mob(MobKind.UmbrellaBat, "Umbrella Bat", stage: 2,
                health: 20, hits: 2, hit: 26, width: width, height: height, speed: 6, warning: 0.6f, rest: 2, restAfterWall: 2,
                attack: fall, sight: 12, threadSight: 0, coins: 6, material: ItemKind.Ice, second: ItemKind.None,
                special: ItemKind.Icicle, moves: MobMoves.Hangs, materialFrom: 1, materialTo: 1, hook: true, open: open);
            return Bat(0.6f, 1.2f, Bat(1.6f, 0.8f));
        }

        private static readonly Dictionary<MobKind, Mob> ByKind = All.ToDictionary(mob => mob.Kind);

        // Its health alone cannot tell this body from the last ten health of the mummy.
        public static readonly Mob WoundPot = new Mob(MobKind.LooseEnd, "Loose End", stage: 2, health: 10, hits: 1,
            hit: 0, width: 1, height: 1.5f, speed: 2.5f, warning: 0, rest: 0, restAfterWall: 0,
            sight: 10, threadSight: 0, coins: 6, material: ItemKind.Bandage, second: ItemKind.None,
            special: ItemKind.ShoppingList, moves: MobMoves.Hops,
            hop: new HopShape(far: 2, high: 1.5f, air: 0.5f, ground: 0.3f, step: 1));

        /// <summary>Whether this game has such a Mob.</summary>
        internal static bool IsKnown(MobKind kind) => ByKind.ContainsKey(kind);

        public static Mob Of(MobKind kind) => ByKind.TryGetValue(kind, out Mob mob)
            ? mob
            : throw new ArgumentOutOfRangeException(nameof(kind), kind, "There is no such Mob.");
    }
}
