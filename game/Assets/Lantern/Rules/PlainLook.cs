using System;

namespace Lantern.Rules
{
    public sealed class PlainLook
    {
        public static PlainLook Read(string text) => throw new NotImplementedException();
        public bool Knows(BlockKind kind) => false;
        public bool Knows(WallKind kind) => false;
        public bool Knows(ObjectKind kind) => false;
    }
}
