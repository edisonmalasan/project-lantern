using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public enum Entered
    {
        AsBrought,
        AsKept,
        AlreadyHere,
    }

    public sealed class Visits
    {
        public Entered Enter(SavedCharacter character, Guid visit) => throw new NotImplementedException();
        public bool IsHere(Guid character) => throw new NotImplementedException();
        public void Leave(Guid character) => throw new NotImplementedException();
    }
}
