using System;

namespace Lantern.Rules
{
    public enum LifeState : byte
    {
        /// <summary>They play.</summary>
        Stands = 1,
        /// <summary>They fell, and a friend may bring them back.</summary>
        Ghost = 2,
        /// <summary>They fell, and wake at their last lamp in a moment.</summary>
        Waits = 3
    }

    /// <summary>
    /// One player's health and Light, on the Host. The player's own PC says when it was hit and when it heals; what that
    /// does is decided here. Times are seconds on the Host's clock, and only go on.
    /// </summary>
    public sealed class Vitals
    {
        public const int MostLight = 9, HealCosts = 3;
        /// <summary>A heal gives back one part of so many of full health. Getting up gives this many parts.</summary>
        public const int HealParts = 5, GetsUpWith = 2;
        public const double HealTakes = 0.8;
        /// <summary>Along the thread to a friend: so much Light at most, and so long until it is there.</summary>
        public const int PassesAtMost = 3;
        public const double PassingTakes = 0.8;
        /// <summary>After one healing potion none works for so long.</summary>
        public const double PotionWait = 60;
        /// <summary>So long nothing hurts after a hit, and after getting up.</summary>
        public const double SafeAfterHit = 1, SafeAfterGettingUp = 2;

        // News from a Guest does not always take equally long: so much too early is not too early.
        private const double Early = 0.1;

        private double safeUntil = double.NegativeInfinity;
        private double? healsAt;
        // Of the heal under way.
        private int price = HealCosts;

        /// <summary>
        /// Coming into a World is like waking at a lamp: full health, and Light for one heal. most: full health, as
        /// CharacterFinds.Health says it.
        /// </summary>
        public Vitals(int most)
        {
            if (most <= 0)
                throw new ArgumentOutOfRangeException(nameof(most));
            Health = Most = most;
        }

        public int Health { get; private set; }
        public int Most { get; private set; }
        public int Light { get; private set; } = HealCosts;
        public LifeState State { get; private set; } = LifeState.Stands;
        /// <summary>When they fell, got up or woke; 0 if they never did.</summary>
        public double Since { get; private set; }
        /// <summary>When something last took health from them, or null.</summary>
        public double? HurtAt { get; private set; }
        public bool IsHealing => healsAt.HasValue;
        /// <summary>When the heal under way will be done.</summary>
        public double? HealsAt => healsAt;
        /// <summary>
        /// From when on a healing potion works again. It keeps that time when it is over: ask MustWait. Null if they never
        /// drank one, or their fight started anew.
        /// </summary>
        public double? DrinksAgainAt { get; private set; }

        internal bool CanHeal(int costs) => State == LifeState.Stands && Light >= costs && Health < Most;

        /// <summary>
        /// Something hit them. A heal under way ends, also if the hit does nothing: their own PC has ended it already.
        /// False if it does nothing, because they have fallen or nothing hurts them yet. At 0 say Falls right after this.
        /// struck: when it hit them, if the news is late. One from before they got up or woke belongs to the old place.
        /// </summary>
        public bool Hurt(int damage, double now, double? struck = null)
        {
            Tend(now);
            if (struck < Since)
                return false;
            healsAt = null;
            // Whoever has fallen has no health.
            if (Health == 0 || damage <= 0 || now < safeUntil)
                return false;
            Health = Math.Max(0, Health - damage);
            HurtAt = now;
            safeUntil = now + SafeAfterHit - Early;
            return true;
        }

        /// <summary>They have no health left: a Ghost, or on the way to their lamp. False if they have some.</summary>
        public bool Falls(bool asGhost, double now)
        {
            if (Health > 0 || State != LifeState.Stands)
                return false;
            Become(asGhost ? LifeState.Ghost : LifeState.Waits, now);
            return true;
        }

        /// <summary>A Ghost goes to its lamp after all. False if they are none.</summary>
        public bool GoesToItsLamp(double now)
        {
            if (State != LifeState.Ghost)
                return false;
            Become(LifeState.Waits, now);
            return true;
        }

        /// <summary>A friend brought them back. False if they are no Ghost.</summary>
        public bool GetsUp(double now)
        {
            if (State != LifeState.Ghost)
                return false;
            Health = Math.Max(1, Most * GetsUpWith / HealParts);
            safeUntil = now + SafeAfterGettingUp;
            Become(LifeState.Stands, now);
            return true;
        }

        /// <summary>They wake at their lamp, with full health and Light for one heal. False if they do not wait for it.</summary>
        public bool Wakes(double now)
        {
            if (State != LifeState.Waits)
                return false;
            Health = Most;
            Light = Math.Max(Light, HealCosts);
            safeUntil = now + SafeAfterGettingUp;
            Become(LifeState.Stands, now);
            return true;
        }

        /// <summary>
        /// They hold Heal from now on. False if they cannot heal, or do so already. costs: Light. It stays the price of this
        /// heal, whatever changes before it is done.
        /// </summary>
        public bool StartHeal(double now, int costs = HealCosts)
        {
            if (costs < 1 || costs > MostLight)
                throw new ArgumentOutOfRangeException(nameof(costs), costs, "No heal costs that.");
            Tend(now);
            // Their PC begins a new one only when the last is over, so one that is nearly done here is done.
            if (healsAt <= now + Early)
                Heal();
            if (healsAt.HasValue || !CanHeal(costs))
                return false;
            healsAt = now + HealTakes;
            price = costs;
            return true;
        }

        /// <summary>They let go of it, or were pulled. It costs nothing then.</summary>
        public void StopHeal(double now)
        {
            Tend(now);
            healsAt = null;
        }

        /// <summary>Call it often. True if a heal is done now.</summary>
        public bool Tend(double now)
        {
            if (!(healsAt <= now))
                return false;
            Heal();
            return true;
        }

        /// <summary>
        /// They throw this much of their Light, for a Big Spark. A heal under way ends and costs nothing. False, and nothing
        /// changes, if they have too little or do not stand.
        /// </summary>
        public bool Throw(int light)
        {
            if (light < 0)
                throw new ArgumentOutOfRangeException(nameof(light), light, "Nobody throws less than nothing.");
            if (State != LifeState.Stands || Light < light)
                return false;
            healsAt = null;
            Light -= light;
            return true;
        }

        /// <summary>Gives Light, or takes it with a number below 0. How much it was.</summary>
        public int AddLight(int many)
        {
            int before = Light;
            Light = (int)Math.Clamp((long)Light + many, 0, MostLight);
            return Light - before;
        }

        /// <summary>
        /// An apple or other food gives them health, never more than they may have. Nothing to somebody who has fallen. How
        /// much it was. A heal under way goes on; if nothing is left for it to heal, it costs no Light.
        /// </summary>
        public int AddHealth(int many)
        {
            // Whoever has fallen has no health.
            if (Health == 0 || many <= 0)
                return 0;
            int eaten = Math.Min(many, Most - Health);
            Health += eaten;
            return eaten;
        }

        /// <summary>
        /// They drink a healing potion that gives so many hundredths of full health, halves up. How much it was: 0 if it does
        /// nothing, because they must wait, are at full health or have fallen, and then nobody waits for it. A heal under way
        /// goes on, but not if nothing is left for it to heal.
        /// </summary>
        public int Drink(int percent, double now)
        {
            Tend(now);
            if (MustWait(now))
                return 0;
            int drunk = AddHealth((Most * percent + 50) / 100);
            if (drunk == 0)
                return 0;
            DrinksAgainAt = now + PotionWait;
            if (Health == Most)
                healsAt = null;
            return drunk;
        }

        /// <summary>Whether they drank one so short a time ago that none works.</summary>
        public bool MustWait(double now) => now < DrinksAgainAt;

        /// <summary>The next one works at once: a fight starts anew, and each try begins the same for all.</summary>
        public void WaitsNoMore() => DrinksAgainAt = null;

        /// <summary>A spare flame was found: full health is more now, and they have what is new of it.</summary>
        public void Grow(int most)
        {
            if (most <= Most)
                return;
            if (State == LifeState.Stands && Health > 0)
                Health += most - Most;
            Most = most;
        }

        internal Action PaidHeal { get; set; }

        private void Heal()
        {
            healsAt = null;
            if (!CanHeal(price))
                return;
            Light -= price;
            Health = Math.Min(Most, Health + Most / HealParts);
            PaidHeal?.Invoke();
        }

        private void Become(LifeState state, double now)
        {
            State = state;
            Since = now;
            healsAt = null;
        }
    }
}
