using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// What belongs to a character and has no place in their bag now: a thief holds it, or the bag was full. It is part of
    /// the character and is saved, sent and taken over together with the bag. So whichever copy of them counts after a
    /// crash, a thing is in the bag or here, never in both and never in neither.
    /// </summary>
    public sealed class Owed
    {
        public IReadOnlyList<Stack> Things => Array.Empty<Stack>();

        public int Coins => 0;

        public bool IsNothing => true;

        public void Add(Stack stack) => throw new NotImplementedException();

        public void AddCoins(int coins) => throw new NotImplementedException();

        /// <summary>What has room goes into the bag, the rest stays here. Gives the coins, for the purse.</summary>
        internal int GiveTo(Bag bag) => throw new NotImplementedException();

        public byte[] Pack() => throw new NotImplementedException();

        /// <summary>Throws InvalidDataException, and changes nothing, if the bytes are not what Pack writes.</summary>
        public void Unpack(byte[] packed) => throw new NotImplementedException();
    }
}
