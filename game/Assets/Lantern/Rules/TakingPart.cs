using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public sealed class TakingPart
    {
        public void Hit(int mob, int player) { }

        public void Helped(int helper, int helped, double now) { }

        public IReadOnlyList<int> Of(int mob, double now) => Array.Empty<int>();

        public void Gone(int mob) { }
    }
}
