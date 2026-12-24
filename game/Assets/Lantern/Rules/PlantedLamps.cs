using System;
using System.Collections.Generic;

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
        public Spot Top => throw new NotImplementedException();
        public LightSource Light => throw new NotImplementedException();
        /// <summary>Where the Tether takes hold of it.</summary>
        public (float X, float Y) Hook => throw new NotImplementedException();
        /// <summary>From this place to the nearest point of the post.</summary>
        public float Distance(float x, float y) => throw new NotImplementedException();
    }

    /// <summary>The Street Lamps that stand in the ground: the Host's list, and every PC's copy of it.</summary>
    public sealed class PlantedLamps
    {
        public IReadOnlyList<PlantedLamp> All => throw new NotImplementedException();
        public PlantedLamp? Of(int player) => throw new NotImplementedException();
        /// <summary>Whether a lamp stands in this Spot: nothing can be placed there.</summary>
        public bool Takes(Spot spot) => throw new NotImplementedException();
        /// <summary>Where this player would plant it now; null if nowhere.</summary>
        public Spot? Where(World world, Body player, bool facesLeft, ILampRoom room) => throw new NotImplementedException();
        public bool CanStand(World world, Spot foot, ILampRoom room) => throw new NotImplementedException();
        /// <summary>Stands this player's lamp there, if it can stand. A player has one.</summary>
        public bool Stand(World world, int player, Spot foot, ILampRoom room) => throw new NotImplementedException();
        /// <summary>Back to the hand. False if none stood.</summary>
        public bool Remove(int player) => throw new NotImplementedException();
        /// <summary>A restart, and the World closing.</summary>
        public void Clear() => throw new NotImplementedException();
        /// <summary>Takes away those whose Block is gone, and says whose they were.</summary>
        public IReadOnlyList<int> Unheld(World world) => throw new NotImplementedException();
        public byte[] Pack() => throw new NotImplementedException();
        /// <summary>Throws InvalidDataException if it is not such a list.</summary>
        public static PlantedLamps Unpack(byte[] bytes) => throw new NotImplementedException();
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

        public static bool PullHits(Body player, Body target) => throw new NotImplementedException();
    }
}
