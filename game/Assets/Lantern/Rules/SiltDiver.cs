using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// The Silt Diver: it swims through loose ground and bursts up under a player. Its place is the left one of its two
    /// Spots. On firm ground it can neither move nor attack. docs/sandbox/mob-numbers.md has it in detail.
    ///
    /// Every Mob that digs does it so: give it as digger, or leave it out for the Silt Diver. A digger that shuns what is
    /// built (Mob.ShunsBuilt), as the Chimney Mole, is stopped by every placed Block. docs/sandbox/meadow-mobs.md.
    /// </summary>
    public static class SiltDiver
    {
        /// <summary>How wide its burst is. How high is Mob.AttackFar.</summary>
        public const float BurstWide = 2;

        /// <summary>From how far it hears digging.</summary>
        public const float DiggingHeard = 15;

        private static Mob Diver => Mob.Of(MobKind.SiltDiver);

        private static bool IsLoose(Block block) => block.IsSolid && Digging.GroundOf(block.Kind) == Ground.Loose;

        // Whether this one gets about in such a Block.
        private static bool DigsIn(Mob digger, Block block) =>
            (IsLoose(block) || digger.DigsSoil && block.Kind == BlockKind.MeadowSoil)
            && !(digger.ShunsBuilt && block.IsPlaced);

        // Whether nothing is there that keeps it from coming up.
        private static bool IsOpen(Mob digger, Block block) => !block.IsSolid && !(digger.ShunsBuilt && block.IsPlaced);

        /// <summary>Whether its whole body is in loose ground here.</summary>
        public static bool IsIn(World world, Spot at) => IsIn(world, Diver, at);

        public static bool IsIn(World world, Mob digger, Spot at)
        {
            for (int x = 0; x < digger.Columns; x++)
                if (!DigsIn(digger, world[new Spot(at.X + x, at.Y)]))
                    return false;
            return true;
        }

        /// <summary>Whether this Mob digs, and its whole body is in ground that it digs in: no weapon reaches it there.</summary>
        public static bool IsBuried(World world, MobState mob)
        {
            Mob digger = Mob.Of(mob.Kind);
            if (digger.Moves != MobMoves.Digs)
                return false;
            // Every Spot that its body is in, also between two places.
            float half = digger.Width / 2 - Body.Touch, tall = digger.Height / 2 - Body.Touch;
            int right = (int)Math.Floor(mob.X + half), top = (int)Math.Floor(mob.Y + tall);
            for (int x = (int)Math.Floor(mob.X - half); x <= right; x++)
                for (int y = (int)Math.Floor(mob.Y - tall); y <= top; y++)
                    if (!DigsIn(digger, world[new Spot(x, y)]))
                        return false;
            return true;
        }

        /// <summary>
        /// Where the chimney of a digger sticks out: the free Spot over the half of it with less ground on top, or null
        /// where none shows. Every PC finds it from its own Blocks and the Mob's place.
        /// </summary>
        public static Spot? Chimney(World world, Mob digger, Spot at)
        {
            if (digger.ChimneyUnder == 0 || !IsIn(world, digger, at))
                return null;
            Spot? tip = null;
            int least = digger.ChimneyUnder;
            for (int x = 0; x < digger.Columns; x++)
            {
                int on = 0;
                var spot = new Spot(at.X + x, at.Y + 1);
                while (on < least && DigsIn(digger, world[spot]))
                {
                    on++;
                    spot = new Spot(spot.X, spot.Y + 1);
                }
                if (on < least && IsOpen(digger, world[spot]))
                {
                    least = on;
                    tip = spot;
                }
            }
            return tip;
        }

        /// <summary>
        /// Where one that is dragged out by its chimney comes to: straight up, the first place with room for it. Where it
        /// is, if something firm or built is on the way.
        /// </summary>
        public static Spot ComesUpAt(World world, Mob digger, Spot at)
        {
            for (int y = at.Y + 1; y < world.Height; y++)
            {
                bool isFree = true;
                for (int x = 0; x < digger.Columns; x++)
                {
                    Block block = world[new Spot(at.X + x, y)];
                    if (IsOpen(digger, block))
                        continue;
                    if (!DigsIn(digger, block))
                        return at;
                    isFree = false;
                }
                if (isFree)
                    return new Spot(at.X, y);
            }
            return at;
        }

        /// <summary>
        /// Its next step through loose ground to the place nearest to (x, y): where it is when it goes nowhere.
        /// </summary>
        public static Spot SwimTowards(World world, Spot from, float x, float y) => SwimTowards(world, Diver, from, x, y);

        /// <summary>held: a thread is on its chimney, which keeps it from going where none shows.</summary>
        public static Spot SwimTowards(World world, Mob digger, Spot from, float x, float y, bool held = false) =>
            !IsIn(world, digger, from) ? from
            : FreeWay.Towards(from, to => IsIn(world, digger, to) && (!held || Chimney(world, digger, to) != null), to =>
            {
                Body there = digger.BodyAt(to);
                return (there.X - x) * (there.X - x) + (there.Y - y) * (there.Y - y);
            }, 0);

        /// <summary>
        /// Its next step: to the last digging it heard, else to the nearest player it sees. Sound goes before sight.
        /// </summary>
        public static Spot Swim(World world, Spot from, DigHearing ear, IReadOnlyList<SeenPlayer> players, bool inTheDark) =>
            Swim(world, Diver, from, ear, players, inTheDark);

        public static Spot Swim(World world, Mob digger, Spot from, DigHearing ear, IReadOnlyList<SeenPlayer> players,
            bool inTheDark, bool held = false)
        {
            if (ear.Following is Spot dug)
                return SwimTowards(world, digger, from, dug.X + 0.5f, dug.Y + 0.5f, held);
            Body body = digger.BodyAt(from);
            Body? nearest = null;
            float best = float.MaxValue;
            foreach (SeenPlayer player in players)
            {
                float x = player.Body.X - body.X, y = player.Body.Y - body.Y;
                if (x * x + y * y >= best || !Sees(world, digger, from, player, inTheDark))
                    continue;
                best = x * x + y * y;
                nearest = player.Body;
            }
            return nearest is Body them ? SwimTowards(world, digger, from, them.X, them.Y, held) : from;
        }

        /// <summary>
        /// It looks out from just above the ground over it that it digs in, along a free line. A column with something
        /// else on that ground is blind.
        /// </summary>
        public static bool Sees(World world, Spot at, SeenPlayer player, bool inTheDark) =>
            Sees(world, Diver, at, player, inTheDark);

        public static bool Sees(World world, Mob digger, Spot at, SeenPlayer player, bool inTheDark)
        {
            if (player.HasFallen)
                return false;
            for (int x = 0; x < digger.Columns; x++)
            {
                var eye = new Spot(at.X + x, at.Y + 1);
                while (DigsIn(digger, world[eye]))
                    eye = new Spot(eye.X, eye.Y + 1);
                // From inside something firm no line is free.
                if (player.VisibleFrom(eye.X + 0.5f, eye.Y + 0.5f)
                    && MobSight.Sees(world, eye.X + 0.5f, eye.Y + 0.5f, player.Body, digger.SightIn(inTheDark)))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Whether it may begin its warning here: in loose ground, free Spots above it, and the player near enough
        /// across and above, along a free line from over one of its Spots. Under the loose ground no line is free.
        /// </summary>
        public static bool BurstsAt(World world, Spot at, SeenPlayer player) => BurstsAt(world, Diver, at, player);

        public static bool BurstsAt(World world, Mob digger, Spot at, SeenPlayer player) =>
            !player.HasFallen && BurstsAt(world, digger, at, player.Body.X, player.Body.Y);

        /// <summary>The same for whatever has its middle there. Half of the burst is how far across that may be.</summary>
        public static bool BurstsAt(World world, Mob digger, Spot at, float x, float y)
        {
            float middle = at.X + digger.Columns / 2f, top = at.Y + 1;
            if (!HasRoomOver(world, digger, at) || Math.Abs(x - middle) > ((BurstShape)digger.Attack).Wide / 2f
                || y > top + digger.AttackFar)
                return false;
            for (int column = 0; column < digger.Columns; column++)
                if (MobSight.IsClear(world, at.X + column + 0.5f, top + 0.5f, x, y))
                    return true;
            return false;
        }

        /// <summary>Whether its whole body is in ground that it digs in, and all of it has room right above.</summary>
        public static bool HasRoomOver(World world, Mob digger, Spot at)
        {
            for (int x = 0; x < digger.Columns; x++)
                if (!IsOpen(digger, world[new Spot(at.X + x, at.Y + 1)]))
                    return false;
            return IsIn(world, digger, at);
        }
    }
}
