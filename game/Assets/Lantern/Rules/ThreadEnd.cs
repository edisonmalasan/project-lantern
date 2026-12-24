using System;

namespace Lantern.Rules
{
    /// <summary>What a thread is tied to. The numbers are sent: never change one.</summary>
    public enum ThreadTo : byte
    {
        Nothing = 0,
        Block = 1,
        /// <summary>A hook, a lamp post: whatever ObjectType.HoldsThread says.</summary>
        Object = 2,
        Player = 3,
        Mob = 4,
        /// <summary>A Street Lamp that a player has planted.</summary>
        Lamp = 5
    }

    /// <summary>The other end of a player's thread, so that every PC finds the same one.</summary>
    public readonly struct ThreadEnd : IEquatable<ThreadEnd>
    {
        public readonly ThreadTo To;
        /// <summary>Of a Block, or the lowest left one of an object.</summary>
        public readonly Spot Spot;
        /// <summary>Of a Block.</summary>
        public readonly CellSide Side;
        /// <summary>The number of a player, also of a lamp's owner, or of a Mob.</summary>
        public readonly int Id;

        private ThreadEnd(ThreadTo to, Spot spot, CellSide side, int id)
        {
            To = to;
            Spot = spot;
            Side = side;
            Id = id;
        }

        public static ThreadEnd OnBlock(Spot spot, CellSide side) => new ThreadEnd(ThreadTo.Block, spot, side, 0);

        public static ThreadEnd OnObject(Spot spot) => new ThreadEnd(ThreadTo.Object, spot, default, 0);

        public static ThreadEnd OnPlayer(int player) => new ThreadEnd(ThreadTo.Player, default, default, player);

        public static ThreadEnd OnMob(int mob) => new ThreadEnd(ThreadTo.Mob, default, default, mob);

        public static ThreadEnd OnLamp(int player) => new ThreadEnd(ThreadTo.Lamp, default, default, player);

        public bool IsNothing => To == ThreadTo.Nothing;

        public bool Equals(ThreadEnd other) => To == other.To && Spot == other.Spot && Side == other.Side && Id == other.Id;

        public override bool Equals(object other) => other is ThreadEnd end && Equals(end);

        public override int GetHashCode() => HashCode.Combine(To, Spot, Side, Id);

        public override string ToString() => To switch
        {
            ThreadTo.Nothing => "nothing",
            ThreadTo.Block => $"the {Side} of the Block at {Spot}",
            ThreadTo.Object => $"the object at {Spot}",
            _ => $"{To} {Id}"
        };
    }

    /// <summary>Why a player's thread is no longer tied, though they did not let go.</summary>
    public enum ThreadLoss
    {
        /// <summary>The Host never tied it: a new press may try at once.</summary>
        Refused,
        /// <summary>What it was tied to is gone, fell, or shook it off.</summary>
        Ended,
        /// <summary>A Wick Snipper cut it. It takes hold of nothing for a second; in the air the dash comes back.</summary>
        Cut
    }
}
