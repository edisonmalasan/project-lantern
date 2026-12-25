using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>The numbers of the Porch Light's lamp and moths: docs/sandbox/weapons-by-step.md. The tap's are Weapon's.</summary>
    public static class PorchLight
    {
        public const int MostMoths = 8;
        public const double GathersEvery = 1;
        /// <summary>How far it shines. For the picture only: it is no lit lamp to any rule.</summary>
        public const int Shines = 6;
        /// <summary>Its player further off than this, and it goes out.</summary>
        public const float Within = 32;

        /// <summary>The next light: a friend and the enemy hit last must be so near to the lamp, any other enemy so near.</summary>
        public const float FriendNear = 16, HitNear = 16, EnemyNear = 8;
        /// <summary>For how long the enemy hit last counts.</summary>
        public const double HitLasts = 10;

        public const float RushSpeed = 14;
        public const double RushApart = 0.08, RushLasts = 3;
        public const int RushDamage = 5;

        public const double CirclesFor = 10;
        public const int MostStopped = 3;
        /// <summary>A thrown thing is small up to this size.</summary>
        public const float SmallAcross = 0.5f;

        /// <summary>
        /// Where the moths of this lamp rush: the friend its player's thread is on; else the enemy they hit last; else the
        /// nearest in clear view. Null if there is nobody. The caller gives a friend only if they stand, and the last
        /// enemy only as long as that counts.
        /// </summary>
        public static MothTarget? NextLight(World world, HungLamp lamp, (int Player, Body Body)? friend, int? hitLast,
            IReadOnlyList<(int Enemy, Body Body)> enemies)
        {
            if (friend is { } them && them.Body.IsWithin(FriendNear, lamp.X, lamp.Y))
                return MothTarget.Friend(them.Player);
            if (hitLast is int last && Find(enemies, last) is Body body && WeaponHost.Gap(body, lamp.X, lamp.Y) <= HitNear)
                return MothTarget.Enemy(last);
            return Nearest(world, lamp.X, lamp.Y, enemies);
        }

        internal static MothTarget? Nearest(World world, float x, float y, IReadOnlyList<(int Enemy, Body Body)> enemies)
        {
            MothTarget? nearest = null;
            float best = float.MaxValue;
            foreach ((int enemy, Body body) in enemies)
            {
                float away = WeaponHost.Gap(body, x, y);
                if (away > EnemyNear || away >= best || !MobSight.IsClear(world, x, y, body.X, body.Y))
                    continue;
                best = away;
                nearest = MothTarget.Enemy(enemy);
            }
            return nearest;
        }

        internal static Body? Find(IReadOnlyList<(int Enemy, Body Body)> enemies, int enemy)
        {
            foreach ((int Enemy, Body Body) one in enemies)
                if (one.Enemy == enemy)
                    return one.Body;
            return null;
        }
    }

    /// <summary>Whom moths fly to.</summary>
    public readonly struct MothTarget : IEquatable<MothTarget>
    {
        public readonly bool IsFriend;
        /// <summary>The player, or the number of the enemy (HitTarget.Enemy).</summary>
        public readonly int Number;

        private MothTarget(bool isFriend, int number)
        {
            IsFriend = isFriend;
            Number = number;
        }

        public static MothTarget Friend(int player) => new MothTarget(true, player);
        public static MothTarget Enemy(int enemy) => new MothTarget(false, enemy);

        public bool Equals(MothTarget other) => IsFriend == other.IsFriend && Number == other.Number;
        public override bool Equals(object other) => other is MothTarget target && Equals(target);
        public override int GetHashCode() => HashCode.Combine(IsFriend, Number);
        public override string ToString() => $"{(IsFriend ? "friend" : "enemy")} {Number}";
    }

    /// <summary>A Porch Light that hangs in the air.</summary>
    public readonly struct HungLamp
    {
        public readonly int Player;
        public readonly float X, Y;
        /// <summary>By the Host's clock, since when it gathers.</summary>
        public readonly double Since;

        public HungLamp(int player, float x, float y, double since)
        {
            Player = player;
            X = x;
            Y = y;
            Since = since;
        }

        // A sum of broken numbers may be a hair short.
        public int MothsAt(double now) =>
            (int)Math.Max(0, Math.Min(PorchLight.MostMoths, Math.Floor((now - Since) / PorchLight.GathersEvery + 1e-6)));

        public LightSource Light => LightSource.Round(new Spot((int)Math.Floor(X), (int)Math.Floor(Y)), PorchLight.Shines);
    }

    /// <summary>The Porch Lights that hang, one for a player: the Host's list. They are in no file.</summary>
    public sealed class HungLamps
    {
        private readonly List<HungLamp> all = new List<HungLamp>();

        public IReadOnlyList<HungLamp> All => all;

        public HungLamp? Of(int player)
        {
            int there = all.FindIndex(one => one.Player == player);
            return there < 0 ? (HungLamp?)null : all[there];
        }

        internal void Hang(HungLamp lamp)
        {
            Remove(lamp.Player);
            all.Add(lamp);
        }

        /// <summary>It goes out, and its moths are lost. False if none hung.</summary>
        public bool Remove(int player) => all.RemoveAll(one => one.Player == player) > 0;

        /// <summary>The World closing.</summary>
        public void Clear() => all.Clear();
    }

    /// <summary>One moth on its way, as it is shown.</summary>
    public readonly struct FlyingMoth
    {
        /// <summary>The Host's number of it.</summary>
        public readonly int Id;
        public readonly float X, Y;

        public FlyingMoth(int id, float x, float y)
        {
            Id = id;
            X = x;
            Y = y;
        }
    }

    /// <summary>
    /// The moths of one lamp that was clicked off, one after the other on the way to the next light. The Host's.
    /// </summary>
    public sealed class MothRush
    {
        private const float Radius = 0.1f;
        // The longest piece of its way that a moth flies before it looks again.
        private const float Piece = 0.25f;
        // A way that was found is good for so long. The others come the same way a moment later, and one that can get no
        // nearer looks again only then.
        private const double WayLasts = 0.25;
        // One that flies straight on looks for a target this often on its way.
        private const float StraightPiece = 0.1f;

        private sealed class Moth
        {
            public double Leaves;
            public float X, Y;
            public MothTarget Target;
            public Spot? Next;
            public bool IsOver;
            // How far it has flown straight on.
            public float Flown;
        }

        private readonly Moth[] moths;
        // From this Spot to that one: the next Spot on the way, and until when that is good.
        private readonly Dictionary<(Spot From, Spot To), (Spot Next, double Until)> ways = new Dictionary<(Spot, Spot), (Spot, double)>();
        private readonly int firstId;
        // Where to, if they seek nobody.
        private readonly (float X, float Y)? straight;
        private double clock;

        public int Owner { get; }
        /// <summary>The newer a rush, the larger its number: that of its first moth.</summary>
        public int Number => firstId;
        /// <summary>How many Spots it has looked at to find its way: what it costs the Host.</summary>
        public int Looked { get; private set; }
        /// <summary>A Big Spark, which gives no Light.</summary>
        public bool IsBig { get; }
        /// <summary>What each of them does.</summary>
        public int Damage { get; }
        /// <summary>Its one Light has been given.</summary>
        internal bool HasGivenLight { get; set; }

        public MothRush(HungLamp lamp, int moths, MothTarget target, double now, int firstId = 0)
            : this(lamp.Player, lamp.X, lamp.Y, moths, target, now, firstId) => Damage = PorchLight.RushDamage;

        /// <summary>The Big Spark of this blow. target: null if there is nobody to fly to; then they fly on where it was aimed.</summary>
        public MothRush(Blow blow, MothTarget? target, double now, int firstId = 0)
            : this(blow.Player, blow.X, blow.Y, PorchLight.MostMoths, target ?? default, now, firstId)
        {
            IsBig = true;
            Damage = Weapon.PorchLight.Of(blow).Damage;
            if (target == null)
                straight = ShotPath.Way(blow.DirX, blow.DirY);
        }

        private MothRush(int owner, float x, float y, int moths, MothTarget target, double now, int firstId)
        {
            Owner = owner;
            this.firstId = firstId;
            clock = now;
            this.moths = new Moth[moths];
            for (int i = 0; i < moths; i++)
                this.moths[i] = new Moth { X = x, Y = y, Target = target, Leaves = now + i * PorchLight.RushApart };
        }

        public bool IsOver => Array.TrueForAll(moths, moth => moth.IsOver);

        /// <summary>Those that have left and have not arrived.</summary>
        public IEnumerable<FlyingMoth> Flying
        {
            get
            {
                for (int i = 0; i < moths.Length; i++)
                    if (!moths[i].IsOver && moths[i].Leaves <= clock)
                        yield return new FlyingMoth(firstId + i, moths[i].X, moths[i].Y);
            }
        }

        /// <summary>
        /// Goes on to the time now. enemies: all that can be hit now; it is asked again after each that arrives, for that
        /// one may have beaten it. friend: where this player is, null if they do not stand or are gone. arrives: this moth
        /// is there, and came from here.
        /// </summary>
        public void Step(World world, Func<IReadOnlyList<(int Enemy, Body Body)>> enemies, Func<int, Body?> friend,
            Action<MothTarget, float, float> arrives, double now)
        {
            double from = clock;
            clock = Math.Max(clock, now);
            IReadOnlyList<(int Enemy, Body Body)> there = enemies();
            foreach (Moth moth in moths)
            {
                if (moth.IsOver)
                    continue;
                if (straight is { } way)
                {
                    double flies = clock - Math.Max(from, moth.Leaves);
                    if (flies >= 0 && FlyOn(world, moth, way, there, (float)(flies * PorchLight.RushSpeed)) is int met)
                    {
                        arrives(MothTarget.Enemy(met), moth.X, moth.Y);
                        there = enemies();
                    }
                    continue;
                }
                Body? goal = moth.Target.IsFriend ? friend(moth.Target.Number) : PorchLight.Find(there, moth.Target.Number);
                if (goal == null)
                {
                    MothTarget? other = PorchLight.Nearest(world, moth.X, moth.Y, there);
                    if (other == null)
                    {
                        moth.IsOver = true;
                        continue;
                    }
                    moth.Target = other.Value;
                    moth.Next = null;
                    goal = PorchLight.Find(there, moth.Target.Number);
                }
                double ends = moth.Leaves + PorchLight.RushLasts;
                double time = Math.Min(clock, ends) - Math.Max(from, moth.Leaves);
                if (time >= 0 && Fly(world, moth, goal.Value, (float)(time * PorchLight.RushSpeed)))
                {
                    moth.IsOver = true;
                    arrives(moth.Target, moth.X, moth.Y);
                    there = enemies();
                }
                else if (clock >= ends)
                    moth.IsOver = true;
            }
        }

        // Straight on, to the first target it meets, a Block, or the end of its way. Whom it met.
        private int? FlyOn(World world, Moth moth, (float X, float Y) way, IReadOnlyList<(int Enemy, Body Body)> enemies, float far)
        {
            while (true)
            {
                foreach ((int enemy, Body body) in enemies)
                    if (body.Touches(moth.X, moth.Y, Radius))
                    {
                        moth.IsOver = true;
                        return enemy;
                    }
                float left = Weapon.PorchLight.Big.Power.Reach - moth.Flown, go = Math.Min(StraightPiece, Math.Min(far, left));
                // A sum of broken numbers may be a hair short.
                moth.IsOver |= left <= 1e-4f;
                if (moth.IsOver || go <= 0)
                    return null;
                float x = moth.X + way.X * go, y = moth.Y + way.Y * go;
                // What stands in a doorway before the Block is still met.
                if (CellCast.First(world, moth.X, moth.Y, x, y, Radius, platformsStop: false) is CellHit hit)
                {
                    moth.Flown = Weapon.PorchLight.Big.Power.Reach;
                    moth.X = hit.X;
                    moth.Y = hit.Y;
                    continue;
                }
                moth.Flown += go;
                far -= go;
                moth.X = x;
                moth.Y = y;
            }
        }

        // True if it arrives on this part of its way.
        private bool Fly(World world, Moth moth, Body goal, float way)
        {
            while (!goal.Touches(moth.X, moth.Y, Radius))
            {
                if (way <= 0)
                    return false;
                float toX = goal.X, toY = goal.Y;
                if (!IsFree(world, moth, goal))
                {
                    if (!(moth.Next is Spot next && HasRoom(world, next)))
                        moth.Next = next = NextTo(world, SpotAt(moth.X, moth.Y), goal);
                    toX = next.X + 0.5f;
                    toY = next.Y + 0.5f;
                }
                else
                    moth.Next = null;
                float across = toX - moth.X, up = toY - moth.Y, far = (float)Math.Sqrt(across * across + up * up);
                float go = Math.Min(Piece, way);
                way -= go;
                if (go >= far)
                {
                    moth.X = toX;
                    moth.Y = toY;
                    moth.Next = null;
                    // What is left of this piece it flies on from there.
                    way += far > 0 ? go - far : 0;
                }
                else
                {
                    moth.X += across / far * go;
                    moth.Y += up / far * go;
                }
            }
            return true;
        }

        private Spot NextTo(World world, Spot from, Body goal)
        {
            Spot to = SpotAt(goal.X, goal.Y);
            if (ways.TryGetValue((from, to), out (Spot Next, double Until) way) && clock < way.Until && HasRoom(world, way.Next))
                return way.Next;
            Spot next = FreeWay.Towards(from,
                spot =>
                {
                    Looked++;
                    return HasRoom(world, spot);
                },
                // Its own Spot is the end of the search.
                spot => spot == to ? 0 : (spot.X + 0.5f - goal.X) * (spot.X + 0.5f - goal.X) + (spot.Y + 0.5f - goal.Y) * (spot.Y + 0.5f - goal.Y), 0);
            ways[(from, to)] = (next, clock + WayLasts);
            return next;
        }

        private static Spot SpotAt(float x, float y) => new Spot((int)Math.Floor(x), (int)Math.Floor(y));

        private static bool IsFree(World world, Moth moth, Body goal) =>
            CellCast.First(world, moth.X, moth.Y, goal.X, goal.Y, Radius, platformsStop: false) == null;

        // It passes through Platforms.
        private static bool HasRoom(World world, Spot spot) =>
            world.Contains(spot) && (!world[spot].CarriesFeet || world[spot].Shape == BlockShape.Platform);
    }

    /// <summary>The moths that circle one friend, as everybody is told of them.</summary>
    public readonly struct MothSwarm : IEquatable<MothSwarm>
    {
        public readonly int Friend;
        public readonly int Moths;
        /// <summary>How many small thrown things they can still stop.</summary>
        public readonly int Stops;
        /// <summary>By the Host's clock, when they fly off.</summary>
        public readonly double Until;

        public MothSwarm(int friend, int moths, int stops, double until)
        {
            Friend = friend;
            Moths = moths;
            Stops = stops;
            Until = until;
        }

        public bool Equals(MothSwarm other) =>
            Friend == other.Friend && Moths == other.Moths && Stops == other.Stops && Until == other.Until;
        public override bool Equals(object other) => other is MothSwarm swarm && Equals(swarm);
        public override int GetHashCode() => HashCode.Combine(Friend, Moths, Stops, Until);
    }

    /// <summary>The moths that circle friends, one swarm for each: the Host's list.</summary>
    public sealed class MothSwarms
    {
        // The friend's own PC says what they stopped, and that news takes a while.
        private const double NewsTakes = 1;

        private sealed class Swarm
        {
            public int Friend, Rush, Arrived, Stopped;
            public double Until;
            public int Stops => Math.Min(PorchLight.MostStopped, Arrived) - Stopped;
        }

        private readonly List<Swarm> all = new List<Swarm>();

        /// <summary>Those that circle now. After the third stopped thing, or after their time, they are gone.</summary>
        public IEnumerable<MothSwarm> At(double now)
        {
            foreach (Swarm one in all)
                if (now < one.Until && one.Stops > 0)
                    yield return new MothSwarm(one.Friend, one.Arrived - one.Stopped, one.Stops, one.Until);
        }

        /// <summary>A moth of this rush is with this friend. The first of a newer rush sends the old ones off.</summary>
        public void Arrives(int friend, int rush, double now)
        {
            Swarm there = all.Find(one => one.Friend == friend);
            if (there == null || there.Rush < rush || there.Until <= now && there.Rush != rush)
            {
                all.Remove(there);
                all.Add(there = new Swarm { Friend = friend, Rush = rush, Until = now + PorchLight.CirclesFor });
            }
            if (there.Rush == rush)
                there.Arrived++;
        }

        /// <summary>They stopped something that would have hit this friend. False if they no longer can.</summary>
        public bool Stop(int friend, double now)
        {
            Swarm there = all.Find(one => one.Friend == friend && one.Stops > 0 && now < one.Until + NewsTakes);
            if (there == null)
                return false;
            there.Stopped++;
            return true;
        }

        /// <summary>This friend fell or left.</summary>
        internal void Remove(int friend) => all.RemoveAll(one => one.Friend == friend);

        internal void Clear() => all.Clear();
    }
}
