using System;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    /// <summary>Where a letter with a door is, or how it ended. The numbers are sent: never change one.</summary>
    public enum LetterPlace : byte
    {
        /// <summary>On the ground, for whoever takes it.</summary>
        Lies = 0,
        Carried = 1,
        /// <summary>It is over: its carrier brought it to its door.</summary>
        HandedIn = 2,
        /// <summary>It is over: he has it back, or nobody has.</summary>
        Lost = 3
    }

    /// <summary>
    /// A letter of the Lost Postman that somebody may carry to its door. It is no Item and the door is no object: both are
    /// never saved (docs/sandbox/ticket-postman.md, section 3).
    /// </summary>
    public readonly struct LostLetter
    {
        /// <summary>So many Blocks from the letter is its door, from middle to middle, and so large.</summary>
        public const int DoorFrom = 12, DoorTo = 20, DoorWide = 2, DoorHigh = 3;

        /// <summary>How long it lies there, and how long it may be carried, in seconds.</summary>
        public const double LiesFor = 20, CarriedFor = 45;

        /// <summary>One takes it from no further away than this.</summary>
        public const float TakeReach = 2;

        /// <summary>He loses no more of them than this.</summary>
        public const int AtMost = 3;

        /// <summary>The number of the Mob who lost it. He may be gone.</summary>
        public readonly int Mob;
        public readonly LetterPlace Is;
        /// <summary>Where it lies, or lay when it was taken.</summary>
        public readonly Spot At;
        /// <summary>Who carries it or handed it in. Else 0.</summary>
        public readonly int Carrier;
        /// <summary>The lower left Spot of its door.</summary>
        public readonly Spot Door;
        /// <summary>By the Host's clock.</summary>
        public readonly double Until;

        public bool IsOver => Is == LetterPlace.HandedIn || Is == LetterPlace.Lost;

        /// <summary>Whoever carries it only has to be in here.</summary>
        public Body DoorRoom => RoomOf(Door);

        internal static Body RoomOf(Spot door) => new Body(door.X + DoorWide / 2f, door.Y + DoorHigh / 2f, DoorWide, DoorHigh);

        internal LostLetter(int mob, LetterPlace place, Spot at, int carrier, Spot door, double until)
        {
            Mob = mob;
            Is = place;
            At = at;
            Carrier = carrier;
            Door = door;
            Until = until;
        }

        internal bool IsInReach(Body player, float slack = 0) => player.IsWithin(TakeReach + slack, At.X + 0.5f, At.Y + 0.5f);

        internal void Write(BinaryWriter writer)
        {
            writer.Write(Mob);
            writer.Write((byte)Is);
            Messages.Write(writer, At);
            writer.Write(Carrier);
            Messages.Write(writer, Door);
            writer.Write(Until);
        }

        internal static LostLetter Read(BinaryReader reader) => new LostLetter(reader.ReadInt32(),
            (LetterPlace)Messages.ReadUpTo(reader, (int)LetterPlace.Lost), Messages.ReadSpot(reader), reader.ReadInt32(),
            Messages.ReadSpot(reader), Messages.ReadTime(reader));

        // ---- Where letter and door are

        /// <summary>The ground right under this point, where he himself could stand; null if there is none.</summary>
        public static Spot? GroundUnder(World world, float x, float y)
        {
            if (world != null)
                return null;
            var at = new Spot((int)Math.Floor(x), (int)Math.Floor(y));
            if (!world.Contains(at) || world[at].IsSolid)
                return null;
            while (at.Y > 0 && !world[new Spot(at.X, at.Y - 1)].CarriesFeet)
                at = new Spot(at.X, at.Y - 1);
            return at.Y > 0 && MobWalking.CanStand(world, Rules.Mob.Of(MobKind.LostPostman), at) ? at : (Spot?)null;
        }

        /// <summary>
        /// The door for a letter that lies there: one by chance of all places far enough away and not too far that he could
        /// walk to from the letter. Null if there is none. keptFree: the stall's plot, if there is one.
        /// </summary>
        public static Spot? PlaceDoor(World world, WorldObjects objects, Area? keptFree, Spot letter, Rolls rolls)
        {
            if (world != null)
                return null;
            HashSet<Spot> walks = MobWalking.PlacesFrom(world, Rules.Mob.Of(MobKind.LostPostman), letter);
            var doors = new List<Spot>();
            foreach (Spot at in walks)
                if (walks.Contains(new Spot(at.X + 1, at.Y)) && IsFarEnough(letter, at) && DoorStands(world, objects, at)
                    && !(keptFree is Area plot && IsIn(plot, at)))
                    doors.Add(at);
            // A set has no order that is the same everywhere.
            doors.Sort((a, b) => a.X != b.X ? a.X.CompareTo(b.X) : a.Y.CompareTo(b.Y));
            return doors.Count == 0 ? (Spot?)null : doors[rolls.Pick(doors.Count)];
        }

        /// <summary>Whether its ground is firm and flat, and nothing is built or put where it stands.</summary>
        public static bool DoorStands(World world, WorldObjects objects, Spot door)
        {
            for (int x = door.X; x < door.X + DoorWide; x++)
            {
                var under = new Spot(x, door.Y - 1);
                if (!world.Contains(under) || !world[under].HoldsThread || world[under].Shape != BlockShape.Full)
                    return false;
                for (int y = door.Y; y < door.Y + DoorHigh; y++)
                {
                    var spot = new Spot(x, y);
                    if (!world.Contains(spot) || world[spot].Kind != BlockKind.None || !objects.IsFree(spot))
                        return false;
                }
            }
            return true;
        }

        private static bool IsFarEnough(Spot letter, Spot door)
        {
            Body room = RoomOf(door);
            float across = room.X - letter.X - 0.5f, up = room.Y - letter.Y - 0.5f, away = across * across + up * up;
            return away >= DoorFrom * DoorFrom && away <= DoorTo * DoorTo;
        }

        private static bool IsIn(Area plot, Spot door) => door.X <= plot.Right && door.X + DoorWide > plot.X
            && door.Y <= plot.Top && door.Y + DoorHigh > plot.Y;
    }
}
