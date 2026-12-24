using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>Their numbers go from PC to PC: add new ones at the end.</summary>
    public enum PingWord : byte { Here, Come, Wait, Help, Look }

    public enum PingOn : byte { Place, Chest, Mob, Thing }

    /// <summary>Only TooMany has a line for the player. The others are refused without a word.</summary>
    public enum PingAnswer : byte { Set, TooMany, TooFar, NotThere }

    /// <summary>
    /// What a PC asks for. Who asks is not in it: the Host knows from the connection. X and Y are where one aimed, in
    /// Blocks; Id is that of the Mob or the thing on the ground.
    /// </summary>
    public readonly struct PingRequest
    {
        public readonly PingWord Word;
        public readonly PingOn On;
        public readonly int Id;
        public readonly float X, Y;

        public PingRequest(PingWord word, PingOn on, int id, float x, float y)
        {
            Word = word;
            On = on;
            Id = id;
            X = x;
            Y = y;
        }
    }

    public sealed class Ping
    {
        public readonly int Player, Id;
        public readonly PingWord Word;
        public readonly PingOn On;

        /// <summary>Where it is now: it goes with its Mob or its thing on the ground.</summary>
        public float X { get; internal set; }
        public float Y { get; internal set; }

        /// <summary>The seconds it has still to stay.</summary>
        public float Left { get; internal set; }

        public Ping(int player, PingWord word, PingOn on, int id, float x, float y, float left = Pings.Lasts)
        {
            Player = player;
            Word = word;
            On = on;
            Id = id;
            X = x;
            Y = y;
            Left = left;
        }
    }

    /// <summary>What a ping can be on, as this PC has it. The World and the objects in it are not asked here.</summary>
    public interface IPingSights
    {
        IEnumerable<int> Mobs { get; }

        /// <summary>The things on the ground, by their ids in LooseItems.</summary>
        IEnumerable<int> Things { get; }

        /// <summary>The body of the Mob, or null if it is beaten or gone. A Downpipe in its pipe: at the mouth.</summary>
        Body? Mob(int id);

        Body? Thing(int id);

        /// <summary>Whether any light falls on it.</summary>
        bool IsLit(Spot spot);
    }

    /// <summary>
    /// The pings of all players, on the Host: modes-and-together.md, "Arrows and pings in detail". Each player has one.
    /// </summary>
    public sealed class Pings
    {
        public const float Lasts = 10;

        /// <summary>No more than this many in any so many seconds, from one player.</summary>
        public const int MostWithin = 3;
        public const float Within = 5;

        private readonly World world;
        private readonly WorldObjects objects;
        private readonly IPingSights sights;
        private readonly Dictionary<int, Ping> pings = new Dictionary<int, Ping>();
        private readonly Dictionary<int, Queue<double>> asked = new Dictionary<int, Queue<double>>();
        private double now;

        public Pings(World world, WorldObjects objects, IPingSights sights)
        {
            this.world = world ?? throw new ArgumentNullException(nameof(world));
            this.objects = objects ?? throw new ArgumentNullException(nameof(objects));
            this.sights = sights ?? throw new ArgumentNullException(nameof(sights));
        }

        public IReadOnlyCollection<Ping> All => pings.Values;

        /// <summary>Of a player, their own too. The body is where the Host sees them; a Ghost may ping.</summary>
        public PingAnswer Ask(int player, Body body, PingRequest request)
        {
            if (request.Word > PingWord.Look || request.On > PingOn.Thing || !IsInWorld(request.X, request.Y))
                return PingAnswer.NotThere;

            PingOn on = request.On;
            float x = request.X, y = request.Y;
            var aimed = new Spot((int)x, (int)y);
            switch (on)
            {
                case PingOn.Chest:
                    // In the dark nobody learns whether there is one: it is only "here".
                    if (!sights.IsLit(aimed))
                        on = PingOn.Place;
                    else if (objects[aimed]?.Chest == null)
                        return PingAnswer.NotThere;
                    else
                        (x, y) = (aimed.X + 0.5f, aimed.Y + 0.5f);
                    break;
                case PingOn.Mob:
                case PingOn.Thing:
                    Body? there = on == PingOn.Mob ? sights.Mob(request.Id) : sights.Thing(request.Id);
                    if (there == null)
                        return PingAnswer.NotThere;
                    if (on == PingOn.Thing && !sights.IsLit(SpotOf(there.Value.X, there.Value.Y)))
                        on = PingOn.Place;
                    else
                        (x, y) = (there.Value.X, there.Value.Y);
                    break;
            }

            if (Math.Abs(x - body.X) > MobSpawning.NearAcross || Math.Abs(y - body.Y) > MobSpawning.NearUp)
                return PingAnswer.TooFar;

            if (!asked.TryGetValue(player, out Queue<double> times))
                asked.Add(player, times = new Queue<double>());
            // The seconds are added up from small parts, so a hair is allowed.
            while (times.Count > 0 && now - times.Peek() >= Within - 0.001)
                times.Dequeue();
            if (times.Count >= MostWithin)
                return PingAnswer.TooMany;
            times.Enqueue(now);

            int id = on == PingOn.Mob || on == PingOn.Thing ? request.Id : 0;
            pings[player] = new Ping(player, request.Word, on, id, x, y);
            return PingAnswer.Set;
        }

        public void Leave(int player)
        {
            pings.Remove(player);
            asked.Remove(player);
        }

        /// <summary>Time goes by and pings go with what they are on. Returns whose pings have ended.</summary>
        public IReadOnlyList<int> Passes(float seconds)
        {
            now += seconds;
            var ended = new List<int>();
            foreach (Ping ping in pings.Values)
            {
                ping.Left -= seconds;
                bool isThere = ping.Left > 0;
                if (ping.On == PingOn.Chest)
                    isThere &= objects[SpotOf(ping.X, ping.Y)]?.Chest != null;
                else if (ping.On == PingOn.Mob || ping.On == PingOn.Thing)
                {
                    Body? there = ping.On == PingOn.Mob ? sights.Mob(ping.Id) : sights.Thing(ping.Id);
                    if (there == null)
                        isThere = false;
                    else
                        (ping.X, ping.Y) = (there.Value.X, there.Value.Y);
                }
                if (!isThere)
                    ended.Add(ping.Player);
            }
            foreach (int player in ended)
                pings.Remove(player);
            return ended;
        }

        private bool IsInWorld(float x, float y) => x >= 0 && x <= world.Width && y >= 0 && y <= world.Height;

        private static Spot SpotOf(float x, float y) => new Spot((int)x, (int)y);
    }

    /// <summary>What a press of the button points at, on the PC of who presses.</summary>
    public static class PingAim
    {
        // A small thing is not hard to point at.
        private const float Least = 1;
        private const float Step = 0.25f;

        /// <summary>With the mouse: a Mob before a thing on the ground, before a chest, before the Block or the air.</summary>
        public static PingRequest At(WorldObjects objects, IPingSights sights, float x, float y, PingWord word)
        {
            if (objects == null)
                throw new ArgumentNullException(nameof(objects));
            if (sights == null)
                throw new ArgumentNullException(nameof(sights));

            bool Holds(Body body) => Math.Abs(x - body.X) <= Math.Max(Least, body.Width) / 2
                && Math.Abs(y - body.Y) <= Math.Max(Least, body.Height) / 2;

            foreach (int id in sights.Mobs)
                if (sights.Mob(id) is Body mob && Holds(mob))
                    return new PingRequest(word, PingOn.Mob, id, x, y);
            foreach (int id in sights.Things)
                if (sights.Thing(id) is Body thing && Holds(thing) && IsLit(sights, thing))
                    return new PingRequest(word, PingOn.Thing, id, x, y);
            var spot = new Spot((int)Math.Floor(x), (int)Math.Floor(y));
            bool isChest = objects[spot]?.Chest != null && sights.IsLit(spot);
            return new PingRequest(word, isChest ? PingOn.Chest : PingOn.Place, 0, x, y);
        }

        /// <summary>
        /// With the right stick: the first Mob, thing on the ground, chest or Block that way, as far as the picture
        /// goes. With nothing that way, the last Spot that is whole in the picture, so that one sees the ring.
        /// </summary>
        public static PingRequest Toward(World world, WorldObjects objects, IPingSights sights, Picture picture, Body you,
            float x, float y, PingWord word)
        {
            if (objects == null)
                throw new ArgumentNullException(nameof(objects));
            if (sights == null)
                throw new ArgumentNullException(nameof(sights));
            float length = (float)Math.Sqrt(x * x + y * y);
            if (!(length > 0))
                return new PingRequest(word, PingOn.Place, 0, you.X, you.Y);
            float dx = x / length, dy = y / length;
            float far = picture.Width + picture.Height;

            CellHit? wall = CellCast.First(world, you.X, you.Y, you.X + dx * far, you.Y + dy * far, 0, false);
            // Where the World ends is no Block that one could point at.
            if (wall is CellHit rim && (rim.Spot.X < 0 || rim.Spot.Y < 0 || rim.Spot.X >= world.Width || rim.Spot.Y >= world.Height))
                wall = null;
            float nearest = float.MaxValue;
            if (wall is CellHit hit)
                nearest = (float)Math.Sqrt((hit.X - you.X) * (hit.X - you.X) + (hit.Y - you.Y) * (hit.Y - you.Y));

            PingRequest? found = null, behind = null;
            void Meet(Body body, PingOn on, int id)
            {
                if (!Enters(you.X, you.Y, dx, dy, body, out float along) || along >= nearest
                    || !picture.Shows(you.X + dx * along, you.Y + dy * along))
                    return;
                // A thing or a chest where one stands, with the stick away from its middle, is not what one means
                // as long as there is anything else.
                if (on != PingOn.Mob && along <= 0 && (body.X - you.X) * dx + (body.Y - you.Y) * dy <= 0)
                {
                    behind ??= new PingRequest(word, on, id, body.X, body.Y);
                    return;
                }
                nearest = along;
                found = new PingRequest(word, on, id, body.X, body.Y);
            }

            foreach (int id in sights.Mobs)
                if (sights.Mob(id) is Body mob)
                    Meet(mob, PingOn.Mob, id);
            foreach (int id in sights.Things)
                if (sights.Thing(id) is Body thing && IsLit(sights, thing))
                    Meet(thing, PingOn.Thing, id);
            foreach (WorldObject it in objects.All)
                if (it.Chest != null && sights.IsLit(it.Spot))
                    Meet(new Body(it.Spot.X + 0.5f, it.Spot.Y + 0.5f, 1, 1), PingOn.Chest, 0);
            if (found.HasValue)
                return found.Value;
            if (wall is CellHit met && picture.Shows(met.X, met.Y))
                return new PingRequest(word, PingOn.Place, 0, met.X, met.Y);
            if (behind.HasValue)
                return behind.Value;

            var last = new PingRequest(word, PingOn.Place, 0, you.X, you.Y);
            for (float along = 0; along <= far; along += Step)
            {
                float atX = (float)Math.Floor(you.X + dx * along), atY = (float)Math.Floor(you.Y + dy * along);
                if (atX >= 0 && atY >= 0 && atX < world.Width && atY < world.Height
                    && picture.Shows(atX, atY) && picture.Shows(atX + 1, atY + 1))
                    last = new PingRequest(word, PingOn.Place, 0, atX + 0.5f, atY + 0.5f);
            }
            return last;
        }

        private static bool IsLit(IPingSights sights, Body thing) =>
            sights.IsLit(new Spot((int)Math.Floor(thing.X), (int)Math.Floor(thing.Y)));

        /// <summary>How far along the way it first is in the body, which counts as no smaller than 1 by 1.</summary>
        private static bool Enters(float fromX, float fromY, float dx, float dy, Body body, out float along)
        {
            float enters = 0, leaves = float.MaxValue;
            along = 0;
            if (!Cut(fromX, dx, body.X, Math.Max(Least, body.Width) / 2, ref enters, ref leaves)
                || !Cut(fromY, dy, body.Y, Math.Max(Least, body.Height) / 2, ref enters, ref leaves))
                return false;
            along = enters;
            return true;
        }

        private static bool Cut(float from, float way, float middle, float half, ref float enters, ref float leaves)
        {
            if (way == 0)
                return Math.Abs(from - middle) <= half;
            float one = (middle - half - from) / way, other = (middle + half - from) / way;
            enters = Math.Max(enters, Math.Min(one, other));
            leaves = Math.Min(leaves, Math.Max(one, other));
            return enters <= leaves;
        }
    }
}
