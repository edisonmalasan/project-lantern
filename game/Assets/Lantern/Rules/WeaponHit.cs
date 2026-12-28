namespace Lantern.Rules
{
    /// <summary>What a hit is on. The numbers are sent: never change one.</summary>
    public enum HitOn : byte
    {
        Mob = 1,
        Boss = 2,
        BossPart = 3,
        /// <summary>What holds a friend fast.</summary>
        Snare = 4,
        /// <summary>A ball of a Snow Roller that lies there, anybody's: it rolls on (RollerBall).</summary>
        Roller = 5,
        /// <summary>A calm lost thing of the Night: it is shoved and never hurt.</summary>
        LostThing = 6
    }

    /// <summary>Whom or what a hit is on: a kind and a number, so that a new Mob or boss changes nothing here.</summary>
    public readonly struct HitTarget
    {
        public readonly HitOn On;
        /// <summary>The Mob's number, or the boss's; of a Snare the number of the boss whose it is, of a Roller that in WorldGuest.Rollers, of a lost thing NightTwin.Id.</summary>
        public readonly int Number;

        /// <summary>
        /// Of a Mob: 0 unless it has several parts (KindShade.Part). Of a Boss Part: which one, if the boss has several (BossPart.Number). 0 is the one that BossState.PartHealth is of.
        /// </summary>
        public readonly byte Part;

        internal HitTarget(HitOn on, int number, byte part = 0)
        {
            On = on;
            Number = number;
            Part = part;
        }

        public static HitTarget Mob(int mob, byte part = 0) => new HitTarget(HitOn.Mob, mob, part);
        public static HitTarget Boss(int boss) => new HitTarget(HitOn.Boss, boss);
        public static HitTarget BossPart(int boss, byte part = 0) => new HitTarget(HitOn.BossPart, boss, part);
        public static HitTarget Snare(int boss) => new HitTarget(HitOn.Snare, boss);
        public static HitTarget Roller(int ball) => new HitTarget(HitOn.Roller, ball);

        public static HitTarget LostThing(int twin) => new HitTarget(HitOn.LostThing, twin);

        /// <summary>What a piece that follows nobody is aimed at.</summary>
        public bool IsNobody => On == 0;

        public bool IsBoss => On == HitOn.Boss || On == HitOn.BossPart;

        /// <summary>
        /// The number WeaponHost knows it by. A boss and its Boss Part have the same, so one blow hurts one of the two. One of
        /// several parts has its own, unless WorldHost.EnemyOf knows better. Mobs are counted from 1, and bosses up to 65535.
        /// </summary>
        internal int Enemy => On == HitOn.Mob ? Number
            : On == HitOn.Snare ? -100_000 - Number
            : On == HitOn.LostThing ? FirstLostThing - Number
            : Part > 0 ? -1_000_000 - Number * 256 - Part
            : -1 - Number;

        // Below every number of a Boss Part.
        private const int FirstLostThing = -100_000_000;

        /// <summary>Whether this Enemy is only a calm lost thing.</summary>
        internal static bool IsNoEnemy(int enemy) => enemy <= FirstLostThing;

        public override string ToString() => Part > 0 ? $"{On} {Part} of {Number}" : $"{On} {Number}";
    }

    /// <summary>
    /// One hit as the attacker's PC tells it: by which use, which piece of it, whom, and when. It names no weapon, so that
    /// a new one changes nothing here.
    /// </summary>
    public readonly struct WeaponHit
    {
        /// <summary>Who made the use. Not the attacker only for a stone that they batted.</summary>
        public readonly int Player;
        public readonly int Use;
        /// <summary>
        /// Which of the things that the use brought forth, from 0: see Weapon.Pieces. Of a Bell Pull by what it struck:
        /// BellPull.By.
        /// </summary>
        public readonly int Piece;
        /// <summary>How often that had been turned: SkipStone.Flight. Else 0.</summary>
        public readonly int Flight;
        public readonly HitTarget Target;
        /// <summary>Network time, in seconds.</summary>
        public readonly double Time;

        public WeaponHit(int player, int use, HitTarget target, double time, int piece = 0, int flight = 0)
        {
            Player = player;
            Use = use;
            Target = target;
            Time = time;
            Piece = piece;
            Flight = flight;
        }
    }

    /// <summary>What a use can leave standing in the World. The numbers are sent: never change one.</summary>
    public enum LeftThing : byte
    {
        Flame = 1,
        Lamp = 2,
        Box = 3,
        Uncle = 4
    }

    /// <summary>What a player's PC asked for with a weapon. The numbers are sent: never change one.</summary>
    public enum WeaponAsk : byte
    {
        Use = 1,
        /// <summary>To bat a stone.</summary>
        Turn = 2,
        /// <summary>To leave a flame, a lamp, a box or Little Uncle.</summary>
        Leave = 3,
        /// <summary>To pull the own lamp out with a blow.</summary>
        PullOut = 4,
        /// <summary>To call the own lamp back.</summary>
        CallBack = 5,
        /// <summary>To start the tune of a box.</summary>
        Tune = 6,
        /// <summary>To send a Helper somewhere.</summary>
        Order = 7,
        /// <summary>To kick a Helper that whistles.</summary>
        Kick = 8,
        /// <summary>To hang the Porch Light or click it off.</summary>
        HoldLamp = 9,
        /// <summary>To hit a stuck flame.</summary>
        HitFlame = 10,
        /// <summary>To take the shape of a thing: the Pond on a Stick.</summary>
        Shape = 11
    }
}
