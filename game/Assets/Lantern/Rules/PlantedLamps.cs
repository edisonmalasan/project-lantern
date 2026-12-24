using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>Says whether something other than a Block stands in a Spot: a chest, a door, a protected place.</summary>
    public interface ILampRoom
    {
        bool IsFree(Spot spot);
    }

    /// <summary>A Street Lamp that stands in the ground. Foot is the lowest of its three Spots.</summary>
    public readonly struct PlantedLamp
    {
        public readonly int Player;
        public readonly Spot Foot;

        public PlantedLamp(int player, Spot foot)
        {
            Player = player;
            Foot = foot;
        }

        /// <summary>The top Spot, where its light comes from. MobSpawning takes it as it takes a lit lamp.</summary>
        public Spot Top => new Spot(Foot.X, Foot.Y + StreetLamp.Spots - 1);
        public LightSource Light => LightSource.Round(Top, StreetLamp.Shines);
        /// <summary>Where the Tether takes hold of it.</summary>
        public (float X, float Y) Hook => (Foot.X + 0.5f, Foot.Y + StreetLamp.HookHigh);

        /// <summary>From this place to the nearest point of the post.</summary>
        public float Distance(float x, float y)
        {
            float across = x - (Foot.X + 0.5f);
            float up = y - Math.Max(Foot.Y, Math.Min(Foot.Y + StreetLamp.Spots, y));
            return (float)Math.Sqrt(across * across + up * up);
        }
    }

    /// <summary>The Street Lamps that stand in the ground: the Host's list, and every PC's copy of it.</summary>
    public sealed class PlantedLamps
    {
        // Count, then for each: whose it is and its foot.
        private const int CountSize = 4, EntrySize = 4 + 4 + 4;

        private readonly List<PlantedLamp> lamps = new List<PlantedLamp>();

        public IReadOnlyList<PlantedLamp> All => lamps;

        public PlantedLamp? Of(int player)
        {
            int there = lamps.FindIndex(one => one.Player == player);
            return there < 0 ? (PlantedLamp?)null : lamps[there];
        }

        /// <summary>Whether a lamp stands in this Spot: nothing can be placed there.</summary>
        public bool Takes(Spot spot) => lamps.Exists(one =>
            one.Foot.X == spot.X && spot.Y >= one.Foot.Y && spot.Y <= one.Top.Y);

        /// <summary>Where this player would plant it now; null if nowhere.</summary>
        public Spot? Where(World world, Body player, bool facesLeft, ILampRoom room)
        {
            int own = (int)Math.Floor(player.X), way = facesLeft ? -1 : 1;
            float feet = player.Y - player.Height / 2f;
            // Two columns ahead, else one, else your own, else the one under your back foot, so that it can stand at the
            // edge of a hole.
            int back = (int)Math.Floor(player.X - way * (player.Width / 2f - Body.Touch));
            foreach (int column in new[] { own + 2 * way, own + way, own, back })
                // The top of the Block it stands on: from 1 above your feet to 1 below, the higher first.
                for (int top = (int)Math.Floor(feet + 1 + Body.Touch); top >= feet - 1 - Body.Touch; top--)
                {
                    var foot = new Spot(column, top);
                    if (CanStand(world, foot, room))
                        return foot;
                }
            return null;
        }

        /// <summary>On the flat top of a firm Block, with three free Spots. room may be null: nothing else stands there.</summary>
        public bool CanStand(World world, Spot foot, ILampRoom room)
        {
            var under = new Spot(foot.X, foot.Y - 1);
            Block ground = world[under];
            if (!world.Contains(under) || ground.Shape != BlockShape.Full || !ground.HoldsThread)
                return false;
            for (int i = 0; i < StreetLamp.Spots; i++)
            {
                var spot = new Spot(foot.X, foot.Y + i);
                if (!world.Contains(spot) || world[spot].Kind != BlockKind.None || Takes(spot)
                    || room != null && !room.IsFree(spot))
                    return false;
            }
            return true;
        }

        /// <summary>Stands this player's lamp there, if it can stand. A player has one.</summary>
        public bool Stand(World world, int player, Spot foot, ILampRoom room)
        {
            if (!CanStand(world, foot, room))
                return false;
            Remove(player);
            lamps.Add(new PlantedLamp(player, foot));
            return true;
        }

        /// <summary>Back to the hand. False if none stood.</summary>
        public bool Remove(int player) => lamps.RemoveAll(one => one.Player == player) > 0;

        /// <summary>A restart, and the World closing.</summary>
        public void Clear() => lamps.Clear();

        /// <summary>Takes away those whose Block is gone, and says whose they were.</summary>
        public IReadOnlyList<int> Unheld(World world)
        {
            bool Held(PlantedLamp one)
            {
                Block ground = world[new Spot(one.Foot.X, one.Foot.Y - 1)];
                return ground.Shape == BlockShape.Full && ground.HoldsThread;
            }
            int[] gone = lamps.Where(one => !Held(one)).Select(one => one.Player).ToArray();
            foreach (int player in gone)
                Remove(player);
            return gone;
        }

        /// <summary>For somebody who joins late.</summary>
        public byte[] Pack()
        {
            var bytes = new MemoryStream();
            using (var writer = new BinaryWriter(bytes))
            {
                writer.Write(lamps.Count);
                foreach (PlantedLamp one in lamps)
                {
                    writer.Write(one.Player);
                    writer.Write(one.Foot.X);
                    writer.Write(one.Foot.Y);
                }
            }
            return bytes.ToArray();
        }

        /// <summary>Throws InvalidDataException if it is not such a list.</summary>
        public static PlantedLamps Unpack(byte[] bytes)
        {
            if (bytes == null || bytes.Length < CountSize)
                throw Damaged();
            using var reader = new BinaryReader(new MemoryStream(bytes));
            // The length must fit the count before anything is made of it.
            int count = reader.ReadInt32();
            if (count < 0 || bytes.Length - CountSize != (long)count * EntrySize)
                throw Damaged();

            var read = new PlantedLamps();
            var players = new HashSet<int>();
            for (int i = 0; i < count; i++)
            {
                int player = reader.ReadInt32();
                var foot = new Spot(reader.ReadInt32(), reader.ReadInt32());
                if (!players.Add(player))
                    throw Damaged();
                read.lamps.Add(new PlantedLamp(player, foot));
            }
            return read;
        }

        /// <summary>On a Guest's PC: these stand now, as the Host says.</summary>
        internal void Follow(byte[] packed)
        {
            PlantedLamps read = Unpack(packed);
            lamps.Clear();
            lamps.AddRange(read.lamps);
        }

        private static InvalidDataException Damaged() => new InvalidDataException("This list of lamps is damaged.");
    }

    /// <summary>The Street Lamp's own numbers (docs/sandbox/first-weapons.md, section 6).</summary>
    public static class StreetLamp
    {
        public const float Width = 1.2f;
        public const double PullStart = 0.10, PullSwing = 0.20, PullRest = 0.50;
        /// <summary>From your middle to the post: this near, attack pulls it out.</summary>
        public const float Near = 3f;
        /// <summary>Held this long from further off, it comes back.</summary>
        public const double CallHold = 0.5;
        public const float HookHigh = 2.6f;
        public const int Shines = 8, Spots = 3, Ahead = 2;
        /// <summary>The pull-out: to each side of your middle, and up from your feet.</summary>
        public const float PullSide = 2.8f, PullUp = 2.8f;

        public static bool PullHits(Body player, Body target)
        {
            float feet = player.Y - player.Height / 2f;
            return Math.Abs(target.X - player.X) < PullSide + target.Width / 2f
                && target.Y - target.Height / 2f < feet + PullUp && target.Y + target.Height / 2f > feet;
        }
    }
}
