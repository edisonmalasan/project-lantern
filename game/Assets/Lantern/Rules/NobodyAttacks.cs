using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public enum NobodyMove
    {
        Slam,
        Gust,
        Cough,
        Fetch
    }

    public enum NobodyPart : byte
    {
        Door = 1
    }

    public sealed class NobodyChooser
    {
        public NobodyChooser(Func<int, int> draw, params NobodyMove[] built)
        {
        }

        public void Begin()
        {
        }

        public (NobodyMove Move, int Target)? Next(bool belowHalf, IReadOnlyList<int> standing) => null;
    }

    public static class NobodyOrders
    {
        public static float[] Slam(float setLeft) => new[] { setLeft };

        public static BossStrike Strike(BossAttack attack, NobodyHouse house) => null;
    }
}
