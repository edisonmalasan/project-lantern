using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// The numbers of one kind of Helper that walks. A later Helper is mostly another of these. Distances are in Blocks,
    /// speeds in Blocks a second, times in seconds.
    /// </summary>
    public sealed class HelperKind
    {
        /// <summary>The weapon whose baton calls it.</summary>
        public readonly ItemKind Weapon;
        public readonly float Width, Height, Speed, JumpHeight;

        /// <summary>How near to you a Mob is that it goes for by itself.</summary>
        public readonly float Sight;
        /// <summary>Further from you than this it comes back at once, and forgets a Mob you marked.</summary>
        public readonly float Leash;
        /// <summary>So long without getting on, and it comes back.</summary>
        public readonly double StuckAfter;
        /// <summary>How long it leaves a Mob alone that it got stuck on the way to.</summary>
        public readonly double LeftAlone;
        /// <summary>It trots to this far behind you, and stands while it is this near.</summary>
        public readonly float TrotsBehind, StandsWithin;
        /// <summary>So many bodies come at one call, for one helper key, and each trots this much further behind than the last.</summary>
        public readonly int Many;
        public readonly float Apart;
        /// <summary>How far from you it can be sent, how near to that Spot it fights, and for how long.</summary>
        public readonly float OrderFar, Guards;
        public readonly double OrderLasts;

        /// <summary>Its one attack.</summary>
        public readonly double Start, Hit, Rest;
        public readonly int Damage;
        public readonly float Reach;

        /// <summary>After so many hits it boils: it does not fight, and can be kicked. 0 if it never does.</summary>
        public readonly int HitsToBoil;
        public readonly double Whistle;
        public readonly float KickSpeed;
        public readonly double KickTime;
        public readonly int KickDamage;

        /// <summary>It fetches what lies about and carries things to friends, and bites something off (Mice).</summary>
        public readonly bool Fetches;

        public HelperKind(ItemKind weapon, float width, float height, float speed, float jumpHeight, float sight,
            float leash, double stuckAfter, double leftAlone, float trotsBehind, float standsWithin, float orderFar,
            float guards, double orderLasts, double start, double hit, double rest, int damage, float reach,
            int hitsToBoil = 0, double whistle = 0, float kickSpeed = 0, double kickTime = 0, int kickDamage = 0,
            int many = 1, float apart = 0, bool fetches = false)
        {
            Weapon = weapon;
            Width = width;
            Height = height;
            Speed = speed;
            JumpHeight = jumpHeight;
            Sight = sight;
            Leash = leash;
            StuckAfter = stuckAfter;
            LeftAlone = leftAlone;
            TrotsBehind = trotsBehind;
            StandsWithin = standsWithin;
            OrderFar = orderFar;
            Guards = guards;
            OrderLasts = orderLasts;
            Start = start;
            Hit = hit;
            Rest = rest;
            Damage = damage;
            Reach = reach;
            HitsToBoil = hitsToBoil;
            Whistle = whistle;
            KickSpeed = kickSpeed;
            KickTime = kickTime;
            KickDamage = kickDamage;
            Many = many;
            Apart = apart;
            Fetches = fetches;
        }

        /// <summary>docs/sandbox/first-weapons.md, section 11.</summary>
        public static readonly HelperKind WalkingKettle = new HelperKind(ItemKind.WalkingKettle,
            width: 0.8f, height: 0.8f, speed: 10f, jumpHeight: 3.5f,
            sight: 10f, leash: 15f, stuckAfter: 1, leftAlone: 3, trotsBehind: 1.5f, standsWithin: 2.5f,
            orderFar: 10f, guards: 4f, orderLasts: 10,
            start: 0.30, hit: 0.10, rest: 0.60, damage: 9, reach: 0.8f,
            hitsToBoil: 5, whistle: 8, kickSpeed: 18f, kickTime: 0.8, kickDamage: 27);

        /// <summary>docs/sandbox/weapons-by-step.md, "Button Mice, exactly". What is not said there is the Kettle's.</summary>
        public static readonly HelperKind ButtonMice = new HelperKind(ItemKind.ButtonMice,
            width: 0.5f, height: 0.5f, speed: 8f, jumpHeight: 3f,
            sight: 10f, leash: 15f, stuckAfter: 1, leftAlone: 3, trotsBehind: 1f, standsWithin: 2.5f,
            orderFar: 10f, guards: 4f, orderLasts: 10,
            start: 0.20, hit: 0.10, rest: 0.70, damage: 4, reach: 0.5f,
            many: 3, apart: 0.6f, fetches: true);

        public static readonly HelperKind ColdNose = new HelperKind(ItemKind.ColdNose,
            width: 0.8f, height: 0.8f, speed: 9f, jumpHeight: 4f,
            sight: 12f, leash: 15f, stuckAfter: 1, leftAlone: 3, trotsBehind: 1.5f, standsWithin: 2.5f,
            orderFar: 10f, guards: 4f, orderLasts: 10,
            start: 0.20, hit: 0.10, rest: 0.70, damage: 13, reach: 1f);

        /// <summary>The Helper that walks which this weapon calls, or null if it calls none.</summary>
        public static HelperKind Find(ItemKind weapon) => weapon switch
        {
            ItemKind.WalkingKettle => WalkingKettle,
            ItemKind.ButtonMice => ButtonMice,
            ItemKind.ColdNose => ColdNose,
            _ => null
        };
    }

    /// <summary>What a Helper is doing, as it is shown. The numbers are sent: never change one.</summary>
    public enum HelperMood : byte
    {
        Walks = 0,
        /// <summary>It attacks: it leans back first.</summary>
        Butts = 1,
        /// <summary>Its player is a Ghost.</summary>
        Sits = 2,
        /// <summary>It boils, and can be kicked.</summary>
        Whistles = 3,
        /// <summary>It was kicked.</summary>
        Flies = 4,
        /// <summary>A tap of the thread called it: it flies to its player.</summary>
        Comes = 5,
        /// <summary>Only the nose shows.</summary>
        Hides = 6,
        Hauls = 7,
        Holds = 8,
        Climbs = 9
    }

    /// <summary>All that a PC needs to draw one Helper. The Host says it.</summary>
    public readonly struct HelperState
    {
        public readonly int Owner;
        /// <summary>The weapon that calls its kind.</summary>
        public readonly ItemKind Weapon;
        /// <summary>The middle of its body.</summary>
        public readonly float X, Y;
        public readonly bool FacesLeft;
        public readonly HelperMood Mood;
        /// <summary>By the Host's clock, since when it is in this mood; 0 while it walks.</summary>
        public readonly double Since;
        /// <summary>
        /// How often it has turned to steam, round and round. When this changes, do not slide it across: it is there.
        /// </summary>
        public readonly byte Steams;
        /// <summary>Where it was sent, if it was.</summary>
        public readonly Spot? SentTo;
        /// <summary>Which of its player's it is, from 0. Only the Button Mice are more than one.</summary>
        public readonly byte Number;
        /// <summary>What it has in its mouth; None if nothing.</summary>
        public readonly ItemKind Carries;
        /// <summary>The Mob in its mouth, or zero.</summary>
        public readonly int TakenMob;

        public HelperState(int owner, ItemKind weapon, float x, float y, bool facesLeft, HelperMood mood, double since,
            byte steams, Spot? sentTo, byte number = 0, ItemKind carries = ItemKind.None, int takenMob = 0)
        {
            Owner = owner;
            Weapon = weapon;
            X = x;
            Y = y;
            FacesLeft = facesLeft;
            Mood = mood;
            Since = since;
            Steams = steams;
            SentTo = sentTo;
            Number = number;
            Carries = carries;
            TakenMob = takenMob;
        }

        public static HelperState Of(Helper helper) => new HelperState(helper.Owner, helper.Kind.Weapon, helper.X, helper.Y,
            helper.FacesLeft, helper.Mood, helper.Since, helper.Steams, helper.SentTo, (byte)helper.Number, helper.Carries, helper.Nose?.Mob ?? 0);

        /// <summary>Whether nothing but its place and the way it faces is different.</summary>
        public bool DiffersOnlyInPlace(HelperState other) => Owner == other.Owner && Weapon == other.Weapon && Mood == other.Mood
            && Since == other.Since && Steams == other.Steams && SentTo.Equals(other.SentTo) && Number == other.Number
            && TakenMob == other.TakenMob
            && Carries == other.Carries;
    }

    /// <summary>The player a Helper belongs to, as the Host sees them now.</summary>
    public readonly struct HelperOwner
    {
        public readonly Body Body;
        public readonly bool FacesLeft;
        /// <summary>Not a living player: a Ghost.</summary>
        public readonly bool Fallen;

        public HelperOwner(Body body, bool facesLeft, bool fallen = false)
        {
            Body = body;
            FacesLeft = facesLeft;
            Fallen = fallen;
        }
    }

    /// <summary>Somewhere a Helper is to go besides its fights: to a thing, or with one.</summary>
    public readonly struct HelperErrand
    {
        /// <summary>How near it must come to what it goes to.</summary>
        public const float Near = 1;

        public readonly Body To;
        /// <summary>Before any Mob and any order. Else only when there is neither.</summary>
        public readonly bool First;
        /// <summary>Whom it goes to, if that is a friend: stuck on the way it steams to them, and it may leave its player behind.</summary>
        public readonly HelperOwner? Friend;

        public HelperErrand(Body to, bool first, HelperOwner? friend = null)
        {
            To = to;
            First = first;
            Friend = friend;
        }
    }

    /// <summary>What happened in one step of a Helper.</summary>
    public readonly struct HelperStep
    {
        /// <summary>It turned to steam, and is somewhere else now.</summary>
        public readonly bool Steamed;
        /// <summary>The Mobs it hit, and with how much, before an open target takes more.</summary>
        public readonly IReadOnlyList<(int Mob, int Damage)> Hits;
        /// <summary>It is where its errand led, or it got stuck on that way.</summary>
        public readonly bool Arrived, StuckOnErrand;
        /// <summary>It was called by the thread: it hits what is in its way, but bites nothing off.</summary>
        public readonly bool Comes;

        public HelperStep(bool steamed, IReadOnlyList<(int Mob, int Damage)> hits, bool arrived = false, bool stuckOnErrand = false,
            bool comes = false)
        {
            Comes = comes;
            Steamed = steamed;
            Hits = hits;
            Arrived = arrived;
            StuckOnErrand = stuckOnErrand;
        }
    }

    /// <summary>
    /// One Helper that walks. The Host alone moves it, as it does a Mob, and every PC is told where it is. There is no
    /// finding of ways: it runs straight at what it wants, jumps what is in the way, and comes back to its player as
    /// steam when that does not do. Nothing hurts it.
    /// </summary>
    public sealed class Helper
    {
        // How it jumps and falls is how a player does (Movement.asset), and a test reads it there.
        public const double TimeToApex = 0.36, FallFaster = 1.7, MostFall = 20;

        // Less than this in the time it has is stuck. The longest step it takes at once. Near enough to a place.
        private const float GetsOn = 0.5f, There = 0.05f;
        private const double NewsTakes = 0.5;
        private const double Longest = 0.02, Same = 1e-6;

        private float upSpeed;
        private bool placed, grounded, trots;

        // Where it was, and when, the last time it got on.
        private float fromX, fromY;
        private double since;

        private int? marked;
        private readonly Dictionary<int, double> leftAlone = new Dictionary<int, double>();
        private (float X, float Y, double Until)? order;

        private double? buttsFrom;
        private int butting, hitCount;
        private bool hasButted;
        private int biteDamage;
        internal ColdNose Nose { get; }

        internal void NoseAt(Body there, double now)
        {
            if (there.X != X)
                FacesLeft = there.X < X;
            X = there.X;
            Y = there.Y;
            upSpeed = 0;
            grounded = false;
            Target = null;
            // Keep the bite's rest time even if it lets go on the very next step.
            GotOn(now);
        }

        private double? whistlesUntil, fliesUntil, comesFrom;
        private double whistleEnded = double.NegativeInfinity, satFrom;
        private float flightX, flightY;
        private readonly HashSet<int> flownThrough = new HashSet<int>();

        private bool sits, arrived, stuckOnErrand;

        internal Helper(int owner, HelperKind kind, int number = 0)
        {
            Owner = owner;
            Kind = kind;
            Number = number;
            if (kind == HelperKind.ColdNose)
                Nose = new ColdNose();
        }

        public int Owner { get; }
        public HelperKind Kind { get; }
        /// <summary>Which of its player's it is, from 0.</summary>
        public int Number { get; }
        /// <summary>The Mob it goes for or attacks, if any.</summary>
        public int? Target { get; private set; }
        /// <summary>What it has in its mouth, for the picture. The thing itself is in LooseItems.</summary>
        public ItemKind Carries { get; internal set; }
        /// <summary>The middle of its body.</summary>
        public float X { get; private set; }
        public float Y { get; private set; }
        public bool FacesLeft { get; private set; }
        /// <summary>Whether it has come out. Until then it is nowhere, and nobody is shown it.</summary>
        public bool IsOut => placed;
        public Body Body => new Body(X, Y, Kind.Width, Kind.Height);

        public HelperMood Mood =>
            fliesUntil != null ? HelperMood.Flies
            : whistlesUntil != null ? HelperMood.Whistles
            : sits ? HelperMood.Sits
            : comesFrom != null ? HelperMood.Comes
            : Nose?.Mouth != null ? HelperMood.Climbs
            : Nose?.Mob > 0 ? (Nose.Holding ? HelperMood.Holds : HelperMood.Hauls)
            : buttsFrom != null ? HelperMood.Butts
            : Nose?.HiddenSince != null ? HelperMood.Hides : HelperMood.Walks;

        /// <summary>As HelperState has it.</summary>
        public double Since =>
            fliesUntil != null ? fliesUntil.Value - Kind.KickTime
            : whistlesUntil != null ? whistlesUntil.Value - Kind.Whistle
            : sits ? satFrom
            : comesFrom != null ? comesFrom.Value
            : Nose?.Mouth != null || Nose?.Mob > 0 ? Nose.Since
            : buttsFrom ?? Nose?.HiddenSince ?? 0;

        public byte Steams { get; private set; }

        public Spot? SentTo => order is { } sent ? new Spot((int)Math.Floor(sent.X), (int)Math.Floor(sent.Y)) : (Spot?)null;

        /// <summary>
        /// Whether it whistled so short a time ago that a friend's PC, to which the news is late, may still show it so.
        /// </summary>
        public bool HasJustWhistled(double now) => now - whistleEnded <= NewsTakes;

        /// <summary>The sting it followed is over, or an order took its place: it picks a Mob by itself again.</summary>
        internal void Unmark() => marked = null;

        /// <summary>Its player hit this Mob with the baton, or marked it with a Line: that is what it goes for now.</summary>
        internal void Mark(int mob)
        {
            Nose?.Reset();
            marked = mob;
            order = null;
            leftAlone.Remove(mob);
        }

        /// <summary>Sent to this Spot. The newest wish wins: a Mob that was marked is forgotten.</summary>
        public void Order(Spot spot, double now)
        {
            Nose?.Reset();
            order = (spot.X + 0.5f, spot.Y + 0.5f, now + Kind.OrderLasts);
            marked = null;
        }

        /// <summary>A hit of a player's on it. It flies where they aim; false if it does not whistle.</summary>
        public bool Kick(float dirX, float dirY, double now)
        {
            (float wayX, float wayY) = ShotPath.Way(dirX, dirY);
            if (whistlesUntil == null || (wayX, wayY) == (0f, 0f))
                return false;
            flightX = wayX * Kind.KickSpeed;
            flightY = wayY * Kind.KickSpeed;
            fliesUntil = now + Kind.KickTime;
            whistlesUntil = null;
            whistleEnded = now;
            buttsFrom = null;
            // After a flight the count is 0 again.
            hitCount = 0;
            flownThrough.Clear();
            return true;
        }

        /// <summary>
        /// A tap of its player's thread: it lets go of its attack and its order, and flies straight to them. False if it cannot:
        /// it is not out, boils, was kicked, sits by a Ghost, or comes already.
        /// </summary>
        public bool Call(double now)
        {
            if (!placed || Mood != HelperMood.Walks && Mood != HelperMood.Butts && Mood != HelperMood.Hides
                && Mood != HelperMood.Hauls && Mood != HelperMood.Holds && Mood != HelperMood.Climbs)
                return false;
            Nose?.Reset();
            comesFrom = now;
            buttsFrom = null;
            order = null;
            Target = null;
            flownThrough.Clear();
            return true;
        }

        /// <summary>
        /// Goes on by dt seconds, to the time now. mobs: all near by, where the Host has them, each with its number: the
        /// same for a boss and its Boss Part. others: those of the same player, each of which it leaves its own Mob, if
        /// there are enough. isShut: where a shut door is, which stops it on its way to a call.
        /// </summary>
        public HelperStep Step(World world, HelperOwner owner, IReadOnlyList<(int Mob, Body Body)> mobs, double now, double dt,
            HelperErrand? errand = null, IReadOnlyList<Helper> others = null, Func<Spot, bool> isShut = null, WorldObjects objects = null)
        {
            Nose?.Observe(owner.Body, now - dt);
            arrived = stuckOnErrand = false;
            var hits = new List<(int, int)>();
            bool steamed = false;
            if (owner.Fallen && !sits)
                satFrom = now;
            sits = owner.Fallen;
            if (owner.Fallen)
            {
                // An order ends when you fall, also one it is flying away from. So does a call.
                order = null;
                comesFrom = null;
                if (!placed)
                    return new HelperStep(false, hits);
            }
            // It has not come out yet, or somebody has put a Block where it is. It never steams to a Ghost.
            else if (!placed || Overlaps(world, X, Y))
            {
                Steam(world, owner, now);
                steamed = true;
            }
            // Nobody kicked it: it cools down, and fights again at once.
            if (whistlesUntil <= now + Same)
            {
                whistleEnded = whistlesUntil.Value;
                whistlesUntil = null;
                hitCount = 0;
            }

            if (fliesUntil != null)
                Fly(world, mobs, now, dt, hits);
            else if (owner.Fallen)
            {
                Target = null;
                // It waits where it is, for as long as it takes.
                buttsFrom = null;
                trots = false;
                Walk(world, X, dt);
                GotOn(now);
            }
            else if (Away(owner.Body) > Kind.Leash && errand?.Friend == null)
            {
                Steam(world, owner, now);
                steamed = true;
            }
            else if (comesFrom != null)
            {
                Come(world, owner.Body, mobs, now, dt, hits, isShut);
                return new HelperStep(steamed, hits, comes: true);
            }
            else
                steamed |= Act(world, owner, mobs, now, dt, hits, errand, others, objects);
            return new HelperStep(steamed, hits, arrived, stuckOnErrand);
        }

        // Fights, goes where it was sent, or trots along. True if it turned to steam.
        private bool Act(World world, HelperOwner owner, IReadOnlyList<(int Mob, Body Body)> mobs, double now, double dt,
            List<(int, int)> hits, HelperErrand? errand, IReadOnlyList<Helper> others, WorldObjects objects)
        {
            if (marked is int gone && !(Find(mobs, gone) is Body still && Away(owner.Body, still.X, still.Y) <= Kind.Leash))
                marked = null;
            if (order?.Until <= now + Same)
                order = null;

            if (buttsFrom is double from)
            {
                if (!hasButted && now >= from + Kind.Start - Same)
                    Butt(world, mobs, now, hits, objects);
                if (now < from + Kind.Start + Kind.Hit + Kind.Rest - Same)
                {
                    Walk(world, X, dt);
                    GotOn(now);
                    return false;
                }
                buttsFrom = null;
            }

            if (order == null && marked == null && errand == null && Carries == ItemKind.None)
                Nose?.Hide(now);
            (int Mob, Body Body)? target = whistlesUntil == null && errand?.First != true
                ? Choose(world, owner.Body, mobs, now, others, objects)
                : null;
            Target = target?.Mob;
            // What is in its mouth goes before all else, and what lies about after it.
            bool isOnErrand = errand?.First == true || errand != null && target == null && order == null;
            float goal = X;
            bool wants = false;
            if (target is { } one)
            {
                FacesLeft = one.Body.X < X;
                if (InReach(world, one.Body, objects))
                {
                    biteDamage = Nose?.HiddenSince != null ? 2 * Kind.Damage : Kind.Damage;
                    Nose?.Reset();
                    Nose?.Observe(owner.Body, now);
                    buttsFrom = now;
                    butting = one.Mob;
                    hasButted = false;
                    Walk(world, X, dt);
                    GotOn(now);
                    return false;
                }
                goal = one.Body.X;
                wants = true;
            }
            else if (Nose?.HiddenSince != null)
            {
                Walk(world, X, dt);
                GotOn(now);
                return false;
            }
            else if (isOnErrand)
            {
                Body to = errand.Value.To;
                if (WeaponHost.Gap(to, X, Y) <= HelperErrand.Near && CellCast.First(world, X, Y, to.X, to.Y, 0f, false) == null)
                {
                    arrived = true;
                    Walk(world, X, dt);
                    GotOn(now);
                    return false;
                }
                goal = to.X;
                wants = true;
            }
            else if (order is { } sent)
            {
                goal = sent.X;
                wants = Math.Abs(goal - X) > There;
            }
            else
            {
                goal = owner.Body.X + (owner.FacesLeft ? 1 : -1) * (Kind.TrotsBehind + Number * Kind.Apart);
                float away = Away(owner.Body);
                if (away > Kind.StandsWithin)
                    trots = true;
                else if (Math.Abs(goal - X) <= There)
                    trots = false;
                wants = trots;
            }

            Walk(world, wants ? goal : X, dt);
            if (!wants || Math.Abs(X - fromX) >= GetsOn || Y <= fromY - GetsOn)
                GotOn(now);
            else if (now - since >= Kind.StuckAfter - Same)
            {
                if (target is { } behind)
                    leftAlone[behind.Mob] = now + Kind.LeftAlone;
                stuckOnErrand = isOnErrand;
                Steam(world, isOnErrand && errand.Value.Friend is HelperOwner friend ? friend : owner, now);
                return true;
            }
            return false;
        }

        private void GotOn(double now)
        {
            fromX = X;
            fromY = Y;
            since = now;
        }

        // Where it was sent, the Mob nearest to that Spot; else the marked one, or the nearest to you that you can see. One
        // that no other of the same player has comes before all that are taken; the marked one is for all of them.
        private (int Mob, Body Body)? Choose(World world, Body owner, IReadOnlyList<(int Mob, Body Body)> mobs, double now,
            IReadOnlyList<Helper> others, WorldObjects objects)
        {
            bool Leaves(int mob) => leftAlone.TryGetValue(mob, out double until) && now < until - Same;

            if (order == null && marked is int wished && !Leaves(wished))
                return (wished, Find(mobs, wished).Value);
            (int Mob, Body Body)? nearest = null;
            float best = float.MaxValue;
            bool nearestIsTaken = true;
            foreach ((int Mob, Body Body) mob in mobs)
            {
                if (Nose?.HiddenSince != null && !InReach(world, mob.Body, objects))
                    continue;
                bool isTaken = others != null && others.Any(one => one != this && one.Target == mob.Mob);
                float away = order is { } sent
                    ? Away(mob.Body, sent.X, sent.Y)
                    : Away(owner, mob.Body.X, mob.Body.Y);
                bool closer = away < best || away == best && nearest.HasValue && mob.Mob < nearest.Value.Mob;
                if ((closer && isTaken == nearestIsTaken || nearestIsTaken && !isTaken) && away <= (order != null ? Kind.Guards : Kind.Sight) && !Leaves(mob.Mob)
                    && (order != null || CellCast.First(world, owner.X, owner.Y, mob.Body.X, mob.Body.Y, 0f, false, objects: objects) == null))
                {
                    best = away;
                    nearest = mob;
                    nearestIsTaken = isTaken;
                }
            }
            return nearest;
        }

        private static Body? Find(IReadOnlyList<(int Mob, Body Body)> mobs, int number)
        {
            foreach ((int Mob, Body Body) one in mobs)
                if (one.Mob == number)
                    return one.Body;
            return null;
        }

        private float Away(Body owner) => Away(owner, X, Y);

        private static float Away(Body from, float x, float y) =>
            (float)Math.Sqrt((x - from.X) * (x - from.X) + (y - from.Y) * (y - from.Y));

        private bool InReach(World world, Body mob, WorldObjects objects) =>
            WeaponHost.Gap(mob, X, Y) <= Kind.Reach && CellCast.First(world, X, Y, mob.X, mob.Y, 0f, false, objects: objects) == null;

        private void Butt(World world, IReadOnlyList<(int Mob, Body Body)> mobs, double now, List<(int, int)> hits, WorldObjects objects)
        {
            hasButted = true;
            if (!(Find(mobs, butting) is Body mob && InReach(world, mob, objects)))
                return;
            hits.Add((butting, biteDamage));
            if (Kind.HitsToBoil > 0 && ++hitCount >= Kind.HitsToBoil)
                whistlesUntil = now + Kind.Whistle;
        }

        private void Fly(World world, IReadOnlyList<(int Mob, Body Body)> mobs, double now, double dt, List<(int, int)> hits)
        {
            double time = Math.Max(0, Math.Min(dt, fliesUntil.Value - (now - dt)));
            int steps = (int)Math.Ceiling(time / Longest - Same);
            bool stopped = false;
            for (int i = 0; i < steps && !stopped; i++)
            {
                float step = (float)(time / steps);
                stopped = !Across(world, flightX * step);
                stopped |= !Up(world, flightY * step);
                Through(mobs, hits, Kind.KickDamage);
            }
            if (stopped || now >= fliesUntil - Same)
            {
                fliesUntil = null;
                upSpeed = 0f;
                grounded = false;
            }
            GotOn(now);
        }

        // Whom it touches now, each once on this flight.
        private void Through(IReadOnlyList<(int Mob, Body Body)> mobs, List<(int, int)> hits, int damage)
        {
            foreach ((int Mob, Body Body) one in mobs)
                if (Touches(one.Body) && flownThrough.Add(one.Mob))
                    hits.Add((one.Mob, damage));
        }

        private bool Touches(Body body) =>
            body.Overlaps(X - Kind.Width / 2f, Y - Kind.Height / 2f, X + Kind.Width / 2f, Y + Kind.Height / 2f);

        // Straight at the middle of its player, wherever they are by then, until it touches them or something stops it.
        private void Come(World world, Body owner, IReadOnlyList<(int Mob, Body Body)> mobs, double now, double dt, List<(int, int)> hits,
            Func<Spot, bool> isShut)
        {
            int steps = Math.Max(1, (int)Math.Ceiling(dt / Longest - Same));
            float most = (float)(ThreadMoves.Calls * dt / steps);
            bool isOver = Touches(owner);
            for (int i = 0; i < steps && !isOver; i++)
            {
                float across = owner.X - X, up = owner.Y - Y, away = Away(owner), part = away > most ? most / away : 1f;
                if (across != 0f)
                    FacesLeft = across < 0f;
                if (isShut != null && isShut(new Spot((int)Math.Floor(X + across * part + Math.Sign(across) * Kind.Width / 2f), (int)Math.Floor(Y + up * part))))
                    break;
                isOver = !Across(world, across * part);
                isOver |= !Up(world, up * part);
                Through(mobs, hits, Kind.Damage);
                isOver |= Touches(owner);
                if (!isOver && i == steps - 1)
                {
                    GotOn(now);
                    return;
                }
            }
            comesFrom = null;
            upSpeed = 0f;
            grounded = false;
            GotOn(now);
        }

        // Runs towards this place across, jumps what is in the way, and falls where nothing carries it.
        private void Walk(World world, float goal, double dt)
        {
            int steps = Math.Max(1, (int)Math.Ceiling(dt / Longest - Same));
            float step = (float)(dt / steps);
            float gravity = 2f * Kind.JumpHeight / (float)(TimeToApex * TimeToApex);
            for (int i = 0; i < steps; i++)
            {
                float most = Kind.Speed * step;
                float across = Math.Max(-most, Math.Min(most, goal - X));
                if (across != 0f)
                {
                    FacesLeft = across < 0f;
                    if (!Across(world, across) && grounded)
                    {
                        upSpeed = gravity * (float)TimeToApex;
                        grounded = false;
                    }
                }
                Fall(world, gravity, step);
            }
        }

        private void Fall(World world, float gravity, float time)
        {
            float feet = Y - Kind.Height / 2f;
            if (upSpeed <= 0f && Floor(world, feet, feet - Body.Touch) != null)
            {
                upSpeed = 0f;
                grounded = true;
                return;
            }
            grounded = false;
            float speed = Math.Max(upSpeed - gravity * (upSpeed > 0f ? 1f : (float)FallFaster) * time, -(float)MostFall);
            float up = (upSpeed + speed) / 2f * time;
            upSpeed = speed;
            if (up < 0f && Floor(world, feet, feet + up) is float floor)
            {
                Y = floor + Kind.Height / 2f;
                upSpeed = 0f;
                grounded = true;
            }
            else if (!Up(world, up))
                upSpeed = 0f;
        }

        // The highest thing that carries feet which go from the one height down to the other.
        private float? Floor(World world, float from, float to)
        {
            float? floor = null;
            for (int x = (int)Math.Floor(X - Kind.Width / 2f + Body.Touch); x < X + Kind.Width / 2f - Body.Touch; x++)
                for (int y = (int)Math.Floor(to) - 1; y <= (int)Math.Floor(from); y++)
                {
                    Block block = world[new Spot(x, y)];
                    float top = y + (block.Shape == BlockShape.Half ? 0.5f : 1f);
                    if (block.CarriesFeet && top <= from + Body.Touch && top >= to && !(floor >= top))
                        floor = top;
                }
            return floor;
        }

        // False if a Block stopped it: then it is up against that Block.
        private bool Across(World world, float by)
        {
            if (!Overlaps(world, X + by, Y))
            {
                X += by;
                return true;
            }
            float half = Kind.Width / 2f;
            float against = by > 0f ? (float)Math.Floor(X + by + half) - half : (float)Math.Floor(X + by - half) + 1f + half;
            if (!Overlaps(world, against, Y))
                X = against;
            return false;
        }

        private bool Up(World world, float by)
        {
            if (!Overlaps(world, X, Y + by))
            {
                Y += by;
                return true;
            }
            return false;
        }

        private bool Overlaps(World world, float x, float y)
        {
            var body = new Body(x, y, Kind.Width, Kind.Height);
            for (int column = (int)Math.Floor(x - Kind.Width / 2f); column <= (int)Math.Floor(x + Kind.Width / 2f); column++)
                for (int row = (int)Math.Floor(y - Kind.Height / 2f); row <= (int)Math.Floor(y + Kind.Height / 2f); row++)
                {
                    var spot = new Spot(column, row);
                    Block block = world[spot];
                    if (block.IsSolid && body.IsIn(spot, block.Shape))
                        return true;
                }
            return false;
        }

        // At once beside its player, at their height: behind them, in front of them, or where they are.
        private void Steam(World world, HelperOwner owner, double now)
        {
            int column = (int)Math.Floor(owner.Body.X), back = owner.FacesLeft ? 1 : -1;
            // Its feet where theirs are, so that it fits where they stand, also on a half Block.
            float height = owner.Body.Y - owner.Body.Height / 2f + Kind.Height / 2f;
            float behind = column + back + 0.5f, ahead = column - back + 0.5f;
            X = !Overlaps(world, behind, height) ? behind : !Overlaps(world, ahead, height) ? ahead : owner.Body.X;
            Y = height;
            FacesLeft = owner.FacesLeft;
            upSpeed = 0f;
            grounded = trots = false;
            placed = true;
            Steams++;
            Target = null;
            order = null;
            buttsFrom = null;
            fliesUntil = null;
            comesFrom = null;
            GotOn(now);
        }
    }

    /// <summary>
    /// The Helpers that walk, of one kind for a player at the most while a player has one helper key: the Host's list. They
    /// are in no file.
    /// </summary>
    public sealed class Helpers
    {
        private readonly List<Helper> all = new List<Helper>();

        /// <summary>Those that walk.</summary>
        public IReadOnlyList<Helper> All => all;

        /// <summary>Those that hang. A player has one or the other.</summary>
        public BellsOut Bells { get; } = new BellsOut();

        /// <summary>Everybody who has a Helper of either kind out.</summary>
        public IEnumerable<int> Owners => all.Select(one => one.Owner).Distinct().Concat(Bells.All.Select(one => one.Owner));

        /// <summary>This player's; the first, if they have several.</summary>
        public Helper Of(int owner) => all.Find(one => one.Owner == owner);

        /// <summary>All of this player's.</summary>
        public IReadOnlyList<Helper> AllOf(int owner) => all.FindAll(one => one.Owner == owner);

        /// <summary>This player's Helper of this kind, the first of several; what was not out comes out at its next step.</summary>
        public Helper Call(int owner, HelperKind kind)
        {
            Helper helper = Of(owner);
            if (helper?.Kind == kind)
                return helper;
            Remove(owner);
            for (int number = 0; number < kind.Many; number++)
                all.Add(new Helper(owner, kind, number));
            return Of(owner);
        }

        /// <summary>This player's Sleepy Bells. If they were not out, they take the place of what was.</summary>
        public SleepyBells CallBells(int owner)
        {
            RemovingNose(Of(owner));
            all.RemoveAll(one => one.Owner == owner);
            return Bells.Call(owner);
        }

        /// <summary>This player hit this Mob with a baton.</summary>
        public void Mark(int owner, int mob)
        {
            foreach (Helper helper in AllOf(owner))
                helper.Mark(mob);
            Bells.Of(owner)?.Mark(mob);
        }

        internal event Action<Helper> NoseRemoved;

        private void RemovingNose(Helper helper)
        {
            if (helper?.Nose != null)
                NoseRemoved?.Invoke(helper);
        }

        /// <summary>It is gone. False if none was out.</summary>
        public bool Remove(int owner)
        {
            RemovingNose(Of(owner));
            return all.RemoveAll(one => one.Owner == owner) > 0 | Bells.Remove(owner);
        }

        /// <summary>A restart, and the World closing.</summary>
        public void Clear()
        {
            all.ForEach(RemovingNose);
            all.Clear();
            Bells.Clear();
        }
    }
}
