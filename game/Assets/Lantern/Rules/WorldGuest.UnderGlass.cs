using System;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    // The jars of Under Glass (#80). Only the Host knows where one lands and what it rings.
    public sealed partial class WorldGuest
    {
        private JarState[] jars = Array.Empty<JarState>();

        /// <summary>The jars that sit now, for the picture. One hit less on the same jar is a ring.</summary>
        public IReadOnlyList<JarState> Jars => jars;

        // Whether it was about these.
        private bool HearOfJars(MessageKind kind, BinaryReader reader)
        {
            if (kind != MessageKind.Jars)
                return false;
            jars = Messages.ReadAll(reader, r => ReadSome(r, r.ReadByte(), Messages.ReadJar));
            return true;
        }
    }
}
