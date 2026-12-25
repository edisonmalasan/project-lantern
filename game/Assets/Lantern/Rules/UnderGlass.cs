using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// What everybody knows of a jar of Under Glass: docs/sandbox/weapons-by-step.md, "Under Glass, exactly". A small Mob
    /// that is caught in it does MobAct.InJar; on anything else it sits like a hat.
    /// </summary>
    public readonly struct JarState
    {
        /// <summary>The Mob, the boss or the body of his that it sits on.</summary>
        public readonly HitTarget On;
        /// <summary>Who threw it. While it sits, what they throw is a plain glass.</summary>
        public readonly int Player;
        /// <summary>After so many more hits it breaks. One less is a ring.</summary>
        public readonly int HitsLeft;
        /// <summary>By the Host's clock. If it is gone sooner, it broke at its last ring, or its Mob or its player is gone.</summary>
        public readonly double Until;

        internal JarState(HitTarget on, int player, int hitsLeft, double until)
        {
            On = on;
            Player = player;
            HitsLeft = hitsLeft;
            Until = until;
        }
    }

    /// <summary>The numbers of a jar that sits. Those of the throw are Weapon.UnderGlass.</summary>
    public static class UnderGlass
    {
        public const double Sits = 6;
        /// <summary>So long after a jar no other catches the same one.</summary>
        public const double Again = 6;
        public const int Rings = 5;
        public const int RingDamage = 4;
        public const float RingRound = 3;
        /// <summary>Whom it catches in the air sinks so fast, in Blocks a second.</summary>
        public const float Sinks = 20;
        /// <summary>A thread drags it so fast, until it is so near to who holds, and lets go when it is so far away.</summary>
        public const float DragSpeed = 6, DragNear = 2, DragFar = 10;
        /// <summary>What a dragged jar does to a Mob that it touches, and how often to the same one.</summary>
        public const int BumpDamage = 10;
        public const double BumpEvery = 1;
        // Up a step of so much, and so far at once: less than any Mob is wide.
        private const float Step = 1, DragPiece = 0.25f;

        /// <summary>
        /// Whether a ring from the one body reaches the other: so near, side to side, and nothing solid on the shortest way.
        /// </summary>
        internal static bool Reaches(World world, Body from, Body to)
        {
            (float fromX, float toX) = Nearest(from.X, from.Width, to.X, to.Width);
            (float fromY, float toY) = Nearest(from.Y, from.Height, to.Y, to.Height);
            float x = toX - fromX, y = toY - fromY;
            return x * x + y * y <= RingRound * RingRound && MobSight.IsClear(world, fromX, fromY, toX, toY);
        }

        // Of two pieces of a line, the ends that face each other; or twice the middle of what they share.
        private static (float From, float To) Nearest(float from, float size, float to, float toSize)
        {
            float low = Math.Max(from - size / 2, to - toSize / 2), high = Math.Min(from + size / 2, to + toSize / 2);
            return low <= high ? ((low + high) / 2, (low + high) / 2) : from < to ? (high, low) : (low, high);
        }

        /// <summary>
        /// Where its middle is after it was dragged so far to a side, along the ground: up a step of 1, and over an edge no
        /// further than until nothing carries it.
        /// </summary>
        internal static (float X, float Y) DragsTo(World world, WorldObjects objects, Body body, float by)
        {
            float x = body.X, y = body.Y;
            for (float left = Math.Abs(by); left > 0; left -= DragPiece)
            {
                if (SinksTo(world, new Body(x, y, body.Width, body.Height), 2 * Body.Touch) < y - Body.Touch)
                    break;
                float next = x + Math.Sign(by) * Math.Min(left, DragPiece);
                float up = Math.Max(0, InTheWay(world, objects, new Body(next, y, body.Width, body.Height)) - (y - body.Height / 2));
                // Room over its head before it goes to the side, and there.
                if (up > Step + Body.Touch || up > 0 && (InTheWay(world, objects, new Body(x, y + up, body.Width, body.Height)) > float.NegativeInfinity
                    || InTheWay(world, objects, new Body(next, y + up, body.Width, body.Height)) > float.NegativeInfinity))
                    break;
                x = next;
                y += up;
            }
            return (x, y);
        }

        // How high the highest solid thing goes that this body is in; without end below if it is in none.
        private static float InTheWay(World world, WorldObjects objects, Body body)
        {
            float feet = body.Y - body.Height / 2, highest = float.NegativeInfinity;
            for (int x = (int)Math.Floor(body.X - body.Width / 2 + Body.Touch); x < body.X + body.Width / 2 - Body.Touch; x++)
                for (int y = (int)Math.Floor(feet + Body.Touch); y < body.Y + body.Height / 2 - Body.Touch; y++)
                {
                    var spot = new Spot(x, y);
                    bool isDoor = objects.IsShutDoor(spot);
                    if (!isDoor && !world[spot].IsSolid)
                        continue;
                    float top = y + (!isDoor && world[spot].Shape == BlockShape.Half ? 0.5f : 1f);
                    if (top > feet + Body.Touch)
                        highest = Math.Max(highest, top);
                }
            return highest;
        }

        /// <summary>How high its middle is after it has sunk so far, or less far if something carries it.</summary>
        internal static float SinksTo(World world, Body body, float by)
        {
            float feet = body.Y - body.Height / 2, to = feet - by, floor = to;
            for (int x = (int)Math.Floor(body.X - body.Width / 2 + Body.Touch); x < body.X + body.Width / 2 - Body.Touch; x++)
                for (int y = (int)Math.Floor(to) - 1; y <= (int)Math.Floor(feet); y++)
                {
                    Block block = world[new Spot(x, y)];
                    float top = y + (block.Shape == BlockShape.Half ? 0.5f : 1f);
                    if (block.CarriesFeet && top <= feet + Body.Touch)
                        floor = Math.Max(floor, top);
                }
            return floor + body.Height / 2;
        }
    }

    /// <summary>One jar on the Host.</summary>
    internal sealed class GlassJar
    {
        public HitTarget On;
        public int Player, HitsLeft = UnderGlass.Rings;
        public double Until;
        /// <summary>How the Host keeps a caught Mob; null for a hat.</summary>
        public MobState? Caught;
        /// <summary>Whose thread drags it: the first that took hold.</summary>
        public int? Dragger;
        /// <summary>When it last ran into each Mob.</summary>
        public readonly Dictionary<int, double> Bumped = new Dictionary<int, double>();
        /// <summary>Its player is gone.</summary>
        public bool IsNobodys;

        public JarState State => new JarState(On, Player, HitsLeft, Until);
    }

    /// <summary>The jars that sit, on the Host: one on each target, and one of each player.</summary>
    internal sealed class GlassJars
    {
        private readonly List<GlassJar> all = new List<GlassJar>();
        // When the last jar on each was over.
        private readonly Dictionary<HitTarget, double> over = new Dictionary<HitTarget, double>();

        public IReadOnlyList<GlassJar> All => all;

        public GlassJar On(HitTarget body) => all.Find(jar => jar.On.Equals(body));

        /// <summary>Whether what this player throws now is more than a plain glass.</summary>
        public bool MayLand(HitTarget body, int player, double now) =>
            On(body) == null && !all.Exists(jar => jar.Player == player)
            && !(over.TryGetValue(body, out double last) && now < last + UnderGlass.Again);

        public void Lands(HitTarget body, int player, MobState? caught, double now) =>
            all.Add(new GlassJar { On = body, Player = player, Until = now + UnderGlass.Sits, Caught = caught });

        /// <summary>A hit on this one: the jar that rings, with one hit less, or null.</summary>
        public GlassJar Ring(HitTarget body, double now)
        {
            GlassJar jar = On(body);
            // The fifth hit may cause another hit before the Host finishes that ring.
            if (jar == null || jar.HitsLeft == 0 || IsOver(jar, now))
                return null;
            jar.HitsLeft--;
            return jar;
        }

        public static bool IsOver(GlassJar jar, double now) => jar.IsNobodys || now >= jar.Until;

        /// <summary>False if it was gone already.</summary>
        public bool Breaks(GlassJar jar, double now)
        {
            if (!all.Remove(jar))
                return false;
            foreach (HitTarget old in over.Where(one => now >= one.Value + UnderGlass.Again).Select(one => one.Key).ToList())
                over.Remove(old);
            over[jar.On] = now;
            return true;
        }

        /// <summary>This player has left, or starts again.</summary>
        public void Forget(int player)
        {
            foreach (GlassJar jar in all)
                jar.IsNobodys |= jar.Player == player;
        }

        /// <summary>That Mob or body is gone. Whoever gets its number never had one.</summary>
        public void Gone(HitTarget body)
        {
            all.RemoveAll(jar => jar.On.Equals(body));
            over.Remove(body);
        }
    }
}
