using System;

namespace Lantern.Rules
{
    /// <summary>What hurts a player. The numbers are sent: never change one.</summary>
    public enum HurtOf : byte
    {
        /// <summary>A Mob's strike. Which is MobState.Since of it, and Part 1 is its heavy hit.</summary>
        Mob = 1,
        /// <summary>A boss's attack. Which is BossAttack.Number, and Part the wave or ring of it.</summary>
        Boss = 2,
        /// <summary>A bee that was sent out.</summary>
        Bee = 3,
        /// <summary>The Host says so by itself, such as when the time in a Snare is up.</summary>
        Host = 4,
        /// <summary>A ball that Still Coming has thrown.</summary>
        Ball = 5,
        /// <summary>A trap's. Number is the organ, Which when its key began to turn, Part the pin.</summary>
        Trap = 6,
        /// <summary>A cactus's prick. Number is the base Spot's X and Which its Y.</summary>
        Cactus = 7
    }

    /// <summary>Against what Armour is asked to help.</summary>
    public enum HurtFrom
    {
        /// <summary>A Mob, or something small like a bee.</summary>
        Mob,
        /// <summary>A boss, whatever it does: also its Snare, and being swallowed.</summary>
        Boss,
        /// <summary>Nothing that Armour helps against.</summary>
        NoArmourHelps
    }

    /// <summary>
    /// By what a player was hurt: a kind, a number and which of its attacks. So a new Mob or boss changes nothing here.
    /// Each hurts a player once.
    /// </summary>
    public readonly struct HurtBy
    {
        public readonly HurtOf Of;
        public readonly int Number;
        public readonly double Which;
        public readonly byte Part;

        internal HurtBy(HurtOf of, int number, double which, byte part)
        {
            Of = of;
            Number = number;
            Which = which;
            Part = part;
        }

        /// <summary>mob is the Host's number of it, it is how this PC saw it strike.</summary>
        public static HurtBy Mob(int mob, MobState it, bool isHeavy = false) => new HurtBy(HurtOf.Mob, mob, it.Since, (byte)(isHeavy ? 1 : 0));

        // Parts 0 and 1 are ordinary and heavy blows. Only the Postman's letters have parts of their own.
        private const int FirstLetter = 2;
        internal int LetterShot => Part - FirstLetter;

        /// <summary>Which letter touched the player, numbered from zero as in MothFan.</summary>
        public static HurtBy Letter(int mob, MobState it, int shot)
        {
            if (it.Kind != MobKind.LostPostman)
                throw new ArgumentException("Only the Lost Postman throws letters.", nameof(it));
            if (!LostPostman.HasLetter(shot))
                throw new ArgumentOutOfRangeException(nameof(shot));
            return new HurtBy(HurtOf.Mob, mob, it.Since, (byte)(FirstLetter + shot));
        }

        public static HurtBy Boss(int boss, int attack, byte part = 0) => new HurtBy(HurtOf.Boss, boss, attack, part);
        public static HurtBy Bee(int bee) => new HurtBy(HurtOf.Bee, bee, 0, 0);
        /// <summary>ball is its number in WorldGuest.Balls.</summary>
        public static HurtBy Ball(int ball) => new HurtBy(HurtOf.Ball, ball, 0, 0);
        /// <summary>A pin of a Pin organ. organ and began are of the TrapSeen on this PC.</summary>
        public static HurtBy Trap(int organ, double began, int pin) => new HurtBy(HurtOf.Trap, organ, began, (byte)pin);
        /// <summary>A standing cactus at its base Spot.</summary>
        public static HurtBy Cactus(Spot spot) => new HurtBy(HurtOf.Cactus, spot.X, spot.Y, 0);
        /// <summary>Only the Host says so. From a Guest it counts for nothing.</summary>
        public static HurtBy Host => new HurtBy(HurtOf.Host, 0, 0, 0);

        /// <summary>The attack as a whole.</summary>
        internal HurtBy Whole => new HurtBy(Of, Number, Which, 0);
    }

    /// <summary>A friend brings a Ghost back: who, when it will be done, and how long all of it takes at this pace.</summary>
    public readonly struct Rescue
    {
        public readonly int By;
        public readonly double At, Takes;

        public Rescue(int by, double at, double takes)
        {
            if (!double.IsFinite(at) || !(takes > 0) || !double.IsFinite(takes))
                throw new ArgumentOutOfRangeException(nameof(takes), takes, "Nobody gets up like that.");
            By = by;
            At = at;
            Takes = takes;
        }

        /// <summary>How much of it is done, from 0 to 1.</summary>
        public double DoneAt(double now) => Math.Clamp(1 - (At - now) / Takes, 0, 1);
    }

    /// <summary>Why somebody is somewhere else at once. The numbers are sent: never change one.</summary>
    public enum MovedWhy : byte
    {
        /// <summary>They woke at a lamp.</summary>
        Woke = 1,
        /// <summary>A friend brought them back, and they are beside that friend.</summary>
        GotUp = 2,
        /// <summary>They held Heal to travel home.</summary>
        Home = 3,
        /// <summary>Loose ground came down on them, and they are beside it, or on top.</summary>
        Pushed = 4
    }

    /// <summary>How a player is, as everybody hears it.</summary>
    public readonly struct LifeNow
    {
        public readonly LifeState State;
        public readonly int Health, Most, Light;
        /// <summary>When they fell, got up or woke, on the Host's clock; 0 if they never did.</summary>
        public readonly double Since;
        /// <summary>When the heal under way will be done.</summary>
        public readonly double? HealsAt;
        /// <summary>When the Light that they pass along their thread will be with the friend.</summary>
        public readonly double? PassesAt;
        /// <summary>Who brings this Ghost back at the moment.</summary>
        public readonly Rescue? Rescue;
        /// <summary>
        /// From when on a healing potion works again. It keeps that time when it is over, so compare it with the Host's clock.
        /// Null if they never drank one, or their fight started anew.
        /// </summary>
        public readonly double? DrinksAgainAt;
        /// <summary>
        /// The last use of this player whose Light the Host has taken, a Big Spark's; NoCast if there was none since they came.
        /// </summary>
        public readonly int LastCast;
        public const int NoCast = int.MinValue;

        public LifeNow(LifeState state, int health, int most, int light, double since, double? healsAt,
            double? passesAt = null, Rescue? rescue = null, double? drinksAgainAt = null, int lastCast = NoCast)
        {
            LastCast = lastCast;
            if (state < LifeState.Stands || state > LifeState.Waits)
                throw new ArgumentOutOfRangeException(nameof(state), state, "Nobody is like that.");
            if (most <= 0 || most > ushort.MaxValue || health < 0 || health > most || light < 0 || light > Vitals.MostLight)
                throw new ArgumentOutOfRangeException(nameof(health), "Nobody has so much health or Light.");
            if (rescue.HasValue && state != LifeState.Ghost || (healsAt.HasValue || passesAt.HasValue) && state != LifeState.Stands)
                throw new ArgumentException("Only a Ghost is brought back, and only who stands heals and passes Light.");
            State = state;
            Health = health;
            Most = most;
            Light = light;
            Since = since;
            HealsAt = healsAt;
            PassesAt = passesAt;
            Rescue = rescue;
            DrinksAgainAt = drinksAgainAt;
        }
    }
}
