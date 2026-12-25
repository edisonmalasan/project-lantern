using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<ResidentKind, ResidentState> residents = new Dictionary<ResidentKind, ResidentState>();

        /// <summary>All Residents, even beyond the Chunks that have arrived.</summary>
        public IReadOnlyDictionary<ResidentKind, ResidentState> Residents => residents;

        private void HearResident(BinaryReader reader)
        {
            ResidentState it = Messages.ReadAll(reader, r => ResidentState.Read(r, World, step: true));
            residents[it.Kind] = it;
        }
    }
}
