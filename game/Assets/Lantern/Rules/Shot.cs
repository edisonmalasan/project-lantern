using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// One shot or flame on its way. Every PC flies its own from the same Blow, so nothing is sent while it flies. It
    /// stops where this PC sees a Block.
    /// </summary>
    public sealed class Shot
    {
        /// <summary>How wide it is for Blocks, so that it fits through a tunnel.</summary>
        public const float Radius = 0.1f;

        public Shot(Blow blow) : this(blow, default(Power)) => throw new NotImplementedException();

        public Shot(Blow blow, Power power)
        {
            Blow = blow;
            Power = power;
        }

        public Blow Blow { get; }
        public Power Power { get; }
        /// <summary>How long it has flown, in seconds.</summary>
        public double Age { get; private set; }
        public float X { get; private set; }
        public float Y { get; private set; }
        /// <summary>The cell that stopped it, if one did.</summary>
        public CellHit? Stuck { get; private set; }
        public bool Gone => throw new NotImplementedException();

        /// <summary>Takes it on until it has flown this long; never back.</summary>
        public void FlyTo(World world, double age) => throw new NotImplementedException();
    }

    /// <summary>The shots that are flying on this PC.</summary>
    public sealed class ShotsInTheAir
    {
        /// <summary>For each player. A stuck shot is no longer in the air.</summary>
        public const int Most = 8;

        public IReadOnlyList<Shot> Flying => throw new NotImplementedException();

        /// <summary>If its player has 8 in the air already, the oldest of them vanishes.</summary>
        public void Add(Shot shot) => throw new NotImplementedException();

        /// <summary>Flies every shot up to now, and gives back those that have ended: stuck or spent.</summary>
        public IReadOnlyList<Shot> Advance(World world, double now) => throw new NotImplementedException();

        /// <summary>A shot that hit its target is gone. False if it is not flying here.</summary>
        public bool Remove(int player, int use) => throw new NotImplementedException();
    }
}
