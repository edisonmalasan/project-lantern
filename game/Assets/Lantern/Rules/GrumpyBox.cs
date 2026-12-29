using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>What the box's fist does as its tune ends.</summary>
    public readonly struct Punch
    {
        /// <summary>Somebody is on the lid: it strikes straight up, and all on it fly.</summary>
        public readonly bool Up;
        /// <summary>-1 or 1 towards that side; 0 if it goes up or punches the air.</summary>
        public readonly int Side;
        /// <summary>The Mobs it hits, each once.</summary>
        public readonly IReadOnlyList<int> Mobs;

        public Punch(bool up, int side, IReadOnlyList<int> mobs)
        {
            Up = up;
            Side = side;
            Mobs = mobs;
        }
    }

    /// <summary>
    /// One Grumpy Box that stands (docs/sandbox/first-weapons.md, section 9). The Host owns where it stands, when its tune
    /// starts and what its fist does to Mobs. Who stands on the lid is thrown by their own PC.
    /// </summary>
    public sealed class GrumpyBox
    {
        /// <summary>From the start of the tune to the fist, then the fist, then the sulk: one fist every 3 s.</summary>
        public const double Tune = 0.90, FistTime = 0.10, Sulk = 2.00;
        /// <summary>How far its fist gets from a side, and how near a Mob starts it.</summary>
        public const float FistFar = 2.5f, Beside = 1.5f;
        public const int Damage = 38;
        /// <summary>The throw: how high, how fast it leaves the lid, and how long until it lands.</summary>
        public const float ThrowHeight = 8f, ThrowSpeed = 29.4f;
        public const double Airborne = 1.1;
        /// <summary>From your middle to the middle of its cell, when you put it down.</summary>
        public const float Within = 4f;
        /// <summary>A PC may begin the tune if the Host sees its player this near the lid.</summary>
        public const float NearTheLid = 2f;

        // Feet this near to the lid stand on it, and nobody who goes up faster than this does.
        private const float OnIt = 0.1f, Rising = 0.01f;
        private const double Same = 1e-6;

        // Until when each player's box sulks. The list keeps it: a box can be taken up and put down again.
        private readonly Dictionary<int, double> sulks;
        private double stoodFrom;

        internal GrumpyBox(int owner, Spot cell, double now, Dictionary<int, double> sulks)
        {
            Owner = owner;
            Cell = cell;
            stoodFrom = now;
            this.sulks = sulks;
        }

        public int Owner { get; }
        public Spot Cell { get; private set; }
        /// <summary>When the tune that is playing began; null while it is silent.</summary>
        public double? TuneFrom { get; private set; }

        /// <summary>
        /// The tune begins at this time, or began: of two starts the earlier counts. False if it did not stand there yet
        /// at that time, or sulked then.
        /// </summary>
        public bool Start(double at)
        {
            if (!StoodAt(at))
                return false;
            if (sulks.TryGetValue(Owner, out double until) && at < until - Same)
                return false;
            TuneFrom = TuneFrom is double already ? Math.Min(already, at) : at;
            return true;
        }

        /// <summary>True once for each tune, when it has ended: the fist comes now, and then it sulks.</summary>
        public bool FiresBy(double now)
        {
            if (!(TuneFrom + Tune <= now + Same))
                return false;
            sulks[Owner] = TuneFrom.Value + Tune + FistTime + Sulk;
            TuneFrom = null;
            return true;
        }

        // The Host says so, and knows best where it stands, since when, and whether it sulks. Only when its fist has come
        // here already is this late news of the tune before.
        internal void PlaysSince(double from)
        {
            if (!(sulks.TryGetValue(Owner, out double until) && from < until - FistTime - Sulk - Same))
                TuneFrom = from;
        }

        // The Host did not agree to the tune.
        internal void Silence() => TuneFrom = null;

        // Whether it already stood where it stands: news of a tune from before is about another place.
        internal bool StoodAt(double at) => at >= stoodFrom - Same;

        // It was moved, or it fell: no fist, and no tune from before.
        internal void Move(Spot cell, double now)
        {
            Cell = cell;
            stoodFrom = now;
            TuneFrom = null;
        }

        /// <summary>Whether this body stands on the lid. upSpeed: how fast it goes up.</summary>
        public bool IsOnLid(Body body, float upSpeed)
        {
            float feet = body.Y - body.Height / 2f;
            return upSpeed <= Rising && Math.Abs(feet - (Cell.Y + 1)) <= OnIt
                && body.X + body.Width / 2f > Cell.X + Body.Touch && body.X - body.Width / 2f < Cell.X + 1 - Body.Touch;
        }

        /// <summary>Whether this body, a player's or a Mob's, sets the tune off.</summary>
        public bool Wakes(World world, Body body, float upSpeed) =>
            IsOnLid(body, upSpeed) || Aside(world, body, Beside) != null;

        /// <summary>Whether this body is near enough to the lid for its PC to have stepped on it.</summary>
        internal bool IsNear(Body body)
        {
            float across = Math.Max(Math.Max(Cell.X - (body.X + body.Width / 2f), body.X - body.Width / 2f - (Cell.X + 1)), 0f);
            float up = Math.Max(Math.Abs(body.Y - (Cell.Y + 1)) - body.Height / 2f, 0f);
            return across * across + up * up <= NearTheLid * NearTheLid;
        }

        /// <summary>
        /// What the fist does, as the tune ends. players and mobs: all near by, where the Host sees them. A mob's number
        /// is of the caller's choice, the same for a boss and its Boss Part. marked: the one its owner marked with a Line. If
        /// the fist reaches it, that is the side it strikes.
        /// </summary>
        public Punch Strikes(World world, IEnumerable<Body> players, IReadOnlyList<(int Mob, Body Body)> mobs, int? marked = null)
        {
            int[] onIt = mobs.Where(one => IsOnLid(one.Body, 0f)).Select(one => one.Mob).Distinct().ToArray();
            if (onIt.Length > 0 || players.Any(player => IsOnLid(player, 0f)))
                return new Punch(true, 0, onIt);

            var reached = mobs.Select(one => (one.Mob, Far: Aside(world, one.Body, FistFar), Side: SideOf(one.Body)))
                .Where(one => one.Far != null).OrderByDescending(one => one.Mob == marked).ThenBy(one => one.Far).ToArray();
            if (reached.Length == 0)
                return new Punch(false, 0, Array.Empty<int>());
            int side = reached[0].Side;
            return new Punch(false, side, reached.Where(one => one.Side == side).Select(one => one.Mob).Distinct().ToArray());
        }

        private int SideOf(Body body) => body.X > Cell.X + 0.5f ? 1 : -1;

        // How far this body is from the side of the box it is on; null if further than `far`, not at its height, or
        // behind a Block.
        private float? Aside(World world, Body body, float far)
        {
            float bottom = Math.Max(body.Y - body.Height / 2f, Cell.Y);
            float top = Math.Min(body.Y + body.Height / 2f, Cell.Y + 1);
            if (!(top - bottom > Body.Touch))
                return null;
            float side = SideOf(body) > 0 ? Cell.X + 1 : Cell.X;
            float near = body.X - SideOf(body) * body.Width / 2f;
            float gap = SideOf(body) * (near - side);
            if (!(gap <= far))
                return null;
            float height = (bottom + top) / 2f;
            if (gap > 0 && CellCast.First(world, Cell.X + 0.5f, height, near, height, 0f, false) != null)
                return null;
            return Math.Max(gap, 0f);
        }
    }

    /// <summary>
    /// The Grumpy Boxes that stand, one for a player at the most: the Host's list, and every PC's copy of it. They are in
    /// no file. Whoever stands in one of their cells asks WorldObjects, which has this list. It also remembers whose box
    /// sulks, also of one that does not stand now, until a restart.
    /// </summary>
    public sealed class GrumpyBoxes
    {
        /// <summary>Without a mouse you point this far along your aim.</summary>
        public const float AlongAim = 3f;
        /// <summary>Pointing into the ground, it goes on top of the first free Block above, this much higher at most.</summary>
        public const int Higher = 2;

        // How far before the first Block in the way the point is.
        private const float Before = 0.01f;
        // Count, then for each: whose it is and its cell.
        private const int CountSize = 4, EntrySize = 4 + 4 + 4;

        private readonly List<GrumpyBox> boxes = new List<GrumpyBox>();
        private readonly Dictionary<int, double> sulks = new Dictionary<int, double>();

        public IReadOnlyList<GrumpyBox> All => boxes;

        public GrumpyBox Of(int owner) => boxes.Find(one => one.Owner == owner);

        /// <summary>Whether a box stands in this Spot: nothing can be placed there.</summary>
        public bool Takes(Spot spot) => boxes.Exists(one => one.Cell == spot);

        /// <summary>
        /// On the flat top of a firm Block, with its cell and the one above free. room may be null: nothing else stands
        /// there.
        /// </summary>
        public bool CanStand(World world, Spot cell, int owner, ILampRoom room)
        {
            var under = new Spot(cell.X, cell.Y - 1);
            Block ground = world[under];
            return world.Contains(under) && ground.Shape == BlockShape.Full && ground.HoldsThread
                && IsFree(world, cell, owner, room) && IsFree(world, new Spot(cell.X, cell.Y + 1), owner, room);
        }

        // Where the owner's own box stands counts as free, for it moves.
        private bool IsFree(World world, Spot spot, int owner, ILampRoom room) =>
            world.Contains(spot) && world[spot].Kind == BlockKind.None
            && !boxes.Exists(one => one.Owner != owner && one.Cell == spot)
            && (Of(owner)?.Cell == spot || room == null || room.IsFree(spot));

        /// <summary>
        /// Where this player would put theirs, pointing at this place; null if there is no such place. Without a mouse
        /// the place is Along.
        /// </summary>
        public Spot? Where(World world, Body player, float x, float y, int owner, ILampRoom room)
        {
            var pointed = new Spot((int)Math.Floor(x), (int)Math.Floor(y));
            if (!world.Contains(pointed))
                return null;
            int row = pointed.Y;
            if (world[pointed].IsSolid)
            {
                // Into the ground: up to the first free top.
                do
                    row++;
                while (row <= pointed.Y + Higher && world[new Spot(pointed.X, row)].IsSolid);
            }
            else
                // Into the air: straight down to the ground.
                while (row > 0 && !world[new Spot(pointed.X, row - 1)].IsSolid)
                    row--;
            var cell = new Spot(pointed.X, row);
            return CanStand(world, cell, owner, room) && player.IsWithin(GrumpyBox.Within, cell.X + 0.5f, cell.Y + 0.5f)
                ? cell
                : (Spot?)null;
        }

        /// <summary>The place a player points at who has no mouse.</summary>
        public static (float X, float Y) Along(World world, Body player, float dirX, float dirY)
        {
            (float wayX, float wayY) = ShotPath.Way(dirX, dirY);
            float x = player.X + wayX * AlongAim, y = player.Y + wayY * AlongAim;
            return CellCast.First(world, player.X, player.Y, x, y, 0f, false) is CellHit met
                ? (met.X - wayX * Before, met.Y - wayY * Before)
                : (x, y);
        }

        /// <summary>
        /// Puts this player's box there, or moves it there, if it can stand. A tune that played stops; a sulk goes on.
        /// </summary>
        public bool Stand(World world, int owner, Spot cell, ILampRoom room, double now)
        {
            if (!CanStand(world, cell, owner, room))
                return false;
            GrumpyBox box = Of(owner);
            if (box == null)
                boxes.Add(new GrumpyBox(owner, cell, now, sulks));
            else if (box.Cell != cell)
                box.Move(cell, now);
            return true;
        }

        /// <summary>
        /// After digging: a box whose ground is gone falls on to the next flat thing below. Says whose went back because
        /// there is none, or no room.
        /// </summary>
        public IReadOnlyList<int> Settle(World world, ILampRoom room, double now)
        {
            // What it can stand on: a whole Block that is not loose, or a Platform.
            bool Holds(Spot spot) => world.Contains(spot) && world[spot].CarriesFeet
                && (world[spot].Shape == BlockShape.Full && world[spot].HoldsThread
                    || world[spot].Shape == BlockShape.Platform);

            var gone = new List<int>();
            foreach (GrumpyBox box in boxes.ToArray())
            {
                int column = box.Cell.X, row = box.Cell.Y - 1;
                if (Holds(new Spot(column, row)))
                    continue;
                while (row >= 0 && !world[new Spot(column, row)].CarriesFeet)
                    row--;
                var landing = new Spot(column, row + 1);
                if (Holds(new Spot(column, row)) && IsFree(world, landing, box.Owner, room)
                    && IsFree(world, new Spot(column, row + 2), box.Owner, room))
                    box.Move(landing, now);
                else
                {
                    boxes.Remove(box);
                    gone.Add(box.Owner);
                }
            }
            return gone;
        }

        /// <summary>Back to its owner. False if none stood.</summary>
        public bool Remove(int owner) => boxes.RemoveAll(one => one.Owner == owner) > 0;

        /// <summary>This player starts again after a lost fight: their box does not sulk any longer.</summary>
        internal void StopsSulking(int owner) => sulks.Remove(owner);

        /// <summary>A restart, and the World closing.</summary>
        public void Clear()
        {
            boxes.Clear();
            sulks.Clear();
        }

        /// <summary>For somebody who joins late.</summary>
        public byte[] Pack()
        {
            var bytes = new MemoryStream();
            using (var writer = new BinaryWriter(bytes))
            {
                writer.Write(boxes.Count);
                foreach (GrumpyBox one in boxes)
                {
                    writer.Write(one.Owner);
                    writer.Write(one.Cell.X);
                    writer.Write(one.Cell.Y);
                }
            }
            return bytes.ToArray();
        }

        /// <summary>Throws InvalidDataException if it is not such a list.</summary>
        public static GrumpyBoxes Unpack(byte[] bytes)
        {
            if (bytes == null || bytes.Length < CountSize)
                throw Damaged();
            using var reader = new BinaryReader(new MemoryStream(bytes));
            // The length must fit the count before anything is made of it.
            int count = reader.ReadInt32();
            if (count < 0 || bytes.Length - CountSize != (long)count * EntrySize)
                throw Damaged();

            var read = new GrumpyBoxes();
            for (int i = 0; i < count; i++)
            {
                int owner = reader.ReadInt32();
                var cell = new Spot(reader.ReadInt32(), reader.ReadInt32());
                if (read.Of(owner) != null)
                    throw Damaged();
                // The Host alone says since when it stands there.
                read.boxes.Add(new GrumpyBox(owner, cell, double.NegativeInfinity, read.sulks));
            }
            return read;
        }

        /// <summary>
        /// On a Guest's PC: these stand now, as the Host says at this time. One that stands where it stood keeps its tune.
        /// </summary>
        internal void Follow(byte[] packed, double at)
        {
            GrumpyBoxes read = Unpack(packed);
            boxes.RemoveAll(one => read.Of(one.Owner) == null);
            foreach (GrumpyBox one in read.boxes)
                if (!(Of(one.Owner) is GrumpyBox mine))
                    boxes.Add(new GrumpyBox(one.Owner, one.Cell, at, sulks));
                else if (mine.Cell != one.Cell)
                    mine.Move(one.Cell, at);
        }

        private static InvalidDataException Damaged() => new InvalidDataException("This list of boxes is damaged.");
    }
}
