using System;

namespace Lantern.Rules
{
    /// <summary>What goes with a character from World to World: their bad luck and the spare flames they took.</summary>
    public sealed class CharacterFinds
    {
        public BadLuck BadLuck { get; private set; } = new BadLuck();

        public int Flames => throw new NotImplementedException();

        public int Health => throw new NotImplementedException();

        public bool TakeFlame(Guid world, Spot flame) => throw new NotImplementedException();

        public bool HasTaken(Guid world, Spot flame) => throw new NotImplementedException();

        public byte[] Pack() => throw new NotImplementedException();

        public void Unpack(byte[] packed) => throw new NotImplementedException();
    }
}
