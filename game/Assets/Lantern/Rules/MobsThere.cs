using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// What a Mob is doing, for its picture and its danger. All kinds of Mobs use these. The numbers are sent: never
    /// change one.
    /// </summary>
    public enum MobAct : byte
    {
        /// <summary>It goes about, or stands.</summary>
        Goes = 0,
        /// <summary>It shows that its attack is coming.</summary>
        Warns = 1,
        Strikes = 2,
        /// <summary>It does nothing after an attack.</summary>
        Rests = 3,
        Flees = 4,
        /// <summary>It pretends to be a thing.</summary>
        Frozen = 5,
        /// <summary>It is there and nobody sees it, as a Downpipe in its pipes.</summary>
        Hidden = 6
    }

    /// <summary>Why a Mob is no longer to be seen. The numbers are sent: never change one.</summary>
    public enum MobEnd : byte
    {
        Beaten = 1,
        /// <summary>By the Host, off every screen.</summary>
        TakenAway = 2,
        /// <summary>It is still there, but too far off to be told of.</summary>
        OutOfReach = 3
    }

    /// <summary>One Mob as everybody sees it.</summary>
    public readonly struct MobState
    {
        public readonly MobKind Kind;
        /// <summary>The middle of its body.</summary>
        public readonly float X, Y;
        public readonly bool FacesRight;
        public readonly MobAct Act;
        /// <summary>
        /// When that act began, by the Host's clock. So the danger comes at the same moment on every PC, however long
        /// the news was on its way.
        /// </summary>
        public readonly double Since;
        /// <summary>Where its attack goes. It is fixed when the warning says so.</summary>
        public readonly float AimX, AimY;
        public readonly int Health;
        /// <summary>It holds something it has stolen.</summary>
        public readonly bool Carries;

        public MobState(MobKind kind, float x, float y, bool facesRight, MobAct act, double since, float aimX, float aimY,
            int health, bool carries)
        {
            Kind = kind;
            X = x;
            Y = y;
            FacesRight = facesRight;
            Act = act;
            Since = since;
            AimX = aimX;
            AimY = aimY;
            Health = health;
            Carries = carries;
        }

        /// <summary>A new one, unhurt.</summary>
        public MobState(MobKind kind, float x, float y, bool facesRight)
            : this(kind, x, y, facesRight, MobAct.Goes, 0, 0, 0, Mob.Of(kind).Health, false)
        {
        }

        public MobState At(float x, float y, bool facesRight) =>
            new MobState(Kind, x, y, facesRight, Act, Since, AimX, AimY, Health, Carries);

        public MobState Doing(MobAct act, double since, float aimX = 0, float aimY = 0) =>
            new MobState(Kind, X, Y, FacesRight, act, since, aimX, aimY, Health, Carries);

        public MobState With(int health) =>
            new MobState(Kind, X, Y, FacesRight, Act, Since, AimX, AimY, health, Carries);

        internal MobState Holding(bool carries) =>
            new MobState(Kind, X, Y, FacesRight, Act, Since, AimX, AimY, Health, carries);

        /// <summary>Where it is, which way it looks and how it is hurt may be told a little later. All else at once.</summary>
        internal bool DoesAsBefore(MobState before) => Kind == before.Kind && Act == before.Act && Since == before.Since
            && AimX == before.AimX && AimY == before.AimY && Carries == before.Carries;

        internal bool IsWhere(MobState before) =>
            X == before.X && Y == before.Y && FacesRight == before.FacesRight && Health == before.Health;
    }

    /// <summary>
    /// All Mobs of the World as the Host has them, for WorldHost to tell the others. Whoever moves the Mobs keeps this
    /// true. A number is never given twice while the World is open.
    /// </summary>
    public sealed class MobsThere
    {
        private readonly SortedDictionary<int, MobState> all = new SortedDictionary<int, MobState>();
        private readonly Action<int> acted;
        private int last;

        internal MobsThere(Action<int> acted) => this.acted = acted;

        public IEnumerable<int> Ids => all.Keys;

        public bool Has(int id) => all.ContainsKey(id);

        /// <summary>Ask only about one that is there.</summary>
        public MobState this[int id] => all[id];

        /// <summary>Gives its number.</summary>
        public int Add(MobState mob)
        {
            Check(mob);
            all.Add(++last, mob);
            return last;
        }

        /// <summary>
        /// As it is now. Call it as often as it moves: what it does is told at once, and where it is ten times a second.
        /// Whether it carries something is Thefts' matter and stays as it is.
        /// </summary>
        public void Set(int id, MobState mob)
        {
            Check(mob);
            Change(id, mob.Holding(all[id].Carries));
        }

        internal void Change(int id, MobState mob)
        {
            bool isNew = !mob.DoesAsBefore(all[id]);
            all[id] = mob;
            if (isNew)
                acted(id);
        }

        internal void Remove(int id) => all.Remove(id);

        // A mistake here would else only show on the Guests' PCs, which drop what cannot be.
        private static void Check(MobState mob)
        {
            Mob.Of(mob.Kind);
            if (!float.IsFinite(mob.X) || !float.IsFinite(mob.Y) || !float.IsFinite(mob.AimX) || !float.IsFinite(mob.AimY)
                || !double.IsFinite(mob.Since) || mob.Health < 0 || mob.Health > ushort.MaxValue)
                throw new ArgumentException("No Mob is like that.", nameof(mob));
        }
    }
}
