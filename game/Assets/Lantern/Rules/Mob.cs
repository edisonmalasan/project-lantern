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
            string special, int specialOneIn)
        {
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

        // In the order of their numbers. No sheet has the size of the Wick Snipper or of the Downpipe: these are the
        // proposals asked about on #48.
        private static readonly Mob[] All =
        {
            new Mob(MobKind.Trundler, "", stage: 0, health: 0, hits: 0, hit: 0, width: 0, height: 0,
                speed: 0, warning: 0, rest: 0, restAfterWall: 0, attackFar: 0, attackSpeed: 0, shotWidth: 0,
                sight: 0, threadSight: 0, coins: 0, material: ItemKind.Scrap, second: ItemKind.Scrap,
                special: "", specialOneIn: 0),
            new Mob(MobKind.WickSnipper, "", stage: 0, health: 0, hits: 0, hit: 0, width: 0, height: 0,
                speed: 0, warning: 0, rest: 0, restAfterWall: 0, attackFar: 0, attackSpeed: 0, shotWidth: 0,
                sight: 0, threadSight: 0, coins: 0, material: ItemKind.Scrap, second: ItemKind.Scrap,
                special: "", specialOneIn: 0),
            new Mob(MobKind.Downpipe, "", stage: 0, health: 0, hits: 0, hit: 0, width: 0, height: 0,
                speed: 0, warning: 0, rest: 0, restAfterWall: 0, attackFar: 0, attackSpeed: 0, shotWidth: 0,
                sight: 0, threadSight: 0, coins: 0, material: ItemKind.Scrap, second: ItemKind.Scrap,
                special: "", specialOneIn: 0)
        };

        public static Mob Of(MobKind kind) => kind > MobKind.None && (int)kind <= All.Length
            ? All[(int)kind - 1]
            : throw new ArgumentOutOfRangeException(nameof(kind), kind, "There is no such Mob.");
    }
}
