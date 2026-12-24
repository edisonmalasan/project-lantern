using System;

namespace Lantern.Rules
{
    /// <summary>Why a use or a hit does not count. The numbers are sent: never change one.</summary>
    public enum HitRefusal : byte
    {
        None = 0,
        /// <summary>No use of that number is known, or what it says cannot be.</summary>
        UnknownUse = 1,
        /// <summary>That use has hit this target, or a shot has hit its one target.</summary>
        AlreadyHit = 2,
        NotCarried = 3,
        TooOften = 4,
        TooFar = 5
    }

    public readonly struct HitAnswer
    {
        public readonly HitRefusal Refusal;
        public readonly int Damage, Light;

        public HitAnswer(HitRefusal refusal, int damage = 0, int light = 0)
        {
            Refusal = refusal;
            Damage = damage;
            Light = light;
        }
    }

    /// <summary>Only on the Host: what it says to a use and to a hit.</summary>
    public sealed class WeaponHost
    {
        public const float Beyond = 0f, PlaceSlack = 0f, TargetRadius = 0f;

        public HitRefusal Use(Blow said, Bag bag, Body seen, double now, out Blow accepted) => throw new NotImplementedException();

        public void Stopped(int player, int use) => throw new NotImplementedException();

        public HitAnswer Hit(int player, int use, int enemy, Body target, double now) => throw new NotImplementedException();

        public void Forget(int player) => throw new NotImplementedException();
    }
}
