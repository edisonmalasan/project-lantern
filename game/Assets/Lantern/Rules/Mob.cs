using System;

namespace Lantern.Rules
{
    /// <summary>
    /// Who a Mob is. The number is the one in docs/sandbox/mobs.md, and a character counts its misses under it:
    /// never change one, and never use one again.
    /// </summary>
    public enum MobKind : byte
    {
        None = 0,
        Trundler = 1,
        WickSnipper = 2,
        Downpipe = 3
    }

    /// <summary>
    /// The numbers of one kind of Mob. Distances are in Blocks, speeds in Blocks a second, times in seconds.
    /// They are those of docs/sandbox/mobs.md and mob-numbers.md, and a test reads them there.
    /// </summary>
    public sealed class Mob
    {
        /// <summary>Every usual Mob drops 1 to 3 of its material, and its second thing 1 time in 3.</summary>
        public const int LeastMaterial = 1, MostMaterial = 3, SecondOneIn = 3;

        /// <summary>In the dark it sees a player's Light from this many times as far.</summary>
        public const float DarkSight = 1.5f;

        public readonly MobKind Kind;
        public readonly string Name;
        public readonly int Stage, Health, Hits, Hit;
        /// <summary>The room it takes up. For the Downpipe, while it is out of its pipe.</summary>
        public readonly float Width, Height;
        /// <summary>It goes on its feet. The Downpipe goes through pipes.</summary>
        public readonly bool Walks;

        /// <summary>How many Spots it takes up, across and upwards.</summary>
        public int Columns => (int)Math.Ceiling(Width);
        public int Rows => (int)Math.Ceiling(Height);

        /// <summary>
        /// Its body there: at is the left one of the Spots it takes up, in the row of its feet, or the pipe mouth it
        /// looks out of.
        /// </summary>
        public Body BodyAt(Spot at) => new Body(at.X + Columns / 2f, at.Y + Height / 2f, Width, Height);
        public readonly float Speed;
        /// <summary>How long it shows that an attack is coming, and how long it does nothing after one.</summary>
        public readonly float Warning, Rest, RestAfterWall;
        /// <summary>How far its attack goes, how fast, and how wide what it throws is; 0 if it throws nothing.</summary>
        public readonly float AttackFar, AttackSpeed, ShotWidth;
        /// <summary>How far it sees a player, and how far a taut thread; 0 if it does not care.</summary>
        public readonly float Sight, ThreadSight;
        public readonly int Coins;
        public readonly ItemKind Material, Second;
        /// <summary>Its special thing and the chance of it, 1 in this. There is no such item yet.</summary>
        public readonly string Special;
        public readonly int SpecialOneIn;

        private Mob(MobKind kind, string name, int stage, int health, int hits, int hit, float width, float height,
            float speed, float warning, float rest, float restAfterWall, float attackFar, float attackSpeed,
            float shotWidth, float sight, float threadSight, int coins, ItemKind material, ItemKind second,
            string special, int specialOneIn, bool walks = true)
        {
            Walks = walks;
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
            AttackFar = attackFar;
            AttackSpeed = attackSpeed;
            ShotWidth = shotWidth;
            Sight = sight;
            ThreadSight = threadSight;
            Coins = coins;
            Material = material;
            Second = second;
            Special = special;
            SpecialOneIn = specialOneIn;
        }

        // In the order of their numbers.
        private static readonly Mob[] All =
        {
            new Mob(MobKind.Trundler, "Trundler", stage: 1, health: 30, hits: 3, hit: 20, width: 1.6f, height: 1.2f,
                speed: 2, warning: 0.6f, rest: 1.2f, restAfterWall: 2.4f, attackFar: 8, attackSpeed: 12, shotWidth: 0,
                sight: 10, threadSight: 0, coins: 4, material: ItemKind.Scrap, second: ItemKind.Felt,
                special: "Felt Soles", specialOneIn: 10),
            new Mob(MobKind.WickSnipper, "Wick Snipper", stage: 2, health: 40, hits: 3, hit: 26, width: 1, height: 1.6f,
                speed: 4, warning: 0.5f, rest: 1, restAfterWall: 1, attackFar: 3, attackSpeed: 14, shotWidth: 0,
                sight: 9, threadSight: 14, coins: 6, material: ItemKind.SnipperIron, second: ItemKind.ThreadWax,
                special: "Second Knot", specialOneIn: 10),
            new Mob(MobKind.Downpipe, "Downpipe", stage: 2, health: 40, hits: 3, hit: 26, width: 1, height: 1,
                speed: 5, warning: 0.7f, rest: 1.8f, restAfterWall: 1.8f, attackFar: 12, attackSpeed: 6, shotWidth: 1,
                sight: 12, threadSight: 0, coins: 6, material: ItemKind.LeadPipe, second: ItemKind.LeadPipe,
                special: "Spare Fuse", specialOneIn: 10, walks: false)
        };

        public static Mob Of(MobKind kind) => kind > MobKind.None && (int)kind <= All.Length
            ? All[(int)kind - 1]
            : throw new ArgumentOutOfRangeException(nameof(kind), kind, "There is no such Mob.");
    }
}
