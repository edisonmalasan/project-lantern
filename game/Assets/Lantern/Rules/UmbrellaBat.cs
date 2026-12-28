using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public enum BatPhase
    {
        Hangs,
        /// <summary>Somebody is under it. It falls where it is, whatever they do.</summary>
        Warns,
        Falls,
        /// <summary>In the ground, shut: a hook and a step.</summary>
        Sticks,
        /// <summary>Open, to a ceiling that it has found.</summary>
        Flies,
        /// <summary>Open, to and fro: there is no ceiling for it.</summary>
        Seeks
    }

    /// <summary>
    /// The Umbrella Bat, one for each, the Host's: it hangs as an icicle, falls on whoever is under it, sticks, and flies up
    /// again. It moves itself. docs/sandbox/first-lands-mobs.md has it in detail.
    /// </summary>
    public sealed class UmbrellaBat
    {
        /// <summary>From the underside of its ceiling to the first thing under it that carries feet, both of them included.</summary>
        public const int LowestCeiling = 4, HighestCeiling = 14;
        /// <summary>How far it looks for a ceiling.</summary>
        public const float Finds = 12;
        /// <summary>Without one it flies so high over where it opened, and so far to each side.</summary>
        public const int SeeksOver = 4, SeeksAside = 4;
        /// <summary>
        /// Those that come together hang so many columns from the first at the most, so much higher or lower, and so many
        /// from each other at the least: open, one is 1.6 wide.
        /// </summary>
        public const int GroupAside = 5, GroupOver = 2, Apart = 2;

        private static Mob Its => Mob.Of(MobKind.UmbrellaBat);
        private static Mob Open => Its.Open;

        // Where it hangs, or will.
        private Spot perch;
        private Plunge plunge;
        private double since;
        // The place that it was at last, of its open body, and the one that it flies to.
        private Spot at, to;
        // From where it looked for its ceiling: a way round something must not look too far off from the middle of it.
        private Spot looked;
        // Where it opened, and which way it goes to and fro.
        private Spot opened;
        private int aside = 1;
        // Since the last Passes, while it sought.
        private bool isHit;
        // At the last Passes.
        private bool wasStuck;

        /// <summary>It hangs there: the lower one of its two Spots, as CanHang says.</summary>
        public UmbrellaBat(Spot at)
        {
            perch = at;
            Body = HangsAt(at);
        }

        public Body Body { get; private set; }
        public BatPhase Phase { get; private set; }
        /// <summary>Its fall hurts: only after the whole of its warning.</summary>
        public bool Hurts { get; private set; }
        // Only on the step it opened under its own power. Losing the floor is a different ending.
        internal bool OpenedNaturally { get; private set; }

        /// <summary>What everybody sees of it.</summary>
        public MobAct Act => Phase switch
        {
            BatPhase.Hangs => MobAct.Goes,
            BatPhase.Warns => MobAct.Warns,
            BatPhase.Falls => Hurts ? MobAct.Strikes : MobAct.Drops,
            BatPhase.Sticks => MobAct.Rests,
            _ => MobAct.Flies
        };

        // ---- For everybody

        /// <summary>
        /// Its fall, for every PC: out of the state in which it Strikes. Each asks TryHit for its own player.
        /// </summary>
        public static Plunge FallOf(MobState it) => new Plunge((FallShape)Its.Attack, new Body(it.FromX, it.FromY, Its.Width, Its.Height));

        /// <summary>
        /// Whether somebody with this body stands on it. While it sticks its top works as a Platform does: from above it holds
        /// them, and else they go through it.
        /// </summary>
        public static bool Carries(MobState it, Body stands) => it.Kind == MobKind.UmbrellaBat && it.Act == MobAct.Rests
            && Math.Abs(stands.X - it.X) < (Its.Width + stands.Width) / 2
            && Math.Abs(JellyCushion.FeetOf(stands) - (it.Y + Its.Height / 2)) <= 2 * Body.Touch;

        /// <summary>Where a thread takes hold of it while it sticks.</summary>
        public static (float X, float Y) HookOf(MobState it) => (it.X, it.Y + Its.Height / 2);

        // ---- The Host's

        /// <summary>Whether it can hang here.</summary>
        public static bool CanHang(World world, Spot at)
        {
            if (!IsHeld(world, at))
                return false;
            // Whatever is in its own two Spots is too near as well.
            int ceiling = at.Y + Its.Rows;
            for (int high = 0; high <= HighestCeiling; high++)
                if (world[new Spot(at.X, ceiling - high - 1)].CarriesFeet)
                    return high >= LowestCeiling;
            return false;
        }

        /// <summary>Its body there: right under the ceiling.</summary>
        public static Body HangsAt(Spot at) => new Body(at.X + 0.5f, at.Y + Its.Rows - Its.Height / 2, Its.Width, Its.Height);

        /// <summary>
        /// They hang two or three together. One comes at this Spot, as MobSpawning.MayAppear said: the Spots of those that come
        /// with it, none if there is no room for more. mobs and lamps as there, without the one at this Spot. pick gives a whole
        /// number from 0 to under the one it is told, as Random.Next does.
        /// </summary>
        public static IReadOnlyList<Spot> ComeWith(World world, Spot at, IReadOnlyList<PlayerThere> players, IEnumerable<Body> mobs,
            IReadOnlyCollection<Spot> lamps, Func<int, int> pick)
        {
            var there = new List<Body>(mobs) { HangsAt(at) };
            var with = new List<Spot>();
            for (int left = 1 + pick(2); left > 0; left--)
            {
                List<Spot> free = SpotsBeside(at).Where(spot => with.All(other => Math.Abs(other.X - spot.X) >= Apart)
                    && MobSpawning.MayAppear(world, Its, spot, players, there, lamps)).ToList();
                if (free.Count == 0)
                    break;
                Spot next = free[pick(free.Count)];
                with.Add(next);
                there.Add(HangsAt(next));
            }
            return with;
        }

        // The ceiling need not be level.
        private static IEnumerable<Spot> SpotsBeside(Spot at)
        {
            for (int x = at.X - GroupAside; x <= at.X + GroupAside; x++)
                for (int y = at.Y - GroupOver; y <= at.Y + GroupOver; y++)
                    if (Math.Abs(x - at.X) >= Apart)
                        yield return new Spot(x, y);
        }

        private static bool IsHeld(World world, Spot at)
        {
            Block ceiling = world[new Spot(at.X, at.Y + Its.Rows)];
            return ceiling.IsSolid && (ceiling.Kind == BlockKind.Stone || ceiling.Kind == BlockKind.HardStone || ceiling.Kind == BlockKind.Ice);
        }

        /// <summary>
        /// Call it in every step. It has no use for a step longer than a tenth of a second. isStuck: MobState.IsStuck. Then it
        /// stays where it flew, and no hit makes it fall, nor later.
        /// </summary>
        public void Passes(World world, double seconds, IEnumerable<SeenPlayer> players, bool isStuck = false, float travelFactor = 1)
        {
            // A hit between its last step held and its first free one was still while it was held.
            OpenedNaturally = false;
            bool falls = isHit && !wasStuck;
            isHit = false;
            wasStuck = isStuck;
            if (isStuck)
                return;
            if (falls)
                ShutsAndFalls();
            since += seconds;
            switch (Phase)
            {
                case BatPhase.Hangs:
                case BatPhase.Warns:
                    if (!IsHeld(world, perch))
                        Fall(hurts: false);
                    else if (Phase == BatPhase.Hangs && players.Any(one => SetsItOff(world, one)))
                        Begin(BatPhase.Warns);
                    // A hair, so that thirty steps of 0.02 are 0.6.
                    else if (Phase == BatPhase.Warns && since >= Its.Warning - 1e-6)
                        Fall(hurts: true);
                    break;
                case BatPhase.Falls:
                    plunge.Passes(world, seconds);
                    Body = plunge.Body;
                    if (plunge.IsOver)
                        Begin(BatPhase.Sticks);
                    break;
                case BatPhase.Sticks:
                    bool isLoose = Plunge.LandsAt(world, Body, JellyCushion.FeetOf(Body) - Body.Touch) == null;
                    if ((isLoose || since >= Its.Rest - 1e-6) && RoomToOpen(world) is Spot room)
                    {
                        OpenedNaturally = !isLoose;
                        Opens(world, room);
                    }
                    else if (isLoose)
                        Fall(hurts: false);
                    break;
                default:
                    Flies(world, Open.Speed * travelFactor * (float)seconds);
                    break;
            }
        }

        /// <summary>
        /// Somebody hit it, and it is not beaten. While it seeks it shuts and falls with the next Passes, and hurts nobody: not
        /// before, for the same hit may have held it.
        /// </summary>
        public void Struck() => isHit |= Phase == BatPhase.Seeks;

        private void ShutsAndFalls()
        {
            // Its point is where the rim of its open body was.
            Body = new Body(Body.X, JellyCushion.FeetOf(Body) + Its.Height / 2, Its.Width, Its.Height);
            Fall(hurts: false);
        }

        /// <summary>How it is to be shown now. Set that after every Passes.</summary>
        public MobState Shown(MobState mob, double now)
        {
            MobState there = mob.At(Body.X, Body.Y, mob.FacesRight);
            return there.Act == Act ? there : there.Doing(Act, now, Body.X, Body.Y);
        }

        private bool SetsItOff(World world, SeenPlayer player) => player.VisibleFrom(Body.X, Body.Y)
            && MobSpawning.IsOnScreen(world, player.Body, Body)
            && Plunge.MayBegin(world, (FallShape)Its.Attack, Body, player.Body);

        private void Begin(BatPhase phase)
        {
            Phase = phase;
            since = 0;
        }

        private void Fall(bool hurts)
        {
            Hurts = hurts;
            plunge = new Plunge((FallShape)Its.Attack, Body);
            Begin(BatPhase.Falls);
        }

        // ---- Open

        private static bool Fits(World world, Spot at) => MobWalking.HasRoom(world, Open, at);

        // Of the two places that it is in, the nearer one that has room.
        private Spot? RoomToOpen(World world)
        {
            int column = (int)Math.Floor(Body.X), row = (int)Math.Floor(JellyCushion.FeetOf(Body) + Body.Touch);
            foreach (Spot place in new[] { new Spot(column - 1, row), new Spot(column, row) }.OrderBy(one => Math.Abs(Open.BodyAt(one).X - Body.X)))
                if (Fits(world, place))
                    return place;
            return null;
        }

        private void Opens(World world, Spot room)
        {
            Body = new Body(Body.X, JellyCushion.FeetOf(Body) + Open.Height / 2, Open.Width, Open.Height);
            at = to = opened = room;
            Begin(BatPhase.Seeks);
            Next(world);
        }

        private void Flies(World world, float far)
        {
            // Twice at the most in a step of a usual length: the end of one way, and the beginning of the next.
            for (int i = 0; i < 4 && far > 0; i++)
            {
                (float x, float y) = Goal();
                float across = x - Body.X, up = y - Body.Y, left = (float)Math.Sqrt(across * across + up * up);
                if (left > far)
                {
                    Body = new Body(Body.X + across / left * far, Body.Y + up / left * far, Body.Width, Body.Height);
                    return;
                }
                Body = new Body(x, y, Body.Width, Body.Height);
                far -= left;
                if (at == to && Phase == BatPhase.Flies && CanHang(world, perch))
                {
                    Body = HangsAt(perch);
                    Begin(BatPhase.Hangs);
                    return;
                }
                at = to;
                Next(world);
                if (to == at && Phase == BatPhase.Seeks)
                    return;
            }
        }

        // The middle of the place that it flies to; for the last bit, right under its ceiling.
        private (float X, float Y) Goal()
        {
            Body there = Open.BodyAt(to);
            return at == to && Phase == BatPhase.Flies ? (perch.X + 0.5f, there.Y) : (there.X, there.Y);
        }

        private void Next(World world)
        {
            if (Phase == BatPhase.Seeks)
                looked = at;
            if (!FindsAWayUp(world))
            {
                // Its ceiling is gone, or the way there: it looks again from here.
                looked = at;
                if (!FindsAWayUp(world))
                {
                    Phase = BatPhase.Seeks;
                    to = ToAndFro(world);
                }
            }
        }

        private bool FindsAWayUp(World world)
        {
            if (PerchOver(world, at) is Spot here)
                (perch, to) = (here, at);
            else
            {
                Spot next = FreeWay.Towards(at, place => Fits(world, place) && IsNear(place), place => PerchOver(world, place) == null ? 1 : 0, 0);
                if (next == at)
                    return false;
                to = next;
            }
            Phase = BatPhase.Flies;
            return true;
        }

        private bool IsNear(Spot place) =>
            (place.X - looked.X) * (place.X - looked.X) + (place.Y - looked.Y) * (place.Y - looked.Y) <= Finds * Finds;

        // Where it can hang over this place of its open body: where it hung before, if that is one of the two.
        private Spot? PerchOver(World world, Spot place)
        {
            if (perch.Y == place.Y + Open.Rows - Its.Rows && perch.X >= place.X && perch.X < place.X + Open.Columns && CanHang(world, perch))
                return perch;
            for (int column = place.X; column < place.X + Open.Columns; column++)
            {
                var spot = new Spot(column, place.Y + Open.Rows - Its.Rows);
                if (CanHang(world, spot))
                    return spot;
            }
            return null;
        }

        // Its next place while it seeks. Where it is, if there is no room at all.
        private Spot ToAndFro(World world)
        {
            int up = Math.Sign(opened.Y + SeeksOver - at.Y);
            if (up != 0 && Fits(world, new Spot(at.X, at.Y + up)))
                return new Spot(at.X, at.Y + up);
            for (int i = 0; i < 2; i++)
            {
                var next = new Spot(at.X + aside, at.Y);
                if (Math.Abs(next.X - opened.X) <= SeeksAside && Fits(world, next))
                    return next;
                aside = -aside;
            }
            return at;
        }
    }
}
