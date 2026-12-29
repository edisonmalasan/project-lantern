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
        Lamp = 5,
        /// <summary>One of several parts of a boss, such as what bulges out of him.</summary>
        BossPart = 6,
        /// <summary>The tip of a trailing bandage, for a tap only.</summary>
        LooseEnd = 7,
        CamelHead = 8,
        /// <summary>A Helper that walks. It is only tapped, which calls it: no thread stays tied to it.</summary>
        Helper = 9,
        /// <summary>A calm lost thing of the Night (NightTwin.Id): held it comes along, tapped it is pulled.</summary>
        LostThing = 10
    }

    /// <summary>The other end of a player's thread, so that every PC finds the same one.</summary>
    public readonly struct ThreadEnd : IEquatable<ThreadEnd>
    {
        public readonly ThreadTo To;
        /// <summary>Of a Block, or the lowest left one of an object.</summary>
        public readonly Spot Spot;
        /// <summary>Of a Block.</summary>
        public readonly CellSide Side;
        /// <summary>The number of a player, also of a lamp's or a Helper's owner, of a Mob, of a boss, or of a lost thing.</summary>
        public readonly int Id;
        /// <summary>Of a boss: which part, BossPart.Number. Of a Helper: which of its owner's, Helper.Number.</summary>
        public readonly byte Part;

        /// <summary>Local use of an object, never part of its identity or supplied by a request.</summary>
        public readonly bool IsWake;

        private ThreadEnd(ThreadTo to, Spot spot, CellSide side, int id, byte part = 0, bool wake = false)
        {
            To = to;
            Spot = spot;
            Side = side;
            Id = id;
            Part = part;
            IsWake = wake;
        }

        public static ThreadEnd OnBlock(Spot spot, CellSide side) => new ThreadEnd(ThreadTo.Block, spot, side, 0);

        public static ThreadEnd OnObject(Spot spot) => new ThreadEnd(ThreadTo.Object, spot, default, 0);

        internal static ThreadEnd Waking(Spot feet) => new ThreadEnd(ThreadTo.Object, feet, default, 0, wake: true);

        public static ThreadEnd OnPlayer(int player) => new ThreadEnd(ThreadTo.Player, default, default, player);

        public static ThreadEnd OnMob(int mob) => new ThreadEnd(ThreadTo.Mob, default, default, mob);

        public static ThreadEnd OnCamelHead(int mob) => new ThreadEnd(ThreadTo.CamelHead, default, default, mob);

        public static ThreadEnd OnLooseEnd(int mob) => new ThreadEnd(ThreadTo.LooseEnd, default, default, mob);

        public static ThreadEnd OnLamp(int player) => new ThreadEnd(ThreadTo.Lamp, default, default, player);

        public static ThreadEnd OnBossPart(int boss, byte part) => new ThreadEnd(ThreadTo.BossPart, default, default, boss, part);

        public static ThreadEnd OnHelper(int owner, byte number = 0) => new ThreadEnd(ThreadTo.Helper, default, default, owner, number);

        public static ThreadEnd OnLostThing(int twin) => new ThreadEnd(ThreadTo.LostThing, default, default, twin);

        public bool IsNothing => To == ThreadTo.Nothing;

        public bool Equals(ThreadEnd other) => To == other.To && Spot == other.Spot && Side == other.Side && Id == other.Id && Part == other.Part;

        public override bool Equals(object other) => other is ThreadEnd end && Equals(end);

        public override int GetHashCode() => HashCode.Combine(To, Spot, Side, Id, Part);

        public override string ToString() => To switch
        {
            ThreadTo.Nothing => "nothing",
            ThreadTo.Block => $"the {Side} of the Block at {Spot}",
            ThreadTo.Object => $"the object at {Spot}",
            ThreadTo.BossPart => $"part {Part} of boss {Id}",
            ThreadTo.Helper => $"Helper {Part} of player {Id}",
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
