using System;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>How the button works a weapon.</summary>
    public enum HandStyle : byte
    {
        /// <summary>A press swings; holding repeats.</summary>
        Swing,
        /// <summary>Holding winds, letting go shoots.</summary>
        Wound,
        /// <summary>A tap throws; holding on readies a second.</summary>
        Candle,
        /// <summary>A press throws; holding repeats. What is thrown flies by its own rules.</summary>
        Throw,
        /// <summary>One press, one use: holding is for something else.</summary>
        Once,
        /// <summary>A heavy swing; holding on leaves it standing in the ground, and LampAt says what a press does.</summary>
        Lamp,
        /// <summary>A light swing at the press; held on, it gives the order to the Helper.</summary>
        Baton,
        /// <summary>A tap sends a shot; held on after it, it says so once: the lamp is hung or clicked off.</summary>
        Hang,
        /// <summary>A press shoots; holding repeats.</summary>
        Shoot,
        /// <summary>A press throws many at once, each at somebody; holding repeats.</summary>
        Scatter,
        /// <summary>A swing that repeats while held. How strong it is only the Host decides: by the head of the Pond, or whether the Icicle has grown back.</summary>
        Chop,
        /// <summary>A line to the first thing, and what hangs there hurts all round it; holding repeats.</summary>
        Pull,
        /// <summary>A press sends a ball along the ground, by its own rules (RollerBall); holding repeats.</summary>
        Roll,
        /// <summary>Turn while held and throw on release.</summary>
        Orbit,
        /// <summary>A whip sweeps across the aim. Holding repeats.</summary>
        Line
    }

    /// <summary>What kind of weapon it is: what a thread adds to it (ThreadMoves), and later what makes it stronger.</summary>
    public enum WeaponClass : byte
    {
        Steel,
        Shot,
        Spark,
        Flock
    }

    /// <summary>What a blow of one strength does.</summary>
    public readonly struct Power
    {
        public readonly int Damage;
        /// <summary>How long a swing is, or how far a shot goes.</summary>
        public readonly float Reach;
        /// <summary>Blocks a second, and seconds, of a shot. 0 for a swing.</summary>
        public readonly float Speed, Life;
        /// <summary>What a shot falls, in Blocks a second, each second.</summary>
        public readonly float Falls;
        /// <summary>How near to a target the middle of a shot hits it.</summary>
        public readonly float Round;
        /// <summary>No swing on a thread throws it faster, in Blocks a second.</summary>
        public readonly float Fastest;

        public Power(int damage, float reach, float speed = 0f, float life = 0f, float falls = 0f,
            float round = WeaponHost.TargetRadius, float fastest = float.PositiveInfinity)
        {
            Fastest = fastest;
            Damage = damage;
            Reach = reach;
            Speed = speed;
            Life = life;
            Falls = falls;
            Round = round;
        }
    }

    /// <summary>
    /// The few kinds of attack behind the many weapons. How each is checked is written once, in WeaponHost. What a use
    /// leaves standing in the World is LeftThing.
    /// </summary>
    public enum AttackKind : byte
    {
        /// <summary>Everything near the hand, each once.</summary>
        Reaches,
        /// <summary>Along a path that every PC works out by itself. It hits one, unless its own rules say otherwise.</summary>
        Flies,
        /// <summary>Along a line through the World, at once.</summary>
        Runs,
        /// <summary>To the one whom the attacker's PC chose for it. It hits one.</summary>
        Follows
    }

    /// <summary>One of the things that a use brings forth.</summary>
    public readonly struct AttackPiece
    {
        public readonly AttackKind Kind;
        public readonly Power Power;

        public AttackPiece(AttackKind kind, Power power)
        {
            Kind = kind;
            Power = power;
        }
    }

    /// <summary>
    /// What a Spark weapon does with its player's Light: docs/sandbox/first-weapons.md, "The Big Spark, exactly". How it
    /// begins is Hand's matter, and whether it can be is the Host's.
    /// </summary>
    public sealed class BigSpark
    {
        /// <summary>In Light. What makes it cheaper never makes it cheaper than Least.</summary>
        public const int Costs = 3, Least = 2;
        /// <summary>The big flame hits what is in this box round its middle. For Blocks it is as thin as a small one.</summary>
        public const float FlameWide = 0.8f, FlameHigh = 1.4f;

        public readonly double Start, Hit, Rest;
        public readonly Power Power;
        /// <summary>Whom it hits burns so, if at all.</summary>
        public readonly Burn? Burns;

        public BigSpark(double start, double hit, double rest, Power power, Burn? burns = null)
        {
            Burns = burns;
            Start = start;
            Hit = hit;
            Rest = rest;
            Power = power;
        }

        /// <summary>What it costs somebody whose things take so much off.</summary>
        public static int Price(int less = 0) => Math.Max(Least, Costs - less);
    }

    /// <summary>One weapon's numbers: docs/sandbox/first-weapons.md. Times are seconds.</summary>
    public sealed class Weapon
    {
        public readonly ItemKind Kind;
        public readonly HandStyle Style;
        public readonly double Start, Hit, Rest;

        private readonly Power[] powers;
        private AttackPiece[] further = Array.Empty<AttackPiece>();

        public Weapon(ItemKind kind, HandStyle style, double start, double hit, double rest, params Power[] powers)
        {
            if (!(start >= 0 && hit >= 0 && rest >= 0 && start + hit + rest > 0))
                throw new ArgumentOutOfRangeException(nameof(rest), rest, "A use takes time, and no part of it less than none.");
            if (powers == null || powers.Length == 0)
                throw new ArgumentException("A weapon has a strength.", nameof(powers));
            Kind = kind;
            Style = style;
            Start = start;
            Hit = hit;
            Rest = rest;
            this.powers = (Power[])powers.Clone();
        }

        public WeaponClass Class => Style switch
        {
            HandStyle.Shoot when Kind == ItemKind.CamelSpit => WeaponClass.Spark,
            HandStyle.Throw when Kind == ItemKind.ThighBone => WeaponClass.Steel,
            HandStyle.Wound or HandStyle.Throw or HandStyle.Shoot or HandStyle.Roll => WeaponClass.Shot,
            HandStyle.Candle or HandStyle.Once or HandStyle.Hang or HandStyle.Scatter or HandStyle.Pull => WeaponClass.Spark,
            HandStyle.Baton or HandStyle.Line => WeaponClass.Flock,
            _ => WeaponClass.Steel
        };

        /// <summary>Whether its blow is a Shot. What is thrown, such as the stone, flies by its own rules.</summary>
        public bool Shoots => Style is HandStyle.Wound or HandStyle.Candle or HandStyle.Shoot or HandStyle.Hang;

        /// <summary>Whether its shot turns to whoever has an address of a Returned Post: the straight ones of the class Shot.</summary>
        public bool Turns => Kind is ItemKind.ReturnedPost or ItemKind.Springbow or ItemKind.StayThere;

        /// <summary>How many strengths it has: the beat of the Stray Hand, the clicks of the bow.</summary>
        public int Strengths => powers.Length;

        /// <summary>What a blow of this strength does, from 1.</summary>
        public Power Of(int strength) => strength >= 1 && strength <= Strengths
            ? powers[strength - 1]
            : throw new ArgumentOutOfRangeException(nameof(strength), strength, $"{Kind} has strengths 1 to {Strengths}.");

        /// <summary>The same weapon, whose every use also brings forth these, whatever its strength.</summary>
        public Weapon And(params AttackPiece[] pieces)
        {
            // The only line there is, the Low Note's, has rules of its own.
            if (Array.Exists(pieces, piece => piece.Kind == AttackKind.Runs))
                throw new ArgumentException("There is no rule yet for a further piece that runs.", nameof(pieces));
            var both = (Weapon)MemberwiseClone();
            both.further = (AttackPiece[])pieces.Clone();
            return both;
        }

        /// <summary>What it does with Light. Null if it is no Spark weapon.</summary>
        public BigSpark Big { get; private set; }

        /// <summary>The same weapon, with this Big Spark.</summary>
        public Weapon With(BigSpark big)
        {
            var both = (Weapon)MemberwiseClone();
            both.Big = big;
            return both;
        }

        /// <summary>What this blow of it does: its Big Spark, or one of its strengths.</summary>
        public Power Of(Blow blow) => blow.IsBig
            ? Big?.Power ?? throw new ArgumentException($"{Kind} has no Big Spark.")
            : Of(blow.Strength);

        /// <summary>How many things one use brings forth.</summary>
        public int Pieces => 1 + further.Length;

        /// <summary>The first is what Style says, with the strength of the blow.</summary>
        public AttackPiece Piece(int number, int strength) => number > 0 ? further[number - 1] : new AttackPiece(Style switch
        {
            HandStyle.Wound or HandStyle.Candle or HandStyle.Shoot or HandStyle.Hang or HandStyle.Throw or HandStyle.Roll => AttackKind.Flies,
            HandStyle.Once => AttackKind.Runs,
            HandStyle.Scatter => AttackKind.Follows,
            _ => AttackKind.Reaches
        }, Of(strength));

        /// <summary>Its strengths are the swings of the beat: the first, the second and the third.</summary>
        public static readonly Weapon StrayHand = new Weapon(ItemKind.StrayHand, HandStyle.Swing, 0, 0.10, 0.23,
            new Power(10, 1.6f), new Power(10, 1.6f), new Power(10, 2.6f));

        /// <summary>Its strengths are its three clicks. Start is the winding up to the third.</summary>
        public static readonly Weapon Springbow = new Weapon(ItemKind.Springbow, HandStyle.Wound, 0.45, 0, 0.22,
            new Power(4, 10f, 14f, 0.70f, 6f, fastest: 45f), new Power(8, 16f, 20f, 0.80f, 6f, fastest: 45f), new Power(12, 24f, 28f, 0.85f, 6f, fastest: 45f));

        /// <summary>Its strengths are the thrown flame and the one that sticks. Both fly the same.</summary>
        public static readonly Weapon PocketCandle = new Weapon(ItemKind.PocketCandle, HandStyle.Candle, 0.04, 0, 0.32,
            new Power(8, 7f, 11f, 7f / 11f), new Power(8, 7f, 11f, 7f / 11f))
            .With(new BigSpark(0.30, 0, 0.60, new Power(40, 12f, 14f, 12f / 14f), Burn.Candle));

        /// <summary>Speed and what it falls are the stone's; what each skip adds is SkipStone's.</summary>
        public static readonly Weapon NineSkips = new Weapon(ItemKind.NineSkips, HandStyle.Throw, 0.08, 0, 0.58,
            new Power(4, 25f, 14f, 0f, 40f, fastest: SkipStone.Fastest));

        /// <summary>What it is in the floor and in the table; through ground and through air it is LowNote's to say.</summary>
        public static readonly Weapon LowNote = new Weapon(ItemKind.LowNote, HandStyle.Once, 0.14, 0.20, 0.50, new Power(26, 5f))
            .With(new BigSpark(0.30, 0.20, 0.60, new Power(60, 5f)));

        /// <summary>Strength 1 is the swing, strength 2 the pull-out.</summary>
        public static readonly Weapon StreetLamp = new Weapon(ItemKind.StreetLamp, HandStyle.Lamp, 0.24, 0.14, 0.46,
            new Power(35, 2.8f), new Power(52, 2.8f));

        /// <summary>The numbers of its baton. The box's own are GrumpyBox's.</summary>
        public static readonly Weapon GrumpyBox = new Weapon(ItemKind.GrumpyBox, HandStyle.Baton, 0, 0.10, 0.23,
            new Power(10, 1.4f));

        /// <summary>The numbers of its baton. The Kettle's own are HelperKind's.</summary>
        public static readonly Weapon WalkingKettle = new Weapon(ItemKind.WalkingKettle, HandStyle.Baton, 0, 0.10, 0.23,
            new Power(7, 1.4f));

        /// <summary>The numbers of their baton. The mice's own are HelperKind's.</summary>
        public static readonly Weapon ButtonMice = new Weapon(ItemKind.ButtonMice, HandStyle.Baton, 0, 0.10, 0.23,
            new Power(10, 1.4f));

        public static readonly Weapon LongSting = new Weapon(ItemKind.LongSting, HandStyle.Line, 0.12, 0.10, 0.28,
            new Power(15, 6f));

        public static readonly Weapon ColdNose = new Weapon(ItemKind.ColdNose, HandStyle.Baton,
            ButtonMice.Start, ButtonMice.Hit, ButtonMice.Rest, ButtonMice.Of(1));

        public static readonly Weapon Doorknocker = new Weapon(ItemKind.Doorknocker, HandStyle.Swing, 0.04, 0.08, 0.12,
            new Power(9, 1.2f));

        /// <summary>The numbers of the moth of a tap. The lamp's own are PorchLight's.</summary>
        public static readonly Weapon PorchLight = new Weapon(ItemKind.PorchLight, HandStyle.Hang, 0.04, 0, 0.36,
            new Power(11, 8f, 11f, 8f / 11f))
            // Of one of its eight moths. The Host flies them: MothRush.
            .With(new BigSpark(0.30, 0, 0.70, new Power(7, 8f, 14f, 8f / 14f)));

        /// <summary>The numbers of their baton. The bells' own are in the class SleepyBells.</summary>
        public static readonly Weapon SleepyBells = new Weapon(ItemKind.SleepyBells, HandStyle.Baton, 0, 0.10, 0.23,
            new Power(10, 1.4f));

        /// <summary>One jelly at a press; held, one after the other.</summary>
        public static readonly Weapon StayThere = new Weapon(ItemKind.StayThere, HandStyle.Shoot, 0.08, 0, 0.42,
            new Power(12, 12f, 20f, 12f / 20f));

        /// <summary>An ordinary shot. The address that its hit writes is HitMarks', and the way to it ShotWays'.</summary>
        public static readonly Weapon ReturnedPost = new Weapon(ItemKind.ReturnedPost, HandStyle.Shoot, 0.06, 0, 0.34,
            new Power(14, 18f, 20f, 18f / 20f));

        /// <summary>Each piece is one drop: how they are shared out is TenDrops' to say.</summary>
        public static readonly Weapon TenDrops = new Weapon(ItemKind.TenDrops, HandStyle.Scatter, 0.2, 0, 1.46, OneDrop)
            .And(Enumerable.Repeat(new AttackPiece(AttackKind.Follows, OneDrop), Rules.TenDrops.Count - 1).ToArray())
            .With(new BigSpark(0.30, 0, 1.46, Drop(11)));

        /// <summary>Its strengths are the heads of PondHead, in that order.</summary>
        public static readonly Weapon PondOnAStick = new Weapon(ItemKind.PondOnAStick, HandStyle.Chop, 0.3, 0.16, 0.54,
            new Power(36, 2.2f), new Power(45, 2.2f), new Power(36, 3f), new Power(36, 2.2f), new Power(36, 2.2f), new Power(36, 2.2f), new Power(36, 2.2f));

        /// <summary>The numbers of its baton. His own are LittleUncle's.</summary>
        public static readonly Weapon LittleUncle = new Weapon(ItemKind.LittleUncle, HandStyle.Baton, 0, 0.10, 0.23,
            new Power(10, 1.4f));

        /// <summary>The reach is that of its line; how far round the cord and the lamps it hurts is in the class BellPull.</summary>
        public static readonly Weapon BellPull = new Weapon(ItemKind.BellPull, HandStyle.Pull, 0.3, 0.1, 0.44, new Power(26, 6f))
            .With(new BigSpark(0.30, 0.10, 0.90, new Power(65, 6f)));

        /// <summary>It is 1 wide for targets, and falls from wherever it is thrown. What its jar does is UnderGlass'.</summary>
        public static readonly Weapon UnderGlass = new Weapon(ItemKind.UnderGlass, HandStyle.Shoot, 0.16, 0, 0.84,
            new Power(21, 10f, 14f, 1.5f, 20f, round: 0.5f));

        /// <summary>Strength 1 is the whole one, strength 2 the stump. All else is Icicle's.</summary>
        public static readonly Weapon Icicle = new Weapon(ItemKind.Icicle, HandStyle.Chop, 0.04, 0.06, 0.15,
            new Power(9, 1.6f), new Power(9, 0.9f));

        /// <summary>Damage and speed as it leaves the hand. All else is RollerBall's.</summary>
        public static readonly Weapon SnowRoller = new Weapon(ItemKind.SnowRoller, HandStyle.Roll, 0.12, 0, 0.88,
            new Power(14, 16f, 8f, 2f, 0f, fastest: 30f));

        public static readonly Weapon CamelSpit = new Weapon(ItemKind.CamelSpit, HandStyle.Shoot, 0.04, 0, 0.36,
            new Power(11, 9f, 15f, 0.6f, 10f, round: 0.2f))
            .With(new BigSpark(0.30, 0.10, 0.60, new Power(55, 5f)));
        public static readonly Weapon ThighBone = new Weapon(ItemKind.ThighBone, HandStyle.Throw, 0.1, 0, 0.56,
            new Power(23, 9f, 16f, 2f));
        public static readonly Weapon Conker = new Weapon(ItemKind.Conker, HandStyle.Orbit, 0.1, 0.1, 0.3,
            new Power(19, 2.5f));

        /// <summary>One strength, so it has no beat. All else is OtherBoot's.</summary>
        public static readonly Weapon OtherBoot = new Weapon(ItemKind.OtherBoot, HandStyle.Swing, 0, 0.10, 0.24,
            new Power(10, Rules.OtherBoot.Reach));

        private static Power OneDrop => Drop(5);
        private static Power Drop(int damage) => new Power(damage, 8f, 14f, 0.9f);

        /// <summary>The numbers of a weapon, or null if the game has none for it yet.</summary>
        public static Weapon Find(ItemKind kind) => kind switch
        {
            ItemKind.StrayHand => StrayHand,
            ItemKind.Springbow => Springbow,
            ItemKind.PocketCandle => PocketCandle,
            ItemKind.NineSkips => NineSkips,
            ItemKind.LowNote => LowNote,
            ItemKind.StreetLamp => StreetLamp,
            ItemKind.GrumpyBox => GrumpyBox,
            ItemKind.Doorknocker => Doorknocker,
            ItemKind.WalkingKettle => WalkingKettle,
            ItemKind.ButtonMice => ButtonMice,
            ItemKind.ColdNose => ColdNose,
            ItemKind.LongSting => LongSting,
            ItemKind.PorchLight => PorchLight,
            ItemKind.SleepyBells => SleepyBells,
            ItemKind.StayThere => StayThere,
            ItemKind.ReturnedPost => ReturnedPost,
            ItemKind.TenDrops => TenDrops,
            ItemKind.PondOnAStick => PondOnAStick,
            ItemKind.LittleUncle => LittleUncle,
            ItemKind.BellPull => BellPull,
            ItemKind.UnderGlass => UnderGlass,
            ItemKind.Icicle => Icicle,
            ItemKind.Conker => Conker,
            ItemKind.SnowRoller => SnowRoller,
            ItemKind.CamelSpit => CamelSpit,
            ItemKind.ThighBone => ThighBone,
            ItemKind.OtherBoot => OtherBoot,
            _ => null
        };

        /// <summary>The least time from one use to the next. A bow can be let go at its first click.</summary>
        internal double Shortest => (Style == HandStyle.Wound ? Start / Strengths : Start + Hit) + Rest;
    }
}
