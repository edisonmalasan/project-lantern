using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>What Little Uncle is doing, as it is shown. The numbers are sent: never change one.</summary>
    public enum LittleMood : byte
    {
        /// <summary>He sinks together where he was, and comes up as what he is now.</summary>
        Sinks = 0,
        Stands = 1,
        Flops = 2,
        /// <summary>His player is a Ghost: he stands still.</summary>
        Waits = 3
    }

    /// <summary>
    /// One Little Uncle who was poured (docs/sandbox/uncle-weapons.md, section 4). He is the Host's: place, shape, health
    /// and hits. So far he is a little hill, a guard or a bridge: a hole for a ball gives a hill.
    /// </summary>
    public sealed class LittleUncle
    {
        /// <summary>So long until he is there, or is another.</summary>
        public const double SinksFor = 0.5;
        /// <summary>His blow, as a hill and as a guard.</summary>
        public const double Start = 0.3, Hit = 0.2, Rest = 0.5;
        public const int Damage = 12;
        public const float Reach = 1.6f;
        public const float HillWide = 1.2f, HillHigh = 1f;
        public const int GuardHealth = 90;
        /// <summary>Further from his player than this he goes back.</summary>
        public const float Leash = 60f;
        /// <summary>So near a Mob sees the guard, unless a player is so near to it, or has hit it so short a time ago.</summary>
        public const float SeenFrom = 8f, PlayerNear = 3f;
        public const double HitLately = 3;

        private const double Same = 1e-6;

        private double sinksFrom;
        private double? flopsFrom, waitsFrom;
        private bool hasFlopped;
        private int at;
        private int? marked;

        internal LittleUncle(int owner, World world, Spot from, double now)
        {
            Owner = owner;
            Hole = LittleHole.Measure(world, from);
            sinksFrom = now;
        }

        public int Owner { get; }
        public LittleHole Hole { get; private set; }
        public LittleShape Shape => Hole.Shape == LittleShape.Ball ? LittleShape.Hill : Hole.Shape;
        public int Health { get; private set; } = GuardHealth;
        public bool FacesLeft { get; private set; }

        /// <summary>A hill lies where he was poured, a guard stands on the mouth, and a bridge lies in it.</summary>
        public Body Body => Shape == LittleShape.Guard ? Hole.Above(LittleHole.GuardWide, LittleHole.GuardHigh)
            : Shape == LittleShape.Bridge ? new Body(Hole.Mouth.X + Hole.MouthWide / 2f, Hole.Mouth.Y + 0.5f, Hole.MouthWide, 1)
            : new Body(Hole.From.X + 0.5f, Hole.From.Y + HillHigh / 2f, HillWide, HillHigh);

        /// <summary>
        /// Whether somebody points at him. Then a held baton brings him back: say Leave with this Spot, and not with what
        /// LittleHole.Where gives.
        /// </summary>
        public static bool IsAt(Body uncle, float x, float y) =>
            Math.Abs(x - uncle.X) <= uncle.Width / 2f && Math.Abs(y - uncle.Y) <= uncle.Height / 2f;

        public LittleMood Mood => sinksFrom > double.NegativeInfinity ? LittleMood.Sinks
            : waitsFrom != null ? LittleMood.Waits
            : flopsFrom != null ? LittleMood.Flops
            : LittleMood.Stands;

        /// <summary>By the Host's clock, since when he is at that; 0 while he only stands.</summary>
        public double Since => Mood == LittleMood.Sinks ? sinksFrom : waitsFrom ?? flopsFrom ?? 0;

        private bool IsGuard => Shape == LittleShape.Guard && Mood != LittleMood.Sinks;

        /// <summary>Whether a bridge lies in this Spot: nobody builds there.</summary>
        public bool Bridges(Spot spot) => Shape == LittleShape.Bridge && spot.Y == Hole.Mouth.Y
            && spot.X >= Hole.Mouth.X && spot.X < Hole.Mouth.X + Hole.MouthWide;

        internal void Unmark() => marked = null;
        internal void Mark(int mob) => marked = mob;

        /// <summary>
        /// Goes on to the time now. mobs: all near by, each with its number, the same for a boss and its Boss Part. Gives the
        /// Mob he hits in this step. Stays is false if he cannot: then he is back in the baton.
        /// </summary>
        internal (bool Stays, int? Struck) Step(World world, Body owner, bool hasFallen, IReadOnlyList<(int Mob, Body Body)> mobs, double now)
        {
            if (!(LittleHole.Settle(world, Hole.From) is Spot from))
                return (false, null);
            LittleShape shape = Shape;
            float y = Body.Y;
            Hole = LittleHole.Measure(world, from);
            // As long as he can stay what and where he is, digging does not disturb him.
            if (Shape != shape || Body.Y < y - LittleHole.Hair)
                sinksFrom = now;
            if ((Body.X - owner.X) * (Body.X - owner.X) + (Body.Y - owner.Y) * (Body.Y - owner.Y) > Leash * Leash)
                return (false, null);

            waitsFrom = hasFallen ? waitsFrom ?? now : (double?)null;
            if (now >= sinksFrom + SinksFor - Same)
                sinksFrom = double.NegativeInfinity;
            if (hasFallen || Mood == LittleMood.Sinks)
            {
                flopsFrom = null;
                return (true, null);
            }
            return (true, Shape == LittleShape.Bridge ? null : Flop(world, mobs, now));
        }

        private int? Flop(World world, IReadOnlyList<(int Mob, Body Body)> mobs, double now)
        {
            if (now >= flopsFrom + Start + Hit + Rest - Same)
                flopsFrom = null;
            if (flopsFrom == null && Choose(world, mobs) is { } target)
            {
                flopsFrom = now;
                hasFlopped = false;
                at = target.Mob;
                FacesLeft = target.Body.X < Body.X;
            }
            if (flopsFrom == null || hasFlopped || now < flopsFrom + Start - Same)
                return null;
            // Whoever comes into it while it lasts is hit too, but only the one he flops at.
            hasFlopped = now >= flopsFrom + Start + Hit - Same;
            foreach ((int Mob, Body Body) one in mobs)
                if (one.Mob == at && InReach(world, one.Body))
                {
                    hasFlopped = true;
                    return at;
                }
            return null;
        }

        // The one his player hit last with the baton or marked with a Line, else the nearest.
        private (int Mob, Body Body)? Choose(World world, IReadOnlyList<(int Mob, Body Body)> mobs)
        {
            (int Mob, Body Body)? nearest = null;
            foreach ((int Mob, Body Body) one in mobs)
            {
                if (!InReach(world, one.Body))
                    continue;
                if (one.Mob == marked)
                    return one;
                if (nearest == null || Away(one.Body) < Away(nearest.Value.Body))
                    nearest = one;
            }
            return nearest;
        }

        private float Away(Body mob) => WeaponHost.Gap(mob, Body.X, Body.Y);

        private bool InReach(World world, Body mob) => Away(mob) <= Reach && MobSight.IsClear(world, Body.X, Body.Y, mob.X, mob.Y);

        /// <summary>
        /// Whether a Mob goes for him as one more whom it sees. Not for a boss nor a Button Thief, who do not care about him.
        /// players: all who stand, each with the time at which they last hit this Mob, however long ago.
        /// </summary>
        public bool Draws(World world, Body mob, IEnumerable<(Body Body, double Hit)> players, double now)
        {
            if (!IsGuard || !MobSight.Sees(world, mob.X, mob.Y, Body, SeenFrom))
                return false;
            foreach ((Body body, double hit) in players)
                if (now < hit + HitLately || body.IsWithin(PlayerNear, mob.X, mob.Y))
                    return false;
            return true;
        }

        // A Mob hits him, with what it takes from a player without Armour. False if there is no guard to hit.
        internal bool Hurt(int damage)
        {
            if (!IsGuard)
                return false;
            Health = Math.Max(0, Health - Math.Max(0, damage));
            return true;
        }
    }

    /// <summary>All that a PC needs to draw one Little Uncle. The Host says it.</summary>
    public readonly struct LittleState : IEquatable<LittleState>
    {
        public readonly int Owner;
        public readonly LittleShape Shape;
        /// <summary>Where he was poured: with LittleHole.Measure a PC finds the hole he fills.</summary>
        public readonly Spot From;
        /// <summary>How wide the mouth of his hole is, and so the bridge.</summary>
        public readonly int Wide;
        /// <summary>The middle of his body.</summary>
        public readonly float X, Y;
        public readonly bool FacesLeft;
        public readonly LittleMood Mood;
        /// <summary>By the Host's clock, since when he is at that; 0 while he stands.</summary>
        public readonly double Since;
        /// <summary>A guard's, of LittleUncle.GuardHealth.</summary>
        public readonly int Health;

        public LittleState(int owner, LittleShape shape, Spot from, int wide, float x, float y, bool facesLeft, LittleMood mood,
            double since, int health)
        {
            Owner = owner;
            Shape = shape;
            From = from;
            Wide = wide;
            X = x;
            Y = y;
            FacesLeft = facesLeft;
            Mood = mood;
            Since = since;
            Health = health;
        }

        public static LittleState Of(LittleUncle uncle) => new LittleState(uncle.Owner, uncle.Shape, uncle.Hole.From,
            uncle.Hole.MouthWide, uncle.Body.X, uncle.Body.Y, uncle.FacesLeft, uncle.Mood, uncle.Since, uncle.Health);

        public Body Body => Shape == LittleShape.Guard ? new Body(X, Y, LittleHole.GuardWide, LittleHole.GuardHigh)
            : Shape == LittleShape.Bridge ? new Body(X, Y, Wide, 1)
            : new Body(X, Y, LittleUncle.HillWide, LittleUncle.HillHigh);

        /// <summary>
        /// Whether his upper side is a Platform to players, each on their own PC: they walk on it, jump up through it and drop
        /// through it. Mobs fall through, and no thread holds on it.
        /// </summary>
        public bool CarriesFeet => Shape == LittleShape.Bridge && Mood != LittleMood.Sinks;

        private (int, LittleShape, Spot, float, float, bool, LittleMood, (double, int, int)) All =>
            (Owner, Shape, From, X, Y, FacesLeft, Mood, (Since, Health, Wide));

        public bool Equals(LittleState other) => All.Equals(other.All);
        public override bool Equals(object other) => other is LittleState state && Equals(state);
        public override int GetHashCode() => All.GetHashCode();
    }

    /// <summary>The Little Uncles who are out, one for a player at the most. They are in no file.</summary>
    public sealed class LittleUncles
    {
        /// <summary>The least time between two pourings, and after a guard was beaten.</summary>
        public const double PourEvery = 1, BackAfter = 5;

        private const double Same = 1e-6;

        private readonly List<LittleUncle> all = new List<LittleUncle>();
        private readonly Dictionary<int, double> notBefore = new Dictionary<int, double>();

        public IReadOnlyList<LittleUncle> All => all;

        public LittleUncle Of(int owner) => all.Find(one => one.Owner == owner);

        /// <summary>Whether this player's is in this Spot: pouring him there calls him back.</summary>
        public bool IsAt(int owner, Spot spot) =>
            Of(owner) is { } there && LittleUncle.IsAt(there.Body, spot.X + 0.5f, spot.Y + 0.5f);

        /// <summary>
        /// Pours this player's into a Spot that LittleHole.CanPour, wherever he was. False if it is too soon.
        /// </summary>
        public bool Pour(int owner, World world, Spot spot, double now)
        {
            if (notBefore.TryGetValue(owner, out double from) && now < from - Same)
                return false;
            Remove(owner);
            all.Add(new LittleUncle(owner, world, spot, now));
            notBefore[owner] = now + PourEvery;
            return true;
        }

        /// <summary>
        /// Goes on to the time now, for one whose player is there. Gives the Mob he hits, if he hits one. Who cannot stay is
        /// taken away.
        /// </summary>
        public int? Step(LittleUncle uncle, World world, Body owner, bool hasFallen, IReadOnlyList<(int Mob, Body Body)> mobs, double now)
        {
            (bool stays, int? struck) = uncle.Step(world, owner, hasFallen, mobs, now);
            if (!stays)
                all.Remove(uncle);
            return struck;
        }

        /// <summary>
        /// A Mob hits this player's guard, with what it takes from a player without Armour. At 0 he is back in the baton and
        /// needs a while. False if there is no guard.
        /// </summary>
        public bool Hurt(int owner, int damage, double now)
        {
            LittleUncle uncle = Of(owner);
            if (uncle == null || !uncle.Hurt(damage))
                return false;
            if (uncle.Health == 0)
            {
                all.Remove(uncle);
                notBefore[owner] = now + BackAfter;
            }
            return true;
        }

        internal void Mark(int owner, int mob) => Of(owner)?.Mark(mob);

        /// <summary>Back into the baton. False if he was not out.</summary>
        public bool Remove(int owner) => all.RemoveAll(one => one.Owner == owner) > 0;

        /// <summary>This player starts again after a lost fight, or has left: he can be poured at once.</summary>
        internal void Forget(int owner)
        {
            Remove(owner);
            notBefore.Remove(owner);
        }

        /// <summary>A restart, and the World closing.</summary>
        public void Clear()
        {
            all.Clear();
            notBefore.Clear();
        }
    }
}
