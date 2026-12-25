using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    // What this PC knows of what everybody looks like (#88).
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<int, Face> faces = new Dictionary<int, Face>();

        /// <summary>
        /// What this player looks like in this World, for drawing them, or null for somebody who is not here. This PC's own
        /// player is there as well: if their colour is not that of their character, somebody else had it first.
        /// </summary>
        public Face? FaceOf(int player) => faces.TryGetValue(player, out Face face) ? face : (Face?)null;

        private void HearOfFace(BinaryReader reader)
        {
            (int player, Face face) = Messages.ReadAll(reader, r => (r.ReadInt32(), SaveFile.ReadFace(r)));
            faces[player] = face;
        }
    }
}
