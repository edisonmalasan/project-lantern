using System;

namespace Lantern.Rules
{
    /// <summary>What each character has found in one World. It belongs in the World's file.</summary>
    public sealed class WorldFinds
    {
        public bool HasOpened(Guid character, Spot chest) => throw new NotImplementedException();

        public Chest Open(Guid character, Spot chest, Func<Loot> roll, out int coins) => throw new NotImplementedException();

        public bool Holds(Guid character, ItemKind kind) => throw new NotImplementedException();

        public bool TakeOnce(Guid character, Spot find) => throw new NotImplementedException();

        public bool HasTaken(Guid character, Spot find) => throw new NotImplementedException();

        public byte[] Pack() => throw new NotImplementedException();

        public void Unpack(byte[] packed) => throw new NotImplementedException();
    }
}
