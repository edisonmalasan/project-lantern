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
        Hidden = 6,
        /// <summary>From where it was to its aim, as Hop.Of says. If anything ends that hop, say a new act.</summary>
        Hops = 7,
        /// <summary>It will be cross if somebody stays (Temper.IsStamping).</summary>
        Stamps = 8,
        /// <summary>It is a thing of the landscape and no Mob: nothing hits it, and no thread takes it.</summary>
        Thing = 9,
        /// <summary>A jelly of Stay There holds it on a wall, also in the air: it does nothing and hurts nobody.</summary>
        OnWall = 10,
        /// <summary>It waits with its eyes shut.</summary>
        Sleeps = 11,
        /// <summary>It sits on the ground, and what it flew and attacked with is blown off (OwletMind).</summary>
        Bare = 12,
        /// <summary>
        /// Only a flag of it is there, on its way to its aim, where it comes up (SandGulp): nothing hits it, and no thread
        /// takes it.
        /// </summary>
        Flag = 13,
        /// <summary>It builds itself up and does nothing else, and all damage counts double (SandGulp).</summary>
        BuildsUp = 14,
        Spins = 15,
        WoundPot = 16,
        /// <summary>It strikes, and slides on from where it comes down (FrostLeap). All else is as with Strikes.</summary>
        Slides = 17,
        /// <summary>It flies, open: it has the numbers of Mob.Open, and hurts nobody.</summary>
        Flies = 18,
        /// <summary>It falls as when it Strikes, but nobody was warned and it hurts nobody.</summary>
        Drops = 19,
        Noose = 20,
        Tight = 21,
        Kicks = 22,
        Blind = 23,
        /// <summary>It sits under a jar of Under Glass: it does nothing and hurts nobody.</summary>
        InJar = 24,
        /// <summary>Something of a player's takes it along, also through the air: it does nothing and hurts nobody.</summary>
        Along = 25,
        /// <summary>
        /// It runs after whoever carries its letter, and attacks nobody: the Host moves it, whoever moves the others leaves it
        /// alone and ends what it had begun. Nothing that fights by itself attacks it.
        /// </summary>
        Follows = 26,
        /// <summary>It thanks somebody and is about to go: nothing hits it, and no thread takes it.</summary>
        Bows = 27
    }

    /// <summary>Why a Mob is no longer to be seen. The numbers are sent: never change one.</summary>
    public enum MobEnd : byte
    {
        Beaten = 1,
        /// <summary>By the Host, off every screen.</summary>
        TakenAway = 2,
        /// <summary>It is still there, but too far off to be told of.</summary>
        OutOfReach = 3,
        /// <summary>It got its letter to the door, and left as a friend.</summary>
        Thanked = 4
    }

    /// <summary>A lasting change of body, independent of what it is doing. The numbers are sent.</summary>
    public enum MobForm : byte
    {
        Whole = 0,
        Front = 1,
        Back = 2
    }

    /// <summary>One Mob as everybody sees it.</summary>
    public readonly struct MobState
    {
        public readonly MobKind Kind;
        public readonly MobForm Form;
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
        /// <summary>What a Gulp has swallowed. The others have nothing in them.</summary>
        public readonly Swallowed Inside;
        /// <summary>
        /// Where it was when its act began. A hop or a leap goes from there to its aim, so that each PC draws the same one,
        /// also for whoever comes near in the middle of it.
        /// </summary>
        public readonly float FromX, FromY;
        /// <summary>Effects kept when the Mob moves or changes its act.</summary>
        public readonly Lasting Lasting;
        public double StuckUntil => Lasting.StuckUntil;
        /// <summary>For a Gulp with a gate: which side it guards.</summary>
        public readonly bool GateGuardsRight;
        /// <summary>
        /// Since when it has been turning, by the Host's clock; 0 while it stands still. Back to 0 on the same side: the
        /// turn was cancelled. It guards the old side until it has turned (GardenGate.TurnsIn).
        /// </summary>
        public readonly double GateTurnsSince;

        internal MobState(MobKind kind, float x, float y, bool facesRight, MobAct act, double since, float aimX, float aimY,
            int health, bool carries, Swallowed inside, MobForm form, float fromX, float fromY, Lasting lasting, bool gateGuardsRight,
            double gateTurnsSince)
        {
            Kind = kind;
            Form = form;
            X = x;
            Y = y;
            FacesRight = facesRight;
            Act = act;
            Since = since;
            AimX = aimX;
            AimY = aimY;
            Health = health;
            Carries = carries;
            Inside = inside;
            FromX = fromX;
            FromY = fromY;
            Lasting = lasting;
            GateGuardsRight = gateGuardsRight;
            GateTurnsSince = gateTurnsSince;
        }

        /// <summary>A new one, unhurt. inside is for a Gulp: see GulpInside.Draw.</summary>
        public MobState(MobKind kind, float x, float y, bool facesRight, Swallowed inside = Swallowed.Nothing)
            : this(kind, x, y, facesRight, MobAct.Goes, 0, 0, 0, GulpInside.HealthOf(kind, inside), false, inside, MobForm.Whole, x, y, default,
                inside == Swallowed.GardenGate && facesRight, 0)
        {
        }

        public MobState At(float x, float y, bool facesRight) =>
            new MobState(Kind, x, y, facesRight, Act, Since, AimX, AimY, Health, Carries, Inside, Form, FromX, FromY, Lasting,
                GateGuardsRight, GateTurnsSince);

        /// <summary>Choose a target and check range as usual. Only the aim of a new attack can change.
        /// A warning already on screen keeps the choice it made, even at the instant of impact.</summary>
        public (float X, float Y)? AttackAim(double now)
        {
            if (Act == MobAct.Warns)
                return Lasting.IsMisled(Since) && AimX == Lasting.Decoy.X && AimY == Lasting.Decoy.Y
                    ? (AimX, AimY) : null;
            return Lasting.IsMisled(now) ? (Lasting.Decoy.X, Lasting.Decoy.Y) : null;
        }

        /// <summary>It begins this act where it is now. With the same act, since and aim it goes on with the one it is at.</summary>
        public MobState Doing(MobAct act, double since, float aimX = 0, float aimY = 0)
        {
            bool right = FacesRight;
            // Leaps resolve their own ground below the point. Frost Gulp encodes its lean in the warning.
            if ((act == MobAct.Warns && Kind != MobKind.FrostGulp
                || act == MobAct.Strikes && Act != MobAct.Strikes && !(Line.Attack is LeapShape))
                && AttackAim(since) is (float x, float y))
            {
                (aimX, aimY) = (x, y);
                if (act == MobAct.Strikes && Line.Attack is SwoopShape swoop)
                    (aimX, aimY) = Swoop.Aim(swoop, Room, new Body(x, y, 0, 0));
                if (x != X)
                    right = x > X;
            }
            bool goesOn = act == Act && since == Since && aimX == AimX && aimY == AimY;
            return new MobState(Kind, X, Y, right, act, since, aimX, aimY, Health, Carries, Inside, Form, goesOn ? FromX : X, goesOn ? FromY : Y, Lasting,
                GateGuardsRight, GateTurnsSince);
        }

        /// <summary>
        /// Its numbers now. Ask here for how large, fast and strong it is, and not Mob.Of: some have another shape from
        /// some health down.
        /// </summary>
        public Mob Line => LineWith(Health);

        internal MobState InForm(MobForm form) =>
            new MobState(Kind, X, Y, FacesRight, Act, Since, AimX, AimY, Health, Carries, Inside, form, FromX, FromY, Lasting,
                GateGuardsRight, GateTurnsSince);

        private Mob LineWith(int health) => Form != MobForm.Whole ? Mob.Of(Kind).InForm(Form)
            : Kind == MobKind.LooseEnd && Act == MobAct.WoundPot ? Mob.WoundPot
            : Act == MobAct.Flies && Mob.Of(Kind).Open is Mob open ? open : Mob.Of(Kind).At(health);

        /// <summary>Whether a thread can be tied to it, as far as its kind goes: a hook is one only while it rests.</summary>
        public bool HoldsThread => Mob.Of(Kind).HoldsThread && (!Mob.Of(Kind).IsHook || Act == MobAct.Rests);

        /// <summary>The room it takes up.</summary>
        public Body Room => new Body(X, Y, Line.Width, Line.Height);

        /// <summary>What of it can be hit: its room, or less while it rests (Mob.RestsWide).</summary>
        public Body Struck
        {
            get
            {
                Mob line = Line;
                return Act == MobAct.Rests && line.RestsWide > 0
                    ? new Body(X, Y - (line.Height - line.RestsHigh) / 2, line.RestsWide, line.RestsHigh)
                    : Room;
            }
        }

        /// <summary>
        /// What a hit of so much takes from it. from: the column it came from, which its back and its front may care about;
        /// null if there is none. fromY: from how high, which its back may care about if it is a digger's. In the ground
        /// nothing hits that one, so whatever does finds it lying there or coming up.
        /// </summary>
        public int DamageFrom(int damage, float? from, float? fromY = null)
        {
            // However weak: the summer goes out.
            if (Kind == MobKind.SummerBeetle)
                return Health;
            if (Act != MobAct.Strikes && fromY > Y + Line.Height / 2)
                damage *= Line.WeakTop;
            return Act == MobAct.Rests && (FacesRight ? from > X : from < X)
                ? damage * Line.HollowFront
                : (Act == MobAct.BuildsUp ? SandGulp.Doubled : 1) * Line.DamageFrom(damage, fromBehind: FacesRight ? from < X : from > X);
        }

        /// <summary>If that makes it lower, its feet stay where they are.</summary>
        public MobState With(int health) => new MobState(Kind, X, Y - (Line.Height - LineWith(health).Height) / 2,
            FacesRight, Act, Since, AimX, AimY, health, Carries, Inside, Form, FromX, FromY, Lasting, GateGuardsRight, GateTurnsSince);

        /// <summary>
        /// Hurt by so much, whatever hurt it. If it has another attack from there on, what it was at is over: the general
        /// stands up at once, and the lance is gone.
        /// </summary>
        internal MobState Taking(int damage, double now)
        {
            MobState left = With(Math.Max(0, Health - damage));
            return left.Line.Attack == Line.Attack ? left : left.Doing(MobAct.Goes, now);
        }

        internal MobState Holding(bool carries) =>
            new MobState(Kind, X, Y, FacesRight, Act, Since, AimX, AimY, Health, carries, Inside, Form, FromX, FromY, Lasting,
                GateGuardsRight, GateTurnsSince);

        internal MobState Under(Lasting lasting) =>
            new MobState(Kind, X, Y, FacesRight, Act, Since, AimX, AimY, Health, Carries, Inside, Form, FromX, FromY, lasting,
                GateGuardsRight, GateTurnsSince);

        internal MobState Gated(bool guardsRight, double turnsSince) =>
            new MobState(Kind, X, Y, FacesRight, Act, Since, AimX, AimY, Health, Carries, Inside, Form, FromX, FromY, Lasting,
                guardsRight, turnsSince);

        internal MobState Stuck(double until) => Under(Lasting.Stuck(until));

        public bool IsStuck(double now) => Lasting.IsStuck(now);

        /// <summary>Walk, fly or climb this many Blocks a second.</summary>
        public float TravelSpeed(double now, bool held = false) =>
            IsStuck(now) ? 0 : Line.Speed * Lasting.TravelFactor(now, held);

        /// <summary>Where it is, which way it looks and how it is hurt may be told a little later. All else at once.</summary>
        internal bool DoesAsBefore(MobState before) => Kind == before.Kind && Form == before.Form && Act == before.Act && Since == before.Since
            && AimX == before.AimX && AimY == before.AimY && Carries == before.Carries
            && Inside == before.Inside && FromX == before.FromX && FromY == before.FromY && Lasting.Equals(before.Lasting)
            && GateGuardsRight == before.GateGuardsRight && GateTurnsSince == before.GateTurnsSince;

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
        private readonly Action<int, (float X, float Y)?> acted;
        private int last;

        internal MobsThere(Action<int, (float X, float Y)?> acted) => this.acted = acted;

        public IEnumerable<int> Ids => all.Keys;

        public bool Has(int id) => all.ContainsKey(id);

        /// <summary>Ask only about one that is there.</summary>
        public MobState this[int id] => all[id];

        /// <summary>The number of the newest there ever was.</summary>
        internal int Newest => last;

        /// <summary>Gives its number.</summary>
        public int Add(MobState mob)
        {
            Check(mob);
            all.Add(++last, mob);
            return last;
        }

        /// <summary>
        /// As it is now. Call it as often as it moves: what it does is told at once, and where it is ten times a second.
        /// Whether it carries something is Thefts' matter and stays as it is, and so do its lasting effects and its gate.
        /// </summary>
        public void Set(int id, MobState mob) => Set(id, mob, null);

        internal void Set(int id, MobState mob, (float X, float Y)? oldTop)
        {
            Check(mob);
            Change(id, mob.Holding(all[id].Carries).Under(all[id].Lasting).Gated(all[id].GateGuardsRight, all[id].GateTurnsSince), oldTop);
        }

        internal void Change(int id, MobState mob, (float X, float Y)? oldTop = null)
        {
            bool isNew = !mob.DoesAsBefore(all[id]);
            all[id] = mob;
            if (isNew)
                acted(id, oldTop);
        }

        internal void Remove(int id) => all.Remove(id);

        // A mistake here would else only show on the Guests' PCs, which drop what cannot be.
        private static void Check(MobState mob)
        {
            Mob.Of(mob.Kind);
            if (!GulpInside.MayBeIn(mob.Kind, mob.Inside))
                throw new ArgumentException($"{mob.Inside} cannot be in a {mob.Kind}.", nameof(mob));
            if (!float.IsFinite(mob.X) || !float.IsFinite(mob.Y) || !float.IsFinite(mob.AimX) || !float.IsFinite(mob.AimY)
                || !float.IsFinite(mob.FromX) || !float.IsFinite(mob.FromY) || !double.IsFinite(mob.Since) || mob.Health < 0 || mob.Health > ushort.MaxValue)
                throw new ArgumentException("No Mob is like that.", nameof(mob));
        }
    }
}
