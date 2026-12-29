using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>What it is like where a player is, as far as the number of Mobs goes. The caller says which.</summary>
    public enum MobPlace
    {
        LitSurface,
        /// <summary>The surface in the Dim, or underground.</summary>
        DimOrUnderground,
        /// <summary>Deep down, or in a World Event.</summary>
        Deep
    }

    /// <summary>What the rules of appearing need to know of one player.</summary>
    public readonly struct PlayerThere
    {
        public readonly Body Body;
        public readonly MobPlace Place;
        /// <summary>As their StillWatch says.</summary>
        public readonly bool HasStoodStill;
        /// <summary>
        /// How far the dark has come to a player on the surface: WorldClock.Dimness. Underground it is always 1.
        /// </summary>
        public readonly float Dimness;

        public PlayerThere(Body body, MobPlace place, bool hasStoodStill = false, float dimness = 1)
        {
            Body = body;
            Place = place;
            HasStoodStill = hasStoodStill;
            Dimness = dimness;
        }
    }

    /// <summary>
    /// Where a Mob may appear and how many there may be: docs/sandbox/mobs.md, section 1, and mob-numbers.md. The Host
    /// asks; SpawnClock says when to try, and which Spot to try is its own matter.
    /// </summary>
    public static class MobSpawning
    {
        /// <summary>What one player sees, in Blocks, and how far off it a Mob appears at the least.</summary>
        public const float ScreenWidth = 25, ScreenHeight = 14, SpareRound = 3;

        /// <summary>No Mob appears this near a lit lamp, or nearer.</summary>
        public const float LampsKeepOff = 12;

        /// <summary>
        /// How far is near a player, across and up or down, from middle to middle: for counting Mobs and friends.
        /// </summary>
        public const float NearAcross = 32, NearUp = 20;

        /// <summary>A new Mob is no further off than this from at least one player: less than near, so it is met.</summary>
        public const float AppearAcross = 24, AppearUp = 14;

        public const int EachFriendAdds = 2, MostOnOneScreen = 12;

        // When the surface in the Dim has room for a fourth and a fifth Mob, in WorldClock.Dimness.
        private const float FourthFrom = 1f / 3, FifthFrom = 2f / 3;

        /// <summary>
        /// How many Mobs there may be near one player with this many friends near by. On the surface they come little by
        /// little as the Dim falls (mob-numbers.md, "As the Dim falls"): dimness is WorldClock.Dimness there.
        /// </summary>
        public static int MostNear(MobPlace place, int friends, float dimness = 1) => Math.Min(MostOnOneScreen, friends * EachFriendAdds + place switch
        {
            MobPlace.LitSurface => 3,
            MobPlace.DimOrUnderground => dimness >= FifthFrom ? 5 : dimness >= FourthFrom ? 4 : 3,
            MobPlace.Deep => 7,
            _ => throw new ArgumentOutOfRangeException(nameof(place), place, "There is no such place.")
        });

        public static bool IsNear(Body player, Body other) => IsWithin(NearAcross, NearUp, player, other);

        /// <summary>
        /// Whether any of a body is on this player's screen, or within spare Blocks of it. The screen is round the
        /// player and, as the camera does, is moved inside the World at its edges.
        /// </summary>
        public static bool IsOnScreen(World world, Body player, Body body, float spare = 0) =>
            Math.Abs(body.X - Middle(player.X, ScreenWidth, world.Width)) < ScreenWidth / 2 + spare + body.Width / 2
            && Math.Abs(body.Y - Middle(player.Y, ScreenHeight, world.Height)) < ScreenHeight / 2 + spare + body.Height / 2;

        /// <summary>
        /// Whether a new Mob may appear at this Spot: as MayComeAt says, and where its way of getting about has room for
        /// it: a Mob that walks or hops on ground, one that flies too, for it waits there; the Silt Diver in loose ground, the Moth Lamp in the air, a climber on any surface, and an Umbrella Bat under its ceiling. A Downpipe does not come
        /// at a Spot but by a mouth. Whether that Spot may have a Mob of the dark is Mob.MayComeIn's matter.
        /// </summary>
        public static bool MayAppear(World world, Mob mob, Spot at, IReadOnlyList<PlayerThere> players,
            IEnumerable<Body> mobs, IEnumerable<Spot> lamps, IEnumerable<Body> alike = null) =>
            MayAppear(world, mob, at, players, _ => mobs, lamps, alike);

        /// <summary>Use WorldHost.ForSpawn when one encounter has several bodies.</summary>
        public static bool MayAppear(World world, Mob mob, Spot at, IReadOnlyList<PlayerThere> players,
            Func<Body, IEnumerable<Body>> mobs, IEnumerable<Spot> lamps, IEnumerable<Body> alike = null) =>
            HasRoomForItsKind(mob, BodyAt(mob, at), players, alike)
            && mob.Moves switch
            {
                MobMoves.Walks or MobMoves.Hops or MobMoves.Flies => MobWalking.CanStand(world, mob, at),
                MobMoves.Digs => SiltDiver.IsIn(world, mob, at),
                MobMoves.Floats => MobFloating.HasRoom(world, mob, at),
                MobMoves.Climbs => MobClimbing.CanHold(world, mob, at),
                MobMoves.Hangs => UmbrellaBat.CanHang(world, at),
                _ => false
            }
            && MayComeAt(world, BodyAt(mob, at), players, mobs, lamps);

        private static Body BodyAt(Mob mob, Spot at) => mob.Moves == MobMoves.Hangs ? UmbrellaBat.HangsAt(at) : mob.BodyAt(at);

        // A Mob with such a rule (Mob.MostNearOne): alike are the bodies of the others of its kind that are about.
        private static bool HasRoomForItsKind(Mob mob, Body body, IReadOnlyList<PlayerThere> players, IEnumerable<Body> alike)
        {
            if (mob.MostNearOne == 0)
                return true;
            if (alike == null)
                throw new ArgumentNullException(nameof(alike), $"No more than {mob.MostNearOne} of this one come near a player.");
            Body[] others = alike.ToArray();
            foreach (PlayerThere player in players)
                if (IsNear(player.Body, body) && others.Count(other => IsNear(player.Body, other)) >= mob.MostNearOne)
                    return false;
            return true;
        }

        /// <summary>Whether a Downpipe may come into the pipes by this mouth: as MayComeAt says, and the mouth is not shut.</summary>
        public static bool MayAppear(World world, PipeMouth mouth, IReadOnlyList<PlayerThere> players,
            IEnumerable<Body> mobs, IEnumerable<Spot> lamps) =>
            !PipeMouths.IsShut(world, mouth)
            && MayComeAt(world, Mob.Of(MobKind.Downpipe).BodyAt(mouth.At), players, mobs, lamps);

        /// <summary>
        /// Whether, as far as players, lamps, other Mobs and built back walls go, a new one may appear with this body. mobs are all
        /// that are there already, and lamps those that are lit.
        /// </summary>
        public static bool MayComeAt(World world, Body mob, IReadOnlyList<PlayerThere> players, IEnumerable<Body> mobs,
            IEnumerable<Spot> lamps) => MayComeAt(world, mob, players, _ => mobs, lamps);

        public static bool MayComeAt(World world, Body mob, IReadOnlyList<PlayerThere> players,
            Func<Body, IEnumerable<Body>> mobs, IEnumerable<Spot> lamps)
        {
            bool isMet = false;
            foreach (PlayerThere player in players)
            {
                if (IsOnScreen(world, player.Body, mob, SpareRound))
                    return false;
                isMet |= Meets(player, mob);
            }
            if (!isMet)
                return false;
            foreach (Spot lamp in lamps)
                if (mob.IsWithin(LampsKeepOff, lamp.X + 0.5f, lamp.Y + 0.5f))
                    return false;
            // Everybody it would be near must have room for one more.
            for (int i = 0; i < players.Count; i++)
                if (IsNear(players[i].Body, mob) && !HasRoom(i, players, mobs(players[i].Body)))
                    return false;
            return !IsBeforeABuiltWall(world, mob);
        }

        /// <summary>Whether this player themself is active, and near enough to meet a new Mob with this body.</summary>
        public static bool Meets(PlayerThere player, Body mob) =>
            !player.HasStoodStill && IsWithin(AppearAcross, AppearUp, player.Body, mob);

        // One Spot of it is enough. Which kind, and whether the room is finished or lit, does not matter.
        private static bool IsBeforeABuiltWall(World world, Body mob)
        {
            for (int y = Cell(mob.Y - mob.Height / 2 + Body.Touch); y <= Cell(mob.Y + mob.Height / 2 - Body.Touch); y++)
                for (int x = Cell(mob.X - mob.Width / 2 + Body.Touch); x <= Cell(mob.X + mob.Width / 2 - Body.Touch); x++)
                    if (WallType.Of(world[new Spot(x, y)].Wall).IsBuilt)
                        return true;
            return false;
        }

        private static int Cell(float place) => (int)Math.Floor(place);

        /// <summary>Whether there may be one Mob more near this player.</summary>
        public static bool HasRoom(int player, IReadOnlyList<PlayerThere> players, IEnumerable<Body> mobs)
        {
            Body body = players[player].Body;
            int friends = 0;
            for (int i = 0; i < players.Count; i++)
                if (i != player && IsNear(body, players[i].Body))
                    friends++;
            int near = 0;
            foreach (Body mob in mobs)
                if (IsNear(body, mob))
                    near++;
            return near < MostNear(players[player].Place, friends, players[player].Dimness);
        }

        private static bool IsWithin(float across, float up, Body player, Body other) =>
            Math.Abs(other.X - player.X) <= across && Math.Abs(other.Y - player.Y) <= up;

        // In a World smaller than the screen this covers all of it.
        private static float Middle(float player, float screen, int world) =>
            Math.Max(screen / 2, Math.Min(player, world - screen / 2));
    }
}
