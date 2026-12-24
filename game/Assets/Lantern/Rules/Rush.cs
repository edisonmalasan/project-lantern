using System;

namespace Lantern.Rules
{
    public enum RushEnd
    {
        None,
        Far,
        Wall,
        Gap
    }

    public sealed class Rush
    {
        public Rush(RushShape shape, Body from, bool right) { }
        public Body Body => throw new NotImplementedException();
        public RushEnd End => throw new NotImplementedException();
        public bool IsOver => throw new NotImplementedException();
        public RushEnd Passes(World world, double seconds) => throw new NotImplementedException();
        public bool TryHit(int player, Body body) => throw new NotImplementedException();
    }
}
